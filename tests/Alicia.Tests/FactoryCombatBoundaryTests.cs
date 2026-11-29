using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryCombatBoundaryTests
{
    [Fact]
    public void ExternalBuildableBounds_DoNotBecomeMainFactoryLand_AtRecordedResettingEnemies()
    {
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var authored = Assert.Single(scene.FactoryRegions, r => r.RegionId == "region_301");
        Assert.False(authored.IsMainRegion);
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, tables.GetSceneId(scene.SceneId), new(251.255f,33.283f,128.969f), new());
        FactoryBootstrap.Ensure(interest.Inventory, tables, levels, scene.SceneId);
        interest.Inventory.FactoryNodes.Add(new() { NodeId = interest.Inventory.AllocateFactoryNodeId(),
            TemplateId = "storager_1", SceneName = scene.SceneId, GridX = -203, GridY = -201 });
        var context = (ScFactorySyncContext)typeof(GameServer).GetMethod("BuildClientBootstrapContext", flags)!.Invoke(server, [interest])!;
        var world = Assert.Single(context.Regions);
        var wire = Assert.Single(world.Scenes, s => s.Name == scene.SceneId);
        foreach (ulong id in new ulong[] { 258, 560 })
        {
            var enemy = scene.EnemiesById[id];
            int x = (int)Math.Floor(enemy.Position.X - authored.Position.X);
            int y = (int)Math.Floor(enemy.Position.Z - authored.Position.Z);
            Assert.Contains(authored.BuildableRange, r => x >= r.X && x < r.X+r.Width && y >= r.Y && y < r.Y+r.Height);
            // Native IsWorldPositionInMainRegion uses the scene's main rectangles;
            // FSM CheckActorStatus8 forces return/heal when this contains an enemy.
            Assert.DoesNotContain(wire.MainMesh, r => x >= r.X && x < r.X+r.W && y >= r.Y && y < r.Y+r.H);
        }
        Assert.Contains(world.Nodes, n => n.TemplateId == "storager_1" && n.Transform!.SceneName == scene.SceneId);
        Assert.NotEmpty(Assert.Single(world.Scenes, s => s.Name == "map01_lv001").MainMesh);
        // Preserve genuine authored main territory; do not disable all base protection.
        authored.IsMainRegion = true;
        var mainContext = (ScFactorySyncContext)typeof(GameServer).GetMethod("BuildClientBootstrapContext", flags)!.Invoke(server, [interest])!;
        Assert.NotEmpty(Assert.Single(Assert.Single(mainContext.Regions).Scenes, s => s.Name == scene.SceneId).MainMesh);
    }
}
