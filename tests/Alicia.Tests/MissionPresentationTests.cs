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
