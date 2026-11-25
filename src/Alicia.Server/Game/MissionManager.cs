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
}

/// <summary>
/// Tracks active missions, quests, objectives, and completed guide groups for a player session.
/// </summary>
public sealed class MissionManager
{
    public const string PrologueMissionId = "mission_mai_e0m1";
    public const string PrologueFirstQuestId = "mission_mai_e0m1_q#2";

    private readonly SortedDictionary<string, MissionProgressState> _missions = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, QuestProgressState> _curQuests = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideGroups = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideKeySteps = new(StringComparer.Ordinal);

    public string TrackMissionId { get; private set; } = string.Empty;

    public void ResetToStarter(MissionConfigLoader catalog)
    {
        TrackMissionId = string.Empty;
        _missions.Clear();
        _curQuests.Clear();
        _completedGuideGroups.Clear();
        _completedGuideKeySteps.Clear();
        EnsureBootstrap(catalog);
    }

    public void LoadFromSave(MissionsSaveState save, MissionConfigLoader catalog)
    {
        TrackMissionId = save.TrackMissionId ?? string.Empty;
        _missions.Clear();
        _curQuests.Clear();
        _completedGuideGroups.Clear();
        _completedGuideKeySteps.Clear();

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
            _curQuests[q.QuestId] = qp;
        }

        foreach (string g in save.CompletedGuideGroups) _completedGuideGroups.Add(g);
        foreach (string k in save.CompletedGuideKeySteps) _completedGuideKeySteps.Add(k);

        EnsureBootstrap(catalog);
    }

    public MissionsSaveState ExportSave() => new()
    {
        TrackMissionId = TrackMissionId,
        Missions = _missions.Values.Select(m => new SavedMission
        {
            MissionId = m.MissionId,
            MissionState = m.MissionState,
            SucceedId = m.SucceedId
        }).ToList(),
        Quests = _curQuests.Values.Select(q => new SavedQuest
        {
            QuestId = q.QuestId,
            QuestState = q.QuestState,
            Objectives = q.Objectives.Values.Select(o => new SavedQuestObjective
            {
                ConditionId = o.ConditionId,
                IsComplete = o.IsComplete,
                Value = o.Values.GetValueOrDefault(o.ConditionId)
            }).ToList()
        }).ToList(),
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
        _missions[missionId] = new MissionProgressState
        {
            MissionId = missionId,
            MissionState = 2, // MsProcessing
            SucceedId = 0
        };

        var def = catalog.Get(missionId);
        var firstQuest = def?.Quests.FirstOrDefault(q => q.ObjectiveKeys.Count > 0);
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
                Objectives = { ["2"] = MakeEmptyObjective("2") }
            };
        }
    }

    public bool HasMission(string missionId) => _missions.ContainsKey(missionId);
    public void TrackMission(string missionId) => TrackMissionId = missionId;
    public void StopTracking() => TrackMissionId = string.Empty;
    public void MarkGuideGroupCompleted(string id) => _completedGuideGroups.Add(id);
    public void MarkGuideKeyStepCompleted(string id) => _completedGuideKeySteps.Add(id);

    public ScSyncAllMission BuildSyncMissionPacket() => new()
    {
        TrackMissionId = TrackMissionId,
        Missions = _missions.ToDictionary(
            kv => kv.Key,
            kv => new Mission
            {
                MissionId = kv.Value.MissionId,
                MissionState = kv.Value.MissionState,
                SucceedId = kv.Value.SucceedId
            }),
        CurQuests = _curQuests.ToDictionary(
            kv => kv.Key,
            kv => new Quest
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
        if (_missions.ContainsKey(missionId))
            return null;

        var def = catalog.Get(missionId);
        if (def == null)
            return null;

        _missions[missionId] = new MissionProgressState { MissionId = missionId, MissionState = 2, SucceedId = 0 };
        var result = new MissionUpdateResult();
        result.MissionUpdates.Add(new ScMissionStateUpdate
        {
            MissionId = missionId,
            MissionState = 2,
            SucceedId = 0,
            RoleBaseInfo = roleBaseInfo
        });

        var firstQuest = def.Quests.FirstOrDefault(q => q.ObjectiveKeys.Count > 0);
        if (firstQuest != null)
        {
            var qp = BuildQuestProgress(firstQuest);
            _curQuests[firstQuest.QuestId] = qp;
            result.StateUpdates.Add(new ScQuestStateUpdate
            {
                QuestId = qp.QuestId,
                QuestState = 2,
                RoleBaseInfo = roleBaseInfo
            });
            result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate
            {
                QuestId = qp.QuestId,
                QuestObjectives = [.. qp.Objectives.Values]
            });
        }

        return result;
    }

    public MissionUpdateResult ApplyObjectiveOps(
        string questId,
        IReadOnlyList<ObjectiveValueOp> ops,
        MissionConfigLoader catalog,
        RoleBaseInfo? roleBaseInfo)
    {
        var result = new MissionUpdateResult();
        if (!_curQuests.TryGetValue(questId, out var quest))
            return result;

        foreach (var op in ops)
        {
            if (!quest.Objectives.TryGetValue(op.ConditionId, out var obj))
            {
                obj = MakeEmptyObjective(op.ConditionId);
                quest.Objectives[op.ConditionId] = obj;
            }

            int cur = obj.Values.GetValueOrDefault(op.ConditionId);
            int next = op.IsAdd ? cur + op.Value : op.Value;
            obj.Values[op.ConditionId] = next;
            obj.IsComplete = next > 0;
        }

        result.ReplyObjectiveUpdate = new ScQuestObjectivesUpdate
        {
            QuestId = quest.QuestId,
            QuestObjectives = [.. quest.Objectives.Values]
        };

        if (quest.Objectives.Count == 0 || !quest.Objectives.Values.All(o => o.IsComplete))
            return result;

        quest.QuestState = 3; // QsCompleted
        result.StateUpdates.Add(new ScQuestStateUpdate
        {
            QuestId = quest.QuestId,
            QuestState = 3,
            RoleBaseInfo = roleBaseInfo
        });

        if (TryAdvanceToNextQuest(questId, catalog, out string missionId, out string? nextQuestId))
        {
            if (nextQuestId != null && _curQuests.TryGetValue(nextQuestId, out var nextQuest))
            {
                result.StateUpdates.Add(new ScQuestStateUpdate
                {
                    QuestId = nextQuest.QuestId,
                    QuestState = 2,
                    RoleBaseInfo = roleBaseInfo
                });
                result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate
                {
                    QuestId = nextQuest.QuestId,
                    QuestObjectives = [.. nextQuest.Objectives.Values]
                });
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
        }

        return result;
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

    private bool TryAdvanceToNextQuest(string questId, MissionConfigLoader catalog, out string missionId, out string? nextQuestId)
    {
        missionId = string.Empty;
        nextQuestId = null;

        int sep = questId.IndexOf("_q#", StringComparison.Ordinal);
        if (sep < 0) return false;

        missionId = questId[..sep];
        var def = catalog.Get(missionId);
        if (def == null) return false;

        int idx = def.Quests.FindIndex(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
        if (idx < 0) return false;

        _curQuests.Remove(questId);
        if (idx + 1 < def.Quests.Count)
        {
            var next = def.Quests[idx + 1];
            _curQuests[next.QuestId] = BuildQuestProgress(next);
            nextQuestId = next.QuestId;
        }
        else if (_missions.TryGetValue(missionId, out var mission))
        {
            mission.MissionState = 3; // MsCompleted
        }

        return true;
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
