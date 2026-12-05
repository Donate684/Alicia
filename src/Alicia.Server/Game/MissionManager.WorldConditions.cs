using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    /// <summary>
    /// Evaluates active quest item conditions (bag + depots) and updates objective progress/completion.
    /// </summary>
    public MissionUpdateResult EvaluateItemConditions(
        InventoryManager inventory,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleInfo)
    {
        var aggregate = new MissionUpdateResult();
        for (int pass = 0; pass < 5; pass++)
        {
            var passResult = EvaluateItemConditionsOnce(inventory, catalog, roleInfo);
            passResult.AbsorbChild(EvaluateMatchingConditions(catalog, roleInfo, cond =>
                cond.Type == "CheckUnlockTech" && !string.IsNullOrEmpty(cond.PropertyKey) &&
                inventory.UnlockedTechnologies.Contains(cond.PropertyKey) ? 1 : null));
            if (!passResult.HasAnyChange)
                break;

            aggregate.AbsorbChild(passResult);
            if (passResult.StateUpdates.Count == 0)
                break;
        }
        return aggregate;
    }

    private MissionUpdateResult EvaluateItemConditionsOnce(
        InventoryManager inventory,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond => EvaluateItemConditionValue(cond, inventory));

    private static int? EvaluateItemConditionValue(ConditionDefinition cond, InventoryManager inventory)
    {
        if (string.IsNullOrEmpty(cond.ItemId))
            return null;

        long count = cond.Type switch
        {
            "PlayerHasItem" => inventory.GetTotalCount(cond.ItemId),
            "PlayerHasItemInItemBag" => inventory.GetBagCount(cond.ItemId),
            "DepotHasItem" => inventory.GetDepotCount(cond.ItemId),
            _ => -1
        };
        if (count < 0) return null;

        int target = cond.TargetInt ?? 1;
        bool met = CheckItemCompare(count, target, cond.CompareOp ?? 0);
        int required = RequiredConditionCount(cond);
        int capped = (int)Math.Min(count, int.MaxValue);
        return met ? Math.Max(capped, required) : Math.Min(capped, Math.Max(0, required - 1));
    }

    private static bool CheckItemCompare(long actual, int target, int compareOp) => compareOp switch
    {
        1 => actual != target,
        2 => actual > target,
        4 => actual < target,
        5 => actual <= target,
        _ => actual >= target
    };

    /// <summary>
    /// Evaluates active factory quests against placed buildings and connected conveyor routes.
    /// </summary>
    public MissionUpdateResult EvaluateBuildingConditions(
        InventoryManager inventory,
        MissionConfigLoader catalog,
        LevelDataLoader levelData,
        RoleBaseInfo? roleInfo,
        TableAssetsLoader? tables = null)
    {
        FactoryPowerState? power = null;
        IReadOnlyDictionary<(string Source, string Destination), int>? connections = null;
        return EvaluateMatchingConditions(catalog, roleInfo, cond =>
        {
            if (cond.FactoryConnection is { } requirement && tables != null &&
                cond.SceneId is { } scene && roleInfo?.SceneName == scene)
            {
                connections ??= FactoryConveyor.CountBuildingConnections(
                    inventory.FactoryNodes.Where(node => node.SceneName == scene).ToList(), tables,
                    inventory.FactoryRepairedBuildings);
                return connections.GetValueOrDefault((requirement.SourceTemplate, requirement.DestinationTemplate));
            }
            if (cond.Type != "CheckBuildingStateInArea") return null;
            if (cond.BuildingState != null)
            {
                if (tables == null) return null;
                power ??= FactoryPowerGraph.Evaluate(inventory.FactoryNodes, inventory.FactoryConnections, tables);
            }
            return CountBuildingsInArea(cond, inventory, levelData, power);
        });
    }

    private static int CountBuildingsInArea(ConditionDefinition cond, InventoryManager inventory,
        LevelDataLoader levelData, FactoryPowerState? power)
    {
        if (string.IsNullOrEmpty(cond.PropertyKey)) return 0;
        var sceneData = !string.IsNullOrEmpty(cond.SceneId) ? levelData.GetScene(cond.SceneId) : null;
        LvInteractive? areaEntity = null;
        if (sceneData != null && !string.IsNullOrEmpty(cond.AreaId))
        {
            areaEntity = sceneData.FindInteractiveByMissionArea(cond.AreaId) ?? sceneData.Interactives.FirstOrDefault(i =>
                i.EntityDataIdKey == "int_building_area" &&
                i.Properties.Any(p => p.Key == "area_id" && p.Value?.ValueArray.Any(v => v.ValueString == cond.AreaId) == true));
        }

        if (!string.IsNullOrEmpty(cond.AreaId) && areaEntity == null) return 0;
        int count = 0;
        foreach (var node in inventory.FactoryNodes)
        {
            if (!string.Equals(node.TemplateId, cond.PropertyKey, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(node.SceneName, cond.SceneId, StringComparison.OrdinalIgnoreCase)) continue;
            // FCBuildingStateShowType: Normal=0, Idle=1, NoInPowerNet=5, Any=10.
            // Other state predicates need their own evaluator; do not count them as plain placement.
            if (cond.BuildingState is int state && state != 10)
            {
                bool? powered = power?.PoweredNodes.Contains(node.NodeId);
                bool matches = state switch
                {
                    0 => powered == true,
                    1 when node.TemplateId == "travel_pole_1" => powered == true && !node.Disabled,
                    5 => powered == false,
                    _ => false
                };
                if (!matches) continue;
            }
            // Factory markers describe the construction grid. The placement Y is sampled
            // from terrain and can sit above the marker's shallow TriggerObserver box.
            if (areaEntity != null && (node.WorldPosition == null || !SceneTriggerGeometry.Contains(areaEntity,
                    new Vector { X = node.WorldPosition.X, Y = node.WorldPosition.Y, Z = node.WorldPosition.Z },
                    horizontalOnly: areaEntity.EntityDataIdKey == "int_building_area"))) continue;
            count++;
        }
        return count;
    }

    public MissionUpdateResult EvaluateRepairConditions(InventoryManager inventory, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, condition => condition.Type == "CheckRepairBuilding" &&
            condition.RepairId is { Length: > 0 } id && inventory.FactoryRepairedBuildings.ContainsKey(id) ? 1 : null);

    public bool HasPendingQuestSubmitItem(string questId, string submitId, MissionConfigLoader catalog)
    {
        if (string.IsNullOrEmpty(questId) || string.IsNullOrEmpty(submitId) || !IsQuestProcessing(questId))
            return false;
        var qDef = FindQuestDef(questId, catalog);
        return qDef != null && qDef.Objectives.Any(o => HasSubmitItemCondition(o.Condition, submitId));
    }

    public MissionUpdateResult EvaluateQuestSubmitItemConditions(
        string questId, string submitId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        if (!HasPendingQuestSubmitItem(questId, submitId, catalog) || !_curQuests.TryGetValue(questId, out var qp))
            return new();
        var qDef = FindQuestDef(questId, catalog);
        if (qDef == null) return new();

        var ops = new List<ObjectiveValueOp>();
        foreach (var obj in qDef.Objectives)
        {
            if (obj.Condition == null) continue;
            var matches = new Dictionary<string, int>(StringComparer.Ordinal);
            CollectConditionValues(obj.Condition, cond =>
                cond.Type == "CheckQuestSubmitItem" &&
                string.Equals(cond.SubmitId, submitId, StringComparison.Ordinal) ? 1 : null, matches);
            foreach (var (id, value) in matches)
            {
                if (!qp.Objectives.TryGetValue(obj.Condition.ConditionId, out var existing) ||
                    (!existing.IsComplete && existing.Values.GetValueOrDefault(id) != value))
                    ops.Add(new ObjectiveValueOp { ConditionId = id, Value = value, IsAdd = false });
            }
        }
        return ops.Count == 0 ? new() : ApplyObjectiveOps(questId, ops, catalog, roleInfo);
    }

    private static bool HasSubmitItemCondition(ConditionDefinition? cond, string submitId) =>
        cond != null &&
        ((cond.Type == "CheckQuestSubmitItem" && string.Equals(cond.SubmitId, submitId, StringComparison.Ordinal)) ||
         cond.SubConditions.Any(sub => HasSubmitItemCondition(sub, submitId)));

    public MissionUpdateResult EvaluateSceneAreaConditions(IEnumerable<AreaUnlockInfo> areas,
        MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var unlocked = areas.SelectMany(a => a.UnlockAreaId.Select(id => (a.SceneId, id))).ToHashSet();
        return EvaluateMatchingConditions(catalog, roleInfo, condition =>
            condition.Type == "CheckSceneAreaUnlocked" && !string.IsNullOrEmpty(condition.SceneId) &&
            !string.IsNullOrEmpty(condition.AreaId) && unlocked.Contains((condition.SceneId, condition.AreaId)) ? 1 : null);
    }

    public MissionUpdateResult EvaluateDestroyedInteractives(string sceneName, SceneData? scene,
        Func<ulong, bool> isDead, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        if (scene == null || !string.Equals(scene.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
            return new();
        return EvaluateMatchingConditions(catalog, roleInfo, condition =>
            condition.Type == "CheckInteractiveDestroyed" && condition.TargetId is > 0 &&
            (string.IsNullOrEmpty(condition.SceneId) || string.Equals(condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) &&
            scene.InteractivesById.ContainsKey((ulong)condition.TargetId.Value) && isDead((ulong)condition.TargetId.Value)
                ? 1 : null);
    }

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
        if (IsInteractiveCondition(condition) && condition.TargetId is > 0 &&
            string.Equals(condition.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
            ids.Add((ulong)condition.TargetId.Value);
        foreach (var child in condition.SubConditions) CollectCurrentInteractiveIds(child, sceneName, ids);
    }

    // A default quest waits only until a real visible area stage starts. Keeping both
    // Processing makes native GetProcessingQuestId select the empty default entry.
    private List<QuestDefinition> GetPendingAreaStarts(MissionConfigLoader catalog, string sceneName)
    {
        var result = new List<QuestDefinition>();
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            if (definition == null) continue;
            if (!definition.Quests.Any(q => q.OrdinalKey == "default" && q.TriggerReason == 4 && q.Objectives.Count == 0))
                continue;
            var active = definition.Quests.Where(q => !q.Hidden && IsQuestProcessing(q.QuestId)).ToList();
            var concrete = active.Where(q => q.OrdinalKey != "default").ToList();
            foreach (var parent in concrete.Count > 0 ? concrete : active.Where(q =>
                         q.OrdinalKey == "default" && q.TriggerReason == 4 && q.Objectives.Count == 0).ToList())
            {
                int index = definition.Quests.IndexOf(parent);
                foreach (var candidate in definition.Quests.Skip(index + 1))
                {
                    // Concrete stages expose only their linked hidden entries. A default entry
                    // also exposes the first visible stage, without exposing later parts of the map.
                    if (!candidate.Hidden && parent.OrdinalKey != "default") break;
                    if (candidate.TriggerReason == 4 && !string.IsNullOrEmpty(candidate.EnterMissionAreaId) &&
                        string.Equals(candidate.MissionAreaLevelId ?? candidate.LevelId ?? definition.SceneId,
                            sceneName, StringComparison.OrdinalIgnoreCase) &&
                        !_curQuests.ContainsKey(candidate.QuestId) && !IsQuestCompletedOrPassed(candidate.QuestId, catalog))
                        result.Add(candidate);
                    if (!candidate.Hidden) break;
                }
            }
        }
        return result;
    }

    public MissionUpdateResult EvaluateAreaQuestStarts(string sceneName, Vector leaderPosition,
        SceneData? scene, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        if (scene == null || !string.Equals(scene.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)) return result;
        foreach (var definition in GetPendingAreaStarts(catalog, sceneName))
        {
            var area = scene.FindInteractiveByMissionArea(definition.EnterMissionAreaId!);
            if (area == null || !ContainsLeader(area, leaderPosition)) continue;
            var quest = BuildQuestProgress(definition);
            _curQuests[quest.QuestId] = quest;
            result.AbsorbChild(ReconcileAreaEntryQuests(catalog, roleInfo));
            result.StateUpdates.Add(new() { QuestId = quest.QuestId, QuestState = 2, RoleBaseInfo = roleInfo });
            result.NotifyObjectiveUpdates.Add(new() { QuestId = quest.QuestId, QuestObjectives = BuildClientObjectives(quest, catalog) });

            // Only an actual entry satisfies ReachDestination. Other objectives (such as
            // script 10003.isDone) remain pending for the original client cutscene.
            result.AbsorbChild(EvaluateAreaEnteredConditions(sceneName, definition.EnterMissionAreaId!, catalog, roleInfo));
            if (definition.Hidden && quest.QuestState == 3)
                _curQuests[quest.QuestId] = quest; // Retain completion across reload; do not replay a one-shot radio entry.
        }
        return result;
    }

    private MissionUpdateResult ReconcileAreaEntryQuests(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2))
        {
            var definition = catalog.Get(mission.MissionId);
            var entry = definition?.Quests.FirstOrDefault(q => q.OrdinalKey == "default" &&
                q.TriggerReason == 4 && q.AutoSucceed && q.Objectives.Count == 0);
            if (entry == null || !IsQuestProcessing(entry.QuestId) ||
                !definition!.Quests.Any(q => !q.Hidden && q.OrdinalKey != "default" && IsQuestProcessing(q.QuestId)))
                continue;
            // The real stage is already accepted. Retire only its empty setup entry;
            // do not advance, grant rewards, or touch any actual objective.
            _curQuests[entry.QuestId].QuestState = 3;
            result.StateUpdates.Add(new() { QuestId = entry.QuestId, QuestState = 3, RoleBaseInfo = roleInfo });
        }
        return result;
    }

    internal static bool ContainsLeader(LvInteractive area, Vector position)
        => SceneTriggerGeometry.Contains(area, position);
}
