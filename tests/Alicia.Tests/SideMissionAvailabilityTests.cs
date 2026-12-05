using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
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
        Assert.Equal(9, catalog.AcceptanceEvidence.Entries.Count);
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

    [Theory]
    [InlineData("tech_tundra_2_belt_1", "mission_fac_e2m1")]
    [InlineData("tech_tundra_2_miner_2", "mission_fac_e2m2")]
    [InlineData("tech_tundra_2_travel_1", "mission_fac_e2m3")]
    [InlineData("tech_tundra_3_tra_1", "mission_gpl_e1m2")]
    public void PersistedTechnology_AcceptsOnlyItsAuthoredMission(string tech, string mission)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var role = new RoleBaseInfo { SceneName = "map01_lv001" };
        var manager = new MissionManager();
        var inventory = new InventoryManager();
        Assert.Null(manager.AcceptMission(mission, catalog, role, inventory));
        Assert.False(manager.ReconcileAutomaticSideMissions(catalog, role, inventory).HasAnyChange);
        inventory.UnlockedTechnologies.Add(tech);
        Assert.Equal(mission, Assert.Single(manager.ReconcileAutomaticSideMissions(catalog, role, inventory).NewlyAcceptedMissions).MissionId);
        Assert.Empty(manager.TrackMissionId);
        Assert.False(manager.ReconcileAutomaticSideMissions(catalog, role, inventory).HasAnyChange);
    }

    [Fact]
    public void MiningIntro_PublishesOriginalSetupAndOpensFirstFollowupAfterKaynesReport()
    {
        const string mission = "mission_fac_e2m2";
        const string followup = "mission_fac_e2m201";
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var role = new RoleBaseInfo { SceneName = "map01_lv001" };
        var manager = new MissionManager();
        var inventory = new InventoryManager();
        inventory.UnlockedTechnologies.Add("tech_tundra_2_miner_2");
        var start = manager.ReconcileAutomaticSideMissions(catalog, role, inventory);
        Assert.Contains(start.StateUpdates, q => q.QuestId == mission + "#1" && q.QuestState == 2);
        manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        Assert.True(manager.IsQuestProcessing(mission + "#2"));
        manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        Assert.True(manager.IsQuestProcessing(mission + "#3"));
        Assert.True(manager.IsQuestProcessing(mission + "#3_1"));
        Assert.True(manager.IsQuestProcessing(mission + "#3_2"));
        Assert.False(manager.EvaluateDialogConditions("dlg_side_e1m2q1", catalog, role, ["dlg_side_e1m2q1_01"]).HasAnyChange);
        var report = manager.EvaluateDialogConditions("dlg_side_e1m2q1", catalog, role, ["dlg_side_e1m2q1_04"]);
        Assert.Contains(report.MissionUpdates, m => m.MissionId == mission && m.MissionState == 3 && m.SucceedId == 1);
        Assert.Equal(followup, Assert.Single(manager.ReconcileAutomaticSideMissions(catalog, role, inventory).NewlyAcceptedMissions).MissionId);
        manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        Assert.True(manager.IsQuestProcessing("mission_fac_e2m2_1#2"));
        Assert.False(manager.ActiveQuests["mission_fac_e2m2_1#2"].Objectives["0dcf8abb"].IsComplete);
    }

    [Theory]
    [InlineData(2, "mission_fac_e2m202")]
    [InlineData(3, null)]
    public void PersistedMiningResult_OnlyOpensTheAuthoredContinuation(int result, string? expected)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        manager.LoadFromSave(new() { Missions = [new() { MissionId = "mission_fac_e2m2", MissionState = 3, SucceedId = result }] }, catalog);
        var role = new RoleBaseInfo { SceneName = "map01_lv001" };
        var accepted = manager.ReconcileAutomaticSideMissions(catalog, role);
        if (expected == null)
        {
            Assert.Empty(accepted.NewlyAcceptedMissions);
            return;
        }
        Assert.Equal(expected, Assert.Single(accepted.NewlyAcceptedMissions).MissionId);
        manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        Assert.True(manager.IsQuestProcessing("mission_fac_e2m2_2#4"));
        Assert.True(manager.IsQuestProcessing("mission_fac_e2m2_2#2"));
        Assert.True(manager.IsQuestProcessing("mission_fac_e2m2_2#3"));
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 3)]
    public void MiningReport_UsesCompletedBuildingBranchAndPreservesTerminalFade(bool bothMines, int result)
    {
        const string mission = "mission_fac_e2m2";
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        var role = new RoleBaseInfo { SceneName = "map01_lv001" };
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "#2"), catalog);
        manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        CompleteBuildingChecks(mission + "#3_1");
        if (bothMines) CompleteBuildingChecks(mission + "#3_2");

        Assert.False(manager.EvaluateDialogConditions("dlg_side_e1m2q1", catalog, role, ["dlg_side_e1m2q1_04"]).HasAnyChange);
        if (bothMines)
        {
            Assert.False(manager.EvaluateDialogConditions("dlg_side_e1m2q2", catalog, role, ["dlg_side_e1m2q2_06"]).HasAnyChange);
            var dialog = manager.EvaluateDialogConditions("dlg_side_e1m2q3", catalog, role, ["dlg_side_e1m2q3_06"]);
            Assert.Contains(dialog.StateUpdates, q => q.QuestId == mission + "#3_2_2" && q.QuestState == 2);
            Assert.Equal(2, manager.GetScriptMissionState(mission));
            manager.ReconcilePresentationStages(role.SceneName, catalog, role);
        }
        else
        {
            manager.EvaluateDialogConditions("dlg_side_e1m2q2", catalog, role, ["dlg_side_e1m2q2_06"]);
        }
        Assert.Equal(3, manager.GetScriptMissionState(mission));
        Assert.Equal(result, manager.ActiveMissions[mission].SucceedId);

        void CompleteBuildingChecks(string id)
        {
            var condition = catalog.GetQuest(id)!.Objectives.Single().Condition!;
            var leaves = condition.Type == "CombineCondition" ? condition.SubConditions : [condition];
            manager.ApplyObjectiveOps(id, leaves.Select(leaf => new ObjectiveValueOp
                { ConditionId = leaf.ConditionId, Value = 1 }).ToList(), catalog, role);
        }
    }
}
