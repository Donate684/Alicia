using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsEnterDungeon
{
    [ProtoMember(1, IsPacked = false)] public List<ulong> CharTeam { get; set; } = [];
    [ProtoMember(2)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class ScEnterDungeon
{
    [ProtoMember(1, IsPacked = false)] public List<ulong> CharTeam { get; set; } = [];
    [ProtoMember(2)] public ulong TeamIdx { get; set; }
    [ProtoMember(3)] public string DungeonId { get; set; } = "";
    [ProtoMember(4)] public string SceneId { get; set; } = "";
}

[ProtoContract]
public sealed class CsLeaveDungeon
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class ScLeaveDungeon
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class CsRestartDungeon
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class ScRestartDungeon
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class SceneImplDungeon
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
    [ProtoMember(2)] public long ChallengeExpireTs { get; set; }
    [ProtoMember(3)] public long LeaveDungeonTs { get; set; }
    [ProtoMember(4)] public bool IsReward { get; set; }
    [ProtoMember(5)] public bool IsCalc { get; set; }
    [ProtoMember(6)] public bool IsPass { get; set; }
}

[ProtoContract]
public sealed class ScSyncDungeonChallengeStatus
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
    [ProtoMember(2)] public bool IsPass { get; set; }
    [ProtoMember(3)] public long LeaveTs { get; set; }
}

[ProtoContract]
public sealed class ScStartDungeonChallenge
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
    [ProtoMember(2)] public long ChallengeExpireTs { get; set; }
}

[ProtoContract]
public sealed class ScSyncDungeonPassStatus
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
    [ProtoMember(2)] public bool IsPass { get; set; }
}

[ProtoContract]
public sealed class CsDungeonReward
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
}

[ProtoContract]
public sealed class ScDungeonReward
{
    [ProtoMember(1)] public string DungeonId { get; set; } = "";
    [ProtoMember(2)] public bool IsPass { get; set; }
    [ProtoMember(3)] public long LeaveTs { get; set; }
}
