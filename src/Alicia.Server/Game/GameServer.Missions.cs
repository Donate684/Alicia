using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{

    private async Task HandleUpdateQuestObjectiveAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsUpdateQuestObjective>(ms);
        OnLog?.Invoke("INFO", "Mission", $"UpdateObjective quest={req.QuestId}, ops={req.ObjectiveValueOps.Count}");

        var roleInfo = BuildRoleBaseInfo(interest);
        var update = interest.Missions.ApplyObjectiveOps(req.QuestId, req.ObjectiveValueOps, _tables.Missions, roleInfo);

        await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, head.UpSeqId,
            update.ReplyObjectiveUpdate ?? new ScQuestObjectivesUpdate { QuestId = req.QuestId }, ct);

        await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: false, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleTrackMissionAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsTrackMission>(ms);
        if (interest.Missions.HasMission(req.MissionId))
            interest.Missions.TrackMission(req.MissionId);

        await SendPacketAsync(stream, CmdId.ScTrackMissionChange, head.UpSeqId,
            new ScTrackMissionChange { MissionId = interest.Missions.TrackMissionId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleStopTrackingMissionAsync(
        Stream stream, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        interest.Missions.StopTracking();
        await SendPacketAsync(stream, CmdId.ScTrackMissionChange, head.UpSeqId,
            new ScTrackMissionChange { MissionId = string.Empty }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleAcceptMissionAsync(
        Stream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsAcceptMission>(ms);
        var update = interest.Missions.AcceptMission(req.MissionId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (update != null)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            OnLog?.Invoke("SUCCESS", "Mission", $"Accepted mission '{req.MissionId}'.");
        }
    }

    private async Task DispatchMissionUpdateNotificationsAsync(
        Stream stream,
        SceneInterestManager interest,
        MissionUpdateResult update,
        bool sendReplyAsNotify,
        CancellationToken ct)
    {
        update.AbsorbChild(interest.Missions.ReconcileAutomaticSideMissions(_tables.Missions, BuildRoleBaseInfo(interest)));
        update.AbsorbChild(interest.Missions.EvaluateStoryStateConditions(_tables.Missions, BuildRoleBaseInfo(interest)));
        update.AbsorbChild(interest.Missions.ReconcileSceneTransition(interest.CurrentScene, _tables.Missions, BuildRoleBaseInfo(interest)));
        update.AbsorbChild(interest.Missions.ReconcileTerminalQuests(_tables.Missions, BuildRoleBaseInfo(interest)));
        interest.BindMissionCatalog(_tables.Missions);
        // Recruit before the next quest/guide tells the player to add that operator to a team.
        await SyncStoryCharacterRewardsAsync(stream, interest, ct);

        if (sendReplyAsNotify && update.ReplyObjectiveUpdate != null)
            await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, Interlocked.Increment(ref _serverNotifySeqId), update.ReplyObjectiveUpdate, ct);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        if (sceneData != null)
            await PrepareQuestActorsBeforeNotificationsAsync(stream, interest, sceneData, update, ct);
        bool questActivated = false;
        foreach (var st in update.StateUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScQuestStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), st, ct);
            if (st.QuestState == 2) questActivated = true;
            var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
                new("OnQuestStateChanged", st.QuestId, st.QuestState), interest.Missions.IsQuestProcessing);
            await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, effects, ct);
        }

        foreach (var ms in update.MissionUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScMissionStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), ms, ct);
            var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
                new("OnMissionStateChanged", ms.MissionId, ms.MissionState, SucceedId: ms.SucceedId), interest.Missions.IsQuestProcessing);
            await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, effects, ct);
        }

        // Publish completion before retiring its client subscriber: the original
        // 70004 OnMissionStateChanged branch also releases battle music blocking.
        if (update.MissionUpdates.Any(m => m.MissionId == StoryScenePhases.StealthMission && m.MissionState == 3))
            await SyncRetiredStealthPhaseAsync(stream, interest, ct);

        foreach (var obj in update.NotifyObjectiveUpdates)
            await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, Interlocked.Increment(ref _serverNotifySeqId), obj, ct);

        await ClearBarriersForCompletedQuestsAsync(stream, interest, update, sceneData, ct);

        string? sceneTransitionTarget = null;
        string? sceneTransitionMission = null;
        foreach (var (newMissionId, newSceneId) in update.NewlyAcceptedMissions)
        {
            if (interest.Missions.TrackMissionId != newMissionId) continue; // Background side missions do not hijack story tracking or travel.
            await SendPacketAsync(stream, CmdId.ScTrackMissionChange, Interlocked.Increment(ref _serverNotifySeqId),
                new ScTrackMissionChange { MissionId = newMissionId }, ct);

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
            await TransitionToSceneForStoryAsync(stream, interest, sceneTransitionTarget, sceneTransitionMission, ct);
            return;
        }

        if (update.CompletedRewardIds.Count > 0)
            await GrantQuestRewardsAsync(stream, interest, update.CompletedRewardIds, ct);

        if (update.StateUpdates.Any(state => state.QuestState == 2 &&
                _tables.Missions.TravelStages.Any(travel => travel.WaitingQuestId == state.QuestId)) &&
            await TryResumeStoryTravelAsync(stream, interest, ct)) return;

        if (sceneData != null) await SyncReconstructedPopulationAsync(stream, interest, sceneData, ct);
        if (questActivated)
            await SyncActiveQuestRequirementsAsync(stream, interest, interest.CurrentScene, ct);

        if (questActivated || update.CompletedRewardIds.Count > 0)
            await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task GrantQuestRewardsAsync(
        Stream stream,
        SceneInterestManager interest,
        IReadOnlyList<string> rewardIds,
        CancellationToken ct)
    {
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();

        foreach (string rewardId in rewardIds)
        {
            if (!_tables.Rewards.TryGetValue(rewardId, out var rewardDef))
                continue;

            foreach (var bundle in rewardDef.ItemBundles)
                interest.Inventory.GrantToBagOrDepot(bundle.Id, bundle.Count, _tables, modStackables, addedInsts, modBagGrids);
        }

        if (modStackables.Count == 0 && addedInsts.Count == 0 && modBagGrids.Count == 0)
            return;

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids), ct);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        OnLog?.Invoke("INFO", "Mission", $"Granted quest reward(s) [{string.Join(',', rewardIds)}] to UID '{interest.Uid}'.");
    }

    private async Task ClearBarriersForCompletedQuestsAsync(
        Stream stream,
        SceneInterestManager interest,
        MissionUpdateResult update,
        Data.SceneData? sceneData,
        CancellationToken ct)
    {
        if (sceneData == null) return;
        interest.BindMissionCatalog(_tables.Missions);

        var toHide = new HashSet<ulong>(interest.GetCompletedQuestLockBarriers(sceneData, _tables.Missions));

        // Clear East Passage battle barrier 90 as soon as e1m1_q#2 finishes
        if (string.Equals(interest.CurrentScene, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            update.StateUpdates.Any(s => s.QuestId == "mission_mai_e1m1_q#2" && s.QuestState == 3))
        {
            await DisableAndQueueHideInteractiveAsync(stream, interest, 90, toHide, ct);
        }

        // Clear East Passage Base courtyard battle barriers [84..89] as soon as e1m1_q#8 finishes
        if (string.Equals(interest.CurrentScene, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            update.StateUpdates.Any(s => s.QuestId == "mission_mai_e1m1_q#8" && s.QuestState == 3))
        {
            foreach (ulong bid in new ulong[] { 84, 85, 86, 87, 88, 89 })
                await DisableAndQueueHideInteractiveAsync(stream, interest, bid, toHide, ct);

            var disabledScripts = interest.LevelScripts.DeactivateScripts(interest.CurrentScene, [10000, 10001]);
            if (disabledScripts.Count > 0)
            {
                await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, disabledScripts, ct);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }
        }

        if (toHide.Count == 0) return;

        var leave = interest.HideEntities(toHide);
        if (leave != null)
        {
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            OnLog?.Invoke("INFO", "Mission", $"Cleared quest/battle barrier(s) [{string.Join(',', toHide)}] in '{interest.CurrentScene}'.");
        }
    }

    private async Task DisableAndQueueHideInteractiveAsync(
        Stream stream,
        SceneInterestManager interest,
        ulong interactiveId,
        HashSet<ulong> toHide,
        CancellationToken ct)
    {
        var disabledProp = new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        interest.UpdateInteractiveProperties(interactiveId, disabledProp);
        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSceneUpdateInteractiveProperty { SceneName = interest.CurrentScene, Id = interactiveId, Properties = disabledProp, ClientOperate = false }, ct);
        toHide.Add(interactiveId);
    }

    private static RoleBaseInfo BuildRoleBaseInfo(SceneInterestManager interest) => new()
    {
        LeaderCharId = interest.LeaderObjId,
        LeaderPosition = new Vector(interest.Position.X, interest.Position.Y, interest.Position.Z),
        LeaderRotation = new Vector(interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
        SceneName = interest.CurrentScene,
        ServerTs = (ulong)Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()
    };
}
