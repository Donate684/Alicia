using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class InventoryManager
{
    public ScItemBagSyncModify BuildAddedWeaponSync(IReadOnlySet<ulong> previousWeaponIds) =>
        BuildSyncModifyPacket(addedInsts: _weapons.Values.Where(w => !previousWeaponIds.Contains(w.InstId))
            .Select(w => (ItemDepotType.Weapon, ToGrid(w))).ToList());

    public SavedWeaponInstance AddWeapon(string templateId, long ownTime)
    {
        ulong id = NextWeaponInstId++;
        var w = new SavedWeaponInstance { InstId = id, TemplateId = templateId, WeaponLv = 1, OwnTime = ownTime };
        _weapons[id] = w;
        return w;
    }

    public SavedGemInstance AddGem(string templateId, int craftSlot, long ownTime)
    {
        ulong id = NextGemInstId++;
        var g = new SavedGemInstance { InstId = id, TemplateId = templateId, CraftSlot = craftSlot, OwnTime = ownTime };
        _gems[id] = g;
        return g;
    }

    internal static ScdItemGrid SetGemTerms(SavedGemInstance gem, IReadOnlyList<string> terms, TableAssetsLoader tables)
    {
        // The native ItemBundle parser expects each gem term as "id:cost".
        gem.Terms = terms.Select(id => FormattableString.Invariant($"{id}:{tables.ProcessorGemTerms[id].Cost}")).ToList();
        gem.TotalCost = terms.Sum(id => tables.ProcessorGemTerms[id].Cost);
        return ToGrid(gem);
    }

    internal bool ReconcileGemItemTemplates(TableAssetsLoader tables)
    {
        bool changed = false;
        foreach (var gem in _gems.Values)
        {
            string resolved = tables.ResolveGemItemTemplate(gem.TemplateId);
            if (resolved == gem.TemplateId) continue;
            gem.TemplateId = resolved;
            changed = true;
        }
        return changed;
    }

    public SavedEquipInstance AddEquip(string templateId, int slot, List<EquipAttr> attrs, long ownTime)
    {
        ulong id = NextEquipInstId++;
        var e = new SavedEquipInstance { InstId = id, TemplateId = templateId, Slot = slot, Attrs = attrs, OwnTime = ownTime };
        _equips[id] = e;
        return e;
    }

    public ulong GetEquippedWeaponId(ulong charId) =>
        _equippedWeaponByChar.TryGetValue(charId, out ulong wid) ? wid : 0;

    public Dictionary<int, ulong> GetEquippedCols(ulong charId) =>
        _equippedByCharSlot.TryGetValue(charId, out var slots) ? new Dictionary<int, ulong>(slots) : [];

    public Dictionary<string, int> ComputeSuitInfo(ulong charId, TableAssetsLoader tables)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        if (!_equippedByCharSlot.TryGetValue(charId, out var slots))
            return result;

        foreach (ulong equipId in slots.Values)
        {
            if (!_equips.TryGetValue(equipId, out var inst)) continue;
            if (tables.Equips.TryGetValue(inst.TemplateId, out var cfg) && !string.IsNullOrEmpty(cfg.SuitId))
                result[cfg.SuitId] = result.GetValueOrDefault(cfg.SuitId) + 1;
        }
        return result;
    }

    public ScWeaponPuton? EquipWeapon(ulong charId, ulong weaponInstId)
    {
        if (!_weapons.TryGetValue(weaponInstId, out var w))
            return null;

        ulong prevOwner = w.EquipCharId != 0 && w.EquipCharId != charId ? w.EquipCharId : 0;
        if (w.EquipCharId == charId)
        {
            return new ScWeaponPuton { CharId = charId, WeaponId = weaponInstId, OffWeaponId = 0, PutOffCharId = 0 };
        }

        ulong offWeaponId = 0;
        if (_equippedWeaponByChar.TryGetValue(charId, out ulong prevOnChar) && prevOnChar != weaponInstId)
        {
            if (_weapons.TryGetValue(prevOnChar, out var oldW)) oldW.EquipCharId = 0;
            _equippedWeaponByChar.Remove(charId);
            offWeaponId = prevOnChar;
        }

        if (w.EquipCharId != 0)
            _equippedWeaponByChar.Remove(w.EquipCharId);

        w.EquipCharId = charId;
        _equippedWeaponByChar[charId] = weaponInstId;

        return new ScWeaponPuton
        {
            CharId = charId,
            WeaponId = weaponInstId,
            OffWeaponId = offWeaponId,
            PutOffCharId = prevOwner
        };
    }

    public (ScWeaponAddExp? Response, Dictionary<ItemDepotType, Dictionary<string, long>> Consumed, List<ulong> RemovedFodder)
        AddWeaponExp(ulong weaponId, Dictionary<string, ulong> costItems, List<ulong> costWeaponIds, TableAssetsLoader tables)
    {
        var consumed = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var removedFodder = new List<ulong>();

        if (!_weapons.TryGetValue(weaponId, out var target) || !tables.Weapons.TryGetValue(target.TemplateId, out var wCfg))
            return (null, consumed, removedFodder);

        ulong maxLv = tables.GetWeaponEffectiveMaxLv(target.TemplateId, target.BreakthroughLv);
        if (target.WeaponLv >= maxLv || !tables.WeaponUpgradeSums.TryGetValue(wCfg.LevelTemplateId, out var sumTable))
        {
            return (new ScWeaponAddExp { WeaponId = weaponId, NewExp = target.Exp, WeaponLv = target.WeaponLv }, consumed, removedFodder);
        }

        ulong totalAddedExp = 0;
        foreach (var (itemId, rawCount) in costItems)
        {
            if (rawCount == 0 || !tables.WeaponExpItems.TryGetValue(itemId, out ulong expPerUnit) || expPerUnit == 0)
                continue;
            if (TryConsumeStackableAuto(itemId, (long)rawCount, out var depot, out long rem))
            {
                totalAddedExp += expPerUnit * rawCount;
                if (!consumed.TryGetValue(depot, out var map))
                {
                    map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                    consumed[depot] = map;
                }
                map[itemId] = rem;
            }
        }

        foreach (ulong fid in costWeaponIds.Distinct())
        {
            if (fid == weaponId || !_weapons.TryGetValue(fid, out var fodder)) continue;
            if (fodder.IsLock || fodder.EquipCharId != 0) continue;

            int rarity = tables.Weapons.TryGetValue(fodder.TemplateId, out var fc) ? fc.Rarity : 1;
            ulong baseExp = rarity switch { 6 => 5000, 5 => 3000, 4 => 1500, 3 => 800, _ => 400 };
            totalAddedExp += baseExp + (ulong)(fodder.WeaponLv * 0.1 * baseExp);
            _weapons.Remove(fid);
            removedFodder.Add(fid);
        }

        if (totalAddedExp > 0)
        {
            ulong cumAtCur = sumTable.List.FirstOrDefault(e => e.WeaponLv == target.WeaponLv)?.LvUpExpSum ?? 0;
            ulong newTotal = cumAtCur + target.Exp + totalAddedExp;
            ulong newLv = target.WeaponLv;
            ulong finalCum = cumAtCur;

            foreach (var entry in sumTable.List)
            {
                if (entry.WeaponLv > maxLv) break;
                if (newTotal >= entry.LvUpExpSum)
                {
                    newLv = entry.WeaponLv;
                    finalCum = entry.LvUpExpSum;
                }
                else break;
            }

            target.WeaponLv = newLv;
            target.Exp = newLv >= maxLv ? 0 : (newTotal >= finalCum ? newTotal - finalCum : 0);
        }

        return (new ScWeaponAddExp { WeaponId = weaponId, NewExp = target.Exp, WeaponLv = target.WeaponLv }, consumed, removedFodder);
    }

    public (bool Success, ulong NewBreakLv, uint GoldCost, Dictionary<ItemDepotType, Dictionary<string, long>> Consumed, string? Error)
        BreakthroughWeapon(ulong weaponId, WalletSaveState wallet, TableAssetsLoader tables)
    {
        var emptyConsumed = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        if (!_weapons.TryGetValue(weaponId, out var w))
            return (false, 0, 0, emptyConsumed, "weapon not found");

        ulong maxBt = tables.GetWeaponMaxBreakthroughLv(w.TemplateId);
        if (w.BreakthroughLv >= maxBt)
            return (false, w.BreakthroughLv, 0, emptyConsumed, "already at max breakthrough");

        ulong nextShowLv = w.BreakthroughLv + 1;
        var entry = tables.GetWeaponBreakthroughEntry(w.TemplateId, nextShowLv);
        ulong reqLv = entry?.BreakthroughLv ?? 1;
        if (w.WeaponLv < reqLv)
            return (false, w.BreakthroughLv, 0, emptyConsumed, $"weapon level {w.WeaponLv} < required {reqLv}");

        uint goldCost = entry?.BreakthroughGold ?? 0;
        if (wallet.Gold < goldCost)
            return (false, w.BreakthroughLv, goldCost, emptyConsumed, "insufficient gold");

        var mats = entry?.BreakItemList.Select(b => (b.Id, b.Count)).ToList() ?? [];
        if (!ValidateMaterials(mats))
            return (false, w.BreakthroughLv, goldCost, emptyConsumed, "insufficient materials");

        wallet.Gold -= goldCost;
        var consumed = ConsumeMaterials(mats);
        w.BreakthroughLv += 1;
        return (true, w.BreakthroughLv, goldCost, consumed, null);
    }

    public ScWeaponAttachGem? AttachGem(ulong weaponId, ulong gemId)
    {
        if (!_weapons.TryGetValue(weaponId, out var w) || !_gems.TryGetValue(gemId, out var g))
            return null;

        ulong detachedFromWeapon = 0;
        if (g.AttachWeaponId != 0 && g.AttachWeaponId != weaponId && _weapons.TryGetValue(g.AttachWeaponId, out var otherW))
        {
            otherW.AttachGemId = 0;
            detachedFromWeapon = otherW.InstId;
        }

        ulong prevGem = w.AttachGemId != 0 && w.AttachGemId != gemId ? w.AttachGemId : 0;
        if (prevGem != 0 && _gems.TryGetValue(prevGem, out var oldG))
            oldG.AttachWeaponId = 0;

        w.AttachGemId = gemId;
        g.AttachWeaponId = weaponId;

        return new ScWeaponAttachGem
        {
            WeaponId = weaponId,
            GemId = gemId,
            DetachGemId = prevGem,
            DetachGemWeaponId = detachedFromWeapon
        };
    }

    public ScWeaponDetachGem? DetachGem(ulong weaponId)
    {
        if (!_weapons.TryGetValue(weaponId, out var w) || w.AttachGemId == 0)
            return null;

        ulong gemId = w.AttachGemId;
        w.AttachGemId = 0;
        if (_gems.TryGetValue(gemId, out var g))
            g.AttachWeaponId = 0;

        return new ScWeaponDetachGem { WeaponId = weaponId, DetachGemId = gemId };
    }

    public ScEquipPuton? EquipGear(ulong charId, int slotId, ulong equipId, TableAssetsLoader tables)
    {
        if (!_equips.TryGetValue(equipId, out var eq) || eq.BagGridIndex != null)
            return null;
        if (!tables.Equips.TryGetValue(eq.TemplateId, out var definition) || !EquipmentSlots.IsCompatible(definition.PartType, slotId) || charId == 0)
            return null;

        if (eq.EquipCharId == charId && eq.Slot == slotId)
        {
            return new ScEquipPuton
            {
                CharId = charId,
                SlotId = slotId,
                EquipId = equipId,
                SuitInfo = ComputeSuitInfo(charId, tables)
            };
        }

        int slot = slotId;
        int previousSlot = eq.Slot;
        ulong prevOwner = eq.EquipCharId;

        if (_equippedByCharSlot.TryGetValue(charId, out var targetSlots) && targetSlots.TryGetValue(slot, out ulong prevId))
        {
            if (_equips.TryGetValue(prevId, out var prevEq)) prevEq.EquipCharId = 0;
            targetSlots.Remove(slot);
        }

        if (prevOwner != 0 && _equippedByCharSlot.TryGetValue(prevOwner, out var ownerSlots))
            if (ownerSlots.GetValueOrDefault(previousSlot) == equipId) ownerSlots.Remove(previousSlot);

        eq.EquipCharId = charId;
        eq.Slot = slot;
        if (!_equippedByCharSlot.TryGetValue(charId, out var curSlots))
        {
            curSlots = [];
            _equippedByCharSlot[charId] = curSlots;
        }
        curSlots[slot] = equipId;

        return new ScEquipPuton
        {
            CharId = charId,
            SlotId = slotId,
            EquipId = equipId,
            SuitInfo = ComputeSuitInfo(charId, tables),
            PutOffCharId = prevOwner,
            OldOwnerSuitInfo = prevOwner != 0 ? ComputeSuitInfo(prevOwner, tables) : []
        };
    }

    public ScEquipPutoff UnequipGear(ulong charId, int slotId, TableAssetsLoader tables)
    {
        if (_equippedByCharSlot.TryGetValue(charId, out var slots) && slots.TryGetValue(slotId, out ulong equipId))
        {
            if (_equips.TryGetValue(equipId, out var eq)) eq.EquipCharId = 0;
            slots.Remove(slotId);
        }
        return new ScEquipPutoff
        {
            CharId = charId,
            SlotId = slotId,
            SuitInfo = ComputeSuitInfo(charId, tables)
        };
    }

    public void ClearNewTags(CsRemoveItemNewTags req)
    {
        foreach (var entry in req.InstData)
        {
            switch ((ItemDepotType)entry.DepotType)
            {
                case ItemDepotType.Weapon:
                    foreach (ulong id in entry.InstIds) if (_weapons.TryGetValue(id, out var w)) w.IsNew = false;
                    break;
                case ItemDepotType.WeaponGem:
                    foreach (ulong id in entry.InstIds) if (_gems.TryGetValue(id, out var g)) g.IsNew = false;
                    break;
                case ItemDepotType.Equip:
                    foreach (ulong id in entry.InstIds) if (_equips.TryGetValue(id, out var e)) e.IsNew = false;
                    break;
            }
        }
    }

    private static ScdItemGrid ToGrid(SavedWeaponInstance w) => new()
    {
        GridIndex = 0,
        Id = w.TemplateId,
        Count = 1,
        Inst = new ItemInst
        {
            InstId = w.InstId,
            IsLock = w.IsLock,
            IsNew = w.IsNew,
            Weapon = new WeaponData
            {
                InstId = w.InstId,
                TemplateId = w.TemplateId,
                Exp = w.Exp,
                WeaponLv = w.WeaponLv,
                RefineLv = w.RefineLv,
                BreakthroughLv = w.BreakthroughLv,
                EquipCharId = w.EquipCharId,
                AttachGemId = w.AttachGemId
            }
        }
    };

    private static ScdItemGrid ToGrid(SavedGemInstance g) => new()
    {
        GridIndex = 0,
        Id = g.TemplateId,
        Count = 1,
        Inst = new ItemInst
        {
            InstId = g.InstId,
            IsLock = g.IsLock,
            IsNew = g.IsNew,
            Gem = new GemData
            {
                GemId = g.InstId,
                TemplateId = g.TemplateId,
                TotalCost = g.TotalCost,
                Terms = [.. g.Terms],
                WeaponId = g.AttachWeaponId
            }
        }
    };

    internal void MoveRecyclerEquipment(List<SavedEquipInstance> load, List<SavedEquipInstance> unload,
        List<(ItemDepotType Depot, ScdItemGrid Grid)> restored)
    {
        foreach (var equip in load) _equips.Remove(equip.InstId);
        foreach (var equip in unload)
        {
            _equips.Add(equip.InstId, equip);
            restored.Add((ItemDepotType.Equip, ToGrid(equip)));
        }
    }

    internal static ScdItemGrid ToGrid(SavedEquipInstance e) => new()
    {
        GridIndex = 0,
        Id = e.TemplateId,
        Count = 1,
        Inst = new ItemInst
        {
            InstId = e.InstId,
            IsLock = e.IsLock,
            IsNew = e.IsNew,
            Equip = new EquipData
            {
                EquipId = e.InstId,
                TemplateId = e.TemplateId,
                EquipCharId = e.EquipCharId,
                Attrs = [.. e.Attrs]
            }
        }
    };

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
