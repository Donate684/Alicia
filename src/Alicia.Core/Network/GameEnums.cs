namespace Alicia.Core.Network;

public enum ItemDepotType
{
    Invalid = 0,
    Weapon = 1,
    WeaponGem = 2,
    Equip = 3,
    SpecialItem = 4,
    MissionItem = 5,
    Factory = 6
}

public enum CraftShowingType
{
    None = 0,
    SourceMachine = 1,
    BasicMachine = 2,
    AssembleMachine = 3,
    FarmMachine = 4,
    UtilMachine = 5,
    ExpCard = 6,
    EquipHead = 7,
    EquipBody = 8,
    EquipRing = 9,
    RankupMaterial = 10,
    ManualCraftFactory = 11,
    ManualCraftEquip = 12,
    ManualCraftMedic = 13,
    ExpCardProc = 14,
    WeaponGemNormal = 15,
    WeaponGemSpc = 16
}

public enum AttributeType
{
    Level = 0,
    Hp = 1,
    Atk = 2,
    Def = 3,
    PhysicalResistance = 4,
    FireResistance = 5,
    PulseResistance = 6,
    CrystResistance = 7,
    Weight = 8,
    CriticalRate = 9,
    CriticalDamage = 10,
    Hatred = 11,
    NormalAttackRange = 12,
    MoveSpeedMultiplier = 13,
    TurnRateMultiplier = 14,
    AttackRate = 15,
    CooldownMultiplier = 16,
    SightRange = 17,
    FieldOfView = 18,
    DamageTakenScalar = 19,
    HpRecoveryPerSec = 20,
    HpRecoveryPerSecByMaxHpRatio = 21,
    MaxPoise = 22,
    PoiseRecTime = 23,
    MaxUltimateSp = 24,
    PoiseDamageResistScalar = 25,
    MaxAp = 26,
    ApRecoveryPerSec = 27,
    PoiseDamageTakenScalar = 28,
    PoiseProtectTime = 29,
    SpawnEnergyShardEfficiency = 30,
    PoiseZeroStun = 31,
    PoiseZeroDamageViaMaxHp = 32,
    Pen = 33,
    HealScalar = 34,
    HealTakenScalar = 35,
    PoiseRecTimeMultiplier = 36,
    PoiseBreakDamageIncrease = 37,
    PoiseBreakDamageTakenIncrease = 38,
    KnockDownTimeAddition = 39,
    FireEnergyShardProb = 40,
    PulseEnergyShardProb = 41,
    CrystEnergyShardProb = 42,
    FusionShardPreserveProb = 43,
    Enum = 44
}

public enum BitsetType
{
    None = 0,
    FoundItem = 1,
    Wiki = 2,
    UnreadWiki = 3,
    MonsterDrop = 4,
    GotItem = 5,
    AreaFirstView = 6,
    UnreadGotItem = 7,
    Prts = 8,
    UnreadPrts = 9,
    PrtsFirstLv = 10,
    PrtsTerminalContent = 11,
    LevelHaveBeen = 12,
    LevelMapFirstView = 13,
    UnreadFormula = 14,
    NewChar = 15,
    ElogChannel = 16,
    FmvWatched = 17,
    TimeLineWatched = 18,
    MapFilter = 19,
    EnumMax = 20
}

public enum UnlockSystemType
{
    Map = 0,
    Inventory = 1,
    Watch = 2,
    ValuableDepot = 3,
    Shop = 4,
    Gacha = 51,
    Dungeon = 52,
    BlocMission = 53,
    Mail = 54,
    Wiki = 55,
    Prts = 56,
    SubmitEther = 57,
    Scan = 58,
    CharUi = 59,
    FacBuildingPin = 101,
    FacCraftPin = 102,
    FacMode = 103,
    FacTechTree = 104,
    FacOverview = 105,
    FacYieldStats = 106,
    FacConveyor = 107,
    FacTransferPort = 108,
    FacBridge = 109,
    FacSplitter = 110,
    FacMerger = 111,
    FacBus = 112,
    FacZone = 113,
    FacSystem = 114,
    ManualCraft = 201,
    ItemUse = 202,
    ItemQuickBar = 203,
    Weapon = 251,
    Equip = 252,
    NormalAttack = 301,
    NormalSkill = 302,
    UltimateSkill = 303
}

public enum ErrCode
{
    ErrSuccess = 0,
    ErrUnknown = -1,
    ErrCommonParamInvalid = 4,
    ErrCharBagSetTeamFailed = 111,
    ErrCharNotFound = 129,
    ErrSceneCharNil = 210,
    ErrSceneNameNotExist = 212,
    ErrSceneAoiobjectPosError = 221,
    ErrSceneSpInteractiveOpErr = 231,
    ErrBlocShopGoodSellOut = 858
}

public enum SpInteractiveOpType
{
    None = 0,
    DoodadCommonPick = 1,
    DoodadCommonBreak = 2
}

public enum EUseItemResult
{
    Ok = 0,
    UnknownFail = 1,
    ConditionFail = 2
}

public enum SubmitSourceType
{
    None = 0,
    Mission = 1,
    Interactive = 2
}
