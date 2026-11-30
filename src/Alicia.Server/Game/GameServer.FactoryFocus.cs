using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleFactoryFocusAsync(Stream stream, byte[] body, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsFactoryHsFb>(new MemoryStream(body));
        var reply = BuildMiningFeedback(interest, request);
        await SendPacketAsync(stream, CmdId.ScFactoryHs, head.UpSeqId, reply, ct);
        // UI initialization emits the real client guide event; focus alone must never complete it.
    }
    private ScFactoryHs BuildMiningFeedback(SceneInterestManager interest, CsFactoryHsFb request)
    {
        var reply = new ScFactoryHs { Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds() };
        string? region = GetFactoryRegion(interest.CurrentScene);
        if (!request.Undo && region != null && (request.Name.Length == 0 || request.Name == region || request.Name == ClientBootstrapRegionName))
        {
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
            foreach (var node in nodes.Where(n => n.SceneName == interest.CurrentScene && request.NodeIdList.Contains(n.NodeId) &&
                _tables.FactoryMiners.ContainsKey(n.TemplateId)))
            {
                var wire = FactoryNodeBuilder.Build(node, _tables, power.PoweredNodes.Contains(node.NodeId));
                bool active = !node.Disabled && power.PoweredNodes.Contains(node.NodeId) && power.Consumption <= power.Generation &&
                    !FactoryMining.Blocked(node, _tables);
                reply.FbList.Add(new() { ComponentId = wire.ComponentPos[16], Collector = new()
                {
                    // Reconstructed simulation remains60 frames/s; native UI consumes work per millisecond.
                    ProgressIncrPerMs = active ? FactoryMining.WireRate(_tables.FactoryMiners[node.TemplateId].Speed, _tables) : 0,
                    CurrentProgress = FactoryMining.WireProgress(node.Machine?.Progress ?? 0, _tables)
                } });
                reply.FbList.Add(new() { ComponentId = wire.ComponentPos[26], CacheTransport = new() });
            }
        }
        return reply;
    }

    private async Task SyncMiningFeedbackAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var ids = interest.Inventory.FactoryNodes.Where(n => n.SceneName == interest.CurrentScene &&
            _tables.FactoryMiners.ContainsKey(n.TemplateId)).Select(n => n.NodeId).ToList();
        if (ids.Count == 0) return;
        var reply = BuildMiningFeedback(interest, new() { NodeIdList = ids });
        await SendPacketAsync(stream, CmdId.ScFactoryHs, Interlocked.Increment(ref _serverNotifySeqId), reply, ct);
    }

}
