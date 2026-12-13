using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    internal MissionUpdateResult ReconcileEndgameEntry(MissionConfigLoader catalog, RoleBaseInfo role)
    {
        const string id = "mission_gpl_e2m1";
        var result = new MissionUpdateResult();
        if (!_missions.ContainsKey(id) && catalog.Get(id) is { } mission && CanAcceptSourceSideMission(mission, catalog, null))
        {
            string tracked = TrackMissionId;
            AcceptMissionInternal(id, catalog, role, result, setTrack: false);
            TrackMissionId = tracked;
        }
        return result;
    }

    public MissionUpdateResult ReconcileAutomaticSideMissions(MissionConfigLoader catalog, RoleBaseInfo? role,
        InventoryManager? inventory = null)
    {
        var result = new MissionUpdateResult();
        foreach (var definition in catalog.All)
        {
            if (_missions.ContainsKey(definition.MissionId) || !CanAcceptSourceSideMission(definition, catalog, inventory)) continue;
            string tracked = TrackMissionId;
            AcceptMissionInternal(definition.MissionId, catalog, role, result, setTrack: false);
            TrackMissionId = tracked; // Availability never starts tracking/travel, even with no tracked mission.
        }
        if (role?.SceneName == TerrellMission.Map && TerrellMission.IsAvailable(catalog) && !_missions.ContainsKey(TerrellMission.PlantMission) &&
            (GetScriptMissionState(FieldCultivationMission.Mission) >= 2 || GetScriptMissionState(TerrellMission.Mission) >= 2))
        {
            string tracked = TrackMissionId;
            AcceptMissionInternal(TerrellMission.PlantMission, catalog, role, result, setTrack: false);
            TrackMissionId = tracked;
        }
        ReconcileEpisodeBranchAcceptances(catalog, role, result);
        if (role?.SceneName == RemainingSideMissions.Pass && GetScriptMissionState("mission_mai_e1m9") == 3)
            result.AbsorbChild(AcceptRemainingSideMission(RemainingSideMissions.Trader, catalog, role));
        if (role?.SceneName == RemainingSideMissions.Hub &&
            (GetScriptQuestState(RemainingSideMissions.TrustPrerequisite, catalog) == 3 ||
             GetScriptQuestState("mission_" + RemainingSideMissions.TrustPrerequisite, catalog) == 3))
            result.AbsorbChild(AcceptRemainingSideMission(RemainingSideMissions.Trust, catalog, role));
        return result;
    }

    private void ReconcileEpisodeBranchAcceptances(
        MissionConfigLoader catalog, RoleBaseInfo? role, MissionUpdateResult result)
    {
        if (!_missions.TryGetValue("mission_mai_e2m9", out var e2m9) || e2m9.MissionState != 3)
            return;

        bool e2m6Done = _missions.TryGetValue("mission_mai_e2m6", out var m6) && m6.MissionState == 3;
        bool e2m7Done = _missions.TryGetValue("mission_mai_e2m7", out var m7) && m7.MissionState == 3;
        bool canTrackNext = string.IsNullOrEmpty(TrackMissionId) ||
            (_missions.TryGetValue(TrackMissionId, out var trackedState) && trackedState.MissionState == 3);

        if (!_missions.ContainsKey("mission_mai_e2m7") && (e2m9.SucceedId == 1 || e2m6Done))
            AcceptMissionInternal("mission_mai_e2m7", catalog, role, result, setTrack: canTrackNext);
        if (!_missions.ContainsKey("mission_mai_e2m6") && (e2m9.SucceedId == 0 || e2m7Done))
            AcceptMissionInternal("mission_mai_e2m6", catalog, role, result, setTrack: canTrackNext);
        if (!_missions.ContainsKey("mission_mai_e2m8") && e2m6Done && e2m7Done)
            AcceptMissionInternal("mission_mai_e2m8", catalog, role, result, setTrack: canTrackNext);
    }

    private bool CanAcceptSourceSideMission(MissionDefinition definition, MissionConfigLoader catalog, InventoryManager? inventory)
    {
        var entry = catalog.AcceptanceEvidence.Resolve(definition);
        if (entry == null) return false;
        return entry.Condition.Type switch
        {
            "CheckQuestState" => GetScriptQuestState(entry.Condition.TargetId, catalog) == 3,
            "CheckMissionState" => GetScriptMissionState(entry.Condition.TargetId) == 3,
            "CheckUnlockTech" => inventory?.UnlockedTechnologies.Contains(entry.Condition.TargetId) == true,
            "CheckMissionSucceedId" => _missions.TryGetValue(entry.Condition.TargetId, out var parent) &&
                parent.MissionState == 3 && parent.SucceedId == entry.Condition.TargetState,
            _ => false
        };
    }

    // Cross-mission objectives react to actual persisted state; completing a side
    // mission is distinct from satisfying it because the story needs that mission.
    public MissionUpdateResult EvaluateStoryStateConditions(MissionConfigLoader catalog, RoleBaseInfo? role)
    {
        var aggregate = new MissionUpdateResult();
        for (int pass = 0; pass < 32; pass++)
        {
            var update = EvaluateMatchingConditions(catalog, role, condition =>
            {
                if (IsEndgameFinalCondition(condition)) return null;
                int? actual = condition.Type switch
                {
                    "CheckMissionState" when !string.IsNullOrEmpty(condition.TargetMissionId) => GetScriptMissionState(condition.TargetMissionId),
                    "CheckMissionSucceedId" when !string.IsNullOrEmpty(condition.TargetMissionId) =>
                        _missions.TryGetValue(condition.TargetMissionId, out var sm) && sm.MissionState == 3 ? sm.SucceedId : null,
                    "CheckQuestState" when !string.IsNullOrEmpty(condition.TargetQuestId) => GetScriptQuestState(condition.TargetQuestId, catalog),
                    _ => null
                };
                if (actual == null || condition.TargetInt == null) return null;
                bool? matches = (catalog.EntryEvidence.ResolveMonitorComparer(condition, catalog) ?? condition.CompareOp) switch
                {
                    null or 0 => actual == condition.TargetInt,
                    1 => actual != condition.TargetInt,
                    2 => actual > condition.TargetInt,
                    3 => actual >= condition.TargetInt,
                    4 => actual < condition.TargetInt,
                    5 => actual <= condition.TargetInt,
                    _ => null
                };
                if (matches == false && condition.Type == "CheckQuestState" && condition.TargetQuestId is { } target &&
                    TerrellMission.UsesDiscoveryState(target)) return 0;
                return matches == true ? 1 : null;
            });
            if (!update.HasAnyChange) break;
            aggregate.AbsorbChild(update);
        }
        return aggregate;
    }

    // Called after quest-start notifications (or login sync) reached the client.
    // Verified presentation-only chains and actionless setup entries have no
    // server objective or client completion RPC. Unknown empty stages still wait.
    public MissionUpdateResult ReconcilePresentationStages(string sceneName,
        MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = ReconcileTrustSetup(catalog, roleInfo);
        foreach (var quest in _curQuests.Values.Where(q => q.QuestState == 2).ToList())
        {
            var definition = FindQuestDef(quest.QuestId, catalog);
            if (definition is not { AutoSucceed: true, Objectives.Count: 0 } ||
                !string.IsNullOrEmpty(definition.CompletionDialogId)) continue;
            if (sceneName == TerrellMission.Map && TerrellMission.IsAvailable(catalog) && TerrellMission.IsPresentation(quest.QuestId) ||
                sceneName == ScottSideMission.Map && ScottSideMission.IsAvailable(catalog) && ScottSideMission.IsPresentation(quest.QuestId) ||
                RemainingSideMissions.IsPresentation(sceneName, quest.QuestId) &&
                catalog.GetQuestOwner(quest.QuestId)?.Route != null ||
                sceneName == RemainingSideMissions.Pass && quest.QuestId == RemainingSideMissions.TraderBattle &&
                GetScriptQuestState(RemainingSideMissions.Trader + "#q0_0", catalog) == 3 &&
                GetScriptQuestState(RemainingSideMissions.Trader + "#q0_1", catalog) == 3)
            {
                result.AbsorbChild(CompleteZeroObjectiveQuest(quest.QuestId, catalog, roleInfo));
                continue;
            }
            if (definition.Hidden)
            {
                if (MissionPresentationStages.IsVerifiedEmptyHidden(quest.QuestId) ||
                    MissionPresentationStages.IsHiddenRadio(quest.QuestId, sceneName) ||
                    sceneName == "map01_lv001" && quest.QuestId == "mission_fac_e2m2#3_2_2" &&
                    ResolveQuestOwner(quest.QuestId, catalog)?.Route?.CompletionResults.ContainsKey(quest.QuestId) == true ||
                    quest.QuestId == FungusSideMission.EarlyFade && sceneName == FungusSideMission.Map)
                    result.AbsorbChild(CompleteZeroObjectiveQuest(quest.QuestId, catalog, roleInfo));
                continue;
            }
            var owner = ResolveQuestOwner(quest.QuestId, catalog);
            bool entry = catalog.EntryEvidence.IsVerified(quest.QuestId, sceneName, owner) &&
                string.IsNullOrEmpty(definition.LevelId) && string.IsNullOrEmpty(definition.EnterMissionAreaId) &&
                string.IsNullOrEmpty(definition.RewardId);
            bool ruinsSetup = MissionPresentationStages.IsRuinsSetup(definition, sceneName) &&
                GetScriptQuestState("mission_sid_e2m3_q#0", catalog) == 3;
            bool ruinsEnding = MissionPresentationStages.IsRuinsEnding(definition, sceneName) && RuinsQuestFinds.SecondSubmissionsComplete(this);
            bool fungusPresentation = sceneName == FungusSideMission.Map &&
                (quest.QuestId == FungusSideMission.Setup || quest.QuestId == FungusSideMission.Ending && FungusSideMission.AllItemsSubmitted(this));
            if (!entry && !ruinsSetup && !ruinsEnding && !fungusPresentation &&
                !MissionPresentationStages.IsFactorySetup(definition, sceneName, owner) &&
                !MissionPresentationStages.IsMiningFollowupEnding(quest.QuestId, sceneName, owner) &&
                !MissionPresentationStages.IsVerified(quest.QuestId, sceneName)) continue;
            result.AbsorbChild(CompleteZeroObjectiveQuest(quest.QuestId, catalog, roleInfo));
        }
        return result;
    }

    internal MissionUpdateResult ReconcileTrustSetup(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        // The original setup has no action on any port and has no map or area requirement.
        if (GetScriptMissionState(RemainingSideMissions.Trust) != 2 ||
            catalog.Get(RemainingSideMissions.Trust)?.Route?.MainQuestIds.Take(2).SequenceEqual(
                [RemainingSideMissions.TrustSetup, RemainingSideMissions.TrustFindKenny]) != true ||
            catalog.GetQuest(RemainingSideMissions.TrustSetup) is not
                { TriggerReason: 0, AutoSucceed: true, Hidden: false, Objectives.Count: 0 } setup ||
            !string.IsNullOrEmpty(setup.EnterMissionAreaId) || !string.IsNullOrEmpty(setup.LevelId) ||
            !string.IsNullOrEmpty(setup.CompletionDialogId))
            return new MissionUpdateResult();

        return CompleteZeroObjectiveQuest(RemainingSideMissions.TrustSetup, catalog, roleInfo);
    }

    internal MissionUpdateResult StartBorrellPrerequisite(MissionConfigLoader catalog, RoleBaseInfo roleInfo)
    {
        var result = new MissionUpdateResult();
        const string questId = RemainingSideMissions.TrustPrerequisite;
        if (roleInfo.SceneName != RemainingSideMissions.Park || GetScriptMissionState("mission_mai_e2m2") != 3 ||
            HasMission(RemainingSideMissions.Trust) || _curQuests.ContainsKey(questId) ||
            GetScriptQuestState(questId, catalog) == 3 ||
            catalog.GetQuest(questId) is not { EnterMissionAreaId: "mai_e2m2_q_2newSid", Objectives.Count: 1 } definition ||
            definition.Objectives[0].Condition is not { Type: "CheckTalkFinish", DialogId: "dlg_e2m2q4", SceneId: RemainingSideMissions.Park })
            return result;

        var progress = BuildQuestProgress(definition);
        _curQuests[questId] = progress;
        result.StateUpdates.Add(new() { QuestId = questId, QuestState = 2, RoleBaseInfo = roleInfo });
        result.NotifyObjectiveUpdates.Add(new() { QuestId = questId, QuestObjectives = BuildClientObjectives(progress, catalog) });
        return result;
    }

    internal MissionUpdateResult PrepareRuinsSecondHandIn(MissionConfigLoader catalog,
        IEnumerable<string> pendingSubmissions, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        if (roleInfo?.SceneName != RuinsQuestFinds.Map ||
            GetScriptMissionState(SideMissionScriptAcceptance.MissionId) != 2) return result;

        // An older server could accept the cancel branch as the final dialogue.
        // Return to the real dialogue while leaving all collection progress in place.
        if (IsQuestProcessing(RuinsQuestFinds.Ending) && !RuinsQuestFinds.SecondSubmissionsComplete(this))
        {
            _curQuests.Remove(RuinsQuestFinds.Ending);
            Start(RuinsQuestFinds.SecondTalk);
        }
        if (IsQuestProcessing(RuinsQuestFinds.SecondTalk))
            foreach (string questId in pendingSubmissions) Start(questId);
        return result;

        void Start(string id)
        {
            if (_curQuests.ContainsKey(id) || catalog.GetQuest(id) is not { } definition) return;
            var progress = BuildQuestProgress(definition);
            _curQuests[id] = progress;
            result.StateUpdates.Add(new() { QuestId = id, QuestState = 2, RoleBaseInfo = roleInfo });
            result.NotifyObjectiveUpdates.Add(new() { QuestId = id, QuestObjectives = BuildClientObjectives(progress, catalog) });
        }
    }

    public MissionUpdateResult ReconcileTerminalQuests(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = RestoreReviewedDialogTerminal(catalog, roleInfo);
        foreach (var mission in _missions.Values.Where(m => m.MissionState == 2).ToList())
        {
            string? questId = catalog.Get(mission.MissionId)?.CompletionQuestId;
            if (string.IsNullOrEmpty(questId) || !IsQuestProcessing(questId)) continue;
            var definition = FindQuestDef(questId, catalog);
            var radio = catalog.ArrivalEvidence.Entries.FirstOrDefault(e => e.MissionId == mission.MissionId &&
                e.TerminalQuestId == questId && !string.IsNullOrEmpty(e.TerminalRadioId));
            if (radio != null && (!string.Equals(radio.ArrivalScene, roleInfo?.SceneName, StringComparison.OrdinalIgnoreCase) ||
                _curQuests.Values.Count(q => q.QuestState == 2 && ResolveQuestOwner(q.QuestId, catalog)?.MissionId == mission.MissionId &&
                    FindQuestDef(q.QuestId, catalog)?.Hidden == false) != 1)) continue;
            // Only reviewed terminals: actionless or source-verified nonblocking
            // radio. Dialog/cutscene/wait/unknown empty stages remain excluded.
            if (definition is not { AutoSucceed: true, Hidden: false, Objectives.Count: 0 }) continue;
            if (!string.IsNullOrEmpty(roleInfo?.SceneName) && !string.IsNullOrEmpty(definition.MissionAreaLevelId) &&
                !string.Equals(roleInfo.SceneName, definition.MissionAreaLevelId, StringComparison.OrdinalIgnoreCase)) continue;
            result.AbsorbChild(CompleteZeroObjectiveQuest(questId, catalog, roleInfo));
        }
        return result;
    }

    // Compatibility recovery for the collisionless post-FMV corridor in TAlpha.
    // Kept in one place for both mission updates and reconnects, until client physics is restored.
    public MissionUpdateResult ReconcileSceneTransition(string sceneName, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            IsQuestProcessing("mission_mai_e0m1_q#17"))
            return CompleteQuestDirect("mission_mai_e0m1_q#17", catalog, roleInfo);
        return new MissionUpdateResult();
    }

    private static bool IsObsoleteArrivalCondition(ConditionDefinition condition, MissionConfigLoader catalog) =>
        catalog.ArrivalEvidence.Entries.Any(entry => catalog.Get(entry.MissionId)!.Quests
            .Where(q => entry.LegacyPostTerminalQuestIds.Contains(q.QuestId))
            .Any(q => q.Objectives.Any(o => ReferenceEquals(o.Condition, condition))));

    private MissionUpdateResult RestoreReviewedArrivalObjective(string sceneName, MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var entry in catalog.ArrivalEvidence.Entries.Where(e => string.IsNullOrEmpty(e.TerminalDialogId) &&
                     string.IsNullOrEmpty(e.TerminalRadioId) && e.ArrivalScene == sceneName))
        {
            if (!_missions.TryGetValue(entry.MissionId, out var mission) || mission.MissionState != 2 ||
                IsQuestProcessing(entry.TerminalQuestId)) continue;
            var definition = catalog.Get(entry.MissionId)!;
            var active = _curQuests.Values.Where(q => q.QuestState == 2 &&
                catalog.GetQuestOwner(q.QuestId) == definition && FindQuestDef(q.QuestId, catalog)?.Hidden == false).ToList();
            // This exact legacy successor proves the old linear server passed the
            // terminal objective. Earlier/parallel/unknown main stages never recover.
            if (active.Count != 1 || !entry.LegacyPostTerminalQuestIds.Contains(active[0].QuestId)) continue;
            var terminal = definition.Quests.Single(q => q.QuestId == entry.TerminalQuestId);
            var quest = BuildQuestProgress(terminal);
            _curQuests[quest.QuestId] = quest;
            result.StateUpdates.Add(new() { QuestId = quest.QuestId, QuestState = 2, RoleBaseInfo = roleInfo });
            // Normal CheckPlayerInMap evaluation consumes actual arrival below.
            // The obsolete successor is removed by mission completion, not faked complete.
        }
        return result;
    }

    private MissionUpdateResult RestoreReviewedDialogTerminal(MissionConfigLoader catalog, RoleBaseInfo? roleInfo)
    {
        var result = new MissionUpdateResult();
        foreach (var entry in catalog.ArrivalEvidence.Entries.Where(e => !string.IsNullOrEmpty(e.TerminalDialogId) &&
                     string.Equals(e.ArrivalScene, roleInfo?.SceneName, StringComparison.OrdinalIgnoreCase)))
        {
            if (!_missions.TryGetValue(entry.MissionId, out var mission) || mission.MissionState != 2 ||
                IsQuestProcessing(entry.TerminalQuestId)) continue;
            var definition = catalog.Get(entry.MissionId)!;
            var active = _curQuests.Values.Where(q => q.QuestState == 2 && catalog.GetQuestOwner(q.QuestId) == definition &&
                FindQuestDef(q.QuestId, catalog)?.Hidden == false).ToList();
            if (active.Count != 1 || !entry.LegacyPostTerminalQuestIds.Contains(active[0].QuestId)) continue;
            // Only this reviewed immediate successor proves the old server already
            // consumed the terminal dialogue objective. Do not replay its start or
            // publish Processing: that would reopen the original client dialogue.
            var terminal = definition.Quests.Single(q => q.QuestId == entry.TerminalQuestId);
            _curQuests[terminal.QuestId] = BuildQuestProgress(terminal);
            result.AbsorbChild(ApplyObjectiveOps(terminal.QuestId,
                [new() { ConditionId = terminal.Objectives[0].Condition!.ConditionId, Value = 1 }], catalog, roleInfo));
        }
        return result;
    }

    private void ConfigureRouteVisibility(MissionConfigLoader catalog)
    {
        // Derived metadata, not a new save/checkpoint field. Recompute on save
        // loading and acceptance so diagnostic replay uses the same policy.
        _serverConditionOnlyQuestIds.Clear();
        foreach (string missionId in _missions.Keys)
        {
            var route = catalog.Get(missionId)?.Route;
            if (route == null) continue;
            foreach (var branch in route.Branches.Where(b => b.ServerConditionOnly))
                _serverConditionOnlyQuestIds.Add(branch.QuestId);
        }
    }

    private bool AdvanceReviewedRoute(MissionDefinition definition, string completedQuestId,
        MissionConfigLoader catalog, out string? nextQuestId, out bool missionCompleted, List<string> activatedBranches)
    {
        nextQuestId = null; missionCompleted = false;
        var route = definition.Route!;
        bool main = route.IsMain(completedQuestId);
        if (main) _curQuests.Remove(completedQuestId);
        // Retain real branch completion in the existing save schema. It cannot
        // be inferred from a later main stage, nor from another parallel branch.
        foreach (var branch in route.Branches.Where(b => b.StartAfterQuestId == completedQuestId))
        {
            if (_curQuests.ContainsKey(branch.QuestId)) continue;
            var quest = definition.Quests.Single(q => q.QuestId == branch.QuestId);
            var progress = BuildQuestProgress(quest);
            _curQuests[quest.QuestId] = progress;
            if (!branch.ServerConditionOnly) activatedBranches.Add(quest.QuestId);
        }
        if (definition.MissionId == "mission_mai_e2m4")
        {
            int completedIdx = definition.Quests.FindIndex(q => string.Equals(q.QuestId, completedQuestId, StringComparison.Ordinal));
            if (completedIdx >= 0)
            {
                foreach (var hDef in ResolveLinkedHiddenQuests(definition, completedIdx, catalog))
                {
                    if (_curQuests.ContainsKey(hDef.QuestId)) continue;
                    _curQuests[hDef.QuestId] = BuildQuestProgress(hDef);
                    activatedBranches.Add(hDef.QuestId);
                }
            }
        }
        if (route.CompletionResults.TryGetValue(completedQuestId, out int succeedId) &&
            _missions.TryGetValue(definition.MissionId, out var resultMission))
        {
            resultMission.SucceedId = succeedId;
            resultMission.MissionState = 3;
            missionCompleted = true;
            foreach (string id in definition.Quests.Select(q => q.QuestId)) _curQuests.Remove(id);
            return true;
        }
        if (!main) return true;
        int index = route.MainQuestIds.IndexOf(completedQuestId);
        if (index + 1 < route.MainQuestIds.Count)
        {
            string next = route.MainQuestIds[index + 1];
            nextQuestId = next;
            _curQuests[next] = BuildQuestProgress(definition.Quests.Single(q => q.QuestId == next));
        }
        else if (_missions.TryGetValue(definition.MissionId, out var mission))
        {
            mission.MissionState = 3;
            missionCompleted = true;
            foreach (string id in definition.Quests.Select(q => q.QuestId)) _curQuests.Remove(id);
        }
        return true;
    }
}
