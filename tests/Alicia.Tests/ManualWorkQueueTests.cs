using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ManualWorkQueueTests : IDisposable
{
    private const string FormulaId = "handwork_plant_moss_powder_1";
    private static readonly DateTimeOffset Start = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("alicia-manual-work-");
    private readonly IDisposable _isolation;
    private readonly GameServer _server = new();
    private readonly SceneInterestManager _player = new() { Uid = "manual-work-test", IsAuthenticated = true };
    private readonly TableAssetsLoader _tables;
    private readonly ManualCraftFormulaDef _formula;

    public ManualWorkQueueTests()
    {
        _isolation = PlayerSaveManager.UseIsolatedRoot(_root.FullName);
        _tables = ((IServerTransport)_server).Tables;
        _tables.LoadFromAssets();
        _formula = _tables.ManualCrafts[FormulaId];
        _player.Inventory.UnlockFormula(FormulaId);
        foreach (var ingredient in _formula.Ingredients)
            _player.Inventory.FactoryItems[ingredient.Id] = ingredient.Count * 100L;
    }

    [Fact]
    public async Task QueuePersistsAndResumesInOrder_AndCancellationRefundsOnlyUnfinishedUnits()
    {
        var ingredient = Assert.Single(_formula.Ingredients);
        var output = Assert.Single(_formula.Outcomes);
        var queued = await Append(0, 3);
        Assert.Equal(3, Assert.Single(Last<ScFactoryModifyManuallyWork>(queued, CmdId.ScFactoryModifyManuallyWork).Queue).Count);
        Assert.Equal(0, _player.Inventory.GetTotalCount(output.Id));
        await Append(500, 2);
        Assert.Equal(95L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));
        await Call(1000, (ctx, events) => ManualWorkQueue.SetPausedAsync(ctx, true, 3, events));
        Reload();
        var restored = _player.Inventory.BuildFactorySyncPacket(_tables).ManuallyWork!;
        Assert.Equal([3, 2], restored.Queue.Select(order => order.Count));
        Assert.Equal(Start.ToUnixTimeMilliseconds() + 1000, restored.PauseTms);
        Assert.Empty(await Settle(20_000));

        await Call(20_000, (ctx, events) => ManualWorkQueue.SetPausedAsync(ctx, false, 4, events));
        Assert.Empty(await Settle(20_999));
        await Settle(21_000);
        Assert.Equal(output.Count, _player.Inventory.GetTotalCount(output.Id));
        Assert.Equal([2, 2], _player.Inventory.BuildFactorySyncPacket(_tables).ManuallyWork!.Queue.Select(order => order.Count));
        var cancel = await Call(23_000, (ctx, events) => ManualWorkQueue.CancelAsync(ctx, 5, events));
        Assert.Equal(3 * (int)ingredient.Count, Last<ScFactoryManuallyWorkCancel>(cancel, CmdId.ScFactoryManuallyWorkCancel).BackItems[ingredient.Id]);
        Reload();
        Assert.Equal(2L * output.Count, _player.Inventory.GetTotalCount(output.Id));
        Assert.Equal(98L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));
        Assert.Empty(_player.Inventory.BuildFactorySyncPacket(_tables).ManuallyWork!.Queue);
        await Call(24_000, (ctx, events) => ManualWorkQueue.CancelAsync(ctx, 6, events));
        Assert.Equal(98L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));
    }

    [Fact]
    public async Task LimitsAndFailedSaveNeverReserveOrGrantTwice()
    {
        var ingredient = Assert.Single(_formula.Ingredients);
        var output = Assert.Single(_formula.Outcomes);
        await Append(0, 0);
        await Append(0, 11);
        Assert.Equal(100L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));
        string blocked = Path.Combine(_root.FullName, "file");
        File.WriteAllText(blocked, "");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            await Append(0, 1);
        Assert.Null(_player.Inventory.ManualWork);
        Assert.Equal(100L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));

        for (int i = 0; i < 6; i++) await Append(0, 1);
        Assert.Equal(5, _player.Inventory.ManualWork!.Queue.Count);
        Assert.Equal(95L * ingredient.Count, _player.Inventory.GetTotalCount(ingredient.Id));
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Empty(await Settle(20_000));
        Assert.Equal(0, _player.Inventory.GetTotalCount(output.Id));
        Reload();
        await Settle(20_000);
        Assert.Equal(5L * output.Count, _player.Inventory.GetTotalCount(output.Id));
        Assert.Null(PlayerSaveManager.LoadInventory(_player.Uid).ManualWork);
        Assert.Empty(await Settle(21_000));
    }

    [Fact]
    public async Task BlockedOutputRemainsReservedAndCanBeResumed()
    {
        var output = Assert.Single(_formula.Outcomes);
        await Append(0, 1);
        _player.Inventory.FactoryItems[output.Id] = long.MaxValue;

        var blocked = await Settle(2000);
        Assert.True(Last<ScFactoryModifyManuallyWork>(blocked, CmdId.ScFactoryModifyManuallyWork).InBlock);
        Assert.DoesNotContain(blocked, frame => frame.Cmd == CmdId.ScItemBagSyncModify);
        Reload();
        Assert.Empty(await Settle(3000));

        _player.Inventory.FactoryItems.Remove(output.Id);
        await Call(4000, (ctx, events) => ManualWorkQueue.SetPausedAsync(ctx, false, 7, events));
        Reload();
        Assert.Equal(output.Count, _player.Inventory.GetTotalCount(output.Id));
        Assert.Null(_player.Inventory.ManualWork);
    }

    private void Reload() => _player.Inventory.LoadFromSave(PlayerSaveManager.LoadInventory(_player.Uid), _tables);

    private Task<List<(CmdId Cmd, byte[] Body)>> Append(long time, int count) =>
        Call(time, (ctx, events) => ManualWorkQueue.AppendAsync(ctx, new() { FormulaId = FormulaId, Count = count }, 2, events));

    private Task<List<(CmdId Cmd, byte[] Body)>> Settle(long time) => Call(time, ManualWorkQueue.SettleAsync);

    private static T Last<T>(List<(CmdId Cmd, byte[] Body)> frames, CmdId cmd) =>
        Serializer.Deserialize<T>(frames.Last(frame => frame.Cmd == cmd).Body.AsSpan());

    private async Task<List<(CmdId Cmd, byte[] Body)>> Call(long time, Func<SessionContext, ISessionEventDispatcher, Task> action)
    {
        using var clock = new DiagnosticExecution(new DiagnosticStep { UtcTime = Start.AddMilliseconds(time) });
        using var output = new MemoryStream();
        await action(_server.CreateContext(output, _player, CancellationToken.None), _server);
        var result = new List<(CmdId, byte[])>();
        byte[] wire = output.ToArray();
        for (int offset = 0; offset < wire.Length;)
        {
            Assert.True(FrameCodec.TryDecode(wire.AsSpan(offset), out var head, out var body, out int consumed));
            result.Add(((CmdId)head!.MsgId, body));
            offset += consumed;
        }
        return result;
    }

    public void Dispose()
    {
        _server.Dispose();
        _isolation.Dispose();
        _root.Delete(recursive: true);
    }
}
