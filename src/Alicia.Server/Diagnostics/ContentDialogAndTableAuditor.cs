using System.Text.Json;
using Alicia.Server.Data;

namespace Alicia.Server.Diagnostics;

internal static class ContentDialogAndTableAuditor
{
    public static List<AuditDialogEntry> AnalyzeDialogs(
        string assetsRoot,
        TableAssetsLoader tables,
        ContentSupplementalTables extra,
        IReadOnlyList<AuditMissionEntry> missions,
        IReadOnlyList<AuditScriptEntry> scripts)
    {
        var missionMap = missions.ToDictionary(m => m.MissionId, StringComparer.OrdinalIgnoreCase);
        var refsByDialog = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in missions)
        {
            foreach (var q in m.Quests)
                foreach (string dlg in q.DialogIds)
                    Add(refsByDialog, dlg, new(ProvenanceTags.Catalog, "QuestObjective/Completion", m.MissionId, "mission", $"{q.QuestId} ({m.Reachability})"));
        }

        foreach (var s in scripts)
        {
            foreach (string dlg in s.DialogIds)
                Add(refsByDialog, dlg, new(ProvenanceTags.LevelData, "StartDialogAction", $"{s.SceneId}/{s.ScriptId}", "script", s.Reachability));
        }

        var result = new List<AuditDialogEntry>();
        string dialogDir = Path.Combine(assetsRoot, "config", "dialog");
        if (!Directory.Exists(dialogDir)) return result;

        foreach (string path in Directory.EnumerateFiles(dialogDir, "*.json").Order(StringComparer.Ordinal))
        {
            string dialogId = Path.GetFileNameWithoutExtension(path);
            int dialogType = 0;
            var npcIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var hideActors = new List<string>();
            var privateActors = new List<string>();

            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("derivedData", out var dd) && dd.ValueKind == JsonValueKind.Object)
                {
                    if (dd.TryGetProperty("_dialogType", out var dt) && dt.TryGetInt32(out int dtv)) dialogType = dtv;
                    if (dd.TryGetProperty("actors", out var acts) && acts.ValueKind == JsonValueKind.Array)
                        foreach (var a in acts.EnumerateArray())
                            if (a.TryGetProperty("actorId", out var aid) && aid.GetString() is { Length: > 0 } s) npcIds.Add(s);
                    if (dd.TryGetProperty("hideActors", out var hacts) && hacts.ValueKind == JsonValueKind.Array)
                        foreach (var a in hacts.EnumerateArray())
                            if (a.TryGetProperty("actorId", out var aid) && aid.GetString() is { Length: > 0 } s) hideActors.Add(s);
                    if (dd.TryGetProperty("privateActors", out var pacts) && pacts.ValueKind == JsonValueKind.Array)
                        foreach (var a in pacts.EnumerateArray())
                            if (a.TryGetProperty("templateId", out var tid) && tid.GetString() is { Length: > 0 } s) privateActors.Add(s);
                }
            }
            catch (JsonException) { }

            var refs = new List<ProvenanceLink>(refsByDialog.GetValueOrDefault(dialogId) ?? []);
            if (tables.DialogSceneActors.TryGetValue(dialogId, out var dsa))
            {
                foreach (string nid in dsa.NpcIds) npcIds.Add(nid);
                refs.Add(new(ProvenanceTags.Table, "dialog_scene_actors", dsa.SourceBundle, "dialog-bundle", $"{dsa.NpcIds.Count} actor(s)"));
            }
            if (extra.DialogTrunkPrefixes.Contains(dialogId) || extra.DialogOptionPrefixes.Contains(dialogId))
                refs.Add(new(ProvenanceTags.Table, "Dialog.json", dialogId, "table", "Trunk/Option text entries present"));

            string reach = ContentReachability.OrphanedOrCut;
            if (refs.Any(r => r.TargetKind == "mission" && missionMap.GetValueOrDefault(r.TargetId)?.Reachability == ContentReachability.MainStoryChain) ||
                refs.Any(r => r.TargetKind == "script" && r.Detail == ContentReachability.MainStoryChain))
            {
                reach = ContentReachability.MainStoryChain;
            }
            else if (refs.Any(r => r.TargetKind is "mission" or "script" &&
                     (missionMap.GetValueOrDefault(r.TargetId)?.Reachability == ContentReachability.LinkedSideOrBranch ||
                      r.Detail == ContentReachability.LinkedSideOrBranch)))
            {
                reach = ContentReachability.LinkedSideOrBranch;
            }

            string? note = reach == ContentReachability.OrphanedOrCut
                ? (dialogId.Contains("test", StringComparison.OrdinalIgnoreCase)
                    ? $"Test dialog; {ProvenanceTags.Orphaned}"
                    : ProvenanceTags.Orphaned)
                : null;

            var npcNames = npcIds.Select(n => extra.ResolveName(extra.Npcs.GetValueOrDefault(n)?.NameId, n)).ToList();
            result.Add(new AuditDialogEntry(
                dialogId, Path.GetFileName(path), dialogType, reach, note,
                npcIds.Order(StringComparer.Ordinal).ToList(), npcNames,
                hideActors.Distinct(StringComparer.Ordinal).ToList(),
                privateActors.Distinct(StringComparer.Ordinal).ToList(),
                refs.Distinct().ToList(), extra.GetLuaMentions(dialogId)));
        }

        return result;
    }

    public static List<AuditTableContentEntry> AnalyzeTables(
        TableAssetsLoader tables,
        LevelDataLoader levels,
        ContentSupplementalTables extra,
        IReadOnlyList<AuditMissionEntry> missions,
        IReadOnlyList<AuditScriptEntry> scripts)
    {
        var itemSources = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var itemUsedBy = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var charSources = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var enemyUsedBy = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var prtsSources = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var radioUsedBy = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);
        var rewardUsedBy = new Dictionary<string, List<ProvenanceLink>>(StringComparer.OrdinalIgnoreCase);

        // Starter squad.
        Add(charSources, "chr_0003_endmin", new(ProvenanceTags.Table, "StarterSquad", "WorldSaveState.CreateNewStarter", "starter"));

        // Missions & quests.
        foreach (var m in missions)
        {
            if (m.TriggersOrContains.FirstOrDefault(l => l.Relation == "RewardId") is { } mRew)
                Add(rewardUsedBy, mRew.TargetId, new(ProvenanceTags.Catalog, "MissionReward", m.MissionId, "mission", m.Reachability));
            foreach (var q in m.Quests)
            {
                if (!string.IsNullOrEmpty(q.RewardId))
                    Add(rewardUsedBy, q.RewardId, new(ProvenanceTags.Catalog, "QuestReward", q.QuestId, "quest", m.Reachability));
                foreach (string ch in q.CharacterRewardIds)
                    Add(charSources, ch, new(ProvenanceTags.Catalog, "CharacterReward", q.QuestId, "quest", m.Reachability));
                foreach (string item in q.ItemIds)
                    Add(itemUsedBy, item, new(ProvenanceTags.Catalog, "QuestCondition", q.QuestId, "quest"));
            }
        }

        // Dungeons & series.
        foreach (var d in tables.Dungeons.Values)
        {
            if (!string.IsNullOrEmpty(d.RewardId))
                Add(rewardUsedBy, d.RewardId, new(ProvenanceTags.Table, "DungeonReward", d.DungeonId, "dungeon"));
            foreach (string eid in d.EnemyIds)
                Add(enemyUsedBy, eid, new(ProvenanceTags.Table, "DungeonEnemy", d.DungeonId, "dungeon"));
            foreach (string pid in extra.DungeonProbRewards.GetValueOrDefault(d.DungeonId) ?? [])
                Add(itemSources, pid, new(ProvenanceTags.Table, "DungeonProbReward", d.DungeonId, "dungeon"));
        }
        foreach (var ser in extra.DungeonSeries.Values)
            foreach (string rid in ser.RewardIds)
                Add(itemSources, rid, new(ProvenanceTags.Table, "DungeonSeriesReward", ser.SeriesId, "dungeon-series"));

        // Level data interactives, enemies, doodads, PRTS.
        foreach (var sc in levels.Scenes.Values)
        {
            foreach (var en in sc.Enemies)
                Add(enemyUsedBy, en.EntityDataIdKey, new(ProvenanceTags.LevelData, "SceneEnemy", $"{sc.SceneId}/{en.LevelLogicId}", "entity"));
            foreach (var inter in sc.Interactives)
            {
                foreach (var prop in inter.Properties)
                    foreach (var v in prop.Value?.ValueArray ?? [])
                    {
                        if (string.IsNullOrEmpty(v.ValueString)) continue;
                        string s = v.ValueString;
                        if (s.StartsWith("reward_", StringComparison.Ordinal))
                            Add(rewardUsedBy, s, new(ProvenanceTags.LevelData, "InteractiveReward", $"{sc.SceneId}/{inter.LevelLogicId}", "entity"));
                        else if (s.StartsWith("picks_", StringComparison.Ordinal))
                        {
                            foreach (var b in tables.ResolveDoodadBundles(s))
                                Add(itemSources, b.Id, new(ProvenanceTags.LevelData, "Doodad", $"{sc.SceneId}/{inter.LevelLogicId}", s));
                        }
                        else if (prop.Key == "prts_id")
                            Add(prtsSources, s, new(ProvenanceTags.LevelData, "InteractivePrts", $"{sc.SceneId}/{inter.LevelLogicId}", "entity"));
                    }
            }
        }

        // Scripts (radios & UnlockPrts).
        foreach (var sc in scripts)
        {
            foreach (string r in sc.RadioIds) Add(radioUsedBy, r, new(ProvenanceTags.LevelData, "PlayRadio", $"{sc.SceneId}/{sc.ScriptId}", "script", sc.Reachability));
            foreach (string p in sc.PrtsIds) Add(prtsSources, p, new(ProvenanceTags.LevelData, "UnlockPrts", $"{sc.SceneId}/{sc.ScriptId}", "script", sc.Reachability));
        }

        // Mail & Bloc & Contracts & Repairs & Collectables & Factory.
        foreach (var mail in extra.MailTemplates.Values)
            if (!string.IsNullOrEmpty(mail.RewardId))
                Add(rewardUsedBy, mail.RewardId, new(ProvenanceTags.Table, "MailTemplate", mail.TemplateId, "mail"));
        foreach (var bloc in extra.Blocs.Values)
            foreach (string rid in bloc.RewardIds)
                Add(rewardUsedBy, rid, new(ProvenanceTags.Table, "BlocLevelReward", bloc.BlocId, "bloc"));
        foreach (string item in extra.BlocShopItems)
            Add(itemSources, item, new(ProvenanceTags.Table, "BlocShop", "Bloc.blocShopItemTable", "shop"));
        foreach (var ord in extra.FactoryOrders.Values)
            if (!string.IsNullOrEmpty(ord.RewardId))
                Add(rewardUsedBy, ord.RewardId, new(ProvenanceTags.Table, "FactoryOrder", ord.ContractId, "contract"));
        foreach (var c in extra.Contracts.Values)
        {
            foreach (string i in c.NeededItems) Add(itemUsedBy, i, new(ProvenanceTags.Table, "ContractNeeded", c.ContractId, "contract"));
            foreach (string i in c.RewardItems) Add(itemSources, i, new(ProvenanceTags.Table, "ContractReward", c.ContractId, "contract"));
        }
        foreach (string item in extra.SceneCollectables)
            Add(itemSources, item, new(ProvenanceTags.Table, "SceneCollectable", "SceneCollectableItemTable", "table"));
        foreach (string item in tables.FactoryConst.DefaultKnowingItems)
            Add(itemSources, item, new(ProvenanceTags.Table, "DefaultKnowingItem", "FactoryConst", "table"));
        foreach (var rep in tables.FactoryRepairs.Values)
            foreach (var cost in rep.CostItems)
                Add(itemUsedBy, cost.Id, new(ProvenanceTags.Table, "FactoryRepairCost", rep.Id, "repair"));

        // Rewards -> Items (only attribute if reward itself is referenced, or mark unreferenced reward).
        foreach (var (rid, rew) in tables.Rewards)
        {
            bool used = rewardUsedBy.ContainsKey(rid);
            foreach (var b in rew.ItemBundles)
                Add(itemSources, b.Id, new(ProvenanceTags.Table, used ? "RewardTable" : "UnlinkedRewardTable", rid, "reward", used ? "" : "reward has no incoming link"));
        }
        foreach (var (rid, itemIds) in extra.RewardDrops)
            foreach (string id in itemIds)
                Add(itemSources, id, new(ProvenanceTags.Table, "RewardDropTable", rid, "drop-table"));

        // Factory crafting & tech tree.
        foreach (var mc in tables.ManualCrafts.Values)
        {
            foreach (var i in mc.Ingredients) Add(itemUsedBy, i.Id, new(ProvenanceTags.Table, "ManualCraftIn", mc.Id, "formula"));
            foreach (var o in mc.Outcomes) Add(itemSources, o.Id, new(ProvenanceTags.Table, "ManualCraftOut", mc.Id, "formula"));
        }
        foreach (var wc in tables.WorkshopCrafts.Values)
        {
            foreach (var i in wc.Ingredients) Add(itemUsedBy, i.Id, new(ProvenanceTags.Table, "WorkshopCraftIn", wc.Id, "formula"));
            foreach (var o in wc.Outcomes) Add(itemSources, o.Id, new(ProvenanceTags.Table, "WorkshopCraftOut", wc.Id, "formula"));
        }
        foreach (var pc in tables.ProcessorCrafts.Values)
        {
            foreach (var i in pc.Ingredients) Add(itemUsedBy, i.Id, new(ProvenanceTags.Table, "ProcessorCraftIn", pc.Id, "formula"));
            if (pc.Outcome != null) Add(itemSources, pc.Outcome.Id, new(ProvenanceTags.Table, "ProcessorCraftOut", pc.Id, "formula"));
        }
        foreach (var fc in extra.ExtraFactoryCrafts)
        {
            foreach (string i in fc.Ingredients) Add(itemUsedBy, i, new(ProvenanceTags.Table, fc.Kind + "In", fc.FormulaId, "formula"));
            foreach (string o in fc.Outcomes) Add(itemSources, o, new(ProvenanceTags.Table, fc.Kind + "Out", fc.FormulaId, "formula"));
        }
        foreach (var tech in tables.FactoryTechNodes.Values)
        {
            foreach (var c in tech.CostItems) Add(itemUsedBy, c.Id, new(ProvenanceTags.Table, "TechCost", tech.TechId, "tech"));
            foreach (var r in tech.UnlockReward) Add(itemSources, r.ItemId, new(ProvenanceTags.Table, "TechReward", tech.TechId, "tech"));
        }
        foreach (var bpu in extra.BuildingPanelUnlocks)
            foreach (var (qid, rid) in bpu.Value)
                if (!string.IsNullOrEmpty(rid))
                    Add(radioUsedBy, rid, new(ProvenanceTags.Table, "BuildingPanelUnlock", $"{bpu.Key}/{qid}", "building"));

        // Materialize entries across all requested tables.
        var entries = new List<AuditTableContentEntry>();
        void Emit(string category, string id, string name, Dictionary<string, List<ProvenanceLink>>? srcMap, Dictionary<string, List<ProvenanceLink>>? useMap)
        {
            var srcs = srcMap?.GetValueOrDefault(id)?.Distinct().ToList() ?? [];
            var uses = useMap?.GetValueOrDefault(id)?.Distinct().ToList() ?? [];
            bool hasActiveSource = srcs.Any(s => s.Relation != "UnlinkedRewardTable") || uses.Count > 0;
            string reach = hasActiveSource ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut;
            string? note = hasActiveSource ? null : ProvenanceTags.Orphaned;
            entries.Add(new(category, id, name, reach, note, srcs, uses, extra.GetLuaMentions(id)));
        }

        foreach (var (id, ch) in tables.Characters.OrderBy(x => x.Key, StringComparer.Ordinal))
            Emit("Character", id, extra.ResolveName(extra.CharacterNameIds.GetValueOrDefault(id), ch.EngName), charSources, null);

        foreach (var (id, en) in extra.Enemies.OrderBy(x => x.Key, StringComparer.Ordinal))
            Emit("Enemy", id, extra.ResolveName(en.NameId, id), null, enemyUsedBy);

        foreach (var id in tables.Weapons.Keys.Order(StringComparer.Ordinal))
            Emit("Weapon", id, extra.ResolveName(extra.ItemMeta.GetValueOrDefault(id)?.NameId, id), itemSources, itemUsedBy);

        foreach (var id in tables.Equips.Keys.Order(StringComparer.Ordinal))
            Emit("Equip", id, extra.ResolveName(extra.EquipNameIds.GetValueOrDefault(id), id), itemSources, itemUsedBy);

        foreach (var id in tables.Items.Keys.Order(StringComparer.Ordinal))
            if (!tables.Weapons.ContainsKey(id) && !tables.Equips.ContainsKey(id) && !tables.Characters.ContainsKey(id))
                Emit("Item", id, extra.ResolveName(extra.ItemMeta.GetValueOrDefault(id)?.NameId, id), itemSources, itemUsedBy);

        foreach (var id in tables.PrtsEntries.Keys.Order(StringComparer.Ordinal))
            Emit("PRTS", id, extra.ResolveName(extra.PrtsNameIds.GetValueOrDefault(id), id), prtsSources, null);

        foreach (var (id, r) in extra.Radios.OrderBy(x => x.Key, StringComparer.Ordinal))
            Emit("Radio", id, extra.ResolveName(r.FirstLineId, id), null, radioUsedBy);

        foreach (var (id, mail) in extra.MailTemplates.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var lua = extra.GetLuaMentions(id);
            string reach = lua.Count > 0 ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut;
            entries.Add(new("Mail", id, extra.ResolveName(mail.TitleId, id), reach,
                reach == ContentReachability.OrphanedOrCut ? ProvenanceTags.Orphaned : null,
                string.IsNullOrEmpty(mail.RewardId) ? [] : [new(ProvenanceTags.Table, "GrantsReward", mail.RewardId, "reward")],
                [], lua));
        }

        foreach (var (id, bloc) in extra.Blocs.OrderBy(x => x.Key, StringComparer.Ordinal))
            entries.Add(new("Bloc", id, extra.ResolveName(bloc.NameId, bloc.EngName),
                extra.BlocMissions.Count > 0 ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut,
                null, [], [], extra.GetLuaMentions(id)));

        foreach (var (id, c) in extra.Contracts.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var lua = extra.GetLuaMentions(id);
            bool used = extra.FactoryOrders.Values.Any(o => string.Equals(o.ContractId, id, StringComparison.OrdinalIgnoreCase));
            entries.Add(new("Contract", id, extra.ResolveName(c.NameId, id),
                used ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut,
                used ? null : ProvenanceTags.Orphaned, [], [], lua));
        }

        foreach (var (id, tech) in tables.FactoryTechNodes.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            bool hasLink = tech.PreNode.Count > 0 || tech.UnlockReward.Count > 0 || tech.Action != null;
            entries.Add(new("FactoryTech", id, $"{id} ({tech.Layer})",
                hasLink ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut,
                hasLink ? null : ProvenanceTags.Orphaned, [], [], extra.GetLuaMentions(id)));
        }

        foreach (var (id, b) in tables.FactoryBuildings.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            bool hasNode = tables.FactoryNodeDefinitions.ContainsKey(id) || tables.FactoryBuildingToItem.ContainsKey(id);
            string bName = tables.FactoryBuildingToItem.TryGetValue(id, out string? itemId)
                ? extra.ResolveName(extra.ItemMeta.GetValueOrDefault(itemId)?.NameId, id)
                : id;
            entries.Add(new("FactoryBuilding", id, bName,
                hasNode ? ContentReachability.LinkedSideOrBranch : ContentReachability.OrphanedOrCut,
                hasNode ? null : $"type={b.Type}; {ProvenanceTags.Orphaned}", [], [], extra.GetLuaMentions(id)));
        }

        return entries;
    }

    private static void Add<TKey, TVal>(Dictionary<TKey, List<TVal>> dict, TKey key, TVal val) where TKey : notnull
    {
        if (!dict.TryGetValue(key, out var list)) dict[key] = list = [];
        list.Add(val);
    }
}
