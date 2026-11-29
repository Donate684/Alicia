using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class MovementAuthorityTests
{
    [Fact]
    public async Task ClientMonsterMovement_IsAcknowledgedWithoutAuthoritativeTransformReapplication()
    {
        using var server = new GameServer();
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), new(250, 33, 133), new());
        interest.InitializeScene(scene, scene.SceneId, interest.CurrentSceneId, interest.Position, interest.Rotation, resetDead: false);
        Assert.True(interest.IsEntityVisible(570));
        var request = new CsMoveObjectMove { MoveInfo = [new() { ObjId = 570,
            MotionInfo = new() { Position = new(200, 30, 145), Rotation = new(0, 45, 0), State = 3 } }] };
        for (int repeat = 0; repeat < 3; repeat++)
        {
            using var input = new MemoryStream(); Serializer.Serialize(input, request);
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleMoveObjectMoveAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(server, [output, input.ToArray(), new CsHead { UpSeqId = 77 }, interest, CancellationToken.None])!;
            var bytes = output.ToArray();
            int h = bytes[0], b = bytes[1] | bytes[2] << 8;
            Assert.Equal(3 + h + b, bytes.Length); // No spawn/leave/reset packet.
            var head = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, 3, h));
            Assert.Equal((int)CmdId.ScMoveObjectMove, head.MsgId);
            Assert.Equal(77UL, head.UpSeqId);
            var reply = Serializer.Deserialize<ScMoveObjectMove>(new MemoryStream(bytes, 3 + h, b));
            Assert.False(reply.ServerNotify); // Native handler returns before applying transforms.
            Assert.Equal(570UL, Assert.Single(reply.MoveInfo).ObjId);
            Assert.True(interest.IsEntityVisible(570));
            Assert.False(interest.IsEntityDead(570));
        }
        // Authored AOI data is immutable, and actual death still blocks re-entry.
        Assert.Equal(182.24f, scene.EnemiesById[570].Position.X, 2);
        interest.MarkEntityKilled(570);
        interest.UpdatePosition(scene, new(500, 33, 133), null);
        var enter = interest.UpdatePosition(scene, new(250, 33, 133), null).EnterView;
        Assert.DoesNotContain(enter?.Detail?.MonsterList ?? [], monster => monster.CommonInfo!.Id == 570);
    }
}
