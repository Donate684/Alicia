using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsPrtsMarkRead
{
    [ProtoMember(1)] public string PrtsId { get; set; } = string.Empty;
}

[ProtoContract]
public sealed class CsPrtsMarkTerminalRead
{
    [ProtoMember(1)] public string TerminalContentId { get; set; } = string.Empty;
}
