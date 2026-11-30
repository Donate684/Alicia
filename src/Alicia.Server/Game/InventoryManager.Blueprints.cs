using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
    public List<string> UnlockOwnedBlueprintFormulas(TableAssetsLoader tables)
    {
        var unlocked = new List<string>();
        foreach (var formula in tables.ManualCrafts.Values)
        {
            // FactoryTable.manualCraftData.itemId links these recipes to the
            // blueprint item. Other itemId values can refer to ordinary resources.
            if (string.IsNullOrEmpty(formula.UnlockItemId) ||
                !tables.Items.TryGetValue(formula.UnlockItemId, out var item) || item.Type != 12 ||
                GetBagCount(item.Id) + GetDepotCount(item.Id) <= 0) continue;
            if (UnlockFormula(formula.Id)) unlocked.Add(formula.Id);
        }
        if (FactoryNodes.Any(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 20))
            unlocked.AddRange(UnlockProcessorFormulas(tables));
        return unlocked;
    }
}
