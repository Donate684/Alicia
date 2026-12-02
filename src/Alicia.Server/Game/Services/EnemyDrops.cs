using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class EnemyDrops
{
    // Alicia balance. The Alpha tables contain candidates, without quantities or odds.
    private const int GemChancePercent = 10;
    private const int CoreChancePercent = 5;
    private const int MonsterRewardSource = 2;

    internal static bool TrySaveDeath(SessionContext ctx, ulong enemyId, IReadOnlyList<string> candidates,
        out ScItemBagSyncModify? reward, out List<string> models)
    {
        var player = ctx.Interest;
        var inventory = player.Inventory;
        var tables = ctx.Tables;
        var before = DiagnosticJson.Clone(player.ExportInventorySave());
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        models = [];
        foreach (string id in candidates)
        {
            if (id.StartsWith("item_gem_", StringComparison.Ordinal))
            {
                if (inventory.NextGemInstId == ulong.MaxValue || DiagnosticExecution.NextRandom(0, 100) >= GemChancePercent ||
                    ProcessorGemRoll.Create(id, tables) is not { } terms) continue;
                var gem = inventory.AddGem(id, (int)CraftShowingType.WeaponGemNormal,
                    DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds());
                instances.Add((ItemDepotType.WeaponGem, InventoryManager.SetGemTerms(gem, terms, tables)));
                models.Add("int_drop_gem");
                continue;
            }

            if (!tables.Items.TryGetValue(id, out var item)) continue;
            if (id.StartsWith("item_core_", StringComparison.Ordinal) &&
                (inventory.GetTotalCount(id) > 0 || DiagnosticExecution.NextRandom(0, 100) >= CoreChancePercent)) continue;
            inventory.GrantToBagOrDepot(id, 1, tables, stacks, instances, bag);
            if (item.ModelKey.StartsWith("int_drop_", StringComparison.Ordinal)) models.Add(item.ModelKey);
        }

        bool changed = stacks.Count > 0 || instances.Count > 0 || bag.Count > 0;
        var world = player.ExportWorldSave();
        world.DeadEntities.Add(enemyId);
        bool saved = PlayerSaveManager.TrySaveBatch(player.Uid, new()
        {
            World = world,
            Inventory = changed ? player.ExportInventorySave() : null
        });
        reward = null;
        if (!saved)
        {
            if (changed) inventory.LoadFromSave(before, tables);
            return false;
        }

        if (changed)
            reward = InventoryManager.BuildSyncModifyPacket(stackables: stacks, addedInsts: instances, isNew: true, bagGrids: bag);
        return true;
    }

    internal static async Task PublishAsync(SessionContext ctx, string templateId, ScItemBagSyncModify reward,
        IReadOnlyList<string> models, Vector position)
    {
        await ctx.NotifyAsync(CmdId.ScRewardToSceneBegin, new ScRewardToSceneBegin
        {
            RewardSourceType = MonsterRewardSource,
            SourceTemplateId = templateId
        });
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, reward);

        // DropItemBehaviour queries the active scene reward scope during initialization.
        // These views visualize the committed reward and have no inventory-bearing interaction.
        var player = ctx.Interest;
        var visuals = new List<SceneInteractive>();
        long now = DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        foreach (string model in models)
        {
            ulong id = player.Visibility.AllocateEnemyDropView(now);
            if (id == 0) break;
            visuals.Add(new()
            {
                CommonInfo = new() { Id = id, Type = 8, TemplateId = model, Position = position, Rotation = new() }
            });
        }
        if (visuals.Count > 0)
            await ctx.NotifyAsync(CmdId.ScObjectEnterView, new ScObjectEnterView
            {
                SceneName = player.CurrentScene,
                SceneId = player.CurrentSceneId,
                Detail = new() { InteractiveList = visuals }
            });

        await ctx.NotifyAsync(CmdId.ScRewardToSceneEnd, new ScRewardToSceneEnd());
    }
}
