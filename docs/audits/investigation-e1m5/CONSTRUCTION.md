# Construction context and quest storage — 2026-11-29

## Confirmed combat regression in external MainMesh —16:36

The generic scene projection previously copied all external buildable rectangles into MainMesh. This was wrong: original enemy AI treats MainMesh as protected main-base territory and force-returns/heals inside it. Actor560 kept its UID while HP repeatedly reset. Shared projection now includes only authored.IsMainRegion rectangles; external terrain/scene/nodes/scan/placement and the existing home base remain.146tests/smokes/scenarios pass and user confirmed working map2 combat. Full source/native/live proof and regression: ../FACTORY_COMBAT_BOUNDARY.md. Do not repeat the older “every scene needs nonempty MainMesh” assumption or the failed movement-echo hypothesis as the root cause.

## Live client selects a different world — 12:00+, latest finding/fix

The expanded read-only collector is installed and working (SHA2567A262502EE4E522C67D762D5D4375C872F45113B7CC303FE747752C065C5CE80; original108578... rollback preserved). User entered normally; a post-entry capture1795946342731 and repeat1795946371819 reported:

```text
native currentRegion=test01, currentScene=map01_lv002
native selected region proto: name=test01, nodes=5, scenes=1
server context: currentRegion=region_301, regions=2
queuedFactoryMessages=0, waitingOperations=0
```

The store node was in region_301 while the predictor's selected world was test01, whose only scene was map01_lv001. Predictor._FillBuildingInfo filters both region and scene, so that placement is excluded from its building view list. This is live state evidence beyond the earlier serialized packet tests. `rootsInWorld=7` is a count of all queried roots, not proof that the container exists; do not mistake it for a per-node existence check.

Native StaticDataQuery._BuildRegionAndSceneDictIfNeeded23923D0 initializes fallback world from literal6EEF910=`test01`; loads `Assets/Beyond/DynamicAssets/GameData/LevelGenForRuntime/TotalFactoryRegions.json` and promotes main regions. The extracted original file contains five region records, all isMainRegion=false. Server table region IDs therefore cannot simply become TAlpha wire-world identifiers. Region/scene data lookup also supplies the original map transform; no world coordinates are guessed.

Full contexts now retain one compatible test01 wire world with distinct scene records, scene-tagged physical nodes and per-scene connections/ranges. Server logical regions remain intact for validation, power and persistence. Incremental node/component/context/scene messages use the same alias; inbound test01 resolves to the current logical scene region, not unconditionally to home. The virtual inventory root stays1; per-logical-region bookkeeping hubs are omitted from physical wire nodes rather than emitted as duplicate buildings. Scan gates and source geometry are unchanged.

Three updated regressions failed before this change, then passed: the five-map context must be visible through the native-selected test01, the native alias must permit valid lv002 placement while rejecting a home-region mismatch, and scene-load/revisit outputs must use the selected world. They preserve wrong-map/no-item/save/quest assertions and add node/scene uniqueness checks.

Correction to earlier clock causality: native Manager.Tick reads **m_hgTimer(+68)** for ProcessToTms, while SyncFactoryContext calibrates regular **m_timer(+60)**. The old zero time was an inconsistent factory clock, but the earlier claim that this alone proves the rendering queue stalled was too strong. Current runtime explicitly has an empty queue despite missing visuals. Clock tests now describe epoch coherence without pretending to emulate the actual HG timer. The world-selection mismatch is the newly demonstrated blocker.

User exported current episode before future Hot Reload: `episode-20261129-100337-948-b1135c191e5e47ed9d1e697962ac3597.zip`,12:03:38 Kyiv. Actual rendered outcome after this wire-world projection remains pending user Hot Reload/reconnect. No save edits, additional placement, gameplay launch or assistant Hot Reload.

## Post-fix client failure — 11:42+

User reports the model still absent after the time/mesh corrections. Episode `episode-20261129-094252-180-beed869c8f994753bc22b255be6b2129.zip` (21 commands) replays exactly. Export-time packet tail confirms new contexts carry epoch Tms and placement mesh is two inclusive corners3x3. Actual placement11:42:37 is node7 at(-203,-201), direction3, position275.9/26.403175/12.75, after user-controlled restoration/retry. Do not reuse the earlier position as current, and do not claim the prior fixes resolved visual creation.

The next diagnostic is bounded live client state, since metadata/code alone does not show whether the selected region, context queue or game-world materialization branch is active. Prepared collector mode `@factory-state|TAlpha|summary` reads fixed factory fields only; verifies the known manager-getter slot and runtime types, bounds memory reads, invokes no gameplay methods and performs no memory writes. It reports missing layouts as unavailable rather than empty. Release build succeeded; original rollback hash verified. Awaiting user game closure before normal guarded installation. No gameplay fix, live-save edit or additional placement performed by the assistant in this follow-up.

## Accepted but invisible storage follow-up — current

The user reported no physical object after placement. Fresh episode `episode-20261129-004755-484-69cb349e67dc4002a63ef1d9c0bc4b7c.zip` contains71 commands and replays exactly before this follow-up. At02:47:36.799 the actual CsFactoryOp places storager_1 node7 at grid(-200,-201), direction3, world278.9/26.403175/12.75. Server consumes one item, persists the node, emits node/components/context/commit/RPC success and advances q#4. Thus the earlier preview gate is resolved in this recording; rendered construction is not. A newer user-started session began11:31; read-only inventory inspection still found node7. User exported that session before the next Hot Reload: `episode-20261129-093500-532-bfe2722018ac4eeba9c55f9236461184.zip`. Do not equate the two sessions.

Two shared protocol defects were found through the native collector:

1. **Clock coherence; superseded causality claim.** Full contexts previously used Tms0 while deltas used epoch milliseconds. Context sync calibrates the regular factory timer through28A4F60→23768F0→23B43C0, so the server now uses DiagnosticExecution.UtcNow epoch milliseconds consistently. However, Manager.Tick2379370 supplies the separate HG timer(+68) to ProcessToTms28A4B90, not the regular calibrated timer(+60). Zero context time alone does not prove that the actual rendering queue stalled. The current live queue is empty. The later test01/region_301 runtime mismatch is the demonstrated visibility blocker. ScFactoryModify is correctly empty per the schema; no invented time field is needed.
2. **Rect mesh is two inclusive opposite corners.** FCMeshType.Rect=0. Predictor._FillBuildingInfo2387400 (building branch2387EB4..23880F1) reads only mesh.points[0] and[1], ignores additional polygon vertices and does not use the supplied WorldPosition/WorldRotation for this view. GridMath.TwoPointToRect23AF540 computes abs(delta)+1 on each axis (23AF626/634); Controller._AdjustBuildingPositionAndRotation235CF00 uses its Rect dimensions to sample terrain via CalcMostHeightWithinRange23B5F80. The previous four polygon corners started(-200,-201),(-197,-201), so native sampling covered4x1 rather than3x3. Builder now emits exactly two points with the inclusive end(x+width-1,y+height-1). Saved nodes are repaired on serialization, without moving/deleting/regranting them. The home compatibility inventory sentinel remains untouched.

An intermediate explanation said the old mesh had zero native height/zero terrain samples. That was incorrect: the later-captured GridMath inclusive conversion proves4x1. The tests and final code use the corrected inclusive semantics, and no claim that mesh alone explains invisible placement remains.

Read-only evidence captures:1795913318722 (controller spawn/view path),1795913428886 (predictor),1795913506973 (terrain sampling),1795944712228 (actual GridMath conversion),1795944762264 (context calibration/queue),1795944782288 and1795944804314 (timer),1795944827341 (per-frame apply chain). The game was restarted by the user between captures; the later GameAssembly base differs, while method RVAs are unchanged. The loader and original client assets were not patched. Extracted original data_building_storager_1 references RemoteFactoryRootComponentData, RemoteFactoryBuildingComponentData and the existing model asset; there is no evidence requiring an invented scene interactive actor for this building.

Five visual geometry regressions first failed on the polygon format, then passed on inclusive two-point geometry; they cover all implemented table categories/four directions and reconstruct the accepted node7 across save reload (nine terrain samples). Two clock regressions first failed on zero context time, then passed with production context/delta timestamps and native queue readiness on home/lv002. These are native-derived wire contracts, not a simulation of Unity rendering. Live visibility after the final correction still requires the user's Hot Reload/reconnect check. Do not place a second container or modify the live save.

## Observed failure and evidence

The user confirmed the actor-readiness navigation fix, then reached e1m5 q#4. The original client displayed `Cannot construct. Area not yet scanned.` while previewing storager_1. Current report: `%APPDATA%/Alicia/diagnostics/episode-20261129-002842-776-4cc0301f0a2040beb02f569c8646e5f8.zip`; this is distinct from earlier stopped dialog recordings. Export-time logs end at02:28:42 Kyiv. No placement request reached the server for this preview failure. The user closed Alicia for Core rebuilding; the assistant did not operate gameplay or modify live saves.

The old login context exposed only test01/map01_lv001, despite the current scene being map01_lv002. Role-scene unlock sync also contained only home areaId101, while SelfSceneInfo incorrectly used the scene name as an area ID. This leaves the client without a matching construction region/division. Independently, storager_1 was absent from the implemented factory categories: bypassing the preview failure alone would still fail server placement.

## General changes

- Load SceneAreaTable IDs and FactoryTable.storagerData. Introductory single-area scenes with no area-unlock UI node, bandwidth or special-building budget receive their own base area upon entry/known visit. Thus map01_lv002 uses **areaId201**, not `map01_lv002` or `201`. This conservative base-area initialization policy still needs real-client confirmation; absence of an unlock UI is source evidence, not an original-server trace.
- Partition saved factory nodes, scenes, authored level-one buildable ranges and connections by region. CurrentRegion follows the entered region. The five authored region maps are map01_lv001, lv002, lv003, lv005 and lv006. Their common context path is tested together. The existing home test01 compatibility profile/mesh remains unchanged; no claim of unrestricted home terrain.
- Publish a newly created region after the CsSceneLoadFinish reply. Existing-region revisits switch CurrentRegion through the normal factory modify/commit path. Preserve the existing squad/attribute/status/self-scene order and request sequence.
- Preserve later UI-gated area locks (areaId301,501,601,602). Generic scan/unlock producers and persistence for those divisions remain future work. Maps without an authored region are not assigned invented terrain.
- Add DepositBox node13, GridBox component19 at slot81 and CacheTransport component21 at slot26. Original storage capacity6, transport period18000 and consumption5 come from tables. Protobuf fields match docs/proto_reference.rs. These initial empty components enable placement representation; storage item operations, production and timed transport are **not** implemented by this change.
- Building objective geometry now uses actual TriggerObserver box/sphere data, scale and yaw, shared with area-entry checks. The storage area10020 is a sphere of radius **50** at264.36/26.85182/0.59 (float bits1112014848). Removed guessed40/10/20 fallback extents; a missing named area or missing placement position cannot satisfy the objective. Only a successful placement in the correct area advances q#4.

## Native evidence

Read-only client captures under `Client/AliciaDiagnostics/1795912147621` through `1795912450945`:

- RemoteFactorySystem._Handle_Scene_UnlockArea RVA22E9EA0 reads SceneName and AreaId and invokes the factory division-unlock update (2379030). Command39 is a separate client notification.
- FCNodeType.DepositBox=13; FCComponentType.GridBox=19, CacheTransport=21; FCComponentPos.GridBox1=81, CacheTransport=26.
- BuildingUIInfo_DepositBox.OnUpdateBuilding RVA234CAB0 binds CacheTransport and explicitly requests GridBox slot0x51/81. Native capture verifies component bindings; it does not prove storage simulation or placement UI success.

Native diagnostic loader remains installed at the user's explicit request for continuing client investigations. Exact normal-loader baseline/rollback:108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD, documented in tools/Alicia.NativeDiagnostics/README.md. No binary replacement during this construction fix.

## Regression and remaining live check

ConstructionRegionTests checks all five region contexts, node isolation, native storage wire layout/capacity, actual spherical objective boundaries and wrong-map rejection, serialized production placement/consumption/persistence/quest progression, failure without mutation, scene-load ordering, real area IDs and region revisit switching. Tests use isolated temporary save roots.

The historical ZIP is retained unchanged. Offline replay cannot establish whether the original client now permits this preview. User must reopen the rebuilt Alicia, reconnect normally, and try the storage placement. If the warning persists, collect Copy Bug Report and inspect the new client/native state before changing any more gates. Do not complete the objective manually or grant a replacement container.
