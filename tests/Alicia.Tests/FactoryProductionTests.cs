using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryProductionTests
{
    [Fact]
    public void RecipeRequiresEveryIngredientAndRoomBeforeAdvancing()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string machine = "filling_powder_mc_1", bottle = "item_glass_bottle", powder = "item_plant_moss_powder_2";
        const string result = "item_bottled_food_1";
        var state = new SavedFactoryMachine { Buffers = new() { [41] = new() { [bottle] = 15 } } };
        Assert.False(FactoryProduction.Advance(state, machine, tables, 1000000));
        Assert.Equal(15, state.Buffers[41][bottle]);
        state.Buffers[41][powder] = 10;
        Assert.True(FactoryProduction.Advance(state, machine, tables, 1));
        long partial = state.Progress;
        Assert.True(partial > 0);
        int maximum = tables.FactoryItemStorage[result].BuildingBufferStackLimit;
        state.Buffers[51] = new() { [result] = maximum };
        Assert.False(FactoryProduction.Advance(state, machine, tables, 1000000));
        Assert.Equal(partial, state.Progress);
        Assert.Equal(15, state.Buffers[41][bottle]);
        state.Buffers[51].Clear();
        Assert.True(FactoryProduction.Advance(state, machine, tables, 1000000));
        Assert.Equal(2, state.Buffers[51][result]);
        Assert.Equal(5, state.Buffers[41][bottle]);
        Assert.False(state.Buffers[41].ContainsKey(powder));
        Assert.Equal(0, state.Progress);
        Assert.False(FactoryProduction.Advance(state, machine, tables, 1000000));
    }

    [Fact]
    public void FurnaceRestartsFromZeroWithQuartzAfterLoadingInterruptedOreCycle()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string template = "furnance_1", oreRecipe = "furnance_crystal_shell_1";
        const string quartzRecipe = "furnance_quartz_glass_1", quartz = "item_quartz_sand", glass = "item_quartz_glass";
        var state = new SavedFactoryMachine
        {
            FormulaId = oreRecipe, LastFormulaId = oreRecipe, Progress = 3600,
            Buffers = new() { [41] = new() { [quartz] = 50 } }
        };
        var node = new SavedFactoryNode { NodeId = 17, TemplateId = template, SceneName = "map01_lv001", Machine = state };
        var wire = Assert.Single(FactoryNodeBuilder.Build(node, tables, true).Components, c => c.Producer != null).Producer!;
        Assert.Equal(quartzRecipe, wire.FormulaId);
        Assert.Equal(quartzRecipe, wire.LastFormulaId);
        Assert.Equal(0, wire.CurrentProgress);

        long fullCycle = FactoryProduction.FramesToNextCycle(state, template, tables);
        int speed = tables.FactoryMachines[template].Speed;
        Assert.Equal((tables.FactoryRecipes[quartzRecipe].TotalProgress + speed - 1) / speed, fullCycle);
        Assert.True(FactoryProduction.Advance(state, template, tables, fullCycle - 1));
        Assert.Equal(fullCycle - 1, state.Progress / speed);
        Assert.Equal(50, state.Buffers[41][quartz]);
        Assert.False(state.Buffers.ContainsKey(51));
        Assert.True(FactoryProduction.Advance(state, template, tables, 1));
        Assert.Equal(49, state.Buffers[41][quartz]);
        Assert.Equal(1, state.Buffers[51][glass]);
    }

    [Fact]
    public void BeltArbitrationAndPoleCoverageAreIndependentOfInsertionOrder()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string scene = "map01_lv001";
        var source = new SavedFactoryNode { NodeId = 7, SceneName = scene, TemplateId = "component_mc_1",
            Machine = new() { Buffers = new() { [51] = new() { ["item_glass_cmpt"] = 1 } } } };
        var target = new SavedFactoryNode { NodeId = 8, SceneName = scene, GridY = -4, TemplateId = "component_mc_1" };
        var remote = new SavedFactoryNode { NodeId = 9, SceneName = "map01_lv002", GridY = -4, TemplateId = target.TemplateId };
        var first = Belt(10, 0);
        var second = Belt(11, 1);
        var nodes = new List<SavedFactoryNode> { second, remote, target, source, first };
        var routes = FactoryConveyor.Resolve(nodes, tables);
        Assert.Equal(new uint[] { 10, 11 }, routes.Select(r => r.Node.NodeId));
        Assert.All(routes, r => { Assert.Same(source, r.From!.Node); Assert.Same(target, r.To!.Node); });
        nodes.Reverse();
        Assert.Equal(routes, FactoryConveyor.Resolve(nodes, tables));
        var changed = new HashSet<SavedFactoryNode>();
        foreach (var route in routes) FactoryConveyor.Step(route, tables, 1000, changed);
        Assert.Equal("item_glass_cmpt", first.Belt!.Cargo);
        Assert.Empty(second.Belt!.Cargo);
        Assert.Empty(source.Machine.Buffers[51]);

        var pole = new SavedFactoryNode { NodeId = 2, SceneName = scene, GridX = -2, TemplateId = "power_pole_1" };
        var hub = new SavedFactoryNode { NodeId = 1, SceneName = scene, TemplateId = "sp_hub_1" };
        nodes.AddRange([hub, pole]);
        var power = FactoryPowerGraph.Evaluate(nodes, [new() { SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = 2 }] }], tables);
        Assert.Contains(7u, power.PoweredNodes);
        Assert.DoesNotContain(9u, power.PoweredNodes);
        Assert.DoesNotContain(7u, FactoryPowerGraph.Evaluate(nodes, [], tables).PoweredNodes);

        static SavedFactoryNode Belt(uint id, int x) => new()
        {
            NodeId = id, SceneName = scene, TemplateId = "grid_belt_01", GridX = x, GridY = -1,
            Belt = new() { Points = [new(x, -1)], DirectionIn = 0, DirectionOut = 2, PaidUnits = 1 }
        };
    }

    [Fact]
    public void LongConveyorLoadsAtRegularIntervalsAndQueuesWhenExitIsBlocked()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string glass = "item_glass_cmpt", quartz = "item_quartz_glass";
        var source = new SavedFactoryNode
        {
            Machine = new() { Buffers = new() { [51] = new() { [glass] = 3, [quartz] = 2 } } }
        };
        var sink = new SavedFactoryNode { Machine = new() { Buffers = new() { [41] = new() { [glass] = 50 } } } };
        var belt = new SavedFactoryBelt { Points = [new(0, 0), new(5, 0)] };
        var node = new SavedFactoryNode { NodeId = 10, NodeType = (int)FactoryNodeKind.BoxConveyor,
            TemplateId = "grid_belt_01", Belt = belt };
        long travel = FactoryConveyor.TravelFrames(node, tables);
        long spacing = FactoryConveyor.CargoSpacing(node, tables);
        var route = new FactoryConveyor.Route(node, new(source, 51), new(sink, 41), travel);
        var changed = new HashSet<SavedFactoryNode>();
        long frame = 0;

        Advance(1 + 2 * spacing);
        Assert.Equal(3, belt.CargoCount);
        var wire = FactoryNodeBuilder.Build(node, tables, false).Components.Single().BoxConveyor!.Items;
        Assert.Equal(new[] { glass, glass, glass }, wire.Select(item => item.Id));
        Assert.Equal(spacing * 1000 / 60, wire[1].Tms - wire[0].Tms);
        Assert.Equal(50, sink.Machine.Buffers[41][glass]);
        Advance(2 * travel);
        Assert.Equal(5, belt.CargoCount);
        Assert.Equal(0, belt.RemainingFrames);
        Assert.Equal(new[] { 0, spacing, 2 * spacing, 3 * spacing, 4 * spacing },
            Enumerable.Range(0, belt.CargoCount).Select(i => belt.CargoAt(i).RemainingFrames));

        var copy = belt.Copy();
        sink.Machine.Buffers[41].Clear();
        Advance(1);
        Assert.Equal(1, sink.Machine.Buffers[41][glass]);
        Assert.False(sink.Machine.Buffers[41].ContainsKey(quartz));
        Assert.Equal(5, copy.CargoCount);
        Assert.Equal(4, belt.CargoCount);
        Advance(travel);
        Assert.Equal(0, belt.CargoCount);
        Assert.Equal(3, sink.Machine.Buffers[41][glass]);
        Assert.Equal(2, sink.Machine.Buffers[41][quartz]);

        void Advance(long frames)
        {
            long end = frame + frames;
            while (frame < end)
                FactoryConveyor.Step(route, tables, ++frame * 1000 / 60, changed);
        }
    }

    [Fact]
    public void ClosedBeltLoopMovesEachCargoAtMostOncePerFrame()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var nodes = new List<SavedFactoryNode> { Belt(4, 0, 1, 1, 2), Belt(1, 0, 0, 0, 1),
            Belt(3, 1, 1, 2, 3), Belt(2, 1, 0, 3, 0) };
        var routes = FactoryConveyor.Resolve(nodes, tables);
        Assert.All(routes, r => Assert.Equal(19, r.To!.Buffer));
        var one = routes[0].Node.Belt!;
        var two = routes[1].Node.Belt!;
        one.Cargo = "item_glass_cmpt";
        var vacant = routes.Where(r => r.Node.Belt!.Cargo.Length == 0).Select(r => r.Node.NodeId).ToHashSet();
        foreach (var route in routes) FactoryConveyor.Step(route, tables, 1234, [], vacant);
        Assert.Empty(one.Cargo);
        Assert.Equal("item_glass_cmpt", two.Cargo);
        Assert.Equal(routes[1].Frames, two.RemainingFrames);
        Assert.Single(nodes, n => n.Belt!.Cargo.Length > 0);
        foreach (var n in nodes) { n.Belt!.RemainingFrames = 0; n.Belt.Cargo = "item_glass_cmpt"; }
        foreach (var route in routes.AsEnumerable().Reverse())
            Assert.False(FactoryConveyor.Step(route, tables, 9999, [], new HashSet<uint>()));
        Assert.All(nodes, n => Assert.Equal("item_glass_cmpt", n.Belt!.Cargo));

        static SavedFactoryNode Belt(uint id, int x, int y, int enter, int leave) => new()
        {
            NodeId = id, SceneName = "map01_lv001", TemplateId = "grid_belt_01",
            Belt = new() { Points = [new(x, y)], DirectionIn = enter, DirectionOut = leave, PaidUnits = 1 }
        };
    }

    [Fact]
    public async Task MachineSurvivesReconnectPowerLossMoveAndBufferTransfer()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        const string scene = "map01_lv001", glass = "item_quartz_glass", result = "item_glass_cmpt";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-machine-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var time = new DiagnosticExecution(step);
        ulong operationSequence = 70;
        var interest = Session();
        interest.Inventory.LoadFromSave(new()
        {
            FactoryNodes = [new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = scene },
                new() { NodeId = 7, TemplateId = "component_mc_1", SceneName = scene },
                new() { NodeId = 8, TemplateId = "component_mc_1", SceneName = scene, GridX = 30 }],
            FactoryConnections = [new() { Index = 1, SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = 7 }] }],
            BagGrids = [new() { GridIndex = 0, Id = glass, Count = 3 }]
        }, tables);
        try
        {
            var insert = new CsFactoryOp { OpType = 11, MoveItemBagToCache = new() { ComponentId = 702 } };
            await Op(insert);
            Assert.Equal(0, interest.Inventory.GetBagCount(glass));
            Assert.Equal(3, Machine().Buffers[41][glass]);
            await Op(insert, false);
            await Tick(0);
            await Tick(1);
            Assert.Equal(6000, Machine().Progress);
            interest = Session();
            interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), tables);
            var other = Session();
            other.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory("other-player"), tables);
            Assert.Empty(other.Inventory.FactoryNodes);
            await Tick(86400);
            Assert.Equal(6000, Machine().Progress);
            await Op(new() { OpType = 22, DelConnection = new() { Index = 1 } });
            Assert.Equal(0, await Tick(60));
            Assert.Equal(6000, Machine().Progress);
            await Op(new() { OpType = 21, AddConnection = new() { Ports = [new() { Id = 1 }, new() { Id = 7 }] } });
            await Op(new() { OpType = 6, EnableNode = new() { NodeId = 7, Enable = false } });
            Assert.Equal(0, await Tick(20));
            Assert.Equal(6000, Machine().Progress);
            await Op(new() { OpType = 6, EnableNode = new() { NodeId = 7, Enable = true } });
            await Tick(20);
            Assert.Equal(3, Machine().Buffers[51][result]);
            Assert.Empty(Machine().Buffers[41]);
            Assert.Equal(0, await Tick(20));
            await Op(new() { OpType = 7, MoveNode = new() { NodeId = 7, Position = new(20, 20), Direction = 1 } });
            var moved = PlayerSaveManager.LoadInventory(interest.Uid).FactoryNodes.Single(n => n.NodeId == 7);
            Assert.Equal(20, moved.GridX);
            Assert.Equal(3, moved.Machine!.Buffers[51][result]);

            await Op(new() { OpType = 7, MoveNode = new() { NodeId = 7, Position = new(20, 20) } });
            await Op(new() { OpType = 7, MoveNode = new() { NodeId = 8, Position = new(20, 14) } });
            var beltPlace = new CsFactoryOp { OpType = 2, PlaceBoxConveyor = new() { TemplateId = "grid_belt_01",
                DirectionIn = 2, DirectionOut = 2, Points = [new(20, 19), new(20, 17)] } };
            await Op(beltPlace, false);
            Assert.DoesNotContain(interest.Inventory.FactoryNodes, node => node.Belt != null);
            interest.Inventory.UnlockedTechnologies.Add(FactoryTechnology.ConveyorResearch);
            await Op(beltPlace);
            await Op(beltPlace, false);
            var beltNode = interest.Inventory.FactoryNodes.Single(n => n.Belt != null);
            var beltWire = FactoryNodeBuilder.Build(beltNode, tables, false);
            Assert.Equal(1, beltWire.Transform!.Mesh!.MeshType);
            Assert.NotNull(Assert.Single(beltWire.Components).BoxConveyor);
            Assert.Equal(0, beltNode.Belt!.PaidUnits);
            var route = Assert.Single(FactoryConveyor.Resolve(interest.Inventory.FactoryNodes, tables));
            int speed = tables.FactoryBelts[beltNode.TemplateId].BeltData.Speed;
            Assert.Equal((3 * tables.FactoryConstants.GridCargoMinDistance + speed - 1) / speed, route.Frames);
            await Tick(1);
            Assert.Equal(result, beltNode.Belt!.Cargo);
            Assert.Equal(2, Machine().Buffers[51][result]);
            var cut = new CsFactoryOp { OpType = 8, DismantleBoxConveyor = new() { NodeId = beltNode.NodeId,
                From = new(20, 19), To = new(20, 17) } };
            var invalidCut = new CsFactoryOp { OpType = 8, DismantleBoxConveyor = new() { NodeId = beltNode.NodeId,
                From = new(20, 19), To = new(20, 16) } };
            await Op(invalidCut, false);
            interest = Session();
            interest.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), tables);
            await Tick(3600);
            await Tick(30);
            Assert.Empty(Machine().Buffers[51]);
            Assert.Equal(3, interest.Inventory.FactoryNodes.Single(n => n.NodeId == 8).Machine!.Buffers[41][result]);
            await Op(cut);
            Assert.Equal(0, interest.Inventory.GetTotalCount("item_log_belt_01"));
            await Op(beltPlace);
            var legacyBelt = interest.Inventory.FactoryNodes.Single(n => n.Belt != null);
            legacyBelt.Belt!.PaidUnits = 1;
            legacyBelt.Belt.Cargo = glass;
            await Op(new CsFactoryOp { OpType = 3, Dismantle = new() { NodeId = legacyBelt.NodeId } });
            Assert.Equal(1, interest.Inventory.GetTotalCount("item_log_belt_01"));
            Assert.Equal(1, interest.Inventory.GetTotalCount(glass));
            var transfer = new CsFactoryOp { OpType = 10, MoveItemCacheToCache = new()
                { FromComponentId = 802, ToComponentId = 702, ItemId = result } };
            interest.TransitionToScene("map01_lv002", tables.GetSceneId("map01_lv002"), new(), new());
            await Op(transfer, false);
            interest.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
            string failurePath = Path.Combine(root, "not-a-directory");
            File.WriteAllText(failurePath, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(failurePath)) await Op(transfer, false);
            Assert.Equal(3, interest.Inventory.FactoryNodes.Single(n => n.NodeId == 8).Machine!.Buffers[41][result]);
            await Op(transfer);
            await Op(transfer, false);
            await Op(new() { OpType = 12, MoveItemCacheToBag = new() { ComponentId = 702, ItemId = result } });
            Assert.Equal(3, interest.Inventory.GetBagCount(result));
            Assert.Empty(Machine().Buffers[51]);

            var reportedRoute = new CsFactoryOp { Index = "CHANNLE_CONVEYOR", OpType = 2, PlaceBoxConveyor = new()
            {
                SceneName = scene, TemplateId = "grid_belt_01", DirectionIn = 2,
                Points = [new(43, -23), new(44, -23), new(44, -19)]
            } };
            await Op(reportedRoute);
            var placedBelt = Assert.Single(interest.Inventory.FactoryNodes, n => n.Belt != null);
            Assert.Equal(6, FactoryConveyor.Cells(placedBelt.Belt!.Points).Count());
            Assert.Equal(1, interest.Inventory.GetTotalCount("item_log_belt_01"));
            await Op(new CsFactoryOp { OpType = 8, DismantleBoxConveyor = new() { NodeId = placedBelt.NodeId,
                SceneName = scene, From = new(44, -22), To = new(44, -22) } });
            var remainingRuns = interest.Inventory.FactoryNodes.Where(n => n.Belt != null).OrderBy(n => n.NodeId).ToArray();
            Assert.Equal(2, remainingRuns.Length);
            Assert.Equal(new FactoryCell[] { new(43, -23), new(44, -23) }, FactoryConveyor.Cells(remainingRuns[0].Belt!.Points));
            Assert.Equal(new FactoryCell[] { new(44, -21), new(44, -20), new(44, -19) }, FactoryConveyor.Cells(remainingRuns[1].Belt!.Points));

            const string shell = "item_crystal_shell";
            var hub = new SavedFactoryNode { NodeId = 80, TemplateId = "sp_hub_1", SceneName = scene,
                RepairId = "repair_sp_hub_1_1", GridX = 31, GridY = -21, Direction = 1 };
            var grinder = new SavedFactoryNode { NodeId = 81, TemplateId = "grinder_1", SceneName = scene, GridX = 41, GridY = -22 };
            interest.Inventory.FactoryNodes.AddRange([hub, grinder]);
            interest.Inventory.FactoryItems[shell] = 2;
            var hubWire = FactoryNodeBuilder.Build(hub, tables, true);
            var portId = hubWire.ComponentPos[66];
            Assert.Contains(hubWire.Components, component => component.ComponentId == portId && component.Selector != null);
            var select = new CsFactoryOp { OpType = 5, SetSelectTarget = new() { ComponentId = portId, ItemId = shell } };
            await Op(select);
            Assert.Equal(shell, PlayerSaveManager.LoadInventory(interest.Uid).FactoryNodes.Single(n => n.NodeId == 80).HubOutputItems![5]);
            Assert.Single(hub.HubOutputItems!);
            await Op(new CsFactoryOp { OpType = 2, PlaceBoxConveyor = new()
            {
                SceneName = scene, TemplateId = "grid_belt_01", DirectionOut = 2,
                Points = [new(38, -20), new(38, -19), new(41, -19)]
            } });
            await Tick(25);
            Assert.Equal(0, interest.Inventory.FactoryItems.GetValueOrDefault(shell));
            Assert.Equal(2, grinder.Machine!.Buffers[41][shell]);
            select.SetSelectTarget.ItemId = string.Empty;
            await Op(select);
            Assert.Null(hub.HubOutputItems);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }

        SceneInterestManager Session()
        {
            var session = new SceneInterestManager { Uid = "factory-test" };
            session.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
            return session;
        }
        SavedFactoryMachine Machine() => interest.Inventory.FactoryNodes.Single(n => n.NodeId == 7).Machine!;
        async Task<int> Tick(int seconds)
        {
            step.UtcTime = step.UtcTime.AddSeconds(seconds);
            using var output = new MemoryStream();
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(server.CreateContext(output, interest, CancellationToken.None)));
            byte[] bytes = output.ToArray();
            int productionUpdates = 0;
            for (int offset = 0; offset < bytes.Length;)
            {
                int headerLength = bytes[offset], payloadLength = bytes[offset + 1] | bytes[offset + 2] << 8;
                var head = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, offset + 3, headerLength));
                if (head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents)
                    productionUpdates++;
                offset += 3 + headerLength + payloadLength;
            }
            return productionUpdates;
        }
        async Task Op(CsFactoryOp request, bool success = true)
        {
            ulong sequence = ++operationSequence;
            using var body = new MemoryStream();
            Serializer.Serialize(body, request);
            using var output = new MemoryStream();
            await server.FactoryCommands.HandleFactoryOpAsync(
                server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = sequence });
            var bytes = output.ToArray();
            bool replied = false;
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                var head = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, offset + 3, h));
                if (head.MsgId == (int)CmdId.ScFactoryOpRet)
                {
                    var ret = Serializer.Deserialize<ScFactoryOpRet>(new MemoryStream(bytes, offset + 3 + h, b));
                    Assert.Equal(sequence, head.UpSeqId);
                    Assert.Equal(success, ret.RetCode == 0);
                    replied = true;
                }
                else Assert.True(success);
                offset += 3 + h + b;
            }
            Assert.True(replied);
        }
    }
}
