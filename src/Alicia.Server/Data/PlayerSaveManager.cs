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

    private static string GetPlayerDir(string uid)
    {
        string safeUid = string.Concat(uid.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-'));
        if (string.IsNullOrWhiteSpace(safeUid))
            safeUid = "default";

        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "Alicia", "saves", safeUid);
    }

    public static WorldSaveState LoadWorld(string uid) =>
        LoadFile<WorldSaveState>(uid, "world.json") ?? new WorldSaveState();

    public static void SaveWorld(string uid, WorldSaveState state) =>
        SaveFile(uid, "world.json", state);

    public static InventorySaveState LoadInventory(string uid) =>
        LoadFile<InventorySaveState>(uid, "inventory.json") ?? new InventorySaveState();

    public static void SaveInventory(string uid, InventorySaveState state) =>
        SaveFile(uid, "inventory.json", state);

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

    private static void SaveFile<T>(string uid, string fileName, T state)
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
        }
        catch
        {
            // Keep server resilient if disk is locked or read-only
        }
    }
}

public sealed class WorldSaveState
{
    public string SceneName { get; set; } = "map01_lv001";
    public float PosX { get; set; } = 469.0f;
    public float PosY { get; set; } = 107.11f;
    public float PosZ { get; set; } = 217.83f;
    public float RotX { get; set; } = 0.0f;
    public float RotY { get; set; } = 60.0f;
    public float RotZ { get; set; } = 0.0f;
    public List<ulong> DeadEntities { get; set; } = [];
}

public sealed class InventorySaveState
{
    public Dictionary<string, long> StackableItems { get; set; } = [];
}
