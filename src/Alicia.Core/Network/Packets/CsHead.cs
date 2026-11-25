using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public class CsHead
{
    [ProtoMember(1)]
    public int MsgId { get; set; }

    [ProtoMember(2)]
    public ulong UpSeqId { get; set; }

    [ProtoMember(3)]
    public ulong DownSeqId { get; set; }
}
