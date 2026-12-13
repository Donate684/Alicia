using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal sealed class FactoryStatistics
{
    // Graph window and sample counts from FactoryTable and its localized rank labels.
    private readonly Series[] _ranks = [new(10, 6), new(30, 20), new(120, 15), new(240, 15),
        new(7200, 12), new(43200, 14)];
    private const int MaxResponseItems = 128;

    internal static ScFactoryNetworkStatistics BuildNetwork(InventoryManager inventory, TableAssetsLoader tables,
        string? region, Dictionary<string, FactoryPowerState> network, Dictionary<string, IReadOnlyList<string>> links)
    {
        var snapshot = new ScFactoryNetworkStatistics();
        if (region == null) return snapshot;
        var regions = (links.GetValueOrDefault(region) ?? [region]).ToHashSet(StringComparer.Ordinal);
        var powered = regions.Where(network.ContainsKey).SelectMany(r => network[r].PoweredNodes).ToHashSet();
        var nodes = inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        snapshot.Other.InPowerBuilding = powered.Count(id => nodes.TryGetValue(id, out var node) &&
            tables.GetFactoryNodeDefinition(node.TemplateId).Building.PowerConsume > 0);

        var distinctWires = new HashSet<(uint, uint)>();
        double length = 0;
        foreach (var wire in inventory.FactoryConnections)
        {
            if (wire.Type != 0 || wire.Ports.Count != 2 ||
                !FactoryPowerGraph.TryResolveNode(wire.Ports[0].Id, nodes, tables, wire.SceneName, out var first) ||
                !FactoryPowerGraph.TryResolveNode(wire.Ports[1].Id, nodes, tables, wire.SceneName, out var second) ||
                !powered.Contains(first.NodeId) || !powered.Contains(second.NodeId) ||
                first.NodeId == second.NodeId || first.SceneName != second.SceneName ||
                (wire.SceneName.Length > 0 && wire.SceneName != first.SceneName) ||
                !distinctWires.Add((Math.Min(first.NodeId, second.NodeId), Math.Max(first.NodeId, second.NodeId))))
                continue;
            double x = (double)first.GridX - second.GridX, y = 0, z = (double)first.GridY - second.GridY;
            if (first.WorldPosition is { } a && second.WorldPosition is { } b)
                (x, y, z) = ((double)a.X - b.X, (double)a.Y - b.Y, (double)a.Z - b.Z);
            length += Math.Sqrt(x * x + y * y + z * z);
        }
        snapshot.Other.PowerNetLengthSum = (int)Math.Min(int.MaxValue, Math.Round(length));

        var deposits = tables.FactoryMineAnchors.Where(a => regions.Contains(a.Region))
            .DistinctBy(a => (a.Scene, a.X, a.Y, a.Item)).ToLookup(a => a.Scene);
        int covered = CountCoveredDeposits(nodes.Values, tables, deposits);
        int total = deposits.Sum(group => group.Count());
        if (total > 0) snapshot.Other.InPowerMinerOnMine = (float)covered / total;
        return snapshot;
    }

    internal static int CountCoveredDeposits(IEnumerable<SavedFactoryNode> nodes, TableAssetsLoader tables,
        ILookup<string, FactoryMineAnchor> deposits) => CoveredDeposits(nodes, tables, deposits).Count;

    internal static HashSet<(string Scene, int X, int Y, string Item)> CoveredDeposits(
        IEnumerable<SavedFactoryNode> nodes, TableAssetsLoader tables, ILookup<string, FactoryMineAnchor> deposits)
    {
        var covered = new HashSet<(string Scene, int X, int Y, string Item)>();
        foreach (var node in nodes.Where(n => tables.FactoryMiners.ContainsKey(n.TemplateId)))
        {
            string item = FactoryMining.ResolveItem(node, tables);
            if (item.Length == 0) continue;
            var area = FactoryGeometry.Footprint(node.GridX, node.GridY, node.Direction, tables.FactoryBuildings[node.TemplateId].Range!);
            foreach (var deposit in deposits[node.SceneName].Where(a => a.Item == item &&
                         a.X >= area.Left && a.X < area.Right && a.Y >= area.Bottom && a.Y < area.Top))
                covered.Add((deposit.Scene, deposit.X, deposit.Y, deposit.Item));
        }
        return covered;
    }

    internal sealed class Changes
    {
        private readonly Dictionary<string, (long Gen, long Cost)> _items = new(StringComparer.Ordinal);
        public IReadOnlyDictionary<string, (long Gen, long Cost)> Items => _items;

        public void Add(string item, long delta)
        {
            var (gen, cost) = _items.GetValueOrDefault(item);
            _items[item] = delta > 0 ? (gen + delta, cost) : (gen, cost - delta);
        }
    }

    private sealed class Bucket(long key)
    {
        public long Key { get; } = key;
        public Dictionary<string, (long Gen, long Cost)> Items { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, (long Gen, long Cost)> PowerByRegion { get; } = new(StringComparer.Ordinal);
    }

    private sealed class Series(int seconds, int count)
    {
        public int Seconds { get; } = seconds;
        public Bucket?[] Buckets { get; } = new Bucket[count];
        public Bucket? Read(long key) => key >= 0 && Buckets[key % count] is { } bucket && bucket.Key == key
            ? bucket : null;
        public Bucket Write(long key) => Read(key) ?? (Buckets[key % count] = new(key));
    }

    public void Record(long seconds, Changes changes, string? region, FactoryPowerState? power)
    {
        if (seconds < 0 || (changes.Items.Count == 0 && power == null)) return;
        foreach (var series in _ranks)
        {
            var bucket = series.Write(seconds / series.Seconds);
            foreach (var (item, (generated, used)) in changes.Items)
            {
                var (gen, cost) = bucket.Items.GetValueOrDefault(item);
                bucket.Items[item] = (gen + generated, cost + used);
            }
            if (region != null && power != null)
                bucket.PowerByRegion[region] = (power.Generation, power.Consumption);
        }
    }

    internal static Task HandleAsync(SessionContext ctx, CsHead head, byte[] body)
    {
        using var stream = new MemoryStream(body);
        var request = Serializer.Deserialize<CsFactoryStatisticRequire>(stream);
        string scene = ctx.Interest.CurrentScene;
        string? region = ctx.Tables.GetFactoryRegion(scene, ctx.LevelData.GetScene(scene));
        var response = ctx.Interest.FactoryStatistics.Build(request, DiagnosticExecution.UtcNow.ToUnixTimeSeconds(),
            region, ctx.Tables.Items.ContainsKey);
        return ctx.SendAsync(CmdId.ScFactoryStatisticRequire, head.UpSeqId, response);
    }

    internal ScFactoryStatisticRequire Build(CsFactoryStatisticRequire request, long seconds, string? region,
        Func<string, bool> knownItem)
    {
        var reply = new ScFactoryStatisticRequire();
        if (request.RankPower >= 2 && request.RankPower <= _ranks.Length)
        {
            var series = _ranks[request.RankPower - 1];
            reply.Power = Project(series, seconds, request.RankPower,
                bucket => region != null ? bucket.PowerByRegion.GetValueOrDefault(region) : default);
        }
        if (request.RankProductivity < 1 || request.RankProductivity > _ranks.Length) return reply;

        var productivity = _ranks[request.RankProductivity - 1];
        IEnumerable<string> itemIds = request.ProductivityItemIds;
        if (request.AllProductivity)
        {
            long current = seconds / productivity.Seconds;
            itemIds = itemIds.Concat(productivity.Buckets
                .Where(b => b != null && b.Key <= current && b.Key > current - productivity.Buckets.Length)
                .SelectMany(b => b!.Items.Keys).Order(StringComparer.Ordinal));
        }
        foreach (string item in itemIds.Distinct(StringComparer.Ordinal).Where(knownItem).Take(MaxResponseItems))
        {
            reply.Productivity[item] = Project(productivity, seconds, request.RankProductivity, bucket =>
            {
                var (gen, cost) = bucket.Items.GetValueOrDefault(item);
                return (gen * 60 / productivity.Seconds, cost * 60 / productivity.Seconds);
            });
        }
        return reply;
    }

    private static ScdFactoryStatisticRecord Project(Series series, long seconds, int rank,
        Func<Bucket, (long Gen, long Cost)> read)
    {
        var result = new ScdFactoryStatisticRecord { Rank = rank };
        long current = seconds / series.Seconds;
        for (long key = current - series.Buckets.Length + 1; key <= current; key++)
        {
            var (gen, cost) = series.Read(key) is { } bucket ? read(bucket) : default;
            result.PointsGen.Add(gen);
            result.PointsCost.Add(cost);
        }
        return result;
    }
}
