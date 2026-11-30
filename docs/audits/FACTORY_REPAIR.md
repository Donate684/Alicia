# Factory repair / AIC entry — 2026-11-30

## Recorded failure

Report `episode-20261129-233844-450-b14222ee52cf44aeb2aa913fa6e20903.zip`, SHA256
`44A9A4F03991E9EDC4A9D89A01847A8BFE3F27C1563DD68E2B1DA469BEE16A67`.
Session b14222ee52cf44aeb2aa913fa6e20903, map01_lv001, (304.99265,115.22977,367.45276).
Main e1m9 q#6049a1 waits for CheckRepairBuilding/e6f24c33. Repair was empty in
ScFactorySync and request225 had no dispatcher. No actual225 request is established
in this retained window. The report separately includes rejected log_converger and
log_splitter placement and native OnGridClicked callback exceptions. Those router
operations remain unsupported; this change does not claim to repair those errors.

## Original source and native contract

Repair.json defines seven repair rows. Hub repair_sp_hub_1_1 consumes one
item_hub_key on map01_lv001; the processor row consumes five item_crystal_powder.
The original typed e1m9 JSON and binary tail identify exact literal repair IDs:
managed refs1083 and1110, conditions e6f24c33 and0a38fcba. The reproducible generator
Restore-RepairConditions.cjs recovers both into embedded repair-condition-evidence.json,
including catalog/source hashes. The original catalog and assets are unchanged.

Read-only installed collector captured original RepairSystem metadata/code on the
running TAlpha client; copies are in factory-repair-source/. No gameplay methods,
hooks, process termination, client DLL replacement or save editing were used.
The targets file was restored to its previous enemy summary after collection.

Native fields are brokenBuildings and brokenBuildingOfLevel. InitFactoryRepair
22EA360 clears the broken dictionary and passes Buildings to _AddBrokenBuildings
22EA7B0. _HandleFactoryModifyRepair22EAC30 first adds Buildings, then processes
RepairIds and removes their dictionary entries. GetBuildingRepairId22EA120 resolves
the broken repair entry by node ID/level. FacRepairBuildingCtrl uses that mapping,
calls RepairBuilding(repairId), and listens for FAC_ON_BUILDING_REPAIRED.
Thus Buildings describes BROKEN buildings, not completed repairs. Perlica's
sync_repair serializes repaired buildings and must not be copied as that contract.

## Physical hub source

The initial repair implementation bound the service root but did not establish a
physical model. Further inspection found that the existing wire node1 is type1
Inventory and every additional Hub was filtered out of the context. This was an
independent reason why the client had no normal hub interaction to open Repair.

Original manifest main.json locates Factory/Temp assets in main/ffa279f918.ab.
Only that bundle was retained after exploratory extraction. Its TextAssets
factory_state_3 and factory_state_4 agree on region_102/sp_hub_1 cell(31,-21), face1,
broken=true and one item_hub_key. placement-evidence.json preserves source PathIDs,
bundle/text hashes and selected original records. Other test inventories, completed
missions and unrelated buildings are NOT imported. The processor has a placement
in only factory_state_3. It was initially excluded; the later explicit restoration
request now enables its selected placement (ASSEMBLY_STATION_PLACEMENT.md), without
importing that snapshot's repaired state. These bundled local factory states
are authored evidence, not an original-server network trace.

Read-only extraction used the local VFS index/key, the existing EndfieldStudio
FairGuard decoder in a temporary process, and UnityPy with the Alpha LZ4 variant
(swapped token nibbles / big-endian match distance). No decryption or third-party
decoder code was added to production. TotalFactoryRegions independently confirms
only five non-main regions. The broad scene/bus/region exploratory dumps were
removed; total-factory-regions.txt retains the small original region list.

Embedded factory-repair-nodes.json selects the agreed hub placement and original
Interactive.intFacWrapperTable actor. Bootstrap creates one persistent physical
Hub with a distinct ID/RepairId, source grid/face and a derived world transform.
The virtual inventory root is untouched and has no interactive actor. The context
now keeps only authored physical hubs in addition to that sentinel, still filtering
other bookkeeping hubs. The physical Hub gets seven protocol components; identities
are node-relative. Regional generation/storage remain accounted once by existing
roots, not doubled by the visual hub. Fuel/repair-dependent regional power semantics
are not reconstructed in this change.

## Implementation

Core adds original request225, response209 and repair mapping schemas, exact tags
from proto_reference.rs. Inventory stores completed repairId->nodeId in the same
atomic inventory save as materials. Login bootstraps existing nodes before building
ScFactorySync, which includes only bound, still-broken entries. A repair validates
its table row, scene, existing unique node and complete aggregate cost; then consumes
materials, records completion and atomically saves. Disk failure restores inventory
and sends no completion or item delta. Success sends item delta then209 RepairIds,
never reinserts that ID into Buildings. Repeat sends209 without charging again.

Only exact recovered CheckRepairBuilding conditions inspect persisted completions.
No quest ID shortcut, blanket quest completion or invented key grant. Reload/scene
load re-evaluates completed repairs to recover a crash between inventory and mission
saves. Unknown conditions remain incomplete. Native UI/effect and rendered hub position
still need the user's client check.

## Deliberate boundaries

Repair binding prefers an exact authored RepairId, otherwise a unique physical node
matching the table's scene/template and a unique matching repair row; sentinel1 is
never a repair target. Multiple same-template large poles have no instance
discriminator in Repair.json; they are not guessed or globally marked repaired.
Missing preplaced nodes are not guessed. The hub uses agreed authored placement;
the later processor restoration uses its single-state authored placement and exact
table/quest repair binding, with that evidence distinction documented separately.
Other buildings still require their own authored instance bindings.
No automatic fuel, manufacture, worker or technology system was added.

## Verification / rollout

Five new FactoryRepairTests cover original mission parameters, unique broken binding,
reload, unknown/wrong-scene requests, insufficient key, real dispatch225, one charge,
209 payload/order/UpSeq, quest transition, duplicate request, disk-failure rollback and
full client context with separate physical Hub/sentinel and no doubled supply.
The first physical-hub regression pass found an old bootstrap test's single-hub/count
assumption and changed asset fingerprints. The test now explicitly checks one service
root plus one physical hub; placement is embedded, leaving original assets unchanged.
Final post-placement verification: 246/246 tests, full Debug solution zero warnings/
errors, both external smoke projects and all three tests/Scenarios pass. Userclosed
Alicia; Core/App rebuilt. Actual client confirmation pending reopen/reconnect.
Do not launch gameplay or edit saves.

Client check: after restart/reconnect at the same hub, open Repair AIC, verify the
one-key cost, click Repair and check effect/next objective. Save a new report if no
panel/model appears; inspect native selected world/node and actor binding instead of
assuming server tests prove rendering. Do not bypass the stage or grant another key.
