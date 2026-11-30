using ProtoBuf;
namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class ScdFactoryHsFb
{
    [ProtoMember(1)] public uint ComponentId { get; set; }
    [ProtoMember(4)] public ScdFactoryHsFbCollector? Collector { get; set; }
    [ProtoMember(6)] public ScdFactoryHsFbCacheTransport? CacheTransport { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbCollector
{
    [ProtoMember(1)] public long ProgressIncrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
}

[ProtoContract]
public sealed class ScdFactoryHsFbCacheTransport
{
    [ProtoMember(1)] public long ProgressIncrPerMs { get; set; }
    [ProtoMember(2)] public long CurrentProgress { get; set; }
}
