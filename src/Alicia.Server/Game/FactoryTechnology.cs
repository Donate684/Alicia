using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryTechnology
{
    internal const string ConveyorResearch = "tech_tundra_2_belt_1";

    internal static bool CanPlaceConveyors(InventoryManager inventory) =>
        inventory.UnlockedTechnologies.Contains(ConveyorResearch);

    internal static bool IsLogisticsSystem(UnlockSystemType system) =>
        system is UnlockSystemType.FacConveyor or UnlockSystemType.FacBridge or
            UnlockSystemType.FacSplitter or UnlockSystemType.FacMerger;

    internal static UnlockSystemType? LogisticsUnlock(FactoryTechNode node) =>
        node.Action is { ActionType: 2004, Parameters: [var parameter] } &&
        parameter.ValueStringList is [var name] && Enum.TryParse<UnlockSystemType>(name, out var system) &&
        Enum.GetName(system) == name && IsLogisticsSystem(system) ? system : null;

    public static ScdFactorySyncStt Project(InventoryManager inventory, TableAssetsLoader tables) =>
        new() { Nodes = ProjectNodes(inventory, tables, tables.FactoryTechNodes.Values) };

    internal static List<ScdFactorySttNode> ProjectPower(InventoryManager inventory, TableAssetsLoader tables, string scene) =>
        ProjectNodes(inventory, tables, tables.FactoryTechNodes.Values.Where(n =>
            n.Conditions.Any(c => c.ConditionType == 511) && Expansion(n, tables)?.Scene == scene));

    private static List<ScdFactorySttNode> ProjectNodes(InventoryManager inventory, TableAssetsLoader tables,
        IEnumerable<FactoryTechNode> nodes) =>
        nodes.OrderBy(n => n.TechId, StringComparer.Ordinal).Select(node =>
        {
            var result = new ScdFactorySttNode { Id = node.TechId, State = inventory.UnlockedTechnologies.Contains(node.TechId) ? 1 : 0 };
            foreach (var condition in node.Conditions)
            {
                var (value, met) = Progress(inventory, tables, node, condition);
                result.Values[condition.ConditionId] = value;
                result.Flags[condition.ConditionId] = met;
            }
            return result;
        }).ToList();

    internal static (string Scene, int Level)? Expansion(FactoryTechNode node, TableAssetsLoader tables) =>
        node.Action is { ActionType: 3000, Parameters: [var map, var tier] } &&
        map.ValueStringList is [var scene] && tier.ValueIntList is [var level] &&
        tables.FactoryMapRegions.TryGetValue(scene, out var bounds) && bounds.List.Any(r => r.Level == level)
            ? (scene, level) : null;

    internal static int RegionLevel(InventoryManager inventory, TableAssetsLoader tables, string scene) =>
        inventory.UnlockedTechnologies.Select(id => tables.FactoryTechNodes.GetValueOrDefault(id))
            .OfType<FactoryTechNode>().Select(node => Expansion(node, tables))
            .Where(expansion => expansion?.Scene == scene).Select(expansion => expansion!.Value.Level)
            .DefaultIfEmpty(1).Max();

    internal static (string Template, int Level)? StationUpgrade(FactoryTechNode node, TableAssetsLoader tables) =>
        node.Action is { ActionType: 502, Parameters: [var building, var tier] } &&
        building.ValueStringList is [var template] && tier.ValueIntList is [var level] && level > 1 &&
        tables.FactoryBuildings.GetValueOrDefault(template)?.Type is 9 or 13 or 20 ? (template, level) : null;

    internal static int StationLevel(InventoryManager inventory, TableAssetsLoader tables, string template) =>
        inventory.UnlockedTechnologies.Select(id => tables.FactoryTechNodes.GetValueOrDefault(id))
            .OfType<FactoryTechNode>().Select(node => StationUpgrade(node, tables))
            .Where(upgrade => upgrade?.Template == template).Select(upgrade => upgrade!.Value.Level)
            .DefaultIfEmpty(1).Max();

    internal static bool RaiseProcessorLevel(SavedFactoryNode node, int level)
    {
        if ((node.Processor?.Level ?? 1) >= level) return false;
        node.Processor ??= new();
        node.Processor.Level = level;
        return true;
    }

    private static (int Value, bool Met) Progress(InventoryManager inventory, TableAssetsLoader tables,
        FactoryTechNode node, FactoryTechCondition condition)
    {
        if (condition is { ConditionType: 511, Parameters: [var power] } && power.ValueIntList is [var required] &&
            required > 0 && Expansion(node, tables) is { } expansion)
        {
            string? region = tables.GetFactoryRegion(expansion.Scene);
            long generation = region == null ? 0 : FactoryPowerGraph.EvaluateRegion(inventory, tables, region).Generation;
            return ((int)Math.Min(generation, int.MaxValue), generation >= required);
        }

        if (condition.ConditionType != 504 || condition.Parameters.Count != 2 ||
            condition.Parameters[0].ValueStringList is not [var template] || string.IsNullOrEmpty(template) ||
            condition.Parameters[1].ValueIntList is not [var target] || target <= 0) return (0, false);
        int count = inventory.FactoryNodes.Where(n => n.NodeId != 1 && n.TemplateId == template && n.InstKey.Length == 0 &&
            n.RepairId.Length == 0 && tables.GetFactoryRegion(n.SceneName) != null).Select(n => n.NodeId).Distinct().Count();
        return (count, count >= target);
    }

    public static bool TryUnlock(InventoryManager inventory, TableAssetsLoader tables, string id,
        out ScItemBagSyncModify? delta, out string error)
    {
        delta = null;
        error = "Unknown technology, unmet prerequisite/condition or unsupported technology action.";
        if (!tables.FactoryTechNodes.TryGetValue(id, out var node)) return false;
        if (inventory.UnlockedTechnologies.Contains(id)) return true; // Persisted idempotency; never grant twice.
        if (!tables.FactoryTechPreviousLayers.TryGetValue(node.Layer, out string? previousLayer) ||
            (previousLayer.Length > 0 && tables.FactoryTechNodes.Values.Any(n => n.Layer == previousLayer && !inventory.UnlockedTechnologies.Contains(n.TechId)))) return false;
        if (node.PreNode.Any(pre => !string.IsNullOrEmpty(pre) && !inventory.UnlockedTechnologies.Contains(pre)) ||
            node.Conditions.Any(c => !Progress(inventory, tables, node, c).Met)) return false;
        string? target = node.Action?.Parameters is [var parameter] && parameter.ValueStringList is [var value] ? value : null;
        bool grantsBlueprint = node.Action?.ActionType == 501 && target != null && tables.Items.TryGetValue(target, out var item) && item.Type == 12;
        bool opensLogistics = LogisticsUnlock(node) != null;
        var stationUpgrade = StationUpgrade(node, tables);
        bool grantsStation = node.Action is { ActionType: 5001, Parameters: [var stationParameter, var quantity] } &&
            stationParameter.ValueStringList is [var stationItem] && quantity.ValueIntList is [var stationCount] && stationCount > 0 &&
            tables.Items.ContainsKey(stationItem) && tables.FactoryBuildingToItem.Any(entry => entry.Value == stationItem &&
                (FactoryManufacturing.IsStation(entry.Key, tables) ||
                 tables.FactoryBuildings.GetValueOrDefault(entry.Key)?.Type == 9)) &&
            node.UnlockReward.Where(reward => reward.ItemId == stationItem).Sum(reward => (long)reward.Count) == stationCount;
        if (!grantsBlueprint && !opensLogistics && !grantsStation &&
            Expansion(node, tables) == null && stationUpgrade == null) return false;
        var costs = node.CostItems.GroupBy(c => c.Id, StringComparer.Ordinal)
            .Select(g => (Id: g.Key, Count: g.Sum(c => (long)c.Count))).ToList();
        var rewards = node.UnlockReward.Where(r => r.Count > 0).GroupBy(r => r.ItemId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(r => (long)r.Count), StringComparer.Ordinal);
        if (grantsBlueprint && target != null) rewards[target] = rewards.GetValueOrDefault(target) + 1;
        if (node.CostItems.Any(c => c.Count <= 0) || costs.Any(c => c.Count > uint.MaxValue || !tables.Items.ContainsKey(c.Id)) ||
            node.UnlockReward.Any(r => r.Count < 0) || rewards.Any(r => !tables.Items.ContainsKey(r.Key) || r.Value > long.MaxValue - inventory.GetTotalCount(r.Key)) ||
            !inventory.ValidateAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count))))
        {
            error = "Technology materials are insufficient or invalid.";
            return false;
        }
        var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        inventory.ConsumeAcrossBagAndDepots(costs.Select(c => (c.Id, (uint)c.Count)), depots, grids, removed);
        foreach (var reward in rewards) inventory.GrantToBagOrDepot(reward.Key, reward.Value, tables, depots, added, grids);
        removed.RemoveAll(index => grids.Any(grid => grid.GridIndex == index));
        inventory.UnlockedTechnologies.Add(id);
        if (stationUpgrade is { } upgrade && tables.FactoryBuildings.GetValueOrDefault(upgrade.Template)?.Type == 20)
            foreach (var station in inventory.FactoryNodes.Where(n => n.TemplateId == upgrade.Template))
                RaiseProcessorLevel(station, upgrade.Level);
        delta = inventory.BuildSyncModifyPacket(stackables: depots, addedInsts: added, bagGrids: grids, delBagGrids: removed, isNew: true);
        error = "";
        return true;
    }
}
