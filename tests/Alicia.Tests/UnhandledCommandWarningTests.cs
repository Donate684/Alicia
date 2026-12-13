using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class UnhandledCommandWarningTests
{
    [Fact]
    public async Task OtherUnhandledCommands_KeepEveryWarning()
    {
        using var server = new GameServer();
        var logs = new List<string>();
        server.OnLog += (_, _, message) => logs.Add(message);
        var player = new SceneInterestManager();
        for (int i = 0; i < 3; i++)
            Assert.Empty(await Dispatch(server, player, 987654));
        Assert.Equal(3, logs.Count);
        Assert.All(logs, message => Assert.Contains("987654", message));
    }

    private static async Task<byte[]> Dispatch(GameServer server, SceneInterestManager interest, int command)
    {
        using var output = new MemoryStream();
        await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(server, [output, command, Array.Empty<byte>(), new CsHead { UpSeqId = 77 }, "warning-test", interest, CancellationToken.None])!;
        return output.ToArray();
    }
}
