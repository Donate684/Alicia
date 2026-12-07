using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Creates the inventory root required by the TAlpha factory context, including in non-factory scenes.</summary>
public static class FactoryBootstrap
{
    public static (string HomeRegion, bool Changed) Ensure(InventoryManager inventory, TableAssetsLoader tables,
        LevelDataLoader levels, string? currentScene = null)
    {
        var home = tables.FactoryRegions.Values
            .Where(r => tables.FactoryMapRegions.ContainsKey(r.LevelId))
            .OrderBy(r => r.RegionId, StringComparer.Ordinal).FirstOrDefault()
            ?? throw new InvalidDataException("No home factory region is configured.");
        var hub = tables.FactoryHubs.Keys.OrderBy(id => id, StringComparer.Ordinal).FirstOrDefault()
            ?? throw new InvalidDataException("No factory inventory hub is configured.");
        var building = tables.GetFactoryNodeDefinition(hub).Building;
        var regions = inventory.FactoryNodes.Select(n => tables.GetFactoryRegion(n.SceneName))
            .Append(currentScene == null ? null : tables.GetFactoryRegion(currentScene))
            .Where(r => r != null).Append(home.RegionId).Distinct(StringComparer.Ordinal).ToList();
        bool changed = false;
        foreach (string? regionId in regions)
        {
            var region = tables.FactoryRegions[regionId!];
            if (inventory.FactoryNodes.Any(n => tables.GetFactoryRegion(n.SceneName) == regionId &&
                tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub)) continue;
            // The exported region origin anchors the bootstrap root; no scene/template literals are used.
            var origin = levels.GetScene(region.LevelId)?.FactoryRegions.FirstOrDefault(r => r.RegionId == regionId)
                ?? throw new InvalidDataException($"Missing level factory region '{regionId}'.");
            uint id = 1;
            while (inventory.FactoryNodes.Any(n => n.NodeId == id)) id = inventory.AllocateFactoryNodeId();
            inventory.FactoryNodes.Add(new SavedFactoryNode
            {
                NodeId = id, NodeType = (int)FactoryNodeKind.Hub, TemplateId = hub, SceneName = region.LevelId,
                Width = building.Range!.Width, Height = building.Range.Height,
                WorldPosition = new() { X = origin.Position.X, Y = origin.Position.Y, Z = origin.Position.Z },
                WorldRotation = new() { X = origin.Rotation.X, Y = origin.Rotation.Y, Z = origin.Rotation.Z }
            });
            changed = true;
        }
        changed |= EnsureSceneNodes(inventory, tables, levels, regions);
        changed |= FactoryRepairPlacement.Ensure(inventory, tables, levels, regions);
        foreach (var node in inventory.FactoryNodes.Where(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 20 && n.Processor == null))
        {
            node.Processor = new() { LastRefinePointRecoverTs = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds() };
            changed = true;
        }
        foreach (string id in inventory.UnlockedTechnologies)
            if (tables.FactoryTechNodes.TryGetValue(id, out var tech) &&
                FactoryTechnology.StationUpgrade(tech, tables) is { } upgrade &&
                tables.FactoryBuildings.GetValueOrDefault(upgrade.Template)?.Type == 20)
                foreach (var node in inventory.FactoryNodes.Where(n => n.TemplateId == upgrade.Template))
                    changed |= FactoryTechnology.RaiseProcessorLevel(node, upgrade.Level);
        foreach (var node in inventory.FactoryNodes)
        {
            if (tables.GetFactoryNodeDefinition(node.TemplateId).Kind == FactoryNodeKind.Hub && node.RepairId.Length == 0)
                continue; // Virtual regional inventory roots are not physical interactive buildings.
            string actor = tables.GetFactoryNodeDefinition(node.TemplateId).InteractiveTemplateId;
            if (string.IsNullOrEmpty(actor)) continue;
            if (node.InteractiveObjectId == 0)
            {
                node.InteractiveObjectId = 1_000_000UL + node.NodeId;
                changed = true;
            }
            if (node.InteractiveTemplateId != actor)
            {
                node.InteractiveTemplateId = actor;
                changed = true;
            }
        }
        return (home.RegionId, changed);
    }

    private static bool EnsureSceneNodes(InventoryManager inventory, TableAssetsLoader tables,
        LevelDataLoader levels, List<string?> regions)
    {
        bool changed = false;
        foreach (var preset in tables.FactorySceneNodes)
        {
            if (!regions.Contains(tables.GetFactoryRegion(preset.SceneId))) continue;
            var scene = levels.GetScene(preset.SceneId);
            if (scene == null || !scene.InteractivesById.TryGetValue(preset.AnchorId, out var anchor))
                throw new InvalidDataException($"Missing factory source anchor {preset.SceneId}/{preset.AnchorId}.");
            if (preset.LogicTargetId != 0 && !scene.InteractivesById.ContainsKey(preset.LogicTargetId))
                throw new InvalidDataException($"Missing factory logic target {preset.SceneId}/{preset.LogicTargetId}.");
            var position = new LvVector3 { X = anchor.Position.X + preset.Offset.X,
                Y = anchor.Position.Y + preset.Offset.Y, Z = anchor.Position.Z + preset.Offset.Z };
            var region = scene.FactoryRegions.First(r => r.RegionId == tables.GetFactoryRegion(preset.SceneId));
            var definition = tables.GetFactoryNodeDefinition(preset.TemplateId);
            double angle = -region.Rotation.Y * Math.PI / 180;
            double dx = position.X - region.Position.X, dz = position.Z - region.Position.Z;
            double gridOriginX = dx * Math.Cos(angle) + dz * Math.Sin(angle);
            double gridOriginY = -dx * Math.Sin(angle) + dz * Math.Cos(angle);
            bool centerOnAnchor = definition.Kind is FactoryNodeKind.PowerPort or FactoryNodeKind.PowerTerminal;
            if (centerOnAnchor && definition.Building.Range is { } footprint)
            {
                // The authored marker describes the centre. The client places
                // the building at the centre of the footprint starting at GridX/Y.
                var cells = FactoryGeometry.Footprint(0, 0, preset.Direction, footprint);
                gridOriginX -= (cells.Left + cells.Right) / 2.0;
                gridOriginY -= (cells.Bottom + cells.Top) / 2.0;
            }
            int gridX = (int)Math.Round(gridOriginX);
            int gridY = (int)Math.Round(gridOriginY);
            var existing = inventory.FactoryNodes.FirstOrDefault(n => n.SceneName == preset.SceneId &&
                (n.InstKey == preset.InstKey || n.InteractiveObjectId == preset.InteractiveObjectId));
            if (existing != null)
            {
                var existingDefinition = tables.GetFactoryNodeDefinition(existing.TemplateId);
                if (centerOnAnchor && existing.InteractiveObjectId == preset.InteractiveObjectId &&
                    existingDefinition.Kind is FactoryNodeKind.PowerPort or FactoryNodeKind.PowerTerminal &&
                    (existing.GridX != gridX || existing.GridY != gridY))
                {
                    existing.GridX = gridX;
                    existing.GridY = gridY;
                    changed = true;
                }
                if (preset.ReconcilePlacement && existing.InstKey == preset.InstKey &&
                    existing.TemplateId == preset.TemplateId && existing.InteractiveObjectId == preset.InteractiveObjectId &&
                    existingDefinition.Kind == FactoryNodeKind.PowerGate && !existingDefinition.Building.CanDelete &&
                    (existing.GridX != gridX || existing.GridY != gridY || existing.Direction != preset.Direction ||
                     existing.WorldPosition?.X != position.X || existing.WorldPosition?.Y != position.Y || existing.WorldPosition?.Z != position.Z))
                {
                    existing.GridX = gridX;
                    existing.GridY = gridY;
                    existing.Direction = preset.Direction;
                    existing.WorldPosition = new() { X = position.X, Y = position.Y, Z = position.Z };
                    changed = true;
                }
                if (existing.LogicTargetId != preset.LogicTargetId)
                {
                    existing.LogicTargetId = preset.LogicTargetId;
                    changed = true;
                }
                if (existing.TemplateId != preset.TemplateId || existing.InstKey != preset.InstKey)
                {
                    existing.TemplateId = preset.TemplateId;
                    existing.InstKey = preset.InstKey;
                    var replacement = tables.GetFactoryNodeDefinition(preset.TemplateId);
                    existing.NodeType = (int)replacement.Kind;
                    existing.Width = replacement.Building.Range!.Width;
                    existing.Height = replacement.Building.Range.Height;
                    changed = true;
                }
                continue;
            }
            // Inverse horizontal rotation of the level's factory grid; position remains authoritative.
            inventory.FactoryNodes.Add(new SavedFactoryNode { NodeId = inventory.AllocateFactoryNodeId(),
                NodeType = (int)definition.Kind, TemplateId = preset.TemplateId, SceneName = preset.SceneId,
                InstKey = preset.InstKey, InteractiveObjectId = preset.InteractiveObjectId,
                LogicTargetId = preset.LogicTargetId,
                InteractiveTemplateId = preset.InteractiveTemplateId,
                GridX = gridX,
                GridY = gridY,
                Direction = preset.Direction,
                Width = definition.Building.Range!.Width, Height = definition.Building.Range.Height,
                WorldPosition = new() { X = position.X, Y = position.Y, Z = position.Z },
                WorldRotation = new() { X = anchor.Rotation.X, Y = anchor.Rotation.Y, Z = anchor.Rotation.Z } });
            changed = true;
        }
        return changed;
    }
}
