using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{

    public List<int> GetRequiredActiveScriptIds(MissionConfigLoader catalog, string sceneName)
    {
        var ids = new List<int>();
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition?.ScriptId is int sid &&
                    string.Equals(obj.Condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    ids.Add(sid);
                }
            }
        }
        return ids;
    }

    public List<string> GetRequiredGuideGroupIds(
        MissionConfigLoader catalog, GuideConfigLoader? guides = null, string? sceneName = null)
    {
        var ids = new List<string>();
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            foreach (var obj in qDef.Objectives)
                CollectGuideGroupIds(obj.Condition, ids);
        }
        if (guides != null)
        {
            foreach (var trigger in guides.QuestTriggers)
            {
                if (!IsQuestProcessing(trigger.QuestId) ||
                    string.IsNullOrWhiteSpace(trigger.GuideGroupId) ||
                    _completedGuideGroups.Contains(trigger.GuideGroupId) ||
                    (!string.IsNullOrEmpty(trigger.SceneId) &&
                     !string.Equals(trigger.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)))
                    continue;
                if (!ids.Contains(trigger.GuideGroupId, StringComparer.Ordinal))
                    ids.Add(trigger.GuideGroupId);
            }
        }
        return ids;
    }

    private void CollectGuideGroupIds(ConditionDefinition? cond, List<string> ids)
    {
        if (cond == null) return;
        if (cond.Type == "CheckGuideGroupComplete" &&
            !string.IsNullOrEmpty(cond.GuideGroupId) &&
            !_completedGuideGroups.Contains(cond.GuideGroupId) &&
            !ids.Contains(cond.GuideGroupId, StringComparer.Ordinal))
        {
            ids.Add(cond.GuideGroupId);
        }
        foreach (var sub in cond.SubConditions)
            CollectGuideGroupIds(sub, ids);
    }

    public List<string> GetRequiredMissionAreaIds(
        MissionConfigLoader catalog, string sceneName, GuideConfigLoader? guides = null)
    {
        var areas = new List<string>();
        areas.AddRange(GetPendingAreaStarts(catalog, sceneName).Select(q => q.EnterMissionAreaId!));
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            if (!string.IsNullOrEmpty(qDef.EnterMissionAreaId) &&
                (string.IsNullOrEmpty(qDef.MissionAreaLevelId) || string.Equals(qDef.MissionAreaLevelId, sceneName, StringComparison.OrdinalIgnoreCase)))
            {
                areas.Add(qDef.EnterMissionAreaId);
            }

            foreach (var obj in qDef.Objectives)
            {
                CollectAreaIds(obj.Condition, sceneName, areas);
            }
        }
        if (guides != null)
        {
            var requiredGuides = GetRequiredGuideGroupIds(catalog, guides, sceneName);
            foreach (var requirement in guides.SceneRequirements)
            {
                if (!string.Equals(requirement.SceneId, sceneName, StringComparison.OrdinalIgnoreCase) ||
                    !requiredGuides.Contains(requirement.GuideGroupId, StringComparer.Ordinal))
                    continue;
                foreach (string areaId in requirement.MissionAreaIds)
                    if (!string.IsNullOrWhiteSpace(areaId) && !areas.Contains(areaId, StringComparer.Ordinal))
                        areas.Add(areaId);
            }
        }
        return areas;
    }

    private static void CollectAreaIds(ConditionDefinition? cond, string sceneName, List<string> areas)
    {
        if (cond == null) return;
        if (!string.IsNullOrEmpty(cond.AreaId) &&
            (string.IsNullOrEmpty(cond.SceneId) || string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)))
        {
            areas.Add(cond.AreaId);
        }
        foreach (var sub in cond.SubConditions)
            CollectAreaIds(sub, sceneName, areas);
    }

    public List<ulong> GetRequiredEnemyIds(MissionConfigLoader catalog, string sceneName)
    {
        var enemies = new List<ulong>();
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            int sep = q.QuestId.IndexOf("_q#", StringComparison.Ordinal);
            string? missionScene = sep > 0 ? catalog.Get(q.QuestId[..sep])?.SceneId : null;
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            foreach (var obj in qDef.Objectives)
                CollectEnemyIds(obj.Condition, sceneName, missionScene, enemies);
            // Some original stages finish by collecting guarded supplies rather
            // than counting kills. Their reconstructed encounter is explicit data.
            if (string.Equals(qDef.LevelId ?? qDef.MissionAreaLevelId ?? missionScene, sceneName,
                    StringComparison.OrdinalIgnoreCase))
                enemies.AddRange(qDef.RequiredEnemyIds.Where(id => id > 0));
        }
        return enemies;
    }

    private static void CollectEnemyIds(ConditionDefinition? cond, string sceneName, string? missionScene, List<ulong> enemies)
    {
        if (cond == null) return;
        if (cond.Type == "KillSpecificEnemy")
        {
            string? condScene = !string.IsNullOrEmpty(cond.SceneId) ? cond.SceneId : missionScene;
            if (string.IsNullOrEmpty(condScene) || string.Equals(condScene, sceneName, StringComparison.OrdinalIgnoreCase))
            {
                if (cond.TargetId is int tid && tid > 0) enemies.Add((ulong)tid);
                foreach (int id in cond.TargetIds)
                {
                    if (id > 0) enemies.Add((ulong)id);
                }
            }
        }
        foreach (var sub in cond.SubConditions)
            CollectEnemyIds(sub, sceneName, missionScene, enemies);
    }

    public List<string> GetRequiredItemIds(MissionConfigLoader catalog, string sceneName)
    {
        var items = new List<string>();
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            int sep = q.QuestId.IndexOf("_q#", StringComparison.Ordinal);
            string? missionScene = sep > 0 ? catalog.Get(q.QuestId[..sep])?.SceneId : null;
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            string? questScene = !string.IsNullOrEmpty(qDef.LevelId) ? qDef.LevelId : missionScene;
            foreach (var obj in qDef.Objectives)
                CollectItemIds(obj.Condition, sceneName, questScene, items);
        }
        return items;
    }

    private static void CollectItemIds(ConditionDefinition? cond, string sceneName, string? fallbackScene, List<string> items)
    {
        if (cond == null) return;
        if (cond.Type is "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem" &&
            !string.IsNullOrEmpty(cond.ItemId))
        {
            string? condScene = !string.IsNullOrEmpty(cond.SceneId) ? cond.SceneId : fallbackScene;
            if (string.IsNullOrEmpty(condScene) || string.Equals(condScene, sceneName, StringComparison.OrdinalIgnoreCase))
                items.Add(cond.ItemId);
        }
        foreach (var sub in cond.SubConditions)
            CollectItemIds(sub, sceneName, fallbackScene, items);
    }

    private static int GetRequiredObjectiveTargetCount(QuestDefinition? qDef, string conditionId)
    {
        var cond = qDef?.Objectives.FirstOrDefault(o =>
            o.Condition != null && string.Equals(o.Condition.ConditionId, conditionId, StringComparison.Ordinal))?.Condition;
        if (cond is { Type: "CombineCondition", SubConditions.Count: > 0 } && !IsOrCombine(cond))
            return cond.SubConditions.Count;
        if (cond is { Type: "KillSpecificEnemy", TargetIds.Count: > 0 })
        {
            int distinctPositive = cond.TargetIds.Where(id => id > 0).Distinct().Count();
            if (distinctPositive > 0) return distinctPositive;
        }
        if (cond is { Type: "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem" })
        {
            return Math.Max(1, cond.TargetInt ?? 1);
        }
        return 1;
    }
}
