using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private string? GetFactoryRegion(string sceneName) => _tables.GetFactoryRegion(sceneName, _levelData.GetScene(sceneName));

    private Task RejectFactoryOpAsync(NetworkStream stream, CsHead head, CsFactoryOp request, string message, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType,
                RetCode = (int)FactoryOpRetCode.Fail, ErrMessage = message }, ct);

    private ScFactorySyncContext BuildFactorySyncContext(SceneInterestManager interest)
    {
        var bootstrap = FactoryBootstrap.Ensure(interest.Inventory, _tables, _levelData, interest.CurrentScene);
        if (bootstrap.Changed) PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        var context = new ScFactorySyncContext
        {
            Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            CurrentRegion = GetFactoryRegion(interest.CurrentScene) ?? bootstrap.HomeRegion,
            Quickbars = interest.Inventory.BuildFactoryQuickbars()
        };
        foreach (var region in _tables.FactoryRegions.Values.OrderBy(r => r.RegionId, StringComparer.Ordinal))
        {
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region.RegionId)
                .OrderBy(n => _tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub ? 0 : 1)
                .ThenBy(n => n.NodeId).ToList();
            // Regions with no initialized inventory root must not be advertised to the Alpha client.
            if (nodes.Count == 0) continue;
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
            var map = _tables.FactoryMapRegions.GetValueOrDefault(region.LevelId)?.List.OrderBy(e => e.Level).FirstOrDefault();
            context.Regions.Add(new ScdFactorySyncRegion
            {
                Name = region.RegionId,
                Blackboard = BuildFactoryBlackboard(nodes, power),
                Nodes = nodes.Select(n => FactoryNodeBuilder.Build(n, _tables, power.PoweredNodes.Contains(n.NodeId))).ToList(),
                Scenes = [new ScdFactorySyncScene
                {
                    Name = region.LevelId,
                    Level = map?.Level ?? 1,
                    MainMesh = map == null ? (_levelData.GetScene(region.LevelId)?.FactoryRegions
                        .Where(r => r.RegionId == region.RegionId).SelectMany(r => r.BuildableRange)
                        .Where(r => r.Level == 1).Select(r => new ScdFactoryRectInt { X = r.X, Y = r.Y, W = r.Width, H = r.Height }).ToList() ?? [])
                        : [new() { X = map.PosX, Y = map.PosY, W = map.RangeW, H = map.RangeH }],
                    Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == region.LevelId).Select(BuildSyncConnection).ToList(),
                    Bandwidth = new()
                }]
            });
        }
        return context;
    }

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(List<SavedFactoryNode> nodes, FactoryPowerState power) => new()
    {
        InventoryNodeId = nodes.FirstOrDefault(n => _tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub)?.NodeId ?? 0,
        Power = new()
        {
            PowerGen = power.Generation, PowerCost = power.Consumption,
            PowerSaveMax = nodes.Sum(n => _tables.FactoryHubs.GetValueOrDefault(n.TemplateId)?.PowerStorageCapacity ?? 0),
            PowerSaveCurrent = 0, IsStopByPower = power.Consumption > power.Generation
        }
    };

    private async Task SyncFactoryPowerAsync(NetworkStream stream, SceneInterestManager interest, string region, CancellationToken ct)
    {
        var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
        var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionComponents, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionComponents
            {
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Name = region,
                Components = nodes.SelectMany(n => FactoryNodeBuilder.Build(n, _tables, power.PoweredNodes.Contains(n.NodeId)).Components).ToList()
            }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyContext, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyContext
            {
                Tms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), CurrentRegion = region,
                Regions = [new() { Name = region, Blackboard = BuildFactoryBlackboard(nodes, power) }]
            }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
    }

    internal static ScdFactorySyncSceneConnection BuildSyncConnection(SavedFactoryConnection connection) => new()
    {
        Index = connection.Index, Type = connection.Type,
        Ports = connection.Ports.Select(p => new ScdFactorySyncSceneConnectionPort { Type = p.Type, Id = p.Id }).ToList()
    };
}
