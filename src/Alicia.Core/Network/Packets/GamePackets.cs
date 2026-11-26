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
