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

This restores the missing Hub Base object only. Cross-scene electricity simulation,
the Quarry counterpart's placement and full relay operation remain separate work.
The peer metadata is original; restoring a model alone does not implement transfer.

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
