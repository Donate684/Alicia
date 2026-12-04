# RESTORED: Assembly Station equipment in the physical Bag — 30 November 2026

The output routing below records the November restoration. The December 4 gameplay rule places assembled equipment in Equip Depot3 so it is available to wear. At catalog load Alicia maps only Andrew's d0d86f/9f9af46a Active PPE I condition from physical Bag to ownership. The original source remains intact. The next objective still requires finishing dlg_e1m9q3. Normal login moves legacy backpack gear to the depot, preserving its instance, attributes, and lock flag.

## Captured mismatch

Report `episode-20261130-110128-701-4debc50da12c494981519340aed574a7.zip`,
SHA256 `EA4C5EA4C015C0C4ACC3E763789126A34A5D536F391AFE1C30848C0514F68297`,
session127.0.0.1:52150. At13:00:46 seq299,231 requests building_unit_1_5/node18.
Server101 places item_unit_t1_suit_03_body_01/InstId2 into Depot3;217/234 succeed.
Snapshot preserves the actual piece/attributes, while d0d86f/9f9af46a remains0/1.
The authored condition is PlayerHasItemInItemBag>=1, not PlayerHasItem anywhere.
This proves successful crafting with wrong result location, not missing materials.
Previous output-cache correction is also exercised in this session: seq239 emits
101, factory sync and223 success; that is packet evidence, not broad user UI confirmation.

## Original consumer evidence and scope

Read-only native captures are retained in equip-bag-source with original RVAs and
symbol manifests. PlayerHasItemInItemBag.OnActivate22AC300 calls InventorySystem.
GetItemCountInBag22B1490 at22AC420; change callback22AC5A0 repeats it at22AC60D.
GetItemCountInBag scans itemBag+38 cells by template/count; it does not count owned
equipment in valuable depots. GetItemCountInDepot22B1610 is a separate consumer.
Item.json has maxBackpackStackCount1 and valuableTabType3 for Active PPE I.
The original ScdItemGrid supports Inst; a bag piece must retain the actual instance.
Therefore changing the predicate to count depot gear would falsely complete it.
Equipment-assembly output routing to Bag is reconstructed from these contracts and
the original quest; no original remote server response was available.

All98 equipment assembly recipes now share the corrected route. Owned equip models
retain nullable BagGridIndex; physical slots persist and serialize real Inst/attrs.
Depot projection/counts omit bag pieces, total ownership counts each instance once.
Full Bag rejects before costs unless material consumption frees a slot; a reused
slot is removed from the delta's delete list. Deep crafting rollback and original
reply/quest evaluation order remain. Old depot pieces are preserved in place; no
migration, grant or quest completion is forced. To test an already misrouted craft,
make a new piece normally after reconnecting; the old one remains owned in Depot.
Gem/item output routing is unchanged by this correction.

Move/swap, tidy, reload, discard and stash preserve physical equip identity. Stash
places that same instance in native Equip Depot, never an anonymous Factory stack;
failed stash save rolls back without success. Generic instance lock72 formerly only
echoed requests; it now validates template+instance, persists locks and rolls back
failed writes, so discarding a locked bag piece cannot bypass an echoed-only lock.
Bag gear must be stashed before EquipGear; no new automatic equip/stash behavior.
Factory buffers reject instance equipment rather than flattening it to a count.

## Repeated warning432

The report sends CS_RED_DOT_READ_FORMULA432 repeatedly, including packed
0A0CE5026EF5028F037A77920378. Original schema is repeated uint32/tag1, unpacked
on output (native packed input is accepted); it is distinct from229 string recipe IDs.
Original enum capture confirms BitsetType.UnreadFormula14. The handler removes only
requested bits already in that set, persists with rollback and sends native167 removal
when changed. Empty/duplicate/unknown reads are harmless notifications; no invented
432 RPC response, recipe unlock, craft result or mission event is emitted.
This restores numeric unread-bit consumption, not a new source for unread recipe
flags or a guessed mapping between numeric IDs and string processor read markers.

## Verification/deployment

ProcessorEquipBagTests covers actual231 building_unit_1_5, native101 Bag.Inst and
absence from Depot, real original quest completion116 after234, preserved old piece,
reload/move/tidy/stash, single ownership count, full Bag/reused material slot,
lock/discard and failed stash write. ProcessorFormulaReadTests uses the exact packed
report payload, unrelated bitsets, duplicates/reload and failed-save retry.
Core adds only the source-defined432 request. Native diagnostic targets restored to
user's standing read-only enemy snapshot; no loader replacement or gameplay launch.
Final counts/build hashes and client status: VALIDATION.md and CONTINUE_STORY.md.

Final verification:290/290 tests, both external smokes and all three pinned scenarios
pass. Full Debug solution has zero warnings/errors after user closed Alicia.
Core/App hashA80076FDB282D9D84B1AC8E94C867C982A788BD928A00121C4A70946D3E1DCEA.
Script audit/index regenerated; whitespace check clean. Actual client check pending.
