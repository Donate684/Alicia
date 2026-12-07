using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class FactoryManufacturing
{
    internal const int WorkPerSecond = 1000;
    private const int MaxBatch = 99;
    private const string WireRegion = FactorySyncAndSimulationService.ClientBootstrapRegionName;
    private static long Now => DiagnosticExecution.UtcNow.ToUnixTimeSeconds();

    internal static bool IsStation(string template, TableAssetsLoader tables) =>
        tables.FactoryBuildings.GetValueOrDefault(template)?.Type == 13;

    internal static ScdFactoryManufactureMachine Project(SavedFactoryNode node, string wireRegion,
        double staffCostDelta = 0, int stationLevel = 1)
    {
        var batch = Advance(node.Manufacture, Now);
        return new()
        {
            Region = wireRegion,
            NodeId = node.NodeId,
            MachineId = node.TemplateId,
            BuildingLevel = stationLevel,
            UpdateTs = batch?.UpdatedAt ?? Now,
            Formula = batch?.Formula ?? string.Empty,
            LeastMulti = batch?.Remaining ?? 0,
            CurrentSaved = batch?.Ready ?? 0,
            CurrentProgress = batch?.Progress ?? 0,
            CurrentSpeed = WorkPerSecond,
            PauseTs = batch?.PausedAt ?? (node.Disabled ? Now : 0),
            CostDeltaScale = batch is { Remaining: > 0 } ? batch.CostDeltaScale : staffCostDelta,
            CurrentRoundCostDeltaScale = batch is { Remaining: > 0 } ? batch.CostDeltaScale : staffCostDelta
        };
    }

    internal static bool IsDue(InventoryManager inventory, long nowMs) =>
        inventory.FactoryNodes.Any(n => CompletedRounds(n.Manufacture, nowMs / 1000) > 0);

    internal static async Task UpdateAsync(SessionContext ctx)
    {
        var machines = new List<ScdFactoryManufactureMachine>();
        long now = Now;
        foreach (var node in ctx.Interest.Inventory.FactoryNodes)
        {
            var current = node.Manufacture;
            var advanced = Advance(current, now);
            if (ReferenceEquals(current, advanced)) continue;
            node.Manufacture = advanced;
            machines.Add(Project(node, WireRegion,
                FactoryStaffHandler.ManufactureCostDelta(ctx.Interest, node, ctx.Tables),
                FactoryTechnology.StationLevel(ctx.Interest.Inventory, ctx.Tables, node.TemplateId)));
        }
        if (machines.Count > 0)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyManufacture, new ScFactoryModifyManufacture { Machines = machines });
    }

    internal static void SetPaused(SavedFactoryNode node, bool paused)
    {
        long now = Now;
        if (Advance(node.Manufacture, now) is not { Remaining: > 0 } batch) return;
        node.Manufacture = (paused, batch.PausedAt) switch
        {
            (true, 0) => batch with { PausedAt = now },
            (false, > 0) => batch with { UpdatedAt = batch.UpdatedAt + Math.Max(0, now - batch.PausedAt), PausedAt = 0 },
            _ => batch
        };
    }

    internal static Task PublishAsync(SessionContext ctx, SavedFactoryNode node) =>
        ctx.NotifyAsync(CmdId.ScFactoryModifyManufacture,
            new ScFactoryModifyManufacture
            {
                Machines = [Project(node, WireRegion,
                    FactoryStaffHandler.ManufactureCostDelta(ctx.Interest, node, ctx.Tables),
                    FactoryTechnology.StationLevel(ctx.Interest.Inventory, ctx.Tables, node.TemplateId))]
            });

    internal static async Task HandleAsync(SessionContext ctx, FactorySyncAndSimulationService factory,
        CmdId command, CsFactoryManufactureRequest request, ulong sequence, ISessionEventDispatcher events)
    {
        var inventory = ctx.Interest.Inventory;
        var node = inventory.FactoryNodes.Find(n => n.NodeId == request.NodeId &&
            n.SceneName == ctx.Interest.CurrentScene && IsStation(n.TemplateId, ctx.Tables));
        if (node == null || request.Region != WireRegion || factory.HomeFactoryRegion == null ||
            factory.GetFactoryRegion(node.SceneName) != factory.HomeFactoryRegion)
        {
            await RejectAsync(ctx, "Unknown manufacturing station.");
            return;
        }

        bool start = command == CmdId.CsFactoryManufactureStart;
        bool settle = command == CmdId.CsFactoryManufactureSettle;
        var batch = Advance(node.Manufacture, Now);
        SavedManufactureBatch? next = null;
        if (start)
        {
            double costDelta = batch is { Remaining: > 0 } ? batch.CostDeltaScale
                : FactoryStaffHandler.ManufactureCostDelta(ctx.Interest, node, ctx.Tables);
            next = CreateBatch(ctx.Tables, request, node.Disabled, Now, costDelta,
                FactoryTechnology.StationLevel(inventory, ctx.Tables, node.TemplateId));
            if (next == null)
            {
                await RejectAsync(ctx, "Unavailable manufacturing recipe or quantity.");
                return;
            }
        }
        else if (settle && batch is { Remaining: > 0 })
            next = batch with { Ready = 0 };

        int collected = (batch?.Ready ?? 0) * (int)(batch?.Outcome.Count ?? 0);
        var returns = new List<(string Id, uint Count)>();
        if (collected > 0 && batch != null)
            returns.Add((batch.Outcome.Id, (uint)collected));
        if (!settle && batch != null)
            returns.AddRange(batch.Ingredients.Select(i => (i.Id, i.Count * (uint)batch.Remaining)));
        if (returns.GroupBy(i => i.Id).Any(g => inventory.GetTotalCount(g.Key) > long.MaxValue - g.Sum(i => (long)i.Count)))
        {
            await RejectAsync(ctx, "Not enough space for manufacturing items.");
            return;
        }

        var costs = next != null && start
            ? next.Ingredients.Select(i => (i.Id, Count: i.Count * (uint)next.Remaining)).ToArray()
            : [];
        if (costs.Any(i => inventory.GetTotalCount(i.Id) < i.Count - returns.Where(r => r.Id == i.Id).Sum(r => (long)r.Count)))
        {
            await RejectAsync(ctx, "Not enough materials for manufacturing.");
            return;
        }

        if (start || (batch != null && (!settle || collected > 0)))
        {
            var before = DiagnosticJson.Clone(inventory.ExportSave());
            var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
            var grids = new List<ScdItemGrid>();
            var removed = new List<int>();
            foreach (var item in returns.Where(i => i.Count > 0))
                inventory.GrantItem(item.Id, item.Count, ctx.Tables, depots, instances);
            inventory.ConsumeAcrossBagAndDepots(costs, depots, grids, removed);
            node.Manufacture = next;
            if (!InventoryPersistence.TryCommit(ctx.Interest, before, ctx.Tables))
            {
                await RejectAsync(ctx, "Manufacturing could not be saved.");
                return;
            }
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, inventory.BuildSyncModifyPacket(stackables: depots,
                addedInsts: instances, bagGrids: grids, delBagGrids: removed));
        }

        if (settle)
            await ctx.SendAsync(CmdId.ScFactoryManufactureSettle, sequence,
                new ScFactoryManufactureSettle { Region = WireRegion, NodeId = node.NodeId, SettleCount = collected });
        else
            await ctx.SendAsync(start ? CmdId.ScFactoryManufactureStart : CmdId.ScFactoryManufactureCancel, sequence,
                new ScFactoryManufactureBatchChange
                {
                    Region = WireRegion, NodeId = node.NodeId, OldFormula = batch?.Formula ?? string.Empty,
                    OldGot = collected, OldLeastMulti = batch?.Remaining ?? 0
                });
        await PublishAsync(ctx, node);
        if (collected > 0 || returns.Count > 0) await events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static SavedManufactureBatch? CreateBatch(TableAssetsLoader tables, CsFactoryManufactureRequest request,
        bool paused, long now, double costDelta, int stationLevel)
    {
        if (!tables.ManufactureCrafts.TryGetValue(request.FormulaId, out var formula) ||
            formula.UsableLevel > stationLevel || formula.RoundCount != 1 || formula.TotalProgress <= 0 ||
            formula.Outcome.Count == 0 || request.Count <= 0 ||
            (long)request.Count * formula.Outcome.Count > MaxBatch)
            return null;

        var ingredients = formula.Ingredients.GroupBy(i => i.Id)
            .Select(g => new SavedManualWorkItem(g.Key,
                checked((uint)g.Sum(i => Math.Ceiling(i.Count * (1 + costDelta)))))).ToList();
        if (ingredients.Count == 0 || ingredients.Any(i => i.Count == 0 || i.Count > uint.MaxValue / MaxBatch))
            return null;
        return new(request.FormulaId, request.Count, 0, now, 0, paused ? now : 0, formula.TotalProgress,
            ingredients, new SavedManualWorkItem(formula.Outcome.Id, formula.Outcome.Count)) { CostDeltaScale = costDelta };
    }

    private static int CompletedRounds(SavedManufactureBatch? batch, long now)
    {
        if (batch is not { Remaining: > 0, WorkPerRound: > 0 }) return 0;
        return (int)Math.Min(batch.Remaining, CurrentProgress(batch, now) / batch.WorkPerRound);
    }

    private static long CurrentProgress(SavedManufactureBatch batch, long now) =>
        batch.Progress + Math.Max(0, (batch.PausedAt == 0 ? now : batch.PausedAt) - batch.UpdatedAt) * WorkPerSecond;

    internal static SavedManufactureBatch? Advance(SavedManufactureBatch? batch, long now)
    {
        int completed = CompletedRounds(batch, now);
        if (completed == 0 || batch == null) return batch;
        int remaining = batch.Remaining - completed;
        return batch with
        {
            Remaining = remaining,
            Ready = batch.Ready + completed,
            UpdatedAt = batch.PausedAt == 0 ? now : batch.PausedAt,
            Progress = remaining == 0 ? 0 : CurrentProgress(batch, now) - completed * batch.WorkPerRound
        };
    }

    private static Task RejectAsync(SessionContext ctx, string message) =>
        ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, message);
}
