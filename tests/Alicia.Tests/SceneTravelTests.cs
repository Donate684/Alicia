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
    public async Task WesternExit_UsesSceneHandshake_ThenAdvancesMapQuest_AndCanReturn()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 157, PosY = 119, PosZ = 404,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#15"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));

        await SendFrameAsync(_stream, CmdId.CsSceneTeleport, 4, new CsSceneTeleport
        {
            SceneName = "map01_lv002", Position = new(410.33f, 28.46908f, 5.94f),
            Rotation = new(0, 288.57852f, 0), TeleportReason = 1
        });
        var travel = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var ack = Assert.Single(travel, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport);
        Assert.Equal(4UL, ack.Head.UpSeqId);
        Assert.Equal(4, Deserialize<ScSceneTeleport>(ack.Body).ObjIdList.Count);
        var enter = Deserialize<ScEnterSceneNotify>(travel.Last().Body);
        Assert.Equal("map01_lv002", enter.SceneName);
        Assert.Equal(tables.GetSceneId("map01_lv002"), enter.SceneId);
        Assert.NotEqual(tables.GetSceneId("map01_lv001"), enter.SceneId);
        Assert.DoesNotContain(travel, f => f.Head.MsgId == (int)CmdId.ScObjectEnterView);
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#15" && q.QuestState == 2);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 5, new CsSceneLoadFinish { SceneName = "map01_lv002" });
        await SendFrameAsync(_stream, CmdId.CsPing, 6, new CsPing());
        var loaded = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var self = Deserialize<ScSelfSceneInfo>(Assert.Single(loaded, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo).Body);
        Assert.Equal(enter.SceneId, self.SceneId);
        Assert.Equal("map01_lv002", self.SceneName);
        Assert.Equal(3, self.Detail!.CharList.Count);
        Assert.DoesNotContain(self.Detail.CharList, character =>
            character.CommonInfo?.TemplateId == StoryCharacterRewardTests.Wulfgard);
        Assert.Contains(loaded.Where(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate)
            .Select(f => Deserialize<ScQuestStateUpdate>(f.Body)), q => q.QuestId == "mission_mai_e1m4_q#15" && q.QuestState == 3);
        Assert.Equal("map01_lv002", PlayerSaveManager.LoadWorld(_testUid, out _).SceneName);

        await SendFrameAsync(_stream, CmdId.CsSceneTeleport, 7, new CsSceneTeleport
        { SceneName = "map01_lv002", Position = new(405, 28, 10), TeleportReason = 1 });
        await SendFrameAsync(_stream, CmdId.CsPing, 8, new CsPing());
        var local = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(local, f => f.Head.MsgId == (int)CmdId.ScEnterSceneNotify);
        Assert.Contains(local, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport && f.Head.UpSeqId == 7);

        await SendFrameAsync(_stream, CmdId.CsSceneTeleport, 9, new CsSceneTeleport
        { SceneName = "map01_lv001", Position = new(169, 114, 388), TeleportReason = 1 });
        var back = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        Assert.Equal(tables.GetSceneId("map01_lv001"), Deserialize<ScEnterSceneNotify>(back.Last().Body).SceneId);
        Assert.False(PlayerSaveManager.LoadWorld(_testUid, out _)
            .InteractivePropertiesByScene["map01_lv001"][70793]["is_enabled"].ValueBoolList[0]);

        _server.Stop(); // Drains the automatic checkpoint writer.
        var slots = SaveBackupManager.ListBackups(_testUid);
        Assert.Contains(slots, slot => slot.Kind == BackupSlotKind.Auto && slot.SceneHint == "map01_lv001" &&
            slot.Note.Contains("map01_lv002", StringComparison.Ordinal));
        Assert.Contains(slots, slot => slot.Kind == BackupSlotKind.Auto && slot.SceneHint == "map01_lv002" &&
            slot.Note.Contains("map01_lv001", StringComparison.Ordinal));
    }
}
