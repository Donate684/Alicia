using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsFactoryRepairBuilding
{
    [ProtoMember(1)] public string RepairId { get; set; } = string.Empty;
}

[ProtoContract]
public sealed class ScdFactoryRepairBuilding
{
    [ProtoMember(1)] public string RepairId { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
}

[ProtoContract]
public sealed class ScFactoryModifyRepair
{
    // Native RepairSystem adds Buildings to brokenBuildings, then removes RepairIds.
    [ProtoMember(1)] public List<ScdFactoryRepairBuilding> Buildings { get; set; } = [];
    [ProtoMember(2)] public List<string> RepairIds { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactorySyncComponentSelector
{
    [ProtoMember(1)] public string SelectedItemId { get; set; } = string.Empty;
    [ProtoMember(11)] public List<ScdFactorySyncComponentSubPort> Ports { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactorySyncComponentBusLoader
{
    [ProtoMember(1)] public string LastPutinItemId { get; set; } = string.Empty;
    [ProtoMember(11)] public List<ScdFactorySyncComponentSubPort> Ports { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactorySyncComponentPowerSave
{
    [ProtoMember(1)] public long PowerSave { get; set; }
    [ProtoMember(2)] public bool InPower { get; set; }
}
