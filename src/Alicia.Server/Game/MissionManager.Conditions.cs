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
            if (EndgameDungeon(cond) != null) return null;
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
                if (!IsInteractiveCondition(cond) || cond.TargetId is not int tid)
                    return null;
                if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                    return null;
                var props = getEntityProps((ulong)tid);
                if (props == null || string.IsNullOrEmpty(cond.PropertyKey) || !props.TryGetValue(cond.PropertyKey, out var param))
                    return null;
                if (cond.Type == "CheckInteractiveInt")
                    return cond.TargetInt is int expected && param.ValueIntList is [var actual]
                        ? (MatchesInteractiveInt(actual, expected, cond.CompareOp) ? 1 : 0)
                        : null;
                if (param.ValueBoolList.Count == 0 && param.ValueIntList.Count == 0)
                    return null;
                bool matches = LevelScriptManager.IsBoolTrue(param) == (cond.TargetBool ?? true);
                if (cond.ConditionId == PreventionSideMission.ThirdPlatformPowerCondition && sceneName == PreventionSideMission.Map)
                    return matches ? 1 : 0;
                return matches ? 1 : null;
            },
            root => ReferencesInteractive(root, changedEntityId));
    }

    private static bool ReferencesInteractive(ConditionDefinition cond, ulong entityId)
    {
        if (IsInteractiveCondition(cond) && cond.TargetId is int tid && (ulong)tid == entityId)
            return true;
        return cond.SubConditions.Any(sub => ReferencesInteractive(sub, entityId));
    }

    private static bool IsInteractiveCondition(ConditionDefinition condition) =>
        condition.Type is "CheckInteractiveBool" or "CheckInteractiveInt";

    private static bool MatchesInteractiveInt(long actual, int target, int? compareOp) => compareOp switch
    {
        null or 0 => actual == target,
        1 => actual != target,
        2 => actual > target,
        3 => actual >= target,
        4 => actual < target,
        5 => actual <= target,
        _ => false
    };

    public MissionUpdateResult EvaluateDialogConditions(
        string dialogId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo, IReadOnlyList<string>? trunkIds = null,
        bool allowBlocClaim = false)
    {
        if (!IsConfirmedChoiceDialog(dialogId, trunkIds))
            return new MissionUpdateResult();
        if (dialogId == PreventionSideMission.FinalDialog && roleInfo?.SceneName != PreventionSideMission.Map)
            return new MissionUpdateResult();
        if (dialogId == RuinsQuestFinds.SecondDialog &&
            (roleInfo?.SceneName != RuinsQuestFinds.Map || !SecondRuinsDialogueConfirmed(trunkIds)))
            return new MissionUpdateResult();

        // Some original client action graphs end in a dialog without an objective.
        // Snapshot only quests already processing when this dialog ended; never complete
        // a later quest accepted by evaluating this same event.
        var actionQuests = _curQuests.Values.Where(q => q.QuestState == 2)
            .Where(q => FindQuestDef(q.QuestId, catalog) is { AutoSucceed: true, Objectives.Count: 0 } definition &&
                string.Equals(ResolveCompletionDialog(q.QuestId, catalog, roleInfo?.SceneName), dialogId, StringComparison.Ordinal) &&
                (string.IsNullOrEmpty(roleInfo?.SceneName) || string.IsNullOrEmpty(definition.LevelId) ||
                 string.Equals(definition.LevelId, roleInfo.SceneName, StringComparison.OrdinalIgnoreCase)))
            .Select(q => q.QuestId).ToList();
        var result = EvaluateMatchingConditions(catalog, roleInfo, cond =>
            (cond.Type is "CheckTalkFinish" or "CheckRepeatableTalkFinish") &&
            string.Equals(cond.DialogId, dialogId, cond.ConditionId == "21fcec4e" && cond.DialogId == ScottSideMission.Outro
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) &&
            (string.IsNullOrEmpty(cond.SceneId) || string.Equals(cond.SceneId, roleInfo?.SceneName, StringComparison.OrdinalIgnoreCase)) &&
            (cond.DialogId != ReadingSideMission.Outro || roleInfo?.SceneName == ReadingSideMission.Map &&
                trunkIds?.Contains("dlg_lv001_dn4_2_4", StringComparer.Ordinal) == true) &&
            (cond.DialogId != ScottSideMission.Outro ||
                trunkIds?.Contains("dlg_lv003_dn2_9", StringComparer.Ordinal) == true &&
                GetScriptQuestState(ScottSideMission.SubmitChips, catalog) == 3 &&
                GetScriptQuestState(ScottSideMission.SubmitLetter, catalog) == 3) &&
            (cond.ConditionId != "3c3f36ec" || allowBlocClaim) &&
            MatchesMiningReport(cond, roleInfo?.SceneName, trunkIds) &&
            RemainingSideMissions.ConfirmDialog(cond, trunkIds) &&
            FungusSideMission.MatchDialog(cond, dialogId, roleInfo?.SceneName, trunkIds, this) ? 1 : null,
            rootFilter: condition => catalog.ArrivalEvidence.AllowsTerminalDialog(condition, roleInfo?.SceneName, catalog));
        foreach (string questId in actionQuests)
            result.AbsorbChild(CompleteZeroObjectiveQuest(questId, catalog, roleInfo));
        return result;
    }

    private bool MatchesMiningReport(ConditionDefinition condition, string? scene, IReadOnlyList<string>? trunks)
    {
        // Other missions reuse the same dialogues. Match the original mining objectives.
        string? finalTrunk = condition.ConditionId switch
        {
            "eb8c7498" when condition.DialogId == "dlg_side_e1m2q1" => "dlg_side_e1m2q1_04",
            "4f393bc7" when condition.DialogId == "dlg_side_e1m2q2" => "dlg_side_e1m2q2_06",
            "c346cf25" when condition.DialogId == "dlg_side_e1m2q3" => "dlg_side_e1m2q3_06",
            _ => null
        };
        if (finalTrunk == null) return true;
        if (scene != "map01_lv001" || trunks?.Contains(finalTrunk, StringComparer.Ordinal) != true) return false;
        bool both = IsQuestProcessing("mission_fac_e2m2#3_2_1") || IsQuestProcessing("mission_fac_e2m2#3_2_2");
        return condition.ConditionId switch
        {
            "eb8c7498" => !both && !IsQuestProcessing("mission_fac_e2m2#3_1_1"),
            "4f393bc7" => !both,
            _ => true
        };
    }

    private bool SecondRuinsDialogueConfirmed(IReadOnlyList<string>? trunkIds) =>
        trunkIds?.Contains("dlg_sid_e2m3q1_60", StringComparer.Ordinal) == true &&
        RuinsQuestFinds.SecondSubmissionsComplete(this);

    internal MissionUpdateResult ReconcileReadingBooks(SceneInterestManager player, MissionConfigLoader catalog, RoleBaseInfo role) =>
        IsQuestProcessing(ReadingSideMission.Collect)
            ? EvaluateMatchingConditions(catalog, role, condition =>
                condition is { Type: "CheckInteractiveBool", PropertyKey: "is_collected", TargetBool: true, SceneId: { } scene, TargetId: > 0 and var id } &&
                ReadingSideMission.MatchesBook(scene, (ulong)id) &&
                player.TryGetInteractiveBool(scene, (ulong)id, "is_collected", out bool collected) && collected ? 1 : null,
                rootFilter: condition => condition.ConditionId == "6de90aae")
            : new MissionUpdateResult();

    private static bool IsConfirmedChoiceDialog(string dialogId, IReadOnlyList<string>? trunkIds)
    {
        if (trunkIds is not { Count: > 0 })
            return true;
        return dialogId switch
        {
            "dlg_e2m9q1" => trunkIds.Contains("dlg_e2m9q1_002", StringComparer.Ordinal),
            "dlg_e2m9q2" => trunkIds.Contains("dlg_e2m9q2_002", StringComparer.Ordinal),
            _ => true
        };
    }

    public MissionUpdateResult EvaluateGuideConditions(string guideGroupId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "CheckGuideGroupComplete" &&
            (string.IsNullOrEmpty(cond.SceneId) || string.Equals(cond.SceneId, roleInfo?.SceneName, StringComparison.OrdinalIgnoreCase)) &&
            string.Equals(cond.GuideGroupId, guideGroupId, StringComparison.Ordinal) ? 1 : null);

    public MissionUpdateResult EvaluateTradeCashOrderConditions(MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "DoFacTradeCashAnyOrder" ? 1 : null);

    public MissionUpdateResult EvaluateEnemyKilledConditions(string sceneName, ulong entityId, MissionConfigLoader catalog,
        RoleBaseInfo? roleInfo, string? enemyTemplate = null, bool eligibleForBloc = false)
    {
        var aggregate = new MissionUpdateResult();
        foreach (var qp in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            if (RemainingSideMissions.UsesPersistedKills(qp.QuestId)) continue;
            var qDef = FindQuestDef(qp.QuestId, catalog);
            if (qDef == null) continue;
            if (!eligibleForBloc && ResolveQuestOwner(qp.QuestId, catalog)?.MissionType == 3) continue;

            var ops = new List<ObjectiveValueOp>();
            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition == null) continue;
                int? matched = EvaluateRecursive(obj.Condition, cond =>
                {
                    if (!string.IsNullOrEmpty(cond.SceneId) && !string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                        return null;
                    if (cond.Type == "CheckKillEnemySinceStartById")
                        return enemyTemplate != null && cond.EnemyTemplates?.Contains(enemyTemplate) == true ? 1 : null;
                    if (cond.Type != "KillSpecificEnemy") return null;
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

    internal MissionUpdateResult EvaluateSideMissionKills(SceneInterestManager player, MissionConfigLoader catalog, RoleBaseInfo role)
    {
        var result = new MissionUpdateResult();
        foreach (var quest in _curQuests.Values.Where(q => q.QuestState == 2 &&
                     RemainingSideMissions.UsesPersistedKills(q.QuestId)).ToArray())
        {
            if (FindQuestDef(quest.QuestId, catalog) is not { } definition) continue;
            var operations = new List<ObjectiveValueOp>();
            foreach (var objective in definition.Objectives)
            {
                if (objective.Condition is not { Type: "KillSpecificEnemy", SceneId: { } scene } condition ||
                    scene != player.CurrentScene) continue;
                int count = condition.TargetIds.Distinct().Count(id => id > 0 && player.IsEntityDead((ulong)id));
                int previous = quest.Objectives.GetValueOrDefault(condition.ConditionId)?.Values.GetValueOrDefault(condition.ConditionId) ?? 0;
                if (count > previous) operations.Add(new() { ConditionId = condition.ConditionId, Value = count });
            }
            if (operations.Count > 0)
                result.AbsorbChild(ApplyObjectiveOps(quest.QuestId, operations, catalog, role));
        }
        return result;
    }

    public MissionUpdateResult EvaluateAreaEnteredConditions(string sceneName, string areaId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "ReachDestination" &&
            string.Equals(cond.AreaId, areaId, StringComparison.Ordinal) &&
            (string.IsNullOrEmpty(cond.SceneId) || string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase))
                ? 1 : null);

    public MissionUpdateResult EvaluateMapEnteredConditions(string sceneName, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = RestoreReviewedArrivalObjective(sceneName, catalog, roleInfo);
        result.AbsorbChild(EvaluateMatchingConditions(catalog, roleInfo, cond =>
            cond.Type == "CheckPlayerInMap" &&
            string.Equals(cond.SceneId, sceneName, StringComparison.OrdinalIgnoreCase)
                ? 1 : null, rootFilter: condition => !IsObsoleteArrivalCondition(condition, catalog)));
        return result;
    }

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
            foreach (var obj in qDef.Objectives)
            {
                if (obj.Condition == null) continue;
                if (rootFilter != null && !rootFilter(obj.Condition)) continue;
                var matches = new Dictionary<string, int>(StringComparer.Ordinal);
                CollectConditionValues(obj.Condition, evaluator, matches);
                foreach (var (id, value) in matches)
                {
                    if (!qp.Objectives.TryGetValue(obj.Condition.ConditionId, out var existing) ||
                        (!existing.IsComplete && existing.Values.GetValueOrDefault(id) != value))
                        ops.Add(new ObjectiveValueOp { ConditionId = id, Value = value, IsAdd = false });
                }
            }

            if (ops.Count == 0) continue;
            var res = ApplyObjectiveOps(qp.QuestId, ops, catalog, roleInfo);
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

    private static void CollectConditionValues(
        ConditionDefinition cond, Func<ConditionDefinition, int?> leafEvaluator, Dictionary<string, int> values)
    {
        if (cond.Type == "CombineCondition" && cond.SubConditions.Count > 0)
        {
            foreach (var sub in cond.SubConditions) CollectConditionValues(sub, leafEvaluator, values);
        }
        else if (!string.IsNullOrEmpty(cond.ConditionId) && leafEvaluator(cond) is int value)
            values[cond.ConditionId] = value;
    }

    public MissionUpdateResult ApplyObjectiveOps(
        string questId,
        IReadOnlyList<ObjectiveValueOp> ops,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleBaseInfo,
        IReadOnlyDictionary<string, Dictionary<string, int>>? subConditionValues = null)
    {
        var result = new MissionUpdateResult();
        if (!_curQuests.TryGetValue(questId, out var quest) || quest.QuestState != 2)
            return result;

        var qDef = FindQuestDef(questId, catalog);
        bool applied = false;
        foreach (var op in ops)
        {
            // The client reports either an objective root or a descendant condition ID.
            // Descendants belong in that root's Values, never as extra quest objectives.
            var root = qDef?.Objectives.Select(o => o.Condition).FirstOrDefault(c =>
                c != null && FindCondition(c, op.ConditionId) != null);
            if (root == null) continue;
            if (!quest.Objectives.TryGetValue(root.ConditionId, out var obj))
            {
                obj = MakeEmptyObjective(root.ConditionId);
                quest.Objectives[root.ConditionId] = obj;
            }

            // Fold legacy orphan children on the next real update, without inventing
            // events or advancing progress while a save is being loaded.
            foreach (var orphan in quest.Objectives.Values.Where(o => o.ConditionId != root.ConditionId &&
                         FindCondition(root, o.ConditionId) != null).ToList())
            {
                obj.Values[orphan.ConditionId] = orphan.Values.GetValueOrDefault(orphan.ConditionId);
                quest.Objectives.Remove(orphan.ConditionId);
            }
            int cur = obj.Values.GetValueOrDefault(op.ConditionId);
            int next = op.IsAdd ? cur + op.Value : op.Value;
            obj.Values[op.ConditionId] = next;
            if (subConditionValues != null && subConditionValues.TryGetValue(op.ConditionId, out var leafMap))
            {
                foreach (var (subId, subVal) in leafMap)
                    obj.Values[subId] = subVal;
            }
            if (op.ConditionId != root.ConditionId)
                RecomputeComposite(root, obj.Values);
            obj.IsComplete = obj.Values.GetValueOrDefault(root.ConditionId) >= RequiredConditionCount(root);
            applied = true;
        }

        if (!applied) return result;

        result.ReplyObjectiveUpdate = new ScQuestObjectivesUpdate
        {
            QuestId = quest.QuestId,
            QuestObjectives = BuildClientObjectives(quest, catalog)
        };

        if (quest.Objectives.Count == 0 || !quest.Objectives.Values.All(o => o.IsComplete))
            return result;

        CompleteQuestAndAdvance(quest, catalog, roleBaseInfo, result);
        return result;
    }

    private static ConditionDefinition? FindCondition(ConditionDefinition condition, string id)
    {
        if (condition.ConditionId == id) return condition;
        foreach (var child in condition.SubConditions)
            if (FindCondition(child, id) is { } found) return found;
        return null;
    }

    private static int RequiredConditionCount(ConditionDefinition condition)
    {
        if (EndgameObjectiveTarget(condition) is int target) return target;
        if (condition.FactoryConnection is { } connection) return connection.Count;
        if (condition is { Type: "CombineCondition", SubConditions.Count: > 0 })
            return IsOrCombine(condition) ? 1 : condition.SubConditions.Count;
        if (condition is { Type: "KillSpecificEnemy", TargetIds.Count: > 0 })
            return condition.TargetInt is > 0 ? condition.TargetInt.Value :
                Math.Max(1, condition.TargetIds.Where(id => id > 0).Distinct().Count());
        if (condition.Type is "PlayerHasItem" or "PlayerHasItemInItemBag" or "DepotHasItem" or "CheckBuildingStateInArea"
            or "CheckCompletedBlocMissionNum" or "CheckKillEnemySinceStartById")
            return Math.Max(1, condition.TargetInt ?? 1);
        return 1;
    }

    private static void RecomputeComposite(ConditionDefinition condition, Dictionary<string, int> values)
    {
        if (condition is not { Type: "CombineCondition", SubConditions.Count: > 0 }) return;
        foreach (var child in condition.SubConditions)
        {
            values.TryAdd(child.ConditionId, 0);
            RecomputeComposite(child, values);
        }
        int complete = condition.SubConditions.Count(c => values.GetValueOrDefault(c.ConditionId) >= RequiredConditionCount(c));
        values[condition.ConditionId] = IsOrCombine(condition) ? (complete > 0 ? 1 : 0) : complete;
    }
}
