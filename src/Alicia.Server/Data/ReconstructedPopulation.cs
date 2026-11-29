using System.Text.Json;
using Alicia.Server.Game;

namespace Alicia.Server.Data;

public sealed record PopulationDemand(ulong Id, string Source);
public sealed record DialogReplacement(string DialogId, string ActorId, int EntityType);

// User-authorized reconstruction, not an original-server existence table.
// All scenes use the same data links; no actor IDs or coordinates are patched.
public sealed class ReconstructedPopulation
{
    public List<DialogReplacement> Replacements { get; } = [];
    public HashSet<string> OriginalPublicActorDemands { get; } = new(StringComparer.Ordinal);

    public static ReconstructedPopulation Load(string assetsRoot)
    {
        var result = new ReconstructedPopulation();
        string directory = Path.Combine(assetsRoot, "config", "dialog");
        if (!Directory.Exists(directory)) return result;
        foreach (string path in Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal))
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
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
        var demands = new List<PopulationDemand>();
        var entities = scene.Npcs.Cast<LvEntityBase>().Concat(scene.Interactives).Concat(scene.Enemies).ToList();
        foreach (var active in missions.ActiveMissions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(active.MissionId);
            if (definition == null || (!string.IsNullOrEmpty(definition.SceneId) && definition.SceneId != scene.SceneId)) continue;
            var dialogs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var quest in definition.Quests)
            {
                if (!string.IsNullOrEmpty(quest.CompletionDialogId)) dialogs.Add(quest.CompletionDialogId);
                foreach (var objective in quest.Objectives) Collect(objective.Condition);
            }
            foreach (var replacement in Replacements.Where(r => dialogs.Contains(r.DialogId)))
            {
                if (OriginalPublicActorDemands.Contains(replacement.ActorId)) continue;
                var matches = entities.Where(e => e.BelongLevelScriptId == 0 && e.EntityDataIdKey == replacement.ActorId &&
                    e.EntityType == replacement.EntityType).ToList();
                // Ambiguous placements need original ownership; never pick one
                // arbitrarily or duplicate a character at several positions.
                if (matches.Count == 1)
                    demands.Add(new(matches[0].LevelLogicId,
                        $"reconstructed:mission={active.MissionId};dialog={replacement.DialogId};replacement={replacement.ActorId}"));
                else if (issues != null && issues.Count < 128)
                    issues.Add($"mission={active.MissionId};dialog={replacement.DialogId};actor={replacement.ActorId};matches={matches.Count}: missing or ambiguous unowned placement; no inferred spawn.");
            }
            void Collect(ConditionDefinition? condition)
            {
                if (condition == null) return;
                if (!string.IsNullOrEmpty(condition.DialogId)) dialogs.Add(condition.DialogId);
                foreach (var child in condition.SubConditions) Collect(child);
            }
        }
        return demands;
    }
}
