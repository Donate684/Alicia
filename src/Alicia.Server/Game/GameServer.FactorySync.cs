using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private string? GetFactoryRegion(string sceneName) => _tables.GetFactoryRegion(sceneName, _levelData.GetScene(sceneName));

    private string? HomeFactoryRegion => _tables.FactoryRegions.Values
        .Where(r => _tables.FactoryMapRegions.ContainsKey(r.LevelId))
        .OrderBy(r => r.RegionId, StringComparer.Ordinal).Select(r => r.RegionId).FirstOrDefault();

    private string ToFactoryWireRegion(string region) => _tables.FactoryRegions.ContainsKey(region)
        ? ClientBootstrapRegionName : throw new InvalidDataException($"Unknown logical factory region '{region}'.");
    private Task RejectFactoryOpAsync(Stream stream, CsHead head, CsFactoryOp request, string message, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScFactoryOpRet, head.UpSeqId,
            new ScFactoryOpRet { Index = request.Index, OpType = request.OpType,
                RetCode = (int)FactoryOpRetCode.Fail, ErrMessage = message }, ct);

    private ScFactorySyncContext BuildFactorySyncContext(SceneInterestManager interest)
    {
        var bootstrap = FactoryBootstrap.Ensure(interest.Inventory, _tables, _levelData, interest.CurrentScene);
        bool suppliesChanged = FactoryQuestSupplies.Ensure(interest.Inventory, interest.Missions, _tables, _levelData);
        if (bootstrap.Changed || suppliesChanged) PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        return BuildClientBootstrapContext(interest);
    }

    private ScdFactorySyncBlackboard BuildFactoryBlackboard(List<SavedFactoryNode> nodes, FactoryPowerState power) => new()
    {
        // TAlpha's single wire world has one virtual inventory root; logical
        // scene roots remain in server saves but must not replace this ID.
        InventoryNodeId = 1,
        Power = new()
        {
            PowerGen = power.Generation, PowerCost = power.Consumption,
            PowerSaveMax = nodes.Where(n => n.RepairId.Length == 0).Sum(n => _tables.FactoryHubs.GetValueOrDefault(n.TemplateId)?.PowerStorageCapacity ?? 0),
            PowerSaveCurrent = 0, IsStopByPower = power.Consumption > power.Generation
        }
    };

    private async Task SyncFactoryPowerAsync(Stream stream, SceneInterestManager interest, string region, CancellationToken ct)
    {
        var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
        var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyRegionComponents, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyRegionComponents
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(), Name = ToFactoryWireRegion(region),
                Components = nodes.SelectMany(n => FactoryNodeBuilder.Build(n, _tables, power.PoweredNodes.Contains(n.NodeId)).Components).ToList()
            }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModifyContext, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyContext
            {
                Tms = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds(), CurrentRegion = ToFactoryWireRegion(region),
                Regions = [new() { Name = ToFactoryWireRegion(region), Blackboard = BuildFactoryBlackboard(nodes, power) }]
            }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
        await SyncMiningFeedbackAsync(stream, interest, ct);
    }

    internal static ScdFactorySyncSceneConnection BuildSyncConnection(SavedFactoryConnection connection) => new()
    {
        Index = connection.Index, Type = connection.Type,
        Ports = connection.Ports.Select(p => new ScdFactorySyncSceneConnectionPort { Type = p.Type, Id = p.Id }).ToList()
    };
}
