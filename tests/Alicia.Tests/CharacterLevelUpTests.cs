using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class CharacterLevelUpTests
{
    [Fact]
    public void ValuableMaterials_AreGrantedToClientReadableDepot_AndLegacyBagRepairConservesTotals()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { SpecialItems = { ["item_expcard_1"] = 3 }, BagGrids = [
            new() { GridIndex = 1, Id = "item_expcard_1", Count = 50 },
            new() { GridIndex = 11, Id = "item_expcard_1", Count = 50 },
            new() { GridIndex = 3, Id = "item_plant_moss_1", Count = 7 },
            new() { GridIndex = 4, Id = "unknown-item", Count = 2 }] }, tables);
        Assert.True(inventory.ReconcileValuableBagItems(tables));
        Assert.Equal(103, inventory.SpecialItems["item_expcard_1"]);
        Assert.Equal(0, inventory.GetBagCount("item_expcard_1"));
        Assert.Equal(7, inventory.GetBagCount("item_plant_moss_1"));
        Assert.Equal(2, inventory.GetBagCount("unknown-item"));
        Assert.False(inventory.ReconcileValuableBagItems(tables));
        var changes = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var grids = new List<ScdItemGrid>();
        inventory.GrantToBagOrDepot("item_expcard_1", 2, tables, changes, [], grids);
        Assert.Equal(105, inventory.SpecialItems["item_expcard_1"]);
        Assert.Equal(105, changes[ItemDepotType.SpecialItem]["item_expcard_1"]);
        Assert.Empty(grids);
        var restored = new InventoryManager(); restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.Equal(105, restored.GetTotalCount("item_expcard_1"));
    }

    [Fact]
    public async Task ProductionLevelUp_UsesStageCards_ValidatesWholeRequest_PersistsLevelAndSpending()
    {
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-level-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "level-test" };
            interest.EnsureCharProfilesAndTeams(tables);
            var profile = interest.GetCharProfileByObjId(1)!;
            profile.Level = 1; profile.Exp = 0; profile.BreakStage = 0;
            interest.Inventory.SpecialItems["item_expcard_1"] = 10;
            interest.Inventory.SpecialItems["item_expcard_2_1"] = 10;
            var initialGold = interest.Wallet.Gold;
            foreach (var invalid in new List<ItemInfo>[] {
                [new() { ResId = "item_expcard_1", ResCount = 1 }, new() { ResId = "unknown", ResCount = 1 }],
                [new() { ResId = "item_expcard_1", ResCount = 6 }, new() { ResId = "item_expcard_1", ResCount = 6 }],
                [new() { ResId = "item_expcard_2_1", ResCount = 1 }],
                [new() { ResId = "item_expcard_1", ResCount = -1 }] })
            {
                var frames = await Execute(invalid);
                Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode);
                Assert.Equal(10, interest.Inventory.SpecialItems["item_expcard_1"]);
                Assert.Equal(1, profile.Level); Assert.Equal(initialGold, interest.Wallet.Gold);
            }
            var success = await Execute([new() { ResId = "item_expcard_1", ResCount = 1 }]);
            Assert.Equal(4, profile.Level); Assert.Equal(0, profile.Exp); //10+18+22=50 original XP.
            Assert.Equal(9, interest.Inventory.SpecialItems["item_expcard_1"]);
            Assert.Equal(initialGold, interest.Wallet.Gold); // Original levels1..19 have zero gold cost.
            Assert.Contains(success, f => f.Head.MsgId == (int)CmdId.ScSyncAttr);
            var sync = Read<ScCharSyncLevelExp>(Assert.Single(success, f => f.Head.MsgId == (int)CmdId.ScCharSyncLevelExp).Body);
            Assert.Equal(4, sync.Level);
            Assert.Equal(77UL, success.Last().Head.UpSeqId);
            Assert.Equal((int)CmdId.ScCharLevelUp, success.Last().Head.MsgId);
            Assert.Equal(9, PlayerSaveManager.LoadInventory(interest.Uid).SpecialItems["item_expcard_1"]);
            Assert.Equal(4, PlayerSaveManager.LoadWorld(interest.Uid, out _).CharProfiles.Values.Single(p => p.Level == 4).Level);
            profile.Level = 20;
            await Execute([new() { ResId = "item_expcard_1", ResCount = 1 }]);
            Assert.Equal(9, interest.Inventory.SpecialItems["item_expcard_1"]);
            profile.BreakStage = 1; profile.Exp = 0;
            interest.Inventory.SpecialItems["item_expcard_2_2"] = 3;
            interest.Wallet.Gold = 0;
            var noMoney = await Execute([new() { ResId = "item_expcard_2_2", ResCount = 3 }]);
            Assert.Contains(noMoney, f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode);
            Assert.Equal(3, interest.Inventory.SpecialItems["item_expcard_2_2"]);
            Assert.Equal(20, profile.Level);
            interest.Wallet.Gold = 1000;
            var paid = await Execute([new() { ResId = "item_expcard_2_2", ResCount = 3 }]);
            Assert.Equal(21, profile.Level); Assert.Equal(33, profile.Exp); //150-117.
            Assert.Equal(893, interest.Wallet.Gold); // Original level20 cost107.
            Assert.False(interest.Inventory.SpecialItems.ContainsKey("item_expcard_2_2"));
            Assert.Contains(paid, f => f.Head.MsgId == (int)CmdId.ScSyncWallet);
            Assert.Equal(893, PlayerSaveManager.LoadWallet(interest.Uid).Gold);

            async Task<List<(CsHead Head, byte[] Body)>> Execute(List<ItemInfo> items)
            {
                using var input = new MemoryStream(); Serializer.Serialize(input, new CsCharLevelUp { CharObjId = 1, Items = items });
                using var output = new MemoryStream();
                await (Task)typeof(GameServer).GetMethod("HandleCharLevelUpAsync", flags)!.Invoke(server,
                    [output, input.ToArray(), new CsHead { UpSeqId = 77 }, interest, CancellationToken.None])!;
                byte[] bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
                for (int offset = 0; offset < bytes.Length;)
                {
                    int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                    result.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                    offset += 3 + h + b;
                }
                return result;
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(166, 30, 1474)]
    [InlineData(12, 21, 107)]
    public async Task StageOneAutoFill_UnselectedZeroCardsDoNotRejectOrConsume_MatchesClientCost(int count, int expectedLevel, int cost)
    {
        using var c = new AutoFillContext();
        // Exact65-byte41/seq33 body from fresh report9e03abcf, chr_0005_chen.
        byte[] recorded = Convert.FromHexString("080312120A106974656D5F657870636172645F325F3212150A106974656D5F657870636172645F325F3110A60112120A106974656D5F657870636172645F325F33");
        var request = Read<CsCharLevelUp>(recorded);
        Assert.Equal(3, request.Items.Count);
        Assert.Equal(0, request.Items[0].ResCount); Assert.Equal(0, request.Items[2].ResCount);
        request.Items[1].ResCount = count;
        var frames = await c.Execute(request);
        Assert.DoesNotContain(frames, f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode);
        var profile = c.Player.GetCharProfileByObjId(3)!;
        Assert.Equal(expectedLevel, profile.Level);
        Assert.Equal(expectedLevel == 30 ? 0 : 3, profile.Exp);
        Assert.Equal(246 - count, c.Player.Inventory.SpecialItems["item_expcard_2_1"]);
        Assert.False(c.Player.Inventory.SpecialItems.ContainsKey("item_expcard_2_2"));
        Assert.False(c.Player.Inventory.SpecialItems.ContainsKey("item_expcard_2_3"));
        Assert.Equal(999618 - cost, c.Player.Wallet.Gold);
        Assert.Equal(33UL, frames.Last().Head.UpSeqId);
        Assert.Equal((int)CmdId.ScCharLevelUp, frames.Last().Head.MsgId);
        Assert.Equal(expectedLevel, Read<ScCharSyncLevelExp>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScCharSyncLevelExp).Body).Level);
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScSyncAttr);
        Assert.Equal(246 - count, PlayerSaveManager.LoadInventory(c.Player.Uid).SpecialItems["item_expcard_2_1"]);
        Assert.Equal(999618 - cost, PlayerSaveManager.LoadWallet(c.Player.Uid).Gold);
        Assert.Equal(expectedLevel, PlayerSaveManager.LoadWorld(c.Player.Uid, out _).CharProfiles["chr_0005_chen"].Level);
    }

    [Theory]
    [InlineData("all-zero")]
    [InlineData("negative")]
    [InlineData("unknown-zero")]
    [InlineData("wrong-stage-zero")]
    public async Task AutoFill_InvalidRowsStillRejectEntireTransaction(string variant)
    {
        using var c = new AutoFillContext();
        var request = new CsCharLevelUp { CharObjId = 3, Items = [
            new() { ResId = "item_expcard_2_1", ResCount = variant == "all-zero" ? 0 : 12 },
            new() { ResId = variant switch { "unknown-zero" => "unknown", "wrong-stage-zero" => "item_expcard_1", _ => "item_expcard_2_2" }, ResCount = variant == "negative" ? -1 : 0 }] };
        var frames = await c.Execute(request);
        Assert.Contains(frames, f => f.Head.MsgId == (int)CmdId.ScNtfErrorCode);
        Assert.DoesNotContain(frames, f => f.Head.MsgId is (int)CmdId.ScCharSyncLevelExp or (int)CmdId.ScItemBagSyncModify or (int)CmdId.ScSyncWallet);
        Assert.Equal(20, c.Player.GetCharProfileByObjId(3)!.Level);
        Assert.Equal(246, c.Player.Inventory.SpecialItems["item_expcard_2_1"]);
        Assert.Equal(999618, c.Player.Wallet.Gold);
    }

    private sealed class AutoFillContext : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-autofill-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public SceneInterestManager Player { get; } = new() { Uid = "autofill-test" };
        public AutoFillContext()
        {
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            tables.LoadFromAssets();
            Player.OwnedChars.AddRange(["chr_0004_pelica", "chr_0005_chen"]);
            Player.EnsureCharProfilesAndTeams(tables);
            var profile = Player.GetCharProfileByObjId(3)!;
            profile.Level = 20; profile.Exp = 0; profile.BreakStage = 1;
            Player.Inventory.SpecialItems["item_expcard_2_1"] = 246;
            Player.Wallet.Gold = 999618;
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Execute(CsCharLevelUp request)
        {
            using var input = new MemoryStream(); Serializer.Serialize(input, request);
            using var output = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("HandleCharLevelUpAsync", Flags)!.Invoke(_server,
                [output, input.ToArray(), new CsHead { UpSeqId = 33 }, Player, CancellationToken.None])!;
            byte[] bytes = output.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); if (Directory.Exists(_root)) Directory.Delete(_root, true); }
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
}
