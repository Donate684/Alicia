using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public partial class GameServer
{
    private const string DefaultFactoryRegion = "test01";

    private async Task HandleFactoryOpAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFactoryOp>(ms);
        string regionName = string.IsNullOrEmpty(req.Name) ? DefaultFactoryRegion : req.Name;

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
        NetworkStream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var p = req.Place!;
        string sceneName = string.IsNullOrEmpty(p.SceneName) ? interest.CurrentScene : p.SceneName;
        string itemId = _tables.TryGetBuildingItemId(p.TemplateId, out var mapped)
            ? mapped
            : $"item_port_{p.TemplateId}";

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

        _tables.FactoryBuildings.TryGetValue(p.TemplateId, out var def);
        uint nodeId = interest.Inventory.AllocateFactoryNodeId();
        var worldPos = p.InteractiveParam?.Position ?? interest.Position;
        var worldRot = p.InteractiveParam?.Rotation;

        var saved = new SavedFactoryNode
        {
            NodeId = nodeId,
            NodeType = ResolveFcNodeType(p.TemplateId, def),
            TemplateId = p.TemplateId,
            SceneName = sceneName,
            GridX = p.Position?.X ?? 0,
            GridY = p.Position?.Y ?? 0,
            Direction = p.Direction,
            Width = Math.Max(1, def?.Range?.Width ?? 3),
            Height = Math.Max(1, def?.Range?.Height ?? 3),
            WorldPosition = new SavedVector3 { X = worldPos.X, Y = worldPos.Y, Z = worldPos.Z },
            WorldRotation = worldRot != null ? new SavedVector3 { X = worldRot.X, Y = worldRot.Y, Z = worldRot.Z } : null
        };
        interest.Inventory.FactoryNodes.Add(saved);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        OnLog?.Invoke("INFO", "Factory",
            $"Placed '{p.TemplateId}' nodeId={nodeId} scene={sceneName} grid=({saved.GridX},{saved.GridY}) pos=({worldPos.X:F2},{worldPos.Y:F2},{worldPos.Z:F2})");

        await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
            InventoryManager.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionNodes
            {
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Name = regionName,
                Nodes = [BuildSyncNode(saved)]
            }, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Place = new ScdFactoryOpRetPlace { NodeId = nodeId }
        }, ct);

        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, p.TemplateId, ct);
    }

    private async Task HandleFactoryDismantleAsync(
        NetworkStream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        uint nodeId = req.Dismantle!.NodeId;
        var node = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.NodeId == nodeId);
        if (node == null)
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
        var removedConnIds = interest.Inventory.FactoryConnections
            .Where(c => c.Ports.Any(pt => pt.Id == nodeId))
            .Select(c => c.Index)
            .ToList();
        if (removedConnIds.Count > 0)
            interest.Inventory.FactoryConnections.RemoveAll(c => removedConnIds.Contains(c.Index));

        string itemId = _tables.TryGetBuildingItemId(node.TemplateId, out var mapped)
            ? mapped
            : $"item_port_{node.TemplateId}";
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
                    Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    Name = regionName,
                    SceneName = node.SceneName,
                    Level = 1,
                    RemoveConnections = removedConnIds
                }, ct);
        }

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionNodes, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionNodes
            {
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Name = regionName,
                RemoveNodes = [nodeId]
            }, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            Dismantle = new ScdFactoryOpRetDismantle()
        }, ct);
    }

    private async Task HandleFactoryAddConnectionAsync(
        NetworkStream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var ac = req.AddConnection!;
        string sceneName = string.IsNullOrEmpty(ac.SceneName) ? interest.CurrentScene : ac.SceneName;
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
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Name = regionName,
                SceneName = sceneName,
                Level = 1,
                Connections = [BuildSyncConnection(saved)]
            }, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            AddConnection = new ScdFactoryOpRetAddConnection { Index = connIndex }
        }, ct);

        await AdvanceQuestsAfterFactoryOpAsync(stream, interest, null, ct);
    }

    private async Task HandleFactoryDelConnectionAsync(
        NetworkStream stream,
        CsHead head,
        SceneInterestManager interest,
        CsFactoryOp req,
        string regionName,
        CancellationToken ct)
    {
        var dc = req.DelConnection!;
        string sceneName = string.IsNullOrEmpty(dc.SceneName) ? interest.CurrentScene : dc.SceneName;
        interest.Inventory.FactoryConnections.RemoveAll(c => c.Index == dc.Index);
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());

        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionScene, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionScene
            {
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Name = regionName,
                SceneName = sceneName,
                Level = 1,
                RemoveConnections = [dc.Index]
            }, ct);

        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFlushSync(), ct);

        await SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId, new ScFactoryOpRet
        {
            Index = req.Index,
            RetCode = (int)FactoryOpRetCode.Ok,
            OpType = req.OpType,
            DelConnection = new ScdFactoryOpRetDelConnection()
        }, ct);
    }

    private async Task AdvanceQuestsAfterFactoryOpAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        string? placedTemplateId,
        CancellationToken ct)
    {
        var roleInfo = BuildRoleBaseInfo(interest);
        var aggregate = new MissionUpdateResult();

        if (string.Equals(placedTemplateId, "power_pole_2", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#110"))
        {
            interest.Missions.MarkGuideGroupCompleted("guide_group_ppole_qkbar");
            aggregate.AbsorbChild(interest.Missions.EvaluateGuideConditions("guide_group_ppole_qkbar", _tables.Missions, roleInfo));
        }

        aggregate.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory, _tables.Missions, _levelData, roleInfo));
        aggregate.AbsorbChild(interest.Missions.EvaluateItemConditions(interest.Inventory, _tables.Missions, roleInfo));

        if (aggregate.HasAnyChange)
            await DispatchMissionUpdateNotificationsAsync(stream, interest, aggregate, sendReplyAsNotify: true, ct);
    }

    internal static ScdFactorySyncNode BuildSyncNode(SavedFactoryNode n)
    {
        int x1 = n.GridX + Math.Max(1, n.Width);
        int y1 = n.GridY + Math.Max(1, n.Height);
        var node = new ScdFactorySyncNode
        {
            NodeId = n.NodeId,
            NodeType = n.NodeType,
            TemplateId = n.TemplateId,
            IsDeactive = false,
            Transform = new ScdFactorySyncTransform
            {
                Position = new ScdFactoryVector2Int(n.GridX, n.GridY),
                Direction = n.Direction,
                SceneName = n.SceneName,
                Mesh = new ScdFactorySyncMesh
                {
                    MeshType = 0,
                    Points =
                    [
                        new ScdFactoryVector2Int(n.GridX, n.GridY),
                        new ScdFactoryVector2Int(x1, n.GridY),
                        new ScdFactoryVector2Int(x1, y1),
                        new ScdFactoryVector2Int(n.GridX, y1)
                    ]
                },
                WorldPosition = n.WorldPosition != null
                    ? new Vector(n.WorldPosition.X, n.WorldPosition.Y, n.WorldPosition.Z)
                    : null,
                WorldRotation = n.WorldRotation != null
                    ? new Vector(n.WorldRotation.X, n.WorldRotation.Y, n.WorldRotation.Z)
                    : null
            }
        };

        if (n.TemplateId.Contains("power_pole", StringComparison.OrdinalIgnoreCase))
        {
            uint cptId = n.NodeId * 100 + 1;
            node.ComponentPos[20] = cptId;
            node.Components.Add(new ScdFactorySyncComponent
            {
                ComponentId = cptId,
                ComponentType = 20,
                PowerPole = new ScdFactorySyncComponentPowerPole { InPower = true }
            });
        }
        return node;
    }

    private static int ResolveFcNodeType(string templateId, FactoryBuildingDef? def)
    {
        if (templateId.Contains("power_pole", StringComparison.OrdinalIgnoreCase)) return 5; // FCNodeType.PowerPole
        if (templateId.Contains("sp_hub", StringComparison.OrdinalIgnoreCase)) return 1;     // FCNodeType.Hub
        return def?.Type switch
        {
            2 => 5,   // FacBuildingType.PowerPole -> FCNodeType.PowerPole
            6 => 3,   // FacBuildingType.MachineCrafter -> FCNodeType.Producer
            8 => 2,   // FacBuildingType.Miner -> FCNodeType.Collector
            18 => 4,  // FacBuildingType.PowerStation -> FCNodeType.BurnPower
            _ => 5
        };
    }

    internal static ScdFactorySyncSceneConnection BuildSyncConnection(SavedFactoryConnection c) => new()
    {
        Index = c.Index,
        Type = c.Type,
        Ports = [.. c.Ports.Select(p => new ScdFactorySyncSceneConnectionPort { Type = p.Type, Id = p.Id })]
    };
}
