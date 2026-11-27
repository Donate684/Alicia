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
        return (home.RegionId, changed);
    }
}
