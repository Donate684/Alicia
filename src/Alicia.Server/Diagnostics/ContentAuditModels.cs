using System.Text.Json.Serialization;

namespace Alicia.Server.Diagnostics;

public static class ContentReachability
{
    public const string MainStoryChain = "MainStoryChain";
    public const string LinkedSideOrBranch = "LinkedSideOrBranch";
    public const string OrphanedOrCut = "OrphanedOrCut";
}

public static class ProvenanceTags
{
    public const string Catalog = "[catalog]";
    public const string LevelData = "[level_data]";
    public const string AcceptanceEvidence = "[acceptance-evidence]";
    public const string RouteReconstruction = "[route-reconstruction]";
    public const string Table = "[table]";
    public const string DialogFile = "[dialog-file]";
    public const string Lua = "[lua]";
    public const string GameData = "[gamedata]";
    public const string Orphaned = "orphaned / no-incoming-trigger";
}

public sealed record ProvenanceLink(
    string SourceTag,
    string Relation,
    string TargetId,
    string TargetKind,
    string Detail = "");

public sealed record AuditShapeSummary(
    string Kind,
    int ShapeType,
    float X,
    float Y,
    float Z,
    float Radius,
    float? SizeX,
    float? SizeY,
    float? SizeZ);

public sealed record AuditScriptHeaderSummary(
    int HeaderId,
    string Type,
    string FilterDetail,
    string ServerSupport);

public sealed record AuditScriptSupportSummary(
    int Implemented,
    int Partial,
    int ClientBoundary,
    int NotDispatched,
    int Unsupported,
    IReadOnlyList<string> UnsupportedTypes);

public sealed record AuditEpisodeEntry(
    string EpisodeId,
    int Type,
    int SortId,
    int EndMode,
    string? EndMissionId,
    string Reachability,
    IReadOnlyList<string> MissionIds,
    IReadOnlyList<ProvenanceLink> TriggeredBy,
    string? StatusNote);

public sealed record AuditQuestSummary(
    string QuestId,
    string? LevelId,
    string? EnterMissionAreaId,
    string? MissionAreaLevelId,
    string? CompletionDialogId,
    string? RewardId,
    bool Hidden,
    bool Optional,
    IReadOnlyList<string> DialogIds,
    IReadOnlyList<int> ScriptIds,
    IReadOnlyList<string> NpcIds,
    IReadOnlyList<ulong> EntityIds,
    IReadOnlyList<string> GuideGroupIds,
    IReadOnlyList<string> ItemIds,
    IReadOnlyList<string> CharacterRewardIds,
    IReadOnlyList<string> PrerequisiteMissionsOrQuests);

public sealed record AuditMissionEntry(
    string MissionId,
    string? EpisodeId,
    string DisplayName,
    string? SceneId,
    int MissionType,
    int AcceptMode,
    bool RequirePrev,
    bool IsLastMission,
    string Reachability,
    string? StatusNote,
    IReadOnlyList<ProvenanceLink> TriggeredBy,
    IReadOnlyList<ProvenanceLink> TriggersOrContains,
    IReadOnlyList<AuditQuestSummary> Quests,
    IReadOnlyList<string> LuaMentions);

public sealed record AuditTeleportEntry(
    string SourceScene,
    ulong SourceLogicId,
    float X,
    float Y,
    float Z,
    string TargetScene,
    ulong TargetLogicId);

public sealed record AuditDungeonEntry(
    string DungeonId,
    string DisplayName,
    string SceneId,
    string DungeonType,
    string? SeriesId,
    string MarkInstId,
    string? MarkSceneId,
    ulong MarkLogicId,
    float? MarkX,
    float? MarkY,
    float? MarkZ,
    string RewardId,
    uint CostStamina,
    string Reachability,
    IReadOnlyList<ProvenanceLink> TriggeredBy,
    IReadOnlyList<string> EnemyIds,
    IReadOnlyList<string> ProbRewardItemIds);

public sealed record AuditSceneEntry(
    string SceneId,
    string DisplayName,
    bool InSceneTable,
    bool HasLevelData,
    string Reachability,
    string? StatusNote,
    int EnemiesCount,
    int InteractivesCount,
    int NpcsCount,
    int ScriptsCount,
    int FactoryRegionsCount,
    int FactoryMapAreasCount,
    IReadOnlyList<ProvenanceLink> EntryPaths,
    IReadOnlyList<AuditTeleportEntry> OutgoingTeleports,
    IReadOnlyList<string> LinkedDungeons,
    IReadOnlyList<string> LinkedMissions,
    IReadOnlyList<string> GameDataTags,
    IReadOnlyList<string> LuaMentions);

public sealed record AuditScriptEntry(
    string SceneId,
    int ScriptId,
    bool DefaultDisabled,
    bool AllowTick,
    bool HasEmbeddedGraph,
    string? RefActionMapPath,
    string Reachability,
    string? StatusNote,
    IReadOnlyList<ProvenanceLink> BoundMissions,
    IReadOnlyList<AuditShapeSummary> StartShapes,
    IReadOnlyList<AuditShapeSummary> ActiveShapes,
    IReadOnlyList<AuditScriptHeaderSummary> Headers,
    IReadOnlyList<ulong> ShowEntities,
    IReadOnlyList<ulong> HideEntities,
    IReadOnlyList<ulong> ResetEntities,
    IReadOnlyList<string> DialogIds,
    IReadOnlyList<string> RadioIds,
    IReadOnlyList<string> CutsceneIds,
    IReadOnlyList<string> FmvPaths,
    IReadOnlyList<string> GuideGroupIds,
    IReadOnlyList<string> PrtsIds,
    IReadOnlyList<string> RaisedEvents,
    AuditScriptSupportSummary ServerSupport);

public sealed record AuditHiddenEntityEntry(
    string SceneId,
    ulong LevelLogicId,
    string EntityKind,
    string EntityDataIdKey,
    string DisplayName,
    int BelongLevelScriptId,
    float X,
    float Y,
    float Z,
    bool HasAnyShowOrReset,
    bool HasDialogActorRef,
    bool HasMissionRef,
    string StatusNote);

public sealed record AuditDialogEntry(
    string DialogId,
    string FileName,
    int DialogType,
    string Reachability,
    string? StatusNote,
    IReadOnlyList<string> NpcIds,
    IReadOnlyList<string> NpcDisplayNames,
    IReadOnlyList<string> HideActorIds,
    IReadOnlyList<string> PrivateActorIds,
    IReadOnlyList<ProvenanceLink> ReferencedBy,
    IReadOnlyList<string> LuaMentions);

public sealed record AuditTableContentEntry(
    string Category,
    string Id,
    string DisplayName,
    string Reachability,
    string? StatusNote,
    IReadOnlyList<ProvenanceLink> Sources,
    IReadOnlyList<ProvenanceLink> UsedBy,
    IReadOnlyList<string> LuaMentions);

public sealed record CategoryCounts(
    int Total,
    int MainStoryChain,
    int LinkedSideOrBranch,
    int OrphanedOrCut);

public sealed record ContentAuditSummary(
    CategoryCounts Episodes,
    CategoryCounts Missions,
    CategoryCounts Scenes,
    CategoryCounts Dungeons,
    CategoryCounts Scripts,
    int OrphanedDefaultHideEntities,
    CategoryCounts Dialogs,
    IReadOnlyDictionary<string, CategoryCounts> TableCategories);

public sealed class ContentAuditReport
{
    public int Version { get; init; } = 1;
    public string AssetsRoot { get; init; } = string.Empty;
    public bool HasExtractedLua { get; init; }
    public bool HasExtractedGameData { get; init; }
    public IReadOnlyList<string> ProvenanceRules { get; init; } =
    [
        "Dictionary key order and numeric ID suffixes are never treated as original transition proof.",
        "Every link carries an explicit source tag: [catalog], [level_data], [acceptance-evidence], [route-reconstruction], [table], [dialog-file], [lua], or [gamedata].",
        "Items without an incoming trigger in available data are explicitly marked 'orphaned / no-incoming-trigger'."
    ];
    public ContentAuditSummary Summary { get; init; } = null!;
    public IReadOnlyList<AuditEpisodeEntry> Episodes { get; init; } = [];
    public IReadOnlyList<AuditMissionEntry> Missions { get; init; } = [];
    public IReadOnlyList<AuditSceneEntry> Scenes { get; init; } = [];
    public IReadOnlyList<AuditDungeonEntry> Dungeons { get; init; } = [];
    public IReadOnlyList<AuditScriptEntry> Scripts { get; init; } = [];
    public IReadOnlyList<AuditHiddenEntityEntry> OrphanedHiddenEntities { get; init; } = [];
    public IReadOnlyList<AuditDialogEntry> Dialogs { get; init; } = [];
    public IReadOnlyList<AuditTableContentEntry> UnreferencedTableEntries { get; init; } = [];
    [JsonIgnore]
    internal IReadOnlyList<AuditTableContentEntry> AllTableEntries { get; init; } = [];
}
