# Peripheral Park: four invisible enemies — 1 December 2026

## Follow-up: actual deaths did not update the quest

User killed two enemies after the activation correction; HUD stayed0/4. New
report `episode-20261201-105145-715-0c5438ca371042378e2b5af25d802b67.zip`
is truncated (256 retained inputs), but contains BOTH actual87 inputs:
event331/30038 and369/30041. Detailed log times are12:51:28.609 and12:51:38.571.
Server marks both dead and sends32. Owner30003 is nowActive3, yet all four
declared death flags remain false. No client property report arrives. This
confirms the second broken boundary: combat death never produces the property
predicates consumed by q7. The prior tests supplied property packets themselves
and explicitly could not prove that producer; their passing was not proof of
the full kill-to-HUD chain. User's successful fight also confirms that the
previous presentation correction made these targets available for combat.

### Reconstruction boundary

The exported graph30003 is empty. No original server death-property writer was
recovered; the association is inferred from ALL four exact declared scalar bool
names, owned nonrespawnable authored actors and explicit current-quest true-bool
predicates. EnemyDeathPropertyService makes that bounded reconstruction explicit.
It does not claim an original native action or globally translate arbitrary
`*Dead` strings. Admission requires the entire owner declaration/actor set,
empty embedded header/action/getter lists and parameter blackboard, no external
graph, no spatial shapes, no defaultDisabled and an Active owner. Every property
must be `{owned authored id}Dead`, defaultfalse/scalarbool and explicitly tested
true by a currently processing quest in this exact scene. Other shapes remain
unsupported. Current source numeric-name set is this one owner/four actors;
other maps' nonempty death graphs retain their own execution.

On a real87 the common handler first records actual death, then the service
projects current dead state into those declared predicates, saves detached script
state before runtime49/ClientOperatefalse and normal116 quest evaluation. The
same projection runs during ordinary current-scene requirement sync/reconnect,
repairing the two actual persisted deaths without respawn or manual-save edits.
Hide/AOI absence/living objects never count. It only sets true from actual dead
state; it does not clear death, create new properties or change KillSpecificEnemy
event counters/history policy (including e1m7). This is current-state consistency
for the existing bool objective, not a general historical-kill award mechanism.

World/script-save failure prevents predicate/progress publication. An already
persisted true property is re-evaluated as well, covering interruption before
mission save. Repeated sync/death reports do not add credit. The method never
invokes gameplay, changes positions or directly completes a quest.

### Follow-up verification

Sixteen EnemyDeathPropertyTests cover actual87→32→49→116, first/second count,
duplicates, reload/no dead actor respawn, third/fourth kill and pending q7_4
switch, legacy false flags plus actual saved death, interrupted mission save,
living/Hide/wrong quest/Disabled/nonempty graph/wrong ownership/type/name/scene/
loading/respawnable/malformed graph and failed atomic script-save cases.
The two positive paths failed before the producer existed. Negative tests were
refined to call the new service directly so unrelated ordinary quest-sync
activation is not mistaken for its mutation.

New local pinned scenario `peripheral-park-source/death-report.scenario.json`
retains the untouched truncated input ZIP/hash and requires Active3, q7Processing,
root2, two true flags/two false survivor flags plus32/49/116. It passes all256
retained inputs. Exact comparison against the old0/4 recording is intentionally
disabled. Final442/442 tests, both external smokes and three pinned scenarios
pass; Server/Inspect0warnings/errors, audit/index15578/16806/698 regenerated,
diff check clean. Actual updated HUD still needs user Hot Reload
and reconnect; code/tests do not establish rendered UI confirmation.

## Evidence

User screenshot shows floating Lv36 labels and `Troubles at the Peripheral Park`
at 0/4. Fresh nontruncated report
`episode-20261201-102758-145-6ac9f96097d8417c8cad4efa7a6d13cb.zip` contains
166 logical inputs, session `6ac9f96097d8417c8cad4efa7a6d13cb`, engine fingerprint
`40E52B9C7AE85C4E8C9F5D1187C15C789D9E2455651C1F5E4C53814C493AB249`.
Export-time dump is 12:27:58 +02:00, map01_lv005, position
572.60065 / 96.90751 / 526.7557, e2m2/q7 Processing.
Later live endpoint at 12:41 returned no selected session, so it is not new
confirmation of the screenshot state.

Source map01_lv005/sub02 owns enemies 30038/30041/30042/30169 through script30003.
Its graph is empty, has no spatial shapes, and stores four false bool properties
`30038Dead`, `30041Dead`, `30042Dead`, `30169Dead`. The original q7 objective
1874c736 is AND of four CheckLevelScriptPropertyBool leaves referencing that
script/scene. The parent itself has neither a scene nor a script reference.
The report sent the four actors in21, but packed script30003 as Enabled2.

Two read-only native samples (`peripheral-park-source/enemies-A.log` and
`enemies-B.log`) show the same four instanceUIDs, positive HP and component state5.
Nearby working enemies have component state7. This excludes a missing21 packet
as the sole explanation; streamed=true does not mean a started model. The current
client log also repeatedly throws in AbilitySystem.get_inPoiseProtect / UIHeadBar.
That exception is consistent with incomplete initialization, but alone does not
identify a particular actor or prove the whole causal chain.

Previously retained native AllowEntityToStart268FC10/2693630 evidence in
quarry-mechanism-source permits owned entity start only after the owner advances
through its activation lifecycle. Those script runtime states are distinct from
the component-state numbers in the new samples.

## Server defect and correction

MissionManager.GetRequiredActiveScriptIds examined only top-level objectives.
Other dependency collectors already recurse. Thus the active q7 never requested
its owner30003, and neither initial scene preparation nor later requirement sync
activated it. Empty graph/no shapes provides no independent activation path.

The shared collector now walks every SubConditions level, retains each node's
own explicit scene binding, and emits each script once. Existing consumers handle
pre-load packed Active3, quest-transition37/Active and reconnect. This is the
existing quest requirement policy extended to its missing nested references;
there is no enemy/map allowlist, empty-graph auto-start rule or forced model swap.
Original graphs, templates, coordinates, hidden/dead state and quest data remain
unchanged. Script activation does not set any Dead property or complete a kill.

## Verification and limits

Four NestedScriptRequirementTests cover original source ownership, wrong scene,
before/completed stage, multi-depth traversal/deduplication, actual88→25 with
packed Active3 and four21 actors, actual315 q6→q7 with37/Active, runtime reload,
false death flags and subsequent four real-shaped property reports through the
production handler. Only the fourth completes q7; q7_4 still waits for the
original gate switch30202/is_on. The tests submit property messages, not native
combat simulation; they do not prove the client emits those messages on death.

All four failed before the correction (transition fixture additionally needed an
outside-area start so load-time area evaluation did not consume q6 first).
Final426/426 full tests, both external smokes and three pinned scenarios pass.
After adding explicit next-switch assertions, the four focused tests pass again.
Server/Inspect build has zero warnings/errors; script audit/index regenerated
(15578 nodes,16806 links,698 findings).

Offline replay executes all166 report inputs. First intended divergence is event49
(315 q6 completion): one additional37 and owner30003 Enabled2→Active3. The q7
endpoint remains Processing/0, all four death properties false, all four actors
visible in server state and position unchanged. Exact historical equality is
intentionally false: it would retain the defect. Summary and hash-pinned local
scenario are in peripheral-park-source; original ZIP is retained unchanged in
the user's diagnostics directory. The local scenario references that absolute
path and is not a portable synthetic fixture.

User must Hot Reload and reconnect, then check the four models/combat. Actual
rendering and death-property production are pending client confirmation. No
gameplay/Hot Reload/GM command, live-save edit, Core/App change or client DLL
replacement was performed. Standing read-only enemy target request restored.
