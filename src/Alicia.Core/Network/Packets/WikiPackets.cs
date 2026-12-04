using System.Collections.Generic;
using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsUnlockWiki
{
    [ProtoMember(1)] public uint WikiId { get; set; }
}

[ProtoContract]
public sealed class CsMarkWikiRead
{
    [ProtoMember(1, IsPacked = false)] public List<uint> WikiIds { get; set; } = [];
}

[ProtoContract]
public sealed class CsWikiPin
{
    [ProtoMember(1)] public int PinType { get; set; }
    [ProtoMember(2)] public string PinId { get; set; } = string.Empty;
}

[ProtoContract]
public sealed class ScSyncWikiPin
{
    [ProtoMember(1)] public Dictionary<int, string> PinMap { get; set; } = [];
}
