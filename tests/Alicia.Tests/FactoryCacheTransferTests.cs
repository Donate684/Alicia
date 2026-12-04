using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryCacheTransferTests
{
    [Fact]
    public async Task DismantlingDrillReturnsFullOutputOnceAndRollsBackFailedSave()
    {
        using var f = new Fixture(false);
        const string ore = "item_originium_ore";
        const string drill = "item_port_miner_1";
        f.Reload(new()
        {
            FactoryNodes = [new() { NodeId = 19, SceneName = "map01_lv001", TemplateId = "miner_1",
                Machine = new() { Progress = 250, Buffers = new() { [51] = new() { [ore] = 50 } } } }],
            FactoryItems = new() { [ore] = 7 }
        });
        var request = Serializer.Deserialize<CsFactoryOp>(
            new MemoryStream(Convert.FromHexString("0A104348414E4E4C455F4255494C44494E4710036A020813")));
        Assert.Equal(19u, request.Dismantle!.NodeId);

        Directory.CreateDirectory(f.Root);
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(994, request))).RetCode);
        Assert.Equal(7, f.Interest.Inventory.FactoryItems[ore]);
        Assert.Equal(50, Assert.Single(f.Interest.Inventory.FactoryNodes).Machine!.Buffers[51][ore]);
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(drill));

        var frames = await f.Execute(994, request);
        var ack = Assert.Single(frames, frame => frame.Head.MsgId == 223);
        Assert.Equal(994UL, ack.Head.UpSeqId);
        Assert.NotNull(Reply(ack).Dismantle);
        Assert.Equal(0, Reply(ack).RetCode);
        var inventory = Assert.Single(frames, frame => frame.Head.MsgId == 101);
        var delta = Serializer.Deserialize<ScItemBagSyncModify>(new MemoryStream(inventory.Body));
        Assert.Equal(57, delta.FactoryDepot!.Items[ore]);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(drill));
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Empty(saved.FactoryNodes);
        Assert.Equal(57, saved.FactoryItems[ore]);
        Assert.Equal(ack.Body, Assert.Single(await f.Execute(994, request)).Body);
        Assert.Equal(57, f.Interest.Inventory.FactoryItems[ore]);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(drill));
    }

    [Fact]
    public async Task DismantlingProducerReturnsInputAndOutputWithoutFinishingCycle()
    {
        using var f = new Fixture(false);
        const string input = "item_quartz_glass", output = "item_glass_cmpt";
        const string building = "item_port_cmpt_mc_1";
        f.Reload(new()
        {
            FactoryNodes = [new() { NodeId = 23, SceneName = "map01_lv001", TemplateId = "component_mc_1",
                Machine = new() { Progress = 10200, FormulaId = "component_glass_cmpt_1",
                    Buffers = new() { [41] = new() { [input] = 3 }, [51] = new() { [output] = 1 } } } }],
            FactoryItems = new() { [input] = 7, [output] = 9 }
        });
        var request = Serializer.Deserialize<CsFactoryOp>(
            new MemoryStream(Convert.FromHexString("0A104348414E4E4C455F4255494C44494E4710036A020817")));

        f.Interest.Inventory.FactoryItems[output] = long.MaxValue;
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(278, request))).RetCode);
        Assert.Equal(7, f.Interest.Inventory.FactoryItems[input]);
        f.Interest.Inventory.FactoryItems[output] = 9;

        Directory.CreateDirectory(f.Root);
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(279, request))).RetCode);
        var machine = Assert.Single(f.Interest.Inventory.FactoryNodes).Machine!;
        Assert.Equal(10200, machine.Progress);
        Assert.Equal(3, machine.Buffers[41][input]);
        Assert.Equal(1, machine.Buffers[51][output]);
        Assert.Equal(7, f.Interest.Inventory.FactoryItems[input]);
        Assert.Equal(9, f.Interest.Inventory.FactoryItems[output]);
        Assert.Equal(0, f.Interest.Inventory.GetTotalCount(building));

        var frames = await f.Execute(279, request);
        var ack = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet);
        Assert.Equal(279UL, ack.Head.UpSeqId);
        Assert.Equal(0, Reply(ack).RetCode);
        Assert.NotNull(Reply(ack).Dismantle);
        var inventory = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var delta = Serializer.Deserialize<ScItemBagSyncModify>(new MemoryStream(inventory.Body));
        Assert.Equal(10, delta.FactoryDepot!.Items[input]);
        Assert.Equal(10, delta.FactoryDepot.Items[output]);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Empty(saved.FactoryNodes);
        Assert.Equal(10, saved.FactoryItems[input]);
        Assert.Equal(10, saved.FactoryItems[output]);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(building));
        Assert.Equal(ack.Body, Assert.Single(await f.Execute(279, request)).Body);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(280, request))).RetCode);
        Assert.Equal(10, f.Interest.Inventory.FactoryItems[input]);
        Assert.Equal(10, f.Interest.Inventory.FactoryItems[output]);
        Assert.Equal(1, f.Interest.Inventory.GetTotalCount(building));
    }

    [Fact]
    public async Task ExtendingConveyorAtItsLastCellKeepsCargoAndReplacesTheRoute()
    {
        using var f = new Fixture(false);
        f.LoadConstructionAreas();
        const string scene = "map01_lv001", template = "grid_belt_01", cargo = "item_glass_cmpt";
        var oldBelt = new SavedFactoryBelt
        {
            Points = [new(34, -6), new(34, -5)], Cargo = cargo, RemainingFrames = 17, LoadedTms = 1234
        };
        var existing = new SavedFactoryNode
        {
            NodeId = 66, NodeType = (int)FactoryNodeKind.BoxConveyor, SceneName = scene, TemplateId = template,
            GridX = 34, GridY = -6, Belt = oldBelt
        };
        f.Reload(new()
        {
            FactoryNodes = [existing], NextFactoryNodeId = 67,
            UnlockedTechnologies = [FactoryTechnology.ConveyorResearch]
        });
        var request = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(Convert.FromHexString(
            "0A104348414E4E4C455F434F4E5645594F521002624C0A0C677269645F62656C745F303110011802220D082210FBFFFFFFFFFFFFFFFF01220D082510FBFFFFFFFFFFFFFFFF01220D082510FAFFFFFFFFFFFFFFFF012A0B6D617030315F6C76303031")));
        var placement = request.PlaceBoxConveyor!;
        var originalPoints = placement.Points;
        placement.Points = [new(34, -5), new(34, -6), new(35, -6)];
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(270, request))).RetCode);
        placement.Points = originalPoints;

        var occupied = new SavedFactoryNode
        {
            NodeId = 68, NodeType = (int)FactoryNodeKind.BoxConveyor, SceneName = scene, TemplateId = template,
            GridX = 36, GridY = -5, Belt = new() { Points = [new(36, -5)] }
        };
        f.Interest.Inventory.FactoryNodes.Add(occupied);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(269, request))).RetCode);
        f.Interest.Inventory.FactoryNodes.Remove(occupied);

        Directory.CreateDirectory(f.Root);
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(271, request))).RetCode);
        var preserved = Assert.Single(f.Interest.Inventory.FactoryNodes);
        Assert.Equal(66u, preserved.NodeId);
        Assert.Equal(oldBelt.Points, preserved.Belt!.Points);
        Assert.Equal(cargo, preserved.Belt.Cargo);
        Assert.Equal(17, preserved.Belt.RemainingFrames);

        var frames = await f.Execute(271, request);
        var ack = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet);
        Assert.Equal(271UL, ack.Head.UpSeqId);
        Assert.True(Reply(ack).RetCode == 0, Reply(ack).ErrMessage);
        Assert.Equal(67u, Assert.Single(Reply(ack).PlaceBoxConveyor!.NodeId));
        var update = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionNodes);
        var delta = Serializer.Deserialize<ScFactoryModifyRegionNodes>(new MemoryStream(update.Body));
        Assert.Equal(66u, Assert.Single(delta.RemoveNodes));
        var wire = Assert.Single(delta.Nodes);
        Assert.Equal(67u, wire.NodeId);
        Assert.Equal(cargo, Assert.Single(Assert.Single(wire.Components).BoxConveyor!.Items).Id);
        var saved = Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes).Belt!;
        Assert.Equal(new FactoryCell[] { new(34, -6), new(34, -5), new(35, -5), new(36, -5), new(37, -5), new(37, -6) },
            FactoryConveyor.Cells(saved.Points));
        Assert.Equal(0, saved.DirectionIn);
        Assert.Equal(2, saved.DirectionOut);
        Assert.Equal(cargo, saved.Cargo);
        Assert.Equal(1234, saved.LoadedTms);
        Assert.True(saved.RemainingFrames > 17);
        Assert.Equal(ack.Body, Assert.Single(await f.Execute(271, request)).Body);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(272, request))).RetCode);
    }

    [Fact]
    public async Task ConveyorPickupUsesItemIndexAndPersistsTheRestOfTheQueue()
    {
        using var f = new Fixture(false);
        const string glass = "item_glass_cmpt", quartz = "item_quartz_glass";
        f.Reload(new()
        {
            FactoryNodes = [new() { NodeId = 14, SceneName = "map01_lv001", TemplateId = "grid_belt_01",
                NodeType = (int)FactoryNodeKind.BoxConveyor, Belt = new()
                {
                    Points = [new(10, 10), new(15, 10)], Cargo = glass, RemainingFrames = 120, LoadedTms = 1000,
                    FollowingCargo = [new(quartz, 240, 3000), new(glass, 360, 5000)]
                } }]
        });
        var request = new CsFactoryOp { Index = "pickup", OpType = (int)FactoryOpType.MoveItemConveyorToBag,
            MoveItemConveyorToBag = new() { ComponentId = 1401, Index = 1 } };
        var frames = await f.Execute(32, request);
        var ack = Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet);
        Assert.NotNull(Reply(ack).MoveItemConveyorToBag);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        var belt = Assert.Single(saved.FactoryNodes).Belt!;
        Assert.Equal(2, belt.CargoCount);
        Assert.Equal(new SavedConveyorCargo(glass, 120, 1000), belt.CargoAt(0));
        Assert.Equal(new SavedConveyorCargo(glass, 360, 5000), belt.CargoAt(1));
        Assert.Equal(quartz, Assert.Single(saved.BagGrids).Id);
        Assert.Equal(ack.Body, Assert.Single(await f.Execute(32, request)).Body);

        f.Reload(saved);
        request.MoveItemConveyorToBag.All = true;
        frames = await f.Execute(33, request);
        Assert.NotNull(Reply(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet)).MoveItemConveyorToBag);
        Assert.Equal(2, f.Interest.Inventory.GetBagCount(glass));
        Assert.Equal(1, f.Interest.Inventory.GetBagCount(quartz));
        Assert.Equal(0, Assert.Single(PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes).Belt!.CargoCount);
    }

    [Fact]
    public async Task FactoryDepotFillsInputToCapacityWithAtomicSaveAndCorrelatedRetry()
    {
        using var f = new Fixture(false);
        const string item = "item_originium_ore";
        var raw = Convert.FromHexString("0A154348414E4E454C5F4954454D5F5452414E53464552100DBA01170A126974656D5F6F726967696E69756D5F6F726510A60D");
        var request = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(raw));
        Assert.Equal(13, request.OpType);
        Assert.Equal(item, request.MoveItemDepotToCache!.ItemId);
        Assert.Equal(1702u, request.MoveItemDepotToCache.ComponentId);
        f.Interest.Inventory.FactoryItems[item] = 55;
        request.MoveItemDepotToCache.ComponentId = 1403;
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(10, request))).RetCode);
        request.MoveItemDepotToCache.ComponentId = 1402;
        Directory.CreateDirectory(f.Root);
        string blocked = Path.Combine(f.Root, "blocked"); File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(11, request))).RetCode);
        Assert.Equal(55, f.Interest.Inventory.FactoryItems[item]);
        Assert.False(f.Interest.Inventory.FactoryNodes.Single().Machine!.Buffers.ContainsKey(41));

        var frames = await f.Execute(11, request);
        var ack = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet);
        int inventory = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        int commit = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModify);
        Assert.True(inventory >= 0 && commit > inventory && ack > commit);
        Assert.Equal(11UL, frames[ack].Head.UpSeqId);
        Assert.NotNull(Reply(frames[ack]).MoveItemDepotToCache);
        Assert.Equal(0, Reply(frames[ack]).RetCode);
        var delta = Serializer.Deserialize<ScItemBagSyncModify>(new MemoryStream(frames[inventory].Body));
        Assert.Equal(5, delta.FactoryDepot!.Items[item]);
        Assert.Null(delta.Bag);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Equal(5, saved.FactoryItems[item]);
        Assert.Equal(50, saved.FactoryNodes.Single().Machine!.Buffers[41][item]);
        Assert.Equal(frames[ack].Body, Assert.Single(await f.Execute(11, request)).Body);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(12, request))).RetCode);
        Assert.Equal(5, f.Interest.Inventory.FactoryItems[item]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TakingLastInputReturnsOreAndCancelsUnfinishedCycle(bool depot)
    {
        const string ore = "item_originium_ore";
        using var f = new Fixture(depot);
        var machine = f.Interest.Inventory.FactoryNodes.Single().Machine!;
        machine.FormulaId = "furnance_crystal_shell_1";
        machine.Progress = 3600;
        machine.Buffers[41] = new() { [ore] = 3 };
        if (depot)
            f.Request.MoveItemCacheToDepot = new() { ComponentId = 1402, ItemId = ore };
        else
            f.Request.MoveItemCacheToBag = new() { ComponentId = 1402, ItemId = ore };

        f.AssertCommit(await f.Execute(1), 1, ore);
        var inventory = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        var saved = inventory.FactoryNodes.Single().Machine!;
        Assert.Empty(saved.Buffers[41]);
        Assert.Equal(0, saved.Progress);
        Assert.Empty(saved.FormulaId);
        Assert.Equal(3L, depot ? inventory.FactoryItems[ore] : inventory.BagGrids.Single(g => g.Id == ore).Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReplenishedCache_ReusedChannel_NewSequenceTransfers_RetransmissionDoesNot(bool depot)
    {
        using var f = new Fixture(depot);
        // Exact request seen in report: same channel, component and item, new transport sequence.
        f.Buffer()[Fixture.Item] = 44;
        var first = await f.Execute(517);
        Assert.Equal(44, f.DestinationCount());
        Assert.Empty(f.Buffer());
        f.AssertCommit(first, 517);
        f.Buffer()[Fixture.Item] = 6;
        var retry = Assert.Single(await f.Execute(517));
        Assert.Equal((int)CmdId.ScFactoryOpRet, retry.Head.MsgId);
        Assert.Equal(517UL, retry.Head.UpSeqId);
        Assert.Equal(first.Last(frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body, retry.Body);
        Assert.Equal(44, f.DestinationCount());
        Assert.Equal(6, f.Buffer()[Fixture.Item]);
        f.AssertCommit(await f.Execute(529), 529);
        Assert.Equal(50, f.DestinationCount());
        Assert.Empty(f.Buffer());
        Assert.Single(await f.Execute(529));

        // New connection can reuse sequence IDs. Legacy persisted channel receipts cannot suppress a click.
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        saved.FactoryReceipts = [new("legacy-channel-hash", 0, 0)];
        f.Reload(saved);
        f.Buffer()[Fixture.Item] = 3;
        f.AssertCommit(await f.Execute(517), 517);
        Assert.Equal(53, f.DestinationCount());
        Assert.Equal(53, depot ? PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryItems[Fixture.Item] :
            PlayerSaveManager.LoadInventory(f.Interest.Uid).BagGrids.Sum(g => g.Id == Fixture.Item ? g.Count : 0));
        // Same sequence, different body is a protocol conflict, not a second transfer.
        f.Request.Index = "other-channel";
        var conflict = Assert.Single(await f.Execute(517));
        Assert.Equal(517UL, conflict.Head.UpSeqId);
        Assert.Equal(1, Reply(conflict).RetCode);
        Assert.Equal("Factory sequence reused with a different payload.", Reply(conflict).ErrMessage);
        Assert.Equal(53, f.DestinationCount());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RejectedAndFailedSave_DoNotLoseItemsOrPoisonRetry(bool depot)
    {
        using var f = new Fixture(depot);
        f.Buffer()[Fixture.Item] = 9;
        string blocked = Path.Combine(f.Root, "not-a-directory");
        Directory.CreateDirectory(f.Root);
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(545))).RetCode);
        Assert.Equal(9, f.Buffer()[Fixture.Item]);
        Assert.Equal(0, f.DestinationCount());
        f.AssertCommit(await f.Execute(545), 545);
        Assert.Equal(9, f.DestinationCount());
        Assert.Empty(f.Buffer());
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(546))).RetCode);
        Assert.Equal(9, f.DestinationCount());
        f.Buffer()[Fixture.Item] = 2;
        if (depot) f.Request.MoveItemCacheToDepot!.ComponentId = 9903;
        else f.Request.MoveItemCacheToBag!.ComponentId = 9903;
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(547))).RetCode);
        Assert.Equal(2, f.Buffer()[Fixture.Item]);
        Assert.Equal(9, f.DestinationCount());
    }

    [Fact]
    public async Task BagCapacity_PartialPickup_CanTakeRemainderLater_WithSameChannel()
    {
        using var f = new Fixture(false);
        f.Reload(new() { BagGrids = Enumerable.Range(0, 30).Select(i => new SavedBagGrid
            { GridIndex = i, Id = Fixture.Item, Count = i == 0 ? 49 : 50 }).ToList(),
            FactoryNodes = f.Interest.Inventory.FactoryNodes.ToList() });
        f.Buffer()[Fixture.Item] = 5;
        f.AssertCommit(await f.Execute(1), 1);
        Assert.Equal(4, f.Buffer()[Fixture.Item]);
        Assert.Equal(1500, f.DestinationCount());
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(2))).RetCode);
        var saved = f.Interest.ExportInventorySave();
        saved.BagGrids.RemoveAt(0);
        f.Reload(saved);
        f.AssertCommit(await f.Execute(3), 3);
        Assert.Empty(f.Buffer());
        Assert.Equal(1454, f.DestinationCount());
    }

    [Fact]
    public async Task DepotOverflow_WrongScene_AndNonFactoryItem_AreRejectedWithoutMutation()
    {
        using var f = new Fixture(true);
        f.Buffer()[Fixture.Item] = 2;
        f.Interest.Inventory.FactoryItems[Fixture.Item] = long.MaxValue;
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(1))).RetCode);
        Assert.Equal(2, f.Buffer()[Fixture.Item]);
        Assert.Equal(long.MaxValue, f.DestinationCount());
        f.Interest.Inventory.FactoryItems.Clear();
        f.Buffer()["item_expcard_1"] = 1;
        f.Request.MoveItemCacheToDepot!.ItemId = "item_expcard_1";
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(2))).RetCode);
        Assert.Equal(1, f.Buffer()["item_expcard_1"]);
        f.Request.MoveItemCacheToDepot.ItemId = Fixture.Item;
        f.Interest.TransitionToScene("map01_lv002", 22, new(), new());
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(3))).RetCode);
        Assert.Equal(2, f.Buffer()[Fixture.Item]);
        Assert.Equal(0, f.DestinationCount());
    }

    [Fact]
    public async Task PoweredProtocolStashSendsWhatFitsAndPreservesTheRest()
    {
        using var f = new Fixture(false);
        f.LoadConstructionAreas();
        const string scene = "map01_lv001", ore = "item_originium_ore";
        f.Reload(new()
        {
            FactoryNodes = [new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = scene },
                new() { NodeId = 2, TemplateId = "power_pole_1", SceneName = scene },
                new() { NodeId = 83, TemplateId = "storager_1", NodeType = (int)FactoryNodeKind.DepositBox, SceneName = scene,
                    GridBoxItems = [new() { ItemId = ore, Count = 4 }, new() { ItemId = ore, Count = 5 },
                        new() { ItemId = "item_expcard_1", Count = 1 }] }],
            FactoryItems = new() { [ore] = 9994 }
        });
        // OpType 16, payload tag 26, transport component field 1 (8302).
        var request = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(Convert.FromHexString("1010D2010308EE40")));
        Assert.Equal(8302u, request.CacheTransportTransfer!.ComponentId);
        var stash = f.Interest.Inventory.FactoryNodes.Single(n => n.NodeId == 83);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(701, request))).RetCode);
        f.Interest.Inventory.FactoryConnections.Add(new() { Index = 1, SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = 2 }] });

        Directory.CreateDirectory(f.Root);
        string blocked = Path.Combine(f.Root, "blocked");
        File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Equal(1, Reply(Assert.Single(await f.Execute(702, request))).RetCode);
        Assert.Equal(9994, f.Interest.Inventory.FactoryItems[ore]);
        Assert.Equal(5, stash.GridBoxItems![1].Count);
        Assert.Equal(0, stash.StashCooldownFrames);

        var frames = await f.Execute(702, request);
        var ack = Assert.Single(frames, frame => frame.Head.MsgId == (int)CmdId.ScFactoryOpRet);
        Assert.True(Reply(ack).RetCode == 0, Reply(ack).ErrMessage);
        Assert.NotNull(Reply(ack).CacheTransportTransfer);
        Assert.Equal(702UL, ack.Head.UpSeqId);
        var saved = PlayerSaveManager.LoadInventory(f.Interest.Uid);
        Assert.Equal(10000, saved.FactoryItems[ore]);
        var savedStash = saved.FactoryNodes.Single(n => n.NodeId == 83);
        Assert.Collection(savedStash.GridBoxItems!, cell => Assert.Equal(0, cell.Count),
            cell => Assert.Equal(3, cell.Count), cell => Assert.Equal(1, cell.Count));
        Assert.Equal(18000, savedStash.StashCooldownFrames);
        Assert.Equal(ack.Body, Assert.Single(await f.Execute(702, request)).Body);
        f.Reload(saved);
        Assert.Equal(1, Reply(Assert.Single(await f.Execute(703, request))).RetCode);
        var clock = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var time = new DiagnosticExecution(clock);
        Assert.True(await f.TickFactory());
        f.Interest.Inventory.FactoryConnections.Clear();
        clock.UtcTime = clock.UtcTime.AddSeconds(10);
        Assert.True(await f.TickFactory());
        var reloadedStash = f.Interest.Inventory.FactoryNodes.Single(n => n.NodeId == 83);
        Assert.Equal(18000, reloadedStash.StashCooldownFrames);
        f.Interest.Inventory.FactoryConnections.AddRange(saved.FactoryConnections);
        clock.UtcTime = clock.UtcTime.AddSeconds(299);
        Assert.True(await f.TickFactory());
        Assert.Equal(60, reloadedStash.StashCooldownFrames);
        clock.UtcTime = clock.UtcTime.AddSeconds(1);
        Assert.True(await f.TickFactory());
        Assert.Equal(0, PlayerSaveManager.LoadInventory(f.Interest.Uid).FactoryNodes.Single(n => n.NodeId == 83).StashCooldownFrames);
    }

    private sealed class Fixture : IDisposable
    {
        public const string Item = "item_crystal_shell";
        private const string Scene = "map01_lv001";
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly TableAssetsLoader _tables;
        private readonly IDisposable _saves;
        private readonly bool _depot;
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-cache-" + Guid.NewGuid().ToString("N"));
        public SceneInterestManager Interest { get; private set; } = null!;
        public CsFactoryOp Request { get; }
        public Fixture(bool depot)
        {
            _depot = depot;
            _saves = PlayerSaveManager.UseIsolatedRoot(Root);
            _tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            _tables.LoadFromAssets();
            Reload(new() { FactoryNodes = [new() { NodeId = 14, SceneName = Scene, TemplateId = "furnance_1",
                Machine = new() { Buffers = new() { [51] = [] } } }] });
            Request = new() { Index = "CHANNEL_ITEM_TRANSFER", OpType = depot ? 14 : 12,
                MoveItemCacheToBag = depot ? null : new() { ComponentId = 1403, ItemId = Item },
                MoveItemCacheToDepot = depot ? new() { ComponentId = 1403, ItemId = Item } : null };
        }
        public async Task<bool> TickFactory()
        {
            using var output = new MemoryStream();
            return await _server.FactorySync.AdvanceFactoryAsync(_server.CreateContext(output, Interest, CancellationToken.None));
        }

        public void LoadConstructionAreas() =>
            ((LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!).LoadFromAssets();

        public void Reload(InventorySaveState state)
        {
            Interest = new() { Uid = "cache-test" };
            Interest.TransitionToScene(Scene, _tables.GetSceneId(Scene), new(), new());
            Interest.Inventory.LoadFromSave(state, _tables);
        }
        public Dictionary<string, int> Buffer() => Interest.Inventory.FactoryNodes.Single(n => n.NodeId == 14).Machine!.Buffers[51];
        public long DestinationCount() => _depot ? Interest.Inventory.FactoryItems.GetValueOrDefault(Item) : Interest.Inventory.GetBagCount(Item);
        public async Task<List<(CsHead Head, byte[] Body)>> Execute(ulong seq, CsFactoryOp? request = null)
        {
            using var input = new MemoryStream(); Serializer.Serialize(input, request ?? Request);
            // Tag24 is proven in original schema and in the report's raw OpType14 request.
            if (_depot)
            {
                var captured = Convert.FromHexString("0A154348414E4E454C5F4954454D5F5452414E53464552100EC2011708FB0A12126974656D5F6372797374616C5F7368656C6C");
                var actual = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(captured));
                Assert.Equal(1403U, actual.MoveItemCacheToDepot!.ComponentId);
                Assert.Equal(Item, actual.MoveItemCacheToDepot.ItemId);
                Assert.Equal(14, actual.OpType);
            }
            using var output = new MemoryStream();
            await _server.FactoryCommands.HandleFactoryOpAsync(
                _server.CreateContext(output, Interest, CancellationToken.None), input.ToArray(), new CsHead { UpSeqId = seq });
            var bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                result.Add((Serializer.Deserialize<CsHead>(new MemoryStream(bytes[(offset + 3)..(offset + 3 + h)])),
                    bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return result;
        }
        public void AssertCommit(List<(CsHead Head, byte[] Body)> frames, ulong seq, string item = Item)
        {
            int inventory = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
            int commit = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModify);
            int ack = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet);
            Assert.True(inventory >= 0 && commit > inventory && ack > commit);
            Assert.Equal(seq, frames[ack].Head.UpSeqId);
            Assert.Equal(0, Reply(frames[ack]).RetCode);
            if (_depot)
            {
                Assert.NotNull(Reply(frames[ack]).MoveItemCacheToDepot);
                Assert.True(frames[ack].Body.AsSpan().IndexOf(new byte[] { 0xC2, 0x01, 0x00 }) >= 0);
                var delta = Serializer.Deserialize<ScItemBagSyncModify>(new MemoryStream(frames.First(f => f.Head.MsgId == 101).Body));
                Assert.Equal(Interest.Inventory.FactoryItems[item], delta.FactoryDepot!.Items[item]);
                Assert.Null(delta.Bag);
            }
            else Assert.NotNull(Reply(frames[ack]).MoveItemCacheToBag);
        }
        public void Dispose()
        {
            _saves.Dispose(); _server.Dispose();
            Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(Root));
            if (Directory.Exists(Root)) Directory.Delete(Root, true);
        }
    }
    private static ScFactoryOpRet Reply((CsHead Head, byte[] Body) frame) => Serializer.Deserialize<ScFactoryOpRet>(new MemoryStream(frame.Body));
}
