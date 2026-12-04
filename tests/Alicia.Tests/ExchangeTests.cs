using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ExchangeTests
{
    [Fact]
    public void LoadingExistingGearAndBalances_PreservesThem()
    {
        using var server = new GameServer();
        var tables = ((IServerTransport)server).Tables;
        tables.LoadFromAssets();
        var world = WorldSaveState.CreateNewStarter();
        world.OwnedChars.Add("chr_0004_pelica");
        world.TeamChars.Add("chr_0004_pelica");
        var inventory = new InventoryManager();
        var sword = inventory.AddWeapon("wpn_0002", 1);
        var staff = inventory.AddWeapon("wpn_0008", 1);
        inventory.EquipWeapon(1, sword.InstId);
        inventory.EquipWeapon(2, staff.InstId);
        sword.WeaponLv = 21;
        var player = new SceneInterestManager();
        player.LoadSaves("existing-starter", world, inventory.ExportSave(), new(), new(), tables,
            new WalletSaveState { Gold = 137, Diamond = 42 });
        Assert.Equal(137, player.Wallet.Gold);
        Assert.Equal(42, player.Wallet.Diamond);
        Assert.Equal(2, player.Inventory.Weapons.Count);
        Assert.Equal(sword.InstId, player.Inventory.GetEquippedWeaponId(1));
        Assert.Equal(staff.InstId, player.Inventory.GetEquippedWeaponId(2));
        Assert.Equal(21UL, player.Inventory.Weapons[sword.InstId].WeaponLv);
    }

    [Theory]
    [InlineData(52, "wpn_0002", 100, false)]
    [InlineData(59, "chr_0009_azrila", 150, true)]
    public async Task Exchange_PublishesPurchaseAndRestoresSoldOutAfterReconnect(int position, string item, int price, bool character)
    {
        using var server = new GameServer();
        var tables = ((IServerTransport)server).Tables;
        tables.LoadFromAssets();
        Assert.Equal(11, tables.ExchangeOffers.Count);
        Assert.DoesNotContain(tables.ExchangeOffers.Values, offer => offer.ItemId == "chr_0006_wolfgd");
        Assert.DoesNotContain(tables.ExchangeOffers.Values, offer => offer.ItemId == "chr_0008_kholec");
        var exchange = new ExchangeHandler(new CharacterProgressionHandler(server));
        const string uid = "exchange-test";
        var directory = Directory.CreateTempSubdirectory("alicia-exchange-");
        using var isolated = PlayerSaveManager.UseIsolatedRoot(directory.FullName);
        try
        {
            var player = new SceneInterestManager();
            player.LoadSaves(uid, WorldSaveState.CreateNewStarter(), new(), new(), new(), tables, new() { Diamond = price });
            player.IsAuthenticated = true;
            int ownedBefore = player.OwnedChars.Count;
            long itemCountBefore = player.Inventory.GetTotalCount(item);
            var team = player.TeamChars.ToArray();
            Assert.Empty(Assert.Single(ExchangeHandler.BuildShopSync(tables, player.Wallet).Shops).AlreadySellCount);
            foreach (int retiredPosition in new[] { 63, 64 })
            {
                using var input = new MemoryStream();
                using var output = new MemoryStream();
                Serializer.Serialize(input, new CsBlocShopBuy { ShopId = "temp_shop", PosId = retiredPosition, Count = 1 });
                await exchange.BuyAsync(server.CreateContext(output, player, CancellationToken.None),
                    input.ToArray(), new CsHead { UpSeqId = 11 });
                Assert.Equal(price, player.Wallet.Diamond);
                Assert.DoesNotContain("chr_0006_wolfgd", player.OwnedChars);
                Assert.DoesNotContain("chr_0008_kholec", player.OwnedChars);
            }
            var tooMany = await BuyAsync(player, 2);
            Assert.DoesNotContain(CmdId.ScBlocShopBuy, tooMany);
            Assert.Equal(price, player.Wallet.Diamond);
            player.Wallet.Diamond--;
            Assert.DoesNotContain(CmdId.ScBlocShopBuy, await BuyAsync(player, 1));
            player.Wallet.Diamond++;

            var commands = await BuyAsync(player, 1);
            Assert.Equal(CmdId.ScBlocShopBuy, commands.Last());
            Assert.Contains(CmdId.ScSyncWallet, commands);
            Assert.Equal(character, commands.Contains(CmdId.ScCharBagAddChar));
            Assert.Equal(0, player.Wallet.Diamond);
            Assert.Equal(team, player.TeamChars);
            Assert.Equal(ownedBefore + (character ? 1 : 0), player.OwnedChars.Count);
            if (character) Assert.Contains(item, player.OwnedChars);
            else Assert.Equal(itemCountBefore + 1, player.Inventory.GetTotalCount(item));

            var reloaded = new SceneInterestManager();
            reloaded.LoadSaves(uid, PlayerSaveManager.LoadWorld(uid, out _), PlayerSaveManager.LoadInventory(uid), new(), new(), tables,
                PlayerSaveManager.LoadWallet(uid));
            reloaded.IsAuthenticated = true;
            if (character) Assert.Contains(item, reloaded.OwnedChars);
            Assert.Equal(1, Assert.Single(ExchangeHandler.BuildShopSync(tables, reloaded.Wallet).Shops).AlreadySellCount[position]);
            reloaded.Wallet.Diamond = price;
            Assert.DoesNotContain(CmdId.ScBlocShopBuy, await BuyAsync(reloaded, 1));
            Assert.Equal(price, reloaded.Wallet.Diamond);

            async Task<List<CmdId>> BuyAsync(SceneInterestManager interest, int count)
            {
                using var input = new MemoryStream();
                Serializer.Serialize(input, new CsBlocShopBuy { ShopId = "temp_shop", PosId = position, Count = count });
                using var output = new MemoryStream();
                await exchange.BuyAsync(server.CreateContext(output, interest, CancellationToken.None), input.ToArray(), new CsHead { UpSeqId = 12 });
                byte[] frames = output.ToArray();
                var ids = new List<CmdId>();
                for (int offset = 0; offset < frames.Length;)
                {
                    int header = frames[offset], body = frames[offset + 1] | frames[offset + 2] << 8;
                    var packet = Serializer.Deserialize<CsHead>(new MemoryStream(frames, offset + 3, header));
                    ids.Add((CmdId)packet.MsgId);
                    if (packet.MsgId == (int)CmdId.ScBlocShopBuy) Assert.Equal(12UL, packet.UpSeqId);
                    offset += 3 + header + body;
                }
                return ids;
            }
        }
        finally { directory.Delete(true); }
    }
}
