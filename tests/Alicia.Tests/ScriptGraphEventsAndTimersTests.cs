using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ScriptGraphEventsAndTimersTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void OnEntityDie_MatchesSingleAndListTargets_RejectsUnmatchedAndCharDeaths()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var dg001 = levels.GetScene("map01_dg001")!;
        var s10004 = dg001.ScriptsById[10004];
        var rt = new ScriptRuntimeState();

        var unrelated = LevelScriptGraphExecutor.ExecuteTrigger(s10004, rt, "OnEntityDie", entityId: 43, isMonster: true);
        Assert.DoesNotContain(unrelated.Trace, t => t.Status == "matched");

        var charCollision = LevelScriptGraphExecutor.ExecuteTrigger(s10004, rt, "OnEntityDie", entityId: 45, isMonster: false, isCharacterDeath: true);
        Assert.DoesNotContain(charCollision.Trace, t => t.Status == "matched");

        var first = LevelScriptGraphExecutor.ExecuteTrigger(s10004, rt, "OnEntityDie", entityId: 45, isMonster: true);
        Assert.Contains(first.Trace, t => t.Status == "matched");
        Assert.Equal(1, rt.Properties["count"].ValueIntList[0]);

        var second = LevelScriptGraphExecutor.ExecuteTrigger(s10004, rt, "OnEntityDie", entityId: 46, isMonster: true);
        Assert.Contains(second.Trace, t => t.Status == "matched");
        Assert.Equal(2, rt.Properties["count"].ValueIntList[0]);
    }

    [Fact]
    public void OnSpecificEntityDie_OriginalGraphAndLocals_PropagateEntityId()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var dg009 = levels.GetScene("map01_dg009")!;
        var s90000 = dg009.ScriptsById[90000];
        var rt = new ScriptRuntimeState();

        var wrong = LevelScriptGraphExecutor.ExecuteTrigger(s90000, rt, "OnSpecificEntityDie", entityId: 90002, isMonster: true);
        Assert.DoesNotContain(wrong.Trace, t => t.Status == "matched");

        var match = LevelScriptGraphExecutor.ExecuteTrigger(s90000, rt, "OnSpecificEntityDie", entityId: 90001, isMonster: true);
        Assert.Contains(match.Trace, t => t.Status == "matched");
        Assert.Contains(90007UL, match.ShowEntityIds);

        var localScript = new LvLevelScript
        {
            ScriptId = 1,
            EmbeddedActionMap = """
            {"dataMap":{"headerList":[
              {"$type":"OnSpecificEntityDie","_ID":0,"_filterEntity":{"paramSource":0,"constValue":{"logicId":77}},"_entity":{"paramTarget":0,"path":"$0@_entity"},"_nextID":1}],
             "actionList":[
              {"$type":"IfElseAction","_ID":1,"_condition":{"idRef":2},"_onTrueID":3,"_onFalseID":-1,"_nextID":-1},
              {"$type":"ShowEntity","_ID":3,"_target":{"constValue":{"logicId":88}},"_nextID":-1}],
             "getterList":[
              {"$type":"EntityCompare","_ID":2,"_valueA":{"path":"$0@_entity"},"_valueB":{"constValue":{"logicId":77}},"_comparer":{"constValue":0}}]}}
            """
        };
        var localResult = LevelScriptGraphExecutor.ExecuteTrigger(localScript, new(), "OnSpecificEntityDie", entityId: 77, isMonster: true);
        Assert.Contains(88UL, localResult.ShowEntityIds);
    }

    [Fact]
    public async Task CombatKillAndDestroy_DispatchEntityDieOnlyForRealDeaths_NotHideReason0()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();

        var scene = new SceneData { SceneId = "map01_dg001" };
        scene.Enemies.Add(new LvEnemy { LevelLogicId = 45, EntityDataIdKey = "eny_test" });
        scene.Enemies.Add(new LvEnemy { LevelLogicId = 46, EntityDataIdKey = "eny_test" });
        scene.Interactives.Add(new LvInteractive { LevelLogicId = 500, EntityDataIdKey = "int_mud_core" });
        scene.LevelScripts.Add(new LvLevelScript
        {
            ScriptId = 901,
            EmbeddedActionMap = """
            {"paramBlackboard":{"value":[{"key":"dieCount","value":{"type":3,"valueArray":[{"valueBit64":0}]}}]},
             "dataMap":{"headerList":[
               {"$type":"OnEntityDie","_ID":0,"_targetEntity":{"paramSource":0,"constValue":{"logicId":45}},"_nextID":10},
               {"$type":"OnSpecificEntityDie","_ID":1,"_filterEntity":{"paramSource":0,"constValue":{"logicId":500}},"_entity":{"paramTarget":0,"path":"$1@_entity"},"_nextID":10}],
              "actionList":[
               {"$type":"SetIntIncrease","_ID":10,"_key":{"path":"self_bb.dieCount"},"_value":{"constValue":1},"_nextID":-1}],
              "getterList":[]}}
            """
        });
        scene.RebuildIndexes();

        var interest = new SceneInterestManager { Uid = "die-producer-test" };
        interest.BindMissionCatalog(tables.Missions);
        interest.TransitionToScene(scene.SceneId, 1, new(0, 0, 0), new());
        interest.InitializeScene(scene, scene.SceneId, 1, new(0, 0, 0), new(), resetDead: false);
        interest.LevelScripts.ForceSetState(scene.SceneId, 901, LevelScriptState.Active, scene);

        // Inject synthetic scene into server's LevelDataLoader for handler lookup
        var scenesDict = (Dictionary<string, SceneData>)typeof(LevelDataLoader).GetField("_scenes", Flags)!.GetValue(levels)!;
        scenesDict[scene.SceneId] = scene;

        string root = Path.Combine(Path.GetTempPath(), "alicia-die-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var output = new MemoryStream();
            // Reason=0 hide of enemy 45 via CsSceneDestroyEntity must NOT fire OnEntityDie
            byte[] hideBytes = Serialize(new CsSceneDestroyEntity { SceneName = scene.SceneId, IdList = [45] });
            await (Task)typeof(GameServer).GetMethod("HandleDestroyEntityAsync", Flags)!.Invoke(server,
                [output, hideBytes, interest, CancellationToken.None])!;
            Assert.Null(interest.LevelScripts.GetProperty(scene.SceneId, 901, "dieCount"));

            // Real monster kill of 45 fires OnEntityDie -> dieCount = 1
            byte[] killBytes = Serialize(new CsSceneKillMonster { Id = 45 });
            await (Task)typeof(GameServer).GetMethod("HandleKillMonsterAsync", Flags)!.Invoke(server,
                [output, killBytes, interest, CancellationToken.None])!;
            Assert.Equal(1, interest.LevelScripts.GetProperty(scene.SceneId, 901, "dieCount")!.ValueIntList[0]);

            // Real interactive destruction of 500 fires OnSpecificEntityDie -> dieCount = 2
            byte[] destroyInterBytes = Serialize(new CsSceneDestroyEntity { SceneName = scene.SceneId, IdList = [500] });
            await (Task)typeof(GameServer).GetMethod("HandleDestroyEntityAsync", Flags)!.Invoke(server,
                [output, destroyInterBytes, interest, CancellationToken.None])!;
            Assert.Equal(2, interest.LevelScripts.GetProperty(scene.SceneId, 901, "dieCount")!.ValueIntList[0]);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void OnScriptEnd_FiresOnStartedOrActiveOnlyEnd_NeverBeforeStartShapeOrOnDeactivate()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var lv003 = levels.GetScene("map01_lv003")!;
        var manager = new LevelScriptManager();

        // Prepared Active Quarry script 10 (InitialStartExecuted == false) must NOT run OnScriptEnd on SetClientActive(false)
        manager.ForceSetState(lv003.SceneId, 10, LevelScriptState.Active, lv003);
        var (changedPreStart, preEndEffects) = manager.EndClientActiveScript(lv003.SceneId, 10, lv003);
        Assert.True(changedPreStart);
        Assert.Empty(preEndEffects.Trace);

        // Once started (InitialStartExecuted == true), EndClientActiveScript runs OnScriptEnd and opens walls 1560/1561
        manager.ForceSetState(lv003.SceneId, 10, LevelScriptState.Active, lv003);
        manager.GetSceneRuntimes(lv003.SceneId)![10].InitialStartExecuted = true;
        var (changedStarted, startedEndEffects) = manager.EndClientActiveScript(lv003.SceneId, 10, lv003);
        Assert.True(changedStarted);
        Assert.False(startedEndEffects.UpdatedInteractiveProperties[1560]["is_enabled"].ValueBoolList[0]);
        Assert.False(startedEndEffects.UpdatedInteractiveProperties[1561]["is_enabled"].ValueBoolList[0]);
        Assert.False(manager.GetSceneRuntimes(lv003.SceneId)![10].InitialStartExecuted);

        // Active-only script without OnScriptStart (map01_lv001/20012) runs OnScriptEnd -> sets isDone=true
        var lv001 = levels.GetScene("map01_lv001")!;
        manager.ForceSetState(lv001.SceneId, 20012, LevelScriptState.Active, lv001);
        var (changedActiveOnly, activeOnlyEffects) = manager.EndClientActiveScript(lv001.SceneId, 20012, lv001);
        Assert.True(changedActiveOnly);
        Assert.True(manager.GetProperty(lv001.SceneId, 20012, "isDone")!.ValueBoolList[0]);
        Assert.Contains(activeOnlyEffects.Trace, t => t.Header == "OnScriptEnd" && t.Status == "matched");

        // DeactivateScripts does not fabricate OnScriptEnd (preserving door 33 in dg001/10001)
        var dg001 = levels.GetScene("map01_dg001")!;
        manager.ForceSetState(dg001.SceneId, 10001, LevelScriptState.Active, dg001);
        manager.GetSceneRuntimes(dg001.SceneId)![10001].InitialStartExecuted = true;
        Assert.Contains(10001, manager.DeactivateScripts(dg001.SceneId, [10001]));
        Assert.Equal(LevelScriptState.Disabled, manager.GetScriptState(dg001.SceneId, 10001));
    }

    [Fact]
    public async Task HandleResetLevelScriptAsync_PersistsStateImmediately_EvenWithoutScriptPropertyUpdates()
    {
        using var server = new GameServer();
        server.InitializeDiagnosticAssets();
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        var scene = levels.GetScene("map01_lv003")!;
        var interest = new SceneInterestManager { Uid = "reset-persist-test" };
        interest.TransitionToScene(scene.SceneId, 1, new(), new());
        interest.InitializeScene(scene, scene.SceneId, 1, new(), new(), resetDead: false);
        interest.LevelScripts.ForceSetState(scene.SceneId, 10, LevelScriptState.Active, scene);

        string root = Path.Combine(Path.GetTempPath(), "alicia-reset-persist-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var output = new MemoryStream();
            byte[] reqBytes = Serialize(new CsSceneResetLevelScript { SceneName = scene.SceneId, ScriptId = 10 });
            await (Task)typeof(GameServer).GetMethod("HandleResetLevelScriptAsync", Flags)!.Invoke(server,
                [output, reqBytes, interest, CancellationToken.None])!;
            var saved = PlayerSaveManager.LoadLevelScripts(interest.Uid);
            Assert.Equal((int)LevelScriptState.Enabled, saved.StatesByScene[scene.SceneId][10]);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void WaitForSeconds_SchedulesGe5s_CancelsOnSceneChangeOrDisable_AndBoundsCycles()
    {
        var scene = new SceneData { SceneId = "wait_scene" };
        var script = new LvLevelScript
        {
            ScriptId = 50,
            EmbeddedActionMap = """
            {"paramBlackboard":{"value":[{"key":"step","value":{"type":3,"valueArray":[{"valueBit64":0}]}}]},
             "dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
              "actionList":[
                {"$type":"WaitForSeconds","_ID":1,"_seconds":{"paramSource":0,"constValue":2.0},"_nextID":2},
                {"$type":"SetInt","_ID":2,"_key":{"path":"self_bb.step"},"_value":{"constValue":1},"_nextID":3},
                {"$type":"WaitForSeconds","_ID":3,"_seconds":{"paramSource":0,"constValue":10.0},"_nextID":4},
                {"$type":"SetInt","_ID":4,"_key":{"path":"self_bb.step"},"_value":{"constValue":2},"_nextID":5},
                {"$type":"ShowEntity","_ID":5,"_target":{"constValue":{"logicId":777}},"_nextID":-1}],
              "getterList":[]}}
            """
        };
        scene.LevelScripts.Add(script);
        scene.RebuildIndexes();

        var manager = new LevelScriptManager();
        long t0 = 1_700_000_000_000L;
        using (new DiagnosticExecution(new DiagnosticStep { UtcTime = DateTimeOffset.FromUnixTimeMilliseconds(t0) }))
        {
            var initial = manager.ActivateScriptsWithRuntime(scene.SceneId, [50], scene);
            // < 5s executed immediately -> step == 1, >= 5s scheduled -> step != 2 yet
            Assert.Equal(1, manager.GetProperty(scene.SceneId, 50, "step")!.ValueIntList[0]);
            Assert.Empty(initial.Effects.ShowEntityIds);
            Assert.Single(manager.Continuations.Snapshot);
            Assert.Equal(t0 + 10_000L, manager.Continuations.Snapshot[0].DueUtcMs);
        }

        // Before due time: nothing drains
        var early = manager.DrainDueContinuations(scene.SceneId, scene, t0 + 9_999L);
        Assert.Empty(early.ShowEntityIds);
        Assert.Single(manager.Continuations.Snapshot);

        // At due time: resumes and completes
        var due = manager.DrainDueContinuations(scene.SceneId, scene, t0 + 10_000L);
        Assert.Contains(777UL, due.ShowEntityIds);
        Assert.Equal(2, manager.GetProperty(scene.SceneId, 50, "step")!.ValueIntList[0]);
        Assert.Empty(manager.Continuations.Snapshot);

        // Cancel on scene transition / deactivation
        using (new DiagnosticExecution(new DiagnosticStep { UtcTime = DateTimeOffset.FromUnixTimeMilliseconds(t0) }))
        {
            manager.ResetScene(scene.SceneId, scene);
            manager.ActivateScriptsWithRuntime(scene.SceneId, [50], scene);
            Assert.Single(manager.Continuations.Snapshot);
            manager.DeactivateScripts(scene.SceneId, [50]);
            Assert.Empty(manager.Continuations.Snapshot);

            manager.ResetScene(scene.SceneId, scene);
            manager.ActivateScriptsWithRuntime(scene.SceneId, [50], scene);
            Assert.Single(manager.Continuations.Snapshot);
            manager.Continuations.CancelOtherScenes("other_scene");
            Assert.Empty(manager.Continuations.Snapshot);
        }

        // Cycle protection across repeated WaitForSeconds >= 5s
        var cycleScript = new LvLevelScript
        {
            ScriptId = 51,
            EmbeddedActionMap = """
            {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
             "actionList":[{"$type":"WaitForSeconds","_ID":1,"_seconds":{"paramSource":0,"constValue":5.0},"_nextID":1}],
             "getterList":[]}}
            """
        };
        var cycleScene = new SceneData { SceneId = "cycle_scene" };
        cycleScene.LevelScripts.Add(cycleScript);
        cycleScene.RebuildIndexes();
        var cycleMgr = new LevelScriptManager();
        using (new DiagnosticExecution(new DiagnosticStep { UtcTime = DateTimeOffset.FromUnixTimeMilliseconds(t0) }))
            cycleMgr.ActivateScriptsWithRuntime(cycleScene.SceneId, [51], cycleScene);
        long clock = t0;
        for (int i = 0; i < 140; i++)
        {
            clock += 5_000L;
            cycleMgr.DrainDueContinuations(cycleScene.SceneId, cycleScene, clock);
        }
        Assert.Empty(cycleMgr.Continuations.Snapshot);
    }

    [Fact]
    public async Task WaitForSeconds_ReplaysDeterministically_InOfflineReplayAsync()
    {
        using var server1 = new GameServer();
        using var server2 = new GameServer();
        foreach (var srv in new[] { server1, server2 })
        {
            srv.InitializeDiagnosticAssets();
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(srv)!;
            var scenesDict = (Dictionary<string, SceneData>)typeof(LevelDataLoader).GetField("_scenes", Flags)!.GetValue(levels)!;
            var targetScene = levels.GetScene("map01_dg001")!;
            targetScene.LevelScripts.Add(new LvLevelScript
            {
                ScriptId = 9999,
                EmbeddedActionMap = """
                {"paramBlackboard":{"value":[{"key":"delayedDone","value":{"type":1,"valueArray":[{"valueBit64":0}]}}]},
                 "dataMap":{"headerList":[{"$type":"OnCustomEvent","_ID":0,"_eventKey":{"constValue":"start_delay"},"_nextID":1}],
                  "actionList":[
                    {"$type":"WaitForSeconds","_ID":1,"_seconds":{"paramSource":0,"constValue":10.0},"_nextID":2},
                    {"$type":"SetBool","_ID":2,"_key":{"path":"self_bb.delayedDone"},"_value":{"constValue":true},"_nextID":-1}],
                  "getterList":[]}}
                """
            });
            targetScene.RebuildIndexes();
            scenesDict[targetScene.SceneId] = targetScene;
        }

        var t0 = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
        var interest = new SceneInterestManager { Uid = "replay-timer", IsAuthenticated = true, PendingTeleportOnSceneLoad = false };
        var t1 = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server1)!;
        var l1 = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server1)!;
        interest.BindMissionCatalog(t1.Missions);
        interest.TransitionToScene("map01_dg001", t1.GetSceneId("map01_dg001"), new(560, 103, 202), new());
        interest.InitializeScene(l1.GetScene("map01_dg001"), "map01_dg001", interest.CurrentSceneId, interest.Position, interest.Rotation, resetDead: false);
        interest.PendingTeleportOnSceneLoad = false;
        interest.LevelScripts.ForceSetState("map01_dg001", 9999, LevelScriptState.Active, l1.GetScene("map01_dg001"));

        var triggerBody = Serialize(new CsSceneLevelScriptEventTrigger
        {
            SceneName = "map01_dg001",
            ScriptId = 9999,
            EventName = "start_delay"
        });
        var pingBody = Serialize(new CsPing { ClientTime = 1 });
        var headTrigger = Serialize(new CsHead { MsgId = (int)CmdId.CsSceneLevelScriptEventTrigger, UpSeqId = 1 });
        var headPing = Serialize(new CsHead { MsgId = (int)CmdId.CsPing, UpSeqId = 2 });

        var manifest = server1.BuildDiagnosticManifest("replay-timer");
        var recording = new DiagnosticRecording
        {
            Manifest = manifest,
            Segments =
            [
                new DiagnosticSegment
                {
                    Initial = interest.CaptureDiagnosticCheckpoint(),
                    Steps =
                    [
                        new DiagnosticStep
                        {
                            Sequence = 1, UtcTime = t0, RandomSeed = 1, Kind = "packet",
                            CommandId = (int)CmdId.CsSceneLevelScriptEventTrigger,
                            HeaderBase64 = Convert.ToBase64String(headTrigger),
                            BodyBase64 = Convert.ToBase64String(triggerBody)
                        },
                        new DiagnosticStep
                        {
                            Sequence = 2, UtcTime = t0.AddSeconds(5), RandomSeed = 2, Kind = "packet",
                            CommandId = (int)CmdId.CsPing,
                            HeaderBase64 = Convert.ToBase64String(headPing),
                            BodyBase64 = Convert.ToBase64String(pingBody)
                        },
                        new DiagnosticStep
                        {
                            Sequence = 3, UtcTime = t0.AddSeconds(11), RandomSeed = 3, Kind = "timer"
                        }
                    ]
                }
            ]
        };

        // Run once to get reference outputs/hashes, then replay a second time to verify exact determinism
        var run1 = await server1.ReplayAsync(recording);
        Assert.Equal(3, run1.ExecutedSteps);
        Assert.DoesNotContain(run1.Actual[1].Trace, t => t.Step.NodeType == "WaitForSeconds" && t.Step.Status == "resumed");
        Assert.Contains(run1.Actual[2].Trace, t => t.Step.NodeType == "WaitForSeconds" && t.Step.Status == "resumed");
        Assert.True(run1.FinalState!.ScriptRuntime["map01_dg001"][9999].Properties["delayedDone"].ValueBoolList[0]);
        Assert.Null(run1.FinalState.PendingScriptContinuations);

        for (int i = 0; i < 3; i++)
        {
            recording.Segments[0].Steps[i].OutgoingFramesBase64.AddRange(run1.Actual[i].OutgoingFramesBase64);
            recording.Segments[0].Steps[i].StateSha256 = run1.Actual[i].StateSha256;
            recording.Segments[0].Steps[i].StateChanges = run1.Actual[i].StateChanges;
            recording.Segments[0].Steps[i].StateChangesTruncated = run1.Actual[i].StateChangesTruncated;
        }
        var run2 = await server2.ReplayAsync(recording);
        Assert.True(run2.Matches, string.Join("\n", run2.Issues));
    }

    [Fact]
    public void SafeGettersAndConditionActions_EvaluateBranchesAndFailClosed()
    {
        var script = new LvLevelScript
        {
            ScriptId = 1,
            EmbeddedActionMap = """
            {"paramBlackboard":{"value":[{"key":"flag","value":{"type":1,"valueArray":[{"valueBit64":1}]}},{"key":"count","value":{"type":3,"valueArray":[{"valueBit64":3}]}}]},
             "dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
              "actionList":[
                {"$type":"CheckInt","_ID":1,"_comparer":2,"_valueA":{"idRef":10},"_valueB":{"constValue":2},"_nextID":2},
                {"$type":"BoolCompare","_ID":2,"_comparer":{"constValue":0},"_valueA":{"idRef":11},"_valueB":{"constValue":true},"_nextID":3},
                {"$type":"IfElseAction","_ID":3,"_condition":{"idRef":12},"_onTrueID":4,"_onFalseID":-1,"_nextID":-1},
                {"$type":"CheckBool","_ID":4,"_comparer":0,"_valueA":{"idRef":13},"_valueB":{"constValue":true},"_nextID":5},
                {"$type":"ShowEntity","_ID":5,"_target":{"constValue":{"logicId":444}},"_nextID":-1}],
              "getterList":[
                {"$type":"IntGetter","_ID":10,"_value":{"path":"self_bb.count"}},
                {"$type":"GetLevelScriptPropertyBool","_ID":11,"_target":{"constValue":{"scriptId":2}},"_path":{"constValue":"otherReady"}},
                {"$type":"GetEntityExist","_ID":12,"_target":{"constValue":{"logicId":100}}},
                {"$type":"FloatNewCompare","_ID":13,"_comparer":{"constValue":3},"_valueA":{"idRef":14},"_valueB":{"constValue":3.0}},
                {"$type":"FloatGetterIntToFloat","_ID":14,"_value":{"path":"self_bb.count"}}]}}
            """
        };

        // Missing context fails closed on cross-script property / entity existence
        var noCtx = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Empty(noCtx.ShowEntityIds);
        Assert.Contains(noCtx.Trace, t => t.Status == "blocked");

        var ctx = new ScriptStateContext
        {
            GetScriptPropertyBool = (sid, key) => sid == 2 && key == "otherReady",
            EntityExists = id => id == 100
        };
        var ok = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart", stateContext: ctx);
        Assert.Contains(444UL, ok.ShowEntityIds);

        // False CheckInt stops traversal cleanly
        var rtFalse = new ScriptRuntimeState();
        LevelScriptGraphExecutor.InitializeBlackboard(script, rtFalse);
        rtFalse.Blackboard["count"].ValueIntList[0] = 1;
        var blocked = LevelScriptGraphExecutor.ExecuteTrigger(script, rtFalse, "OnScriptStart", stateContext: ctx);
        Assert.Empty(blocked.ShowEntityIds);
    }

    private static byte[] Serialize<T>(T value)
    {
        using var ms = new MemoryStream();
        Serializer.Serialize(ms, value);
        return ms.ToArray();
    }
}
