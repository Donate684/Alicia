using ProtoBuf;
using System.Collections.Generic;

namespace Alicia.Core.Network.Packets;


// ── Scene & World Packets ──

[ProtoContract]
public class ScEnterSceneNotify
{
    [ProtoMember(1)] public ulong RoleId { get; set; } = 1;
    [ProtoMember(2)] public string SceneName { get; set; } = "map01_lv001";
    [ProtoMember(3)] public ulong SceneId { get; set; } = 21;
    [ProtoMember(4)] public Vector? Position { get; set; }
}

[ProtoContract]
public class CsSceneLoadFinish
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
}

[ProtoContract]
public class SceneObjectCommonInfo
{
    [ProtoMember(1)] public ulong Id { get; set; }
    [ProtoMember(2)] public int Type { get; set; } = 8;
    [ProtoMember(3)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(4)] public Vector? Position { get; set; }
    [ProtoMember(5)] public Vector? Rotation { get; set; }
    [ProtoMember(6)] public int BelongLevelScriptId { get; set; } = 0;
}

[ProtoContract]
public class SceneCharacter
{
    [ProtoMember(1)] public SceneObjectCommonInfo? CommonInfo { get; set; }
    [ProtoMember(2)] public int Level { get; set; } = 1;
    [ProtoMember(3)] public string Name { get; set; } = string.Empty;
}

[ProtoContract]
public class SceneMonster
{
    [ProtoMember(1)] public SceneObjectCommonInfo? CommonInfo { get; set; }
    [ProtoMember(2)] public ulong OriginId { get; set; }
    [ProtoMember(3)] public int Level { get; set; } = 1;
}

[ProtoContract]
public class SceneInteractive
{
    [ProtoMember(1)] public SceneObjectCommonInfo? CommonInfo { get; set; }
    [ProtoMember(2)] public ulong OriginId { get; set; }
    [ProtoMember(4)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class SceneNpc
{
    [ProtoMember(1)] public SceneObjectCommonInfo? CommonInfo { get; set; }
}

[ProtoContract]
public class SceneSummon
{
    [ProtoMember(1)] public SceneObjectCommonInfo? CommonInfo { get; set; }
}

[ProtoContract]
public class SceneObjectDetailContainer
{
    [ProtoMember(1)] public List<SceneCharacter> CharList { get; set; } = [];
    [ProtoMember(2)] public List<SceneMonster> MonsterList { get; set; } = [];
    [ProtoMember(3)] public List<SceneInteractive> InteractiveList { get; set; } = [];
    [ProtoMember(4)] public List<SceneNpc> NpcList { get; set; } = [];
    [ProtoMember(5)] public List<SceneSummon> SummonList { get; set; } = [];
}

[ProtoContract]
public class SceneImplEmpty { }

[ProtoContract]
public class DynamicParameter
{
    [ProtoMember(1)] public int ValueType { get; set; }
    [ProtoMember(2)] public int RealType { get; set; }
    [ProtoMember(3)] public List<bool> ValueBoolList { get; set; } = [];
    [ProtoMember(4)] public List<long> ValueIntList { get; set; } = [];
    [ProtoMember(5)] public List<float> ValueFloatList { get; set; } = [];
    [ProtoMember(6)] public List<string> ValueStringList { get; set; } = [];
}

[ProtoContract]
public class LevelScriptInfo
{
    [ProtoMember(1)] public int ScriptId { get; set; }
    [ProtoMember(2)] public int State { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class ScSelfSceneInfo
{
    [ProtoMember(1)] public string SceneName { get; set; } = "map01_lv001";
    [ProtoMember(2)] public ulong SceneId { get; set; } = 21;
    [ProtoMember(3)] public SceneObjectDetailContainer? Detail { get; set; }
    [ProtoMember(4)] public int LastCampId { get; set; } = 0;
    [ProtoMember(5)] public Dictionary<string, string> SceneVar { get; set; } = [];
    [ProtoMember(7)] public List<ulong> ReviveChars { get; set; } = [];
    [ProtoMember(8)] public List<LevelScriptInfo> LevelScripts { get; set; } = [];
    [ProtoMember(9)] public int SelfInfoReason { get; set; } = 0;
    [ProtoMember(10)] public List<string> UnlockArea { get; set; } = [];
    private SceneImplDungeon? _dungeon;
    private SceneImplEmpty? _empty = new();
    [ProtoMember(11)] public SceneImplDungeon? Dungeon
    {
        get => _dungeon;
        set { _dungeon = value; if (value != null) _empty = null; }
    }
    [ProtoMember(12)] public SceneImplEmpty? Empty
    {
        get => _empty;
        set { _empty = value; if (value != null) _dungeon = null; }
    }
    [ProtoMember(13)] public int RevivalMode { get; set; } = 0;
}

[ProtoContract]
public class ScObjectEnterView
{
    [ProtoMember(1)] public string SceneName { get; set; } = "map01_lv001";
    [ProtoMember(2)] public ulong SceneId { get; set; } = 21;
    [ProtoMember(3)] public SceneObjectDetailContainer? Detail { get; set; }
    [ProtoMember(11)] public bool HasExtraObject { get; set; } = false;
}

[ProtoContract]
public class LeaveObjectInfo
{
    [ProtoMember(1)] public int ObjType { get; set; }
    [ProtoMember(2)] public ulong ObjId { get; set; }
}

[ProtoContract]
public class ScObjectLeaveView
{
    [ProtoMember(1)] public string SceneName { get; set; } = "map01_lv001";
    [ProtoMember(2)] public ulong SceneId { get; set; } = 21;
    [ProtoMember(3)] public List<LeaveObjectInfo> ObjList { get; set; } = [];
}

// ── Movement Packets ──

[ProtoContract]
public class MotionInfo
{
    [ProtoMember(1)] public Vector? Position { get; set; }
    [ProtoMember(2)] public Vector? Rotation { get; set; }
    [ProtoMember(3)] public Vector? Speed { get; set; }
    [ProtoMember(4)] public int State { get; set; }
}

[ProtoContract]
public class MoveObjectMoveInfo
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public MotionInfo? MotionInfo { get; set; }
    [ProtoMember(3)] public uint ServerTime { get; set; }
}

[ProtoContract]
public class CsMoveObjectMove
{
    [ProtoMember(1)] public List<MoveObjectMoveInfo> MoveInfo { get; set; } = [];
}

[ProtoContract]
public class ScMoveObjectMove
{
    [ProtoMember(1)] public List<MoveObjectMoveInfo> MoveInfo { get; set; } = [];
    [ProtoMember(2)] public bool ServerNotify { get; set; }
}

[ProtoContract]
public class CsMergeMsg
{
    [ProtoMember(1)] public byte[] Msg { get; set; } = [];
}
