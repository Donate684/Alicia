namespace Alicia.Server.Diagnostics;

public static class StoryVerificationStatus
{
    public const string Verified = "Verified";
    public const string AutoSkipRisk = "AutoSkipRisk";
    public const string Blocked = "Blocked";
    public const string Untested = "Untested";
}

public enum StoryActionKind
{
    ScriptPropBool,
    ScriptPropInt,
    ReachArea,
    AreaQuestStart,
    KillEnemies,
    FinishDialog,
    CompleteGuide,
    InteractiveBool,
    InteractiveDestroyed,
    GrantItems,
    PlaceBuilding,
    RepairBuilding,
    UnlockTech,
    UnlockSceneArea,
    TravelToScene,
    ReconcilePresentation,
    ReconcileTerminal,
    ReconcileTransition,
    CompleteZeroObjective,
    ClientObjective,
    EnemyDeathProperties,
    SideMissionPrerequisite,
    Composite
}

public sealed record StoryStepAction(
    StoryActionKind Kind,
    string SceneId = "",
    string StringArg = "",
    string StringArg2 = "",
    int IntArg = 0,
    bool BoolArg = true,
    IReadOnlyList<ulong>? EntityIds = null,
    IReadOnlyList<string>? StringList = null,
    IReadOnlyList<(string ItemId, int Count)>? Items = null,
    IReadOnlyList<StoryStepAction>? SubActions = null);

public sealed record StoryWalkthroughStep(
    string MissionId,
    string QuestId,
    string SceneId,
    string ExpectedNextQuestId,
    string ExpectedNextMissionId,
    string Status,
    StoryStepAction Action,
    string? ProbeNextAreaId = null,
    string? ProbeWrongSceneId = null,
    bool AllowsReconcilePresentation = false,
    bool AllowsReconcileTerminal = false,
    bool AllowsReconcileTransition = false,
    bool CheckpointSaveReload = false,
    string? Note = null);

public sealed record StoryPlanGapEntry(
    string MissionId,
    string? QuestId,
    string Status,
    string Reason);

public sealed class StoryWalkthroughPlan
{
    public string StartMissionId { get; init; } = string.Empty;
    public string FurthestVerifiedMissionId { get; init; } = string.Empty;
    public string FurthestVerifiedQuestId { get; init; } = string.Empty;
    public IReadOnlyList<StoryWalkthroughStep> Steps { get; init; } = [];
    public IReadOnlyList<StoryPlanGapEntry> GapEntries { get; init; } = [];
}

public sealed record StoryStepExecutionResult(
    int StepIndex,
    string MissionId,
    string QuestId,
    string SceneId,
    string Status,
    bool NoPrematureSkipPassed,
    bool SingleStepProgressionPassed,
    bool SaveReconnectPassed,
    bool HiddenLeakFreePassed,
    string? FailureReason,
    string? Note);

public sealed record StoryMissionCoverageEntry(
    string MissionId,
    string Status,
    int TotalMainQuests,
    int VerifiedQuests,
    int AutoSkipRiskQuests,
    int BlockedQuests,
    int UntestedQuests,
    string? Note = null);

public sealed record StoryCoverageSummary(
    int TotalMissionsAnalyzed,
    int VerifiedMissions,
    int AutoSkipRiskMissions,
    int BlockedMissions,
    int UntestedMissions,
    int TotalQuestsAnalyzed,
    int VerifiedQuests,
    int AutoSkipRiskQuests,
    int BlockedQuests,
    int UntestedQuests);

public sealed class StoryVerificationReport
{
    public string StartMissionId { get; init; } = string.Empty;
    public string FurthestVerifiedMissionId { get; init; } = string.Empty;
    public string FurthestVerifiedQuestId { get; init; } = string.Empty;
    public bool PassedWithoutFailures { get; init; }
    public bool StrictPassed { get; init; }
    public StoryCoverageSummary Coverage { get; init; } = null!;
    public IReadOnlyList<StoryMissionCoverageEntry> MissionCoverage { get; init; } = [];
    public IReadOnlyList<StoryStepExecutionResult> Steps { get; init; } = [];
    public IReadOnlyList<StoryPlanGapEntry> Gaps { get; init; } = [];
    public IReadOnlyList<string> Failures { get; init; } = [];
    public IReadOnlyList<string> Warnings { get; init; } = [];
}
