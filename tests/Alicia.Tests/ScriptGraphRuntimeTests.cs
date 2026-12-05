using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class ScriptGraphRuntimeTests
{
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

    private static SceneData Scene(LvLevelScript script)
    {
        var scene = new SceneData { SceneId = "test" };
        scene.LevelScripts.Add(script);
        scene.RebuildIndexes();
        return scene;
    }
}
