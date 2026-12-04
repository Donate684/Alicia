using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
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
