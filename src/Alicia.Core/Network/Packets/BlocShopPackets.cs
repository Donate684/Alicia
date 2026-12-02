using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsBlocShopBuy
{
    [ProtoMember(1)] public string ShopId { get; set; } = "";
    [ProtoMember(2)] public int PosId { get; set; }
    [ProtoMember(3)] public int Count { get; set; }
}

[ProtoContract]
public sealed class ScBlocShopBuy
{
    [ProtoMember(2)] public string ShopId { get; set; } = "";
    [ProtoMember(3)] public int PosId { get; set; }
    [ProtoMember(4)] public int Count { get; set; }
}

[ProtoContract]
public sealed class ScSyncAllBloc
{
    [ProtoMember(1)] public List<BlocInfo> Blocs { get; set; } = [];
    [ProtoMember(2)] public List<ShopInfo> Shops { get; set; } = [];
}

[ProtoContract]
public sealed class BlocInfo
{
    [ProtoMember(1)] public string BlocId { get; set; } = "";
    [ProtoMember(2)] public int Level { get; set; }
    [ProtoMember(3)] public int Exp { get; set; }
}

[ProtoContract]
public sealed class ShopInfo
{
    [ProtoMember(1)] public string ShopId { get; set; } = "";
    [ProtoMember(2)] public int Type { get; set; }
    [ProtoMember(3)] public Dictionary<int, int> AlreadySellCount { get; set; } = [];
    [ProtoMember(4)] public List<DiscountInfo> DiscountInfo { get; set; } = [];
}

[ProtoContract]
public sealed class DiscountInfo
{
    [ProtoMember(1)] public int PosId { get; set; }
    [ProtoMember(2)] public int Discount { get; set; }
}
