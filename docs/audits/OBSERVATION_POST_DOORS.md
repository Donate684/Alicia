# Upper console30471 → observation-post exit doors

## Fresh failure, 1 December 2026

User reports shut exit doors after the upper console, while HUD says Go downstairs
and leave the observation post. Fresh live22:05 confirms map01_lv006/e2m5/q18,
483.06497/53.847042/437.10083. Nearest actor30472 is int_edoor_lbcamp_v3,2.6m away.
This is a later failure; the user-confirmed core/wave scene remains unchanged.

Immutable report `episode-20261201-200459-799-2740b32c2e4d47609f824cd8ceeb3762.zip`
retains228inputs385..612, truncated,701assets/server27BD4862. Exact ZIP SHA,
selected real event421 and source/controller state are retained under
`observation-door-source/report-evidence.json`; original controller is retained
as `original-controller.json`. No recording or historical failure was regenerated.

Actual event421 is94/30471/is_onTrue, body
`CgttYXAwMV9sdjAwNhCH7gEaEAoFaXNfb24SBwgBEAEaAQE=`. It satisfies the original
q17 CheckInteractiveBool(d9aa60b9,30471,is_onTrue) and starts q18. ConsoleTrue
persists, but door30472 has no is_opened override. Controller30007 staysEnabled2,
doorOpenedFalse. The actual button press is recorded; this is not missing input.

## Source and reconstruction boundary

Original map01_lv006_lv_data_sub03 controller30007 is pinned by embedded graph
SHA256EFFB1EC73FB44832F486EBF6B09CFB80E2F117E90FF33D9FFDA79FA0C22C9A8A.
Its LevelEvent.OnCustomEvent(OpenDoor_Event) sets self_bb.doorOpenedTrue, then
plays a camera/HUD sequence that opens30542,30463,30472 and makes30620 collectable.
It also has a pure resume branch:
OnScriptStart35→IfElse36(doorOpened)→37/38/39/40, which sets exactly those same
four bool properties without camera, waits, teleports or other gameplay actions.

The typed exported console has only option_general/lang_int_lv006_opendoor_option;
the actual template-to-OpenDoor_Event producer was not recovered as an explicit
exported reference in this task. The binding from this exact real console press
to this exact controller is a reviewed reconstruction based on the q17 objective,
user observation and unique authored exit-door controller. Do not claim a restored
general level-event broadcast system or fabricate the original camera event.

## Bounded recovery

ConsoleDoorStateService requires the original scene, accepted e2m5, actual live
console30471/int_console_union_spl with saved is_onTrue, the exact q17 condition,
controllerEnabled and the exact source graph hash. Active camera or Disabled
controllers, unknown source and unpressed buttons are excluded. The source resume
chain is read from cached graph37..40. Target IDs/templates are independently
validated:30472/int_edoor_lbcamp_v3,30542/int_edoor_experbase_v2,
30463/int_door_interactive_door,30620/int_trigger_narrative_uber. A dead/collected
narrative actor is not revived; unrelated doors are not changed.

The service stages doorOpenedTrue and the literal original resume properties in
detached world/scripts saves. Existing TrySaveBatch persists both before runtime
mutation or49/28 notifications; ordinary I/O failure leaves the opening unapplied
and valid retry works. No claim of crash-atomic multi-file transactions is made.
ClientOperateFalse updates let native door property consumers animate the doors.
No source script header/camera/event is replayed, no owner activation or forced
quest completion/transport occurs. Actual q18 exit area remains pending.

Ordinary area/quest sync covers the real94 progression and already-saved press
on movement/reconnect. Once original bool states agree, repeat sync does nothing.
This restores the durable state after a missed controller event, not the original
camera show. The native core/waves and diagnostic patch are unchanged.

## Verification and client step

Eight ObservationPostDoorTests cover actual recorded94, correlated28 first,
three door deltas and narrative flag, saved controller+world, pending q18,
no24/46/131, no controller activation/camera replay, idempotence and saved-press
recovery. Unpressed/changed-source/Disabled/Active-camera states reject. World
and level_scripts stage failures leave runtime opening unapplied; retry succeeds.

Hash-pinned local `observation-door-source/doors.scenario.json` reuses all228
original inputs with strict asset matching. Desired endpoint asserts three
is_openedTrue, narrative is_collectableTrue, doorOpenedTrue, unchanged full
Missions, death history and final position, plus28/49. Final532/532 tests (2m33s), both external smokes,3pinned synthetic scenarios
and this real228-input strict-asset scenario pass. Server/Inspect0warnings/errors;
audit250/92 and index15599/16806/698 regenerated. Results are in VALIDATION.md. Old ZIP and failure trace remain intact.

User applies Server Hot Reload, then moves at the closed door or reconnects.
The saved real console press is sufficient; no rollback or repeated console
interaction is required. Actual client animation/collision still needs user
confirmation. Assistant did not launch/operate gameplay, edit live saves or
change Core/App/client/localization; installed debug DLL remains by user request.
