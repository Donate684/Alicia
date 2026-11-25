using ProtoBuf;
using System;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public class CsLogin
{
    [ProtoMember(1)] public string Uid { get; set; } = string.Empty;
    [ProtoMember(2)] public string Token { get; set; } = string.Empty;
    [ProtoMember(3)] public string Channel { get; set; } = string.Empty;
    [ProtoMember(4)] public int ServerGroup { get; set; }
    [ProtoMember(5)] public ulong LastRecvDownSeqId { get; set; }
    [ProtoMember(6)] public string ClientVersion { get; set; } = string.Empty;
    [ProtoMember(7)] public string ClientResVersion { get; set; } = string.Empty;
    [ProtoMember(8)] public byte[] Extra { get; set; } = [];
}

[ProtoContract]
public class ScLogin
{
    [ProtoMember(1)] public string Uid { get; set; } = string.Empty;
    [ProtoMember(2)] public bool IsFirstLogin { get; set; }
    [ProtoMember(3)] public byte[] ServerPublicKey { get; set; } = [];
    [ProtoMember(4)] public byte[] ServerEncrypNonce { get; set; } = [];
    [ProtoMember(5)] public ulong LastRecvUpSeqId { get; set; }
    [ProtoMember(6)] public bool IsReconnect { get; set; }
    [ProtoMember(7)] public bool IsEnc { get; set; }
    [ProtoMember(8)] public bool IsClientReconnect { get; set; }
}

[ProtoContract]
public class CsPing
{
    [ProtoMember(1)] public ulong ClientTime { get; set; }
}

[ProtoContract]
public class ScPing
{
    [ProtoMember(1)] public ulong ClientTime { get; set; }
    [ProtoMember(2)] public ulong ServerTime { get; set; }
}

[ProtoContract]
public class CsFlushSync
{
}

[ProtoContract]
public class ScFlushSync
{
}

[ProtoContract]
public class ScNtfErrorCode
{
    [ProtoMember(1)] public int ErrorCode { get; set; }
    [ProtoMember(2)] public string Details { get; set; } = string.Empty;
}
