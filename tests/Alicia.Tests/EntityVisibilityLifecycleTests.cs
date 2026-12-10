using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class EntityVisibilityLifecycleTests
{
    [Fact]
    public void TravelPoleActors_AreAvailableAcrossTheCurrentSceneBeforeAnyMovement()
    {
        const string map = "map01_lv001";
        var scene = new SceneData { SceneId = map };
        var player = new SceneInterestManager();
        var start = new Vector(155.12f, 113.89f, 313.52f);
        player.Inventory.FactoryNodes.AddRange([
            Node(301, map, "int_fac_travel_pole_1", 155.12f, 313.52f),
            Node(299, map, "int_fac_travel_pole_1", 321.12f, 390.52f),
            Node(302, map, "int_fac_travel_pole_2", 351.12f, 390.52f),
            Node(303, map, "int_fac_powerpole_large", 321.12f, 390.52f),
            Node(304, "map01_lv003", "int_fac_travel_pole_1", 155.12f, 313.52f)
        ]);

        var initial = player.InitializeScene(scene, map, 21, start, new());
        Assert.Equal(new ulong[] { 1000299, 1000301, 1000302 },
            initial.Interactives.Select(actor => actor.OriginId).Order());
        var update = player.UpdatePosition(scene, new Vector(321.12f, 115.21f, 390.52f), null);
        Assert.DoesNotContain(update.LeaveView?.ObjList ?? [], actor => actor.ObjId is 1000299 or 1000301 or 1000302);
        Assert.Equal(1000303UL, Assert.Single(update.EnterView!.Detail!.InteractiveList).OriginId);

        static SavedFactoryNode Node(uint id, string map, string template, float x, float z) => new()
        {
            NodeId = id, SceneName = map, InteractiveObjectId = 1_000_000UL + id,
            InteractiveTemplateId = template, WorldPosition = new() { X = x, Y = 115, Z = z }
        };
    }

    [Theory]
    [InlineData("ShowEntityList")]
    [InlineData("HideEntityList")]
    public void EntityLists_ReadConstantsAndBlackboard_RejectMalformedWithoutPartialEffects(string type)
    {
        var runtime = new ScriptRuntimeState();
        runtime.EntityLists["targets"] = [99, 100];
        var targets = new[] { "{\"paramSource\":0,\"constValue\":[{\"logicId\":99},{\"logicId\":100}]}",
            "{\"paramSource\":1,\"path\":\"targets\"}", "{\"paramSource\":4,\"path\":\"self_bb.targets\"}" };
        foreach (string target in targets)
        {
            var result = Execute(target);
            Assert.Equal(new ulong[] { 99, 100 }, type == "ShowEntityList" ? result.ShowEntityIds : result.HideEntityIds);
            Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error");
        }
        var invalid = Execute("{\"paramSource\":0,\"constValue\":[{\"logicId\":99},{}]}");
        Assert.Empty(invalid.ShowEntityIds); Assert.Empty(invalid.HideEntityIds);
        Assert.Contains(invalid.Trace, t => t.Status is "blocked" or "error");
        var missing = Execute("{\"paramSource\":4,\"path\":\"self_bb.missing\"}");
        Assert.Contains(missing.Trace, t => t.Status is "blocked" or "error");

        ScriptExecutionOutput Execute(string target) => LevelScriptGraphExecutor.ExecuteTrigger(new()
        {
            ScriptId = 1, EmbeddedActionMap = "{\"dataMap\":{\"headerList\":[{\"$type\":\"OnScriptStart\",\"_ID\":0,\"_nextID\":1}]," +
                "\"actionList\":[{\"$type\":\"" + type + "\",\"_ID\":1,\"_nextID\":-1,\"_targetList\":" + target + "}],\"getterList\":[]}}"
        }, runtime, "OnScriptStart");
    }

    [Fact]
    public void OriginalConstantHideList_IsExecutedWithoutChangingItsAuthoredIds()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var original = levels.GetScene("map01_dg005")!.ScriptsById[1];
        using var json = JsonDocument.Parse(original.EmbeddedActionMap!);
        var action = json.RootElement.GetProperty("dataMap").GetProperty("actionList").EnumerateArray()
            .Single(a => a.GetProperty("$type").GetString()!.Contains(".HideEntityList,", StringComparison.Ordinal));
        var script = new LvLevelScript { ScriptId = 1, EmbeddedActionMap =
            "{\"dataMap\":{\"headerList\":[{\"$type\":\"OnScriptStart\",\"_ID\":0,\"_nextID\":5}],\"actionList\":[" +
            action.GetRawText() + "],\"getterList\":[]}}" };
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptStart");
        Assert.Equal(507UL, Assert.Single(result.HideEntityIds));
        Assert.Empty(result.ShowEntityIds);
    }

    [Fact]
    public void CreditsWaveList_AcceptsAuthoredSceneLiteralOnlyInThatScene()
    {
        const string sceneName = "map01_dg009";
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var original = levels.GetScene(sceneName)!.ScriptsById[50000];
        using var graph = JsonDocument.Parse(original.EmbeddedActionMap!);
        var originalWave = graph.RootElement.GetProperty("dataMap").GetProperty("actionList").EnumerateArray()
            .Single(a => a.GetProperty("_ID").GetInt32() == 25);
        var wave = JsonNode.Parse(originalWave.GetRawText())!.AsObject();
        wave["_nextID"] = -1;
        var script = new LvLevelScript
        {
            ScriptId = original.ScriptId,
            EmbeddedActionMap = $$$"""
            {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":25}],
              "actionList":[{{{wave.ToJsonString()}}}]}}
            """
        };
        var runtime = new ScriptRuntimeState();
        runtime.EntityLists["enemyListw2"] = [50003, 50004];
        var local = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart", sceneName: sceneName);
        Assert.Equal(new ulong[] { 50003, 50004 }, local.ShowEntityIds);
        Assert.DoesNotContain(local.Trace, t => t.Status is "blocked" or "error");

        var remote = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnScriptStart", sceneName: "map01_dg010");
        Assert.Empty(remote.ShowEntityIds);
        Assert.Contains(remote.Trace, t => t.Status == "blocked");
    }

    [Fact]
    public void GraphVisibility_LastActionWins_AndAnotherScriptCannotPermanentlySuppressShow()
    {
        var script = new LvLevelScript { ScriptId = 42, EmbeddedActionMap = """
        {"dataMap":{"headerList":[
          {"$type":"OnCustomEvent","_ID":0,"_eventKey":{"constValue":"show"},"_nextID":1},
          {"$type":"OnCustomEvent","_ID":2,"_eventKey":{"constValue":"hide"},"_nextID":3},
          {"$type":"OnCustomEvent","_ID":4,"_eventKey":{"constValue":"show-hide"},"_nextID":5},
          {"$type":"OnCustomEvent","_ID":7,"_eventKey":{"constValue":"hide-show"},"_nextID":8}],
        "actionList":[
          {"$type":"ShowEntity","_ID":1,"_target":{"constValue":{"logicId":99}},"_nextID":-1},
          {"$type":"HideEntity","_ID":3,"_target":{"constValue":{"logicId":99}},"_nextID":-1},
          {"$type":"ShowEntity","_ID":5,"_target":{"constValue":{"logicId":99}},"_nextID":6},
          {"$type":"HideEntity","_ID":6,"_target":{"constValue":{"logicId":99}},"_nextID":-1},
          {"$type":"HideEntity","_ID":8,"_target":{"constValue":{"logicId":99}},"_nextID":9},
          {"$type":"ShowEntity","_ID":9,"_target":{"constValue":{"logicId":99}},"_nextID":-1}],"getterList":[]}}
        """ };
        var runtime = new ScriptRuntimeState();
        var scene = Scene();
        var interest = new SceneInterestManager();
        interest.InitializeScene(scene, "test", 1, new(), new());
        Run("show", true);
        Run("show-hide", false);
        Run("show", true);
        interest.HideEntities([99]); // A different script / client-owned stage hides it.
        Run("show", true); // Stale per-script SpawnedEntityIds must not suppress intent.
        Run("hide-show", true);
        Run("hide", false);

        void Run(string name, bool visible)
        {
            var effects = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnCustomEvent", eventName: name);
            Assert.False(effects.ShowEntityIds.Overlaps(effects.HideEntityIds));
            Assert.Contains(99UL, visible ? effects.ShowEntityIds : effects.HideEntityIds);
            Assert.Equal(42, effects.VisibilityOrigins[99].ScriptId);
            Assert.Equal("OnCustomEvent", effects.VisibilityOrigins[99].Header);
            interest.HideEntities(effects.HideEntityIds);
            interest.RevealEntities(scene, effects.ShowEntityIds);
            Assert.Equal(visible, interest.IsEntityVisible(99));
        }
    }

    [Theory]
    [InlineData(100UL)] // Default-visible NPC.
    [InlineData(101UL)] // Enemy.
    [InlineData(102UL)] // Interactive.
    public void HiddenEntity_RemainsHiddenThroughAoiSceneTravelAndSave_UntilExplicitShow(ulong id)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var scene = Scene();
        var interest = new SceneInterestManager();
        interest.InitializeScene(scene, "test", 1, new(), new());
        Assert.True(interest.IsEntityVisible(id));
        Assert.NotNull(interest.HideEntities([id]));
        interest.UpdatePosition(scene, new(500, 0, 0), null);
        interest.UpdatePosition(scene, new(), null);
        Assert.False(interest.IsEntityVisible(id));
        interest.TransitionToScene("other", 2, new(), new());
        interest.InitializeScene(scene, "other", 2, new(), new());
        Assert.True(interest.IsEntityVisible(id)); // Same numeric ID in another scene is independent.
        interest.TransitionToScene("test", 1, new(), new());
        interest.InitializeScene(scene, "test", 1, new(), new());
        Assert.False(interest.IsEntityVisible(id));

        var world = JsonSerializer.Deserialize<WorldSaveState>(JsonSerializer.Serialize(interest.ExportWorldSave()))!;
        var restored = new SceneInterestManager();
        restored.LoadSaves("test", world, new(), new(), new(), tables);
        restored.InitializeScene(scene, "test", 1, new(), new(), resetDead: false);
        Assert.False(restored.IsEntityVisible(id));
        Assert.False(restored.IsEntityDead(id)); // Hiding is not killing.
        Assert.NotNull(restored.RevealEntities(scene, [id]));
        Assert.True(restored.IsEntityVisible(id));
        Assert.Null(restored.ExportWorldSave().HiddenEntitiesByScene);
        Assert.Null(restored.RevealEntities(scene, [id])); // No duplicate spawn.
        restored.MarkEntityKilled(id);
        Assert.Null(restored.RevealEntities(scene, [id])); // Show cannot resurrect an actual kill.
    }

    [Fact]
    public void ScenePreparation_AppliesRehydratedStartupHideBeforeAoiStreaming()
    {
        using var server = new GameServer();
        var scene = Scene();
        scene.LevelScripts.Add(new() { ScriptId = 42, EmbeddedActionMap = """
        {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],
        "actionList":[{"$type":"HideEntity","_ID":1,"_target":{"constValue":{"logicId":100}},"_nextID":-1}],"getterList":[]}}
        """ });
        scene.RebuildIndexes();
        var interest = new SceneInterestManager();
        interest.TransitionToScene("test", 1, new(), new());
        interest.LevelScripts.LoadFromSave(new() { StatesByScene = { ["test"] = new() { [42] = 3 } } });
        typeof(GameServer).GetMethod("PrepareSceneForActiveQuests", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(server, ["test", scene, interest]);
        interest.InitializeScene(scene, "test", 1, new(), new(), resetDead: false);
        Assert.False(interest.IsEntityVisible(100));
        Assert.Equal("explicitly-hidden", interest.GetEntityVisibilityReason(scene.NpcsById[100]));
        Assert.Equal("default-hidden-awaiting-show", interest.GetEntityVisibilityReason(scene.NpcsById[99]));
    }

    [Fact]
    public async Task ProductionHideOutsideAoi_PersistsEvenWithoutLeavePacket()
    {
        using var server = new GameServer();
        var (tables, _) = WorldProgressionTests.LoadAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-visibility-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "visibility-test" };
            interest.EnsureCharProfilesAndTeams(tables);
            interest.TransitionToScene("test", 1, new(500, 0, 0), new());
            var effects = new ScriptExecutionOutput(); effects.HideEntity(100);
            using var output = new MemoryStream();
            await server.Story.ApplyScriptEffectsAsync(server.CreateContext(output, interest, CancellationToken.None), "test", [], effects);
            Assert.Empty(output.ToArray());
            Assert.Contains(100UL, PlayerSaveManager.LoadWorld(interest.Uid, out _).HiddenEntitiesByScene!["test"]);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void TerminalWaitForCallbackHide_DefersToClientWithoutBlocking()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv005")!.ScriptsById[40003];
        var result = LevelScriptGraphExecutor.ExecuteTrigger(script, new ScriptRuntimeState(), "OnQuestStateChanged",
            stateEvent: new ScriptStateEvent("OnQuestStateChanged", "mission_mai_e2m3_q8", 3), sceneName: "map01_lv005");
        Assert.DoesNotContain(result.Trace, t => t.Status is "blocked" or "error");
        Assert.Contains(result.Trace, t => t is { NodeId: 29, NodeType: "HideEntity", Status: "deferred" });
        Assert.Empty(result.HideEntityIds);
    }

    private static SceneData Scene()
    {
        var scene = new SceneData { SceneId = "test" };
        scene.Npcs.AddRange([new() { LevelLogicId = 99, EntityType = 256, DefaultHide = true },
            new() { LevelLogicId = 100, EntityType = 256 }]);
        scene.Enemies.Add(new() { LevelLogicId = 101, EntityType = 4 });
        scene.Interactives.Add(new() { LevelLogicId = 102, EntityType = 32 });
        scene.RebuildIndexes();
        return scene;
    }
}
