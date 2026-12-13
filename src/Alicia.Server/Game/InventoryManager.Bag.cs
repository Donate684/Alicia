using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
    public const int QuickBarSlotCount = 3;
    // TAlpha RemoteFactoryCoreSystem.SyncFactoryContext reads four 8-slot bars per type.
    // FCQuickBarType: Inner=0, Outer=1, Max=2 (sentinel, never a wire entry).
    public const int FactoryQuickbarTypeCount = 2;
    public const int FactoryQuickbarSlotsPerBar = 8;
    public const int FactoryQuickbarBarsPerType = 4;
    public const int FactoryQuickbarFlatSlotCount = FactoryQuickbarSlotsPerBar * FactoryQuickbarBarsPerType;

    private readonly Dictionary<int, (string Id, long Count)> _bagGrids = [];
    private readonly List<string> _quickBarItems = [];
    private readonly Dictionary<int, List<string>> _factoryQuickbars = [];
    private readonly HashSet<string> _unlockedFormulas = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _useBlackboard = new(StringComparer.OrdinalIgnoreCase);

    public int QuickBarPos { get; private set; }
    public IReadOnlyDictionary<int, (string Id, long Count)> BagGrids => _bagGrids;
    public IReadOnlyList<string> QuickBarItems => _quickBarItems;
    public IReadOnlySet<string> UnlockedFormulas => _unlockedFormulas;

    public long GetBagCount(string itemId) =>
        _bagGrids.Values.Where(g => string.Equals(g.Id, itemId, StringComparison.OrdinalIgnoreCase)).Sum(g => g.Count);

    public long GetDepotCount(string itemId) =>
        SpecialItems.GetValueOrDefault(itemId)
        + MissionItems.GetValueOrDefault(itemId)
        + FactoryItems.GetValueOrDefault(itemId)
        + _weapons.Values.Count(w => string.Equals(w.TemplateId, itemId, StringComparison.OrdinalIgnoreCase))
        + _gems.Values.Count(g => string.Equals(g.TemplateId, itemId, StringComparison.OrdinalIgnoreCase))
        + _equips.Values.Count(e => e.BagGridIndex == null && string.Equals(e.TemplateId, itemId, StringComparison.OrdinalIgnoreCase));

    public void EnsureDefaultUnlockedFormulas(TableAssetsLoader tables)
    {
        foreach (var f in tables.ManualCrafts.Values)
        {
            if (f.DefaultUnlock) _unlockedFormulas.Add(f.Id);
        }
        foreach (var f in tables.WorkshopCrafts.Values)
        {
            if (f.DefaultUnlock) _unlockedFormulas.Add(f.Id);
        }
        UnlockProcessorFormulas(tables);
    }

    public bool UnlockFormula(string formulaId) => _unlockedFormulas.Add(formulaId);

    public ScFactorySync BuildFactorySyncPacket(TableAssetsLoader tables, SceneInterestManager? player = null)
    {
        EnsureDefaultUnlockedFormulas(tables);
        // FormulaCtrl uses IsFormulaVisible for machineCrafterData.craftList too.
        // Visibility supplies the recipe reference panel; it does not unlock a building or technology.
        var visible = tables.ManualCrafts.Keys.Concat(tables.WorkshopCrafts.Keys).Concat(tables.FactoryRecipes.Keys)
            .Concat(tables.FactoryManufactFormulaIds)
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(id => id, StringComparer.Ordinal).ToList();
        long soilNow = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        return new ScFactorySync
        {
            Stt = FactoryTechnology.Project(this, tables),
            FormulaMan = new ScdFactorySyncFormulaMan
            {
                Unlocked = [.. _unlockedFormulas.OrderBy(x => x, StringComparer.Ordinal)],
                Visible = visible
            },
            ManuallyWork = ManualWorkQueue.BuildSync(ManualWork),
            Manufacture = new ScdFactoryManufacture
            {
                Machines = FactoryNodes.Where(n => FactoryManufacturing.IsStation(n.TemplateId, tables))
                    .Select(n => FactoryManufacturing.Project(n, FactorySyncAndSimulationService.ClientBootstrapRegionName,
                        player == null ? 0 : FactoryStaffHandler.ManufactureCostDelta(player, n, tables),
                        FactoryTechnology.StationLevel(this, tables, n.TemplateId))).ToList()
            },
            Trade = new ScdFactoryTrade
            {
                Machines = FactoryNodes.Where(n => FactoryTrading.IsStation(n.TemplateId, tables))
                    .Select(n => FactoryTrading.Project(n, FactorySyncAndSimulationService.ClientBootstrapRegionName, tables,
                        FactoryTechnology.StationLevel(this, tables, n.TemplateId)))
                    .ToList()
            },
            Repair = new ScdFactoryRepair { Buildings = FactoryRepair.BrokenBuildings(this, tables) },
            Workshop = new ScdFactoryWorkshop { Machines = FactoryNodes.Where(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 7)
                .Select(n => FactoryWorkshop.BuildMachine(n, "test01")).ToList() },
            Recycler = new ScdFactoryRecycler
            {
                Machines = FactoryNodes.Where(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 12)
                    .Select(n => FactoryNodeBuilder.BuildRecycler(n, "test01")).ToList()
            },
            Processor = new ScdFactoryProcessor { Machines = FactoryNodes.Where(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 20)
                .Select(n => FactoryProcessor.Project(n, tables.ProcessorConst)).ToList(),
                NewUnlockedFormula = tables.ProcessorCrafts.Keys.Where(id => _unlockedFormulas.Contains(id) && !ReadProcessorFormulas.Contains(id))
                    .Order(StringComparer.Ordinal).ToList() },
            Soil = new ScdFactorySoil
            {
                Machines = FactoryNodes.Where(n => tables.FactorySoils.ContainsKey(n.TemplateId))
                    .Select(n => FactorySoil.Project(n, tables, soilNow)).ToList()
            }
        };
    }

    public ScItemBagSyncQuickBar BuildSyncQuickBar()
    {
        EnsureQuickBarSlots();
        return new ScItemBagSyncQuickBar
        {
            ItemId = [.. _quickBarItems],
            Pos = QuickBarPos
        };
    }

    public void SetQuickBar(IEnumerable<string> itemIds)
    {
        _quickBarItems.Clear();
        _quickBarItems.AddRange(itemIds.Select(x => x ?? string.Empty));
        EnsureQuickBarSlots();
    }

    private void EnsureQuickBarSlots()
    {
        while (_quickBarItems.Count < QuickBarSlotCount)
            _quickBarItems.Add(string.Empty);
    }

    public void SetQuickBarPos(int pos) => QuickBarPos = Math.Max(0, pos);

    public ScdFactorySyncQuickbar SetFactoryQuickbarOne(int type, int index, string itemId)
    {
        ValidateFactoryQuickbarSlot(type, index);
        var list = EnsureFactoryQuickbarList(type);
        list[index] = itemId ?? string.Empty;
        return new ScdFactorySyncQuickbar { Type = type, List = [.. list.Take(FactoryQuickbarFlatSlotCount)] };
    }

    public ScdFactorySyncQuickbar MoveFactoryQuickbarOne(int type, int fromIndex, int toIndex)
    {
        ValidateFactoryQuickbarSlot(type, fromIndex);
        ValidateFactoryQuickbarSlot(type, toIndex);
        var list = EnsureFactoryQuickbarList(type);
        (list[fromIndex], list[toIndex]) = (list[toIndex], list[fromIndex]);
        return new ScdFactorySyncQuickbar { Type = type, List = [.. list.Take(FactoryQuickbarFlatSlotCount)] };
    }

    public List<ScdFactorySyncQuickbar> BuildFactoryQuickbars()
    {
        return Enumerable.Range(0, FactoryQuickbarTypeCount)
            .Select(type => new ScdFactorySyncQuickbar
            {
                Type = type,
                List = [.. EnsureFactoryQuickbarList(type).Take(FactoryQuickbarFlatSlotCount)]
            })
            .ToList();
    }

    public static bool IsValidFactoryQuickbarSlot(int type, int index) =>
        type >= 0 && type < FactoryQuickbarTypeCount && index >= 0 && index < FactoryQuickbarFlatSlotCount;

    private static void ValidateFactoryQuickbarSlot(int type, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(type);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(type, FactoryQuickbarTypeCount);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, FactoryQuickbarFlatSlotCount);
    }

    private List<string> EnsureFactoryQuickbarList(int type)
    {
        if (!_factoryQuickbars.TryGetValue(type, out var list))
        {
            list = [];
            _factoryQuickbars[type] = list;
        }
        while (list.Count < FactoryQuickbarFlatSlotCount) list.Add(string.Empty);
        return list;
    }

    public void RecordItemUseTime(string key, long timestampMs)
    {
        if (!string.IsNullOrEmpty(key))
            _useBlackboard[key] = timestampMs;
    }

    public void GrantToBagOrDepot(
        string itemId,
        long count,
        TableAssetsLoader tables,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<(ItemDepotType Depot, ScdItemGrid Grid)> addedInsts,
        List<ScdItemGrid> modBagGrids)
    {
        if (count <= 0) return;

        int maxPerSlot = tables.Items.TryGetValue(itemId, out var cfg) ? cfg.MaxBackpackStackCount : 0;
        var depot = ResolveDepotType(itemId, tables);
        if (maxPerSlot <= 0 || depot is ItemDepotType.Weapon or ItemDepotType.WeaponGem or ItemDepotType.Equip or ItemDepotType.MissionItem or ItemDepotType.SpecialItem)
        {
            GrantItem(itemId, count, tables, modStackables, addedInsts);
            return;
        }

        long remaining = AddToBagSlots(itemId, count, maxPerSlot, modBagGrids);
        if (remaining > 0)
            GrantItem(itemId, remaining, tables, modStackables, addedInsts);
    }

    // The original Utils.getItemCount ignores physical bag slots for valuable
    // items. Repair earlier grants only at normal login, before inventory sync.
    // Unknown items and factory/mission/gear slots are deliberately untouched.
    public bool ReconcileValuableBagItems(TableAssetsLoader tables)
    {
        bool changed = false;
        foreach (var (index, slot) in _bagGrids.ToList())
        {
            if (!tables.Items.ContainsKey(slot.Id) || ResolveDepotType(slot.Id, tables) != ItemDepotType.SpecialItem) continue;
            long have = SpecialItems.GetValueOrDefault(slot.Id);
            if (slot.Count <= 0 || have < 0 || have > long.MaxValue - slot.Count) continue;
            SpecialItems[slot.Id] = have + slot.Count;
            _bagGrids.Remove(index);
            changed = true;
        }
        return changed;
    }

    internal bool ReconcileStorageRewards(TableAssetsLoader tables)
    {
        bool changed = RemoveStackableFromInventory(SceneCollectibles.BagSlotReward);
        foreach (var (id, count) in FactoryItems.ToArray())
        {
            if (tables.Items.GetValueOrDefault(id)?.Type != 12) continue;
            long owned = SpecialItems.GetValueOrDefault(id);
            if (owned > long.MaxValue - count) continue;
            SpecialItems[id] = owned + count;
            FactoryItems.Remove(id);
            changed = true;
        }
        return changed;
    }

    internal bool RemoveStackableFromInventory(string id)
    {
        bool changed = SpecialItems.Remove(id) | MissionItems.Remove(id) | FactoryItems.Remove(id);
        foreach (int slot in _bagGrids.Where(entry => string.Equals(entry.Value.Id, id, StringComparison.OrdinalIgnoreCase))
                     .Select(entry => entry.Key).ToArray())
            changed |= _bagGrids.Remove(slot);
        return changed;
    }

    private long AddToBagSlots(string itemId, long count, int maxPerSlot, List<ScdItemGrid> modBagGrids)
    {
        long remaining = count;
        foreach (int idx in _bagGrids.Keys.OrderBy(k => k).ToList())
        {
            if (remaining <= 0) break;
            var slot = _bagGrids[idx];
            if (!string.Equals(slot.Id, itemId, StringComparison.OrdinalIgnoreCase) || slot.Count >= maxPerSlot)
                continue;

            long add = Math.Min(remaining, maxPerSlot - slot.Count);
            slot.Count += add;
            _bagGrids[idx] = slot;
            UpsertGrid(modBagGrids, idx, slot.Id, slot.Count);
            remaining -= add;
        }

        for (int idx = 0; idx < BagGridLimit && remaining > 0; idx++)
        {
            if (_bagGrids.ContainsKey(idx)) continue;
            long put = Math.Min(remaining, maxPerSlot);
            _bagGrids[idx] = (itemId, put);
            UpsertGrid(modBagGrids, idx, itemId, put);
            remaining -= put;
        }

        return remaining;
    }

    public bool ValidateAcrossBagAndDepots(IEnumerable<(string Id, uint Count)> materials)
    {
        foreach (var (id, count) in materials)
        {
            if (count == 0) continue;
            long have = GetBagCount(id)
                + SpecialItems.GetValueOrDefault(id)
                + FactoryItems.GetValueOrDefault(id)
                + MissionItems.GetValueOrDefault(id);
            if (have < count) return false;
        }
        return true;
    }

    public void ConsumeAcrossBagAndDepots(
        IEnumerable<(string Id, uint Count)> materials,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<ScdItemGrid> modBagGrids,
        List<int> delBagGrids)
    {
        foreach (var (id, rawCount) in materials)
        {
            long rem = rawCount;
            if (rem <= 0) continue;

            foreach (int idx in _bagGrids.Keys.OrderByDescending(k => k).ToList())
            {
                if (rem <= 0) break;
                var slot = _bagGrids[idx];
                if (!string.Equals(slot.Id, id, StringComparison.OrdinalIgnoreCase)) continue;

                long take = Math.Min(rem, slot.Count);
                slot.Count -= take;
                rem -= take;
                if (slot.Count <= 0)
                {
                    _bagGrids.Remove(idx);
                    if (!delBagGrids.Contains(idx)) delBagGrids.Add(idx);
                    modBagGrids.RemoveAll(g => g.GridIndex == idx);
                }
                else
                {
                    _bagGrids[idx] = slot;
                    UpsertGrid(modBagGrids, idx, slot.Id, slot.Count);
                }
            }

            // Validation sums every store; consumption must use the same model.
            // TryConsumeStackableAuto requires a single sufficient depot and can
            // otherwise leave a validated split cost partly/unpaid.
            foreach (var depot in new[] { ItemDepotType.SpecialItem, ItemDepotType.Factory, ItemDepotType.MissionItem })
            {
                if (rem <= 0) break;
                var store = GetStackableDict(depot);
                long take = Math.Min(rem, Math.Max(0, store.GetValueOrDefault(id)));
                if (take == 0) continue;
                long depotLeft = store[id] - take;
                if (depotLeft == 0) store.Remove(id); else store[id] = depotLeft;
                rem -= take;
                if (!modStackables.TryGetValue(depot, out var map))
                {
                    map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                    modStackables[depot] = map;
                }
                map[id] = depotLeft;
            }
        }
    }

    public bool TryConsumeBagGrid(int gridIndex, long count, out string itemId, out ScdItemGrid updatedGrid, List<ScdItemGrid> modBagGrids, List<int> delBagGrids)
    {
        itemId = string.Empty;
        updatedGrid = new ScdItemGrid { GridIndex = gridIndex };
        if (count <= 0 || EquipInBag(gridIndex) != null || !_bagGrids.TryGetValue(gridIndex, out var slot) || slot.Count < count)
            return false;

        itemId = slot.Id;
        long next = slot.Count - count;
        if (next <= 0)
        {
            _bagGrids.Remove(gridIndex);
            delBagGrids.Add(gridIndex);
            updatedGrid = new ScdItemGrid { GridIndex = gridIndex, Id = itemId, Count = 0 };
        }
        else
        {
            _bagGrids[gridIndex] = (itemId, next);
            updatedGrid = new ScdItemGrid { GridIndex = gridIndex, Id = itemId, Count = next };
            modBagGrids.Add(updatedGrid);
        }
        return true;
    }

    public void MoveInBag(int fromGrid, int toGrid, TableAssetsLoader tables, List<ScdItemGrid> modBagGrids, List<int> delBagGrids)
    {
        if (fromGrid == toGrid || toGrid < 0 || toGrid >= BagGridLimit || !_bagGrids.TryGetValue(fromGrid, out var src))
            return;

        if (MoveEquipInBag(fromGrid, toGrid, modBagGrids, delBagGrids)) return;
        if (!_bagGrids.TryGetValue(toGrid, out var dst))
        {
            _bagGrids.Remove(fromGrid);
            _bagGrids[toGrid] = src;
            delBagGrids.Add(fromGrid);
            UpsertGrid(modBagGrids, toGrid, src.Id, src.Count);
            return;
        }

        int maxStack = tables.Items.TryGetValue(src.Id, out var cfg) && cfg.MaxBackpackStackCount > 0 ? cfg.MaxBackpackStackCount : 50;
        if (string.Equals(src.Id, dst.Id, StringComparison.OrdinalIgnoreCase) && dst.Count < maxStack)
        {
            long move = Math.Min(src.Count, maxStack - dst.Count);
            dst.Count += move;
            src.Count -= move;
            _bagGrids[toGrid] = dst;
            UpsertGrid(modBagGrids, toGrid, dst.Id, dst.Count);
            if (src.Count <= 0)
            {
                _bagGrids.Remove(fromGrid);
                delBagGrids.Add(fromGrid);
            }
            else
            {
                _bagGrids[fromGrid] = src;
                UpsertGrid(modBagGrids, fromGrid, src.Id, src.Count);
            }
            return;
        }

        _bagGrids[fromGrid] = dst;
        _bagGrids[toGrid] = src;
        UpsertGrid(modBagGrids, fromGrid, dst.Id, dst.Count);
        UpsertGrid(modBagGrids, toGrid, src.Id, src.Count);
    }

    public void SplitInBag(int fromGrid, int toGrid, long moveCount, List<ScdItemGrid> modBagGrids)
    {
        if (moveCount <= 0 || fromGrid == toGrid || toGrid < 0 || toGrid >= BagGridLimit) return;
        if (!_bagGrids.TryGetValue(fromGrid, out var src) || src.Count <= moveCount || _bagGrids.ContainsKey(toGrid))
            return;

        src.Count -= moveCount;
        _bagGrids[fromGrid] = src;
        _bagGrids[toGrid] = (src.Id, moveCount);
        UpsertGrid(modBagGrids, fromGrid, src.Id, src.Count);
        UpsertGrid(modBagGrids, toGrid, src.Id, moveCount);
    }

    public void TidyBag(TableAssetsLoader tables, List<ScdItemGrid> modBagGrids, List<int> delBagGrids)
    {
        var equips = _equips.Values.Where(e => e.BagGridIndex != null).OrderBy(e => e.BagGridIndex).ToList();
        var totals = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (var (grid, (id, count)) in _bagGrids)
            if (EquipInBag(grid) == null) totals[id] = totals.GetValueOrDefault(id) + count;

        var oldKeys = _bagGrids.Keys.ToList();
        _bagGrids.Clear();
        int idx = 0;
        foreach (var (id, total) in totals.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase))
        {
            int maxStack = tables.Items.TryGetValue(id, out var cfg) && cfg.MaxBackpackStackCount > 0 ? cfg.MaxBackpackStackCount : 50;
            long rem = total;
            while (rem > 0 && idx < BagGridLimit)
            {
                long put = Math.Min(rem, maxStack);
                _bagGrids[idx] = (id, put);
                modBagGrids.Add(new ScdItemGrid { GridIndex = idx, Id = id, Count = put });
                rem -= put;
                idx++;
            }
        }
        foreach (var equip in equips)
        {
            equip.BagGridIndex = idx;
            _bagGrids[idx] = (equip.TemplateId, 1);
            modBagGrids.Add(BuildBagGrid(idx++));
        }
        foreach (int oldIdx in oldKeys)
        {
            if (!_bagGrids.ContainsKey(oldIdx)) delBagGrids.Add(oldIdx);
        }
    }

    internal static long FactoryDepotRoom(TableAssetsLoader tables, string itemId, long stored)
    {
        var item = tables.Items.GetValueOrDefault(itemId);
        if (item?.DepotType != ItemDepotType.Factory || stored < 0) return 0;
        int limit = tables.FactoryItemStorage.GetValueOrDefault(itemId)?.RepoStackLimit ?? item.MaxStackCount;
        return stored < limit ? limit - stored : 0;
    }

    public bool MoveBagToFactoryDepot(
        IEnumerable<int> gridIndices,
        TableAssetsLoader tables,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<ScdItemGrid> modBagGrids,
        List<int> delBagGrids,
        List<(ItemDepotType Depot, ScdItemGrid Grid)>? addedInstances = null)
    {
        bool notAll = false;
        foreach (int idx in gridIndices.Distinct())
        {
            if (!_bagGrids.TryGetValue(idx, out var slot)) continue;
            if (EquipInBag(idx) is { } equip)
            {
                if (addedInstances == null) { notAll = true; continue; }
                equip.BagGridIndex = null;
                _bagGrids.Remove(idx);
                delBagGrids.Add(idx);
                addedInstances.Add((ItemDepotType.Equip, ToGrid(equip)));
                continue;
            }
            var depot = ResolveDepotType(slot.Id, tables);
            if (depot != ItemDepotType.Factory)
            {
                notAll = true;
                continue;
            }
            long moved = Math.Min(slot.Count, FactoryDepotRoom(tables, slot.Id, FactoryItems.GetValueOrDefault(slot.Id)));
            if (moved == 0)
            {
                notAll = true;
                continue;
            }
            var (_, next) = AddStackable(ItemDepotType.Factory, slot.Id, moved);
            slot.Count -= moved;
            if (slot.Count == 0)
            {
                _bagGrids.Remove(idx);
                delBagGrids.Add(idx);
            }
            else
            {
                notAll = true;
                _bagGrids[idx] = slot;
                UpsertGrid(modBagGrids, idx, slot.Id, slot.Count);
            }
            if (!modStackables.TryGetValue(ItemDepotType.Factory, out var map))
            {
                map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                modStackables[ItemDepotType.Factory] = map;
            }
            map[slot.Id] = next;
        }
        return notAll;
    }

    public void MoveFactoryDepotToBag(
        Dictionary<string, long> items,
        TableAssetsLoader tables,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<ScdItemGrid> modBagGrids)
    {
        foreach (var (id, reqCount) in items)
        {
            if (reqCount <= 0) continue;
            long have = FactoryItems.GetValueOrDefault(id);
            long take = Math.Min(reqCount, have);
            if (take <= 0) continue;

            int maxStack = tables.Items.TryGetValue(id, out var cfg) && cfg.MaxBackpackStackCount > 0 ? cfg.MaxBackpackStackCount : 50;
            long leftover = AddToBagSlots(id, take, maxStack, modBagGrids);
            long moved = take - leftover;
            if (moved <= 0) continue;

            long remDepot = have - moved;
            if (remDepot <= 0) FactoryItems.Remove(id); else FactoryItems[id] = remDepot;
            if (!modStackables.TryGetValue(ItemDepotType.Factory, out var map))
            {
                map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                modStackables[ItemDepotType.Factory] = map;
            }
            map[id] = remDepot;
        }
    }

    public void MoveFactoryDepotToBagGrid(
        int gridIndex,
        string itemId,
        long count,
        TableAssetsLoader tables,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<ScdItemGrid> modBagGrids)
    {
        if (count <= 0 || gridIndex < 0 || gridIndex >= BagGridLimit) return;
        long have = FactoryItems.GetValueOrDefault(itemId);
        long take = Math.Min(count, have);
        if (take <= 0) return;

        int maxStack = tables.Items.TryGetValue(itemId, out var cfg) && cfg.MaxBackpackStackCount > 0 ? cfg.MaxBackpackStackCount : 50;
        long moved = 0;
        if (!_bagGrids.TryGetValue(gridIndex, out var slot))
        {
            moved = Math.Min(take, maxStack);
            _bagGrids[gridIndex] = (itemId, moved);
            UpsertGrid(modBagGrids, gridIndex, itemId, moved);
        }
        else if (string.Equals(slot.Id, itemId, StringComparison.OrdinalIgnoreCase) && slot.Count < maxStack)
        {
            moved = Math.Min(take, maxStack - slot.Count);
            slot.Count += moved;
            _bagGrids[gridIndex] = slot;
            UpsertGrid(modBagGrids, gridIndex, slot.Id, slot.Count);
        }
        if (moved <= 0) return;

        long remDepot = have - moved;
        if (remDepot <= 0) FactoryItems.Remove(itemId); else FactoryItems[itemId] = remDepot;
        if (!modStackables.TryGetValue(ItemDepotType.Factory, out var map))
        {
            map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            modStackables[ItemDepotType.Factory] = map;
        }
        map[itemId] = remDepot;
    }

    public void DestroyInBag(Dictionary<int, long> gridCut, List<ScdItemGrid> modBagGrids, List<int> delBagGrids)
    {
        foreach (var (idx, cut) in gridCut)
        {
            if (cut <= 0 || !_bagGrids.TryGetValue(idx, out var slot)) continue;
            if (EquipInBag(idx) is { } equip)
            {
                if (equip.IsLock || equip.EquipCharId != 0) continue;
                _equips.Remove(equip.InstId);
            }
            long rem = slot.Count - cut;
            if (rem <= 0)
            {
                _bagGrids.Remove(idx);
                delBagGrids.Add(idx);
            }
            else
            {
                _bagGrids[idx] = (slot.Id, rem);
                UpsertGrid(modBagGrids, idx, slot.Id, rem);
            }
        }
    }

    public void DestroyInDepot(int depotVal, Dictionary<string, long> items, Dictionary<ItemDepotType, Dictionary<string, long>> modStackables)
    {
        var depot = (ItemDepotType)depotVal;
        if (depot is not (ItemDepotType.SpecialItem or ItemDepotType.MissionItem or ItemDepotType.Factory)) return;
        var dict = GetStackableDict(depot);
        foreach (var (id, cut) in items)
        {
            if (cut <= 0 || !dict.TryGetValue(id, out long have)) continue;
            long rem = Math.Max(0, have - cut);
            if (rem == 0) dict.Remove(id); else dict[id] = rem;
            if (!modStackables.TryGetValue(depot, out var map))
            {
                map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                modStackables[depot] = map;
            }
            map[id] = rem;
        }
    }

    private static void UpsertGrid(List<ScdItemGrid> list, int gridIndex, string id, long count)
    {
        int existing = list.FindIndex(g => g.GridIndex == gridIndex);
        var grid = new ScdItemGrid { GridIndex = gridIndex, Id = id, Count = count };
        if (existing >= 0) list[existing] = grid; else list.Add(grid);
    }
}
