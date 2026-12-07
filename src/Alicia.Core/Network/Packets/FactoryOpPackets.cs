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
    MoveItemCacheToCache = 10,
    MoveItemBagToCache = 11,
    MoveItemCacheToBag = 12,
    MoveItemDepotToCache = 13,
    MoveItemCacheToDepot = 14,
    CacheTransportTransfer = 16,
    CacheTransportEnable = 17,
    MoveItemConveyorToBag = 15,
    UseHealTowerPoint = 19,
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
public class CsdFactoryOpMoveNode
{
    [ProtoMember(1)] public uint NodeId { get; set; }
    [ProtoMember(2)] public ScdFactoryVector2Int? Position { get; set; }
    [ProtoMember(3)] public int Direction { get; set; }
    [ProtoMember(5)] public CsdFactoryInteractiveParam? InteractiveParam { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetMoveNode { }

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
    [ProtoMember(12)] public CsdFactoryOpPlaceBoxConveyor? PlaceBoxConveyor { get; set; }
    [ProtoMember(18)] public CsdFactoryOpDismantleBoxConveyor? DismantleBoxConveyor { get; set; }
    [ProtoMember(13)] public CsdFactoryOpDismantle? Dismantle { get; set; }
    [ProtoMember(15)] public CsdFactoryOpSetSelectTarget? SetSelectTarget { get; set; }
    [ProtoMember(16)] public CsdFactoryOpEnableNode? EnableNode { get; set; }
    [ProtoMember(25)] public CsdFactoryOpMoveItemConveyorToBag? MoveItemConveyorToBag { get; set; }
    [ProtoMember(17)] public CsdFactoryOpMoveNode? MoveNode { get; set; }
    [ProtoMember(20)] public CsdFactoryOpMoveItemCacheToCache? MoveItemCacheToCache { get; set; }
    [ProtoMember(21)] public CsdFactoryOpMoveItemBagToCache? MoveItemBagToCache { get; set; }
    [ProtoMember(22)] public CsdFactoryOpMoveItemCacheToBag? MoveItemCacheToBag { get; set; }
    [ProtoMember(23)] public CsdFactoryOpMoveItemDepotToCache? MoveItemDepotToCache { get; set; }
    [ProtoMember(24)] public CsdFactoryOpMoveItemCacheToDepot? MoveItemCacheToDepot { get; set; }
    [ProtoMember(26)] public CsdFactoryOpCacheTransportTransfer? CacheTransportTransfer { get; set; }
    [ProtoMember(27)] public CsdFactoryOpCacheTransportEnable? CacheTransportEnable { get; set; }
    [ProtoMember(29)] public CsdFactoryOpUseHealTowerPoint? UseHealTowerPoint { get; set; }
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
    [ProtoMember(12)] public ScdFactoryOpRetPlaceBoxConveyor? PlaceBoxConveyor { get; set; }
    [ProtoMember(18)] public ScdFactoryOpRetDismantleBoxConveyor? DismantleBoxConveyor { get; set; }
    [ProtoMember(13)] public ScdFactoryOpRetDismantle? Dismantle { get; set; }
    [ProtoMember(15)] public ScdFactoryOpRetSetSelectTarget? SetSelectTarget { get; set; }
    [ProtoMember(16)] public ScdFactoryOpRetEnableNode? EnableNode { get; set; }
    [ProtoMember(25)] public ScdFactoryOpRetMoveItemConveyorToBag? MoveItemConveyorToBag { get; set; }
    [ProtoMember(17)] public ScdFactoryOpRetMoveNode? MoveNode { get; set; }
    [ProtoMember(20)] public ScdFactoryOpRetMoveItemCacheToCache? MoveItemCacheToCache { get; set; }
    [ProtoMember(21)] public ScdFactoryOpRetMoveItemBagToCache? MoveItemBagToCache { get; set; }
    [ProtoMember(22)] public ScdFactoryOpRetMoveItemCacheToBag? MoveItemCacheToBag { get; set; }
    [ProtoMember(23)] public ScdFactoryOpRetMoveItemDepotToCache? MoveItemDepotToCache { get; set; }
    [ProtoMember(24)] public ScdFactoryOpRetMoveItemCacheToDepot? MoveItemCacheToDepot { get; set; }
    [ProtoMember(26)] public ScdFactoryOpRetCacheTransportTransfer? CacheTransportTransfer { get; set; }
    [ProtoMember(27)] public ScdFactoryOpRetCacheTransportEnable? CacheTransportEnable { get; set; }
    [ProtoMember(29)] public ScdFactoryOpRetUseHealTowerPoint? UseHealTowerPoint { get; set; }
    [ProtoMember(31)] public ScdFactoryOpRetAddConnection? AddConnection { get; set; }
    [ProtoMember(32)] public ScdFactoryOpRetDelConnection? DelConnection { get; set; }
    [ProtoMember(43)] public ScdFactoryOpRetMoveItemBagToGridBox? MoveItemBagToGridBox { get; set; }
    [ProtoMember(44)] public ScdFactoryOpRetMoveItemGridBoxToBag? MoveItemGridBoxToBag { get; set; }
}

[ProtoContract]
public sealed class CsdFactoryOpUseHealTowerPoint
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public uint UseCount { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryOpRetUseHealTowerPoint
{
    [ProtoMember(1)] public uint UsedCount { get; set; }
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
    [ProtoMember(21)] public ScdFactorySyncComponentHealTower? HealTower { get; set; }
    [ProtoMember(10)] public ScdFactorySyncComponentInventory? Inventory { get; set; }
    [ProtoMember(12)] public ScdFactorySyncComponentSelector? Selector { get; set; }
    [ProtoMember(22)] public ScdFactorySyncComponentPowerSave? PowerSave { get; set; }
    [ProtoMember(23)] public ScdFactorySyncComponentBusLoader? BusLoader { get; set; }
    [ProtoMember(24)] public ScdFactorySyncComponentTravelPole? TravelPole { get; set; }
    [ProtoMember(15)] public ScdFactorySyncComponentBoxConveyor? BoxConveyor { get; set; }
    [ProtoMember(16)] public ScdFactorySyncComponentBoxRouterM1? BoxRouterM1 { get; set; }
    [ProtoMember(11)] public ScdFactorySyncComponentCache? Cache { get; set; }
    [ProtoMember(13)] public ScdFactorySyncComponentCollector? Collector { get; set; }
    [ProtoMember(14)] public ScdFactorySyncComponentProducer? Producer { get; set; }
    [ProtoMember(17)] public ScdFactorySyncComponentBurnPower? BurnPower { get; set; }
    [ProtoMember(19)] public ScdFactorySyncComponentStablePower? StablePower { get; set; }
    [ProtoMember(18)] public ScdFactorySyncComponentCacheTransport? CacheTransport { get; set; }
    [ProtoMember(25)] public ScdFactorySyncComponentGridBox? GridBox { get; set; }
    [ProtoMember(26)] public ScdFactorySyncComponentBoxBridge? BoxBridge { get; set; }
}

[ProtoContract]
public sealed class ScdFactorySyncComponentBoxBridge
{
    [ProtoMember(1)] public ScdFactorySyncItem? HoldItem { get; set; }
}

[ProtoContract]
public sealed class ScdFactorySyncComponentBoxRouterM1
{
    [ProtoMember(1)] public ScdFactorySyncItem? HoldItem { get; set; }
    [ProtoMember(2)] public bool Min { get; set; }
}

[ProtoContract]
public sealed class ScdFactorySyncComponentHealTower
{
    [ProtoMember(1)] public bool InPower { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
    [ProtoMember(3)] public int CurrentPoint { get; set; }
    [ProtoMember(4)] public long PowerCost { get; set; }
}

[ProtoContract]
public sealed class ScdFactorySyncComponentTravelPole
{
    [ProtoMember(1)] public bool InPower { get; set; }
    [ProtoMember(2)] public long PowerCost { get; set; }
    [ProtoMember(11)] public uint DefaultNext { get; set; }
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

[ProtoContract]
public class ScdFactorySyncComponentCache
{
    [ProtoMember(1)] public List<ScdFactorySyncItem> Items { get; set; } = [];
    [ProtoMember(11)] public List<ScdFactorySyncComponentSubPort> Ports { get; set; } = [];
}

[ProtoContract]
public class CsdFactoryOpMoveItemBagToCache
{
    [ProtoMember(1)] public int GridIndex { get; set; }
    [ProtoMember(2)] public uint ComponentId { get; set; }
}

[ProtoContract]
public class CsdFactoryOpMoveItemCacheToBag
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public string ItemId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactoryOpRetMoveItemBagToCache { }

[ProtoContract]
public class ScdFactoryOpRetMoveItemCacheToBag { }

[ProtoContract]
public class CsdFactoryOpMoveItemCacheToCache
{
    [ProtoMember(1)] public uint FromComponentId { get; set; }
    [ProtoMember(2)] public uint ToComponentId { get; set; }
    [ProtoMember(3)] public string ItemId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactoryOpRetMoveItemCacheToCache { }

[ProtoContract]
public class CsdFactoryOpPlaceBoxConveyor
{
    [ProtoMember(1)] public string TemplateId { get; set; } = "";
    [ProtoMember(2)] public int DirectionIn { get; set; }
    [ProtoMember(3)] public int DirectionOut { get; set; }
    [ProtoMember(4)] public List<ScdFactoryVector2Int> Points { get; set; } = [];
    [ProtoMember(5)] public string SceneName { get; set; } = "";
}

[ProtoContract]
public class CsdFactoryOpDismantleBoxConveyor
{
    [ProtoMember(1)] public uint NodeId { get; set; }
    [ProtoMember(2)] public string SceneName { get; set; } = "";
    [ProtoMember(3)] public ScdFactoryVector2Int? From { get; set; }
    [ProtoMember(4)] public ScdFactoryVector2Int? To { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetPlaceBoxConveyor
{
    [ProtoMember(1, IsPacked = false)] public List<uint> NodeId { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryOpRetDismantleBoxConveyor { }

[ProtoContract]
public sealed class CsdFactoryOpSetSelectTarget
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public string ItemId { get; set; } = string.Empty;
}

[ProtoContract]
public sealed class ScdFactoryOpRetSetSelectTarget { }

[ProtoContract]
public class ScdFactorySyncComponentBoxConveyor
{
    [ProtoMember(1)] public long LastPopTms { get; set; }
    [ProtoMember(2)] public List<ScdFactorySyncItem> Items { get; set; } = [];
}

[ProtoContract]
public class CsdFactoryOpEnableNode
{
    [ProtoMember(1)] public uint NodeId { get; set; }
    [ProtoMember(2)] public bool Enable { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetEnableNode { }

[ProtoContract]
public class CsdFactoryOpMoveItemConveyorToBag
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public int Index { get; set; }
    [ProtoMember(3)] public bool All { get; set; }
}

[ProtoContract]
public class ScdFactoryOpRetMoveItemConveyorToBag { }

[ProtoContract]
public class CsdFactoryOpMoveItemCacheToDepot
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public string ItemId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScdFactoryOpRetMoveItemCacheToDepot { }

[ProtoContract]
public sealed class CsdFactoryOpMoveItemDepotToCache
{
    [ProtoMember(1)] public string ItemId { get; set; } = string.Empty;
    [ProtoMember(2)] public uint ComponentId { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryOpRetMoveItemDepotToCache { }

[ProtoContract]
public sealed class CsdFactoryOpCacheTransportTransfer
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryOpRetCacheTransportTransfer { }

[ProtoContract]
public sealed class CsdFactoryOpCacheTransportEnable
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(2)] public bool Enable { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryOpRetCacheTransportEnable { }
