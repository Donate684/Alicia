using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class SaveArchiveTests : IDisposable
{
    private const string Uid = "archive-test";
    private readonly string _root = Directory.CreateTempSubdirectory("alicia-archive-").FullName;
    private readonly IDisposable _isolated;

    public SaveArchiveTests() => _isolated = SaveBackupManager.UseIsolatedRoot(_root);

    private static string PlayerDirectory => SaveBackupManager.GetSaveDir(Uid);

    [Fact]
    public void ProfileAndNamedSlotRoundTripAllDomains_AndIgnoreAbandonedTemp()
    {
        Assert.True(PlayerSaveManager.TrySaveBatch(Uid, new()
        {
            World = new() { SceneName = "map01_lv005", RoleLevel = 19 },
            Inventory = new() { QuickBarPos = 7 },
            Missions = new() { TrackMissionId = "mission_pending" },
            LevelScripts = new(),
            Wallet = new() { Gold = 113, Diamond = 23 },
            Bitsets = new(),
            Mail = new(),
            Dungeons = new() { PassedDungeonIds = { "dung01_exp01" } }
        }));
        string archive = Assert.Single(Directory.GetFiles(PlayerDirectory));
        Assert.Equal(SaveArchive.FileName, Path.GetFileName(archive));
        Assert.Equal(8, SaveArchive.ReadDirectory(PlayerDirectory)!.Domains.Count);
        File.WriteAllBytes(Path.Combine(PlayerDirectory, ".profile.alice.interrupted.tmp"), [1, 2, 3]);

        Assert.DoesNotContain("ERROR:", SaveBackupManager.CreateBackup(Uid, "before move"));
        string slot = Path.Combine(SaveBackupManager.GetBackupRootDir(Uid), "before_move");
        Assert.Equal(SaveArchive.FileName, Path.GetFileName(Assert.Single(Directory.GetFiles(slot))));
        var metadata = Assert.Single(SaveBackupManager.ListBackups(Uid));
        Assert.Equal("before move", metadata.Label);
        Assert.Equal("map01_lv005", metadata.SceneHint);

        Assert.True(PlayerSaveManager.TrySaveWorld(Uid, new() { SceneName = "map01_lv001" }));
        Assert.True(PlayerSaveManager.TrySaveInventory(Uid, new() { QuickBarPos = 2 }));
        Assert.DoesNotContain("ERROR:", SaveBackupManager.RestoreBackup(Uid, "before_move"));
        Assert.True(PlayerSaveManager.TryLoadProfile(Uid, out var profile, out var error), error);
        Assert.Equal(19, profile!.World.RoleLevel);
        Assert.Equal(7, profile.Inventory.QuickBarPos);
        Assert.Equal("mission_pending", profile.Missions.TrackMissionId);
        Assert.Equal(113, profile.Wallet.Gold);
        Assert.Equal(23, profile.Wallet.Diamond);
        Assert.Contains("dung01_exp01", profile.Dungeons.PassedDungeonIds);
    }

    [Fact]
    public void LegacyProfileIsPromotedWithoutChangingOriginals_AndCorruptionDoesNotFallback()
    {
        Directory.CreateDirectory(PlayerDirectory);
        string legacyPath = Path.Combine(PlayerDirectory, "world.json");
        File.WriteAllText(legacyPath, """{"SceneName":"map01_lv006","RoleLevel":42}""");
        byte[] original = File.ReadAllBytes(legacyPath);

        Assert.True(PlayerSaveManager.TrySaveInventory(Uid, new() { QuickBarPos = 4 }));
        Assert.Equal(original, File.ReadAllBytes(legacyPath));
        Assert.Equal(42, PlayerSaveManager.LoadWorld(Uid, out bool isNew).RoleLevel);
        Assert.False(isNew);

        string archive = Path.Combine(PlayerDirectory, SaveArchive.FileName);
        byte[] damaged = File.ReadAllBytes(archive)[..^1];
        File.WriteAllBytes(archive, damaged);
        Assert.False(PlayerSaveManager.TrySaveWorld(Uid, new() { RoleLevel = 1 }));
        Assert.False(PlayerSaveManager.TryLoadProfile(Uid, out _, out var error));
        Assert.Contains("checksum", error);
        Assert.Equal(damaged, File.ReadAllBytes(archive));
        Assert.Equal(original, File.ReadAllBytes(legacyPath));
    }

    [Fact]
    public async Task ConcurrentDomainUpdatesKeepBothChanges()
    {
        Assert.True(PlayerSaveManager.TrySaveWorld(Uid, new() { RoleLevel = 8 }));
        var writes = await Task.WhenAll(
            Task.Run(() => PlayerSaveManager.TrySaveInventory(Uid, new() { QuickBarPos = 3 })),
            Task.Run(() => PlayerSaveManager.TrySaveMissions(Uid, new() { TrackMissionId = "chosen" })));
        Assert.All(writes, saved => Assert.True(saved));
        Assert.Equal(8, PlayerSaveManager.LoadWorld(Uid, out _).RoleLevel);
        Assert.Equal(3, PlayerSaveManager.LoadInventory(Uid).QuickBarPos);
        Assert.Equal("chosen", PlayerSaveManager.LoadMissions(Uid).TrackMissionId);
    }

    [Fact]
    public async Task PassiveReserveIsCoalescedAndCannotReplaceCommittedInventoryOrRestoredSlot()
    {
        const string region = "region_301";
        var errors = new System.Collections.Concurrent.ConcurrentQueue<string>();
        Assert.True(PlayerSaveManager.TrySaveBatch(Uid, new()
        {
            World = new() { RoleLevel = 9 }, Inventory = new() { QuickBarPos = 2 }
        }));
        PlayerSaveManager.ScheduleFactoryReserve(Uid, new() { [region] = 1 }, errors.Enqueue);
        PlayerSaveManager.ScheduleFactoryReserve(Uid, new() { [region] = 5 }, errors.Enqueue);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        while (PlayerSaveManager.LoadInventory(Uid).FactoryPowerReserveFrames?.GetValueOrDefault(region) != 5)
            await Task.Delay(50, timeout.Token);
        Assert.Equal(2, PlayerSaveManager.LoadInventory(Uid).QuickBarPos);
        Assert.DoesNotContain("ERROR:", SaveBackupManager.CreateBackup(Uid, "initial"));
        PlayerSaveManager.ScheduleFactoryReserve(Uid, new() { [region] = 99 }, errors.Enqueue);
        Assert.True(PlayerSaveManager.TrySaveInventory(Uid, new() { QuickBarPos = 8, FactoryPowerReserveFrames = new() { [region] = 7 } }));
        await Task.Delay(1200);
        Assert.Equal(7, PlayerSaveManager.LoadInventory(Uid).FactoryPowerReserveFrames![region]);

        PlayerSaveManager.ScheduleFactoryReserve(Uid, new() { [region] = 101 }, errors.Enqueue);
        using var server = new GameServer();
        Assert.DoesNotContain("ERROR:", await server.RestoreBackupAndReloadAsync(Uid, "initial"));
        await Task.Delay(1200);
        var restored = PlayerSaveManager.LoadInventory(Uid);
        Assert.Equal(5, restored.FactoryPowerReserveFrames![region]);
        Assert.Equal(2, restored.QuickBarPos);
        Assert.Empty(errors);
    }

    [Fact]
    public void AuthoredDefaultsAreHydratedAndStillCapturedForReplay_ButOverridesPersist()
    {
        const ulong camp = 81, battery = 82;
        var campActor = new LvInteractive
        {
            LevelLogicId = camp, EntityDataIdKey = "int_campfire",
            Properties = [new() { Key = "is_enabled", Value = new() { Type = 1, ValueArray = [new() { ValueBit64 = 0 }] } }]
        };
        var batteryActor = new LvInteractive { LevelLogicId = battery, EntityDataIdKey = "int_fixable_battary" };
        var table = new TableAssetsLoader();
        var player = new SceneInterestManager();
        var host = (ISceneVisibilityHost)player;
        player.TransitionToScene("map01_lv001", 21, new(), new());
        host.PrepareInteractiveProperties(campActor);
        host.PrepareInteractiveProperties(batteryActor);
        Assert.Empty(player.ExportWorldSave().InteractivePropertiesByScene);
        Assert.Equal(2, player.CaptureDiagnosticCheckpoint().World.InteractivePropertiesByScene["map01_lv001"].Count);

        player.UpdateInteractiveProperties(camp, new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        });
        player.UpdateInteractiveProperties(battery, new Dictionary<string, DynamicParameter>
        {
            ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        });
        player.TransitionToScene("map01_lv002", 22, new(), new());
        Assert.True(PlayerSaveManager.TrySaveWorld(Uid, player.ExportWorldSave()));
        player.LoadSaves(Uid, PlayerSaveManager.LoadWorld(Uid, out _), new(), new(), new(), table);
        Assert.True(player.TryGetInteractiveBool("map01_lv001", camp, "is_enabled", out bool enabled) && enabled);

        player.TransitionToScene("map01_lv001", 21, new(), new());
        host.PrepareInteractiveProperties(campActor);
        host.PrepareInteractiveProperties(batteryActor);
        Assert.True(player.TryGetInteractiveBool(battery, "is_broken", out bool broken));
        Assert.False(broken);
        Assert.True(player.TryGetInteractiveBool(camp, "is_enabled", out enabled) && enabled);
    }

    public void Dispose()
    {
        _isolated.Dispose();
        Directory.Delete(_root, recursive: true);
    }
}
