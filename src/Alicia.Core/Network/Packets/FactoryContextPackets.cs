using ProtoBuf;
using System.Collections.Generic;

namespace Alicia.Core.Network.Packets;


// ── Factory Packets ──

[ProtoContract]
public class ScdFactoryVector2Int
{
    [ProtoMember(1)] public int X { get; set; }
    [ProtoMember(2)] public int Y { get; set; }
    public ScdFactoryVector2Int() { }
    public ScdFactoryVector2Int(int x, int y) { X = x; Y = y; }
}

[ProtoContract]
public class ScdFactoryRectInt
{
    [ProtoMember(1)] public int X { get; set; }
    [ProtoMember(2)] public int Y { get; set; }
    [ProtoMember(3)] public int W { get; set; }
    [ProtoMember(4)] public int H { get; set; }
}

[ProtoContract]
public class ScdFactorySubPort
{
    [ProtoMember(1)] public ScdFactoryVector2Int? Position { get; set; }
    [ProtoMember(2)] public int Direction { get; set; }
}

[ProtoContract]
public class ScdFactorySyncMesh
{
    [ProtoMember(1)] public int MeshType { get; set; }
    [ProtoMember(2)] public List<ScdFactoryVector2Int> Points { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncTransform
{
    [ProtoMember(1)] public ScdFactoryVector2Int? Position { get; set; }
    [ProtoMember(2)] public int Direction { get; set; }
    [ProtoMember(3)] public ScdFactorySyncMesh? Mesh { get; set; }
    [ProtoMember(4)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(9)] public Vector? WorldPosition { get; set; }
    [ProtoMember(10)] public Vector? WorldRotation { get; set; }
    [ProtoMember(11)] public ScdFactorySubPort? BcPortIn { get; set; }
    [ProtoMember(12)] public ScdFactorySubPort? BcPortOut { get; set; }
}

[ProtoContract]
public class ScdFactorySyncNode
{
    [ProtoMember(1)] public uint NodeId { get; set; }
    [ProtoMember(2)] public int NodeType { get; set; }
    [ProtoMember(3)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(4)] public ScdFactorySyncTransform? Transform { get; set; }
    [ProtoMember(5)] public bool IsDeactive { get; set; }
    [ProtoMember(6)] public ScdFactorySyncInteractiveObject? InteractiveObject { get; set; }
    [ProtoMember(7)] public ScdFactorySyncDynamicProperty? DynamicProperty { get; set; }
    [ProtoMember(11)] public Dictionary<int, uint> ComponentPos { get; set; } = [];
    [ProtoMember(12)] public List<ScdFactorySyncComponent> Components { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncInteractiveObject
{
    [ProtoMember(1)] public ulong ObjectId { get; set; }
}

[ProtoContract]
public class ScdFactorySyncDynamicProperty
{
    [ProtoMember(1)] public Dictionary<int, ScdFactorySyncDynamicPropertyValue> Values { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncDynamicPropertyValue
{
    [ProtoMember(3)] public ulong? UintValue { get; set; }
    [ProtoMember(5)] public string? StringValue { get; set; }
}

[ProtoContract]
public class ScdFactorySyncSceneBandwidth
{
    [ProtoMember(1)] public int Current { get; set; }
    [ProtoMember(2)] public int Max { get; set; } = 1000000;
    [ProtoMember(11)] public int SpCurrent { get; set; }
    [ProtoMember(12)] public int SpMax { get; set; } = 1000000;
}

[ProtoContract]
public class ScdFactorySyncScene
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public int Level { get; set; } = 1;
    [ProtoMember(3)] public List<ScdFactoryRectInt> MainMesh { get; set; } = [];
    [ProtoMember(4)] public List<ScdFactorySyncSceneConnection> Connections { get; set; } = [];
    [ProtoMember(5)] public ScdFactorySyncSceneBandwidth? Bandwidth { get; set; }
}

[ProtoContract]
public class ScdFactorySyncBlackboardPower
{
    [ProtoMember(1)] public long PowerCost { get; set; }
    [ProtoMember(2)] public long PowerGen { get; set; } = 100;
    [ProtoMember(3)] public long PowerSaveMax { get; set; } = 100000;
    [ProtoMember(4)] public long PowerSaveCurrent { get; set; } = 100000;
    [ProtoMember(5)] public bool IsStopByPower { get; set; }
}

[ProtoContract]
public class ScdFactorySyncBlackboard
{
    [ProtoMember(1)] public uint InventoryNodeId { get; set; } = 1;
    [ProtoMember(11)] public ScdFactorySyncBlackboardPower? Power { get; set; }
}

[ProtoContract]
public class ScdFactorySyncRegion
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public ScdFactorySyncBlackboard? Blackboard { get; set; }
    [ProtoMember(3)] public List<ScdFactorySyncNode> Nodes { get; set; } = [];
    [ProtoMember(4)] public List<ScdFactorySyncScene> Scenes { get; set; } = [];
}

[ProtoContract]
public class ScFactorySyncContext
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(11)] public string CurrentRegion { get; set; } = string.Empty;
    [ProtoMember(12)] public List<ScdFactorySyncRegion> Regions { get; set; } = [];
    [ProtoMember(13)] public List<ScdFactorySyncQuickbar> Quickbars { get; set; } = [];
}

[ProtoContract]
public class ScFactorySyncRegionNodes
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public List<ScdFactorySyncNode> Nodes { get; set; } = [];
}

[ProtoContract]
public class CsFactoryHsInout
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public bool InOut { get; set; }
}
