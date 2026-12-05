using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionPresentationTests
{
    [Fact]
    public void VerifiedAudioRadioStage_ShowsLandbreakerObjective_WithoutCompletingDestination()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#11-1"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv001", tables.Missions, null).HasAnyChange);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m5_q#11-1"));
        var result = manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null);
        Assert.Contains(result.StateUpdates, q => q.QuestId == "mission_mai_e1m5_q#11-1" && q.QuestState == 3);
        Assert.Contains(result.StateUpdates, q => q.QuestId == "mission_mai_e1m5_q#12" && q.QuestState == 2);
        Assert.False(Assert.Single(manager.ActiveQuests["mission_mai_e1m5_q#12"].Objectives.Values).IsComplete);
        Assert.False(manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m5_q#12"));
    }

    [Theory]
    [InlineData("mission_fac_e2m1", "mission_fac_e2m1#20", "mission_fac_e2m1#30", "dlg_side_new_e1m1q1", "mission_fac_e2m1#110")]
    [InlineData("mission_fac_e2m3", "mission_fac_e2m3#1", "mission_fac_e2m3#2", "dlg_side_e1m3q1", "mission_fac_e2m3#3")]
    public void SavedFactoryRadioStage_OpensOnlyItsOriginalAndreObjective(string mission, string radio, string talk, string dialog, string next)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, radio), catalog);
        Assert.False(manager.ReconcilePresentationStages("map01_lv003", catalog, null).HasAnyChange);

        var update = manager.ReconcilePresentationStages("map01_lv001", catalog, null);

        var expected = new List<(string QuestId, int State)> { (radio, 3), (talk, 2) };
        if (mission == "mission_fac_e2m3") expected.Add((mission + "#2_1", 2));
        Assert.Equal(expected, update.StateUpdates.Select(step => (step.QuestId, step.QuestState)));
        Assert.Empty(update.MissionUpdates);
        Assert.Empty(update.CompletedRewardIds);
        Assert.False(Assert.Single(manager.ActiveQuests[talk].Objectives.Values).IsComplete);
        Assert.False(manager.ReconcilePresentationStages("map01_lv001", catalog, null).HasAnyChange);

        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), catalog);
        Assert.True(restored.IsQuestProcessing(talk));
        Assert.True(restored.EvaluateDialogConditions(dialog, catalog, null).HasAnyChange);
        Assert.True(restored.IsQuestProcessing(next));
    }

    [Theory]
    [InlineData("mission_fac_e2m1", "mission_fac_e2m3", "#160", "#170", "dlg_side_new_e1m1q2", 2)]
    [InlineData("mission_fac_e2m1", "mission_fac_e2m3", "#160", "#170", "dlg_side_new_e1m1q2", 3)]
    [InlineData("mission_fac_e2m3", "mission_fac_e2m1", "#6", "#7", "dlg_side_e1m3q3", 2)]
    [InlineData("mission_fac_e2m3", "mission_fac_e2m1", "#6", "#7", "dlg_side_e1m3q3", 3)]
    public void FactoryOutro_LeavesThePeerPredicateOnItsBranchAndFinishesTheReportedQuest(
        string mission, string peer, string reportSuffix, string terminalSuffix, string dialog, int peerState)
    {
        const string scene = "map01_lv001";
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var catalog = tables.Missions;
        string report = mission + reportSuffix, terminal = mission + terminalSuffix, monitor = report + "_1";
        var state = StoryNpcTrackingTests.At(mission, report);
        state.Missions.Add(new() { MissionId = peer, MissionState = peerState });
        var manager = new MissionManager();
        manager.LoadFromSave(state, catalog);

        manager.EvaluateDialogConditions(dialog, catalog, null);
        Assert.True(manager.IsQuestProcessing(terminal));
        Assert.True(manager.IsQuestProcessing(monitor));
        manager.EvaluateStoryStateConditions(catalog, null);
        Assert.Equal(peerState == 2, manager.IsQuestProcessing(monitor));
        Assert.Equal(2, manager.GetScriptMissionState(mission));

        var oldSave = manager.ExportSave();
        oldSave.Quests.RemoveAll(q => q.QuestId == monitor);
        var restored = new MissionManager();
        restored.LoadFromSave(oldSave, catalog);
        var transition = restored.ReconcilePresentationStages(scene, catalog, null);
        Assert.Contains(transition.StateUpdates, q => q.QuestId == terminal && q.QuestState == 3);
        Assert.Contains("reward_" + mission, transition.CompletedRewardIds);
        Assert.Equal(3, restored.GetScriptMissionState(mission));
        Assert.Equal(peerState, restored.GetScriptMissionState(peer));
        Assert.False(restored.ReconcilePresentationStages(scene, catalog, null).HasAnyChange);
    }

    [Theory]
    [InlineData("mission_mai_e1m5_q#1")]
    [InlineData("mission_mai_e1m5_q#10-3")]
    [InlineData("mission_mai_e1m5_q#default")]
    [InlineData("mission_mai_e1m5_q#12")]
    public void EmptyUnknownDialogHiddenAndAreaStages_AreNotBlanketCompleted(string quest)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m5", quest), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        Assert.True(manager.IsQuestProcessing(quest));
    }
}
