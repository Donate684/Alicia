using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData("mission_mai_e1m4_q#12", true)]
    [InlineData("mission_mai_e1m4_q#13", true)]
    [InlineData("mission_mai_e1m4_q#15", false)]
    public async Task WesternExitBarrier_RestoresOnlyAfterItsStoryGate(string questId, bool expectedEnabled)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        { SceneName = "map01_lv001", PosX = 169, PosY = 114, PosZ = 388 });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4", questId));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        for (ulong seq = 2; seq <= 4; seq += 2)
        {
            await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, seq,
                new CsSceneLoadFinish { SceneName = "map01_lv001" });
            await SendFrameAsync(_stream, CmdId.CsPing, seq + 1, new CsPing());
            var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
            var self = Deserialize<ScSelfSceneInfo>(Assert.Single(frames,
                f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
            var objects = self.Detail!.InteractiveList.Concat(frames
                .Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.InteractiveList));
            var barrier = Assert.Single(objects,
                i => i.CommonInfo!.Id == 70793);
            Assert.Equal(expectedEnabled, barrier.Properties["is_enabled"].ValueBoolList[0]);
        }
        if (questId == "mission_mai_e1m4_q#13")
        {
            await SendFrameAsync(_stream, CmdId.CsFinishDialog, 6,
                new CsFinishDialog { DialogId = "dlg_e1m4q13", TrunkIdList = ["dlg_e1m4q13_001"] });
            await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
            var changed = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
            Assert.Contains(changed.Where(f => f.Head.MsgId == (int)CmdId.ScSceneUpdateInteractiveProperty)
                .Select(f => Deserialize<ScSceneUpdateInteractiveProperty>(f.Body)),
                p => p.Id == 70793 && !p.Properties["is_enabled"].ValueBoolList[0]);
            expectedEnabled = false;
        }
        if (!expectedEnabled)
        {
            var saved = PlayerSaveManager.LoadWorld(_testUid, out _);
            Assert.False(saved.InteractivePropertiesByScene["map01_lv001"][70793]["is_enabled"].ValueBoolList[0]);
        }
    }
}
