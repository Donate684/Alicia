using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal sealed class FactorySceneCapacity(IServerTransport _transport)
{
    internal ScdFactorySyncSceneBandwidth BuildCapacity(SceneInterestManager interest, string scene,
        IEnumerable<SavedFactoryNode> nodes)
    {
        var tables = _transport.Tables;
        // The Hub and Valley Pass support construction without a scanner upgrade.
        // Their original starting quotas are unavailable. Use the Research Park's
        // single-area allowance as Alicia's baseline for these two maps.
        var (startingBandwidth, startingSpecialBuildings) = scene switch
        {
            "map01_lv001" or "map01_lv002" => (50, 12),
            _ => (0, 0)
        };
        var capacity = new ScdFactorySyncSceneBandwidth { Max = startingBandwidth, SpMax = startingSpecialBuildings };
        foreach (var area in tables.SceneAreas.Values)
        {
            if (area.SceneId != scene || !interest.UnlockedSceneAreas.Contains(area.AreaId)) continue;
            capacity.Max += area.Bandwidth;
            capacity.SpMax += area.SpecialBuildingCount;
        }

        if (tables.SceneCollectionItems.TryGetValue(scene, out var collection) &&
            _transport.LevelData.GetScene(scene) is { } data)
        {
            foreach (var item in collection.Items.Where(item => item.ExtraBandwidth > 0 || item.ExtraSpecialBuildings > 0))
            {
                int count = Math.Min(item.MaxCount, interest.Collectibles.CountItem(data, item.ItemId));
                capacity.Max += count * item.ExtraBandwidth;
                capacity.SpMax += count * item.ExtraSpecialBuildings;
            }
        }

        var mainMesh = BuildMainMesh(interest.Inventory, scene);
        foreach (var node in nodes)
        {
            if (!tables.FactoryBuildings.TryGetValue(node.TemplateId, out var building)) continue;
            if (building.Range is { } range && mainMesh.Count > 0)
            {
                var footprint = FactoryGeometry.Footprint(node.GridX, node.GridY, node.Direction, range);
                if (mainMesh.Any(core => footprint.Left >= core.X && footprint.Bottom >= core.Y &&
                    footprint.Right <= (long)core.X + core.W && footprint.Top <= (long)core.Y + core.H))
                    continue;
            }
            capacity.Current += building.Bandwidth;
            // FacMiniPowerContent uses the special quota for FacBuildingType.TravelPole (16).
            if (building.Type == 16) capacity.SpCurrent++;
        }
        return capacity;
    }

    internal List<ScdFactoryRectInt> BuildMainMesh(InventoryManager inventory, string scene)
    {
        if (_transport.Tables.FactoryMapRegions.TryGetValue(scene, out var map))
            return map.List.Where(area => area.Level == FactoryTechnology.RegionLevel(inventory, _transport.Tables, scene)).Select(area =>
                new ScdFactoryRectInt { X = area.PosX, Y = area.PosY, W = area.RangeW, H = area.RangeH }).ToList();
        return _transport.LevelData.GetScene(scene)?.FactoryRegions
            .Where(region => region.IsMainRegion)
            .SelectMany(region => region.BuildableRange).Where(area => area.Level <= 1)
            .Select(area => new ScdFactoryRectInt { X = area.X, Y = area.Y, W = area.Width, H = area.Height })
            .ToList() ?? [];
    }
}
