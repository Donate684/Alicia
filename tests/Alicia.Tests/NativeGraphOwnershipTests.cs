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
