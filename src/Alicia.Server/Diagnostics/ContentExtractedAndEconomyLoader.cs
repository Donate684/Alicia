using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Server.Diagnostics;

internal static class ContentExtractedAndEconomyLoader
{
    private static readonly Regex MentionRegex = new(
        @"\b(?:mission|episode|dlg|map01|tut01|dung01|chr|eny|item|wpn|radio|bloc|contract|nar|npc|slctr)_[A-Za-z0-9_#]+\b",
        RegexOptions.Compiled);

    public static void LoadProgressionTables(ContentSupplementalTables target, string tablesDir)
    {
        LoadMail(target, tablesDir);
        LoadBloc(target, tablesDir);
        LoadContractsAndRadios(target, tablesDir);
        LoadDropsAndCollectables(target, tablesDir);
        LoadFactoryExtras(target, tablesDir);
    }

    public static void LoadOptionalExtracted(ContentSupplementalTables target, string assetsRoot)
    {
        string? extractedRoot = ResolveOptionalExtractedRoot(assetsRoot);
        if (extractedRoot == null) return;

        string luaDir = Path.Combine(extractedRoot, "luascripts");
        if (Directory.Exists(luaDir))
        {
            target.HasExtractedLua = true;
            foreach (string file in Directory.EnumerateFiles(luaDir, "*.*", SearchOption.AllDirectories))
            {
                string rel = Path.GetRelativePath(luaDir, file).Replace('\\', '/');
                string content = File.ReadAllText(file);
                foreach (Match m in MentionRegex.Matches(content))
                {
                    if (!target.LuaMentions.TryGetValue(m.Value, out var files))
                        target.LuaMentions[m.Value] = files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    if (files.Count < 16) files.Add(rel);
                }
            }
        }

        string gameDataDir = Path.Combine(extractedRoot, "gamedata");
        if (Directory.Exists(gameDataDir))
        {
            target.HasExtractedGameData = true;
            foreach (string file in Directory.EnumerateFiles(gameDataDir, "*.json", SearchOption.AllDirectories))
            {
                string rel = Path.GetRelativePath(gameDataDir, file).Replace('\\', '/');
                if (!rel.Contains("devonly", StringComparison.OrdinalIgnoreCase) &&
                    !rel.Contains("test", StringComparison.OrdinalIgnoreCase)) continue;
                string sceneId = Path.GetFileNameWithoutExtension(file);
                if (sceneId.StartsWith("[dev]", StringComparison.OrdinalIgnoreCase)) sceneId = sceneId[5..];
                if (!target.SceneGameDataTags.TryGetValue(sceneId, out var tags))
                    target.SceneGameDataTags[sceneId] = tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                tags.Add(rel);
            }
        }
    }

    internal static string? ResolveOptionalExtractedRoot(string assetsRoot)
    {
        string? parent = Directory.GetParent(Path.GetFullPath(assetsRoot))?.FullName;
        for (int i = 0; i < 4 && parent != null; i++)
        {
            string candidate = Path.Combine(parent, "extracted");
            if (Directory.Exists(candidate)) return candidate;
            parent = Directory.GetParent(parent)?.FullName;
        }
        return null;
    }

    private static void LoadMail(ContentSupplementalTables target, string tablesDir)
    {
        string mailPath = Path.Combine(tablesDir, "Mail.json");
        if (!File.Exists(mailPath)) return;
        using var doc = ContentSupplementalTables.ParseFile(mailPath);
        if (doc == null || !doc.RootElement.TryGetProperty("mailTemplateTable", out var mt) || mt.ValueKind != JsonValueKind.Object) return;
        foreach (var p in mt.EnumerateObject())
        {
            string rewardId = p.Value.TryGetProperty("rewardId", out var r) ? r.GetString() ?? "" : "";
            string senderId = p.Value.TryGetProperty("senderId", out var s) ? s.GetString() ?? "" : "";
            target.MailTemplates[p.Name] = new(p.Name, ContentSupplementalTables.ReadPropTextRef(p.Value, "title"), rewardId, senderId);
        }
    }

    private static void LoadBloc(ContentSupplementalTables target, string tablesDir)
    {
        string blocPath = Path.Combine(tablesDir, "Bloc.json");
        if (!File.Exists(blocPath)) return;
        using var doc = ContentSupplementalTables.ParseFile(blocPath);
        if (doc == null) return;

        if (doc.RootElement.TryGetProperty("blocMissionTable", out var bmt) && bmt.ValueKind == JsonValueKind.Object)
            foreach (var p in bmt.EnumerateObject()) target.BlocMissions.Add(p.Name);

        if (doc.RootElement.TryGetProperty("blocShopItemTable", out var bst) && bst.ValueKind == JsonValueKind.Object)
        {
            foreach (var shop in bst.EnumerateObject())
                if (shop.Value.TryGetProperty("map", out var map) && map.ValueKind == JsonValueKind.Object)
                    foreach (var lv in map.EnumerateObject())
                        if (lv.Value.TryGetProperty("list", out var list) && list.ValueKind == JsonValueKind.Array)
                            foreach (var entry in list.EnumerateArray())
                                if (entry.TryGetProperty("itemId", out var iid) && iid.GetString() is { Length: > 0 } id)
                                    target.BlocShopItems.Add(id);
        }

        if (doc.RootElement.TryGetProperty("blocTable", out var bt) && bt.ValueKind == JsonValueKind.Object)
        {
            foreach (var p in bt.EnumerateObject())
            {
                var rewards = new List<string>();
                if (p.Value.TryGetProperty("levelData", out var ld) && ld.ValueKind == JsonValueKind.Object)
                    foreach (var lv in ld.EnumerateObject())
                        if (lv.Value.TryGetProperty("rewardId", out var rid) && rid.GetString() is { Length: > 0 } rs)
                            rewards.Add(rs);
                string eng = p.Value.TryGetProperty("engName", out var en) ? en.GetString() ?? "" : "";
                target.Blocs[p.Name] = new(p.Name, ContentSupplementalTables.ReadPropTextRef(p.Value, "name"), eng, rewards);
            }
        }
    }

    private static void LoadContractsAndRadios(ContentSupplementalTables target, string tablesDir)
    {
        string contractPath = Path.Combine(tablesDir, "ContractTable.json");
        if (File.Exists(contractPath))
        {
            using var doc = ContentSupplementalTables.ParseFile(contractPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
                foreach (var p in doc.RootElement.EnumerateObject())
                    target.Contracts[p.Name] = new(p.Name, ContentSupplementalTables.ReadPropTextRef(p.Value, "contractName"),
                        ContentSupplementalTables.ReadStringArray(p.Value, "neededItems"),
                        ContentSupplementalTables.ReadStringArray(p.Value, "rewardItems"),
                        ContentSupplementalTables.ReadStringArray(p.Value, "orderIdGroup"));
        }

        string radioPath = Path.Combine(tablesDir, "RadioTable.json");
        if (File.Exists(radioPath))
        {
            using var doc = ContentSupplementalTables.ParseFile(radioPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    var actors = new List<string>();
                    string firstLineId = "";
                    if (p.Value.TryGetProperty("radioSingleDataList", out var arr) && arr.ValueKind == JsonValueKind.Array)
                        foreach (var item in arr.EnumerateArray())
                        {
                            if (item.TryGetProperty("actorId", out var a) && a.GetString() is { Length: > 0 } s) actors.Add(s);
                            if (string.IsNullOrEmpty(firstLineId)) firstLineId = ContentSupplementalTables.ReadPropTextRef(item, "radioText");
                        }
                    target.Radios[p.Name] = new(p.Name, firstLineId, actors.Distinct(StringComparer.Ordinal).ToList());
                }
            }
        }
    }

    private static void LoadDropsAndCollectables(ContentSupplementalTables target, string tablesDir)
    {
        string dropPath = Path.Combine(tablesDir, "RewardDropTable.json");
        if (File.Exists(dropPath))
        {
            using var doc = ContentSupplementalTables.ParseFile(dropPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
                foreach (var p in doc.RootElement.EnumerateObject())
                    target.RewardDrops[p.Name] = ContentSupplementalTables.ReadStringArray(p.Value, "itemIds");
        }

        string collectPath = Path.Combine(tablesDir, "SceneCollectableItemTable.json");
        if (File.Exists(collectPath))
        {
            using var doc = ContentSupplementalTables.ParseFile(collectPath);
            if (doc?.RootElement.ValueKind == JsonValueKind.Object)
                foreach (var p in doc.RootElement.EnumerateObject())
                    if (p.Value.TryGetProperty("itemList", out var list) && list.ValueKind == JsonValueKind.Array)
                        foreach (var entry in list.EnumerateArray())
                            if (entry.TryGetProperty("itemId", out var iid) && iid.GetString() is { Length: > 0 } id)
                                target.SceneCollectables.Add(id);
        }
    }

    private static void LoadFactoryExtras(ContentSupplementalTables target, string tablesDir)
    {
        string path = Path.Combine(tablesDir, "FactoryTable.json");
        if (!File.Exists(path)) return;
        using var doc = ContentSupplementalTables.ParseFile(path);
        if (doc == null) return;
        var root = doc.RootElement;

        if (root.TryGetProperty("machineCraftData", out var mc) && mc.ValueKind == JsonValueKind.Object)
            foreach (var p in mc.EnumerateObject())
                target.ExtraFactoryCrafts.Add(new("machineCraft", p.Name,
                    ReadBundleGroups(p.Value, "ingredients"), ReadBundleGroups(p.Value, "outcomes")));

        if (root.TryGetProperty("manufactCraftData", out var mfg) && mfg.ValueKind == JsonValueKind.Object)
            foreach (var p in mfg.EnumerateObject())
            {
                var ins = ReadSimpleIdList(p.Value, "ingredients");
                var outs = new List<string>();
                if (p.Value.TryGetProperty("outcome", out var o) && o.TryGetProperty("id", out var oid) && oid.GetString() is { Length: > 0 } s) outs.Add(s);
                target.ExtraFactoryCrafts.Add(new("manufactCraft", p.Name, ins, outs));
            }

        if (root.TryGetProperty("buildingPanelUnlockData", out var bpu) && bpu.ValueKind == JsonValueKind.Object)
            foreach (var p in bpu.EnumerateObject())
            {
                var list = new List<(string, string)>();
                if (p.Value.TryGetProperty("list", out var arr) && arr.ValueKind == JsonValueKind.Array)
                    foreach (var row in arr.EnumerateArray())
                    {
                        string q = row.TryGetProperty("questId", out var qe) ? qe.GetString() ?? "" : "";
                        string r = row.TryGetProperty("radioId", out var re) ? re.GetString() ?? "" : "";
                        if (!string.IsNullOrEmpty(q) || !string.IsNullOrEmpty(r)) list.Add((q, r));
                    }
                target.BuildingPanelUnlocks[p.Name] = list;
            }

        if (root.TryGetProperty("orderData", out var od) && od.ValueKind == JsonValueKind.Object)
            foreach (var p in od.EnumerateObject())
            {
                string cid = p.Value.TryGetProperty("contractId", out var c) ? c.GetString() ?? "" : "";
                string rid = p.Value.TryGetProperty("rewardId", out var r) ? r.GetString() ?? "" : "";
                target.FactoryOrders[p.Name] = (cid, rid);
            }

        if (root.TryGetProperty("seedItemData", out var sd) && sd.ValueKind == JsonValueKind.Object)
            foreach (var p in sd.EnumerateObject())
                if (p.Value.TryGetProperty("doodadId", out var d) && d.GetString() is { Length: > 0 } ds)
                    target.SeedItemToDoodad[p.Name] = ds;

        if (root.TryGetProperty("recyclerProductData", out var rp) && rp.ValueKind == JsonValueKind.Object)
            foreach (var p in rp.EnumerateObject()) target.RecyclerProducts.Add(p.Name);
    }

    private static List<string> ReadSimpleIdList(JsonElement obj, string propName)
    {
        var list = new List<string>();
        if (!obj.TryGetProperty(propName, out var arr) || arr.ValueKind != JsonValueKind.Array) return list;
        foreach (var el in arr.EnumerateArray())
            if (el.TryGetProperty("id", out var id) && id.GetString() is { Length: > 0 } s) list.Add(s);
        return list;
    }

    private static List<string> ReadBundleGroups(JsonElement obj, string propName)
    {
        var list = new List<string>();
        if (!obj.TryGetProperty(propName, out var arr) || arr.ValueKind != JsonValueKind.Array) return list;
        foreach (var grp in arr.EnumerateArray()) list.AddRange(ReadSimpleIdList(grp, "group"));
        return list;
    }
}
