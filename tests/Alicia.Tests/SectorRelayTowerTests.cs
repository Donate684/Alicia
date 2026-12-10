using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SectorRelayTowerTests
{
    private const string Gate = "map01_lv001_power_gate_2";

    [Fact]
    public async Task LinkedValleyUsesFuelAndDrawsFromTheSameReserveUntilDisconnected()
    {
        const string home = "map01_lv001", valley = "map01_lv002";
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        using var saves = PlayerSaveManager.UseIsolatedRoot(Path.Combine(Path.GetTempPath(), "alicia-relay-" + Guid.NewGuid().ToString("N")));
        var player = new SceneInterestManager { Uid = "relay-grid-test" };
        player.TransitionToScene(valley, tables.GetSceneId(valley), new(), new());
        var inventory = player.Inventory;
        FactoryBootstrap.Ensure(inventory, tables, levels, home);
        FactoryBootstrap.Ensure(inventory, tables, levels, valley);
        var sender = inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv001_power_gate_1");
        var receiver = inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv002_power_gate_1");
        var burner = AddNode(home, "power_station_1");
        burner.CurrentBurnItemId = "item_originium_ore";
        burner.RemainingBurnProgress = 60L * tables.FactoryPowerStations[burner.TemplateId].BurnSpeed;
        var input = Connect(home, 1, sender.NodeId);
        Connect(home, 1, burner.NodeId);
        for (int i = 0; i < 24; i++)
            Connect(home, 1, AddNode(home, "furnance_1").NodeId);
        Connect(valley, receiver.NodeId, AddNode(valley, "miner_2").NodeId);
        string homeRegion = tables.GetFactoryRegion(home)!;
        string valleyRegion = tables.GetFactoryRegion(valley)!;
        inventory.FactoryPowerReserveFrames[homeRegion] = 60_000;
        inventory.FactoryPowerReserveFrames[valleyRegion] = 600;

        var clock = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var execution = new DiagnosticExecution(clock);
        var ctx = server.CreateContext(Stream.Null, player, CancellationToken.None);
        Assert.True(await server.FactorySync.AdvanceFactoryAsync(ctx));
        var initial = Panel();
        Assert.Equal(200, initial.PowerGen);
        Assert.Equal(122, initial.PowerCost);
        Assert.Equal(100_000, initial.PowerSaveMax);
        Assert.Equal(1_000, initial.PowerSaveCurrent);
        Assert.False(initial.IsStopByPower);
        clock.UtcTime = clock.UtcTime.AddSeconds(1);
        Assert.True(await server.FactorySync.AdvanceFactoryAsync(ctx));
        Assert.Equal(1_078, Panel().PowerSaveCurrent);
        Assert.Equal(100, Panel().PowerGen);
        Assert.False(Panel().IsStopByPower);
        clock.UtcTime = clock.UtcTime.AddSeconds(1);
        Assert.True(await server.FactorySync.AdvanceFactoryAsync(ctx));
        Assert.Equal(1_056, Panel().PowerSaveCurrent);

        inventory.FactoryConnections.Remove(input);
        Assert.Equal(10, Panel().PowerSaveCurrent);
        Assert.Equal(0, Panel().PowerGen);
        Assert.Equal(63_360, inventory.FactoryPowerReserveFrames[homeRegion]);
        Assert.Equal(600, inventory.FactoryPowerReserveFrames[valleyRegion]);

        ScdFactorySyncBlackboardPower Panel() => Assert.Single(server.FactorySync.BuildClientBootstrapContext(player).Regions).Blackboard!.Power!;
        SavedFactoryNode AddNode(string scene, string template)
        {
            var node = new SavedFactoryNode { SceneName = scene, TemplateId = template, NodeId = inventory.AllocateFactoryNodeId() };
            inventory.FactoryNodes.Add(node);
            return node;
        }
        SavedFactoryConnection Connect(string scene, uint first, uint second)
        {
            var wire = new SavedFactoryConnection { SceneName = scene, Ports = [new() { Id = first }, new() { Id = second }] };
            inventory.FactoryConnections.Add(wire);
            return wire;
        }
    }

    [Fact]
    public void QuarryEntryRelayMovesSavedNodeAndReceivesPowerThroughTheExistingHubLink()
    {
        const string quarry = "map01_lv003";
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
        FactoryBootstrap.Ensure(inventory, tables, levels, quarry);
        var hub = inventory.FactoryNodes.Single(node => node.NodeId == 1);
        var sender = inventory.FactoryNodes.Single(node => node.InstKey == Gate);
        var receiver = inventory.FactoryNodes.Single(node => node.InstKey == "map01_lv003_power_gate_1");
        var otherGate = inventory.FactoryNodes.Single(node => node.InstKey == "map01_lv003_power_gate_2");
        receiver.WorldPosition = new() { X = 233.11472f, Y = 138.713f, Z = 296.37946f };
        receiver.GridX = 233;
        receiver.GridY = 296;
        var drill = new SavedFactoryNode { NodeId = inventory.AllocateFactoryNodeId(), SceneName = quarry, TemplateId = "miner_2" };
        inventory.FactoryNodes.Add(drill);
        var output = new SavedFactoryConnection
        {
            SceneName = quarry, Ports = [new() { Id = receiver.NodeId * 100 + 1 }, new() { Id = drill.NodeId }]
        };
        var input = new SavedFactoryConnection
        {
            SceneName = hub.SceneName, Ports = [new() { Id = hub.NodeId }, new() { Id = sender.NodeId * 100 + 1 }]
        };
        inventory.FactoryConnections.Add(output);
        string homeRegion = tables.GetFactoryRegion(hub.SceneName)!;
        string quarryRegion = tables.GetFactoryRegion(quarry)!;
        var previous = FactoryPowerGraph.EvaluateRegions(inventory, tables);
        Assert.DoesNotContain(receiver.NodeId, previous[quarryRegion].PoweredNodes);
        Assert.DoesNotContain(drill.NodeId, previous[quarryRegion].PoweredNodes);
        Assert.Equal(0, previous[quarryRegion].Generation);

        inventory.FactoryConnections.Add(input);
        Assert.True(FactoryBootstrap.Ensure(inventory, tables, levels, quarry).Changed);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, quarry).Changed);
        Assert.Equal((235, 290), (receiver.GridX, receiver.GridY));
        Assert.Equal(234.533f, receiver.WorldPosition.X, 3);
        Assert.Equal(136.015f, receiver.WorldPosition.Y, 3);
        Assert.Equal(289.955f, receiver.WorldPosition.Z, 3);
        Assert.Equal(950006UL, receiver.InteractiveObjectId);
        Assert.Contains(input, inventory.FactoryConnections);

        inventory.LoadFromSave(inventory.ExportSave(), tables);
        var network = FactoryPowerGraph.EvaluateRegions(inventory, tables);
        Assert.Contains(receiver.NodeId, network[quarryRegion].PoweredNodes);
        Assert.Contains(drill.NodeId, network[quarryRegion].PoweredNodes);
        Assert.DoesNotContain(otherGate.NodeId, network[quarryRegion].PoweredNodes);
        Assert.Equal(0, network[quarryRegion].Generation);
        Assert.Equal(previous[homeRegion].Generation + previous[quarryRegion].Generation,
            network[homeRegion].Generation + network[quarryRegion].Generation);
        Assert.True(FactoryNodeBuilder.Build(receiver, tables, network[quarryRegion].PoweredNodes.Contains(receiver.NodeId))
            .Components.Single().PowerPole!.InPower);

        var interest = new SceneInterestManager();
        interest.TransitionToScene(quarry, tables.GetSceneId(quarry), new(), new());
        interest.Inventory.LoadFromSave(inventory.ExportSave(), tables);
        interest.Inventory.FactoryPowerReserveFrames[homeRegion] = 60_000;
        interest.Inventory.FactoryPowerReserveFrames[quarryRegion] = 120_000;
        var panel = Assert.Single(server.FactorySync.BuildClientBootstrapContext(interest).Regions).Blackboard!.Power!;
        Assert.Equal(100, panel.PowerGen);
        Assert.Equal(2, panel.PowerCost);
        Assert.Equal(100_000, panel.PowerSaveMax);
        Assert.Equal(1_000, panel.PowerSaveCurrent);
        interest.Inventory.FactoryPowerReserveFrames[quarryRegion] = 2_556_560 * 60L;
        var clampedPanel = Assert.Single(server.FactorySync.BuildClientBootstrapContext(interest).Regions).Blackboard!.Power!;
        Assert.Equal(1_000, clampedPanel.PowerSaveCurrent);
        Assert.Equal(0, server.FactorySync.GetPowerStorageCapacity([], tables.GetFactoryRegion("map01_lv005")));
        Assert.Equal(100_000, server.FactorySync.GetPowerStorageCapacity([], tables.GetFactoryRegion("map01_lv002")));
        interest.TransitionToScene(hub.SceneName, tables.GetSceneId(hub.SceneName), new(), new());
        var homePanel = Assert.Single(server.FactorySync.BuildClientBootstrapContext(interest).Regions).Blackboard!.Power!;
        Assert.Equal(panel.PowerGen, homePanel.PowerGen);
        Assert.Equal(panel.PowerCost, homePanel.PowerCost);
        Assert.Equal(clampedPanel.PowerSaveMax, homePanel.PowerSaveMax);
        Assert.Equal(clampedPanel.PowerSaveCurrent, homePanel.PowerSaveCurrent);

        inventory.FactoryConnections.RemoveAll(link => link.SceneName == hub.SceneName);
        Assert.DoesNotContain(receiver.NodeId,
            FactoryPowerGraph.EvaluateRegion(inventory, tables, quarryRegion).PoweredNodes);
    }

    [Fact]
    public void WesternWastelandCorrection_MovesSavedTowerToHeroPosition()
    {
        const string scene = "map01_lv001";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, scene);
        var gate = inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv001_power_gate_1");
        var peer = inventory.FactoryNodes.Single(n => n.InstKey == Gate);
        var identity = (gate.NodeId, gate.InteractiveObjectId);
        var peerPosition = (peer.WorldPosition!.X, peer.WorldPosition.Y, peer.WorldPosition.Z);
        gate.WorldPosition = new() { X = 163.0724f, Y = 118.89f, Z = 393.55222f };
        gate.GridX = 163;
        gate.GridY = 394;

        inventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.True(FactoryBootstrap.Ensure(inventory, tables, levels, scene).Changed);
        gate = inventory.FactoryNodes.Single(n => n.InstKey == gate.InstKey);
        peer = inventory.FactoryNodes.Single(n => n.InstKey == Gate);
        Assert.Equal(identity, (gate.NodeId, gate.InteractiveObjectId));
        Assert.Equal(peerPosition, (peer.WorldPosition!.X, peer.WorldPosition.Y, peer.WorldPosition.Z));
        var worldPosition = FactoryNodeBuilder.Build(gate, tables, false).Transform!.WorldPosition!;
        Assert.Equal(164.079f, worldPosition.X, 4);
        Assert.Equal(116.46f, worldPosition.Y, 4);
        Assert.Equal(400.312f, worldPosition.Z, 4);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, scene).Changed);
    }

    [Fact]
    public void QuarryCorrection_MovesRecordedExistingNodeToUserPosition_WithoutReplacingIdsOrOtherNodes()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv003");
        var gate = inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv003_power_gate_2");
        uint id = gate.NodeId; ulong actor = gate.InteractiveObjectId;
        gate.WorldPosition = new() { X = 501.84677f, Y = 138.65918f, Z = 326.0889f }; gate.GridX = 502; gate.GridY = 326;
        inventory.FactoryConnections.Add(new()
        {
            SceneName = gate.SceneName,
            Ports = [new() { Id = gate.NodeId * 100 + 1 }, new() { Id = 1 }]
        });
        var links = System.Text.Json.JsonSerializer.Serialize(inventory.FactoryConnections);
        var others = System.Text.Json.JsonSerializer.Serialize(inventory.FactoryNodes.Where(n => n != gate));
        Assert.True(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv003").Changed);
        Assert.Equal(id, gate.NodeId); Assert.Equal(actor, gate.InteractiveObjectId);
        Assert.Equal(498.5385f, gate.WorldPosition.X, 3); Assert.Equal(138.81915f, gate.WorldPosition.Y, 3); Assert.Equal(326.59775f, gate.WorldPosition.Z, 3);
        Assert.Equal((499, 327), (gate.GridX, gate.GridY));
        Assert.Equal(links, System.Text.Json.JsonSerializer.Serialize(inventory.FactoryConnections));
        Assert.Equal(others, System.Text.Json.JsonSerializer.Serialize(inventory.FactoryNodes.Where(n => n != gate)));
        inventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv003").Changed);
        var wire = FactoryNodeBuilder.Build(inventory.FactoryNodes.Single(n => n.NodeId == id), tables, false);
        Assert.Equal(499, wire.Transform!.Position!.X); Assert.Equal(327, wire.Transform.Position.Y);
        Assert.Equal(498.5385f, wire.Transform.WorldPosition!.X, 4);
        // Unflagged earlier source preset retains saved placement, even if it differs.
        var old = inventory.FactoryNodes.Single(n => n.InstKey == Gate); old.WorldPosition!.X += 1;
        float x = old.WorldPosition.X;
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv003").Changed);
        Assert.Equal(x, old.WorldPosition.X);
    }

    [Fact]
    public void ResearchEntryCorrection_ReconcilesFloatingSavedTowerAtHeroHeight()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv005");
        var gate = inventory.FactoryNodes.Single(n => n.InstKey == "map01_lv005_power_gate_1");
        uint id = gate.NodeId; ulong actor = gate.InteractiveObjectId;
        gate.GridX = 388; gate.GridY = 290; gate.WorldPosition = new() { X = 388.3352f, Y = 98.74f, Z = 290.2348f };
        Assert.True(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv005").Changed);
        Assert.Equal(id, gate.NodeId); Assert.Equal(actor, gate.InteractiveObjectId);
        Assert.Equal(395.87064f, gate.WorldPosition.X, 4); Assert.Equal(95.66866f, gate.WorldPosition.Y, 4); Assert.Equal(295.18268f, gate.WorldPosition.Z, 4);
        Assert.Equal((396, 295), (gate.GridX, gate.GridY));
        inventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv005").Changed);
    }

    [Theory]
    [InlineData("map01_lv001", 2)]
    [InlineData("map01_lv002", 1)]
    [InlineData("map01_lv003", 2)]
    [InlineData("map01_lv005", 2)]
    [InlineData("map01_lv006", 1)]
    public void AllMapEndpoints_StreamThroughNormalBootstrapAndSurviveReload(string sceneId, int expected)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, sceneId);
        var gates = inventory.FactoryNodes.Where(n => n.SceneName == sceneId && n.TemplateId == "power_gate_1").ToList();
        Assert.Equal(expected, gates.Count);
        var before = gates.ToDictionary(n => n.InstKey, n => (n.NodeId, n.InteractiveObjectId));
        inventory.LoadFromSave(inventory.ExportSave(), tables);
        Assert.False(FactoryBootstrap.Ensure(inventory, tables, levels, sceneId).Changed);
        Assert.Equal(inventory.FactoryNodes.Count, inventory.FactoryNodes.Select(n => n.NodeId).Distinct().Count());
        Assert.Equal(inventory.FactoryNodes.Count(n => n.InteractiveObjectId != 0), inventory.FactoryNodes.Where(n => n.InteractiveObjectId != 0).Select(n => n.InteractiveObjectId).Distinct().Count());
        foreach (var gate in inventory.FactoryNodes.Where(n => n.SceneName == sceneId && n.TemplateId == "power_gate_1"))
        {
            Assert.Equal(before[gate.InstKey], (gate.NodeId, gate.InteractiveObjectId));
            var wire = FactoryNodeBuilder.Build(gate, tables, false);
            Assert.Equal(20, wire.NodeType); Assert.Equal(gate.InstKey, wire.DynamicProperty!.Values[2].StringValue);
            Assert.Equal(gate.InteractiveObjectId, wire.InteractiveObject!.ObjectId);
            Assert.Equal(0, FactoryPowerGraph.GetGeneration(gate, tables));
            var interest = new SceneInterestManager(); interest.Inventory.LoadFromSave(inventory.ExportSave(), tables);
            interest.TransitionToScene(sceneId, tables.GetSceneId(sceneId), new(gate.WorldPosition!.X, gate.WorldPosition.Y, gate.WorldPosition.Z), new());
            var visible = interest.InitializeScene(levels.GetScene(sceneId), sceneId, tables.GetSceneId(sceneId), interest.Position, new(), false);
            Assert.Contains(visible.Interactives, actor => actor.CommonInfo!.Id == gate.InteractiveObjectId && actor.CommonInfo.TemplateId == "int_fac_power_gate_1");
        }
        Assert.Empty(inventory.FactoryItems); Assert.Empty(inventory.UnlockedTechnologies);
    }

    [Fact]
    public void AllMapRelays_AddMissingPeersWithoutMovingAlreadySavedTowerOrGrantingPower()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var inventory = new InventoryManager();
        FactoryBootstrap.Ensure(inventory, tables, levels, "map01_lv001");
        var old = inventory.FactoryNodes.Single(n => n.InstKey == Gate);
        uint id = old.NodeId; float oldX = old.WorldPosition!.X;
        foreach (string map in new[] { "map01_lv002", "map01_lv003", "map01_lv005", "map01_lv006" })
            FactoryBootstrap.Ensure(inventory, tables, levels, map);
        var gates = inventory.FactoryNodes.Where(n => n.TemplateId == "power_gate_1").ToList();
        Assert.Equal(8, gates.Count); Assert.Equal(8, gates.Select(n => n.InstKey).Distinct().Count());
        Assert.Equal(id, old.NodeId); Assert.Equal(oldX, old.WorldPosition.X);
        Assert.Contains(gates, n => n.InstKey == "map01_lv003_power_gate_2" && n.WorldPosition!.X is > 498 and < 499 && n.WorldPosition.Y is > 138 and < 140);
        Assert.All(tables.FactorySceneNodes.Where(n => n.TemplateId == "power_gate_1"), p => Assert.Contains("RECONSTRUCTION", p.Provenance));
        Assert.Empty(inventory.FactoryConnections); Assert.Empty(inventory.FactoryItems);
    }

    [Fact]
    public void SectorRelay_ExposesTheNativeWireEndpointWithoutGeneratingPower()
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
        var port = Assert.Single(actual.Components);
        Assert.Equal(17, port.ComponentType);
        Assert.Equal(gate.NodeId * 100 + 1, actual.ComponentPos[22]);
        Assert.Equal(port.ComponentId, actual.ComponentPos[22]);
        Assert.False(port.PowerPole!.InPower);
        Assert.True(FactoryPowerGraph.TryResolveNode(port.ComponentId, inventory.FactoryNodes.ToDictionary(n => n.NodeId),
            tables, gate.SceneName, out var target));
        Assert.Same(gate, target);
        var pole = new SavedFactoryNode { NodeId = 62, TemplateId = "power_pole_2", SceneName = gate.SceneName };
        var hub = inventory.FactoryNodes.Single(n => n.NodeId == 1);
        var power = FactoryPowerGraph.Evaluate([hub, gate, pole],
        [
            new() { SceneName = gate.SceneName, Ports = [new() { Id = hub.NodeId }, new() { Id = 6201 }] },
            new() { SceneName = gate.SceneName, Ports = [new() { Id = 6201 }, new() { Id = port.ComponentId }] }
        ], tables);
        Assert.Contains(gate.NodeId, power.PoweredNodes);
        Assert.Equal(FactoryPowerGraph.GetGeneration(hub, tables), power.Generation);
        Assert.True(FactoryNodeBuilder.Build(gate, tables, true).Components.Single().PowerPole!.InPower);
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
