using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record FactoryPowerState(IReadOnlySet<uint> PoweredNodes, long Generation, long Consumption);

/// <summary>Rebuilds supply reachability from topology. Derived state is never persisted.</summary>
public static class FactoryPowerGraph
{
    public static FactoryPowerState Evaluate(IEnumerable<SavedFactoryNode> nodes,
        IEnumerable<SavedFactoryConnection> connections, TableAssetsLoader tables)
    {
        var byId = nodes.ToDictionary(n => n.NodeId);
        var adjacent = byId.Keys.ToDictionary(id => id, _ => new HashSet<uint>());
        foreach (var connection in connections)
        {
            if (connection.Type != 0 || connection.Ports.Count != 2) continue;
            // AddConnection currently carries scene power links between factory node endpoints.
            if (!TryResolveNode(connection.Ports[0].Id, byId, out var first) ||
                !TryResolveNode(connection.Ports[1].Id, byId, out var second) ||
                first.NodeId == second.NodeId ||
                !string.Equals(first.SceneName, second.SceneName, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(connection.SceneName) &&
                 !string.Equals(first.SceneName, connection.SceneName, StringComparison.OrdinalIgnoreCase))) continue;
            adjacent[first.NodeId].Add(second.NodeId);
            adjacent[second.NodeId].Add(first.NodeId);
        }

        var powered = new HashSet<uint>();
        var pending = new Queue<uint>();
        long generation = 0;
        foreach (var node in byId.Values)
        {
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

        // The Alpha construction preview expands the pole footprint by rangeExtend on both sides.
        // Supply only local machines, so coverage cannot extend the wired relay network.
        foreach (var pole in byId.Values.Where(n => powered.Contains(n.NodeId) && tables.FactoryPoles.ContainsKey(n.TemplateId)))
        {
            var extent = tables.FactoryPoles[pole.TemplateId];
            if (extent.RangeExtendW <= 0 && extent.RangeExtendH <= 0) continue;
            var r = tables.FactoryBuildings[pole.TemplateId].Range!;
            long left = (long)pole.GridX + r.X - extent.RangeExtendW;
            long bottom = (long)pole.GridY + r.Y - extent.RangeExtendH;
            foreach (var machine in byId.Values.Where(n => n.SceneName == pole.SceneName && tables.GetFactoryNodeDefinition(n.TemplateId).Kind is FactoryNodeKind.Producer or FactoryNodeKind.Collector))
            {
                var m = tables.FactoryBuildings[machine.TemplateId].Range!;
                long x = (long)machine.GridX + m.X, y = (long)machine.GridY + m.Y;
                if (x >= left && y >= bottom && x + (machine.Direction % 2 == 0 ? m.Width : m.Height) <=
                    left + 2L * extent.RangeExtendW + r.Width && y + (machine.Direction % 2 == 0 ? m.Height : m.Width) <=
                    bottom + 2L * extent.RangeExtendH + r.Height) powered.Add(machine.NodeId);
            }
        }
        long consumption = byId.Values.Where(n => !n.Disabled && powered.Contains(n.NodeId))
            .Sum(n => (long)tables.GetFactoryNodeDefinition(n.TemplateId).Building.PowerConsume);
        return new FactoryPowerState(powered, generation, consumption);
    }

    public static long GetGeneration(SavedFactoryNode node, TableAssetsLoader tables)
    {
        var definition = tables.GetFactoryNodeDefinition(node.TemplateId);
        // Existing per-region roots account for supply. Physical authored hub
        // representations must not create a second copy of that generation.
        if (definition.Kind == FactoryNodeKind.Hub && node.RepairId.Length > 0) return 0;
        if (definition.Kind == FactoryNodeKind.BurnPower)
            return node.RemainingBurnProgress <= 0 || !tables.FactoryFuelItems.Contains(node.CurrentBurnItemId) ? 0 :
                tables.FactoryPowerStations.GetValueOrDefault(node.TemplateId)?.PowerProvide ?? 0;
        return definition.PowerGeneration;
    }

    public static bool TryResolveNode(ulong endpointId, IReadOnlyDictionary<uint, SavedFactoryNode> nodes,
        out SavedFactoryNode node)
    {
        // Node identifiers are the endpoints used by the implemented scene-connection protocol.
        if (endpointId <= uint.MaxValue && nodes.TryGetValue((uint)endpointId, out var found))
        {
            node = found;
            return true;
        }
        // PowerPole endpoints can identify their component rather than the owning node.
        if (endpointId <= uint.MaxValue && endpointId % 100 == 1 &&
            nodes.TryGetValue((uint)(endpointId / 100), out var owner))
        {
            node = owner;
            return true;
        }
        node = null!;
        return false;
    }
}
