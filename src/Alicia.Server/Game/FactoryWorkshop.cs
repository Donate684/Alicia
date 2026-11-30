using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryWorkshop
{
    // Original bundled factory_state_3: sp_workshop_1.upgradeState.currentLevel=1.
    // FacWorkshopCtrl filters usableLevel against this wire value. Zero removes
    // every initial recipe and leaves FacCraftList with no selectable category.
    // Upgrade mechanics remain separate; do not derive level from owned recipes.
    public static ScdFactoryWorkshopMachine BuildMachine(SavedFactoryNode node, string wireRegion) => new()
    {
        Region = wireRegion, NodeId = node.NodeId, MachineId = node.TemplateId, BuildingLevel = 1
    };
}
