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
public sealed partial class MissionManager
{
    public const string PrologueMissionId = "mission_mai_e0m1";
    public const string PrologueFirstQuestId = "mission_mai_e0m1_q#1";

    private readonly SortedDictionary<string, MissionProgressState> _missions = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, QuestProgressState> _curQuests = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideGroups = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completedGuideKeySteps = new(StringComparer.Ordinal);
    private readonly HashSet<(string QuestId, ulong EntityId)> _countedEnemyKills = [];
    private readonly HashSet<string> _serverConditionOnlyQuestIds = new(StringComparer.Ordinal);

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
        _serverConditionOnlyQuestIds.Clear();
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
                    Values = new Dictionary<string, int>(obj.SubConditionValues ?? []) { [obj.ConditionId] = obj.Value }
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

        ConfigureRouteVisibility(catalog);
        EnsureBootstrap(catalog);
        ReconcileAreaEntryQuests(catalog, null);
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
                Value = o.Values.GetValueOrDefault(o.ConditionId),
                SubConditionValues = o.Values.Count > 1
                    ? o.Values.Where(v => v.Key != o.ConditionId).ToDictionary(v => v.Key, v => v.Value)
                    : null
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
        var firstQuest = def?.ProgressionQuests.FirstOrDefault(q => !q.Hidden) ?? def?.ProgressionQuests.FirstOrDefault();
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

    public int GetScriptQuestState(string questId, MissionConfigLoader catalog) =>
        _curQuests.TryGetValue(questId, out var quest) ? quest.QuestState :
        IsQuestCompletedOrPassed(questId, catalog) ? 3 : 0;

    public int GetScriptMissionState(string missionId) =>
        _missions.TryGetValue(missionId, out var mission) ? mission.MissionState : 0;

    public bool HasMission(string missionId) => _missions.ContainsKey(missionId);
    public bool IsQuestProcessing(string questId) => _curQuests.TryGetValue(questId, out var q) && q.QuestState == 2;

    /// <summary>
    /// Returns true if <paramref name="questId"/> has already been completed or superseded by a later quest
    /// (used for questlock barriers such as <c>int_barrierwall_questlocknetwork</c>).
    /// </summary>
    public bool IsQuestCompletedOrPassed(string questId, MissionConfigLoader catalog)
    {
        if (string.IsNullOrEmpty(questId)) return false;
        if (_curQuests.TryGetValue(questId, out var finished) && finished.QuestState == 3) return true;
        if (_curQuests.TryGetValue(questId, out var active) && active.QuestState == 2)
            return false;

        var def = ResolveQuestOwner(questId, catalog);
        if (def == null) return false;
        string missionId = def.MissionId;
        if (!_missions.TryGetValue(missionId, out var m))
            return false;
        if (m.MissionState >= 3)
            return true;

        var sequence = def.ProgressionQuests;
        int targetIdx = sequence.FindIndex(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
        if (targetIdx < 0) return false;

        foreach (var qp in _curQuests.Values.Where(x => x.QuestState == 2 && ResolveQuestOwner(x.QuestId, catalog) == def))
        {
            int curIdx = sequence.FindIndex(q => string.Equals(q.QuestId, qp.QuestId, StringComparison.Ordinal));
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

    public ScSyncAllMission BuildSyncMissionPacket() => new()
    {
        TrackMissionId = TrackMissionId,
        Missions = _missions.ToDictionary(kv => kv.Key, kv => new Mission
        {
            MissionId = kv.Value.MissionId,
            MissionState = kv.Value.MissionState,
            SucceedId = kv.Value.SucceedId
        }),
        CurQuests = _curQuests.Where(kv => kv.Value.QuestState != 2 || !_serverConditionOnlyQuestIds.Contains(kv.Key)).ToDictionary(kv => kv.Key, kv => new Quest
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
}
