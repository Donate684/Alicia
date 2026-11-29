# Entity visibility lifecycle — 2026-11-29

## Current screenshot is an area boundary, not proof of a missing permanent NPC

Fresh session127.0.0.1:62743, map01_lv002,17:02:50: position218.555/30.214/118.657,
e1m6_q#5b7f97 Processing. Marker20004 is int_mission_area/e1m6_1, at
212.36/30.926/119.36,6.27m away. Nearby hidden NPC20008 is Katia,70040 is Zoids.
The user approached the actual marker and confirmed the scene started. At17:15:36
the live state is e1m6_q#dd7bea Processing. No assistant gameplay or GM action.

Original `assets/config/dialog/dlg_e1m6q1.json`, derivedData: actors=[],
privateActors includes npc_2020 at206.77/30.38/121.04 plus Pelica/Endmin/Wolfguard/Chen;
hideActors contains public npc_0034_katia_g01_i001. Original mission action6 is
StartDialogAction; source JSON/tail already preserved in investigation-e1m5/source/.
These facts distinguish private cutscene actors from public scene NPCs. They do
not establish the original server's complete pre/post-dialog visibility condition
for Katia. Do not invent a permanent NPC at the area center, change defaultHide or
show every hidden scene entity. The existing public dialog-participant registry
deliberately excludes private actors; dlg_e1m6q1 absent there is not extraction loss.

Preserved reports (same session, different capture endpoints):

-17:02:43 `episode-20261129-150242-894-c66d2733772d4c68b503eb859b6cec1e.zip`,
 SHA256058B0D9BF77941A34A6282A46057658C51BC6370514D98332B3C56BF86EA40D9.
-17:10:35 after user scene `episode-20261129-151035-319-c66d2733772d4c68b503eb859b6cec1e.zip`,
 SHA2562F4B30FAF9EBA54DFC0839043E9365D530D2B8FE968990D5C567BA8CE3507AED.

## Independently proven common defects and corrections

1. ShowEntityList accepted only a blackboard path. Literal [{logicId:...}] lists
   silently did nothing:15 exported nodes use source0,157 use script inputs1.
   HideEntityList was entirely unsupported:8 literal nodes and1 self_bb list4.
   Shared list resolver now supports these local forms, validates the entire
   literal list before emitting any effect and diagnoses missing/unknown forms.
   Example original dg005/script1/action5 hides507. No manually guessed IDs.
2. ShowEntity used a script's lifetime SpawnedEntityIds as a suppression gate;
   HideEntity never removed the ID. Show→Hide→Show could permanently lose an actor.
   Even clearing that set on the same script would miss a hide by another script.
   Now show intent always reaches the scene manager; visible actors remain
   deduplicated there. Hide removes local spawn bookkeeping.
3. Output and merged outputs held unordered independent show/hide sets. Show→Hide
   in one execution was applied as Hide then Show, making the last Hide ineffective.
   Output methods and manager merge now retain the last visibility decision per ID.
4. HideEntities removed an actor from AOI and revealed IDs, but defaultHide=false
   entities automatically streamed again on the next sweep. Explicit hide is now
   a separate per-scene eligibility override consulted by both InitializeScene and
   UpdatePosition for NPCs, enemies and interactives. A later explicit Show clears
   it; genuine dead entities remain dead. Hidden is not dead and AOI exit is not hide.
5. An out-of-AOI hide produced no Leave packet and therefore did not save state.
   Shared effect application now persists hide eligibility even without a packet.
   Optional WorldSaveState.HiddenEntitiesByScene preserves scene-local negative
   overrides across reconnect/travel, with old saves unchanged when absent. No
   direct edits or speculative migration of historical saves.
6. PrepareSceneForActiveQuests applied startup Show effects but discarded Hide.
   It now applies startup/required-script hides before AOI streaming and removes
   those IDs from the pending show list. Live quest requirements also accept
   hide-only output. Existing quest/scene-load/prologue gates are preserved.

Next reports expose nearbyEntities.visibilityReason: dead, explicitly-hidden,
default-hidden-awaiting-show, streamed, or not-streamed. `streamed` means the server
sent it, not that a physical client actor exists. For the latter inspect native
spawn/transform and private-dialog ownership. Original hidden overrides from an
older server cannot be reconstructed from an old save that never recorded them;
only actual script execution/current source-backed reconciliation can establish them.

## Verification and limits

EntityVisibilityLifecycleTests adds9 cases: ordered/repeated/cross-script shows,
constant/input/self_bb lists, full-list validation with no partial mutation,
an unchanged original authored HideEntityList, default-visible NPC/enemy/interactive
through AOI, independent numeric IDs on another scene, travel/JSON save reload,
explicit re-show/dedup/death, real production out-of-AOI persistence and active
startup hide on scene preparation. Fault-injection restoring the old output ordering,
ignoring hidden eligibility, dropping startup hide and skipping out-of-AOI save
caused6 failures; all9 pass with the corrections. This was a targeted defect
simulation, not a clean historical checkout run.

Full157 tests, both external smokes and3pinned scenarios passed; Server/Inspect
build clean. Native/client/quest data and all existing changes remain intact.
The untouched pre-approach report replays compatibly and exactly (237 inputs),
confirming these common corrections do not change that already-working area gate.
Exact replay is not proof of client rendering or original-server correctness.
Actual post-update client check of the general changes is pending user Hot Reload.
The reported e1m6 area-start itself was confirmed working before these changes.

This is shared visibility machinery, not a complete original NPC lifetime model.
Cross-scene list requests, dynamic/getter lists, visibility callback waits and
general continuations remain explicitly unsupported. DestroyEntity retains its
existing hide mapping; no claim of restored death callbacks or full destruction
semantics. Public/quest-owned staged NPC conditions, dialog-private ownership,
current-scene positive reveals and persistent kill policy still require their own
source evidence. Do not globally activate scripts or auto-complete stages to hide
missing ownership rules. See native readiness/NPC_DIALOG/NATIVE_GUIDANCE evidence
for placement and server notification ordering.
