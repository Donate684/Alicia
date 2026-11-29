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

        if (req.MoveItemGridBoxToBag != null || req.MoveItemBagToGridBox != null)
        {
            await HandleFactoryStorageTransferAsync(stream, head, interest, req, regionName, ct);
            return;
        }
        switch ((FactoryOpType)req.OpType)
        {
            case FactoryOpType.Place when req.Place != null:
                await HandleFactoryPlaceAsync(stream, head, interest, req, regionName, ct);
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
            interest.Inventory.NextFactoryNodeId > (uint.MaxValue - 2) / 100 ||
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
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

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

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Place = new ScdFactoryOpRetPlace { NodeId = nodeId }
        }, ct);

        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, ct);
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
        if (node?.GridBoxItems?.Any(i => i.Count > 0) == true)
        {
            await RejectFactoryOpAsync(stream, head, req, "Empty the storage before dismantling it.", ct);
            return;
        }
        if (node == null || GetFactoryRegion(node.SceneName) != regionName ||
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

        interest.Inventory.FactoryNodes.Remove(node);
        var actorLeave = interest.HideEntities([node.InteractiveObjectId]);
        if (actorLeave != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), actorLeave, ct);
        var removedConnIds = interest.Inventory.FactoryConnections
            .Where(c => c.Ports.Any(pt => pt.Id == nodeId || pt.Id == (ulong)nodeId * 100 + 1))
            .Select(c => c.Index)
            .ToList();
        if (removedConnIds.Count > 0)
            interest.Inventory.FactoryConnections.RemoveAll(c => removedConnIds.Contains(c.Index));

        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        interest.Inventory.GrantToBagOrDepot(itemId, 1, _tables, modStackables, addedInsts, modBagGrids);

        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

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
        if (ac.Ports.Count != 2 || ac.Ports[0].Id == ac.Ports[1].Id ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[0].Id, nodes, out var first) ||
            !FactoryPowerGraph.TryResolveNode(ac.Ports[1].Id, nodes, out var second) ||
            first.SceneName != sceneName || second.SceneName != sceneName ||
            GetFactoryRegion(sceneName) != regionName)
        {
            await RejectFactoryOpAsync(stream, head, req, "Invalid power-link endpoints or scene.", ct);
            return;
        }
        ulong connIndex = interest.Inventory.AllocateFactoryConnectionIndex();

        var saved = new SavedFactoryConnection
        {
            Index = connIndex,
            SceneName = sceneName,
            Type = ac.Type,
            Ports = [.. ac.Ports.Select(pt => new SavedFactoryConnectionPort { Type = pt.Type, Id = pt.Id })]
        };
        interest.Inventory.FactoryConnections.Add(saved);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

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
        if (!interest.Inventory.FactoryConnections.Any(c => c.Index == dc.Index && c.SceneName == sceneName &&
            GetFactoryRegion(c.SceneName) == regionName))
        {
            await RejectFactoryOpAsync(stream, head, req, "Connection not found in this scene.", ct);
            return;
        }
        interest.Inventory.FactoryConnections.RemoveAll(c => c.Index == dc.Index && c.SceneName == sceneName);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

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

    private async Task AdvanceQuestsAfterFactoryOpAsync(
        Stream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var roleInfo = BuildRoleBaseInfo(interest);
        var aggregate = new MissionUpdateResult();

        aggregate.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory, _tables.Missions, _levelData, roleInfo, _tables));
        aggregate.AbsorbChild(interest.Missions.EvaluateItemConditions(interest.Inventory, _tables.Missions, roleInfo));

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
