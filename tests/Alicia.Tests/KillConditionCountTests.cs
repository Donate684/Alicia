using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class KillConditionCountTests
{
    [Fact]
    public void OriginalFiveOfEight_UsesAuthoredThresholdAndScene_DeduplicatesActualKills()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var definition = tables.Missions.GetQuest("mission_mai_e1m7_q2")!.Objectives.Single().Condition!;
        Assert.Equal(5, definition.TargetInt);
        Assert.Equal(3, definition.CompareOp);
        Assert.Equal("map01_lv002", definition.SceneId);
        Assert.Equal(8, definition.TargetIds.Count);
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q2"), tables.Missions);
        Assert.False(manager.EvaluateEnemyKilledConditions("map01_lv001", 959, tables.Missions, null).HasAnyChange);
        Assert.False(manager.EvaluateEnemyKilledConditions("map01_lv002", 975, tables.Missions, null).HasAnyChange);
        for (int i = 0; i < 5; i++)
        {
            manager.EvaluateEnemyKilledConditions("map01_lv002", (ulong)definition.TargetIds[i], tables.Missions, null);
            if (i < 4)
            {
                Assert.True(manager.IsQuestProcessing("mission_mai_e1m7_q2"));
                Assert.Equal(i + 1, manager.ActiveQuests["mission_mai_e1m7_q2"].Objectives["f62f118a"].Values["f62f118a"]);
                Assert.False(manager.EvaluateEnemyKilledConditions("map01_lv002", (ulong)definition.TargetIds[i], tables.Missions, null).HasAnyChange);
            }
        }
        Assert.False(manager.IsQuestProcessing("mission_mai_e1m7_q2"));
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m7_q3"));
    }

    [Fact]
    public void BossAndOtherMapKillTargetsRemainOriginal_NoHistoricalDeathCreditInvented()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        Assert.Equal(1, tables.Missions.GetQuest("mission_mai_e1m7_q6")!.Objectives.Single().Condition!.TargetInt);
        Assert.Equal(3, tables.Missions.GetQuest("mission_mai_e2m3_q2")!.Objectives.Single().Condition!.TargetInt);
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", "mission_mai_e1m7_q2"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        Assert.Equal(0, manager.ActiveQuests["mission_mai_e1m7_q2"].Objectives["f62f118a"].Values.GetValueOrDefault("f62f118a"));
    }
}
