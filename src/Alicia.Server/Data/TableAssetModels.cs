using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alicia.Core.Network;

namespace Alicia.Server.Data;

internal sealed class EtherTable
{
    public Dictionary<int, EtherStage> EtherSubmitTable { get; set; } = [];
}

internal sealed record EtherStage(int Level, int Count, string RewardId);

public sealed class CharacterTableWrapper
{
    [JsonPropertyName("characterTable")]
    public Dictionary<string, CharacterDef>? CharacterTable { get; set; }

    [JsonPropertyName("characterConst")]
    public CharacterConstDef? CharacterConst { get; set; }
}

public sealed class CharacterConstDef
{
    [JsonPropertyName("maxLevel")] public int MaxLevel { get; set; }
    [JsonPropertyName("maxBreak")] public int MaxBreak { get; set; }
    [JsonPropertyName("levelUpExp")] public List<int> LevelUpExp { get; set; } = [];
    [JsonPropertyName("levelUpGold")] public List<int> LevelUpGold { get; set; } = [];
    [JsonPropertyName("breakData")] public List<CharacterExpStageDef> BreakData { get; set; } = [];
}

public sealed class CharacterExpStageDef
{
    [JsonPropertyName("maxLevel")] public int MaxLevel { get; set; }
    [JsonPropertyName("availableExpItems")] public List<string> AvailableExpItems { get; set; } = [];
}

public sealed class CharacterDef
{
    [JsonPropertyName("charId")] public string CharId { get; set; } = string.Empty;
    [JsonPropertyName("engName")] public string EngName { get; set; } = string.Empty;
    [JsonPropertyName("profession")] public int Profession { get; set; }
    [JsonPropertyName("weaponType")] public int WeaponType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
    [JsonPropertyName("breakData")] public List<CharBreakDataDef> BreakData { get; set; } = [];
    [JsonPropertyName("attributes")] public List<CharAttributesDef> Attributes { get; set; } = [];
    [JsonPropertyName("skillLevelUp")] public List<CharacterSkillUpgradeDef> SkillLevelUp { get; set; } = [];
    [JsonPropertyName("facSkills")] public List<CharacterFactorySkillDef> FactorySkills { get; set; } = [];
}

public sealed class CharacterFactorySkillDef
{
    public string SkillId { get; set; } = string.Empty;
    public int BreakStage { get; set; }
    public int SkillIndex { get; set; }
}

public sealed class CharacterSkillUpgradeDef
{
    [JsonPropertyName("skillID")] public string SkillId { get; set; } = string.Empty;
    [JsonPropertyName("skillType")] public int SkillType { get; set; }
    [JsonPropertyName("level")] public int Level { get; set; }
    [JsonPropertyName("goldCost")] public long GoldCost { get; set; }
    [JsonPropertyName("itemBundle")] public List<RewardBundle> Items { get; set; } = [];
}

public sealed class CharBreakDataDef
{
    [JsonPropertyName("breakStage")] public int BreakStage { get; set; }
    [JsonPropertyName("maxLevel")] public int MaxLevel { get; set; }
    [JsonPropertyName("requiredItem")] public List<ItemCountDef> RequiredItem { get; set; } = [];
}

public sealed class CharAttributesDef
{
    [JsonPropertyName("level")] public int Level { get; set; }
    [JsonPropertyName("breakStage")] public int BreakStage { get; set; }
    [JsonPropertyName("hp")] public double Hp { get; set; }
    [JsonPropertyName("atk")] public double Atk { get; set; }
    [JsonPropertyName("def")] public double Def { get; set; }
    [JsonPropertyName("pen")] public double Pen { get; set; }
    [JsonPropertyName("physicalResistance")] public double PhysicalResistance { get; set; }
    [JsonPropertyName("fireResistance")] public double FireResistance { get; set; }
    [JsonPropertyName("pulseResistance")] public double PulseResistance { get; set; }
    [JsonPropertyName("crystResistance")] public double CrystResistance { get; set; }
    [JsonPropertyName("weight")] public double Weight { get; set; }
    [JsonPropertyName("criticalRate")] public double CriticalRate { get; set; }
    [JsonPropertyName("criticalDamage")] public double CriticalDamage { get; set; }
    [JsonPropertyName("normalAttackRange")] public double NormalAttackRange { get; set; }
    [JsonPropertyName("attackRate")] public double AttackRate { get; set; }
    [JsonPropertyName("hatred")] public double Hatred { get; set; }
    [JsonPropertyName("spawnEnergyShardEfficiency")] public double SpawnEnergyShardEfficiency { get; set; }
}

public sealed class SkillPatchBundleDef
{
    [JsonPropertyName("SkillPatchDataBundle")]
    public List<SkillPatchEntryDef> Entries { get; set; } = [];
}

public sealed class SkillPatchEntryDef
{
    [JsonPropertyName("skillId")] public string SkillId { get; set; } = string.Empty;
    [JsonPropertyName("level")] public int Level { get; set; }
}

public sealed class WeaponTableWrapper
{
    [JsonPropertyName("weaponBasicTable")]
    public Dictionary<string, WeaponDef>? WeaponBasicTable { get; set; }

    [JsonPropertyName("weaponExpItemTable")]
    public Dictionary<string, WeaponExpItemDef>? WeaponExpItemTable { get; set; }

    [JsonPropertyName("weaponUpgradeTemplateSumTable")]
    public Dictionary<string, WeaponUpgradeSumDef>? WeaponUpgradeTemplateSumTable { get; set; }

    [JsonPropertyName("weaponBreakThroughTemplateTable")]
    public Dictionary<string, WeaponBreakthroughDef>? WeaponBreakThroughTemplateTable { get; set; }
}

public sealed class WeaponDef
{
    [JsonPropertyName("weaponId")] public string WeaponId { get; set; } = string.Empty;
    [JsonPropertyName("levelTemplateId")] public string LevelTemplateId { get; set; } = string.Empty;
    [JsonPropertyName("breakthroughTemplateId")] public string BreakthroughTemplateId { get; set; } = string.Empty;
    [JsonPropertyName("weaponType")] public int WeaponType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
    [JsonPropertyName("maxLv")] public int MaxLv { get; set; }
}

public sealed class WeaponExpItemDef
{
    [JsonPropertyName("expItemId")] public string ExpItemId { get; set; } = string.Empty;
    [JsonPropertyName("itemExp")] public ulong ItemExp { get; set; }
}

public sealed class WeaponUpgradeSumDef
{
    [JsonPropertyName("list")] public List<WeaponUpgradeSumEntryDef> List { get; set; } = [];
}

public sealed class WeaponUpgradeSumEntryDef
{
    [JsonPropertyName("weaponLv")] public ulong WeaponLv { get; set; }
    [JsonPropertyName("lvUpExpSum")] public ulong LvUpExpSum { get; set; }
}

public sealed class WeaponBreakthroughDef
{
    [JsonPropertyName("list")] public List<WeaponBreakthroughEntryDef> List { get; set; } = [];
}

public sealed class WeaponBreakthroughEntryDef
{
    [JsonPropertyName("breakthroughLv")] public ulong BreakthroughLv { get; set; }
    [JsonPropertyName("breakthroughShowLv")] public ulong BreakthroughShowLv { get; set; }
    [JsonPropertyName("breakthroughGold")] public uint BreakthroughGold { get; set; }
    [JsonPropertyName("breakItemList")] public List<ItemCountDef> BreakItemList { get; set; } = [];
}

public sealed class ItemCountDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("count")] public uint Count { get; set; }
}

public sealed class EquipTableWrapper
{
    [JsonPropertyName("equipTierTable")]
    public Dictionary<string, EquipTierDef>? EquipTierTable { get; set; }
    [JsonPropertyName("equipBasicTable")]
    public Dictionary<string, EquipDef>? EquipBasicTable { get; set; }

    [JsonPropertyName("equipTable")]
    public Dictionary<string, EquipDef>? EquipTable { get; set; }
}

public sealed class EquipTierDef
{
    [JsonPropertyName("minWearLv")] public int MinWearLv { get; set; }
}

public sealed class EquipAttrModifierDef
{
    [JsonPropertyName("attrType")] public int AttrType { get; set; }
    [JsonPropertyName("attrValue")] public double AttrValue { get; set; }
    [JsonPropertyName("modifierType")] public int ModifierType { get; set; }
}

public sealed class EquipDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
    [JsonPropertyName("partType")] public int PartType { get; set; }
    [JsonPropertyName("suitID")] public string SuitId { get; set; } = string.Empty;
    [JsonPropertyName("tierId")] public string TierId { get; set; } = string.Empty;
    [JsonPropertyName("attrModifiers")] public List<EquipAttrModifierDef> AttrModifiers { get; set; } = [];
}

public sealed class ItemTableWrapper
{
    [JsonPropertyName("machineBlueprint2MachineItemTable")]
    public Dictionary<string, MachineBlueprintItemDef>? MachineBlueprintItems { get; set; }

    [JsonPropertyName("itemTable")]
    public Dictionary<string, ItemDef>? ItemTable { get; set; }

    [JsonPropertyName("expItemDataMap")]
    public Dictionary<string, ExpItemDataDef>? ExpItemDataMap { get; set; }

    [JsonPropertyName("useItem")]
    public Dictionary<string, ItemUseDef>? UseItem { get; set; }

    [JsonPropertyName("submitItem")]
    public Dictionary<string, SubmitItemTableDef>? SubmitItem { get; set; }
}

public sealed class SubmitItemTableDef
{
    [JsonPropertyName("submitId")] public string SubmitId { get; set; } = string.Empty;
    [JsonPropertyName("paramData")] public List<SubmitItemTermDef> ParamData { get; set; } = [];
}

public sealed class SubmitItemTermDef
{
    [JsonPropertyName("type")] public int Type { get; set; }
    [JsonPropertyName("paramList")] public List<SubmitItemParamDef> ParamList { get; set; } = [];
}

public sealed class SubmitItemParamDef
{
    [JsonPropertyName("valueStringList")] public List<string>? ValueStringList { get; set; }
    [JsonPropertyName("valueIntList")] public List<int>? ValueIntList { get; set; }
}

public sealed class ItemUseBlackboardDef
{
    [JsonPropertyName("key")] public string Key { get; set; } = string.Empty;
    [JsonPropertyName("value")] public double Value { get; set; }
    [JsonPropertyName("valueStr")] public string ValueStr { get; set; } = string.Empty;
}

public sealed class ItemUseDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
    [JsonPropertyName("useType")] public int UseType { get; set; }
    [JsonPropertyName("targetType")] public int TargetType { get; set; }
    [JsonPropertyName("buffId")] public string BuffId { get; set; } = string.Empty;
    [JsonPropertyName("cdGroup")] public string CdGroup { get; set; } = string.Empty;
    [JsonPropertyName("blackboard")] public List<ItemUseBlackboardDef> Blackboard { get; set; } = [];

    public double GetBlackboardValue(string key) =>
        Blackboard.FirstOrDefault(b => string.Equals(b.Key, key, StringComparison.OrdinalIgnoreCase))?.Value ?? 0.0;
}

public sealed class ExpItemDataDef
{
    [JsonPropertyName("expGain")] public long ExpGain { get; set; }
    [JsonPropertyName("expType")] public int ExpType { get; set; }
}

public sealed class ItemDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("modelKey")] public string ModelKey { get; set; } = string.Empty;
    [JsonPropertyName("type")] public int Type { get; set; }
    [JsonPropertyName("showingType")] public int ShowingType { get; set; }
    [JsonPropertyName("rarity")] public int Rarity { get; set; }
    [JsonPropertyName("maxBackpackStackCount")] public int MaxBackpackStackCount { get; set; }
    [JsonPropertyName("maxStackCount")] public int MaxStackCount { get; set; }
    [JsonPropertyName("valuableTabType")] public int ValuableTabType { get; set; }
    [JsonPropertyName("backpackCanDiscard")] public bool BackpackCanDiscard { get; set; }
    [JsonPropertyName("price")] public ulong Price { get; set; }

    public ItemDepotType DepotType => Enum.IsDefined(typeof(ItemDepotType), ValuableTabType)
        ? (ItemDepotType)ValuableTabType
        : ItemDepotType.Invalid;

    public CraftShowingType CraftSlot => Enum.IsDefined(typeof(CraftShowingType), ShowingType)
        ? (CraftShowingType)ShowingType
        : CraftShowingType.None;
}

public sealed class RewardDef
{
    [JsonPropertyName("rewardId")] public string RewardId { get; set; } = string.Empty;
    [JsonPropertyName("itemBundles")] public List<RewardBundle> ItemBundles { get; set; } = [];
}

public sealed class RewardBundle
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("count")] public long Count { get; set; }
}

public sealed class FactoryConstDef
{
    [JsonPropertyName("tickBasedTotalProgress")] public ulong TickBasedTotalProgress { get; set; }
    [JsonPropertyName("machineCrafterBufferSlotCount")] public int MachineCrafterBufferSlotCount { get; set; }
    [JsonPropertyName("packMergeDistance")] public float PackMergeDistance { get; set; }
    [JsonPropertyName("packPickDistance")] public float PackPickDistance { get; set; }
    [JsonPropertyName("packDropDistance")] public float PackDropDistance { get; set; }
    [JsonPropertyName("traderDefaultOrderType")] public string TraderDefaultOrderType { get; set; } = string.Empty;
    [JsonPropertyName("statisticBucketSteps")] public int StatisticBucketSteps { get; set; }
    [JsonPropertyName("statisticBucketCount")] public int StatisticBucketCount { get; set; }
    [JsonPropertyName("gridCargoMinDistance")] public ulong GridCargoMinDistance { get; set; }
    [JsonPropertyName("defaultKnowingItems")] public List<string> DefaultKnowingItems { get; set; } = [];
    [JsonPropertyName("workshopUpgradeMissionId")] public string WorkshopUpgradeMissionId { get; set; } = string.Empty;
    [JsonPropertyName("manualWorkQueueLength")] public int ManualWorkQueueLength { get; set; }
    [JsonPropertyName("manualWorkUnitSize")] public int ManualWorkUnitSize { get; set; }
    [JsonPropertyName("tradeOrderGenSpeed")] public int TradeOrderGenSpeed { get; set; }
    [JsonPropertyName("maxStatisticBookmarkNum")] public int MaxStatisticBookmarkNum { get; set; }
    [JsonPropertyName("outOfRangeHeight")] public float OutOfRangeHeight { get; set; }
}

public sealed class FactoryMapRegionDef
{
    [JsonPropertyName("list")] public List<FactoryMapEntryDef> List { get; set; } = [];
}

internal sealed class SceneCollectionTableEntry
{
    [JsonPropertyName("itemList")] public List<SceneCollectionItemDef> Items { get; set; } = [];
}

internal sealed class SceneCollectionItemDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = "";
    [JsonPropertyName("maxCount")] public int MaxCount { get; set; }
    [JsonPropertyName("extraBandwidthCapacity")] public int ExtraBandwidth { get; set; }
    [JsonPropertyName("extraBuildingNumLimit")] public int ExtraSpecialBuildings { get; set; }
}

public sealed class FactoryMapEntryDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("level")] public int Level { get; set; }
    [JsonPropertyName("posX")] public int PosX { get; set; }
    [JsonPropertyName("posY")] public int PosY { get; set; }
    [JsonPropertyName("rangeW")] public int RangeW { get; set; }
    [JsonPropertyName("rangeH")] public int RangeH { get; set; }
    [JsonPropertyName("icon")] public string Icon { get; set; } = string.Empty;
}

public sealed class FacRecyclerConstDef
{
    [JsonPropertyName("recTempStorageLength")] public int RecTempStorageLength { get; set; }
    [JsonPropertyName("recBasicGenerateTime")] public int RecBasicGenerateTime { get; set; }
    [JsonPropertyName("recRoundNeedValue")] public int RecRoundNeedValue { get; set; }
}

public sealed class FacSkillConstDef
{
    [JsonPropertyName("isOriginiumOre")] public List<string> IsOriginiumOre { get; set; } = [];
    [JsonPropertyName("isNotOriginiumOre")] public List<string> IsNotOriginiumOre { get; set; } = [];
}

public sealed class DoodadTableWrapper
{
    [JsonPropertyName("GeneralTable")]
    public Dictionary<string, DoodadDef>? GeneralTable { get; set; }

    [JsonPropertyName("TreeTable")]
    public Dictionary<string, DoodadDef>? TreeTable { get; set; }
}

public sealed class DoodadDef
{
    [JsonPropertyName("breakedDropRewardId")] public string BreakedDropRewardId { get; set; } = string.Empty;
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("isBreakable")] public bool IsBreakable { get; set; }
    [JsonPropertyName("isPickable")] public bool IsPickable { get; set; }
    [JsonPropertyName("maxHp")] public int MaxHp { get; set; }
    [JsonPropertyName("breakCount")] public int BreakCount { get; set; }
}

public sealed class FactoryTableWrapper
{
    public Dictionary<string, RecyclerMaterialDef> RecyclerMaterialData { get; set; } = [];
    public Dictionary<string, System.Text.Json.JsonElement> RecyclerProductData { get; set; } = [];
    public Dictionary<string, FactorySkillDef> SkillData { get; set; } = [];
    public Dictionary<string, FactoryStaffSlotsDef> SpecialBuildingData { get; set; } = [];
    [JsonPropertyName("buildingData")]
    public Dictionary<string, FactoryBuildingDef>? BuildingData { get; set; }

    [JsonPropertyName("buildingItemData")]
    public Dictionary<string, FactoryBuildingItemRef>? BuildingItemMap { get; set; }

    [JsonPropertyName("manualCraftData")]
    public Dictionary<string, ManualCraftFormulaDef>? ManualCraftData { get; set; }

    public Dictionary<string, ManufactureFormulaDef> ManufactCraftData { get; set; } = [];

    [JsonPropertyName("workshopCraftData")]
    public Dictionary<string, WorkshopCraftFormulaDef>? WorkshopCraftData { get; set; }

    [JsonPropertyName("processorCraftData")]
    public Dictionary<string, ProcessorCraftFormulaDef>? ProcessorCraftData { get; set; }
}

public sealed class FactorySkillDef
{
    public int BuildingType { get; set; }
    public List<string> EffectBuildingId { get; set; } = [];
    public List<double> ParamList { get; set; } = [];
}

public sealed class FactoryStaffSlotsDef
{
    public Dictionary<int, int> LevelData { get; set; } = [];
}

public sealed record RecyclerMaterialDef(int NeedValue);

public sealed class FactoryBuildingRangeDef
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("width")] public int Width { get; set; } = 1;
    [JsonPropertyName("height")] public int Height { get; set; } = 1;
}

public sealed class FactoryBuildingDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("type")] public int Type { get; set; }
    [JsonPropertyName("canDelete")] public bool CanDelete { get; set; } = true;
    [JsonPropertyName("bandwidth")] public int Bandwidth { get; set; }
    [JsonPropertyName("powerConsume")] public int PowerConsume { get; set; }
    [JsonPropertyName("range")] public FactoryBuildingRangeDef? Range { get; set; }
    [JsonPropertyName("inputPorts")] public List<FactoryBuildingPortDef> InputPorts { get; set; } = [];
    [JsonPropertyName("outputPorts")] public List<FactoryBuildingPortDef> OutputPorts { get; set; } = [];
}

public sealed class FactoryBuildingItemRef
{
    [JsonPropertyName("buildingId")] public string BuildingId { get; set; } = string.Empty;
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
}

public sealed class ManualCraftFormulaDef
{
    [JsonPropertyName("itemId")] public string UnlockItemId { get; set; } = string.Empty;
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("defaultUnlock")] public bool DefaultUnlock { get; set; }
    [JsonPropertyName("showingType")] public int ShowingType { get; set; }
    [JsonPropertyName("totalProgress")] public int TotalProgress { get; set; }
    [JsonPropertyName("ingredients")] public List<ItemCountDef> Ingredients { get; set; } = [];
    [JsonPropertyName("outcomes")] public List<ItemCountDef> Outcomes { get; set; } = [];
}

public sealed class ManufactureFormulaDef
{
    public int UsableLevel { get; set; }
    public int TotalProgress { get; set; }
    public int RoundCount { get; set; }
    public List<ItemCountDef> Ingredients { get; set; } = [];
    public ItemCountDef Outcome { get; set; } = new();
}

public sealed class MachineBlueprintItemDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
}

public sealed class WorkshopCraftFormulaDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("defaultUnlock")] public bool DefaultUnlock { get; set; }
    [JsonPropertyName("showingType")] public int ShowingType { get; set; }
    [JsonPropertyName("usableLevel")] public int UsableLevel { get; set; }
    [JsonPropertyName("ingredients")] public List<ItemCountDef> Ingredients { get; set; } = [];
    [JsonPropertyName("outcomes")] public List<ItemCountDef> Outcomes { get; set; } = [];
}

public sealed class ProcessorCraftFormulaDef
{
    [JsonPropertyName("visibleByLevel")] public int VisibleByLevel { get; set; }
    [JsonPropertyName("visibleByItemId")] public string VisibleByItemId { get; set; } = string.Empty;
    [JsonPropertyName("canRefine")] public bool CanRefine { get; set; }
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("procType")] public int ProcType { get; set; }
    [JsonPropertyName("usableLevel")] public int UsableLevel { get; set; }
    [JsonPropertyName("ingredients")] public List<ItemCountDef> Ingredients { get; set; } = [];
    [JsonPropertyName("outcome")] public ItemCountDef? Outcome { get; set; }
}

public sealed class MapMarkPosDef
{
    [JsonPropertyName("x")] public float X { get; set; }
    [JsonPropertyName("y")] public float Y { get; set; }
    [JsonPropertyName("z")] public float Z { get; set; }
}

public sealed class MapMarkInsDef
{
    [JsonPropertyName("markInsId")] public string MarkInsId { get; set; } = string.Empty;
    [JsonPropertyName("levelId")] public string LevelId { get; set; } = string.Empty;
    [JsonPropertyName("logicId")] public ulong LogicId { get; set; }
    [JsonPropertyName("markInfoId")] public string MarkInfoId { get; set; } = string.Empty;
    [JsonPropertyName("defaultState")] public int DefaultState { get; set; }
    [JsonPropertyName("activeMethod")] public int ActiveMethod { get; set; }
    [JsonPropertyName("visibleMethod")] public int VisibleMethod { get; set; }
    [JsonPropertyName("pos")] public MapMarkPosDef? Pos { get; set; }
}

public sealed class ContractItemValueDef
{
    [JsonPropertyName("itemId")] public string ItemId { get; set; } = string.Empty;
    [JsonPropertyName("value")] public long Value { get; set; }
}

public sealed class ContractDef
{
    [JsonPropertyName("contractId")] public string ContractId { get; set; } = string.Empty;
    [JsonPropertyName("itemValueGroup")] public List<ContractItemValueDef> ItemValueGroup { get; set; } = [];
    [JsonPropertyName("orderIdGroup")] public List<string> OrderIdGroup { get; set; } = [];
    [JsonPropertyName("orderWeight")] public List<int> OrderWeight { get; set; } = [];
    [JsonPropertyName("traderLevel")] public int TraderLevel { get; set; } = 1;
    [JsonPropertyName("type")] public int Type { get; set; }
}

public sealed class FactoryOrderDef
{
    [JsonPropertyName("orderId")] public string OrderId { get; set; } = string.Empty;
    [JsonPropertyName("contractId")] public string ContractId { get; set; } = string.Empty;
    [JsonPropertyName("needValue")] public long NeedValue { get; set; }
    [JsonPropertyName("rewardId")] public string RewardId { get; set; } = string.Empty;
    [JsonPropertyName("blocExp")] public int BlocExp { get; set; }
}

public sealed class FactoryTraderDef
{
    [JsonPropertyName("buildingId")] public string BuildingId { get; set; } = string.Empty;
    [JsonPropertyName("maxOrderCount")] public int MaxOrderCount { get; set; } = 10;
}
