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
        var removed = new List<int>();
        var response = new ScFactoryOpRet { Index = req.Index, OpType = req.OpType };
        var delta = new ScFactoryModifyRegionNodes
        {
            Name = _sync.ToFactoryWireRegion(region),
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()
        };

        if (req.PlaceBoxConveyor is { } place)
        {
            var points = place.Points.Select(p => new FactoryCell(p.X, p.Y)).ToList();
            if ((place.SceneName.Length != 0 && place.SceneName != interest.CurrentScene) ||
                !tables.FactoryBelts.TryGetValue(place.TemplateId, out var definition) ||
                place.DirectionIn is < 0 or > 3 || place.DirectionOut is < 0 or > 3 || points.Count == 0 ||
                inventory.NextFactoryNodeId > (uint.MaxValue - 9) / 100)
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid conveyor path or template.");
                return;
            }
            var tile = tables.GetFactoryNodeDefinition(place.TemplateId).Building.Range!;
            var seen = new HashSet<FactoryCell>();
            bool Fits(FactoryCell p) => _sync.FactoryFootprintFits(interest, region, tile, new(p.X, p.Y), 0, null);
            if (!points.All(Fits) || !FactoryConveyor.IsOrthogonal(points) ||
                !FactoryConveyor.Cells(points).All(p => seen.Add(p) && Fits(p)) ||
                !inventory.ValidateAcrossBagAndDepots([(definition.BeltData.ItemId, (uint)seen.Count)]))
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid, occupied or unaffordable conveyor path.");
                return;
            }
            inventory.ConsumeAcrossBagAndDepots([(definition.BeltData.ItemId, (uint)seen.Count)], stackables, bag, removed);
            node = new()
            {
                NodeId = inventory.AllocateFactoryNodeId(),
                SceneName = interest.CurrentScene,
                TemplateId = place.TemplateId,
                NodeType = (int)FactoryNodeKind.BoxConveyor,
                GridX = points[0].X,
                GridY = points[0].Y,
                Belt = new()
                {
                    Points = points,
                    DirectionIn = place.DirectionIn,
                    DirectionOut = place.DirectionOut,
                    PaidUnits = seen.Count
                }
            };
            inventory.FactoryNodes.Add(node);
            delta.Nodes.Add(FactoryNodeBuilder.Build(node, tables, false));
            response.PlaceBoxConveyor = new() { NodeId = [node.NodeId] };
        }
        else
        {
            var cut = req.DismantleBoxConveyor!;
            var found = inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == cut.NodeId && n.SceneName == interest.CurrentScene);
            if (found?.Belt is not { } belt || belt.Cargo.Length > 0 || belt.PaidUnits <= 0 ||
                (cut.SceneName.Length != 0 && cut.SceneName != interest.CurrentScene) ||
                cut.From == null || cut.To == null ||
                !(Matches(cut.From, belt.Points[0]) && Matches(cut.To, belt.Points[^1]) ||
                  Matches(cut.To, belt.Points[0]) && Matches(cut.From, belt.Points[^1])))
            {
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Select the complete empty conveyor.");
                return;
            }
            node = found;
            inventory.FactoryNodes.Remove(node);
            inventory.GrantToBagOrDepot(tables.FactoryBelts[node.TemplateId].BeltData.ItemId, belt.PaidUnits,
                tables, stackables, added, bag);
            delta.RemoveNodes.Add(node.NodeId);
            response.DismantleBoxConveyor = new();
        }

        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before, nodeId: node.NodeId)) return;
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            InventoryManager.BuildSyncModifyPacket(stackables: stackables, addedInsts: added, bagGrids: bag, delBagGrids: removed));
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, delta);
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, response);

        static bool Matches(ScdFactoryVector2Int point, FactoryCell cell) => point.X == cell.X && point.Y == cell.Y;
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
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            InventoryManager.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed));
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = request.Index,
            OpType = request.OpType,
            MoveItemGridBoxToBag = request.MoveItemGridBoxToBag != null ? new() : null,
            MoveItemBagToGridBox = request.MoveItemBagToGridBox != null ? new() : null
        });
        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    public async Task HandleFactoryEnableAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var op = req.EnableNode!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == op.NodeId && n.SceneName == interest.CurrentScene &&
            (tables.FactoryMachines.ContainsKey(n.TemplateId) || tables.FactoryMiners.ContainsKey(n.TemplateId)));
        if (node == null)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Unknown production machine.");
            return;
        }
        if (node.Disabled == op.Enable)
        {
            node.Disabled = !op.Enable;
            if (!_sync.SaveFactoryRequest(interest, req, head))
            {
                node.Disabled = op.Enable;
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Machine setting could not be saved.");
                return;
            }
            var group = interest.Inventory.FactoryNodes.Where(n => _sync.GetFactoryRegion(n.SceneName) == region);
            var power = FactoryPowerGraph.Evaluate(group, interest.Inventory.FactoryConnections, tables);
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
            {
                Name = _sync.ToFactoryWireRegion(region),
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Nodes = [FactoryNodeBuilder.Build(node, tables, power.PoweredNodes.Contains(node.NodeId))]
            });
            await _sync.SyncFactoryPowerAsync(ctx, region);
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
        if (node == null || old == null || old.Cargo.Length == 0 || (!op.All && op.Index != 0) ||
            !interest.Inventory.TryCollectBeltItem(old.Cargo, tables, changed))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No transferable belt item or bag capacity.");
            return;
        }
        node.Belt = old.Copy();
        node.Belt.Cargo = "";
        node.Belt.RemainingFrames = 0;
        node.Belt.LastPopTms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            node.Belt = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Belt pickup could not be saved.");
            return;
        }
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, InventoryManager.BuildSyncModifyPacket(bagGrids: changed));
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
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
            !original.TryGetValue(move.ItemId, out int count))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid cache transfer.");
            return;
        }
        var oldFrom = from.Machine;
        var oldTo = to.Machine;
        var nextFrom = oldFrom.Copy();
        var nextTo = from == to ? nextFrom : oldTo?.Copy() ?? new();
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
            !tables.Items.TryGetValue(op.ItemId, out var item) || item.DepotType != ItemDepotType.Factory ||
            interest.Inventory.FactoryItems.GetValueOrDefault(op.ItemId) > long.MaxValue - count)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Empty cache or invalid factory depot item.");
            return;
        }
        var before = interest.ExportInventorySave();
        var old = node.Machine;
        node.Machine = old.Copy();
        node.Machine.Buffers[position].Remove(op.ItemId);
        var (_, total) = interest.Inventory.AddStackable(ItemDepotType.Factory, op.ItemId, count);
        if (!_sync.SaveFactoryRequest(interest, request, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, request, "Cache to depot transfer could not be saved.");
            return;
        }
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            InventoryManager.BuildSyncModifyPacket(stackables: new() { [ItemDepotType.Factory] = new() { [op.ItemId] = total } }));
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType, MoveItemCacheToDepot = new() });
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
        if (!next.Buffers.TryGetValue(position, out var buffer)) next.Buffers[position] = buffer = [];
        var changed = new List<ScdItemGrid>();
        var removed = new List<int>();
        if (!interest.Inventory.TryTransferMachineBuffer(req, buffer, tables, changed, removed))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Empty source or unavailable buffer space.");
            return;
        }
        node.Machine = next;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            node.Machine = old;
            interest.Inventory.LoadFromSave(before, tables);
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Machine transfer could not be saved.");
            return;
        }
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            InventoryManager.BuildSyncModifyPacket(bagGrids: changed, delBagGrids: removed));
        await _sync.SyncFactoryPowerAsync(ctx, region);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            OpType = req.OpType,
            MoveItemBagToCache = insert ? new() : null,
            MoveItemCacheToBag = insert ? null : new()
        });
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    public async Task HandleFactoryAddConnectionAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string regionName)
    {
        var interest = ctx.Interest;
        var ac = req.AddConnection!;
        string sceneName = string.IsNullOrEmpty(ac.SceneName) ? interest.CurrentScene : ac.SceneName;
        var nodes = interest.Inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        if (ac.Type != 0 || sceneName != interest.CurrentScene || ac.Ports.Count != 2 || ac.Ports[0].Id == ac.Ports[1].Id ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[0].Id, nodes, out var first) ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[1].Id, nodes, out var second) ||
            first.Belt != null || second.Belt != null || first.NodeId == second.NodeId || first.SceneName != sceneName || second.SceneName != sceneName ||
            _sync.GetFactoryRegion(sceneName) != regionName)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid power-link endpoints or scene.");
            return;
        }
        var duplicate = interest.Inventory.FactoryConnections.FirstOrDefault(c => c.SceneName == sceneName &&
            c.Type == ac.Type && c.Ports.Count == 2 &&
            FactoryPowerGraph.TryResolveNode(c.Ports[0].Id, nodes, out var a) &&
            FactoryPowerGraph.TryResolveNode(c.Ports[1].Id, nodes, out var b) &&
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
            Level = 1,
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
            Level = 1,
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
    }
}
