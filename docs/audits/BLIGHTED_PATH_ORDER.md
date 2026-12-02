# Blighted Path: mandatory combat before next-map arrival

## Fresh report and user decision, 1 December 2026

Report `episode-20261201-185832-630-d33c1d4408db4f0685abbdcbebb34beb.zip`
retains227inputs65..291 (truncated), serverFC57C24A. Full SHA256, selected
original events and final mission state are in
`blighted-path-source/recording-evidence.json`. The immutable ZIP was not changed.

Event120 completes q20 and activates q40; event222, actual315/body
`ChVtaXNzaW9uX21haV9lMm00X3EjNDASDAoIMDMyODFlMzgQAQ==`, completes q40 and
incorrectly activates q50. Event257 is103/map01_lv006; actual88 at268 completes
q50 and starts old-map q45. Final player is map01_lv006,683.75/67.66559/120.48,
with q45Processing0/3. All50427/50428/50429 remain alive on source map01_lv005.
Fresh read-only live state21:06 confirms the same scene and tracked e2m4.

The user explicitly chooses preserving the mandatory fight and will roll back
their own save: «я могу откатиться на сейв ранее восстанови нормально».
No automatic migration, historical death credit, respawn or live-save rollback
is implemented. Applying the fix alone to the late save retains its unfulfilled
combat requirement. User should restore a save with q40 or earlier, before the
old server activated q50. A save already at q50 cannot prove the three kills.

## Source facts and reviewed reconstruction

Original `mission-entries/source/mission_mai_e2m4.json` and binary `.tail` retain
q45 as a visible actual three-enemy condition, no client actions, and q50 as
CheckPlayerInMap(map01_lv006). Original target actors are map01_lv005 enemies
50427/50428/50429 (owner50023); q45 tracking points toward ma_e2m4_view5.
Original source hashes and selected q45 facts are in `original-fight.json`.
Catalog dictionary has q50 before q45. Dictionary order and suffix45/50 alone
do not recover a server dependency graph.

Reviewed `mission-routes.json` preserves main01/05/10/20/40, then activates45
before50. This local edge is reconstruction from the authored scene conditions,
fresh failing trace and the user's decision, not a claim of full original route
recovery. All seven catalog-owned stages remain; source dictionary is untouched.
The five original hidden aliases currently belong to separate catalog mission
`mission_e2m4`; their definitions/ownership are preserved. Their original linkage
is unresolved and this patch does not claim to restore them or silently reparent
them under the seven-stage route.

The existing target-count fallback requires three distinct actors. Duplicate
notifications cannot count twice. Pre-activation events do not gain retroactive
credit. Original q45's exported threshold/scene parameters remain unresolved;
this patch does not mislabel them as newly source-restored numeric conditions.

## Successor selection at the same boundary

Production regression exposed the next defect: after completing e2m4, legacy
GetNextMissionId used episode dictionary adjacency and selected e2m7. Original
`episode-source/episode_mai_2` contains the same unordered membership arrangement,
so changing index order or sorting names would not prove sequence.

Original managed reference1000 is e2m5's acceptance condition:
CheckPlayerInMap(dc55ee8b,map01_lv006). e2m7's condition1003 instead combines
e2m9 succeed1 OR e2m6 completed, both later-state gates. Exact original bodies
and source hashes are retained in `original-acceptance.json`. e2m5 has the existing
independently verified empty entry q01 then a real q02/10a6ec16 area goal.

The reviewed e2m4 route therefore declares NextMissionId=e2m5. The loader validates
that a reviewed edge targets an existing different mission in the same episode;
GetNextMissionId consults this explicit edge before legacy adjacency. This is
a bounded reviewed edge backed by original destination acceptance, not a global
rewrite of episode order. Other mission sequences remain unchanged.

## Verification and operating boundary

Four regression cases exercise exact recorded315, real87s, repeated target,
no premature map completion, durable45→50, actual103→88, next112/HUD target,
incomplete e2m5 q02, no e2m7, and repeat/reload without duplicate rewards.
Other source/destination-map early/late saves are unchanged by reconciliation.
The old implementation failed both order assertions. After route correction,
the progression test exposed e2m7 selection; the explicit next edge fixes it.

The strict-asset local `late-entry.scenario.json` passes all227 original inputs.
It intentionally asserts that the already-late save remains on the unfinished
combat requirement; it does NOT claim that replay migrates progress or supplies
the three missing kills. Correct rollback-path ordering is independently proven
by the production-handler regression starting before q40 completion.

Server/Inspect builds clean; both external smoke projects and all3 pinned
synthetic scenarios pass. Final501/501 in-repo tests pass (2m14s); results are recorded in VALIDATION.md.
Audit/index regenerated250scripts/91files and15578nodes/16806links/698findings.
No assistant gameplay, Hot Reload, live-save writes or Core/App/client/localization
changes. User restores the earlier save, applies Server Hot Reload, and checks
the actual fight/HUD/next-map behavior. Client confirmation remains pending.
