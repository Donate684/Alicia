namespace Alicia.Server.Diagnostics;

public static class NpcLifecycleCategory
{
    public const string DefaultVisible = "DefaultVisible";
    public const string ScriptControlled = "ScriptControlled";
    public const string QuestTrackingOrPublicDialog = "QuestTrackingOrPublicDialog";
    public const string ReconstructedPopulationActive = "ReconstructedPopulationActive";
    public const string ReconstructedAmbiguousOrSkipped = "ReconstructedAmbiguousOrSkipped";
    public const string UnownedNoSignal = "UnownedNoSignal";

    public static readonly IReadOnlyList<string> Ordered =
    [
        DefaultVisible,
        ScriptControlled,
        QuestTrackingOrPublicDialog,
        ReconstructedPopulationActive,
        ReconstructedAmbiguousOrSkipped,
        UnownedNoSignal
    ];
}

public sealed record NpcScriptBinding(
    int ScriptId,
    string SourceFile,
    string Relation,
    string ActionType,
    int NodeId,
    string TargetResolution,
    IReadOnlyList<string> Headers,
    IReadOnlyList<string> BoundMissions,
    IReadOnlyList<string> BoundQuests);

public sealed record NpcDialogBinding(
    string DialogId,
    string Role,
    bool InDialogSceneActors,
    IReadOnlyList<string> Missions,
    IReadOnlyList<string> Quests,
    IReadOnlyList<string> ScriptCallers);

public sealed record NpcCatalogBinding(
    string Kind,
    string MissionId,
    string QuestId,
    string Detail);

public sealed record NpcMissionAreaProximity(
    ulong EntityId,
    string EntityDataIdKey,
    string MissionAreaUid,
    float DistanceMeters,
    bool InsideArea,
    IReadOnlyList<string> Missions,
    IReadOnlyList<string> Quests);

public sealed record NpcScriptShapeProximity(
    int ScriptId,
    string ShapeKind,
    float DistanceMeters,
    bool InsideShape,
    IReadOnlyList<string> BoundMissions,
    IReadOnlyList<string> BoundQuests);

public sealed record NpcDuplicateSibling(
    ulong LevelLogicId,
    string EntityDataIdKey,
    string DisplayName,
    bool DefaultHide,
    int BelongLevelScriptId,
    string SourceFile,
    string MatchReason);

public sealed class NpcLifecycleEntry
{
    public string SceneId { get; init; } = string.Empty;
    public ulong LevelLogicId { get; init; }
    public string EntityDataIdKey { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public float X { get; init; }
    public float Y { get; init; }
    public float Z { get; init; }
    public bool DefaultHide { get; init; }
    public int BelongLevelScriptId { get; init; }
    public string SourceFile { get; init; } = string.Empty;
    public string DialogSelector { get; init; } = string.Empty;
    public List<string> EnvTalkIds { get; init; } = [];
    public string Classification { get; init; } = string.Empty;
    public string ClassificationReason { get; init; } = string.Empty;
    public List<string> IndirectClues { get; init; } = [];
    public List<NpcScriptBinding> ScriptBindings { get; init; } = [];
    public List<NpcDialogBinding> DialogBindings { get; init; } = [];
    public List<NpcCatalogBinding> CatalogBindings { get; init; } = [];
    public List<string> ReconstructedDemands { get; init; } = [];
    public List<string> ReconstructedSkipReasons { get; init; } = [];
    public List<NpcMissionAreaProximity> NearestMissionAreas { get; init; } = [];
    public List<NpcScriptShapeProximity> NearbyScriptShapes { get; init; } = [];
    public List<NpcDuplicateSibling> DuplicateSiblings { get; init; } = [];
    public List<string> LuaMentions { get; init; } = [];
}

public sealed record NpcLifecycleSceneSummary(
    string SceneId,
    int TotalNpcs,
    int DefaultHideNpcs,
    IReadOnlyDictionary<string, int> CategoryCounts);

public sealed class NpcLifecycleReport
{
    public string Scope { get; init; } = "all";
    public string AssetsRoot { get; init; } = string.Empty;
    public bool HasExtractedLua { get; init; }
    public int TotalNpcs { get; init; }
    public int DefaultHideNpcs { get; init; }
    public Dictionary<string, int> CategoryCounts { get; init; } = new(StringComparer.Ordinal);
    public List<NpcLifecycleSceneSummary> SceneSummaries { get; init; } = [];
    public List<NpcLifecycleEntry> Npcs { get; init; } = [];
    public List<string> UnresolvedDynamicScriptActions { get; init; } = [];
    public List<string> Issues { get; init; } = [];
}
