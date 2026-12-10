using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class RewardWallet
{
    internal const string Gold = "item_gold";
    internal const string Diamond = "item_diamond";
    internal const string FactionToken = "item_bloc_tundra_gold";

    internal static bool IsCurrency(string id) =>
        id.Equals(Gold, StringComparison.OrdinalIgnoreCase) || id.Equals(Diamond, StringComparison.OrdinalIgnoreCase) ||
        id.Equals(FactionToken, StringComparison.OrdinalIgnoreCase);

    internal static async Task SettleAsync(SessionContext ctx)
    {
        if (Settle(ctx.Interest))
            await ctx.NotifyAsync(CmdId.ScSyncWallet, BuildSync(ctx.Interest.Wallet));
    }

    // Generic reward handlers first commit their item grants. Convert those durable
    // balances in one transaction so a failed write or reconnect cannot spend them twice.
    internal static bool Settle(SceneInterestManager player)
    {
        var inventory = player.Inventory;
        var wallet = player.Wallet;
        long gold, diamond, tokens;
        try
        {
            gold = checked(wallet.Gold + GetPending(inventory, Gold));
            diamond = checked(wallet.Diamond + GetPending(inventory, Diamond));
            tokens = checked(wallet.FactionTokens + GetPending(inventory, FactionToken));
        }
        catch (OverflowException)
        {
            return false;
        }
        if (gold == wallet.Gold && diamond == wallet.Diamond && tokens == wallet.FactionTokens) return false;

        var snapshot = inventory.ExportSave();
        snapshot.BagGrids.RemoveAll(g => IsCurrency(g.Id));
        foreach (var depot in new[] { snapshot.SpecialItems, snapshot.MissionItems, snapshot.FactoryItems })
        {
            depot.Remove(Gold);
            depot.Remove(Diamond);
            depot.Remove(FactionToken);
        }
        var next = new WalletSaveState
        {
            Gold = gold, Diamond = diamond, FactionTokens = tokens,
            BlocExperience = wallet.BlocExperience, ExchangePurchases = wallet.ExchangePurchases,
            FactionShops = wallet.FactionShops
        };
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Inventory = snapshot, Wallet = next })) return false;

        inventory.RemoveStackableFromInventory(Gold);
        inventory.RemoveStackableFromInventory(Diamond);
        inventory.RemoveStackableFromInventory(FactionToken);
        wallet.Gold = gold;
        wallet.Diamond = diamond;
        wallet.FactionTokens = tokens;
        return true;
    }

    private static long GetPending(InventoryManager inventory, string id) => checked(inventory.GetBagCount(id) +
        inventory.SpecialItems.GetValueOrDefault(id) + inventory.MissionItems.GetValueOrDefault(id) + inventory.FactoryItems.GetValueOrDefault(id));

    internal static ScSyncWallet BuildSync(WalletSaveState wallet) => new()
    {
        MoneyList = [new() { Id = Gold, Amount = wallet.Gold }, new() { Id = Diamond, Amount = wallet.Diamond },
            new() { Id = FactionToken, Amount = wallet.FactionTokens }]
    };
}
