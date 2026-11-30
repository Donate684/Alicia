using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private ScFactorySyncContext BuildClientBootstrapContext(SceneInterestManager interest)
    {
        var context = BuildHomeFactoryCompatibilityContext(interest);
        // SyncFactoryContext force-calibrates the native factory timer. Its origin
        // must match the epoch-millisecond timestamps on queued modify packets.
        context.Tms = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        // TAlpha selects the fallback world test01 for these non-main regions,
        // independently of context.CurrentRegion. Project scenes into that one
        // wire world; retain logical regions for server validation/power/saves.
        var world = context.Regions[0];
        // Per-region inventory roots are server bookkeeping, not physical hubs.
        var physical = interest.Inventory.FactoryNodes.Where(n => n.RepairId.Length > 0).Select(n => n.NodeId).ToHashSet();
        world.Nodes.RemoveAll(n => n.NodeId != 1 && !physical.Contains(n.NodeId) && _tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub);
        var regions = interest.Inventory.FactoryNodes.Select(n => GetFactoryRegion(n.SceneName))
            .Where(r => r != null && r != HomeFactoryRegion).Distinct().Order(StringComparer.Ordinal);
        foreach (string? region in regions)
        {
            var source = _tables.FactoryRegions[region!];
            var authored = _levelData.GetScene(source.LevelId)?.FactoryRegions.FirstOrDefault(r => r.RegionId == region);
            if (authored == null) throw new InvalidDataException($"Missing factory geometry for {region}.");
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            world.Scenes.Add(new()
            {
                Name = source.LevelId,
                Level = authored.BuildableRange.Select(r => r.Level).DefaultIfEmpty(1).Min(),
                // MainMesh is protected main-base land: original enemy AI uses
                // it to force return/heal. External construction bounds belong
                // to the scene's authored terrain and must not become main land.
                MainMesh = authored.BuildableRange.Where(r => authored.IsMainRegion && r.Level <= 1).Select(r => new ScdFactoryRectInt
                    { X = r.X, Y = r.Y, W = r.Width, H = r.Height }).ToList(),
                Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == source.LevelId).Select(BuildSyncConnection).ToList(),
                Bandwidth = new() { Current = nodes.Sum(n => _tables.GetFactoryNodeDefinition(n.TemplateId).Building.Bandwidth) }
            });
        }
        var activeNodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) ==
            (GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion)).ToList();
        world.Blackboard = BuildFactoryBlackboard(activeNodes,
            FactoryPowerGraph.Evaluate(activeNodes, interest.Inventory.FactoryConnections, _tables));
        return context;
    }
}
