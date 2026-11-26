using System.Collections.Generic;
using ProtoBuf;

namespace Alicia.Core.Network.Packets;

// ── Instanced Item & Depot Modification Packets ──

[ProtoContract]
public class ItemInstEmpty { }

[ProtoContract]
public class WeaponData
{
    [ProtoMember(1)] public ulong InstId { get; set; }
    [ProtoMember(2)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(3)] public ulong Exp { get; set; }
    [ProtoMember(4)] public ulong WeaponLv { get; set; }
    [ProtoMember(5)] public ulong RefineLv { get; set; }
    [ProtoMember(6)] public ulong BreakthroughLv { get; set; }
    [ProtoMember(7)] public ulong EquipCharId { get; set; }
    [ProtoMember(8)] public ulong AttachGemId { get; set; }
}

[ProtoContract]
public class GemData
{
    [ProtoMember(1)] public ulong GemId { get; set; }
    [ProtoMember(2)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(3)] public int TotalCost { get; set; }
    [ProtoMember(4)] public List<string> Terms { get; set; } = [];
    [ProtoMember(5)] public ulong WeaponId { get; set; }
}

[ProtoContract]
public class EquipAttr
{
    [ProtoMember(1)] public int AttrType { get; set; }
    [ProtoMember(2)] public int ModifierType { get; set; }
    [ProtoMember(3)] public double ModifierValue { get; set; }
}

[ProtoContract]
public class EquipData
{
    [ProtoMember(1)] public ulong EquipId { get; set; }
    [ProtoMember(2)] public string TemplateId { get; set; } = string.Empty;
    [ProtoMember(3)] public ulong EquipCharId { get; set; }
    [ProtoMember(4)] public List<EquipAttr> Attrs { get; set; } = [];
}

[ProtoContract]
public class ItemInst
{
    [ProtoMember(1)] public ulong InstId { get; set; }
    [ProtoMember(2)] public EquipData? Equip { get; set; }
    [ProtoMember(3)] public GemData? Gem { get; set; }
    [ProtoMember(4)] public WeaponData? Weapon { get; set; }
    [ProtoMember(31)] public ItemInstEmpty? Empty { get; set; }
    [ProtoMember(101)] public bool IsLock { get; set; }
    [ProtoMember(102)] public bool IsNew { get; set; }
}

[ProtoContract]
public class RewardItem
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public long Count { get; set; }
    [ProtoMember(3)] public ItemInst? Inst { get; set; }
}

[ProtoContract]
public class ScdItemDepotModify
{
    [ProtoMember(1)] public Dictionary<string, long> Items { get; set; } = [];
    [ProtoMember(2)] public List<ScdItemGrid> InstList { get; set; } = [];
    [ProtoMember(3, IsPacked = false)] public List<ulong> DelInstList { get; set; } = [];
}

[ProtoContract]
public class ScdItemBagModify
{
    [ProtoMember(1)] public int GridLimit { get; set; }
    [ProtoMember(2)] public List<ScdItemGrid> Grids { get; set; } = [];
    [ProtoMember(3, IsPacked = false)] public List<int> DelList { get; set; } = [];
}

[ProtoContract]
public class ScItemBagSyncModify
{
    [ProtoMember(1)] public Dictionary<int, ScdItemDepotModify> Depot { get; set; } = [];
    [ProtoMember(2)] public ScdItemBagModify? Bag { get; set; }
    [ProtoMember(3)] public ScdItemDepotModify? FactoryDepot { get; set; }
    [ProtoMember(4)] public Dictionary<string, bool> CannotDestroy { get; set; } = [];
    [ProtoMember(11)] public ScdItemUseBlackboard? UseBlackboard { get; set; }
    [ProtoMember(12)] public bool IsNew { get; set; }
}

[ProtoContract]
public class RemoveItemNewData
{
    [ProtoMember(1)] public int DepotType { get; set; }
    [ProtoMember(2)] public List<ulong> InstIds { get; set; } = [];
}

[ProtoContract]
public class CsRemoveItemNewTags
{
    [ProtoMember(1)] public List<uint> ItemIds { get; set; } = [];
    [ProtoMember(2)] public List<RemoveItemNewData> InstData { get; set; } = [];
}

[ProtoContract]
public class ScRemoveItemNewTags { }

// ── Item Use & Crafting Contracts ──

[ProtoContract]
public class CsItemBagUseItem
{
    [ProtoMember(1)] public int GridIndex { get; set; }
    [ProtoMember(2)] public long Count { get; set; }
    [ProtoMember(3, IsPacked = false)] public List<ulong> CharInstIdList { get; set; } = [];
}

[ProtoContract]
public class ScItemBagUseItem
{
    [ProtoMember(1)] public int Result { get; set; }
    [ProtoMember(2)] public ScdItemGrid? UsedItem { get; set; }
    [ProtoMember(3, IsPacked = false)] public List<ulong> CharInstIdList { get; set; } = [];
}

[ProtoContract]
public class CsFactoryWorkshopMake
{
    [ProtoMember(1)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(2)] public int Multi { get; set; }
}

[ProtoContract]
public class CsFactoryProcessorMakeItem
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(4)] public int Count { get; set; }
}

[ProtoContract]
public class ScFactoryProcessorRet
{
    [ProtoMember(1)] public List<ScdItemGrid> NewItems { get; set; } = [];
}

// ── Weapon & Equip Packets ──

[ProtoContract]
public class CsWeaponPuton
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public ulong WeaponId { get; set; }
}

[ProtoContract]
public class ScWeaponPuton
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public ulong WeaponId { get; set; }
    [ProtoMember(3)] public ulong OffWeaponId { get; set; }
    [ProtoMember(4)] public ulong PutOffCharId { get; set; }
}

[ProtoContract]
public class CsWeaponAddExp
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public Dictionary<string, ulong> CostItemId2Count { get; set; } = [];
    [ProtoMember(3)] public List<ulong> CostWeaponIds { get; set; } = [];
}

[ProtoContract]
public class ScWeaponAddExp
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public ulong NewExp { get; set; }
    [ProtoMember(3)] public ulong WeaponLv { get; set; }
}

[ProtoContract]
public class CsWeaponBreakthrough
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
}

[ProtoContract]
public class ScWeaponBreakthrough
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public ulong BreakthroughLv { get; set; }
}

[ProtoContract]
public class CsWeaponAttachGem
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public ulong GemId { get; set; }
}

[ProtoContract]
public class ScWeaponAttachGem
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public ulong GemId { get; set; }
    [ProtoMember(3)] public ulong DetachGemId { get; set; }
    [ProtoMember(4)] public ulong DetachGemWeaponId { get; set; }
}

[ProtoContract]
public class CsWeaponDetachGem
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
}

[ProtoContract]
public class ScWeaponDetachGem
{
    [ProtoMember(1)] public ulong WeaponId { get; set; }
    [ProtoMember(2)] public ulong DetachGemId { get; set; }
}

[ProtoContract]
public class CsEquipPuton
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public int SlotId { get; set; }
    [ProtoMember(3)] public ulong EquipId { get; set; }
}

[ProtoContract]
public class ScEquipPuton
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public int SlotId { get; set; }
    [ProtoMember(3)] public ulong EquipId { get; set; }
    [ProtoMember(4)] public Dictionary<string, int> SuitInfo { get; set; } = [];
    [ProtoMember(5)] public ulong PutOffCharId { get; set; }
    [ProtoMember(6)] public Dictionary<string, int> OldOwnerSuitInfo { get; set; } = [];
}

[ProtoContract]
public class CsEquipPutoff
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public int SlotId { get; set; }
}

[ProtoContract]
public class ScEquipPutoff
{
    [ProtoMember(1)] public ulong CharId { get; set; }
    [ProtoMember(2)] public int SlotId { get; set; }
    [ProtoMember(3)] public Dictionary<string, int> SuitInfo { get; set; } = [];
}
