using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>The fixed-price Exchange supplied by the Technical Test client.</summary>
public sealed class ExchangeHandler(CharacterProgressionHandler characters)
{
    public static ScSyncAllBloc BuildShopSync(TableAssetsLoader tables, WalletSaveState wallet) => new()
    {
        Blocs = tables.BlocLevels.Select(pair =>
        {
            int exp = wallet.BlocExperience?.GetValueOrDefault(pair.Key) ?? 0;
            int level = pair.Value.Where(row => row.Value <= exp).Select(row => row.Key).DefaultIfEmpty(1).Max();
            return new BlocInfo { BlocId = pair.Key, Exp = exp, Level = level };
        }).ToList(),
        Shops = tables.ExchangeOffers.Count == 0 ? [] : [new ShopInfo
        {
            ShopId = TableAssetsLoader.TechnicalTestExchangeId,
            AlreadySellCount = wallet.ExchangePurchases?.Where(pair => tables.ExchangeOffers.ContainsKey(pair.Key) && pair.Value > 0)
                .ToDictionary() ?? []
        }]
    };

    public async Task BuyAsync(SessionContext ctx, byte[] body, CsHead head)
    {
        var request = Serializer.Deserialize<CsBlocShopBuy>(new MemoryStream(body));
        var player = ctx.Interest;
        var tables = ctx.Tables;
        if (!player.IsAuthenticated || request.ShopId != TableAssetsLoader.TechnicalTestExchangeId ||
            !tables.ExchangeOffers.TryGetValue(request.PosId, out var offer) || request.Count <= 0)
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
        await ctx.SendAsync(CmdId.ScBlocShopBuy, head.UpSeqId, new ScBlocShopBuy
        {
            ShopId = request.ShopId,
            PosId = offer.Id,
            Count = request.Count
        });
    }
}
