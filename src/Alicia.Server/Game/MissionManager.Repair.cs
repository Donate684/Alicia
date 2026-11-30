using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public MissionUpdateResult EvaluateRepairConditions(InventoryManager inventory, MissionConfigLoader catalog, RoleBaseInfo? roleInfo) =>
        EvaluateMatchingConditions(catalog, roleInfo, condition => condition.Type == "CheckRepairBuilding" &&
            condition.RepairId is { Length: > 0 } id && inventory.FactoryRepairedBuildings.ContainsKey(id) ? 1 : null);
}
