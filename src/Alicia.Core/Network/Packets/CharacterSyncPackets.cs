using ProtoBuf;
using System.Collections.Generic;

namespace Alicia.Core.Network.Packets;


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
public class ScSyncCharBagInfo
{
    [ProtoMember(1)] public List<CharInfo> CharInfo { get; set; } = [];
    [ProtoMember(2)] public List<CharTeamInfo> TeamInfo { get; set; } = [];
    [ProtoMember(3)] public int CurrTeamIndex { get; set; } = 0;
    [ProtoMember(4)] public uint MaxCharTeamMemberCount { get; set; } = 4;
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
