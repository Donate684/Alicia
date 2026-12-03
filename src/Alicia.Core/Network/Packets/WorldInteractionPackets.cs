using ProtoBuf;
using System.Collections.Generic;

namespace Alicia.Core.Network.Packets;


[ProtoContract]
public class ScdItemGrid
{
    [ProtoMember(1)] public int GridIndex { get; set; }
    [ProtoMember(2)] public string Id { get; set; } = string.Empty;
    [ProtoMember(3)] public long Count { get; set; }
    [ProtoMember(4)] public ItemInst? Inst { get; set; }
}

[ProtoContract]
public class ScdItemDepot
{
    [ProtoMember(1)] public Dictionary<string, long> StackableItems { get; set; } = [];
    [ProtoMember(2)] public List<ScdItemGrid> InstList { get; set; } = [];
}

[ProtoContract]
public class ScdItemBag
{
    [ProtoMember(1)] public int GridLimit { get; set; } = 100;
    [ProtoMember(2)] public List<ScdItemGrid> Grids { get; set; } = [];
}

[ProtoContract]
public class ScdItemUseBlackboard
{
    [ProtoMember(1)] public Dictionary<string, long> LastUseTime { get; set; } = [];
}

[ProtoContract]
public class ScItemBagSync
{
    [ProtoMember(1)] public Dictionary<int, ScdItemDepot> Depot { get; set; } = [];
    [ProtoMember(2)] public ScdItemBag? Bag { get; set; }
    [ProtoMember(3)] public ScdItemDepot? FactoryDepot { get; set; }
    [ProtoMember(4)] public Dictionary<string, bool> CannotDestroy { get; set; } = [];
    [ProtoMember(11)] public ScdItemUseBlackboard? UseBlackboard { get; set; }
}

[ProtoContract]
public class CsSceneInteractiveEventTrigger
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public string EventName { get; set; } = string.Empty;
    [ProtoMember(4)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class ScSceneInteractiveEventTrigger { }

[ProtoContract]
public class CsSceneQueryInteractiveProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public string Key { get; set; } = string.Empty;
}

[ProtoContract]
public class ScSceneQueryInteractiveProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public string Key { get; set; } = string.Empty;
    [ProtoMember(4)] public DynamicParameter? Value { get; set; }
}

[ProtoContract]
public class CsSceneUpdateInteractiveProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class ScSceneUpdateInteractiveProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
    [ProtoMember(4)] public bool ClientOperate { get; set; }
}

[ProtoContract]
public class CsSceneKillMonster
{
    [ProtoMember(1)] public ulong Id { get; set; }
}

[ProtoContract]
public class CsSceneKillChar
{
    [ProtoMember(1)] public ulong Id { get; set; }
}

[ProtoContract]
public class CsSceneMoveStateSet
{
    [ProtoMember(1)] public bool MoveRecordTag { get; set; }
}

[ProtoContract]
public class EntityInfo
{
    [ProtoMember(2)] public int EntityOpType { get; set; }
    [ProtoMember(3)] public ulong Id { get; set; }
    [ProtoMember(4)] public int Type { get; set; }
}

[ProtoContract]
public class CsSceneCreateEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public List<EntityInfo> EntityInfos { get; set; } = [];
}

[ProtoContract]
public class ScSceneCreateEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
}

[ProtoContract]
public class CsSceneDestroyEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public List<ulong> IdList { get; set; } = [];
}

[ProtoContract]
public class ScSceneDestroyEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
    [ProtoMember(3)] public int Reason { get; set; }
}

[ProtoContract]
public class CsSceneResetEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2, IsPacked = false)] public List<ulong> IdList { get; set; } = [];
}

[ProtoContract]
public class ScSceneResetEntity
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong Id { get; set; }
}

[ProtoContract]
public class CsSceneRest { }

[ProtoContract]
public class CsSceneRevival { }

[ProtoContract]
public class ScSceneRevival { }

[ProtoContract]
public class CsSceneTeleport
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public Vector? Position { get; set; }
    [ProtoMember(3)] public Vector? Rotation { get; set; }
    [ProtoMember(4)] public int TeleportReason { get; set; }
}

[ProtoContract]
public class ScSceneTeleport
{
    [ProtoMember(1)] public List<ulong> ObjIdList { get; set; } = [];
    [ProtoMember(2)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(3)] public Vector? Position { get; set; }
    [ProtoMember(4)] public Vector? Rotation { get; set; }
    [ProtoMember(5)] public uint ServerTime { get; set; }
    [ProtoMember(6)] public int TeleportReason { get; set; }
}

// ── Map Mark & TrackPoint Packets ──

[ProtoContract]
public class SceneMapMark
{
    [ProtoMember(1)] public string MarkInstId { get; set; } = string.Empty;
    [ProtoMember(2)] public bool IsStatic { get; set; }
    [ProtoMember(3)] public string MarkInfoId { get; set; } = string.Empty;
    [ProtoMember(4)] public int MarkState { get; set; }
    [ProtoMember(5)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(6)] public Vector? Position { get; set; }
}

[ProtoContract]
public class SceneTrackPoint
{
    [ProtoMember(2)] public string MarkInstId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScSceneMapMarkSync
{
    [ProtoMember(1)] public List<SceneMapMark> SceneMapMarkList { get; set; } = [];
    [ProtoMember(2)] public SceneTrackPoint? TrackPoint { get; set; }
}

[ProtoContract]
public class ScSceneMapMarkModify
{
    [ProtoMember(1)] public List<SceneMapMark> ChangedList { get; set; } = [];
    [ProtoMember(2)] public List<string> DeletedInstIdList { get; set; } = [];
}

[ProtoContract]
public class CsSceneMapMarkUpdateState
{
    [ProtoMember(1)] public string MarkInstId { get; set; } = string.Empty;
    [ProtoMember(2)] public int MarkState { get; set; }
}

[ProtoContract]
public class CsSceneMapMarkCreate
{
    [ProtoMember(1)] public string MarkInfoId { get; set; } = string.Empty;
    [ProtoMember(2)] public int MarkState { get; set; }
    [ProtoMember(3)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(4)] public Vector? Position { get; set; }
}

[ProtoContract]
public class CsSceneSetTrackPoint
{
    [ProtoMember(1)] public SceneTrackPoint? TrackPoint { get; set; }
}

[ProtoContract]
public class ScSceneSetTrackPoint
{
    [ProtoMember(1)] public SceneTrackPoint? TrackPoint { get; set; }
}
