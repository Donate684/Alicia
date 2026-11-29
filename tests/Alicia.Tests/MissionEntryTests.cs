using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionEntryTests
{
    [Fact]
    public void SourceVerifiedEmptyEntry_ExposesOriginalAreaMarkerAndDialogGate_AcrossReload()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#680ddd"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv001", tables.Missions, null).HasAnyChange);
        var update = manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null);
        Assert.Contains(update.StateUpdates, s => s.QuestId == "mission_mai_e1m6_q#5b7f97" && s.QuestState == 2);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m6_q#5b7f97"));
        Assert.False(Assert.Single(manager.ActiveQuests["mission_mai_e1m6_q#5b7f97"].Objectives.Values).IsComplete);
        Assert.Contains(20004UL, manager.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv002", levels.GetScene("map01_lv002")!));
        Assert.Contains("e1m6_1", manager.GetRequiredMissionAreaIds(tables.Missions, "map01_lv002"));
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m5q9", tables.Missions, null).HasAnyChange);
        Assert.Empty(update.CompletedRewardIds);
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.False(restored.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m6_q#5b7f97"));
    }
}
