using Alicia.Server.Data;
using Alicia.Server.Game;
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
}
