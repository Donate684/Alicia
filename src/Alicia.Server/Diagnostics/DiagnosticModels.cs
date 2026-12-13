using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

public static class DiagnosticJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true, IncludeFields = true,
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate
    };
    public static T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, Options), Options)!;
    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);
    public static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
    public static string Canonical(JsonElement element) => Canonical(element, null);

    internal static string Canonical(JsonElement element, Dictionary<string, (string Raw, string Canonical)>? previousFields)
    {
        var builder = new StringBuilder();
        AppendCanonical(element, builder, new(StringComparer.Ordinal), previousFields);
        return builder.ToString();
    }

    private static void AppendCanonical(JsonElement element, StringBuilder builder, Dictionary<string, string> escapedNames,
        Dictionary<string, (string Raw, string Canonical)>? previousFields = null)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                builder.Append('{');
                bool first = true;
                foreach (var property in element.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    if (!first) builder.Append(',');
                    first = false;
                    string name = property.Name;
                    if (!escapedNames.TryGetValue(name, out string? escaped))
                    {
                        escaped = JsonSerializer.Serialize(name);
                        escapedNames[name] = escaped;
                    }
                    builder.Append(escaped).Append(':');
                    if (previousFields == null)
                        AppendCanonical(property.Value, builder, escapedNames);
                    else
                    {
                        string raw = property.Value.GetRawText();
                        if (!previousFields.TryGetValue(name, out var field) || field.Raw != raw)
                        {
                            var fragment = new StringBuilder();
                            AppendCanonical(property.Value, fragment, escapedNames);
                            field = (raw, fragment.ToString());
                            previousFields[name] = field;
                        }
                        builder.Append(field.Canonical);
                    }
                }
                builder.Append('}');
                break;
            case JsonValueKind.Array:
                builder.Append('[');
                bool firstItem = true;
                foreach (var item in element.EnumerateArray())
                {
                    if (!firstItem) builder.Append(',');
                    firstItem = false;
                    AppendCanonical(item, builder, escapedNames);
                }
                builder.Append(']');
                break;
            default:
                builder.Append(element.GetRawText());
                break;
        }
    }
}

#if !ALICIA_PUBLIC
public sealed class DiagnosticManifest
{
    public int Version { get; set; } = 1;
    public string SessionId { get; set; } = Guid.NewGuid().ToString("N");
    public string Uid { get; set; } = "";
    public string ServerVersion { get; set; } = typeof(GameServer).Assembly.GetName().Version?.ToString() ?? "unknown";
    public string ServerSha256 { get; set; } = "";
    public Dictionary<string, string> AssetSha256 { get; set; } = new(StringComparer.Ordinal);
    public string EventFormat { get; set; } = "Flattened logical commands; movement/ping retained; login credentials excluded.";
    public int SegmentCount { get; set; }
    public bool ExplicitRecording { get; set; }
    public bool FrozenEpisode { get; set; }
    public bool Truncated { get; set; }
    public List<string> Limitations { get; set; } = [];
    public Dictionary<string, string> FileSha256 { get; set; } = new(StringComparer.Ordinal);
}

#endif

public sealed class DiagnosticCheckpoint
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FullStreamingScene { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public long? FactoryFrame { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public DungeonSaveState? Dungeons { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<PendingScriptContinuation>? PendingScriptContinuations { get; set; }
    public WorldSaveState World { get; set; } = new();
    public InventorySaveState Inventory { get; set; } = new();
    public MissionsSaveState Missions { get; set; } = new();
    public LevelScriptSaveState Scripts { get; set; } = new();
    public WalletSaveState Wallet { get; set; } = new();
    public BitsetSaveState Bitsets { get; set; } = new();
    public MailSaveState Mail { get; set; } = new();
    public Dictionary<string, Dictionary<int, ScriptRuntimeState>> ScriptRuntime { get; set; } = [];
    public Dictionary<string, MissionProgressState> MissionRuntime { get; set; } = [];
    public Dictionary<string, QuestProgressState> QuestRuntime { get; set; } = [];
    public List<CountedKill> CountedKills { get; set; } = [];
    public Dictionary<ulong, VisibleReplayEntity> Visible { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<ulong, Vector>? EnemyDropPositions { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<ulong, long>? EnemyDropViews { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, List<ulong>>? GroundLootViews { get; set; }
    public Dictionary<ulong, ReplayCharState> CharStates { get; set; } = [];
    public HashSet<string> AcceptedGuides { get; set; } = [];
    public Dictionary<string, SceneMapMark> MapMarks { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, SceneMapMark>? PublishedSideMissionMapMarks { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, SceneMapMark>? PublishedSurveyMapMarks { get; set; }
    public string TrackPoint { get; set; } = "";
    public ulong NextDynamicId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<ulong, ulong>? TemporaryInteractives { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ulong>? RemovedTemporaryInteractives { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ulong>? QueuedTemporaryInteractives { get; set; }
    public Vector LastSweep { get; set; } = new();
    public bool HasSwept { get; set; }
    public bool PendingTeleport { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool AwaitingInitialSceneLoad { get; set; }
    public ulong LeaderId { get; set; }
    public ulong SceneId { get; set; }
    public bool Authenticated { get; set; }
}
public sealed record CountedKill(string QuestId, ulong EntityId);
public sealed record VisibleReplayEntity(int EntityType, LvVector3 Position);
public sealed record ReplayCharState(double Hp, float Sp, bool IsDead);

public sealed class DiagnosticStep
{
#if !ALICIA_PUBLIC
    public long Sequence { get; set; }
#endif
    public DateTimeOffset UtcTime { get; set; }
    public int RandomSeed { get; set; }
#if !ALICIA_PUBLIC
    public string Kind { get; set; } = "packet";
    public int CommandId { get; set; }
    public string HeaderBase64 { get; set; } = "";
    public string BodyBase64 { get; set; } = "";
    public string GmCommand { get; set; } = "";
    public ulong NotifySequenceBefore { get; set; }
    public ulong GmCounterBefore { get; set; }
    public List<string> OutgoingFramesBase64 { get; set; } = [];
    public string StateSha256 { get; set; } = "";
    public List<DiagnosticStateChange> StateChanges { get; set; } = [];
    public bool StateChangesTruncated { get; set; }
    public List<SceneScriptTraceEntry> Trace { get; set; } = [];
    public string? HandlerError { get; set; }
    public string? Result { get; set; }
#endif
}
#if !ALICIA_PUBLIC
public sealed class DiagnosticSegment
{
    public DiagnosticCheckpoint Initial { get; set; } = new();
    public List<DiagnosticStep> Steps { get; set; } = [];
}
public sealed class DiagnosticRecording
{
    public DiagnosticManifest Manifest { get; set; } = new();
    public List<DiagnosticSegment> Segments { get; set; } = [];
    public DiagnosticCheckpoint? Final { get; set; }
}
public sealed class ReplayResult
{
    public bool Compatible { get; set; }
    public bool EngineFingerprintMatches { get; set; }
    public List<string> Notes { get; set; } = [];
    public bool Matches { get; set; }
    public int ExecutedSteps { get; set; }
    public List<string> Issues { get; set; } = [];
    public List<DiagnosticStep> Actual { get; set; } = [];
    public DiagnosticCheckpoint? FinalState { get; set; }
}

#endif
