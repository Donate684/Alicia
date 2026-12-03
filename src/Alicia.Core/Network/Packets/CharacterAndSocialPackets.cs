using System.Collections.Generic;
using ProtoBuf;

namespace Alicia.Core.Network.Packets;

// ── Character Progression, Skills & Teams ──

[ProtoContract]
public class ScCharBagAddChar
{
    [ProtoMember(1)] public CharInfo? Character { get; set; }
}

[ProtoContract]
public class ItemInfo
{
    [ProtoMember(1)] public string ResId { get; set; } = string.Empty;
    [ProtoMember(2)] public int ResCount { get; set; }
}

[ProtoContract]
public class CsCharLevelUp
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public List<ItemInfo> Items { get; set; } = [];
}

[ProtoContract]
public class ScCharLevelUp
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
}

[ProtoContract]
public class ScCharSyncLevelExp
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public int Level { get; set; }
    [ProtoMember(3)] public int Exp { get; set; }
}

[ProtoContract]
public class CsCharBreak
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public int Stage { get; set; }
}

[ProtoContract]
public class ScCharBreak
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public int Stage { get; set; }
}

[ProtoContract]
public class CsCharSetNormalSkill
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public string NormalSkillId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScCharSetNormalSkill
{
    [ProtoMember(1)] public ulong CharObjId { get; set; }
    [ProtoMember(2)] public string NormalSkillId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsCharSkillLevelUp
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public string SkillId { get; set; } = string.Empty;
    [ProtoMember(3)] public int SkillType { get; set; }
}

[ProtoContract]
public class ScCharSkillLevelUp
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public SkillLevelInfo? LevelInfo { get; set; }
}

[ProtoContract]
public class CsCharSetTeamSkill
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public int TeamIdx { get; set; }
    [ProtoMember(3)] public string NormalSkillId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScCharSetTeamSkill
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public int TeamIdx { get; set; }
    [ProtoMember(3)] public string NormalSkillId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsCharBagSetTeam
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2, IsPacked = false)] public List<ulong> CharTeam { get; set; } = [];
}

[ProtoContract]
public class ScCharBagSetTeam
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2, IsPacked = false)] public List<ulong> CharTeam { get; set; } = [];
}

[ProtoContract]
public class CsCharBagSetTeamName
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2)] public string TeamName { get; set; } = string.Empty;
}

[ProtoContract]
public class ScCharBagSetTeamName
{
    [ProtoMember(1)] public int TeamIndex { get; set; }
    [ProtoMember(2)] public string TeamName { get; set; } = string.Empty;
}

// ── Bitsets, Scene Checkpoints, SafeZones & Rewards ──

[ProtoContract]
public class CsBitsetRemove
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<uint> Value { get; set; } = [];
}

[ProtoContract]
public class ScBitsetRemove
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<uint> Value { get; set; } = [];
    [ProtoMember(3)] public int Source { get; set; }
}

[ProtoContract]
public class CsBitsetRemoveAll
{
    [ProtoMember(1)] public int Type { get; set; }
}

[ProtoContract]
public class CsSceneSetLastRecordCampid
{
    [ProtoMember(1)] public int LastCampId { get; set; }
    [ProtoMember(2)] public Vector? Position { get; set; }
    [ProtoMember(3)] public Vector? Rotation { get; set; }
}

[ProtoContract]
public class ScSceneSetLastRecordCampid
{
    [ProtoMember(1)] public int LastCampId { get; set; }
}

[ProtoContract]
public class CsSceneSetSafeZone
{
    [ProtoMember(1)] public bool InZone { get; set; }
    [ProtoMember(2)] public ulong Id { get; set; }
}

[ProtoContract]
public class ScSceneSetSafeZone
{
    [ProtoMember(1)] public bool InZone { get; set; }
    [ProtoMember(2)] public ulong Id { get; set; }
}

[ProtoContract]
public class ScRewardToSceneBegin
{
    [ProtoMember(1)] public int RewardSourceType { get; set; }
    [ProtoMember(2)] public string SourceTemplateId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScRewardToSceneEnd { }

[ProtoContract]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix")]
public class SceneCollection
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public string PrefabId { get; set; } = string.Empty;
    [ProtoMember(3)] public int Count { get; set; }
}

[ProtoContract]
public class ScSceneCollectionSync
{
    [ProtoMember(1)] public List<SceneCollection> CollectionList { get; set; } = [];
}

[ProtoContract]
public class ScSceneCollectionModify
{
    [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
    [ProtoMember(2)] public string PrefabId { get; set; } = string.Empty;
    [ProtoMember(3)] public int Count { get; set; }
}

[ProtoContract]
public class CsSceneSubmitEther { }

[ProtoContract]
public class ScSceneSubmitEther
{
    [ProtoMember(1)] public int Level { get; set; }
    [ProtoMember(2)] public int Count { get; set; }
}

// ── Mail & Error Notification Packets ──

[ProtoContract]
public class MailContent
{
    [ProtoMember(1)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(2)] public string Title { get; set; } = string.Empty;
    [ProtoMember(3)] public string Content { get; set; } = string.Empty;
    [ProtoMember(4)] public string SenderName { get; set; } = string.Empty;
    [ProtoMember(5)] public string SenderIcon { get; set; } = string.Empty;
    [ProtoMember(6)] public Dictionary<string, string> Params { get; set; } = [];
}

[ProtoContract]
public class CsMailDef
{
    [ProtoMember(1)] public int MailType { get; set; }
    [ProtoMember(2)] public ulong MailId { get; set; }
    [ProtoMember(3)] public long ExpireTime { get; set; }
    [ProtoMember(4)] public bool IsRead { get; set; }
    [ProtoMember(5)] public bool IsAttachmentGot { get; set; }
    [ProtoMember(6)] public long SendTime { get; set; }
    [ProtoMember(7)] public MailContent? MailContent { get; set; }
    [ProtoMember(8)] public List<RewardItem> ItemList { get; set; } = [];
}

[ProtoContract]
public class CsGetMail
{
    [ProtoMember(1)] public List<ulong> MailIdList { get; set; } = [];
}

[ProtoContract]
public class ScGetMail
{
    [ProtoMember(1)] public List<CsMailDef> MailList { get; set; } = [];
    [ProtoMember(2)] public bool HasExtraAttachmentItem { get; set; }
}

[ProtoContract]
public class CsReadMail
{
    [ProtoMember(1)] public ulong MailId { get; set; }
}

[ProtoContract]
public class ScReadMail
{
    [ProtoMember(1)] public ulong MailId { get; set; }
}

[ProtoContract]
public class CsDeleteMail
{
    [ProtoMember(1)] public ulong MailId { get; set; }
}

[ProtoContract]
public class CsDeleteAllMail
{
    [ProtoMember(1)] public List<int> MailTypeList { get; set; } = [];
}

[ProtoContract]
public class ScDelMailNotify
{
    [ProtoMember(1)] public List<ulong> MailIdList { get; set; } = [];
}

[ProtoContract]
public class CsGetMailAttachment
{
    [ProtoMember(1)] public ulong MailId { get; set; }
}

[ProtoContract]
public class CsGetAllMailAttachment
{
    [ProtoMember(1)] public List<int> MailTypeList { get; set; } = [];
}

[ProtoContract]
public class ScGetMailAttachment
{
    [ProtoMember(1)] public List<ulong> SuccessMailIdList { get; set; } = [];
    [ProtoMember(2)] public List<ulong> FailedMailIdList { get; set; } = [];
}
