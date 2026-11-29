using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class SideMissionAvailabilityTests
{
    [Fact]
    public void Rift_AcceptsOnlyAfterAuthoredArea_PreservesStoryTracking_AndRequiresActualGuideCompletion()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var catalog = tables.Missions;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m10", "mission_mai_e1m10_q#30"), catalog);
        var role = new RoleBaseInfo { SceneName = "map01_lv001" };
        Assert.False(manager.ReconcileAutomaticSideMissions(catalog, role).HasAnyChange);
        Assert.Null(manager.AcceptMission("mission_gpl_e1m3", catalog, role));
        Assert.False(manager.EvaluateStoryStateConditions(catalog, role).HasAnyChange);
        manager.EvaluateAreaEnteredConditions("map01_lv001", "e1m10_1", catalog, role);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m10_q#40"));
        var accepted = manager.ReconcileAutomaticSideMissions(catalog, role);
        Assert.Contains(accepted.NewlyAcceptedMissions, m => m.MissionId == "mission_gpl_e1m3");
        Assert.Equal("mission_mai_e1m10", manager.TrackMissionId);
        Assert.True(manager.IsQuestProcessing("mission_gpl_e1m3_q#1"));
        Assert.False(manager.ActiveQuests["mission_gpl_e1m3_q#1"].Objectives["41b5ce39"].IsComplete);
        Assert.Contains("guide_group_dungeon", manager.GetRequiredGuideGroupIds(catalog, tables.Guides, "map01_lv001"));
        Assert.Contains(30007UL, manager.GetRequiredTrackingEntityIds(catalog, "map01_lv001", levels.GetScene("map01_lv001")!));
        Assert.False(manager.EvaluateStoryStateConditions(catalog, role).HasAnyChange); // Need side completion, not acceptance.
        Assert.False(manager.ReconcileAutomaticSideMissions(catalog, role).HasAnyChange);
        Assert.False(manager.EvaluateGuideConditions("unrelated-guide", catalog, role).HasAnyChange);
        manager.MarkGuideGroupCompleted("guide_group_dungeon");
        var finished = manager.EvaluateGuideConditions("guide_group_dungeon", catalog, role);
        Assert.Contains("reward_mission_gpl_e1m5", finished.CompletedRewardIds);
        Assert.Equal(3, manager.ActiveMissions["mission_gpl_e1m3"].MissionState);
        Assert.Equal("mission_mai_e1m10", manager.TrackMissionId); // Side continuation cannot steal story tracking.
        var story = manager.EvaluateStoryStateConditions(catalog, role);
        Assert.Equal(3, manager.ActiveMissions["mission_mai_e1m10"].MissionState);
        Assert.Contains(story.NewlyAcceptedMissions, m => m.MissionId == "mission_mai_e1m9");
        Assert.False(manager.EvaluateStoryStateConditions(catalog, role).HasAnyChange);
        Assert.False(manager.EvaluateGuideConditions("guide_group_dungeon", catalog, role).HasAnyChange);
    }

    [Fact]
    public void PersistedPrerequisite_RecoversAvailabilityOnReconnect_WithoutChangingCurrentObjectives()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m10", "mission_mai_e1m10_q#40"), tables.Missions);
        manager.ReconcileAutomaticSideMissions(tables.Missions, new() { SceneName = "map01_lv001" });
        Assert.True(manager.IsQuestProcessing("mission_gpl_e1m3_q#1"));
        Assert.False(manager.ActiveQuests["mission_mai_e1m10_q#40"].Objectives["622c37c3"].IsComplete);
        var reload = new MissionManager(); reload.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.False(reload.ReconcileAutomaticSideMissions(tables.Missions, null).HasAnyChange);
        Assert.Equal("mission_mai_e1m10", reload.TrackMissionId);
        Assert.False(reload.ActiveQuests["mission_gpl_e1m3_q#1"].Objectives["41b5ce39"].IsComplete);
        Assert.False(reload.EvaluateStoryStateConditions(tables.Missions, null).HasAnyChange);
        var untracked = new MissionManager();
        var untrackedSave = StoryNpcTrackingTests.At("mission_mai_e1m10", "mission_mai_e1m10_q#40");
        untrackedSave.TrackMissionId = "";
        untracked.LoadFromSave(untrackedSave, tables.Missions);
        untracked.StopTracking();
        untracked.ReconcileAutomaticSideMissions(tables.Missions, null);
        Assert.Equal("", untracked.TrackMissionId);
    }

    [Fact]
    public void AllMaps_SourceMissionGatesUnlockBothIndependentLaterSides_WithoutAcceptingUnknownRules()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets(); var catalog = tables.Missions;
        Assert.Equal(3, catalog.AcceptanceEvidence.Entries.Count);
        var manager = new MissionManager();
        var save = StoryNpcTrackingTests.At("mission_mai_e1m10", "mission_mai_e1m10_q#20");
        save.Missions.Add(new() { MissionId = "mission_gpl_e2m1", MissionState = 3 });
        manager.LoadFromSave(save, catalog);
        var update = manager.ReconcileAutomaticSideMissions(catalog, new() { SceneName = "map01_lv001" });
        Assert.Contains(update.NewlyAcceptedMissions, m => m.MissionId == "mission_gpl_e2m3");
        Assert.Contains(update.NewlyAcceptedMissions, m => m.MissionId == "mission_gpl_e2m4");
        Assert.False(manager.HasMission("mission_gpl_e1m3"));
        Assert.False(manager.HasMission("mission_sid_e2m3")); // Unknown/NPC acceptance is not guessed from a dependency.
        Assert.Equal("mission_mai_e1m10", manager.TrackMissionId);
        Assert.False(manager.ReconcileAutomaticSideMissions(catalog, null).HasAnyChange);
    }
}
