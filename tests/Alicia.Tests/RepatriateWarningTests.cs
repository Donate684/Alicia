using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class RepatriateWarningTests
{
    [Fact]
    public async Task Periodic114_WarnsOncePerSessionWithIncomingName_WithoutRepliesOrStateChanges()
    {
        using var server = new GameServer();var logs = new List<string>();
        server.OnLog += (_,_,message) => logs.Add(message);
        var player = new SceneInterestManager();string world = JsonSerializer.Serialize(player.ExportWorldSave());
        // Original114: position(message/tag1), point_type(int32/tag2).
        byte[] body = Convert.FromHexString("0A0F0DCDB51944154818BA421D4A339E431002");
        for(int i=0;i<20;i++) Assert.Empty(await Dispatch(server,player,114,body));
        string warning = Assert.Single(logs);
        Assert.Contains("CsSceneSetRepatriatePoint",warning);Assert.DoesNotContain("ScMissionFailed",warning);
        Assert.Contains("packet capture retained",warning);Assert.Equal(world,JsonSerializer.Serialize(player.ExportWorldSave()));
        Assert.Empty(await Dispatch(server,new SceneInterestManager(),114,body));Assert.Equal(2,logs.Count);
    }

    [Fact]
    public async Task OtherUnhandledCommands_KeepEveryWarning()
    {
        using var server = new GameServer();var logs = new List<string>();server.OnLog += (_,_,message)=>logs.Add(message);
        var player = new SceneInterestManager();
        for(int i=0;i<3;i++) Assert.Empty(await Dispatch(server,player,987654,[]));
        Assert.Equal(3,logs.Count);Assert.All(logs,message=>Assert.Contains("987654",message));
    }

    private static async Task<byte[]> Dispatch(GameServer server,SceneInterestManager interest,int command,byte[] body)
    {
        using var output = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync",BindingFlags.Instance|BindingFlags.NonPublic)!
            .Invoke(server,[output,command,body,new CsHead { UpSeqId=77 },"warning-test",interest,CancellationToken.None])!;
        return output.ToArray();
    }
}
