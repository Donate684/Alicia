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

    public static WorldSaveState LoadWorld(string uid, out bool isNewPlayer)
    {
        var loaded = LoadFile<WorldSaveState>(uid, "world.json");
        isNewPlayer = loaded == null;
        return loaded ?? WorldSaveState.CreateNewStarter();
    }

    public static void SaveWorld(string uid, WorldSaveState state) =>
        SaveFile(uid, "world.json", state);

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
    public string SceneName { get; set; } = "map01_dg003";
    public float PosX { get; set; } = 825.11f;
    public float PosY { get; set; } = 14.602f;
    public float PosZ { get; set; } = 421.61f;
    public float RotX { get; set; } = 0.0f;
    public float RotY { get; set; } = -101.1418f;
    public float RotZ { get; set; } = 0.0f;
    public List<string> OwnedChars { get; set; } = [];
    public List<string> TeamChars { get; set; } = [];
    public List<ulong> DeadEntities { get; set; } = [];
    public List<ulong> RevealedEntities { get; set; } = [];

    /// <summary>Canonical starter profile from map01_dg003.json + GlobalConst.json.</summary>
    public static WorldSaveState CreateNewStarter() => new()
    {
        SceneName = "map01_dg003",
        PosX = 825.11f,
        PosY = 14.602f,
        PosZ = 421.61f,
        RotX = 0.0f,
        RotY = -101.1418f,
        RotZ = 0.0f,
        OwnedChars = ["chr_0003_endmin"],
        TeamChars = ["chr_0003_endmin"],
        DeadEntities = [],
        RevealedEntities = []
    };
}

public sealed class InventorySaveState
{
    public Dictionary<string, long> StackableItems { get; set; } = [];
}

public sealed class MissionsSaveState
{
    public string TrackMissionId { get; set; } = string.Empty;
    public List<SavedMission> Missions { get; set; } = [];
    public List<SavedQuest> Quests { get; set; } = [];
    public List<string> CompletedGuideGroups { get; set; } = [];
    public List<string> CompletedGuideKeySteps { get; set; } = [];
}

public sealed class SavedMission
{
    public string MissionId { get; set; } = string.Empty;
    public int MissionState { get; set; }
    public int SucceedId { get; set; }
}

public sealed class SavedQuest
{
    public string QuestId { get; set; } = string.Empty;
    public int QuestState { get; set; }
    public List<SavedQuestObjective> Objectives { get; set; } = [];
}

public sealed class SavedQuestObjective
{
    public string ConditionId { get; set; } = string.Empty;
    public bool IsComplete { get; set; }
    public int Value { get; set; }
}

public sealed class LevelScriptSaveState
{
    public Dictionary<string, Dictionary<int, int>> StatesByScene { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Dictionary<int, Dictionary<string, SavedDynamicParam>>> PropertiesByScene { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class SavedDynamicParam
{
    public int ValueType { get; set; }
    public int RealType { get; set; }
    public List<bool> ValueBoolList { get; set; } = [];
    public List<long> ValueIntList { get; set; } = [];
    public List<float> ValueFloatList { get; set; } = [];
    public List<string> ValueStringList { get; set; } = [];
}
