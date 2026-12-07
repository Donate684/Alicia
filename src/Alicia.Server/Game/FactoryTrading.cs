using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class FactoryTrading
{
    internal const int OrderSpeedPerSecond = 360;
    internal const long TotalOrderProgress = 60000;
    private const string WireRegion = FactorySyncAndSimulationService.ClientBootstrapRegionName;
    private static long Now => DiagnosticExecution.UtcNow.ToUnixTimeSeconds();

    internal static bool IsStation(string template, TableAssetsLoader tables) =>
        tables.FactoryBuildings.GetValueOrDefault(template)?.Type == 9;

    private static int MaxOrderCount(string template, TableAssetsLoader tables) =>
        tables.FactoryTraders.GetValueOrDefault(template)?.MaxOrderCount is > 0 and var max ? max : 10;

    internal static ScdFactoryTradeMachine Project(SavedFactoryNode node, string wireRegion, TableAssetsLoader tables,
        int stationLevel = 1)
    {
        long now = Now;
        var trade = node.Trade;
        int maxOrders = MaxOrderCount(node.TemplateId, tables);
        long progress = trade == null ? 0 : CurrentProgress(trade, maxOrders, now);
        long elapsedSec = (progress % TotalOrderProgress) / OrderSpeedPerSecond;
        return new()
        {
            Region = wireRegion,
            NodeId = node.NodeId,
            MachineId = node.TemplateId,
            BuildingLevel = stationLevel,
            UpdateTs = now - elapsedSec,
            ContractId = trade?.ContractId ?? string.Empty,
            OrderList = trade?.Orders.Select(o => new ScdFactoryTradeOrder
            {
                ContractId = o.ContractId,
                InstId = o.InstId,
                OrderId = o.OrderId,
                CostValueDelta = o.CostValueDelta
            }).ToList() ?? [],
            CurrentProgress = 0,
            PauseTs = node.Disabled || string.IsNullOrEmpty(trade?.ContractId) || (trade?.Orders.Count ?? 0) >= maxOrders
                ? (trade?.PausedAt is > 0 ? trade.PausedAt : now)
                : 0,
            CurrentSpeed = 1.0
        };
    }

    internal static bool IsDue(InventoryManager inventory, TableAssetsLoader tables, long nowMs)
    {
        long now = nowMs / 1000;
        return inventory.FactoryNodes.Any(n => IsStation(n.TemplateId, tables) &&
            CompletedOrderCount(n, tables, now) > 0);
    }

    internal static async Task UpdateAsync(SessionContext ctx)
    {
        var machines = new List<ScdFactoryTradeMachine>();
        long now = Now;
        foreach (var node in ctx.Interest.Inventory.FactoryNodes.Where(n => IsStation(n.TemplateId, ctx.Tables)))
        {
            if (!Advance(node, ctx.Tables, ctx.Interest.Inventory, now)) continue;
            machines.Add(Project(node, WireRegion, ctx.Tables,
                FactoryTechnology.StationLevel(ctx.Interest.Inventory, ctx.Tables, node.TemplateId)));
        }
        if (machines.Count > 0)
        {
            PlayerSaveManager.SaveInventory(ctx.Interest.Uid, ctx.Interest.Inventory.ExportSave());
            await ctx.NotifyAsync(CmdId.ScFactoryModifyTrade, new ScFactoryModifyTrade { Machines = machines });
        }
    }

    internal static void SetPaused(SavedFactoryNode node, bool paused, TableAssetsLoader tables)
    {
        if (node.Trade is not { } trade) return;
        long now = Now;
        int maxOrders = MaxOrderCount(node.TemplateId, tables);
        if (paused)
        {
            if (trade.PausedAt == 0)
            {
                trade.Progress = CurrentProgress(trade, maxOrders, now);
                trade.UpdateTs = now;
                trade.PausedAt = now;
            }
        }
        else if (trade.PausedAt > 0 && !string.IsNullOrEmpty(trade.ContractId) && trade.Orders.Count < maxOrders)
        {
            trade.UpdateTs = now;
            trade.PausedAt = 0;
        }
    }

    internal static Task PublishAsync(SessionContext ctx, SavedFactoryNode node) =>
        ctx.NotifyAsync(CmdId.ScFactoryModifyTrade,
            new ScFactoryModifyTrade
            {
                Machines = [Project(node, WireRegion, ctx.Tables,
                    FactoryTechnology.StationLevel(ctx.Interest.Inventory, ctx.Tables, node.TemplateId))]
            });

    internal static Task PublishAllAsync(SessionContext ctx)
    {
        var machines = ctx.Interest.Inventory.FactoryNodes
            .Where(n => IsStation(n.TemplateId, ctx.Tables))
            .Select(n => Project(n, WireRegion, ctx.Tables,
                FactoryTechnology.StationLevel(ctx.Interest.Inventory, ctx.Tables, n.TemplateId)))
            .ToList();
        return machines.Count > 0
            ? ctx.NotifyAsync(CmdId.ScFactoryModifyTrade, new ScFactoryModifyTrade { Machines = machines })
            : Task.CompletedTask;
    }

    internal static async Task HandleSetContractAsync(SessionContext ctx, FactorySyncAndSimulationService factory,
        CsFactoryTradeSetContract request)
    {
        var inventory = ctx.Interest.Inventory;
        var node = FindStation(inventory, ctx.Interest.CurrentScene, request.NodeId, ctx.Tables);
        if (node == null || request.Region != WireRegion || factory.HomeFactoryRegion == null ||
            factory.GetFactoryRegion(node.SceneName) != factory.HomeFactoryRegion ||
            (!string.IsNullOrEmpty(request.ContractId) &&
             (!ctx.Tables.Contracts.TryGetValue(request.ContractId, out var contract) ||
              contract.TraderLevel > FactoryTechnology.StationLevel(inventory, ctx.Tables, node.TemplateId))))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Unknown trading station or contract.");
            return;
        }

        var before = DiagnosticJson.Clone(inventory.ExportSave());
        long now = Now;
        var trade = node.Trade ??= new SavedTradeState();
        trade.ContractId = request.ContractId;
        trade.Progress = 0;
        trade.UpdateTs = now;
        int maxOrders = MaxOrderCount(node.TemplateId, ctx.Tables);
        trade.PausedAt = node.Disabled || string.IsNullOrEmpty(request.ContractId) || trade.Orders.Count >= maxOrders ? now : 0;

        if (!InventoryPersistence.TryCommit(ctx.Interest, before, ctx.Tables))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Trading contract could not be saved.");
            return;
        }

        await PublishAsync(ctx, node);
    }

    internal static async Task HandleCashOrderAsync(SessionContext ctx, FactorySyncAndSimulationService factory,
        CsFactoryTradeCashOrder request, ulong sequence, ISessionEventDispatcher events)
    {
        var inventory = ctx.Interest.Inventory;
        var node = FindStation(inventory, ctx.Interest.CurrentScene, request.NodeId, ctx.Tables);
        if (node == null || request.Region != WireRegion || factory.HomeFactoryRegion == null ||
            factory.GetFactoryRegion(node.SceneName) != factory.HomeFactoryRegion)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Unknown trading station.");
            return;
        }

        long now = Now;
        Advance(node, ctx.Tables, inventory, now);
        var trade = node.Trade;
        var order = trade?.Orders.Find(o => o.InstId == request.InstId);
        if (trade == null || order == null ||
            !ctx.Tables.Contracts.TryGetValue(order.ContractId, out var contract) ||
            !ctx.Tables.FactoryOrders.TryGetValue(order.OrderId, out var orderDef) ||
            request.Items.Count == 0 ||
            request.Items.Any(kv => kv.Value <= 0 || kv.Value > uint.MaxValue))
        {
            await ctx.SendAsync(CmdId.ScFactoryTradeCashOrder, sequence, new ScFactoryTradeCashOrder { Success = false });
            return;
        }

        var valueByItem = contract.ItemValueGroup.ToDictionary(v => v.ItemId, v => v.Value, StringComparer.Ordinal);
        long totalValue = 0;
        foreach (var (itemId, count) in request.Items)
        {
            if (!valueByItem.TryGetValue(itemId, out long unitValue) || unitValue <= 0)
            {
                await ctx.SendAsync(CmdId.ScFactoryTradeCashOrder, sequence, new ScFactoryTradeCashOrder { Success = false });
                return;
            }
            totalValue = checked(totalValue + unitValue * count);
        }

        var costs = request.Items.Select(kv => (kv.Key, (uint)kv.Value)).ToList();
        if (totalValue < orderDef.NeedValue || !inventory.ValidateAcrossBagAndDepots(costs))
        {
            await ctx.SendAsync(CmdId.ScFactoryTradeCashOrder, sequence, new ScFactoryTradeCashOrder { Success = false });
            return;
        }

        var before = DiagnosticJson.Clone(inventory.ExportSave());
        var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        inventory.ConsumeAcrossBagAndDepots(costs, depots, grids, removed);

        if (!string.IsNullOrEmpty(orderDef.RewardId) && ctx.Tables.Rewards.TryGetValue(orderDef.RewardId, out var reward))
        {
            foreach (var r in reward.ItemBundles.Where(i => i.Count > 0))
                inventory.GrantToBagOrDepot(r.Id, r.Count, ctx.Tables, depots, instances, grids);
        }
        removed.RemoveAll(index => grids.Any(g => g.GridIndex == index));

        trade.Orders.Remove(order);
        int maxOrders = MaxOrderCount(node.TemplateId, ctx.Tables);
        if (!node.Disabled && !string.IsNullOrEmpty(trade.ContractId) && trade.Orders.Count < maxOrders && trade.PausedAt > 0)
        {
            trade.UpdateTs = now;
            trade.PausedAt = 0;
        }

        if (!InventoryPersistence.TryCommit(ctx.Interest, before, ctx.Tables))
        {
            await ctx.SendAsync(CmdId.ScFactoryTradeCashOrder, sequence, new ScFactoryTradeCashOrder { Success = false });
            return;
        }

        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, inventory.BuildSyncModifyPacket(
            stackables: depots, addedInsts: instances, bagGrids: grids, delBagGrids: removed));
        await PublishAsync(ctx, node);
        await ctx.SendAsync(CmdId.ScFactoryTradeCashOrder, sequence, new ScFactoryTradeCashOrder { Success = true });
        await events.EvaluateAndNotifyItemConditionsAsync(ctx);
        var tradeUpdate = ctx.Interest.Missions.EvaluateTradeCashOrderConditions(
            ctx.Tables.Missions, SessionContext.BuildRoleBaseInfo(ctx.Interest));
        if (tradeUpdate.HasAnyChange)
        {
            await events.DispatchMissionUpdateNotificationsAsync(ctx, tradeUpdate, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(ctx.Interest.Uid, ctx.Interest.Missions.ExportSave());
        }
    }

    internal static async Task HandleDeleteOrderAsync(SessionContext ctx, FactorySyncAndSimulationService factory,
        CsFactoryTradeDeleteOrder request)
    {
        var inventory = ctx.Interest.Inventory;
        var node = FindStation(inventory, ctx.Interest.CurrentScene, request.NodeId, ctx.Tables);
        if (node == null || request.Region != WireRegion || factory.HomeFactoryRegion == null ||
            factory.GetFactoryRegion(node.SceneName) != factory.HomeFactoryRegion)
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Unknown trading station.");
            return;
        }

        long now = Now;
        Advance(node, ctx.Tables, inventory, now);
        if (node.Trade is not { } trade || trade.Orders.RemoveAll(o => o.InstId == request.InstId) == 0)
        {
            await PublishAsync(ctx, node);
            return;
        }

        var before = DiagnosticJson.Clone(inventory.ExportSave());
        int maxOrders = MaxOrderCount(node.TemplateId, ctx.Tables);
        if (!node.Disabled && !string.IsNullOrEmpty(trade.ContractId) && trade.Orders.Count < maxOrders && trade.PausedAt > 0)
        {
            trade.UpdateTs = now;
            trade.PausedAt = 0;
        }
        if (!InventoryPersistence.TryCommit(ctx.Interest, before, ctx.Tables))
        {
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, "Trading order deletion could not be saved.");
            return;
        }
        await PublishAsync(ctx, node);
    }

    private static SavedFactoryNode? FindStation(InventoryManager inventory, string scene, uint nodeId, TableAssetsLoader tables) =>
        inventory.FactoryNodes.Find(n => n.NodeId == nodeId && n.SceneName == scene && IsStation(n.TemplateId, tables));

    private static long CurrentProgress(SavedTradeState trade, int maxOrders, long now)
    {
        if (trade.PausedAt > 0 || string.IsNullOrEmpty(trade.ContractId) || trade.Orders.Count >= maxOrders)
            return trade.Progress;
        return trade.Progress + Math.Max(0, now - trade.UpdateTs) * OrderSpeedPerSecond;
    }

    private static int CompletedOrderCount(SavedFactoryNode node, TableAssetsLoader tables, long now)
    {
        if (node.Disabled || node.Trade is not { PausedAt: 0 } trade || string.IsNullOrEmpty(trade.ContractId))
            return 0;
        int maxOrders = MaxOrderCount(node.TemplateId, tables);
        if (trade.Orders.Count >= maxOrders) return 0;
        long available = CurrentProgress(trade, maxOrders, now) / TotalOrderProgress;
        return (int)Math.Min(maxOrders - trade.Orders.Count, available);
    }

    internal static bool Advance(SavedFactoryNode node, TableAssetsLoader tables, InventoryManager inventory, long now)
    {
        int generated = CompletedOrderCount(node, tables, now);
        if (generated <= 0 || node.Trade is not { } trade ||
            !tables.Contracts.TryGetValue(trade.ContractId, out var contract) ||
            contract.OrderIdGroup.Count == 0)
            return false;

        int maxOrders = MaxOrderCount(node.TemplateId, tables);
        long progress = CurrentProgress(trade, maxOrders, now);
        for (int i = 0; i < generated; i++)
        {
            string orderId = PickOrder(contract, trade.Orders.Count + i);
            trade.Orders.Add(new SavedTradeOrder(inventory.AllocateTradeOrderInstId(), contract.ContractId, orderId));
        }

        long remainder = progress - generated * TotalOrderProgress;
        trade.UpdateTs = now;
        if (trade.Orders.Count >= maxOrders)
        {
            trade.Progress = 0;
            trade.PausedAt = now;
        }
        else
        {
            trade.Progress = Math.Max(0, remainder);
            trade.PausedAt = node.Disabled ? now : 0;
        }
        return true;
    }

    private static string PickOrder(ContractDef contract, int seed)
    {
        if (contract.OrderWeight.Count != contract.OrderIdGroup.Count || contract.OrderWeight.All(w => w <= 0))
            return contract.OrderIdGroup[Math.Abs(seed) % contract.OrderIdGroup.Count];
        int total = contract.OrderWeight.Sum();
        int roll = Math.Abs((int)((seed * 2654435761L) % total));
        int acc = 0;
        for (int i = 0; i < contract.OrderIdGroup.Count; i++)
        {
            acc += Math.Max(0, contract.OrderWeight[i]);
            if (roll < acc) return contract.OrderIdGroup[i];
        }
        return contract.OrderIdGroup[0];
    }
}
