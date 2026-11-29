using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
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
}
