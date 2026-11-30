# Equipment slot identity, transfers and legacy login repair

30 November 2026. User screenshot shows Active PPE in Gloves while Armor is empty.
Fresh nontruncated report162450/session51d9533e and re-read inventory preserve:
gloves inst1/3 Slot8, armor inst2 Slot0 (owned by Endmin), armor inst4/5 Slot9.
GetEquippedCols therefore serializes armor2 into key0, exactly the displayed Gloves
slot, while hand1 is outside the four original UI slots. Current log additionally
confirms the preceding Auto Fill fix is running: Pelica reached30, Endmin25.

## Original source contracts

Original uiconst.CHAR_INFO_EQUIP_SLOT_MAP: HAND0, BODY1, EDC_1=2, EDC_2=3.
EQUIP_PART_TYPE_2_CELL_CONFIG maps those indices to PartType.Hand/Body/EDC.
Native enum corroborates Body0,Hand1,EDC2 (Head4/Ring5 unsupported by this UI).
Item.showingType8/9/etc is a different category and never a character slot.
Equip.partType is likewise not the slot index: Body0 must become slot1, Hand1
slot0, EDC2 may use either2 or3. CharInfo.EquipCol and puton51/90 use UI indices.

Legacy GrantToBagOrDepot stored showingType in SavedEquipInstance.Slot; processor
craft overwrote it with partType. EquipGear treated zero as unspecified and allowed
armor0 into Gloves0. It also selected the stored slot rather than the request,
and removed the new slot from the old owner when moving a Kit between2 and3.

Native CharBagSystem.Handle_PutOnEquip287C7E0 resolves the item and old owner from
the response then calls RemoveEquipFromChar287E980 with item ID. That routine
enumerates the old equip map and finds its key by value; the old slot need not
equal the requested new slot. Existing90 PutOffCharId/OldOwnerSuitInfo suffice,
including a same-character Kit move. No new Core schema needed. Read-only code
capture1796056326023 and source/report hashes in equipment-slots-source/.

## Change

EquipmentSlots is the sole source-to-UI mapping/compatibility helper. Real grants
and processor crafts keep canonical slot hints. EquipGear validates original
template part against the actual requested slot (zero is real Gloves), honors
both Kit slots, removes the old binding by its previous slot/item identity,
unmounts a displaced target without destroying it, and updates the moving item's
stored slot. Original suit counts are recomputed for both owners.

Production51 also validates an owned character and original equipTierTable.minWearLv.
Invalid template/slot/level returns existing error notification and zero-item90
with original UpSeq; original native handler exits when no item can be resolved.
Physical-bag equipment remains ineligible until moved to the gear depot.

Normal login (before full100/60 sync) repairs known legacy slots using the original
template, preserving instance IDs, enhancement attributes, locks/new flags and bag
location. Compatible bindings reserve slots first, then stable instance ID resolves
malformed bindings. Two legacy Kits fill2/3. If one slot has extra conflicting
pieces, keep the already compatible binding and retain extra items unequipped in
the gear depot; never delete or duplicate. Unknown templates/unsupported parts stay
untouched. Generic LoadFromSave remains faithful to the serialized checkpoint;
repair is an explicit normal-login reconciliation, persisted by normal save path.

## Attributes and limits

The original equipment/character paper UI calls
DataManager.characterAttributeTable.TryGetPaperDataForLua with real instance IDs,
their modifiers, weapon and gem. Do not add bonuses a second time to server attrs
merely because the gear occupies a wrong UI slot. This change repairs slots and
ownership/suit synchronization; it does not claim a complete authoritative battle
attribute/passive-skill implementation or add missing gear enhancement mechanics.

## Verification

Eleven new cases cover three real grant categories, the observed legacy5-item
pattern plus two Kits, enhanced attributes/count conservation, valid-binding priority,
same-character/other-owner Kit moves and suit counts, real51 body/wrong-slot/minimum
level cases, and two actual login handshakes with corrected60/persisted save.
Existing processor refine assertion now checks canonical UI slot rather than the
previous incorrect partType identity; all38 combined equipment/processor checks
and later11 equipment checks pass. Full suite/smokes/scenarios recorded in current
CONTINUE_STORY/VALIDATION. Actual user screenshot/click confirmation after HotReload
and reconnect remains pending. No live save edited, no gameplay invoked; standing
read-only enemy snapshot restored. Core unchanged; GUI/game closure unnecessary.

Final verification:361/361 full tests, both external smokes, three pinned scenarios
pass; Server/Inspect clean, audit/index refreshed, diffcheck clean. Built Core matches
installed GUI Core022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
User Hot Reload/reconnect + actual Armor/Gloves/Kit rendering/interaction check pending.
