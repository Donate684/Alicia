using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Unified 6-depot player inventory (Weapons, Gems, Equips, SpecialItems, MissionItems, FactoryItems)
/// aligned with Endfield Alpha Item.json valuableTabType and ScItemBagSync / ScItemBagSyncModify.
/// </summary>
public sealed partial class InventoryManager
{
    internal const int InitialBagSlots = 20;
    internal const int MaximumBagSlots = 30;
    public int BagGridLimit { get; private set; } = InitialBagSlots;
    internal SavedManualWork? ManualWork { get; set; }
    internal bool AjiTreatmentSettled { get; set; }

    private readonly Dictionary<ulong, SavedWeaponInstance> _weapons = [];
    private readonly Dictionary<ulong, SavedGemInstance> _gems = [];
    private readonly Dictionary<ulong, SavedEquipInstance> _equips = [];
    private readonly Dictionary<ulong, ulong> _equippedWeaponByChar = [];
    private readonly Dictionary<ulong, Dictionary<int, ulong>> _equippedByCharSlot = [];

    public Dictionary<string, long> SpecialItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, long> MissionItems { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, long> FactoryItems { get; } = new(StringComparer.OrdinalIgnoreCase);

    public ulong NextWeaponInstId { get; private set; } = 1;
    public ulong NextGemInstId { get; private set; } = 1;
    public ulong NextEquipInstId { get; private set; } = 1;
    public uint NextFactoryNodeId { get; private set; } = 2;
    public ulong NextFactoryConnectionIndex { get; private set; } = 1;
    public ulong NextTradeOrderInstId { get; private set; } = 1;
    public List<SavedFactoryReceipt> FactoryReceipts { get; private set; } = [];
    public List<SavedFactoryNode> FactoryNodes { get; } = [];
    public List<SavedFactoryConnection> FactoryConnections { get; } = [];
    internal Dictionary<string, long> FactoryPowerReserveFrames { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, uint> FactoryRepairedBuildings { get; } = new(StringComparer.Ordinal);
    public HashSet<string> FactorySupplyClaims { get; } = new(StringComparer.Ordinal);
    public HashSet<string> ReadProcessorFormulas { get; } = new(StringComparer.Ordinal);
    public HashSet<string> UnlockedTechnologies { get; } = new(StringComparer.Ordinal);
    public HashSet<string> DungeonRewardClaims { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, int> DungeonRewardMultipliers { get; } = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<ulong, SavedWeaponInstance> Weapons => _weapons;
    public IReadOnlyDictionary<ulong, SavedGemInstance> Gems => _gems;
    public IReadOnlyDictionary<ulong, SavedEquipInstance> Equips => _equips;

    public void Clear()
    {
        ManualWork = null;
        AjiTreatmentSettled = false;
        _weapons.Clear();
        _gems.Clear();
        _equips.Clear();
        _equippedWeaponByChar.Clear();
        _equippedByCharSlot.Clear();
        SpecialItems.Clear();
        MissionItems.Clear();
        FactoryItems.Clear();
        _bagGrids.Clear();
        BagGridLimit = InitialBagSlots;
        _quickBarItems.Clear();
        EnsureQuickBarSlots();
        QuickBarPos = 0;
        _unlockedFormulas.Clear();
        _useBlackboard.Clear();
        FactoryReceipts = [];
        FactoryNodes.Clear();
        FactoryConnections.Clear();
        FactoryPowerReserveFrames.Clear();
        FactoryRepairedBuildings.Clear();
        FactorySupplyClaims.Clear();
        ReadProcessorFormulas.Clear();
        UnlockedTechnologies.Clear();
        DungeonRewardClaims.Clear();
        DungeonRewardMultipliers.Clear();
        NextWeaponInstId = 1;
        NextGemInstId = 1;
        NextEquipInstId = 1;
        NextFactoryNodeId = 2;
        NextFactoryConnectionIndex = 1;
    }

    public void LoadFromSave(InventorySaveState save, TableAssetsLoader tables)
    {
        Clear();
        ManualWork = save.ManualWork;

        foreach (var (k, v) in save.SpecialItems) if (v > 0) SpecialItems[k] = v;
        foreach (var (k, v) in save.MissionItems) if (v > 0) MissionItems[k] = v;
        foreach (var (k, v) in save.FactoryItems) if (v > 0) FactoryItems[k] = v;

        // Preserve occupied slots from profiles created with a fixed 30-slot bag.
        EnsureBagSlots(save.BagSlotLimit);
        foreach (var equip in save.Equips)
            if (equip.BagGridIndex is >= 0 and < MaximumBagSlots) EnsureBagSlots(equip.BagGridIndex.Value + 1);
        foreach (var bg in save.BagGrids)
        {
            if (bg.GridIndex >= 0 && bg.GridIndex < MaximumBagSlots && !string.IsNullOrEmpty(bg.Id) && bg.Count > 0)
            {
                EnsureBagSlots(bg.GridIndex + 1);
                _bagGrids[bg.GridIndex] = (bg.Id, bg.Count);
            }
        }
        _quickBarItems.Clear();
        foreach (var qi in save.QuickBarItems) _quickBarItems.Add(qi ?? string.Empty);
        EnsureQuickBarSlots();
        QuickBarPos = Math.Max(0, save.QuickBarPos);
        _factoryQuickbars.Clear();
        foreach (var (k, v) in save.FactoryQuickbars)
            _factoryQuickbars[k] = [.. v.Select(s => s ?? string.Empty)];
        foreach (var fid in save.UnlockedFormulas) if (!string.IsNullOrEmpty(fid)) _unlockedFormulas.Add(fid);
        foreach (var (k, v) in save.UseBlackboard) _useBlackboard[k] = v;
        EnsureDefaultUnlockedFormulas(tables);

        // Migrate legacy flat StackableItems if new depots were empty
        if (save.StackableItems.Count > 0 && SpecialItems.Count == 0 && MissionItems.Count == 0 && FactoryItems.Count == 0)
        {
            foreach (var (k, v) in save.StackableItems)
            {
                if (v <= 0) continue;
                var depot = ResolveDepotType(k, tables);
                GetStackableDict(depot == ItemDepotType.Invalid ? ItemDepotType.SpecialItem : depot)[k] = v;
            }
        }

        NextWeaponInstId = Math.Max(1, save.NextWeaponInstId);
        NextGemInstId = Math.Max(1, save.NextGemInstId);
        NextEquipInstId = Math.Max(1, save.NextEquipInstId);
        NextFactoryNodeId = Math.Max(2u, save.NextFactoryNodeId);
        NextFactoryConnectionIndex = Math.Max(1ul, save.NextFactoryConnectionIndex);
        NextTradeOrderInstId = Math.Max(1ul, save.NextTradeOrderInstId);
        foreach (string claim in save.FactorySupplyClaims ?? []) FactorySupplyClaims.Add(claim);
        AjiTreatmentSettled = save.AjiTreatmentSettled;
        foreach (string id in save.ReadProcessorFormulas ?? []) ReadProcessorFormulas.Add(id);
        foreach (string id in save.UnlockedTechnologies ?? []) UnlockedTechnologies.Add(id);
        foreach (string claim in save.DungeonRewardClaims ?? []) DungeonRewardClaims.Add(claim);
        foreach (var (claim, multiplier) in save.DungeonRewardMultipliers ?? [])
            if (multiplier > 0 && DungeonRewardClaims.Contains(claim)) DungeonRewardMultipliers[claim] = multiplier;
        FactoryReceipts = [.. save.FactoryReceipts ?? []];
        foreach (var (region, stored) in save.FactoryPowerReserveFrames ?? [])
            if (stored > 0 && tables.FactoryRegions.ContainsKey(region))
                FactoryPowerReserveFrames[region] = stored;
        foreach (var (id, node) in save.FactoryRepairedBuildings) FactoryRepairedBuildings[id] = node;
        foreach (var node in save.FactoryNodes)
        {
            FactoryNodes.Add(node);
            if (node.NodeId >= NextFactoryNodeId) NextFactoryNodeId = node.NodeId + 1;
        }
        foreach (var conn in save.FactoryConnections)
        {
            FactoryConnections.Add(conn);
            if (conn.Index >= NextFactoryConnectionIndex) NextFactoryConnectionIndex = conn.Index + 1;
        }

        foreach (var w in save.Weapons)
        {
            _weapons[w.InstId] = w;
            if (w.InstId >= NextWeaponInstId) NextWeaponInstId = w.InstId + 1;
            if (w.EquipCharId != 0) _equippedWeaponByChar[w.EquipCharId] = w.InstId;
        }

        foreach (var g in save.Gems)
        {
            _gems[g.InstId] = g;
            if (g.InstId >= NextGemInstId) NextGemInstId = g.InstId + 1;
        }

        foreach (var e in save.Equips)
        {
            _equips[e.InstId] = e;
            if (e.InstId >= NextEquipInstId) NextEquipInstId = e.InstId + 1;
            if (e.EquipCharId != 0)
            {
                if (!_equippedByCharSlot.TryGetValue(e.EquipCharId, out var slots))
                {
                    slots = [];
                    _equippedByCharSlot[e.EquipCharId] = slots;
                }
                slots[e.Slot] = e.InstId;
            }
        }
        RestoreEquipBagLocations();
    }

    public InventorySaveState ExportSave() => new()
    {
        BagSlotLimit = BagGridLimit > InitialBagSlots ? BagGridLimit : 0,
        ManualWork = ManualWork,
        ReadProcessorFormulas = ReadProcessorFormulas.Count == 0 ? null : [.. ReadProcessorFormulas.Order(StringComparer.Ordinal)],
        UnlockedTechnologies = UnlockedTechnologies.Count == 0 ? null : [.. UnlockedTechnologies.Order(StringComparer.Ordinal)],
        SpecialItems = new Dictionary<string, long>(SpecialItems, StringComparer.OrdinalIgnoreCase),
        MissionItems = new Dictionary<string, long>(MissionItems, StringComparer.OrdinalIgnoreCase),
        FactoryItems = new Dictionary<string, long>(FactoryItems, StringComparer.OrdinalIgnoreCase),
        NextWeaponInstId = NextWeaponInstId,
        NextGemInstId = NextGemInstId,
        NextEquipInstId = NextEquipInstId,
        Weapons = [.. _weapons.Values],
        Gems = [.. _gems.Values],
        Equips = [.. _equips.Values],
        BagGrids = [.. _bagGrids.OrderBy(kv => kv.Key).Select(kv => new SavedBagGrid { GridIndex = kv.Key, Id = kv.Value.Id, Count = kv.Value.Count })],
        QuickBarItems = [.. _quickBarItems],
        QuickBarPos = QuickBarPos,
        FactoryQuickbars = _factoryQuickbars.ToDictionary(kv => kv.Key, kv => new List<string>(kv.Value)),
        UnlockedFormulas = [.. _unlockedFormulas.OrderBy(x => x, StringComparer.Ordinal)],
        UseBlackboard = new Dictionary<string, long>(_useBlackboard, StringComparer.OrdinalIgnoreCase),
        NextFactoryNodeId = NextFactoryNodeId,
        NextFactoryConnectionIndex = NextFactoryConnectionIndex,
        NextTradeOrderInstId = NextTradeOrderInstId,
        FactoryReceipts = FactoryReceipts.Count == 0 ? null : [.. FactoryReceipts],
        FactoryNodes = [.. FactoryNodes],
        FactoryConnections = [.. FactoryConnections],
        FactoryPowerReserveFrames = FactoryPowerReserveFrames.Count == 0 ? null : new(FactoryPowerReserveFrames, StringComparer.Ordinal),
        FactoryRepairedBuildings = new(FactoryRepairedBuildings, StringComparer.Ordinal),
        FactorySupplyClaims = FactorySupplyClaims.Count == 0 ? null : [.. FactorySupplyClaims.Order(StringComparer.Ordinal)],
        AjiTreatmentSettled = AjiTreatmentSettled,
        DungeonRewardClaims = DungeonRewardClaims.Count == 0 ? null : [.. DungeonRewardClaims.Order(StringComparer.Ordinal)],
        DungeonRewardMultipliers = DungeonRewardMultipliers.Count == 0 ? null : new(DungeonRewardMultipliers, StringComparer.Ordinal)
    };

    public uint AllocateFactoryNodeId() => NextFactoryNodeId++;
    public ulong AllocateFactoryConnectionIndex() => NextFactoryConnectionIndex++;
    public ulong AllocateTradeOrderInstId() => NextTradeOrderInstId++;

    public static ItemDepotType ResolveDepotType(string itemId, TableAssetsLoader tables)
    {
        if (tables.Items.TryGetValue(itemId, out var cfg) && cfg.DepotType != ItemDepotType.Invalid)
            return cfg.Type == 12 ? ItemDepotType.SpecialItem : cfg.DepotType;
        if (tables.Weapons.ContainsKey(itemId))
            return ItemDepotType.Weapon;
        if (tables.Equips.ContainsKey(itemId))
            return ItemDepotType.Equip;
        return ItemDepotType.SpecialItem;
    }

    public long GetTotalCount(string itemId)
    {
        long total = GetBagCount(itemId)
            + SpecialItems.GetValueOrDefault(itemId)
            + MissionItems.GetValueOrDefault(itemId)
            + FactoryItems.GetValueOrDefault(itemId);
        total += _weapons.Values.Count(w => string.Equals(w.TemplateId, itemId, StringComparison.OrdinalIgnoreCase));
        total += _gems.Values.Count(g => string.Equals(g.TemplateId, itemId, StringComparison.OrdinalIgnoreCase));
        total += _equips.Values.Count(e => e.BagGridIndex == null && string.Equals(e.TemplateId, itemId, StringComparison.OrdinalIgnoreCase));
        return total;
    }

    public (ItemDepotType Depot, long NewCount) AddStackable(ItemDepotType depot, string itemId, long count)
    {
        var dict = GetStackableDict(depot);
        long next = dict.GetValueOrDefault(itemId) + count;
        dict[itemId] = next;
        return (depot, next);
    }

    public bool TryConsumeStackableAuto(string itemId, long count, out ItemDepotType depot, out long remaining)
    {
        if (SpecialItems.TryGetValue(itemId, out long specHave) && specHave >= count)
        {
            remaining = specHave - count;
            if (remaining == 0) SpecialItems.Remove(itemId); else SpecialItems[itemId] = remaining;
            depot = ItemDepotType.SpecialItem;
            return true;
        }
        if (SpecialItems.GetValueOrDefault(itemId) > 0)
        {
            depot = ItemDepotType.SpecialItem;
            remaining = SpecialItems.GetValueOrDefault(itemId);
            return false;
        }
        if (FactoryItems.TryGetValue(itemId, out long facHave) && facHave >= count)
        {
            remaining = facHave - count;
            if (remaining == 0) FactoryItems.Remove(itemId); else FactoryItems[itemId] = remaining;
            depot = ItemDepotType.Factory;
            return true;
        }
        if (MissionItems.TryGetValue(itemId, out long misHave) && misHave >= count)
        {
            remaining = misHave - count;
            if (remaining == 0) MissionItems.Remove(itemId); else MissionItems[itemId] = remaining;
            depot = ItemDepotType.MissionItem;
            return true;
        }
        depot = ItemDepotType.Invalid;
        remaining = 0;
        return false;
    }

    public bool ValidateMaterials(IEnumerable<(string Id, uint Count)> materials)
    {
        foreach (var (id, count) in materials)
        {
            if (count == 0) continue;
            long have = SpecialItems.GetValueOrDefault(id)
                + FactoryItems.GetValueOrDefault(id)
                + MissionItems.GetValueOrDefault(id);
            if (have < count) return false;
        }
        return true;
    }

    public Dictionary<ItemDepotType, Dictionary<string, long>> ConsumeMaterials(IEnumerable<(string Id, uint Count)> materials)
    {
        var modified = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        foreach (var (id, count) in materials)
        {
            if (count == 0) continue;
            if (!TryConsumeStackableAuto(id, count, out var depot, out long rem))
                continue;
            if (!modified.TryGetValue(depot, out var map))
            {
                map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                modified[depot] = map;
            }
            map[id] = rem;
        }
        return modified;
    }

    public void GrantItem(string itemId, long count, TableAssetsLoader tables,
        Dictionary<ItemDepotType, Dictionary<string, long>> modifiedStackables,
        List<(ItemDepotType Depot, ScdItemGrid Grid)> addedInsts)
    {
        if (count <= 0 || itemId == SceneCollectibles.BagSlotReward) return;
        var depot = ResolveDepotType(itemId, tables);
        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();

        switch (depot)
        {
            case ItemDepotType.Weapon:
                for (long i = 0; i < count; i++)
                {
                    var w = AddWeapon(itemId, now);
                    addedInsts.Add((ItemDepotType.Weapon, ToGrid(w)));
                }
                break;

            case ItemDepotType.WeaponGem:
            {
                int craftSlot = tables.Items.TryGetValue(itemId, out var cfg) ? cfg.ShowingType : (int)CraftShowingType.WeaponGemNormal;
                for (long i = 0; i < count; i++)
                {
                    var g = AddGem(itemId, craftSlot, now);
                    addedInsts.Add((ItemDepotType.WeaponGem, ToGrid(g)));
                }
                break;
            }

            case ItemDepotType.Equip:
            {
                int slot = tables.Equips.TryGetValue(itemId, out var slotDefinition) ? EquipmentSlots.DefaultForPart(slotDefinition.PartType) : -1;
                List<EquipAttr> attrs = tables.Equips.TryGetValue(itemId, out var eq)
                    ? [.. eq.AttrModifiers.Select(a => new EquipAttr { AttrType = a.AttrType, ModifierType = a.ModifierType, ModifierValue = a.AttrValue })]
                    : [];
                for (long i = 0; i < count; i++)
                {
                    var e = AddEquip(itemId, slot, attrs, now);
                    addedInsts.Add((ItemDepotType.Equip, ToGrid(e)));
                }
                break;
            }

            default:
            {
                var targetDepot = depot is ItemDepotType.MissionItem or ItemDepotType.Factory ? depot : ItemDepotType.SpecialItem;
                var (_, next) = AddStackable(targetDepot, itemId, count);
                if (!modifiedStackables.TryGetValue(targetDepot, out var map))
                {
                    map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                    modifiedStackables[targetDepot] = map;
                }
                map[itemId] = next;
                break;
            }
        }
    }

    public ScItemBagSync BuildFullBagSync(TableAssetsLoader tables)
    {
        var cannotDestroy = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in tables.Items.Values)
        {
            if (!item.BackpackCanDiscard)
                cannotDestroy[item.Id] = true;
        }

        return new ScItemBagSync
        {
            Depot = new Dictionary<int, ScdItemDepot>
            {
                [(int)ItemDepotType.Weapon] = new ScdItemDepot { InstList = [.. _weapons.Values.Select(ToGrid)] },
                [(int)ItemDepotType.WeaponGem] = new ScdItemDepot { InstList = [.. _gems.Values.Select(ToGrid)] },
                [(int)ItemDepotType.Equip] = new ScdItemDepot { InstList = [.. _equips.Values.Where(e => e.BagGridIndex == null).Select(ToGrid)] },
                [(int)ItemDepotType.SpecialItem] = new ScdItemDepot { StackableItems = VisibleStacks(SpecialItems) },
                [(int)ItemDepotType.MissionItem] = new ScdItemDepot { StackableItems = VisibleStacks(MissionItems) }
            },
            FactoryDepot = new ScdItemDepot { StackableItems = VisibleStacks(FactoryItems) },
            Bag = new ScdItemBag
            {
                GridLimit = BagGridLimit,
                Grids = [.. _bagGrids.OrderBy(kv => kv.Key).Select(kv => BuildBagGrid(kv.Key))]
            },
            CannotDestroy = cannotDestroy,
            UseBlackboard = new ScdItemUseBlackboard { LastUseTime = new Dictionary<string, long>(_useBlackboard) }
        };

        static Dictionary<string, long> VisibleStacks(Dictionary<string, long> source) =>
            source.Where(entry => !RewardWallet.IsCurrency(entry.Key)).ToDictionary();
    }

    internal void EnsureBagSlots(int slots) =>
        BagGridLimit = Math.Clamp(slots, BagGridLimit, MaximumBagSlots);

    public ScItemBagSyncModify BuildSyncModifyPacket(
        Dictionary<ItemDepotType, Dictionary<string, long>>? stackables = null,
        List<(ItemDepotType Depot, ScdItemGrid Grid)>? addedInsts = null,
        Dictionary<ItemDepotType, List<ulong>>? deletedInsts = null,
        bool isNew = false,
        List<ScdItemGrid>? bagGrids = null,
        List<int>? delBagGrids = null,
        Dictionary<string, long>? useBlackboard = null,
        bool includeBagLimit = false)
    {
        var msg = new ScItemBagSyncModify { IsNew = isNew };

        if (includeBagLimit || bagGrids is { Count: > 0 } || delBagGrids is { Count: > 0 })
        {
            msg.Bag = new ScdItemBagModify { GridLimit = BagGridLimit };
            if (bagGrids != null) msg.Bag.Grids.AddRange(bagGrids);
            if (delBagGrids != null) msg.Bag.DelList.AddRange(delBagGrids);
        }

        if (useBlackboard != null && useBlackboard.Count > 0)
            msg.UseBlackboard = new ScdItemUseBlackboard { LastUseTime = new Dictionary<string, long>(useBlackboard) };

        if (stackables != null)
        {
            foreach (var (depot, items) in stackables)
            {
                if (!items.Keys.Any(id => !RewardWallet.IsCurrency(id))) continue;
                if (depot == ItemDepotType.Factory)
                {
                    msg.FactoryDepot ??= new ScdItemDepotModify();
                    foreach (var (k, v) in items)
                        if (!RewardWallet.IsCurrency(k)) msg.FactoryDepot.Items[k] = v;
                }
                else
                {
                    if (!msg.Depot.TryGetValue((int)depot, out var mod))
                    {
                        mod = new ScdItemDepotModify();
                        msg.Depot[(int)depot] = mod;
                    }
                    foreach (var (k, v) in items)
                        if (!RewardWallet.IsCurrency(k)) mod.Items[k] = v;
                }
            }
        }

        if (addedInsts != null)
        {
            foreach (var (depot, grid) in addedInsts)
            {
                if (!msg.Depot.TryGetValue((int)depot, out var mod))
                {
                    mod = new ScdItemDepotModify();
                    msg.Depot[(int)depot] = mod;
                }
                mod.InstList.Add(grid);
            }
        }

        if (deletedInsts != null)
        {
            foreach (var (depot, ids) in deletedInsts)
            {
                if (ids.Count == 0) continue;
                if (!msg.Depot.TryGetValue((int)depot, out var mod))
                {
                    mod = new ScdItemDepotModify();
                    msg.Depot[(int)depot] = mod;
                }
                mod.DelInstList.AddRange(ids);
            }
        }

        return msg;
    }

    private Dictionary<string, long> GetStackableDict(ItemDepotType depot) => depot switch
    {
        ItemDepotType.MissionItem => MissionItems,
        ItemDepotType.Factory => FactoryItems,
        _ => SpecialItems
    };
}
