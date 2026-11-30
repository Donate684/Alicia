using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reconcile only demonstrably owned items and player-placed building beacons.
/// Preserves historical discovery; knowing a recipe alone never discovers its products.</summary>
public static class OwnedItemDiscovery
{
    public static List<uint> Reconcile(InventoryManager inventory, BitsetManager bits, TableAssetsLoader tables)
    {
        var save = inventory.ExportSave();
        var ids = save.BagGrids.Where(g => g.Count > 0).Select(g => g.Id)
            .Concat(save.SpecialItems.Where(p => p.Value > 0).Select(p => p.Key))
            .Concat(save.MissionItems.Where(p => p.Value > 0).Select(p => p.Key))
            .Concat(save.FactoryItems.Where(p => p.Value > 0).Select(p => p.Key))
            .Concat(save.Weapons.Select(w => w.TemplateId)).Concat(save.Equips.Select(e => e.TemplateId))
            .Concat(save.Gems.Select(g => g.TemplateId)).ToHashSet(StringComparer.Ordinal);
        foreach (var n in save.FactoryNodes.Where(n => n.NodeId != 1 && n.InstKey.Length == 0 && n.RepairId.Length == 0))
            if (tables.TryGetBuildingItemId(n.TemplateId, out string beacon)) ids.Add(beacon);
        var added = ids.Where(tables.ItemNumericIds.ContainsKey).Select(id => tables.ItemNumericIds[id])
            .Where(id => !bits.Contains((int)BitsetType.FoundItem, id)).Distinct().Order().ToList();
        bits.Set((int)BitsetType.FoundItem, added);
        return added;
    }
}
