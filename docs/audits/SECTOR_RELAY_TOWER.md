# Sector Relay Tower: source identity, reconstructed placement — 30 November 2026

The user reports an empty rock during Fiona's Sector Relay Tower introduction on
the Hub Base → Quarry route. The Alpha video shows a tower there. The fresh report
`episode-20261130-134739-627-915d8ac1943e4bf5b93544b0ce42f454.zip`
(SHA256 `291F6583A6DA4E0D8F396FC154B8426BF22A9B12CD27E16CAAB988C30D1E4D7D`)
ends on map01_lv001 at (736.2577,100.1166,229.17908), e2m1_q#004,
with no power_gate_1 in the factory context. Its retained window is truncated;
this is absence in the final context, not a complete history of all placement.

## Original evidence

- FactoryTable identifies power_gate_1 as building category19, footprint3×3,
  nondeletable, no consumption or item ports. Original FCNodeType.PowerGate is20;
  PowerPort19 is a different node. The original interactive is int_fac_power_gate_1.
- map01_lv001 factoryPredefineData links map01_lv001_power_gate_2 to
  map01_lv003/map01_lv003_power_gate_1. The other gate leads to map01_lv002.
  InstKey, rather than a guessed nearest map, chooses the endpoint.
- Original script40007 introduces the tower from trigger40052, radio_e2m1q25,
  cameras40001/40002. Source camera positions are (743.497864,102.786354,222.4565)
  and (744.89856,112.734695,221.008331), heading135.200516/FOV40.
- Original component enums contain no PowerGate payload. Read-only native
  BuildingUIInfo_PowerGate.OnUpdateBuilding234CED0 uses a generic wrapper;
  FBUtil/PowerGate has only a placeholder string at18. Original FacPowerGateCtrl
  uses DP InstKey and level powerGateTable to find endpoint descriptions.
  This supports the minimal layout, but does not prove every client consumer.

Selected original JSON and native code/metadata with checksums are retained in
sector-relay-source/. Original temporary factory states and scene/config assets
did not yield the original server placement. Do not describe camera inference as
an exact recovered server coordinate.

## Explicitly approved reconstruction

The user answered “Да, восстановить с пометкой” to placement on the rock inferred
from those cameras and Fiona's introduction area. The configured world position
is (757.62,97.6898956,209.02), grid(-420,143), direction2. Source area40040 supplies
the height anchor; offset is (5.58,0,-7.19). This is approximately20m forward of
the first camera, snapped to the factory grid. Model alignment/height need actual
client confirmation and may need calibration. Provenance is embedded in config.

The common bootstrap creates one stable saved node/actor950003 for that InstKey,
preserving existing player IDs/buildings. Common builder serializes node20,
transform, original interactive reference and InstKey. There is no fabricated
StablePower generation, reward, technology grant or quest completion.

The initial restoration covered only the Hub Base object. The all-map extension below
now covers all eight source endpoints; cross-scene electricity simulation and full
relay operation remain separate work. Restoring a model alone does not implement transfer.

## Validation

SectorRelayTowerTests exercise source identity/wire round-trip, no invented power,
idempotent bootstrap/save reload, preservation of player buildings and normal AOI
materialization at the report position. Actual original-client appearance and UI
remain pending user Hot Reload/reconnect. Core contracts are unchanged.

Final checks: 316/316 full tests, both required external smoke tests and all three
synthetic scenarios pass; Server/Inspect builds have zero warnings/errors. New
config intentionally changes asset fingerprints: synthetic scenarios explicitly
opt in via AllowAssetMismatch, retaining original ZIP hashes/inputs/endpoints.
The storage fixture now hydrates its existing node through the production save
loader so the allocator reserves its ID. No live save modification. Script audit
and restoration index regenerated; standing enemy diagnostic target restored.


## All-map endpoint restoration — 30 November 2026

The new cb4a2c2a report ends at Quarry495.6151/139.03848/329.93585 near its
Research Center exit, with only the earlier Hub Base gate2 saved. Retained report
is truncated; it proves absence in the final saved context, not every prior event.
World now contains unlocked areaId301 and q22 has advanced: separate scanner fix
is observed in persisted gameplay, without claiming every original animation.
Report hash/state retained in all-map-report.json.

All original factoryPredefineData powerGates across the merged five factory maps
form four reciprocal pairs. FactoryTable.specialPowerPole confirms identities:

| Scene | Endpoints | Peers |
|---|---|---|
| map01_lv001 | gate1, gate2 | lv002/gate1, lv003/gate1 |
| map01_lv002 | gate1 | lv001/gate1 |
| map01_lv003 | gate1, gate2 | lv001/gate2, lv005/gate1 |
| map01_lv005 | gate1, gate2 | lv003/gate2, lv006/gate1 |
| map01_lv006 | gate1 | lv005/gate2 |

`Restore-SectorRelays.cjs` validates reciprocal endpoint/scene IDs, specialPowerPole,
unique original int_teleport_zone destination binding and finite outlet heading.
It preserves every existing configured endpoint (including approved Hub Base gate2)
and adds only the seven missing endpoints. No towers are invented on maps without
source endpoints. No original asset tables or quest data are rewritten.

The requested restoration uses explicitly marked RECONSTRUCTION positions:
12m inward along original outLinkDirection plus3m to the side of the matching
scene exit; Y comes from that original exit's nearby floor anchor. These are NOT
recovered original server coordinates and NOT claimed video-exact positions.
All-map-placement-evidence.json retains source hashes, original peer records,
anchors/offsets/world coordinates and preserved prior record. Current Quarry exit
node is497.17/138.87/332.35, actor950007. Other new actor IDs950004..950010.
Exact model/floor alignment on each map needs client inspection, especially where
the nearby terrain height differs. Outlet orientation is also reconstruction.

Existing common FactoryBootstrap, FactoryNodeBuilder and SceneInterestManager
already support these definitions across scenes; no new engine/Core/client changes
are required. InstKey selects the original endpoint UI metadata. Stable IDs/save
reload/normal AOI materialization are retained, existing tower/player buildings are
not moved. No extra generator power, links, inventory, tech or quest grants. This
change restores physical tower nodes, not cross-scene power transport.

Six added regressions (five map cases + cumulative traversal) cover all8source
endpoints,20/InstKey/object wire, normal actor enter, stable node+actor identities
and duplicate-free reload, earlier node preservation and no fabricated power/items.
Prior two tower tests retained. Targeted8/8 pass; full/smokes/scenarios recorded in
VALIDATION/CONTINUE_STORY. Original scene config and all five bundled temporary
factory_state files were additionally inspected: no original tower coordinates
were recovered. No game methods/heap mutations or live saves were used.

Final full rerun392/392pass after the stale home-node count assertion correction;
zero warnings/errors. Both externalsmokes,3TCPscenarios anddiffcheck pass.


## Quarry exit placement correction from hero report

The user confirms the newly restored tower is visibly on a rock above the intended
path, rejects the initial reconstruction and requests placement at the hero's spot.
Fresh nontruncated20eb0e38 report binds exact saved node31/actor950007/InstKey
map01_lv003_power_gate_2 to old497.17/138.87/332.35; hero stands at
501.84677/138.65918/326.0889. This supersedes the earlier world-position claim,
not the original endpoint identity. Screenshot is actual client confirmation of
model existence and wrong placement. The original server coordinate remains unknown.

Preset anchor1555 corrected offset(-7.32323,-0.21082,-3.2611); grid502/326 with
existing grid transform convention. Saved transform reconciliation is explicitly
opted in for this preset. Without it, bootstrap preserved the old saved placement
and changing only config would not repair an already-created tower. Guard requires
exact preset InstKey/template/actor match and source PowerGate20 with CanDeletefalse.
Update only position/grid/direction, retain node/actorIDs and unrelated state; all
unflagged/player/other building placements retain old behavior. Normal bootstrap
persists inventory before rebuilding context. No manual live-save mutation.

New regression starts at recorded old transform, verifies updated world/grid/wire,
stable identities, unchanged serialized other nodes, reload/idempotence and untouched
unflagged prior gate. Initial targeted failure was provenance label only (8/9);
RECONSTRUCTION retained explicitly. Full verification result is in current handoff.
User needs HotReload/reconnect to check model at the requested location; exact
native model origin/grid footprint may still need actual visual confirmation.
Correction evidence includes source report SHA, both presets, hero and saved node.
