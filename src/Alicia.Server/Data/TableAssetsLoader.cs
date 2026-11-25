using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

/// <summary>
/// Loads core game asset tables (Character, Weapon, Equip, Item, RewardTable)
/// from assets/tables/*.json.
/// </summary>
public sealed class TableAssetsLoader
{
    public Dictionary<string, CharacterDef> Characters { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, WeaponDef> Weapons { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EquipDef> Equips { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ItemDef> Items { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, RewardDef> Rewards { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ulong> SceneIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public MissionConfigLoader Missions { get; } = new();

    public ulong GetSceneId(string sceneName) =>
        SceneIds.TryGetValue(sceneName, out ulong id) ? id : 0;

    public void LoadFromAssets(string? assetsRoot = null, Action<string, string, string>? log = null)
    {
        string root = assetsRoot ?? LevelDataLoader.ResolveAssetsRoot();
        string tablesDir = Path.Combine(root, "tables");

        if (!Directory.Exists(tablesDir))
        {
            log?.Invoke("WARN", "Assets", $"tables directory not found at '{tablesDir}'.");
            return;
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        LoadWrapper<CharacterTableWrapper, CharacterDef>(Path.Combine(tablesDir, "Character.json"), w => w.CharacterTable, Characters, options, log);
        LoadWrapper<WeaponTableWrapper, WeaponDef>(Path.Combine(tablesDir, "Weapon.json"), w => w.WeaponBasicTable, Weapons, options, log);
        LoadWrapper<EquipTableWrapper, EquipDef>(Path.Combine(tablesDir, "Equip.json"), w => w.EquipBasicTable, Equips, options, log);
        LoadWrapper<ItemTableWrapper, ItemDef>(Path.Combine(tablesDir, "Item.json"), w => w.ItemTable, Items, options, log);
        LoadDirect(Path.Combine(tablesDir, "RewardTable.json"), Rewards, options, log);
        LoadSceneIds(Path.Combine(tablesDir, "StrIdNumTable.json"), log);
        Missions.LoadFromTablesDir(tablesDir, log);

        log?.Invoke("SUCCESS", "Assets", $"Loaded tables: {Characters.Count} chars, {Weapons.Count} weapons, {Equips.Count} equips, {Items.Count} items, {Rewards.Count} rewards, {SceneIds.Count} scenes, {Missions.Count} missions.");
    }

    private void LoadSceneIds(string path, Action<string, string, string>? log)
    {
        if (!File.Exists(path)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("scene_name_id", out var scenesId) &&
                scenesId.TryGetProperty("dic", out var dic))
            {
                foreach (var prop in dic.EnumerateObject())
                {
                    if (prop.Value.TryGetUInt64(out ulong val))
                        SceneIds[prop.Name] = val;
                }
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to parse StrIdNumTable scene IDs: {ex.Message}");
        }
    }

    private static void LoadWrapper<TWrapper, TEntry>(
        string path,
        Func<TWrapper, Dictionary<string, TEntry>?> selector,
        Dictionary<string, TEntry> target,
        JsonSerializerOptions options,
        Action<string, string, string>? log)
    {
        if (!File.Exists(path)) return;
        try
        {
            var wrapper = JsonSerializer.Deserialize<TWrapper>(File.ReadAllText(path), options);
            var dict = wrapper != null ? selector(wrapper) : null;
            if (dict == null) return;
            foreach (var (k, v) in dict)
                target[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load '{Path.GetFileName(path)}': {ex.Message}");
        }
    }

    private static void LoadDirect<TEntry>(
        string path,
        Dictionary<string, TEntry> target,
        JsonSerializerOptions options,
        Action<string, string, string>? log)
    {
        if (!File.Exists(path)) return;
        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, TEntry>>(File.ReadAllText(path), options);
            if (dict == null) return;
            foreach (var (k, v) in dict)
                target[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load '{Path.GetFileName(path)}': {ex.Message}");
        }
    }
}

public sealed class CharacterTableWrapper
{
    [JsonPropertyName("characterTable")]
    public Dictionary<string, CharacterDef>? CharacterTable { get; set; }
}

public sealed class CharacterDef
{
    [JsonPropertyName("charId")] public string CharId { get; set; } = string.Empty;
    [JsonPropertyName("engName")] public string EngName { get; set; } = string.Empty;
    [JsonPropertyName("profession")] public int Profession { get; set; }
    [JsonPropertyName("weaponType")] public int WeaponType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
}

public sealed class WeaponTableWrapper
{
    [JsonPropertyName("weaponBasicTable")]
    public Dictionary<string, WeaponDef>? WeaponBasicTable { get; set; }
}

public sealed class WeaponDef
{
    [JsonPropertyName("weaponId")] public string WeaponId { get; set; } = string.Empty;
    [JsonPropertyName("weaponType")] public int WeaponType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
    [JsonPropertyName("maxLv")] public int MaxLv { get; set; }
}

public sealed class EquipTableWrapper
{
    [JsonPropertyName("equipBasicTable")]
    public Dictionary<string, EquipDef>? EquipBasicTable { get; set; }
}

public sealed class EquipDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
    [JsonPropertyName("partType")] public int PartType { get; set; }
    [JsonPropertyName("suitID")] public string SuitId { get; set; } = string.Empty;
    [JsonPropertyName("tierId")] public string TierId { get; set; } = string.Empty;
}

public sealed class ItemTableWrapper
{
    [JsonPropertyName("itemTable")]
    public Dictionary<string, ItemDef>? ItemTable { get; set; }
}

public sealed class ItemDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("type")] public int Type { get; set; }
    [JsonPropertyName("showingType")] public int ShowingType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
    [JsonPropertyName("maxStackCount")] public int MaxStackCount { get; set; }
}

public sealed class RewardDef
{
    [JsonPropertyName("rewardId")] public string RewardId { get; set; } = string.Empty;
    [JsonPropertyName("itemBundles")] public List<RewardBundle> ItemBundles { get; set; } = [];
}

public sealed class RewardBundle
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("count")] public long Count { get; set; }
}
