# Final map e2m5: missing original mission-area data

## Fresh failure and scope, 1 December 2026

The user confirms reaching map01_lv006 after the preceding Blighted Path repair,
then reports the first marker does not advance. This is a new session/report,
not the prior late-q45 save. Live read-only21:13 state has e2m5 tracked and
q#02Processing, ReachDestination(10a6ec16,e2m5_1). Position is
689.9587/66.54141/140.93683. No question of re-crediting earlier enemies arises.

Immutable ZIP:
`episode-20261201-191305-851-0d9073efd5624fd48a99af3d16e8b1d6.zip`, SHA256
`E6B55726B1251A151DACED65167E16E7175756AE5FAEABE9DDE68A6A10B0EDB9`.
It retains229inputs289..517, truncated, serverCCC4DCD7. Identity/source hashes,
original final mission state/position and imported area list are retained in
`final-map-source/manifest.json`. No auth/log tails or new recording were created.

## Root cause and original source

Current server `map01_lv006_lv_data_sub_e2m5.json` matches the limited local
`extracted/gameplay/scenes/mainstory/map01/lv006` export: one interactive50000,
one script50000, no mission-area UIDs. Scene.FindInteractiveByMissionArea therefore
cannot find e2m5_1; actual player movement cannot satisfy the active destination.
This is a missing-data failure, not evidence of wrong current quest order.

The other retained original export is
`extracted/gamedata/levelconfig/map01_lv006/map01_lv006_lv_data_sub_e2m5.json`.
It has32interactives/3scripts/1NPC and21mission_area_uid bindings. Source hashes
pin exactly which export was used; these two exports differ and are not globally
interchangeable. No whole-scene replacement or wholesale script activation is
performed.

Original area50009, int_mission_area_box, binds e2m5_1. Its source position is
690.38/66.615/141.82, Y rotation11.80586, with authored TriggerObserver center,
size and scale. The real captured player position is inside this geometry.
The source-map arrival683.75/68.53/120.48 is outside. Existing SceneTriggerGeometry
already supports the authored box/sphere forms and preserves height/rotation.

## Restoration

New additive `map01_lv006_lv_data_mission_areas_e2m5.json` imports ONLY those21
original interactive records with mission_area_uid, unchanged: identity/template,
defaultHide, transform, properties and TriggerObserver bits. Before importing,
all21IDs were checked against existing enemies/NPCs/interactives across the map;
there are no collisions. No enemies, scripts, NPCs, alternate transforms or
camera graphs are imported; the existing sparse source remains untouched.

This restores all19 distinct active ReachDestination bindings in e2m5, plus
original e2m5_15/16 area records for source completeness. Every UID resolves
uniquely. Normal movement/scene sync and existing quest actor readiness use these
areas; no radius expansion, proximity-only completion, force teleport, new route,
fake dialogue/kill or automatic save migration is introduced.

The first marker now advances normally to q#03/ReachDestination(e2m5_18), which
remains incomplete. This does not prove the whole remaining chain. Original
catalog also has3interactive-destruction goals,2talk goals,1interactive-bool goal,
hidden stages/client actions and later mission boundaries. Their actor writers,
dialogues, ordering, native presentation and actual all-map behavior have not
been certified by restoring area bindings. Existing script/callback limitations
remain. Do not call this a full last-map restoration.

## Verification and deployment

Four FinalMapAreaTests cover actual production movement at the recorded point,
111q02Completed/q03Processing, incomplete next goal, save/reload, no travel,
unique binding for all19 destination UIDs, authored first-area positive and
outside/height negatives, outside movement and nonleader movement rejection.
Both positive tests failed before the import and all4 pass after it.

Hash-pinned local `final-map-source/first-marker.scenario.json` reuses the original
229inputs. AllowAssetMismatch is explicit because the intended change adds one
level-data file; original ZIP/hash remains unchanged. Endpoint assertions require
q03 incomplete, side quest unchanged, original final coordinates and111/116.
Replay output is server-side evidence; rendering/native cutscene behavior still
needs the user. Final505/505 tests, both external smokes and all3 pinned synthetic scenarios
pass; Server/Inspect builds0warnings/errors. Audit250scripts/92files and index
15599nodes/16806links/698findings regenerated. Details are in VALIDATION.md.

User applies Server Hot Reload and moves into the first marker again; ordinary
reconnect at that point also evaluates actual geometry. No save rollback is
required for this q02 issue. The assistant did not edit live saves, launch game,
press Hot Reload or change Core/App/client/localization. Previous Blighted Path
work remains in the shared working tree.
