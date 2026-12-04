using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryStatisticsTests
{
    [Fact]
    public void NetworkCountsPoweredFacilitiesDistinctLinesAndCoveredDeposits()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var mine = tables.FactoryMineAnchors.First(a => a.Item == "item_originium_ore");
        var inventory = new InventoryManager();
        inventory.FactoryNodes.AddRange([
            new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = mine.Scene, WorldPosition = new() },
            new() { NodeId = 2, TemplateId = "miner_2", SceneName = mine.Scene, GridX = mine.X, GridY = mine.Y,
                WorldPosition = new() { X = 3, Z = 4 } },
            new() { NodeId = 3, TemplateId = "furnance_1", SceneName = mine.Scene }
        ]);
        SavedFactoryConnection Wire(uint from, uint to) => new()
        {
            SceneName = mine.Scene, Ports = [new() { Id = from }, new() { Id = to }]
        };
        inventory.FactoryConnections.AddRange([Wire(1, 2), Wire(2, 1), Wire(1, 3)]);
        var network = new Dictionary<string, FactoryPowerState>
        {
            [mine.Region] = new(new HashSet<uint> { 1, 2 }, 100, 5)
        };
        var stats = FactoryStatistics.BuildNetwork(inventory, tables, mine.Region, network, []).Other;
        Assert.Equal(1, stats.InPowerBuilding);
        Assert.Equal(5, stats.PowerNetLengthSum);
        Assert.InRange(stats.InPowerMinerOnMine, float.Epsilon, 1);
    }

    [Fact]
    public void CoreStaffAffectsOnlyAuthoredFacilitiesAndMineralTypes()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var player = new SceneInterestManager();
        const string wolf = "chr_0006_wolfgd", azrila = "chr_0009_azrila";
        player.OwnedChars.AddRange([wolf, azrila]);
        var hub = new SavedFactoryNode { TemplateId = "sp_hub_1", Workers = [new(wolf, 0, 1), new(azrila, 1, 1)] };
        player.Inventory.FactoryNodes.Add(hub);
        var staff = FactoryStaffHandler.BuildHubSkillBoards(player, tables);
        var miner = new SavedFactoryNode { TemplateId = "miner_2", Machine = new() };
        int unmodified = tables.FactoryMiners[miner.TemplateId].Speed;
        int improved = FactoryMining.StaffSpeed(miner, tables, "item_originium_ore", staff[miner.TemplateId]);
        Assert.True(improved > unmodified);
        Assert.Equal(unmodified, FactoryMining.StaffSpeed(miner, tables, "item_quartz_sand", staff[miner.TemplateId]));
        Assert.True(FactoryMining.Advance(miner, tables, 1, "item_originium_ore", staffSpeed: improved));
        Assert.Equal(improved, miner.Machine.Progress);
        var furnace = new SavedFactoryNode { TemplateId = "furnance_1" };
        Assert.True(FactoryPowerGraph.Consumption(furnace, tables, staff) < FactoryPowerGraph.Consumption(furnace, tables, null));
        hub.Workers = null;
        Assert.Empty(FactoryStaffHandler.BuildHubSkillBoards(player, tables));
    }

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
