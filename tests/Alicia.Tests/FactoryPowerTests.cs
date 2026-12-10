using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryPowerTests
{
    // Values captured from the original TAlpha Common.Beyond.dll, 2026-11-27.
    // FCNodeType, FCComponentType, FCComponentPos and protobuf tags are distinct enums.
    [Theory]
    [InlineData("power_pole_2", 11, 17, 22)]
    [InlineData("miner_1", 4, 7, 16)]
    [InlineData("component_mc_1", 5, 8, 17)]
    [InlineData("power_station_1", 10, 16, 21)]
    public void Builder_MatchesNativeNodeComponentAndPositionEnums(
        string template, int nodeType, int componentType, int componentPosition)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var wire = FactoryNodeBuilder.Build(Node(7, template), tables, false);
        Assert.Equal(nodeType, wire.NodeType);
        var component = Assert.Single(wire.Components, c => c.ComponentType == componentType);
        Assert.Equal(componentType, component.ComponentType);
        Assert.Equal(component.ComponentId, wire.ComponentPos[componentPosition]);
    }

    [Fact]
    public void FactoryBootstrap_CreatesInventoryRoots_Once_AndPreservesSavedNodes()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        var first = FactoryBootstrap.Ensure(inventory, tables, levels);
        Assert.True(first.Changed);
        Assert.Equal("region_102", first.HomeRegion);
        var root = Assert.Single(inventory.FactoryNodes, n => tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.Hub && n.RepairId.Length == 0);
        var physical = Assert.Single(inventory.FactoryNodes, n => n.RepairId == "repair_sp_hub_1_1");
        Assert.NotEqual(root.NodeId, physical.NodeId);
        Assert.Equal(0UL, root.InteractiveObjectId);
        Assert.NotEqual(0UL, physical.InteractiveObjectId);
        var source = Assert.Single(inventory.FactoryNodes, n => tables.GetFactoryNodeDefinition(n.TemplateId).Kind == FactoryNodeKind.PowerTerminal);
        Assert.Equal("map01_lv001_power_terminal_1", source.InstKey);
        Assert.Equal("int_fac_power_terminal_1", source.InteractiveTemplateId);
        Assert.Equal((-78, 112), (source.GridX, source.GridY));
        var receiver = Assert.Single(inventory.FactoryNodes, n => n.InstKey == "map01_lv001_power_port_1");
        Assert.Equal((-200, 69), (receiver.GridX, receiver.GridY));
        Assert.False(levels.GetScene(source.SceneName)!.InteractivesById.ContainsKey(source.InteractiveObjectId));
        var sourceWire = FactoryNodeBuilder.Build(source, tables, true);
        Assert.Equal(18, sourceWire.NodeType);
        Assert.Equal(source.InteractiveObjectId, sourceWire.InteractiveObject!.ObjectId);
        Assert.Equal(source.InstKey, sourceWire.DynamicProperty!.Values[2].StringValue);
        Assert.Equal(2, sourceWire.Components.Count);
        var supply = FactoryPowerGraph.Evaluate(inventory.FactoryNodes, [], tables);
        Assert.True(supply.PoweredNodes.Contains(source.NodeId));
        Assert.Equal(100, supply.Generation);
        Assert.Equal(FactoryNodeKind.Hub, tables.GetFactoryNodeDefinition(root.TemplateId).Kind);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels).Changed);
        Assert.Same(root, inventory.FactoryNodes.Single(n => n.NodeId == root.NodeId));
        Assert.Equal(8, inventory.FactoryNodes.Count); // Root, terminal, two receivers, two Sector Relay Towers, physical hub and Assembly Station.
        inventory.FactoryNodes.Add(Node(inventory.AllocateFactoryNodeId(), "power_pole_2"));
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        Assert.True(FactoryBootstrap.Ensure(restored, tables, levels).Changed); // Legacy relay gains its actor binding.
        Assert.False(FactoryBootstrap.Ensure(restored, tables, levels).Changed);
        Assert.Equal(9, restored.FactoryNodes.Count);
        Assert.True(FactoryBootstrap.Ensure(restored, tables, levels, "map01_lv002").Changed);
        Assert.Contains(restored.FactoryNodes, n => n.SceneName == "map01_lv002" && n.NodeType == (int)FactoryNodeKind.Hub);
    }

    private static SavedFactoryNode Node(uint id, string template, string scene = "map01_lv001") =>
        new() { NodeId = id, TemplateId = template, SceneName = scene };

    [Fact]
    public void LegacySourceAndRelay_GetStableInteractiveActors_WithoutSharingPlayerNodes()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var interest = new SceneInterestManager();
        var source = Node(2, "power_port_1");
        source.InstKey = "map01_lv001_power_port_1";
        source.InteractiveObjectId = 950001;
        source.WorldPosition = new() { X = 414.63f, Y = 106, Z = 239.24f };
        var relay = Node(3, "power_pole_2");
        relay.GridX = -102;
        relay.GridY = 97;
        relay.WorldPosition = new() { X = 439, Y = 106, Z = 256 };
        interest.Inventory.LoadFromSave(new InventorySaveState { FactoryNodes = [Node(1, "sp_hub_1"), source, relay] }, tables);
        Assert.True(FactoryBootstrap.Ensure(interest.Inventory, tables, levels).Changed);
        Assert.Equal("power_terminal_1", source.TemplateId);
        Assert.Equal(2u, source.NodeId);
        Assert.Equal((-78, 112), (source.GridX, source.GridY));
        Assert.Equal(414.63f, source.WorldPosition!.X);
        Assert.Equal((-102, 97), (relay.GridX, relay.GridY));
        Assert.Equal("int_fac_powerpole_large", relay.InteractiveTemplateId);
        ulong actorId = relay.InteractiveObjectId;
        Assert.NotEqual(0UL, actorId);
        Assert.False(FactoryBootstrap.Ensure(interest.Inventory, tables, levels).Changed);
        Assert.Equal(actorId, relay.InteractiveObjectId);
        var scene = levels.GetScene("map01_lv001")!;
        Assert.False(scene.InteractivesById.ContainsKey(actorId));
        var spawned = interest.InitializeScene(scene, "map01_lv001", 21, new Vector(430, 106, 250), new Vector());
        var spawnedRelay = Assert.Single(spawned.Interactives, actor => actor.CommonInfo?.Id == actorId);
        AssertFactoryBinding(spawnedRelay, relay.NodeId);
        AssertFactoryBinding(Assert.Single(spawned.Interactives,
            actor => actor.CommonInfo?.Id == source.InteractiveObjectId), source.NodeId);
        var receiver = Node(40, "power_port_1");
        interest.Inventory.FactoryNodes.Add(receiver);
        Assert.DoesNotContain(receiver.NodeId, FactoryPowerGraph.Evaluate(interest.Inventory.FactoryNodes, [], tables).PoweredNodes);
        var other = new SceneInterestManager();
        var otherSpawn = other.InitializeScene(scene, "map01_lv001", 21, new Vector(430, 106, 250), new Vector());
        Assert.DoesNotContain(otherSpawn.Interactives, actor => actor.CommonInfo?.Id == actorId);
        interest.UpdatePosition(scene, new Vector(1000, 1000, 1000), null);
        var returned = interest.UpdatePosition(scene, new Vector(430, 106, 250), null);
        AssertFactoryBinding(Assert.Single(returned.EnterView!.Detail!.InteractiveList,
            actor => actor.CommonInfo?.Id == actorId), relay.NodeId);
        var placed = Node(5, "power_pole_2");
        placed.WorldPosition = new() { X = 440, Y = 106, Z = 256 };
        placed.InteractiveObjectId = 1000005;
        placed.InteractiveTemplateId = "int_fac_powerpole_large";
        // A pre-existing property map must not hide the derived binding on placement.
        interest.UpdateInteractiveProperties(placed.InteractiveObjectId, new Dictionary<string, DynamicParameter>
            { ["is_available"] = new() { RealType = 1, ValueType = 1, ValueBoolList = [true] } });
        AssertFactoryBinding(Assert.Single(interest.RevealFactoryInteractive(placed)!.Detail!.InteractiveList), placed.NodeId);
    }

    private static void AssertFactoryBinding(SceneInteractive actor, uint nodeId)
    {
        // Native OnInit reads an unsigned factory node ID, not the actor or component ID.
        using var stream = new MemoryStream();
        Serializer.Serialize(stream, actor);
        stream.Position = 0;
        var property = Serializer.Deserialize<SceneInteractive>(stream).Properties["factory_inst_id"];
        Assert.Equal(17, property.RealType);
        Assert.Equal(3, property.ValueType);
        Assert.Equal((long)nodeId, Assert.Single(property.ValueIntList));
    }

    private static SavedFactoryConnection Link(ulong index, uint first, uint second, string scene = "map01_lv001") =>
        new() { Index = index, SceneName = scene, Ports = [new() { Id = first }, new() { Id = second }] };

    [Fact]
    public void WarehouseReceiver_PersistsBindingToGateCircuit_AndRequiresAnActualPowerLink()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels);
        var receiver = Assert.Single(inventory.FactoryNodes, n => n.InstKey == "map01_lv001_power_port_1");
        var source = Assert.Single(inventory.FactoryNodes, n => n.TemplateId == "power_terminal_1");
        var scene = levels.GetScene("map01_lv001")!;
        var wire = scene.InteractivesById[70737];
        var gateSwitch = scene.InteractivesById[70693];
        Assert.Contains(gateSwitch.ComponentProperties["ElectricNode"], p => p.Key == "connected_node_list" &&
            p.Value!.ValueArray.Any(v => v.ValueBit64 == (long)wire.LevelLogicId));
        Assert.Equal(wire.LevelLogicId, receiver.LogicTargetId);
        Assert.Equal("int_fac_power_port_1", receiver.InteractiveTemplateId);
        Assert.InRange(Math.Abs(receiver.WorldPosition!.Y - wire.Position.Y), 0, 0.1f);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels).Changed);

        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        receiver = Assert.Single(restored.FactoryNodes, n => n.InstKey == "map01_lv001_power_port_1");
        Assert.Equal(wire.LevelLogicId, receiver.LogicTargetId);
        var unlinked = FactoryPowerGraph.Evaluate(restored.FactoryNodes, [], tables);
        Assert.DoesNotContain(receiver.NodeId, unlinked.PoweredNodes);
        var connection = new SavedFactoryConnection { Index = 1, SceneName = "map01_lv001", Type = 0,
            Ports = [new() { Type = 1, Id = source.NodeId * 100 + 1 },
                new() { Type = 1, Id = receiver.NodeId * 100 + 1 }] };
        var powered = FactoryPowerGraph.Evaluate(restored.FactoryNodes, [connection], tables);
        Assert.Contains(receiver.NodeId, powered.PoweredNodes);
        Assert.Equal(unlinked.Generation, powered.Generation); // A receiver never becomes another generator.
        Assert.DoesNotContain(receiver.NodeId, FactoryPowerGraph.Evaluate(restored.FactoryNodes, [], tables).PoweredNodes);

        using var stream = new MemoryStream();
        Serializer.Serialize(stream, FactoryNodeBuilder.Build(receiver, tables, true));
        stream.Position = 0;
        var packet = Serializer.Deserialize<ScdFactorySyncNode>(stream);
        Assert.Equal(19, packet.NodeType);
        Assert.Equal(receiver.InteractiveObjectId, packet.InteractiveObject!.ObjectId);
        Assert.Equal("map01_lv001_power_port_1", packet.DynamicProperty!.Values[2].StringValue);
        Assert.Equal(70737UL, packet.DynamicProperty.Values[3].UintValue);
        Assert.Null(packet.DynamicProperty.Values[3].StringValue);

        var interest = new SceneInterestManager();
        interest.Inventory.LoadFromSave(restored.ExportSave(), tables);
        var actors = interest.InitializeScene(scene, scene.SceneId, 21,
            new Vector(536.6f, 106, 282), new Vector());
        AssertFactoryBinding(Assert.Single(actors.Interactives,
            a => a.CommonInfo?.Id == receiver.InteractiveObjectId), receiver.NodeId);
        Assert.False(scene.InteractivesById.ContainsKey(receiver.InteractiveObjectId));
    }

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
    public void PowerGraph_ResolvesRelayComponentEvenWhenABeltHasTheSameNodeId()
    {
        const string quarry = "map01_lv003";
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var homeGate = Node(4, "power_gate_1");
        homeGate.InstKey = "map01_lv001_power_gate_2";
        var quarryGate = Node(64, "power_gate_1", quarry);
        quarryGate.InstKey = "map01_lv003_power_gate_1";
        var belt = Node(401, "grid_belt_01");
        belt.Belt = new();
        SavedFactoryNode[] nodes = [Node(1, "sp_hub_1"), homeGate, Node(62, "power_pole_2"),
            quarryGate, Node(129, "power_pole_2", quarry), belt];
        SavedFactoryConnection[] connections = [Link(20, 1, 6201), Link(22, 6201, 401),
            Link(40, 6401, 12901, quarry)];

        var power = FactoryPowerGraph.Evaluate(nodes, connections, tables);
        Assert.Contains(4u, power.PoweredNodes);
        Assert.Contains(64u, power.PoweredNodes);
        Assert.Contains(129u, power.PoweredNodes);
        Assert.DoesNotContain(401u, power.PoweredNodes);
    }

    [Fact]
    public void PowerGraph_SuppliesBothMachinesThatOverlapThePylonRange()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var pylon = Node(38, "power_pole_1");
        pylon.GridX = 43;
        pylon.GridY = -27;
        pylon.Direction = 3;
        var furnace = Node(14, "furnance_1");
        furnace.GridX = 44;
        furnace.GridY = -33;
        furnace.Direction = 3;
        var grinder = Node(15, "grinder_1");
        grinder.GridX = 41;
        grinder.GridY = -22;
        var unwiredRelay = Node(39, "power_pole_2");
        unwiredRelay.GridX = 43;
        unwiredRelay.GridY = -24;

        SavedFactoryNode[] nodes = [Node(1, "sp_hub_1"), pylon, furnace, grinder, unwiredRelay];
        var link = Link(1, 1, 3801);
        var supplied = FactoryPowerGraph.Evaluate(nodes, [link], tables);
        Assert.True(supplied.PoweredNodes.SetEquals(new uint[] { 1, 38, 14, 15 }));
        Assert.Equal(15, supplied.Consumption);

        pylon.GridY--;
        var moved = FactoryPowerGraph.Evaluate(nodes, [link], tables);
        Assert.Contains(furnace.NodeId, moved.PoweredNodes);
        Assert.DoesNotContain(grinder.NodeId, moved.PoweredNodes);
        Assert.Equal(5, moved.Consumption);
        Assert.Equal(0, FactoryPowerGraph.Evaluate(nodes, [], tables).Consumption);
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
        nodes[2].Disabled = true;
        Assert.Equal(0, FactoryPowerGraph.GetGeneration(nodes[2], tables));
        nodes[2].Disabled = false;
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
        Assert.Equal(2, node.Transform!.Mesh!.Points[1].X);
        var component = Assert.Single(node.Components);
        Assert.Equal(701u, component.ComponentId);
        Assert.Equal(11, node.NodeType);
        Assert.Equal(17, component.ComponentType);
        Assert.Equal(701u, node.ComponentPos[22]);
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
