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

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
}
