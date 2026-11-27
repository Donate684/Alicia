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
        RoleBaseInfo? roleInfo)
    {
        var aggregate = new MissionUpdateResult();
        foreach (var qp in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var qDef = FindQuestDef(qp.QuestId, catalog);
            if (qDef == null) continue;

            var ops = new List<ObjectiveValueOp>();
            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition == null) continue;
                string condId = obj.Condition.ConditionId;
                qp.Objectives.TryGetValue(condId, out var existing);
                if (existing is { IsComplete: true }) continue;

                int? nextVal = EvaluateItemConditionValue(obj.Condition, inventory, qDef, condId);
                if (nextVal is not int v) continue;

                int prevVal = existing?.Values.GetValueOrDefault(condId) ?? 0;
                int required = GetRequiredObjectiveTargetCount(qDef, condId);
                bool prevComplete = existing?.IsComplete ?? false;
                bool nextComplete = v >= required;
                if (v == prevVal && nextComplete == prevComplete) continue;

                ops.Add(new ObjectiveValueOp { ConditionId = condId, Value = v, IsAdd = false });
            }

            if (ops.Count == 0) continue;
            var res = ApplyObjectiveOps(qp.QuestId, ops, catalog, roleInfo);
            aggregate.AbsorbChild(res);
        }
        return aggregate;
    }

    private static int? EvaluateItemConditionValue(
        ConditionDefinition cond,
        InventoryManager inventory,
        QuestDefinition qDef,
        string rootCondId)
    {
        if (cond.Type == "CombineCondition" && cond.SubConditions.Count > 0)
        {
            foreach (var sub in cond.SubConditions)
            {
                int? subVal = EvaluateItemConditionValue(sub, inventory, qDef, rootCondId);
                if (subVal != null) return subVal;
            }
            return null;
        }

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
        int capped = (int)Math.Min(count, int.MaxValue);
        if (!met) return capped;

        int required = GetRequiredObjectiveTargetCount(qDef, rootCondId);
        return Math.Max(capped, required);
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
    /// Evaluates active quest CheckBuildingStateInArea conditions against placed factory nodes.
    /// </summary>
    public MissionUpdateResult EvaluateBuildingConditions(
        InventoryManager inventory,
        MissionConfigLoader catalog,
        LevelDataLoader levelData,
        RoleBaseInfo? roleInfo,
        TableAssetsLoader? tables = null)
    {
        var aggregate = new MissionUpdateResult();
        FactoryPowerState? power = null;
        foreach (var qp in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var qDef = FindQuestDef(qp.QuestId, catalog);
            if (qDef == null) continue;

            var ops = new List<ObjectiveValueOp>();
            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition is not { Type: "CheckBuildingStateInArea" } cond) continue;
                string condId = cond.ConditionId;
                if (qp.Objectives.TryGetValue(condId, out var existing) && existing.IsComplete) continue;

                if (cond.BuildingState != null)
                {
                    if (tables == null) continue;
                    power ??= FactoryPowerGraph.Evaluate(inventory.FactoryNodes, inventory.FactoryConnections, tables);
                }
                int count = CountBuildingsInArea(cond, inventory, levelData, power);
                int required = GetRequiredObjectiveTargetCount(qDef, condId);
                int prevVal = existing?.Values.GetValueOrDefault(condId) ?? 0;
                bool prevComplete = existing?.IsComplete ?? false;
                bool nextComplete = count >= (cond.TargetInt ?? 1);
                if (count == prevVal && nextComplete == prevComplete) continue;

                ops.Add(new ObjectiveValueOp { ConditionId = condId, Value = nextComplete ? Math.Max(count, required) : count, IsAdd = false });
            }

            if (ops.Count == 0) continue;
            aggregate.AbsorbChild(ApplyObjectiveOps(qp.QuestId, ops, catalog, roleInfo));
        }
        return aggregate;
    }

    private static int CountBuildingsInArea(ConditionDefinition cond, InventoryManager inventory,
        LevelDataLoader levelData, FactoryPowerState? power)
    {
        if (string.IsNullOrEmpty(cond.PropertyKey)) return 0;
        var sceneData = !string.IsNullOrEmpty(cond.SceneId) ? levelData.GetScene(cond.SceneId) : null;
        LvInteractive? areaEntity = null;
        if (sceneData != null && !string.IsNullOrEmpty(cond.AreaId))
        {
            areaEntity = sceneData.Interactives.FirstOrDefault(i =>
                i.EntityDataIdKey == "int_building_area" &&
                i.Properties.Any(p => p.Key == "area_id" && p.Value?.ValueArray.Any(v => v.ValueString == cond.AreaId) == true));
        }

        (float halfX, float halfY, float halfZ) = ExtractTriggerHalfExtents(areaEntity);
        int count = 0;
        foreach (var node in inventory.FactoryNodes)
        {
            if (!string.Equals(node.TemplateId, cond.PropertyKey, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(node.SceneName, cond.SceneId, StringComparison.OrdinalIgnoreCase)) continue;
            // FCBuildingStateShowType.Normal=0, NoInPowerNet=5, Any=10.
            // Other state predicates need their own evaluator; do not count them as plain placement.
            if (cond.BuildingState is int state && state != 10 &&
                (state == 0 ? power?.PoweredNodes.Contains(node.NodeId) != true :
                 state == 5 ? power?.PoweredNodes.Contains(node.NodeId) != false : true)) continue;
            if (areaEntity != null && node.WorldPosition != null)
            {
                float dx = Math.Abs(node.WorldPosition.X - areaEntity.Position.X);
                float dy = Math.Abs(node.WorldPosition.Y - areaEntity.Position.Y);
                float dz = Math.Abs(node.WorldPosition.Z - areaEntity.Position.Z);
                if (dx > halfX || dy > halfY || dz > halfZ) continue;
            }
            count++;
        }
        return count;
    }

    private static (float HalfX, float HalfY, float HalfZ) ExtractTriggerHalfExtents(LvInteractive? areaEntity)
    {
        if (areaEntity == null || !areaEntity.ComponentProperties.TryGetValue("TriggerObserver", out var props))
            return (40f, 10f, 20f);
        var sizeProp = props.FirstOrDefault(p => p.Key == "size")?.Value?.ValueArray;
        if (sizeProp == null || sizeProp.Count < 3)
            return (40f, 10f, 20f);
        float sx = BitConverter.Int32BitsToSingle((int)sizeProp[0].ValueBit64) * 0.5f;
        float sy = BitConverter.Int32BitsToSingle((int)sizeProp[1].ValueBit64) * 0.5f;
        float sz = BitConverter.Int32BitsToSingle((int)sizeProp[2].ValueBit64) * 0.5f;
        return (Math.Max(sx, 1f), Math.Max(sy, 1f), Math.Max(sz, 1f));
    }
}
