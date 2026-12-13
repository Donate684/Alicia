using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{

    public MissionUpdateResult? AcceptMission(string missionId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo,
        InventoryManager? inventory = null)
    {
        if (_missions.ContainsKey(missionId) || missionId is PreventionSideMission.Mission or FieldCultivationMission.Mission
            or TerrellMission.Mission or TerrellMission.PlantMission or ChipTreasureMission.Mission or ReadingSideMission.Mission or ScottSideMission.Mission ||
            RemainingSideMissions.OwnsMission(missionId) || SideMissionScriptAcceptance.RequiresScriptAcceptance(missionId)) return null;
        if (catalog.Get(missionId) is not { MissionType: not 3 }) return null;
        if (missionId == "mission_gpl_e2m2" && GetScriptMissionState("mission_gpl_e2m1") != 3) return null;
        if (catalog.Get(missionId) is { } definition && catalog.AcceptanceEvidence.Resolve(definition) != null &&
            !CanAcceptSourceSideMission(definition, catalog, inventory)) return null;

        var result = new MissionUpdateResult();
        AcceptMissionInternal(missionId, catalog, roleBaseInfo, result, setTrack: false);
        return result;
    }

    internal MissionUpdateResult AcceptScriptSideMission(string missionId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var result = new MissionUpdateResult();
        AcceptMissionInternal(missionId, catalog, roleBaseInfo, result, setTrack: false);
        return result;
    }

    internal MissionUpdateResult StartBlocMission(string id, MissionConfigLoader catalog, RoleBaseInfo role)
    {
        var result = new MissionUpdateResult();
        AcceptMissionInternal(id, catalog, role, result, setTrack: false);
        return result;
    }

    internal void RemoveBlocMission(string id, MissionConfigLoader catalog)
    {
        if (catalog.Get(id) is not { MissionType: 3 } definition) return;
        _missions.Remove(id);
        foreach (var quest in definition.Quests)
        {
            _curQuests.Remove(quest.QuestId);
            _countedEnemyKills.RemoveWhere(k => k.QuestId == quest.QuestId);
        }
        if (TrackMissionId == id) StopTracking();
    }

    internal MissionUpdateResult UpdateBlocProgress(string id, int completed, int required, MissionConfigLoader catalog, RoleBaseInfo role)
    {
        string quest = id + "_q#1";
        if (!IsQuestProcessing(quest) || catalog.GetQuest(quest)?.Objectives.SingleOrDefault()?.Condition is not
            { Type: "CheckCompletedBlocMissionNum" } condition) return new();
        int previous = _curQuests[quest].Objectives.GetValueOrDefault(condition.ConditionId)?.Values.GetValueOrDefault(condition.ConditionId) ?? 0;
        return completed == previous ? new() :
            ApplyObjectiveOps(quest, [new() { ConditionId = condition.ConditionId, Value = Math.Min(completed, required) }], catalog, role);
    }

    internal MissionUpdateResult AcceptSideMissionFromDialog(string dialog, IReadOnlyList<string> trunks,
        MissionConfigLoader catalog, RoleBaseInfo role)
    {
        var result = new MissionUpdateResult();
        if (PreventionSideMission.IsAcceptance(dialog, trunks, role.SceneName, catalog))
            AcceptMissionInternal(PreventionSideMission.Mission, catalog, role, result, setTrack: false);
        if (FieldCultivationMission.IsAcceptance(dialog, trunks, role.SceneName, catalog))
            AcceptMissionInternal(FieldCultivationMission.Mission, catalog, role, result, setTrack: false);
        if (TerrellMission.IsAcceptance(dialog, trunks, role.SceneName, catalog))
            AcceptMissionInternal(TerrellMission.Mission, catalog, role, result, setTrack: false);
        if (ReadingSideMission.IsAcceptance(dialog, trunks, role.SceneName,
            GetScriptMissionState(ReadingSideMission.StoryGate) == 3, catalog))
            AcceptMissionInternal(ReadingSideMission.Mission, catalog, role, result, setTrack: false);
        if (ScottSideMission.IsAcceptance(dialog, trunks, role.SceneName,
            GetScriptMissionState(ScottSideMission.StoryGate) == 3, catalog))
            AcceptMissionInternal(ScottSideMission.Mission, catalog, role, result, setTrack: false);
        if (RemainingSideMissions.DialogEntry(dialog, role.SceneName, trunks) is { } mission &&
            catalog.Get(mission)?.Route != null && !HasMission(mission) &&
            (mission != RemainingSideMissions.Warehouse ||
                GetScriptQuestState(RemainingSideMissions.WarehousePrerequisite, catalog) == 3))
        {
            AcceptMissionInternal(mission, catalog, role, result, setTrack: false);
            if (mission == RemainingSideMissions.Warehouse)
                AdvanceWarehouseOpeningDialog(dialog, trunks, catalog, role, result);
        }
        return result;
    }

    private void AdvanceWarehouseOpeningDialog(string dialog, IReadOnlyList<string> trunks,
        MissionConfigLoader catalog, RoleBaseInfo role, MissionUpdateResult result)
    {
        // The opening dialogue completes q#00 and then q#01. Each evaluation
        // sees the stages active at its start, so q#01 needs a second pass.
        result.AbsorbChild(EvaluateDialogConditions(dialog, catalog, role, trunks));
        result.AbsorbChild(EvaluateDialogConditions(dialog, catalog, role, trunks));
    }

    internal MissionUpdateResult AcceptRemainingSideMission(string id, MissionConfigLoader catalog, RoleBaseInfo? role)
    {
        var result = new MissionUpdateResult();
        if (catalog.Get(id)?.Route == null) return result;
        string tracked = TrackMissionId;
        AcceptMissionInternal(id, catalog, role, result, setTrack: false);
        TrackMissionId = tracked;
        return result;
    }

    private void AcceptMissionInternal(
        string missionId, MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo, MissionUpdateResult result, bool setTrack)
    {
        if (_missions.ContainsKey(missionId)) return;
        var def = catalog.Get(missionId);
        if (def == null) return;

        _missions[missionId] = new MissionProgressState { MissionId = missionId, MissionState = 2, SucceedId = 0 };
        ConfigureRouteVisibility(catalog);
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

        var firstQuest = def.ProgressionQuests.FirstOrDefault(q => !q.Hidden) ?? def.ProgressionQuests.FirstOrDefault();
        if (firstQuest != null)
        {
            var qp = BuildQuestProgress(firstQuest);
            _curQuests[firstQuest.QuestId] = qp;
            result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = qp.QuestId, QuestState = 2, RoleBaseInfo = roleBaseInfo });
            result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = qp.QuestId, QuestObjectives = BuildClientObjectives(qp, catalog) });
        }
    }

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
            result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = nextQuest.QuestId, QuestObjectives = BuildClientObjectives(nextQuest, catalog) });
        }

        foreach (string hId in activatedHidden)
        {
            if (_curQuests.TryGetValue(hId, out var hQuest))
            {
                result.StateUpdates.Add(new ScQuestStateUpdate { QuestId = hQuest.QuestId, QuestState = 2, RoleBaseInfo = roleBaseInfo });
                if (hQuest.Objectives.Count > 0)
                    result.NotifyObjectiveUpdates.Add(new ScQuestObjectivesUpdate { QuestId = hQuest.QuestId, QuestObjectives = BuildClientObjectives(hQuest, catalog) });
                else if (MissionPresentationStages.IsVerifiedEmptyHidden(hId) &&
                         FindQuestDef(hId, catalog) is { Hidden: true, AutoSucceed: true, Objectives.Count: 0 })
                    result.AbsorbChild(CompleteZeroObjectiveQuest(hId, catalog, roleBaseInfo));
            }
        }

        // A quest transition does not accept the mission again. The original HUD
        // treats every Processing mission notification as a fresh "New Mission".
        if (missionCompleted && _missions.TryGetValue(missionId, out var mission))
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
            string? nextMissionId = ResolveNextMissionId(missionId, catalog);
            if (!string.IsNullOrEmpty(nextMissionId))
            {
                string tracked = TrackMissionId;
                AcceptMissionInternal(nextMissionId, catalog, roleBaseInfo, result, setTrack: tracked == missionId);
                if (missionId == "mission_gpl_e2m1" && tracked != missionId) TrackMissionId = tracked;
            }
        }
    }

    private string? ResolveNextMissionId(string completedMissionId, MissionConfigLoader catalog)
    {
        if (string.Equals(completedMissionId, "mission_mai_e2m9", StringComparison.OrdinalIgnoreCase) &&
            _missions.TryGetValue(completedMissionId, out var e2m9))
        {
            return e2m9.SucceedId == 1 ? "mission_mai_e2m7" : "mission_mai_e2m6";
        }
        if (string.Equals(completedMissionId, "mission_mai_e2m6", StringComparison.OrdinalIgnoreCase))
        {
            if (!_missions.ContainsKey("mission_mai_e2m7"))
                return "mission_mai_e2m7";
            return _missions.TryGetValue("mission_mai_e2m7", out var m7) && m7.MissionState == 3 ? "mission_mai_e2m8" : null;
        }
        if (string.Equals(completedMissionId, "mission_mai_e2m7", StringComparison.OrdinalIgnoreCase))
        {
            if (!_missions.ContainsKey("mission_mai_e2m6"))
                return "mission_mai_e2m6";
            return _missions.TryGetValue("mission_mai_e2m6", out var m6) && m6.MissionState == 3 ? "mission_mai_e2m8" : null;
        }
        return catalog.GetNextMissionId(completedMissionId);
    }

    public MissionUpdateResult AdvanceTrackedQuestStep(MissionConfigLoader catalog, RoleBaseInfo? roleBaseInfo)
    {
        var active = _curQuests.Values.FirstOrDefault(q =>
            ResolveQuestOwner(q.QuestId, catalog)?.MissionId == TrackMissionId &&
            q.QuestState == 2 &&
            q.Objectives.Values.Any(o => !o.IsComplete));

        if (active == null)
            return new MissionUpdateResult();

        var pending = BuildClientObjectives(active, catalog).First(o => !o.IsComplete);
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

        var def = ResolveQuestOwner(questId, catalog);
        if (def == null) return false;
        missionId = def.MissionId;

        // The standalone side objective unlocks Trust through its own completion.
        if (questId == RemainingSideMissions.TrustPrerequisite && missionId == "mai_e2m2")
            return true;

        var sequence = def.ProgressionQuests;
        int idx = sequence.FindIndex(q => string.Equals(q.QuestId, questId, StringComparison.Ordinal));
        if (def.Route != null)
            return AdvanceReviewedRoute(def, questId, catalog, out nextQuestId, out missionCompleted, activatedHidden);
        if (idx < 0) return false;

        bool wasHidden = def.Quests[idx].Hidden;
        // Norbert's dialog reads each submitted find's completed quest state.
        if (wasHidden && (RuinsQuestFinds.IsSecondSubmitQuest(questId) || FungusSideMission.IsSubmitQuest(questId) ||
            FieldCultivationMission.IsPlantQuest(questId))) return true;
        _curQuests.Remove(questId);
        if (PreventionSideMission.IsPlatformHint(questId) && catalog.GetQuest(questId + "_1") is
            { Hidden: true, AutoSucceed: true, Objectives.Count: 0 } hintRadio && !_curQuests.ContainsKey(hintRadio.QuestId))
        {
            _curQuests[hintRadio.QuestId] = BuildQuestProgress(hintRadio);
            activatedHidden.Add(hintRadio.QuestId);
        }
        if (questId == FungusSideMission.EarlyHandIn && catalog.GetQuest(FungusSideMission.EarlyFade) is
            { Hidden: true, AutoSucceed: true, Objectives.Count: 0 } fade && !_curQuests.ContainsKey(fade.QuestId))
        {
            _curQuests[fade.QuestId] = BuildQuestProgress(fade);
            activatedHidden.Add(fade.QuestId);
        }
        if (string.Equals(missionId, "mission_mai_e2m9", StringComparison.OrdinalIgnoreCase) &&
            questId is "mission_mai_e2m9_q#473cbd" or "mission_mai_e2m9_q#1b7afe" or "mission_mai_e2m9_q#d11590" or "mission_mai_e2m9_q#1c1c03" &&
            _missions.TryGetValue(missionId, out var e2m9))
        {
            e2m9.SucceedId = questId is "mission_mai_e2m9_q#473cbd" or "mission_mai_e2m9_q#1b7afe" ? 1 : 0;
            e2m9.MissionState = 3; // MsCompleted
            missionCompleted = true;
            foreach (string leftover in _curQuests.Keys.Where(k => ResolveQuestOwner(k, catalog) == def).ToList())
                _curQuests.Remove(leftover);
            return true;
        }
        foreach (var hDef in ResolveLinkedHiddenQuests(def, idx, catalog))
        {
            if (_curQuests.ContainsKey(hDef.QuestId)) continue;
            _curQuests[hDef.QuestId] = BuildQuestProgress(hDef);
            activatedHidden.Add(hDef.QuestId);
        }
        if (wasHidden)
            return true;

        // Entries after Norbert's original final action are unused submit aliases.
        var next = questId == RuinsQuestFinds.Ending || string.Equals(def.CompletionQuestId, questId, StringComparison.Ordinal)
            ? null : sequence.Skip(idx + 1).FirstOrDefault(q => !q.Hidden);
        if (next != null)
        {
            _curQuests[next.QuestId] = BuildQuestProgress(next);
            nextQuestId = next.QuestId;
        }
        else if (_missions.TryGetValue(missionId, out var mission))
        {
            mission.MissionState = 3; // MsCompleted
            missionCompleted = true;
            foreach (string leftover in _curQuests.Keys.Where(k => ResolveQuestOwner(k, catalog) == def).ToList())
                _curQuests.Remove(leftover);
        }

        return true;
    }

    private static List<QuestDefinition> ResolveLinkedHiddenQuests(MissionDefinition def, int completedIdx, MissionConfigLoader catalog)
    {
        var parent = def.Quests[completedIdx];
        int needed = parent.NextHiddenQuestNum;
        if (needed <= 0) return [];
        if (parent.Hidden)
        {
            if (MissionPresentationStages.StartsResearchEntranceRadio(def, parent) &&
                catalog.GetQuest(MissionPresentationStages.ResearchEntranceRadio) is
                    { Hidden: true, AutoSucceed: true, Objectives.Count: 0 } radio)
                return [radio];
            return [];
        }
        if (parent.QuestId == FungusSideMission.Setup && parent.NextHiddenQuestNum == 4)
            return FungusSideMission.SubmitQuests.Prepend(FungusSideMission.EarlyHandIn)
                .Select(catalog.GetQuest).OfType<QuestDefinition>().Where(q => q.Hidden).ToList();
        // Both dialogs submit to q#0_2..4. The duplicate q#1_2..4 never own a hand-in.
        if (parent.QuestId == FungusSideMission.Collect) return [];
        if (parent.QuestId == PreventionSideMission.ReadTerminal && parent.NextHiddenQuestNum == 3)
            return PreventionSideMission.PlatformHints.Select(catalog.GetQuest)
                .OfType<QuestDefinition>().Where(q => q.Hidden).ToList();
        if (parent.QuestId == FieldCultivationMission.InspectPlots && parent.NextHiddenQuestNum == 3)
            return def.Quests.Where(q => q.Hidden && FieldCultivationMission.IsPlantQuest(q.QuestId)).ToList();
        if (parent.QuestId == "mission_fac_e2m2_2#1" &&
            MissionPresentationStages.IsFactorySetup(parent, "map01_lv001", def))
            return def.Quests.Where(q => q.Hidden).ToList();
        if (def.MissionId == "mission_mai_e2m4")
        {
            string[] ids = parent.QuestId switch
            {
                "mission_mai_e2m4_q#05" => ["mission_e2m4_q#5h2"],
                "mission_mai_e2m4_q#10" => ["mission_e2m4_q#10h2"],
                "mission_mai_e2m4_q#20" => ["mission_e2m4_q#20h2"],
                "mission_mai_e2m4_q#40" => ["mission_e2m4_q#40h2", "mission_e2m4_q#40h1"],
                _ => []
            };
            if (ids.Length > 0)
                return ids.Select(catalog.GetQuest).OfType<QuestDefinition>().Where(q => q.Hidden).ToList();
        }
        if (catalog.EntryEvidence.ReviewedHiddenFor(parent.QuestId, catalog) is { } reviewed) return reviewed;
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

    private QuestDefinition? FindQuestDef(string questId, MissionConfigLoader catalog)
    {
        return ResolveQuestDefinition(questId, catalog);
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
