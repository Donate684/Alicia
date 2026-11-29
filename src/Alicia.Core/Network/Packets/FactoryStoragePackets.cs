using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public class CsdFactoryOpMoveItemBagToGridBox
{
    [ProtoMember(1)] public int BagGridIndex { get; set; }
    [ProtoMember(2)] public uint ComponentId { get; set; }
    [ProtoMember(3)] public int GridBoxIndex { get; set; }
}

[ProtoContract]
public class CsdFactoryOpMoveItemGridBoxToBag
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public int GridBoxIndex { get; set; }
    [ProtoMember(3)] public int BagGridIndex { get; set; }
}

[ProtoContract] public class ScdFactoryOpRetMoveItemBagToGridBox { }
[ProtoContract] public class ScdFactoryOpRetMoveItemGridBoxToBag { }

[ProtoContract]
public class ScSceneUnlockArea
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public string AreaId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactorySyncComponentGridBox
{
    [ProtoMember(1)] public List<ScdFactorySyncItem> Items { get; set; } = [];
    [ProtoMember(11)] public List<ScdFactorySyncComponentSubPort> Ports { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncComponentSubPort
{
    [ProtoMember(1)] public int Index { get; set; }
    [ProtoMember(2)] public uint BindComId { get; set; }
    [ProtoMember(3)] public bool InBlock { get; set; }
}

[ProtoContract]
public class ScdFactorySyncComponentCacheTransport
{
    [ProtoMember(1)] public long CurrentProgress { get; set; }
    [ProtoMember(2)] public long TotalProgress { get; set; }
    [ProtoMember(3)] public bool AutoTransport { get; set; }
    [ProtoMember(4)] public bool InPower { get; set; }
    [ProtoMember(5)] public bool InUse { get; set; }
    [ProtoMember(6)] public long PowerCost { get; set; }
}
