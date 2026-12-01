using System.Text.Json;

namespace Alicia.Server.Data;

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

    private static T? LoadFile<T>(string uid, string fileName) where T : class
    {
        try
        {
            string path = Path.Combine(GetPlayerDir(uid), fileName);
            if (!File.Exists(path))
                return null;

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static bool SaveFile<T>(string uid, string fileName, T state)
    {
        try
        {
            string dir = GetPlayerDir(uid);
            Directory.CreateDirectory(dir);
            string targetPath = Path.Combine(dir, fileName);
            string tempPath = Path.Combine(dir, $"{fileName}.tmp");

            byte[] utf8 = JsonSerializer.SerializeToUtf8Bytes(state, JsonOptions);
            File.WriteAllBytes(tempPath, utf8);
            File.Move(tempPath, targetPath, overwrite: true);
            return true;
        }
        catch
        {
            // Keep server resilient if disk is locked or read-only
            return false;
        }
    }
}
