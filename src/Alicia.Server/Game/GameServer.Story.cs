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
    private async Task HandleSetLevelScriptActiveAsync(
        NetworkStream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetLevelScriptActive>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"SetActive scene={req.SceneName}, script={req.ScriptId}, active={req.IsActive}");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        if (interest.LevelScripts.SetClientActive(req.SceneName, req.ScriptId, req.IsActive, sceneData))
        {
            var effects = req.IsActive
                ? interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, [req.ScriptId])
                : null;
            await ApplyScriptEffectsAsync(stream, interest, req.SceneName, [req.ScriptId], effects, ct);
        }
    }

    private async Task HandleUpdateLevelScriptPropertyAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneUpdateLevelScriptProperty>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"UpdateProperty scene={req.SceneName}, script={req.ScriptId}, keys=[{string.Join(',', req.Properties.Keys)}]");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, head.UpSeqId, new ScSceneUpdateLevelScriptProperty
            {
                SceneName = req.SceneName,
                ScriptId = req.ScriptId,
                Properties = req.Properties,
                ClientOperate = false
            }, ct);
            return;
        }

        var sceneData = _levelData.GetScene(req.SceneName);
        interest.LevelScripts.UpdateProperties(req.SceneName, req.ScriptId, req.Properties, sceneData);

        var replyProps = new Dictionary<string, DynamicParameter>(req.Properties);
        if (replyProps.ContainsKey("enemyWave") &&
            interest.LevelScripts.GetProperty(req.SceneName, req.ScriptId, "enemyWave") is { } authWave)
        {
            replyProps["enemyWave"] = authWave;
        }

        await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, head.UpSeqId, new ScSceneUpdateLevelScriptProperty
        {
            SceneName = req.SceneName,
            ScriptId = req.ScriptId,
            Properties = replyProps,
            ClientOperate = true
        }, ct);

        var activated = interest.LevelScripts.OnPropertyUpdated(req.SceneName, req.ScriptId, req.Properties, sceneData);
        var propEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, activated);
        await ApplyScriptEffectsAsync(stream, interest, req.SceneName, activated, propEffects, ct);

        // Fallback: if player already triggered fog zone past barrier 107 without interacting, clear barrier step
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            req.ScriptId == 19 &&
            req.Properties.TryGetValue("isFogChangeOver", out var fogDone) &&
            LevelScriptManager.IsBoolTrue(fogDone) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#6"))
        {
            replyProps["is_barrierwal_interacted"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
            interest.LevelScripts.UpdateProperties(req.SceneName, 19, replyProps, sceneData);
        }

        var update = interest.Missions.EvaluatePropertyConditions(
            req.SceneName, req.ScriptId, replyProps, _tables.Missions, BuildRoleBaseInfo(interest));
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            req.ScriptId == 14 &&
            replyProps.TryGetValue("is_spot_interacted", out var spotProp) &&
            LevelScriptManager.IsBoolTrue(spotProp))
        {
            var disabled = interest.LevelScripts.DeactivateScripts(req.SceneName, [19, 10000]);
            await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, disabled, ct);
        }
        if (update.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        // When final prologue FMV finishes (is_FMV02_End=true -> q#17), InnerTower (596,10,1163) is absent in TAlpha 0.1.4; transition cleanly into map01_lv001
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            (req.ScriptId == 10001 || req.ScriptId == 20006) &&
            replyProps.TryGetValue("is_FMV02_End", out var fmv2Done) &&
            LevelScriptManager.IsBoolTrue(fmv2Done) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            await TransitionPrologueToFreeroamAsync(stream, interest, ct);
        }
    }

    private async Task HandleLevelScriptEventTriggerAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLevelScriptEventTrigger>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"EventTrigger scene={req.SceneName}, script={req.ScriptId}, event='{req.EventName}'");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendPacketAsync(stream, CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger(), ct);
            return;
        }

        var sceneData = _levelData.GetScene(req.SceneName);
        interest.LevelScripts.UpdateProperties(req.SceneName, req.ScriptId, req.Properties, sceneData);

        var activeEvEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            req.SceneName, sceneData, "OnCustomEvent", eventName: req.EventName);

        var toNotify = new HashSet<int>();
        foreach (int id in interest.LevelScripts.OnCustomEvent(req.SceneName, req.EventName, sceneData)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateEligibleProximateScripts(req.SceneName, interest.Position, sceneData)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateServerTriggeredScripts(req.SceneName, sceneData)) toNotify.Add(id);

        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, toNotify);
        await ApplyScriptEffectsAsync(stream, interest, req.SceneName, toNotify, activeEvEffects, ct);
        await ApplyScriptEffectsAsync(stream, interest, req.SceneName, [], newEffects, ct);

        if (req.Properties.Count > 0)
        {
            var propUpdate = interest.Missions.EvaluatePropertyConditions(
                req.SceneName, req.ScriptId, req.Properties, _tables.Missions, BuildRoleBaseInfo(interest));
            if (propUpdate.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, propUpdate, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        await SendPacketAsync(stream, CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger(), ct);
    }

    private async Task HandleCommitLevelScriptCacheStepAsync(
        NetworkStream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneCommitLevelScriptCacheStep>(ms);
        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        if (interest.LevelScripts.CommitCacheStep(req.SceneName, req.ScriptId, sceneData))
        {
            var notify = interest.LevelScripts.BuildStateNotify(req.SceneName, req.ScriptId);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
        }
    }

    private async Task HandleResetLevelScriptAsync(
        NetworkStream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneResetLevelScript>(ms);
        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        if (interest.LevelScripts.SetClientActive(req.SceneName, req.ScriptId, false, sceneData))
        {
            var notify = interest.LevelScripts.BuildStateNotify(req.SceneName, req.ScriptId);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
        }
    }

    private async Task HandleUpdateQuestObjectiveAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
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
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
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
        NetworkStream stream, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        interest.Missions.StopTracking();
        await SendPacketAsync(stream, CmdId.ScTrackMissionChange, head.UpSeqId,
            new ScTrackMissionChange { MissionId = string.Empty }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleAcceptMissionAsync(
        NetworkStream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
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

    private async Task HandleFinishDialogAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFinishDialog>(ms);
        OnLog?.Invoke("INFO", "Dialog", $"Finished dialog '{req.DialogId}' (trunks={req.TrunkIdList.Count})");

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(interest.CurrentScene, sceneData, "OnServerDialogExit");
        var activated = interest.LevelScripts.OnDialogFinished(interest.CurrentScene, sceneData);
        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);

        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, activeEffects, ct);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], newEffects, ct);

        var dlgUpdate = interest.Missions.EvaluateDialogConditions(req.DialogId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (dlgUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, dlgUpdate, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        await SendPacketAsync(stream, CmdId.ScFinishDialog, head.UpSeqId, new ScFinishDialog
        {
            DialogId = req.DialogId,
            TrunkIdList = req.TrunkIdList
        }, ct);
    }

    private async Task HandleCompleteGuideGroupAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroup>(ms);
        interest.Missions.MarkGuideGroupCompleted(req.GuideGroupId);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            interest.CurrentScene, sceneData, "OnGuideGroupComplete", guideGroupId: req.GuideGroupId);
        var activated = interest.LevelScripts.OnGuideGroupCompleted(interest.CurrentScene, sceneData);
        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);

        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, activeEffects, ct);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], newEffects, ct);

        var guideUpdate = interest.Missions.EvaluateGuideConditions(req.GuideGroupId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (guideUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, guideUpdate, sendReplyAsNotify: true, ct);
        }

        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroup, head.UpSeqId,
            new ScCompleteGuideGroup { GuideGroupId = req.GuideGroupId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleCompleteGuideGroupKeyStepAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroupKeyStep>(ms);
        interest.Missions.MarkGuideKeyStepCompleted(req.GuideGroupId);

        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroupKeyStep, head.UpSeqId,
            new ScCompleteGuideGroupKeyStep { GuideGroupId = req.GuideGroupId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task ProcessInteractivePropertyChangedAsync(
        NetworkStream stream, SceneInterestManager interest, string sceneName, ulong entityId,
        Dictionary<string, DynamicParameter> props, CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(sceneName);
        foreach (var (key, val) in props)
        {
            var effects = interest.LevelScripts.ExecuteOnActiveScripts(
                sceneName, sceneData, "OnPropertyChanged", entityId: entityId, propertyKey: key, newPropertyValue: val);
            await ApplyScriptEffectsAsync(stream, interest, sceneName, [], effects, ct);
        }

        var fullProps = interest.UpdateInteractiveProperties(entityId, props);
        var update = interest.Missions.EvaluateInteractiveConditions(
            sceneName, entityId, fullProps, _tables.Missions, BuildRoleBaseInfo(interest));
        if (update.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    private async Task ApplyScriptEffectsAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string sceneName,
        IEnumerable<int> activatedScripts,
        ScriptExecutionOutput? effects,
        CancellationToken ct)
    {
        var actList = activatedScripts as ICollection<int> ?? activatedScripts.ToList();
        await NotifyActivatedScriptsAsync(stream, interest, sceneName, actList, ct);
        if (actList.Count > 0)
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && actList.Contains(10000))
        {
            var catchUp = interest.Missions.AdvancePrologueToQuestIfBehind(
                "mission_mai_e0m1_q#100", _tables.Missions, BuildRoleBaseInfo(interest));
            if (catchUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, catchUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        if (effects == null) return;

        var sceneData = _levelData.GetScene(sceneName);
        if (effects.HideEntityIds.Count > 0)
        {
            var leave = interest.HideEntities(effects.HideEntityIds);
            if (leave != null)
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
        }

        if (effects.ShowEntityIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, effects.ShowEntityIds);
            if (enter != null)
            {
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "LevelScript", $"Revealed +{enter.Detail?.MonsterList.Count ?? 0} enemies, +{enter.Detail?.InteractiveList.Count ?? 0} interactives in '{sceneName}'.");
            }
        }

        var roleInfo = BuildRoleBaseInfo(interest);
        foreach (var (eid, iProps) in effects.UpdatedInteractiveProperties)
        {
            interest.UpdateInteractiveProperties(eid, iProps);
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateInteractiveProperty { SceneName = sceneName, Id = eid, Properties = iProps, ClientOperate = false }, ct);

            var iUp = interest.Missions.EvaluateInteractiveConditions(sceneName, eid, iProps, _tables.Missions, roleInfo);
            if (iUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, iUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        foreach (var (sid, sProps) in effects.UpdatedScriptProperties)
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateLevelScriptProperty { SceneName = sceneName, ScriptId = sid, Properties = sProps, ClientOperate = false }, ct);

            // Once sphere 115 is touched (q#13 complete -> q#14), disable script 19 (barrier + exit blocker 189->190) and arena 10000
            if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
                sid == 14 &&
                sProps.TryGetValue("is_spot_interacted", out var spotDone) &&
                LevelScriptManager.IsBoolTrue(spotDone))
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [19, 10000]);
                await NotifyActivatedScriptsAsync(stream, interest, sceneName, disabled, ct);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }

            var pUp = interest.Missions.EvaluatePropertyConditions(sceneName, sid, sProps, _tables.Missions, roleInfo);
            if (pUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, pUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }
    }

    private async Task SyncActiveQuestRequirementsAsync(
        NetworkStream stream, SceneInterestManager interest, string sceneName, CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(sceneName);
        if (sceneData == null) return;

        var reqAreaIds = interest.Missions.GetRequiredMissionAreaIds(_tables.Missions, sceneName);
        var revealIds = new List<ulong>();
        foreach (string areaId in reqAreaIds)
        {
            var inter = sceneData.FindInteractiveByMissionArea(areaId);
            if (inter != null) revealIds.Add(inter.LevelLogicId);
        }

        if (revealIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, revealIds);
            if (enter != null)
            {
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "Mission", $"Revealed mission area entity [{string.Join(',', revealIds)}] for active quest.");
            }
        }

        var reqScripts = interest.Missions.GetRequiredActiveScriptIds(_tables.Missions, sceneName);
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && reqScripts.Contains(10001))
        {
            var p20006 = interest.LevelScripts.GetProperty(sceneName, 20006, "isOver");
            if (p20006 != null && LevelScriptManager.IsBoolTrue(p20006))
            {
                reqScripts.Remove(10001);
            }
            else
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [20006]);
                await NotifyActivatedScriptsAsync(stream, interest, sceneName, disabled, ct);
            }
        }
        if (reqScripts.Count > 0)
        {
            var (activated, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, reqScripts, sceneData);
            if (activated.Count > 0 || effects.ShowEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
            {
                OnLog?.Invoke("INFO", "Mission", $"Activated quest-linked LevelScripts [{string.Join(',', activated)}] in '{sceneName}'.");
                await ApplyScriptEffectsAsync(stream, interest, sceneName, activated, effects, ct);
            }
        }
    }

    private async Task DispatchMissionUpdateNotificationsAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        MissionUpdateResult update,
        bool sendReplyAsNotify,
        CancellationToken ct)
    {
        if (sendReplyAsNotify && update.ReplyObjectiveUpdate != null)
            await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, Interlocked.Increment(ref _serverNotifySeqId), update.ReplyObjectiveUpdate, ct);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        bool questActivated = false;
        foreach (var st in update.StateUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScQuestStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), st, ct);
            if (st.QuestState == 2) questActivated = true;
            var activated = interest.LevelScripts.OnQuestStateChanged(interest.CurrentScene, st.QuestId, st.QuestState, sceneData);
            var effects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);
            await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, effects, ct);
        }

        foreach (var ms in update.MissionUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScMissionStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), ms, ct);
            var activated = interest.LevelScripts.OnMissionStateChanged(interest.CurrentScene, ms.MissionId, ms.MissionState, sceneData);
            var effects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);
            await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, effects, ct);
        }

        foreach (var obj in update.NotifyObjectiveUpdates)
            await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, Interlocked.Increment(ref _serverNotifySeqId), obj, ct);

        if (questActivated)
        {
            await SyncActiveQuestRequirementsAsync(stream, interest, interest.CurrentScene, ct);
        }
    }

    private async Task NotifyActivatedScriptsAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string sceneName,
        IEnumerable<int> scriptIds,
        CancellationToken ct)
    {
        foreach (int id in scriptIds)
        {
            var notify = interest.LevelScripts.BuildStateNotify(sceneName, id);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
        }
    }

    private static RoleBaseInfo BuildRoleBaseInfo(SceneInterestManager interest) => new()
    {
        LeaderCharId = interest.LeaderObjId,
        LeaderPosition = new Vector(interest.Position.X, interest.Position.Y, interest.Position.Z),
        LeaderRotation = new Vector(interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
        SceneName = interest.CurrentScene,
        ServerTs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
    };
}
