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
            var region = levels.GetScene(repair.LevelId)?.FactoryRegions.SingleOrDefault(r => r.RegionId == placement.RegionId);
            if (region == null || tables.FactoryRegions[placement.RegionId].LevelId != repair.LevelId) continue;
            double angle = region.Rotation.Y * Math.PI / 180;
            double cos = Math.Cos(angle), sin = Math.Sin(angle);
            var footprint = definition.Building.Range;
            bool wiredHub = definition.Kind == FactoryNodeKind.Hub && placement.InteractiveTemplateId.Length > 0;
            double gridX = placement.GridX, gridY = placement.GridY;
            if (wiredHub)
            {
                // The scene controller renders the hub at the footprint centre.
                // Its interactive wrapper is also the anchor for outgoing wires.
                var cells = FactoryGeometry.Footprint(placement.GridX, placement.GridY, placement.Direction, footprint);
                gridX = (cells.Left + cells.Right) / 2.0;
                gridY = (cells.Bottom + cells.Top) / 2.0;
            }
            float worldX = (float)(region.Position.X + gridX * cos - gridY * sin);
            float worldZ = (float)(region.Position.Z + gridX * sin + gridY * cos);
            if (inventory.FactoryNodes.FirstOrDefault(n => n.RepairId == repair.Id) is { } existing)
            {
                if (wiredHub && existing.SceneName == repair.LevelId && existing.TemplateId == repair.BuildingId &&
                    existing.GridX == placement.GridX && existing.GridY == placement.GridY &&
                    existing.Direction == placement.Direction && existing.WorldPosition is { } position &&
                    Math.Abs(position.X - (region.Position.X + placement.GridX * cos - placement.GridY * sin)) < 0.001 &&
                    Math.Abs(position.Z - (region.Position.Z + placement.GridX * sin + placement.GridY * cos)) < 0.001)
                {
                    position.X = worldX;
                    position.Z = worldZ;
                    changed = true;
                }
                continue;
            }
            uint id = inventory.AllocateFactoryNodeId();
            inventory.FactoryNodes.Add(new()
            {
                NodeId = id, NodeType = (int)definition.Kind, TemplateId = repair.BuildingId, SceneName = repair.LevelId,
                InteractiveObjectId = placement.InteractiveTemplateId.Length == 0 ? 0 : 1_000_000UL + id,
                InteractiveTemplateId = placement.InteractiveTemplateId,
                RepairId = repair.Id, InstKey = repair.LevelId + "_" + repair.BuildingId,
                GridX = placement.GridX, GridY = placement.GridY, Direction = placement.Direction,
                Width = footprint.Width, Height = footprint.Height,
                WorldPosition = new() { X = worldX, Y = region.Position.Y, Z = worldZ },
                WorldRotation = new() { Y = region.Rotation.Y + placement.Direction * 90 }
            });
            changed = true;
        }
        return changed;
    }
}
