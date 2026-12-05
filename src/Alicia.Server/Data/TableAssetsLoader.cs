using System.Text.Json;
using Alicia.Core.Server;

namespace Alicia.Server.Data;

/// <summary>
/// Loads core game asset tables (Character, SkillPatchTable, Weapon, Equip, Item, RewardTable)
/// from assets/tables/*.json.
/// </summary>
public sealed partial class TableAssetsLoader
{
    public Dictionary<string, uint> ItemNumericIds { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, CharacterDef> Characters { get; } = new(StringComparer.OrdinalIgnoreCase);
    public CharacterConstDef CharacterConst { get; private set; } = new();
    public Dictionary<string, SkillPatchBundleDef> SkillPatches { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<SkillPatchBundleDef>> CharSkillBundles { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, WeaponDef> Weapons { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ulong> WeaponExpItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, WeaponUpgradeSumDef> WeaponUpgradeSums { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, WeaponBreakthroughDef> WeaponBreakthroughs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EquipDef> Equips { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EquipTierDef> EquipTiers { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, ItemDef> Items { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, MachineBlueprintItemDef> MachineBlueprintItems { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, ItemUseDef> ItemUses { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<(string ItemId, long Count)>> SubmitItems { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, long> CharExpItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, RewardDef> Rewards { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal EtherTable Ether { get; private set; } = new();
    internal HashSet<string> CollectionMapIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal Dictionary<string, SceneCollectionTableEntry> SceneCollectionItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, DoodadDef> Doodads { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ManualCraftFormulaDef> ManualCrafts { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ManufactureFormulaDef> ManufactureCrafts { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, WorkshopCraftFormulaDef> WorkshopCrafts { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ProcessorCraftFormulaDef> ProcessorCrafts { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, FactoryBuildingDef> FactoryBuildings { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> FactoryBuildingToItem { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ulong> SceneIds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, MapMarkInsDef> MapMarks { get; } = new(StringComparer.OrdinalIgnoreCase);
    public FactoryConstDef FactoryConst { get; private set; } = new();
    public Dictionary<string, FactoryMapRegionDef> FactoryMapRegions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public FacRecyclerConstDef FacRecyclerConst { get; private set; } = new();
    internal Dictionary<string, RecyclerMaterialDef> RecyclerMaterials { get; private set; } = [];
    internal IReadOnlyList<string> RecyclerProducts { get; private set; } = [];
    internal Dictionary<string, FactorySkillDef> FactorySkills { get; private set; } = [];
    internal Dictionary<string, FactoryStaffSlotsDef> FactoryStaffSlots { get; private set; } = [];
    public FacSkillConstDef FacSkillConst { get; private set; } = new();
    public MissionConfigLoader Missions { get; } = new();
    public GuideConfigLoader Guides { get; private set; } = new();

    public ulong GetSceneId(string sceneName) =>
        SceneIds.TryGetValue(sceneName, out ulong id) ? id : 0;

    public void LoadFromAssets(string? assetsRoot = null, Action<string, string, string>? log = null)
    {
        string root = assetsRoot ?? LevelDataLoader.ResolveAssetsRoot();
        string tablesDir = Path.Combine(root, "tables");

        if (!AssetFs.DirectoryExists(tablesDir))
        {
            log?.Invoke("WARN", "Assets", $"tables directory not found at '{tablesDir}'.");
            return;
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        LoadDungeonConst(tablesDir, options, log);
        LoadDialogSceneActors(root, options, log);

        LoadCharacters(Path.Combine(tablesDir, "Character.json"), options, log);
        LoadSkills(Path.Combine(tablesDir, "SkillPatchTable.json"), options, log);
        LoadWeapons(Path.Combine(tablesDir, "Weapon.json"), options, log);
        LoadEquips(Path.Combine(tablesDir, "Equip.json"), options, log);
        LoadItems(Path.Combine(tablesDir, "Item.json"), options, log);
        LoadExchange(tablesDir, options, log);
        LoadDirect(Path.Combine(tablesDir, "RewardTable.json"), Rewards, options, log);
        Ether = LoadSingleton<EtherTable>(Path.Combine(tablesDir, "Ether.json"), options, log) ?? new();
        CollectionMapIds.Clear();
        SceneCollectionItems.Clear();
        LoadDirect(Path.Combine(tablesDir, "SceneCollectableItemTable.json"), SceneCollectionItems, options, log);
        CollectionMapIds.UnionWith(SceneCollectionItems.Keys);
        LoadEnemyDrops(tablesDir, options, log);
        LoadDoodads(Path.Combine(tablesDir, "Doodad.json"), options, log);
        LoadFactoryTable(Path.Combine(tablesDir, "FactoryTable.json"), options, log);
        LoadFactoryTechnology(tablesDir, options);
        LoadDirect(Path.Combine(tablesDir, "MapMarkInsTable.json"), MapMarks, options, log);
        LoadSceneIds(Path.Combine(tablesDir, "StrIdNumTable.json"), log);
        LoadItemWiki(tablesDir);
        LoadPrts(tablesDir, options, log);
        FactoryConst = LoadSingleton<FactoryConstDef>(Path.Combine(tablesDir, "FactoryConst.json"), options, log) ?? new FactoryConstDef();
        LoadDirect(Path.Combine(tablesDir, "FactoryMapTable.json"), FactoryMapRegions, options, log);
        FacRecyclerConst = LoadSingleton<FacRecyclerConstDef>(Path.Combine(tablesDir, "FacRecyclerConst.json"), options, log) ?? new FacRecyclerConstDef();
        FacSkillConst = LoadSingleton<FacSkillConstDef>(Path.Combine(tablesDir, "FacSkillConst.json"), options, log) ?? new FacSkillConstDef();
        LoadWorldTables(root, options, log);
        Missions.LoadFromAssetsRoot(root, log);
        var blocKills = LoadSingleton<Dictionary<string, BlocKillCondition>>(Path.Combine(root, "config", "bloc_kill_conditions.json"), options, log) ?? [];
        if (Missions.GetQuest(BlocRules.LivenessMissionId + "_q#1")?.Objectives.SingleOrDefault()?.Condition
            is { Type: "CheckCompletedBlocMissionNum" } stability)
            stability.TargetInt = BlocRules.MaxBlocMissionCompletedNum;
        foreach (string id in BlocMissionIds)
            if (Missions.Get(id) is { SceneId: { Length: > 0 } scene } mission)
                foreach (var objective in mission.Quests.SelectMany(q => q.Objectives))
                    SetBlocConditionScene(objective.Condition, scene);
        Guides = GuideConfigLoader.Load(root, log);

        log?.Invoke("SUCCESS", "Assets", $"Loaded tables: {Characters.Count} chars, {SkillPatches.Count} skills, {Weapons.Count} weapons, {Equips.Count} equips, {Items.Count} items, {Rewards.Count} rewards, {SceneIds.Count} scenes, {Missions.Count} missions.");

        void SetBlocConditionScene(ConditionDefinition? condition, string scene)
        {
            if (condition == null) return;
            if (string.IsNullOrEmpty(condition.SceneId)) condition.SceneId = scene;
            if (condition.Type == "CheckKillEnemySinceStartById" &&
                blocKills.GetValueOrDefault(condition.ConditionId) is { Count: > 0, Templates.Count: > 0 } kill)
            {
                condition.TargetInt = kill.Count;
                condition.EnemyTemplates = kill.Templates;
            }
            foreach (var child in condition.SubConditions) SetBlocConditionScene(child, scene);
        }
    }

    public CharAttributesDef? GetCharStats(string charId, int level, int breakStage)
    {
        if (!Characters.TryGetValue(charId, out var c)) return null;
        return c.Attributes.FirstOrDefault(a => a.Level == level && a.BreakStage == breakStage);
    }

    public int GetCharMaxLevel(string charId, int breakStage, int fallback = 20)
    {
        if (!Characters.TryGetValue(charId, out var c)) return fallback;
        var bd = c.BreakData.FirstOrDefault(b => b.BreakStage == breakStage);
        return bd?.MaxLevel ?? fallback;
    }

    public IReadOnlyList<SkillPatchBundleDef> GetCharSkills(string charId) =>
        CharSkillBundles.TryGetValue(charId, out var list) ? list : [];

    public int GetSkillMaxLevel(string charId, string skillId)
    {
        foreach (var bundle in GetCharSkills(charId))
        {
            if (bundle.Entries.Any(e => string.Equals(e.SkillId, skillId, StringComparison.Ordinal)))
                return bundle.Entries.Count > 0 ? bundle.Entries.Max(e => e.Level) : 1;
        }
        return 1;
    }

    public bool SkillExists(string charId, string skillId) =>
        GetCharSkills(charId).Any(b => b.Entries.Any(e => string.Equals(e.SkillId, skillId, StringComparison.Ordinal)));

    public string GetNormalSkillId(string charId)
    {
        foreach (var bundle in GetCharSkills(charId))
        {
            var first = bundle.Entries.FirstOrDefault();
            if (first != null && first.SkillId.Contains("normal_skill", StringComparison.OrdinalIgnoreCase))
                return first.SkillId;
        }
        return $"{charId}_normal_skill";
    }

    public WeaponDef? GetStarterWeaponForChar(int weaponType) => Weapons.Values
        .Where(weapon => weapon.WeaponType == weaponType)
        .OrderBy(weapon => weapon.Rarity)
        .ThenBy(weapon => weapon.WeaponId, StringComparer.Ordinal)
        .FirstOrDefault();

    public ulong GetWeaponEffectiveMaxLv(string weaponId, ulong breakthroughCount)
    {
        if (!Weapons.TryGetValue(weaponId, out var w)) return 1;
        if (!WeaponBreakthroughs.TryGetValue(w.BreakthroughTemplateId, out var bt))
            return (ulong)Math.Max(1, w.MaxLv);
        int idx = (int)breakthroughCount;
        return idx >= 0 && idx < bt.List.Count ? bt.List[idx].BreakthroughLv : (ulong)Math.Max(1, w.MaxLv);
    }

    public ulong GetWeaponMaxBreakthroughLv(string weaponId) =>
        Weapons.TryGetValue(weaponId, out var w) && WeaponBreakthroughs.TryGetValue(w.BreakthroughTemplateId, out var bt)
            ? (ulong)bt.List.Count
            : 0;

    public WeaponBreakthroughEntryDef? GetWeaponBreakthroughEntry(string weaponId, ulong nextShowLv)
    {
        if (!Weapons.TryGetValue(weaponId, out var w)) return null;
        if (!WeaponBreakthroughs.TryGetValue(w.BreakthroughTemplateId, out var bt)) return null;
        return bt.List.FirstOrDefault(e => e.BreakthroughShowLv == nextShowLv);
    }

    private void LoadCharacters(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var wrapper = JsonSerializer.Deserialize<CharacterTableWrapper>(AssetFs.ReadAllText(path), options);
            if (wrapper?.CharacterTable != null)
            {
                foreach (var (k, v) in wrapper.CharacterTable)
                    Characters[k] = v;
            }
            if (wrapper?.CharacterConst != null)
                CharacterConst = wrapper.CharacterConst;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'Character.json': {ex.Message}");
        }
    }

    private void LoadSkills(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, SkillPatchBundleDef>>(AssetFs.ReadAllText(path), options);
            if (dict == null) return;

            foreach (var (k, v) in dict)
                SkillPatches[k] = v;

            foreach (string charId in Characters.Keys)
            {
                var matched = new List<SkillPatchBundleDef>();
                foreach (var (skillKey, bundle) in SkillPatches)
                {
                    if (skillKey.StartsWith(charId, StringComparison.OrdinalIgnoreCase))
                        matched.Add(bundle);
                }
                CharSkillBundles[charId] = matched;
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'SkillPatchTable.json': {ex.Message}");
        }
    }

    private void LoadWeapons(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var w = JsonSerializer.Deserialize<WeaponTableWrapper>(AssetFs.ReadAllText(path), options);
            if (w == null) return;
            if (w.WeaponBasicTable != null)
                foreach (var (k, v) in w.WeaponBasicTable) Weapons[k] = v;
            if (w.WeaponExpItemTable != null)
                foreach (var e in w.WeaponExpItemTable.Values)
                    if (!string.IsNullOrEmpty(e.ExpItemId)) WeaponExpItems[e.ExpItemId] = e.ItemExp;
            if (w.WeaponUpgradeTemplateSumTable != null)
                foreach (var (k, v) in w.WeaponUpgradeTemplateSumTable) WeaponUpgradeSums[k] = v;
            if (w.WeaponBreakThroughTemplateTable != null)
                foreach (var (k, v) in w.WeaponBreakThroughTemplateTable) WeaponBreakthroughs[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'Weapon.json': {ex.Message}");
        }
    }

    private void LoadEquips(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var w = JsonSerializer.Deserialize<EquipTableWrapper>(AssetFs.ReadAllText(path), options);
            if (w == null) return;
            if (w.EquipBasicTable != null)
                foreach (var (k, v) in w.EquipBasicTable) Equips[k] = v;
            if (w.EquipTable != null)
                foreach (var (k, v) in w.EquipTable) Equips[k] = v;
            if (w.EquipTierTable != null)
                foreach (var (k, v) in w.EquipTierTable) EquipTiers[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'Equip.json': {ex.Message}");
        }
    }

    private void LoadItems(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var w = JsonSerializer.Deserialize<ItemTableWrapper>(AssetFs.ReadAllText(path), options);
            if (w == null) return;
            if (w.ItemTable != null)
                foreach (var (k, v) in w.ItemTable) Items[k] = v;
            MachineBlueprintItems.Clear();
            if (w.MachineBlueprintItems != null)
                foreach (var (id, blueprint) in w.MachineBlueprintItems)
                    MachineBlueprintItems[id] = blueprint;
            if (w.ExpItemDataMap != null)
                foreach (var (k, v) in w.ExpItemDataMap) CharExpItems[k] = v.ExpGain;
            if (w.UseItem != null)
                foreach (var (k, v) in w.UseItem) ItemUses[k] = v;
            if (w.SubmitItem != null)
            {
                foreach (var (k, v) in w.SubmitItem)
                {
                    var reqs = new List<(string ItemId, long Count)>();
                    foreach (var term in v.ParamData)
                    {
                        if (term.Type != 1 || term.ParamList.Count < 2) continue;
                        string? itemId = term.ParamList[0].ValueStringList?.FirstOrDefault();
                        int count = term.ParamList[1].ValueIntList?.FirstOrDefault() ?? 0;
                        if (!string.IsNullOrEmpty(itemId) && count > 0)
                            reqs.Add((itemId, count));
                    }
                    SubmitItems[k] = reqs;
                }
            }
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'Item.json': {ex.Message}");
        }
    }

    private void LoadDoodads(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var w = JsonSerializer.Deserialize<DoodadTableWrapper>(AssetFs.ReadAllText(path), options);
            if (w?.GeneralTable != null)
                foreach (var (k, v) in w.GeneralTable) Doodads[k] = v;
            if (w?.TreeTable != null)
                foreach (var (k, v) in w.TreeTable) Doodads[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'Doodad.json': {ex.Message}");
        }
    }

    private void LoadFactoryTable(string path, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var w = JsonSerializer.Deserialize<FactoryTableWrapper>(AssetFs.ReadAllText(path), options);
            if (w == null) return;
            RecyclerMaterials = w.RecyclerMaterialData;
            RecyclerProducts = w.RecyclerProductData.Keys.Where(Items.ContainsKey).Order(StringComparer.Ordinal).ToArray();
            FactorySkills = w.SkillData;
            FactoryStaffSlots = w.SpecialBuildingData;
            if (w.BuildingData != null)
                foreach (var (k, v) in w.BuildingData) FactoryBuildings[k] = v;
            if (w.BuildingItemMap != null)
                foreach (var (k, v) in w.BuildingItemMap)
                {
                    if (!string.IsNullOrEmpty(v.BuildingId) && !string.IsNullOrEmpty(v.ItemId))
                        FactoryBuildingToItem[v.BuildingId] = v.ItemId;
                }
            if (w.ManualCraftData != null)
                foreach (var (k, v) in w.ManualCraftData) ManualCrafts[k] = v;
            foreach (var (k, v) in w.ManufactCraftData) ManufactureCrafts[k] = v;
            if (w.WorkshopCraftData != null)
                foreach (var (k, v) in w.WorkshopCraftData) WorkshopCrafts[k] = v;
            if (w.ProcessorCraftData != null)
                foreach (var (k, v) in w.ProcessorCraftData) ProcessorCrafts[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load 'FactoryTable.json': {ex.Message}");
        }
    }

    public bool TryGetBuildingItemId(string buildingId, out string itemId) =>
        FactoryBuildingToItem.TryGetValue(buildingId, out itemId!);

    /// <summary>Resolves item drops for a doodad_id (e.g. picks_moss_1 -> reward_doodad_moss_1 -> 3x item_plant_moss_1).</summary>
    public List<RewardBundle> ResolveDoodadBundles(string doodadId)
    {
        if (string.IsNullOrWhiteSpace(doodadId)) return [];
        // Trees use an explicit reward reference; their visual variant number is not a reward suffix.
        if (Doodads.TryGetValue(doodadId, out var doodad) &&
            !string.IsNullOrEmpty(doodad.BreakedDropRewardId) &&
            Rewards.TryGetValue(doodad.BreakedDropRewardId, out var breakReward))
            return breakReward.ItemBundles;
        string suffix = doodadId.StartsWith("picks_", StringComparison.OrdinalIgnoreCase)
            ? doodadId["picks_".Length..]
            : doodadId;

        string[] candidates =
        [
            $"reward_doodad_{suffix}",
            $"reward_doodad_{suffix.Replace("_cluster_1", "", StringComparison.OrdinalIgnoreCase)}",
            $"reward_doodad_{suffix.Replace("tundra_", "", StringComparison.OrdinalIgnoreCase)}"
        ];

        foreach (string c in candidates)
        {
            if (Rewards.TryGetValue(c, out var r) && r.ItemBundles.Count > 0)
                return r.ItemBundles;
        }

        string? directItem = suffix switch
        {
            _ when Items.ContainsKey($"item_plant_{suffix}") => $"item_plant_{suffix}",
            _ when Items.ContainsKey($"item_{suffix}") => $"item_{suffix}",
            _ when suffix.StartsWith("trash_", StringComparison.OrdinalIgnoreCase) && Items.ContainsKey("item_trash_tundra_1") => "item_trash_tundra_1",
            _ => null
        };
        return directItem != null ? [new RewardBundle { Id = directItem, Count = 1 }] : [];
    }

    private void LoadSceneIds(string path, Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            using var doc = JsonDocument.Parse(AssetFs.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("item_id", out var itemIds) && itemIds.TryGetProperty("dic", out var itemDic))
                foreach (var item in itemDic.EnumerateObject())
                    if (item.Value.TryGetUInt32(out uint id)) ItemNumericIds[item.Name] = id;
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

    private static void LoadDirect<TEntry>(
        string path,
        Dictionary<string, TEntry> target,
        JsonSerializerOptions options,
        Action<string, string, string>? log)
    {
        if (!AssetFs.FileExists(path)) return;
        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, TEntry>>(AssetFs.ReadAllText(path), options);
            if (dict == null) return;
            foreach (var (k, v) in dict)
                target[k] = v;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load '{Path.GetFileName(path)}': {ex.Message}");
        }
    }

    private static T? LoadSingleton<T>(string path, JsonSerializerOptions options, Action<string, string, string>? log) where T : class
    {
        if (!AssetFs.FileExists(path)) return null;
        try
        {
            return JsonSerializer.Deserialize<T>(AssetFs.ReadAllText(path), options);
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"Failed to load '{Path.GetFileName(path)}': {ex.Message}");
            return null;
        }
    }
}
