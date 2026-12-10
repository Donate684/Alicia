using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleCreateEntityAsync(Stream stream, byte[] bodyBuf, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        using var body = new MemoryStream(bodyBuf);
        var request = Serializer.Deserialize<CsSceneCreateEntity>(body);
        string sceneName = string.IsNullOrEmpty(request.SceneName) ? interest.CurrentScene : request.SceneName;
        var scene = _levelData.GetScene(sceneName);
        if (!string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) || scene == null)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "CreateEntity must target the loaded scene", ct);
            return;
        }
        // Validate the complete batch before granting eligibility or allocating
        // anything. A fake ID response must not stand in for a missing NPC/item.
        var entities = new Dictionary<ulong, LvEntityBase>();
        foreach (var info in request.EntityInfos)
        {
            var entity = interest.FindSceneEntity(scene, info.Id);
            if (entity == null || !interest.IsDungeonEntityAllowed(entity) || interest.IsRetiredStoryEntity(entity) || info.EntityOpType is not (0 or 2) ||
                entity is LvEnemy && DungeonHandler.IsServerDangerController(interest, sceneName, entity.BelongLevelScriptId) ||
                (info.Type != 0 && info.Type != entity.EntityType))
            {
                OnLog?.Invoke("WARN", "EntityLifecycle", $"CreateEntity rejected scene={sceneName} id={info.Id} op={info.EntityOpType} type={info.Type}: unknown/unsupported authored target.");
                await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, $"unsupported entity target {info.Id}", ct);
                return;
            }
            entities.TryAdd(info.Id, entity);
        }
        if (entities.Count == 0)
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "empty entity batch", ct);
            return;
        }
        foreach (var (id, entity) in entities)
            if (entity is LvEnemy && !interest.IsEntityVisible(id) && !interest.IsEntityDead(id))
                interest.LevelScripts.TryRegisterExternalMonsterSpawn(sceneName, entity.BelongLevelScriptId, id, scene);

        // Keep the native ShowEntity RPC correlation/identity. NPCs and authored
        // interactives use the same materialization path as enemies.
        await SendPacketAsync(stream, CmdId.ScSceneCreateEntity, head.UpSeqId,
            new ScSceneCreateEntity { SceneName = sceneName, Id = request.EntityInfos[0].Id }, ct);
        var enter = interest.RevealEntities(scene, entities.Keys);
        interest.RecordNpcVisibilityDecision(scene, entities.Keys, true, "client-create-entity", enter: enter);
        if (enter != null)
            await SendEntityEnterAsync(stream, interest, enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
    }

    private async Task HandleResetEntityAsync(Stream stream, byte[] bodyBuf, CsHead head,
        SceneInterestManager interest, CancellationToken ct)
    {
        using var body = new MemoryStream(bodyBuf);
        var request = Serializer.Deserialize<CsSceneResetEntity>(body);
        string sceneName = string.IsNullOrEmpty(request.SceneName) ? interest.CurrentScene : request.SceneName;
        var scene = _levelData.GetScene(sceneName);
        if (scene == null || !string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) ||
            request.IdList.Count == 0 || request.IdList.Any(id => interest.FindSceneEntity(scene, id) is not { } entity ||
                !interest.IsDungeonEntityAllowed(entity) || interest.IsRetiredStoryEntity(entity) ||
                entity is LvEnemy && DungeonHandler.IsServerDangerController(interest, sceneName, entity.BelongLevelScriptId)))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrCommonParamInvalid, "ResetEntity requires known objects in the loaded scene", ct);
            return;
        }
        foreach (ulong id in request.IdList.Distinct())
            await ResetAndPublishEntityAsync(stream, interest, scene, id, head.UpSeqId, ct);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
    }

    private async Task ResetAndPublishEntityAsync(Stream stream, SceneInterestManager interest,
        SceneData scene, ulong id, ulong sequence, CancellationToken ct)
    {
        var entity = interest.FindSceneEntity(scene, id);
        if (entity == null || interest.IsRetiredStoryEntity(entity)) return;
        if (scene.SceneId == "map01_lv006" && id == Triangel)
            await ClearTriangelSummonsAsync(stream, interest, ct);
        bool wasVisible = interest.IsEntityVisible(id);
        if (!interest.ResetSceneEntity(scene, id)) return;
        // Native reset50 destroys an existing actor, then respawns only enemies
        // and interactives. An absent actor, or NPC, needs a normal enter packet.
        await SendPacketAsync(stream, CmdId.ScSceneResetEntity, sequence,
            new ScSceneResetEntity { SceneName = scene.SceneId, Id = id }, ct);
        if (!wasVisible || entity is LvNpc)
        {
            interest.ForgetStreamedEntity(id);
            var enter = interest.RevealEntities(scene, [id]);
            interest.RecordNpcVisibilityDecision(scene, [id], true, "reset-entity", enter: enter);
            if (enter != null)
                await SendEntityEnterAsync(stream, interest, enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
        }
    }

    private async Task SendEntityEnterAsync(Stream stream, SceneInterestManager interest,
        ScObjectEnterView enter, ulong sequence, CancellationToken ct, bool syncNpcTransforms = true)
    {
        DoorStateSync.ProjectSpawn(CreateContext(stream, interest, ct), _levelData.GetScene(enter.SceneName), enter);
        IEnumerable<ScObjectEnterView> packets = interest.StreamsWholeScene
            ? SceneStreamingExperiment.SplitEnterView(enter) : [enter];
        ulong? packetSequence = sequence;
        foreach (var packet in packets)
        {
            await SendPacketAsync(stream, CmdId.ScObjectEnterView, packetSequence ?? Interlocked.Increment(ref _serverNotifySeqId), packet, ct);
            packetSequence = null;
            if (syncNpcTransforms)
            {
                var moves = interest.GetStreamedNpcTransformMoves(packet.Detail?.NpcList.Select(n => n.CommonInfo!.Id) ?? []);
                if (moves.Count > 0)
                    await SendPacketAsync(stream, CmdId.ScMoveObjectMove, Interlocked.Increment(ref _serverNotifySeqId),
                        new ScMoveObjectMove { MoveInfo = moves, ServerNotify = true }, ct);
            }
        }
    }
}
