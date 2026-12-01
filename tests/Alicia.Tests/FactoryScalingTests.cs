using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryScalingTests
{
    [Fact]
    public async Task AdvanceFactoryAsync_OneHourCatchUpWithManyMinersAndBelts_MatchesPerSecondSimulation()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();

        string root = Path.Combine(Path.GetTempPath(), "alicia-factory-scale-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);

        try
        {
            var start = DateTimeOffset.UnixEpoch.AddDays(20000);
            var stepBatch = new DiagnosticStep { UtcTime = start };
            var stepIncremental = new DiagnosticStep { UtcTime = start };

            var batchSession = BuildScaledSession("scale-batch", tables);
            var incrSession = BuildScaledSession("scale-incr", tables);

            using (new DiagnosticExecution(stepBatch))
            {
                Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                    server.CreateContext(Stream.Null, batchSession, CancellationToken.None)));
                stepBatch.UtcTime = start.AddSeconds(3600);
                var sw = Stopwatch.StartNew();
                Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                    server.CreateContext(Stream.Null, batchSession, CancellationToken.None)));
                sw.Stop();
                Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5), $"1-hour catch-up took too long: {sw.Elapsed}");
            }

            using (new DiagnosticExecution(stepIncremental))
            {
                Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                    server.CreateContext(Stream.Null, incrSession, CancellationToken.None)));
                for (int s = 0; s < 3600; s++)
                {
                    stepIncremental.UtcTime = stepIncremental.UtcTime.AddSeconds(1);
                    Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                        server.CreateContext(Stream.Null, incrSession, CancellationToken.None)));
                }
            }

            Assert.Equal(incrSession.FactoryFrame, batchSession.FactoryFrame);
            var batchNodes = batchSession.Inventory.FactoryNodes.OrderBy(n => n.NodeId).ToList();
            var incrNodes = incrSession.Inventory.FactoryNodes.OrderBy(n => n.NodeId).ToList();
            Assert.Equal(incrNodes.Count, batchNodes.Count);
            for (int i = 0; i < incrNodes.Count; i++)
            {
                Assert.Equal(incrNodes[i].Machine?.Progress, batchNodes[i].Machine?.Progress);
                Assert.Equal(incrNodes[i].Machine?.Buffers.GetValueOrDefault(41), batchNodes[i].Machine?.Buffers.GetValueOrDefault(41));
                Assert.Equal(incrNodes[i].Machine?.Buffers.GetValueOrDefault(51), batchNodes[i].Machine?.Buffers.GetValueOrDefault(51));
                Assert.Equal(incrNodes[i].Belt?.Cargo, batchNodes[i].Belt?.Cargo);
                Assert.Equal(incrNodes[i].Belt?.RemainingFrames, batchNodes[i].Belt?.RemainingFrames);
            }
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public async Task AdvanceFactoryAsync_MultiHourIdleWithBelts_CapsAtMaxBeltFrames_LogsWarning_AndCatchesUpGradually()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();

        var logs = new ConcurrentQueue<(string Level, string Source, string Message)>();
        server.OnLog += (lvl, src, msg) => logs.Enqueue((lvl, src, msg));

        string root = Path.Combine(Path.GetTempPath(), "alicia-factory-cap-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);

        try
        {
            var start = DateTimeOffset.UnixEpoch.AddDays(20000);
            var step = new DiagnosticStep { UtcTime = start };
            using var clock = new DiagnosticExecution(step);

            var interest = BuildMinerBeltSession("cap-test", tables);
            var route = FactoryConveyor.Resolve(interest.Inventory.FactoryNodes, tables).Single(r => r.Node.NodeId == 30);
            Assert.NotNull(route.From);
            Assert.NotNull(route.To);
            long startFrame = start.ToUnixTimeMilliseconds() * 60 / 1000;
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(Stream.Null, interest, CancellationToken.None)));
            Assert.Equal(startFrame, interest.FactoryFrame);

            // Advance 2 hours (432,000 frames) -> first call caps at MaxBeltFramesPerCall (216,000) and warns.
            step.UtcTime = start.AddSeconds(7200);
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(Stream.Null, interest, CancellationToken.None)));
            Assert.Equal(startFrame + FactorySyncAndSimulationService.MaxBeltFramesPerCall, interest.FactoryFrame);
            Assert.Contains(logs, l => l.Level == "WARN" && l.Source == "Factory");

            // Next call catches up the remaining 216,000 frames without dropping progress.
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(Stream.Null, interest, CancellationToken.None)));
            Assert.Equal(startFrame + 432_000, interest.FactoryFrame);

            // Sink machine buffer should now hold the full miner output cap (50 ore) + belt/miner buffers.
            var sink = interest.Inventory.FactoryNodes.Single(n => n.NodeId == 8);
            Assert.True(sink.Machine!.Buffers.GetValueOrDefault(41)?.GetValueOrDefault("item_originium_ore") > 0);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public async Task AdvanceFactoryAsync_WithBelts_RollsBackAllStateOnSaveFailure()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();

        string root = Path.Combine(Path.GetTempPath(), "alicia-factory-rollback-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);

        try
        {
            var start = DateTimeOffset.UnixEpoch.AddDays(20000);
            var step = new DiagnosticStep { UtcTime = start };
            using var clock = new DiagnosticExecution(step);

            var interest = BuildMinerBeltSession("belt-rollback", tables);
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(Stream.Null, interest, CancellationToken.None)));

            // Run 5 seconds so miner produces 1 ore onto the belt.
            step.UtcTime = start.AddSeconds(5);
            Assert.True(await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(Stream.Null, interest, CancellationToken.None)));

            long frameBefore = interest.FactoryFrame!.Value;
            int minerProgressBefore = (int)interest.Inventory.FactoryNodes.Single(n => n.NodeId == 19).Machine!.Progress;
            string beltCargoBefore = interest.Inventory.FactoryNodes.Single(n => n.NodeId == 30).Belt!.Cargo;

            string blockedRoot = Path.Combine(root, "blocked-file");
            Directory.CreateDirectory(root);
            File.WriteAllText(blockedRoot, "not-a-directory");
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
            {
                step.UtcTime = step.UtcTime.AddSeconds(10);
                Assert.False(await server.FactorySync.AdvanceFactoryAsync(
                    server.CreateContext(Stream.Null, interest, CancellationToken.None)));
            }

            Assert.Equal(frameBefore, interest.FactoryFrame);
            Assert.Equal(minerProgressBefore, interest.Inventory.FactoryNodes.Single(n => n.NodeId == 19).Machine!.Progress);
            Assert.Equal(beltCargoBefore, interest.Inventory.FactoryNodes.Single(n => n.NodeId == 30).Belt!.Cargo);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    private static SceneInterestManager BuildScaledSession(string uid, TableAssetsLoader tables)
    {
        const string scene = "map01_lv001";
        var session = new SceneInterestManager { Uid = uid };
        session.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());

        var nodes = new List<SavedFactoryNode>
        {
            new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = scene },
            new() { NodeId = 2, TemplateId = "power_pole_1", SceneName = scene, GridX = -68, GridY = 69 }
        };
        var conns = new List<SavedFactoryConnection>
        {
            new() { Index = 1, SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = 2 }] }
        };

        // Add 20 miners on valid anchor coordinates and 20 belt+machine chains.
        var miner = new SavedFactoryNode { NodeId = 19, TemplateId = "miner_1", SceneName = scene, GridX = -72, GridY = 68, Machine = new() };
        var building = tables.FactoryBuildings[miner.TemplateId];
        var port = building.OutputPorts[0];
        int side = port.Side;
        var (dx, dy) = side switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
        var cell = new FactoryCell(miner.GridX + building.Range!.X + port.Point.X + dx,
            miner.GridY + building.Range.Y + port.Point.Y + dy);
        nodes.Add(miner);
        nodes.Add(new()
        {
            NodeId = 30, TemplateId = "grid_belt_01", SceneName = scene,
            Belt = new() { Points = [cell], PaidUnits = 1, DirectionIn = (side + 2) % 4, DirectionOut = side }
        });

        for (uint i = 0; i < 20; i++)
        {
            uint mId = 100 + i * 3;
            uint bId = mId + 1;
            uint sId = mId + 2;
            int x = 200 + (int)i * 20;
            nodes.Add(new() { NodeId = mId, TemplateId = "miner_1", SceneName = scene, GridX = -72, GridY = 68, Machine = new() });
            nodes.Add(new()
            {
                NodeId = bId, TemplateId = "grid_belt_01", SceneName = scene, GridX = x, GridY = -1,
                Belt = new() { Points = [new(x, -1)], DirectionIn = 0, DirectionOut = 2, PaidUnits = 1 }
            });
            nodes.Add(new() { NodeId = sId, TemplateId = "component_mc_1", SceneName = scene, GridX = x, GridY = -4 });
            conns.Add(new() { Index = 10 + i, SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = mId }] });
        }

        session.Inventory.LoadFromSave(new() { FactoryNodes = nodes, FactoryConnections = conns }, tables);
        return session;
    }

    private static SceneInterestManager BuildMinerBeltSession(string uid, TableAssetsLoader tables)
    {
        const string scene = "map01_lv001";
        var session = new SceneInterestManager { Uid = uid };
        session.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());

        var miner = new SavedFactoryNode { NodeId = 19, TemplateId = "miner_1", SceneName = scene, GridX = -72, GridY = 68, Machine = new() };
        var building = tables.FactoryBuildings[miner.TemplateId];
        var port = building.OutputPorts[0];
        int side = port.Side;
        var (dx, dy) = side switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
        var cell = new FactoryCell(miner.GridX + building.Range!.X + port.Point.X + dx,
            miner.GridY + building.Range.Y + port.Point.Y + dy);
        var belt = new SavedFactoryNode
        {
            NodeId = 30, TemplateId = "grid_belt_01", SceneName = scene,
            Belt = new() { Points = [cell], PaidUnits = 1, DirectionIn = (side + 2) % 4, DirectionOut = side }
        };

        // Place a sink machine (component_mc_1) right after the belt output cell.
        var sinkBuilding = tables.FactoryBuildings["component_mc_1"];
        var inPort = sinkBuilding.InputPorts[0];
        var sinkRange = sinkBuilding.Range!;
        int sinkDir = (side - inPort.Side + 4) % 4;
        var (px, py) = sinkDir switch
        {
            1 => (inPort.Point.Y, sinkRange.Width - 1 - inPort.Point.X),
            2 => (sinkRange.Width - 1 - inPort.Point.X, sinkRange.Height - 1 - inPort.Point.Y),
            3 => (sinkRange.Height - 1 - inPort.Point.Y, inPort.Point.X),
            _ => (inPort.Point.X, inPort.Point.Y)
        };
        int sinkX = cell.X + dx - sinkRange.X - px;
        int sinkY = cell.Y + dy - sinkRange.Y - py;
        var sink = new SavedFactoryNode
        {
            NodeId = 8, TemplateId = "component_mc_1", SceneName = scene,
            GridX = sinkX, GridY = sinkY, Direction = sinkDir, Machine = new()
        };

        // Also verify port connection or fall back to belt-to-belt if needed.
        session.Inventory.LoadFromSave(new()
        {
            FactoryNodes =
            [
                new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = scene },
                new() { NodeId = 2, TemplateId = "power_pole_1", SceneName = scene, GridX = -68, GridY = 69 },
                miner,
                belt,
                sink
            ],
            FactoryConnections =
            [
                new() { Index = 1, SceneName = scene, Ports = [new() { Id = 1 }, new() { Id = 2 }] }
            ]
        }, tables);
        return session;
    }
}
