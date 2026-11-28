using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class ScSyncFullDungeonStatus
{
    [ProtoMember(1)] public uint CurStamina { get; set; }
    [ProtoMember(2)] public uint MaxStamina { get; set; }
    [ProtoMember(3)] public long NextRecoverTime { get; set; }
    [ProtoMember(4)] public List<string> PassedDungeonIds { get; set; } = [];
}

[ProtoContract]
public sealed class ScSyncStamina
{
    [ProtoMember(1)] public uint CurStamina { get; set; }
    [ProtoMember(2)] public uint MaxStamina { get; set; }
    [ProtoMember(3)] public long NextRecoverTime { get; set; }
    [ProtoMember(4)] public int Delta { get; set; }
}

[ProtoContract]
public sealed class CsDungeonRecoverAp
{
    [ProtoMember(1)] public ulong CostCount { get; set; }
}
