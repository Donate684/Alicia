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
}
