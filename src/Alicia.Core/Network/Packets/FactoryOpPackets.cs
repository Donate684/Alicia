using ProtoBuf;

namespace Alicia.Core.Network.Packets;

public enum FactoryOpType
{
    None = 0,
    Place = 1,
    PlaceBoxConveyor = 2,
    Dismantle = 3,
    SetCollectTarget = 4,
    SetSelectTarget = 5,
    EnableNode = 6,
    MoveNode = 7,
    DismantleBoxConveyor = 8,
    AddConnection = 21,
    DelConnection = 22
}

public enum FactoryOpRetCode
{
    Ok = 0,
    Fail = 1,
    UnknownOpType = 2,
    MeshConflict = 3,
    MustInMain = 4,
    NoBuildingItem = 5
}

[ProtoContract]
public class CsdFactoryInteractiveParam
{
    [ProtoMember(1)] public Vector? Position { get; set; }
    [ProtoMember(2)] public Vector? Rotation { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class CsdFactoryOpPlace
{
    [ProtoMember(1)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(2)] public ScdFactoryVector2Int? Position { get; set; }
    [ProtoMember(3)] public int Direction { get; set; }
    [ProtoMember(4)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(5)] public CsdFactoryInteractiveParam? InteractiveParam { get; set; }
}

[ProtoContract]
public class CsdFactoryOpDismantle
{
    [ProtoMember(1)] public uint NodeId { get; set; }
    [ProtoMember(2)] public string SceneName { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactorySyncSceneConnectionPort
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public ulong Id { get; set; }
}

[ProtoContract]
public class ScdFactorySyncSceneConnection
{
    [ProtoMember(1)] public ulong Index { get; set; }
    [ProtoMember(2)] public int Type { get; set; }
    [ProtoMember(3)] public List<ScdFactorySyncSceneConnectionPort> Ports { get; set; } = [];
}

[ProtoContract]
public class CsdFactoryOpAddConnection
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int Type { get; set; }
    [ProtoMember(3)] public List<ScdFactorySyncSceneConnectionPort> Ports { get; set; } = [];
}

[ProtoContract]
public class CsdFactoryOpDelConnection
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Index { get; set; }
}

[ProtoContract]
public class CsFactoryOp
{
    [ProtoMember(1)] public string Index { get; set; } = string.Empty;
    [ProtoMember(2)] public int OpType { get; set; }
    [ProtoMember(3)] public string Name { get; set; } = string.Empty;
    [ProtoMember(11)] public CsdFactoryOpPlace? Place { get; set; }
    [ProtoMember(13)] public CsdFactoryOpDismantle? Dismantle { get; set; }
    [ProtoMember(31)] public CsdFactoryOpAddConnection? AddConnection { get; set; }
    [ProtoMember(32)] public CsdFactoryOpDelConnection? DelConnection { get; set; }
    [ProtoMember(43)] public CsdFactoryOpMoveItemBagToGridBox? MoveItemBagToGridBox { get; set; }
    [ProtoMember(44)] public CsdFactoryOpMoveItemGridBoxToBag? MoveItemGridBoxToBag { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetPlace
{
    [ProtoMember(1)] public uint NodeId { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetDismantle
{
}

[ProtoContract]
public class ScdFactoryOpRetAddConnection
{
    [ProtoMember(1)] public ulong Index { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetDelConnection
{
}

[ProtoContract]
public class ScFactoryOpRet
{
    [ProtoMember(1)] public string Index { get; set; } = string.Empty;
    [ProtoMember(2)] public int RetCode { get; set; }
    [ProtoMember(3)] public int OpType { get; set; }
    [ProtoMember(4)] public string ErrMessage { get; set; } = string.Empty;
    [ProtoMember(11)] public ScdFactoryOpRetPlace? Place { get; set; }
    [ProtoMember(13)] public ScdFactoryOpRetDismantle? Dismantle { get; set; }
    [ProtoMember(31)] public ScdFactoryOpRetAddConnection? AddConnection { get; set; }
    [ProtoMember(32)] public ScdFactoryOpRetDelConnection? DelConnection { get; set; }
    [ProtoMember(43)] public ScdFactoryOpRetMoveItemBagToGridBox? MoveItemBagToGridBox { get; set; }
    [ProtoMember(44)] public ScdFactoryOpRetMoveItemGridBoxToBag? MoveItemGridBoxToBag { get; set; }
}

[ProtoContract]
public class ScdFactorySyncComponentPowerPole
{
    [ProtoMember(1)] public bool InPower { get; set; }
}

[ProtoContract]
public class ScdFactorySyncComponent
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public int ComponentType { get; set; }
    [ProtoMember(20)] public ScdFactorySyncComponentPowerPole? PowerPole { get; set; }
    [ProtoMember(10)] public ScdFactorySyncComponentInventory? Inventory { get; set; }
    [ProtoMember(13)] public ScdFactorySyncComponentCollector? Collector { get; set; }
    [ProtoMember(14)] public ScdFactorySyncComponentProducer? Producer { get; set; }
    [ProtoMember(17)] public ScdFactorySyncComponentBurnPower? BurnPower { get; set; }
    [ProtoMember(19)] public ScdFactorySyncComponentStablePower? StablePower { get; set; }
    [ProtoMember(18)] public ScdFactorySyncComponentCacheTransport? CacheTransport { get; set; }
    [ProtoMember(25)] public ScdFactorySyncComponentGridBox? GridBox { get; set; }
}

[ProtoContract]
public class ScFactoryModifyRegionNodes
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(2)] public string Name { get; set; } = string.Empty;
    [ProtoMember(3)] public List<ScdFactorySyncNode> Nodes { get; set; } = [];
    [ProtoMember(4, IsPacked = false)] public List<uint> RemoveNodes { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifyRegionScene
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(2)] public string Name { get; set; } = string.Empty;
    [ProtoMember(3)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(4)] public int Level { get; set; }
    [ProtoMember(5)] public List<ScdFactoryRectInt> MainMesh { get; set; } = [];
    [ProtoMember(11)] public List<ScdFactorySyncSceneConnection> Connections { get; set; } = [];
    [ProtoMember(12, IsPacked = false)] public List<ulong> RemoveConnections { get; set; } = [];
    [ProtoMember(13)] public ScdFactorySyncSceneBandwidth? Bandwidth { get; set; }
}
