using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryRepair
{
    public static SavedFactoryNode? FindNode(InventoryManager inventory, TableAssetsLoader tables, string repairId)
    {
        if (!tables.FactoryRepairs.TryGetValue(repairId, out var repair)) return null;
        var bound = inventory.FactoryNodes.Where(n => n.RepairId == repairId && n.SceneName == repair.LevelId &&
            n.TemplateId == repair.BuildingId).Take(2).ToList();
        if (bound.Count != 0) return bound.Count == 1 ? bound[0] : null;
        // A table row with no instance discriminator cannot distinguish multiple
        // same-template buildings. Never guess which of those buildings it owns.
        if (tables.FactoryRepairs.Values.Count(r => r.LevelId == repair.LevelId && r.BuildingId == repair.BuildingId) != 1)
            return null;
        var candidates = inventory.FactoryNodes.Where(n => n.NodeId != 1 && n.SceneName == repair.LevelId && n.TemplateId == repair.BuildingId).Take(2).ToList();
        return candidates.Count == 1 ? candidates[0] : null;
    }

    public static List<ScdFactoryRepairBuilding> BrokenBuildings(InventoryManager inventory, TableAssetsLoader tables) =>
        tables.FactoryRepairs.Keys.Order(StringComparer.Ordinal)
            .Where(id => !inventory.FactoryRepairedBuildings.ContainsKey(id))
            .Select(id => (Id: id, Node: FindNode(inventory, tables, id)))
            .Where(pair => pair.Node != null)
            .Select(pair => new ScdFactoryRepairBuilding { RepairId = pair.Id, NodeId = pair.Node!.NodeId }).ToList();
}
