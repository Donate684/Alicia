using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SectorRelayTowerTests
{
    private const string Gate = "map01_lv001_power_gate_2";

    [Fact]
    public void SectorRelay_UsesRealTypeInstKeyAndInteractive_WithoutInventingPowerOrComponents()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
        var gate = Assert.Single(inventory.FactoryNodes, n => n.InstKey == Gate);
        Assert.Equal("power_gate_1", gate.TemplateId);
        Assert.Equal(19, tables.FactoryBuildings[gate.TemplateId].Type);
        Assert.Equal(20, (int)tables.GetFactoryNodeDefinition(gate.TemplateId).Kind);
        Assert.Equal((-420, 143, 2), (gate.GridX, gate.GridY, gate.Direction));
        Assert.Equal(757.62f, gate.WorldPosition!.X, 2);
        Assert.Equal(97.6898956f, gate.WorldPosition.Y, 4);
        Assert.Equal(209.02f, gate.WorldPosition.Z, 2);
        Assert.Equal("int_fac_power_gate_1", gate.InteractiveTemplateId);
        Assert.False(tables.FactoryBuildings[gate.TemplateId].CanDelete);
        var wire = FactoryNodeBuilder.Build(gate, tables, false);
        using var stream = new MemoryStream(); Serializer.Serialize(stream, wire); stream.Position = 0;
        var actual = Serializer.Deserialize<ScdFactorySyncNode>(stream);
        Assert.Equal(20, actual.NodeType);
        Assert.Equal(Gate, actual.DynamicProperty!.Values[2].StringValue);
        Assert.Equal(950003UL, actual.InteractiveObject!.ObjectId);
        Assert.Equal(2, actual.Transform!.Mesh!.Points.Count);
        Assert.Empty(actual.Components); // No PowerGate component exists in the original component enum.
        Assert.Equal(0, FactoryPowerGraph.GetGeneration(gate, tables));
        Assert.Empty(inventory.FactoryItems);
        Assert.Empty(inventory.UnlockedTechnologies);
        Assert.Contains("USER-APPROVED RECONSTRUCTION", tables.FactorySceneNodes.Single(n => n.InstKey == Gate).Provenance);
    }

    [Fact]
    public void SectorRelay_ReconnectAndBootstrapPreserveStableIdsAndExistingPlayerBuildings()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new() { NextFactoryNodeId = 43, FactoryNodes = [new() { NodeId = 42, TemplateId = "power_pole_2",
            SceneName = "map01_lv001", GridX = 5, GridY = 6, WorldPosition = new() { X = 332.62f, Y = 115.21f, Z = 346.02f },
            InteractiveObjectId = 1000042, InteractiveTemplateId = "int_fac_powerpole_large" }] }, tables);
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
        uint gateId = inventory.FactoryNodes.Single(n => n.InstKey == Gate).NodeId;
        var saved = inventory.ExportSave(); inventory.LoadFromSave(saved, tables);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001").Changed);
        Assert.Equal(gateId, Assert.Single(inventory.FactoryNodes, n => n.InstKey == Gate).NodeId);
        Assert.Equal((5, 6), (inventory.FactoryNodes.Single(n => n.NodeId == 42).GridX, inventory.FactoryNodes.Single(n => n.NodeId == 42).GridY));
        Assert.Equal(inventory.FactoryNodes.Count, inventory.FactoryNodes.Select(n => n.NodeId).Distinct().Count());
        var interest = new SceneInterestManager();
        interest.TransitionToScene("map01_lv001", 21, new(736.2577f, 100.1166f, 229.17908f), new());
        interest.Inventory.LoadFromSave(inventory.ExportSave(), tables);
        var visible = interest.InitializeScene(levels.GetScene("map01_lv001"), "map01_lv001", 21, interest.Position, interest.Rotation, false);
        Assert.Contains(visible.Interactives, n => n.CommonInfo!.Id == 950003 && n.CommonInfo.TemplateId == "int_fac_power_gate_1");
    }
}
