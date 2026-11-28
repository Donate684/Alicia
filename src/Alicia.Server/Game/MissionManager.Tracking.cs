using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public List<ulong> GetRequiredTrackingEntityIds(MissionConfigLoader catalog, string sceneName, SceneData scene)
    {
        var ids = new HashSet<ulong>();
        if (!string.Equals(scene.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return [];
        // Resolve through the owning mission, not a guessed "_q#" name split:
        // factory/side quests also use #30, #q2 and _q2_1 identifiers.
        foreach (var definition in _missions.Values.Where(m => m.MissionState == 2)
                     .SelectMany(m => catalog.Get(m.MissionId)?.Quests ?? [])
                     .Where(q => IsQuestProcessing(q.QuestId)))
        {
            foreach (var condition in definition.Objectives.Select(o => o.Condition))
                CollectInteractiveTargets(condition, sceneName, scene, ids);
            foreach (var tracking in definition.Objectives.SelectMany(o => o.Tracking))
            {
                if (!string.Equals(tracking.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) continue;
                if (tracking.Type == "EntityTrackingInfo" && tracking.EntityId != 0 &&
                    (scene.InteractivesById.ContainsKey(tracking.EntityId) || scene.EnemiesById.ContainsKey(tracking.EntityId) ||
                     scene.NpcsById.ContainsKey(tracking.EntityId)))
                    ids.Add(tracking.EntityId);
                else if (tracking.Type == "NPCTrackingInfo" && !string.IsNullOrEmpty(tracking.NpcId))
                    foreach (var npc in scene.Npcs.Where(n => n.EntityDataIdKey == tracking.NpcId))
                        ids.Add(npc.LevelLogicId);
                // Position tracking is already fully defined in the client asset: no actor to spawn.
            }
        }
        return [.. ids.Order()];
    }

    private static void CollectInteractiveTargets(ConditionDefinition? condition, string sceneName,
        SceneData scene, HashSet<ulong> ids)
    {
        if (condition == null) return;
        if (condition.Type == "CheckInteractiveBool" && condition.TargetId is > 0 &&
            string.Equals(condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase) &&
            scene.InteractivesById.ContainsKey((ulong)condition.TargetId.Value))
            ids.Add((ulong)condition.TargetId.Value);
        foreach (var child in condition.SubConditions)
            CollectInteractiveTargets(child, sceneName, scene, ids);
    }
}
