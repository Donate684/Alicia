using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryTopologyProtocolTests
{
    [Fact]
    public async Task TopologyHandlers_SendRecomputedPower_AndCommitBeforeRpcReply()
    {
        using var server = new GameServer();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "alicia_factory_" + Guid.NewGuid().ToString("N") };
        var spawn = SceneSpawnResolver.Resolve("map01_lv001", tables, levels);
        interest.TransitionToScene("map01_lv001", tables.GetSceneId("map01_lv001"), spawn.Position, spawn.Rotation);
        interest.Inventory.FactoryNodes.AddRange([
            new() { NodeId = 1, TemplateId = "sp_hub_1", SceneName = "map01_lv001" },
            new() { NodeId = 2, TemplateId = "power_pole_2", SceneName = "map01_lv001" },
            new() { NodeId = 3, TemplateId = "power_pole_2", SceneName = "map01_lv001" }
        ]);

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var receiver = new TcpClient();
        var accepted = listener.AcceptTcpClientAsync();
        await receiver.ConnectAsync((IPEndPoint)listener.LocalEndpoint);
        using var sender = await accepted;
        using var output = sender.GetStream();
        using var input = receiver.GetStream();
        try
        {
            var first = await Execute(AddLink(1, 2), 41);
            AssertPower(first, 2, true);
            AssertPower(first, 3, false);
            var firstConnection = Assert.Single(interest.Inventory.FactoryConnections).Index;
            var second = await Execute(AddLink(2, 3), 42);
            AssertPower(second, 3, true);

            var cut = await Execute(new CsFactoryOp
            {
                OpType = (int)FactoryOpType.DelConnection,
                DelConnection = new() { Index = firstConnection, SceneName = "map01_lv001" }
            }, 43);
            AssertPower(cut, 2, false);
            AssertPower(cut, 3, false);

            await Execute(AddLink(1, 2), 44);
            var dismantled = await Execute(new CsFactoryOp
            {
                OpType = (int)FactoryOpType.Dismantle,
                Dismantle = new() { NodeId = 2, SceneName = "map01_lv001" }
            }, 45);
            AssertPower(dismantled, 3, false);
            int removal = dismantled.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionNodes);
            int capacity = dismantled.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionScene &&
                Read<ScFactoryModifyRegionScene>(frame.Body).Bandwidth != null);
            int power = dismantled.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents);
            Assert.True(removal >= 0 && capacity > removal && power > capacity && power < dismantled.Count - 3);
            Assert.Equal(2u, Assert.Single(Read<ScFactoryModifyRegionNodes>(dismantled[removal].Body).RemoveNodes));
            Assert.DoesNotContain(interest.Inventory.FactoryNodes, n => n.NodeId == 2);
            Assert.DoesNotContain(interest.Inventory.FactoryConnections, c => c.Ports.Any(p => p.Id == 2));

            var rejected = await Execute(AddLink(1, 999), 46, success: false);
            Assert.Single(rejected);
            Assert.Empty(interest.Inventory.FactoryConnections);
        }
        finally
        {
            string saveRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia", "saves");
            string savePath = Path.GetFullPath(Path.Combine(saveRoot, interest.Uid));
            Assert.StartsWith(Path.GetFullPath(saveRoot) + Path.DirectorySeparatorChar, savePath);
            if (Directory.Exists(savePath)) Directory.Delete(savePath, recursive: true);
        }

        async Task<List<(CsHead Head, byte[] Body)>> Execute(CsFactoryOp request, ulong sequence, bool success = true)
        {
            request.Index = "op_" + sequence;
            using var body = new MemoryStream();
            Serializer.Serialize(body, request);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await server.FactoryCommands.HandleFactoryOpAsync(
                server.CreateContext(output, interest, timeout.Token), body.ToArray(), new CsHead { UpSeqId = sequence });
            var frames = new List<(CsHead Head, byte[] Body)>();
            while (true)
            {
                byte[] length = new byte[3];
                await input.ReadExactlyAsync(length, timeout.Token);
                byte[] header = new byte[length[0]];
                byte[] payload = new byte[length[1] | length[2] << 8];
                await input.ReadExactlyAsync(header, timeout.Token);
                await input.ReadExactlyAsync(payload, timeout.Token);
                var head = Read<CsHead>(header);
                frames.Add((head, payload));
                if (head.MsgId != (int)CmdId.ScFactoryOpRet) continue;
                Assert.Equal(sequence, head.UpSeqId);
                Assert.Equal(success ? 0 : (int)FactoryOpRetCode.Fail, Read<ScFactoryOpRet>(payload).RetCode);
                if (success)
                {
                    Assert.Equal((int)CmdId.ScFactoryModify, frames[^3].Head.MsgId);
                    Assert.Equal((int)CmdId.ScFactoryHs, frames[^2].Head.MsgId);
                    var context = Read<ScFactoryModifyContext>(Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScFactoryModifyContext).Body);
                    Assert.Equal("test01", context.CurrentRegion);
                    var power = Assert.Single(context.Regions).Blackboard!.Power!;
                    var livePower = Read<ScFactoryHs>(frames[^2].Body).Blackboard!.Power!;
                    Assert.Equal(power.PowerCost, livePower.PowerCostSum);
                    Assert.Equal(power.PowerGen, livePower.PowerGenLastSec);
                    Assert.Equal(0, livePower.PowerSaveCurrent);
                }
                return frames;
            }
        }
    }

    private static CsFactoryOp AddLink(uint first, uint second) => new()
    {
        OpType = (int)FactoryOpType.AddConnection,
        AddConnection = new() { SceneName = "map01_lv001", Ports = [new() { Id = first }, new() { Id = second }] }
    };

    private static void AssertPower(List<(CsHead Head, byte[] Body)> frames, uint nodeId, bool expected)
    {
        var component = frames.Where(f => f.Head.MsgId == (int)CmdId.ScFactoryModifyRegionComponents)
            .SelectMany(f => Read<ScFactoryModifyRegionComponents>(f.Body).Components).Last(c => c.ComponentId == nodeId * 100 + 1);
        Assert.Equal(expected, component.PowerPole!.InPower);
    }

    private static T Read<T>(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        return Serializer.Deserialize<T>(stream);
    }
}
