using ProtoBuf;
using System.Collections.Generic;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public class Vector
{
    [ProtoMember(1)] public float X { get; set; }
    [ProtoMember(2)] public float Y { get; set; }
    [ProtoMember(3)] public float Z { get; set; }

    public Vector() { }
    public Vector(float x, float y, float z) { X = x; Y = y; Z = z; }
}

[ProtoContract]
public class MoneyInfo
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public long Amount { get; set; }
}

[ProtoContract]
public class BitsetData
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<ulong> Value { get; set; } = [];
}

[ProtoContract]
public class AreaUnlockInfo
{
    [ProtoMember(1)] public string SceneId { get; set; } = string.Empty;
    [ProtoMember(2)] public List<string> UnlockAreaId { get; set; } = [];
}

[ProtoContract]
public class BattleInfo
{
    [ProtoMember(1)] public double Hp { get; set; }
    [ProtoMember(2)] public float UltimateSp { get; set; }
}

[ProtoContract]
public class AttrInfo
{
    [ProtoMember(1)] public int AttrType { get; set; }
    [ProtoMember(2)] public double BasicValue { get; set; }
    [ProtoMember(3)] public double Value { get; set; }
}

[ProtoContract]
public class SkillLevelInfo
{
    [ProtoMember(1)] public string SkillId { get; set; } = string.Empty;
    [ProtoMember(2)] public int SkillLevel { get; set; }
    [ProtoMember(3)] public int SkillMaxLevel { get; set; }
}

[ProtoContract]
public class SkillInfo
{
    [ProtoMember(1)] public List<SkillLevelInfo> LevelInfo { get; set; } = [];
    [ProtoMember(2)] public string NormalSkill { get; set; } = string.Empty;
}

[ProtoContract]
public class CharTeamMemberInfo
{
    [ProtoMember(1)] public string NormalSkillId { get; set; } = string.Empty;
}

[ProtoContract]
public class CharTeamInfo
{
    [ProtoMember(1)] public string TeamName { get; set; } = string.Empty;
    [ProtoMember(2)] public List<ulong> CharTeam { get; set; } = [];
    [ProtoMember(3)] public ulong LeaderId { get; set; }
    [ProtoMember(4)] public Dictionary<ulong, CharTeamMemberInfo> MemberInfo { get; set; } = [];
}

[ProtoContract]
public class CharInfo
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(3)] public int Level { get; set; } = 1;
    [ProtoMember(4)] public int Exp { get; set; } = 0;
    [ProtoMember(5)] public int FinishBreakStage { get; set; } = 0;
    [ProtoMember(6)] public Dictionary<int, ulong> EquipCol { get; set; } = [];
    [ProtoMember(7)] public string NormalSkill { get; set; } = string.Empty;
    [ProtoMember(8)] public bool IsDead { get; set; } = false;
    [ProtoMember(9)] public BattleInfo? BattleInfo { get; set; }
    [ProtoMember(10)] public SkillInfo? SkillInfo { get; set; }
    [ProtoMember(11)] public Dictionary<string, int> EquipSuit { get; set; } = [];
    [ProtoMember(12)] public ulong WeaponId { get; set; } = 0;
    [ProtoMember(13)] public long OwnTime { get; set; }
}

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

// ── Login Sequence Packets ──

[ProtoContract]
public class ScSyncBaseData
{
    [ProtoMember(1)] public ulong RoleId { get; set; } = 1;
    [ProtoMember(2)] public string RoleName { get; set; } = "AliciaPlayer";
    [ProtoMember(3)] public uint Level { get; set; } = 1;
    [ProtoMember(4)] public uint Exp { get; set; } = 0;
    [ProtoMember(5)] public long ServerTime { get; set; }
    [ProtoMember(6)] public int ServerTimeZone { get; set; } = 0;
}

[ProtoContract]
public class ScSyncWallet
{
    [ProtoMember(1)] public List<MoneyInfo> MoneyList { get; set; } = [];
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
public class ScSyncCharBagInfo
{
    [ProtoMember(1)] public List<CharInfo> CharInfo { get; set; } = [];
    [ProtoMember(2)] public List<CharTeamInfo> TeamInfo { get; set; } = [];
    [ProtoMember(3)] public int CurrTeamIndex { get; set; } = 0;
    [ProtoMember(4)] public uint MaxCharTeamMemberCount { get; set; } = 4;
}

[ProtoContract]
public class ScSyncAllUnlock
{
    [ProtoMember(1)] public List<int> UnlockSystems { get; set; } = [];
}

[ProtoContract]
public class ScSyncAllGuide
{
    [ProtoMember(1)] public List<GuideGroupInfo> GuideGroupList { get; set; } = [];
    [ProtoMember(2)] public List<string> CompletedRepeatAcceptGuideGroupList { get; set; } = [];
}

[ProtoContract]
public class ScSyncAllBitset
{
    [ProtoMember(1)] public List<BitsetData> Bitset { get; set; } = [];
}

[ProtoContract]
public class ScSyncAllRoleScene
{
    [ProtoMember(1)] public int SubmitEtherLevel { get; set; } = 1;
    [ProtoMember(2)] public int SubmitEtherCount { get; set; } = 0;
    [ProtoMember(3)] public List<AreaUnlockInfo> UnlockAreaInfo { get; set; } = [];
}

[ProtoContract]
public class ScSyncAttr
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public List<AttrInfo> AttrList { get; set; } = [];
}

[ProtoContract]
public class ScCharSyncStatus
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public bool IsDead { get; set; }
    [ProtoMember(3)] public BattleInfo? BattleInfo { get; set; }
}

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
    [ProtoMember(12)] public SceneImplEmpty? Empty { get; set; } = new();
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

// ── Mission Packets ──

[ProtoContract]
public class QuestObjective
{
    [ProtoMember(1)] public string ConditionId { get; set; } = string.Empty;
    [ProtoMember(3)] public bool IsComplete { get; set; } = true;
    [ProtoMember(4)] public Dictionary<string, int> Values { get; set; } = [];
}

[ProtoContract]
public class Quest
{
    [ProtoMember(1)] public string QuestId { get; set; } = string.Empty;
    [ProtoMember(2)] public int QuestState { get; set; } = 2;
    [ProtoMember(4)] public List<QuestObjective> QuestObjectives { get; set; } = [];
}

[ProtoContract]
public class Mission
{
    [ProtoMember(1)] public string MissionId { get; set; } = string.Empty;
    [ProtoMember(2)] public int MissionState { get; set; } = 1;
    [ProtoMember(3)] public int SucceedId { get; set; } = 0;
}

[ProtoContract]
public class ScSyncAllMission
{
    [ProtoMember(1)] public string TrackMissionId { get; set; } = string.Empty;
    [ProtoMember(2)] public Dictionary<string, Mission> Missions { get; set; } = [];
    [ProtoMember(3)] public Dictionary<string, Quest> CurQuests { get; set; } = [];
}

// ── Mail Packets ──

[ProtoContract]
public class ScSyncAllMail
{
    [ProtoMember(1)] public List<ulong> MailIdList { get; set; } = [];
    [ProtoMember(2)] public bool NewMailTag { get; set; } = false;
}

[ProtoContract]
public class ScNewMailNotify
{
    [ProtoMember(1)] public List<ulong> MailIdList { get; set; } = [];
}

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
    [ProtoMember(11)] public Dictionary<int, uint> ComponentPos { get; set; } = [];
    [ProtoMember(12)] public List<ScdFactorySyncComponent> Components { get; set; } = [];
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
    [ProtoMember(11)] public string CurrentRegion { get; set; } = "test01";
    [ProtoMember(12)] public List<ScdFactorySyncRegion> Regions { get; set; } = [];
    [ProtoMember(13)] public List<ScdFactorySyncQuickbar> Quickbars { get; set; } = [];
}

[ProtoContract]
public class CsFactoryHsInout
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(2)] public bool InOut { get; set; }
}

[ProtoContract]
public class CsCharBagSetTeamLeader
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2)] public ulong LeaderId { get; set; }
}

[ProtoContract]
public class ScCharBagSetTeamLeader
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2)] public ulong LeaderId { get; set; }
}

[ProtoContract]
public class CsCharBagSetCurrTeamIndex
{
    [ProtoMember(1)] public int CurrTeamIndex { get; set; }
}

[ProtoContract]
public class ScCharBagSetCurrTeamIndex
{
    [ProtoMember(1)] public int CurrTeamIndex { get; set; }
}

[ProtoContract]
public class CsCharSetBattleInfo
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public BattleInfo? BattleInfo { get; set; }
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
public class CsBitsetAdd
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<uint> Value { get; set; } = [];
}

[ProtoContract]
public class ScBitsetAdd
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<uint> Value { get; set; } = [];
    [ProtoMember(3)] public int Source { get; set; }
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
