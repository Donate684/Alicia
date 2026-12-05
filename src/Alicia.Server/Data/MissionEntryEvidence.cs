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
        public bool ReviewedNoClientStartTrigger { get; init; }
        public string Provenance { get; init; } = "";
        public string MissionId { get; init; } = "";
        public string QuestId { get; init; } = "";
        public string SceneId { get; init; } = "";
        public string PreviousQuestId { get; init; } = "";
        public string SuccessorQuestId { get; init; } = "";
        public int TriggerReason { get; init; }
        public List<string> LinkedHiddenQuestIds { get; init; } = [];
        public List<int> ClientActionPorts { get; init; } = [];
        public string SourceJsonSha256 { get; init; } = "";
        public string SourceTailSha256 { get; init; } = "";
        public List<string> Reasons { get; init; } = [];
        public MonitorCondition? MonitorCondition { get; init; }
    }

    public sealed class MonitorCondition
    {
        public string QuestId { get; init; } = "";
        public string ConditionId { get; init; } = "";
        public string TargetMissionId { get; init; } = "";
        public int TargetState { get; init; }
        public int CompareOp { get; init; }
    }

    // Original monitor comparers were omitted by the old catalog importer.
    // Keep this projection source/catalog-bound, rather than changing shared defaults.
    public int? ResolveMonitorComparer(ConditionDefinition condition, MissionConfigLoader catalog)
    {
        var entry = Entries.SingleOrDefault(e => e.MonitorCondition?.ConditionId == condition.ConditionId);
        if (entry?.MonitorCondition is not { } monitor || !IsVerified(entry.QuestId, entry.SceneId, catalog) ||
            monitor.CompareOp is not (0 or 1) || monitor.TargetState != 3 ||
            !entry.LinkedHiddenQuestIds.Contains(monitor.QuestId) || condition.Type != "CheckMissionState" ||
            condition.TargetMissionId != monitor.TargetMissionId || condition.TargetInt != monitor.TargetState ||
            catalog.GetQuestOwner(monitor.QuestId)?.MissionId != entry.MissionId) return null;
        return monitor.CompareOp;
    }

    public static MissionEntryEvidence Load(string root, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(MissionEntryEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-entry-evidence.json");
            var evidence = stream == null ? null : JsonSerializer.Deserialize<MissionEntryEvidence>(stream);
            string path = Path.Combine(root, "config", "missions_catalog.json");
            string hash = Alicia.Core.Server.AssetFs.FileExists(path) ? Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(path))) : "";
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

    public bool IsVerified(string questId, string sceneName, MissionConfigLoader catalog) =>
        IsVerified(questId, sceneName, catalog.GetQuestOwner(questId));

    internal bool IsVerified(string questId, string sceneName, MissionDefinition? owner)
    {
        if (Version != 1 || owner == null || !string.Equals(owner.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return false;
        var entry = Entries.FirstOrDefault(e => e.QuestId == questId && e.MissionId == owner.MissionId);
        if (entry == null || entry.Reasons.Count != 0 || entry.ClientActionPorts.Count != 0 ||
            entry.SourceJsonSha256.Length != 64 || entry.SourceTailSha256.Length != 64 ||
            !string.Equals(entry.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return false;
        var visible = owner.ProgressionQuests.Where(q => !q.Hidden).ToList();
        int index = visible.FindIndex(q => q.QuestId == questId);
        if (index < 0 || index + 1 >= visible.Count ||
            (index == 0 ? entry.PreviousQuestId != "" : entry.PreviousQuestId != visible[index - 1].QuestId)) return false;
        var setup = visible[index];
        var successor = visible[index + 1];
        if (setup.NextHiddenQuestNum != entry.LinkedHiddenQuestIds.Count) return false;
        var linked = owner.Route?.Branches.Where(b => b.StartAfterQuestId == questId &&
            owner.Quests.Any(q => q.QuestId == b.QuestId && q.Hidden)).Select(b => b.QuestId) ??
            (entry.ReviewedLinkedHidden && !string.IsNullOrWhiteSpace(entry.Provenance) &&
             entry.LinkedHiddenQuestIds.Distinct().Count() == entry.LinkedHiddenQuestIds.Count &&
             entry.LinkedHiddenQuestIds.All(id => owner.Quests.Any(q => q.QuestId == id && q.Hidden))
                ? entry.LinkedHiddenQuestIds : []);
        if (!entry.LinkedHiddenQuestIds.ToHashSet(StringComparer.Ordinal).SetEquals(linked)) return false;
        bool supportedTrigger = entry.TriggerReason is 1 or 3 or 4 ||
            entry.TriggerReason == 0 && entry.ReviewedNoClientStartTrigger &&
            entry.LinkedHiddenQuestIds.Count == 0 && !string.IsNullOrWhiteSpace(entry.Provenance) &&
            !string.IsNullOrEmpty(successor.EnterMissionAreaId) &&
            successor.Objectives.Any(o => o.Condition is { Type: "ReachDestination" } destination &&
                destination.SceneId == sceneName && destination.AreaId == successor.EnterMissionAreaId);
        return successor.QuestId == entry.SuccessorQuestId &&
            setup.TriggerReason == entry.TriggerReason && supportedTrigger &&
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
