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
using ProtoBuf;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task Recording_ReplaysRealMovementAndTreeHarvest_WithoutTouchingPlayerSaves()
    {
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 215, PosY = 108, PosZ = 321,
            OwnedChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"],
            TeamChars = ["chr_0003_endmin", "chr_0004_pelica", "chr_0005_chen"]
        });
        PlayerSaveManager.SaveInventory(_testUid, new InventorySaveState
        { BagGrids = [new() { GridIndex = 0, Id = "item_originium_ore", Count = 5 }] });
        PlayerSaveManager.SaveMissions(_testUid, StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#11"));
        int port = GetFreeTcpPort(); _server.Start(port);
        _client = new TcpClient(); await _client.ConnectAsync(IPAddress.Loopback, port); _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1, new CsLogin { Uid = _testUid, Token = "secret-must-not-be-recorded" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(8));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(8));
        await _server.ExecuteGmCommandAsync("diag start");
        byte[] merged = [.. FrameCodec.Encode(CmdId.CsMoveObjectMove, 7, new CsMoveObjectMove
        { MoveInfo = [new() { ObjId = 9999, MotionInfo = new() { Position = new(0, 0, 0) } },
                      new() { ObjId = 1, MotionInfo = new() { Position = new(216,108,321) } }] }),
            .. FrameCodec.Encode(CmdId.CsPing, 8, new CsPing())];
        await SendFrameAsync(_stream, CmdId.CsMergeMsg, 9, new CsMergeMsg { Msg = merged });
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(8));
        await SendFrameAsync(_stream, CmdId.CsSceneInteractTree, 4,
            new CsSceneInteractTree { TreeTypeId = "picks_tundra_tree_3", IsBreaked = false, Position = new(215,108,321) });
        await SendFrameAsync(_stream, CmdId.CsSceneInteractTree, 5,
            new CsSceneInteractTree { TreeTypeId = "picks_tundra_tree_3", IsBreaked = true, Position = new(215,108,321) });
        await SendFrameAsync(_stream, CmdId.CsPing, 6, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(8));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var interest = Assert.Single(sessions.Values).Interest;
        string path = Path.Combine(Path.GetTempPath(), "alicia-recording-" + Guid.NewGuid().ToString("N") + ".zip");
        await interest.CommandGate.WaitAsync();
        try { _server.ExportDiagnosticBundle(interest, path); } finally { interest.CommandGate.Release(); }
        try
        {
            var recording = DiagnosticBundle.Read(path);
            Assert.Equal(5, recording.Segments.Sum(s => s.Steps.Count));
            Assert.Contains(recording.Segments.SelectMany(s => s.Steps), s => s.CommandId == (int)CmdId.CsMoveObjectMove);
            Assert.DoesNotContain(recording.Segments.SelectMany(s => s.Steps), s => s.CommandId == (int)CmdId.CsMergeMsg);
            Assert.DoesNotContain(recording.Segments.SelectMany(s => s.Steps), s => s.CommandId == (int)CmdId.CsLogin);
            // The live factory timer is a legitimate save writer. Wait for
            // disconnect persistence before attributing file changes to replay.
            _client.Close();
            using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8)))
                while (!sessions.IsEmpty)
                    await Task.Delay(20, timeout.Token);
            string saveDirectory = Alicia.Core.Server.SaveBackupManager.GetSaveDir(_testUid);
            var before = Directory.GetFiles(saveDirectory).ToDictionary(p => Path.GetFileName(p)!, p => DiagnosticJson.Hash(File.ReadAllBytes(p)));
            using var replay = new GameServer();
            var first = await replay.ReplayAsync(recording);
            Assert.True(first.Matches, string.Join("\n", first.Issues));
            Assert.Equal(5, first.ExecutedSteps);
            Assert.Equal(216, first.FinalState!.World.PosX);
            Assert.DoesNotContain(first.FinalState.Inventory.BagGrids, g => g.Id == "item_plant_tundra_wood");
            var wood = Assert.Single(Assert.Single(first.FinalState.World.GroundLoot!).Items);
            Assert.Equal("item_plant_tundra_wood", wood.ItemId);
            Assert.Equal(5, wood.Count);
            using var replayAgain = new GameServer();
            var second = await replayAgain.ReplayAsync(recording);
            Assert.True(second.Matches, string.Join("\n", second.Issues));
            Assert.Equal(first.Actual.Select(a => a.StateSha256), second.Actual.Select(a => a.StateSha256));
            var changed = DiagnosticJson.Clone(recording);
            var fall = changed.Segments.SelectMany(s => s.Steps).Last(s => s.CommandId == (int)CmdId.CsSceneInteractTree);
            using (var alteredBody = new MemoryStream())
            {
                Serializer.Serialize(alteredBody, new CsSceneInteractTree { TreeTypeId = "picks_tundra_tree_3", IsBreaked = false, Position = new(215,108,321) });
                fall.BodyBase64 = Convert.ToBase64String(alteredBody.ToArray());
            }
            using var divergentReplay = new GameServer(); var divergent = await divergentReplay.ReplayAsync(changed);
            Assert.False(divergent.Matches);
            Assert.Contains(divergent.Issues, issue => issue.StartsWith("  /", StringComparison.Ordinal));
            string? fixtures = Environment.GetEnvironmentVariable("ALICIA_DIAGNOSTIC_FIXTURES");
            if (!string.IsNullOrEmpty(fixtures))
            {
                Directory.CreateDirectory(fixtures);
                string fixturePath = Path.Combine(fixtures, "tree-harvest.recording.zip");
                DiagnosticBundle.Write(fixturePath, recording, "{}");
                File.WriteAllText(Path.Combine(fixtures, "tree-harvest.scenario.json"), DiagnosticJson.Serialize(
                    DiagnosticScenario.FromRecording(fixturePath, recording, "Synthetic TCP: movement, merged commands and tree loot")));
            }
            foreach (var (name, hash) in before) Assert.Equal(hash, DiagnosticJson.Hash(File.ReadAllBytes(Path.Combine(saveDirectory, name!))));
        }
        finally { File.Delete(path); }
    }
}
