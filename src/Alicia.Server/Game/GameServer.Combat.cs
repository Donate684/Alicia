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
    private async Task HandleKillMonsterAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneKillMonster>(bodyMs);

        interest.MarkEntityKilled(req.Id);
        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        OnLog?.Invoke("INFO", "Combat", $"Monster killed: Id={req.Id}");

        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
        {
            SceneName = interest.CurrentScene,
            Id = req.Id,
            Reason = 1 // Dead
        }, ct);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var dieEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            interest.CurrentScene, sceneData, "OnAnyEntityDie", entityId: req.Id, isMonster: true);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], dieEffects, ct);
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        var roleInfo = BuildRoleBaseInfo(interest);
        var killUpdate = interest.Missions.EvaluateEnemyKilledConditions(
            interest.CurrentScene, req.Id, _tables.Missions, roleInfo);
        if (killUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, killUpdate, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    private async Task HandleKillCharAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneKillChar>(bodyMs);

        if (interest.CharStates.TryGetValue(req.Id, out var state))
            interest.CharStates[req.Id] = (0.0, state.Sp, true);

        OnLog?.Invoke("WARN", "Combat", $"Character defeated: ObjId={req.Id}");

        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
        {
            SceneName = interest.CurrentScene,
            Id = req.Id,
            Reason = 1
        }, ct);
    }

    private async Task HandleCreateEntityAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneCreateEntity>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        var sceneData = _levelData.GetScene(scene);
        ulong firstId = 0;
        var revealIds = new List<ulong>();

        foreach (var info in req.EntityInfos)
        {
            if (sceneData != null && sceneData.EnemiesById.TryGetValue(info.Id, out var lvEnemy))
            {
                if (firstId == 0) firstId = info.Id;
                if (!interest.IsEntityVisible(info.Id) && !interest.IsEntityDead(info.Id))
                {
                    interest.LevelScripts.TryRegisterExternalMonsterSpawn(scene, lvEnemy.BelongLevelScriptId, info.Id, sceneData);
                    revealIds.Add(info.Id);
                }
                continue;
            }

            ulong assigned = interest.AllocateDynamicEntityId(info.Id);
            if (firstId == 0) firstId = assigned;
        }

        OnLog?.Invoke("INFO", "Scene", $"CreateEntity scene='{scene}', reqCount={req.EntityInfos.Count}, assignedId={firstId}");

        await SendPacketAsync(stream, CmdId.ScSceneCreateEntity, head.UpSeqId, new ScSceneCreateEntity
        {
            SceneName = scene,
            Id = firstId
        }, ct);

        if (revealIds.Count > 0 && sceneData != null)
        {
            var enter = interest.RevealEntities(sceneData, revealIds);
            if (enter != null)
            {
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "LevelScript", $"CreateEntity spawned +{enter.Detail?.MonsterList.Count ?? 0} monster(s) [{string.Join(',', revealIds)}] in '{scene}'.");
            }
        }
    }

    private async Task HandleDestroyEntityAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneDestroyEntity>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        var sceneData = _levelData.GetScene(scene);

        foreach (ulong id in req.IdList)
        {
            interest.MarkEntityKilled(id);
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
            {
                SceneName = scene,
                Id = id,
                Reason = 1
            }, ct);

            bool isMonster = sceneData?.EnemiesById.ContainsKey(id) == true;
            var dieEffects = interest.LevelScripts.ExecuteOnActiveScripts(
                scene, sceneData, "OnAnyEntityDie", entityId: id, isMonster: isMonster);
            await ApplyScriptEffectsAsync(stream, interest, scene, [], dieEffects, ct);

            if (isMonster)
            {
                var roleInfo = BuildRoleBaseInfo(interest);
                var killUpdate = interest.Missions.EvaluateEnemyKilledConditions(scene, id, _tables.Missions, roleInfo);
                if (killUpdate.HasAnyChange)
                {
                    await DispatchMissionUpdateNotificationsAsync(stream, interest, killUpdate, sendReplyAsNotify: true, ct);
                    PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                }
            }
        }
    }

    private static void HandleBattleInfo(byte[] bodyBuf, SceneInterestManager interest)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharSetBattleInfo>(bodyMs);
        if (req.BattleInfo == null)
            return;

        double hp = Math.Clamp(req.BattleInfo.Hp, 0.0, 1500.0);
        float sp = Math.Clamp(req.BattleInfo.UltimateSp, 0.0f, 1.0f);
        bool isDead = interest.CharStates.TryGetValue(req.ObjId, out var current) && current.IsDead;
        interest.CharStates[req.ObjId] = (hp, sp, isDead);
    }

    private async Task HandleRestAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        OnLog?.Invoke("INFO", "Scene", "Squad resting at campfire: restoring full HP.");
        foreach (ulong id in new ulong[] { 1, 2, 3, 4 })
        {
            float sp = interest.CharStates.TryGetValue(id, out var st) ? st.Sp : 0.0f;
            interest.CharStates[id] = (1500.0, sp, false);

            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = sp }
            }, ct);
        }
    }

    private async Task HandleRevivalAsync(
        NetworkStream stream,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        OnLog?.Invoke("INFO", "Combat", "Scene revival requested: reviving squad at 50% HP.");
        var revivedIds = new List<ulong>();

        for (ulong id = 1; id <= (ulong)interest.TeamChars.Count; id++)
        {
            var current = interest.CharStates.TryGetValue(id, out var st) ? st : (Hp: 1500.0, Sp: 0.0f, IsDead: false);
            double newHp = current.IsDead ? 750.0 : current.Hp;
            if (current.IsDead)
                revivedIds.Add(id);

            interest.CharStates[id] = (newHp, current.Sp, false);

            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = newHp, UltimateSp = current.Sp }
            }, ct);
        }

        var charList = CreateSceneCharacters(interest.TeamChars, interest.Position, interest.Rotation);

        ulong selfSeq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, selfSeq, new ScSelfSceneInfo
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = charList },
            ReviveChars = revivedIds,
            SelfInfoReason = 1,
            UnlockArea = [interest.CurrentScene],
            Empty = new SceneImplEmpty(),
            RevivalMode = 0
        }, ct);

        ulong revSeq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneRevival, revSeq, new ScSceneRevival(), ct);

        await SendPacketAsync(stream, CmdId.ScObjectEnterView, head.UpSeqId, new ScObjectEnterView
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = charList },
            HasExtraObject = false
        }, ct);
    }

    private async Task HandleInteractiveTriggerAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneInteractiveEventTrigger>(bodyMs);
        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;

        OnLog?.Invoke("INFO", "Interactive", $"Triggered id={req.Id}, event='{req.EventName}' in '{scene}'.");

        if (req.Properties.Count > 0)
        {
            interest.UpdateInteractiveProperties(req.Id, req.Properties);
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, seq, new ScSceneUpdateInteractiveProperty
            {
                SceneName = scene,
                Id = req.Id,
                Properties = req.Properties,
                ClientOperate = true
            }, ct);
        }

        await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);

        if (req.Properties.Count > 0)
        {
            await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, req.Properties, ct);
        }
    }

    private async Task HandleUpdateInteractivePropertyAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneUpdateInteractiveProperty>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        interest.UpdateInteractiveProperties(req.Id, req.Properties);

        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId, new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = req.Properties,
            ClientOperate = true
        }, ct);

        await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, req.Properties, ct);
    }

    private async Task HandleSceneTeleportAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneTeleport>(bodyMs);

        string targetScene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        var targetPos = req.Position ?? interest.Position;
        var targetRot = req.Rotation ?? interest.Rotation;
        bool sceneChanged = !string.Equals(targetScene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase);

        OnLog?.Invoke("INFO", "Teleport", $"Teleporting to '{targetScene}' ({targetPos.X:F1}, {targetPos.Y:F1}, {targetPos.Z:F1}) [reason={req.TeleportReason}].");

        var sceneData = _levelData.GetScene(targetScene);
        if (sceneChanged)
        {
            interest.InitializeScene(sceneData, targetScene, interest.CurrentSceneId, targetPos, targetRot, resetDead: true);
        }
        else
        {
            var (enterView, leaveView) = interest.UpdatePosition(sceneData, targetPos, targetRot);
            if (enterView != null)
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enterView, ct);
            if (leaveView != null)
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leaveView, ct);
        }

        await SendPacketAsync(stream, CmdId.ScSceneTeleport, head.UpSeqId, new ScSceneTeleport
        {
            ObjIdList = [1, 2, 3, 4],
            SceneName = targetScene,
            Position = targetPos,
            Rotation = targetRot,
            ServerTime = (uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
            TeleportReason = req.TeleportReason
        }, ct);
    }
}
