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
        Stream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneKillMonster>(bodyMs);
        if (DungeonHandler.IsDangerMonster(interest, req.Id))
        {
            await _dungeons.HandleDangerKillAsync(CreateContext(stream, interest, ct), req.Id);
            return;
        }
        if (DungeonHandler.IsCrisisMonster(interest, req.Id))
        {
            await _dungeons.HandleCrisisKillAsync(CreateContext(stream, interest, ct), req.Id);
            return;
        }
        if (interest.Visibility.TryRemoveEncounterMonster(req.Id))
        {
            await PublishEncounterMonsterRemovalAsync(stream, interest, req.Id, reason: 1, ct);
            return;
        }

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        bool inRift = interest.Dungeons.ActiveRun?.SceneName == interest.CurrentScene;
        if (inRift &&
            (sceneData == null || !sceneData.EnemiesById.TryGetValue(req.Id, out var riftEnemy) ||
             !interest.IsDungeonEntityAllowed(riftEnemy) || !interest.IsEntityVisible(req.Id) || interest.IsEntityDead(req.Id)))
            return;
        if (interest.Visibility.IsAllocatedEncounterMonsterId(req.Id) &&
            (sceneData == null || interest.FindSceneEntity(sceneData, req.Id) == null)) return;
        if (sceneData != null && !sceneData.EnemiesById.ContainsKey(req.Id) &&
            (sceneData.InteractivesById.ContainsKey(req.Id) || sceneData.NpcsById.ContainsKey(req.Id)))
        {
            OnLog?.Invoke("WARN", "Combat", $"Ignored KillMonster for non-enemy entity Id={req.Id} in '{interest.CurrentScene}'.");
            return;
        }

        var ctx = CreateContext(stream, interest, ct);
        var enemy = sceneData?.EnemiesById.GetValueOrDefault(req.Id);
        bool blocKill = !inRift && !interest.PendingTeleportOnSceneLoad && enemy != null &&
            interest.IsEntityVisible(req.Id) && !interest.IsEntityDead(req.Id);
        IReadOnlyList<string> dropItems = !inRift && !interest.PendingTeleportOnSceneLoad &&
            enemy != null && interest.IsEntityVisible(req.Id) && !interest.IsEntityDead(req.Id)
                ? _tables.GetEnemyDropItems(enemy.EntityDataIdKey, enemy.Level)
                : [];
        if (dropItems.Count > 0 && !EnemyDrops.TrySaveDeath(ctx, enemy!, dropItems))
        {
            ctx.Log("WARN", "Combat", $"Could not persist monster death and loot for {req.Id} in '{interest.CurrentScene}'.");
            return;
        }

        interest.MarkEntityKilled(req.Id);
        if (interest.CurrentScene == "map01_lv006" && req.Id == Triangel)
            await ClearTriangelSummonsAsync(stream, interest, ct);
        if (interest.CurrentScene == DexascoScene && req.Id == DexascoBoss)
            await ClearDexascoWallsAsync(ctx);
        if (dropItems.Count == 0)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        OnLog?.Invoke("INFO", "Combat", $"Monster killed: Id={req.Id}");

        if (dropItems.Count > 0)
            await interest.GroundLoot.SyncViewsAsync(ctx);

        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
        {
            SceneName = interest.CurrentScene,
            Id = req.Id,
            Reason = 1 // Dead
        }, ct);

        await DispatchEntityDieTriggersAsync(ctx, interest.CurrentScene, sceneData, req.Id, isMonster: true);
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        await _enemyDeathProperties.SyncAsync(ctx);
        await _dungeons.ReconcileDungeonSuccessAsync(ctx);

        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var killUpdate = interest.Missions.EvaluateEnemyKilledConditions(
            interest.CurrentScene, req.Id, _tables.Missions, roleInfo, blocKill ? enemy!.EntityDataIdKey : null, blocKill);
        killUpdate.AbsorbChild(interest.Missions.EvaluateSideMissionKills(interest, _tables.Missions, roleInfo));
        if (killUpdate.HasAnyChange)
        {
            await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, killUpdate, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    private async Task HandleKillCharAsync(
        Stream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneKillChar>(bodyMs);

        if (!interest.IsCharInActiveTeam(req.Id))
        {
            OnLog?.Invoke("WARN", "Combat", $"Rejected KillChar for ObjId={req.Id}: not in active team.");
            await SendErrorCodeAsync(stream, ErrCode.ErrSceneCharNil, $"id {req.Id} is not in the current active team", ct);
            return;
        }

        bool newlyDead = interest.CharStates.TryGetValue(req.Id, out var state) && !state.IsDead;
        if (interest.CharStates.ContainsKey(req.Id))
            interest.CharStates[req.Id] = (0.0, state.Sp, true);
        interest.SyncCharStateToProfile(req.Id);

        OnLog?.Invoke("WARN", "Combat", $"Character defeated: ObjId={req.Id}");
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
        {
            SceneName = interest.CurrentScene,
            Id = req.Id,
            Reason = 1
        }, ct);
        if (newlyDead)
        {
            var sceneData = _levelData.GetScene(interest.CurrentScene);
            var effects = interest.LevelScripts.ExecuteOnActiveScripts(interest.CurrentScene, sceneData,
                "OnAnyEntityDie", entityId: req.Id, isMonster: false, isCharacterDeath: true);
            await _story.ApplyScriptEffectsAsync(CreateContext(stream, interest, ct), interest.CurrentScene, [], effects);
        }
        await _dungeons.ReconcileDungeonDefeatAsync(CreateContext(stream, interest, ct), notifyExisting: false);
    }

    private async Task HandleDestroyEntityAsync(
        Stream stream,
        byte[] bodyBuf,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneDestroyEntity>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        var sceneData = _levelData.GetScene(scene);

        if (!string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) || sceneData == null ||
            req.IdList.Any(id => interest.FindSceneEntity(sceneData, id) == null &&
                !interest.Visibility.IsAllocatedEncounterMonsterId(id) && !interest.Visibility.IsKnownTemporaryInteractive(id)))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "DestroyEntity must target known objects in the loaded scene", ct);
            return;
        }

        var ctx = CreateContext(stream, interest, ct);
        foreach (ulong id in req.IdList)
        {
            if (DungeonHandler.IsCrisisMonster(interest, id) || DungeonHandler.IsDangerMonster(interest, id)) continue;
            if (interest.Visibility.RemoveTemporaryInteractive(id))
            {
                await ctx.NotifyAsync(CmdId.ScSceneDestroyEntity, new ScSceneDestroyEntity { SceneName = scene, Id = id, Reason = 0 });
                continue;
            }
            if (interest.Visibility.TryRemoveEncounterMonster(id))
            {
                await PublishEncounterMonsterRemovalAsync(stream, interest, id, reason: 0, ct);
                continue;
            }
            if (interest.FindSceneEntity(sceneData, id) == null) continue;
            // Native HideEntity uses this generic removal RPC. It is not a
            // monster kill notification; combat death has CsSceneKillMonster.
            if (interest.FindSceneEntity(sceneData, id) is LvNpc or LvEnemy)
            {
                if (scene == "map01_lv006" && id == Triangel)
                    await ClearTriangelSummonsAsync(stream, interest, ct);
                var leave = interest.HideEntities([id]);
                interest.RecordNpcVisibilityDecision(sceneData, [id], false, "client-destroy-entity", leave: leave);
                await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScSceneDestroyEntity { SceneName = scene, Id = id, Reason = 0 }, ct);
                continue;
            }
            interest.MarkEntityKilled(id);
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, seq, new ScSceneDestroyEntity
            {
                SceneName = scene,
                Id = id,
                Reason = 1
            }, ct);

            bool isMonster = sceneData?.EnemiesById.ContainsKey(id) == true;
            await DispatchEntityDieTriggersAsync(ctx, scene, sceneData, id, isMonster: isMonster);

            if (string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            {
                var destroyed = interest.Missions.EvaluateDestroyedInteractives(scene, sceneData,
                    interest.IsEntityDead, _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
                if (destroyed.HasAnyChange)
                {
                    await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, destroyed, sendReplyAsNotify: true);
                    PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                }
            }

            if (isMonster)
            {
                var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
                var killUpdate = interest.Missions.EvaluateEnemyKilledConditions(scene, id, _tables.Missions, roleInfo);
                if (killUpdate.HasAnyChange)
                {
                    await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, killUpdate, sendReplyAsNotify: true);
                    PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                }
            }
        }
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    private void HandleBattleInfo(byte[] bodyBuf, SceneInterestManager interest)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCharSetBattleInfo>(bodyMs);
        if (req.BattleInfo == null || !interest.IsCharInActiveTeam(req.ObjId))
            return;

        double maxHp = interest.GetCharMaxHp(req.ObjId, _tables);
        double hp = Math.Clamp(req.BattleInfo.Hp, 0.0, maxHp);
        float sp = Math.Clamp(req.BattleInfo.UltimateSp, 0.0f, 1.0f);
        bool isDead = interest.CharStates.TryGetValue(req.ObjId, out var current) && current.IsDead;
        interest.CharStates[req.ObjId] = (hp, sp, isDead);
        interest.SyncCharStateToProfile(req.ObjId);
    }

    private async Task HandleRestAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var fallen = interest.CharStates.Where(entry => entry.Key > 0 &&
            entry.Key <= (ulong)interest.OwnedChars.Count && entry.Value.IsDead).OrderBy(entry => entry.Key).ToArray();
        foreach (var (id, state) in fallen)
        {
            interest.CharStates[id] = (interest.GetCharMaxHp(id, _tables) * 0.10, state.Sp, false);
            interest.SyncCharStateToProfile(id);
        }

        if (fallen.Length > 0 && !PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            foreach (var (id, state) in fallen)
            {
                interest.CharStates[id] = state;
                interest.SyncCharStateToProfile(id);
            }
            OnLog?.Invoke("ERROR", "Save", "Could not save campfire revival.");
            fallen = [];
        }

        OnLog?.Invoke("INFO", "Scene", $"Campfire rest revived {fallen.Length} character(s) at 10% HP.");
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            if (!interest.CharStates.TryGetValue(id, out var state)) continue;
            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = state.IsDead,
                BattleInfo = new BattleInfo { Hp = state.Hp, UltimateSp = state.Sp }
            }, ct);
        }
        // TAlpha Handle_CharSyncStats updates CharInfo only, not the live actor.
        // SELF_INFO_REASON_TYPE.SlrReviveRest=2 runs SquadManager's native
        // refresh path after the current status records have arrived.
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, head.UpSeqId, new ScSelfSceneInfo
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = SquadAndEquipmentHandler.CreateSceneCharacters(interest) },
            LastCampId = interest.LastCampId,
            ReviveChars = fallen.Select(entry => entry.Key).ToList(),
            SelfInfoReason = 2,
            LevelScripts = interest.LevelScripts.PackedLevelScripts(interest.CurrentScene, _levelData.GetScene(interest.CurrentScene)),
            UnlockArea = _worldMechanics.CurrentUnlockedAreas(interest),
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        }, ct);
    }

    private async Task HandleRevivalAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        OnLog?.Invoke("INFO", "Combat", "Scene revival requested: reviving squad at 50% HP.");
        var revivedIds = new List<ulong>();

        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            double maxHp = interest.GetCharMaxHp(id, _tables);
            var current = interest.CharStates.TryGetValue(id, out var st) ? st : (Hp: maxHp, Sp: 0.0f, IsDead: false);
            double newHp = current.IsDead ? maxHp * 0.5 : current.Hp;
            if (current.IsDead)
                revivedIds.Add(id);

            interest.CharStates[id] = (newHp, current.Sp, false);
            interest.SyncCharStateToProfile(id);

            ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = newHp, UltimateSp = current.Sp }
            }, ct);
        }

        if (interest.RevivalMode == 2 && !string.IsNullOrEmpty(interest.CheckpointScene) &&
            string.Equals(interest.CheckpointScene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            interest.Position = new Vector(interest.CheckpointPos.X, interest.CheckpointPos.Y, interest.CheckpointPos.Z);
        }

        var charList = SquadAndEquipmentHandler.CreateSceneCharacters(interest);

        var revivalScene = _levelData.GetScene(interest.CurrentScene);
        var staleInteractives = interest.InvalidateRevivalInteractives(revivalScene);
        if (staleInteractives != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), staleInteractives, ct);

        ulong selfSeq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, selfSeq, new ScSelfSceneInfo
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = charList },
            LastCampId = interest.LastCampId,
            ReviveChars = revivedIds,
            SelfInfoReason = 1,
            LevelScripts = interest.LevelScripts.PackedLevelScripts(interest.CurrentScene, revivalScene),
            UnlockArea = _worldMechanics.CurrentUnlockedAreas(interest),
            Empty = new SceneImplEmpty(),
            RevivalMode = interest.RevivalMode
        }, ct);

        ulong revSeq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScSceneRevival, revSeq, new ScSceneRevival(), ct);

        // The native25 revival cycle resets script-owned presentation. Reconcile
        // checkpoint AOI and recreate surviving interactives, not quests or kills.
        var (revivalEnter, revivalLeave) = interest.UpdatePosition(revivalScene, interest.Position, interest.Rotation);
        if (revivalLeave != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), revivalLeave, ct);
        if (revivalEnter != null)
            await SendEntityEnterAsync(stream, interest, revivalEnter, Interlocked.Increment(ref _serverNotifySeqId), ct);

        await SendPacketAsync(stream, CmdId.ScObjectEnterView, head.UpSeqId, new ScObjectEnterView
        {
            SceneName = interest.CurrentScene,
            SceneId = interest.CurrentSceneId,
            Detail = new SceneObjectDetailContainer { CharList = charList },
            HasExtraObject = false
        }, ct);

        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    [ProtoContract]
    private sealed class CsSceneSetRepatriatePointPacket
    {
        [ProtoMember(1)] public Vector? Position { get; set; }
        [ProtoMember(2)] public int PointType { get; set; }
    }

    [ProtoContract]
    private sealed class CsSceneRepatriatePacket
    {
        [ProtoMember(1)] public bool UseCheckPoint { get; set; }
    }

    [ProtoContract]
    private sealed class CsSceneSetCheckPointPacket
    {
        [ProtoMember(1)] public Vector? Position { get; set; }
    }

    private void HandleSetCheckPoint(byte[] bodyBuf, SceneInterestManager interest)
    {
        if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad)
            return;
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetCheckPointPacket>(bodyMs);
        if (req.Position == null ||
            !float.IsFinite(req.Position.X) || !float.IsFinite(req.Position.Y) || !float.IsFinite(req.Position.Z))
            return;
        interest.CheckpointScene = interest.CurrentScene;
        interest.CheckpointPos = new Vector(req.Position.X, req.Position.Y, req.Position.Z);
        interest.RevivalMode = 2; // CheckPoint
        OnLog?.Invoke("INFO", "Scene",
            $"Set checkpoint in '{interest.CurrentScene}' to ({req.Position.X:F2}, {req.Position.Y:F2}, {req.Position.Z:F2}).");
    }

    private static void HandleSetRepatriatePoint(byte[] bodyBuf, SceneInterestManager interest)
    {
        if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad)
            return;
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetRepatriatePointPacket>(bodyMs);
        if (req.Position == null)
            return;
        interest.RepatriatePoint = (interest.CurrentScene,
            new Vector(req.Position.X, req.Position.Y, req.Position.Z), req.PointType);
    }

    private async Task HandleSceneRepatriateAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad)
            return;
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneRepatriatePacket>(bodyMs);

        Vector targetPos = interest.Position;
        if (!req.UseCheckPoint &&
            interest.RepatriatePoint is { } rep &&
            string.Equals(rep.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            targetPos = rep.Position;
        }
        else if (string.Equals(interest.CheckpointScene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) &&
                 (interest.LastCampId != 0 || interest.RevivalMode == 2))
        {
            targetPos = interest.CheckpointPos;
        }

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var (enterView, leaveView) = interest.UpdatePosition(sceneData, targetPos, interest.Rotation);
        if (enterView != null)
            await SendEntityEnterAsync(stream, interest, enterView, Interlocked.Increment(ref _serverNotifySeqId), ct, syncNpcTransforms: false);
        if (leaveView != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leaveView, ct);

        await SendPacketAsync(stream, CmdId.ScSceneTeleport, head.UpSeqId, new ScSceneTeleport
        {
            ObjIdList = [.. Enumerable.Range(1, interest.OwnedChars.Count).Select(i => (ulong)i)],
            SceneName = interest.CurrentScene,
            Position = targetPos,
            Rotation = interest.Rotation,
            ServerTime = (uint)(Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
            TeleportReason = 1
        }, ct);

        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        OnLog?.Invoke("INFO", "Teleport", $"Repatriated inside '{interest.CurrentScene}' to ({targetPos.X:F1}, {targetPos.Y:F1}, {targetPos.Z:F1}) [checkpoint={req.UseCheckPoint}].");
    }

    private async Task HandleSceneTeleportAsync(
        Stream stream,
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
        if (req.TeleportReason == 0 && req.Position != null &&
            _worldMechanics.FindRiftTeleportTargets(targetScene, targetPos) is { Count: > 0 } riftTargets)
        {
            var entrance = riftTargets[0];
            if (riftTargets.Count != 1 || interest.PendingTeleportOnSceneLoad ||
                interest.Dungeons.ActiveRun?.SceneName == interest.CurrentScene ||
                !WorldMechanicsService.IsMapEntranceEnabled(interest, targetScene, entrance))
            {
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "Rift entrance is not available for map travel", ct);
                await SendPacketAsync(stream, CmdId.ScSceneTeleport, head.UpSeqId, new ScSceneTeleport
                {
                    ObjIdList = [.. Enumerable.Range(1, interest.OwnedChars.Count).Select(i => (ulong)i)],
                    SceneName = interest.CurrentScene, Position = interest.Position, Rotation = interest.Rotation,
                    ServerTime = (uint)(Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
                    TeleportReason = req.TeleportReason
                }, ct);
                return;
            }
            targetPos = new(entrance.Position.X, entrance.Position.Y, entrance.Position.Z);
            targetRot = new(entrance.Rotation.X, entrance.Rotation.Y, entrance.Rotation.Z);
        }
        if (!sceneChanged && req.TeleportReason == 1 && req.Position is { X: 0, Y: 0, Z: 0 } &&
            _levelData.GetScene(targetScene) is { } returnScene &&
            ScriptReturnPointResolver.GetReferences(returnScene, interest.LevelScripts).Count > 0)
        {
            bool resolved = ScriptReturnPointResolver.TryResolve(returnScene, interest, out var sourceReturn);
            targetPos = resolved ? sourceReturn : interest.Position;
            if (!resolved) targetRot = interest.Rotation;
            OnLog?.Invoke("WARN", "Teleport", resolved
                ? "Resolved missing client return target from unique original active-script save-group property."
                : "Blocked unresolved or ambiguous native save-group origin reset; retained current transform.");
        }

        // A queued client reset from the retired stealth controller may arrive
        // after its disable notification. Its missing EntityPtr resolved to zero.
        // Complete the request with the unchanged transform so the client can
        // finish its fade, without authorizing a fall at the world origin.
        if (!sceneChanged && req.TeleportReason == 1 && req.Position is { X: 0, Y: 0, Z: 0 } &&
            StoryScenePhases.IsRetiredStealth(interest.CurrentScene, StoryScenePhases.StealthController,
                interest.Missions.GetScriptMissionState(StoryScenePhases.StealthMission)))
        {
            await _story.SyncRetiredStealthPhaseAsync(CreateContext(stream, interest, ct));
            await SendPacketAsync(stream, CmdId.ScSceneTeleport, head.UpSeqId, new ScSceneTeleport
            {
                ObjIdList = [.. Enumerable.Range(1, interest.TeamChars.Count).Select(i => (ulong)i)],
                SceneName = interest.CurrentScene, Position = interest.Position, Rotation = interest.Rotation,
                TeleportReason = req.TeleportReason,
                ServerTime = (uint)(Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF)
            }, ct);
            OnLog?.Invoke("WARN", "StoryPhase", "Ignored stale zero-position stealth reset after e1m3; retained current transform.");
            return;
        }

        OnLog?.Invoke("INFO", "Teleport", $"Teleporting to '{targetScene}' ({targetPos.X:F1}, {targetPos.Y:F1}, {targetPos.Z:F1}) [reason={req.TeleportReason}].");

        var sceneData = _levelData.GetScene(targetScene);
        if (sceneChanged)
        {
            ulong targetSceneId = _tables.GetSceneId(targetScene);
            if (sceneData == null || targetSceneId == 0)
            {
                OnLog?.Invoke("WARN", "Teleport", $"Cannot enter unknown scene '{targetScene}'.");
                return;
            }
            // Cross-map travel must run the scene-load handshake. Do not stream target
            // entities into the old Unity scene or retain its numeric scene ID.
            QueueAutomaticCheckpoint(stream, interest, $"Before traveling from {interest.CurrentScene} to {targetScene}");
            interest.TransitionToScene(targetScene, targetSceneId, targetPos, targetRot);
        }
        else
        {
            var (enterView, leaveView) = interest.UpdatePosition(sceneData, targetPos, targetRot);
            if (enterView != null)
                await SendEntityEnterAsync(stream, interest, enterView, Interlocked.Increment(ref _serverNotifySeqId), ct, syncNpcTransforms: false);
            if (leaveView != null)
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leaveView, ct);
        }

        await SendPacketAsync(stream, CmdId.ScSceneTeleport, head.UpSeqId, new ScSceneTeleport
        {
            ObjIdList = [.. Enumerable.Range(1, interest.OwnedChars.Count).Select(i => (ulong)i)],
            SceneName = targetScene,
            Position = targetPos,
            Rotation = targetRot,
            ServerTime = (uint)(Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() & 0xFFFFFFFF),
            TeleportReason = req.TeleportReason
        }, ct);

        Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        if (sceneChanged)
        {
            await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId),
                new ScEnterSceneNotify
                {
                    RoleId = 1, SceneName = targetScene, SceneId = interest.CurrentSceneId, Position = targetPos
                }, ct);
        }
    }

    private async Task DispatchEntityDieTriggersAsync(
        SessionContext ctx, string sceneName, SceneData? sceneData, ulong entityId, bool isMonster)
    {
        foreach (string header in new[] { "OnAnyEntityDie", "OnEntityDie", "OnSpecificEntityDie", "OnSpecificEntityListDie" })
        {
            var effects = ctx.Interest.LevelScripts.ExecuteOnActiveScripts(
                sceneName, sceneData, header, entityId: entityId, isMonster: isMonster);
            if (effects.Trace.Count > 0 || effects.ShowEntityIds.Count > 0 || effects.HideEntityIds.Count > 0 ||
                effects.ResetEntityIds.Count > 0 || effects.UpdatedInteractiveProperties.Count > 0 ||
                effects.UpdatedScriptProperties.Count > 0 || effects.TriggeredServerEvents.Count > 0 ||
                effects.UnlockedPrtsIds.Count > 0 || effects.NpcTransforms.Count > 0)
            {
                await _story.ApplyScriptEffectsAsync(ctx, sceneName, [], effects);
            }
        }
    }
}
