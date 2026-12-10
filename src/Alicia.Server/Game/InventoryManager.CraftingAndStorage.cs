using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record ProcessorCraftRequest(string Region, uint NodeId, string FormulaId, int Count,
    int Type, bool Refine, IReadOnlyList<ulong> GemIds);

public sealed record ProcessorCraftResult(ScItemBagSyncModify Inventory, ScFactoryProcessorRet Reply,
    ScdFactoryProcessorMachine Machine);

public sealed partial class InventoryManager
{
    public List<string> UnlockOwnedBlueprintFormulas(TableAssetsLoader tables)
    {
        var unlocked = new List<string>();
        foreach (var formula in tables.ManualCrafts.Values)
        {
            // The authored itemId is a blueprint for equipment recipes and a
            // discovery ingredient for the resource-gated medicine recipes.
            if (string.IsNullOrEmpty(formula.UnlockItemId) ||
                !tables.Items.TryGetValue(formula.UnlockItemId, out var item) ||
                (item.Type != 12 && !formula.Ingredients.Any(ingredient => ingredient.Id == item.Id)) ||
                GetTotalCount(item.Id) <= 0) continue;
            if (UnlockFormula(formula.Id)) unlocked.Add(formula.Id);
        }
        var ownedBuildingBlueprints = tables.MachineBlueprintItems
            .Where(entry => tables.Items.GetValueOrDefault(entry.Key)?.Type == 12 && GetTotalCount(entry.Key) > 0)
            .Select(entry => entry.Value.ItemId).ToHashSet(StringComparer.Ordinal);
        var techManualBlueprints = new HashSet<string>(StringComparer.Ordinal);
        foreach (string techId in UnlockedTechnologies)
        {
            if (!tables.FactoryTechNodes.TryGetValue(techId, out var tech)) continue;
            foreach (var reward in tech.UnlockReward)
            {
                if (tables.MachineBlueprintItems.TryGetValue(reward.ItemId, out var machineBp))
                    ownedBuildingBlueprints.Add(machineBp.ItemId);
                if (tables.Items.GetValueOrDefault(reward.ItemId)?.Type == 12)
                    techManualBlueprints.Add(reward.ItemId);
                if (reward.ItemId == "item_bp_bus_supply_1")
                {
                    foreach (string busFormula in new[] { "loader_1", "unloader_1" })
                        if (tables.WorkshopCrafts.ContainsKey(busFormula) && UnlockFormula(busFormula))
                            unlocked.Add(busFormula);
                }
            }
        }
        foreach (var formula in tables.ManualCrafts.Values)
        {
            if (techManualBlueprints.Contains(formula.UnlockItemId) && UnlockFormula(formula.Id))
                unlocked.Add(formula.Id);
        }
        foreach (var formula in tables.WorkshopCrafts.Values)
        {
            if (formula.Outcomes.Any(outcome => outcome.Count > 0 && ownedBuildingBlueprints.Contains(outcome.Id)) &&
                UnlockFormula(formula.Id))
                unlocked.Add(formula.Id);
        }
        if (FactoryWorkshop.UnlockResearchedRelay(this, tables))
            unlocked.Add(FactoryWorkshop.RelayFormula);
        if (FactoryNodes.Any(n => tables.FactoryBuildings.GetValueOrDefault(n.TemplateId)?.Type == 20))
            unlocked.AddRange(UnlockProcessorFormulas(tables));
        return unlocked;
    }

    public List<string> UnlockProcessorFormulas(TableAssetsLoader tables)
    {
        var added = new List<string>();
        foreach (var formula in tables.ProcessorCrafts.Values)
        {
            // The source has no defaultUnlock on processor recipes. Its explicit
            // item gate is preserved; recipes without one use the authored level gate.
            // Usable/visible levels are still enforced by client UI and by crafting below.
            bool known = formula.VisibleByItemId.Length > 0 ? GetTotalCount(formula.VisibleByItemId) > 0 : formula.VisibleByLevel >= 0;
            if (known && UnlockFormula(formula.Id)) added.Add(formula.Id);
        }
        return added;
    }

    /// <summary>Validates the entire operation before consuming any ingredient or gem instance.</summary>
    public bool TryCraftProcessor(ProcessorCraftRequest request, string scene, TableAssetsLoader tables,
        out ProcessorCraftResult? result, out string error)
    {
        result = null;
        error = "Invalid processor, recipe, count or operation.";
        var node = FactoryNodes.SingleOrDefault(n => n.NodeId == request.NodeId);
        if (node == null || node.SceneName != scene || node.Disabled ||
            tables.FactoryBuildings.GetValueOrDefault(node.TemplateId)?.Type != 20 ||
            (request.Region != "test01" && request.Region != tables.GetFactoryRegion(scene)) ||
            (node.RepairId.Length > 0 && !FactoryRepairedBuildings.ContainsKey(node.RepairId)) ||
            !tables.ProcessorCrafts.TryGetValue(request.FormulaId, out var formula) ||
            formula.ProcType != request.Type || request.Count <= 0 ||
            (request.Type != 0 && request.Count != 1) ||
            formula.Outcome is not { Count: > 0, Id.Length: > 0 } outcome || !tables.Items.ContainsKey(outcome.Id)) return false;

        var state = FactoryProcessor.Current(node, tables.ProcessorConst);
        if (!_unlockedFormulas.Contains(formula.Id) || state.Level < formula.UsableLevel || state.Level < formula.VisibleByLevel ||
            (request.Type == 3 && state.Level < tables.ProcessorConst.BuildingLevelGemRecast))
        {
            error = "Recipe is locked or requires a higher Assembly Station level.";
            return false;
        }
        if (request.Refine && (request.Type != 1 || !formula.CanRefine ||
            state.Level < tables.ProcessorConst.BuildingLevelWeaponRefine || state.RefinePoints < 1))
        {
            error = "Refined assembly requires an eligible recipe, station level and one refine point.";
            return false;
        }
        ItemDepotType outputDepot = ResolveDepotType(outcome.Id, tables);
        if ((request.Type == 1 && outputDepot != ItemDepotType.Equip) ||
            (request.Type >= 2 && outputDepot != ItemDepotType.WeaponGem) ||
            (request.Type == 0 && outputDepot != ItemDepotType.SpecialItem)) return false;

        var materialCounts = new Dictionary<string, long>(StringComparer.Ordinal);
        var gemCounts = new Dictionary<string, long>(StringComparer.Ordinal);
        long quantity;
        try
        {
            quantity = checked((long)outcome.Count * request.Count);
            if (request.Type != 0 && quantity != 1) return false;
            foreach (var ingredient in formula.Ingredients)
            {
                if (ingredient.Count <= 0 || !tables.Items.ContainsKey(ingredient.Id)) return false;
                var target = ResolveDepotType(ingredient.Id, tables) == ItemDepotType.WeaponGem ? gemCounts : materialCounts;
                target[ingredient.Id] = checked(target.GetValueOrDefault(ingredient.Id) + (long)ingredient.Count * request.Count);
            }
            if (materialCounts.Any(p => p.Value > uint.MaxValue) ||
                (request.Type == 0 && quantity > long.MaxValue - GetTotalCount(outcome.Id))) return false;
        }
        catch (OverflowException) { return false; }
        if ((request.Type < 2 && request.GemIds.Count != 0) || request.GemIds.Distinct().Count() != request.GemIds.Count ||
            request.GemIds.Count != gemCounts.Values.Sum()) return false;
        var selected = new List<SavedGemInstance>();
        foreach (ulong id in request.GemIds)
        {
            if (!_gems.TryGetValue(id, out var gem) || gem.IsLock || gem.AttachWeaponId != 0) return false;
            selected.Add(gem);
        }
        var actualGems = selected.GroupBy(g => g.TemplateId).ToDictionary(g => g.Key, g => (long)g.Count(), StringComparer.Ordinal);
        if (actualGems.Count != gemCounts.Count || gemCounts.Any(p => actualGems.GetValueOrDefault(p.Key) != p.Value)) return false;
        var costs = materialCounts.Select(p => (p.Key, (uint)p.Value)).ToList();
        if (!ValidateAcrossBagAndDepots(costs)) { error = "Insufficient recipe materials."; return false; }
        if ((outputDepot == ItemDepotType.Equip && NextEquipInstId == ulong.MaxValue) ||
            (outputDepot == ItemDepotType.WeaponGem && NextGemInstId == ulong.MaxValue)) return false;
        var terms = outputDepot == ItemDepotType.WeaponGem ? ProcessorGemRoll.Create(outcome.Id, tables) : null;
        if (outputDepot == ItemDepotType.WeaponGem && terms == null) { error = "Missing source gem-effect pool."; return false; }

        var modified = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        var added = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        ConsumeAcrossBagAndDepots(costs, modified, grids, removed);
        foreach (var gem in selected) _gems.Remove(gem.InstId);
        GrantToBagOrDepot(outcome.Id, quantity, tables, modified, added, grids);
        if (outputDepot == ItemDepotType.Equip)
        {
            var equip = _equips[added[0].Grid.Inst!.InstId];
            if (request.Refine)
            {
                // Explicit user-approved reconstruction; Alpha enhance curves are empty.
                foreach (var attr in equip.Attrs) attr.ModifierValue *= 1.05;
                state.RefinePoints--;
            }
            added[0] = (ItemDepotType.Equip, ToGrid(equip));
        }
        if (terms != null)
        {
            var gem = _gems[added[0].Grid.Inst!.InstId];
            added[0] = (ItemDepotType.WeaponGem, SetGemTerms(gem, terms, tables));
        }
        node.Processor = state;
        var deleted = new Dictionary<ItemDepotType, List<ulong>>();
        if (selected.Count > 0) deleted[ItemDepotType.WeaponGem] = [.. request.GemIds];
        var newItems = added.Select(p => p.Grid).ToList();
        var delta = BuildSyncModifyPacket(modified, added, deleted, isNew: true, bagGrids: grids, delBagGrids: removed);
        var reply = new ScFactoryProcessorRet { NewItems = newItems.Count > 0 ? newItems :
            [new() { Id = outcome.Id, Count = quantity }] };
        result = new(delta, reply, FactoryProcessor.Project(node, tables.ProcessorConst));
        error = string.Empty;
        return true;
    }

    private SavedEquipInstance? EquipInBag(int grid) => _equips.Values.FirstOrDefault(e => e.BagGridIndex == grid);

    private ScdItemGrid BuildBagGrid(int grid)
    {
        var slot = _bagGrids[grid];
        var result = EquipInBag(grid) is { } equip ? ToGrid(equip) : new ScdItemGrid { Id = slot.Id, Count = slot.Count };
        result.GridIndex = grid;
        return result;
    }

    private void RestoreEquipBagLocations()
    {
        var used = new HashSet<int>();
        foreach (var equip in _equips.Values.Where(e => e.BagGridIndex != null))
        {
            int grid = equip.BagGridIndex!.Value;
            if (grid < 0 || grid >= BagGridLimit || equip.EquipCharId != 0 || !used.Add(grid) ||
                (_bagGrids.TryGetValue(grid, out var slot) && (slot.Id != equip.TemplateId || slot.Count != 1)))
            { equip.BagGridIndex = null; continue; }
            _bagGrids[grid] = (equip.TemplateId, 1);
        }
    }

    internal bool ReconcileEquipmentBagLocations()
    {
        bool changed = false;
        foreach (var equip in _equips.Values)
        {
            if (equip.BagGridIndex is not int grid) continue;
            _bagGrids.Remove(grid);
            equip.BagGridIndex = null;
            changed = true;
        }
        return changed;
    }

    private bool MoveEquipInBag(int from, int to, List<ScdItemGrid> changed, List<int> removed)
    {
        var sourceEquip = EquipInBag(from);
        var targetEquip = EquipInBag(to);
        if (sourceEquip == null && targetEquip == null) return false;
        var source = _bagGrids[from];
        bool occupied = _bagGrids.TryGetValue(to, out var target);
        _bagGrids[to] = source;
        if (sourceEquip != null) sourceEquip.BagGridIndex = to;
        if (targetEquip != null) targetEquip.BagGridIndex = from;
        if (occupied) { _bagGrids[from] = target; changed.Add(BuildBagGrid(from)); }
        else { _bagGrids.Remove(from); removed.Add(from); }
        changed.Add(BuildBagGrid(to));
        return true;
    }

    public List<ItemInstLockInfo> SetInstanceLocks(IEnumerable<ItemInstLockInfo> entries)
    {
        var applied = new List<ItemInstLockInfo>();
        foreach (var entry in entries)
        {
            if (_equips.TryGetValue(entry.InstId, out var e) && e.TemplateId == entry.ItemId) e.IsLock = entry.IsLock;
            else if (_weapons.TryGetValue(entry.InstId, out var w) && w.TemplateId == entry.ItemId) w.IsLock = entry.IsLock;
            else if (_gems.TryGetValue(entry.InstId, out var g) && g.TemplateId == entry.ItemId) g.IsLock = entry.IsLock;
            else continue;
            applied.Add(entry);
        }
        return applied;
    }

    public bool TryMoveStorageToBag(SavedFactoryNode node, int source, int target, TableAssetsLoader tables,
        List<ScdItemGrid> modified)
    {
        if (!tables.FactoryStoragers.TryGetValue(node.TemplateId, out var storage) || source < 0 ||
            source >= storage.Capacity || node.GridBoxItems is not { } cells || cells.Count != storage.Capacity) return false;
        var item = cells[source];
        if (item.Count <= 0 || !tables.Items.TryGetValue(item.ItemId, out var definition) || definition.MaxBackpackStackCount <= 0)
            return false;
        if (target == -1)
        {
            target = Enumerable.Range(0, BagGridLimit).FirstOrDefault(i => _bagGrids.TryGetValue(i, out var g) &&
                g.Id == item.ItemId && g.Count < definition.MaxBackpackStackCount, -1);
            if (target == -1) target = Enumerable.Range(0, BagGridLimit).FirstOrDefault(i => !_bagGrids.ContainsKey(i), -1);
        }
        if (target < 0 || target >= BagGridLimit) return false;
        bool occupied = _bagGrids.TryGetValue(target, out var slot);
        if (occupied && slot.Id != item.ItemId) return false;
        long room = definition.MaxBackpackStackCount - (occupied ? slot.Count : 0);
        int amount = (int)Math.Min(item.Count, room);
        if (amount <= 0) return false;
        long nextCount = (occupied ? slot.Count : 0) + amount;
        _bagGrids[target] = (item.ItemId, nextCount);
        UpsertGrid(modified, target, item.ItemId, nextCount);
        item.Count -= amount;
        if (item.Count == 0) item.ItemId = string.Empty;
        return true;
    }

    public bool TryMoveBagToStorage(SavedFactoryNode node, int source, int target, TableAssetsLoader tables,
        List<ScdItemGrid> modified, List<int> removed)
    {
        if (!_bagGrids.TryGetValue(source, out var slot) || slot.Count <= 0 || source < 0 || source >= BagGridLimit ||
            !tables.FactoryStoragers.TryGetValue(node.TemplateId, out var storage) ||
            !tables.FactoryItemStorage.TryGetValue(slot.Id, out var definition)) return false;
        var cells = node.GridBoxItems ?? Enumerable.Range(0, storage.Capacity).Select(_ => new SavedFactoryStorageItem()).ToList();
        if (cells.Count != storage.Capacity) return false;
        int limit = definition.BuildingBufferStackLimit == -1 ? int.MaxValue : definition.BuildingBufferStackLimit;
        if (target == -1)
        {
            target = Enumerable.Range(0, cells.Count).FirstOrDefault(i => cells[i].ItemId == slot.Id && cells[i].Count < limit, -1);
            if (target == -1) target = Enumerable.Range(0, cells.Count).FirstOrDefault(i => cells[i].Count == 0, -1);
        }
        if (target < 0 || target >= cells.Count) return false;
        var item = cells[target];
        if (item.Count < 0 || (item.Count > 0 && item.ItemId != slot.Id)) return false;
        int amount = (int)Math.Min(slot.Count, (long)limit - item.Count);
        if (amount <= 0) return false;
        if (!TryConsumeBagGrid(source, amount, out _, out _, modified, removed)) return false;
        item.ItemId = slot.Id; item.Count += amount;
        node.GridBoxItems = cells;
        return true;
    }

    internal bool TryAddStoryBeacon(string item, TableAssetsLoader tables, List<ScdItemGrid> grids) =>
        tables.Items.TryGetValue(item, out var definition) && definition.MaxBackpackStackCount > 0 &&
        AddToBagSlots(item, 1, definition.MaxBackpackStackCount, grids) == 0;

    internal bool TryCollectBeltItem(string item, TableAssetsLoader tables, List<ScdItemGrid> changed) =>
        tables.Items.TryGetValue(item, out var definition) && definition.MaxBackpackStackCount > 0 &&
        AddToBagSlots(item, 1, definition.MaxBackpackStackCount, changed) == 0;

    internal bool TryTransferMachineBuffer(CsFactoryOp req, Dictionary<string, int> buffer, TableAssetsLoader tables,
        List<ScdItemGrid> changed, List<int> removed, bool fuelOnly = false)
    {
        if (req.MoveItemBagToCache is { } input)
        {
            if (EquipInBag(input.GridIndex) != null || !_bagGrids.TryGetValue(input.GridIndex, out var slot)) return false;
            if (fuelOnly && !FactoryBurnPower.IsFuel(slot.Id, tables)) return false;
            int amount = (int)Math.Min(slot.Count, FactoryProduction.Room(buffer, slot.Id, tables));
            if (amount <= 0 || !TryConsumeBagGrid(input.GridIndex, amount, out _, out _, changed, removed)) return false;
            buffer[slot.Id] = buffer.GetValueOrDefault(slot.Id) + amount;
            return true;
        }
        string id = req.MoveItemCacheToBag!.ItemId;
        if (!buffer.TryGetValue(id, out int count) || count <= 0 || !tables.Items.TryGetValue(id, out var definition) ||
            definition.MaxBackpackStackCount <= 0) return false;
        int left = (int)AddToBagSlots(id, count, definition.MaxBackpackStackCount, changed);
        if (left == count) return false;
        if (left == 0) buffer.Remove(id);
        else buffer[id] = left;
        return true;
    }
}
