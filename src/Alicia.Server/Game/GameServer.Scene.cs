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
    private const float InitialSpawnRadius = 80.0f;

    private async Task HandleSceneLoadFinishAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLoadFinish>(bodyMs);
        OnLog?.Invoke("SUCCESS", "Scene", $"Client scene load finish: '{req.SceneName}'");

        var spawnPos = new Vector(469.0f, 107.11f, 217.83f);
        var spawnRot = new Vector(0.0f, 60.0f, 0.0f);

        var sceneData = _levelData.GetScene(req.SceneName);
        var monsters = sceneData != null ? BuildNearbyMonsters(sceneData, spawnPos, InitialSpawnRadius) : [];
        var interactives = sceneData != null ? BuildNearbyInteractives(sceneData, spawnPos, InitialSpawnRadius) : [];

        // 1. Push ScObjectEnterView with 4 active character entities + nearby world entities
        var enterView = new ScObjectEnterView
        {
            SceneName = req.SceneName,
            SceneId = 21,
            Detail = new SceneObjectDetailContainer
            {
                CharList = CreateDefaultSceneCharacters(spawnPos, spawnRot),
                MonsterList = monsters,
                InteractiveList = interactives
            },
            HasExtraObject = false
        };
        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScObjectEnterView, seq, enterView, ct);

        // 2. Push character status & attributes for all 4 squad operators
        for (ulong id = 1; id <= 4; id++)
        {
            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSyncAttr, seq, new ScSyncAttr
            {
                ObjId = id,
                AttrList = CreateDefaultAttributes()
            }, ct);

            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = 0.0f }
            }, ct);
        }

        // 3. Reply to CsSceneLoadFinish with ScSelfSceneInfo carrying the request's UpSeqId
        var selfScene = new ScSelfSceneInfo
        {
            SceneName = req.SceneName,
            SceneId = 21,
            Detail = new SceneObjectDetailContainer
            {
                CharList = CreateDefaultSceneCharacters(spawnPos, spawnRot)
            },
            LastCampId = 0,
            UnlockArea = [req.SceneName],
            SelfInfoReason = 0,
            Empty = new SceneImplEmpty(),
            RevivalMode = 0
        };
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, head.UpSeqId, selfScene, ct);

        OnLog?.Invoke("SUCCESS", "Scene", $"World spawned into '{req.SceneName}' at ({spawnPos.X:F1}, {spawnPos.Y:F1}, {spawnPos.Z:F1}) with 4 operators, {monsters.Count} enemies, {interactives.Count} interactives.");
    }

    private static List<SceneMonster> BuildNearbyMonsters(SceneData scene, Vector center, float radius)
    {
        float radiusSq = radius * radius;
        var list = new List<SceneMonster>();

        foreach (var enemy in scene.Enemies)
        {
            if (DistanceSq(enemy.Position, center) > radiusSq)
                continue;

            list.Add(new SceneMonster
            {
                CommonInfo = new SceneObjectCommonInfo
                {
                    Id = enemy.LevelLogicId,
                    TemplateId = enemy.EntityDataIdKey,
                    Position = new Vector(enemy.Position.X, enemy.Position.Y, enemy.Position.Z),
                    Rotation = new Vector(enemy.Rotation.X, enemy.Rotation.Y, enemy.Rotation.Z),
                    Type = enemy.EntityType
                }
            });
        }

        return list;
    }

    private static List<SceneInteractive> BuildNearbyInteractives(SceneData scene, Vector center, float radius)
    {
        float radiusSq = radius * radius;
        var list = new List<SceneInteractive>();

        foreach (var item in scene.Interactives)
        {
            if (DistanceSq(item.Position, center) > radiusSq)
                continue;

            list.Add(new SceneInteractive
            {
                CommonInfo = new SceneObjectCommonInfo
                {
                    Id = item.LevelLogicId,
                    TemplateId = item.EntityDataIdKey,
                    Position = new Vector(item.Position.X, item.Position.Y, item.Position.Z),
                    Rotation = new Vector(item.Rotation.X, item.Rotation.Y, item.Rotation.Z),
                    Type = item.EntityType
                }
            });
        }

        return list;
    }

    private static float DistanceSq(LvVector3 a, Vector b)
    {
        float dx = a.X - b.X;
        float dy = a.Y - b.Y;
        float dz = a.Z - b.Z;
        return dx * dx + dy * dy + dz * dz;
    }

    private static List<AttrInfo> CreateDefaultAttributes() =>
    [
        new() { AttrType = 0, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 1, BasicValue = 1500.0, Value = 1500.0 },
        new() { AttrType = 2, BasicValue = 250.0, Value = 250.0 },
        new() { AttrType = 3, BasicValue = 120.0, Value = 120.0 },
        new() { AttrType = 4, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 5, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 6, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 7, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 8, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 9, BasicValue = 0.05, Value = 0.05 },
        new() { AttrType = 10, BasicValue = 1.5, Value = 1.5 },
        new() { AttrType = 11, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 12, BasicValue = 2.0, Value = 2.0 },
        new() { AttrType = 13, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 14, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 15, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 24, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 26, BasicValue = 100.0, Value = 100.0 }
    ];

    private static List<SceneCharacter> CreateDefaultSceneCharacters(Vector spawnPos, Vector spawnRot) =>
    [
        CreateSceneCharacter(1, "chr_0013_aglina", spawnPos, spawnRot),
        CreateSceneCharacter(2, "chr_0004_pelica", spawnPos, spawnRot),
        CreateSceneCharacter(3, "chr_0005_chen", spawnPos, spawnRot),
        CreateSceneCharacter(4, "chr_0006_wolfgd", spawnPos, spawnRot)
    ];

    private static SceneCharacter CreateSceneCharacter(ulong id, string templateId, Vector pos, Vector rot) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = id,
            TemplateId = templateId,
            Position = new Vector(pos.X, pos.Y, pos.Z),
            Rotation = new Vector(rot.X, rot.Y, rot.Z),
            Type = 8
        },
        Level = 1,
        Name = "Player"
    };
}
