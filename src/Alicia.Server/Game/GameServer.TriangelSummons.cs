using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private const ulong Triangel = 30311;

    // CS_SCENE_SPAWN_MONSTER in proto_reference.rs. This handler accepts the
    // template form used by Triangel's native summon skills.
    [ProtoContract]
    internal sealed class TriangelSpawnRequest
    {
        [ProtoMember(1)] public int SpawnType { get; set; }
        [ProtoMember(2)] public string Template { get; set; } = "";
        [ProtoMember(3)] public ulong BaseId { get; set; }
        [ProtoMember(4)] public Vector? Position { get; set; }
        [ProtoMember(5)] public Vector? Rotation { get; set; }
        [ProtoMember(6)] public int Level { get; set; }
        [ProtoMember(7)] public int SourceScriptId { get; set; }
        [ProtoMember(8)] public ulong OwnerId { get; set; }
    }

    private async Task HandleTriangelSpawnAsync(Stream stream, byte[] body, SceneInterestManager player,
        CancellationToken ct)
    {
        using var input = new MemoryStream(body);
        var request = Serializer.Deserialize<TriangelSpawnRequest>(input);
        if (player.CurrentScene != "map01_lv006" || player.PendingTeleportOnSceneLoad ||
            request.SpawnType != 0 || request.BaseId != 0 || request.SourceScriptId != 0 || request.OwnerId != Triangel ||
            request.Template is not ("eny_0021_agmelee_agtrinit" or "eny_0025_agrange_agtrinit") ||
            !player.Missions.IsQuestProcessing("mission_mai_e2m8_q#2") ||
            !player.IsEntityVisible(Triangel) || player.IsEntityDead(Triangel) ||
            _levelData.GetScene(player.CurrentScene) is not { } scene ||
            !scene.EnemiesById.TryGetValue(Triangel, out var boss) || boss.EntityDataIdKey != "eny_0045_agtrinit" ||
            !scene.InteractivesById.TryGetValue(30616, out var arena) || arena.BelongLevelScriptId != 30011 ||
            request.Level != boss.Level || request.Position is not { } position || !IsFinite(position) ||
            request.Rotation is not { } rotation || !IsFinite(rotation) ||
            !SceneTriggerGeometry.Contains(arena, position) ||
            !player.Visibility.TrySpawnEncounterMonster(scene, position, out ulong id)) return;

        await SendEntityEnterAsync(stream, player, new ScObjectEnterView
        {
            SceneName = scene.SceneId,
            SceneId = player.CurrentSceneId,
            Detail = new()
            {
                MonsterList = [new()
                {
                    CommonInfo = new() { Id = id, Type = 16, TemplateId = request.Template, Position = position, Rotation = rotation },
                    Level = boss.Level
                }]
            }
        }, Interlocked.Increment(ref _serverNotifySeqId), ct);
    }

    private async Task ClearTriangelSummonsAsync(Stream stream, SceneInterestManager player, CancellationToken ct)
    {
        foreach (ulong id in player.Visibility.RemoveEncounterMonsters())
            await PublishEncounterMonsterRemovalAsync(stream, player, id, reason: 0, ct);
    }

    private Task PublishEncounterMonsterRemovalAsync(Stream stream, SceneInterestManager player, ulong id, int reason,
        CancellationToken ct) => SendPacketAsync(stream, CmdId.ScSceneDestroyEntity,
            Interlocked.Increment(ref _serverNotifySeqId), new ScSceneDestroyEntity
            {
                SceneName = player.CurrentScene, Id = id, Reason = reason
            }, ct);
}
