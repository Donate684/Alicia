using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class ScFactoryNetworkStatistics
{
    [ProtoMember(2)] public ScdFactoryStatisticOther Other { get; set; } = new();
}

[ProtoContract]
public sealed class ScdFactoryStatisticOther
{
    [ProtoMember(1)] public int PowerNetLengthSum { get; set; }
    [ProtoMember(2)] public int InPowerBuilding { get; set; }
    [ProtoMember(3)] public float InPowerMinerOnMine { get; set; }
}

[ProtoContract]
public sealed class CsFactoryStatisticRequire
{
    [ProtoMember(1)] public int RankPower { get; set; }
    [ProtoMember(2)] public int RankProductivity { get; set; }
    [ProtoMember(3)] public List<string> ProductivityItemIds { get; set; } = [];
    [ProtoMember(4)] public bool AllProductivity { get; set; }
}

[ProtoContract]
public sealed class ScFactoryStatisticRequire
{
    [ProtoMember(1)] public ScdFactoryStatisticRecord? Power { get; set; }
    [ProtoMember(2)] public Dictionary<string, ScdFactoryStatisticRecord> Productivity { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactoryStatisticRecord
{
    [ProtoMember(1)] public int Rank { get; set; }
    [ProtoMember(2, IsPacked = false)] public List<long> PointsGen { get; set; } = [];
    [ProtoMember(3, IsPacked = false)] public List<long> PointsCost { get; set; } = [];
}
