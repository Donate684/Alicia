using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class SceneCollectibleHandler
{
    internal static async Task<bool> PickUpAsync(SessionContext ctx, CsHead head, SceneData scene,
        LvInteractive actor, string itemId, string eventName, WorldMechanicsService mechanics)
    {
        var player = ctx.Interest;
        var id = actor.LevelLogicId;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad ||
            eventName is not ("interact" or "default") ||
            !player.IsEntityVisible(id) || player.IsEntityDead(id) ||
            player.Collectibles.Contains(scene.SceneId, id) ||
            !ctx.Tables.Items.ContainsKey(itemId))
        {
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return false;
        }

        var next = player.Collectibles.WithPickup(scene.SceneId, id);
        if (!TryCommit(ctx, next, etherSpent: 0, [new() { Id = itemId, Count = 1 }], out var bag))
        {
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return false;
        }

        await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, bag!);
        // The native collection toast reads the current quota from the scene.
        await mechanics.SyncCollectionCapacityAsync(ctx, scene.SceneId, itemId);
        if (ctx.Tables.CollectionMapIds.Contains(scene.SceneId))
            await ctx.NotifyAsync(CmdId.ScSceneCollectionModify, new ScSceneCollectionModify
            {
                SceneName = scene.SceneId,
                PrefabId = actor.EntityDataIdKey,
                Count = player.Collectibles.CountPrefab(scene, actor.EntityDataIdKey)
            });
        if (player.HideEntities([id]) is { } leave)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        return true;
    }

    internal static async Task SubmitEtherAsync(SessionContext ctx, CsHead head)
    {
        var player = ctx.Interest;
        var progress = player.Collectibles;
        int previousBagLimit = player.Inventory.BagGridLimit;
        if (player.IsAuthenticated && !player.PendingTeleportOnSceneLoad &&
            PlanSubmission(ctx) is { } plan &&
            TryCommit(ctx, progress.WithSubmission(plan.Level, plan.Count), plan.Spent, plan.Rewards, out var bag))
        {
            // The success event refreshes the panel from inventory immediately.
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, bag!);
            await RewardWallet.SettleAsync(ctx);
            // TAlpha can display one fewer unlocked slot after a capacity-only delta.
            // The full sync rebuilds the slots from the committed capacity.
            if (player.Inventory.BagGridLimit != previousBagLimit)
                await ctx.NotifyAsync(CmdId.ScItemBagSync, player.Inventory.BuildFullBagSync(ctx.Tables));
        }

        await ctx.SendAsync(CmdId.ScSceneSubmitEther, head.UpSeqId, new ScSceneSubmitEther
        {
            Level = progress.EtherLevel,
            Count = progress.EtherCount
        });
    }

    private static Submission? PlanSubmission(SessionContext ctx)
    {
        var player = ctx.Interest;
        var stages = ctx.Tables.Ether.EtherSubmitTable;
        long available = player.Inventory.GetTotalCount(SceneCollectibles.EtherItem);
        int level = player.Collectibles.EtherLevel;
        int count = player.Collectibles.EtherCount;
        int spent = 0;
        var rewards = new List<RewardBundle>();

        while (available > 0 && stages.TryGetValue(level, out var stage))
        {
            if (stage.Level != level || stage.Count <= count ||
                !ctx.Tables.Rewards.TryGetValue(stage.RewardId, out var reward) ||
                reward.ItemBundles.Any(item => item.Count <= 0 || !ctx.Tables.Items.ContainsKey(item.Id)))
                return null;

            int used = (int)Math.Min(available, stage.Count - count);
            available -= used;
            spent += used;
            count += used;
            if (count == stage.Count)
            {
                rewards.AddRange(reward.ItemBundles);
                level++;
                count = 0;
            }
        }

        return spent == 0 ? null : new(level, count, spent, rewards);
    }

    private static bool TryCommit(SessionContext ctx, SavedSceneCollectibles next, int etherSpent,
        IReadOnlyList<RewardBundle> rewards, out ScItemBagSyncModify? bag)
    {
        var player = ctx.Interest;
        var staged = new InventoryManager();
        staged.LoadFromSave(player.ExportInventorySave(), ctx.Tables);
        ApplyInventory(staged, ctx.Tables, next.EtherLevel, etherSpent, rewards);
        var world = player.ExportWorldSave();
        world.SceneCollectibles = next;
        bag = null;
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { World = world, Inventory = staged.ExportSave() }))
            return false;

        player.Collectibles.Load(next);
        bag = ApplyInventory(player.Inventory, ctx.Tables, next.EtherLevel, etherSpent, rewards);
        return true;
    }

    private static ScItemBagSyncModify ApplyInventory(InventoryManager inventory, TableAssetsLoader tables,
        int etherLevel, int etherSpent, IReadOnlyList<RewardBundle> rewards)
    {
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        var deletedGrids = new List<int>();
        int previousBagLimit = inventory.BagGridLimit;
        if (etherSpent > 0)
        {
            inventory.EnsureBagSlots(SceneCollectibles.BagCapacityForLevel(tables, etherLevel));
            inventory.ConsumeAcrossBagAndDepots([(SceneCollectibles.EtherItem, (uint)etherSpent)], stacks, grids, deletedGrids);
        }
        foreach (var reward in rewards)
            inventory.GrantToBagOrDepot(reward.Id, reward.Count, tables, stacks, instances, grids);
        return inventory.BuildSyncModifyPacket(stackables: stacks, addedInsts: instances, bagGrids: grids, delBagGrids: deletedGrids,
            isNew: rewards.Count > 0, includeBagLimit: inventory.BagGridLimit != previousBagLimit);
    }

    private sealed record Submission(int Level, int Count, int Spent, List<RewardBundle> Rewards);
}
