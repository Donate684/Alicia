using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryVisualGeometryTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void NativeRectangleConsumer_GetsBothAxes_ForEveryImplementedBuilding(int direction)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        foreach (var (template, definition) in tables.FactoryNodeDefinitions.Where(p => p.Value.Kind != FactoryNodeKind.BoxConveyor))
        {
            var node = FactoryNodeBuilder.Build(new() { NodeId = 7, TemplateId = template, SceneName = "map01_lv002",
                GridX = -200, GridY = -201, Direction = direction }, tables, false);
            using var bytes = new MemoryStream(); Serializer.Serialize(bytes, node); bytes.Position = 0;
            node = Serializer.Deserialize<ScdFactorySyncNode>(bytes);
            var mesh = node.Transform!.Mesh!;
            // Original RemoteFactoryPredictor._FillBuildingInfo (2387F0F..238800F)
            // interprets Rect points[0] and points[1] as opposite corners, not a polygon.
            Assert.Equal(0, mesh.MeshType);
            Assert.Equal(2, mesh.Points.Count);
            int nativeWidth = Math.Abs(mesh.Points[1].X - mesh.Points[0].X) + 1;
            int nativeHeight = Math.Abs(mesh.Points[1].Y - mesh.Points[0].Y) + 1;
            Assert.True(nativeWidth > 0 && nativeHeight > 0, template + " has no native terrain sampling area");
            Assert.Equal(direction % 2 == 0 ? definition.Building.Range!.Width : definition.Building.Range!.Height, nativeWidth);
            Assert.Equal(direction % 2 == 0 ? definition.Building.Range!.Height : definition.Building.Range!.Width, nativeHeight);
        }
    }

    [Fact]
    public void AcceptedStoragePlacement_HasNineTerrainSamples_AndSurvivesSaveReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        // The fresh report accepted node7, direction3, grid(-200,-201).
        // Its former polygon began (-200,-201),(-197,-201): the native Rect was4x1.
        var saved = new SavedFactoryNode { NodeId = 7, TemplateId = "storager_1", SceneName = "map01_lv002",
            GridX = -200, GridY = -201, Direction = 3, Width = 3, Height = 3,
            WorldPosition = new() { X = 278.9f, Y = 26.403175f, Z = 12.75f } };
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { FactoryNodes = [saved] }, tables);
        var reloaded = new InventoryManager(); reloaded.LoadFromSave(inventory.ExportSave(), tables);
        var node = FactoryNodeBuilder.Build(Assert.Single(reloaded.FactoryNodes), tables, false);
        var points = node.Transform!.Mesh!.Points;
        Assert.Equal((-202, -201), (points[0].X, points[0].Y));
        Assert.Equal((-200, -199), (points[1].X, points[1].Y));
        int samples = 0;
        // GridMath.TwoPointToRect RVA23AF540 adds1 before the exclusive height loops.
        for (int y = points[0].Y; y <= points[1].Y; y++)
        for (int x = points[0].X; x <= points[1].X; x++) samples++;
        Assert.Equal(9, samples);
        Assert.Equal(7u, node.NodeId);
        Assert.Equal(278.9f, node.Transform.WorldPosition!.X);
    }
}
