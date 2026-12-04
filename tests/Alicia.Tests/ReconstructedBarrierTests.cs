using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class ReconstructedBarrierTests
{
    [Fact]
    public void MergedRealAssets_ExcludeOnlyUnownedWalls_KeepKnownStoryOwners()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var excluded = levels.Scenes.Values.SelectMany(s => s.Interactives
            .Where(i => i.ReconstructedBarrierExclusion).Select(i => (s.SceneId, i.LevelLogicId))).ToHashSet();
        Assert.Equal(2, excluded.Count);
        Assert.Contains(("map01_lv001", 70458UL), excluded);
        Assert.Contains(("map01_lv002", 1095UL), excluded);
        Assert.False(levels.GetScene("map01_lv001")!.InteractivesById[1298].ReconstructedBarrierExclusion);
        var scene = levels.GetScene("map01_lv002")!;
        foreach (ulong id in new ulong[] { 1161, 20042, 80004 })
            Assert.False(scene.InteractivesById[id].ReconstructedBarrierExclusion);
        var interest = new SceneInterestManager();
        var start = interest.InitializeScene(scene, scene.SceneId, 2, new(180, 26, 178), new());
        Assert.DoesNotContain(start.Interactives, i => i.CommonInfo!.Id == 1095);
        Assert.Contains(start.Interactives, i => i.CommonInfo!.Id == 80004); // Real quest gate still closes.
        Assert.Equal(ReconstructedBarriers.Reason, interest.GetEntityVisibilityReason(scene.InteractivesById[1095]));
        Assert.True(interest.TryGetInteractiveBool(1095, "is_enabled", out bool enabled) && enabled);
        var save = interest.ExportWorldSave();
        Assert.DoesNotContain(1095UL, save.DeadEntities);
        Assert.DoesNotContain(1095UL, save.RevealedEntities);
        Assert.False(save.HiddenEntitiesByScene?.Values.Any(ids => ids.Contains(1095)) ?? false);
    }

    [Fact]
    public void CampBoundaryLeavesViewAfterCampMissionAndStaysRetiredOnReturn()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var player = new SceneInterestManager();
        var position = new Alicia.Core.Network.Packets.Vector(113.648f, 31.125f, 188.305f);
        player.BindMissionCatalog(tables.Missions);
        player.Missions.LoadFromSave(new()
        {
            Missions = [new() { MissionId = StoryScenePhases.CampMission, MissionState = 2 }]
        }, tables.Missions);
        var before = player.InitializeScene(scene, scene.SceneId, 2, position, new());
        Assert.Contains(before.Interactives, i => i.CommonInfo!.Id == 20042);

        player.Missions.LoadFromSave(new()
        {
            Missions = [new() { MissionId = StoryScenePhases.CampMission, MissionState = 3 }]
        }, tables.Missions);
        var sweep = player.UpdatePosition(scene, position, new());
        Assert.Contains(sweep.LeaveView!.ObjList, item => item.ObjId == 20042);
        Assert.False(player.IsRetiredStoryEntity(scene.InteractivesById[20041]));
        Assert.False(player.IsRetiredStoryEntity(scene.InteractivesById[81]));
        Assert.Null(player.RevealEntities(scene, [20042]));
        var returned = player.InitializeScene(scene, scene.SceneId, 2, position, new());
        Assert.DoesNotContain(returned.Interactives, i => i.CommonInfo!.Id == 20042);
    }

    [Fact]
    public void Policy_IsSceneIndependent_AndEveryKnownOwnerOrUnknownExternalGraphWins()
    {
        var scene = Synthetic("any-future-map", 987654);
        Assert.Equal([987654UL], ReconstructedBarriers.Apply(scene));
        Assert.True(scene.InteractivesById[987654].ReconstructedBarrierExclusion);
        scene.LevelScripts.Add(new() { ScriptId = 42, EmbeddedActionMap = """
            {"dataMap":{"headerList":[],"actionList":[{"$type":"SetTargetPropertyBool","_target":{"constValue":{"logicId":987654}}}]}}
            """ });
        Assert.Empty(ReconstructedBarriers.Apply(scene));
        Assert.False(scene.InteractivesById[987654].ReconstructedBarrierExclusion);
        scene.LevelScripts.Clear();
        scene.LevelScripts.Add(new() { ScriptId = 42, EmbeddedActionMap = """
            {"paramBlackboard":{"value":[{"key":"walls","value":{"type":13,"valueArray":[{"valueBit64":987654}]}}]}}
            """ });
        Assert.Empty(ReconstructedBarriers.Apply(scene));
        scene.LevelScripts.Clear();
        scene.LevelScripts.Add(new() { ScriptId = 42, RefActionMapPath = "unavailable" });
        Assert.Empty(ReconstructedBarriers.Apply(scene));
        scene.LevelScripts.Clear();
        scene.LevelScripts.Add(new() { ScriptId = 42, EmbeddedActionMap = "{" });
        Assert.Empty(ReconstructedBarriers.Apply(scene));
        scene.LevelScripts.Clear();
        scene.InteractivesById[987654].BelongLevelScriptId = 42;
        Assert.Empty(ReconstructedBarriers.Apply(scene));
        scene.InteractivesById[987654].BelongLevelScriptId = 0;
        scene.Interactives.RemoveAll(i => i.EntityDataIdKey == "int_barrierwall_questlocknetwork");
        Assert.Empty(ReconstructedBarriers.Apply(scene));
    }

    [Fact]
    public void AoiAndCheckpointReconciliation_RemoveFallbackWall_OriginalShowResetHideDeathKeepPriority()
    {
        var scene = Synthetic("future-map", 123456);
        var interest = new SceneInterestManager();
        interest.InitializeScene(scene, scene.SceneId, 77, new(), new());
        Assert.True(interest.IsEntityVisible(123456)); // Checkpoint from old engine.
        ReconstructedBarriers.Apply(scene);
        var refreshed = interest.UpdatePosition(scene, new(), new()); // Stationary does not suppress correction.
        Assert.Contains(refreshed.LeaveView!.ObjList, o => o.ObjId == 123456);
        Assert.False(interest.IsEntityDead(123456));
        Assert.Null(interest.UpdatePosition(scene, new(), new()).EnterView);
        Assert.NotNull(interest.RevealEntities(scene, [123456])); // Explicit original Show beats fallback.
        Assert.Null(interest.UpdatePosition(scene, new(), new()).LeaveView);
        interest.HideEntities([123456]);
        Assert.Null(interest.UpdatePosition(scene, new(4, 0, 0), new()).EnterView);
        interest.MarkEntityKilled(123456);
        Assert.Null(interest.RevealEntities(scene, [123456]));
        interest.ResetSceneEntity(scene, 123456);
        Assert.NotNull(interest.RevealEntities(scene, [123456]));

        var (tables, _) = WorldProgressionTests.LoadAssets();
        var restored = new SceneInterestManager();
        restored.RestoreDiagnosticCheckpoint("isolated-test", interest.CaptureDiagnosticCheckpoint(), tables);
        Assert.True(restored.IsEntityVisible(123456));
        Assert.Null(restored.UpdatePosition(scene, new(), new()).LeaveView); // Explicit grant survives reload.
        var other = Synthetic("another-map", 123456);
        other.Interactives.RemoveAll(i => i.EntityDataIdKey == "int_barrierwall_questlocknetwork");
        ReconstructedBarriers.Apply(other);
        restored.TransitionToScene(other.SceneId, 78, new(), new());
        var start = restored.InitializeScene(other, other.SceneId, 78, new(), new(), resetDead: false);
        Assert.Contains(start.Interactives, i => i.CommonInfo!.Id == 123456);
    }

    private static SceneData Synthetic(string name, ulong id)
    {
        var scene = new SceneData { SceneId = name };
        scene.Interactives.Add(new() { LevelLogicId = id, EntityType = 32,
            EntityDataIdKey = "int_barrierwall_adv_w20m_h15m", Properties = [new()
            { Key = "is_enabled", Value = new() { Type = 1, ValueArray = [new() { ValueBit64 = 1 }] } }] });
        scene.Interactives.Add(new() { LevelLogicId = 456789, EntityType = 32,
            EntityDataIdKey = "int_barrierwall_questlocknetwork" });
        scene.RebuildIndexes();
        return scene;
    }
}
