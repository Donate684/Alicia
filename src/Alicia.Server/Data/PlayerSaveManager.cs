using System.Text.Json;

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
/// Atomic "One State = One File" persistence manager for player state
/// stored under %APPDATA%\Alicia\saves\{uid}\.
/// </summary>
public static class PlayerSaveManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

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
        string safeUid = string.Concat(uid.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-'));
        if (string.IsNullOrWhiteSpace(safeUid))
            safeUid = "default";

        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(OverrideRoot.Value ?? Path.Combine(appData, "Alicia", "saves"), safeUid);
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

    public static bool TryLoadFile<T>(string uid, string fileName, out T? state, out string? error) where T : class
    {
        state = null;
        error = null;
        try
        {
            string path = Path.Combine(GetPlayerDir(uid), fileName);
            if (!File.Exists(path))
                return true;

            string json = File.ReadAllText(path);
            state = JsonSerializer.Deserialize<T>(json, JsonOptions);
            if (state == null)
            {
                error = $"Save file '{fileName}' ({path}) deserialized to null.";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            error = $"Failed to load save file '{fileName}': {ex.Message}";
            return false;
        }
    }

    public static bool TryLoadProfile(string uid, out LoadedPlayerProfile? profile, out string? error)
    {
        profile = null;
        if (!TryLoadFile<WorldSaveState>(uid, "world.json", out var world, out error) ||
            !TryLoadFile<InventorySaveState>(uid, "inventory.json", out var inv, out error) ||
            !TryLoadFile<MissionsSaveState>(uid, "missions.json", out var missions, out error) ||
            !TryLoadFile<LevelScriptSaveState>(uid, "level_scripts.json", out var scripts, out error) ||
            !TryLoadFile<WalletSaveState>(uid, "wallet.json", out var wallet, out error) ||
            !TryLoadFile<BitsetSaveState>(uid, "bitsets.json", out var bitsets, out error) ||
            !TryLoadFile<MailSaveState>(uid, "mail.json", out var mail, out error) ||
            !TryLoadFile<DungeonSaveState>(uid, "dungeons.json", out var dungeons, out error))
        {
            return false;
        }

        profile = new LoadedPlayerProfile(
            World: world ?? WorldSaveState.CreateNewStarter(),
            IsNewPlayer: world == null,
            Inventory: inv ?? new InventorySaveState(),
            Missions: missions ?? new MissionsSaveState(),
            LevelScripts: scripts ?? new LevelScriptSaveState(),
            Wallet: wallet ?? new WalletSaveState(),
            Bitsets: bitsets ?? new BitsetSaveState(),
            Mail: mail ?? new MailSaveState(),
            Dungeons: dungeons ?? new DungeonSaveState());
        return true;
    }

    public static void SaveBatch(string uid, PlayerSaveBatch batch) => TrySaveBatch(uid, batch);

    public static bool TrySaveBatch(string uid, PlayerSaveBatch batch)
    {
        var entries = CollectBatchEntries(batch);
        if (entries.Count == 0)
            return true;

        string dir;
        try
        {
            dir = GetPlayerDir(uid);
            Directory.CreateDirectory(dir);
        }
        catch
        {
            return false;
        }

        var staged = new List<(string TargetPath, string TempPath, byte[]? OriginalBytes, bool Existed)>(entries.Count);

        // Phase 1 (Stage): serialize and write all .tmp files without touching target files.
        try
        {
            foreach (var (fileName, state) in entries)
            {
                string targetPath = Path.Combine(dir, fileName);
                string tempPath = Path.Combine(dir, $"{fileName}.tmp");
                byte[] utf8 = JsonSerializer.SerializeToUtf8Bytes(state, state.GetType(), JsonOptions);
                File.WriteAllBytes(tempPath, utf8);
                staged.Add((targetPath, tempPath, null, false));
            }
        }
        catch
        {
            CleanupTemps(staged);
            return false;
        }

        // Snapshot existing targets before replacing any file so Phase 2 can roll back cleanly.
        try
        {
            for (int i = 0; i < staged.Count; i++)
            {
                var item = staged[i];
                bool existed = File.Exists(item.TargetPath);
                byte[]? original = existed ? File.ReadAllBytes(item.TargetPath) : null;
                staged[i] = (item.TargetPath, item.TempPath, original, existed);
            }
        }
        catch
        {
            CleanupTemps(staged);
            return false;
        }

        // Phase 2 (Commit + Rollback): move .tmp over targets; roll back prior targets on mid-batch failure.
        int committed = 0;
        try
        {
            for (; committed < staged.Count; committed++)
                File.Move(staged[committed].TempPath, staged[committed].TargetPath, overwrite: true);
            return true;
        }
        catch
        {
            for (int i = committed - 1; i >= 0; i--)
            {
                var item = staged[i];
                try
                {
                    if (item.Existed && item.OriginalBytes != null)
                    {
                        string rollbackTmp = $"{item.TargetPath}.rollback.tmp";
                        File.WriteAllBytes(rollbackTmp, item.OriginalBytes);
                        File.Move(rollbackTmp, item.TargetPath, overwrite: true);
                    }
                    else if (!item.Existed && File.Exists(item.TargetPath))
                    {
                        File.Delete(item.TargetPath);
                    }
                }
                catch
                {
                    // Best-effort rollback of prior files in the batch
                }
            }

            CleanupTemps(staged);
            return false;
        }
    }

    private static List<(string FileName, object State)> CollectBatchEntries(PlayerSaveBatch batch)
    {
        var entries = new List<(string FileName, object State)>(8);
        if (batch.World != null) entries.Add(("world.json", batch.World));
        if (batch.Inventory != null) entries.Add(("inventory.json", batch.Inventory));
        if (batch.Missions != null) entries.Add(("missions.json", batch.Missions));
        if (batch.LevelScripts != null) entries.Add(("level_scripts.json", batch.LevelScripts));
        if (batch.Wallet != null) entries.Add(("wallet.json", batch.Wallet));
        if (batch.Bitsets != null) entries.Add(("bitsets.json", batch.Bitsets));
        if (batch.Mail != null) entries.Add(("mail.json", batch.Mail));
        if (batch.Dungeons != null) entries.Add(("dungeons.json", batch.Dungeons));
        return entries;
    }

    private static void CleanupTemps(List<(string TargetPath, string TempPath, byte[]? OriginalBytes, bool Existed)> staged)
    {
        foreach (var item in staged)
        {
            try { if (File.Exists(item.TempPath)) File.Delete(item.TempPath); }
            catch { }
        }
    }

    private static T? LoadFile<T>(string uid, string fileName) where T : class
    {
        if (!TryLoadFile<T>(uid, fileName, out var state, out var error))
            throw new InvalidDataException(error);
        return state;
    }

    private static bool SaveFile<T>(string uid, string fileName, T state)
    {
        string? tempPath = null;
        try
        {
            string dir = GetPlayerDir(uid);
            Directory.CreateDirectory(dir);
            string targetPath = Path.Combine(dir, fileName);
            tempPath = Path.Combine(dir, $"{fileName}.tmp");

            byte[] utf8 = JsonSerializer.SerializeToUtf8Bytes(state, JsonOptions);
            File.WriteAllBytes(tempPath, utf8);
            File.Move(tempPath, targetPath, overwrite: true);
            return true;
        }
        catch
        {
            if (tempPath != null)
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); }
                catch { }
            }
            // Keep server resilient if disk is locked or read-only
            return false;
        }
    }
}
