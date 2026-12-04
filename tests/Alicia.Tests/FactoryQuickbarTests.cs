using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryQuickbarTests
{
    [Fact]
    public void LegacyEightSlotSave_IsPaddedToFourBars_WithoutLosingSavedItems()
    {
        var tables = new TableAssetsLoader();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new InventorySaveState
        {
            FactoryQuickbars = new()
            {
                [0] = ["saved_inner", "", "", "", "", "", "", "last_old_slot"],
                [1] = ["saved_outer"],
                [2] = ["legacy_invalid_type"]
            }
        }, tables);
        var bars = inventory.BuildFactoryQuickbars();
        Assert.Equal(Enumerable.Range(0, 2), bars.Select(b => b.Type));
        Assert.All(bars, b => Assert.Equal(32, b.List.Count));
        Assert.Equal("saved_inner", bars[0].List[0]);
        Assert.Equal("last_old_slot", bars[0].List[7]);
        Assert.Equal("saved_outer", bars[1].List[0]);
        Assert.All(bars[0].List.Skip(8), Assert.Empty);

        inventory.SetFactoryQuickbarOne(1, 31, "fourth_bar_last_slot");
        var moved = inventory.MoveFactoryQuickbarOne(1, 31, 8);
        Assert.Equal("fourth_bar_last_slot", moved.List[8]);
        Assert.Empty(moved.List[31]);
        var restored = new InventoryManager();
        var saved = inventory.ExportSave();
        // Unknown legacy storage is retained for recovery, but is never sent as FCQuickBarType.Max.
        Assert.Equal("legacy_invalid_type", saved.FactoryQuickbars[2][0]);
        restored.LoadFromSave(saved, tables);
        var reloaded = restored.BuildFactoryQuickbars();
        Assert.Equal("fourth_bar_last_slot", reloaded[1].List[8]);
        Assert.Equal("saved_inner", reloaded[0].List[0]);
        Assert.DoesNotContain(reloaded, b => b.Type == 2);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(2, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 32)]
    public void InvalidWireSlot_IsRejectedBeforeMutation(int type, int index)
    {
        var inventory = new InventoryManager();
        Assert.False(InventoryManager.IsValidFactoryQuickbarSlot(type, index));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.SetFactoryQuickbarOne(type, index, "item"));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.MoveFactoryQuickbarOne(type, 0, index));
        Assert.Empty(inventory.ExportSave().FactoryQuickbars);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailedQuickbarSaveRestoresSlotsAndOnlySendsTheFailureReply(bool move)
    {
        const string item = "item_port_power_pole_2";
        const ulong sequence = 123;
        using var server = new GameServer();
        var player = new SceneInterestManager { Uid = "quickbar-rollback" };
        player.Inventory.SetFactoryQuickbarOne(1, 0, item);
        var command = move ? CmdId.CsFactoryQuickbarMoveOne : CmdId.CsFactoryQuickbarSetOne;
        using var request = new MemoryStream();
        if (move)
            Serializer.Serialize(request, new CsFactoryQuickbarMoveOne { Type = 1, FromIndex = 0, ToIndex = 1 });
        else
            Serializer.Serialize(request, new CsFactoryQuickbarSetOne { Type = 1, Index = 0, ItemId = "item_port_power_pole_1" });

        using var output = new MemoryStream();
        string blocked = Path.GetTempFileName();
        try
        {
            using var isolation = PlayerSaveManager.UseIsolatedRoot(blocked);
            var dispatch = typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
            await (Task)dispatch.Invoke(server,
                [output, (int)command, request.ToArray(), new CsHead { UpSeqId = sequence }, "quickbar-test", player, CancellationToken.None])!;
        }
        finally
        {
            File.Delete(blocked);
        }

        Assert.True(FrameCodec.TryDecode(output.ToArray(), out var head, out var body, out int consumed));
        Assert.Equal(output.Length, consumed);
        Assert.Equal((int)CmdId.ScFactoryCommonRet, head!.MsgId);
        Assert.Equal(sequence, head.UpSeqId);
        Assert.False(Serializer.Deserialize<ScFactoryCommonRet>(body.AsSpan()).Success);
        var slots = player.ExportInventorySave().FactoryQuickbars[1];
        Assert.Equal(item, slots[0]);
        Assert.Empty(slots[1]);
    }
}
