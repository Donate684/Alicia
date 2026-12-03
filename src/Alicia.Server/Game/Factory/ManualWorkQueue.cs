using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class ManualWorkQueue
{
    private static long Now => DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();

    internal static ScdFactorySyncManuallyWork BuildSync(SavedManualWork? work) => new()
    {
        Queue = work?.Queue.Select(order => new ScdFactorySyncManuallyWorkUnit
            { Id = order.FormulaId, Count = order.Count }).ToList() ?? [],
        HeadStartTms = work?.HeadStartTms ?? 0,
        PauseTms = work?.PauseTms ?? 0,
        InBlock = work?.InBlock ?? false
    };

    internal static bool IsDue(SavedManualWork? work, long now) =>
        work is { InBlock: false, PauseTms: 0, Queue.Count: > 0 } &&
        now - work.HeadStartTms >= work.Queue[0].UnitDurationMs;

    internal static async Task AppendAsync(SessionContext ctx, CsFactoryManuallyWorkAppend request, ulong seq,
        ISessionEventDispatcher events)
    {
        await SettleAsync(ctx, events);
        var inventory = ctx.Interest.Inventory;
        var work = inventory.ManualWork;
        var limits = ctx.Tables.FactoryConst;
        if (request.Count > 0 && request.Count <= limits.ManualWorkUnitSize &&
            (work?.Queue.Count ?? 0) < limits.ManualWorkQueueLength &&
            inventory.UnlockedFormulas.Contains(request.FormulaId) &&
            ctx.Tables.ManualCrafts.TryGetValue(request.FormulaId, out var formula) &&
            formula.TotalProgress > 0 && formula.Outcomes.Count > 0)
        {
            var ingredients = SnapshotItems(formula.Ingredients);
            var outcomes = SnapshotItems(formula.Outcomes);
            // Cancel reports counts as int32. Limit each escrowed amount across the queue.
            var costs = ingredients.Select(item => (item.Id, Count: (ulong)item.Count * (uint)request.Count)).ToList();
            if (costs.All(cost => cost.Count > 0 &&
                    cost.Count <= (ulong)(int.MaxValue / limits.ManualWorkQueueLength)) &&
                inventory.ValidateAcrossBagAndDepots(costs.Select(cost => (cost.Id, (uint)cost.Count))))
            {
                var before = DiagnosticJson.Clone(inventory.ExportSave());
                var changes = new ItemChanges();
                inventory.ConsumeAcrossBagAndDepots(costs.Select(cost => (cost.Id, (uint)cost.Count)),
                    changes.Stacks, changes.Bag, changes.Removed);
                var order = new SavedManualWorkOrder(formula.Id, request.Count,
                    (formula.TotalProgress * 1000L + 59) / 60, ingredients, outcomes);
                inventory.ManualWork = work == null
                    ? new SavedManualWork([order], Now, 0, false)
                    : work with { Queue = [.. work.Queue, order] };
                if (Commit(ctx, before))
                    await changes.PublishAsync(ctx, rewarding: false);
            }
        }
        await SendQueueAsync(ctx, seq);
    }

    internal static async Task SetPausedAsync(SessionContext ctx, bool pause, ulong seq, ISessionEventDispatcher events)
    {
        await SettleAsync(ctx, events);
        var inventory = ctx.Interest.Inventory;
        if (inventory.ManualWork is { Queue.Count: > 0 } work)
        {
            long now = Now;
            var next = (pause, work.PauseTms, work.InBlock) switch
            {
                (true, 0, false) => work with { PauseTms = now },
                (false, _, true) => work with
                    { InBlock = false, PauseTms = 0, HeadStartTms = now - work.Queue[0].UnitDurationMs },
                (false, > 0, false) => work with
                    { PauseTms = 0, HeadStartTms = work.HeadStartTms + Math.Max(0, now - work.PauseTms) },
                _ => work
            };
            if (!ReferenceEquals(next, work))
            {
                var before = DiagnosticJson.Clone(inventory.ExportSave());
                inventory.ManualWork = next;
                if (Commit(ctx, before) && !pause)
                    await SettleAsync(ctx, events);
            }
        }
        await SendQueueAsync(ctx, seq);
    }

    internal static async Task CancelAsync(SessionContext ctx, ulong seq, ISessionEventDispatcher events)
    {
        await SettleAsync(ctx, events);
        var inventory = ctx.Interest.Inventory;
        var reply = new ScFactoryManuallyWorkCancel();
        if (inventory.ManualWork is { } work && !IsDue(work, Now))
        {
            var refund = work.Queue.SelectMany(order => order.Ingredients.Select(item =>
                    new SavedManualWorkItem(item.Id, checked(item.Count * (uint)order.Count))))
                .GroupBy(item => item.Id, StringComparer.OrdinalIgnoreCase)
                .Select(group => new SavedManualWorkItem(group.Key, checked((uint)group.Sum(item => (long)item.Count))))
                .ToList();
            if (CanGrant(inventory, ctx.Tables, refund))
            {
                var before = DiagnosticJson.Clone(inventory.ExportSave());
                var changes = new ItemChanges();
                changes.Grant(ctx, refund);
                inventory.ManualWork = null;
                if (Commit(ctx, before))
                {
                    reply.BackItems = refund.ToDictionary(item => item.Id, item => checked((int)item.Count));
                    await changes.PublishAsync(ctx);
                    await events.EvaluateAndNotifyItemConditionsAsync(ctx);
                }
            }
        }

        await ctx.SendAsync(CmdId.ScFactoryManuallyWorkCancel, seq, reply);
        await SendQueueAsync(ctx);
    }

    internal static async Task SettleAsync(SessionContext ctx, ISessionEventDispatcher events)
    {
        var inventory = ctx.Interest.Inventory;
        var work = inventory.ManualWork;
        long now = Now;
        if (work == null || !IsDue(work, now)) return;

        var before = DiagnosticJson.Clone(inventory.ExportSave());
        var changes = new ItemChanges();
        var queue = work.Queue.ToList();
        long started = work.HeadStartTms;
        bool blocked = false;
        bool crafted = false;
        while (queue.Count > 0 && now - started >= queue[0].UnitDurationMs)
        {
            var order = queue[0];
            if (!CanGrant(inventory, ctx.Tables, order.Outcomes))
            {
                blocked = true;
                break;
            }

            changes.Grant(ctx, order.Outcomes);
            crafted = true;
            started += order.UnitDurationMs;
            if (order.Count == 1) queue.RemoveAt(0);
            else queue[0] = order with { Count = order.Count - 1 };
        }
        inventory.ManualWork = queue.Count == 0 ? null : new(queue, started, 0, blocked);
        if (!Commit(ctx, before)) return;

        if (crafted) await changes.PublishAsync(ctx);
        await SendQueueAsync(ctx);
        if (crafted) await events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static List<SavedManualWorkItem> SnapshotItems(List<ItemCountDef> items) =>
        items.GroupBy(item => item.Id, StringComparer.OrdinalIgnoreCase)
            .Select(group => new SavedManualWorkItem(group.Key, checked((uint)group.Sum(item => (long)item.Count))))
            .ToList();

    private static bool CanGrant(InventoryManager inventory, TableAssetsLoader tables, List<SavedManualWorkItem> items)
    {
        ulong weapons = 0, gems = 0, equipment = 0;
        foreach (var item in items)
        {
            long total = inventory.GetTotalCount(item.Id);
            if (total < 0 || total > long.MaxValue - item.Count) return false;
            switch (InventoryManager.ResolveDepotType(item.Id, tables))
            {
                case ItemDepotType.Weapon: weapons += item.Count; break;
                case ItemDepotType.WeaponGem: gems += item.Count; break;
                case ItemDepotType.Equip: equipment += item.Count; break;
            }
        }
        return weapons <= ulong.MaxValue - inventory.NextWeaponInstId &&
            gems <= ulong.MaxValue - inventory.NextGemInstId &&
            equipment <= ulong.MaxValue - inventory.NextEquipInstId;
    }

    private static bool Commit(SessionContext ctx, InventorySaveState before)
    {
        var player = ctx.Interest;
        if (PlayerSaveManager.TrySaveInventory(player.Uid, player.ExportInventorySave())) return true;
        player.Inventory.LoadFromSave(before, ctx.Tables);
        return false;
    }

    private static Task SendQueueAsync(SessionContext ctx, ulong? seq = null)
    {
        var sync = BuildSync(ctx.Interest.Inventory.ManualWork);
        var packet = new ScFactoryModifyManuallyWork
        {
            Queue = sync.Queue, HeadStartTms = sync.HeadStartTms, PauseTms = sync.PauseTms, InBlock = sync.InBlock
        };
        return ctx.SendAsync(CmdId.ScFactoryModifyManuallyWork, seq ?? ctx.NextSeqId(), packet);
    }

    private sealed class ItemChanges
    {
        internal readonly Dictionary<ItemDepotType, Dictionary<string, long>> Stacks = [];
        internal readonly List<ScdItemGrid> Bag = [];
        internal readonly List<int> Removed = [];
        private readonly List<(ItemDepotType Depot, ScdItemGrid Grid)> _instances = [];

        internal void Grant(SessionContext ctx, List<SavedManualWorkItem> items)
        {
            foreach (var item in items)
                ctx.Interest.Inventory.GrantToBagOrDepot(item.Id, item.Count, ctx.Tables, Stacks, _instances, Bag);
        }

        internal Task PublishAsync(SessionContext ctx, bool rewarding = true) => ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            ctx.Interest.Inventory.BuildSyncModifyPacket(stackables: Stacks, addedInsts: _instances,
                isNew: rewarding, bagGrids: Bag, delBagGrids: Removed));
    }
}
