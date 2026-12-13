using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task GmTeleport_RejectsUnregisteredSceneWithoutChangingPlayerState()
    {
        const string home = "map01_lv001";
        const string unregistered = "map01_fc001";
        IServerTransport transport = _server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var player = new SceneInterestManager();
        player.LoadSaves(_testUid, new() { SceneName = home, PosX = 564.48f, PosY = 106.03f, PosZ = 88.87f },
            new(), new(), new(), transport.Tables);
        var before = player.Position;
        ulong beforeId = player.CurrentSceneId;
        using var output = new MemoryStream();
        var command = typeof(GameServer).GetMethod("ExecuteSessionGmCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        string result = await (Task<string>)command.Invoke(_server,
            [output, player, "teleport-test", $"tp {unregistered} 19.86 -0.06 60.84", CancellationToken.None])!;

        Assert.Contains("no registered client scene ID", result);
        Assert.Equal(home, player.CurrentScene);
        Assert.Equal(beforeId, player.CurrentSceneId);
        Assert.Equal((before.X, before.Y, before.Z), (player.Position.X, player.Position.Y, player.Position.Z));
        Assert.Equal(0, output.Length);

        string next = await (Task<string>)command.Invoke(_server,
            [output, player, "teleport-test", "tp map01_lv002 264 26 3", CancellationToken.None])!;
        Assert.StartsWith("Teleported player", next);
        Assert.Equal("map01_lv002", player.CurrentScene);
        Assert.Equal(transport.Tables.GetSceneId("map01_lv002"), player.CurrentSceneId);
        Assert.True(output.Length > 0);
    }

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

    [Fact]
    public async Task Repatriation_StoresSafePoint_AndTeleportsBackWithoutUnhandledWarning()
    {
        var logs = new List<string>();
        _server.OnLog += (level, cat, msg) => logs.Add($"[{level}] [{cat}] {msg}");
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv005", PosX = 550.0f, PosY = 87.0f, PosZ = 481.0f,
            LastCampId = 50001, CheckpointScene = "map01_lv005", CheckpointX = 500.0f, CheckpointY = 80.0f, CheckpointZ = 450.0f,
            OwnedChars = ["chr_0003_endmin"], TeamChars = ["chr_0003_endmin"]
        });

        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv005" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));

        await SendFrameAsync(_stream, CmdId.CsSceneSetRepatriatePoint, 4,
            new TestRepatriatePoint { Position = new(550.78f, 87.667f, 481.923f), PointType = 2 });
        await SendFrameAsync(_stream, CmdId.CsSceneRepatriate, 5, new TestRepatriate { UseCheckPoint = false });
        await SendFrameAsync(_stream, CmdId.CsPing, 6, new CsPing());
        var repFrames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var repTeleport = Deserialize<ScSceneTeleport>(
            Assert.Single(repFrames, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport && f.Head.UpSeqId == 5).Body);
        Assert.Equal("map01_lv005", repTeleport.SceneName);
        Assert.Equal(550.78f, repTeleport.Position!.X, 2);
        Assert.Equal(87.667f, repTeleport.Position.Y, 2);
        Assert.Equal(481.923f, repTeleport.Position.Z, 2);

        await SendFrameAsync(_stream, CmdId.CsSceneRepatriate, 7, new TestRepatriate { UseCheckPoint = true });
        await SendFrameAsync(_stream, CmdId.CsPing, 8, new CsPing());
        var cpFrames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var cpTeleport = Deserialize<ScSceneTeleport>(
            Assert.Single(cpFrames, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport && f.Head.UpSeqId == 7).Body);
        Assert.Equal(500.0f, cpTeleport.Position!.X, 2);
        Assert.DoesNotContain(logs, line => line.Contains("[UNHANDLED] CsSceneSetRepatriatePoint", StringComparison.Ordinal));

        await SendFrameAsync(_stream, CmdId.CsSceneSetCheckPoint, 9, new TestSetCheckPoint { Position = new(565.4f, 106.03f, 187.45f) });
        await SendFrameAsync(_stream, CmdId.CsSceneRepatriate, 10, new TestRepatriate { UseCheckPoint = true });
        await SendFrameAsync(_stream, CmdId.CsPing, 11, new CsPing());
        var cp2Frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var cp2Teleport = Deserialize<ScSceneTeleport>(
            Assert.Single(cp2Frames, f => f.Head.MsgId == (int)CmdId.ScSceneTeleport && f.Head.UpSeqId == 10).Body);
        Assert.Equal(565.4f, cp2Teleport.Position!.X, 2);
        Assert.Equal(106.03f, cp2Teleport.Position.Y, 2);
        Assert.Equal(187.45f, cp2Teleport.Position.Z, 2);
        Assert.DoesNotContain(logs, line => line.Contains("[UNHANDLED] CsSceneSetCheckPoint", StringComparison.Ordinal));

        await SendFrameAsync(_stream, CmdId.CsSceneQueryEntityExist, 12, new TestQueryEntityExist { SceneName = "map01_lv005", Id = 999999 });
        await SendFrameAsync(_stream, CmdId.CsPing, 13, new CsPing());
        var existFrames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        var existResp = Deserialize<TestQueryEntityExistResp>(
            Assert.Single(existFrames, f => f.Head.MsgId == (int)CmdId.ScSceneQueryEntityExist && f.Head.UpSeqId == 12).Body);
        Assert.Equal("map01_lv005", existResp.SceneName);
        Assert.Equal(999999UL, existResp.Id);
        Assert.False(existResp.Exist);
        Assert.DoesNotContain(logs, line => line.Contains("[UNHANDLED] CsSceneQueryEntityExist", StringComparison.Ordinal));
    }

    [ProtoBuf.ProtoContract]
    private sealed class TestQueryEntityExist
    {
        [ProtoBuf.ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
        [ProtoBuf.ProtoMember(2)] public ulong Id { get; set; }
    }

    [ProtoBuf.ProtoContract]
    private sealed class TestQueryEntityExistResp
    {
        [ProtoBuf.ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
        [ProtoBuf.ProtoMember(2)] public ulong Id { get; set; }
        [ProtoBuf.ProtoMember(3)] public bool Exist { get; set; }
    }

    [ProtoBuf.ProtoContract]
    private sealed class TestSetCheckPoint
    {
        [ProtoBuf.ProtoMember(1)] public Vector? Position { get; set; }
    }

    [ProtoBuf.ProtoContract]
    private sealed class TestRepatriatePoint
    {
        [ProtoBuf.ProtoMember(1)] public Vector? Position { get; set; }
        [ProtoBuf.ProtoMember(2)] public int PointType { get; set; }
    }

    [ProtoBuf.ProtoContract]
    private sealed class TestRepatriate
    {
        [ProtoBuf.ProtoMember(1)] public bool UseCheckPoint { get; set; }
    }
}
