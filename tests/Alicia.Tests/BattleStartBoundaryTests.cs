using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class BattleStartBoundaryTests
{
    private static readonly Vector Before = new(479.349f, 123.31f, 317.375f);
    private static readonly Vector Inside = new(485.32f, 118.7875f, 295.29f);
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void OriginalEncounter_PreparesInActiveArea_AndStartsOnlyOnceInsideStartArea()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene("map01_lv003")!;
        var manager = new LevelScriptManager { StateContext = new()
        { PlayerPosition = () => Before, QuestState = id => id == "mission_mai_e2m1_q#15" ? 2 : 0 } };
        var prepared = manager.ActivateProximateScriptsWithRuntime(scene.SceneId, Before, scene, _ => true);
        Assert.Contains(10, prepared.Activated);
        Assert.False(prepared.Effects.UpdatedInteractiveProperties.ContainsKey(1560));
        Assert.DoesNotContain(1557UL, prepared.Effects.ShowEntityIds);
        Assert.False(manager.GetSceneRuntimes(scene.SceneId)![10].InitialStartExecuted);
        var resume = manager.EnsureActiveScriptGraphsInitialized(scene.SceneId, scene);
        Assert.False(resume.UpdatedInteractiveProperties.ContainsKey(1560));
        var started = manager.ActivateProximateScriptsWithRuntime(scene.SceneId, Inside, scene, _ => true);
        Assert.DoesNotContain(10, started.Activated); // Already Active; this is the separate Start boundary.
        Assert.True(started.Effects.UpdatedInteractiveProperties[1560]["is_enabled"].ValueBoolList[0]);
        Assert.True(started.Effects.UpdatedInteractiveProperties[1561]["is_enabled"].ValueBoolList[0]);
        // Original ShowEntity waits for a client callback; do not fabricate its completion.
        Assert.Contains(started.Effects.Trace, t => t.ScriptId == 10 && t.NodeId == 7 && t.Status == "deferred" && t.Message.Contains("callback", StringComparison.Ordinal));
        Assert.DoesNotContain(started.Effects.Trace, t => t.ScriptId == 10 && t.Status is "blocked" or "error");
        Assert.DoesNotContain(1557UL, started.Effects.ShowEntityIds);
        Assert.Contains(started.Effects.Trace, t => t.ScriptId == 10 && t.NodeType == "PlayCutsceneAction" && t.Status == "deferred");
        Assert.False(manager.GetProperty(scene.SceneId, 10, "timelineComplete")!.ValueBoolList[0]);
        Assert.DoesNotContain(manager.ActivateProximateScriptsWithRuntime(scene.SceneId, Inside, scene, _ => true).Effects.Trace,
            t => t.ScriptId == 10 && t.Header == "OnScriptStart");
    }

    [Fact]
    public async Task ExactClientActivation_DoesNotCloseTheEntranceBeforeNativeCutsceneStart()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var interest = Prepare(tables, levels);
        string root = Path.Combine(Path.GetTempPath(), "alicia-battle-start-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var output = new MemoryStream();
            // Report8cea16ef event54 command107: owner10 Active=true.
            await (Task)typeof(GameServer).GetMethod("HandleSetLevelScriptActiveAsync", Flags)!.Invoke(server,
                [output, Convert.FromBase64String("CgttYXAwMV9sdjAwMxAKGAE="), interest, CancellationToken.None])!;
            byte[] frames = output.ToArray();
            Assert.Equal(37, Read<CsHead>(frames[3..(3 + frames[0])]).MsgId);
            Assert.False(interest.GetInteractiveProperties(1560)!["is_enabled"].ValueBoolList[0]);
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e2m1_q#15"));
            Assert.False(interest.LevelScripts.GetProperty("map01_lv003", 10, "timelineComplete")!.ValueBoolList[0]);
            Assert.Equal(Before.Z, interest.Position.Z);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("before", 2)]
    [InlineData("inside", 0)]
    [InlineData("progressed", 2)] // Seen timeline, but still outside and not Started: retry entrance must open.
    [InlineData("started", 0)]
    [InlineData("other-owner", 0)]
    public void PrematureSavedBarrier_UsesSourceDefaultsOnlyBeforeUnstartedEncounter(string variant, int expected)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var interest = Prepare(tables, levels);
        var scene = levels.GetScene("map01_lv003")!;
        var runtime = interest.LevelScripts.GetSceneRuntimes(scene.SceneId)![10];
        interest.UpdateInteractiveProperties(1560, new Dictionary<string, DynamicParameter> { ["is_enabled"] = Bool(true) });
        interest.UpdateInteractiveProperties(1561, new Dictionary<string, DynamicParameter> { ["is_enabled"] = Bool(true) });
        if (variant == "inside") interest.Position = Inside;
        if (variant == "progressed")
        {
            runtime.State = LevelScriptState.Active;
            interest.LevelScripts.UpdateProperties(scene.SceneId, 10, new() { ["timelineComplete"] = Bool(true) }, scene);
        }
        if (variant == "started") runtime.InitialStartExecuted = true;
        if (variant == "other-owner")
        {
            scene.LevelScripts.Add(new() { ScriptId = 999999, EmbeddedActionMap = """
                {"dataMap":{"headerList":[],"actionList":[{"_ID":0,"$type":"ShowEntity","_target":{"constValue":{"logicId":1560}}},
                {"_ID":1,"$type":"ShowEntity","_target":{"constValue":{"logicId":1561}}}]}}
                """ });
        }
        string missions = JsonSerializer.Serialize(interest.Missions.ExportSave());
        Assert.Equal(expected, PreStartBattleBarriers.Restore(scene, interest).Count);
        Assert.Equal(expected == 0, interest.GetInteractiveProperties(1560)!["is_enabled"].ValueBoolList[0]);
        Assert.Equal(missions, JsonSerializer.Serialize(interest.Missions.ExportSave()));
        Assert.Empty(PreStartBattleBarriers.Restore(scene, interest));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void NormalScenePreparation_RepairsOldOverrideAndPersistsIt_WithoutCompletingTheTimeline(bool seenTimeline, bool preparedActive)
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var interest = Prepare(tables, levels);
        interest.LevelScripts.ForceSetState("map01_lv003", 10, seenTimeline && !preparedActive ? LevelScriptState.Enabled : LevelScriptState.Active, levels.GetScene("map01_lv003"));
        // Fresh71fd3004 login25: Active3, outside StartShape, but no actual Start.
        if (preparedActive) interest.Position = new(478.66278f, 123.43754f, 318.93466f);
        float originalZ = interest.Position.Z;
        if (seenTimeline)
        {
            interest.LevelScripts.UpdateProperties("map01_lv003", 10, new() { ["timelineComplete"] = Bool(true) }, levels.GetScene("map01_lv003"));
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e2m1", "mission_mai_e2m1_q#16"), tables.Missions);
        }
        interest.UpdateInteractiveProperties(1560, new Dictionary<string, DynamicParameter> { ["is_enabled"] = Bool(true) });
        interest.UpdateInteractiveProperties(1561, new Dictionary<string, DynamicParameter> { ["is_enabled"] = Bool(true) });
        string root = Path.Combine(Path.GetTempPath(), "alicia-battle-reload-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            typeof(GameServer).GetMethod("PrepareSceneForActiveQuests", Flags)!.Invoke(server,
                ["map01_lv003", levels.GetScene("map01_lv003"), interest]);
            var world = PlayerSaveManager.LoadWorld(interest.Uid, out _);
            Assert.False(world.InteractivePropertiesByScene["map01_lv003"][1560]["is_enabled"].ValueBoolList[0]);
            Assert.True(interest.Missions.IsQuestProcessing(seenTimeline ? "mission_mai_e2m1_q#16" : "mission_mai_e2m1_q#15"));
            Assert.Equal(seenTimeline, interest.LevelScripts.GetProperty("map01_lv003", 10, "timelineComplete")!.ValueBoolList[0]);
            Assert.Equal(originalZ, interest.Position.Z);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static SceneInterestManager Prepare(TableAssetsLoader tables, LevelDataLoader levels)
    {
        var interest = new SceneInterestManager { Uid = "battle-start" };
        interest.BindMissionCatalog(tables.Missions);
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e2m1", "mission_mai_e2m1_q#15"), tables.Missions);
        interest.TransitionToScene("map01_lv003", 3, Before, new());
        var scene = levels.GetScene("map01_lv003")!;
        interest.InitializeScene(scene, scene.SceneId, 3, Before, new(), false);
        interest.LevelScripts.SyncScene(scene.SceneId, scene);
        return interest;
    }

    [Fact]
    public async Task ActualSquadDefeat_OpensOriginalWallsBeforeRevival_WithoutKillingBossOrCompletingQuest()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var interest = Prepare(tables, levels);
        interest.OwnedChars.AddRange(["chr_0004_pelica", "chr_0005_chen"]);
        interest.OwnedChars.Add(tables.Characters.Keys.First(id => !interest.OwnedChars.Contains(id)));
        interest.TeamChars.AddRange(["chr_0004_pelica", "chr_0005_chen"]);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.Teams[0].CharTeam = [1, 2, 3];
        for (ulong id = 1; id <= 4; id++) interest.CharStates[id] = (100, 0, false);
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e2m1", "mission_mai_e2m1_q#16"), tables.Missions);
        interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].State = LevelScriptState.Active;
        var runtime = interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10];
        LevelScriptGraphExecutor.InitializeBlackboard(levels.GetScene(interest.CurrentScene)!.ScriptsById[10], runtime);
        runtime.InitialStartExecuted = true;
        interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].Properties["timelineComplete"] = Bool(true);
        foreach (ulong id in new ulong[] { 1560, 1561 }) interest.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter>() { ["is_enabled"] = Bool(true) });
        string root = Path.Combine(Path.GetTempPath(), "alicia-squad-defeat-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            for (ulong id = 1; id <= 3; id++)
            {
                using var input = new MemoryStream(); Serializer.Serialize(input, new CsSceneKillChar { Id = id });
                using var output = new MemoryStream();
                await (Task)typeof(GameServer).GetMethod("HandleKillCharAsync", Flags)!.Invoke(server,
                    [output, input.ToArray(), interest, CancellationToken.None])!;
                Assert.Equal(id != 3, interest.GetInteractiveProperties(1560)!["is_enabled"].ValueBoolList[0]);
                Assert.Equal(id != 3, interest.GetInteractiveProperties(1561)!["is_enabled"].ValueBoolList[0]);
            }
            Assert.False(interest.CharStates[4].IsDead); // Reserve operator is not part of squad predicate.
            Assert.False(interest.IsEntityDead(1557));
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e2m1_q#16"));
            Assert.False(interest.LevelScripts.GetProperty(interest.CurrentScene, 10, "fightComplete")!.ValueBoolList[0]);
            using var revival = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleRevivalAsync", Flags)!.Invoke(server,
                [revival, new CsHead { UpSeqId = 77 }, interest, CancellationToken.None])!;
            Assert.False(interest.GetInteractiveProperties(1560)!["is_enabled"].ValueBoolList[0]);
            Assert.False(interest.CharStates[1].IsDead);
            Assert.False(PlayerSaveManager.LoadWorld(interest.Uid, out _).InteractivePropertiesByScene[interest.CurrentScene][1560]["is_enabled"].ValueBoolList[0]);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("retry", 2)]
    [InlineData("prepared-active", 2)]
    [InlineData("active", 0)]
    [InlineData("started", 0)]
    [InlineData("inside", 0)]
    [InlineData("no-defeat-source", 0)]
    [InlineData("other-closing-header", 0)]
    public void LegacyRetry_WallsOpenOnlyForEnabledOutsideUnstartedSourceDefeatCleanup(string variant, int expected)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var interest = Prepare(tables, levels);
        var scene = levels.GetScene(interest.CurrentScene)!;
        interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].Properties["timelineComplete"] = Bool(true);
        interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].State = variant is "active" or "prepared-active" ? LevelScriptState.Active : LevelScriptState.Enabled;
        if (variant is "started" or "active") interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].InitialStartExecuted = true;
        if (variant == "inside") interest.Position = Inside;
        if (variant is "no-defeat-source" or "other-closing-header")
        {
            var graph = System.Text.Json.Nodes.JsonNode.Parse(scene.ScriptsById[10].EmbeddedActionMap!)!;
            if (variant == "no-defeat-source")
                foreach (var getter in graph["dataMap"]!["getterList"]!.AsArray())
                    if (getter!["_ID"]!.GetValue<int>() == 25) getter["$type"] = "Beyond.Gameplay.Actions.BoolGetter, Gameplay.Beyond";
            if (variant == "other-closing-header")
                graph["dataMap"]!["headerList"]!.AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("{\"$type\":\"Beyond.Gameplay.Actions.ScriptEvent.OnCustomEvent, Gameplay.Beyond\",\"_ID\":999,\"_nextID\":5}"));
            scene.ScriptsById[10].EmbeddedActionMap = graph.ToJsonString();
        }
        foreach (ulong id in new ulong[] { 1560, 1561 }) interest.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter>() { ["is_enabled"] = Bool(true) });
        Assert.Equal(expected, PreStartBattleBarriers.Restore(scene, interest).Count);
        Assert.True(interest.LevelScripts.GetProperty(interest.CurrentScene, 10, "timelineComplete")!.ValueBoolList[0]);
        Assert.Empty(PreStartBattleBarriers.Restore(scene, interest));
    }
    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    [Fact]
    public void UnknownSquadState_DoesNotAuthorizeDefeatOpening()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var interest = Prepare(tables, levels);
        var scene = levels.GetScene(interest.CurrentScene)!;
        interest.LevelScripts.GetSceneRuntimes(interest.CurrentScene)![10].State = LevelScriptState.Active;
        interest.CharStates.Clear();
        Assert.Null(interest.LevelScripts.StateContext!.SquadAllDead!());
        var effects = interest.LevelScripts.ExecuteOnActiveScripts(interest.CurrentScene, scene, "OnAnyEntityDie", entityId: 1, isMonster: false);
        Assert.False(effects.UpdatedInteractiveProperties.ContainsKey(1560));
        Assert.Contains(effects.Trace, t => t.ScriptId == 10 && t.Status == "blocked" && t.Message.Contains("squad", StringComparison.Ordinal));
    }
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));

    [Fact]
    public void CharacterDeath_AndLevelActorWithSameNumericId_AreDifferentEntityReferences()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets(); var script = levels.GetScene("map01_lv003")!.ScriptsById[10];
        var graph = System.Text.Json.Nodes.JsonNode.Parse(script.EmbeddedActionMap!)!;
        foreach (var getter in graph["dataMap"]!["getterList"]!.AsArray())
            if (getter!["_ID"]!.GetValue<int>() == 20) getter["_valueB"]!["constValue"]!["logicId"] = 1;
        script.EmbeddedActionMap = graph.ToJsonString();
        var state = new ScriptStateContext { SquadAllDead = () => false };
        var character = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnAnyEntityDie", entityId: 1,
            isMonster: false, stateContext: state, isCharacterDeath: true);
        Assert.False(character.UpdatedInteractiveProperties.ContainsKey(1560));
        var monster = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnAnyEntityDie", entityId: 1,
            isMonster: true, stateContext: state);
        Assert.False(monster.UpdatedInteractiveProperties[1560]["is_enabled"].ValueBoolList[0]);
    }
}
