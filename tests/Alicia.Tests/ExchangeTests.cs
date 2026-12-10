using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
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
            Assert.Empty(Assert.Single(ExchangeHandler.BuildShopSync(tables, player.Wallet).Shops,
                shop => shop.ShopId == "temp_shop").AlreadySellCount);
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
            Assert.Equal(1, Assert.Single(ExchangeHandler.BuildShopSync(tables, reloaded.Wallet).Shops,
                shop => shop.ShopId == "temp_shop").AlreadySellCount[position]);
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

    [Theory]
    [InlineData("bloc01_shop", "tundra_bloc01_endfield", 1, 13, 19)]
    [InlineData("bloc02_shop", "tundra_bloc02_ursus", 19, 31, 1)]
    public async Task FactionShop_PreservesAlphaLevelsPricesAndDailyStock(
        string shopId, string blocId, int pos, int lockedPos, int otherShopPos)
    {
        using var server = new GameServer();
        var tables = ((IServerTransport)server).Tables;
        tables.LoadFromAssets();
        var shop = tables.FactionShops[shopId];
        var offer = shop.Offers[pos];
        Assert.Equal(18, shop.Offers.Count);
        Assert.Equal(blocId, shop.BlocId);
        Assert.Equal("item_bloc_tundra_gold", offer.MoneyId);
        Assert.Equal(100, offer.Price);
        Assert.Equal(100, offer.ItemCount);
        Assert.Equal(4, offer.AvailCount);
        Assert.Equal(2, shop.Offers[lockedPos].RequiredLevel);

        var handler = new ExchangeHandler(new CharacterProgressionHandler(server));
        var directory = Directory.CreateTempSubdirectory("alicia-faction-shop-");
        using var saves = PlayerSaveManager.UseIsolatedRoot(directory.FullName);
        using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000).AddHours(12) });
        try
        {
            const string uid = "faction-shop-test";
            var player = new SceneInterestManager { IsAuthenticated = true };
            player.LoadSaves(uid, WorldSaveState.CreateNewStarter(), new(), new(), new(), tables,
                new() { Diamond = 456, ExchangePurchases = new() { [52] = 1 } });
            player.Inventory.AddStackable(ItemDepotType.Factory, offer.MoneyId, 450);
            player.Inventory.AddStackable(ItemDepotType.SpecialItem, offer.MoneyId, 50);
            Assert.True(RewardWallet.Settle(player));
            Assert.False(RewardWallet.Settle(player));
            Assert.Equal(0, player.Inventory.GetTotalCount(offer.MoneyId));
            Assert.Equal(500, PlayerSaveManager.LoadWallet(uid)!.FactionTokens);
            Assert.Equal(500, RewardWallet.BuildSync(player.Wallet).MoneyList.Single(m => m.Id == offer.MoneyId).Amount);
            Assert.DoesNotContain(await Buy(pos, 4, 1), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            player.Missions.LoadFromSave(new()
            {
                Missions = [new() { MissionId = HubStoryPlacements.RebuildMission, MissionState = 3 }]
            }, tables.Missions);

            Assert.DoesNotContain(await Buy(lockedPos, 1, 2), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.DoesNotContain(await Buy(otherShopPos, 1, 3), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.DoesNotContain(await Buy(pos, 5, 4), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Equal(500, player.Wallet.FactionTokens);
            Assert.Equal(0, player.Inventory.GetTotalCount(offer.ItemId));

            string blocked = Path.Combine(directory.FullName, "blocked");
            File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.DoesNotContain(await Buy(pos, 4, 5), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Equal(500, player.Wallet.FactionTokens);
            Assert.Null(player.Wallet.FactionShops);

            var frames = await Buy(pos, 4, 5);
            Assert.Equal([CmdId.ScItemBagSyncModify, CmdId.ScSyncWallet, CmdId.ScBlocShopBuy], frames.Select(frame => frame.Cmd));
            Assert.Equal(5UL, frames[^1].Seq);
            var reply = Serializer.Deserialize<ScBlocShopBuy>(frames[^1].Body.AsSpan());
            Assert.Equal(shopId, reply.ShopId);
            Assert.Equal(pos, reply.PosId);
            Assert.Equal(4, reply.Count);
            Assert.Single(await Buy(pos, 4, 5), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Equal(100, player.Wallet.FactionTokens);
            Assert.Equal(400, player.Inventory.GetTotalCount(offer.ItemId));
            Assert.Equal(456, player.Wallet.Diamond);

            var reloaded = PlayerSaveManager.LoadWallet(uid)!;
            Assert.Equal(100, reloaded.FactionTokens);
            Assert.Equal(4, Stock(reloaded, shopId)[pos]);
            Assert.Equal(1, Stock(reloaded, "temp_shop")[52]);
            Assert.DoesNotContain(await Buy(pos, 1, 6), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            player.Wallet.BlocExperience = new() { [blocId] = 100 };
            Assert.DoesNotContain(await Buy(lockedPos, 1, 7), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Empty(Stock(reloaded, shopId, 1));
            Assert.Equal(1, Stock(reloaded, "temp_shop", 1)[52]);
            player.ManualWorldDays = 1;
            player.Wallet.FactionTokens += 200;
            Assert.Contains(await Buy(lockedPos, 1, 8), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Contains(await Buy(pos, 1, 9), frame => frame.Cmd == CmdId.ScBlocShopBuy);
            Assert.Equal(0, player.Wallet.FactionTokens);
            reloaded = PlayerSaveManager.LoadWallet(uid)!;
            Assert.Equal(1, Stock(reloaded, shopId, 1)[pos]);
            Assert.Equal(1, Stock(reloaded, shopId, 1)[lockedPos]);

            Dictionary<int, int> Stock(WalletSaveState wallet, string id, long day = 0) =>
                ExchangeHandler.BuildShopSync(tables, wallet, day).Shops.Single(info => info.ShopId == id).AlreadySellCount;

            async Task<List<(CmdId Cmd, ulong Seq, byte[] Body)>> Buy(int position, int count, ulong seq)
            {
                using var input = new MemoryStream();
                using var output = new MemoryStream();
                Serializer.Serialize(input, new CsBlocShopBuy { ShopId = shopId, PosId = position, Count = count });
                await handler.BuyAsync(server.CreateContext(output, player, CancellationToken.None),
                    input.ToArray(), new CsHead { UpSeqId = seq });
                var raw = output.ToArray();
                var result = new List<(CmdId, ulong, byte[])>();
                for (int offset = 0; offset < raw.Length;)
                {
                    int header = raw[offset], body = raw[offset + 1] | raw[offset + 2] << 8;
                    var packet = Serializer.Deserialize<CsHead>(raw.AsSpan(offset + 3, header));
                    result.Add(((CmdId)packet.MsgId, packet.UpSeqId, raw.AsSpan(offset + 3 + header, body).ToArray()));
                    offset += 3 + header + body;
                }
                return result;
            }
        }
        finally { directory.Delete(true); }
    }
}
