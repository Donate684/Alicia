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

            Assert.False(PlayerSaveManager.TryLoadProfile(uid, out var failedProfile, out string? loadError));
            Assert.Null(failedProfile);
            Assert.Contains("world.json", loadError);

            File.WriteAllText(Path.Combine(playerDir, "world.json"), "{}");
            var missionsEx = Assert.Throws<InvalidDataException>(() => PlayerSaveManager.LoadMissions(uid));
            Assert.Contains("missions.json", missionsEx.Message);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CorruptArchiveOnLogin_ReturnsError_DoesNotAuthenticate_AndPreservesDiskFile(bool truncate)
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

        string targetPath = Path.Combine(playerDir, SaveArchive.FileName);
        byte[] corruptPayload = File.ReadAllBytes(targetPath);
        if (truncate) corruptPayload = corruptPayload[..^1];
        else corruptPayload[^1] ^= 0x80;
        File.WriteAllBytes(targetPath, corruptPayload);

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
            Assert.Contains("checksum", err.Details);

            var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
                typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var activeSession = Assert.Single(sessions.Values);
            Assert.False(activeSession.Interest.IsAuthenticated);

            client.Close();
            Assert.True(SpinWait.SpinUntil(() => sessions.IsEmpty, TimeSpan.FromSeconds(5)));

            Assert.Equal(corruptPayload, File.ReadAllBytes(targetPath));
            Assert.Contains(logs, l => l.Level == "ERROR" && l.Source == "Save" && l.Message.Contains("checksum", StringComparison.Ordinal));
        }
        finally
        {
            server.Stop();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void TrySaveBatch_PreservesAllDomainsAndRemovesTemp_OnReplacementFailure()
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
            string archive = Path.Combine(playerDir, SaveArchive.FileName);
            byte[] original = File.ReadAllBytes(archive);
            using (var lockStream = new FileStream(archive, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                Assert.False(PlayerSaveManager.TrySaveBatch(uid, new()
                {
                    World = new() { SceneName = "map01_lv002", RoleLevel = 99 },
                    Inventory = new() { QuickBarPos = 7 },
                    Missions = new() { TrackMissionId = "mission_new" }
                }));
            }
            Assert.Equal(original, File.ReadAllBytes(archive));

            var worldAfter = PlayerSaveManager.LoadWorld(uid, out bool isNew);
            Assert.False(isNew);
            Assert.Equal("map01_lv001", worldAfter.SceneName);
            Assert.Equal(5, worldAfter.RoleLevel);
            Assert.DoesNotContain("inventory.json", SaveArchive.ReadDirectory(playerDir)!.Domains.Keys);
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

            string backupFile = Path.Combine(appDataRoot, "backups", uid, "slot1", SaveArchive.FileName);
            byte[] archive = File.ReadAllBytes(backupFile);
            File.WriteAllBytes(backupFile, archive[..^1]);
            string liveFile = Path.Combine(savesRoot, uid, SaveArchive.FileName);
            byte[] liveBefore = File.ReadAllBytes(liveFile);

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
            Assert.Contains("checksum", restoreResult);
            Assert.Equal(liveBefore, File.ReadAllBytes(liveFile));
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

    [Fact]
    public async Task StopWaitsForAuthenticatedSessionFlush_AndRejectsDuplicateOwner()
    {
        string root = Directory.CreateTempSubdirectory("alicia-stop-save-").FullName;
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        using var server = new GameServer();
        using var client = new TcpClient();
        using var duplicate = new TcpClient();
        const string uid = "stop-test";
        try
        {
            int port = GetFreeTcpPort();
            server.Start(port);
            await client.ConnectAsync(IPAddress.Loopback, port);
            var stream = client.GetStream();
            var login = new CsLogin { Uid = uid, Token = "local", ClientVersion = "0.1.4" };
            await SendFrameAsync(stream, CmdId.CsLogin, 1, login);
            while ((await ReadSingleFrameAsync(stream, TimeSpan.FromSeconds(5))).Head.MsgId != (int)CmdId.ScEnterSceneNotify) { }

            await duplicate.ConnectAsync(IPAddress.Loopback, port);
            await SendFrameAsync(duplicate.GetStream(), CmdId.CsLogin, 2, login);
            var rejected = await ReadSingleFrameAsync(duplicate.GetStream(), TimeSpan.FromSeconds(5));
            Assert.Equal((int)CmdId.ScNtfErrorCode, rejected.Head.MsgId);

            var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
                typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var active = Assert.Single(sessions.Values, s => s.Interest.IsAuthenticated).Interest;
            await active.CommandGate.WaitAsync();
            try
            {
                active.Position = new(111, 222, 333);
                active.Wallet.Gold = 71;
                active.Inventory.SetQuickBarPos(3);
                PlayerSaveManager.ScheduleQuickBarPosition(uid, 3);
                active.Inventory.FactoryItems["item_originium_ore"] = 8;
                PlayerSaveManager.ScheduleFactoryState(uid, active.Inventory);
            }
            finally { active.CommandGate.Release(); }

            Assert.Equal(0, PlayerSaveManager.LoadInventory(uid).QuickBarPos);
            Assert.Equal(0, PlayerSaveManager.LoadInventory(uid).FactoryItems.GetValueOrDefault("item_originium_ore"));
            server.Stop();
            Assert.Empty(sessions);
            Assert.True(PlayerSaveManager.TryLoadProfile(uid, out var saved, out var error), error);
            Assert.Equal(111, saved!.World.PosX);
            Assert.Equal(222, saved.World.PosY);
            Assert.Equal(333, saved.World.PosZ);
            Assert.Equal(71, saved.Wallet.Gold);
            Assert.Equal(3, saved.Inventory.QuickBarPos);
            Assert.Equal(8, saved.Inventory.FactoryItems["item_originium_ore"]);
        }
        finally
        {
            server.Stop();
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task LiveRestoreReplacesWalletAndClearsFactoryReceiptsBeforeSceneReload()
    {
        string root = Directory.CreateTempSubdirectory("alicia-live-restore-").FullName;
        using var saves = SaveBackupManager.UseIsolatedRoot(root);
        using var server = new GameServer();
        using var client = new TcpClient();
        const string uid = "restore-live-test";
        try
        {
            int port = GetFreeTcpPort();
            server.Start(port);
            await client.ConnectAsync(IPAddress.Loopback, port);
            var stream = client.GetStream();
            await SendFrameAsync(stream, CmdId.CsLogin, 1, new CsLogin
            {
                Uid = uid, Token = "local", ClientVersion = "0.1.4"
            });
            while ((await ReadSingleFrameAsync(stream, TimeSpan.FromSeconds(5))).Head.MsgId != (int)CmdId.ScEnterSceneNotify) { }
            Assert.DoesNotContain("ERROR:", SaveBackupManager.CreateBackup(uid, "start"));

            var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
                typeof(GameServer).GetField("_sessions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var player = Assert.Single(sessions.Values).Interest;
            await player.CommandGate.WaitAsync();
            try
            {
                player.Wallet.Gold = 71;
                Assert.True(PlayerSaveManager.TrySaveWallet(uid, player.Wallet));
                Assert.True(server.FactorySync.SaveFactoryRequest(player, new CsFactoryOp
                {
                    OpType = (int)FactoryOpType.Place,
                    Place = new()
                }, new CsHead { UpSeqId = 9 }, nodeId: 13));
                Assert.Equal(13u, server.FactorySync.GetFactoryReceipt(player, 9)!.NodeId);
            }
            finally { player.CommandGate.Release(); }

            Assert.DoesNotContain("ERROR:", await server.RestoreBackupAndReloadAsync(uid, "start"));
            ScSyncWallet? wallet = null;
            var notifications = new List<int>();
            do
            {
                var frame = await ReadSingleFrameAsync(stream, TimeSpan.FromSeconds(5));
                notifications.Add(frame.Head.MsgId);
                if (frame.Head.MsgId == (int)CmdId.ScSyncWallet)
                    wallet = Deserialize<ScSyncWallet>(frame.Body);
            } while (notifications[^1] != (int)CmdId.ScEnterSceneNotify);

            Assert.NotNull(wallet);
            Assert.Equal(0, Assert.Single(wallet.MoneyList, entry => entry.Id == "item_gold").Amount);
            Assert.Contains((int)CmdId.ScSyncAllBitset, notifications);
            Assert.Contains((int)CmdId.ScFactorySyncContext, notifications);
            Assert.Contains((int)CmdId.ScSyncAllRoleScene, notifications);
            Assert.Contains((int)CmdId.ScSyncAllMail, notifications);
            Assert.Contains((int)CmdId.ScSceneMapMarkSync, notifications);
            Assert.Null(server.FactorySync.GetFactoryReceipt(player, 9));
            Assert.Equal(0, PlayerSaveManager.LoadWallet(uid).Gold);
        }
        finally
        {
            server.Stop();
            Directory.Delete(root, recursive: true);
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
