using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task UnlimitedSanity_LoginAndRecoveryUseDungeonProtocol_WithoutConsumingSyrup()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var full = Deserialize<ScSyncFullDungeonStatus>(Assert.Single(login,
            f => f.Head.MsgId == (int)CmdId.ScSyncFullDungeonStatus).Body);
        Assert.Equal(160U, full.CurStamina);
        Assert.Equal(160U, full.MaxStamina);
        Assert.Equal(0, full.NextRecoverTime);
        Assert.Empty(full.PassedDungeonIds); // A stamina sync must not mark Rifts passed.
        Assert.DoesNotContain(Deserialize<ScSyncWallet>(Assert.Single(login,
            f => f.Head.MsgId == (int)CmdId.ScSyncWallet).Body).MoneyList, m => m.Id == "item_ap");
        for (ulong sequence = 2; sequence <= 3; sequence++)
        {
            await SendFrameAsync(_stream, CmdId.CsDungeonRecoverAp, sequence,
                new CsDungeonRecoverAp { CostCount = ulong.MaxValue });
            var frames = await ReadFramesUntilAsync(_stream, CmdId.ScSyncStamina, TimeSpan.FromSeconds(5));
            var frame = Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScSyncStamina);
            Assert.Equal(sequence, frame.Head.UpSeqId);
            var sync = Deserialize<ScSyncStamina>(frame.Body);
            Assert.Equal(160U, sync.CurStamina);
            Assert.Equal(160U, sync.MaxStamina);
            Assert.Equal(0, sync.Delta);
            Assert.DoesNotContain(frames, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        }
    }

    [Fact]
    public async Task FirstHideout_RevealsTheActualSupplyChest_AndWaitsForOpeningIt()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var interest = Assert.Single(sessions.Values).Interest;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        interest.TransitionToScene("map01_lv001", 21, new Vector(210, 115, 314), new Vector());
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#4"), tables.Missions);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        var loaded = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var self = Deserialize<ScSelfSceneInfo>(Assert.Single(loaded, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        var actors = self.Detail!.InteractiveList.Concat(loaded.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList));
        Assert.Contains(actors, a => a.CommonInfo?.Id == 50050 && a.CommonInfo.TemplateId == "int_trchest_common_quest");
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#4"));
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 4,
            new CsSceneInteractiveEventTrigger { SceneName = "map01_lv001", Id = 50050, EventName = "open" });
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.False(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#4"));
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m4_q#5"));
        Assert.True(interest.TryGetInteractiveBool(50050, "is_collected", out bool collected) && collected);
    }
}
