using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SaveProtectionAndBatchTests
{
    [Fact]
    public void CorruptSaveFiles_ThrowInvalidDataException_AndTryLoadReportsExactFile()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-save-corrupt-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            const string uid = "corrupt-unit";
            Assert.True(PlayerSaveManager.TryLoadProfile(uid, out var missingProfile, out string? missingErr));
            Assert.Null(missingErr);
            Assert.True(missingProfile!.IsNewPlayer);

            string playerDir = Path.Combine(root, uid);
            Directory.CreateDirectory(playerDir);
            File.WriteAllText(Path.Combine(playerDir, "world.json"), "{ invalid-json", Encoding.UTF8);
            File.WriteAllText(Path.Combine(playerDir, "missions.json"), "null", Encoding.UTF8);

            var worldEx = Assert.Throws<InvalidDataException>(() => PlayerSaveManager.LoadWorld(uid, out _));
            Assert.Contains("world.json", worldEx.Message);

            var missionsEx = Assert.Throws<InvalidDataException>(() => PlayerSaveManager.LoadMissions(uid));
            Assert.Contains("missions.json", missionsEx.Message);

            Assert.False(PlayerSaveManager.TryLoadProfile(uid, out var failedProfile, out string? loadError));
            Assert.Null(failedProfile);
            Assert.Contains("world.json", loadError);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Theory]
    [InlineData("world.json")]
    [InlineData("missions.json")]
    public async Task CorruptSaveOnLogin_ReturnsError_DoesNotAuthenticate_AndPreservesDiskFile(string corruptFile)
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-login-corrupt-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        string uid = "corrupt-login-" + Guid.NewGuid().ToString("N")[..8];
        string playerDir = Path.Combine(root, uid);
        Directory.CreateDirectory(playerDir);

        Assert.True(PlayerSaveManager.TrySaveBatch(uid, new PlayerSaveBatch
        {
            World = new WorldSaveState { SceneName = "map01_lv001", RoleLevel = 7 },
            Missions = new MissionsSaveState { TrackMissionId = "mission_mai_e1m2" }
        }));

        const string corruptPayload = "{broken-json-do-not-wipe";
        string targetPath = Path.Combine(playerDir, corruptFile);
        File.WriteAllText(targetPath, corruptPayload, Encoding.UTF8);
        string worldBefore = File.ReadAllText(Path.Combine(playerDir, "world.json"), Encoding.UTF8);
        string missionsBefore = File.ReadAllText(Path.Combine(playerDir, "missions.json"), Encoding.UTF8);

        var logs = new ConcurrentQueue<(string Level, string Source, string Message)>();
        using var server = new GameServer();
        server.OnLog += (lvl, src, msg) => logs.Enqueue((lvl, src, msg));

        try
        {
            int port = GetFreeTcpPort();
            server.Start(port);

            using var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Loopback, port);
            using var stream = client.GetStream();

            await SendFrameAsync(stream, CmdId.CsLogin, seqId: 1, new CsLogin
            {
                Uid = uid,
                Token = "test_token",
                ClientVersion = "0.1.4"
            });

            var errorFrame = await ReadSingleFrameAsync(stream, TimeSpan.FromSeconds(5));
            Assert.Equal((int)CmdId.ScNtfErrorCode, errorFrame.Head.MsgId);
            var err = Deserialize<ScNtfErrorCode>(errorFrame.Body);
            Assert.Equal((int)ErrCode.ErrUnknown, err.ErrorCode);
            Assert.Contains(corruptFile, err.Details);

            var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
                typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var activeSession = Assert.Single(sessions.Values);
            Assert.False(activeSession.Interest.IsAuthenticated);

            client.Close();
            Assert.True(SpinWait.SpinUntil(() => sessions.IsEmpty, TimeSpan.FromSeconds(5)));

            Assert.Equal(worldBefore, File.ReadAllText(Path.Combine(playerDir, "world.json"), Encoding.UTF8));
            Assert.Equal(missionsBefore, File.ReadAllText(Path.Combine(playerDir, "missions.json"), Encoding.UTF8));
            Assert.Equal(corruptPayload, File.ReadAllText(targetPath, Encoding.UTF8));
            Assert.Contains(logs, l => l.Level == "ERROR" && l.Source == "Save" && l.Message.Contains(corruptFile, StringComparison.Ordinal));
        }
        finally
        {
            server.Stop();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void TrySaveBatch_RollsBackPriorFilesAndRemovesTemps_OnMidBatchFailure()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-batch-rollback-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            const string uid = "batch-test";
            Assert.True(PlayerSaveManager.TrySaveBatch(uid, new PlayerSaveBatch
            {
                World = new WorldSaveState { SceneName = "map01_lv001", RoleLevel = 5 },
                Missions = new MissionsSaveState { TrackMissionId = "mission_old" }
            }));

            string playerDir = Path.Combine(root, uid);
            string missionsPath = Path.Combine(playerDir, "missions.json");
            string inventoryPath = Path.Combine(playerDir, "inventory.json");
            Assert.False(File.Exists(inventoryPath));

            // Keep missions.json readable (so Phase 2 snapshot succeeds) but prevent replacement during File.Move.
            using (var lockStream = new FileStream(missionsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                bool ok = PlayerSaveManager.TrySaveBatch(uid, new PlayerSaveBatch
                {
                    World = new WorldSaveState { SceneName = "map01_lv002", RoleLevel = 99 },
                    Inventory = new InventorySaveState { QuickBarPos = 7 },
                    Missions = new MissionsSaveState { TrackMissionId = "mission_new" }
                });
                Assert.False(ok);
            }

            var worldAfter = PlayerSaveManager.LoadWorld(uid, out bool isNew);
            Assert.False(isNew);
            Assert.Equal("map01_lv001", worldAfter.SceneName);
            Assert.Equal(5, worldAfter.RoleLevel);
            Assert.False(File.Exists(inventoryPath));
            Assert.Equal("mission_old", PlayerSaveManager.LoadMissions(uid).TrackMissionId);
            Assert.Empty(Directory.GetFiles(playerDir, "*.tmp"));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void TrySaveBatch_CleansUpStageTemps_WhenTempFileWriteFails()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-batch-stage-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            const string uid = "stage-fail";
            Assert.True(PlayerSaveManager.TrySaveWorld(uid, new WorldSaveState { SceneName = "map01_lv001", RoleLevel = 3 }));

            string playerDir = Path.Combine(root, uid);
            string missionsTmpPath = Path.Combine(playerDir, "missions.json.tmp");
            using (var lockTmp = new FileStream(missionsTmpPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {
                bool ok = PlayerSaveManager.TrySaveBatch(uid, new PlayerSaveBatch
                {
                    World = new WorldSaveState { SceneName = "map01_lv005", RoleLevel = 50 },
                    Missions = new MissionsSaveState { TrackMissionId = "mission_new" }
                });
                Assert.False(ok);
            }

            var worldAfter = PlayerSaveManager.LoadWorld(uid, out _);
            Assert.Equal("map01_lv001", worldAfter.SceneName);
            Assert.Equal(3, worldAfter.RoleLevel);
            Assert.False(File.Exists(Path.Combine(playerDir, "world.json.tmp")));
            Assert.False(File.Exists(Path.Combine(playerDir, "missions.json")));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public async Task RestoreBackup_WithCorruptBackupFile_DoesNotHalfLoadActiveSession()
    {
        string appDataRoot = Path.Combine(Path.GetTempPath(), "alicia-restore-corrupt-" + Guid.NewGuid().ToString("N"));
        string savesRoot = Path.Combine(appDataRoot, "saves");
        using var backupScope = SaveBackupManager.UseIsolatedRoot(appDataRoot);
        using var saveScope = PlayerSaveManager.UseIsolatedRoot(savesRoot);

        const string uid = "restore-test";
        using var server = new GameServer();
        try
        {
            Assert.True(PlayerSaveManager.TrySaveBatch(uid, new PlayerSaveBatch
            {
                World = new WorldSaveState { SceneName = "map01_lv001", RoleLevel = 10 },
                Missions = new MissionsSaveState { TrackMissionId = "mission_mai_e1m1" }
            }));
            string createResult = SaveBackupManager.CreateBackup(uid, "slot1");
            Assert.DoesNotContain("ERROR:", createResult);

            // Corrupt missions.json inside the backup slot.
            string backupMissions = Path.Combine(appDataRoot, "backups", uid, "slot1", "missions.json");
            File.WriteAllText(backupMissions, "{corrupt-backup", Encoding.UTF8);

            var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
                typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var interest = new SceneInterestManager { Uid = uid, IsAuthenticated = true };
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
            tables.LoadFromAssets();
            interest.LoadSaves(uid,
                new WorldSaveState { SceneName = "map01_lv002", RoleLevel = 22 },
                new InventorySaveState(),
                new MissionsSaveState
                {
                    TrackMissionId = "mission_mai_e1m2",
                    Missions = [new SavedMission { MissionId = "mission_mai_e1m2", MissionState = 2 }]
                },
                new LevelScriptSaveState(),
                tables);
            sessions["test-endpoint"] = (null!, interest);

            string restoreResult = await server.RestoreBackupAndReloadAsync(uid, "slot1");
            Assert.StartsWith("ERROR:", restoreResult);
            Assert.Contains("missions.json", restoreResult);
            // Live session must remain untouched (not half-loaded with world from backup).
            Assert.Equal("map01_lv002", interest.CurrentScene);
            Assert.Equal(22, interest.RoleLevel);
            Assert.Equal("mission_mai_e1m2", interest.Missions.TrackMissionId);
        }
        finally
        {
            if (Directory.Exists(appDataRoot))
                Directory.Delete(appDataRoot, true);
        }
    }

    private static int GetFreeTcpPort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static async Task SendFrameAsync<T>(NetworkStream stream, CmdId cmdId, ulong seqId, T payload) where T : class
    {
        byte[] frame = FrameCodec.Encode(cmdId, seqId, payload);
        await stream.WriteAsync(frame);
        await stream.FlushAsync();
    }

    private static async Task<(CsHead Head, byte[] Body)> ReadSingleFrameAsync(NetworkStream stream, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        byte[] lenBuf = new byte[3];
        await stream.ReadExactlyAsync(lenBuf, 0, 3, cts.Token);
        int headLen = lenBuf[0];
        int bodyLen = lenBuf[1] | (lenBuf[2] << 8);
        byte[] headBuf = new byte[headLen];
        await stream.ReadExactlyAsync(headBuf, 0, headLen, cts.Token);
        byte[] bodyBuf = new byte[bodyLen];
        if (bodyLen > 0)
            await stream.ReadExactlyAsync(bodyBuf, 0, bodyLen, cts.Token);
        using var headMs = new MemoryStream(headBuf);
        return (Serializer.Deserialize<CsHead>(headMs), bodyBuf);
    }

    private static T Deserialize<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
}
