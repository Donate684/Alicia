using System.Text.Json;

namespace Alicia.Localization;

/// <summary>Stable graph order that keeps a shared continuation after every alternative branch.</summary>
public sealed class DialogFlowOrder
{
    public Dictionary<string, int> Nodes { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, int> SourceIds { get; } = new(StringComparer.Ordinal);
    public HashSet<string> Branches { get; } = new(StringComparer.Ordinal);
    public HashSet<string> Joins { get; } = new(StringComparer.Ordinal);
    public HashSet<string> BranchStarts { get; } = new(StringComparer.Ordinal);

    public static IReadOnlyList<string> Order(IEnumerable<string> nodeIds, IEnumerable<DialogEdge> connections)
    {
        var keys = nodeIds.Distinct(StringComparer.Ordinal).ToList();
        var known = keys.ToHashSet(StringComparer.Ordinal);
        var edges = connections.Where(edge => known.Contains(edge.Source) && known.Contains(edge.Target))
            .DistinctBy(edge => (edge.Source, edge.Target)).ToList();
        var outgoing = edges.GroupBy(edge => edge.Source).ToDictionary(group => group.Key, group => group.Select(edge => edge.Target).ToList(), StringComparer.Ordinal);
        var incoming = keys.ToDictionary(key => key, _ => 0, StringComparer.Ordinal);
        foreach (var edge in edges) incoming[edge.Target]++;
        var traversal = new Dictionary<string, int>(StringComparer.Ordinal);
        void Visit(string key)
        {
            if (!traversal.TryAdd(key, traversal.Count)) return;
            if (outgoing.TryGetValue(key, out var children)) foreach (string child in children) Visit(child);
        }
        foreach (string key in keys.Where(key => incoming[key] == 0).Concat(keys)) Visit(key);
        var ready = new PriorityQueue<string, int>();
        foreach (string key in keys.Where(key => incoming[key] == 0)) ready.Enqueue(key, traversal[key]);
        var result = new List<string>();
        var emitted = new HashSet<string>(StringComparer.Ordinal);
        while (result.Count < keys.Count)
        {
            // Cyclic/repeatable talks have no single chronological linearization. Break only
            // a stalled cycle, in stable source order, and retain every node exactly once.
            if (ready.Count == 0)
            {
                string remaining = keys.Where(key => !emitted.Contains(key)).MinBy(key => traversal[key])!;
                ready.Enqueue(remaining, traversal[remaining]);
            }
            string key = ready.Dequeue();
            if (!emitted.Add(key)) continue;
            result.Add(key);
            if (!outgoing.TryGetValue(key, out var children)) continue;
            foreach (string child in children)
                if (--incoming[child] == 0 && !emitted.Contains(child)) ready.Enqueue(child, traversal[child]);
        }
        return result;
    }

    public static DialogFlowOrder Read(JsonElement root)
    {
        var definitions = root.Child("nodes").Items().ToList();
        var edges = new List<DialogEdge>();
        foreach (var connection in root.Child("connections").Items())
        {
            var source = connection.Child("_sourceNode");
            var target = connection.Child("_targetNode");
            definitions.Add(source); definitions.Add(target);
            edges.Add(new DialogEdge(Key(source), Key(target), ""));
        }
        var nodes = definitions.Where(node => node.ValueKind == JsonValueKind.Object && node.TextValue("$ref").Length == 0)
            .GroupBy(Key, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var flow = new DialogFlowOrder();
        int order = 0;
        foreach (string key in Order(nodes.Keys, edges))
        {
            flow.Nodes[key] = order;
            var node = nodes[key];
            string trunk = node.Child("_actorNodeData").TextValue("_trunkId");
            if (trunk.Length > 0) flow.SourceIds.TryAdd(trunk, order);
            foreach (var text in CatalogScanner.Strings(node).Where(text => text.Path.Contains("option", StringComparison.OrdinalIgnoreCase)))
                flow.SourceIds.TryAdd(text.Value, order);
            order++;
        }
        foreach (var group in edges.GroupBy(edge => edge.Source))
            if (group.Select(edge => edge.Target).Distinct(StringComparer.Ordinal).Count() > 1)
            {
                flow.Branches.Add(group.Key);
                flow.BranchStarts.UnionWith(group.Select(edge => edge.Target));
            }
        foreach (var group in edges.GroupBy(edge => edge.Target))
            if (group.Select(edge => edge.Source).Distinct(StringComparer.Ordinal).Count() > 1) flow.Joins.Add(group.Key);
        return flow;
    }

    public int Rank(TextOccurrence line, string scene)
    {
        string node = LocalNode(line, scene);
        if (Nodes.TryGetValue(node, out int order)) return order;
        string sourceId = line.Source.Contains('#', StringComparison.Ordinal) ? line.Source[(line.Source.IndexOf('#') + 1)..] : line.Node;
        return SourceIds.GetValueOrDefault(sourceId, int.MaxValue);
    }

    public static string LocalNode(TextOccurrence line, string scene) =>
        line.Node.StartsWith(scene + ":", StringComparison.Ordinal) ? line.Node[(scene.Length + 1)..] : line.Node;

    private static string Key(JsonElement node) => node.TextValue("$ref") is { Length: > 0 } reference ? reference :
        node.TextValue("$id") is { Length: > 0 } id ? id : "inline:" + CatalogJson.Hash(node.GetRawTextSafe());
}
