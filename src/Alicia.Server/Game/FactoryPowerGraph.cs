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
            if (connection.Ports.Count != 2) continue;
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
        while (pending.TryDequeue(out uint source))
            foreach (uint target in adjacent[source])
                if (powered.Add(target)) pending.Enqueue(target);

        long consumption = byId.Values.Where(n => powered.Contains(n.NodeId))
            .Sum(n => (long)tables.GetFactoryNodeDefinition(n.TemplateId).Building.PowerConsume);
        return new FactoryPowerState(powered, generation, consumption);
    }

    public static long GetGeneration(SavedFactoryNode node, TableAssetsLoader tables)
    {
        var definition = tables.GetFactoryNodeDefinition(node.TemplateId);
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
        node = null!;
        return false;
    }
}
