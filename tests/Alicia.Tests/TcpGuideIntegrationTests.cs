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
    public async Task TreatmentCraftGuide_IsSentOnce_AndCompletionSurvivesReload()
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
        var session = Assert.Single(sessions.Values);
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(_server)!;
        session.Interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), new Vector(), new Vector());
        session.Interest.Missions.LoadFromSave(new MissionsSaveState
        {
            TrackMissionId = "mission_mai_e1m2",
            Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }],
            Quests = [new SavedQuest { QuestId = "mission_mai_e1m2_q#31", QuestState = 2 }]
        }, tables.Missions);

        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish());
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScAcceptGuideGroup, TimeSpan.FromSeconds(5));
        var guide = Deserialize<ScAcceptGuideGroup>(Assert.Single(frames,
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup).Body);
        Assert.Equal("guide_group_hdwork_medic", guide.GuideGroupId);

        // Ping is processed after scene load; all preceding notifications are included in this read.
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 3, new CsSceneLoadFinish());
        await SendFrameAsync(_stream, CmdId.CsPing, 4, new CsPing());
        var repeated = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(repeated, f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup);

        await SendFrameAsync(_stream, CmdId.CsCompleteGuideGroup, 5,
            new CsCompleteGuideGroup { GuideGroupId = guide.GuideGroupId });
        var finished = await ReadFramesUntilAsync(_stream, CmdId.ScCompleteGuideGroup, TimeSpan.FromSeconds(5));
        Assert.Equal(5UL, Assert.Single(finished, f => f.Head.MsgId == (int)CmdId.ScCompleteGuideGroup).Head.UpSeqId);
        var restored = new MissionManager();
        restored.LoadFromSave(session.Interest.Missions.ExportSave(), tables.Missions);
        Assert.DoesNotContain(guide.GuideGroupId,
            restored.GetRequiredGuideGroupIds(tables.Missions, tables.Guides, "map01_lv001"));
    }
}
