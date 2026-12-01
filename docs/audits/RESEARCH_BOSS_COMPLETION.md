# Research Center boss → Blitzing down the Blighted Path

## Fresh evidence, 1 December 2026

Working tree started clean at f6d7f97 (`Core Refactoring`). The fix uses the
current mission orchestration; no Core/App/client modification is required.
The user's image supplies the expected next HUD, not a current game snapshot.

Fresh immutable report:
`episode-20261201-153205-356-285f2b48da794dc8954f160c84cf759a.zip`, SHA256
`1F02BD2FB37D72E30C1501161507F5F6683228C48AFA0B89C77073B64055F657`.
Session285f2b48, server3D27B0CD, truncated233inputs801..1033. Actual event995
at15:31:48.941UTC carries87/UpSeq661/body`CNm6Ag==`: enemy40281. Output111
completes `mission_mai_e2m3_q25` then starts q26; the final state still has
q26Processing with no objectives. Boss credit is already correct. A fresh
read-only `/debug/state` confirms this same scene/current stage; selected safe
fields are retained in `research-boss-source/live-state.json`.

`research-boss-source/recording-evidence.json` preserves the original kill input,
output frames, graph/state deltas, identity and hash. It is a selected excerpt,
not a new recording or a regenerated expected trace. No auth/log tails copied.

## Original facts versus reconstructed boundary

Retained original source is `mission-entries/source/mission_mai_e2m3.json` plus
its binary managed-reference `.tail`. Read it with:

```powershell
node tools/Alicia.Inspect/Inspect-MissionStartActions.cjs docs/audits/mission-entries/source/mission_mai_e2m3.json docs/audits/mission-entries/source/mission_mai_e2m3.tail mission_mai_e2m3_q26
```

The complete result is saved in `research-boss-source/original-radio-chain.json`.
Original q26 is visible/autoSucceed, trigger1, no objectives/reward/area/map
gate. Its ONLY client port is OnStart40 → ref1011 `PlayRadio(radio_e2m3q25)` →-1.
There is no dialog, wait, branch, continuation or client completion RPC. The
native PlayRadio Execute2411090 nonblocking contract was already established
for the e1m5 presentation-stage correction. This does not wait for audio duration.

Original q25 has the actual40281 kill condition; NextMissions links e2m4.
The user's expected Alpha HUD is Blitzing down the Blighted Path / Keep going
down the road, matching the next mission's real q#01 area goal415a1216.
The catalog appends q13/15/16/18/17 after q26; its dictionary order is not proof
of a return to these earlier areas after the boss. Ending at q26 is an explicit
reviewed reconstruction from these source facts and the user's observation,
not a claim that the whole original server mission route was recovered.

## Implementation and persistence

Extend the existing catalog-SHA-bound `mission-arrival-evidence.json` with the
reviewed radio terminal, predecessor, source hashes and exact appended set.
Loader validates the original catalog shape, scene/next mission, kill predecessor,
empty terminal restrictions and complete legacy successor set. Unknown stages
and arbitrary empty quests are not admitted. Existing talk/arrival rules remain.

`ReconcileTerminalQuests` completes the reviewed radio only when it is the sole
visible Processing stage of that mission on its original map. Actual kill
processing still sends q25Completed → q26Processing (original radio start) →
q26Completed, missionCompleted, next missionProcessing and its real area goal.
Existing reward/save/track orchestration is reused; there is no transport action.

An already saved exact q26 finishes through normal scene-load reconciliation,
after normal client sync, without replaying the boss event or publishing a fresh
q25/q26Processing. Other early, appended, wrong-map or ambiguous parallel stages
do not recover. No historical kill credit, respawn, fabricated dialogue, GM
completion, live-save migration or user-progress rollback is performed.

## Validation and remaining client step

Both positive production-handler tests failed before the fix. Eight focused
cases cover real87 and existing-q26 scene load,111 ordering,112/116 next HUD,
incomplete next area, no24/46 or movement, mission reward once across reload and
repeat, wrong enemy/earlier/appended/wrong-map/parallel rejection.

The local hash-pinned `research-boss-source/boss-transition.scenario.json` passes
all233 retained real inputs with strict asset matching. It asserts old mission3,
next mission2/tracked, exact next incomplete objective plus the untouched side
quest, unchanged counted kills and final player coordinates, with111/112/116/101.
The old stuck output intentionally differs; the original ZIP/hash is unchanged.

Final497/497 tests, both required external smokes and all3 pinned synthetic
scenarios pass; Server/Inspect builds have0warnings/errors. Full commands and
results are recorded in VALIDATION.md. Script audit/index
regenerated:250scripts/91files;15578nodes/16806links/698findings. These counts
are static diagnostics, not proof of every gameplay branch.

User applies Server Hot Reload and reconnects to trigger ordinary sync of the
already-stalled q26. Actual client HUD/radio behavior remains to be confirmed.
The assistant did not launch gameplay, press Hot Reload, touch live saves or
change localization. This is a mission terminal fix, not a general executor reset.
