using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public class ScdFactorySyncComponentInventory
{
    [ProtoMember(1)] public Dictionary<uint, int> Items { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncComponentCollector
{
    [ProtoMember(1)] public List<ScdFactorySyncItem> ItemsRound { get; set; } = [];
    [ProtoMember(2)] public long CurrentProgress { get; set; }
    [ProtoMember(3)] public bool InPower { get; set; }
    [ProtoMember(4)] public bool InBlock { get; set; }
    [ProtoMember(5)] public long PowerCost { get; set; }
}

[ProtoContract]
public class ScdFactorySyncItem
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public int Count { get; set; }
    [ProtoMember(11)] public long Tms { get; set; }
}

[ProtoContract]
public class ScdFactorySyncComponentProducer
{
    [ProtoMember(1)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(2)] public long CurrentProgress { get; set; }
    [ProtoMember(3)] public bool InPower { get; set; }
    [ProtoMember(4)] public bool InBlock { get; set; }
    [ProtoMember(5)] public long PowerCost { get; set; }
    [ProtoMember(11)] public string LastFormulaId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactorySyncComponentBurnPower
{
    [ProtoMember(1)] public long CurrentLeastProgress { get; set; }
    [ProtoMember(2)] public string CurrentBurnItemId { get; set; } = string.Empty;
    [ProtoMember(3)] public long PowerGenPerSec { get; set; }
    [ProtoMember(4)] public bool InPower { get; set; }
}

[ProtoContract]
public class ScdFactorySyncComponentStablePower
{
    [ProtoMember(1)] public bool InPower { get; set; }
    [ProtoMember(3)] public long PowerGenPerSec { get; set; }
}

[ProtoContract]
public class ScFactoryModifyContext
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(11)] public string CurrentRegion { get; set; } = string.Empty;
    [ProtoMember(12)] public List<ScdFactoryModifyRegion> Regions { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryModifyRegion
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public ScdFactorySyncBlackboard? Blackboard { get; set; }
}

[ProtoContract]
public class ScFactoryModifyRegionComponents
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(2)] public string Name { get; set; } = string.Empty;
    [ProtoMember(3)] public List<ScdFactorySyncComponent> Components { get; set; } = [];
}
