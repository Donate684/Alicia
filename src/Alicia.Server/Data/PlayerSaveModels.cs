using System.Collections.Generic;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Data;

public sealed class WorldSaveState
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public long ManualWorldDays { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public Guid LastWorldDayRequest { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public HashSet<string>? UnlockedSceneAreas { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, SavedSceneEntityState>? InactiveSceneEntityStates { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, HashSet<ulong>>? HiddenEntitiesByScene { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, Dictionary<ulong, NpcTransform>>? NpcTransformsByScene { get; set; }
    public string SceneName { get; set; } = "map01_dg003";
    public int RoleLevel { get; set; } = 1;
    public int RoleExp { get; set; }
    public float PosX { get; set; } = 825.11f;
    public float PosY { get; set; } = 14.602f;
    public float PosZ { get; set; } = 421.61f;
    public float RotX { get; set; }
    public float RotY { get; set; } = -101.1418f;
    public float RotZ { get; set; }
    public List<string> OwnedChars { get; set; } = [];
    public List<string> TeamChars { get; set; } = [];
    public List<ulong> DeadEntities { get; set; } = [];
    public List<ulong> RevealedEntities { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<SavedGroundLoot>? GroundLoot { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedSceneCollectibles? SceneCollectibles { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, string>? WikiPins { get; set; }

    // Checkpoints & Revival
    public int LastCampId { get; set; }
    public int RevivalMode { get; set; }
    public string CheckpointScene { get; set; } = string.Empty;
    public float CheckpointX { get; set; }
    public float CheckpointY { get; set; }
    public float CheckpointZ { get; set; }

    // Teams & Character Progression
    public int CurrTeamIndex { get; set; }
    public List<SavedTeam> Teams { get; set; } = [];
    public Dictionary<string, SavedCharProfile> CharProfiles { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Per-scene persistent interactive states (campfires, chests, barriers, repairables)
    public Dictionary<string, Dictionary<ulong, Dictionary<string, SavedDynamicParam>>> InteractivePropertiesByScene { get; set; } =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Canonical starter profile from map01_dg003.json + GlobalConst.json.</summary>
    public static WorldSaveState CreateNewStarter() => new()
    {
        SceneName = "map01_dg003",
        PosX = 825.11f,
        PosY = 14.602f,
        PosZ = 421.61f,
        RotX = 0.0f,
        RotY = -101.1418f,
        RotZ = 0.0f,
        OwnedChars = ["chr_0003_endmin"],
        TeamChars = ["chr_0003_endmin"],
        DeadEntities = [],
        RevealedEntities = []
    };
}

public sealed record SavedGroundLoot(string Scene, int SourceType, string SourceTemplate,
    float X, float Y, float Z, List<SavedGroundLootItem> Items,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    ulong SourceEntityId = 0);

public sealed record SavedGroundLootItem(string ItemId, long Count, string Model, List<string>? GemTerms = null);

public sealed record SavedSceneCollectibles(Dictionary<string, HashSet<ulong>> Pickups, int EtherLevel, int EtherCount);

public sealed class SavedSceneEntityState
{
    public HashSet<ulong> Dead { get; set; } = [];
    public HashSet<ulong> Revealed { get; set; } = [];
}

public sealed class SavedTeam
{
    public string TeamName { get; set; } = string.Empty;
    public List<ulong> CharTeam { get; set; } = [];
    public ulong LeaderId { get; set; }
}

public sealed class SavedCharProfile
{
    public int Level { get; set; } = 1;
    public int Exp { get; set; }
    public int BreakStage { get; set; }
    public double Hp { get; set; } = 1500.0;
    public float UltimateSp { get; set; }
    public bool IsDead { get; set; }
    public long OwnTime { get; set; }
    public string NormalSkill { get; set; } = string.Empty;
    public Dictionary<string, int> SkillLevels { get; set; } = new(StringComparer.Ordinal);
}

public sealed record SavedManualWorkItem(string Id, uint Count);
public sealed record SavedManualWorkOrder(string FormulaId, int Count, long UnitDurationMs,
    List<SavedManualWorkItem> Ingredients, List<SavedManualWorkItem> Outcomes);
public sealed record SavedManualWork(List<SavedManualWorkOrder> Queue, long HeadStartTms, long PauseTms, bool InBlock);

public sealed class InventorySaveState
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedManualWork? ManualWork { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? UnlockedTechnologies { get; set; }
    public List<string>? ReadProcessorFormulas { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? DungeonRewardClaims { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? DungeonRewardMultipliers { get; set; }
    // Legacy flat map (kept for seamless backward compatibility with older saves)
    public Dictionary<string, long> StackableItems { get; set; } = [];

    public Dictionary<string, long> SpecialItems { get; set; } = [];
    public Dictionary<string, long> MissionItems { get; set; } = [];
    public Dictionary<string, long> FactoryItems { get; set; } = [];

    public ulong NextWeaponInstId { get; set; } = 1;
    public ulong NextGemInstId { get; set; } = 1;
    public ulong NextEquipInstId { get; set; } = 1;

    public List<SavedWeaponInstance> Weapons { get; set; } = [];
    public List<SavedGemInstance> Gems { get; set; } = [];
    public List<SavedEquipInstance> Equips { get; set; } = [];

    public List<SavedBagGrid> BagGrids { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int BagSlotLimit { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool AjiTreatmentSettled { get; set; }
    public List<string> QuickBarItems { get; set; } = [];
    public int QuickBarPos { get; set; }
    public Dictionary<int, List<string>> FactoryQuickbars { get; set; } = [];
    public List<string> UnlockedFormulas { get; set; } = [];
    public Dictionary<string, long> UseBlackboard { get; set; } = [];
    public uint NextFactoryNodeId { get; set; } = 2;
    public ulong NextFactoryConnectionIndex { get; set; } = 1;
    public ulong NextTradeOrderInstId { get; set; } = 1;
    public List<SavedFactoryNode> FactoryNodes { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, long>? FactoryPowerReserveFrames { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<SavedFactoryReceipt>? FactoryReceipts { get; set; }
    public List<SavedFactoryConnection> FactoryConnections { get; set; } = [];
    public Dictionary<string, uint> FactoryRepairedBuildings { get; set; } = new(StringComparer.Ordinal);
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? FactorySupplyClaims { get; set; }
}

public sealed record SavedFactoryReceipt(string Key, uint NodeId, ulong ConnectionIndex);

public sealed class SavedFactoryNode
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedFactoryCrop? Crop { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedManufactureBatch? Manufacture { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedTradeState? Trade { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedFactoryRecycler? Recycler { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<SavedFactoryWorker>? Workers { get; set; }
    public SavedFactoryProcessor? Processor { get; set; }
    public string RepairId { get; set; } = string.Empty;
    public uint NodeId { get; set; }
    public int NodeType { get; set; }
    public string TemplateId { get; set; } = string.Empty;
    public string SceneName { get; set; } = string.Empty;
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Disabled { get; set; }
    public int GridX { get; set; }
    public string InstKey { get; set; } = string.Empty;
    public ulong InteractiveObjectId { get; set; }
    public string InteractiveTemplateId { get; set; } = string.Empty;
    public ulong LogicTargetId { get; set; }
    public int GridY { get; set; }
    public int Direction { get; set; }
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
    public SavedVector3? WorldPosition { get; set; }
    public SavedVector3? WorldRotation { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedFactoryBelt? Belt { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SavedFactoryMachine? Machine { get; set; }
    public string CurrentBurnItemId { get; set; } = string.Empty;
    public long RemainingBurnProgress { get; set; }
    public long HealChargeFrames { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public long StashCooldownFrames { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<SavedFactoryStorageItem>? GridBoxItems { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, string>? HubOutputItems { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public int RouterCursor { get; set; }
}

public sealed record SavedFactoryCrop(string SeedItemId, long PlantedAt);

public sealed record SavedFactoryRecycler(
    Dictionary<string, int> Materials, Dictionary<string, int> Products, int Remainder,
    long UpdatedAt, long Progress, bool Running)
{
    public Dictionary<ulong, SavedEquipInstance> Equipment { get; init; } = [];
    public double SpeedBonus { get; init; }
}

public sealed record SavedManufactureBatch(string Formula, int Remaining, int Ready, long UpdatedAt, long Progress,
    long PausedAt, long WorkPerRound, List<SavedManualWorkItem> Ingredients, SavedManualWorkItem Outcome)
{
    public double CostDeltaScale { get; init; }
}

public sealed record SavedFactoryWorker(string CharacterId, int Slot, long PunchInTs);

public sealed record SavedTradeOrder(ulong InstId, string ContractId, string OrderId, double CostValueDelta = 0);

public sealed class SavedTradeState
{
    public string ContractId { get; set; } = string.Empty;
    public long UpdateTs { get; set; }
    public long Progress { get; set; }
    public long PausedAt { get; set; }
    public List<SavedTradeOrder> Orders { get; set; } = [];
}

public sealed class SavedFactoryProcessor
{
    public int Level { get; set; } = 1;
    public int RefinePoints { get; set; }
    public long LastRefinePointRecoverTs { get; set; }
}

public sealed record FactoryCell(int X, int Y);

public sealed class SavedFactoryBelt
{
    public List<FactoryCell> Points { get; set; } = [];
    public int DirectionIn { get; set; }
    public int DirectionOut { get; set; }
    public int PaidUnits { get; set; }
    public string Cargo { get; set; } = "";
    public long RemainingFrames { get; set; }
    public long LoadedTms { get; set; }
    public long LastPopTms { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<SavedConveyorCargo>? FollowingCargo { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public int CargoCount => (Cargo.Length > 0 ? 1 : 0) + (FollowingCargo?.Count ?? 0);

    public SavedConveyorCargo CargoAt(int index) => index == 0
        ? new(Cargo, RemainingFrames, LoadedTms)
        : FollowingCargo![index - 1];

    public void LoadCargo(SavedConveyorCargo item)
    {
        if (Cargo.Length == 0) (Cargo, RemainingFrames, LoadedTms) = (item.Id, item.RemainingFrames, item.LoadedTms);
        else (FollowingCargo ??= []).Add(item);
    }

    public void RemoveCargoAt(int index)
    {
        if (index == 0)
        {
            if (FollowingCargo is not { Count: > 0 })
            {
                (Cargo, RemainingFrames, LoadedTms) = (string.Empty, 0, 0);
                return;
            }
            var item = FollowingCargo[0];
            (Cargo, RemainingFrames, LoadedTms) = (item.Id, item.RemainingFrames, item.LoadedTms);
        }
        FollowingCargo!.RemoveAt(index == 0 ? 0 : index - 1);
        if (FollowingCargo.Count == 0) FollowingCargo = null;
    }

    public SavedFactoryBelt Copy()
    {
        var clone = (SavedFactoryBelt)MemberwiseClone();
        clone.FollowingCargo = FollowingCargo is { Count: > 0 } ? [.. FollowingCargo] : null;
        return clone;
    }
}

public readonly record struct SavedConveyorCargo(string Id, long RemainingFrames, long LoadedTms);

public sealed class SavedFactoryMachine
{
    // Keys are Alpha component positions (CacheIn1.., CacheOut1..).
    public Dictionary<int, Dictionary<string, int>> Buffers { get; set; } = [];
    public string FormulaId { get; set; } = string.Empty;
    public string LastFormulaId { get; set; } = string.Empty;
    public long Progress { get; set; }
    public bool WirelessEnabled { get; set; }
    public long WirelessFrames { get; set; }

    public SavedFactoryMachine Copy() => new()
    {
        Buffers = Buffers.ToDictionary(p => p.Key, p => new Dictionary<string, int>(p.Value)),
        FormulaId = FormulaId, LastFormulaId = LastFormulaId, Progress = Progress,
        WirelessEnabled = WirelessEnabled, WirelessFrames = WirelessFrames
    };
}

public sealed class SavedFactoryStorageItem
{
    public string ItemId { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class SavedVector3
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
}

public sealed class SavedFactoryConnectionPort
{
    public int Type { get; set; }
    public ulong Id { get; set; }
}

public sealed class SavedFactoryConnection
{
    public ulong Index { get; set; }
    public string SceneName { get; set; } = string.Empty;
    public int Type { get; set; }
    public List<SavedFactoryConnectionPort> Ports { get; set; } = [];
}

public sealed class SavedBagGrid
{
    public int GridIndex { get; set; }
    public string Id { get; set; } = string.Empty;
    public long Count { get; set; }
}

public sealed class SavedWeaponInstance
{
    public ulong InstId { get; set; }
    public string TemplateId { get; set; } = string.Empty;
    public ulong Exp { get; set; }
    public ulong WeaponLv { get; set; } = 1;
    public ulong RefineLv { get; set; }
    public ulong BreakthroughLv { get; set; }
    public ulong EquipCharId { get; set; }
    public ulong AttachGemId { get; set; }
    public bool IsLock { get; set; }
    public bool IsNew { get; set; } = true;
    public long OwnTime { get; set; }
}

public sealed class SavedGemInstance
{
    public int TotalCost { get; set; }
    public List<string> Terms { get; set; } = [];
    public ulong InstId { get; set; }
    public string TemplateId { get; set; } = string.Empty;
    public int CraftSlot { get; set; }
    public ulong AttachWeaponId { get; set; }
    public bool IsLock { get; set; }
    public bool IsNew { get; set; } = true;
    public long OwnTime { get; set; }
}

public sealed class SavedEquipInstance
{
    public int? BagGridIndex { get; set; }
    public ulong InstId { get; set; }
    public string TemplateId { get; set; } = string.Empty;
    // Character UI position: Hand0, Body1, Kit2/3; not partType/showingType.
    public int Slot { get; set; }
    public List<EquipAttr> Attrs { get; set; } = [];
    public ulong EquipCharId { get; set; }
    public bool IsLock { get; set; }
    public bool IsNew { get; set; } = true;
    public long OwnTime { get; set; }
}

public sealed class WalletSaveState
{
    public long Gold { get; set; }
    public long Diamond { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public long FactionTokens { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? BlocExperience { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, int>? ExchangePurchases { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public FactionShopStock? FactionShops { get; set; }
}

public sealed record FactionShopStock(long Day, Dictionary<string, Dictionary<int, int>> Purchases);

public sealed class BitsetSaveState
{
    public Dictionary<int, List<uint>> Bits { get; set; } = [];
}

public sealed class MailSaveState
{
    public ulong NextMailId { get; set; } = 1;
    public List<SavedMail> Mails { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool ExchangeWelcomeSent { get; set; }
}

public sealed class SavedMail
{
    public ulong MailId { get; set; }
    public int MailType { get; set; }
    public bool IsRead { get; set; }
    public bool IsAttachmentGot { get; set; }
    public long SendTime { get; set; }
    public long ExpireTime { get; set; } = -1;
    public string TemplateId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string SenderName { get; set; } = "system";
    public string SenderIcon { get; set; } = "Mail/mail_endfield";
    public List<SavedMailItem> Items { get; set; } = [];
}

public sealed class SavedMailItem
{
    public string Id { get; set; } = string.Empty;
    public long Count { get; set; }
}

public sealed class MissionsSaveState
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public BlocBoardSaveState? BlocBoard { get; set; }
    public string TrackMissionId { get; set; } = string.Empty;
    public List<SavedMission> Missions { get; set; } = [];
    public List<SavedQuest> Quests { get; set; } = [];
    public List<string> CompletedGuideGroups { get; set; } = [];
    public List<string> CompletedGuideKeySteps { get; set; } = [];
}

public sealed record BlocBoardSaveState(long Day, long RefreshAt, int Rolls, Dictionary<string, string> Offers,
    HashSet<string> Paid, HashSet<string> Prepared);

public sealed class SavedMission
{
    public string MissionId { get; set; } = string.Empty;
    public int MissionState { get; set; }
    public int SucceedId { get; set; }
}

public sealed class SavedQuest
{
    public string QuestId { get; set; } = string.Empty;
    public int QuestState { get; set; }
    public List<SavedQuestObjective> Objectives { get; set; } = [];
}

public sealed class SavedQuestObjective
{
    public string ConditionId { get; set; } = string.Empty;
    public bool IsComplete { get; set; }
    public int Value { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? SubConditionValues { get; set; }
}

public sealed class LevelScriptSaveState
{
    public Dictionary<string, Dictionary<int, int>> StatesByScene { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Dictionary<int, Dictionary<string, SavedDynamicParam>>> PropertiesByScene { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class SavedDynamicParam
{
    public int ValueType { get; set; }
    public int RealType { get; set; }
    public List<bool> ValueBoolList { get; set; } = [];
    public List<long> ValueIntList { get; set; } = [];
    public List<float> ValueFloatList { get; set; } = [];
    public List<string> ValueStringList { get; set; } = [];

    public static SavedDynamicParam FromDynamic(DynamicParameter p) => new()
    {
        ValueType = p.ValueType,
        RealType = p.RealType,
        ValueBoolList = [.. p.ValueBoolList],
        ValueIntList = [.. p.ValueIntList],
        ValueFloatList = [.. p.ValueFloatList],
        ValueStringList = [.. p.ValueStringList]
    };

    public DynamicParameter ToDynamic() => new()
    {
        ValueType = ValueType,
        RealType = RealType,
        ValueBoolList = [.. ValueBoolList],
        ValueIntList = [.. ValueIntList],
        ValueFloatList = [.. ValueFloatList],
        ValueStringList = [.. ValueStringList]
    };
}
