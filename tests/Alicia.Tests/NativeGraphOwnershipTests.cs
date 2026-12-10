using System.Text.Json;
using System.Text.Json.Nodes;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;
using Xunit.Abstractions;

namespace Alicia.Tests;

public sealed class NativeGraphOwnershipTests(ITestOutputHelper output)
{
    private static readonly int[] LifetimeNodes = [100, 101, 200, 250, 300];

    [Fact]
    public void ResourceRadioHint_LeavesBothBagChecksAndTheOneShotFlagToTheClient()
    {
        const string sceneName = "map01_lv001";
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(sceneName)!.ScriptsById[40010];
        var center = Assert.Single(script.StartShapeList).Offset;
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart",
            playerPosition: new(center.X, center.Y, center.Z), sceneName: sceneName);

        Assert.Contains(result.Trace, step => step is { NodeId: 1, Status: "client-presentation" });
        Assert.DoesNotContain(result.Trace, step => step.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.Empty(result.ScheduledContinuations);
    }

    [Fact]
    public void CrisisPoiseContextBelongsToItsNativeBuff()
    {
        const string sceneName = "map01_dg009";
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene(sceneName)!.ScriptsById[110000];
        var plan = ScriptGraphNativeCombat.For(script.GetParsedGraph()!);
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart", sceneName: sceneName);

        Assert.True(plan.OwnsCombat(64));
        Assert.Collection(result.Trace.Where(step => step.Status == "client-combat"),
            step => Assert.Equal(2, step.NodeId), step => Assert.Equal(3, step.NodeId));
        Assert.DoesNotContain(result.Trace, step => step.Status is "blocked" or "unsupported-continued");
    }

    [Fact]
    public void ReviewedNativeLifetime_IsRecognizedOnAnUnseenSceneWithUnrelatedIds()
    {
        var script = Script();
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart", sceneName: "unseen_scene");
        Assert.Equal(LifetimeNodes, result.Trace.Where(t => t.Status == "client-combat").Select(t => t.NodeId));
        Assert.Empty(result.ScheduledContinuations);
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued" or "approximate");
    }

    [Theory]
    [InlineData("unknown-buff")]
    [InlineData("gameplay-reader")]
    [InlineData("wrong-handle")]
    [InlineData("shared-wait")]
    [InlineData("server-continuation")]
    [InlineData("handle-reader")]
    [InlineData("missing-target-getter")]
    public void SimilarNames_DoNotEraseUnknownSemanticsOrServerTiming(string variant)
    {
        var graph = JsonNode.Parse(Script().EmbeddedActionMap!)!;
        var actions = graph["dataMap"]!["actionList"]!.AsArray();
        switch (variant)
        {
            case "unknown-buff": actions[2]!["_buffId"]!["constValue"] = "unreviewed_buff"; break;
            case "gameplay-reader": graph["dataMap"]!["getterList"]!.AsArray().Add(JsonNode.Parse(
                """{"$type":"FloatGetter","_ID":901,"_value":{"paramSource":2,"path":"blackboard.ratio"}}""")); break;
            case "wrong-handle": actions[4]!["_buffs"]!["path"] = "$999@_buffs"; break;
            case "missing-target-getter": actions[2]!["_targets"]!["idRef"] = 99999; break;
            case "handle-reader": graph["dataMap"]!["getterList"]!.AsArray().Add(JsonNode.Parse(
                """{"$type":"UnknownGetter","_ID":902,"_value":{"paramSource":1,"path":"$200@_buffs"}}""")); break;
            case "shared-wait": graph["dataMap"]!["headerList"]!.AsArray().Add(JsonNode.Parse(
                """{"$type":"OnCustomEvent","_ID":900,"_eventKey":{"constValue":"Shared"},"_nextID":250}""")); break;
            case "server-continuation":
                actions[4]!["_nextID"] = 400;
                actions.Add(JsonNode.Parse("""{"$type":"SetBool","_ID":400,"_key":{"path":"self_bb.gate"},"_value":{"constValue":true},"_nextID":-1}"""));
                break;
        }
        var script = Script(); script.EmbeddedActionMap = graph.ToJsonString();
        var plan = ScriptGraphNativeCombat.For(script.GetParsedGraph()!);
        var runtime = new ScriptRuntimeState();
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart", sceneName: "unseen", utcNowMs: 10_000);
        if (variant is "unknown-buff" or "gameplay-reader" or "missing-target-getter")
        {
            Assert.False(plan.OwnsCombat(100)); Assert.False(plan.OwnsCombat(101));
            Assert.Contains(result.Trace, t => t.NodeId == 101 && t.Status == "unsupported-continued");
        }
        if (variant != "gameplay-reader")
        {
            Assert.False(plan.OwnsCombat(250));
            Assert.Equal(16_000, Assert.Single(result.ScheduledContinuations).DueUtcMs);
        }
        if (variant is "unknown-buff" or "missing-target-getter") Assert.False(plan.OwnsCombat(200));
        if (variant == "wrong-handle") Assert.False(plan.OwnsCombat(300));
        if (variant == "server-continuation")
        {
            Assert.Empty(result.UpdatedScriptProperties);
            var due = LevelScriptGraphExecutor.ResumeContinuation(script, runtime, result.ScheduledContinuations[0], utcNowMs: 16_000);
            Assert.True(Assert.Single(due.UpdatedScriptProperties[977]["gate"].ValueBoolList));
        }
    }

    [Fact]
    public void ChangingTheGraph_InvalidatesTheCachedOwnershipPlan()
    {
        var script = Script();
        Assert.True(ScriptGraphNativeCombat.For(script.GetParsedGraph()!).OwnsCombat(200));
        script.EmbeddedActionMap = script.EmbeddedActionMap!.Replace("buff_dung_healhp", "unknown_new_buff", StringComparison.Ordinal);
        Assert.False(ScriptGraphNativeCombat.For(script.GetParsedGraph()!).OwnsCombat(200));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ShowCallbacks_AreGenericNativeBoundaries_ButForeignAndDynamicFormsStillFail(bool foreign, bool dynamic)
    {
        var graph = JsonNode.Parse("""
            {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":70,"_nextID":71}],
            "actionList":[{"$type":"ShowEntity","_ID":71,"_target":{"constValue":{"logicId":99}},
              "_sceneId":{"constValue":"other_scene"},"_waitForCallback":{"paramSource":0,"constValue":true},"_nextID":72},
             {"$type":"SetBool","_ID":72,"_key":{"path":"self_bb.finished"},"_value":{"constValue":true},"_nextID":-1}]}}
            """)!;
        if (dynamic) graph["dataMap"]!["actionList"]![0]!["_waitForCallback"]!["paramSource"] = 1;
        var script = new LvLevelScript { ScriptId = 812, EmbeddedActionMap = graph.ToJsonString() };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart", sceneName: foreign ? "foreign" : "other_scene");
        Assert.Empty(result.ShowEntityIds);
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.Contains(result.Trace, t => t.Status == (foreign || dynamic ? "blocked" : "deferred"));
    }

    [Fact]
    public void InvincibleBuffWithBlackboardHandle_OwnsAddAndFinishBuffs()
    {
        var levels = new LevelDataLoader();
        levels.LoadFromAssets();
        var script = levels.GetScene("map01_lv005")!.ScriptsById[40000];
        var plan = ScriptGraphNativeCombat.For(script.GetParsedGraph()!);
        Assert.True(plan.OwnsCombat(42));
        Assert.True(plan.OwnsCombat(41));
        Assert.True(plan.OwnsCombat(31));
        Assert.True(plan.OwnsCombat(6));

        var rt = new ScriptRuntimeState { State = LevelScriptState.Active };
        LevelScriptGraphExecutor.InitializeBlackboard(script, rt);
        rt.Properties["Finish"] = new() { ValueType = 3, RealType = 3, ValueIntList = [1] };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart",
            playerPosition: new(692.17f, 129.13f, 485.03f), sceneName: "map01_lv005");
        Assert.DoesNotContain(result.Trace, t => t.NodeId == 31 && t.Status == "unsupported-continued");
        Assert.Contains(result.Trace, t => t.NodeId == 31 && t.Status == "client-combat");
    }

    [Fact]
    public void ClientInputAndAudioPosition_AreClassifiedWithoutUnsupportedWarnings()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv005")!.ScriptsById[40001];
        var rt = new ScriptRuntimeState { State = LevelScriptState.Active };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnPropertyChanged",
            entityId: 40302, propertyKey: "is_on", newPropertyValue: new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }, sceneName: "map01_lv005");
        Assert.Contains(result.Trace, t => t is { NodeId: 1, NodeType: "SetMoveAxisLimit", Status: "client-input" });
        Assert.Contains(result.Trace, t => t is { NodeId: 2, NodeType: "PlayAudiAtPosition", Status: "client-presentation" });
    }

    [Fact]
    public void TerminalTeleportToPosition_DefersToClientWithoutUnsupportedWarning()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv005")!.ScriptsById[40007];
        var rt = new ScriptRuntimeState { State = LevelScriptState.Active };
        var state = new ScriptStateContext { QuestState = id => id == "mission_mai_e2m3_q25" ? 2 : 0 };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnCustomEvent",
            eventName: "bossPlay", stateContext: state, sceneName: "map01_lv005");
        Assert.DoesNotContain(result.Trace, t => t.NodeId == 39 && t.Status == "unsupported-continued");
        Assert.Contains(result.Trace, t => t is { NodeId: 39, NodeType: "TeleportToPosition", Status: "deferred" });
    }

    [Fact]
    public void ConstantTargetSetEntityPosition_IsClassifiedAsClientPresentation()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv005")!.ScriptsById[40001];
        var rt = new ScriptRuntimeState { State = LevelScriptState.Active };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, rt, "OnScriptStart",
            getEntityBool: (id, key) => id == 40302 && key == "is_on" ? true : null,
            playerPosition: new(731.32f, 130.09f, 444.17f), sceneName: "map01_lv005");
        Assert.DoesNotContain(result.Trace, t => t.NodeId == 11 && t.Status == "unsupported-continued");
        Assert.Contains(result.Trace, t => t is { NodeId: 11, NodeType: "SetEntityPosition", Status: "client-presentation" });
    }

    [Fact]
    public void CameraGaitAndSplineMove_AreClassifiedWithoutUnsupportedWarnings()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var dg003 = levels.GetScene("map01_dg003")!;
        var s20000 = dg003.ScriptsById[20000];
        var pos0 = s20000.StartShapeList.Count > 0 ? new Alicia.Core.Network.Packets.Vector(s20000.StartShapeList[0].Offset.X, s20000.StartShapeList[0].Offset.Y, s20000.StartShapeList[0].Offset.Z) : null;
        var r20000 = LevelScriptGraphExecutor.ExecuteTrigger(s20000, new() { State = LevelScriptState.Active }, "OnScriptStart",
            playerPosition: pos0, sceneName: "map01_dg003");
        Assert.Contains(r20000.Trace, t => t is { NodeId: 3, NodeType: "EnterSplineMove", Status: "client-input" });

        var s20001 = dg003.ScriptsById[20001];
        var pos1 = s20001.StartShapeList.Count > 0 ? new Alicia.Core.Network.Packets.Vector(s20001.StartShapeList[0].Offset.X, s20001.StartShapeList[0].Offset.Y, s20001.StartShapeList[0].Offset.Z) : null;
        var r20001 = LevelScriptGraphExecutor.ExecuteTrigger(s20001, new() { State = LevelScriptState.Active }, "OnScriptStart",
            playerPosition: pos1, sceneName: "map01_dg003");
        Assert.Contains(r20001.Trace, t => t is { NodeId: 1, NodeType: "LeaveSplineMove", Status: "client-input" });

        var s20002 = dg003.ScriptsById[20002];
        var pos2 = s20002.StartShapeList.Count > 0 ? new Alicia.Core.Network.Packets.Vector(s20002.StartShapeList[0].Offset.X, s20002.StartShapeList[0].Offset.Y, s20002.StartShapeList[0].Offset.Z) : null;
        var rStart = LevelScriptGraphExecutor.ExecuteTrigger(s20002, new() { State = LevelScriptState.Active }, "OnScriptStart",
            playerPosition: pos2, sceneName: "map01_dg003");
        Assert.DoesNotContain(rStart.Trace, t => t.Status == "unsupported-continued");
        Assert.Contains(rStart.Trace, t => t is { NodeId: 9, NodeType: "SwitchToCamera", Status: "client-presentation" });
        Assert.Contains(rStart.Trace, t => t is { NodeId: 1, NodeType: "SetCharacterGait", Status: "client-presentation" });
        Assert.Contains(rStart.Trace, t => t is { NodeId: 12, NodeType: "SetLookatCameraHorizontalVerticalValue", Status: "client-presentation" });

        var rEnd = LevelScriptGraphExecutor.ExecuteTrigger(s20002, new() { State = LevelScriptState.Active }, "OnScriptEnd",
            sceneName: "map01_dg003");
        Assert.DoesNotContain(rEnd.Trace, t => t.Status == "unsupported-continued");
        Assert.Contains(rEnd.Trace, t => t is { NodeId: 3, NodeType: "RestoreCharacterGait", Status: "client-presentation" });
    }

    [Fact]
    public void EndminWindMoveBuffAndManuallyStartGuideGroup_AreOwnedWithoutUnsupportedWarnings()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var dg003 = levels.GetScene("map01_dg003")!;
        var s10 = dg003.ScriptsById[10];
        var plan10 = ScriptGraphNativeCombat.For(s10.GetParsedGraph()!);
        Assert.True(plan10.OwnsCombat(4));
        Assert.True(plan10.OwnsCombat(9));

        var s10000 = dg003.ScriptsById[10000];
        var r10000 = LevelScriptGraphExecutor.ExecuteTrigger(s10000, new() { State = LevelScriptState.Active }, "OnCustomEvent",
            eventName: "SpawnEnemy", sceneName: "map01_dg003");
        Assert.Contains(r10000.Trace, t => t is { NodeId: 77, NodeType: "ManuallyStartGuideGroup", Status: "client-presentation" });

        var rWait = LevelScriptGraphExecutor.ExecuteTrigger(s10000, new() { State = LevelScriptState.Active }, "OnCustomEvent",
            eventName: "SpawnWait", sceneName: "map01_dg003");
        Assert.Contains(rWait.Trace, t => t is { NodeId: 132, NodeType: "TeleportToTarget", Status: "client-presentation" });
        Assert.DoesNotContain(rWait.Trace, t => t.NodeId == 132 && t.Status == "unsupported-continued");

        var rEnergy = LevelScriptGraphExecutor.ExecuteTrigger(s10000, new() { State = LevelScriptState.Active }, "OnCustomEvent",
            eventName: "EnergySpawn", sceneName: "map01_dg003");
        Assert.Contains(rEnergy.Trace, t => t is { NodeId: 158, NodeType: "SpawnEnergyShared", Status: "client-combat" });
        Assert.True(ScriptGraphNativeCombat.For(s10000.GetParsedGraph()!).OwnsCombat(167));

        var rt10000 = new ScriptRuntimeState { State = LevelScriptState.Active };
        LevelScriptGraphExecutor.InitializeBlackboard(s10000, rt10000);
        rt10000.Blackboard["isEnergyBoom"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] };
        var rEnergyReset = LevelScriptGraphExecutor.ExecuteTrigger(s10000, rt10000, "OnCustomEvent",
            eventName: "EnergyReset", sceneName: "map01_dg003");
        Assert.Contains(rEnergyReset.Trace, t => t is { NodeId: 159, NodeType: "DestroyAbilityEntity", Status: "client-combat" });
        Assert.Contains(rEnergyReset.Trace, t => t is { NodeId: 160, NodeType: "WaitForOneFrame", Status: "client-presentation" });

        var cooldownScript = new LvLevelScript
        {
            ScriptId = 1,
            EmbeddedActionMap = """
            {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
            "actionList":[{"$type":"RefreshSkillCooldown","_ID":1,"_nextID":2},{"$type":"ManuallyStartGuideGroup","_ID":2,"_nextID":3},{"$type":"NpcPatrolStart","_ID":3,"_nextID":4},{"$type":"FillCharacterUsp","_ID":4,"_nextID":5},{"$type":"SetCheckpoint","_ID":5,"_nextID":6},{"$type":"CreateEffectAtPosition","_ID":6,"_nextID":7},{"$type":"PlayAudioOnTarget","_ID":7,"_nextID":8},{"$type":"BlockBattleMusic","_ID":8,"_nextID":9},{"$type":"PlayAudio","_ID":9,"_nextID":10},{"$type":"FinishEffect","_ID":10,"_nextID":11},{"$type":"ToggleUI_DevOnly","_ID":11,"_nextID":-1}],
            "getterList":[]}}
            """
        };
        var rCooldown = LevelScriptGraphExecutor.ExecuteTrigger(cooldownScript, new(), "OnScriptStart", sceneName: "map01_dg003");
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 1, NodeType: "RefreshSkillCooldown", Status: "client-combat" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 2, NodeType: "ManuallyStartGuideGroup", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 3, NodeType: "NpcPatrolStart", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 4, NodeType: "FillCharacterUsp", Status: "client-combat" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 5, NodeType: "SetCheckpoint", Status: "client-owned" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 6, NodeType: "CreateEffectAtPosition", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 7, NodeType: "PlayAudioOnTarget", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 8, NodeType: "BlockBattleMusic", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 9, NodeType: "PlayAudio", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 10, NodeType: "FinishEffect", Status: "client-presentation" });
        Assert.Contains(rCooldown.Trace, t => t is { NodeId: 11, NodeType: "ToggleUI_DevOnly", Status: "client-presentation" });

        var s10008 = WorldProgressionTests.LoadAssets().Levels.GetScene("map01_lv001")!.ScriptsById[10008];
        var rRadio = LevelScriptGraphExecutor.ExecuteTrigger(s10008, new() { State = LevelScriptState.Active }, "OnCustomEvent",
            eventName: "AndreaRadio", sceneName: "map01_lv001");
        Assert.Contains(rRadio.Trace, t => t is { NodeId: 21, NodeType: "WhileAction", Status: "client-presentation" });
    }

    [Fact]
    public void SourceInventory_AllTerminalProtectionAndHealingWaitsUseTheCommonContract()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        int lifetimes = 0;
        var covered = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var scene in levels.Scenes.Values)
        foreach (var script in scene.LevelScripts)
        {
            var graph = script.GetParsedGraph();
            if (graph is not { HasDataMap: true, ParseError: null }) continue;
            var plan = ScriptGraphNativeCombat.For(graph);
            foreach (var node in graph.Actions)
            {
                if (plan.OwnsCombat(node.Id)) covered[node.Type] = covered.GetValueOrDefault(node.Type) + 1;
                if (node.Type != "AddBuffsToTargetSelves" ||
                    !graph.ActionsById.TryGetValue(node.NextId, out var wait) ||
                    !wait.TryGetProperty("_nextID", out var next) ||
                    !graph.ActionsById.TryGetValue(next.GetInt32(), out var finish)) continue;
                string type = wait.GetProperty("$type").GetString()!.Split(',')[0].Split('.')[^1];
                if (type is not ("WaitForSeconds" or "WaitForOneFrame") ||
                    !finish.GetProperty("$type").GetString()!.Contains(".FinishBuffs,", StringComparison.Ordinal)) continue;
                Assert.True(plan.OwnsCombat(node.Id), $"buff: {scene.SceneId}/{script.ScriptId}/{node.Id}");
                Assert.True(plan.OwnsCombat(wait.GetProperty("_ID").GetInt32()), $"wait: {scene.SceneId}/{script.ScriptId}/{node.Id}");
                Assert.True(plan.OwnsCombat(finish.GetProperty("_ID").GetInt32()), $"finish: {scene.SceneId}/{script.ScriptId}/{node.Id}");
                lifetimes++;
            }
        }
        Assert.Equal(32, lifetimes);
        output.WriteLine($"Native lifetime chains: {lifetimes}; reviewed nodes: {JsonSerializer.Serialize(covered)}");
    }

    private static LvLevelScript Script() => new() { ScriptId = 977, EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":8,"_nextID":100}],"actionList":[
        {"$type":"PrepareSubBlackboard","_ID":100,"_contextKey":{"constValue":"blackboard"},"_nextID":101},
        {"$type":"SetFloat","_ID":101,"_key":{"paramSource":2,"path":"blackboard.ratio"},"_value":{"constValue":0.2},"_nextID":200},
        {"$type":"AddBuffsToTargetSelves","_ID":200,"_targets":{"idRef":700},"_buffId":{"constValue":"buff_dung_healhp"},
         "_useBlackboard":{"constValue":true},"_blackboardKey":{"constValue":"blackboard"},"_buffs":{"paramTarget":0,"path":"$200@_buffs"},"_nextID":250},
        {"$type":"WaitForSeconds","_ID":250,"_seconds":{"constValue":6.0},"_nextID":300},
        {"$type":"FinishBuffs","_ID":300,"_buffs":{"paramSource":1,"path":"$200@_buffs"},"_nextID":-1}],
        "getterList":[{"$type":"GetSquadMembers","_ID":700}]}}
        """ };
}
