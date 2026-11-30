# Quarry switch and moving blocks: spatial owner activation — 30 November 2026

Follow-up: the user confirmed model/switch appearance after this fix, then found
continuous toggling on interaction. That separate event-scope/feedback defect and
its correction are documented in QUARRY_SWITCH_FEEDBACK.md. Initial appearance
confirmation does not establish stable interaction or completed platform animation.

Fresh report episode-20261130-143933-867-ab1c3eb6c789400ab64cd089133a729a.zip
ends at map01_lv003 (352.276,118.508,271.301), Lost in the Quarry. User reports
missing switch/platform visuals despite remaining walkable collision; Alpha video
shows the switch and moving stone platforms. Report final owner11 is Enabled2,
not Active3. Interactive580/588 and lifters1549/1551 are all streamed, alive and
defaultHide=false. This rejects an AOI/defaultHide-only explanation. Static world
collision is not evidence that the interactive model has completed initialization.

## Original source and native evidence

Original map01_lv003 script11 owns all four objects. It has a40m StartShape at
(367.1502,118.563553,273.7), no ActiveShape, OnScriptActive but no OnScriptStart.
The report position is inside that authored sphere. OnScriptActive restores
current_floor1551=1/1549=0 at stage0, and1551=0/1549=1 at stage1, also switch is_on.
Property branches set target_floor on both lifters. Component DynamicModel source
references the original large stone-platform postmodels. No source positions,
model paths, heights, hidden flags, quest state or collision assets were changed.

Native CollectInteractiveSpawnData2659200 records belongScriptId and uses
LevelScriptManager.AllowEntityToStart268FC10 to set the not-started flag.
AllowEntityToStart permits runtime states6/7 (or no found owner). Original enum
names6=WaitForPlayerEnterStartArea and7=Started; Enabled is a separate script state2.
The owner must pass its native activation/init sequence before owned entities start.
Thus a valid21 packet/server streamed=true can coexist with an unstarted invisible
interactive. Captured code and metadata are retained in quarry-mechanism-source/.
This identifies a server activation defect consistent with the client symptom;
actual rendered switch/model and animation still require user confirmation.

## Root defects and change

ActivateServerTriggeredScripts deliberately excludes spatial scripts. The spatial
path then required a root OnScriptStart, so Active-only spatial mechanisms had no
server activation path. It now falls back to root OnScriptActive if no root Start
exists, keeping the original spatial test, Disabled/phase/quest/dialog gates and
root validation. A script with OnScriptStart still uses that header and its guards.
Runtime execution retains separate original Active/Start headers; no quest skip,
global force-active or invented source script is added. The source inventory has30
Active-only spatial graphs across exports; classification is not proof all30 are
currently eligible or that every branch of those graphs is implemented.

The same graph exposed unsupported SetTargetPropertyInt. Added only literal local
logicId, one property key and literal integer value. Dynamic value/target/nested
path forms block diagnostically, never substitute0. Existing property publishing
persists actual current_floor/target_floor changes; the original client owns model
movement, timing and switch UI. General callback/wait continuation and chained
property-event scheduling remain partial, not declared restored by this handler.

## Verification

SpatialMechanismTests use the actual source graph and report coordinates: outside
zone rejection, actual activation, both original stage restore branches, reload/
idempotence, quest/Disabled gates, dynamic/nested integer rejection. A production
leader-movement handler test proves37/Active before28/properties, saved owner3,
unchanged mission/position and no24/46 transport. Existing prologue regression
keeps arena/statue gates intact. Source/native/report checksums retained separately.

Server-only change: user Hot Reload, reconnect and move slightly inside the area
to run proximity evaluation. Source switch580 should then initialize with its
platforms; actual rendering/interaction/animation confirmation remains pending.
Do not claim all-map puzzle/decoration restoration or remove collision to hide it.

Final validation:328/328 full tests, both required external smokes and three pinned
scenarios pass. Server/Inspect builds zero warnings/errors. Script audit/index
regenerated; diff check clean. Core source/schema unchanged, GUI closure not
needed. Native standing enemy target restored; actual user client check pending.
