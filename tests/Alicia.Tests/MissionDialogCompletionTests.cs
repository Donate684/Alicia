using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionDialogCompletionTests
{
    [Fact]
    public void OriginalTerminalDialog_RequiresItsActualExit_ExposesSurvivors_AndSurvivesReload()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q7"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        Assert.False(manager.EvaluateDialogConditions("unrelated", tables.Missions, new() { SceneName = "map01_lv002" }).HasAnyChange);
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m7q7", tables.Missions, new() { SceneName = "map01_lv001" }).HasAnyChange);
        Assert.Contains("dlg_e1m7q7", manager.GetRequiredDialogIds(tables.Missions, "map01_lv002"));
        var update = manager.EvaluateDialogConditions("dlg_e1m7q7", tables.Missions, new() { SceneName = "map01_lv002" });
        Assert.Contains(update.StateUpdates, q => q.QuestId == "mission_mai_e1m7_q7" && q.QuestState == 3);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m7_q8"));
        Assert.False(manager.ActiveQuests["mission_mai_e1m7_q8"].Objectives["bcbf2e44"].IsComplete);
        Assert.Contains("ma_e1m7_08", manager.GetRequiredMissionAreaIds(tables.Missions, "map01_lv002"));
        Assert.False(manager.IsQuestProcessing("mission_mai_e1m7_q10"));
        Assert.Empty(update.CompletedRewardIds);
        var restored = new MissionManager(); restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.False(restored.EvaluateDialogConditions("dlg_e1m7q7", tables.Missions, new() { SceneName = "map01_lv002" }).HasAnyChange);
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m7_q8"));
    }

    [Fact]
    public void DialogExitCannotCompleteAStageAcceptedByThatSameEvent()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q6"), tables.Missions);
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m7q7", tables.Missions, null).HasAnyChange);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m7_q6"));
        Assert.Null(manager.ResolveCompletionDialog("mission_mai_e1m7_q11", tables.Missions, "map01_lv002"));
        Assert.Null(manager.ResolveCompletionDialog("unknown", tables.Missions, "map01_lv002"));
    }
}
