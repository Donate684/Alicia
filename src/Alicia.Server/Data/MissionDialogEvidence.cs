using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class MissionDialogEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public string MissionId { get; init; } = "";
        public string QuestId { get; init; } = "";
        public string DialogId { get; init; } = "";
        public string SceneId { get; init; } = "";
        public string SourceJsonSha256 { get; init; } = "";
        public string SourceTailSha256 { get; init; } = "";
    }

    public static MissionDialogEvidence Load(string root, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(MissionDialogEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-dialog-evidence.json");
            var evidence = stream == null ? null : JsonSerializer.Deserialize<MissionDialogEvidence>(stream);
            string file = Path.Combine(root, "config", "missions_catalog.json");
            if (evidence?.Version == 1 && Alicia.Core.Server.AssetFs.FileExists(file) && string.Equals(evidence.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(file))), StringComparison.OrdinalIgnoreCase)) return evidence;
            log?.Invoke("WARN", "Mission", "Dialog completion evidence missing/stale; source regeneration required.");
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Dialog completion evidence unavailable: " + ex.Message); }
        return new();
    }

    public string? Resolve(MissionDefinition owner, QuestDefinition quest, string? scene)
    {
        if (Version != 1 || quest is not { AutoSucceed: true, Hidden: false, Objectives.Count: 0 }) return null;
        var entry = Entries.FirstOrDefault(e => e.MissionId == owner.MissionId && e.QuestId == quest.QuestId);
        if (entry == null || entry.SourceJsonSha256.Length != 64 || entry.SourceTailSha256.Length != 64 ||
            string.IsNullOrEmpty(entry.SceneId) || (!string.IsNullOrEmpty(scene) &&
            !string.Equals(entry.SceneId, scene, StringComparison.OrdinalIgnoreCase))) return null;
        return entry.DialogId;
    }
}
