using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

internal sealed class FactoryStatistics
{
    // Graph window and sample counts from FactoryTable and its localized rank labels.
    private readonly Series[] _ranks = [new(10, 6), new(30, 20), new(120, 15), new(240, 15),
        new(7200, 12), new(43200, 14)];
    private const int MaxResponseItems = 128;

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
