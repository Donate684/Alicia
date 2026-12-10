using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record FactoryPowerState(IReadOnlySet<uint> PoweredNodes, long Generation, long Consumption)
{
    internal static FactoryPowerState Empty { get; } = new(new HashSet<uint>(), 0, 0);
}

/// <summary>Rebuilds supply reachability from topology. Derived state is never persisted.</summary>
public static class FactoryPowerGraph
{
    internal static FactoryPowerState EvaluateRegion(InventoryManager inventory, TableAssetsLoader tables, string? region) =>
        region != null && EvaluateRegions(inventory, tables).TryGetValue(region, out var power) ? power : FactoryPowerState.Empty;

    public static FactoryPowerState Evaluate(IEnumerable<SavedFactoryNode> nodes,
        IEnumerable<SavedFactoryConnection> connections, TableAssetsLoader tables)
        => Evaluate(nodes, connections, tables, out _);

    internal static Dictionary<string, FactoryPowerState> EvaluateRegions(InventoryManager inventory, TableAssetsLoader tables)
        => EvaluateRegions(inventory, tables, out _);

    internal static Dictionary<string, FactoryPowerState> EvaluateRegions(InventoryManager inventory, TableAssetsLoader tables,
        out Dictionary<string, IReadOnlyList<string>> linkedRegions,
        IReadOnlyDictionary<string, Alicia.Core.Network.Packets.ScdFactorySkillBoardMachine>? staff = null)
    {
        var nodes = inventory.FactoryNodes;
        var network = Evaluate(nodes, inventory.FactoryConnections, tables, out var relays);
        var regions = nodes.GroupBy(n => tables.GetFactoryRegion(n.SceneName))
            .Where(group => group.Key != null).ToDictionary(group => group.Key!, group => group.ToList());
        var states = new Dictionary<string, FactoryPowerState>(StringComparer.Ordinal);
        var neighbors = regions.Keys.ToDictionary(region => region, _ => new HashSet<string>(StringComparer.Ordinal));
        linkedRegions = new(StringComparer.Ordinal);
        foreach (var (region, group) in regions)
        {
            var powered = group.Where(n => network.PoweredNodes.Contains(n.NodeId)).ToList();
            long consumption = powered.Where(n => !n.Disabled)
                .Sum(n => Consumption(n, tables, staff));
            long generation = powered.Sum(n => GetGeneration(n, tables));
            states[region] = new(powered.Select(n => n.NodeId).ToHashSet(), generation, consumption);
        }

        foreach (var (from, to) in relays)
        {
            if (!network.PoweredNodes.Contains(from.NodeId)) continue;
            string? first = tables.GetFactoryRegion(from.SceneName), second = tables.GetFactoryRegion(to.SceneName);
            if (first == null || second == null || first == second) continue;
            neighbors[first].Add(second);
            neighbors[second].Add(first);
        }

        // Powered reciprocal relays join the regions into one electrical grid.
        var visited = new HashSet<string>(StringComparer.Ordinal);
        foreach (string region in regions.Keys.Order(StringComparer.Ordinal))
        {
            if (neighbors[region].Count == 0 || !visited.Add(region)) continue;
            var connected = new List<string> { region };
            for (int i = 0; i < connected.Count; i++)
                foreach (string peer in neighbors[connected[i]].Order(StringComparer.Ordinal))
                    if (visited.Add(peer)) connected.Add(peer);
            foreach (string member in connected) linkedRegions[member] = connected;
        }
        return states;
    }

    internal static FactoryPowerState Combine(IEnumerable<FactoryPowerState> members)
    {
        var powered = new HashSet<uint>();
        long generation = 0, consumption = 0;
        foreach (var member in members)
        {
            powered.UnionWith(member.PoweredNodes);
            generation += member.Generation;
            consumption += member.Consumption;
        }
        return new(powered, generation, consumption);
    }

    internal static long Consumption(SavedFactoryNode node, TableAssetsLoader tables,
        IReadOnlyDictionary<string, Alicia.Core.Network.Packets.ScdFactorySkillBoardMachine>? staff)
    {
        int baseCost = tables.GetFactoryNodeDefinition(node.TemplateId).Building.PowerConsume;
        double scale = staff?.GetValueOrDefault(node.TemplateId)?.PowerCostDeltaScale ?? 0;
        return (long)Math.Ceiling(baseCost * Math.Max(0, 1 + scale));
    }

    private static FactoryPowerState Evaluate(IEnumerable<SavedFactoryNode> nodes,
        IEnumerable<SavedFactoryConnection> connections, TableAssetsLoader tables,
        out List<(SavedFactoryNode From, SavedFactoryNode To)> relays)
    {
        var byId = nodes.ToDictionary(n => n.NodeId);
        var adjacent = byId.Keys.ToDictionary(id => id, _ => new HashSet<uint>());
        foreach (var connection in connections)
        {
            if (connection.Type != 0 || connection.Ports.Count != 2) continue;
            // AddConnection currently carries scene power links between factory node endpoints.
            if (!TryResolveNode(connection.Ports[0].Id, byId, tables, connection.SceneName, out var first) ||
                !TryResolveNode(connection.Ports[1].Id, byId, tables, connection.SceneName, out var second) ||
                first.NodeId == second.NodeId ||
                !string.Equals(first.SceneName, second.SceneName, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(connection.SceneName) &&
                 !string.Equals(first.SceneName, connection.SceneName, StringComparison.OrdinalIgnoreCase))) continue;
            adjacent[first.NodeId].Add(second.NodeId);
            adjacent[second.NodeId].Add(first.NodeId);
        }

        relays = [];
        var gates = byId.Values.Where(n => !n.Disabled &&
                tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.PowerGate)
            .ToLookup(n => (n.SceneName, n.InstKey));
        foreach (var gate in gates)
        {
            if (gate.Count() != 1 || !tables.FactoryRelayPeers.TryGetValue(gate.Key, out var peer) ||
                peer.Scene == gate.Key.SceneName || tables.FactoryRelayPeers.GetValueOrDefault(peer) != gate.Key ||
                gates[peer].Count() != 1) continue;
            var first = gate.Single();
            var second = gates[peer].Single();
            if (first.NodeId >= second.NodeId) continue;
            adjacent[first.NodeId].Add(second.NodeId);
            adjacent[second.NodeId].Add(first.NodeId);
            relays.Add((first, second));
        }

        var powered = new HashSet<uint>();
        var pending = new Queue<uint>();
        long generation = 0;
        foreach (var node in byId.Values)
        {
            if (tables.FactoryPowerStations.ContainsKey(node.TemplateId)) continue;
            long supply = GetGeneration(node, tables);
            if (supply <= 0) continue;
            generation += supply;
            if (powered.Add(node.NodeId)) pending.Enqueue(node.NodeId);
        }
        foreach (var hub in byId.Values.Where(n => n.RepairId.Length > 0 &&
            tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub))
            if (byId.Values.Any(root => root.SceneName == hub.SceneName && root.RepairId.Length == 0 &&
                tables.GetFactoryNodeDefinition(root.TemplateId).Kind == FactoryNodeKind.Hub && GetGeneration(root, tables) > 0) && powered.Add(hub.NodeId))
                pending.Enqueue(hub.NodeId);
        // The temporary terminal exposes the repaired batteries' regional supply.
        // They do not generate a second copy of that supply or power user relays wirelessly.
        foreach (var port in byId.Values.Where(n => tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.PowerTerminal))
            if (byId.Values.Any(hub => hub.SceneName == port.SceneName &&
                tables.GetFactoryNodeDefinition(hub.TemplateId).Kind == FactoryNodeKind.Hub && GetGeneration(hub, tables) > 0) &&
                powered.Add(port.NodeId))
                pending.Enqueue(port.NodeId);
        while (pending.TryDequeue(out uint source))
            foreach (uint target in adjacent[source])
                if (powered.Add(target)) pending.Enqueue(target);

        // The Alpha client expands the pole footprint by rangeExtend on both sides
        // and lists machines whose footprints overlap that rectangle.
        // Supply only local machines, so coverage cannot extend the wired relay network.
        foreach (var pole in byId.Values.Where(n => powered.Contains(n.NodeId) && tables.FactoryPoles.ContainsKey(n.TemplateId)))
        {
            var extent = tables.FactoryPoles[pole.TemplateId];
            if (extent.RangeExtendW <= 0 && extent.RangeExtendH <= 0) continue;
            var coverage = FactoryGeometry.Footprint(pole.GridX, pole.GridY, pole.Direction, tables.FactoryBuildings[pole.TemplateId].Range!);
            foreach (var machine in byId.Values.Where(n => n.SceneName == pole.SceneName &&
                tables.GetFactoryNodeDefinition(n.TemplateId).Kind is FactoryNodeKind.Producer or FactoryNodeKind.Collector
                    or FactoryNodeKind.BurnPower or FactoryNodeKind.TravelPole or FactoryNodeKind.HealTower or FactoryNodeKind.DepositBox))
            {
                var footprint = FactoryGeometry.Footprint(machine.GridX, machine.GridY, machine.Direction, tables.FactoryBuildings[machine.TemplateId].Range!);
                if (footprint.Right > coverage.Left - extent.RangeExtendW &&
                    footprint.Left < coverage.Right + extent.RangeExtendW &&
                    footprint.Top > coverage.Bottom - extent.RangeExtendH &&
                    footprint.Bottom < coverage.Top + extent.RangeExtendH) powered.Add(machine.NodeId);
            }
        }
        generation += byId.Values.Where(n => powered.Contains(n.NodeId) && tables.FactoryPowerStations.ContainsKey(n.TemplateId))
            .Sum(n => FactoryBurnPower.Generation(n, tables));
        long consumption = byId.Values.Where(n => !n.Disabled && powered.Contains(n.NodeId))
            .Sum(n => (long)tables.GetFactoryNodeDefinition(n.TemplateId).Building.PowerConsume);
        return new FactoryPowerState(powered, generation, consumption);
    }

    public static long GetGeneration(SavedFactoryNode node, TableAssetsLoader tables)
    {
        if (node.Disabled) return 0;
        var definition = tables.GetFactoryNodeDefinition(node.TemplateId);
        // The home inventory root accounts for the core's supply. Other roots
        // support the factory context without representing a physical generator.
        if (definition.Kind == FactoryNodeKind.Hub && (node.RepairId.Length > 0 ||
            tables.GetFactoryRegion(node.SceneName) != null && !tables.FactoryMapRegions.ContainsKey(node.SceneName))) return 0;
        if (definition.Kind == FactoryNodeKind.BurnPower)
            return FactoryBurnPower.Generation(node, tables);
        return definition.PowerGeneration;
    }

    internal static bool TryResolveNode(ulong endpointId, IReadOnlyDictionary<uint, SavedFactoryNode> nodes,
        TableAssetsLoader tables, string scene, out SavedFactoryNode node)
    {
        // The wire carries a component ID. A later building can have that same number as its node ID.
        if (endpointId <= uint.MaxValue && endpointId % 100 == 1 &&
            nodes.TryGetValue((uint)(endpointId / 100), out var owner) && MatchesScene(owner) &&
            tables.GetFactoryNodeDefinition(owner.TemplateId).Kind is FactoryNodeKind.PowerPole or
                FactoryNodeKind.PowerGate or FactoryNodeKind.PowerPort or FactoryNodeKind.PowerTerminal or FactoryNodeKind.Hub)
        {
            node = owner;
            return true;
        }
        // Older profiles and supported requests also carry raw node IDs or a machine's first component.
        if (endpointId <= uint.MaxValue && nodes.TryGetValue((uint)endpointId, out var found) && MatchesScene(found))
        {
            node = found;
            return true;
        }
        if (endpointId <= uint.MaxValue && endpointId % 100 == 1 &&
            nodes.TryGetValue((uint)(endpointId / 100), out owner) && MatchesScene(owner))
        {
            node = owner;
            return true;
        }
        node = null!;
        return false;

        bool MatchesScene(SavedFactoryNode candidate) => string.IsNullOrEmpty(scene) ||
            string.Equals(candidate.SceneName, scene, StringComparison.OrdinalIgnoreCase);
    }
}
