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
            var notify = interest.LevelScripts.BuildStateNotify(req.SceneName, req.ScriptId);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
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

        await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, head.UpSeqId, new ScSceneUpdateLevelScriptProperty
        {
            SceneName = req.SceneName,
            ScriptId = req.ScriptId,
            Properties = req.Properties,
            ClientOperate = true
        }, ct);

        var activated = interest.LevelScripts.OnPropertyUpdated(req.SceneName, req.ScriptId, req.Properties, sceneData);
        await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, activated, ct);

        await TryDriveQuestProgressionAsync(stream, interest, req.SceneName, req.ScriptId, req.Properties, ct);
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

        var toNotify = new HashSet<int>();
        foreach (int id in interest.LevelScripts.OnCustomEvent(req.SceneName, req.EventName, sceneData)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateEligibleProximateScripts(req.SceneName, interest.Position, sceneData)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateServerTriggeredScripts(req.SceneName, sceneData)) toNotify.Add(id);

        await NotifyActivatedScriptsAsync(stream, interest, req.SceneName, toNotify, ct);
        await TryDriveQuestProgressionAsync(stream, interest, req.SceneName, req.ScriptId, req.Properties, ct);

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
        var activated = interest.LevelScripts.OnDialogFinished(interest.CurrentScene, sceneData);
        await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, activated, ct);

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
        var activated = interest.LevelScripts.OnGuideGroupCompleted(interest.CurrentScene, sceneData);
        await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, activated, ct);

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

    private async Task TryDriveQuestProgressionAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string sceneName,
        int scriptId,
        Dictionary<string, DynamicParameter> properties,
        CancellationToken ct)
    {
        int advances = 0;
        foreach (var (key, param) in properties)
        {
            if (!LevelScriptManager.IsBoolTrue(param) || !IsPrologueProgressionFlag(sceneName, scriptId, key))
                continue;

            if (interest.LevelScripts.TryConsumeProgressionFlag(sceneName, scriptId, key))
            {
                advances++;
                OnLog?.Invoke("SUCCESS", "Prologue", $"Progression flag triggered: {sceneName}::{scriptId}::{key}");
            }
        }

        if (advances == 0) return;

        var roleInfo = BuildRoleBaseInfo(interest);
        for (int i = 0; i < advances; i++)
        {
            var update = interest.Missions.AdvanceTrackedQuestStep(_tables.Missions, roleInfo);
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
        }
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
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
        foreach (var st in update.StateUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScQuestStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), st, ct);
            var activated = interest.LevelScripts.OnQuestStateChanged(interest.CurrentScene, st.QuestId, st.QuestState, sceneData);
            await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, activated, ct);
        }

        foreach (var ms in update.MissionUpdates)
        {
            await SendPacketAsync(stream, CmdId.ScMissionStateUpdate, Interlocked.Increment(ref _serverNotifySeqId), ms, ct);
            var activated = interest.LevelScripts.OnMissionStateChanged(interest.CurrentScene, ms.MissionId, ms.MissionState, sceneData);
            await NotifyActivatedScriptsAsync(stream, interest, interest.CurrentScene, activated, ct);
        }

        foreach (var obj in update.NotifyObjectiveUpdates)
            await SendPacketAsync(stream, CmdId.ScQuestObjectivesUpdate, Interlocked.Increment(ref _serverNotifySeqId), obj, ct);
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

    private static bool IsPrologueProgressionFlag(string scene, int scriptId, string key) =>
        (scene, scriptId, key) switch
        {
            ("map01_dg003", 5, "isFMVOver")
            or ("map01_dg003", 5, "isTimelineOver")
            or ("map01_dg003", 5, "isWalkLimitFinish")
            or ("map01_dg003", 5, "isRunLimitFinish")
            or ("map01_dg003", 10, "isPreBattleOver")
            or ("map01_dg003", 14, "is_spot_interacted")
            or ("map01_dg003", 15, "isBombVistaOver")
            or ("map01_dg003", 17, "isTreasureVistaOver")
            or ("map01_dg003", 17, "is_G_Jump_Over")
            or ("map01_dg003", 18, "isPatriotVistaOver")
            or ("map01_dg003", 19, "is_barrierwal_interacted")
            or ("map01_dg003", 19, "isFogChangeOver")
            or ("map01_dg003", 19, "isCemeteryVistaOver")
            or ("map01_dg003", 21, "isTowerVistaOver") => true,
            _ => false
        };
}
