using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles mission/quest command RPCs, mission update notification orchestration,
/// reward grants, active quest requirement synchronization, and actor readiness.
/// </summary>
public sealed class QuestSyncService(
    IServerTransport transport,
    ProgressionArchiveService progression,
    WorldMechanicsService worldMechanics,
    FactorySyncAndSimulationService factorySync,
    DialogAndGuideHandler dialogAndGuide,
    StoryProgressionService story,
    ISessionEventDispatcher events,
    EnemyDeathPropertyService enemyDeathProperties)
{
    private static readonly (string Scene, int ScriptId, string PropertyKey, string RequiredCompletedQuest)[] NpcTalkPropertyRules =
    [
        ("map01_lv001", 20004, "canQinjcTalk", "mission_mai_e1m2_q#10"),
        ("map01_lv001", 20006, "cantTalk", "mission_mai_e1m2_q#45"),
        ("map01_lv001", 20007, "canworktalk", "mission_mai_e1m2_q#705")
    ];

    private readonly IServerTransport _transport = transport;
    private readonly ProgressionArchiveService _progression = progression;
    private readonly WorldMechanicsService _worldMechanics = worldMechanics;
    private readonly FactorySyncAndSimulationService _factorySync = factorySync;
    private readonly DialogAndGuideHandler _dialogAndGuide = dialogAndGuide;
    private readonly StoryProgressionService _story = story;
    private readonly ISessionEventDispatcher _events = events;

    public async Task HandleUpdateQuestObjectiveAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsUpdateQuestObjective>(new MemoryStream(bodyBuf));
        ctx.Log("INFO", "Mission", $"UpdateObjective quest={req.QuestId}, ops={req.ObjectiveValueOps.Count}");

        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        // These checks use the corresponding dialog and item-submit RPCs, so the
        // client's objective echo cannot complete a hand-in without consuming it.
        var update = req.QuestId == RuinsQuestFinds.SecondTalk || RuinsQuestFinds.IsSecondSubmitQuest(req.QuestId) ||
            FungusSideMission.UsesAuthoredEvents(req.QuestId) || FieldCultivationMission.UsesAuthoredEvents(req.QuestId) ||
            PreventionSideMission.UsesWorldEvidence(req.QuestId) || TerrellMission.OwnsQuest(req.QuestId) ||
            ScottSideMission.UsesAuthoredEvents(req.QuestId) || RemainingSideMissions.OwnsQuest(req.QuestId) ||
            req.QuestId is ChipTreasureMission.Quest or ReadingSideMission.Collect or ReadingSideMission.Report ||
            PreventionSideMission.UsesTerminalCallback(req.QuestId) && !PreventionSideMission.CanRecordTerminalCallback(
                req.QuestId, interest, _transport.LevelData.GetScene(interest.CurrentScene), _transport.Tables.Missions, req.ObjectiveValueOps)
            ? new MissionUpdateResult()
            : interest.Missions.ApplyObjectiveOps(req.QuestId, req.ObjectiveValueOps, _transport.Tables.Missions, roleInfo);

        await ctx.SendAsync(CmdId.ScQuestObjectivesUpdate, head.UpSeqId,
            update.ReplyObjectiveUpdate ?? new ScQuestObjectivesUpdate { QuestId = req.QuestId });

        await DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: false);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    public async Task HandleTerminalReadAsync(SessionContext ctx, byte[] bodyBuf)
    {
        string? page = await _progression.HandlePrtsTerminalReadAsync(ctx, bodyBuf);
        if (page is not (PreventionSideMission.FirstPage or PreventionSideMission.SecondPage)) return;
        var interest = ctx.Interest;
        var update = PreventionSideMission.EvaluateTerminalRead(interest, _transport.LevelData.GetScene(interest.CurrentScene),
            _transport.Tables, SessionContext.BuildRoleBaseInfo(interest), page);
        if (!update.HasAnyChange) return;
        await DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    public static async Task HandleTrackMissionAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsTrackMission>(new MemoryStream(bodyBuf));
        if (interest.Missions.HasMission(req.MissionId) && interest.Missions.GetScriptMissionState(req.MissionId) != 3)
            interest.Missions.TrackMission(req.MissionId);

        await ctx.SendAsync(CmdId.ScTrackMissionChange, head.UpSeqId,
            new ScTrackMissionChange { MissionId = interest.Missions.TrackMissionId });
        SaveTrackedMission(ctx);
    }

    public static async Task HandleStopTrackingMissionAsync(SessionContext ctx, CsHead head)
    {
        var interest = ctx.Interest;
        interest.Missions.StopTracking();
        await ctx.SendAsync(CmdId.ScTrackMissionChange, head.UpSeqId,
            new ScTrackMissionChange { MissionId = string.Empty });
        SaveTrackedMission(ctx);
    }

    private static void SaveTrackedMission(SessionContext ctx)
    {
        var interest = ctx.Interest;
        if (ctx.Stream is System.Net.Sockets.NetworkStream && interest.IsAuthenticated)
        {
            var transport = ctx.Transport;
            PlayerSaveManager.ScheduleTrackedMission(interest.Uid, interest.Missions.TrackMissionId,
                message => transport.Log("WARN", "Save", message));
        }
        else
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    public async Task HandleAcceptMissionAsync(SessionContext ctx, byte[] bodyBuf)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsAcceptMission>(new MemoryStream(bodyBuf));
        bool bloc = BlocBoardService.Owns(req.MissionId, ctx.Tables);
        if (bloc) await BlocBoardService.SyncAsync(ctx);
        var update = bloc ? BlocBoardService.Accept(ctx, req.MissionId) :
            interest.Missions.AcceptMission(req.MissionId, _transport.Tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (bloc && update?.HasAnyChange != true) return;
        if (update != null)
        {
            await DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            ctx.Log("SUCCESS", "Mission", $"Accepted mission '{req.MissionId}'.");
        }
    }

    public async Task DispatchMissionUpdateNotificationsAsync(SessionContext ctx, MissionUpdateResult update, bool sendReplyAsNotify)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        update.AbsorbChild(interest.Missions.ReconcileAutomaticSideMissions(tables.Missions, roleInfo));
        update.AbsorbChild(interest.Missions.ReconcileTrustSetup(tables.Missions, roleInfo));
        update.AbsorbChild(interest.Missions.EvaluateStoryStateConditions(tables.Missions, roleInfo));
        update.AbsorbChild(interest.Missions.ReconcileSceneTransition(interest.CurrentScene, tables.Missions, roleInfo));
        update.AbsorbChild(interest.Missions.ReconcileTerminalQuests(tables.Missions, roleInfo));
        interest.BindMissionCatalog(tables.Missions);
        var milestone = update.MissionUpdates.FirstOrDefault(state =>
            state.MissionId.StartsWith("mission_mai_", StringComparison.Ordinal) && state.MissionState is 2 or 3);
        if (milestone != null && _transport is GameServer game)
            game.QueueAutomaticCheckpoint(ctx.Stream, interest,
                $"Before {(milestone.MissionState == 3 ? "completing" : "starting")} {milestone.MissionId}");
        // Recruit before the next quest/guide tells the player to add that operator to a team.
        await _story.SyncStoryCharacterRewardsAsync(ctx);

        if (sendReplyAsNotify && update.ReplyObjectiveUpdate != null)
            await ctx.NotifyAsync(CmdId.ScQuestObjectivesUpdate, update.ReplyObjectiveUpdate);

        var sceneData = _transport.LevelData.GetScene(interest.CurrentScene);
        if (interest.Missions.BlocBoard != null)
            await BlocBoardService.SettleAsync(ctx, update);
        await BlocBoardService.PrepareActorsAsync(ctx, sceneData, _events);
        if (sceneData != null)
            await PrepareQuestActorsBeforeNotificationsAsync(ctx, sceneData, update);
        bool questActivated = false;
        foreach (var st in update.StateUpdates)
        {
            await ctx.NotifyAsync(CmdId.ScQuestStateUpdate, st);
            if (st.QuestState == 2) questActivated = true;
            var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
                new("OnQuestStateChanged", st.QuestId, st.QuestState), interest.Missions.IsQuestProcessing);
            await _story.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, activated, effects);
        }

        foreach (var ms in update.MissionUpdates)
        {
            await ctx.NotifyAsync(CmdId.ScMissionStateUpdate, ms);
            var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
                new("OnMissionStateChanged", ms.MissionId, ms.MissionState, SucceedId: ms.SucceedId), interest.Missions.IsQuestProcessing);
            await _story.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, activated, effects);
        }

        if (interest.Missions.StopTrackingCompletedMission())
        {
            await ctx.NotifyAsync(CmdId.ScTrackMissionChange, new ScTrackMissionChange { MissionId = string.Empty });
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        // Publish completion before retiring its client subscriber: the original
        // 70004 OnMissionStateChanged branch also releases battle music blocking.
        if (update.MissionUpdates.Any(m => m.MissionId == StoryScenePhases.StealthMission && m.MissionState == 3))
            await _story.SyncRetiredStealthPhaseAsync(ctx);
        if (interest.CurrentScene == RemainingSideMissions.Park &&
            update.MissionUpdates.Any(m => m.MissionId == StoryScenePhases.ParkTerminalMission && m.MissionState == 3))
            await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, interest.CurrentScene, [.. StoryScenePhases.ParkTerminalControllers]);

        foreach (var obj in update.NotifyObjectiveUpdates)
            await ctx.NotifyAsync(CmdId.ScQuestObjectivesUpdate, obj);

        // These clients need a refresh after both the quest state and objectives arrive.
        bool traderChanged = interest.Missions.TrackMissionId == RemainingSideMissions.Trader &&
            update.StateUpdates.Any(state =>
                state.QuestId is RemainingSideMissions.TraderBattle + "_0" or RemainingSideMissions.TraderBattle + "_1") &&
            interest.Missions.IsQuestProcessing(RemainingSideMissions.TraderBattle);
        bool warehouseOpened = interest.Missions.TrackMissionId == RemainingSideMissions.Warehouse &&
            update.StateUpdates.Any(state => state.QuestId == RemainingSideMissions.WarehouseInspection && state.QuestState == 2) &&
            interest.Missions.IsQuestProcessing(RemainingSideMissions.WarehouseInspection);
        if (traderChanged || warehouseOpened)
            await ctx.NotifyAsync(CmdId.ScSyncAllMission, interest.Missions.BuildSyncMissionPacket(tables.Missions));
        if (interest.CurrentScene == RemainingSideMissions.Hub && update.StateUpdates.Any(state =>
                state.QuestId == RemainingSideMissions.Warehouse + "_q#06" && state.QuestState == 3))
            await DoorStateSync.SyncAsync(ctx, sceneData, _events, DoorStateSync.WarehouseGate);

        if (update.StateUpdates.Any(state => state.QuestId == WarehouseTutorialCircuit.ConnectQuest && state.QuestState == 2))
            await WarehouseTutorialCircuit.SyncAsync(ctx, sceneData, _events);

        await _story.ClearBarriersForCompletedQuestsAsync(ctx, update, sceneData);

        string? sceneTransitionTarget = null;
        string? sceneTransitionMission = null;
        foreach (var (newMissionId, newSceneId) in update.NewlyAcceptedMissions)
        {
            if (interest.Missions.TrackMissionId != newMissionId) continue; // Background side missions do not hijack story tracking or travel.
            await ctx.NotifyAsync(CmdId.ScTrackMissionChange, new ScTrackMissionChange { MissionId = newMissionId });

            // Mission.SceneId describes its principal map, not a transport action.
            // e2m1 starts with Qin at Hub Base before its later quarry map objective.
            // Keep only the established post-FMV prologue handoff here; other travel
            // needs an actual scene request/script effect or a reviewed TravelStage.
            if (newMissionId == "mission_mai_e1m1" && newSceneId == "map01_dg001" &&
                interest.CurrentScene == "map01_dg003" &&
                interest.Missions.GetScriptMissionState("mission_mai_e0m1") == 3)
            {
                sceneTransitionTarget = newSceneId;
                sceneTransitionMission = newMissionId;
            }
        }

        if (!string.IsNullOrEmpty(sceneTransitionTarget))
        {
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            await _events.TransitionToSceneForStoryAsync(ctx, sceneTransitionTarget, sceneTransitionMission);
            return;
        }

        if (update.CompletedRewardIds.Count > 0)
            await GrantQuestRewardsAsync(ctx, update.CompletedRewardIds);

        if (update.StateUpdates.Any(state => state.QuestState == 2 &&
                tables.Missions.TravelStages.Any(travel => travel.WaitingQuestId == state.QuestId)) &&
            await _story.TryResumeStoryTravelAsync(ctx)) return;

        if (sceneData != null)
        {
            await _worldMechanics.SyncReconstructedPopulationAsync(ctx, sceneData);
            await SyncQuestDemandsAsync(ctx, sceneData);
        }
        if (questActivated)
            await SyncActiveQuestRequirementsAsync(ctx, interest.CurrentScene);

        if (questActivated || update.CompletedRewardIds.Count > 0)
            await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private async Task GrantQuestRewardsAsync(SessionContext ctx, IReadOnlyList<string> rewardIds)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();

        foreach (string rewardId in rewardIds)
        {
            if (!tables.Rewards.TryGetValue(rewardId, out var rewardDef)) continue;
            foreach (var bundle in rewardDef.ItemBundles)
                interest.Inventory.GrantToBagOrDepot(bundle.Id, bundle.Count, tables, modStackables, addedInsts, modBagGrids);
        }

        if (modStackables.Count == 0 && addedInsts.Count == 0 && modBagGrids.Count == 0) return;

        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids));
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        ctx.Log("INFO", "Mission", $"Granted quest reward(s) [{string.Join(',', rewardIds)}] to UID '{interest.Uid}'.");
    }

    // TAlpha CollectNpcSpawnData ignores CommonInfo.position/rotation. Its script
    // SetNpcPosRot needs a live actor/controller and silently does nothing if absent.
    // Materialize the next quest's actors/areas before publishing lifecycle events.
    private async Task PrepareQuestActorsBeforeNotificationsAsync(SessionContext ctx, SceneData scene, MissionUpdateResult update)
    {
        var interest = ctx.Interest;
        if (!update.StateUpdates.Any(q => q.QuestState == 2) ||
            update.NewlyAcceptedMissions.Any(m => !string.IsNullOrEmpty(m.SceneId) &&
                !string.Equals(m.SceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))) return;

        await _worldMechanics.SyncReconstructedPopulationAsync(ctx, scene);
        var questDemands = CollectQuestDemands(interest.CurrentScene, scene, interest);
        var areaIds = new List<ulong>();
        // Client quest-start actions can subscribe to these areas immediately on
        // Processing. Do not expose unrelated interactives, enemies or story gates.
        foreach (string area in interest.Missions.GetRequiredMissionAreaIds(_transport.Tables.Missions, interest.CurrentScene))
            if (scene.FindInteractiveByMissionArea(area) is { IsQuestDemandArea: false } entity) areaIds.Add(entity.LevelLogicId);

        areaIds.AddRange(RemainingSideMissionWorld.Demands(interest.CurrentScene, interest, _transport.Tables.Missions)
            .Where(id => scene.InteractivesById.GetValueOrDefault(id) is { IsQuestDemandArea: false }));
        var placementIds = questDemands.Keys.Concat(areaIds).Distinct().ToList();
        var placement = interest.LevelScripts.ResolveTrackedNpcPlacement(scene, placementIds, interest.Missions.IsQuestProcessing);
        await _story.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, [], placement);

        // Retire the old area after quest-state callbacks have received the transition.
        foreach (var (id, source) in interest.Visibility.QuestEntityDemands)
            if (scene.InteractivesById.GetValueOrDefault(id) is { IsQuestDemandArea: true })
                questDemands.TryAdd(id, source);
        var (questEnter, questLeave) = interest.RefreshQuestDemands(scene, questDemands, stream: true);
        if (questLeave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, questLeave);
        areaIds.AddRange(RemainingSideMissionWorld.DutyReportActors(scene, interest.Missions));
        var enter = interest.RevealEntities(scene, areaIds);
        interest.RecordNpcVisibilityDecision(scene, areaIds, true, "quest-actors-before-notifications", enter: enter);
        var combinedEnter = MergeEnterViews(questEnter, enter);
        if (combinedEnter != null)
            await _events.SendEntityEnterAsync(ctx, combinedEnter, ctx.NextSeqId());
        if (enter != null)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    public Dictionary<ulong, string> CollectQuestDemands(string sceneName, SceneData sceneData, SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var demands = new Dictionary<ulong, string>();
        void AddDemand(ulong id, string source)
        {
            if (interest.IsEntityDead(id) || !sceneData.NpcsById.ContainsKey(id)) return;
            if (sceneName == FungusSideMission.Map && id == 110003 &&
                !interest.Missions.IsQuestProcessing(FungusSideMission.FinalTalk)) return;
            demands[id] = demands.TryGetValue(id, out string? existing) && !existing.Contains(source, StringComparison.Ordinal)
                ? $"{existing} | {source}"
                : source;
        }

        foreach (string dialogId in interest.Missions.GetRequiredDialogIds(tables.Missions, sceneName))
        {
            if (!tables.DialogSceneActors.TryGetValue(dialogId, out var participants)) continue;
            foreach (var npc in sceneData.Npcs.Where(n => participants.NpcIds.Contains(n.EntityDataIdKey)))
                AddDemand(npc.LevelLogicId, $"quest-dialog:{dialogId}");
        }

        foreach (ulong id in interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, sceneName, sceneData))
            AddDemand(id, "quest-tracking");
        foreach (ulong id in RemainingSideMissionWorld.Demands(sceneName, interest, tables.Missions))
        {
            AddDemand(id, "side-mission-placement");
            AddAreaDemand(id);
        }

        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(tables.Missions, sceneName, tables.Guides))
            if (sceneData.FindInteractiveByMissionArea(areaId) is { } area)
                AddAreaDemand(area.LevelLogicId);
        foreach (ulong id in interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, sceneName, sceneData))
            AddAreaDemand(id);

        void AddAreaDemand(ulong id)
        {
            if (sceneData.InteractivesById.GetValueOrDefault(id) is { IsQuestDemandArea: true })
                demands.TryAdd(id, "quest-area");
        }

        // The native invitation radio is gated by completion of e1m8 in script 80000.
        // The exported graph shows the radio trigger, but omits who reveals its NPC.
        if (sceneName == ReadingSideMission.Map && ReadingSideMission.HasAuthoredEntry(tables.Missions) &&
            interest.Missions.GetScriptMissionState(ReadingSideMission.StoryGate) == 3 &&
            interest.Missions.GetScriptMissionState(ReadingSideMission.Mission) is 0 or 2 &&
            sceneData.NpcsById.GetValueOrDefault(ReadingSideMission.Tassia) is { EntityDataIdKey: "npc_3009_male01_g01_i002" })
            AddDemand(ReadingSideMission.Tassia, "reading-side-mission");

        // The native invitation radio is guarded by e2m1 in the Quarry's script 30000.
        if (sceneName == ScottSideMission.Map && ScottSideMission.IsAvailable(tables.Missions) &&
            interest.Missions.GetScriptMissionState(ScottSideMission.StoryGate) == 3 &&
            interest.Missions.GetScriptMissionState(ScottSideMission.Mission) is 0 or 2 &&
            sceneData.NpcsById.GetValueOrDefault(ScottSideMission.Scott) is { EntityDataIdKey: "npc_0043_scout_g01_i011" })
            AddDemand(ScottSideMission.Scott, "scott-side-mission");

        return demands;
    }

    public List<ulong> CollectMissionRequiredNonNpcEntityIds(string sceneName, SceneData sceneData, SceneInterestManager interest) =>
        CollectMissionRequiredEntityIds(sceneName, sceneData, interest)
            .Where(id => !sceneData.NpcsById.ContainsKey(id) &&
                sceneData.InteractivesById.GetValueOrDefault(id) is not { IsQuestDemandArea: true })
            .ToList();

    private static ScObjectEnterView? MergeEnterViews(ScObjectEnterView? primary, ScObjectEnterView? secondary)
    {
        if (primary == null) return secondary;
        if (secondary == null) return primary;
        var detail = primary.Detail ?? new SceneObjectDetailContainer();
        if (secondary.Detail != null)
        {
            detail.NpcList.AddRange(secondary.Detail.NpcList);
            detail.InteractiveList.AddRange(secondary.Detail.InteractiveList);
            detail.MonsterList.AddRange(secondary.Detail.MonsterList);
            detail.CharList.AddRange(secondary.Detail.CharList);
        }
        return new ScObjectEnterView
        {
            SceneName = primary.SceneName,
            SceneId = primary.SceneId,
            Detail = detail,
            HasExtraObject = primary.HasExtraObject || secondary.HasExtraObject
        };
    }

    private async Task SyncQuestDemandsAsync(SessionContext ctx, SceneData sceneData)
    {
        var demands = CollectQuestDemands(sceneData.SceneId, sceneData, ctx.Interest);
        var (enter, leave) = ctx.Interest.RefreshQuestDemands(sceneData, demands, stream: true);
        if (leave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        if (enter != null)
            await _events.SendEntityEnterAsync(ctx, enter, ctx.NextSeqId());
    }

    public List<ulong> CollectMissionRequiredEntityIds(string sceneName, SceneData sceneData, SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var revealIds = new List<ulong>();
        foreach (string dialogId in interest.Missions.GetRequiredDialogIds(tables.Missions, sceneName))
        {
            if (!tables.DialogSceneActors.TryGetValue(dialogId, out var participants)) continue;
            foreach (var npc in sceneData.Npcs.Where(n => participants.NpcIds.Contains(n.EntityDataIdKey)))
                if (!interest.IsEntityDead(npc.LevelLogicId)) revealIds.Add(npc.LevelLogicId);
        }
        revealIds.AddRange(interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, sceneName, sceneData)
            .Where(id => !interest.IsEntityDead(id)));
        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(tables.Missions, sceneName, tables.Guides))
        {
            var inter = sceneData.FindInteractiveByMissionArea(areaId);
            if (inter != null) revealIds.Add(inter.LevelLogicId);
        }
        foreach (ulong enemyId in interest.Missions.GetRequiredEnemyIds(tables.Missions, sceneName))
        {
            if (sceneData.EnemiesById.ContainsKey(enemyId) && !interest.IsEntityDead(enemyId))
                revealIds.Add(enemyId);
        }
        var reqItems = interest.Missions.GetRequiredItemIds(tables.Missions, sceneName);
        foreach (ulong interId in sceneData.FindHiddenQuestRewardInteractives(reqItems, tables.Rewards))
        {
            bool alreadyCollected = interest.TryGetInteractiveBool(interId, "is_collected", out bool collected) && collected;
            if (!alreadyCollected && !interest.IsEntityDead(interId))
                revealIds.Add(interId);
        }
        return revealIds;
    }

    public async Task SyncActiveQuestRequirementsAsync(SessionContext ctx, string sceneName)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        await _factorySync.SyncFactoryStoryProvisionsAsync(ctx);
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var availability = interest.Missions.ReconcileAutomaticSideMissions(tables.Missions, roleInfo);
        availability.AbsorbChild(interest.Missions.EvaluateStoryStateConditions(tables.Missions, roleInfo));
        availability.AbsorbChild(interest.Missions.EvaluateSceneAreaConditions(
            _worldMechanics.BuildKnownSceneAreas(interest), tables.Missions, roleInfo));
        if (availability.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(ctx, availability, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
        var sceneData = _transport.LevelData.GetScene(sceneName);
        if (sceneData == null) return;

        await RuinsQuestFinds.SyncAsync(ctx, sceneData);

        if (string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            await enemyDeathProperties.SyncAsync(ctx);

        await _worldMechanics.SyncReconstructedPopulationAsync(ctx, sceneData);
        var questDemands = CollectQuestDemands(sceneName, sceneData, interest);
        var revealIds = CollectMissionRequiredNonNpcEntityIds(sceneName, sceneData, interest);
        revealIds.AddRange(RemainingSideMissionWorld.Demands(sceneName, interest, tables.Missions)
            .Where(id => sceneData.InteractivesById.GetValueOrDefault(id) is { IsQuestDemandArea: false }));
        var placement = interest.LevelScripts.ResolveTrackedNpcPlacement(sceneData,
            questDemands.Keys.Concat(revealIds).Distinct().ToList(), interest.Missions.IsQuestProcessing);
        await _story.ApplyScriptEffectsAsync(ctx, sceneName, [], placement);
        var (questEnter, questLeave) = interest.RefreshQuestDemands(sceneData, questDemands, stream: true);
        if (questLeave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, questLeave);
        revealIds.AddRange(RemainingSideMissionWorld.DutyReportActors(sceneData, interest.Missions));
        var enter = revealIds.Count > 0 ? interest.RevealEntities(sceneData, revealIds) : null;
        if (revealIds.Count > 0)
            interest.RecordNpcVisibilityDecision(sceneData, revealIds, true, "active-quest-requirements", enter: enter);
        var combinedEnter = MergeEnterViews(questEnter, enter);
        if (combinedEnter != null)
            await _events.SendEntityEnterAsync(ctx, combinedEnter, ctx.NextSeqId());
        if (enter != null)
        {
            ctx.Log("INFO", "Mission", $"Revealed mission entity [{string.Join(',', revealIds)}] for active quest.");
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }

        await ProcessAreaQuestStartsAsync(ctx);

        // An event can finish the previous stage and accept another objective on
        // the same actor. Evaluate its actual persisted value, not only later deltas.
        roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var interactive = interest.Missions.EvaluateCurrentInteractiveState(sceneName,
            interest.GetInteractiveProperties, tables.Missions, roleInfo);
        interactive.AbsorbChild(interest.Missions.ReconcileReadingBooks(interest, tables.Missions, roleInfo));
        if (sceneName == TerrellMission.Map && interest.Missions.IsQuestProcessing(TerrellMission.Follow))
            foreach (int scriptId in TerrellMission.DiscoveryScripts)
                if (interest.LevelScripts.GetProperty(sceneName, scriptId, $"show_{scriptId}") is { } discovered)
                    interactive.AbsorbChild(interest.Missions.EvaluatePropertyConditions(sceneName, scriptId,
                        new() { [$"show_{scriptId}"] = discovered }, tables.Missions, roleInfo));
        if (string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            interactive.AbsorbChild(interest.Missions.EvaluateDestroyedInteractives(sceneName, sceneData,
                interest.IsEntityDead, tables.Missions, roleInfo));
            interactive.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory,
                tables.Missions, _transport.LevelData, roleInfo, tables));
        }
        if (interactive.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(ctx, interactive, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        var reqScripts = interest.Missions.GetRequiredActiveScriptIds(tables.Missions, sceneName);
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && reqScripts.Contains(10001))
        {
            var p20006 = interest.LevelScripts.GetProperty(sceneName, 20006, "isOver");
            if (p20006 != null && LevelScriptManager.IsBoolTrue(p20006))
                reqScripts.Remove(10001);
            else
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [20006]);
                await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, sceneName, disabled);
            }
        }
        if (reqScripts.Count > 0)
        {
            var (activated, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, reqScripts, sceneData,
                (id, key) => interest.TryGetInteractiveBool(id, key, out bool value) ? value : null);
            if (activated.Count > 0 || effects.ShowEntityIds.Count > 0 || effects.HideEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
            {
                ctx.Log("INFO", "Mission", $"Activated quest-linked LevelScripts [{string.Join(',', activated)}] in '{sceneName}'.");
                await _story.ApplyScriptEffectsAsync(ctx, sceneName, activated, effects);
            }
        }

        var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
            sceneName, interest.Position, sceneData, interest.Missions.IsQuestProcessing,
            (id, key) => interest.TryGetInteractiveBool(id, key, out bool value) ? value : null);
        if (proxActivated.Count > 0 || proxEffects.ShowEntityIds.Count > 0 || proxEffects.HideEntityIds.Count > 0)
            await _story.ApplyScriptEffectsAsync(ctx, sceneName, proxActivated, proxEffects);

        foreach (var (entityId, properties) in _story.SyncCompletedStoryBarriers(sceneName, sceneData, interest))
        {
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
            {
                SceneName = sceneName,
                Id = entityId,
                Properties = properties,
                ClientOperate = false
            });
        }

        var talkProps = SyncMissionNpcTalkProperties(sceneName, sceneData, interest);
        if (talkProps.Count > 0)
        {
            foreach (var (sid, sProps) in talkProps)
            {
                ctx.Log("INFO", "LevelScript", $"Synced NPC talk property scene={sceneName}, script={sid}, keys=[{string.Join(',', sProps.Keys)}]");
                await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty
                {
                    SceneName = sceneName,
                    ScriptId = sid,
                    Properties = sProps,
                    ClientOperate = false
                });
            }
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        }

        await _progression.SyncOwnedBlueprintFormulasAsync(ctx);
        await _dialogAndGuide.AcceptRequiredGuideGroupsAsync(ctx);

        // Also recover a terminal stage saved by an older server, after scene/bag sync.
        var terminal = interest.Missions.ReconcileTerminalQuests(tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (terminal.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(ctx, terminal, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    public async Task ProcessAreaQuestStartsAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var scene = _transport.LevelData.GetScene(interest.CurrentScene);
        await BlocBoardService.SyncAsync(ctx);
        await BlocBoardService.PrepareActorsAsync(ctx, scene, _events);
        await BarrierVisibilityProjection.SyncAsync(ctx, scene);
        await QuestActorStartupService.SyncAsync(ctx, scene, _story);
        await WarehouseTutorialCircuit.StartOwnerAsync(ctx, scene, _story);
        await ConsoleDoorStateService.SyncAsync(ctx, scene);
        if (interest.CurrentScene == RemainingSideMissions.Hub)
            await DoorStateSync.SyncAsync(ctx, scene, _events, DoorStateSync.WarehouseGate);
        await OldMinesGateRepair.SyncAsync(ctx, scene);
        await WaveCoreStartupStateService.SyncAsync(ctx, scene);
        await AnchorWavePhaseService.SyncAsync(ctx, scene, _story);
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var update = interest.Missions.EvaluateAreaQuestStarts(interest.CurrentScene, interest.Position, scene, tables.Missions, roleInfo);
        update.AbsorbChild(RemainingSideMissionWorld.Evaluate(ctx, scene, roleInfo));
        update.AbsorbChild(interest.Missions.EvaluateCurrentMissionAreas(interest.CurrentScene, interest.Position, scene, tables.Missions, roleInfo));
        update.AbsorbChild(PreventionSideMission.EvaluateTerminalRead(interest, scene, tables, roleInfo));
        if (interest.CurrentScene == FieldCultivationMission.Map && interest.Missions.IsQuestProcessing(FieldCultivationMission.InspectPlots) &&
            (interest.Missions.IsGuideGroupCompleted(FieldCultivationMission.Guide) || HasInspectedFieldPlots(interest, scene)))
            update.AbsorbChild(interest.Missions.EvaluateGuideConditions(FieldCultivationMission.Guide, tables.Missions, roleInfo));
        // Runs after initial sync/quest start, also on movement for an already
        // stuck stage. No timer or client completion RPC is invented.
        update.AbsorbChild(interest.Missions.ReconcilePresentationStages(interest.CurrentScene, tables.Missions, roleInfo));
        if (!update.HasAnyChange) return;
        await DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private static bool HasInspectedFieldPlots(SceneInterestManager interest, SceneData? scene)
    {
        // The native one-use FarmArea trigger emits DestroyEntity when entered.
        // The recorded client consumed it without sending CompleteGuideGroup.
        const ulong inspectionArea = 10016;
        return scene?.FindInteractiveByMissionArea("FarmArea") is { LevelLogicId: inspectionArea } area &&
            !interest.PendingTeleportOnSceneLoad && interest.IsEntityDead(inspectionArea) &&
            SceneTriggerGeometry.Contains(area, interest.Position);
    }

    public Dictionary<int, Dictionary<string, DynamicParameter>> SyncMissionNpcTalkProperties(
        string sceneName, SceneData? sceneData, SceneInterestManager interest)
    {
        var changed = new Dictionary<int, Dictionary<string, DynamicParameter>>();
        if (sceneData == null) return changed;

        foreach (var (ruleScene, scriptId, propKey, reqQuest) in NpcTalkPropertyRules)
        {
            if (!string.Equals(sceneName, ruleScene, StringComparison.OrdinalIgnoreCase)) continue;
            if (!interest.Missions.IsQuestCompletedOrPassed(reqQuest, _transport.Tables.Missions)) continue;

            var updated = interest.LevelScripts.SetBoolProperty(sceneName, scriptId, propKey, true, sceneData);
            if (updated == null) continue;

            if (!changed.TryGetValue(scriptId, out var map))
            {
                map = new Dictionary<string, DynamicParameter>(StringComparer.Ordinal);
                changed[scriptId] = map;
            }
            map[propKey] = updated;
        }

        return changed;
    }
}
