using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Explicit story provisions. Never infer grants from arbitrary item objectives.</summary>
public static class FactoryQuestSupplies
{
    // Original dlg_e1m5q6 line29B1FD9F4792AE2A says the deployed box contains
    // supplies and suppressant. No original stack count is exported: restoring
    // exactly the objective minimum1 is an explicit partial-server policy.
    // Other basic supplies/counts remain unknown and are not invented here.
    private sealed record Supply(string Quest, string Scene, string Area, string Building, string Item, int Count);
    private static readonly Supply[] Rules =
    [new("mission_mai_e1m5_q#5", "map01_lv002", "buildingarea_e1m5_storagebox", "storager_1", "item_quest_e1m5_inhibit", 1)];

    public static bool Ensure(InventoryManager inventory, MissionManager missions, TableAssetsLoader tables, LevelDataLoader levels)
    {
        bool changed = false;
        foreach (var rule in Rules)
        {
            string claim = rule.Quest + ":" + rule.Item;
            if (!missions.IsQuestProcessing(rule.Quest) || inventory.FactorySupplyClaims.Contains(claim)) continue;
            var scene = levels.GetScene(rule.Scene);
            var area = scene?.Interactives.FirstOrDefault(a => a.EntityDataIdKey == "int_building_area" &&
                a.Properties.Any(p => p.Key == "area_id" && p.Value?.ValueArray.Any(v => v.ValueString == rule.Area) == true));
            if (area == null || !tables.FactoryStoragers.TryGetValue(rule.Building, out var storage)) continue;
            var node = inventory.FactoryNodes.FirstOrDefault(n => n.TemplateId == rule.Building && n.SceneName == rule.Scene &&
                n.WorldPosition is { } pos && SceneTriggerGeometry.Contains(area, new Vector(pos.X, pos.Y, pos.Z)));
            if (node == null) continue;
            // Old saves with the medicine already owned must not receive a second copy.
            if (inventory.GetTotalCount(rule.Item) > 0 || inventory.FactoryNodes.Any(n =>
                    n.GridBoxItems?.Any(i => i.ItemId == rule.Item && i.Count > 0) == true))
            {
                changed |= inventory.FactorySupplyClaims.Add(claim);
                continue;
            }
            var cells = node.GridBoxItems ?? Enumerable.Range(0, storage.Capacity).Select(_ => new SavedFactoryStorageItem()).ToList();
            var empty = cells.FirstOrDefault(i => i.Count == 0);
            if (cells.Count != storage.Capacity || empty == null) continue;
            empty.ItemId = rule.Item; empty.Count = rule.Count;
            node.GridBoxItems = cells;
            changed |= inventory.FactorySupplyClaims.Add(claim);
        }
        return changed;
    }
}
