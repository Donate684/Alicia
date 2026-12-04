using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task RecipePin_ReplacesClearsAndRestoresIndependentlyOfBuildingPin()
    {
        const string grinder = "grinder_crystal_powder";
        const string handwork = "handwork_plant_moss_powder_1";
        const string building = "power_pole_1";
        var (stream, _) = await LoginForPinsAsync();

        // Exact recipe-pin body from the Alpha client.
        await stream.WriteAsync(FrameCodec.EncodeRaw((int)CmdId.CsWikiPin, 11,
            Convert.FromHexString("080112166772696E6465725F6372797374616C5F706F77646572")));
        Assert.Equal(grinder, (await ReadPin(11)).PinMap[1]);
        Assert.Equal(grinder, PlayerSaveManager.LoadWorld(_testUid, out _).WikiPins![1]);

        var both = await SetPin(12, 2, building);
        Assert.Equal(grinder, both.PinMap[1]);
        Assert.Equal(building, both.PinMap[2]);
        Assert.DoesNotContain("ERROR:", SaveBackupManager.CreateBackup(_testUid, "pins"));

        Assert.Equal(handwork, (await SetPin(13, 1, handwork)).PinMap[1]);
        Assert.Equal(handwork, (await SetPin(14, 1, "unknown_recipe")).PinMap[1]);
        Assert.Equal(handwork, (await SetPin(15, 3, "unknown")).PinMap[1]);
        var cleared = await SetPin(16, 1, "");
        Assert.DoesNotContain(1, cleared.PinMap.Keys);
        Assert.Equal(building, cleared.PinMap[2]);
        Assert.DoesNotContain(1, PlayerSaveManager.LoadWorld(_testUid, out _).WikiPins!.Keys);

        Assert.DoesNotContain("ERROR:", await _server.RestoreBackupAndReloadAsync(_testUid, "pins"));
        var reload = await ReadFramesUntilAsync(stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var restored = Deserialize<ScSyncWikiPin>(Assert.Single(reload, f => f.Head.MsgId == (int)CmdId.ScSyncWikiPin).Body);
        Assert.Equal(grinder, restored.PinMap[1]);
        Assert.Equal(building, restored.PinMap[2]);
        await SetPin(17, 2, "");
        Assert.Empty((await SetPin(18, 1, "")).PinMap);

        async Task<ScSyncWikiPin> SetPin(ulong sequence, int type, string id)
        {
            await SendFrameAsync(stream, CmdId.CsWikiPin, sequence, new CsWikiPin { PinType = type, PinId = id });
            return await ReadPin(sequence);
        }

        async Task<ScSyncWikiPin> ReadPin(ulong sequence)
        {
            var frames = await ReadFramesUntilAsync(stream, CmdId.ScSyncWikiPin, TimeSpan.FromSeconds(5));
            Assert.Equal(sequence, frames[^1].Head.UpSeqId);
            return Deserialize<ScSyncWikiPin>(frames[^1].Body);
        }
    }

    [Fact]
    public async Task RecipePin_LoginSendsSavedPinBeforeSceneEntry()
    {
        var world = WorldSaveState.CreateNewStarter();
        world.WikiPins = new() { [1] = "grinder_crystal_powder" };
        PlayerSaveManager.SaveWorld(_testUid, world);
        var (_, frames) = await LoginForPinsAsync();
        var pins = Deserialize<ScSyncWikiPin>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSyncWikiPin).Body);
        Assert.Equal("grinder_crystal_powder", pins.PinMap[1]);
        Assert.DoesNotContain(2, pins.PinMap.Keys);
        Assert.Equal((int)CmdId.ScEnterSceneNotify, frames[^1].Head.MsgId);
    }

    private async Task<(NetworkStream Stream, List<(CsHead Head, byte[] Body)> Frames)> LoginForPinsAsync()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        return (_stream, await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5)));
    }
}
