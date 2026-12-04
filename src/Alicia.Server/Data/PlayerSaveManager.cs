using System.Text.Json;
using System.Text.Json.Serialization;
using Alicia.Core.Server;
using Alicia.Server.Game;

namespace Alicia.Server.Data;

public sealed record LoadedPlayerProfile(
    WorldSaveState World,
    bool IsNewPlayer,
    InventorySaveState Inventory,
    MissionsSaveState Missions,
    LevelScriptSaveState LevelScripts,
    WalletSaveState Wallet,
    BitsetSaveState Bitsets,
    MailSaveState Mail,
    DungeonSaveState Dungeons);

public sealed class PlayerSaveBatch
{
    public WorldSaveState? World { get; init; }
    public InventorySaveState? Inventory { get; init; }
    public MissionsSaveState? Missions { get; init; }
    public LevelScriptSaveState? LevelScripts { get; init; }
    public WalletSaveState? Wallet { get; init; }
    public BitsetSaveState? Bitsets { get; init; }
    public MailSaveState? Mail { get; init; }
    public DungeonSaveState? Dungeons { get; init; }
}

/// <summary>
/// Atomic per-profile archive persistence manager for player state
/// stored under %APPDATA%\Alicia\saves\{uid}\.
/// </summary>
public static class PlayerSaveManager
{
    private static readonly AsyncLocal<string?> OverrideRoot = new();
    public static IDisposable UseIsolatedRoot(string path)
    {
        string? previous = OverrideRoot.Value;
        OverrideRoot.Value = Path.GetFullPath(path);
        return new SaveRootLease(() => OverrideRoot.Value = previous);
    }
    private sealed class SaveRootLease(Action restore) : IDisposable
    {
        public void Dispose() => restore();
    }

    private static string GetPlayerDir(string uid)
    {
        string root = OverrideRoot.Value ?? SaveBackupManager.GetSavesBaseDir();
        return Path.Combine(root, SaveBackupManager.SanitizeUid(uid));
    }

    public static WorldSaveState LoadWorld(string uid, out bool isNewPlayer)
    {
        var loaded = LoadFile<WorldSaveState>(uid, "world.json");
        isNewPlayer = loaded == null;
        return loaded ?? WorldSaveState.CreateNewStarter();
    }

    public static void SaveWorld(string uid, WorldSaveState state) =>
        SaveFile(uid, "world.json", state);

    public static bool TrySaveWorld(string uid, WorldSaveState state) => SaveFile(uid, "world.json", state);

    public static DungeonSaveState LoadDungeons(string uid) =>
        LoadFile<DungeonSaveState>(uid, "dungeons.json") ?? new();

    public static void SaveDungeons(string uid, DungeonSaveState state) =>
        SaveFile(uid, "dungeons.json", state);
    public static bool TrySaveDungeons(string uid, DungeonSaveState state) => SaveFile(uid, "dungeons.json", state);
    public static bool TrySaveInventory(string uid, InventorySaveState state) => SaveFile(uid, "inventory.json", state);

    public static InventorySaveState LoadInventory(string uid) =>
        LoadFile<InventorySaveState>(uid, "inventory.json") ?? new InventorySaveState();

    public static void SaveInventory(string uid, InventorySaveState state) =>
        SaveFile(uid, "inventory.json", state);

    public static MissionsSaveState LoadMissions(string uid) =>
        LoadFile<MissionsSaveState>(uid, "missions.json") ?? new MissionsSaveState();

    public static void SaveMissions(string uid, MissionsSaveState state) =>
        SaveFile(uid, "missions.json", state);

    public static bool TrySaveMissions(string uid, MissionsSaveState state) =>
        SaveFile(uid, "missions.json", state);

    public static LevelScriptSaveState LoadLevelScripts(string uid) =>
        LoadFile<LevelScriptSaveState>(uid, "level_scripts.json") ?? new LevelScriptSaveState();

    public static void SaveLevelScripts(string uid, LevelScriptSaveState state) =>
        SaveFile(uid, "level_scripts.json", state);

    public static bool TrySaveLevelScripts(string uid, LevelScriptSaveState state) =>
        SaveFile(uid, "level_scripts.json", state);

    public static WalletSaveState LoadWallet(string uid) =>
        LoadFile<WalletSaveState>(uid, "wallet.json") ?? new WalletSaveState();

    public static void SaveWallet(string uid, WalletSaveState state) =>
        SaveFile(uid, "wallet.json", state);

    public static bool TrySaveWallet(string uid, WalletSaveState state) =>
        SaveFile(uid, "wallet.json", state);

    public static BitsetSaveState LoadBitsets(string uid) =>
        LoadFile<BitsetSaveState>(uid, "bitsets.json") ?? new BitsetSaveState();

    public static bool TrySaveBitsets(string uid, BitsetSaveState state) => SaveFile(uid, "bitsets.json", state);

    public static void SaveBitsets(string uid, BitsetSaveState state) =>
        SaveFile(uid, "bitsets.json", state);

    public static MailSaveState LoadMail(string uid) =>
        LoadFile<MailSaveState>(uid, "mail.json") ?? new MailSaveState();

    public static void SaveMail(string uid, MailSaveState state) =>
        SaveFile(uid, "mail.json", state);

    public static bool TrySaveMail(string uid, MailSaveState state) =>
        SaveFile(uid, "mail.json", state);

    private static readonly string[] DomainFiles =
    [
        "world.json", "inventory.json", "missions.json", "level_scripts.json",
        "wallet.json", "bitsets.json", "mail.json", "dungeons.json"
    ];

    private static Dictionary<string, JsonElement> ReadDomains(string directory)
    {
        if (SaveArchive.ReadDirectory(directory) is { } archive)
            return archive.Domains;

        // Read old profiles once on promotion. Their original files stay on disk.
        var domains = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (string name in DomainFiles)
        {
            string path = Path.Combine(directory, name);
            if (!File.Exists(path))
                continue;
            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException("Expected a JSON object.");
                domains.Add(name, document.RootElement.Clone());
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Failed to read '{name}': {ex.Message}", ex);
            }
        }
        return domains;
    }

    private static T? ReadDomain<T>(Dictionary<string, JsonElement> domains, string name) where T : class
    {
        if (!domains.TryGetValue(name, out var json))
            return null;
        try
        {
            return (T?)json.Deserialize(typeof(T), SaveJsonContext.Default)
                ?? throw new InvalidDataException("Expected a save object.");
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Failed to read '{name}': {ex.Message}", ex);
        }
    }

    public static bool TryLoadProfile(string uid, out LoadedPlayerProfile? profile, out string? error)
    {
        try
        {
            profile = ReadProfile(ReadDomains(GetPlayerDir(uid)));
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            profile = null;
            error = $"Failed to load player save: {ex.Message}";
            return false;
        }
    }

    internal static LoadedPlayerProfile ReadProfile(Dictionary<string, JsonElement> domains)
    {
        var world = ReadDomain<WorldSaveState>(domains, "world.json");
        return new LoadedPlayerProfile(
            World: world ?? WorldSaveState.CreateNewStarter(),
            IsNewPlayer: world == null,
            Inventory: ReadDomain<InventorySaveState>(domains, "inventory.json") ?? new(),
            Missions: ReadDomain<MissionsSaveState>(domains, "missions.json") ?? new(),
            LevelScripts: ReadDomain<LevelScriptSaveState>(domains, "level_scripts.json") ?? new(),
            Wallet: ReadDomain<WalletSaveState>(domains, "wallet.json") ?? new(),
            Bitsets: ReadDomain<BitsetSaveState>(domains, "bitsets.json") ?? new(),
            Mail: ReadDomain<MailSaveState>(domains, "mail.json") ?? new(),
            Dungeons: ReadDomain<DungeonSaveState>(domains, "dungeons.json") ?? new());
    }

    public static void SaveBatch(string uid, PlayerSaveBatch batch) => TrySaveBatch(uid, batch);

    public static bool TrySaveBatch(string uid, PlayerSaveBatch batch)
    {
        var entries = new Dictionary<string, object>();
        if (batch.World != null) entries.Add("world.json", batch.World);
        if (batch.Inventory != null) entries.Add("inventory.json", batch.Inventory);
        if (batch.Missions != null) entries.Add("missions.json", batch.Missions);
        if (batch.LevelScripts != null) entries.Add("level_scripts.json", batch.LevelScripts);
        if (batch.Wallet != null) entries.Add("wallet.json", batch.Wallet);
        if (batch.Bitsets != null) entries.Add("bitsets.json", batch.Bitsets);
        if (batch.Mail != null) entries.Add("mail.json", batch.Mail);
        if (batch.Dungeons != null) entries.Add("dungeons.json", batch.Dungeons);
        return entries.Count == 0 || WriteDomains(uid, entries);
    }

    private static T? LoadFile<T>(string uid, string name) where T : class =>
        ReadDomain<T>(ReadDomains(GetPlayerDir(uid)), name);

    private static bool SaveFile<T>(string uid, string name, T state) where T : class =>
        WriteDomains(uid, new() { [name] = state });

    private static readonly PlayerSaveCoordinator PassiveSaves = new(SaveJsonContext.Default);

    internal static byte[]? CaptureCommittedCheckpoint(string uid)
    {
        // An independent diagnostic/save sandbox must not create backups in the app's root.
        if (OverrideRoot.Value is { } alternateRoot &&
            !string.Equals(Path.TrimEndingDirectorySeparator(alternateRoot),
                Path.TrimEndingDirectorySeparator(SaveBackupManager.GetSavesBaseDir()), StringComparison.OrdinalIgnoreCase))
            return null;
        return SaveArchive.CaptureDirectorySnapshot(GetPlayerDir(uid));
    }

    internal static void SchedulePosition(string uid, PositionSaveSample sample) =>
        PassiveSaves.Schedule(GetPlayerDir(uid), new(Position: sample));

    internal static void ScheduleQuickBarPosition(string uid, int position) =>
        PassiveSaves.Schedule(GetPlayerDir(uid), new(QuickBar: position));

    internal static void ScheduleTrackedMission(string uid, string mission) =>
        PassiveSaves.Schedule(GetPlayerDir(uid), new(TrackedMission: mission));

    internal static void ScheduleFactoryState(string uid, InventoryManager inventory)
    {
        var nodes = inventory.FactoryNodes.Where(n => n.Machine != null || n.Belt != null || n.Recycler != null ||
            n.RemainingBurnProgress != 0 || n.CurrentBurnItemId.Length > 0 || n.HealChargeFrames > 0 || n.GridBoxItems != null || n.StashCooldownFrames > 0)
            .ToDictionary(n => n.NodeId, FactorySimulationNode.Snapshot);
        PassiveSaves.Schedule(GetPlayerDir(uid), new(Factory: new(nodes,
            new(inventory.FactoryItems, inventory.FactoryItems.Comparer),
            new(inventory.FactoryPowerReserveFrames, StringComparer.Ordinal))));
    }

    internal static bool FlushPassiveUpdates(string uid) => WriteDomains(uid, []);

    internal static void CancelPassiveSave(string uid) => PassiveSaves.Clear(GetPlayerDir(uid));

    private static bool WriteDomains(string uid, Dictionary<string, object> entries)
    {
        try
        {
            string directory = GetPlayerDir(uid);
            lock (SaveArchive.Gate(directory))
            {
                var pending = PassiveSaves.Get(directory);
                if (entries.Count == 0 && pending == null) return true;
                var domains = ReadDomains(directory);
                bool pendingChanged = pending != null && PassiveSaves.Apply(domains, pending, entries);
                foreach (var (name, state) in entries)
                    domains[name] = JsonSerializer.SerializeToElement(state, state.GetType(), SaveJsonContext.Default);
                if (entries.Count > 0 || pendingChanged)
                    new SaveArchive { Domains = domains }.WriteDirectory(directory);
                PassiveSaves.Clear(directory);
            }
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

[JsonSerializable(typeof(WorldSaveState))]
[JsonSerializable(typeof(InventorySaveState))]
[JsonSerializable(typeof(MissionsSaveState))]
[JsonSerializable(typeof(LevelScriptSaveState))]
[JsonSerializable(typeof(WalletSaveState))]
[JsonSerializable(typeof(BitsetSaveState))]
[JsonSerializable(typeof(MailSaveState))]
[JsonSerializable(typeof(DungeonSaveState))]
internal sealed partial class SaveJsonContext : JsonSerializerContext;
