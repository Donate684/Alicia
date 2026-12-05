# Sector Relay Tower: source identity, reconstructed placement — 30 November 2026

## Quarry exit relay placement — 5 December 2026

The 14:03 report `1e4a2c34a3ad4fb58d58f0a83739389d` identifies the Quarry exit relay as node 65, actor 950007, paired with the Research Center entry. The requested position is the leader's recorded position `(498.5385, 138.81915, 326.59775)`, grid `(499, 327)`. It replaces the earlier Quarry exit placement described below. Scene bootstrap reconciles the existing relay's position through the same preset and preserves its identity, heading and connection endpoints.

## Shared grid balance — 5 December 2026

The Valley Passage report showed 124/200 W, zero displayed charge and a server power stop. The recorded checkpoint had 112 W of demand and both 100 W generators in Hub Base, plus 12 W of demand in Valley Passage. The earlier power allocator sent only continuous surplus across a relay. The local reserve accounting left Valley Passage at 0.03 J despite substantial charge elsewhere.

Alicia now advances each grid joined by powered reciprocal relay pairs on the same simulation clock. All active generation, including fuel stations, covers the combined connected demand. Surplus charges the shared reserve. A deficit draws from that reserve and stops powered devices when the grid cannot afford another frame. A powered line to the local relay is still required for devices to participate.

The connected grid uses the capacity and charge of the Protocol Core. Side maps and their relays add no capacity to that grid. Older side-region reserve values stay in their existing save slots and only participate in the standalone regional model after disconnection. Panel, simulation, mining feedback, medical towers and Protocol Stash use the same power budget. This is Alicia's shared network model. The original Alpha server's exact charge allocation is unverified.

The recorded checkpoint has 124/200 W and a full 100,000 J in the Protocol Core. The production regression also covers the fuel station stopping, shared reserve discharge and the result of disconnecting the line. The earlier regional accounting described below is historical.

## Local wire endpoint

The December 4 report `episode-20261204-143721-312-7b489df6891c4899865295f4ff826a30.zip` placed the player beside the eastern Hub Base relay (node 4, actor 950003). Ordinary pole links succeeded, but targeting the relay sent no factory operation. Both native `PowerPoleAddConnection` overloads (22E8280 and 22E8650) get the endpoint from the component-position map, using 30 for Hub and 22 for other node kinds. The relay projected no component at 22.

The route now uses the native PowerPole component, type 17 at position 22. Its identifier uses the existing node component allocation, and it carries only local power reachability. In the live retry the client sent operation 21 with ports 6201 and 401, connection 22 was saved, and the subsequent component update set 401 to `InPower=true`. The player confirmed that the wire connected. Power transfer between maps remains outside this verification.

## Quarry entry position and inter-map supply

The December 4 live session stood at (234.533, 136.015, 289.955) in Quarry near the arrival relay, whose skyward world transform was (233.11472, 138.713, 296.37946). The entry preset now reconciles actor 950006 and its existing node to the requested point, grid (235, 290), preserving IDs and links. The other Quarry endpoint retains its separate preset.

The factory reads the original `factoryPredefineData.powerGates` entries and adds reciprocal edges between present, enabled endpoints in the server power graph. A valid existing local wire powers the remote relay and any consumers connected on its side. Surplus continuous generation is budgeted once across linked regions. Fuel generation and storage reserves remain local. Tests cover relay power only after the input wire is present, the location correction after save/reload, disconnecting the wire and conservation of generation. No player wires are added to the save.

The first powered Quarry panel showed 0/100 Wg and a 10M J capacity. Native `FacPowerGateCtrl._RefreshPowerInfo` reads the current factory blackboard and renders consumption over generation. The 100 Wg came from a virtual inventory node outside the main base. These nodes no longer contribute generation. The active blackboard reports the linked regions' combined generation, load and reserve from their authored capacities. Its stop flag still follows the current region's power balance. After the final Hot Reload the server sent 57/200 Wg and a reserve of 179,433/10,100,000 J. The player confirmed the shared load and generation in the reopened panel.

The follow-up Hub Base report showed 179,433/10,100,000 J and a 19-hour recharge estimate. The linked blackboard had summed both region reserves even though the simulation only uses the local battery. It now projects the current region's charge and capacity alongside combined generation and consumption. The regression checks both ends of the same powered link with distinct stored charges. A later Valley Passage capture still showed 2,556,560/10,000,000 J because the side region itself used the raw scene capacity. Side maps now cap that capacity at one Protocol Core (100,000 J). Zero-capacity maps stay at zero, and existing reserves above the cap are clamped by both simulation and display. After Hot Reload, the server sent 100,000/100,000 J and 92/200 Wg in Valley Passage, and the player confirmed the corrected capacity.

## Original placement report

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
