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
        if (req.IsActive && !interest.LevelScripts.CanActivateScript(req.SceneName, req.ScriptId, sceneData, interest.Missions.IsQuestProcessing))
        {
            OnLog?.Invoke("INFO", "LevelScript", $"Blocked premature client activation of script {req.ScriptId} in '{req.SceneName}'.");
            await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, [req.ScriptId], ct);
            return;
        }

        if (interest.LevelScripts.SetClientActive(req.SceneName, req.ScriptId, req.IsActive, sceneData))
        {
            var effects = req.IsActive
                ? interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, [req.ScriptId])
                : null;
            await ApplyScriptEffectsAsync(stream, interest, req.SceneName, [req.ScriptId], effects, ct);
        }
        else if (interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Disabled)
        {
            await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, [req.ScriptId], ct);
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
        // Skip broken collisionless InnerTower corridor (Script 13 @ Y=-2282 void) right after fmv_e0m1_4 ends
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            var finishTower = interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#17", _tables.Missions, BuildRoleBaseInfo(interest));
            update.AbsorbChild(finishTower);
        }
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
        foreach (int id in interest.LevelScripts.ActivateEligibleProximateScripts(req.SceneName, interest.Position, sceneData, interest.Missions.IsQuestProcessing)) toNotify.Add(id);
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

        if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "MonsterAppear", StringComparison.Ordinal) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#1"))
        {
            var introUpdate = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", _tables.Missions, BuildRoleBaseInfo(interest));
            if (introUpdate.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, introUpdate, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        await SendPacketAsync(stream, CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger(), ct);

        if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "dlg_teleport", StringComparison.OrdinalIgnoreCase))
        {
            var disabled = interest.LevelScripts.DeactivateScripts(req.SceneName, [10001]);
            if (disabled.Count > 0)
            {
                await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, disabled, ct);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }

            await TeleportWithinCurrentSceneAsync(
                stream, interest, new Vector(574.0f, 106.1f, 203.0f), new Vector(0.0f, -90.0f, 0.0f), ct);
        }
        else if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "dlg_teleport_lv001", StringComparison.OrdinalIgnoreCase))
        {
            await TransitionToSceneForStoryAsync(stream, interest, "map01_lv001", interest.Missions.TrackMissionId, ct);
        }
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
        if (interest.LevelScripts.SetClientActive(req.SceneName, req.ScriptId, false, sceneData) ||
            interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Disabled)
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
        if (string.Equals(req.DialogId, "dlg_e1m1q1", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#1"))
        {
            var introUpdate = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", _tables.Missions, BuildRoleBaseInfo(interest));
            dlgUpdate.AbsorbChild(introUpdate);
        }
        else if ((string.Equals(req.DialogId, "dlg_e1m2q7", StringComparison.OrdinalIgnoreCase) ||
                  string.Equals(req.DialogId, "dlg_e1m2q7_2", StringComparison.OrdinalIgnoreCase)) &&
                 interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#75"))
        {
            var q75Update = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m2_q#75", _tables.Missions, BuildRoleBaseInfo(interest));
            dlgUpdate.AbsorbChild(q75Update);
        }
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
                sceneName, sceneData, "OnPropertyChanged", entityId: entityId, propertyKey: key, newPropertyValue: val,
                getEntityBool: (eid, pkey) => interest.TryGetInteractiveBool(eid, pkey, out bool b) ? b : null,
                isGuideCompleted: interest.Missions.IsGuideGroupCompleted);
            await ApplyScriptEffectsAsync(stream, interest, sceneName, [], effects, ct);
        }

        interest.UpdateInteractiveProperties(entityId, props);
        var update = interest.Missions.EvaluateInteractiveConditions(
            sceneName, entityId, interest.GetInteractiveProperties, _tables.Missions, BuildRoleBaseInfo(interest));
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
        bool worldVisibilityChanged = false;
        if (effects.HideEntityIds.Count > 0)
        {
            var leave = interest.HideEntities(effects.HideEntityIds);
            if (leave != null)
            {
                worldVisibilityChanged = true;
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
            }
        }

        if (effects.ShowEntityIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, effects.ShowEntityIds);
            if (enter != null)
            {
                worldVisibilityChanged = true;
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "LevelScript", $"Revealed +{enter.Detail?.MonsterList.Count ?? 0} enemies, +{enter.Detail?.InteractiveList.Count ?? 0} interactives, +{enter.Detail?.NpcList.Count ?? 0} npcs in '{sceneName}'.");
            }
        }

        if (worldVisibilityChanged)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        var roleInfo = BuildRoleBaseInfo(interest);
        foreach (var (eid, iProps) in effects.UpdatedInteractiveProperties)
        {
            interest.UpdateInteractiveProperties(eid, iProps);
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateInteractiveProperty { SceneName = sceneName, Id = eid, Properties = iProps, ClientOperate = false }, ct);

            var iUp = interest.Missions.EvaluateInteractiveConditions(sceneName, eid, interest.GetInteractiveProperties, _tables.Missions, roleInfo);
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

        foreach (var (sid, evName) in effects.TriggeredServerEvents)
        {
            if (string.Equals(sceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase) &&
                sid == 20005 &&
                string.Equals(evName, "default", StringComparison.Ordinal) &&
                !interest.Missions.IsGuideGroupCompleted("guide_group_repair_intro") &&
                interest.AcceptedGuideGroups.Add("guide_group_repair_intro"))
            {
                await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScAcceptGuideGroup { GuideGroupId = "guide_group_repair_intro" }, ct);
                OnLog?.Invoke("INFO", "Mission", "Pushing ScAcceptGuideGroup 'guide_group_repair_intro' from Script 20005.");
            }
        }
    }

    private List<ulong> CollectMissionRequiredEntityIds(
        string sceneName, Data.SceneData sceneData, SceneInterestManager interest)
    {
        var revealIds = new List<ulong>();
        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(_tables.Missions, sceneName))
        {
            var inter = sceneData.FindInteractiveByMissionArea(areaId);
            if (inter != null) revealIds.Add(inter.LevelLogicId);
        }
        foreach (ulong enemyId in interest.Missions.GetRequiredEnemyIds(_tables.Missions, sceneName))
        {
            if (sceneData.EnemiesById.ContainsKey(enemyId) && !interest.IsEntityDead(enemyId))
                revealIds.Add(enemyId);
        }
        var reqItems = interest.Missions.GetRequiredItemIds(_tables.Missions, sceneName);
        foreach (ulong interId in sceneData.FindHiddenQuestRewardInteractives(reqItems, _tables.Rewards))
        {
            bool alreadyCollected = interest.TryGetInteractiveBool(interId, "is_collected", out bool collected) && collected;
            if (!alreadyCollected && !interest.IsEntityDead(interId))
                revealIds.Add(interId);
        }
        return revealIds;
    }

    private async Task SyncActiveQuestRequirementsAsync(
        NetworkStream stream, SceneInterestManager interest, string sceneName, CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(sceneName);
        if (sceneData == null) return;

        var revealIds = CollectMissionRequiredEntityIds(sceneName, sceneData, interest);
        if (revealIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, revealIds);
            if (enter != null)
            {
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "Mission", $"Revealed mission entity [{string.Join(',', revealIds)}] for active quest.");
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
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

        var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
            sceneName, interest.Position, sceneData, interest.Missions.IsQuestProcessing);
        if (proxActivated.Count > 0 || proxEffects.ShowEntityIds.Count > 0 || proxEffects.HideEntityIds.Count > 0)
        {
            await ApplyScriptEffectsAsync(stream, interest, sceneName, proxActivated, proxEffects, ct);
        }

        var talkProps = SyncMissionNpcTalkProperties(sceneName, sceneData, interest);
        if (talkProps.Count > 0)
        {
            foreach (var (sid, sProps) in talkProps)
            {
                OnLog?.Invoke("INFO", "LevelScript", $"Synced NPC talk property scene={sceneName}, script={sid}, keys=[{string.Join(',', sProps.Keys)}]");
                await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScSceneUpdateLevelScriptProperty { SceneName = sceneName, ScriptId = sid, Properties = sProps, ClientOperate = false }, ct);
            }
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        }

        await AcceptRequiredGuideGroupsAsync(stream, interest, ct);
    }

    private static readonly HashSet<string> BlockedForceGuideGroups = new(StringComparer.Ordinal)
    {
        // Force-guide preconditions for AIC quickbar tutorial lock GuideCtrl.emptyMask indefinitely in Alpha 0.1.4;
        // q#110 advances instead when power_pole_2 is placed or equipped on quickbar.
        "guide_group_ppole_qkbar"
    };

    private async Task AcceptRequiredGuideGroupsAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        foreach (string guideId in interest.Missions.GetRequiredGuideGroupIds(_tables.Missions))
        {
            if (BlockedForceGuideGroups.Contains(guideId))
                continue;
            if (!interest.AcceptedGuideGroups.Add(guideId))
                continue;

            OnLog?.Invoke("INFO", "Mission", $"Pushing ScAcceptGuideGroup '{guideId}' for active quest.");
            await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                new ScAcceptGuideGroup { GuideGroupId = guideId }, ct);
        }
    }

    private static readonly (string Scene, int ScriptId, string PropertyKey, string RequiredCompletedQuest)[] NpcTalkPropertyRules =
    [
        ("map01_lv001", 20004, "canQinjcTalk", "mission_mai_e1m2_q#10"),
        ("map01_lv001", 20006, "cantTalk", "mission_mai_e1m2_q#45"),
        ("map01_lv001", 20007, "canworktalk", "mission_mai_e1m2_q#705")
    ];

    private Dictionary<int, Dictionary<string, DynamicParameter>> SyncMissionNpcTalkProperties(
        string sceneName, Data.SceneData? sceneData, SceneInterestManager interest)
    {
        var changed = new Dictionary<int, Dictionary<string, DynamicParameter>>();
        if (sceneData == null) return changed;

        foreach (var (ruleScene, scriptId, propKey, reqQuest) in NpcTalkPropertyRules)
        {
            if (!string.Equals(sceneName, ruleScene, StringComparison.OrdinalIgnoreCase))
                continue;
            if (!interest.Missions.IsQuestCompletedOrPassed(reqQuest, _tables.Missions))
                continue;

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

        await ClearBarriersForCompletedQuestsAsync(stream, interest, update, sceneData, ct);

        string? sceneTransitionTarget = null;
        string? sceneTransitionMission = null;
        foreach (var (newMissionId, newSceneId) in update.NewlyAcceptedMissions)
        {
            await SendPacketAsync(stream, CmdId.ScTrackMissionChange, Interlocked.Increment(ref _serverNotifySeqId),
                new ScTrackMissionChange { MissionId = newMissionId }, ct);

            if (!string.IsNullOrEmpty(newSceneId) &&
                !string.Equals(newSceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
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

        if (questActivated)
            await SyncActiveQuestRequirementsAsync(stream, interest, interest.CurrentScene, ct);

        if (questActivated || update.CompletedRewardIds.Count > 0)
            await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task GrantQuestRewardsAsync(
        NetworkStream stream,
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
        NetworkStream stream,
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
        NetworkStream stream,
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
            {
                OnLog?.Invoke("INFO", "LevelScript", $"Notify state scene={sceneName}, script={id}, state={(LevelScriptState)notify.State}");
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
            }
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
