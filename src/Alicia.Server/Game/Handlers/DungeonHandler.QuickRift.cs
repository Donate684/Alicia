using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class DungeonHandler
{
    // The patched client uses the existing request/reply wire shape. The
    // reserved identifier keeps a fast claim separate from an actual run.
    internal const string QuickRiftPrefix = "alicia:quick:";

    private async Task HandleQuickRewardAsync(SessionContext ctx, string requestId, ulong sequence)
    {
        if (requestId.Length > 96) return;
        int separator = requestId.LastIndexOf(':');
        var player = ctx.Interest;
        var tables = _transport.Tables;
        if (separator <= QuickRiftPrefix.Length ||
            !Guid.TryParseExact(requestId.AsSpan(separator + 1), "N", out _) ||
            !player.IsAuthenticated || player.AwaitingInitialSceneLoad || player.PendingTeleportOnSceneLoad ||
            player.Dungeons.ActiveRun != null || tables.Dungeons.Values.Any(d => d.SceneId == player.CurrentScene) ||
            !tables.Dungeons.TryGetValue(requestId[QuickRiftPrefix.Length..separator], out var definition) ||
            definition.DungeonType != "resource" || !tables.DungeonTypes.TryGetValue(definition.DungeonType, out var type) ||
            type.OnceReward || !player.Dungeons.PassedDungeonIds.Contains(definition.DungeonId) ||
            !DungeonUnlocked(definition, player) || !tables.Rewards.TryGetValue(definition.RewardId, out var reward) ||
            reward.ItemBundles.Count == 0 || reward.ItemBundles.Any(b => b.Count <= 0 || !tables.Items.ContainsKey(b.Id)))
        {
            await Reply(false);
            return;
        }

        string receipt = "quick:" + definition.DungeonId + ":" + requestId[(separator + 1)..].ToLowerInvariant();
        if (player.Inventory.DungeonRewardClaims.Contains(receipt))
        {
            await Reply(true);
            return;
        }

        List<RewardBundle> bundles;
        WalletSaveState wallet;
        try
        {
            bundles = AggregateRewards(reward.ItemBundles, 1);
            foreach (var bundle in bundles.Where(b => !RewardWallet.IsCurrency(b.Id)))
                _ = checked(player.Inventory.GetTotalCount(bundle.Id) + bundle.Count);
            wallet = new WalletSaveState
            {
                Gold = checked(player.Wallet.Gold + Currency(RewardWallet.Gold)),
                Diamond = checked(player.Wallet.Diamond + Currency(RewardWallet.Diamond)),
                FactionTokens = checked(player.Wallet.FactionTokens + Currency(RewardWallet.FactionToken)),
                BlocExperience = player.Wallet.BlocExperience,
                ExchangePurchases = player.Wallet.ExchangePurchases,
                FactionShops = player.Wallet.FactionShops
            };
        }
        catch (OverflowException)
        {
            await Reply(false);
            return;
        }

        var before = player.Inventory.ExportSave();
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        foreach (var bundle in bundles.Where(b => !RewardWallet.IsCurrency(b.Id)))
            player.Inventory.GrantToBagOrDepot(bundle.Id, bundle.Count, tables, stacks, instances, bag);
        player.Inventory.DungeonRewardClaims.Add(receipt);
        bool walletChanged = wallet.Gold != player.Wallet.Gold || wallet.Diamond != player.Wallet.Diamond ||
            wallet.FactionTokens != player.Wallet.FactionTokens;
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new()
            { Inventory = player.Inventory.ExportSave(), Wallet = walletChanged ? wallet : null }))
        {
            player.Inventory.LoadFromSave(before, tables);
            await Reply(false);
            return;
        }

        if (walletChanged)
        {
            player.Wallet.Gold = wallet.Gold;
            player.Wallet.Diamond = wallet.Diamond;
            player.Wallet.FactionTokens = wallet.FactionTokens;
        }
        if (stacks.Count > 0 || instances.Count > 0 || bag.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                player.Inventory.BuildSyncModifyPacket(stacks, instances, isNew: true, bagGrids: bag));
        if (walletChanged)
            await ctx.NotifyAsync(CmdId.ScSyncWallet, RewardWallet.BuildSync(player.Wallet));
        await Reply(true);
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);

        long Currency(string id) => bundles.Where(b => string.Equals(b.Id, id, StringComparison.OrdinalIgnoreCase)).Sum(b => b.Count);
        Task Reply(bool success) => ctx.SendAsync(CmdId.ScDungeonReward, sequence, new ScDungeonReward
            { DungeonId = requestId, IsPass = success });
    }

    private static List<RewardBundle> AggregateRewards(IEnumerable<RewardBundle> items, int multiplier) =>
        items.GroupBy(b => b.Id, StringComparer.Ordinal)
            .Select(group => new RewardBundle { Id = group.Key, Count = checked(group.Sum(b => b.Count) * multiplier) })
            .ToList();
}
