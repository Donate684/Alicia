using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class KillConditionEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public string MissionId { get; init; } = "";
        public string QuestId { get; init; } = "";
        public string ConditionId { get; init; } = "";
        public string SceneId { get; init; } = "";
        public int CompareOp { get; init; }
        public int TargetInt { get; init; }
        public List<int> TargetIds { get; init; } = [];
    }
    public static void Apply(string root, MissionConfigLoader catalog, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(KillConditionEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.kill-condition-evidence.json");
            var data = stream == null ? null : JsonSerializer.Deserialize<KillConditionEvidence>(stream);
            string file = Path.Combine(root, "config", "missions_catalog.json");
            if (data?.Version != 1 || !Alicia.Core.Server.AssetFs.FileExists(file) || !string.Equals(data.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(file))), StringComparison.OrdinalIgnoreCase))
            { log?.Invoke("WARN", "Mission", "Kill-condition evidence missing/stale; original count recovery unavailable."); return; }
            foreach (var entry in data.Entries)
            {
                var quest = catalog.Get(entry.MissionId)?.Quests.FirstOrDefault(q => q.QuestId == entry.QuestId);
                var condition = quest?.Objectives.Select(o => Find(o.Condition, entry.ConditionId)).FirstOrDefault(c => c != null);
                if (condition?.Type != "KillSpecificEnemy" || !condition.TargetIds.SequenceEqual(entry.TargetIds) ||
                    entry.TargetInt <= 0 || entry.CompareOp != 3 || string.IsNullOrEmpty(entry.SceneId)) continue;
                condition.TargetInt = entry.TargetInt;
                condition.CompareOp = entry.CompareOp;
                condition.SceneId = entry.SceneId;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Kill-condition evidence unavailable: " + ex.Message); }
    }
    private static ConditionDefinition? Find(ConditionDefinition? condition, string id)
    {
        if (condition == null || condition.ConditionId == id) return condition;
        return condition.SubConditions.Select(c => Find(c, id)).FirstOrDefault(c => c != null);
    }
}
