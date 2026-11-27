using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryPowerTests
{
    [Fact]
    public void FactoryBootstrap_CreatesInventoryRoots_Once_AndPreservesSavedNodes()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        var first = FactoryBootstrap.Ensure(inventory, tables, levels);
        Assert.True(first.Changed);
        Assert.Equal("region_102", first.HomeRegion);
        var root = Assert.Single(inventory.FactoryNodes);
        Assert.Equal(FactoryNodeKind.Hub, tables.GetFactoryNodeDefinition(root.TemplateId).Kind);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels).Changed);
        Assert.Same(root, Assert.Single(inventory.FactoryNodes));
        inventory.FactoryNodes.Add(Node(inventory.AllocateFactoryNodeId(), "power_pole_2"));
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.False(FactoryBootstrap.Ensure(restored, tables, levels).Changed);
        Assert.Equal(2, restored.FactoryNodes.Count);
        Assert.True(FactoryBootstrap.Ensure(restored, tables, levels, "map01_lv002").Changed);
        Assert.Contains(restored.FactoryNodes, n => n.SceneName == "map01_lv002" && n.NodeType == (int)FactoryNodeKind.Hub);
    }

    private static SavedFactoryNode Node(uint id, string template, string scene = "map01_lv001") =>
        new() { NodeId = id, TemplateId = template, SceneName = scene };

    private static SavedFactoryConnection Link(ulong index, uint first, uint second, string scene = "map01_lv001") =>
        new() { Index = index, SceneName = scene, Ports = [new() { Id = first }, new() { Id = second }] };

    [Fact]
    public void PowerGraph_ConnectDisconnectAndDismantle_RecomputeSupplyReachability()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var nodes = new List<SavedFactoryNode>
        {
            Node(1, "sp_hub_1"), Node(2, "power_pole_2"), Node(3, "power_pole_2"),
            Node(4, "component_mc_1"), Node(5, "power_pole_1")
        };
        var connections = new List<SavedFactoryConnection> { Link(1, 1, 2), Link(2, 2, 3), Link(3, 3, 4) };
        var connected = FactoryPowerGraph.Evaluate(nodes, connections, tables);
        Assert.True(connected.PoweredNodes.SetEquals(new uint[] { 1, 2, 3, 4 }));
        Assert.Equal(100, connected.Generation);
        Assert.Equal(tables.FactoryBuildings["component_mc_1"].PowerConsume, connected.Consumption);

        // Closing a cycle and adding duplicate links must not loop or double-count supply.
        connections.Add(Link(4, 1, 3));
        connections.Add(Link(5, 1, 2));
        Assert.Equal(100, FactoryPowerGraph.Evaluate(nodes, connections, tables).Generation);
        connections.RemoveAll(c => c.Ports.Any(p => p.Id == 1));
        Assert.True(FactoryPowerGraph.Evaluate(nodes, connections, tables).PoweredNodes.SetEquals(new uint[] { 1 }));

        connections.Add(Link(6, 1, 2));
        nodes.RemoveAll(n => n.NodeId == 2);
        // Orphan links after dismantling must not connect across the removed relay.
        Assert.True(FactoryPowerGraph.Evaluate(nodes, connections, tables).PoweredNodes.SetEquals(new uint[] { 1 }));
        nodes.RemoveAll(n => n.NodeId == 1);
        Assert.Empty(FactoryPowerGraph.Evaluate(nodes, connections, tables).PoweredNodes);
    }

    [Fact]
    public void PowerGraph_RejectsCrossSceneAndDanglingEdges_AndUnfuelledGenerator()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var nodes = new[] { Node(1, "sp_hub_1"), Node(2, "power_pole_2", "map01_lv002"), Node(3, "power_station_1") };
        var state = FactoryPowerGraph.Evaluate(nodes, [Link(1, 1, 2), Link(2, 1, 999), Link(3, 2, 3)], tables);
        Assert.True(state.PoweredNodes.SetEquals(new uint[] { 1 }));
        Assert.Equal(FactoryNodeKind.BurnPower, tables.GetFactoryNodeDefinition("power_station_1").Kind);
        Assert.Equal(0, FactoryPowerGraph.GetGeneration(nodes[2], tables));
        nodes[2].CurrentBurnItemId = "invalid_fuel";
        nodes[2].RemainingBurnProgress = 100;
        Assert.Equal(0, FactoryPowerGraph.GetGeneration(nodes[2], tables));
        nodes[2].CurrentBurnItemId = "item_originium_ore";
        Assert.Equal(tables.FactoryPowerStations["power_station_1"].PowerProvide, FactoryPowerGraph.GetGeneration(nodes[2], tables));
        nodes[2].RemainingBurnProgress = 0;
        Assert.Equal(0, FactoryPowerGraph.GetGeneration(nodes[2], tables));
    }

    [Fact]
    public void Builder_UsesTableCategoryFootprintAndPorts_InsteadOfSavedTypeOrTemplateHeuristics()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var original = tables.GetFactoryNodeDefinition("power_pole_2");
        tables.FactoryNodeDefinitions["renamed_template"] = original;
        var saved = Node(7, "renamed_template");
        saved.NodeType = 999;
        saved.Width = 99;
        var node = FactoryNodeBuilder.Build(saved, tables, inPower: false);
        Assert.Equal((int)FactoryNodeKind.PowerPole, node.NodeType);
        Assert.Equal(3, node.Transform!.Mesh!.Points[1].X);
        var component = Assert.Single(node.Components);
        Assert.Equal(701u, component.ComponentId);
        Assert.Equal(701u, node.ComponentPos[20]);
        Assert.False(component.PowerPole!.InPower);
        Assert.True(FactoryNodeBuilder.Build(saved, tables, inPower: true).Components[0].PowerPole!.InPower);
        var hub = FactoryNodeBuilder.Build(Node(8, "sp_hub_1"), tables, true);
        Assert.NotNull(hub.Transform!.BcPortIn);
        Assert.Equal(tables.FactoryBuildings["sp_hub_1"].InputPorts[0].Point.X, hub.Transform.BcPortIn!.Position!.X);
        Assert.Equal(hub.Components.Count, hub.Components.Select(c => c.ComponentId).Distinct().Count());
        Assert.DoesNotContain(hub.Components, c => c.ComponentId == component.ComponentId);
        Assert.Throws<NotSupportedException>(() => FactoryNodeBuilder.Build(Node(10, "unknown_power_pole"), tables, false));

        using var stream = new MemoryStream();
        Assert.Empty(hub.Components);
        Serializer.Serialize(stream, FactoryNodeBuilder.Build(saved, tables, inPower: true));
        stream.Position = 0;
        var restored = Serializer.Deserialize<Alicia.Core.Network.Packets.ScdFactorySyncNode>(stream);
        Assert.Contains(restored.Components, c => c.PowerPole?.InPower == true);
    }

    [Fact]
    public void PowerGraph_RebuildsFromSavedTopology_AfterReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.FactoryNodes.AddRange([Node(1, "sp_hub_1"), Node(2, "power_pole_2")]);
        inventory.FactoryConnections.Add(Link(1, 1, 2));
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        var power = FactoryPowerGraph.Evaluate(restored.FactoryNodes, restored.FactoryConnections, tables);
        Assert.Contains(2u, power.PoweredNodes);
        restored.FactoryConnections.Clear();
        Assert.DoesNotContain(2u, FactoryPowerGraph.Evaluate(restored.FactoryNodes, restored.FactoryConnections, tables).PoweredNodes);
    }
}
