# NPC script-to-wire analysis — 2026-11-29,17:37 Kyiv

Follow-up18:27: user authorized all-map reconstruction; see RECONSTRUCTED_POPULATION.md.
The absence of an original Show path below remains a source fact. Current policy
can now supply explicitly labelled derived eligibility; Katia appears in corrected
replay. Actual client verification remains pending.

The public Katia NPC is still missing. Earlier common Show/Hide corrections did
not supply her missing lifetime rule. This follow-up implements the user's
requested analysis, not another speculative spawn policy.

## Reproduce

```powershell
dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- npc-audit all --output docs/audits/npc-visibility/all
dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- npc-audit map01_lv002 --recording <episode.zip> --output docs/audits/npc-visibility/map01_lv002
```

Outputs: NPC_VISIBILITY.md and npc-visibility.json. JSON retains exact header,
action, condition/getter parameters, branch edge labels, source hashes and runtime
hash. The command reads assets/recordings and writes reports; no live gameplay or
save mutation. Constant targets/lists and initial blackboard lists resolve;
dynamic references remain candidates. Structural searches are bounded64nodes/
32paths with explicit overflow findings. Duplicate action IDs follow runtime
last-definition-wins and are reported. Static reachability is not branch execution.

Recording analysis distinguishes checkpoint-visible NPCs, graph node visits,
resolved visibility-request traces, actual outgoing21/22/32 packets and final
recorded eligibility. A visited node is not an applied effect, and a packet is not
a rendered actor. Missing enter can mean dedup/death/earlier capture boundary.
Private dialog actors have no server NPC-enter requirement.

## Current exported-data results

-154 NPC placements,106 default-hidden;19 have explicit visibility actions,
 8 have explicit Show actions.101 default-hidden NPCs lack an explicit exported
 Show. This is not101 proven defects: dialogue requirements, dynamic targets,
 other producers or original-server-only ownership may govern them.
-7 unresolved actions: prologue scripts20008/20010..20014 node1 have dynamic
 single targets; map1/script20002/node2 uses self_bb.targetList absent from its
 initial blackboard. Do not guess IDs or assume the list is empty at runtime.
-19 duplicate action-ID findings. No overwritten definition in this scan was
 Show/Hide; duplicate IDs alone do not explain Katia.
-Examples: map2 NPC40046 has script40003/OnScriptStart/node1 ShowEntityList;
 map1 NPC10047 has script10013/dialog-exit/StringEqual(dlg_e1m2q11) with conditional
 edges2→3→4→5. Map5 NPC100146 has script100017 start/quest-change routes gated on
 mission_sid_e2m202_q#05/state checks. Full paths are in generated JSON.

## Katia20008: actual first missing boundary

Fresh session53271 at17:21:10, map01_lv002,210.412/30.123/120.393, current
e1m6_q#dd7bea. NPC20008 is3.71m away: not dead, not explicitly hidden, not revealed,
not streamed; eligibility default-hidden-awaiting-show. Log0NPC agrees with the
recording. User confirms Katia appears in the cutscene and is absent outside it.

dlg_e1m6q1 has actors=[], hideActors public Katia, privateActors npc_2020 plus
squad replacements. Cutscene creation works. Loaded LevelScripts contain no
explicit Show/Hide target20008, and the public participant registry has no demand
for this private-replacement dialog. Current collect-supplies stage tracks
boxes20037..20040, not Katia. This is not an observed AOI leave/death/model failure.

Original pre/post-dialog public-NPC lifetime ownership is not yet found. Supporting
Show/Hide cannot trigger an absent source action. Do not globally reveal NPCs,
infer permanent existence from hideActors, or claim the missing NPC fixed. Search
original mission/population ownership next; any reconstruction must be explicitly
scoped and labelled as such.

Original post-update report: episode-20261129-152059-760-0daf841d634b4021884e2ef0fcd0562f.zip,
84 inputs, SHA256 A33EEC99247681F9D06811B07C2F6719FA7A6C694B5DF01EEB54C9F0C72D3084.
It has zero NPC enter/leave observations. This is a new session, not c66d2733's
older scene-entry window. Generated map2 report preserves that session identity.

## New live evidence

After user Hot Reload, debug/Copy Bug Report contains bounded256-entry
npcVisibilityDecisions: scene/ID, requested visibility, exact final per-ID
script/header/node origin (or named quest source), outcome and eligibility.
Outcomes distinguish enter-prepared, already-streamed-no-duplicate,
suppressed-dead, not-materialized, leave-prepared, hidden-without-leave.
Initial scene stream is separate. No executed request means no fabricated entry.

visibility-request graph trace is emitted only after successful target resolution.
Origin follows the final Show/Hide decision through merges. This diagnostic journal
does not enter persisted gameplay state/hash and creates no spawn/hide packets.
Prepared packets still require independent outgoing-frame evidence. Historical
recordings cannot recover decisions that were never recorded.

Validation:160tests, both external smokes,3pinned scenarios pass; Server/Inspect
build0warnings/errors.3new NpcVisibilityAuditTests cover structural conditions,
client boundary, unknown target, visited-versus-wire distinction, malformed frames,
Katia classification and bounded journal/dead/dedup. Existing lifecycle regression
also checks per-ID origin. All prior work/saves/reports/diagnostic loader retained.
