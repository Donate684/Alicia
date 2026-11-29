# Five kills without a marker: late activation and threshold extraction

## Latest: user-authorized route reconstruction

The earlier exact-only boundary below is historical. User subsequently reported
that the five-kill objective never appears in Kyostin's alpha walkthrough and
explicitly requested restoring it logically. They confirmed the post-boss order
and asked to retain hidden content. Original source graph remains unavailable;
do not relabel this reviewed reconstruction as an exact original sequence.

Embedded `src/Alicia.Server/Data/mission-routes.json` now separates the main route
from content branches without rewriting the source catalog or sorting IDs:

`q0 -> q1 -> q2 -> q3 -> q4 -> q5 -> q6 -> q7 -> q8 -> q10 -> q11 -> e1m8`.

q2 uses five actual authored camp placements482,959,960,964,965, before the boss,
and still requires real deaths after activation. Recovered count5/scene/comparer
and original muteTrack are retained. Walking ahead, wrong kills, dialog exit
before activation and generic empty-stage reconciliation cannot bypass it.

All14 original quest definitions are retained and classified, including3branches:

- q0 completion starts the actionless q#70ce10 observer alongside q1. Its original
  OR condition waits for the opening dialogue or unlock area; it has no client
  action ports/HUD description. This server-evaluated Processing observer is not
  sent as a blank competing HUD quest; actual completion is notified normally.
- q1 completion starts hiddenq2_1 alongside the main camp fight. Actual authored
  `1027.is_enabled=true` is required; no property is fabricated.
- That branch's actual completion starts hiddenq2_2. Original native action graph
  keeps WaitForSeconds1 -> PlayRadio(radio_e1m7q2). The server does not skip its
  wait or auto-complete the empty stage. Branch placement is reconstruction.

Main completion requires q11's actual dlg_e1m7q9. Side branch completion never
advances/completes the main route; real completed branch state3 persists through
the existing save format and cannot be inferred from main/other branch position.
At mission end normal mission cleanup retires its remaining branches. This is
not proof of restored original branch timing or actual client audio playback.

The route loader is shared, catalog-SHA-bound, rejects unknown/duplicate/omitted
quests, hidden main stages, conflicting terminals, ambiguous ownership and branch
cycles. All quests must be accounted for. Main start/next/passed-state use the
reviewed path; definitions/conditions/actions remain unchanged. Other missions
retain legacy progression until a route is reviewed; this does not fix all56
inventory disagreements or recover the original global graph.

Next mission e1m8 has a real actionless empty first stage with trigger1. The
existing original-source entry mechanism now also admits1 alongside4, under the
same all-port/no-global-header/no-objective/no-reward/no-failure/no-hidden-group/
no-start-requirement guards and an exact trigger match. Source scan139missions
now verifies5entries (previous3 plus e1m8 and the factory entry on map1). This
exposes original signal objective59087d30/marker40041 without completing it;
arbitrary empty/dialog/wait stages are not retired.

New MissionRouteTests exercises the entire route using actual authored IDs and
ordinary condition events, all five live camp targets, no past-kill credit,
survivors before chest, actual exit, next signal marker, reward once, independent
hidden condition/radio activation, save reload, no blank observer HUD and invalid
route rejection. Earlier tests expecting the faulty dictionary successors were
changed explicitly to the reviewed route, not used as proof of original behavior.
User observations/frame hash are in mission-sequence/e1m7-observations.json;
Audit-MissionSequence now shows reviewed routes separately from original lists.

Final209tests pass, Inspect0warnings/errors, both external smokes and3pinned
scenarios pass. Original229-input boss report175455/hash63C3408C... is unchanged.
Replay first differs at event1814/actualCsFinishDialog:131first, q7 -> q8 remains
incomplete, marker30031/type32visible,0handlererrors. Isolated reviewed-boss-route
scenario pins the original ZIP/hash and desired state and passes. Exact old
behavior deliberately differs; no failing recording was replaced/rebaselined.
Full-route tests are ordinary condition-event integration, not an original-server
capture or actual user client confirmation. Audit/index regenerated/LF normalized.

No live save migration, historical credit or respawn. The old late-q2 save remains
late and cannot be fixed merely by loading this build. User owns rollback to
before mission acceptance/opening camp, game operation and Hot Reload. Native
collector/Core/App/localization untouched; actual client sequence/audio pending.

2026-11-29, Kyiv20:13. Fresh session4a5371be57e044708cbe75872f8e8bb8,
map01_lv002, position254.482/41.735/337.118. Activee1m7_q2/f62f118a,
HUD0/5. User has progressed through boss/dialog/clue. Original report retained:
episode-20261129-181242-482-4a5371be57e044708cbe75872f8e8bb8.zip,
SHA2567BD54DEA6C58493F5F436A455D1489D282BDF97C59CBD037B6DD204BB812AA11.

## Proven facts / no invented marker

Original objective1020 has no TrackingInfo entries. Restore-MissionTracking over
139missions/1135quests/924objectives reports0changes, so this is not omitted
tracking export. Native Objective fields: multiple,condition,description,
muteTrack,mapSubCondition,trackingInfoList. Serialized flag immediately after
description istrue for this objective: muteTrack. Catalog misnames this flag
IsUseCurrentScope. Do NOT interpret it as permission to count past kills.

KillSpecificEnemy1033 original literal parameters: candidateIDs
959,960,961,962,963,964,965,482; map01_lv002; comparer3GreaterEqual;
progressToCompare5. Metadata fields _enemyIds/_mapId/_comparer/_progressToCompare
and original CompareOperator enum captured read-only. OriginalObjective and
condition source already retained mission-entries/source/mission_mai_e1m7.

Actual map has authored5placements482,959,960,964,965 in the earlier camp near
125–138/37/244–249. Three959/960/965 already dead in the report;482/964 remain.
961/962/963 in the candidate list are absent from loaded map placements.
No respawn has been issued and no historical death credit invented.

Runtime expected8 because RequiredConditionCount used candidate-list length;
catalog TargetInt0/SceneIdempty came from an incomplete condition export.
That threshold bug is distinct from absent tracking and late quest activation.

## Corrected common extraction / runtime

Restore-KillConditions.cjs reads original literal condition parameters with exact
serialized list/string/int Param source/path/ref checks, matches catalog targets,
admits known positive >= thresholds with concrete scene, records source hashes
and unresolved cases.139sources yield13verified condition entries/24unsupported
reference findings; these counts are not verified gameplay scenarios.

```powershell
node tools/Alicia.Inspect/Restore-KillConditions.cjs docs/audits/mission-entries/source assets/config/missions_catalog.json src/Alicia.Server/Data/kill-condition-evidence.json
```

Deterministic generated data embedded in Server, catalogSHA-bound; overlayonly
matching KillSpecificEnemy definitions/target lists, leaves originalassetJSON
unchanged. Restores count/comparer/scene. Both runtime completion threshold and
objective-target helper prefer explicitpositiveTargetInt, fallbackcandidatecount
only when original thresholdunknown. No currentdead-state reconciliation added.
Only >= comparisons admitted by this extractor; othercomparers/dynamicparameters
remain findings. Current5-of8 fixed, boss1-of1/othermap3-of3 retained.

205tests pass;2new KillConditionCountTests verify exactscene/5of8/duplicates/
unrelatedkills/nohistoricalcredit/boss/othermap. Server/Inspect0warnings/errors,
bothsmokes/3pinnedscenarios pass. Audit/index regenerated. Core/App/clientDLL
unchanged; collector targets restored. No gameplay/HotReload/saveedit/GMaction.

## Unresolved ordering / current save is not repaired

TryAdvanceToNextQuest still uses exported dictionary order as linear progression.
e1m7 order is q0,q1,q3,q4,q5,q6,q7,q10,q11,(hiddenq2_1,q2_2),q2,q8,hashentry.
Owner lookup previously ignored non_q# definitions; fixing it exposed this old
progression assumption. Naming q2 alone does not prove the intended dependency
graph. Do not silently sort all quest names or reuse hash IDs as ordinals.
The previous task explicitly recorded this limit but integration tests did not
validate a full original quest chain; acknowledge that gap, not claim correctness.

Late activation means these3 actual kills were not counted by the currentstage.
Only2 surviving authored targets remain; thresholdfix alone cannot get0/5→5/5.
Do not tell the user merely to kill those2, reload expecting a marker, repeat the
boss, grant kills, or respawn alltargets. Original lifetime/dependency ordering
has not been recovered. Current source cannot justify historical credit from
the misleading IsUseCurrentScope flag. General historicaldead reconciliation
would be a separately reviewed reconstruction, not the original rule.

Status: threshold fixed/tested; original no-marker explained; current late-stage
progression remains unresolved. New serverbuild exists but user has not been
asked to reload it as a complete solution. Preserve oldreports/saves/priorwork.

## User decision and wider inventory

User explicitly rejected historical-death credit and chose exact order recovery;
they will roll back their own save. No credit/reconstruction policy enabled.
Read-only Audit-MissionSequence.cjs now inventories28originalepisodes,
164catalogmissions/139originalmissions and1143questplacements, with56storage-vs-
originalmembershipindex order disagreements. See mission-sequence output.
Original Index is source-backed membership; its key ordering alone does not
prove the original server's transition graph. QuestInfo metadata has no successor
or predecessor fields. Native SucceedQuest22D0F90 deactivates completed conditions
and does not choose the next stage. Exact sequencing remains unestablished;
the existence of two different ordered lists is not sufficient to declare one
the original gameplay sequence. No guessed sorting or live progress repair.
