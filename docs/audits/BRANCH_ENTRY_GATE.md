# Reciprocal branch setup gates — 2 December 2026

Fresh report6beb15c4,255inputs33..287, ends map01_lv006 at
439.6481/61.044403/515.87634. e2m9 Completed/SucceedId1, e2m7 accepted/tracked,
qef95dc Processing without objectives. e2m6 is not accepted. Fresh live13:18
agrees. Earlier6eb8bb39 instead chose SucceedId0/e2m6. These are two real choices,
not evidence that a completed branch was lost.

Original episode_mai_2 gates choose e2m7 first for SucceedId1, e2m6 first for0;
completion of either permits the other, both permit e2m8. Existing branch routing
is retained. The actual defect is the second branch's actionless first entry,
excluded by generated setup evidence due to its missing hidden linkage.

## General rule, bounded by source evidence

Resolve-EntryMonitors.cjs scans original mission JSON and managed-reference tails.
No branch quest IDs appear in the resolver. Both missions must have actionless,
auto-empty, ungated first visible entries with exactly one hidden successor.
Each must have exactly one ungated hidden auto stage with no actions/reward/fail
condition and one literal CheckMissionState predicate pointing to the other.
Same scene/episode, reciprocal identity, known catalog target/condition ID and
original Objective layout must agree. Unsupported/dynamic predicates, unknown
comparers, ambiguity, source mismatch or actions fail closed. Existing explicit
reviewed e2m2/e2m9 links remain separate. All original setup admission guards stay.

The startup hidden linkage is an explicit REVIEWED RECONSTRUCTION POLICY; the
original server order is unavailable. This is not proof of all plot sequencing.
It applies to both e2m6 and e2m7 today; the same proven shape can be generated for
other content without adding runtime per-quest exceptions. It does not skip
arbitrary empty quests or client waits/dialogs/combat/cinematics.

## Original comparer correction

Original e2m6 monitor566a7613 (ref1059) and e2m7 monitor03a7f75a (ref1063) both
have literal CompareOperator.NotEqual1 and target mission state3. The old catalog
omitted CompareOp, so the previous fix treated these as equality monitors.
This supersedes that statement in OLD_MINES_ENTRY.md and its previous fixture.
Generator parses complete original parameters, including dynamic-source and
suffix checks; source hashes are retained in embedded MissionEntryEvidence.
MonitorCondition carries the exact typed predicate. ResolveMonitorComparer uses
it only for the original linked hidden condition under the catalog/hash/entry/
owner guards. Other CheckMissionState conditions keep their own comparer.
No catalog or original level assets are rewritten.

Consequently the hidden helper may normally finish while the peer is not
Completed; it does not complete either visible branch. A completed peer does
NOT satisfy the original NotEqual predicate. Tests cover both values and orders.
The visible first goals remain real destinations: e2m6/600efc area61/actor10000;
e2m7/b21388 area1/actor60000. The existing requirement path sends their actors.

## Verification and operating boundary

Node tests cover both orders, original comparer, unrelated entries, source actions,
dynamic/unknown/truncated predicates, ambiguous monitors and catalog disagreement.
C# tests cover both destinations, wrong scene, pending real objective, no rewards,
tracking, reload/idempotence and both values of the peer state.
Both real-report scenarios use strict asset matching and original ZIP hashes;
they assert111/116, original area actor/type32, pending destination, preserved
mission states, deaths and positions. The earlier scenario now expects original
NotEqual helper behavior, not the old equality-import defect.

No live saves/Core/App/client/localization edits, no game control/Hot Reload by
assistant. User Hot Reload and movement/reconnect apply the built engine. Actual
rendered marker remains a separate client confirmation.

Final verification:558/558 C# tests (2m44s),4/4 Node tests, both required smoke
projects,3 synthetic scenarios and both strict real-report scenarios PASS.
