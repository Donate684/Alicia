using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

/// <summary>Reviewed routes, separate from the original dictionaries and ID spelling.
/// A route describes the main path and independently activated content branches.
/// It does not satisfy objectives or repair an already advanced save.</summary>
public sealed class MissionRouteDefinition
{
    public string MissionId { get; init; } = "";
    public string Provenance { get; init; } = "";
    public string? NextMissionId { get; init; }
    public List<string> MainQuestIds { get; init; } = [];
    public List<Branch> Branches { get; init; } = [];
    public Dictionary<string, int> CompletionResults { get; init; } = new(StringComparer.Ordinal);

    public sealed class Branch
    {
        public string QuestId { get; init; } = "";
        public string StartAfterQuestId { get; init; } = "";
        public bool ServerConditionOnly { get; init; }
        public string Rationale { get; init; } = "";
    }

    public bool IsMain(string questId) => MainQuestIds.Contains(questId, StringComparer.Ordinal);
    public bool IsServerConditionOnly(string questId) =>
        Branches.Any(b => b.QuestId == questId && b.ServerConditionOnly);

    // Complete classification prevents silently dropping original hidden/auxiliary
    // content. Every branch must have one start and reach the main path backwards.
    public bool IsValidFor(MissionDefinition mission)
    {
        if (mission.MissionId != MissionId || string.IsNullOrWhiteSpace(Provenance) || MainQuestIds.Count < 2)
            return false;
        var all = MainQuestIds.Concat(Branches.Select(b => b.QuestId)).ToList();
        if (all.Distinct(StringComparer.Ordinal).Count() != all.Count ||
            !all.ToHashSet(StringComparer.Ordinal).SetEquals(mission.Quests.Select(q => q.QuestId))) return false;
        if (MainQuestIds.Any(id => mission.Quests.Single(q => q.QuestId == id).Hidden)) return false;
        if (mission.CompletionQuestId is { Length: > 0 } terminal && terminal != MainQuestIds[^1]) return false;
        if (CompletionResults.Any(result => result.Value < 0 ||
            result.Key != MainQuestIds[^1] && !Branches.Any(b => b.QuestId == result.Key && !b.ServerConditionOnly) ||
            Branches.Any(b => b.StartAfterQuestId == result.Key))) return false;
        foreach (var branch in Branches)
        {
            if (string.IsNullOrWhiteSpace(branch.Rationale) || branch.StartAfterQuestId == MainQuestIds[^1]) return false;
            var seen = new HashSet<string>(StringComparer.Ordinal) { branch.QuestId };
            string parent = branch.StartAfterQuestId;
            while (!IsMain(parent))
            {
                if (!seen.Add(parent)) return false;
                var predecessor = Branches.FirstOrDefault(b => b.QuestId == parent);
                if (predecessor == null) return false;
                parent = predecessor.StartAfterQuestId;
            }
            if (branch.ServerConditionOnly)
            {
                var quest = mission.Quests.Single(q => q.QuestId == branch.QuestId);
                if (quest.Objectives.Count == 0 || quest.Objectives.Any(o =>
                        !string.IsNullOrEmpty(o.DescriptionKey) || !IsServerCondition(o.Condition))) return false;
            }
        }
        return true;
    }

    private static bool IsServerCondition(ConditionDefinition? condition) => condition != null &&
        (condition.Type is "CheckTalkFinish" or "ReachDestination" or "CheckQuestState" or "CheckMissionState" ||
         condition.Type == "CombineCondition" && condition.SubConditions.Count > 0 &&
         condition.SubConditions.All(IsServerCondition));

    public static void Apply(string root, MissionConfigLoader catalog, Action<string, string, string>? log)
    {
        try
        {
            using var stream = typeof(MissionRouteDefinition).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-routes.json");
            var file = stream == null ? null : JsonSerializer.Deserialize<RouteFile>(stream);
            string path = Path.Combine(root, "config", "missions_catalog.json");
            if (file?.Version != 1 || !Alicia.Core.Server.AssetFs.FileExists(path) || !string.Equals(file.CatalogSha256,
                    Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(path))), StringComparison.OrdinalIgnoreCase))
            {
                log?.Invoke("WARN", "Mission", "Reviewed mission routes missing/stale; no route override applied.");
                return;
            }
            foreach (var group in file.Routes.GroupBy(r => r.MissionId, StringComparer.Ordinal))
            {
                var route = group.First(); var mission = catalog.Get(route.MissionId);
                if (group.Count() != 1 || mission == null || !route.IsValidFor(mission) ||
                    route.NextMissionId is { } nextId && (nextId == mission.MissionId ||
                        catalog.Get(nextId) is not { } next || next.EpisodeId != mission.EpisodeId) ||
                    mission.Quests.Any(q => catalog.GetQuestOwner(q.QuestId) != mission))
                {
                    log?.Invoke("WARN", "Mission", $"Invalid reviewed route '{route.MissionId}'; original definitions retained.");
                    continue;
                }
                mission.Route = route;
                log?.Invoke("INFO", "Mission", $"Reviewed route '{route.MissionId}': {route.MainQuestIds.Count} main stages, {route.Branches.Count} content branches (reconstructed).");
            }
            foreach (var group in file.TravelStages.GroupBy(t => t.WaitingQuestId, StringComparer.Ordinal))
            {
                var travel = group.First();
                if (group.Count() == 1 && travel.IsValidFor(catalog)) catalog.TravelStages.Add(travel);
                else log?.Invoke("WARN", "Mission", $"Invalid reviewed travel '{travel.WaitingQuestId}'; no transport inferred.");
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN", "Mission", "Reviewed mission routes unavailable: " + ex.Message); }
    }

    private sealed class RouteFile
    {
        public int Version { get; init; }
        public string CatalogSha256 { get; init; } = "";
        public List<MissionRouteDefinition> Routes { get; init; } = [];
        public List<MissionTravelDefinition> TravelStages { get; init; } = [];
    }
}
