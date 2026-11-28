using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public MissionUpdateResult EvaluateCurrentMissionAreas(string sceneName, Vector leaderPosition,
        SceneData? scene, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        if (scene == null || !string.Equals(scene.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return result;
        // Area-started quests and ReachDestination objectives are separate mechanisms.
        // A mission without a default entry still needs its active destination checked.
        foreach (string areaId in GetRequiredMissionAreaIds(catalog, sceneName).Distinct().ToList())
        {
            var area = scene.FindInteractiveByMissionArea(areaId);
            if (area != null && ContainsLeader(area, leaderPosition))
                result.AbsorbChild(EvaluateAreaEnteredConditions(sceneName, areaId, catalog, roleInfo));
        }
        return result;
    }

    public MissionUpdateResult EvaluateCurrentInteractiveState(string sceneName,
        Func<ulong, IReadOnlyDictionary<string, DynamicParameter>?> getProperties,
        MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        var ids = new HashSet<ulong>();
        foreach (var quest in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var definition = FindQuestDef(quest.QuestId, catalog);
            if (definition == null) continue;
            foreach (var objective in definition.Objectives)
                CollectCurrentInteractiveIds(objective.Condition, sceneName, ids);
        }
        foreach (ulong id in ids)
            result.AbsorbChild(EvaluateInteractiveConditions(sceneName, id, getProperties, catalog, roleInfo));
        return result;
    }

    private static void CollectCurrentInteractiveIds(ConditionDefinition? condition, string sceneName, HashSet<ulong> ids)
    {
        if (condition == null) return;
        if (condition.Type == "CheckInteractiveBool" && condition.TargetId is > 0 &&
            string.Equals(condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
            ids.Add((ulong)condition.TargetId.Value);
        foreach (var child in condition.SubConditions) CollectCurrentInteractiveIds(child, sceneName, ids);
    }
}
