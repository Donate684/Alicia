using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Handles factory belts, power-link connections, GridBox storage transfers,
/// machine buffer transfers, cache-to-depot transfers, and node enable/disable toggles.
/// </summary>
public sealed class FactoryLogisticsHandler(
    IServerTransport transport,
    FactorySyncAndSimulationService sync,
    ISessionEventDispatcher events)
{
    private readonly IServerTransport _transport = transport;
    private readonly FactorySyncAndSimulationService _sync = sync;
    private readonly ISessionEventDispatcher _events = events;

    public async Task HandleHubOutputSelectionAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var selection = req.SetSelectTarget!;
        var hub = interest.Inventory.FactoryNodes.FirstOrDefault(node => node.NodeId == selection.ComponentId / 100 &&
            node.SceneName == interest.CurrentScene &&
            ((node.RepairId.Length > 0 && tables.FactoryHubs.ContainsKey(node.TemplateId)) ||
             tables.GetFactoryNodeDefinition(node.TemplateId).Kind == FactoryNodeKind.BusUnloader));
        if (hub is null || (selection.ItemId.Length > 0 &&
            (!tables.Items.TryGetValue(selection.ItemId, out var item) || item.DepotType != ItemDepotType.Factory)))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid PAC output or warehouse item.");
            return;
        }

        var wire = FactoryNodeBuilder.Build(hub, tables, false);
        int basePos = tables.GetFactoryNodeDefinition(hub.TemplateId).Kind == FactoryNodeKind.BusUnloader
            ? 15
            : FactoryNodeBuilder.FirstHubSelectorPosition;
        int port = wire.ComponentPos.FirstOrDefault(entry => entry.Value == selection.ComponentId).Key - basePos;
        if (port < 0 || port >= tables.FactoryBuildings[hub.TemplateId].OutputPorts.Count)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Unknown PAC output component.");
            return;
        }

        var previous = hub.HubOutputItems;
        var outputs = previous is null ? new Dictionary<int, string>() : new(previous);
        if (selection.ItemId.Length == 0) outputs.Remove(port); else outputs[port] = selection.ItemId;
        hub.HubOutputItems = outputs.Count == 0 ? null : outputs;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            hub.HubOutputItems = previous;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "PAC output could not be saved.");
            return;
        }

        var component = wire.Components.Single(component => component.ComponentId == selection.ComponentId);
        component.Selector!.SelectedItemId = selection.ItemId;
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionComponents, new ScFactoryModifyRegionComponents
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(region),
            Components = [component]
        });
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            { Index = req.Index, OpType = req.OpType, SetSelectTarget = new() });
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    public async Task HandleFactoryBeltAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var inventory = interest.Inventory;
        SavedFactoryNode node;
        var before = inventory.ExportSave();
        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        var response = new ScFactoryOpRet { Index = req.Index, OpType = req.OpType };
        var delta = new ScFactoryModifyRegionNodes
        {
            Name = _sync.ToFactoryWireRegion(region),
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()
        };

        if (req.PlaceBoxConveyor is { } place)
        {
            if (!FactoryTechnology.CanPlaceConveyors(inventory))
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Research Basic Conveyor Technology before placing conveyors.");
                return;
            }
            var points = place.Points.Select(p => new FactoryCell(p.X, p.Y)).ToList();
            if ((place.SceneName.Length != 0 && place.SceneName != interest.CurrentScene) ||
                !tables.FactoryBelts.ContainsKey(place.TemplateId) ||
                place.DirectionIn is < 0 or > 3 || place.DirectionOut is < 0 or > 3 || points.Count == 0 ||
                inventory.NextFactoryNodeId > (uint.MaxValue - 9) / 100)
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid conveyor path or template.");
                return;
            }
            var tile = tables.GetFactoryNodeDefinition(place.TemplateId).Building.Range!;
            var previous = points.Count > 1 ? inventory.FactoryNodes.FirstOrDefault(candidate =>
                candidate.SceneName == interest.CurrentScene && candidate.TemplateId == place.TemplateId &&
                candidate.Belt is { Points.Count: > 0 } belt && belt.Points[^1] == points[0]) : null;
            var previousBelt = previous?.Belt;
            // Only the shared endpoint can overlap. Revisiting any earlier cell would fold the belt onto itself.
            var seen = previousBelt == null ? [] : FactoryConveyor.Cells(previousBelt.Points).ToHashSet();
            seen.Remove(points[0]);
            bool Fits(FactoryCell p) => _sync.FactoryFootprintFits(interest, region, tile, new(p.X, p.Y), 0, previous);
            if (!points.All(Fits) || !FactoryConveyor.IsOrthogonal(points) ||
                !FactoryConveyor.Cells(points).All(p => seen.Add(p) && Fits(p)))
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid or occupied conveyor path.");
                return;
            }

            var extendedBelt = previousBelt?.Copy() ?? new SavedFactoryBelt { DirectionIn = place.DirectionIn };
            extendedBelt.Points = previousBelt == null ? points : [.. previousBelt.Points, .. points.Skip(1)];
            extendedBelt.DirectionOut = place.DirectionOut;
            node = new()
            {
                NodeId = inventory.AllocateFactoryNodeId(),
                SceneName = interest.CurrentScene,
                TemplateId = place.TemplateId,
                NodeType = (int)FactoryNodeKind.BoxConveyor,
                GridX = extendedBelt.Points[0].X,
                GridY = extendedBelt.Points[0].Y,
                Belt = extendedBelt
            };
            if (previous != null)
            {
                if (extendedBelt.CargoCount > 0)
                {
                    long extraFrames = FactoryConveyor.TravelFrames(node, tables) - FactoryConveyor.TravelFrames(previous, tables);
                    extendedBelt.RemainingFrames += extraFrames;
                    if (extendedBelt.FollowingCargo is { } following)
                        for (int i = 0; i < following.Count; i++)
                            following[i] = following[i] with { RemainingFrames = following[i].RemainingFrames + extraFrames };
                }
                inventory.FactoryNodes.Remove(previous);
                delta.RemoveNodes.Add(previous.NodeId);
            }
            inventory.FactoryNodes.Add(node);
            delta.Nodes.Add(FactoryNodeBuilder.Build(node, tables, false));
            response.PlaceBoxConveyor = new() { NodeId = [node.NodeId] };
        }
        else
        {
            var cut = req.DismantleBoxConveyor;
            uint nodeId = cut?.NodeId ?? req.Dismantle!.NodeId;
            string scene = cut?.SceneName ?? req.Dismantle!.SceneName;
            var found = inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == nodeId && n.SceneName == interest.CurrentScene);
            if (found?.Belt is not { Points.Count: > 0 } belt || (scene.Length != 0 && scene != interest.CurrentScene))
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Unknown conveyor in the current scene.");
                return;
            }
            var cells = FactoryConveyor.Cells(belt.Points).ToArray();
            int start = cut == null ? 0 : Array.FindIndex(cells, cell => Matches(cut.From, cell));
            int end = cut == null ? cells.Length - 1 : Array.FindIndex(cells, cell => Matches(cut.To, cell));
            if (start == -1 || end == -1)
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Conveyor cut must use cells on the selected conveyor.");
                return;
            }
            if (start > end) (start, end) = (end, start);
            int remainingRuns = (start > 0 ? 1 : 0) + (end < cells.Length - 1 ? 1 : 0);
            if (remainingRuns > 0 && (ulong)inventory.NextFactoryNodeId + (uint)remainingRuns - 1 > (uint.MaxValue - 9) / 100)
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No room for remaining conveyor nodes.");
                return;
            }

            node = found;
            inventory.FactoryNodes.Remove(node);
            if (start > 0) AddRemainingRun(0, start - 1);
            if (end < cells.Length - 1) AddRemainingRun(end + 1, cells.Length - 1);

            int refund = PaidThrough(end + 1) - PaidThrough(start);
            if (refund > 0)
                inventory.GrantToBagOrDepot(tables.FactoryBelts[node.TemplateId].BeltData.ItemId, refund,
                    tables, stackables, added, bag);
            foreach (var cargo in Enumerable.Range(0, belt.CargoCount).Select(belt.CargoAt).GroupBy(item => item.Id))
                inventory.GrantToBagOrDepot(cargo.Key, cargo.Count(), tables, stackables, added, bag);
            delta.RemoveNodes.Add(node.NodeId);
            if (cut == null) response.Dismantle = new(); else response.DismantleBoxConveyor = new();

            int PaidThrough(int cellCount) => (int)((long)belt.PaidUnits * cellCount / cells.Length);

            void AddRemainingRun(int first, int last)
            {
                var points = new List<FactoryCell> { cells[first] };
                for (int index = first + 1; index < last; index++)
                    if (Direction(cells[index - 1], cells[index]) != Direction(cells[index], cells[index + 1]))
                        points.Add(cells[index]);
                if (last > first) points.Add(cells[last]);
                int paidUnits = PaidThrough(last + 1) - PaidThrough(first);
                int incoming = first == 0 ? (belt.DirectionIn + (belt.PaidUnits > 0 ? 2 : 0)) % 4 :
                    Direction(cells[first - 1], cells[first]);
                var remaining = new SavedFactoryNode
                {
                    NodeId = inventory.AllocateFactoryNodeId(), SceneName = node.SceneName, TemplateId = node.TemplateId,
                    NodeType = node.NodeType, GridX = cells[first].X, GridY = cells[first].Y,
                    Belt = new()
                    {
                        Points = points, PaidUnits = paidUnits,
                        DirectionIn = (incoming + (paidUnits > 0 ? 2 : 0)) % 4,
                        DirectionOut = last == cells.Length - 1 ? belt.DirectionOut : Direction(cells[last], cells[last + 1])
                    }
                };
                inventory.FactoryNodes.Add(remaining);
                delta.Nodes.Add(FactoryNodeBuilder.Build(remaining, tables, false));
            }
        }

        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before, nodeId: node.NodeId)) return;
        if (stackables.Count > 0 || added.Count > 0 || bag.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                inventory.BuildSyncModifyPacket(stackables: stackables, addedInsts: added, bagGrids: bag));
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, delta);
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, response);
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);

        static bool Matches(ScdFactoryVector2Int? point, FactoryCell cell) => point != null && point.X == cell.X && point.Y == cell.Y;
        static int Direction(FactoryCell from, FactoryCell to) =>
            to.X > from.X ? 1 : to.X < from.X ? 3 : to.Y > from.Y ? 0 : 2;
    }

    public async Task HandleFactoryStorageTransferAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        if (request.OpType != (request.MoveItemGridBoxToBag != null ? 34 : 33))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Storage operation does not match its payload.");
            return;
        }
        uint component = request.MoveItemGridBoxToBag?.ComponentId ?? request.MoveItemBagToGridBox!.ComponentId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.SceneName == interest.CurrentScene &&
            _sync.GetFactoryRegion(n.SceneName) == region && tables.FactoryStoragers.ContainsKey(n.TemplateId) &&
            FactoryNodeBuilder.Build(n, tables, false).Components.Any(c => c.ComponentId == component && c.GridBox != null));
        if (node == null)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Unknown storage component.");
            return;
        }
        var before = interest.ExportInventorySave();
        // ExportSave shares node objects. Copy cells before a transfer so rollback retains their original counts.
        var originalCells = node.GridBoxItems;
        node.GridBoxItems = originalCells?.Select(i => new SavedFactoryStorageItem { ItemId = i.ItemId, Count = i.Count }).ToList();
        var changed = new List<ScdItemGrid>();
        var removed = new List<int>();
        bool success = request.MoveItemGridBoxToBag is { } toBag
            ? interest.Inventory.TryMoveStorageToBag(node, toBag.GridBoxIndex, toBag.BagGridIndex, tables, changed)
            : interest.Inventory.TryMoveBagToStorage(node, request.MoveItemBagToGridBox!.BagGridIndex,
                request.MoveItemBagToGridBox.GridBoxIndex, tables, changed, removed);
        if (!success)
        {
            node.GridBoxItems = originalCells;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Unknown storage component, empty source or unavailable destination slot.");
            return;
        }
        if (!_sync.SaveFactoryRequest(interest, request, head))
        {
            node.GridBoxItems = originalCells;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Storage transfer could not be saved.");
            return;
        }
        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed),
            new ScFactoryOpRet
            {
                Index = request.Index,
                OpType = request.OpType,
                MoveItemGridBoxToBag = request.MoveItemGridBoxToBag != null ? new() : null,
                MoveItemBagToGridBox = request.MoveItemBagToGridBox != null ? new() : null
            });
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    public async Task HandleStashSendAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        uint component = request.CacheTransportTransfer!.ComponentId;
        var nodes = interest.Inventory.FactoryNodes.Where(n => _sync.GetFactoryRegion(n.SceneName) == region).ToList();
        var node = nodes.FirstOrDefault(n => n.SceneName == interest.CurrentScene && tables.FactoryStoragers.ContainsKey(n.TemplateId) &&
            FactoryNodeBuilder.Build(n, tables, false).ComponentPos.GetValueOrDefault(26) == component);
        if (node == null || node.Disabled || node.StashCooldownFrames > 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Protocol Stash is unavailable or cooling down.");
            return;
        }

        var (power, stored) = _sync.GetGridSupply(interest, region);
        if (!power.PoweredNodes.Contains(node.NodeId) || !FactoryPowerReserve.CanRun(stored, power))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Protocol Stash needs power to send items.");
            return;
        }

        var storage = tables.FactoryStoragers[node.TemplateId];
        var originalCells = node.GridBoxItems;
        var remaining = originalCells?.Select(cell => new SavedFactoryStorageItem { ItemId = cell.ItemId, Count = cell.Count }).ToList() ?? [];
        var depot = interest.Inventory.FactoryItems;
        var depotChanges = new Dictionary<string, long>(depot.Comparer);
        foreach (var cell in remaining.Take(storage.Capacity))
        {
            if (cell.Count <= 0 || !tables.FactoryItemStorage.ContainsKey(cell.ItemId)) continue;
            long total = depotChanges.GetValueOrDefault(cell.ItemId, depot.GetValueOrDefault(cell.ItemId));
            int amount = (int)Math.Min(cell.Count, InventoryManager.FactoryDepotRoom(tables, cell.ItemId, total));
            if (amount <= 0) continue;
            depotChanges[cell.ItemId] = total + amount;
            cell.Count -= amount;
            if (cell.Count == 0) cell.ItemId = string.Empty;
        }
        if (depotChanges.Count == 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "No stash items can be sent to the factory depot.");
            return;
        }

        var before = interest.ExportInventorySave();
        long previousCooldown = node.StashCooldownFrames;
        node.GridBoxItems = remaining;
        node.StashCooldownFrames = storage.TransferCd;
        foreach (var (item, total) in depotChanges) depot[item] = total;
        if (!_sync.SaveFactoryRequest(interest, request, head))
        {
            node.GridBoxItems = originalCells;
            node.StashCooldownFrames = previousCooldown;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Protocol Stash transfer could not be saved.");
            return;
        }
        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(stackables: new() { [ItemDepotType.Factory] = depotChanges }),
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, CacheTransportTransfer = new() });
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    public async Task HandleFactoryEnableAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var op = req.EnableNode!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == op.NodeId && n.SceneName == interest.CurrentScene &&
            (tables.FactoryMachines.ContainsKey(n.TemplateId) || tables.FactoryMiners.ContainsKey(n.TemplateId) ||
                FactoryManufacturing.IsStation(n.TemplateId, tables) || FactoryTrading.IsStation(n.TemplateId, tables)));
        if (node == null)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Unknown production machine.");
            return;
        }
        if (node.Disabled == op.Enable)
        {
            var previousBatch = node.Manufacture;
            node.Disabled = !op.Enable;
            FactoryManufacturing.SetPaused(node, node.Disabled);
            FactoryTrading.SetPaused(node, node.Disabled, tables);
            if (!_sync.SaveFactoryRequest(interest, req, head))
            {
                node.Disabled = op.Enable;
                node.Manufacture = previousBatch;
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Machine setting could not be saved.");
                return;
            }
            var power = FactoryPowerGraph.EvaluateRegion(interest.Inventory, tables, region);
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
            {
                Name = _sync.ToFactoryWireRegion(region),
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Nodes = [FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId))]
            });
            await _sync.SyncFactoryPowerAsync(ctx, region);
            if (FactoryManufacturing.IsStation(node.TemplateId, tables))
                await FactoryManufacturing.PublishAsync(ctx, node);
            if (FactoryTrading.IsStation(node.TemplateId, tables))
                await FactoryTrading.PublishAsync(ctx, node);
        }
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, EnableNode = new() });
    }

    public async Task HandleFactoryBeltPickupAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var op = req.MoveItemConveyorToBag!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.Belt != null && n.SceneName == interest.CurrentScene &&
            (ulong)n.NodeId * 100 + 1 == op.ComponentId);
        var old = node?.Belt;
        var changed = new List<ScdItemGrid>();
        var before = interest.ExportInventorySave();
        int index = op.All ? 0 : op.Index;
        if (node == null || old == null || index < 0 || index >= old.CargoCount)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No transferable belt item or bag capacity.");
            return;
        }
        var updated = old.Copy();
        while (index < updated.CargoCount && interest.Inventory.TryCollectBeltItem(updated.CargoAt(index).Id, tables, changed))
        {
            updated.RemoveCargoAt(index);
            if (!op.All) break;
        }
        if (updated.CargoCount == old.CargoCount)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No transferable belt item or bag capacity.");
            return;
        }
        updated.LastPopTms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        node.Belt = updated;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            node.Belt = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Belt pickup could not be saved.");
            return;
        }
        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(bagGrids: changed),
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, MoveItemConveyorToBag = new() });
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public async Task HandleFactoryCacheTransferAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var move = req.MoveItemCacheToCache!;
        var (from, source) = _sync.FindMachineBuffer(interest, move.FromComponentId);
        var (to, target) = _sync.FindMachineBuffer(interest, move.ToComponentId);
        if (from?.Machine == null || to == null || move.FromComponentId == move.ToComponentId ||
            target is < 41 or > 44 || !from.Machine.Buffers.TryGetValue(source, out var original) ||
            (tables.FactoryPowerStations.ContainsKey(to.TemplateId) && !FactoryBurnPower.IsFuel(move.ItemId, tables)) ||
            !original.TryGetValue(move.ItemId, out int count))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid cache transfer.");
            return;
        }
        var oldFrom = from.Machine;
        var oldTo = to.Machine;
        var nextFrom = oldFrom.Copy();
        var nextTo = from == to ? nextFrom : oldTo?.Copy() ?? new();
        FactoryProduction.CancelCycleWithoutInputs(nextTo, to.TemplateId, tables);
        if (!nextTo.Buffers.TryGetValue(target, out var destination)) nextTo.Buffers[target] = destination = [];
        int amount = Math.Min(count, FactoryProduction.Room(destination, move.ItemId, tables));
        if (amount <= 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No capacity in destination buffer.");
            return;
        }
        if (amount == count) nextFrom.Buffers[source].Remove(move.ItemId);
        else nextFrom.Buffers[source][move.ItemId] -= amount;
        destination[move.ItemId] = destination.GetValueOrDefault(move.ItemId) + amount;
        if (source is >= 41 and <= 44)
            FactoryProduction.CancelCycleWithoutInputs(nextFrom, from.TemplateId, tables);
        from.Machine = nextFrom;
        to.Machine = nextTo;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            from.Machine = oldFrom;
            to.Machine = oldTo;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Cache transfer could not be saved.");
            return;
        }
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = req.Index, OpType = req.OpType, MoveItemCacheToCache = new() });
    }

    public async Task HandleFactoryCacheToDepotAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var op = request.MoveItemCacheToDepot!;
        var (node, position) = _sync.FindMachineBuffer(interest, op.ComponentId);
        if (node?.Machine == null || position is < 41 or > 54 ||
            !node.Machine.Buffers.TryGetValue(position, out var buffer) ||
            !buffer.TryGetValue(op.ItemId, out int count) || count <= 0 ||
            !tables.Items.TryGetValue(op.ItemId, out var item) || item.DepotType != ItemDepotType.Factory)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Empty cache or invalid factory depot item.");
            return;
        }
        var amount = (int)Math.Min(count, InventoryManager.FactoryDepotRoom(tables, op.ItemId,
            interest.Inventory.FactoryItems.GetValueOrDefault(op.ItemId)));
        if (amount == 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Factory depot is full for this item.");
            return;
        }
        var before = interest.ExportInventorySave();
        var old = node.Machine;
        node.Machine = old.Copy();
        if (amount == count) node.Machine.Buffers[position].Remove(op.ItemId);
        else node.Machine.Buffers[position][op.ItemId] = count - amount;
        if (position <= 44)
            FactoryProduction.CancelCycleWithoutInputs(node.Machine, node.TemplateId, tables);
        var (_, total) = interest.Inventory.AddStackable(ItemDepotType.Factory, op.ItemId, amount);
        if (!_sync.SaveFactoryRequest(interest, request, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Cache to depot transfer could not be saved.");
            return;
        }
        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(stackables: new() { [ItemDepotType.Factory] = new() { [op.ItemId] = total } }),
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, MoveItemCacheToDepot = new() });
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public async Task HandleMiningWirelessModeAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string region)
    {
        var move = request.CacheTransportEnable!;
        var (node, position) = _sync.FindMachineBuffer(ctx.Interest, move.ComponentId);
        if (node == null || position != 26 || FactoryMiningTransport.Cooldown(node, ctx.Tables) == 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "This component does not support miner wireless mode.");
            return;
        }

        var previous = node.Machine;
        var next = previous?.Copy() ?? new();
        if (next.WirelessEnabled != move.Enable) next.WirelessFrames = 0;
        next.WirelessEnabled = move.Enable;
        node.Machine = next;
        if (!_sync.SaveFactoryRequest(ctx.Interest, request, head))
        {
            node.Machine = previous;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Wireless mode could not be saved.");
            return;
        }
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, CacheTransportEnable = new() });
    }

    public async Task HandleFactoryDepotToCacheAsync(SessionContext ctx, CsHead head, CsFactoryOp request, string region)
    {
        var interest = ctx.Interest;
        var tables = ctx.Tables;
        var move = request.MoveItemDepotToCache!;
        var (node, position) = _sync.FindMachineBuffer(interest, move.ComponentId);
        long depotCount = interest.Inventory.FactoryItems.GetValueOrDefault(move.ItemId);
        if (node == null || position is < 41 or > 44 || depotCount <= 0 ||
            (tables.FactoryPowerStations.ContainsKey(node.TemplateId) && !FactoryBurnPower.IsFuel(move.ItemId, tables)) ||
            !tables.Items.TryGetValue(move.ItemId, out var item) || item.DepotType != ItemDepotType.Factory)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Invalid input cache or empty factory depot.");
            return;
        }

        var old = node.Machine;
        var next = old?.Copy() ?? new();
        if (!next.Buffers.TryGetValue(position, out var buffer)) next.Buffers[position] = buffer = [];
        int amount = (int)Math.Min(depotCount, FactoryProduction.Room(buffer, move.ItemId, tables));
        if (amount <= 0)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "No capacity in destination buffer.");
            return;
        }

        FactoryProduction.CancelCycleWithoutInputs(next, node.TemplateId, tables);
        buffer[move.ItemId] = buffer.GetValueOrDefault(move.ItemId) + amount;
        node.Machine = next;
        var (_, remaining) = interest.Inventory.AddStackable(ItemDepotType.Factory, move.ItemId, -amount);
        if (!_sync.SaveFactoryRequest(interest, request, head))
        {
            node.Machine = old;
            interest.Inventory.FactoryItems[move.ItemId] = depotCount;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Depot to cache transfer could not be saved.");
            return;
        }

        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(stackables: new() { [ItemDepotType.Factory] = new() { [move.ItemId] = remaining } }),
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, MoveItemDepotToCache = new() });
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public async Task HandleFactoryMachineTransferAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        uint component = req.MoveItemBagToCache?.ComponentId ?? req.MoveItemCacheToBag!.ComponentId;
        var (node, position) = _sync.FindMachineBuffer(interest, component);
        bool insert = req.MoveItemBagToCache != null;
        if (node == null || position is < 41 or > 54 || (insert && position >= 51))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid machine buffer.");
            return;
        }
        var before = interest.ExportInventorySave();
        var old = node.Machine;
        var next = old?.Copy() ?? new();
        if (insert)
            FactoryProduction.CancelCycleWithoutInputs(next, node.TemplateId, tables);
        if (!next.Buffers.TryGetValue(position, out var buffer)) next.Buffers[position] = buffer = [];
        var changed = new List<ScdItemGrid>();
        var removed = new List<int>();
        if (!interest.Inventory.TryTransferMachineBuffer(req, buffer, tables, changed, removed,
            fuelOnly: tables.FactoryPowerStations.ContainsKey(node.TemplateId)))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Empty source or unavailable buffer space.");
            return;
        }
        if (!insert && position <= 44)
            FactoryProduction.CancelCycleWithoutInputs(next, node.TemplateId, tables);
        node.Machine = next;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Machine transfer could not be saved.");
            return;
        }
        await PublishInventoryTransferAsync(ctx, region, head.UpSeqId,
            interest.Inventory.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed),
            new ScFactoryOpRet
            {
                Index = req.Index,
                OpType = req.OpType,
                MoveItemBagToCache = insert ? new() : null,
                MoveItemCacheToBag = insert ? null : new()
            });
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private async Task PublishInventoryTransferAsync(SessionContext ctx, string region, ulong sequence,
        ScItemBagSyncModify inventory, ScFactoryOpRet reply)
    {
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, inventory);
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, sequence, reply);
    }

    public async Task HandleFactoryAddConnectionAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string regionName)
    {
        var interest = ctx.Interest;
        var ac = req.AddConnection!;
        string sceneName = string.IsNullOrEmpty(ac.SceneName) ? interest.CurrentScene : ac.SceneName;
        var nodes = interest.Inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        if (ac.Type != 0 || sceneName != interest.CurrentScene || ac.Ports.Count != 2 || ac.Ports[0].Id == ac.Ports[1].Id ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[0].Id, nodes, _transport.Tables, sceneName, out var first) ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[1].Id, nodes, _transport.Tables, sceneName, out var second) ||
            first.Belt != null || second.Belt != null || first.NodeId == second.NodeId || first.SceneName != sceneName || second.SceneName != sceneName ||
            _sync.GetFactoryRegion(sceneName) != regionName)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid power-link endpoints or scene.");
            return;
        }
        var duplicate = interest.Inventory.FactoryConnections.FirstOrDefault(c => c.SceneName == sceneName &&
            c.Type == ac.Type && c.Ports.Count == 2 &&
            FactoryPowerGraph.TryResolveNode(c.Ports[0].Id, nodes, _transport.Tables, sceneName, out var a) &&
            FactoryPowerGraph.TryResolveNode(c.Ports[1].Id, nodes, _transport.Tables, sceneName, out var b) &&
            ((a == first && b == second) || (a == second && b == first)));
        if (duplicate != null)
        {
            await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index,
                OpType = req.OpType,
                AddConnection = new() { Index = duplicate.Index }
            });
            return;
        }
        var before = interest.ExportInventorySave();
        ulong connIndex = interest.Inventory.AllocateFactoryConnectionIndex();
        var saved = new SavedFactoryConnection
        {
            Index = connIndex,
            SceneName = sceneName,
            Type = ac.Type,
            Ports = [.. ac.Ports.Select(pt => new SavedFactoryConnectionPort { Type = pt.Type, Id = pt.Id })]
        };
        interest.Inventory.FactoryConnections.Add(saved);
        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before, connectionIndex: connIndex)) return;

        ctx.Log("INFO", "Factory",
            $"Added connection idx={connIndex} type={ac.Type} ports=[{string.Join(",", ac.Ports.Select(p => $"{p.Type}:{p.Id}"))}]");

        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionScene, new ScFactoryModifyRegionScene
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(regionName),
            SceneName = sceneName,
            Level = FactoryTechnology.RegionLevel(interest.Inventory, _transport.Tables, sceneName),
            Connections = [FactorySyncAndSimulationService.BuildSyncConnection(saved)]
        });
        await _sync.SyncFactoryPowerAsync(ctx, regionName);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            AddConnection = new ScdFactoryOpRetAddConnection { Index = connIndex }
        });
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    public async Task HandleFactoryDelConnectionAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string regionName)
    {
        var interest = ctx.Interest;
        var dc = req.DelConnection!;
        string sceneName = string.IsNullOrEmpty(dc.SceneName) ? interest.CurrentScene : dc.SceneName;
        if (sceneName != interest.CurrentScene || !interest.Inventory.FactoryConnections.Any(c => c.Index == dc.Index && c.SceneName == sceneName &&
            _sync.GetFactoryRegion(c.SceneName) == regionName))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Connection not found in this scene.");
            return;
        }
        var before = interest.ExportInventorySave();
        interest.Inventory.FactoryConnections.RemoveAll(c => c.Index == dc.Index && c.SceneName == sceneName);
        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before)) return;

        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionScene, new ScFactoryModifyRegionScene
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(regionName),
            SceneName = sceneName,
            Level = FactoryTechnology.RegionLevel(interest.Inventory, _transport.Tables, sceneName),
            RemoveConnections = [dc.Index]
        });
        await _sync.SyncFactoryPowerAsync(ctx, regionName);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            DelConnection = new ScdFactoryOpRetDelConnection()
        });
        await _sync.SyncReceiverCircuitsAsync(ctx);
    }
}
