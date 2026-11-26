using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed class MissionProgressState
{
    public string MissionId { get; init; } = string.Empty;
    public int MissionState { get; set; } = 2; // 1=Available, 2=Processing, 3=Completed
    public int SucceedId { get; set; }
}

public sealed class QuestProgressState
{
    public string QuestId { get; init; } = string.Empty;
    public int QuestState { get; set; } = 2; // 2=Processing, 3=Completed
    public SortedDictionary<string, QuestObjective> Objectives { get; } = new(StringComparer.Ordinal);
}

public sealed class MissionUpdateResult
{
    public ScQuestObjectivesUpdate? ReplyObjectiveUpdate { get; set; }
    public List<ScQuestObjectivesUpdate> NotifyObjectiveUpdates { get; } = [];
    public List<ScQuestStateUpdate> StateUpdates { get; } = [];
    public List<ScMissionStateUpdate> MissionUpdates { get; } = [];
    public List<(string MissionId, string? SceneId)> NewlyAcceptedMissions { get; } = [];
    public List<string> CompletedRewardIds { get; } = [];
    public bool HasAnyChange =>
        ReplyObjectiveUpdate != null || NotifyObjectiveUpdates.Count > 0 || StateUpdates.Count > 0 || MissionUpdates.Count > 0;

    internal void AbsorbChild(MissionUpdateResult child)
    {
        if (child.ReplyObjectiveUpdate != null) NotifyObjectiveUpdates.Add(child.ReplyObjectiveUpdate);
        NotifyObjectiveUpdates.AddRange(child.NotifyObjectiveUpdates);
        StateUpdates.AddRange(child.StateUpdates);
        MissionUpdates.AddRange(child.MissionUpdates);
        NewlyAcceptedMissions.AddRange(child.NewlyAcceptedMissions);
        CompletedRewardIds.AddRange(child.CompletedRewardIds);
    }
}

/// <summary>
/// Tracks active missions, quests, condition-based objectives, and guide groups for a player session.
/// </summary>
public sealed partial class MissionManager
{
    public const string PrologueMissionId = "mission_mai_e0m1";
    public const string PrologueFirstQuestId = "mission_mai_e0m1_q#1";

    private readonly SortedDictionary<string, MissionProgressState> _missions = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, QuestProgressState> _curQuests = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideGroups = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideKeySteps = new(StringComparer.Ordinal);
    private readonly HashSet<(string QuestId, ulong EntityId)> _countedEnemyKills = [];

    public string TrackMissionId { get; private set; } = string.Empty;
    public IReadOnlyDictionary<string, MissionProgressState> ActiveMissions => _missions;
    public IReadOnlyDictionary<string, QuestProgressState> ActiveQuests => _curQuests;

    public void ResetToStarter(MissionConfigLoader catalog)
    {
        TrackMissionId = string.Empty;
        _missions.Clear();
        _curQuests.Clear();
        _completedGuideGroups.Clear();
        _completedGuideKeySteps.Clear();
        _countedEnemyKills.Clear();
        EnsureBootstrap(catalog);
    }

    public void LoadFromSave(MissionsSaveState save, MissionConfigLoader catalog)
    {
        TrackMissionId = save.TrackMissionId ?? string.Empty;
        _missions.Clear();
        _curQuests.Clear();
        _completedGuideGroups.Clear();
        _completedGuideKeySteps.Clear();
        _countedEnemyKills.Clear();

        foreach (var m in save.Missions)
        {
            _missions[m.MissionId] = new MissionProgressState
            {
                MissionId = m.MissionId,
                MissionState = m.MissionState,
                SucceedId = m.SucceedId
            };
        }

        foreach (var q in save.Quests)
        {
            var qp = new QuestProgressState { QuestId = q.QuestId, QuestState = q.QuestState };
            foreach (var obj in q.Objectives)
            {
                qp.Objectives[obj.ConditionId] = new QuestObjective
                {
                    ConditionId = obj.ConditionId,
                    IsComplete = obj.IsComplete,
                    Values = new Dictionary<string, int> { [obj.ConditionId] = obj.Value }
                };
            }

            // Upgrade legacy synthetic condition keys (e.g. "2") to real hex conditionIds from catalog
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef != null && qDef.ObjectiveKeys.Count > 0 && qDef.ObjectiveKeys.All(k => !qp.Objectives.ContainsKey(k)))
            {
                qp.Objectives.Clear();
                foreach (string realKey in qDef.ObjectiveKeys)
                    qp.Objectives[realKey] = MakeEmptyObjective(realKey);
            }

            _curQuests[q.QuestId] = qp;
        }

        foreach (string g in save.CompletedGuideGroups) _completedGuideGroups.Add(g);
        foreach (string k in save.CompletedGuideKeySteps) _completedGuideKeySteps.Add(k);

        EnsureBootstrap(catalog);
    }

    public MissionsSaveState ExportSave() => new()
    {
        TrackMissionId = TrackMissionId,
        Missions = [.. _missions.Values.Select(m => new SavedMission
        {
            MissionId = m.MissionId,
            MissionState = m.MissionState,
            SucceedId = m.SucceedId
        })],
        Quests = [.. _curQuests.Values.Select(q => new SavedQuest
        {
            QuestId = q.QuestId,
            QuestState = q.QuestState,
            Objectives = [.. q.Objectives.Values.Select(o => new SavedQuestObjective
            {
                ConditionId = o.ConditionId,
                IsComplete = o.IsComplete,
                Value = o.Values.GetValueOrDefault(o.ConditionId)
            })]
        })],
        CompletedGuideGroups = [.. _completedGuideGroups.OrderBy(x => x, StringComparer.Ordinal)],
        CompletedGuideKeySteps = [.. _completedGuideKeySteps.OrderBy(x => x, StringComparer.Ordinal)]
    };

    public void EnsureBootstrap(MissionConfigLoader catalog)
    {
        if (_missions.Count > 0)
            return;

        string missionId = catalog.Get(PrologueMissionId) != null
            ? PrologueMissionId
            : catalog.All.FirstOrDefault()?.MissionId ?? PrologueMissionId;

        TrackMissionId = missionId;
        _missions[missionId] = new MissionProgressState { MissionId = missionId, MissionState = 2, SucceedId = 0 };

        var def = catalog.Get(missionId);
        var firstQuest = def?.Quests.FirstOrDefault(q => !q.Hidden) ?? def?.Quests.FirstOrDefault();
        if (firstQuest != null)
        {
            _curQuests[firstQuest.QuestId] = BuildQuestProgress(firstQuest);
        }
        else
        {
            _curQuests[PrologueFirstQuestId] = new QuestProgressState
            {
                QuestId = PrologueFirstQuestId,
                QuestState = 2,
                Objectives = { ["891cf131"] = MakeEmptyObjective("891cf131") }
            };
        }
    }

    public bool HasMission(string missionId) => _missions.ContainsKey(missionId);
    public bool IsQuestProcessing(string questId) => _curQuests.TryGetValue(questId, out var q) && q.QuestState == 2;

    /// <summary>
    /// Returns true if <paramref name="questId"/> has already been completed or superseded by a later quest
    /// (used for questlock barriers such as <c>int_barrierwall_questlocknetwork</c>).
    /// </summary>
    public bool IsQuestCompletedOrPassed(string questId, MissionConfigLoader catalog)
    {
        if (string.IsNullOrEmpty(questId)) return false;
        if (_curQuests.TryGetValue(questId, out var active) && active.QuestState == 2)
            return false;

        int sep = questId.IndexOf("_q#", StringComparison.Ordinal);
        if (sep <= 0) return false;
        string missionId = questId[..sep];
        if (!_missions.TryGetValue(missionId, out var m))
            return false;
        if (m.MissionState >= 3)
            return true;

        var def = catalog.Get(missionId);
        if (def == null) return false;
        int targetIdx = def.Quests.FindIndex(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
        if (targetIdx < 0) return false;

        foreach (var qp in _curQuests.Values.Where(x => x.QuestState == 2 && x.QuestId.StartsWith(missionId + "_q#", StringComparison.Ordinal)))
        {
            int curIdx = def.Quests.FindIndex(q => string.Equals(q.QuestId, qp.QuestId, StringComparison.Ordinal));
            if (curIdx > targetIdx)
                return true;
        }
        return false;
    }
    public void TrackMission(string missionId) => TrackMissionId = missionId;
    public void StopTracking() => TrackMissionId = string.Empty;
    public void MarkGuideGroupCompleted(string id) => _completedGuideGroups.Add(id);
    public bool IsGuideGroupCompleted(string id) => _completedGuideGroups.Contains(id);
    public void MarkGuideKeyStepCompleted(string id) => _completedGuideKeySteps.Add(id);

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

    public List<string> GetRequiredGuideGroupIds(MissionConfigLoader catalog)
    {
        var ids = new List<string>();
        foreach (var q in _curQuests.Values.Where(x => x.QuestState == 2))
        {
            var qDef = FindQuestDef(q.QuestId, catalog);
            if (qDef == null) continue;

            foreach (var obj in qDef.Objectives)
                CollectGuideGroupIds(obj.Condition, ids);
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

    public List<string> GetRequiredMissionAreaIds(MissionConfigLoader catalog, string sceneName)
    {
        var areas = new List<string>();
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

    public ScSyncAllMission BuildSyncMissionPacket() => new()
    {
        TrackMissionId = TrackMissionId,
        Missions = _missions.ToDictionary(kv => kv.Key, kv => new Mission
        {
            MissionId = kv.Value.MissionId,
            MissionState = kv.Value.MissionState,
            SucceedId = kv.Value.SucceedId
        }),
        CurQuests = _curQuests.ToDictionary(kv => kv.Key, kv => new Quest
        {
            QuestId = kv.Value.QuestId,
            QuestState = kv.Value.QuestState,
            QuestObjectives = [.. kv.Value.Objectives.Values]
        })
    };

    public ScSyncAllGuide BuildSyncGuidePacket() => new()
    {
        GuideGroupList = [.. _completedGuideGroups.OrderBy(x => x, StringComparer.Ordinal)
            .Select(id => new GuideGroupInfo { GuideGroupId = id, GuideState = 3 })],
        CompletedRepeatAcceptGuideGroupList = [.. _completedGuideKeySteps.OrderBy(x => x, StringComparer.Ordinal)]
    };

    public MissionUpdateResult? AcceptMission(string missionId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        if (_missions.ContainsKey(missionId)) return null;
        if (catalog.Get(missionId) == null) return null;

        var result = new MissionUpdateResult();
        AcceptMissionInternal(missionId, catalog, roleBaseInfo, result, setTrack: false);
        return result;
    }

    private void AcceptMissionInternal(
        string missionId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo, MissionUpdateResult result, bool setTrack)
    {
        if (_missions.ContainsKey(missionId)) return;
        var def = catalog.Get(missionId);
        if (def == null) return;

        _missions[missionId] = new MissionProgressState { MissionId = missionId, MissionState = 2, SucceedId = 0 };
        if (setTrack || string.IsNullOrEmpty(TrackMissionId))
            TrackMissionId = missionId;

        result.NewlyAcceptedMissions.Add((missionId, def.SceneId));
        result.MissionUpdates.Add(new ScMissionStateUpdate
        {
            MissionId = missionId,
            MissionState = 2,
            SucceedId = 0,
            RoleBaseInfo = roleBaseInfo
        });

        var firstQuest = def.Quests.FirstOrDefault(q => !q.Hidden) ?? def.Quests.FirstOrDefault();
        if (firstQuest != null)
        {
            var qp = BuildQuestProgress(firstQuest);
            _curQuests[firstQuest.QuestId] = qp;
            result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = qp.QuestId, QuestState = 2, RoleBaseInfo = roleBaseInfo });
            result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = qp.QuestId, QuestObjectives = [.. qp.Objectives.Values] });
        }
    }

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

    public MissionUpdateResult EvaluateDialogConditions(string dialogId, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, cond =>
            (cond.Type is "CheckTalkFinish" or "CheckRepeatableTalkFinish") &&
            string.Equals(cond.DialogId, dialogId, StringComparison.Ordinal) ? 1 : null);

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

    public MissionUpdateResult CompleteZeroObjectiveQuest(string questId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var result = new MissionUpdateResult();
        if (!_curQuests.TryGetValue(questId, out var quest) || quest.QuestState != 2 || quest.Objectives.Count > 0)
            return result;

        CompleteQuestAndAdvance(quest, catalog, roleBaseInfo, result);
        return result;
    }

    public MissionUpdateResult CompleteQuestDirect(string questId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var result = new MissionUpdateResult();
        if (!_curQuests.TryGetValue(questId, out var quest) || quest.QuestState != 2)
            return result;

        if (quest.Objectives.Count == 0)
        {
            CompleteQuestAndAdvance(quest, catalog, roleBaseInfo, result);
            return result;
        }

        var qDef = FindQuestDef(questId, catalog);
        var ops = quest.Objectives.Keys
            .Select(k => new ObjectiveValueOp { ConditionId = k, Value = GetRequiredObjectiveTargetCount(qDef, k), IsAdd = false })
            .ToList();
        return ApplyObjectiveOps(questId, ops, catalog, roleBaseInfo);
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

    private void CompleteQuestAndAdvance(
        QuestProgressState quest, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo, MissionUpdateResult result)
    {
        quest.QuestState = 3; // QsCompleted
        result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = quest.QuestId, QuestState = 3, RoleBaseInfo = roleBaseInfo });

        var qDef = FindQuestDef(quest.QuestId, catalog);
        if (!string.IsNullOrEmpty(qDef?.RewardId))
            result.CompletedRewardIds.Add(qDef.RewardId);

        if (!TryAdvanceToNextQuest(quest.QuestId, catalog, out string missionId, out string? nextQuestId, out bool missionCompleted, out var activatedHidden))
            return;

        if (missionCompleted && catalog.Get(missionId) is { RewardId: { Length: > 0 } missionReward })
            result.CompletedRewardIds.Add(missionReward);

        if (nextQuestId != null && _curQuests.TryGetValue(nextQuestId, out var nextQuest))
        {
            result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = nextQuest.QuestId, QuestState = 2, RoleBaseInfo = roleBaseInfo });
            result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = nextQuest.QuestId, QuestObjectives = [.. nextQuest.Objectives.Values] });
        }

        foreach (string hId in activatedHidden)
        {
            if (_curQuests.TryGetValue(hId, out var hQuest))
            {
                result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = hQuest.QuestId, QuestState = 2, RoleBaseInfo = roleBaseInfo });
                if (hQuest.Objectives.Count > 0)
                    result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = hQuest.QuestId, QuestObjectives = [.. hQuest.Objectives.Values] });
            }
        }

        if (_missions.TryGetValue(missionId, out var mission))
        {
            result.MissionUpdates.Add(new ScMissionStateUpdate
            {
                MissionId = mission.MissionId,
                MissionState = mission.MissionState,
                SucceedId = mission.SucceedId,
                RoleBaseInfo = roleBaseInfo
            });
        }

        if (missionCompleted)
        {
            string? nextMissionId = catalog.GetNextMissionId(missionId);
            if (!string.IsNullOrEmpty(nextMissionId))
                AcceptMissionInternal(nextMissionId, catalog, roleBaseInfo, result, setTrack: true);
        }
    }

    public MissionUpdateResult AdvanceTrackedQuestStep(MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var active = _curQuests.Values.FirstOrDefault(q =>
            q.QuestId.StartsWith(TrackMissionId, StringComparison.Ordinal) &&
            q.QuestState == 2 &&
            q.Objectives.Values.Any(o => !o.IsComplete));

        if (active == null)
            return new MissionUpdateResult();

        var pending = active.Objectives.Values.First(o => !o.IsComplete);
        return ApplyObjectiveOps(
            active.QuestId,
            [new ObjectiveValueOp { ConditionId = pending.ConditionId, Value = 1, IsAdd = true }],
            catalog,
            roleBaseInfo);
    }

    public MissionUpdateResult AdvancePrologueToQuestIfBehind(string targetQuestId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var aggregate = new MissionUpdateResult();
        if (IsQuestProcessing(targetQuestId)) return aggregate;

        var def = catalog.Get(PrologueMissionId);
        if (def == null) return aggregate;
        int targetIdx = def.Quests.FindIndex(q => string.Equals(q.QuestId, targetQuestId, StringComparison.Ordinal));
        if (targetIdx <= 0) return aggregate;

        var active = _curQuests.Values.FirstOrDefault(q => q.QuestId.StartsWith(PrologueMissionId, StringComparison.Ordinal) && q.QuestState == 2);
        if (active == null) return aggregate;

        int curIdx = def.Quests.FindIndex(q => string.Equals(q.QuestId, active.QuestId, StringComparison.Ordinal));
        if (curIdx < 0 || curIdx >= targetIdx) return aggregate;

        while (curIdx < targetIdx && _curQuests.Values.FirstOrDefault(q => q.QuestId.StartsWith(PrologueMissionId, StringComparison.Ordinal) && q.QuestState == 2) is { } cur)
        {
            var curDef = FindQuestDef(cur.QuestId, catalog);
            var ops = cur.Objectives.Keys
                .Select(k => new ObjectiveValueOp { ConditionId = k, Value = GetRequiredObjectiveTargetCount(curDef, k), IsAdd = false })
                .ToList();
            if (ops.Count == 0) break;
            var res = ApplyObjectiveOps(cur.QuestId, ops, catalog, roleBaseInfo);
            aggregate.AbsorbChild(res);
            curIdx++;
        }
        return aggregate;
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

    private bool TryAdvanceToNextQuest(
        string questId,
        MissionConfigLoader catalog,
        out string missionId,
        out string? nextQuestId,
        out bool missionCompleted,
        out List<string> activatedHidden)
    {
        missionId = string.Empty;
        nextQuestId = null;
        missionCompleted = false;
        activatedHidden = [];

        int sep = questId.IndexOf("_q#", StringComparison.Ordinal);
        if (sep < 0) return false;

        missionId = questId[..sep];
        var def = catalog.Get(missionId);
        if (def == null) return false;

        int idx = def.Quests.FindIndex(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
        if (idx < 0) return false;

        bool wasHidden = def.Quests[idx].Hidden;
        _curQuests.Remove(questId);
        if (wasHidden)
            return true;

        var completedDef = def.Quests[idx];
        if (completedDef.NextHiddenQuestNum > 0)
        {
            foreach (var hDef in ResolveLinkedHiddenQuests(def, idx))
            {
                if (_curQuests.ContainsKey(hDef.QuestId)) continue;
                _curQuests[hDef.QuestId] = BuildQuestProgress(hDef);
                activatedHidden.Add(hDef.QuestId);
            }
        }

        var next = def.Quests.Skip(idx + 1).FirstOrDefault(q => !q.Hidden);
        if (next != null)
        {
            _curQuests[next.QuestId] = BuildQuestProgress(next);
            nextQuestId = next.QuestId;
        }
        else if (_missions.TryGetValue(missionId, out var mission))
        {
            mission.MissionState = 3; // MsCompleted
            missionCompleted = true;
            string prefix = missionId + "_";
            foreach (string leftover in _curQuests.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToList())
                _curQuests.Remove(leftover);
        }

        return true;
    }

    private static List<QuestDefinition> ResolveLinkedHiddenQuests(MissionDefinition def, int completedIdx)
    {
        var parent = def.Quests[completedIdx];
        int needed = parent.NextHiddenQuestNum;
        if (needed <= 0) return [];

        var result = new List<QuestDefinition>(needed);
        for (int i = completedIdx + 1; i < def.Quests.Count && result.Count < needed; i++)
        {
            var cand = def.Quests[i];
            if (!cand.Hidden) break;
            if (cand.TriggerReason == 4 && !string.IsNullOrEmpty(cand.EnterMissionAreaId))
                continue;
            result.Add(cand);
        }

        if (result.Count < needed && !string.IsNullOrEmpty(parent.OrdinalKey))
        {
            string pOrd = parent.OrdinalKey;
            foreach (var cand in def.Quests)
            {
                if (result.Count >= needed) break;
                if (!cand.Hidden || result.Contains(cand)) continue;
                if (cand.TriggerReason == 4 && !string.IsNullOrEmpty(cand.EnterMissionAreaId))
                    continue;

                string cOrd = cand.OrdinalKey;
                bool matches =
                    cOrd.StartsWith(pOrd + "h", StringComparison.OrdinalIgnoreCase) ||
                    cOrd.StartsWith(pOrd + "-", StringComparison.OrdinalIgnoreCase) ||
                    cOrd.StartsWith(pOrd + ".", StringComparison.OrdinalIgnoreCase) ||
                    (pOrd.All(char.IsDigit) && cOrd.Length == pOrd.Length + 1 && cOrd.StartsWith(pOrd, StringComparison.Ordinal) && cOrd[^1] == '1') ||
                    cand.QuestId.Contains($"_{pOrd}h", StringComparison.OrdinalIgnoreCase);

                if (matches)
                    result.Add(cand);
            }
        }

        return result;
    }

    private static QuestDefinition? FindQuestDef(string questId, MissionConfigLoader catalog)
    {
        int sep = questId.IndexOf("_q#", StringComparison.Ordinal);
        if (sep < 0) return null;
        return catalog.Get(questId[..sep])?.Quests.FirstOrDefault(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
    }

    private static QuestProgressState BuildQuestProgress(QuestDefinition def)
    {
        var qp = new QuestProgressState { QuestId = def.QuestId, QuestState = 2 };
        foreach (string key in def.ObjectiveKeys)
        {
            if (!string.IsNullOrWhiteSpace(key))
                qp.Objectives[key] = MakeEmptyObjective(key);
        }
        return qp;
    }

    private static QuestObjective MakeEmptyObjective(string conditionId) => new()
    {
        ConditionId = conditionId,
        IsComplete = false,
        Values = new Dictionary<string, int> { [conditionId] = 0 }
    };
}
