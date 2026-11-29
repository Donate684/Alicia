using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class MissionAcceptanceEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public string MissionId { get; init; } = "";
        public string SceneId { get; init; } = "";
        public int AcceptMode { get; init; }
        public StateCondition Condition { get; init; } = new();
        public string SourceJsonSha256 { get; init; } = "";
        public string SourceTailSha256 { get; init; } = "";
    }
    public sealed class StateCondition
    {
        public string Type { get; init; } = "";
        public string TargetId { get; init; } = "";
        public int CompareOp { get; init; }
        public int TargetState { get; init; }
    }
    public static MissionAcceptanceEvidence Load(string root, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(MissionAcceptanceEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-acceptance-evidence.json");
            var evidence = stream == null ? null : JsonSerializer.Deserialize<MissionAcceptanceEvidence>(stream);
            string path = Path.Combine(root, "config", "missions_catalog.json");
            if (evidence?.Version == 1 && File.Exists(path) && string.Equals(evidence.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), StringComparison.OrdinalIgnoreCase)) return evidence;
            log?.Invoke("WARN", "Mission", "Side-mission acceptance evidence missing/stale; no automatic acceptance inferred.");
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Side-mission acceptance unavailable: " + ex.Message); }
        return new();
    }

    public Entry? Resolve(MissionDefinition mission) => Version == 1 && mission is { MissionType: 1, AcceptMode: 2, RequirePrev: false }
        ? Entries.SingleOrDefault(e => e.MissionId == mission.MissionId && e.SceneId == mission.SceneId &&
            e.AcceptMode == 2 && e.SourceJsonSha256.Length == 64 && e.SourceTailSha256.Length == 64 &&
            e.Condition is { CompareOp: 0, TargetState: 3 } && !string.IsNullOrEmpty(e.Condition.TargetId) &&
            e.Condition.Type is "CheckQuestState" or "CheckMissionState") : null;
}
