using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryStatisticsTests
{
    [Fact]
    public void CompletedMachineCyclesCountBothSidesAndAgeOutOfTheRequestedWindow()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string quartz = "item_quartz_sand", glass = "item_quartz_glass";
        var saves = new SavedFactoryMachine { Buffers = new() { [41] = new() { [quartz] = 3 } } };
        var changes = new FactoryStatistics.Changes();
        long frames = FactoryProduction.FramesToNextCycle(saves, "furnance_1", tables);
        Assert.True(FactoryProduction.Advance(saves, "furnance_1", tables, frames * 2, changes.Add));
        var statistics = new FactoryStatistics();
        const string region = "region";
        statistics.Record(110, changes, region, new FactoryPowerState(new HashSet<uint>(), 100, 5));
        var request = new CsFactoryStatisticRequire
        {
            RankPower = 2, RankProductivity = 1, AllProductivity = true,
            ProductivityItemIds = [quartz, quartz, "unknown"]
        };
        var reply = statistics.Build(request, 112, region, tables.Items.ContainsKey);
        Assert.Equal(2, reply.Productivity.Count);
        Assert.Equal(12, reply.Productivity[quartz].PointsCost[^1]);
        Assert.Equal(12, reply.Productivity[glass].PointsGen[^1]);
        Assert.Equal(20, reply.Power!.PointsGen.Count);
        Assert.Equal(100, reply.Power.PointsGen[^1]);
        Assert.Equal(5, reply.Power.PointsCost[^1]);
        reply = statistics.Build(request, 170, "other", tables.Items.ContainsKey);
        Assert.Equal(quartz, Assert.Single(reply.Productivity).Key);
        Assert.All(reply.Productivity[quartz].PointsCost, value => Assert.Equal(0L, value));
        Assert.All(reply.Power!.PointsGen, value => Assert.Equal(0L, value));
    }
}
