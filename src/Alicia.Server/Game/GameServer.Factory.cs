using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public partial class GameServer
{


    private async Task HandleFactoryOpAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryOp>(ms);
        string? resolvedRegion = GetFactoryRegion(interest.CurrentScene);
        string regionName = string.IsNullOrEmpty(req.Name) ? resolvedRegion ?? string.Empty :
            req.Name == ClientBootstrapRegionName ? resolvedRegion ?? string.Empty : req.Name;
        if (resolvedRegion == null || regionName != resolvedRegion)
        {
            await RejectFactoryOpAsync(stream, head, req, "No matching factory region for the current scene.", ct);
            return;
        }

        int arms = new object?[] { req.EnableNode, req.MoveItemConveyorToBag, req.PlaceBoxConveyor, req.DismantleBoxConveyor, req.MoveItemCacheToCache, req.MoveItemBagToCache, req.MoveItemCacheToBag, req.MoveNode, req.Place,
            req.Dismantle, req.AddConnection, req.DelConnection, req.MoveItemGridBoxToBag, req.MoveItemBagToGridBox }
            .Count(value => value != null);
        if (arms > 1)
        {
            await RejectFactoryOpAsync(stream, head, req, "Ambiguous factory operation.", ct);
            return;
        }
        string? requestKey = req.Index.Length > 0 ? FactoryRequestKey(req, regionName) : null;
        if (requestKey != null && interest.Inventory.FactoryReceipts.FirstOrDefault(r => r.Key == requestKey) is { } receipt)
        {
            await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, FactoryReceiptReply(req, receipt), ct);
            return;
        }
        if (req.MoveItemGridBoxToBag != null || req.MoveItemBagToGridBox != null)
        {
            await HandleFactoryStorageTransferAsync(stream, head, interest, req, regionName, ct);
            return;
        }
        switch ((FactoryOpType)req.OpType)
        {
            case FactoryOpType.EnableNode when req.EnableNode != null:
                await HandleFactoryEnableAsync(stream, head, interest, req, regionName, ct);
                break;
            case FactoryOpType.MoveItemConveyorToBag when req.MoveItemConveyorToBag != null:
                await HandleFactoryBeltPickupAsync(stream, head, interest, req, regionName, ct);
                break;
            case FactoryOpType.PlaceBoxConveyor when req.PlaceBoxConveyor != null:
            case FactoryOpType.DismantleBoxConveyor when req.DismantleBoxConveyor != null:
                await HandleFactoryBeltAsync(stream, head, interest, req, regionName, ct);
                break;
            case FactoryOpType.MoveItemCacheToCache when req.MoveItemCacheToCache != null:
                await HandleFactoryCacheTransferAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.MoveItemBagToCache when req.MoveItemBagToCache != null:
            case FactoryOpType.MoveItemCacheToBag when req.MoveItemCacheToBag != null:
                await HandleFactoryMachineTransferAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.Place when req.Place != null:
                await HandleFactoryPlaceAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.MoveNode when req.MoveNode != null:
                await HandleFactoryMoveAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.Dismantle when req.Dismantle != null:
                await HandleFactoryDismantleAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.AddConnection when req.AddConnection != null:
                await HandleFactoryAddConnectionAsync(stream, head, interest, req, regionName, ct);
                break;

            case FactoryOpType.DelConnection when req.DelConnection != null:
                await HandleFactoryDelConnectionAsync(stream, head, interest, req, regionName, ct);
                break;

            default:
                OnLog?.Invoke("WARN", "Factory", $"Unhandled CsFactoryOp OpType={req.OpType} Index='{req.Index}'");
                await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
                {
                    Index = req.Index,
                    RetCode = (int)FactoryOpRetCode.UnknownOpType,
                    OpType = req.OpType,
                    ErrMessage = $"Unsupported FactoryOpType {req.OpType}"
                }, ct);
                break;
        }
    }

    private async Task HandleFactoryPlaceAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var p = req.Place!;
        string sceneName = string.IsNullOrEmpty(p.SceneName) ? interest.CurrentScene : p.SceneName;
        if (!_tables.FactoryNodeDefinitions.TryGetValue(p.TemplateId, out var definition) ||
            !_tables.TryGetBuildingItemId(p.TemplateId, out string itemId) ||
            definition.Building.Range is not { Width: > 0, Height: > 0 } ||
            !ValidFactoryTransform(p.Position ?? new(), p.Direction, p.InteractiveParam, definition.Building.Range) ||
            interest.Inventory.NextFactoryNodeId > (uint.MaxValue - 9) / 100 ||
            !string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await RejectFactoryOpAsync(stream, head, req, "Unknown or unsupported building template/scene.", ct);
            return;
        }

        if (!interest.Inventory.ValidateAcrossBagAndDepots([(itemId, 1)]))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index,
                RetCode = (int)FactoryOpRetCode.NoBuildingItem,
                OpType = req.OpType,
                ErrMessage = $"Missing building item {itemId}"
            }, ct);
            return;
        }

        if (p.Position != null && !FactoryFootprintFits(interest, regionName, definition.Building.Range,
            p.Position, p.Direction, null))
        {
            await RejectFactoryOpAsync(stream, head, req, "Factory footprint is outside the region or occupied.", ct);
            return;
        }
        var before = interest.ExportInventorySave();
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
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
            WorldRotation = worldRot != null ? new SavedVector3 { X = worldRot.X, Y = worldRot.Y, Z = worldRot.Z } : null
        };
        interest.Inventory.FactoryNodes.Add(saved);
        if (!await CommitFactoryOperationAsync(stream, head, req, interest, before, ct, nodeId: nodeId)) return;

        OnLog?.Invoke("INFO", "Factory",
            $"Placed '{p.TemplateId}' nodeId={nodeId} scene={sceneName} grid=({saved.GridX},{saved.GridY}) pos=({worldPos.X:F2},{worldPos.Y:F2},{worldPos.Z:F2})");

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);

        var actor = interest.RevealFactoryInteractive(saved);
        if (actor != null)
            await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), actor, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionNodes
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(regionName),
                Nodes = [FactoryNodeBuilder.Build(saved, _tables, FactoryPowerGraph.GetGeneration(saved, _tables) > 0)]
            }, ct);

        await SyncFactoryPowerAsync(stream, interest, regionName, ct);

        if (definition.Kind == FactoryNodeKind.Special)
            await SendPacketAsync(stream, CmdId.ScFactoryModifyWorkshop, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyWorkshop { Machines = [FactoryWorkshop.BuildMachine(saved, ToFactoryWireRegion(regionName))] }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Place = new ScdFactoryOpRetPlace { NodeId = nodeId }
        }, ct);

        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, ct);
    }

    private static bool ValidFactoryTransform(ScdFactoryVector2Int? grid, int direction,
        CsdFactoryInteractiveParam? actor, FactoryBuildingRangeDef range)
    {
        if (grid == null || direction is < 0 or > 3 || !Finite(actor?.Position) || !Finite(actor?.Rotation))
            return false;
        long x = (long)grid.X + range.X, y = (long)grid.Y + range.Y;
        return x >= int.MinValue && y >= int.MinValue &&
            x + (direction % 2 == 0 ? range.Width : range.Height) - 1 <= int.MaxValue &&
            y + (direction % 2 == 0 ? range.Height : range.Width) - 1 <= int.MaxValue;

        static bool Finite(Vector? v) => v == null || (float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z));
    }

    private bool FactoryFootprintFits(SceneInterestManager interest, string region, FactoryBuildingRangeDef range,
        ScdFactoryVector2Int grid, int direction, SavedFactoryNode? moving)
    {
        var bounds = _levelData.GetScene(interest.CurrentScene)?.FactoryRegions.FirstOrDefault(r => r.RegionId == region);
        var target = Rect(grid.X, grid.Y, direction, range);
        if (bounds == null || !bounds.BuildableRange.Any(r => target.Left >= r.X && target.Bottom >= r.Y &&
            target.Right <= (long)r.X + r.Width && target.Top <= (long)r.Y + r.Height)) return false;
        foreach (var other in interest.Inventory.FactoryNodes)
        {
            if (other == moving || other.SceneName != interest.CurrentScene) continue;
            var definition = _tables.GetFactoryNodeDefinition(other.TemplateId);
            if (definition.Kind == FactoryNodeKind.Hub || definition.Building.Range == null) continue;
            if (other.Belt is { } belt)
            {
                if (FactoryConveyor.Cells(belt.Points).Any(p => p.X >= target.Left && p.X < target.Right &&
                    p.Y >= target.Bottom && p.Y < target.Top)) return false;
                continue;
            }
            var occupied = Rect(other.GridX, other.GridY, other.Direction, definition.Building.Range);
            if (target.Left < occupied.Right && occupied.Left < target.Right &&
                target.Bottom < occupied.Top && occupied.Bottom < target.Top) return false;
        }
        return true;

        static (long Left, long Bottom, long Right, long Top) Rect(int x, int y, int dir, FactoryBuildingRangeDef r)
        {
            long left = (long)x + r.X, bottom = (long)y + r.Y;
            return (left, bottom, left + (dir % 2 == 0 ? r.Width : r.Height), bottom + (dir % 2 == 0 ? r.Height : r.Width));
        }
    }

    private async Task HandleFactoryMoveAsync(Stream stream, CsHead head, SceneInterestManager interest,
        CsFactoryOp req, string region, CancellationToken ct)
    {
        var move = req.MoveNode!;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == move.NodeId && n.SceneName == interest.CurrentScene);
        if (node == null || node.NodeId == 1 || !string.IsNullOrEmpty(node.InstKey) ||
            !_tables.FactoryNodeDefinitions.TryGetValue(node.TemplateId, out var def) || !def.Building.CanDelete ||
            def.Kind is FactoryNodeKind.Hub or FactoryNodeKind.BoxConveyor || def.Building.Range is not { } range ||
            !ValidFactoryTransform(move.Position, move.Direction, move.InteractiveParam, range) ||
            !FactoryFootprintFits(interest, region, range, move.Position!, move.Direction, node) ||
            (node.InteractiveObjectId != 0 && move.InteractiveParam?.Position == null))
        {
            await RejectFactoryOpAsync(stream, head, req, "Invalid factory move or missing actor transform.", ct);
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
        if (!SaveFactoryRequest(interest, req))
        {
            (node.GridX, node.GridY, node.Direction, node.WorldPosition, node.WorldRotation) = old;
            await RejectFactoryOpAsync(stream, head, req, "Factory move could not be saved.", ct);
            return;
        }
        if (node.InteractiveObjectId != 0)
        {
            if (interest.HideEntities([node.InteractiveObjectId]) is { } leave)
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
            if (interest.RevealFactoryInteractive(node) is { } enter)
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
        }
        var local = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region);
        var powered = FactoryPowerGraph.Evaluate(local, interest.Inventory.FactoryConnections, _tables).PoweredNodes;
        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionNodes { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(region), Nodes = [FactoryNodeBuilder.Build(node, _tables, powered.Contains(node.NodeId))] }, ct);
        await SyncFactoryPowerAsync(stream, interest, region, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { OpType = req.OpType, Index = req.Index, MoveNode = new() }, ct);
    }

    private async Task HandleFactoryDismantleAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        uint nodeId = req.Dismantle!.NodeId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == nodeId);
        if (node?.GridBoxItems?.Any(i => i.Count > 0) == true || node?.Machine?.Progress > 0 ||
            node?.Machine?.Buffers.Values.Any(b => b.Values.Any(v => v > 0)) == true)
        {
            await RejectFactoryOpAsync(stream, head, req, "Empty the storage before dismantling it.", ct);
            return;
        }
        if (node == null || node.SceneName != interest.CurrentScene ||
            (!string.IsNullOrEmpty(req.Dismantle.SceneName) && req.Dismantle.SceneName != node.SceneName) ||
            !string.IsNullOrEmpty(node.InstKey) || GetFactoryRegion(node.SceneName) != regionName ||
            !_tables.FactoryBuildings.TryGetValue(node.TemplateId, out var definition) || !definition.CanDelete ||
            !_tables.TryGetBuildingItemId(node.TemplateId, out string itemId))
        {
            await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index,
                RetCode = (int)FactoryOpRetCode.Fail,
                OpType = req.OpType,
                ErrMessage = $"Node {nodeId} not found"
            }, ct);
            return;
        }

        var before = interest.ExportInventorySave();
        var nodes = interest.Inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        var removedConnIds = interest.Inventory.FactoryConnections
            .Where(c => c.Ports.Any(pt => FactoryPowerGraph.TryResolveNode(pt.Id, nodes, out var owner) && owner == node))
            .Select(c => c.Index).ToList();
        interest.Inventory.FactoryNodes.Remove(node);
        if (removedConnIds.Count > 0)
            interest.Inventory.FactoryConnections.RemoveAll(c => removedConnIds.Contains(c.Index));

        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.GrantToBagOrDepot(itemId, 1, _tables, modStackables, addedInsts, modBagGrids);

        if (!await CommitFactoryOperationAsync(stream, head, req, interest, before, ct)) return;

        var actorLeave = interest.HideEntities([node.InteractiveObjectId]);
        if (actorLeave != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), actorLeave, ct);

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, bagGrids: modBagGrids), ct);

        if (removedConnIds.Count > 0)
        {
            await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionScene, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyRegionScene
                {
                    Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                    Name = ToFactoryWireRegion(regionName),
                    SceneName = node.SceneName,
                    Level = 1,
                    RemoveConnections = removedConnIds
                }, ct);
        }

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionNodes
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(regionName),
                RemoveNodes = [nodeId]
            }, ct);

        await SyncFactoryPowerAsync(stream, interest, regionName, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Dismantle = new ScdFactoryOpRetDismantle()
        }, ct);
        if (_tables.FactoryBuildings[node.TemplateId].Type == 7)
            await SendPacketAsync(stream, CmdId.ScFactoryModifyWorkshop, Interlocked.Increment(ref _serverNotifySeqId),
                new ScFactoryModifyWorkshop { DelList = [FactoryWorkshop.BuildMachine(node, ToFactoryWireRegion(regionName))] }, ct);
    }

    private async Task HandleFactoryAddConnectionAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var ac = req.AddConnection!;
        string sceneName = string.IsNullOrEmpty(ac.SceneName) ? interest.CurrentScene : ac.SceneName;
        var nodes = interest.Inventory.FactoryNodes.ToDictionary(n => n.NodeId);
        if (ac.Type != 0 || sceneName != interest.CurrentScene || ac.Ports.Count != 2 || ac.Ports[0].Id == ac.Ports[1].Id ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[0].Id, nodes, out var first) ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[1].Id, nodes, out var second) ||
            first.Belt != null || second.Belt != null || first.NodeId == second.NodeId || first.SceneName != sceneName || second.SceneName != sceneName ||
            GetFactoryRegion(sceneName) != regionName)
        {
            await RejectFactoryOpAsync(stream, head, req, "Invalid power-link endpoints or scene.", ct);
            return;
        }
        var duplicate = interest.Inventory.FactoryConnections.FirstOrDefault(c => c.SceneName == sceneName &&
            c.Type == ac.Type && c.Ports.Count == 2 &&
            FactoryPowerGraph.TryResolveNode(c.Ports[0].Id, nodes, out var a) &&
            FactoryPowerGraph.TryResolveNode(c.Ports[1].Id, nodes, out var b) &&
            ((a == first && b == second) || (a == second && b == first)));
        if (duplicate != null)
        {
            await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
            {
                Index = req.Index, OpType = req.OpType, AddConnection = new() { Index = duplicate.Index }
            }, ct);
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
        if (!await CommitFactoryOperationAsync(stream, head, req, interest, before, ct, connectionIndex: connIndex)) return;

        OnLog?.Invoke("INFO", "Factory",
            $"Added connection idx={connIndex} type={ac.Type} ports=[{string.Join(",", ac.Ports.Select(p => $"{p.Type}:{p.Id}"))}]");

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionScene, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionScene
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(regionName),
                SceneName = sceneName,
                Level = 1,
                Connections = [BuildSyncConnection(saved)]
            }, ct);

        await SyncFactoryPowerAsync(stream, interest, regionName, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            AddConnection = new ScdFactoryOpRetAddConnection { Index = connIndex }
        }, ct);

        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, ct);
    }

    private async Task HandleFactoryDelConnectionAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var dc = req.DelConnection!;
        string sceneName = string.IsNullOrEmpty(dc.SceneName) ? interest.CurrentScene : dc.SceneName;
        if (sceneName != interest.CurrentScene || !interest.Inventory.FactoryConnections.Any(c => c.Index == dc.Index && c.SceneName == sceneName &&
            GetFactoryRegion(c.SceneName) == regionName))
        {
            await RejectFactoryOpAsync(stream, head, req, "Connection not found in this scene.", ct);
            return;
        }
        var before = interest.ExportInventorySave();
        interest.Inventory.FactoryConnections.RemoveAll(c => c.Index == dc.Index && c.SceneName == sceneName);
        if (!await CommitFactoryOperationAsync(stream, head, req, interest, before, ct)) return;

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionScene, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionScene
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(),
                Name = ToFactoryWireRegion(regionName),
                SceneName = sceneName,
                Level = 1,
                RemoveConnections = [dc.Index]
            }, ct);

        await SyncFactoryPowerAsync(stream, interest, regionName, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            DelConnection = new ScdFactoryOpRetDelConnection()
        }, ct);
    }

    private static string FactoryRequestKey(CsFactoryOp request, string region)
    {
        using var bytes = new MemoryStream();
        Serializer.SerializeWithLengthPrefix(bytes, region, PrefixStyle.Base128);
        Serializer.Serialize(bytes, request);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes.ToArray()));
    }

    private bool SaveFactoryRequest(SceneInterestManager interest, CsFactoryOp request, uint nodeId = 0, ulong connectionIndex = 0)
    {
        var snapshot = interest.ExportInventorySave();
        if (request.Index.Length == 0) return PlayerSaveManager.TrySaveInventory(interest.Uid, snapshot);
        var receipt = new SavedFactoryReceipt(FactoryRequestKey(request, GetFactoryRegion(interest.CurrentScene)!), nodeId, connectionIndex);
        snapshot.FactoryReceipts = [.. interest.Inventory.FactoryReceipts.TakeLast(255), receipt];
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, snapshot)) return false;
        var receipts = interest.Inventory.FactoryReceipts;
        receipts.Clear();
        receipts.AddRange(snapshot.FactoryReceipts);
        return true;
    }

    private static ScFactoryOpRet FactoryReceiptReply(CsFactoryOp req, SavedFactoryReceipt receipt) => new()
    {
        Index = req.Index, OpType = req.OpType,
        Place = req.Place == null ? null : new() { NodeId = receipt.NodeId },
        PlaceBoxConveyor = req.PlaceBoxConveyor == null ? null : new() { NodeId = [receipt.NodeId] },
        AddConnection = req.AddConnection == null ? null : new() { Index = receipt.ConnectionIndex },
        DelConnection = req.DelConnection == null ? null : new(), Dismantle = req.Dismantle == null ? null : new(),
        DismantleBoxConveyor = req.DismantleBoxConveyor == null ? null : new(), MoveNode = req.MoveNode == null ? null : new(),
        EnableNode = req.EnableNode == null ? null : new(), MoveItemBagToCache = req.MoveItemBagToCache == null ? null : new(),
        MoveItemCacheToBag = req.MoveItemCacheToBag == null ? null : new(), MoveItemCacheToCache = req.MoveItemCacheToCache == null ? null : new(),
        MoveItemConveyorToBag = req.MoveItemConveyorToBag == null ? null : new(),
        MoveItemGridBoxToBag = req.MoveItemGridBoxToBag == null ? null : new(), MoveItemBagToGridBox = req.MoveItemBagToGridBox == null ? null : new()
    };

    private async Task<bool> CommitFactoryOperationAsync(Stream stream, CsHead head, CsFactoryOp request,
        SceneInterestManager interest, InventorySaveState before, CancellationToken ct, uint nodeId = 0, ulong connectionIndex = 0)
    {
        if (SaveFactoryRequest(interest, request, nodeId, connectionIndex)) return true;
        interest.Inventory.LoadFromSave(before, _tables);
        await RejectFactoryOpAsync(stream, head, request, "Factory inventory could not be saved.", ct);
        return false;
    }

    private async Task AdvanceQuestsAfterFactoryOpAsync(
        Stream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var roleInfo = BuildRoleBaseInfo(interest);
        var aggregate = new MissionUpdateResult();

        aggregate.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory, _tables.Missions, _levelData, roleInfo, _tables));
        aggregate.AbsorbChild(interest.Missions.EvaluateItemConditions(interest.Inventory, _tables.Missions, roleInfo));
        aggregate.AbsorbChild(interest.Missions.EvaluateRepairConditions(interest.Inventory, _tables.Missions, roleInfo));

        if (FactoryQuestSupplies.Ensure(interest.Inventory, interest.Missions, _tables, _levelData))
        {
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            if (GetFactoryRegion(interest.CurrentScene) is { } region)
                await SyncFactoryPowerAsync(stream, interest, region, ct);
        }
        if (aggregate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, aggregate, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

}
