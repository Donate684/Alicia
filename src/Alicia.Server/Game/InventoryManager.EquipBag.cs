using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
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

    private bool HasEquipCraftBagRoom(IReadOnlyDictionary<string, long> costs)
    {
        if (_bagGrids.Count < BagGridLimit) return true;
        // ConsumeAcrossBagAndDepots visits each item's physical slots in descending order.
        foreach (var (item, cost) in costs)
        {
            long remaining = cost;
            foreach (var (index, slot) in _bagGrids.OrderByDescending(p => p.Key))
            {
                if (slot.Id != item || EquipInBag(index) != null) continue;
                if (remaining >= slot.Count) return true;
                remaining -= Math.Min(remaining, slot.Count);
            }
        }
        return false;
    }

    private void PutCraftedEquipInBag(SavedEquipInstance equip, List<ScdItemGrid> changed)
    {
        int index = Enumerable.Range(0, BagGridLimit).First(i => !_bagGrids.ContainsKey(i));
        equip.BagGridIndex = index;
        _bagGrids[index] = (equip.TemplateId, 1);
        changed.RemoveAll(g => g.GridIndex == index);
        changed.Add(BuildBagGrid(index));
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

}
