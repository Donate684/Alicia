using System.Collections.Generic;
using ProtoBuf;

namespace Alicia.Core.Network.Packets;

// ── Doodad, Tree, SubmitItem & Toast Packets ──

[ProtoContract]
public class CsdSpInteractiveDoodadCommonPick { }

[ProtoContract]
public class CsdSpInteractiveDoodadCommonBreak
{
    [ProtoMember(1)] public long NewHpRatio { get; set; }
}

[ProtoContract]
public class CsSceneInteractSpInteractive
{
    [ProtoMember(1)] public ulong ObjId { get; set; }
    [ProtoMember(2)] public int OpType { get; set; }
    [ProtoMember(10)] public CsdSpInteractiveDoodadCommonPick? DoodadCommonPick { get; set; }
    [ProtoMember(11)] public CsdSpInteractiveDoodadCommonBreak? DoodadCommonBreak { get; set; }
}

[ProtoContract]
public class CsSceneInteractTree
{
    [ProtoMember(1)] public string TreeTypeId { get; set; } = string.Empty;
    [ProtoMember(2)] public Vector? Position { get; set; }
    [ProtoMember(3)] public bool IsBreaked { get; set; }
}

[ProtoContract]
public class SubmitItem
{
    [ProtoMember(1)] public string ItemId { get; set; } = string.Empty;
    [ProtoMember(2)] public uint Count { get; set; }
    [ProtoMember(3)] public bool IsInst { get; set; }
    [ProtoMember(4)] public ulong InstId { get; set; }
}

[ProtoContract]
public class CsFactoryCharacterWorkPunchIn
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public List<string> CharIdSequence { get; set; } = [];
}

[ProtoContract]
public class CsFactoryCharacterWorkPunchOut
{
    [ProtoMember(1)] public List<string> CharIdList { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryCharacterWorkCharacter
{
    [ProtoMember(1)] public string CharId { get; set; } = string.Empty;
    [ProtoMember(2)] public string Region { get; set; } = string.Empty;
    [ProtoMember(3)] public uint NodeId { get; set; }
    [ProtoMember(4)] public long PunchInTs { get; set; }
    [ProtoMember(5)] public int IndexInNode { get; set; }
    [ProtoMember(11)] public List<string> ActiveSkills { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifyCharacterWork
{
    [ProtoMember(1)] public List<ScdFactoryCharacterWorkCharacter> Characters { get; set; } = [];
    [ProtoMember(2)] public List<string> PunchOutList { get; set; } = [];
}

[ProtoContract]
public class ScFactorySyncCharacterWork
{
    [ProtoMember(1)] public List<ScdFactoryCharacterWorkCharacter> Characters { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySkillBoardMachine
{
    [ProtoMember(1)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(11)] public double SpeedDeltaScale { get; set; }
    [ProtoMember(12)] public double CostDeltaScale { get; set; }
    [ProtoMember(21)] public double PowerCostDeltaScale { get; set; }
    [ProtoMember(31)] public double MakeGemNoCostRate { get; set; }
    [ProtoMember(32)] public double MakeEquipCostDeltaScale { get; set; }
    [ProtoMember(33)] public double MinerOrgDeltaScale { get; set; }
    [ProtoMember(34)] public double MinerUorgDeltaScale { get; set; }
}

[ProtoContract]
public class ScFactorySyncSkillBoard
{
    [ProtoMember(1)] public List<ScdFactorySkillBoardMachine> Machines { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifySkillBoard
{
    [ProtoMember(1)] public List<ScdFactorySkillBoardMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<string> DelList { get; set; } = [];
}

[ProtoContract]
public class SubmitSourceParamMission
{
    [ProtoMember(1)] public string QuestId { get; set; } = string.Empty;
}

[ProtoContract]
public class SubmitSourceParamInteractive
{
    [ProtoMember(2)] public ulong ObjId { get; set; }
}

[ProtoContract]
public class CsSceneSubmitItem
{
    [ProtoMember(1)] public string SubmitId { get; set; } = string.Empty;
    [ProtoMember(2)] public List<SubmitItem> SubmitItemList { get; set; } = [];
    [ProtoMember(3)] public int SourceType { get; set; }
    [ProtoMember(4)] public SubmitSourceParamMission? Mission { get; set; }
    [ProtoMember(5)] public SubmitSourceParamInteractive? Interactive { get; set; }
}

[ProtoContract]
public class ScSceneSubmitItem
{
    [ProtoMember(1)] public string SubmitId { get; set; } = string.Empty;
    [ProtoMember(2)] public bool Ret { get; set; }
}

[ProtoContract]
public class ScRewardToastBegin
{
    [ProtoMember(1)] public int RewardSourceType { get; set; }
}

[ProtoContract]
public class ScRewardToastEnd
{
    [ProtoMember(1)] public List<RewardItem> RewardVirtualList { get; set; } = [];
}

// ── Bag, Depot Transfer, QuickBar & Lock Packets ──

[ProtoContract]
public class CsItemBagTidyInBag { }

[ProtoContract]
public class CsItemBagMoveInBag
{
    [ProtoMember(1)] public int FromGrid { get; set; }
    [ProtoMember(2)] public int ToGrid { get; set; }
}

[ProtoContract]
public class CsItemBagSplitInBag
{
    [ProtoMember(1)] public int FromGrid { get; set; }
    [ProtoMember(2)] public int ToGrid { get; set; }
    [ProtoMember(3)] public long MoveCount { get; set; }
}

[ProtoContract]
public class CsItemBagFactoryDepotToBag
{
    [ProtoMember(1)] public Dictionary<string, long> Items { get; set; } = [];
    [ProtoMember(2, IsPacked = false)] public List<ulong> InstIdList { get; set; } = [];
}

[ProtoContract]
public class CsItemBagFactoryDepotToBagGrid
{
    [ProtoMember(1)] public int GridIndex { get; set; }
    [ProtoMember(2)] public string Id { get; set; } = string.Empty;
    [ProtoMember(3)] public long Count { get; set; }
    [ProtoMember(4)] public ulong InstId { get; set; }
}

[ProtoContract]
public class CsItemBagBagToFactoryDepot
{
    [ProtoMember(1, IsPacked = false)] public List<int> GridList { get; set; } = [];
}

[ProtoContract]
public class ScItemBagBagToFactoryDepot
{
    [ProtoMember(1)] public bool NotAllSuccess { get; set; }
}

[ProtoContract]
public class CsItemBagDestroyInBag
{
    [ProtoMember(1)] public Dictionary<int, long> GridCut { get; set; } = [];
}

[ProtoContract]
public class CsItemBagDestroyInDepot
{
    [ProtoMember(1)] public int Depot { get; set; }
    [ProtoMember(2)] public Dictionary<string, long> Items { get; set; } = [];
}

[ProtoContract]
public class CsItemBagSetQuickBar
{
    [ProtoMember(1)] public List<string> ItemId { get; set; } = [];
}

[ProtoContract]
public class ScItemBagSetQuickBar
{
    [ProtoMember(1)] public List<string> ItemId { get; set; } = [];
}

[ProtoContract]
public class CsItemBagSetQuickBarPos
{
    [ProtoMember(1)] public int Pos { get; set; }
}

[ProtoContract]
public class ScItemBagSetQuickBarPos
{
    [ProtoMember(1)] public int Pos { get; set; }
}

[ProtoContract]
public class ScItemBagSyncQuickBar
{
    [ProtoMember(1)] public List<string> ItemId { get; set; } = [];
    [ProtoMember(2)] public int Pos { get; set; }
}

[ProtoContract]
public class ItemInstLockInfo
{
    [ProtoMember(1)] public string ItemId { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong InstId { get; set; }
    [ProtoMember(3)] public bool IsLock { get; set; }
}

[ProtoContract]
public class CsItemBagSetItemLock
{
    [ProtoMember(1)] public List<ItemInstLockInfo> LockInfoList { get; set; } = [];
}

[ProtoContract]
public class ScItemBagSetItemLock
{
    [ProtoMember(1)] public List<ItemInstLockInfo> LockInfoList { get; set; } = [];
}

// ── Factory Sync & Manual Crafting Packets ──

[ProtoContract]
public class ScdFactorySttNode
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public int State { get; set; }
    [ProtoMember(3)] public Dictionary<string, int> Values { get; set; } = [];
    [ProtoMember(4)] public Dictionary<string, bool> Flags { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncStt
{
    [ProtoMember(1)] public List<ScdFactorySttNode> Nodes { get; set; } = [];
}

[ProtoContract]
public class CsFactorySttUnlockNode
{
    [ProtoMember(1)] public string NodeId { get; set; } = string.Empty;
}

[ProtoContract]
public class ScFactoryModifyStt
{
    [ProtoMember(1)] public List<ScdFactorySttNode> Nodes { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncFormulaMan
{
    [ProtoMember(1)] public List<string> Unlocked { get; set; } = [];
    [ProtoMember(2)] public List<string> Visible { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySyncManuallyWorkUnit
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public int Count { get; set; }
}

[ProtoContract]
public class ScdFactorySyncManuallyWork
{
    [ProtoMember(1)] public List<ScdFactorySyncManuallyWorkUnit> Queue { get; set; } = [];
    [ProtoMember(2)] public bool InBlock { get; set; }
    [ProtoMember(3)] public long HeadStartTms { get; set; }
    [ProtoMember(4)] public long PauseTms { get; set; }
}

[ProtoContract]
public class ScdFactoryWorkshopMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(4)] public int BuildingLevel { get; set; }
}

[ProtoContract]
public class ScdFactoryWorkshop
{
    [ProtoMember(1)] public List<ScdFactoryWorkshopMachine> Machines { get; set; } = [];
}

[ProtoContract]
public sealed class ScFactoryModifyWorkshop
{
    [ProtoMember(1)] public List<ScdFactoryWorkshopMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactoryWorkshopMachine> DelList { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryProcessorMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(4)] public int BuildingLevel { get; set; }
    [ProtoMember(11)] public int RefinePoint { get; set; }
    [ProtoMember(12)] public long LastRefinePointRecoverTs { get; set; }
}

[ProtoContract]
public class ScdFactoryProcessor
{
    [ProtoMember(1)] public List<ScdFactoryProcessorMachine> Machines { get; set; } = [];
    [ProtoMember(11)] public List<string> NewUnlockedFormula { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryManufacture
{
    [ProtoMember(1)] public List<ScdFactoryManufactureMachine> Machines { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifyManufacture
{
    [ProtoMember(1)] public List<ScdFactoryManufactureMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactoryManufactureMachine> DelList { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryManufactureMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(4)] public int BuildingLevel { get; set; }
    [ProtoMember(10)] public long UpdateTs { get; set; }
    [ProtoMember(11)] public string Formula { get; set; } = string.Empty;
    [ProtoMember(12)] public int LeastMulti { get; set; }
    [ProtoMember(13)] public int CurrentSaved { get; set; }
    [ProtoMember(14)] public long CurrentProgress { get; set; }
    [ProtoMember(15)] public long CurrentSpeed { get; set; }
    [ProtoMember(16)] public long PauseTs { get; set; }
    [ProtoMember(21)] public double CostDeltaScale { get; set; }
    [ProtoMember(22)] public double CurrentRoundCostDeltaScale { get; set; }
}

[ProtoContract]
public class CsFactoryManufactureRequest
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(4)] public int Count { get; set; }
}

[ProtoContract]
public class ScFactoryManufactureBatchChange
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(11)] public string OldFormula { get; set; } = string.Empty;
    [ProtoMember(12)] public int OldGot { get; set; }
    [ProtoMember(13)] public int OldLeastMulti { get; set; }
}

[ProtoContract]
public class ScFactoryManufactureSettle
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public int SettleCount { get; set; }
}

[ProtoContract]
public class ScdFactoryTrade
{
    [ProtoMember(1)] public List<ScdFactoryTradeMachine> Machines { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryTradeMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(4)] public int BuildingLevel { get; set; }
    [ProtoMember(10)] public long UpdateTs { get; set; }
    [ProtoMember(11)] public string ContractId { get; set; } = string.Empty;
    [ProtoMember(12)] public List<ScdFactoryTradeOrder> OrderList { get; set; } = [];
    [ProtoMember(13)] public long CurrentProgress { get; set; }
    [ProtoMember(14)] public long PauseTs { get; set; }
    [ProtoMember(15)] public double CurrentSpeed { get; set; }
}

[ProtoContract]
public class ScdFactoryTradeOrder
{
    [ProtoMember(1)] public string ContractId { get; set; } = string.Empty;
    [ProtoMember(2)] public ulong InstId { get; set; }
    [ProtoMember(3)] public string OrderId { get; set; } = string.Empty;
    [ProtoMember(11)] public double CostValueDelta { get; set; }
}

[ProtoContract]
public class ScFactoryModifyTrade
{
    [ProtoMember(1)] public List<ScdFactoryTradeMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactoryTradeMachine> DelList { get; set; } = [];
}

[ProtoContract]
public class CsFactoryTradeSetContract
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string ContractId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsFactoryTradeCashOrder
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public ulong InstId { get; set; }
    [ProtoMember(4)] public Dictionary<string, long> Items { get; set; } = [];
}

[ProtoContract]
public class ScFactoryTradeCashOrder
{
    [ProtoMember(1)] public bool Success { get; set; }
}

[ProtoContract]
public class CsFactoryTradeDeleteOrder
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public ulong InstId { get; set; }
}

[ProtoContract]
public class ScdFactoryRepair
{
    [ProtoMember(1)] public List<ScdFactoryRepairBuilding> Buildings { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryRecycler
{
    [ProtoMember(1)] public List<ScdFactoryRecyclerMachine> Machines { get; set; } = [];
}

[ProtoContract]
public class ScdFactoryRecyclerMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(4)] public int BuildingLevel { get; set; }
    [ProtoMember(10)] public long UpdateTs { get; set; }
    [ProtoMember(11)] public List<ScdItemGrid> Materials { get; set; } = [];
    [ProtoMember(12)] public List<RecyclerItemBundle> Products { get; set; } = [];
    [ProtoMember(13)] public long CurrentProgress { get; set; }
    [ProtoMember(14)] public long PauseTs { get; set; }
    [ProtoMember(15)] public int RemainderValue { get; set; }
    [ProtoMember(16)] public double CurrentSpeed { get; set; }
}

[ProtoContract]
public sealed class RecyclerItemBundle
{
    [ProtoMember(1)] public string Id { get; set; } = string.Empty;
    [ProtoMember(2)] public int Count { get; set; }
}

[ProtoContract]
public sealed class CsFactoryRecyclerCommitMaterial
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public List<SubmitItem> Materials { get; set; } = [];
}

[ProtoContract]
public sealed class CsFactoryRecyclerFetchProduct
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
}

[ProtoContract]
public sealed class ScFactoryRecyclerCommitMaterial
{
    [ProtoMember(1)] public bool Success { get; set; }
}

[ProtoContract]
public sealed class ScFactoryRecyclerFetchProduct
{
    [ProtoMember(1)] public List<ScdItemGrid> Items { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifyRecycler
{
    [ProtoMember(1)] public List<ScdFactoryRecyclerMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactoryRecyclerMachine> DelList { get; set; } = [];
}

[ProtoContract]
public class ScdFactorySoil
{
    [ProtoMember(1)] public List<ScdFactorySoilMachine> Machines { get; set; } = [];
}

[ProtoContract]
public sealed class ScdFactorySoilMachine
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string MachineId { get; set; } = string.Empty;
    [ProtoMember(10)] public long UpdateTs { get; set; }
    [ProtoMember(11)] public string SeedItemId { get; set; } = string.Empty;
    [ProtoMember(12)] public long CurrentProgress { get; set; }
}

[ProtoContract]
public sealed class ScFactoryModifySoil
{
    [ProtoMember(1)] public List<ScdFactorySoilMachine> Machines { get; set; } = [];
    [ProtoMember(2)] public List<ScdFactorySoilMachine> DelList { get; set; } = [];
}

[ProtoContract]
public sealed class CsFactorySoilPlant
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public string SeedItemId { get; set; } = string.Empty;
}

[ProtoContract]
public sealed class CsFactorySoilCancel
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
}

[ProtoContract]
public sealed class CsFactorySoilHarvest
{
    [ProtoMember(1)] public string Region { get; set; } = string.Empty;
    [ProtoMember(2)] public uint NodeId { get; set; }
    [ProtoMember(3)] public int HarvestType { get; set; }
}

[ProtoContract]
public sealed class ScFactorySoilPlant { }

[ProtoContract]
public sealed class ScFactorySoilCancel { }

[ProtoContract]
public sealed class ScFactorySoilHarvest { }

[ProtoContract]
public class ScFactorySync
{
    [ProtoMember(1)] public ScdFactorySyncStt? Stt { get; set; }
    [ProtoMember(2)] public ScdFactorySyncFormulaMan? FormulaMan { get; set; }
    [ProtoMember(3)] public ScdFactorySyncManuallyWork? ManuallyWork { get; set; }
    [ProtoMember(4)] public ScdFactoryManufacture? Manufacture { get; set; }
    [ProtoMember(5)] public ScdFactoryTrade? Trade { get; set; }
    [ProtoMember(6)] public ScdFactoryRepair? Repair { get; set; }
    [ProtoMember(7)] public ScdFactoryWorkshop? Workshop { get; set; }
    [ProtoMember(8)] public ScdFactoryRecycler? Recycler { get; set; }
    [ProtoMember(9)] public ScdFactoryProcessor? Processor { get; set; }
    [ProtoMember(10)] public ScdFactorySoil? Soil { get; set; }
}

[ProtoContract]
public class ScFactoryModifyFormulaMan
{
    [ProtoMember(1)] public List<string> NewUnlocked { get; set; } = [];
}

[ProtoContract]
public class ScFactoryModifyManuallyWork
{
    [ProtoMember(1)] public List<ScdFactorySyncManuallyWorkUnit> Queue { get; set; } = [];
    [ProtoMember(2)] public bool InBlock { get; set; }
    [ProtoMember(3)] public long HeadStartTms { get; set; }
    [ProtoMember(4)] public long PauseTms { get; set; }
}

[ProtoContract]
public class CsFactoryManuallyWorkAppend
{
    [ProtoMember(1)] public string FormulaId { get; set; } = string.Empty;
    [ProtoMember(2)] public int Count { get; set; }
}

[ProtoContract]
public class CsFactoryManuallyWorkCancel { }

[ProtoContract]
public class ScFactoryManuallyWorkCancel
{
    [ProtoMember(1)] public Dictionary<string, int> BackItems { get; set; } = [];
    [ProtoMember(2)] public Dictionary<string, int> BreakItems { get; set; } = [];
}

[ProtoContract]
public class CsFactoryManuallyWorkPause { }

[ProtoContract]
public class CsFactoryManuallyWorkResume { }

[ProtoContract]
public class ScFactoryCommonRet
{
    [ProtoMember(1)] public bool Success { get; set; }
    [ProtoMember(2)] public string ErrMessage { get; set; } = string.Empty;
    [ProtoMember(11)] public List<ScdItemGrid> NewItems { get; set; } = [];
}

[ProtoContract]
public class CsFactoryHsFb
{
    [ProtoMember(1)] public string Name { get; set; } = string.Empty;
    [ProtoMember(3)] public bool Undo { get; set; }
    [ProtoMember(21, IsPacked = false)] public List<uint> NodeIdList { get; set; } = [];
}

[ProtoContract]
public class ScFactoryHs
{
    [ProtoMember(1)] public long Tms { get; set; }
    [ProtoMember(3)] public List<ScdFactoryHsFb> FbList { get; set; } = [];
    [ProtoMember(5)] public ScdFactoryHsBlackboard? Blackboard { get; set; }
}

[ProtoContract]
public class ScdFactorySyncQuickbar
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public List<string> List { get; set; } = [];
}

[ProtoContract]
public class CsFactoryQuickbarSetOne
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public int Index { get; set; }
    [ProtoMember(3)] public string ItemId { get; set; } = string.Empty;
}

[ProtoContract]
public class CsFactoryQuickbarMoveOne
{
    [ProtoMember(1)] public int Type { get; set; }
    [ProtoMember(2)] public int FromIndex { get; set; }
    [ProtoMember(3)] public int ToIndex { get; set; }
}

[ProtoContract]
public class ScFactoryModifyQuickbar
{
    [ProtoMember(1)] public List<ScdFactorySyncQuickbar> Quickbars { get; set; } = [];
}
