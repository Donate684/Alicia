using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{

    public MissionUpdateResult EvaluatePropertyConditions(
        string sceneName, int scriptId, Dictionary<string, DynamicParameter> changedProps,
        MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        return EvaluateMatchingConditions(catalog, roleInfo, cond =>
        {
            bool scriptMatches = cond.ScriptId == scriptId ||
                (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
                 cond.ScriptId == 10001 && scriptId == 20006 && cond.PropertyKey == "is_FMV02_End");
            if (!scriptMatches) return null;
            if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                return null;
            if (string.IsNullOrEmpty(cond.PropertyKey) || !changedProps.TryGetValue(cond.PropertyKey, out var param))
                return null;

            if (cond.Type == "CheckLevelScriptPropertyBool")
            {
                bool expected = cond.TargetBool ?? true;
                return LevelScriptManager.IsBoolTrue(param) == expected ? 1 : null;
            }

            if (cond.Type == "CheckLevelScriptPropertyInt" && cond.TargetInt is int targetInt)
            {
                long actual = param.ValueIntList.Count > 0 ? param.ValueIntList[0] : 0;
                bool matched = cond.CompareOp switch
                {
                    4 => actual < targetInt,
                    5 => actual <= targetInt,
                    1 => actual > targetInt,
                    2 => actual >= targetInt,
                    _ => actual == targetInt
                };
                return matched ? 1 : null;
            }

            return null;
        });
    }

    public MissionUpdateResult EvaluateInteractiveConditions(
        string sceneName,
        ulong changedEntityId,
        Func<ulong, IReadOnlyDictionary<string, DynamicParameter>?> getEntityProps,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleInfo)
    {
        return EvaluateMatchingConditions(
            catalog,
            roleInfo,
            cond =>
            {
                if (cond.Type != "CheckInteractiveBool" || cond.TargetId is not int tid)
                    return null;
                if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                    return null;
                var props = getEntityProps((ulong)tid);
                if (props == null || string.IsNullOrEmpty(cond.PropertyKey) || !props.TryGetValue(cond.PropertyKey, out var param))
                    return null;
                return LevelScriptManager.IsBoolTrue(param) == (cond.TargetBool ?? true) ? 1 : null;
            },
            root => ReferencesInteractive(root, changedEntityId));
    }

    private static bool ReferencesInteractive(ConditionDefinition cond, ulong entityId)
    {
        if (cond.Type == "CheckInteractiveBool" && cond.TargetId is int tid && (ulong)tid == entityId)
            return true;
        return cond.SubConditions.Any(sub => ReferencesInteractive(sub, entityId));
    }

    public MissionUpdateResult EvaluateDialogConditions(string dialogId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        // Some original client action graphs end in a dialog without an objective.
        // Snapshot only quests already processing when this dialog ended; never complete
        // a later quest accepted by evaluating this same event.
        var actionQuests = _curQuests.Values.Where(q => q.QuestState == 2)
            .Where(q => FindQuestDef(q.QuestId, catalog) is { AutoSucceed: true, Objectives.Count: 0 } definition &&
                string.Equals(definition.CompletionDialogId, dialogId, StringComparison.Ordinal) &&
                (string.IsNullOrEmpty(roleInfo?.SceneName) || string.IsNullOrEmpty(definition.LevelId) ||
                 string.Equals(definition.LevelId, roleInfo.SceneName, StringComparison.OrdinalIgnoreCase)))
            .Select(q => q.QuestId).ToList();
        var result = EvaluateMatchingConditions(catalog, roleInfo, cond =>
            (cond.Type is "CheckTalkFinish" or "CheckRepeatableTalkFinish") &&
            string.Equals(cond.DialogId, dialogId, StringComparison.Ordinal) ? 1 : null);
        foreach (string questId in actionQuests)
            result.AbsorbChild(CompleteZeroObjectiveQuest(questId, catalog, roleInfo));
        return result;
    }

    public MissionUpdateResult EvaluateGuideConditions(string guideGroupId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "CheckGuideGroupComplete" &&
            string.Equals(cond.GuideGroupId, guideGroupId, StringComparison.Ordinal) ? 1 : null);

    public MissionUpdateResult EvaluateEnemyKilledConditions(string sceneName, ulong entityId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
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
                int? matched = EvaluateRecursive(obj.Condition, cond =>
                {
                    if (cond.Type != "KillSpecificEnemy") return null;
                    if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                        return null;
                    return cond.TargetIds.Contains((int)entityId) || cond.TargetId == (int)entityId ? 1 : null;
                });

                if (matched != null &&
                    (!qp.Objectives.TryGetValue(obj.Condition.ConditionId, out var existing) || !existing.IsComplete) &&
                    _countedEnemyKills.Add((qp.QuestId, entityId)))
                {
                    ops.Add(new ObjectiveValueOp { ConditionId = obj.Condition.ConditionId, Value = 1, IsAdd = true });
                }
            }

            if (ops.Count == 0) continue;
            var res = ApplyObjectiveOps(qp.QuestId, ops, catalog, roleInfo);
            aggregate.AbsorbChild(res);
        }
        return aggregate;
    }

    public MissionUpdateResult EvaluateAreaEnteredConditions(string sceneName, string areaId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "ReachDestination" &&
            string.Equals(cond.AreaId, areaId, StringComparison.Ordinal) &&
            (string.IsNullOrEmpty(cond.SceneId) || string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                ? 1 : null);

    public MissionUpdateResult EvaluateMapEnteredConditions(string sceneName, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "CheckPlayerInMap" &&
            string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)
                ? 1 : null);

    private MissionUpdateResult EvaluateMatchingConditions(
        MissionConfigLoader catalog,
        RoleBaseInfo? roleInfo,
        Func<ConditionDefinition, int?> evaluator,
        Func<ConditionDefinition, bool>? rootFilter = null)
    {
        var aggregate = new MissionUpdateResult();
        foreach (var qp in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var qDef = FindQuestDef(qp.QuestId, catalog);
            if (qDef == null) continue;

            var ops = new List<ObjectiveValueOp>();
            var subUpdates = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition == null) continue;
                if (rootFilter != null && !rootFilter(obj.Condition)) continue;
                int? matchedVal = EvaluateRecursive(obj.Condition, evaluator);
                if (matchedVal is int v &&
                    (!qp.Objectives.TryGetValue(obj.Condition.ConditionId, out var existing) ||
                     (!existing.IsComplete && existing.Values.GetValueOrDefault(obj.Condition.ConditionId) != v)))
                {
                    ops.Add(new ObjectiveValueOp { ConditionId = obj.Condition.ConditionId, Value = v, IsAdd = false });
                    if (obj.Condition.Type == "CombineCondition" && obj.Condition.SubConditions.Count > 0)
                    {
                        var leafMap = new Dictionary<string, int>(StringComparer.Ordinal);
                        CollectSubConditionValues(obj.Condition, evaluator, leafMap);
                        subUpdates[obj.Condition.ConditionId] = leafMap;
                    }
                }
            }

            if (ops.Count == 0) continue;
            var res = ApplyObjectiveOps(qp.QuestId, ops, catalog, roleInfo, subUpdates);
            aggregate.AbsorbChild(res);
        }
        return aggregate;
    }

    private static bool IsOrCombine(ConditionDefinition cond) =>
        !string.IsNullOrEmpty(cond.PropertyKey)
        && cond.PropertyKey.Contains("or", StringComparison.OrdinalIgnoreCase)
        && !cond.PropertyKey.Contains("and", StringComparison.OrdinalIgnoreCase);

    private static int? EvaluateRecursive(ConditionDefinition cond, Func<ConditionDefinition, int?> leafEvaluator)
    {
        if (cond.Type == "CombineCondition" && cond.SubConditions.Count > 0)
        {
            if (IsOrCombine(cond))
                return cond.SubConditions.Any(sub => EvaluateRecursive(sub, leafEvaluator) != null) ? 1 : null;

            int passed = cond.SubConditions.Count(sub => EvaluateRecursive(sub, leafEvaluator) != null);
            return passed > 0 ? passed : null;
        }
        return leafEvaluator(cond);
    }

    private static void CollectSubConditionValues(
        ConditionDefinition cond, Func<ConditionDefinition, int?> leafEvaluator, Dictionary<string, int> values)
    {
        foreach (var sub in cond.SubConditions)
        {
            if (sub.Type == "CombineCondition" && sub.SubConditions.Count > 0)
            {
                CollectSubConditionValues(sub, leafEvaluator, values);
            }
            else if (!string.IsNullOrEmpty(sub.ConditionId))
            {
                values[sub.ConditionId] = leafEvaluator(sub) ?? 0;
            }
        }
    }

    public MissionUpdateResult ApplyObjectiveOps(
        string questId,
        IReadOnlyList<ObjectiveValueOp> ops,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleBaseInfo,
        IReadOnlyDictionary<string, Dictionary<string, int>>? subConditionValues = null)
    {
        var result = new MissionUpdateResult();
        if (!_curQuests.TryGetValue(questId, out var quest))
            return result;

        var qDef = FindQuestDef(questId, catalog);
        foreach (var op in ops)
        {
            if (!quest.Objectives.TryGetValue(op.ConditionId, out var obj))
            {
                obj = MakeEmptyObjective(op.ConditionId);
                quest.Objectives[op.ConditionId] = obj;
            }

            int required = GetRequiredObjectiveTargetCount(qDef, op.ConditionId);
            int cur = obj.Values.GetValueOrDefault(op.ConditionId);
            int next = op.IsAdd ? cur + op.Value : op.Value;
            obj.Values[op.ConditionId] = next;
            if (subConditionValues != null && subConditionValues.TryGetValue(op.ConditionId, out var leafMap))
            {
                foreach (var (subId, subVal) in leafMap)
                    obj.Values[subId] = subVal;
            }
            obj.IsComplete = next >= required;
        }

        result.ReplyObjectiveUpdate = new ScQuestObjectivesUpdate
        {
            QuestId = quest.QuestId,
            QuestObjectives = [.. quest.Objectives.Values]
        };

        if (quest.Objectives.Count == 0 || !quest.Objectives.Values.All(o => o.IsComplete))
            return result;

        CompleteQuestAndAdvance(quest, catalog, roleBaseInfo, result);
        return result;
    }
}
