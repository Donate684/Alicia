using System.Collections.Generic;
using ProtoBuf;

namespace Alicia.Core.Network.Packets;

// ── LevelScript Packets ──

[ProtoContract]
public class CsSceneSetLevelScriptActive
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public bool IsActive { get; set; }
}

[ProtoContract]
public class ScSceneLevelScriptStateNotify
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public int State { get; set; }
}

[ProtoContract]
public class CsSceneUpdateLevelScriptProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class ScSceneUpdateLevelScriptProperty
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
    [ProtoMember(4)] public bool ClientOperate { get; set; }
}

[ProtoContract]
public class CsSceneLevelScriptEventTrigger
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public string EventName { get; set; } = string.Empty;
    [ProtoMember(4)] public Dictionary<string, DynamicParameter> Properties { get; set; } = [];
}

[ProtoContract]
public class ScSceneLevelScriptEventTrigger { }

[ProtoContract]
public class CsSceneCommitLevelScriptCacheStep
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
}

[ProtoContract]
public class CsSceneResetLevelScript
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public int ScriptId { get; set; }
    [ProtoMember(3)] public bool ResetProperties { get; set; }
}

// ── Mission, Quest, Dialog & Guide Packets ──

[ProtoContract]
public class RoleBaseInfo
{
    [ProtoMember(1)] public ulong LeaderCharId { get; set; }
    [ProtoMember(2)] public Vector? LeaderPosition { get; set; }
    [ProtoMember(3)] public Vector? LeaderRotation { get; set; }
    [ProtoMember(4)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(11)] public ulong ServerTs { get; set; }
}

[ProtoContract]
public class ObjectiveValueOp
{
    [ProtoMember(1)] public string ConditionId { get; set; } = string.Empty;
    [ProtoMember(2)] public int Value { get; set; }
    [ProtoMember(3)] public bool IsAdd { get; set; }
}

[ProtoContract]
public class CsUpdateQuestObjective
{
    [ProtoMember(1)] public string QuestId { get; set; } = string.Empty;
    [ProtoMember(2)] public List<ObjectiveValueOp> ObjectiveValueOps { get; set; } = [];
}

[ProtoContract]
public class ScQuestObjectivesUpdate
{
    [ProtoMember(1)] public string QuestId { get; set; } = string.Empty;
    [ProtoMember(4)] public List<QuestObjective> QuestObjectives { get; set; } = [];
}

[ProtoContract]
public class ScQuestStateUpdate
{
    [ProtoMember(1)] public string QuestId { get; set; } = string.Empty;
    [ProtoMember(2)] public int QuestState { get; set; }
    [ProtoMember(10)] public RoleBaseInfo? RoleBaseInfo { get; set; }
}

[ProtoContract]
public class ScMissionStateUpdate
{
    [ProtoMember(1)] public string MissionId { get; set; } = string.Empty;
    [ProtoMember(2)] public int MissionState { get; set; }
    [ProtoMember(3)] public int SucceedId { get; set; }
    [ProtoMember(10)] public RoleBaseInfo? RoleBaseInfo { get; set; }
}

[ProtoContract]
public class CsTrackMission
{
    [ProtoMember(1)] public string MissionId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScTrackMissionChange
{
    [ProtoMember(1)] public string MissionId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsStopTrackingMission { }

[ProtoContract]
public class CsAcceptMission
{
    [ProtoMember(1)] public string MissionId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsFinishDialog
{
    [ProtoMember(1)] public string DialogId { get; set; } = string.Empty;
    [ProtoMember(2)] public List<string> TrunkIdList { get; set; } = [];
}

[ProtoContract]
public class ScFinishDialog
{
    [ProtoMember(1)] public string DialogId { get; set; } = string.Empty;
    [ProtoMember(2)] public List<string> TrunkIdList { get; set; } = [];
}

[ProtoContract]
public class GuideGroupInfo
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
    [ProtoMember(2)] public int GuideState { get; set; }
}

[ProtoContract]
public class CsCompleteGuideGroup
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScCompleteGuideGroup
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsCompleteGuideGroupKeyStep
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScCompleteGuideGroupKeyStep
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScAcceptGuideGroup
{
    [ProtoMember(1)] public string GuideGroupId { get; set; } = string.Empty;
}
