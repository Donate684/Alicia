using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData("map01_lv002")]
    [InlineData(SceneStreamingExperiment.AllScenes)]
    public async Task WholeSceneExperiment_StreamsDistantActorsAndKeepsOldQuestAreasHidden(string setting)
    {
        const string map = "map01_lv002";
        const string mission = "mission_mai_e1m7";
        File.WriteAllText(Path.Combine(_saveRoot.FullName, SceneStreamingExperiment.SettingsFile), setting);
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = map, PosX = 207.045f, PosY = 30.239f, PosZ = 122.317f,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica"]
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At(mission, mission + "_q3"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(10));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = map });
        var frames = await ReadFramesUntilAsync(_stream, CmdId.ScSelfSceneInfo, TimeSpan.FromSeconds(10));
        Assert.Equal(2UL, frames[^1].Head.UpSeqId);
        var enters = frames.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .Select(frame => Deserialize<ScObjectEnterView>(frame.Body).Detail!).ToArray();
        ulong[] circuit = [72, 81, 359, 369, 1025, 1058, 1061, 1086, 1098];
        Assert.Equal(circuit, enters[0].InteractiveList.Select(actor => actor.OriginId).Order());
        Assert.NotEmpty(enters[0].CharList);
        var ids = enters.SelectMany(enter => enter.InteractiveList).Select(actor => actor.OriginId).ToArray();
        Assert.Equal(ids.Length, ids.Distinct().Count());
        Assert.Contains(1133UL, ids);
        Assert.Contains(30027UL, ids);
        Assert.DoesNotContain(20004UL, ids);
        Assert.DoesNotContain(20005UL, ids);
    }
}

public sealed class WholeSceneStreamingTests
{
    [Fact]
    public void AllScenes_EncodeInitialActorsFromEveryLoadedMap()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        Assert.NotEmpty(levels.Scenes);
        var player = new SceneInterestManager { FullStreamingScene = SceneStreamingExperiment.AllScenes };
        foreach (var (name, scene) in levels.Scenes)
        {
            var actors = player.InitializeScene(scene, name, tables.GetSceneId(name), new Vector(), new Vector());
            Assert.True(player.StreamsWholeScene, name);
            var packet = new ScObjectEnterView
            {
                SceneName = name, SceneId = player.CurrentSceneId,
                Detail = new() { MonsterList = actors.Monsters, InteractiveList = actors.Interactives, NpcList = actors.Npcs }
            };
            foreach (var part in SceneStreamingExperiment.SplitEnterView(packet))
                Assert.NotEmpty(FrameCodec.Encode(CmdId.ScObjectEnterView, 1, part));
        }
    }

    [Fact]
    public void EnterViewSplitter_PreservesObjectsAcrossLegalFrames()
    {
        var packet = new ScObjectEnterView { SceneName = "map01_lv002", SceneId = 2, Detail = new() };
        packet.Detail.NpcList.Add(new() { CommonInfo = new() { Id = 17 } });
        for (ulong id = 1; id <= 1400; id++)
            packet.Detail.InteractiveList.Add(new() { OriginId = id,
                CommonInfo = new() { Id = id, TemplateId = "long_template_" + new string('z', 85) } });

        var parts = SceneStreamingExperiment.SplitEnterView(packet).ToArray();
        Assert.True(parts.Length > 1);
        foreach (var part in parts)
        {
            var frame = FrameCodec.Encode(CmdId.ScObjectEnterView, 2, part);
            Assert.True(FrameCodec.TryDecode(frame, out _, out var body, out int consumed));
            Assert.Equal(frame.Length, consumed);
            Assert.InRange(body.Length, 1, ushort.MaxValue);
        }
        Assert.Equal(packet.Detail.InteractiveList.Select(actor => actor.OriginId),
            parts.SelectMany(part => part.Detail!.InteractiveList).Select(actor => actor.OriginId));
        Assert.Equal(17UL, Assert.Single(parts.SelectMany(part => part.Detail!.NpcList)).CommonInfo!.Id);
    }
}
