# Construction context and quest storage — 2026-11-29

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
