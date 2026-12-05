using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class RepairConditionEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public string MissionId { get; init; } = "";
        public string QuestId { get; init; } = "";
        public string ConditionId { get; init; } = "";
        public string RepairId { get; init; } = "";
    }

    public static void Apply(string root, MissionConfigLoader catalog, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(RepairConditionEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.repair-condition-evidence.json");
            var data = stream == null ? null : JsonSerializer.Deserialize<RepairConditionEvidence>(stream);
            string file = Path.Combine(root, "config", "missions_catalog.json");
            if (data?.Version != 1 || !Alicia.Core.Server.AssetFs.FileExists(file) || !string.Equals(data.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(file))), StringComparison.OrdinalIgnoreCase))
            { log?.Invoke("WARN", "Mission", "Repair-condition evidence missing/stale; repair objectives unavailable."); return; }
            foreach (var entry in data.Entries)
            {
                var quest = catalog.Get(entry.MissionId)?.Quests.FirstOrDefault(q => q.QuestId == entry.QuestId);
                var condition = quest?.Objectives.Select(o => Find(o.Condition, entry.ConditionId)).FirstOrDefault(c => c != null);
                if (condition?.Type == "CheckRepairBuilding" && !string.IsNullOrEmpty(entry.RepairId)) condition.RepairId = entry.RepairId;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Repair-condition evidence unavailable: " + ex.Message); }
    }

    private static ConditionDefinition? Find(ConditionDefinition? condition, string id) => condition == null || condition.ConditionId == id
        ? condition : condition.SubConditions.Select(c => Find(c, id)).FirstOrDefault(c => c != null);
}
