using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class MiningProductionTests
{
    [Theory]
    [InlineData(18402, 18402, 50)]
    [InlineData(10000, 10000, 50)]
    [InlineData(9999, 10000, 49)]
    public void WirelessMiningPreservesCargoWhenFactoryDepotRunsOutOfRoom(long stored, long expected, int buffered)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string ore = "item_originium_ore";
        var miner = Miner("miner_2");
        miner.Machine!.Buffers[51] = new() { [ore] = 50 };
        var depot = new Dictionary<string, long> { [ore] = stored };
        var previous = new Dictionary<string, long?>();
        FactoryMiningTransport.Advance(miner, tables, FactoryMiningTransport.Cooldown(miner, tables), ore,
            (_, _) => { }, depot, previous);
        Assert.Equal(expected, depot[ore]);
        Assert.Equal(buffered, miner.Machine.Buffers[51][ore]);
        if (stored == expected) Assert.Empty(previous);
        else Assert.Equal(stored, previous[ore]);
    }

    [Fact]
    public void DepositFromBackpackMovesOnlyAvailableSpace()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string ore = "item_originium_ore";
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new()
        {
            FactoryItems = new() { [ore] = 9998 },
            BagGrids = [new() { GridIndex = 0, Id = ore, Count = 5 }]
        }, tables);
        var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        Assert.True(inventory.MoveBagToFactoryDepot([0], tables, depots, grids, removed));
        Assert.Equal(10000, depots[ItemDepotType.Factory][ore]);
        Assert.Equal(3, Assert.Single(grids).Count);
        Assert.Empty(removed);
        Assert.True(inventory.MoveBagToFactoryDepot([0], tables, [], [], []));
        Assert.Equal(3, inventory.GetBagCount(ore));
    }

    [Fact]
    public void OriginalAnchors_SelectOnlyCompatibleMineralInFootprint_AndStopAtSourceBufferLimit()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var node = Miner();
        Assert.Equal("item_originium_ore", FactoryMining.ResolveItem(node, tables));
        Assert.True(FactoryMining.Advance(node, tables, 120));
        Assert.Equal(30000, node.Machine!.Progress);
        Assert.Empty(node.Machine.Buffers[51]);
        Assert.True(FactoryMining.Advance(node, tables, 120));
        Assert.Equal(1, node.Machine.Buffers[51]["item_originium_ore"]);
        FactoryMining.Advance(node, tables, 1000000);
        Assert.Equal(50, node.Machine.Buffers[51]["item_originium_ore"]);
        Assert.True(FactoryMining.Blocked(node, tables));
        Assert.False(FactoryMining.Advance(node, tables, 240));
        node.SceneName = "map01_lv002";
        Assert.Empty(FactoryMining.ResolveItem(node, tables));
        node.SceneName = "map01_lv001"; node.GridX = 0; node.GridY = 0;
        Assert.Empty(FactoryMining.ResolveItem(node, tables));
        // Reconstruction never infers an ore from the miner's single-entry mineable list alone.
        Assert.False(FactoryMining.Advance(node, tables, 240));
        Assert.All(tables.FactoryMineAnchors, a => Assert.True(
            a.Item is "item_originium_ore" or "item_quartz_sand" or "item_iron_ore"));
    }

    [Theory]
    [InlineData("miner_1", false, false)]
    [InlineData("miner_1", false, true)]
    [InlineData("miner_2", true, false)]
    [InlineData("miner_2", true, true)]
    public async Task Mining_UsesAuthoredPowerRequirement_AndPreservesProgressPickupAndRollback(
        string template, bool requiresPower, bool withBelt)
    {
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-mining-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var clock = new DiagnosticExecution(step);
        var interest = Session();
        interest.Inventory.FactoryNodes.Add(Miner(template));
        if (withBelt)
            interest.Inventory.FactoryNodes.Add(new() { NodeId = 30, TemplateId = "grid_belt_01", SceneName = "map01_lv001",
                Belt = new() { Points = [new(-90, 80)], PaidUnits = 1, DirectionIn = 0, DirectionOut = 0 } });
        if (requiresPower)
        {
            interest.Inventory.FactoryNodes.AddRange([new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = "map01_lv001" },
                new() { NodeId = 22, TemplateId = "power_pole_1", SceneName = "map01_lv001", GridX = -68, GridY = 69 }]);
            interest.Inventory.FactoryConnections.Add(new() { SceneName = "map01_lv001", Ports = [new() { Id = 1 }, new() { Id = 2201 }] });
        }
        Assert.Equal(!requiresPower, Assert.Single(FactoryNodeBuilder.Build(Node(), tables, false).Components,
            component => component.Collector != null).Collector!.InPower);
        try
        {
            await Tick(0); await Tick(2);
            Assert.Equal(30000, Node().Machine!.Progress);
            Assert.Empty(Node().Machine!.Buffers[51]);
            Node().Disabled = true; await Tick(30);
            Assert.Equal(30000, Node().Machine!.Progress);
            Node().Disabled = false;
            if (requiresPower)
            {
                var connection = Assert.Single(interest.Inventory.FactoryConnections);
                interest.Inventory.FactoryConnections.Clear(); await Tick(30);
                Assert.Equal(30000, Node().Machine!.Progress);
                interest.Inventory.FactoryConnections.Add(connection);
            }
            var state = interest.ExportInventorySave();
            interest = Session(); interest.Inventory.LoadFromSave(state, tables);
            await Tick(3600); // Offline production is explicitly paused.
            Assert.Equal(30000, Node().Machine!.Progress);
            var focus = await Send(new CsFactoryHsFb { NodeIdList = [19] }, 202, 30);
            var hs = Read<ScFactoryHs>(focus.Single(p => p.Head.MsgId == 221).Body);
            Assert.Equal(30UL, focus.Single(p => p.Head.MsgId == 221).Head.UpSeqId);
            Assert.Equal(129600, hs.FbList.Single(p => p.Collector != null).Collector!.ProgressIncrPerMs);
            Assert.Equal(259200000, hs.FbList.Single(p => p.Collector != null).Collector!.CurrentProgress);
            string blocked = Path.Combine(root, "blocked"); Directory.CreateDirectory(root); File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked)) Assert.False(await Tick(2));
            Assert.Equal(30000, Node().Machine!.Progress);
            await Tick(0);
            Assert.Equal(1, Node().Machine!.Buffers[51]["item_originium_ore"]);
            Assert.Equal(1, PlayerSaveManager.LoadInventory(interest.Uid).FactoryNodes.Single(n => n.NodeId == 19).Machine!.Buffers[51]["item_originium_ore"]);
            var request = new CsFactoryOp { Index = "CHANNEL_ITEM_TRANSFER", OpType = 12,
                MoveItemCacheToBag = new() { ComponentId = 1902, ItemId = "item_originium_ore" } };
            var pickup = await Send(request, 203, 31);
            Assert.Equal(0, Read<ScFactoryOpRet>(pickup.Single(p => p.Head.MsgId == 223).Body).RetCode);
            Assert.Equal(1, interest.Inventory.GetBagCount("item_originium_ore"));
            Assert.Empty(Node().Machine!.Buffers[51]);
            var statistics = Assert.Single(await Send(new CsFactoryStatisticRequire
                { RankProductivity = 1, ProductivityItemIds = ["item_originium_ore"] }, 237, 35));
            Assert.Equal(243, statistics.Head.MsgId);
            Assert.Equal(35UL, statistics.Head.UpSeqId);
            var ore = Read<ScFactoryStatisticRequire>(statistics.Body).Productivity["item_originium_ore"];
            Assert.Equal(6, ore.PointsGen.Count);
            Assert.Equal(6, ore.PointsGen[^1]); // One ore in a ten-second sample.
            Assert.All(ore.PointsCost, amount => Assert.Equal(0L, amount));
            var retry = await Send(request, 203, 31);
            Assert.Equal(1, interest.Inventory.GetBagCount("item_originium_ore"));
            Assert.Single(retry);
            await Tick(4);
            Assert.Equal(1, Node().Machine!.Buffers[51]["item_originium_ore"]);
            var off = await Send(new CsFactoryOp { Index = "ENABLE", OpType = 6,
                EnableNode = new() { NodeId = 19, Enable = false } }, 203, 32);
            Assert.Equal(0, Read<ScFactoryOpRet>(off.Single(p => p.Head.MsgId == 223).Body).RetCode);
            await Tick(40); Assert.Equal(1, Node().Machine!.Buffers[51]["item_originium_ore"]);
            var stopped = await Send(new CsFactoryHsFb { NodeIdList = [19] }, 202, 33);
            Assert.Equal(0, Read<ScFactoryHs>(stopped.Single(p => p.Head.MsgId == 221).Body).FbList.Single(p => p.Collector != null).Collector!.ProgressIncrPerMs);
            var undone = await Send(new CsFactoryHsFb { Undo = true, NodeIdList = [19] }, 202, 34);
            Assert.Empty(Read<ScFactoryHs>(undone.Single(p => p.Head.MsgId == 221).Body).FbList);

            var captured = Convert.FromHexString("0A154348414E4E454C5F4954454D5F5452414E5346455210111A06746573743031DA010508E3121001");
            var wireless = Read<CsFactoryOp>(captured);
            Assert.Equal(17, wireless.OpType);
            Assert.Equal(2403u, wireless.CacheTransportEnable!.ComponentId);
            wireless.CacheTransportEnable.ComponentId = 1903;
            var switched = await Send(wireless, 203, 36);
            var reply = Read<ScFactoryOpRet>(switched.Single(p => p.Head.MsgId == 223).Body);
            if (!requiresPower)
            {
                Assert.Equal(1, reply.RetCode);
                Assert.False(Node().Machine!.WirelessEnabled);
                return;
            }
            Assert.Equal(0, reply.RetCode);
            Assert.NotNull(reply.CacheTransportEnable);
            Assert.True(Assert.Single(PlayerSaveManager.LoadInventory(interest.Uid).FactoryNodes, n => n.NodeId == 19).Machine!.WirelessEnabled);
            Assert.Empty(interest.Inventory.FactoryItems);
            await Send(new CsFactoryOp { OpType = 6, EnableNode = new() { NodeId = 19, Enable = true } }, 203, 37);
            await Tick(9);
            Assert.Equal(540, Node().Machine!.WirelessFrames);
            Assert.Empty(interest.Inventory.FactoryItems);
            var link = Assert.Single(interest.Inventory.FactoryConnections);
            interest.Inventory.FactoryConnections.Clear();
            await Tick(12);
            Assert.Equal(540, Node().Machine!.WirelessFrames);
            interest.Inventory.FactoryConnections.Add(link);
            using (PlayerSaveManager.UseIsolatedRoot(blocked)) Assert.False(await Tick(1));
            Assert.Equal(540, Node().Machine!.WirelessFrames);
            Assert.Equal(3, Node().Machine!.Buffers[51]["item_originium_ore"]);
            Assert.Empty(interest.Inventory.FactoryItems);
            await Tick(0);
            Assert.Equal(0, Node().Machine!.WirelessFrames);
            Assert.Empty(Node().Machine!.Buffers[51]);
            Assert.Equal(3, interest.Inventory.FactoryItems["item_originium_ore"]);
            interest = Session();
            interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), tables);
            await Tick(120);
            Assert.True(Node().Machine!.WirelessEnabled);
            Assert.Equal(0, Node().Machine!.WirelessFrames);
            var wirelessFocus = await Send(new CsFactoryHsFb { NodeIdList = [19] }, 202, 38);
            Assert.Equal(60, Read<ScFactoryHs>(wirelessFocus.Single(p => p.Head.MsgId == 221).Body)
                .FbList.Single(p => p.CacheTransport != null).CacheTransport!.ProgressIncrPerMs);
            wireless.CacheTransportEnable.Enable = false;
            await Send(wireless, 203, 39);
            await Tick(10);
            Assert.False(Node().Machine!.WirelessEnabled);
            Assert.Equal(3, interest.Inventory.FactoryItems["item_originium_ore"]);
            Assert.Equal(3, Node().Machine!.Buffers[51]["item_originium_ore"]);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
        SceneInterestManager Session() { var s = new SceneInterestManager { Uid = "mining" }; s.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), new(), new()); return s; }
        SavedFactoryNode Node() => interest.Inventory.FactoryNodes.Single(n => n.NodeId == 19);
        async Task<bool> Tick(int seconds)
        {
            step.UtcTime = step.UtcTime.AddSeconds(seconds); using var output = new MemoryStream();
            return await server.FactorySync.AdvanceFactoryAsync(server.CreateContext(output, interest, CancellationToken.None));
        }
        async Task<List<(CsHead Head, byte[] Body)>> Send(object request, int command, ulong sequence)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request); using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", flags)!.Invoke(server,
                [output, command, body.ToArray(), new CsHead { UpSeqId = sequence }, "mining-test", interest, CancellationToken.None])!;
            var bytes = output.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int o = 0; o < bytes.Length;)
            {
                int h = bytes[o], b = bytes[o + 1] | bytes[o + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(o + 3)..(o + 3 + h)]), bytes[(o + 3 + h)..(o + 3 + h + b)])); o += 3 + h + b;
            }
            return frames;
        }
    }
    [Fact]
    public void MiningOutput_RoutesThroughCommonConveyor_WithoutDuplicatingOre()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var source = Miner("miner_2");
        source.Machine!.Buffers[51] = new() { ["item_originium_ore"] = 1 };
        var building = tables.FactoryBuildings[source.TemplateId];
        var port = building.OutputPorts[0];
        int side = port.Side;
        var (dx, dy) = side switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
        var cell = new FactoryCell(source.GridX + building.Range!.X + port.Point.X + dx,
            source.GridY + building.Range.Y + port.Point.Y + dy);
        var belt = new SavedFactoryNode { NodeId = 30, TemplateId = "grid_belt_01", SceneName = source.SceneName,
            Belt = new() { Points = [cell], PaidUnits = 1, DirectionIn = (side + 2) % 4, DirectionOut = side } };
        var sink = new SavedFactoryNode { NodeId = 31, TemplateId = "grid_belt_01", SceneName = source.SceneName,
            Belt = new() { Points = [new(cell.X + dx, cell.Y + dy)], PaidUnits = 1, DirectionIn = (side + 2) % 4, DirectionOut = side } };
        var route = FactoryConveyor.Resolve([source, belt, sink], tables).Single(r => r.Node == belt);
        Assert.Equal(source, route.From!.Node);
        Assert.Equal(51, route.From.Buffer);
        source.Machine.WirelessEnabled = true;
        Assert.Null(FactoryConveyor.Resolve([source, belt, sink], tables).Single(r => r.Node == belt).From);
        source.Machine.WirelessEnabled = false;
        Assert.True(FactoryConveyor.Step(route, tables, 1000, []));
        Assert.Empty(source.Machine.Buffers[51]);
        Assert.Equal("item_originium_ore", belt.Belt.Cargo);
        Assert.Equal("", sink.Belt.Cargo);
    }

    private static SavedFactoryNode Miner(string template = "miner_1") =>
        new() { NodeId = 19, TemplateId = template, SceneName = "map01_lv001", GridX = -72, GridY = 68, Machine = new() };
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
}
