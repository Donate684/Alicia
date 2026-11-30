# Assembly Station missing preplaced instance — 2026-11-30

User requested finding and restoring the original missing building at the repair
stage. Report `episode-20261130-090752-707-a45f7d06a3764547aa02d14e69d3edc6.zip`,
SHA256 `E57000A5FFA421687D25E7DD8F63B1AB5A4154506ABCEC77FEB232FE10FF9EA0`.
Dump11:07:52 +02:00/session49295/map01_lv001: active d0d83f/0a38fcba; final inventory
has no sp_proc_sta_1, only hub repair persisted. This is missing server placement,
not merely an invisible model at a valid saved node.

Original retained bundle main/ffa279f918.ab has factory_state_3/buildingWorkshops/
building_4F8BF15E: sp_proc_sta_1 at grid(21,-20), face2, level1, region_102.
Selected record is already retained in factory-repair-source/placement-evidence.json.
Re-extraction matched its recorded full TextAsset SHA256
0b3e394b0ac4b6879b4854afac3c8737e51ee6b68efc5a80c89a9b8f4e4e662c.
Unlike the hub, this placement exists in only one bundled state. It is authored
placement evidence, not two-state agreement or recovered original server timing.
Snapshot broken=false is progress in that test state and is NOT imported.
Original RepairBuildingTable repair_sp_proc_sta_1_1 requires five item_crystal_powder
on map01_lv001; original active quest requires that exact repair.

Embedded placement now creates this single instance through normal factory bootstrap,
with a stable per-player ID, source grid/rotation, original footprint and repair
binding. Existing completed repair state remains authoritative. No resource, quest,
snapshot inventory, worker assignments or repaired flag is imported. Original table
type20 uses the same authored buildingWorkshops category/Special17 and SpecialDesc25
projection as workshop7. Original Interactive wrapper table has no processor actor;
do not invent int_fac_sp_proc_sta_1 or a dangling InteractiveObject ID.

Full200 Processor.Machines now registers existing type20 nodes with the same node ID,
wire region test01 and initial level1. Workshop registration remains type7 only.
213/context supplies the physical node;200 supplies the processor system used by
FacProcCtrl. No new Core contract is needed. Current repair handler validates five
powder, persists materials/completion, sends209 removal and real quest progression.
Actual renderer and Repair interaction still require user client confirmation.
This initial change restored placement/repair/registration. Later crafting work is
documented in ASSEMBLY_STATION_CRAFTING.md, including explicit user-approved roll
policies. Processor upgrade producers remain separate.

Two added FactoryRepairTests cover actual context node/components/registration,
no invented actor, stable ID after reload/bootstrap, original quest binding,
insufficient cost rejection, successful real225 repair, persisted completed mapping
and retry without second charge. Existing hub repair tests pass unchanged. The first
full suite exposed an old bootstrap count assertion (four initial nodes); it now
includes the additional authored station (five), and six after the saved relay.
Final validation/deployment status is in VALIDATION.md and CONTINUE_STORY.md.
