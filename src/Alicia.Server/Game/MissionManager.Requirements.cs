using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{

    public List<int> GetRequiredActiveScriptIds(MissionConfigLoader catalog, string sceneName)
    {
        var ids = new List<int>();
        if (sceneName == TerrellMission.Map && IsQuestProcessing(TerrellMission.Collect))
            ids.Add(TerrellMission.PatrolOwner);
        // The inspection script listens for 30412.is_on and has no activation shape.
        if (sceneName == RemainingSideMissions.Hub && IsQuestProcessing(RemainingSideMissions.DutyInspect))
            ids.Add(30009);
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            foreach (var obj in qDef.Objectives)
            {
                CollectActiveScriptIds(obj.Condition, sceneName, ids);
            }
        }
        return ids;
    }

    private static void CollectActiveScriptIds(ConditionDefinition? condition, string sceneName, List<int> ids)
    {
        if (condition == null) return;
        if (condition.ScriptId is int sid &&
            string.Equals(condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase) &&
            !ids.Contains(sid))
            ids.Add(sid);
        // CombineCondition carries the script reference on its leaves. The
        // parent has no scene/owner, so it must not stop requirement discovery.
        foreach (var child in condition.SubConditions)
            CollectActiveScriptIds(child, sceneName, ids);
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
            string? missionScene = ResolveQuestOwner(q.QuestId, catalog)?.SceneId;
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
            string? missionScene = ResolveQuestOwner(q.QuestId, catalog)?.SceneId;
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
            if (cond.TargetInt is > 0) return cond.TargetInt.Value;
            int distinctPositive = cond.TargetIds.Where(id => id > 0).Distinct().Count();
            if (distinctPositive > 0) return distinctPositive;
        }
        if (cond is { Type: "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem" })
        {
            return Math.Max(1, cond.TargetInt ?? 1);
        }
        return 1;
    }

    public List<string> GetRequiredDialogIds(MissionConfigLoader catalog, string sceneName)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            if (definition == null) continue;
            foreach (var quest in definition.Quests.Where(q => IsQuestProcessing(q.QuestId)))
            {
                string? scene = quest.LevelId ?? quest.MissionAreaLevelId ?? definition.SceneId;
                if (!string.IsNullOrEmpty(scene) && !string.Equals(scene, sceneName, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var objective in quest.Objectives) CollectDialogIds(objective.Condition, ids);
                if (ResolveCompletionDialog(quest.QuestId, catalog, sceneName) is { Length: > 0 } completion)
                    ids.Add(completion);
            }
        }
        return [.. ids.Order(StringComparer.Ordinal)];
    }

    public string? ResolveCompletionDialog(string questId, MissionConfigLoader catalog, string? sceneName)
    {
        var owner = ResolveQuestOwner(questId, catalog);
        var quest = ResolveQuestDefinition(questId, catalog);
        if (owner == null || quest == null) return null;
        return quest.CompletionDialogId ?? catalog.DialogEvidence.Resolve(owner, quest, sceneName);
    }

    private static void CollectDialogIds(ConditionDefinition? condition, HashSet<string> ids)
    {
        if (condition == null) return;
        if (condition.Type is "CheckTalkFinish" or "CheckRepeatableTalkFinish" && !string.IsNullOrEmpty(condition.DialogId))
            ids.Add(condition.DialogId);
        foreach (var child in condition.SubConditions) CollectDialogIds(child, ids);
    }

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
            if (!FieldCultivationMission.IsPlantQuest(definition.QuestId) && !TerrellMission.IsPlantCheck(definition.QuestId))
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
