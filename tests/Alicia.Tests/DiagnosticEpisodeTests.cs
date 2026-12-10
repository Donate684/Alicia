using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task PlayerServerProcessesPacketsAndWorldDayWithoutRecording()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 169, PosY = 114, PosZ = 388,
            OwnedChars = ["chr_0003_endmin"], TeamChars = ["chr_0003_endmin"]
        });
        using var server = new GameServer(diagnosticsEnabled: false);
        int port = GetFreeTcpPort();
        server.Start(port);
        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, port);
        using var stream = client.GetStream();
        await SendFrameAsync(stream, CmdId.CsLogin, 1, new CsLogin { Uid = _testUid, Token = "test" });
        await ReadFramesUntilAsync(stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(8));
        await SendFrameAsync(stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(stream, CmdId.ScPing, TimeSpan.FromSeconds(8));

        Assert.Contains("unavailable", await server.ExecuteGmCommandAsync("diag start"));
        Assert.Contains("unavailable", await server.ExecuteGmCommandAsync("dump"));
        Assert.Contains("Новый день сохранён", await server.ExecuteGmCommandAsync($"newday {Guid.NewGuid():D}"));
        Assert.Equal(1, PlayerSaveManager.LoadWorld(_testUid, out _).ManualWorldDays);

        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
        Assert.Equal(0, Assert.Single(sessions.Values).Interest.Recorder.StepCount);
    }

    [Fact]
    public void SlowAutomaticCaptureRetainsReplayAndExplicitCaptureStillWorks()
    {
        var player = new SceneInterestManager();
        player.UpdateInteractiveProperties(1, new Dictionary<string, DynamicParameter>
        {
            ["largeProperty"] = new() { ValueType = 7, RealType = 7, ValueStringList = [new string('a', 2 * 1024 * 1024)] }
        });
        var recorder = player.Recorder;
        var step = new DiagnosticStep { CommandId = (int)CmdId.CsFlushSync };
        Assert.True(recorder.Begin(player, step));
        recorder.End(player, step);
        Assert.False(recorder.PauseExpensiveAutomaticCapture(TimeSpan.FromMilliseconds(399)));
        Assert.True(recorder.PauseExpensiveAutomaticCapture(TimeSpan.FromMilliseconds(400)));
        Assert.False(recorder.Begin(player, new DiagnosticStep()));
        var episode = recorder.Snapshot(new DiagnosticManifest());
        Assert.Single(Assert.Single(episode.Segments).Steps);
        Assert.NotNull(episode.Final);
        Assert.Contains(episode.Manifest.Limitations, x => x.Contains("capture paused"));

        recorder.Start();
        Assert.True(recorder.Begin(player, new DiagnosticStep()));
        Assert.False(recorder.PauseExpensiveAutomaticCapture(TimeSpan.FromSeconds(1)));
    }

    [Theory]
    [InlineData("dialog")]
    [InlineData("scene-travel")]
    public async Task DiagnosticEpisode_ReplaysDialogAndSceneHandshake(string kind)
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 169, PosY = 114, PosZ = 388,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4", kind == "dialog" ? "mission_mai_e1m4_q#13" : "mission_mai_e1m4_q#15"));
        int port = GetFreeTcpPort(); _server.Start(port);
        _client = new TcpClient(); await _client.ConnectAsync(IPAddress.Loopback, port); _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1, new CsLogin { Uid = _testUid, Token = "test" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(8));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(8));
        await _server.ExecuteGmCommandAsync("diag start");
        if (kind == "dialog")
            await SendFrameAsync(_stream, CmdId.CsFinishDialog, 4,
                new CsFinishDialog { DialogId = "dlg_e1m4q13", TrunkIdList = ["dlg_e1m4q13_001"] });
        else
        {
            await SendFrameAsync(_stream, CmdId.CsSceneTeleport, 4, new CsSceneTeleport
            { SceneName = "map01_lv002", Position = new(410.33f,28.46908f,5.94f), Rotation = new(0,288.57852f,0), TeleportReason = 1 });
            await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(8));
            await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 5, new CsSceneLoadFinish { SceneName = "map01_lv002" });
        }
        await SendFrameAsync(_stream, CmdId.CsPing, 6, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(8));
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(_server)!;
        var interest = Assert.Single(sessions.Values).Interest;
        DiagnosticRecording recording;
        await interest.CommandGate.WaitAsync();
        try
        {
            recording = interest.Recorder.Snapshot(_server.BuildDiagnosticManifest(_testUid));
            recording.Final = interest.CaptureDiagnosticCheckpoint();
        }
        finally { interest.CommandGate.Release(); }
        using var replay = new GameServer(); var result = await replay.ReplayAsync(recording);
        Assert.True(result.Matches, string.Join("\n", result.Issues));
        if (kind == "dialog")
            Assert.False(result.FinalState!.World.InteractivePropertiesByScene["map01_lv001"][70793]["is_enabled"].ValueBoolList[0]);
        else
        {
            Assert.Equal("map01_lv002", result.FinalState!.World.SceneName);
            Assert.Equal(410.33f, result.FinalState.World.PosX);
            Assert.Contains(result.Actual.SelectMany(s => s.OutgoingFramesBase64), f => ReferenceTrace.Decode(f).Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        }
        string? fixtures = Environment.GetEnvironmentVariable("ALICIA_DIAGNOSTIC_FIXTURES");
        if (!string.IsNullOrEmpty(fixtures))
        {
            Directory.CreateDirectory(fixtures); string path = Path.Combine(fixtures, kind + ".recording.zip");
            DiagnosticBundle.Write(path, recording, "{}");
            File.WriteAllText(Path.Combine(fixtures, kind + ".scenario.json"), DiagnosticJson.Serialize(
                DiagnosticScenario.FromRecording(path, recording, "Synthetic TCP: " + kind + " server behavior (not original-client correctness)")));
        }
    }
}
