using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class ScriptGraphRuntimeTests
{
    [Theory]
    [InlineData("dlg_side_e1m2q1", "dlg_side_e1m2q1_04", false)]
    [InlineData("dlg_e2m1q2_new", "dlg_e2m1q2_002", false)]
    [InlineData("dlg_e2m1q2_new", "dlg_e2m1q2_003", true)]
    public void QuarryDeparture_RequiresTheAuthoredDialogAndTrunk(string dialog, string trunk, bool matches)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var scripts = new LevelScriptManager();
        var (_, effects) = scripts.DispatchStateEvent(scene.SceneId, scene,
            new("OnServerDialogExit", dialog, -2, DialogTrunkIds: [trunk]));

        Assert.DoesNotContain(effects.Trace, step => step.ScriptId == 40004 && step.Status is "blocked" or "error");
        Assert.Equal(matches, effects.TriggeredServerEvents.Contains((40004, "teleport")));
    }

    [Fact]
    public void StealthIntroduction_AcceptsAnyTrunkAndKeepsTimingOnTheClient()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        const string scene = "map01_lv001", dialog = "dlg_e1m3q2", header = "OnServerDialogExit";
        var script = levels.GetScene(scene)!.ScriptsById[10003];
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), header, eventName: dialog,
            stateEvent: new(header, dialog, -2, DialogTrunkIds: []), sceneName: scene);

        Assert.Contains(result.Trace, step => step.NodeId == 10 && step.Status == "deferred");
        Assert.DoesNotContain(result.Trace, step => step.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.Empty(result.ScheduledContinuations);
    }

    [Theory]
    [InlineData("beforeTalk", 1, 2)]
    [InlineData("afterTalk", 20, 21)]
    public void ResearchCenterAmbientVoice_LeavesLoopAndRandomWaitsToClient(string eventName, int loop, int wait)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        const string scene = "map01_lv005";
        var script = levels.GetScene(scene)!.ScriptsById[100022];
        var runtime = new ScriptRuntimeState
        {
            Properties = new() { ["canPlay"] = new() { ValueType = 1, ValueBoolList = [true] } }
        };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnCustomEvent", eventName: eventName, sceneName: scene);
        Assert.Contains(result.Trace, t => t.NodeId == loop && t.Status == "client-presentation");
        Assert.DoesNotContain(result.Trace, t => t.NodeId == wait || t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Empty(result.ScheduledContinuations);
        Assert.Empty(result.UpdatedScriptProperties);
        Assert.Empty(result.ShowEntityIds);
        Assert.True(Assert.Single(runtime.Properties["canPlay"].ValueBoolList));
    }

    [Fact]
    public void ResearchCenterDialogExit_DefersNativeTeleportAndKeepsCompletionGate()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        const string scene = "map01_lv005";
        var script = levels.GetScene(scene)!.ScriptsById[100025];
        var runtime = new ScriptRuntimeState();
        var transition = Run("dlg_e2m2q2");
        Assert.Collection(transition.Trace.Where(t => t.Status == "client-input"),
            t => Assert.Equal(19, t.NodeId), t => Assert.Equal(20, t.NodeId));
        Assert.Contains(transition.Trace, t => t.NodeId == 21 && t.Status == "client-presentation");
        Assert.Contains(transition.Trace, t => t.NodeId == 22 && t.Status == "deferred");
        Assert.DoesNotContain(transition.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.DoesNotContain(transition.Trace, t => t.Header == "OnCustomEvent" && t.NodeId is 9 or 10 or 13);
        Assert.Empty(transition.UpdatedScriptProperties);
        Assert.Empty(transition.ScheduledContinuations);
        Assert.DoesNotContain(Run("other").Trace, t => t.Status == "client-input");
        runtime.Properties["isDone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        Assert.DoesNotContain(Run("dlg_e2m2q2").Trace, t => t.Status == "client-input");

        ScriptExecutionOutput Run(string dialog) =>
            LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnServerDialogExit", eventName: dialog, sceneName: scene);
    }

    [Theory]
    [InlineData(20012, 12, "isDone")]
    [InlineData(20013, 13, "isDone2")]
    public void OriginalWesternCameraScripts_KeepCompletionFlagWhenClientExitsCamera(
        int scriptId, int exitNode, string completionFlag)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var script = scene.ScriptsById[scriptId];

        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptEnd", sceneName: scene.SceneId);

        Assert.Contains(result.Trace, t => t.NodeId == exitNode && t.Status == "client-presentation");
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.True(result.UpdatedScriptProperties[scriptId][completionFlag].ValueBoolList[0]);
    }

    [Theory]
    [InlineData("OnScriptStart", 3)]
    [InlineData("OnScriptEnd", 1)]
    public void OriginalWesternEnvironmentScript_LeavesPresentationToClient(string header, int actionId)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var script = scene.ScriptsById[4];

        var arrival = new Vector { X = 351.30212f, Y = 127.591484f, Z = 515.5113f };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), header,
            playerPosition: arrival, sceneName: scene.SceneId);

        Assert.Contains(result.Trace, t => t.NodeId == actionId && t.Status == "client-presentation");
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Equal("client-presentation", ScriptGraphCapabilities.Describe("action", "ChangeEnvironment"));
    }

    [Theory]
    [InlineData(20004, "OnScriptActive", 1, 1)]
    [InlineData(20006, "OnScriptActive", 1, 1)]
    [InlineData(20007, "OnScriptActive", 1, 1)]
    [InlineData(20008, "OnScriptActive", 0, 1)]
    [InlineData(30018, "OnScriptEnd", 10, 8)]
    [InlineData(70001, "OnScriptEnd", 4, 3)]
    public void OriginalWesternGraphs_KeepNativeEffectsOnClient(int scriptId, string header,
        int firstNode, int count)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var script = scene.ScriptsById[scriptId];

        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), header, sceneName: scene.SceneId);

        Assert.Equal(Enumerable.Range(firstNode, count),
            result.Trace.Where(t => t.Status == "client-owned").Select(t => t.NodeId));
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
        Assert.Empty(result.ResetEntityIds);
        Assert.Empty(result.UpdatedScriptProperties);
    }

    [Fact]
    public void StateEvent_ExecutesMatchingBranchRepeatedly_WithoutReplayingStartup()
    {
        var script = new LvLevelScript { ScriptId = 42, EmbeddedActionMap = """
        {"dataMap":{"headerList":[
          {"$type":"OnScriptStart","_ID":0,"_nextID":9},
          {"$type":"OnScriptActive","_ID":4,"_nextID":9},
          {"$type":"OnQuestStateChanged","_ID":1,"_filterMode":true,"_filtedQuestId":{"constValue":"q"},"_filtedNewState":{"constValue":3},"_nextID":2},
          {"$type":"OnMissionStateChanged","_ID":5,"_filterMode":true,"_filtedMissionId":{"constValue":"m"},"_filtedNewState":{"constValue":3},"_filtedSucceedId":{"constValue":7},"_nextID":2}],
        "actionList":[{"$type":"SetIntIncrease","_ID":2,"_key":{"path":"self_bb.count"},"_value":{"constValue":1},"_nextID":-1},
          {"$type":"ShowEntity","_ID":9,"_target":{"constValue":{"logicId":999}},"_nextID":-1}],"getterList":[]}}
        """ };
        var scene = Scene(script);
        var manager = new LevelScriptManager();
        Assert.Empty(manager.DispatchStateEvent("test", scene, new("OnQuestStateChanged", "other", 3)).Activated);
        var first = manager.DispatchStateEvent("test", scene, new("OnQuestStateChanged", "q", 3));
        Assert.Contains(42, first.Activated);
        Assert.Empty(first.Effects.ShowEntityIds);
        var second = manager.DispatchStateEvent("test", scene, new("OnQuestStateChanged", "q", 3));
        Assert.Empty(second.Activated);
        Assert.Equal(2, manager.GetProperty("test", 42, "count")!.ValueIntList[0]);
        manager.DispatchStateEvent("test", scene, new("OnMissionStateChanged", "m", 3, SucceedId: 6));
        Assert.Equal(2, manager.GetProperty("test", 42, "count")!.ValueIntList[0]);
        manager.DispatchStateEvent("test", scene, new("OnMissionStateChanged", "m", 3, SucceedId: 7));
        Assert.Equal(3, manager.GetProperty("test", 42, "count")!.ValueIntList[0]);
        Assert.Empty(manager.EnsureActiveScriptGraphsInitialized("test", scene).ShowEntityIds);
        manager.DeactivateScripts("test", [42]);
        Assert.Empty(manager.DispatchStateEvent("test", scene, new("OnQuestStateChanged", "q", 3)).Effects.UpdatedScriptProperties);
    }

    [Fact]
    public void OriginalWesternScript_UsesQuestEventAndRecoveryGetter()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var script = scene.ScriptsById[5];
        var state = new ScriptStateContext { QuestState = id => id == "mission_mai_e1m4_q#13" ? 3 : 0, MissionState = _ => 0 };
        var manager = new LevelScriptManager { StateContext = state };
        var ev = new ScriptStateEvent("OnQuestStateChanged", "mission_mai_e1m4_q#13", 3);
        var result = manager.DispatchStateEvent(scene.SceneId, scene, ev, _ => true);
        Assert.False(result.Effects.UpdatedInteractiveProperties[70793]["is_enabled"].ValueBoolList[0]);
        Assert.Contains(result.Effects.Trace, t => t.NodeId == 5 && t.Status == "matched");
        Assert.DoesNotContain(result.Effects.Trace, t => t.Header == "OnScriptStart");
        var recovery = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptActive", stateContext: state);
        Assert.Contains(70793UL, recovery.HideEntityIds);
        Assert.DoesNotContain(recovery.Trace, t => t.Status is "blocked" or "error");
        var unrelated = manager.DispatchStateEvent(scene.SceneId, scene, new("OnQuestStateChanged", "unrelated", 3), _ => true);
        Assert.Empty(unrelated.Effects.UpdatedInteractiveProperties);
    }

    [Fact]
    public void OriginalSplit2_VisitsBothOriginalBranches()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_dg003")!.ScriptsById[2];
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        // The exported Split2Action uses _oneID=42/_twoID=2, not _idList.
        Assert.Contains(result.Trace, t => t.NodeId == 42 && t.Status == "action");
        Assert.Contains(result.Trace, t => t.NodeId == 2 && t.Status == "action");
    }

    [Theory]
    [InlineData("UnknownPredicate")]
    [InlineData("BoolGetterInvert")]
    public void UnknownPredicate_CannotBecomeFalse_OrTrueThroughInversion(string type)
    {
        string getter = type == "BoolGetterInvert"
            ? "{\"$type\":\"BoolGetterInvert\",\"_ID\":4,\"_value\":{\"idRef\":5}},{\"$type\":\"UnknownPredicate\",\"_ID\":5}"
            : "{\"$type\":\"UnknownPredicate\",\"_ID\":4}";
        var script = new LvLevelScript { ScriptId = 1, EmbeddedActionMap =
            "{\"dataMap\":{\"headerList\":[{\"$type\":\"OnScriptStart\",\"_ID\":0,\"_nextID\":1}]," +
            "\"actionList\":[{\"$type\":\"IfElseAction\",\"_ID\":1,\"_condition\":{\"idRef\":4},\"_onTrueID\":2,\"_onFalseID\":2,\"_nextID\":-1}," +
            "{\"$type\":\"ShowEntity\",\"_ID\":2,\"_target\":{\"constValue\":{\"logicId\":99}},\"_nextID\":-1}],\"getterList\":[" + getter + "]}}" };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Empty(result.ShowEntityIds);
        Assert.Contains(result.Trace, t => t.Status == "blocked" && t.Message.Contains("UnknownPredicate", StringComparison.Ordinal));
    }

    [Fact]
    public void RecursiveGetter_StopsWithBoundedTrace_InsteadOfOverflow()
    {
        var script = new LvLevelScript { ScriptId = 1, EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
         "actionList":[{"$type":"CheckBoolIfTrue","_ID":1,"_value":{"idRef":4},"_nextID":-1}],
         "getterList":[{"$type":"BoolGetterInvert","_ID":4,"_value":{"idRef":4}}]}}
        """ };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Contains(result.Trace, t => t.Status == "blocked" && t.Message.Contains("budget", StringComparison.Ordinal));
        Assert.True(result.Trace.Count <= 256);
    }

    [Fact]
    public void DialogId_ReachesOriginalHeaderLocals_AndFiltersBranches()
    {
        var script = new LvLevelScript { ScriptId = 1, EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnServerDialogExit","_ID":0,"_dialogId":{"path":"$0@_dialogId"},"_nextID":1}],
         "actionList":[{"$type":"CheckBoolIfTrue","_ID":1,"_value":{"idRef":4},"_nextID":2},
         {"$type":"ShowEntity","_ID":2,"_target":{"constValue":{"logicId":99}},"_nextID":-1}],
         "getterList":[{"$type":"StringEqual","_ID":4,"_valueA":{"path":"$0@_dialogId"},"_valueB":{"constValue":"correct"}}]}}
        """ };
        var manager = new LevelScriptManager();
        var scene = Scene(script);
        Assert.Empty(manager.DispatchStateEvent("test", scene, new("OnServerDialogExit", "wrong", -2)).Effects.ShowEntityIds);
        Assert.Contains(99UL, manager.DispatchStateEvent("test", scene, new("OnServerDialogExit", "correct", -2)).Effects.ShowEntityIds);
    }

    [Fact]
    public void RecentTrace_IsBounded_AndResetDoesNotLeakPreviousSessionSteps()
    {
        var manager = new LevelScriptManager();
        var batch = new ScriptExecutionOutput();
        for (int i = 0; i < 256; i++) batch.Trace.Add(new(1, "OnScriptStart", i, "action", "visited", ""));
        for (int i = 0; i < 4; i++) manager.RecordExecutionTrace("test", batch);
        Assert.Equal(512, manager.RecentExecutionTrace.Count);
        Assert.Equal(513, manager.RecentExecutionTrace[0].Sequence);
        Assert.Equal(1024, manager.RecentExecutionTrace[^1].Sequence);
        manager.ResetAll();
        Assert.Empty(manager.RecentExecutionTrace);
    }

    [Fact]
    public void ParsedGraphCache_IsThreadSafe_WarmsOnIndex_InvalidatesOnMutation_AndClonesDefaults()
    {
        var script = new LvLevelScript { ScriptId = 7, EmbeddedActionMap = """
        {"paramBlackboard":{"value":[
          {"key":"flag","value":{"type":1,"valueArray":[{"valueBit64":0}]}},
          {"key":"group","value":{"type":14,"valueArray":[{"valueBit64":101}]}}
        ]},
         "dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
          "actionList":[{"$type":"ShowEntityList","_ID":1,"_targetList":{"paramSource":4,"path":"group"},"_nextID":-1}],
          "getterList":[]}}
        """ };
        var scene = Scene(script);
        var warmed = script.GetParsedGraph();
        Assert.NotNull(warmed);
        Assert.Null(warmed!.ParseError);
        var results = Enumerable.Range(0, 8).AsParallel().Select(_ => script.GetParsedGraph()).ToArray();
        Assert.All(results, g => Assert.Same(warmed, g));

        var rt1 = new ScriptRuntimeState();
        var rt2 = new ScriptRuntimeState();
        LevelScriptGraphExecutor.InitializeBlackboard(script, rt1);
        LevelScriptGraphExecutor.InitializeBlackboard(script, rt2);
        rt1.EntityLists["group"].Add(202);
        rt1.Blackboard["flag"].ValueBoolList[0] = true;
        Assert.Single(rt2.EntityLists["group"]);
        Assert.False(rt2.Blackboard["flag"].ValueBoolList[0]);

        script.EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
         "actionList":[{"$type":"ShowEntity","_ID":1,"_target":{"constValue":{"logicId":555}},"_nextID":-1}],
         "getterList":[]}}
        """;
        var updated = script.GetParsedGraph();
        Assert.NotNull(updated);
        Assert.NotSame(warmed, updated);
        Assert.Contains(555UL, LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart").ShowEntityIds);

        script.EmbeddedActionMap = "{";
        Assert.NotNull(script.GetParsedGraph()!.ParseError);
        Assert.Contains(LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart").Trace, t => t.Status == "error");
        Assert.Empty(scene.ScriptsById[7].GetParsedGraph()!.Headers);
    }

    [Fact]
    public void GetTargetPropertyInt_ReadsInteractiveIntAndBoolPropertiesAcrossLv005Script50000()
    {
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets();
        var levelData = new LevelDataLoader();
        levelData.LoadFromAssets();
        var lv005 = levelData.GetScene("map01_lv005")!;

        var player = new SceneInterestManager { Uid = "lv005-50000-test", IsAuthenticated = true };
        player.LoadSaves(player.Uid, new() { SceneName = "map01_lv005" }, new(), new(), new(), tables);
        player.BindMissionCatalog(tables.Missions);
        player.InitializeScene(lv005, "map01_lv005", tables.GetSceneId("map01_lv005"), new(460, 84, 467), new(), false);

        // Default step values (7, 5, 6) are non-zero, so 55/60/65 do not set rotate_1/2/3, and 70 disables buttons while mission_sid_e2m1_q#2 is inactive.
        var (_, effects) = player.LevelScripts.ActivateScriptsWithRuntime("map01_lv005", [50000], lv005,
            (id, key) => player.TryGetInteractiveBool(id, key, out bool v) ? v : null);
        Assert.DoesNotContain(effects.Trace, t => t.Status == "blocked");
        Assert.False(player.LevelScripts.GetProperty("map01_lv005", 50000, "rotate_1")?.ValueBoolList.FirstOrDefault() ?? false);
        Assert.False(player.LevelScripts.GetProperty("map01_lv005", 50000, "rotate_2")?.ValueBoolList.FirstOrDefault() ?? false);
        Assert.False(player.LevelScripts.GetProperty("map01_lv005", 50000, "rotate_3")?.ValueBoolList.FirstOrDefault() ?? false);
        Assert.False(effects.UpdatedInteractiveProperties[50296]["is_enabled"].ValueBoolList[0]);
        Assert.False(effects.UpdatedInteractiveProperties[50301]["is_enabled"].ValueBoolList[0]);
        Assert.False(effects.UpdatedInteractiveProperties[50302]["is_enabled"].ValueBoolList[0]);

        // When step reaches 0 and mission_sid_e2m1_q#2 is active, 55 disables 50302 while 70 enables 50296 and 50301.
        player.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_sid_e2m1", "mission_sid_e2m1_q#2"), tables.Missions);
        player.UpdateInteractiveProperties(50319, new Dictionary<string, Alicia.Core.Network.Packets.DynamicParameter>
        {
            ["step"] = new() { ValueType = 3, RealType = 3, ValueIntList = [0] }
        });
        player.UpdateInteractiveProperties(50320, new Dictionary<string, Alicia.Core.Network.Packets.DynamicParameter>
        {
            ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        });
        Assert.True(player.TryGetInteractiveInt(50319, "step", out long step) && step == 0);
        Assert.True(player.TryGetInteractiveInt(50320, "is_on", out long isOn) && isOn == 1);

        var script50000 = lv005.ScriptsById[50000];
        var rt = new ScriptRuntimeState { State = LevelScriptState.Active };
        LevelScriptGraphExecutor.InitializeBlackboard(script50000, rt);
        var active = LevelScriptGraphExecutor.ExecuteTrigger(script50000, rt, "OnScriptActive",
            getEntityBool: (id, key) => player.TryGetInteractiveBool(id, key, out bool v) ? v : null,
            stateContext: player.LevelScripts.StateContext, sceneName: "map01_lv005");
        Assert.DoesNotContain(active.Trace, t => t.Status == "blocked");
        Assert.Contains(active.UpdatedInteractiveProperties, p => p.Key == 50302 &&
            p.Value.TryGetValue("is_enabled", out var en) && en.ValueBoolList is [false]);
        Assert.Contains(active.UpdatedInteractiveProperties, p => p.Key == 50296 &&
            p.Value.TryGetValue("is_enabled", out var en) && en.ValueBoolList is [true]);
        Assert.Contains(active.UpdatedInteractiveProperties, p => p.Key == 50301 &&
            p.Value.TryGetValue("is_enabled", out var en) && en.ValueBoolList is [true]);
        Assert.True(rt.Blackboard["rotate_2"].ValueBoolList is [true]);
    }

    [Fact]
    public async Task Lv005Script40000_ResetEventResetsAliveMob40063_AndDoesNotReviveDeadMob()
    {
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets();
        var levelData = new LevelDataLoader();
        levelData.LoadFromAssets();
        var lv005 = levelData.GetScene("map01_lv005")!;
        var mob = lv005.EnemiesById[40063];

        using var root = new TempDir();
        using var isolation = PlayerSaveManager.UseIsolatedRoot(root.Path);
        using var server = new GameServer();
        ((IServerTransport)server).Tables.LoadFromAssets();
        ((IServerTransport)server).LevelData.LoadFromAssets();

        var player = new SceneInterestManager { Uid = "lv005-40000-reset", IsAuthenticated = true };
        player.LoadSaves(player.Uid, new()
        {
            SceneName = "map01_lv005", PosX = mob.Position.X, PosY = mob.Position.Y, PosZ = mob.Position.Z
        }, new(), new(), new(), tables);
        player.InitializeScene(lv005, "map01_lv005", tables.GetSceneId("map01_lv005"), player.Position, new(), false);
        Assert.True(player.IsEntityVisible(40063));

        var reset = await DispatchAsync(server, player, Alicia.Core.Network.CmdId.CsSceneLevelScriptEventTrigger,
            new Alicia.Core.Network.Packets.CsSceneLevelScriptEventTrigger
            {
                SceneName = "map01_lv005", ScriptId = 40000, EventName = "Reset"
            });
        Assert.Contains(reset, f => f.Id == Alicia.Core.Network.CmdId.ScSceneResetEntity &&
            ProtoBuf.Serializer.Deserialize<Alicia.Core.Network.Packets.ScSceneResetEntity>(f.Body.AsSpan()).Id == 40063);

        player.MarkEntityKilled(40063);
        var deadReset = await DispatchAsync(server, player, Alicia.Core.Network.CmdId.CsSceneLevelScriptEventTrigger,
            new Alicia.Core.Network.Packets.CsSceneLevelScriptEventTrigger
            {
                SceneName = "map01_lv005", ScriptId = 40000, EventName = "Reset"
            });
        Assert.DoesNotContain(deadReset, f => f.Id == Alicia.Core.Network.CmdId.ScSceneResetEntity);
    }

    private static async Task<List<(Alicia.Core.Network.CmdId Id, byte[] Body)>> DispatchAsync<T>(GameServer server, SceneInterestManager player, Alicia.Core.Network.CmdId id, T packet)
    {
        using var request = new MemoryStream();
        ProtoBuf.Serializer.Serialize(request, packet);
        using var reply = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(server, [reply, (int)id, request.ToArray(), new Alicia.Core.Network.Packets.CsHead { UpSeqId = 99 },
                player.Uid, player, CancellationToken.None])!;
        var frames = new List<(Alicia.Core.Network.CmdId, byte[])>();
        byte[] bytes = reply.ToArray();
        for (int offset = 0; offset < bytes.Length;)
        {
            int headerSize = bytes[offset], bodySize = bytes[offset + 1] | (bytes[offset + 2] << 8);
            int headerAt = offset + 3, bodyAt = headerAt + headerSize;
            var header = ProtoBuf.Serializer.Deserialize<Alicia.Core.Network.Packets.CsHead>(bytes.AsSpan(headerAt, headerSize));
            frames.Add(((Alicia.Core.Network.CmdId)header.MsgId, bytes[bodyAt..(bodyAt + bodySize)]));
            offset = bodyAt + bodySize;
        }
        return frames;
    }

    [Fact]
    public void ShapeContains_RespectsRotatedBoxEulerAngles()
    {
        var levels = new LevelDataLoader();
        levels.LoadFromAssets();
        var script6 = levels.GetScene("map01_dg001")!.ScriptsById[6];
        var box = Assert.Single(script6.ActiveShapeList);
        Assert.NotNull(box.EulerAngles);
        Assert.False(LevelScriptManager.ShapeContains(box, new(581.257f, 106.048f, 202.771f)));
        Assert.True(LevelScriptManager.ShapeContains(box, new(563.6f, 108.91f, 225.0f)));
    }

    [Fact]
    public void Lv002Script10014_CheckTalkFinishOnScriptActive_EvaluatesFalseWithoutBlocking()
    {
        var levels = new LevelDataLoader();
        levels.LoadFromAssets();
        var script10014 = levels.GetScene("map01_lv002")!.ScriptsById[10014];
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script10014, new() { State = LevelScriptState.Active },
            "OnScriptActive", sceneName: "map01_lv002");
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error");
    }

    private sealed class TempDir : IDisposable
    {
        internal string Path { get; } = Directory.CreateTempSubdirectory("alicia-script-reset-").FullName;
        public void Dispose() => Directory.Delete(Path, recursive: true);
    }

    private static SceneData Scene(LvLevelScript script)
    {
        var scene = new SceneData { SceneId = "test" };
        scene.LevelScripts.Add(script);
        scene.RebuildIndexes();
        return scene;
    }
}
