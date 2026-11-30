using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
    /// <summary>Normal-login repair of legacy showingType/partType used as slot IDs.
    /// Preserve items/attributes and valid EDC slot choices; unknown templates unchanged.</summary>
    public bool ReconcileEquipmentSlots(TableAssetsLoader tables)
    {
        bool changed = false;
        var occupied = new Dictionary<(ulong CharId, int Slot), ulong>();
        // Reserve already compatible bindings before repairing malformed ones.
        foreach (var equip in _equips.Values.OrderBy(e =>
            tables.Equips.TryGetValue(e.TemplateId, out var d) && !EquipmentSlots.IsCompatible(d.PartType, e.Slot) ? 1 : 0).ThenBy(e => e.InstId))
        {
            if (!tables.Equips.TryGetValue(equip.TemplateId, out var definition))
            {
                if (equip.EquipCharId != 0) occupied.TryAdd((equip.EquipCharId, equip.Slot), equip.InstId);
                continue;
            }
            int expected = EquipmentSlots.DefaultForPart(definition.PartType);
            if (expected < 0) continue;
            int slot = EquipmentSlots.IsCompatible(definition.PartType, equip.Slot) ? equip.Slot : expected;
            if (equip.EquipCharId != 0)
            {
                if (definition.PartType == 2 && occupied.ContainsKey((equip.EquipCharId, slot)))
                    slot = slot == 2 ? 3 : 2;
                if (!occupied.TryAdd((equip.EquipCharId, slot), equip.InstId))
                {
                    // Conflicting legacy bindings cannot occupy one slot twice.
                    // Retain the extra item in the gear depot, with all its attributes.
                    equip.EquipCharId = 0;
                    changed = true;
                }
            }
            if (equip.Slot != slot) { equip.Slot = slot; changed = true; }
        }
        if (!changed) return false;
        _equippedByCharSlot.Clear();
        foreach (var equip in _equips.Values.Where(e => e.EquipCharId != 0))
        {
            if (!_equippedByCharSlot.TryGetValue(equip.EquipCharId, out var slots))
                _equippedByCharSlot[equip.EquipCharId] = slots = [];
            slots[equip.Slot] = equip.InstId;
        }
        return true;
    }
}
