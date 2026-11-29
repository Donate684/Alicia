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
        var context = (ScFactorySyncContext)typeof(GameServer).GetMethod("BuildClientBootstrapContext", flags)!.Invoke(server, [interest])!;
        step.UtcTime = start.AddMilliseconds(16799);
        using var output = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("SyncFactoryPowerAsync", flags)!.Invoke(server,
            [output, interest, tables.GetFactoryRegion(scene)!, CancellationToken.None])!;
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
