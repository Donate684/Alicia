# RESTORED: mining UI units and discovered-beacon formula references — 30 November 2026

## Evidence and first incorrect assumption

User screenshots show a populated/collectable ore cache, duration34560s and an
empty Formulas panel. This is actual confirmation that the corrected miner panel
opens and ordinary mining/pickup works; it is not confirmation of timing display.
Fresh live logs14:11:44, sessionactive after the prior report, show221 collector1901
rate15/current6000 and later214 progress/replenished output; previous report114818
predates these screenshots. Do not claim that old ZIP captures the34560s state.

Original FacMinerCtrl._InitProcessInfo computes totalProgress/(rate*1000) once.
Native get_totalProgress234C8D0 invokes IStaticDataQuery.generalTotalProgress.
Concrete RemoteFactoryStaticDataQuery.get_generalTotalProgress2393E50 has literal
mov eax,0x1EE62800 at2393E69:518400000, not authored tickBasedTotalProgress60000.
Original saved native getter is retained under mining-ui-source with method map,
requests and checksums.518400000/(15*1000)=34560 exactly reproduces the screenshot.
Earlier source/15work-ms projection was wrong for the native wire representation.

## Correction without changing the approved server simulation

FactoryMining keeps saved progress/60000 total/table speed/reconstructed60frames/s
and the approved one-ore/four-seconds base cycle. ONLY outgoing collector progress
and feedback rate scale to the native518400000 total (ratio8640 for current tables).
Half-cycle save30000→wire259200000; rate15→129600; native consumer yields4seconds
and50% fill. Snapshot, component deltas and221 feedback share this conversion.
No inventory/work/density/depletion policy or live save migration is changed.

Because FactoryUIHelper opens the UI immediately after sending202, the once-only
Lua duration calculation may precede its async221 response. Local mining feedback
is now preloaded after login context and scene setup, and refreshed after power/
placement/cache synchronization.221 is an original body event consumed by the native
factory handler; focus responses retain original UpSeqId, Undo stays empty, and no
guide completion is inferred. This prepares a first opening as well as a reopened
panel, without client Lua patches or artificial delays.

## Empty miner formulas: a separate original predicate

Original FactoryUtils.getBuildingCrafts(Miner) lines494–513 checks
InventorySystem.IsItemFound(building beacon), then lists every original mineable
item. FormulaMan.Visible does not control it. Native IsItemFound22B2A90 consults
InventorySystem.foundItems+D8; InitFoundItems22B1C20 binds that set and the original
BitsetSystem maps FoundItem1 via original string/numeric item IDs. Relevant native
code and Lua are retained in mining-ui-source.

Table loader now reads item_id.dic from original StrIdNumTable.json, alongside the
existing scene ID map. OwnedItemDiscovery reconciles actual positive Bag/depot
stacks, real weapon/gem/equip instances and player-placed building beacons (source
buildingItem mapping). It excludes virtual roots/preplaced repair-bound instances;
recipe unlocks alone prove no discovery. For the reported miner_1 the beacon is
item_port_miner_1/numeric225. Miner2/3 remain undiscovered unless actually owned/
placed. Existing historical discovery is never removed, even after consuming items.
Unknown old ownership history is not invented.

Normal login reconciles before165 full bitset. Committed inventory/factory actions
send166 deltas after atomic bitset save; failure restores previous bits and emits
no discovery claim. This shared restoration also supports the original discovered
fuel predicate, without adding resources, recipe unlocks, unread flags or quest skips.
No direct save edits; no localization edits. Core unchanged from51A7F103... installed
in the preceding turn, so user Hot Reload/reconnect is sufficient.

## Verification

MiningUiContractTests uses the actual Lua equations/native total to reproduce old
34560s and assert4s/half fill after serialized component projection, unchanged save
units, original mineable list/native FoundItem bitmask, placed-beacon recognition,
unknown/unowned/recipe-only exclusion, historical persistence,166/save ordering and
failed-save rollback; proactive feedback is checked before any focus request.
Existing MiningProductionTests retains its four-second server operation while
expecting scaled wire values. Relay tutorial TCP test now consumes the legitimate
166 discovery notification after placement, still asserting real guide completion.
Final counts/builds/client status are in VALIDATION.md and CONTINUE_STORY.md.

Final302/302 tests, both external smokes and three pinned scenarios pass.
Server/Inspect clean builds; script audit/index regenerated, diff check clean.
Core unchanged; user Hot Reload/reconnect/client duration/formula check pending.
