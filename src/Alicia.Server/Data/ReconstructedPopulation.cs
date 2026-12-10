using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;

namespace Alicia.Server.Data;

public sealed record PopulationDemand(ulong Id, string Source);
public sealed record DialogReplacement(string DialogId, string ActorId, int EntityType);

// User-authorized reconstruction, not an original-server existence table.
// Restores reviewed placements without changing their transforms.
public sealed class ReconstructedPopulation
{
    private sealed record ReviewedNpc(ulong Id, string Template);
    private sealed record ReviewedGroup(string Scene, string? Mission, string SourceFile, List<ReviewedNpc> Npcs,
        string? CompletedQuest = null);
    private readonly List<ReviewedGroup> _reviewedGroups = [];

    public List<DialogReplacement> Replacements { get; } = [];
    public HashSet<string> OriginalPublicActorDemands { get; } = new(StringComparer.Ordinal);

    public static ReconstructedPopulation Load(string assetsRoot, Action<string, string, string>? log = null)
    {
        var result = new ReconstructedPopulation();
        string reviewedPath = Path.Combine(assetsRoot, "config", "reviewed_npc_population.json");
        try
        {
            if (Alicia.Core.Server.AssetFs.FileExists(reviewedPath))
                result._reviewedGroups.AddRange(JsonSerializer.Deserialize<List<ReviewedGroup>>(Alicia.Core.Server.AssetFs.ReadAllText(reviewedPath)) ?? []);
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load reviewed NPC population: {ex.Message}");
        }

        string directory = Path.Combine(assetsRoot, "config", "dialog");
        if (!Alicia.Core.Server.AssetFs.DirectoryExists(directory)) return result;
        foreach (string path in Alicia.Core.Server.AssetFs.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal))
        {
            using var json = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
            if (!json.RootElement.TryGetProperty("derivedData", out var data)) continue;
            if (data.TryGetProperty("actors", out var publicActors))
                foreach (var actor in publicActors.EnumerateArray())
                    if (actor.TryGetProperty("actorId", out var publicId) && publicId.GetString() is { } originalId)
                        result.OriginalPublicActorDemands.Add(originalId);
            if (!data.TryGetProperty("privateActors", out var replacements) || replacements.GetArrayLength() == 0 ||
                !data.TryGetProperty("hideActors", out var hidden)) continue;
            foreach (var actor in hidden.EnumerateArray())
                if (actor.TryGetProperty("actorId", out var id) && !string.IsNullOrEmpty(id.GetString()) &&
                    actor.TryGetProperty("actorType", out var type) && type.TryGetInt32(out int kind))
                    result.Replacements.Add(new(Path.GetFileNameWithoutExtension(path), id.GetString()!, kind));
        }
        return result;
    }

    public List<PopulationDemand> Resolve(SceneData scene, MissionManager missions, MissionConfigLoader catalog,
        ICollection<string>? issues = null)
    {
        var demands = ResolveReviewed(scene, missions, catalog, issues);
        var entities = scene.Npcs.Cast<LvEntityBase>().Concat(scene.Interactives).Concat(scene.Enemies).ToList();
        foreach (var active in missions.ActiveMissions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(active.MissionId);
            if (definition == null || (!string.IsNullOrEmpty(definition.SceneId) && definition.SceneId != scene.SceneId)) continue;
            var retired = RetiredReplacementTemplates(definition, missions, catalog, entities);
            var dialogs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var quest in definition.Quests)
            {
                if (!string.IsNullOrEmpty(quest.CompletionDialogId)) dialogs.Add(quest.CompletionDialogId);
                foreach (var objective in quest.Objectives) CollectDialogs(objective.Condition, dialogs);
            }
            foreach (var replacement in Replacements.Where(r => dialogs.Contains(r.DialogId)))
            {
                if (OriginalPublicActorDemands.Contains(replacement.ActorId) ||
                    retired.Contains((replacement.ActorId, replacement.EntityType))) continue;
                var matches = entities.Where(e => e.BelongLevelScriptId == 0 && e.EntityDataIdKey == replacement.ActorId &&
                    e.EntityType == replacement.EntityType).ToList();
                if (matches.Count == 1)
                {
                    demands.Add(new(matches[0].LevelLogicId,
                        $"reconstructed:mission={active.MissionId};dialog={replacement.DialogId};replacement={replacement.ActorId}"));
                }
                else if (matches.Count > 1 && TryDisambiguate(matches, scene, active.MissionId, definition, replacement.DialogId, missions, out var unique, out string method))
                {
                    demands.Add(new(unique.LevelLogicId,
                        $"reconstructed:mission={active.MissionId};dialog={replacement.DialogId};replacement={replacement.ActorId};disambiguated={method}"));
                }
                else if (issues != null && issues.Count < 128)
                {
                    issues.Add($"mission={active.MissionId};dialog={replacement.DialogId};actor={replacement.ActorId};matches={matches.Count}: missing or ambiguous unowned placement; no inferred spawn.");
                }
            }
        }
        return demands;
    }

    internal List<PopulationDemand> ResolveReviewed(SceneData scene, MissionManager missions, MissionConfigLoader catalog,
        ICollection<string>? issues = null)
    {
        var demands = new List<PopulationDemand>();
        foreach (var group in _reviewedGroups.Where(g => g.Scene == scene.SceneId))
        {
            if (group.Npcs is not { Count: > 0 } ||
                (group.Mission is { } mission &&
                    (catalog.Get(mission)?.SceneId != scene.SceneId || missions.GetScriptMissionState(mission) != 2)) ||
                (group.CompletedQuest is { } quest && missions.GetScriptQuestState(quest, catalog) != 3))
                continue;

            string gate = group.CompletedQuest is { } completed
                ? $"completed-quest={completed}"
                : $"mission={group.Mission ?? "always"}";
            foreach (var entry in group.Npcs)
            {
                if (scene.NpcsById.GetValueOrDefault(entry.Id) is { DefaultHide: true, BelongLevelScriptId: 0, EntityType: 256 } actor &&
                    actor.SourceFile == group.SourceFile && actor.EntityDataIdKey == entry.Template)
                    demands.Add(new(entry.Id, $"reviewed-npc:source={group.SourceFile};{gate}"));
                else if (issues != null && issues.Count < 128)
                    issues.Add($"reviewed-npc:{scene.SceneId}/{entry.Id}: placement does not match {group.SourceFile}/{entry.Template}.");
            }
        }
        return demands;
    }

    private HashSet<(string ActorId, int EntityType)> RetiredReplacementTemplates(MissionDefinition mission,
        MissionManager missions, MissionConfigLoader catalog, IReadOnlyList<LvEntityBase> entities)
    {
        // The first Valley encounter has its own placements by the stairs. The camp
        // cutscene also lists their templates in hideActors, without using those placements.
        const string encounter = "dlg_e1m5q1";
        if (mission.MissionId != "mission_mai_e1m5" ||
            mission.Quests.SingleOrDefault(q => q.QuestId == "mission_mai_e1m5_q#1") is not
                { Objectives: [{ Condition: { Type: "CheckTalkFinish", DialogId: encounter } }] } quest ||
            !missions.IsQuestCompletedOrPassed(quest.QuestId, catalog))
            return [];

        return Replacements.Where(r => r.DialogId == encounter)
            .Select(r => (r.ActorId, r.EntityType))
            .Distinct()
            .Where(template => entities.Where(e => e.BelongLevelScriptId == 0 &&
                    e.EntityDataIdKey == template.ActorId && e.EntityType == template.EntityType)
                .Take(2).ToArray() is [{ DefaultHide: true }])
            .ToHashSet();
    }

    internal static bool TryDisambiguate(
        IReadOnlyList<LvEntityBase> matches,
        SceneData scene,
        string missionId,
        MissionDefinition definition,
        string dialogId,
        MissionManager missions,
        out LvEntityBase resolved,
        out string method)
    {
        var bySource = matches.Where(e => SourceFileMatchesMission(e.SourceFile, missionId)).ToList();
        if (bySource.Count == 1)
        {
            resolved = bySource[0];
            method = $"source-file:{resolved.SourceFile}";
            return true;
        }

        var pool = bySource.Count > 1 ? bySource : matches;
        var areas = CollectMissionAreaInteractives(scene, definition, dialogId, missions);
        if (areas.Count > 0)
        {
            var byArea = pool.Where(e => areas.Any(area =>
                SceneTriggerGeometry.Contains(area, new Vector(e.Position.X, e.Position.Y, e.Position.Z)))).ToList();
            if (byArea.Count == 1)
            {
                resolved = byArea[0];
                method = "mission-area";
                return true;
            }
        }

        resolved = null!;
        method = string.Empty;
        return false;
    }

    internal static bool SourceFileMatchesMission(string? sourceFile, string missionId)
    {
        if (string.IsNullOrWhiteSpace(sourceFile) || string.IsNullOrWhiteSpace(missionId))
            return false;
        string stem = Path.GetFileNameWithoutExtension(sourceFile).ToLowerInvariant();
        string mId = missionId.ToLowerInvariant();

        if (mId.StartsWith("mission_mai_", StringComparison.Ordinal))
        {
            string code = mId["mission_mai_".Length..];
            if (ContainsToken(stem, "_side_" + code) || ContainsToken(stem, "_sid_" + code))
                return false;
            return ContainsToken(stem, "_submission_" + code) ||
                   ContainsToken(stem, "_sub_mission_" + code) ||
                   ContainsToken(stem, "_sub_" + code);
        }

        if (mId.StartsWith("mission_sid_", StringComparison.Ordinal))
        {
            string code = mId["mission_sid_".Length..];
            return ContainsToken(stem, "_sub_mission_sid_" + code) ||
                   ContainsToken(stem, "_sub_side_" + code) ||
                   ContainsToken(stem, "_sub_sid_" + code) ||
                   ContainsToken(stem, "_side_" + code) ||
                   ContainsToken(stem, "_sid_" + code);
        }

        string shortId = mId.StartsWith("mission_", StringComparison.Ordinal) ? mId["mission_".Length..] : mId;
        return ContainsToken(stem, "_" + mId) || ContainsToken(stem, "_" + shortId);
    }

    private static bool ContainsToken(string haystack, string token)
    {
        int idx = 0;
        while ((idx = haystack.IndexOf(token, idx, StringComparison.Ordinal)) >= 0)
        {
            int end = idx + token.Length;
            if (end == haystack.Length || !char.IsLetterOrDigit(haystack[end]))
                return true;
            idx = end;
        }
        return false;
    }

    private static List<LvInteractive> CollectMissionAreaInteractives(
        SceneData scene, MissionDefinition definition, string dialogId, MissionManager missions)
    {
        var focused = new List<LvInteractive>();
        var allMission = new List<LvInteractive>();
        foreach (var quest in definition.Quests)
        {
            bool isFocused = missions.IsQuestProcessing(quest.QuestId) || QuestReferencesDialog(quest, dialogId);
            var areaIds = new HashSet<string>(StringComparer.Ordinal);
            if (!string.IsNullOrEmpty(quest.EnterMissionAreaId) &&
                (string.IsNullOrEmpty(quest.MissionAreaLevelId) || string.Equals(quest.MissionAreaLevelId, scene.SceneId, StringComparison.OrdinalIgnoreCase)))
                areaIds.Add(quest.EnterMissionAreaId);
            foreach (var obj in quest.Objectives) CollectAreas(obj.Condition, scene.SceneId, areaIds);
            foreach (string areaId in areaIds)
            {
                if (scene.FindInteractiveByMissionArea(areaId) is { } area)
                {
                    if (isFocused && !focused.Contains(area)) focused.Add(area);
                    if (!allMission.Contains(area)) allMission.Add(area);
                }
            }
        }
        return focused.Count > 0 ? focused : allMission;
    }

    private static bool QuestReferencesDialog(QuestDefinition quest, string dialogId)
    {
        if (string.Equals(quest.CompletionDialogId, dialogId, StringComparison.Ordinal)) return true;
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var obj in quest.Objectives) CollectDialogs(obj.Condition, set);
        return set.Contains(dialogId);
    }

    private static void CollectDialogs(ConditionDefinition? condition, HashSet<string> dialogs)
    {
        if (condition == null) return;
        if (!string.IsNullOrEmpty(condition.DialogId)) dialogs.Add(condition.DialogId);
        foreach (var child in condition.SubConditions) CollectDialogs(child, dialogs);
    }

    private static void CollectAreas(ConditionDefinition? condition, string sceneId, HashSet<string> areaIds)
    {
        if (condition == null) return;
        if (!string.IsNullOrEmpty(condition.AreaId) &&
            (string.IsNullOrEmpty(condition.SceneId) || string.Equals(condition.SceneId, sceneId, StringComparison.OrdinalIgnoreCase)))
            areaIds.Add(condition.AreaId);
        foreach (var child in condition.SubConditions) CollectAreas(child, sceneId, areaIds);
    }
}
