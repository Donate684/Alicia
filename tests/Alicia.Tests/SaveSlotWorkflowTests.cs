using System.Reflection;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class SaveSlotWorkflowTests : IDisposable
{
    private const string Uid = "slot-workflow";
    private readonly string _root = Directory.CreateTempSubdirectory("alicia-slot-workflow-").FullName;
    private readonly IDisposable _isolated;

    public SaveSlotWorkflowTests() => _isolated = SaveBackupManager.UseIsolatedRoot(_root);

    [Fact]
    public void AutoRingRotatesCommittedVersionsAndSkipsPinnedSlots()
    {
        var checkpoints = new AutomaticSaveCheckpoints();
        var failures = new System.Collections.Concurrent.ConcurrentQueue<string>();
        for (int level = 1; level <= SaveBackupManager.AutoSlotCount; level++)
        {
            SaveLevel(level);
            checkpoints.Queue(Uid, $"Before milestone {level}", failures.Enqueue);
        }
        checkpoints.Drain();

        Assert.DoesNotContain("ERROR", SaveBackupManager.UpdateBackupDetails(Uid, "auto_01", "Keep this stage", pinned: true));
        string pinned = SlotFile("auto_01");
        byte[] pinnedBefore = File.ReadAllBytes(pinned);
        for (int level = 6; level <= 10; level++)
        {
            SaveLevel(level);
            checkpoints.Queue(Uid, $"Before milestone {level}", failures.Enqueue);
        }
        checkpoints.Drain();

        var slots = SaveBackupManager.ListBackups(Uid);
        Assert.Equal(5, slots.Count);
        Assert.All(slots, slot => Assert.Equal(BackupSlotKind.Auto, slot.Kind));
        Assert.Equal(pinnedBefore, File.ReadAllBytes(pinned));
        Assert.Equal("Keep this stage", Assert.Single(slots, slot => slot.IsPinned).Note);
        Assert.Equal([1, 7, 8, 9, 10], slots.Select(slot => SlotLevel(slot.SlotName)).Order().ToArray());
        Assert.Empty(failures);
        Assert.Contains("ERROR", SaveBackupManager.CreateBackup(Uid, "auto_06"));
        Assert.Contains("ERROR", SaveBackupManager.DeleteBackup(Uid, "auto_01"));
    }

    [Fact]
    public void PinnedSlotsRejectOverwriteAndDeleteUntilUnpinned()
    {
        SaveLevel(6);
        Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup(Uid, "manual"));
        Assert.DoesNotContain("ERROR", SaveBackupManager.UpdateBackupDetails(Uid, "manual", "before relay", pinned: true));

        SaveLevel(8);
        byte[] saved = File.ReadAllBytes(SlotFile("manual"));
        Assert.Contains("ERROR", SaveBackupManager.CreateBackup(Uid, "manual"));
        Assert.Contains("ERROR", SaveBackupManager.DeleteBackup(Uid, "manual"));
        Assert.Equal(saved, File.ReadAllBytes(SlotFile("manual")));
        Assert.DoesNotContain("ERROR", SaveBackupManager.UpdateBackupDetails(Uid, "manual", "before relay", pinned: false));
        Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup(Uid, "manual"));
        Assert.Equal(8, SlotLevel("manual"));
        Assert.Equal("before relay", SaveBackupManager.ListBackups(Uid).Single(slot => slot.SlotName == "manual").Note);
        Assert.DoesNotContain("ERROR", SaveBackupManager.DeleteBackup(Uid, "manual"));
    }

    [Fact]
    public void LegacyMasterArchiveCanBeRestoredAndManagedAsAnOrdinaryNamedSlot()
    {
        SaveLevel(6);
        var profile = SaveArchive.ReadDirectory(SaveBackupManager.GetSaveDir(Uid))!;
        var oldArchive = new SaveArchive
        {
            Domains = profile.Domains,
            Slot = new() { Kind = (BackupSlotKind)2, IsPinned = true, Note = "known good" }
        };
        oldArchive.WriteFile(SlotFile("master"));
        byte[] saved = File.ReadAllBytes(SlotFile("master"));

        var slot = Assert.Single(SaveBackupManager.ListBackups(Uid));
        Assert.Equal("master", slot.SlotName);
        Assert.Equal(BackupSlotKind.Manual, slot.Kind);
        Assert.True(slot.IsPinned);
        Assert.Equal(saved, File.ReadAllBytes(SlotFile("master")));

        SaveLevel(8);
        Assert.DoesNotContain("ERROR", SaveBackupManager.RestoreBackup(Uid, "master"));
        Assert.Equal(6, PlayerSaveManager.LoadWorld(Uid, out _).RoleLevel);
        Assert.DoesNotContain("ERROR", SaveBackupManager.UpdateBackupDetails(Uid, "master", slot.Note, pinned: false));
        Assert.False(Assert.Single(SaveBackupManager.ListBackups(Uid)).IsPinned);
        Assert.DoesNotContain("ERROR", SaveBackupManager.DeleteBackup(Uid, "master"));
        Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup(Uid, "master"));
        Assert.False(Assert.Single(SaveBackupManager.ListBackups(Uid)).IsPinned);
    }

    [Fact]
    public async Task ConsoleBackupCommandsRequireAnExplicitSlot()
    {
        SaveLevel(6);
        Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup(Uid, "master"));
        SaveLevel(8);
        byte[] saved = File.ReadAllBytes(SlotFile("master"));
        byte[] live = SaveArchive.CaptureDirectorySnapshot(SaveBackupManager.GetSaveDir(Uid))!;

        using var server = new GameServer();
        using var output = new MemoryStream();
        var player = new SceneInterestManager { Uid = Uid };
        var dispatch = typeof(GameServer).GetMethod("ExecuteSessionGmCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        foreach (string action in new[] { "save", "load", "restore", "delete" })
        {
            string result = await (Task<string>)dispatch.Invoke(server,
                [output, player, "backup-test", $"backup {action}", CancellationToken.None])!;
            Assert.StartsWith("Usage:", result);
        }

        Assert.Equal(saved, File.ReadAllBytes(SlotFile("master")));
        Assert.Equal(live, SaveArchive.CaptureDirectorySnapshot(SaveBackupManager.GetSaveDir(Uid)));
        Assert.Equal(0, output.Length);
    }

    [Fact]
    public void PortableFileRoundTripsIntoNewSlotAndCorruptOrDuplicateImportsLeaveExistingDataIntact()
    {
        SaveLevel(12);
        Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup(Uid, "manual"));
        Assert.DoesNotContain("ERROR", SaveBackupManager.UpdateBackupDetails(Uid, "manual", "portable note", pinned: true));
        string portable = Path.Combine(_root, "export.alice");
        Assert.DoesNotContain("ERROR", SaveBackupManager.ExportBackup(Uid, "manual", portable));

        SaveLevel(17);
        const string targetUid = "receiving-profile";
        Assert.DoesNotContain("ERROR", SaveBackupManager.ImportBackup(targetUid, "imported", portable));
        var slot = Assert.Single(SaveBackupManager.ListBackups(targetUid));
        Assert.Equal(targetUid, slot.Uid);
        Assert.Equal(BackupSlotKind.Manual, slot.Kind);
        Assert.False(slot.IsPinned);
        Assert.Equal("portable note", slot.Note);
        Assert.Contains("ERROR", SaveBackupManager.ImportBackup(targetUid, "imported", portable));
        Assert.Contains("ERROR", SaveBackupManager.ImportBackup(targetUid, "auto_01", portable));
        Assert.False(File.Exists(Path.Combine(SaveBackupManager.GetSaveDir(targetUid), SaveArchive.FileName)));

        string corrupt = Path.Combine(_root, "bad.alice");
        File.WriteAllBytes(corrupt, File.ReadAllBytes(portable)[..^1]);
        Assert.Contains("checksum", SaveBackupManager.ImportBackup(targetUid, "corrupt", corrupt));
        Assert.Single(SaveBackupManager.ListBackups(targetUid));
        Assert.DoesNotContain("ERROR", SaveBackupManager.RestoreBackup(targetUid, "imported"));
        Assert.Equal(12, PlayerSaveManager.LoadWorld(targetUid, out _).RoleLevel);
        Assert.Equal(17, PlayerSaveManager.LoadWorld(Uid, out _).RoleLevel);
    }

    [Fact]
    public async Task DeferredUpdatesMergeAndCannotOverrideNewerDomainCommitsOrAChangedScene()
    {
        Assert.True(PlayerSaveManager.TrySaveBatch(Uid, new()
        {
            World = new() { SceneName = "map01_lv001" }, Inventory = new(),
            Missions = new() { Missions = [new() { MissionId = "mission_mai_e1m2", MissionState = 2 }] }
        }));
        var errors = new System.Collections.Concurrent.ConcurrentQueue<string>();
        PlayerSaveManager.SchedulePosition(Uid, new("map01_lv001", 8, 9, 10, 11, 12, 13), errors.Enqueue);
        PlayerSaveManager.ScheduleQuickBarPosition(Uid, 2, errors.Enqueue);
        PlayerSaveManager.ScheduleQuickBarPosition(Uid, 5, errors.Enqueue);
        PlayerSaveManager.ScheduleTrackedMission(Uid, "mission_mai_e1m2", errors.Enqueue);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        while (PlayerSaveManager.LoadWorld(Uid, out _).PosX != 8)
            await Task.Delay(50, timeout.Token);
        Assert.Equal(5, PlayerSaveManager.LoadInventory(Uid).QuickBarPos);
        Assert.Equal("mission_mai_e1m2", PlayerSaveManager.LoadMissions(Uid).TrackMissionId);

        PlayerSaveManager.SchedulePosition(Uid, new("map01_lv001", 99, 99, 99, 0, 0, 0), errors.Enqueue);
        PlayerSaveManager.ScheduleQuickBarPosition(Uid, 20, errors.Enqueue);
        Assert.True(PlayerSaveManager.TrySaveWorld(Uid, new() { SceneName = "map01_lv002", PosX = 42 }));
        while (PlayerSaveManager.LoadInventory(Uid).QuickBarPos != 20)
            await Task.Delay(50, timeout.Token);
        Assert.Equal(42, PlayerSaveManager.LoadWorld(Uid, out _).PosX);
        Assert.Empty(errors);
    }

    private static string SlotFile(string slot) =>
        Path.Combine(SaveBackupManager.GetBackupRootDir(Uid), slot, SaveArchive.FileName);

    private static int SlotLevel(string slot) =>
        SaveArchive.ReadFile(SlotFile(slot)).Domains["world.json"].GetProperty(nameof(WorldSaveState.RoleLevel)).GetInt32();

    private static void SaveLevel(int level) =>
        Assert.True(PlayerSaveManager.TrySaveWorld(Uid, new() { RoleLevel = level, SceneName = "map01_lv001" }));

    public void Dispose()
    {
        _isolated.Dispose();
        Directory.Delete(_root, recursive: true);
    }
}
