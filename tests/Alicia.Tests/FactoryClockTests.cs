using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryClockTests
{
    [Fact]
    public async Task IdleFactoryTimer_ChargesReserveAndPublishesItAfterReconnect()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        const string scene = "map01_lv001";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        var drain = typeof(GameServer).GetMethod("DrainGameplayTimersAsync", flags)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();

        string root = Path.Combine(Path.GetTempPath(), "alicia-reserve-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "reserve-test" };
            interest.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, scene);
            var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
            using var clock = new DiagnosticExecution(step);
            using var output = new MemoryStream();
            var ctx = server.CreateContext(output, interest, CancellationToken.None);

            await (Task)drain.Invoke(server, [ctx, false])!;
            step.UtcTime = step.UtcTime.AddSeconds(12);
            await (Task)drain.Invoke(server, [ctx, false])!;

            byte[] bytes = output.ToArray();
            int headerLength = bytes[0], payloadLength = bytes[1] | bytes[2] << 8;
            var head = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, 3, headerLength));
            Assert.Equal((int)CmdId.ScFactoryHs, head.MsgId);
            var delta = Serializer.Deserialize<ScFactoryHs>(
                new MemoryStream(bytes, 3 + headerLength, payloadLength));
            Assert.Equal(1200, delta.Blackboard!.Power!.PowerSaveCurrent);
            Assert.Equal(100, delta.Blackboard.Power.PowerGenLastSec);
            Assert.Equal(100000, delta.Blackboard.Power.PowerSaveMax);

            var reconnected = new SceneInterestManager { Uid = interest.Uid };
            reconnected.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
            reconnected.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(interest.Uid), tables);
            step.UtcTime = step.UtcTime.AddHours(1);
            await (Task)drain.Invoke(server, [server.CreateContext(Stream.Null, reconnected, CancellationToken.None), false])!;
            var full = server.FactorySync.BuildClientBootstrapContext(reconnected);
            Assert.Equal(1200, Assert.Single(full.Regions).Blackboard!.Power!.PowerSaveCurrent);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void Reserve_ClampsChargeAndOnlyPowersFramesItCanAfford()
    {
        var surplus = new FactoryPowerState(new HashSet<uint>(), 100, 15);
        var deficit = new FactoryPowerState(new HashSet<uint>(), 100, 110);

        Assert.Equal((61200L, 720L), FactoryPowerReserve.Advance(0, 100000, surplus, 720));
        Assert.Equal((6000000L, 100000L), FactoryPowerReserve.Advance(0, 100000, surplus, 100000));
        Assert.Equal((0L, 720L), FactoryPowerReserve.Advance(0, 0, surplus, 720));
        Assert.Equal((5L, 120L), FactoryPowerReserve.Advance(1205, 100000, deficit, 300));
        Assert.False(FactoryPowerReserve.CanRun(5, deficit));
    }

    [Theory]
    [InlineData("map01_lv001")]
    [InlineData("map01_lv002")]
    public async Task ContextAndDeltas_UseConsistentEpochClock(string scene)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
        FactoryBootstrap.Ensure(interest.Inventory, tables, levels, scene);
        var start = new DateTimeOffset(2026, 11, 29, 0, 47, 20, TimeSpan.Zero);
        var step = new DiagnosticStep { UtcTime = start };
        using var clock = new DiagnosticExecution(step);
        var context = server.FactorySync.BuildClientBootstrapContext(interest);
        step.UtcTime = start.AddMilliseconds(16799);
        using var output = new MemoryStream();
        await server.FactorySync.SyncFactoryPowerAsync(
            server.CreateContext(output, interest, CancellationToken.None), tables.GetFactoryRegion(scene)!);
        byte[] bytes = output.ToArray();
        long factoryServerTime = context.Tms + 17000; // ForceCalibrate(context.Tms) plus local elapsed time.
        int deltas = 0;
        for (int offset = 0; offset < bytes.Length;)
        {
            int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
            var head = Serializer.Deserialize<CsHead>(new MemoryStream(bytes, offset + 3, h));
            using var payload = new MemoryStream(bytes, offset + 3 + h, b);
            long? timestamp = head.MsgId switch
            {
                (int)CmdId.ScFactoryModifyRegionComponents => Serializer.Deserialize<ScFactoryModifyRegionComponents>(payload).Tms,
                (int)CmdId.ScFactoryModifyContext => Serializer.Deserialize<ScFactoryModifyContext>(payload).Tms,
                _ => null
            };
            if (timestamp.HasValue)
            {
                deltas++;
                // Check protocol time coherence. Manager.Tick actually processes
                // the queue against a separate HG timer, not this calibrated timer.
                Assert.True(factoryServerTime > timestamp, $"Factory clock {factoryServerTime} is inconsistent with delta {timestamp}");
                Assert.Equal(step.UtcTime.ToUnixTimeMilliseconds(), timestamp);
            }
            offset += 3 + h + b;
        }
        Assert.Equal(2, deltas);
        Assert.Equal(start.ToUnixTimeMilliseconds(), context.Tms);
    }
}
