using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

/// <summary>Generated proof from original typed missions, not a quest-ID patch list.
/// Stale/missing evidence fails closed; an empty objective list alone never permits completion.</summary>
public sealed class MissionEntryEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public bool ReviewedLinkedHidden { get; init; }
        public string Provenance { get; init; } = "";
        public string MissionId { get; init; } = "";
        public string QuestId { get; init; } = "";
        public string SceneId { get; init; } = "";
        public string SuccessorQuestId { get; init; } = "";
        public int TriggerReason { get; init; }
        public List<string> LinkedHiddenQuestIds { get; init; } = [];
        public List<int> ClientActionPorts { get; init; } = [];
        public string SourceJsonSha256 { get; init; } = "";
        public string SourceTailSha256 { get; init; } = "";
        public List<string> Reasons { get; init; } = [];
    }

    public static MissionEntryEvidence Load(string root, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(MissionEntryEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-entry-evidence.json");
            var evidence = stream == null ? null : JsonSerializer.Deserialize<MissionEntryEvidence>(stream);
            string path = Path.Combine(root, "config", "missions_catalog.json");
            string hash = File.Exists(path) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) : "";
            if (evidence?.Version == 1 && string.Equals(hash, evidence.CatalogSha256, StringComparison.OrdinalIgnoreCase))
                return evidence;
            log?.Invoke("WARN", "Mission", "Setup-entry evidence missing/stale; rebuild it from original mission exports. Empty quests will not be skipped.");
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            log?.Invoke("WARN", "Mission", "Setup-entry evidence unavailable: " + ex.Message);
        }
        return new();
    }

    public bool IsVerified(string questId, string sceneName, MissionConfigLoader catalog)
    {
        if (Version != 1) return false;
        var entry = Entries.FirstOrDefault(e => e.QuestId == questId);
        if (entry == null || entry.Reasons.Count != 0 || entry.ClientActionPorts.Count != 0 ||
            entry.SourceJsonSha256.Length != 64 || entry.SourceTailSha256.Length != 64 ||
            !string.Equals(entry.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return false;
        var owner = catalog.GetQuestOwner(questId);
        if (owner?.MissionId != entry.MissionId || !string.Equals(owner.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return false;
        var visible = owner.ProgressionQuests.Where(q => !q.Hidden).Take(2).ToList();
        if (visible.Count != 2 || visible[0].NextHiddenQuestNum != entry.LinkedHiddenQuestIds.Count) return false;
        var linked = owner.Route?.Branches.Where(b => b.StartAfterQuestId == questId &&
            owner.Quests.Any(q => q.QuestId == b.QuestId && q.Hidden)).Select(b => b.QuestId) ??
            (entry.ReviewedLinkedHidden && !string.IsNullOrWhiteSpace(entry.Provenance) &&
             entry.LinkedHiddenQuestIds.Distinct().Count() == entry.LinkedHiddenQuestIds.Count &&
             entry.LinkedHiddenQuestIds.All(id => owner.Quests.Any(q => q.QuestId == id && q.Hidden))
                ? entry.LinkedHiddenQuestIds : []);
        if (!entry.LinkedHiddenQuestIds.ToHashSet(StringComparer.Ordinal).SetEquals(linked)) return false;
        return visible.Count == 2 && visible[0].QuestId == questId && visible[1].QuestId == entry.SuccessorQuestId &&
            visible[0].TriggerReason == entry.TriggerReason && entry.TriggerReason is 1 or 3 or 4 &&
            owner.CompletionQuestId != questId;
    }

    public List<QuestDefinition>? ReviewedHiddenFor(string questId, MissionConfigLoader catalog)
    {
        var entry = Entries.SingleOrDefault(e => e.QuestId == questId && e.ReviewedLinkedHidden);
        if (entry == null || !IsVerified(questId, entry.SceneId, catalog)) return null;
        var owner = catalog.GetQuestOwner(questId)!;
        return entry.LinkedHiddenQuestIds.Select(id => owner.Quests.Single(q => q.QuestId == id)).ToList();
    }
}
