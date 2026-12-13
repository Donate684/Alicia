using System.Runtime.CompilerServices;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>Processes Technical Test Exchange and faction shop purchases.</summary>
public sealed class ExchangeHandler(CharacterProgressionHandler characters)
{
    private static readonly ConditionalWeakTable<SceneInterestManager, Dictionary<ulong, CsBlocShopBuy>> FactionPurchaseReplies = new();

    public static ScSyncAllBloc BuildShopSync(TableAssetsLoader tables, WalletSaveState wallet, long manualWorldDays = 0,
        MissionManager? missions = null)
    {
        var stock = CurrentFactionStock(tables, wallet, manualWorldDays);
        var sync = new ScSyncAllBloc
        {
            Blocs = tables.BlocLevels.Keys.Select(id => GetBlocInfo(tables, wallet, id)).ToList()
        };
        if (tables.ExchangeOffers.Count != 0)
        {
            var exchange = new ShopInfo
            {
                ShopId = TableAssetsLoader.TechnicalTestExchangeId,
                AlreadySellCount = wallet.ExchangePurchases?.Where(pair => tables.ExchangeOffers.ContainsKey(pair.Key) && pair.Value > 0)
                    .ToDictionary() ?? []
            };
            if (missions != null && SurveyMap.CanBuy(missions))
                exchange.AlreadySellCount[SurveyMap.OfferId] = SurveyMap.Purchased(wallet) ? 1 : 0;
            sync.Shops.Add(exchange);
        }
        sync.Shops.AddRange(tables.FactionShops.Select(shop => new ShopInfo
        {
            ShopId = shop.Key,
            AlreadySellCount = stock.Purchases.GetValueOrDefault(shop.Key)?.Where(pair =>
                shop.Value.Offers.ContainsKey(pair.Key) && pair.Value > 0).ToDictionary() ?? []
        }));
        return sync;
    }

    private static BlocInfo GetBlocInfo(TableAssetsLoader tables, WalletSaveState wallet, string blocId)
    {
        int exp = wallet.BlocExperience?.GetValueOrDefault(blocId) ?? 0;
        int level = tables.BlocLevels.GetValueOrDefault(blocId)?
            .Where(row => row.Value <= exp).Select(row => row.Key).DefaultIfEmpty(1).Max() ?? 1;
        return new BlocInfo { BlocId = blocId, Exp = exp, Level = level };
    }

    private static long FactionShopDay(TableAssetsLoader tables, long manualWorldDays) =>
        (DiagnosticExecution.UtcNow.ToUnixTimeSeconds() - tables.BlocRefreshHourUtc * 3600) / 86_400 + manualWorldDays;

    private static FactionShopStock CurrentFactionStock(TableAssetsLoader tables, WalletSaveState wallet, long manualWorldDays)
    {
        long day = FactionShopDay(tables, manualWorldDays);
        return wallet.FactionShops is { } stock && stock.Day >= day ? stock : new(day, []);
    }

    internal static async Task SyncRestockedFactionShopsAsync(SessionContext ctx)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated || player.Wallet.FactionShops is not { } previous ||
            previous.Day >= FactionShopDay(ctx.Tables, player.ManualWorldDays))
            return;

        await ctx.NotifyAsync(CmdId.ScSyncAllBloc, BuildShopSync(ctx.Tables, player.Wallet, player.ManualWorldDays, player.Missions));
        player.Wallet.FactionShops = null;
    }

    private static async Task BuyFactionAsync(SessionContext ctx, CsBlocShopBuy request, CsHead head, FactionShop shop)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        var replies = FactionPurchaseReplies.GetOrCreateValue(player);
        if (head.UpSeqId != 0 && replies.TryGetValue(head.UpSeqId, out var previous))
        {
            if (previous.ShopId == request.ShopId && previous.PosId == request.PosId && previous.Count == request.Count)
                await ReplyPurchaseAsync(ctx, request, head);
            else
                await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Shop purchase sequence already used");
            return;
        }

        if (!shop.Offers.TryGetValue(request.PosId, out var offer) ||
            player.Missions.GetScriptQuestState(HubStoryPlacements.RestoredQuest, tables.Missions) != 3 ||
            GetBlocInfo(tables, player.Wallet, shop.BlocId).Level < offer.RequiredLevel)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Faction shop offer is unavailable");
            return;
        }

        var stock = CurrentFactionStock(tables, player.Wallet, player.ManualWorldDays);
        var current = stock.Purchases.GetValueOrDefault(request.ShopId);
        int sold = current?.GetValueOrDefault(offer.Id) ?? 0;
        if (sold < 0 || (long)sold + request.Count > offer.AvailCount)
        {
            await ctx.SendErrorAsync(ErrCode.ErrBlocShopGoodSellOut, "Faction shop offer is sold out");
            return;
        }

        long cost = (long)offer.Price * request.Count;
        if (player.Wallet.FactionTokens < cost)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Insufficient faction order currency");
            return;
        }

        var staged = new InventoryManager();
        staged.LoadFromSave(player.ExportInventorySave(), tables);
        long itemCount = (long)offer.ItemCount * request.Count;
        staged.GrantToBagOrDepot(offer.ItemId, itemCount, tables, [], [], []);

        var purchases = new Dictionary<string, Dictionary<int, int>>(stock.Purchases);
        var shopPurchases = current == null ? [] : new Dictionary<int, int>(current);
        shopPurchases[offer.Id] = sold + request.Count;
        purchases[request.ShopId] = shopPurchases;
        var wallet = DiagnosticJson.Clone(player.Wallet);
        wallet.FactionTokens -= cost;
        wallet.FactionShops = new(stock.Day, purchases);
        var inventory = staged.ExportSave();
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Inventory = inventory, Wallet = wallet }))
        {
            await ctx.SendErrorAsync(ErrCode.ErrUnknown, "Could not save faction shop purchase");
            return;
        }

        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        player.Inventory.GrantToBagOrDepot(offer.ItemId, itemCount, tables, stacks, added, grids);
        player.Wallet.FactionTokens = wallet.FactionTokens;
        player.Wallet.FactionShops = wallet.FactionShops;
        if (head.UpSeqId != 0)
        {
            if (replies.Count >= 64) replies.Remove(replies.Keys.First());
            replies.Add(head.UpSeqId, request);
        }
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, player.Inventory.BuildSyncModifyPacket(
            stacks, added, isNew: true, bagGrids: grids));
        await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet
        {
            MoneyList = [new() { Id = offer.MoneyId, Amount = player.Wallet.FactionTokens }]
        });
        await ReplyPurchaseAsync(ctx, request, head);
    }

    public async Task BuyAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsBlocShopBuy>(new MemoryStream(body));
        var player = ctx.Interest;
        var tables = ctx.Tables;
        if (!player.IsAuthenticated || request.Count <= 0)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Invalid shop purchase");
            return;
        }
        if (tables.FactionShops.TryGetValue(request.ShopId, out var factionShop))
        {
            await BuyFactionAsync(ctx, request, head, factionShop);
            return;
        }
        if (request.ShopId == TableAssetsLoader.TechnicalTestExchangeId && request.PosId == SurveyMap.OfferId)
        {
            await BuySurveyAsync(ctx, request, head);
            return;
        }
        if (request.ShopId != TableAssetsLoader.TechnicalTestExchangeId || !tables.ExchangeOffers.TryGetValue(request.PosId, out var offer))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Unknown Exchange offer or invalid purchase quantity");
            return;
        }

        int sold = player.Wallet.ExchangePurchases?.GetValueOrDefault(offer.Id) ?? 0;
        bool recruitsOperator = tables.Characters.ContainsKey(offer.ItemId);
        if (sold < 0 || (long)sold + request.Count > offer.AvailCount ||
            (recruitsOperator && player.OwnedChars.Contains(offer.ItemId, StringComparer.OrdinalIgnoreCase)))
        {
            await ctx.SendErrorAsync(ErrCode.ErrBlocShopGoodSellOut, "Exchange offer is sold out");
            return;
        }

        long cost = (long)offer.Price * request.Count;
        if (player.Wallet.Diamond < cost)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Insufficient Oroberyls");
            return;
        }

        var before = player.CaptureDiagnosticCheckpoint();
        var oldWeapons = player.Inventory.Weapons.Keys.ToHashSet();
        long now = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        ulong characterId = 0;
        if (recruitsOperator)
        {
            player.OwnedChars.Add(offer.ItemId);
            characterId = (ulong)player.OwnedChars.Count;
            player.EnsureOwnedCharProfile(tables, offer.ItemId, characterId, now);
        }
        else
        {
            player.Inventory.GrantToBagOrDepot(offer.ItemId, (long)offer.ItemCount * request.Count, tables, [], [], []);
        }

        player.Wallet.Diamond -= cost;
        (player.Wallet.ExchangePurchases ??= [])[offer.Id] = sold + request.Count;
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new PlayerSaveBatch
        {
            Inventory = player.ExportInventorySave(),
            Wallet = player.Wallet,
            World = recruitsOperator ? player.ExportWorldSave() : null
        }))
        {
            player.RestoreDiagnosticCheckpoint(player.Uid, before, tables);
            await ctx.SendErrorAsync(ErrCode.ErrUnknown, "Could not save Exchange purchase");
            return;
        }

        var weapons = player.Inventory.BuildAddedWeaponSync(oldWeapons);
        if (weapons.Depot.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, weapons);
        if (recruitsOperator)
        {
            await ctx.NotifyAsync(CmdId.ScCharBagAddChar, new ScCharBagAddChar
            {
                Character = characters.CreateCharInfo(characterId, offer.ItemId, player, now)
            });
            await ctx.NotifyAsync(CmdId.ScSyncAttr, new ScSyncAttr
            {
                ObjId = characterId,
                AttrList = characters.BuildAttributesForChar(player, characterId)
            });
            var state = player.CharStates[characterId];
            await ctx.NotifyAsync(CmdId.ScCharSyncStatus, new ScCharSyncStatus
            {
                ObjId = characterId,
                IsDead = state.IsDead,
                BattleInfo = new BattleInfo { Hp = state.Hp, UltimateSp = state.Sp }
            });
        }
        await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet
        {
            MoneyList = [new MoneyInfo { Id = TableAssetsLoader.ExchangeCurrency, Amount = player.Wallet.Diamond }]
        });
        await ReplyPurchaseAsync(ctx, request, head);
    }

    private static async Task BuySurveyAsync(SessionContext ctx, CsBlocShopBuy request, CsHead head)
    {
        var player = ctx.Interest;
        var wallet = player.Wallet;
        if (request.Count != 1 || !SurveyMap.CanBuy(player.Missions))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Survey map requires the completed main story");
            return;
        }
        if (SurveyMap.Purchased(wallet))
        {
            await ctx.SendErrorAsync(ErrCode.ErrBlocShopGoodSellOut, "Survey map is sold out");
            return;
        }
        if (wallet.Diamond < SurveyMap.Price)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Insufficient Oroberyls");
            return;
        }

        var priorPurchases = wallet.ExchangePurchases;
        wallet.ExchangePurchases = priorPurchases == null ? [] : new(priorPurchases);
        wallet.ExchangePurchases[SurveyMap.OfferId] = 1;
        wallet.Diamond -= SurveyMap.Price;
        if (!PlayerSaveManager.TrySaveWallet(player.Uid, wallet))
        {
            wallet.ExchangePurchases = priorPurchases;
            wallet.Diamond += SurveyMap.Price;
            await ctx.SendErrorAsync(ErrCode.ErrUnknown, "Could not save survey map purchase");
            return;
        }

        await ctx.NotifyAsync(CmdId.ScSyncWallet, new ScSyncWallet
        {
            MoneyList = [new() { Id = TableAssetsLoader.ExchangeCurrency, Amount = wallet.Diamond }]
        });
        await ReplyPurchaseAsync(ctx, request, head);
        await SurveyMap.SyncAsync(ctx);
    }

    private static Task ReplyPurchaseAsync(SessionContext ctx, CsBlocShopBuy request, CsHead head) =>
        ctx.SendAsync(CmdId.ScBlocShopBuy, head.UpSeqId, new ScBlocShopBuy
        {
            ShopId = request.ShopId,
            PosId = request.PosId,
            Count = request.Count
        });
}
