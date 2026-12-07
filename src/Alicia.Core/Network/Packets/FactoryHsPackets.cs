using ProtoBuf;
namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class ScdFactoryHsBlackboard
{
    [ProtoMember(1)] public ScdFactoryHsBlackboardPower? Power { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsBlackboardPower
{
    [ProtoMember(1)] public bool IsStopByPower { get; set; }
    [ProtoMember(2)] public long PowerCostSum { get; set; }
    [ProtoMember(3)] public long PowerSaveMax { get; set; }
    [ProtoMember(4)] public long PowerSaveCurrent { get; set; }
    [ProtoMember(5)] public long PowerGenLastSec { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFb
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(4)] public ScdFactoryHsFbCollector? Collector { get; set; }
    [ProtoMember(5)] public ScdFactoryHsFbBurnPower? BurnPower { get; set; }
    [ProtoMember(6)] public ScdFactoryHsFbCacheTransport? CacheTransport { get; set; }
    [ProtoMember(8)] public ScdFactoryHsFbBoxRouterM1? BoxRouterM1 { get; set; }
    [ProtoMember(9)] public ScdFactoryHsFbBoxBridge? BoxBridge { get; set; }
    [ProtoMember(10)] public ScdFactoryHsFbHealTower? HealTower { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbBoxBridge
{
    [ProtoMember(1, IsPacked = false)] public List<uint> Items { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactoryHsFbBoxRouterM1
{
    [ProtoMember(1, IsPacked = false)] public List<uint> Items { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactoryHsFbHealTower
{
    [ProtoMember(1)] public long ProgressIncrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
    [ProtoMember(3)] public int CurrentPoint { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbBurnPower
{
    [ProtoMember(1)] public long ProgressDecrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentLeastProgress { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbCollector
{
    [ProtoMember(1)] public long ProgressIncrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbCacheTransport
{
    [ProtoMember(1)] public long ProgressIncrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
}
