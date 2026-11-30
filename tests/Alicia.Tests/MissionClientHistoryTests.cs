using System.Text.Json;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionClientHistoryTests
{
    [Theory]
    [InlineData("mission_mai_e1m9", "mission_mai_e1m9_q#6049a1", "mission_mai_e1m9_q#cf0c57")]
    [InlineData("mission_mai_e1m5", "mission_mai_e1m5_q#6", "mission_mai_e1m5_q#5")]
    public void ReconnectReportsPassedMainStagesWithoutChangingServerProgress(string mission, string active, string passed)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, active), tables.Missions);
        string before = JsonSerializer.Serialize(manager.ExportSave());
        Assert.DoesNotContain(passed, manager.BuildSyncMissionPacket().CurQuests.Keys);
        var snapshot = manager.BuildSyncMissionPacket(tables.Missions);
        Assert.Equal(3, snapshot.CurQuests[passed].QuestState);
        Assert.Equal(2, snapshot.CurQuests[active].QuestState);
        Assert.True(manager.IsQuestProcessing(active));
        Assert.Equal(before, JsonSerializer.Serialize(manager.ExportSave()));
        var definition = tables.Missions.Get(mission)!;
        int index = definition.ProgressionQuests.FindIndex(q => q.QuestId == active);
        foreach (var future in definition.ProgressionQuests.Skip(index + 1)) Assert.DoesNotContain(future.QuestId, snapshot.CurQuests.Keys);
        foreach (var hidden in definition.Quests.Where(q => q.Hidden || q.Optional)) Assert.DoesNotContain(hidden.QuestId, snapshot.CurQuests.Keys);
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.Equal(3, restored.BuildSyncMissionPacket(tables.Missions).CurQuests[passed].QuestState);
    }

    [Fact]
    public void FirstMainStageDoesNotExposeFutureRepairAsCompleted()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", "mission_mai_e1m9_q#cf0c57"), tables.Missions);
        var packet = manager.BuildSyncMissionPacket(tables.Missions);
        Assert.Equal(2, packet.CurQuests["mission_mai_e1m9_q#cf0c57"].QuestState);
        Assert.DoesNotContain("mission_mai_e1m9_q#6049a1", packet.CurQuests.Keys);
        Assert.DoesNotContain("mission_gpl_e1m4_q#1", packet.CurQuests.Keys);
    }
}
