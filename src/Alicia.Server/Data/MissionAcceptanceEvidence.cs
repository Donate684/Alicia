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
            if (evidence?.Version == 1 && Alicia.Core.Server.AssetFs.FileExists(path) && string.Equals(evidence.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(path))), StringComparison.OrdinalIgnoreCase)) return evidence;
            log?.Invoke("WARN", "Mission", "Side-mission acceptance evidence missing/stale; no automatic acceptance inferred.");
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Side-mission acceptance unavailable: " + ex.Message); }
        return new();
    }

    public Entry? Resolve(MissionDefinition mission) => Version == 1 &&
        mission is { AcceptMode: 2, RequirePrev: false } &&
        (mission.MissionType is 1 or 2 || mission.MissionType == 4 && mission.EpisodeId == "episode_gpl_2")
        ? Entries.SingleOrDefault(e => e.MissionId == mission.MissionId && e.SceneId == mission.SceneId &&
            e.AcceptMode == 2 && e.SourceJsonSha256.Length == 64 && e.SourceTailSha256.Length == 64 &&
            !string.IsNullOrEmpty(e.Condition.TargetId) &&
            e.Condition is { CompareOp: 0 } and (
                { Type: "CheckQuestState" or "CheckMissionState", TargetState: 3 } or
                { Type: "CheckUnlockTech", TargetState: 0 } or
                { Type: "CheckMissionSucceedId", TargetState: >= 0 })) : null;
}
