using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryFormulaVisibilityTests
{
    [Fact]
    public void FormulaPanel_ContainsAuthoredMachineRecipes_WithoutUnlockingBuildings_AndSurvivesReload()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var inventory = new InventoryManager();
        inventory.LoadFromSave(new(), tables);
        string[] unlocked = inventory.UnlockedFormulas.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var sync = inventory.BuildFactorySyncPacket(tables);
        using var bytes = new MemoryStream();
        Serializer.Serialize(bytes, sync);
        bytes.Position = 0;
        var wire = Serializer.Deserialize<ScFactorySync>(bytes).FormulaMan!;
        foreach (var machine in tables.FactoryMachines.Values)
        foreach (string formula in machine.CraftList)
        {
            Assert.True(tables.FactoryRecipes.ContainsKey(formula));
            Assert.Contains(formula, wire.Visible);
        }
        Assert.Contains("furnance_crystal_shell_1", wire.Visible);
        Assert.NotEmpty(tables.FactoryManufactFormulaIds);
        foreach (string formula in tables.ManualCrafts.Keys.Concat(tables.WorkshopCrafts.Keys)
                     .Concat(tables.FactoryRecipes.Keys).Concat(tables.FactoryManufactFormulaIds))
            Assert.Contains(formula, wire.Visible);
        Assert.Contains("mfg_exp_1", wire.Visible);
        Assert.DoesNotContain("mfg_exp_1", wire.Unlocked);
        Assert.Contains("furnance_1", wire.Unlocked);
        Assert.DoesNotContain("component_mc_1", wire.Unlocked);
        Assert.Equal(unlocked, wire.Unlocked);
        Assert.Equal(wire.Visible.Count, wire.Visible.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        var restored = new InventoryManager();
        restored.LoadFromSave(inventory.ExportSave(), tables);
        var again = restored.BuildFactorySyncPacket(tables).FormulaMan!;
        Assert.Equal(wire.Visible, again.Visible);
        Assert.Equal(wire.Unlocked, again.Unlocked);
    }
}
