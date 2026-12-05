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

## Entrance radio

In the December 5 run, hidden q#0_1 reached `ma_e2m2q0` at 14:30:33, but no
q#0_2 Processing notification followed. The old progression path returned after
completing a hidden quest. The original q#0_1 declares one hidden successor and
the adjacent q#0_2 OnStart 96 runs `PlayRadio(radio_e2m2q1_001)` and ends.
The linkage is a reviewed reconstruction from those source facts. The server
publishes q#0_2 Processing after the existing position check completes q#0_1.
The client starts the radio and the server then closes the presentation stage
through the existing reconciliation path. The wire test checks that order,
retains the main objective and rules out reactivation after reloading.

In the same run the client reported all 20 distinct trunk IDs from
`dlg_e2m2q2`, performed the script 100025 local teleport, then reported all
18 trunk IDs from `dlg_e2m2q3`. The time from the teleport request to that
dialog completion was 3.8 seconds, compared with 88.1 seconds in the earlier
14:11–14:12 run. `CsFinishDialog` carries the dialog and trunk IDs. It has no
playback timing or skip field, so the packets do not establish how those lines
played. The restored entrance radio still requires observation in the game.

The early-save replay at 14:48–14:49 confirms the radio stage was activated by
the updated server (q#0_2 Processing at 14:48:45.069). The reported skip still
occurred. At 14:49:20.482 the server streamed Collins actors 100134 and 100135,
before the client teleport at 14:49:20.563. Both actors stayed streamed until
after the client's `CsFinishDialog(dlg_e2m2q3)` at 14:49:25.170. This preserves
the same transition order as the 14:11 run. The 4.6-second interval reproduces
the short interval from the 14:31 run. The server advanced to q#2_1 only after
the completion packet. This identifies the short client dialogue window but
does not establish the exact content missing from the player's view.

## Main door approach

The player narrowed the skip to the approach to the main door. At 15:42:17.989,
the client reported entering `ma_e2m2q3_seenMainDoor` via objective bf89f3b9.
The server completed q#2_1 through this authored branch, with the alternate
broken-wall value still zero. No 100021 activation or 100158 trigger spawn was
recorded before this transition.

Script 100021 has a 15 m start sphere and a native leader-entry listener on
100158, with the same center and box size as objective area 100049. While
q#2_1 is active and `isDone` is false, that listener plays
`radio_e2m2q4_001` and marks it done. The adjacent 100019 also has an authored
start sphere and listens for interaction with panel 30200 to display its toast.
Both lacked the startup headers required by server proximity activation. The
server now activates these two owners in their existing start spheres. The
native trigger and UI listeners continue to own their presentation.
The packet regression verifies the trigger actor is visible and the two owners
are Active before the objective area is reached, with q#2_1 still Processing.

On the earlier approach at 14:49:37 the server published 100028/isDone=true
101 ms before the client's own property request. Original 100028 tests isDone,
then sets it and calls blocking `PlayCutsceneAction(dlg_e2m2_Timeline_001)`.
The server now defers the flag write at that node and accepts the subsequent
normal client update. The packet regression checks both steps. Saves which
already contain the flag retain it. Neither packet test observes audiovisual
playback in the client.

The 15:55 run confirms 100021 and 100019 were Active before the client reported
entry into the door area, and the client then reported 100021/isDone=true.
Original mission condition ref 1036 is an OR of actual arrival
(`ma_e2m2q3_seenMainDoor`) and the alternate broken-wall state (30203).
Interaction with panel 30200 has its own client graph, 100019, which only
displays `LUA_MISSION_E2M2_DEVICE` (the gate is not responding). The condition
does not use a panel interaction or toast acknowledgment. In the 15:42 run
the panel switched on and back off about one second after q#2_1 had completed.
The quest-state transition can therefore precede the optional panel message.

## Camp population

The live session was at x=440.771, y=86.905, z=347.169 with q#2_3 active.
The five original placements 100138, 100139, 100140, 100144 and 100145 were
within 13 m and reported `default-hidden-awaiting-show`. All five are in
`map01_lv005_lv_data_sub_mission_e2m2.json`, with `defaultHide=true` and no
owning level script. The lifecycle audit found no visibility action or
existing population demand for them. The player confirmed the original camp
had NPCs and requested ambient population that persists outside missions.

The reviewed reconstruction treats 100144 (Kai's environment talk) and
100145 (the neighboring ambient placement) as permanent camp population.
Valdyk, Heidi and Stacy have individual story dialogs and are scoped to
active e2m2 until their original lifetime is established. The original
server's lifetime rule was not recovered. Collins and Borrell use their
separate story and side-mission gates. The rule uses original scene actor IDs,
transforms and the normal AOI stream. The regression checks initial spawn,
mission end and explicit hide. Native appearance and interaction need a
client check.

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
