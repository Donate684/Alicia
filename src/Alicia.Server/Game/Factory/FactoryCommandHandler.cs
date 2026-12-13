using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Routes CsFactoryOp requests (with session receipt deduplication) and executes
/// factory building placement, movement, and dismantling.
/// </summary>
public sealed class FactoryCommandHandler(
    IServerTransport transport,
    FactorySyncAndSimulationService sync,
    FactoryLogisticsHandler logistics)
{
    private readonly IServerTransport _transport = transport;
    private readonly FactorySyncAndSimulationService _sync = sync;
    private readonly FactoryLogisticsHandler _logistics = logistics;

    public async Task HandleFactoryOpAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(bodyBuf));
        string? resolvedRegion = _sync.GetFactoryRegion(interest.CurrentScene);
        string regionName = string.IsNullOrEmpty(req.Name) ? resolvedRegion ?? string.Empty :
            req.Name == FactorySyncAndSimulationService.ClientBootstrapRegionName ? resolvedRegion ?? string.Empty : req.Name;
        if (resolvedRegion == null || regionName != resolvedRegion)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "No matching factory region for the current scene.");
            return;
        }

        int arms = new object?[] { req.EnableNode, req.SetSelectTarget, req.MoveItemConveyorToBag, req.PlaceBoxConveyor, req.DismantleBoxConveyor, req.MoveItemCacheToCache, req.MoveItemBagToCache, req.MoveItemCacheToBag, req.MoveItemCacheToDepot, req.MoveNode, req.Place,
            req.Dismantle, req.AddConnection, req.DelConnection, req.MoveItemGridBoxToBag, req.MoveItemBagToGridBox, req.MoveItemDepotToCache,
            req.CacheTransportTransfer, req.CacheTransportEnable, req.UseHealTowerPoint }
            .Count(value => value != null);
        if (arms > 1)
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Ambiguous factory operation.");
            return;
        }

        if (_sync.GetFactoryReceipt(interest, head.UpSeqId) is { } previous)
        {
            if (previous.Key != FactorySyncAndSimulationService.HashFactoryRequest(req))
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Factory sequence reused with a different payload.");
            else
                await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, FactoryReceiptReply(req, previous));
            return;
        }

        if (req.MoveItemGridBoxToBag != null || req.MoveItemBagToGridBox != null)
        {
            await _logistics.HandleFactoryStorageTransferAsync(ctx, head, req, regionName);
            return;
        }

        switch ((FactoryOpType)req.OpType)
        {
            case FactoryOpType.SetSelectTarget when req.SetSelectTarget != null:
                await _logistics.HandleHubOutputSelectionAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.EnableNode when req.EnableNode != null:
                await _logistics.HandleFactoryEnableAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveItemConveyorToBag when req.MoveItemConveyorToBag != null:
                await _logistics.HandleFactoryBeltPickupAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.PlaceBoxConveyor when req.PlaceBoxConveyor != null:
            case FactoryOpType.DismantleBoxConveyor when req.DismantleBoxConveyor != null:
            case FactoryOpType.Dismantle when req.Dismantle is { } dismantle &&
                interest.Inventory.FactoryNodes.Any(node => node.NodeId == dismantle.NodeId && node.Belt != null):
                await _logistics.HandleFactoryBeltAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveItemCacheToCache when req.MoveItemCacheToCache != null:
                await _logistics.HandleFactoryCacheTransferAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveItemCacheToDepot when req.MoveItemCacheToDepot != null:
                await _logistics.HandleFactoryCacheToDepotAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveItemDepotToCache when req.MoveItemDepotToCache != null:
                await _logistics.HandleFactoryDepotToCacheAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.CacheTransportTransfer when req.CacheTransportTransfer != null:
                await _logistics.HandleStashSendAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.CacheTransportEnable when req.CacheTransportEnable != null:
                await _logistics.HandleMiningWirelessModeAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.UseHealTowerPoint when req.UseHealTowerPoint != null:
                await HandleMedicalTowerUseAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveItemBagToCache when req.MoveItemBagToCache != null:
            case FactoryOpType.MoveItemCacheToBag when req.MoveItemCacheToBag != null:
                await _logistics.HandleFactoryMachineTransferAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.Place when req.Place != null:
                await HandleFactoryPlaceAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.MoveNode when req.MoveNode != null:
                await HandleFactoryMoveAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.Dismantle when req.Dismantle != null:
                await HandleFactoryDismantleAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.AddConnection when req.AddConnection != null:
                await _logistics.HandleFactoryAddConnectionAsync(ctx, head, req, regionName);
                break;
            case FactoryOpType.DelConnection when req.DelConnection != null:
                await _logistics.HandleFactoryDelConnectionAsync(ctx, head, req, regionName);
                break;
            default:
                ctx.Log("WARN", "Factory", $"Unhandled CsFactoryOp OpType={req.OpType} Index='{req.Index}'");
                await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
                {
                    Index = req.Index,
                    RetCode = (int)FactoryOpRetCode.UnknownOpType,
                    OpType = req.OpType,
                    ErrMessage = $"Unsupported FactoryOpType {req.OpType}"
                });
                break;
        }
    }

    private async Task HandleMedicalTowerUseAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var use = req.UseHealTowerPoint!;
        var nodes = interest.Inventory.FactoryNodes.Where(n => _sync.GetFactoryRegion(n.SceneName) == region).ToList();
        var tower = nodes.Find(n => n.SceneName == interest.CurrentScene && !n.Disabled &&
            n.NodeId * 100UL + 1 == use.ComponentId && tables.FactoryMedics.ContainsKey(n.TemplateId));
        if (tower?.WorldPosition is not { } position || !tables.FactoryMedics.TryGetValue(tower.TemplateId, out var medic) ||
            medic.EnergyChargeTicks <= 0 || use.UseCount == 0 ||
            (use.UseCount != medic.HealingCost && use.UseCount != medic.ChargeNum) ||
            !FactoryHealTower.IsInRange(interest.Position, position, tower.Width, tower.Height, medic.HealingRadius))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid or unavailable medical tower.");
            return;
        }

        var (power, reserve) = _sync.GetGridSupply(interest, region);
        long cost = use.UseCount * (long)medic.EnergyChargeTicks;
        if (tower.HealChargeFrames < cost || !power.PoweredNodes.Contains(tower.NodeId) || !FactoryPowerReserve.CanRun(reserve, power))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "The medical tower has insufficient power or charge.");
            return;
        }

        tower.HealChargeFrames -= cost;
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            tower.HealChargeFrames += cost;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Medical tower charge could not be saved.");
            return;
        }

        // MedicFunction.Run passes a client-side effect callback to this operation.
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index, OpType = req.OpType, UseHealTowerPoint = new() { UsedCount = use.UseCount }
        });
        await _sync.SyncMachineFeedbackAsync(ctx, includeMining: false);
    }

    private async Task HandleFactoryPlaceAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string regionName)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var p = req.Place!;
        string sceneName = string.IsNullOrEmpty(p.SceneName) ? interest.CurrentScene : p.SceneName;
        if (!tables.FactoryNodeDefinitions.TryGetValue(p.TemplateId, out var definition) ||
            !tables.TryGetBuildingItemId(p.TemplateId, out string itemId) ||
            definition.Building.Range is not { Width: > 0, Height: > 0 } ||
            !ValidFactoryTransform(p.Position ?? new(), p.Direction, p.InteractiveParam, definition.Building.Range) ||
            interest.Inventory.NextFactoryNodeId > (uint.MaxValue - 9) / 100 ||
            !string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Unknown or unsupported building template/scene.");
            return;
        }

        if ((FactoryManufacturing.IsStation(p.TemplateId, tables) || definition.Building.Type == 9) &&
            (p.Position == null || regionName != _sync.HomeFactoryRegion))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Special stations need the main factory region.");
            return;
        }

        if (tables.FactorySoils.ContainsKey(p.TemplateId))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Soil plots are fixed field installations.");
            return;
        }

        bool isLogisticUnit = definition.Kind is FactoryNodeKind.BoxBridge or FactoryNodeKind.BoxRouterM1;
        if (!isLogisticUnit && !interest.Inventory.ValidateAcrossBagAndDepots([(itemId, 1)]))
        {
            await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index,
                RetCode = (int)FactoryOpRetCode.NoBuildingItem,
                OpType = req.OpType,
                ErrMessage = $"Missing building item {itemId}"
            });
            return;
        }

        if (p.Position != null && !_sync.FactoryFootprintFits(interest, regionName, definition.Building.Range,
            p.Position, p.Direction, null))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Factory footprint is outside the region or occupied.");
            return;
        }

        var before = interest.ExportInventorySave();
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        if (!isLogisticUnit)
            interest.Inventory.ConsumeAcrossBagAndDepots([(itemId, 1)], modStackables, modBagGrids, delBagGrids);

        var def = definition.Building;
        uint nodeId = interest.Inventory.AllocateFactoryNodeId();
        var worldPos = p.InteractiveParam?.Position ?? interest.Position;
        var worldRot = p.InteractiveParam?.Rotation;

        var saved = new SavedFactoryNode
        {
            NodeId = nodeId,
            NodeType = (int)definition.Kind,
            TemplateId = p.TemplateId,
            SceneName = sceneName,
            GridX = p.Position?.X ?? 0,
            GridY = p.Position?.Y ?? 0,
            Direction = p.Direction,
            InteractiveObjectId = string.IsNullOrEmpty(definition.InteractiveTemplateId) ? 0 : 1_000_000UL + nodeId,
            InteractiveTemplateId = definition.InteractiveTemplateId,
            Width = def.Range!.Width,
            Height = def.Range.Height,
            WorldPosition = new SavedVector3 { X = worldPos.X, Y = worldPos.Y, Z = worldPos.Z },
            WorldRotation = worldRot != null ? new SavedVector3 { X = worldRot.X, Y = worldRot.Y, Z = worldRot.Z } : null,
            Processor = def.Type == 20
                ? new SavedFactoryProcessor
                {
                    Level = FactoryTechnology.StationLevel(interest.Inventory, tables, p.TemplateId),
                    LastRefinePointRecoverTs = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds()
                }
                : null
        };
        interest.Inventory.FactoryNodes.Add(saved);
        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before, nodeId: nodeId)) return;

        ctx.Log("INFO", "Factory",
            $"Placed '{p.TemplateId}' nodeId={nodeId} scene={sceneName} grid=({saved.GridX},{saved.GridY}) pos=({worldPos.X:F2},{worldPos.Y:F2},{worldPos.Z:F2})");

        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids, delBagGrids: delBagGrids));

        var actor = interest.RevealFactoryInteractive(saved);
        if (actor != null)
            await ctx.NotifyAsync(CmdId.ScObjectEnterView, actor);

        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(regionName),
            Nodes = [FactoryNodeBuilder.Build(saved, tables, FactoryPowerGraph.GetGeneration(saved, tables) > 0)]
        });

        await SyncBuildingCapacityAndPowerAsync(ctx, regionName);

        if (definition.Building.Type == 12)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRecycler,
                new ScFactoryModifyRecycler { Machines = [FactoryNodeBuilder.BuildRecycler(saved, _sync.ToFactoryWireRegion(regionName))] });
        else if (FactoryManufacturing.IsStation(saved.TemplateId, tables))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyManufacture,
                new ScFactoryModifyManufacture
                {
                    Machines = [FactoryManufacturing.Project(saved, _sync.ToFactoryWireRegion(regionName),
                        FactoryStaffHandler.ManufactureCostDelta(interest, saved, tables),
                        FactoryTechnology.StationLevel(interest.Inventory, tables, saved.TemplateId))]
                });
        else if (FactoryTrading.IsStation(saved.TemplateId, tables))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyTrade,
                new ScFactoryModifyTrade
                {
                    Machines = [FactoryTrading.Project(saved, _sync.ToFactoryWireRegion(regionName), tables,
                        FactoryTechnology.StationLevel(interest.Inventory, tables, saved.TemplateId))]
                });
        else if (definition.Kind == FactoryNodeKind.Special && definition.Building.Type != 9)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyWorkshop,
                new ScFactoryModifyWorkshop { Machines = [FactoryWorkshop.BuildMachine(saved, _sync.ToFactoryWireRegion(regionName))] });
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Place = new ScdFactoryOpRetPlace { NodeId = nodeId }
        });

        await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);
    }

    private async Task HandleFactoryMoveAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string region)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var move = req.MoveNode!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == move.NodeId && n.SceneName == interest.CurrentScene);
        if (node == null || node.NodeId == 1 ||
            !tables.FactoryNodeDefinitions.TryGetValue(node.TemplateId, out var def) || def.Building.Range is not { } range ||
            !CanMove(node, def) ||
            !ValidFactoryTransform(move.Position, move.Direction, move.InteractiveParam, range) ||
            !_sync.FactoryFootprintFits(interest, region, range, move.Position!, move.Direction, node) ||
            (node.InteractiveObjectId != 0 && move.InteractiveParam?.Position == null))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Invalid factory move or missing actor transform.");
            return;
        }
        var old = (node.GridX, node.GridY, node.Direction, node.WorldPosition, node.WorldRotation);
        node.GridX = move.Position!.X;
        node.GridY = move.Position.Y;
        node.Direction = move.Direction;
        if (move.InteractiveParam?.Position is { } pos)
            node.WorldPosition = new() { X = pos.X, Y = pos.Y, Z = pos.Z };
        if (move.InteractiveParam?.Rotation is { } rot)
            node.WorldRotation = new() { X = rot.X, Y = rot.Y, Z = rot.Z };
        if (!_sync.SaveFactoryRequest(interest, req, head))
        {
            (node.GridX, node.GridY, node.Direction, node.WorldPosition, node.WorldRotation) = old;
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Factory move could not be saved.");
            return;
        }
        if (node.InteractiveObjectId != 0 && interest.Visibility.DetachFactoryActor(node.InteractiveObjectId) is { } leave)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
        var powered = FactoryPowerGraph.EvaluateRegion(interest.Inventory, tables, region).PoweredNodes;
        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(region),
            Nodes = [FactoryNodeBuilder.Build(node, tables, powered.Contains(node.NodeId))]
        });
        await SyncBuildingCapacityAndPowerAsync(ctx, region);
        if (interest.RevealFactoryInteractive(node) is { } enter)
            await ctx.NotifyAsync(CmdId.ScObjectEnterView, enter);
        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { OpType = req.OpType, Index = req.Index, MoveNode = new() });

        bool CanMove(SavedFactoryNode candidate, FactoryNodeDefinition definition)
        {
            if (candidate.RepairId.Length > 0)
            {
                // The PAC panel permits moving the repaired hub while hiding demolition.
                // Repair identity belongs to the node, independent of its placement.
                return (definition.Kind == FactoryNodeKind.Hub ||
                    definition.Kind == FactoryNodeKind.Special && definition.Building.CanDelete) &&
                    interest.Inventory.FactoryRepairedBuildings.GetValueOrDefault(candidate.RepairId) == candidate.NodeId &&
                    FactoryRepair.FindNode(interest.Inventory, tables, candidate.RepairId) == candidate;
            }

            return candidate.InstKey.Length == 0 && definition.Building.CanDelete &&
                definition.Kind is not (FactoryNodeKind.Hub or FactoryNodeKind.BoxConveyor);
        }
    }

    private async Task HandleFactoryDismantleAsync(SessionContext ctx, CsHead head, CsFactoryOp req, string regionName)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        uint nodeId = req.Dismantle!.NodeId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == nodeId);
        if (node == null || node.SceneName != interest.CurrentScene ||
            (!string.IsNullOrEmpty(req.Dismantle.SceneName) && req.Dismantle.SceneName != node.SceneName) ||
            !string.IsNullOrEmpty(node.InstKey) || _sync.GetFactoryRegion(node.SceneName) != regionName ||
            !tables.FactoryNodeDefinitions.TryGetValue(node.TemplateId, out var nodeDef) || !nodeDef.Building.CanDelete ||
            !tables.TryGetBuildingItemId(node.TemplateId, out string itemId))
        {
            await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index,
                RetCode = (int)FactoryOpRetCode.Fail,
                OpType = req.OpType,
                ErrMessage = $"Node {nodeId} not found"
            });
            return;
        }

        bool isMiner = tables.FactoryMiners.TryGetValue(node.TemplateId, out var miner);
        bool isProducer = !isMiner && tables.FactoryMachines.ContainsKey(node.TemplateId);
        var occupiedBuffers = node.Machine?.Buffers.Where(b => b.Value.Values.Any(count => count > 0)).ToList() ?? [];
        if (node.GridBoxItems?.Any(i => i.Count > 0) == true ||
            node.Manufacture != null ||
            node.Workers is { Count: > 0 } ||
            node.Recycler is { } recycler && (recycler.Materials.Count > 0 || recycler.Equipment.Count > 0 || recycler.Products.Count > 0) ||
            !isMiner && !isProducer && node.Machine?.Progress > 0 ||
            occupiedBuffers.Any(b => !CanRecoverBuffer(b.Key)))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Empty the storage before dismantling it.");
            return;
        }

        // Production consumes inputs only when a cycle completes. The buffers already hold every refundable item.
        var recoveredItems = occupiedBuffers.SelectMany(b => b.Value)
            .Where(item => item.Value > 0)
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Sum(item => (long)item.Value), StringComparer.OrdinalIgnoreCase);
        if (recoveredItems.Any(item =>
            (isMiner && !miner!.Mineable.Contains(item.Key)) ||
            tables.Items.GetValueOrDefault(item.Key)?.DepotType != ItemDepotType.Factory ||
            interest.Inventory.FactoryItems.GetValueOrDefault(item.Key) > long.MaxValue - item.Value -
                (string.Equals(item.Key, itemId, StringComparison.OrdinalIgnoreCase) ? 1 : 0)))
        {
            await FactorySyncAndSimulationService.RejectFactoryOpAsync(ctx, head, req, "Machine contents could not be returned to the factory depot.");
            return;
        }

        var before = interest.ExportInventorySave();
        var nodes = interest.Inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        var removedConnIds = interest.Inventory.FactoryConnections
            .Where(c => c.Ports.Any(pt =>
                FactoryPowerGraph.TryResolveNode(pt.Id, nodes, _transport.Tables, c.SceneName, out var owner) && owner == node))
            .Select(c => c.Index).ToList();
        interest.Inventory.FactoryNodes.Remove(node);
        if (removedConnIds.Count > 0)
            interest.Inventory.FactoryConnections.RemoveAll(c => removedConnIds.Contains(c.Index));

        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        bool isLogisticUnit = nodeDef.Kind is FactoryNodeKind.BoxBridge or FactoryNodeKind.BoxRouterM1;
        if (!isLogisticUnit)
            interest.Inventory.GrantToBagOrDepot(itemId, 1, tables, modStackables, addedInsts, modBagGrids);
        foreach (var (recoveredItemId, amount) in recoveredItems)
        {
            var (_, total) = interest.Inventory.AddStackable(ItemDepotType.Factory, recoveredItemId, amount);
            if (!modStackables.TryGetValue(ItemDepotType.Factory, out var depot))
                modStackables[ItemDepotType.Factory] = depot = new(StringComparer.OrdinalIgnoreCase);
            depot[recoveredItemId] = total;
        }

        if (!await _sync.CommitFactoryOperationAsync(ctx, head, req, before)) return;

        var actorLeave = interest.HideEntities([node.InteractiveObjectId]);
        if (actorLeave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, actorLeave);

        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, bagGrids: modBagGrids));

        if (removedConnIds.Count > 0)
        {
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionScene, new ScFactoryModifyRegionScene
            {
                Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = _sync.ToFactoryWireRegion(regionName),
                SceneName = node.SceneName,
                Level = FactoryTechnology.RegionLevel(interest.Inventory, tables, node.SceneName),
                RemoveConnections = removedConnIds
            });
        }

        await ctx.NotifyAsync(CmdId.ScFactoryModifyRegionNodes, new ScFactoryModifyRegionNodes
        {
            Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
            Name = _sync.ToFactoryWireRegion(regionName),
            RemoveNodes = [nodeId]
        });

        await FactoryCraftAndTechHandler.SyncFactoryTechnologyAsync(ctx);
        await SyncBuildingCapacityAndPowerAsync(ctx, regionName);

        await ctx.SendAsync(CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Dismantle = new ScdFactoryOpRetDismantle()
        });
        await _sync.SyncReceiverCircuitsAsync(ctx);
        if (nodeDef.Building.Type == 7)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyWorkshop,
                new ScFactoryModifyWorkshop { DelList = [FactoryWorkshop.BuildMachine(node, _sync.ToFactoryWireRegion(regionName))] });
        if (nodeDef.Building.Type == 12)
            await ctx.NotifyAsync(CmdId.ScFactoryModifyRecycler,
                new ScFactoryModifyRecycler { DelList = [FactoryNodeBuilder.BuildRecycler(node, _sync.ToFactoryWireRegion(regionName))] });
        if (FactoryManufacturing.IsStation(node.TemplateId, tables))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyManufacture,
                new ScFactoryModifyManufacture { DelList = [FactoryManufacturing.Project(node, _sync.ToFactoryWireRegion(regionName))] });
        if (FactoryTrading.IsStation(node.TemplateId, tables))
            await ctx.NotifyAsync(CmdId.ScFactoryModifyTrade,
                new ScFactoryModifyTrade { DelList = [FactoryTrading.Project(node, _sync.ToFactoryWireRegion(regionName), tables)] });
        if (recoveredItems.Count > 0)
            await _sync.AdvanceQuestsAfterFactoryOpAsync(ctx);

        bool CanRecoverBuffer(int position) => isMiner ? position == 51 :
            isProducer && position is ((>= 41 and <= 44) or (>= 51 and <= 54));
    }

    private async Task SyncBuildingCapacityAndPowerAsync(SessionContext ctx, string region)
    {
        await _sync.SyncFactoryCapacityAsync(ctx, region);
        await _sync.SyncFactoryPowerAsync(ctx, region);
    }

    private static bool ValidFactoryTransform(ScdFactoryVector2Int? grid, int direction,
        CsdFactoryInteractiveParam? actor, FactoryBuildingRangeDef range)
    {
        if (grid == null || direction is < 0 or > 3 || !Finite(actor?.Position) || !Finite(actor?.Rotation))
            return false;
        var footprint = FactoryGeometry.Footprint(grid.X, grid.Y, direction, range);
        return footprint.Left >= int.MinValue && footprint.Bottom >= int.MinValue &&
            footprint.Right - 1 <= int.MaxValue && footprint.Top - 1 <= int.MaxValue;

        static bool Finite(Vector? v) => v == null || (float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z));
    }

    private static ScFactoryOpRet FactoryReceiptReply(CsFactoryOp req, SavedFactoryReceipt receipt) => new()
    {
        Index = req.Index,
        OpType = req.OpType,
        Place = req.Place == null ? null : new() { NodeId = receipt.NodeId },
        PlaceBoxConveyor = req.PlaceBoxConveyor == null ? null : new() { NodeId = [receipt.NodeId] },
        AddConnection = req.AddConnection == null ? null : new() { Index = receipt.ConnectionIndex },
        DelConnection = req.DelConnection == null ? null : new(),
        Dismantle = req.Dismantle == null ? null : new(),
        DismantleBoxConveyor = req.DismantleBoxConveyor == null ? null : new(),
        MoveNode = req.MoveNode == null ? null : new(),
        EnableNode = req.EnableNode == null ? null : new(),
        SetSelectTarget = req.SetSelectTarget == null ? null : new(),
        MoveItemBagToCache = req.MoveItemBagToCache == null ? null : new(),
        MoveItemCacheToBag = req.MoveItemCacheToBag == null ? null : new(),
        MoveItemCacheToCache = req.MoveItemCacheToCache == null ? null : new(),
        MoveItemConveyorToBag = req.MoveItemConveyorToBag == null ? null : new(),
        MoveItemCacheToDepot = req.MoveItemCacheToDepot == null ? null : new(),
        MoveItemDepotToCache = req.MoveItemDepotToCache == null ? null : new(),
        CacheTransportTransfer = req.CacheTransportTransfer == null ? null : new(),
        CacheTransportEnable = req.CacheTransportEnable == null ? null : new(),
        UseHealTowerPoint = req.UseHealTowerPoint == null ? null : new() { UsedCount = req.UseHealTowerPoint.UseCount },
        MoveItemGridBoxToBag = req.MoveItemGridBoxToBag == null ? null : new(),
        MoveItemBagToGridBox = req.MoveItemBagToGridBox == null ? null : new()
    };
}
