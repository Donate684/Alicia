namespace Alicia.Server.Diagnostics;

public static class StoryProvenanceTags
{
    public const string Catalog = "[catalog]";
    public const string RouteReconstruction = "[route-reconstruction]";
    public const string EntryEvidence = "[entry-evidence]";
    public const string MissingEdge = "[missing-edge]";
}

public static class StoryRiskSeverity
{
    public const string None = "None";
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
}

public sealed record StoryTransitionEdge(
    string FromMissionId,
    string? ToMissionId,
    string Provenance,
    string Mechanism,
    string Detail = "");

public sealed record StorySequenceComparison(
    bool HasOriginalIndex,
    bool HasOriginalMissionExport,
    bool HasOrderDisagreement,
    IReadOnlyList<string> CatalogVisibleOrder,
    IReadOnlyList<string> ProgressionVisibleOrder,
    IReadOnlyList<string> OriginalIndexVisibleOrder,
    IReadOnlyList<string> OriginalDictionaryVisibleOrder,
    string? Note);

public sealed record StoryAutoSkipAssessment(
    string RiskLevel,
    bool IsZeroObjectives,
    bool AutoSucceed,
    int TriggerReason,
    bool Hidden,
    bool MissingCompletionDialogId,
    bool IsEntryEvidenceVerified,
    bool IsPresentationStageVerified,
    bool IsArrivalTerminal,
    bool IsDialogEvidenceVerified,
    bool PotentialAutoCloseOnAcceptOrReconcile,
    string? AutoCloseMechanism,
    IReadOnlyList<string> Reasons);

public sealed record StorySoftlockAssessment(
    string RiskLevel,
    IReadOnlyList<string> MissingAssets,
    IReadOnlyList<string> UnsupportedConditions,
    IReadOnlyList<string> ScriptCapabilityIssues,
    IReadOnlyList<string> TransitionGaps,
    IReadOnlyList<string> Reasons);

public sealed record StoryQuestAuditEntry(
    string QuestId,
    int ProgressionIndex,
    string PlacementKind,
    string? SceneId,
    bool Hidden,
    bool Optional,
    bool AutoSucceed,
    int TriggerReason,
    string? EnterMissionAreaId,
    string? CompletionDialogId,
    int ObjectivesCount,
    IReadOnlyList<string> ConditionTypes,
    IReadOnlyList<string> ReconstructionMarkers,
    StoryAutoSkipAssessment AutoSkip,
    StorySoftlockAssessment Softlock);

public sealed record StoryMissionAuditEntry(
    int ChainIndex,
    string MissionId,
    string DisplayName,
    string? EpisodeId,
    string? SceneId,
    string ChainStatus,
    string RoutingMode,
    StoryTransitionEdge? IncomingEdge,
    StoryTransitionEdge? OutgoingEdge,
    StorySequenceComparison Sequence,
    IReadOnlyList<string> ReconstructionMarkers,
    IReadOnlyList<StoryQuestAuditEntry> Quests,
    int AutoSkipRiskCount,
    int SoftlockRiskCount);

public sealed record StoryCriticalFinding(
    string Severity,
    string Category,
    string MissionId,
    string? QuestId,
    string Summary,
    string Detail);

public sealed record StoryIntegritySummary(
    int ReachableMissionsCount,
    int GapMissionsCount,
    int TotalQuestsAnalyzed,
    int ReviewedRouteMissionsCount,
    int OrderContradictionMissionsCount,
    int AutoSkipRiskQuestsCount,
    int AutoCloseOnReconcileQuestsCount,
    int SoftlockRiskQuestsCount,
    int ReconstructedStepsCount,
    int CriticalFindingsCount);

public sealed class StoryIntegrityReport
{
    public int Version { get; init; } = 1;
    public string AssetsRoot { get; init; } = string.Empty;
    public string StartMissionId { get; init; } = string.Empty;
    public string CatalogSha256 { get; init; } = string.Empty;
    public bool HasOriginalIndex { get; init; }
    public bool HasOriginalMissionExports { get; init; }
    public StoryIntegritySummary Summary { get; init; } = null!;
    public IReadOnlyList<StoryMissionAuditEntry> Missions { get; init; } = [];
    public IReadOnlyList<StoryMissionAuditEntry> GapMissions { get; init; } = [];
    public IReadOnlyList<StoryCriticalFinding> CriticalFindings { get; init; } = [];
}
