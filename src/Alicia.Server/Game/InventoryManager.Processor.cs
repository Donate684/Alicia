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
        if (outputDepot == ItemDepotType.Equip && !HasEquipCraftBagRoom(materialCounts))
        { error = "No Bag slot for assembled equipment."; return false; }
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
            equip.Slot = tables.Equips[outcome.Id].PartType;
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
            // Native ItemBundle ctor22C16E0 splits each entry on ':' and parses the second segment as cost.
            gem.Terms = terms.Select(id => id + ":" + tables.ProcessorGemTerms[id].Cost.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToList();
            gem.TotalCost = terms.Sum(id => tables.ProcessorGemTerms[id].Cost);
            added[0] = (ItemDepotType.WeaponGem, ToGrid(gem));
        }
        node.Processor = state;
        var deleted = new Dictionary<ItemDepotType, List<ulong>>();
        if (selected.Count > 0) deleted[ItemDepotType.WeaponGem] = [.. request.GemIds];
        // Equipment assembly belongs to the physical Bag, matching the original quest predicate.
        var newItems = added.Select(p => p.Grid).ToList();
        if (outputDepot == ItemDepotType.Equip)
        {
            var equip = _equips[added[0].Grid.Inst!.InstId];
            PutCraftedEquipInBag(equip, grids);
            removed.Remove(equip.BagGridIndex!.Value);
            added.Clear();
        }
        var delta = BuildSyncModifyPacket(modified, added, deleted, isNew: true, bagGrids: grids, delBagGrids: removed);
        var reply = new ScFactoryProcessorRet { NewItems = newItems.Count > 0 ? newItems :
            [new() { Id = outcome.Id, Count = quantity }] };
        result = new(delta, reply, FactoryProcessor.Project(node, tables.ProcessorConst));
        error = string.Empty;
        return true;
    }
}
