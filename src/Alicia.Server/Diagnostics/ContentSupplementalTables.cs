using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

/// <summary>
/// Read-only loader for localization text tables and supplemental JSON tables not already
/// materialized by <see cref="TableAssetsLoader"/>, plus optional extracted/luascripts and gamedata scans.
/// </summary>
internal sealed class ContentSupplementalTables
{

    public Dictionary<string, string> I18nEn { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> TextTableKeys { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, DungeonSeriesInfo> DungeonSeries { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<string>> DungeonProbRewards { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> DungeonNameIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> SceneShowNameIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public HashSet<string> DialogTrunkPrefixes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> DialogOptionPrefixes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ResponsiveDialogChars { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<string>> EnvTalkNpcs { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, NpcTableInfo> Npcs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EnemyTableInfo> Enemies { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> CharacterNameIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ItemMetaInfo> ItemMeta { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> EquipNameIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> PrtsNameIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, MailTemplateInfo> MailTemplates { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, BlocInfo> Blocs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> BlocMissions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> BlocShopItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ContractInfo> Contracts { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, RadioInfo> Radios { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<string>> RewardDrops { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> SceneCollectables { get; } = new(StringComparer.OrdinalIgnoreCase);

    public List<FactoryCraftRef> ExtraFactoryCrafts { get; } = [];
    public Dictionary<string, List<(string QuestId, string RadioId)>> BuildingPanelUnlocks { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, (string ContractId, string RewardId)> FactoryOrders { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> SeedItemToDoodad { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> RecyclerProducts { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool HasExtractedLua { get; set; }
    public bool HasExtractedGameData { get; set; }
    public Dictionary<string, HashSet<string>> LuaMentions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, HashSet<string>> SceneGameDataTags { get; } = new(StringComparer.OrdinalIgnoreCase);

    public static ContentSupplementalTables Load(string assetsRoot)
    {
        var result = new ContentSupplementalTables();
        string tablesDir = Path.Combine(assetsRoot, "tables");
        if (Directory.Exists(tablesDir))
        {
            result.LoadTextTables(tablesDir);
            result.LoadDungeonExtra(tablesDir);
            result.LoadSceneShowNames(tablesDir);
            result.LoadDialogTables(tablesDir);
            result.LoadEntityTables(tablesDir);
            result.LoadItemAndEquipmentNames(tablesDir);
            ContentExtractedAndEconomyLoader.LoadProgressionTables(result, tablesDir);
        }

        ContentExtractedAndEconomyLoader.LoadOptionalExtracted(result, assetsRoot);
        return result;
    }

    public string ResolveName(string? keyOrId, string fallback = "")
    {
        if (string.IsNullOrWhiteSpace(keyOrId)) return fallback;
        if (I18nEn.TryGetValue(keyOrId, out string? en) && !string.IsNullOrWhiteSpace(en)) return en;
        if (TextTableKeys.TryGetValue(keyOrId, out string? mapped) && !string.IsNullOrWhiteSpace(mapped))
        {
            if (I18nEn.TryGetValue(mapped, out string? resolved) && !string.IsNullOrWhiteSpace(resolved))
                return resolved;
            return mapped;
        }
        return fallback;
    }

    public IReadOnlyList<string> GetLuaMentions(string id, int max = 6) =>
        LuaMentions.TryGetValue(id, out var set) ? set.Order(StringComparer.Ordinal).Take(max).ToList() : [];

    private void LoadTextTables(string tablesDir)
    {
        string i18nPath = Path.Combine(tablesDir, "I18nTextTable_EN.json");
        if (File.Exists(i18nPath))
        {
            using var doc = ParseFile(i18nPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                    if (p.Value.ValueKind == JsonValueKind.String)
                        I18nEn[p.Name] = p.Value.GetString() ?? "";
            }
        }

        string textPath = Path.Combine(tablesDir, "TextTable.json");
        if (File.Exists(textPath))
        {
            using var doc = ParseFile(textPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    if (p.Value.ValueKind == JsonValueKind.Object && p.Value.TryGetProperty("text", out var t))
                    {
                        string id = ReadTextRef(t);
                        if (!string.IsNullOrEmpty(id)) TextTableKeys[p.Name] = id;
                    }
                }
            }
        }
    }

    private void LoadDungeonExtra(string tablesDir)
    {
        string seriesPath = Path.Combine(tablesDir, "DungeonSeriesTable.json");
        if (File.Exists(seriesPath))
        {
            using var doc = ParseFile(seriesPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    string nameId = ReadPropTextRef(p.Value, "name");
                    var ids = ReadStringArray(p.Value, "includeDungeonIds");
                    var rewards = ReadStringArray(p.Value, "rewardIds");
                    DungeonSeries[p.Name] = new DungeonSeriesInfo(p.Name, nameId, ids, rewards);
                }
            }
        }

        string dungPath = Path.Combine(tablesDir, "DungeonTable.json");
        if (File.Exists(dungPath))
        {
            using var doc = ParseFile(dungPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    DungeonNameIds[p.Name] = ReadPropTextRef(p.Value, "dungeonName");
                    DungeonProbRewards[p.Name] = ReadStringArray(p.Value, "probRewardItemIds");
                }
            }
        }
    }

    private void LoadSceneShowNames(string tablesDir)
    {
        string path = Path.Combine(tablesDir, "SceneTable.json");
        if (!File.Exists(path)) return;
        using var doc = ParseFile(path);
        if (doc?.RootElement.ValueKind != JsonValueKind.Object) return;
        foreach (var p in doc.RootElement.EnumerateObject())
            SceneShowNameIds[p.Name] = ReadPropTextRef(p.Value, "showName");
    }

    private void LoadDialogTables(string tablesDir)
    {
        string dlgPath = Path.Combine(tablesDir, "Dialog.json");
        if (File.Exists(dlgPath))
        {
            using var doc = ParseFile(dlgPath);
            if (doc != null && doc.RootElement.TryGetProperty("DialogTrunkCfgs", out var cfgs) && cfgs.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in cfgs.EnumerateObject())
                {
                    DialogTrunkPrefixes.Add(p.Name);
                    if (p.Value.TryGetProperty("trunks", out var trunks) && trunks.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var t in trunks.EnumerateArray())
                        {
                            string? tid = t.TryGetProperty("trunkId", out var tidEl) ? tidEl.GetString() : null;
                            if (string.IsNullOrEmpty(tid)) continue;
                            int lastUnderscore = tid.LastIndexOf('_');
                            if (lastUnderscore > 0) DialogTrunkPrefixes.Add(tid[..lastUnderscore]);
                        }
                    }
                }
            }
            if (doc != null && doc.RootElement.TryGetProperty("DialogOptionTable", out var opts) && opts.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in opts.EnumerateObject())
                {
                    int idx = p.Name.IndexOf("_o_", StringComparison.Ordinal);
                    if (idx > 0)
                    {
                        string trunk = p.Name[..idx];
                        DialogOptionPrefixes.Add(trunk);
                        int u = trunk.LastIndexOf('_');
                        if (u > 0) DialogOptionPrefixes.Add(trunk[..u]);
                    }
                }
            }
        }

        string respPath = Path.Combine(tablesDir, "ResponsiveDialog.json");
        if (File.Exists(respPath))
        {
            using var doc = ParseFile(respPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
                foreach (var p in doc.RootElement.EnumerateObject()) ResponsiveDialogChars.Add(p.Name);
        }

        string envPath = Path.Combine(tablesDir, "EnvTalkTable.json");
        if (File.Exists(envPath))
        {
            using var doc = ParseFile(envPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    var npcs = new List<string>();
                    if (p.Value.TryGetProperty("envTalkDataList", out var arr) && arr.ValueKind == JsonValueKind.Array)
                        foreach (var item in arr.EnumerateArray())
                            if (item.TryGetProperty("npcId", out var nid) && nid.GetString() is { Length: > 0 } s) npcs.Add(s);
                    EnvTalkNpcs[p.Name] = npcs.Distinct(StringComparer.Ordinal).ToList();
                }
            }
        }
    }

    private void LoadEntityTables(string tablesDir)
    {
        string npcPath = Path.Combine(tablesDir, "NpcTable.json");
        if (File.Exists(npcPath))
        {
            using var doc = ParseFile(npcPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    string nameId = ReadPropTextRef(p.Value, "name");
                    string sel = p.Value.TryGetProperty("dialogSelector", out var d) ? d.GetString() ?? "" : "";
                    var env = ReadStringArray(p.Value, "envTalkIds");
                    Npcs[p.Name] = new NpcTableInfo(p.Name, nameId, sel, env);
                }
            }
        }

        string enemyPath = Path.Combine(tablesDir, "Enemy.json");
        if (File.Exists(enemyPath))
        {
            using var doc = ParseFile(enemyPath);
            if (doc != null && doc.RootElement.TryGetProperty("enemyTable", out var et) && et.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in et.EnumerateObject())
                {
                    string nameId = ReadPropTextRef(p.Value, "name");
                    string templateId = p.Value.TryGetProperty("templateId", out var t) ? t.GetString() ?? "" : "";
                    Enemies[p.Name] = new EnemyTableInfo(p.Name, templateId, nameId);
                }
            }
        }

        string charPath = Path.Combine(tablesDir, "Character.json");
        if (File.Exists(charPath))
        {
            using var doc = ParseFile(charPath);
            if (doc != null && doc.RootElement.TryGetProperty("characterTable", out var ct) && ct.ValueKind == JsonValueKind.Object)
                foreach (var p in ct.EnumerateObject())
                    CharacterNameIds[p.Name] = ReadPropTextRef(p.Value, "name");
        }
    }

    private void LoadItemAndEquipmentNames(string tablesDir)
    {
        string itemPath = Path.Combine(tablesDir, "Item.json");
        if (File.Exists(itemPath))
        {
            using var doc = ParseFile(itemPath);
            if (doc != null && doc.RootElement.TryGetProperty("itemTable", out var it) && it.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in it.EnumerateObject())
                    ItemMeta[p.Name] = new ItemMetaInfo(ReadPropTextRef(p.Value, "name"), ReadStringArray(p.Value, "obtainWayIds"));
            }
        }

        string equipPath = Path.Combine(tablesDir, "Equip.json");
        if (File.Exists(equipPath))
        {
            using var doc = ParseFile(equipPath);
            if (doc != null)
            {
                foreach (string sec in new[] { "equipBasicTable", "equipTable" })
                    if (doc.RootElement.TryGetProperty(sec, out var tbl) && tbl.ValueKind == JsonValueKind.Object)
                        foreach (var p in tbl.EnumerateObject())
                            EquipNameIds[p.Name] = ReadPropTextRef(p.Value, "name");
            }
        }

        string prtsPath = Path.Combine(tablesDir, "PrtsAllItem.json");
        if (File.Exists(prtsPath))
        {
            using var doc = ParseFile(prtsPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
                foreach (var p in doc.RootElement.EnumerateObject())
                    PrtsNameIds[p.Name] = ReadPropTextRef(p.Value, "name");
        }
    }

    internal static JsonDocument? ParseFile(string path)
    {
        try { return JsonDocument.Parse(File.ReadAllText(path)); }
        catch (JsonException) { return null; }
    }

    internal static string ReadPropTextRef(JsonElement obj, string propName) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(propName, out var el) ? ReadTextRef(el) : "";

    internal static string ReadTextRef(JsonElement el)
    {
        if (el.ValueKind == JsonValueKind.String) return el.GetString() ?? "";
        if (el.ValueKind != JsonValueKind.Object) return "";
        if (el.TryGetProperty("id", out var idEl) && idEl.ValueKind == JsonValueKind.String && idEl.GetString() is { Length: > 0 } id) return id;
        if (el.TryGetProperty("text", out var txtEl) && txtEl.ValueKind == JsonValueKind.String) return txtEl.GetString() ?? "";
        return "";
    }

    internal static List<string> ReadStringArray(JsonElement obj, string propName)
    {
        var list = new List<string>();
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(propName, out var arr) || arr.ValueKind != JsonValueKind.Array) return list;
        foreach (var el in arr.EnumerateArray())
            if (el.ValueKind == JsonValueKind.String && el.GetString() is { Length: > 0 } s) list.Add(s);
        return list;
    }

    internal sealed record DungeonSeriesInfo(string SeriesId, string NameId, List<string> IncludeDungeonIds, List<string> RewardIds);
    internal sealed record NpcTableInfo(string NpcId, string NameId, string DialogSelector, List<string> EnvTalkIds);
    internal sealed record EnemyTableInfo(string EnemyId, string TemplateId, string NameId);
    internal sealed record ItemMetaInfo(string NameId, List<string> ObtainWayIds);
    internal sealed record MailTemplateInfo(string TemplateId, string TitleId, string RewardId, string SenderId);
    internal sealed record BlocInfo(string BlocId, string NameId, string EngName, List<string> RewardIds);
    internal sealed record ContractInfo(string ContractId, string NameId, List<string> NeededItems, List<string> RewardItems, List<string> OrderIds);
    internal sealed record RadioInfo(string RadioId, string FirstLineId, List<string> ActorIds);
    internal sealed record FactoryCraftRef(string Kind, string FormulaId, List<string> Ingredients, List<string> Outcomes);
}
