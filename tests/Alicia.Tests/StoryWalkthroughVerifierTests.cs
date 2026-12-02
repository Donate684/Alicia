using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class StoryWalkthroughVerifierTests
{
    private static string ResolveAssetsRoot() => LevelDataLoader.ResolveAssetsRoot();

    [Fact]
    public void Run_VerifiesFullRestoredMainStoryThroughE2m5Q18_WithZeroFailures()
    {
        var report = StoryWalkthroughVerifier.Run(ResolveAssetsRoot());

        Assert.True(report.PassedWithoutFailures);
        Assert.False(report.StrictPassed);
        Assert.Equal("mission_mai_e2m5", report.FurthestVerifiedMissionId);
        Assert.Equal("mission_mai_e2m5_q#18", report.FurthestVerifiedQuestId);
        Assert.Equal(290, report.Steps.Count);
        Assert.All(report.Steps, s =>
        {
            Assert.True(s.NoPrematureSkipPassed, $"{s.MissionId}/{s.QuestId}: {s.FailureReason}");
            Assert.True(s.SingleStepProgressionPassed, $"{s.MissionId}/{s.QuestId}: {s.FailureReason}");
            Assert.True(s.SaveReconnectPassed, $"{s.MissionId}/{s.QuestId}: {s.FailureReason}");
            Assert.True(s.HiddenLeakFreePassed, $"{s.MissionId}/{s.QuestId}: {s.FailureReason}");
        });

        Assert.True(report.Coverage.AutoSkipRiskQuests > 0);
        Assert.True(report.Coverage.BlockedMissions >= 3);
        Assert.Contains(report.Gaps, g => g.MissionId == "mission_mai_e2m9" && g.Status == StoryVerificationStatus.Blocked);
        Assert.Contains(report.Gaps, g => g.MissionId == "mission_mai_e2m5" && g.QuestId == "mission_mai_e2m5_q#19");
    }

    [Fact]
    public void Run_DetectsPrematureSkip_WhenReconcilePermissionIsRemoved()
    {
        string assetsRoot = ResolveAssetsRoot();
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);
        var built = StoryWalkthroughPlanBuilder.Build(tables, MissionManager.PrologueMissionId);

        var slice = built.Steps.Take(22).ToList();
        Assert.Equal("mission_mai_e0m1_q#17", slice[^1].QuestId);
        slice[^1] = slice[^1] with { AllowsReconcileTransition = false };

        var negativePlan = new StoryWalkthroughPlan
        {
            StartMissionId = built.StartMissionId,
            FurthestVerifiedMissionId = "mission_mai_e0m1",
            FurthestVerifiedQuestId = "mission_mai_e0m1_q#17",
            Steps = slice,
            GapEntries = []
        };

        var report = StoryWalkthroughVerifier.Run(assetsRoot, MissionManager.PrologueMissionId, negativePlan);

        Assert.False(report.PassedWithoutFailures);
        Assert.False(report.Steps[^1].NoPrematureSkipPassed);
        Assert.Contains("ReconcileSceneTransition prematurely mutated", report.Steps[^1].FailureReason);
    }

    [Fact]
    public void Run_DetectsSkippedNextQuest_OnWrongProgressionExpectation()
    {
        string assetsRoot = ResolveAssetsRoot();
        var tables = new TableAssetsLoader();
        tables.LoadFromAssets(assetsRoot);
        var built = StoryWalkthroughPlanBuilder.Build(tables, MissionManager.PrologueMissionId);

        var first = built.Steps[0] with { ExpectedNextQuestId = "mission_mai_e0m1_q#3" };
        var negativePlan = new StoryWalkthroughPlan
        {
            StartMissionId = built.StartMissionId,
            FurthestVerifiedMissionId = "mission_mai_e0m1",
            FurthestVerifiedQuestId = "mission_mai_e0m1_q#1",
            Steps = [first],
            GapEntries = []
        };

        var report = StoryWalkthroughVerifier.Run(assetsRoot, MissionManager.PrologueMissionId, negativePlan);

        Assert.False(report.PassedWithoutFailures);
        Assert.False(report.Steps[0].SingleStepProgressionPassed);
        Assert.Contains("mission_mai_e0m1_q#3", report.Steps[0].FailureReason);
    }
}
