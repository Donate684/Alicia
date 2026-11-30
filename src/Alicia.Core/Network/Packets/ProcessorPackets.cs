using ProtoBuf;

namespace Alicia.Core.Network.Packets;

[ProtoContract]
public sealed class CsFactoryProcessorMakeEquip
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(4)] public int Count { get; set; }
    [ProtoMember(5)] public bool UseRefinePoint { get; set; }
}

[ProtoContract]
public sealed class CsFactoryProcessorMakeGem
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(4)] public int Count { get; set; }
    [ProtoMember(11, IsPacked = false)] public List<ulong> CostGemInstIds { get; set; } = [];
}

[ProtoContract]
public sealed class CsFactoryProcessorRecastGem
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(4)] public int Count { get; set; }
    [ProtoMember(11, IsPacked = false)] public List<ulong> CostGemInstIds { get; set; } = [];
}

[ProtoContract]
public sealed class CsFactoryProcessorMarkUnlockFormulaRead
{
    [ProtoMember(1)] public List<string> ReadFormulaIds { get; set; } = [];
}

[ProtoContract]
public sealed class ScFactoryModifyProcessor
{
    [ProtoMember(1)] public List<ScdFactoryProcessorMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactoryProcessorMachine> DelList { get; set; } = [];
    [ProtoMember(11)] public List<string> NewUnlockedFormulaAppend { get; set; } = [];
    [ProtoMember(12)] public List<string> NewUnlockedFormulaRemove { get; set; } = [];
}

// Original CS_RED_DOT_READ_FORMULA, command432. Readers accept native packed input too.
[ProtoContract]
public sealed class CsRedDotReadFormula
{
    [ProtoMember(1, IsPacked = false)] public List<uint> FormulaIds { get; set; } = [];
}
