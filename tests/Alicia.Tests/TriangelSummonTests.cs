using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class TriangelSummonTests
{
    [Fact]
    public async Task NativeSummonRequestsPublishTemporaryMonstersAndCleanUpOnBossDeath()
    {
        using var context = new AnchorCoreStartupTests.Context();
        const string quest = "mission_mai_e2m8_q#2";
        context.Enter(quest);
        context.Player.RevealEntities(context.Scene, [30311]);
        var request = new GameServer.TriangelSpawnRequest
        {
            Template = "eny_0025_agrange_agtrinit", OwnerId = 30311,
            Position = new(492.542f, 30.161f, 702.449f), Rotation = new(0, 138.845f, 0), Level = 50
        };
        var first = await context.Dispatch(CmdId.CsSceneSpawnMonster, request);
        var archer = Spawned(first);
        Assert.Equal(request.Template, archer.CommonInfo!.TemplateId);
        Assert.Equal(request.Level, archer.Level);
        Assert.NotEqual(request.OwnerId, archer.CommonInfo.Id);
        request.Template = "eny_0021_agmelee_agtrinit";
        var second = await context.Dispatch(CmdId.CsSceneSpawnMonster, request);
        var melee = Spawned(second);
        Assert.NotEqual(archer.CommonInfo.Id, melee.CommonInfo!.Id);
        Assert.True(context.Player.IsEntityVisible(melee.CommonInfo.Id));
        request.OwnerId = 30310;
        Assert.Empty(await context.Dispatch(CmdId.CsSceneSpawnMonster, request));

        var kill = new CsSceneKillMonster { Id = archer.CommonInfo.Id };
        await context.Dispatch(CmdId.CsSceneKillMonster, kill);
        Assert.Empty(await context.Dispatch(CmdId.CsSceneKillMonster, kill));
        Assert.DoesNotContain(kill.Id, context.Player.ExportWorldSave().DeadEntities);
        Assert.True(context.Player.Missions.IsQuestProcessing(quest));
        var finish = await context.Dispatch(CmdId.CsSceneKillMonster, new CsSceneKillMonster { Id = 30311 });
        Assert.Contains(finish, frame => frame.Head.MsgId == (int)CmdId.ScSceneDestroyEntity &&
            Read<ScSceneDestroyEntity>(frame.Body).Id == melee.CommonInfo.Id);
        Assert.False(context.Player.IsEntityVisible(melee.CommonInfo.Id));
    }

    private static SceneMonster Spawned(List<(CsHead Head, byte[] Body)> frames) =>
        Assert.Single(Read<ScObjectEnterView>(Assert.Single(frames,
            frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView).Body).Detail!.MonsterList);

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
}
