using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryWorkshop
{
    internal const string RelayFormula = "power_pole_2";
    internal const string RelayResearch = "tech_tundra_1_winder_1";

    internal static bool UnlockResearchedRelay(InventoryManager inventory, TableAssetsLoader tables)
    {
        const string blueprint = "item_bp_power_pole_2";
        return inventory.UnlockedTechnologies.Contains(RelayResearch) &&
            tables.FactoryTechNodes.TryGetValue(RelayResearch, out var research) &&
            research.Action?.ActionType == 501 &&
            research.UnlockReward.Any(r => r.ItemId == blueprint && r.Count == 0) &&
            tables.MachineBlueprintItems.TryGetValue(blueprint, out var building) &&
            research.UnlockReward.Any(r => r.ItemId == building.ItemId && r.Count > 0) &&
            tables.WorkshopCrafts.TryGetValue(RelayFormula, out var formula) &&
            formula.Outcomes.Any(item => item.Id == building.ItemId && item.Count > 0) &&
            inventory.UnlockFormula(formula.Id);
    }

    // Original bundled factory_state_3: sp_workshop_1.upgradeState.currentLevel=1.
    // FacWorkshopCtrl filters usableLevel against this wire value. Zero removes
    // every initial recipe and leaves FacCraftList with no selectable category.
    // Upgrade mechanics remain separate; do not derive level from owned recipes.
    public static ScdFactoryWorkshopMachine BuildMachine(SavedFactoryNode node, string wireRegion) => new()
    {
        Region = wireRegion, NodeId = node.NodeId, MachineId = node.TemplateId, BuildingLevel = 1
    };
}
