using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private ScFactorySyncContext BuildClientBootstrapContext(SceneInterestManager interest)
    {
        var context = BuildHomeFactoryCompatibilityContext(interest);
        // Retain the verified home bootstrap layout, partition every other region
        // by its authored scene instead of mixing its nodes into test01.
        context.Regions[0].Nodes.RemoveAll(n => n.NodeId != 1 &&
            interest.Inventory.FactoryNodes.Any(s => s.NodeId == n.NodeId && GetFactoryRegion(s.SceneName) != HomeFactoryRegion));
        var regions = interest.Inventory.FactoryNodes.Select(n => GetFactoryRegion(n.SceneName))
            .Where(r => r != null && r != HomeFactoryRegion).Distinct().Order(StringComparer.Ordinal);
        foreach (string? region in regions)
        {
            var source = _tables.FactoryRegions[region!];
            var authored = _levelData.GetScene(source.LevelId)?.FactoryRegions.FirstOrDefault(r => r.RegionId == region);
            if (authored == null) throw new InvalidDataException($"Missing factory geometry for {region}.");
            var nodes = interest.Inventory.FactoryNodes.Where(n => GetFactoryRegion(n.SceneName) == region).ToList();
            var power = FactoryPowerGraph.Evaluate(nodes, interest.Inventory.FactoryConnections, _tables);
            context.Regions.Add(new()
            {
                Name = ToFactoryWireRegion(region!), Blackboard = BuildFactoryBlackboard(nodes, power),
                Nodes = nodes.Select(n => FactoryNodeBuilder.Build(n, _tables, power.PoweredNodes.Contains(n.NodeId))).ToList(),
                Scenes = [new()
                {
                    Name = source.LevelId,
                    Level = authored.BuildableRange.Select(r => r.Level).DefaultIfEmpty(1).Min(),
                    MainMesh = authored.BuildableRange.Where(r => r.Level <= 1).Select(r => new ScdFactoryRectInt
                        { X = r.X, Y = r.Y, W = r.Width, H = r.Height }).ToList(),
                    Connections = interest.Inventory.FactoryConnections.Where(c => c.SceneName == source.LevelId).Select(BuildSyncConnection).ToList(),
                    Bandwidth = new() { Current = nodes.Sum(n => _tables.GetFactoryNodeDefinition(n.TemplateId).Building.Bandwidth) }
                }]
            });
        }
        context.CurrentRegion = ToFactoryWireRegion(GetFactoryRegion(interest.CurrentScene) ?? HomeFactoryRegion!);
        return context;
    }
}
