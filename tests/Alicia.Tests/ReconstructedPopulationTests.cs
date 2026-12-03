using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class ReconstructedPopulationTests
{
    [Fact]
    public void ValleyEncounter_WithdrawsStairActorsAfterDialog_AndKeepsThemHiddenOnReload()
    {
        const string mission = "mission_mai_e1m5";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        ulong[] stairActors = [10004, 10006, 10034, 10038];
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, 2, new(360.481f, 26.626f, 26.502f), new());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "_q#1"), tables.Missions);
        interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: false);
        var initial = interest.InitializeScene(scene, scene.SceneId, 2, interest.Position, interest.Rotation, resetDead: false);
        Assert.All(stairActors, id => Assert.Contains(initial.Npcs, n => n.CommonInfo!.Id == id));

        interest.Missions.EvaluateDialogConditions("dlg_e1m5q1", tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing(mission + "_q#2"));
        var (_, leave) = interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: true);
        Assert.NotNull(leave);
        Assert.All(stairActors, id =>
        {
            Assert.Contains(leave.ObjList, actor => actor.ObjId == id);
            Assert.False(interest.IsEntityVisible(id));
            Assert.DoesNotContain(id, interest.ReconstructedEntityDemands.Keys);
        });
        Assert.Contains(10010UL, interest.ReconstructedEntityDemands.Keys);

        var reloaded = new SceneInterestManager();
        reloaded.TransitionToScene(scene.SceneId, 2, interest.Position, interest.Rotation);
        reloaded.Missions.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "_q#2"), tables.Missions);
        reloaded.RefreshPopulation(scene, tables.Population, tables.Missions, stream: false);
        var reentered = reloaded.InitializeScene(scene, scene.SceneId, 2, reloaded.Position, reloaded.Rotation, resetDead: false);
        Assert.DoesNotContain(reentered.Npcs, n => stairActors.Contains(n.CommonInfo!.Id));
        Assert.True(reloaded.Missions.IsQuestProcessing(mission + "_q#2"));
    }

    [Fact]
    public void Katia_IsDemandedDuringMission_WithoutPersistentShow_AndExplicitHideDeathWin()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, 2, new(210, 30, 120), new());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#dd7bea"), tables.Missions);
        string before = System.Text.Json.JsonSerializer.Serialize(interest.Missions.ExportSave());
        interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: false);
        var spawned = interest.InitializeScene(scene, scene.SceneId, 2, interest.Position, interest.Rotation, resetDead: false);
        Assert.Contains(spawned.Npcs, n => n.CommonInfo!.Id == 20008);
        Assert.False(interest.IsEntityRevealed(20008));
        Assert.DoesNotContain(20008UL, interest.ExportWorldSave().RevealedEntities);
        Assert.Contains("reconstructed:mission=mission_mai_e1m6", interest.ReconstructedEntityDemands[20008]);
        interest.HideEntities([20008]);
        interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: true);
        Assert.False(interest.IsEntityVisible(20008));
        interest.MarkEntityKilled(20008);
        interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: true);
        Assert.False(interest.IsEntityVisible(20008));
        Assert.Equal(before, System.Text.Json.JsonSerializer.Serialize(interest.Missions.ExportSave()));
    }

    [Theory]
    [InlineData(256)]
    [InlineData(16)]
    [InlineData(32)]
    public void SharedDemand_HandlesAllEntityKinds_WithdrawsAtMissionEnd_AndRetainsExplicitShow(int kind)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var scene = new SceneData { SceneId = "map01_lv002" };
        LvEntityBase entity = kind switch { 256 => new LvNpc(), 16 => new LvEnemy(), _ => new LvInteractive() };
        entity.LevelLogicId = 999; entity.EntityType = kind; entity.EntityDataIdKey = "original-public-template"; entity.DefaultHide = true;
        if (entity is LvNpc npc) scene.Npcs.Add(npc);
        else if (entity is LvEnemy enemy) scene.Enemies.Add(enemy);
        else scene.Interactives.Add((LvInteractive)entity);
        scene.RebuildIndexes();
        var policy = new ReconstructedPopulation();
        policy.Replacements.Add(new("dlg_e1m6q1", entity.EntityDataIdKey, kind));
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, 2, new(), new());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#dd7bea"), tables.Missions);
        var first = interest.RefreshPopulation(scene, policy, tables.Missions, stream: true);
        Assert.NotNull(first.Enter);
        Assert.True(interest.IsEntityVisible(999));
        Assert.Null(interest.RefreshPopulation(scene, policy, tables.Missions, stream: true).Enter);
        interest.Missions.LoadFromSave(new() { Missions = [new() { MissionId = "mission_mai_e1m6", MissionState = 3 }] }, tables.Missions);
        var ended = interest.RefreshPopulation(scene, policy, tables.Missions, stream: true);
        Assert.Contains(ended.Leave!.ObjList, o => o.ObjId == 999);
        Assert.False(interest.IsEntityVisible(999));
        interest.RevealEntities(scene, [999]);
        interest.RefreshPopulation(scene, policy, tables.Missions, stream: true);
        Assert.True(interest.IsEntityVisible(999)); // Mission end never revokes original script permission.
    }

    [Fact]
    public void AllLoadedMaps_AreResolvedWithoutNpcIdExceptions_AndAmbiguousPlacementsAreSkipped()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var missions = new MissionManager();
        missions.LoadFromSave(new() { Missions = tables.Missions.All.Select(m => new SavedMission
            { MissionId = m.MissionId, MissionState = 2 }).ToList() }, tables.Missions);
        var matches = levels.Scenes.Values.SelectMany(s => tables.Population.Resolve(s, missions, tables.Missions)
            .Select(d => (Scene: s.SceneId, Demand: d))).ToList();
        Assert.Contains(matches, m => m.Scene == "map01_lv002" && m.Demand.Id == 20008);
        Assert.True(matches.Select(m => m.Scene).Distinct().Count() > 1);
        var original = levels.GetScene("map01_lv002")!;
        var ambiguous = new SceneData { SceneId = original.SceneId };
        ambiguous.Npcs.AddRange([original.NpcsById[20008], new() { LevelLogicId = 999,
            EntityType = 256, EntityDataIdKey = original.NpcsById[20008].EntityDataIdKey, DefaultHide = true }]);
        ambiguous.RebuildIndexes();
        var issues = new List<string>();
        Assert.DoesNotContain(tables.Population.Resolve(ambiguous, missions, tables.Missions, issues), d => d.Id is 20008 or 999);
        Assert.Contains(issues, i => i.Contains("matches=2", StringComparison.Ordinal));
        var owned = new SceneData { SceneId = original.SceneId };
        owned.Npcs.Add(new() { LevelLogicId = 888, EntityType = 256,
            EntityDataIdKey = original.NpcsById[20008].EntityDataIdKey, BelongLevelScriptId = 42 });
        owned.RebuildIndexes();
        Assert.Empty(tables.Population.Resolve(owned, missions, tables.Missions));
    }
}
