# Quarry arrival boundary and Research Center entrance tower

## Captured defect and source facts

Fresh c188e343 report215440 is not truncated. Its final scene is map01_lv005,
hero395.87064/95.66866/295.18268, tracked mission_mai_e2m1 stillProcessing,
sole visible main questq002 processing plus existing hidden content. See
sector-relay-source/research-arrival-report.json for report SHA/state/presets.
Prior q20 original condition2db25177 requires map01_lv005. Catalog linear order
appends q002 after q20; q002 condition44b3b7e7 instead requires map01_lv003 and
tracks Qin back at HubBase. Thus actual arrival completed q20 but activated the
appended old stage, matching the user's return-to-Quarry HUD screenshot. It did
not end the mission. Original NextMissions explicitly links e2m2. User's original
video comparison shows Troubles at the Peripheral Park on arriving at this map.

Original source quest dictionary has no server successor graph. The new terminal
boundary is explicitly REVIEWED RECONSTRUCTION of the user's intended/video route,
not recovery of a missing original server graph. Source q20 target and next-mission
link are facts. Embedded mission-arrival-evidence is bound to the unchanged catalog
SHA and validates terminal/nonhidden/AutoSucceed/single actual map condition,
next-mission identity and legacy successor index. Other mission routes stay intact.
Source JSON/tail hashes, typed metadata and action ports are in source-facts.json.

## Normal transition and recovery

q20 is the reviewed completion quest. Actual EvaluateMapEnteredConditions at
scene-load finish completes its real map goal, marks e2m1 completed, accepts/tracks
e2m2 through existing mission notifications/reward logic. No teleport completes
an objective before destination loading. No GM/direct quest completion is invoked.

For the already stuck save, only the exact sole visible active legacy successor
q002 on the actual target map allows restoring q20's normal map objective. Earlier,
parallel or unknown main quests do not recover. Normal condition evaluation then
checks actual map entry. q002 is retired by normal mission end; no fabricated
q002completion/reward. Its obsolete map condition cannot finish the old mission
on a return to lv003. Actual arrival is required. Repeat/reconnect preserve state
and do not repeat mission reward grants. No direct live-save edits.

The e2m2 original setupq0 is actionless, AutoSucceed, empty, no mission headers,
reward, level/area gate or client-action ports, with nextHiddenQuestNum1. Its real
q1 goal is ReachDestination(ma_e2m2q1); original hiddenq0_1 watches ma_e2m2q0.
Explicit reviewed hidden linkage retains q0_1 beside q1 rather than dropping it.
It is labeled reconstruction (original server linkage unavailable), not inferred
as proved solely from a suffix. Full unrelated route is not rewritten. Existing
entry evidence generation accepts an optional reviewed linkage file and validates
actual hidden identity/count. Runtime uses that same hash-bound linkage both for
entry admission and hidden activation. Hidden destination/radio chains still wait
for their own real triggers; no wholesale empty-quest completion is added.

Reproduce entry evidence with the existing Restore-MissionEntries.cjs command and
optional final argument docs/audits/sector-relay-source/research-entry-review.json.

## Tower correction

Existing node33/actor950008/map01_lv005_power_gate_1 was388.3352/98.74/290.2348.
User confirms floating model and requests hero position395.87064/95.66866/295.18268.
Preset anchor50499 offset19.46064/-3.07134/8.23268, grid396/295, ReconcilePlacement
opted in. Shared immutable exact-identity guard corrects the saved node as well as
new bootstrap. IDs/connections/other buildings preserved. Earlier placement claim
is superseded. Coordinates are user-directed reconstruction, not original server
coordinates. Exact native floor/model alignment still needs visual confirmation.

## Tests and limits

Two real88 integration cases use activeq20 or captured legacyq002 at report position:
oldmission completes, newmission tracks, q1starts, hiddenq0_1activation is published,
mission state notifications emitted, save/reload/repeat do not regrant rewards.
Three negative cases reject earlierstage/wrongmap completion. Tower regression
starts at captured old transform and verifies correctedworld/grid/stableID/reload.
Initial targeted12/15 exposed two issues: q0_1 can legitimately complete from its
actual area and should be checked for activation in wire history, not assumed still
Processing; legacyq002 itself still completed on wrong map through its old condition.
Test now checks actual activation and production filters that obsolete condition.
Final targeted15/15 pass. Full/smoke/scenario outcomes in current VALIDATION/handoff.
Actual client newHUD/tower-floor confirmation remains pending. Cross-scene power
transport and complete Research Center scripts are outside this boundary fix.

Final full399/399passed,0warnings/errors; both externalsmokes,3TCPscenarios,
Server/Inspectbuilds,script-audit/index15578/16806/698 anddiffcheck pass.
