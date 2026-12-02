# Live Anchor core30462: reviewed owner startup

## Fresh failure and boundaries, 1 December 2026

User reached e2m5/q14, Attack and destroy the Ankhor core, and reports no model.
Fresh read-only21:44 state: map01_lv006,495.34418/53.66629/420.5385. Report
`episode-20261201-194311-301-85c615120d9e4b44a08eb0caae6e2738.zip` has SHA256
`87D79E83B62AEB94E6E7C0B9B9F52CD97954948DE9CB6EC1469C81E77883BD18`;
226inputs961..1186, truncated, server83B886A0,701assets. Selected safe state,
actor and source hashes are in `anchor-core-source/report-evidence.json`.

Actual objective1c33252a requires destruction of interactive30462. It is the
original int_attacked_WaveCore at494.4/53.096/425.76, is_onTrue, not dead, not
explicitly hidden and already present in server Visible. Its owner30001 remains
Enabled2. A server stream record is not proof of a created client model. Earlier
native AllowEntityToStart/owned actor contracts make missing owner readiness a
plausible blocker; this correction still requires client model confirmation.

## Source startup and the dangerous alternate branch

Original source: map01_lv006_lv_data_sub03.json (hash272B9832), owner graph SHA256
6362FDDF09ADE98C22E2DC4A71FCE153EC8BBCB097FB9C43B2243FBFB0557CD9.
The full unchanged owner is retained in `original-owner.json`. It has no spatial
Start/ActiveShapes, so ordinary spatial activation supplies no startup producer.
Original questq14 has no client action port; hiddenq0901 instead raises a level
event, not an explicit30001 activation. No complete original server dependency
graph is claimed recovered.

OnScriptStart3→IfElse4(GetEntityExist30462). Existing core goes to5:
Used=NOT GetTargetPropertyBool(core.is_on), then7 branches onUsed. When the actual
live core is_onTrue, UsedFalse selects14/15 (playEffects/NotUsed_1). Missing/off
core selects the Used branch, which clears/hides the core and can play the
post-core cutscene/teleport. Blind startup without real target data is unsafe.

Existing ActivateScriptsWithRuntime did not pass getEntityBool. The getter's
legacy missing-provider fallback is false, so merely adding the owner to generic
quest requirements would select the wrong UsedTrue branch even for the live core.
This patch adds an optional provider to that API and passes it to the original
Start/Active executor calls. Other callers retain their old behavior; a global
getter-fallback or all-owner activation policy is outside this fix.

## Reviewed reconstruction and guards

Standalone QuestActorStartupService contains one explicitly reviewed, graph-hash
pinned entry: current map/quest/objective/actor/template/owner. Startup requires
the real matching CheckInteractiveDestroyed target, ownerEnabled and normally
eligible, no spatial shapes, unchanged exact owner graph, actual visible/alive
core and actual is_onTrue. An already Used, Active or Disabled owner is not reset.
Changed graph, other stages, hidden/dead/off actors fail closed.

Only this checked unused startup branch is admitted. The actual live bool provider
and entity-existence context are supplied, then existing original execution and
normal37/effect/save orchestration runs. This is a bounded reconstructed missing
startup producer, not a claim that activating every current quest's owner is
source-proven. No replacement template, invented coordinates, fake is_on/Used,
quest completion, target respawn, global wave reset or DLL patch is applied.

The service runs during ordinary area/quest synchronization after actual target
streaming. It can initialize an already stuck q14 on real movement/reconnect.
Only an Enabled owner is admitted, so normal repeated movement does not replay
startup. Original Used/TimeLineFinished stayFalse; current quest remains pending
until actual core destruction. Existing script persistence/error semantics are
reused; this patch does not introduce a new multi-file transaction guarantee.

## Verification and remaining client step

Eight AnchorCoreStartupTests cover real movement at the captured point,37Active,
live visible core, UsedFalse/TimeLineFinishedFalse, no24/46/111/131, unchanged
Missions, script save and no repeat37. Negative cases: earlier stage, dead,
off, hidden, Disabled, Used, changed-source graph. These verify server readiness
and prevent the alternate cutscene branch; they do not render the client model.

Hash-pinned strict-asset `anchor-core-source/core-startup.scenario.json` reuses
all226 real inputs, with desired Active3 state, both flagsFalse, unchanged whole
Missions, hidden/dead history and final coordinates. Original ZIP/hash unchanged;
old Enabled state is intentionally not required. Final524/524 tests, both external smoke projects and all3 pinned synthetic
scenarios pass; Server/Inspect builds0warnings/errors. Audit250/92 and index
15599/16806/698 regenerated. Full results are in VALIDATION.
Remaining unsupported effects/wave callbacks/longer encounter semantics and
actual native visual/collider behavior are not certified by this correction.

User applies Server Hot Reload and reconnects or moves near the core. Confirm the
actual model and ability to hit it; if still absent, use a fresh bounded client
actor/owner initialization capture rather than assuming another streamed flag
proves visibility. No assistant game launch, Hot Reload, GM progress, live-save,
Core/App/client/localization changes.


## User completion and current diagnostic loader

On1December2026 the user first confirmed the pre-destruction wave with damage
and checkpoint return, then explicitly closed the task: all works, consider it
completed, keep debug build. Treat current native encounter behavior as user
confirmed; no duplicate server explosion/cutscene replay was added. No separate
new final-death ZIP was provided; this is not all-map/whole-graph certification.

The old diagnostic loader had been replaced by the current Alicia.ClientPatch
normal build, which lacked the passive collector. The game was actually running;
Win32_Process confirmed it after the initial process-name lookup missed it.
The unchanged collector was integrated into the current patch,7Rusttests and
release passed. User explicitly closed the game; guarded deployment backed up
normal3F3DD9AD and installedE49DBA4A, identical to current dist/release. Fresh
capture now sees the loaded scene and native action code. Full hashes and
rollback manifest: anchor-core-source/clientpatch-diagnostics.json. User requests
keeping this debug DLL; do not automatically remove it or replay working effects.
