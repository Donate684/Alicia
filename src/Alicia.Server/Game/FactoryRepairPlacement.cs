using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryRepairPlacement
{
    public static bool Ensure(InventoryManager inventory, TableAssetsLoader tables, LevelDataLoader levels,
        IReadOnlyCollection<string?> regions)
    {
        bool changed = false;
        foreach (var placement in tables.FactoryRepairPlacements)
        {
            if (!regions.Contains(placement.RegionId) || !tables.FactoryRepairs.TryGetValue(placement.RepairId, out var repair) ||
                !tables.FactoryNodeDefinitions.TryGetValue(repair.BuildingId, out var definition) || definition.Building.Range == null)
                continue;
            if (inventory.FactoryNodes.Any(n => n.RepairId == repair.Id)) continue;
            var region = levels.GetScene(repair.LevelId)?.FactoryRegions.SingleOrDefault(r => r.RegionId == placement.RegionId);
            if (region == null || tables.FactoryRegions[placement.RegionId].LevelId != repair.LevelId) continue;
            double angle = region.Rotation.Y * Math.PI / 180;
            uint id = inventory.AllocateFactoryNodeId();
            inventory.FactoryNodes.Add(new()
            {
                NodeId = id, NodeType = (int)definition.Kind, TemplateId = repair.BuildingId, SceneName = repair.LevelId,
                InteractiveObjectId = placement.InteractiveTemplateId.Length == 0 ? 0 : 1_000_000UL + id,
                InteractiveTemplateId = placement.InteractiveTemplateId,
                RepairId = repair.Id, InstKey = repair.LevelId + "_" + repair.BuildingId,
                GridX = placement.GridX, GridY = placement.GridY, Direction = placement.Direction,
                Width = definition.Building.Range.Width, Height = definition.Building.Range.Height,
                WorldPosition = new() { X = (float)(region.Position.X + placement.GridX * Math.Cos(angle) - placement.GridY * Math.Sin(angle)),
                    Y = region.Position.Y, Z = (float)(region.Position.Z + placement.GridX * Math.Sin(angle) + placement.GridY * Math.Cos(angle)) },
                WorldRotation = new() { Y = region.Rotation.Y + placement.Direction * 90 }
            });
            changed = true;
        }
        return changed;
    }
}
