# Rift catalog audit

The 2 December 2026 report `a130c3a8d1c1422bb70232d0cdc800ab` captures an empty-team `CsEnterDungeon` for `dung01_wpbreak01`. The server returned error 4 with `rift combat variant has no unique source match`. The same 245-input recording replays with no handler errors and now returns 301 and enters `map01_dg011`. The recording ends before the corrected client could load that scene. Original ZIP SHA-256 `C624F2FE50AD780DF638A0404DCB4DCF3124A86CDAD60ADECAA35C770C43F7F2`.

| Rift family | Count | Combat owner | Evidence |
| --- | ---: | --- | --- |
| Operator ascension | 4 | dg009 scripts 10000–40000 | Exact roster and levels across level parts |
| Credits | 4 | dg009 scripts 50000–80000 | Exact roster and levels across level parts |
| Embedding | 1 | dg009 script 90000 | Exact roster and levels across level parts |
| Challenges 1 and 2 | 2 | dg009 scripts 100000 and 110000 | Exact static roster and authored temporary spawns |
| Operator EXP, skills and challenge 3 | 9 | dg010 scripts 2–5, 10–13 and 16 | Exact roster and levels |
| Weapon ascension | 4 | dg011 scripts 9–12 | Reviewed roster discrepancy |
| Weapon EXP | 4 | dg011 scripts 4, 6–8 | Reviewed roster discrepancy |
| Puzzles | 3 | dg005, dg004 and dg006 | Explicit reward claim at the authored exit |

The static audit now reads all deployed level parts. The eleven dg009 parts were already tracked and are merged by the runtime loader. The weapon preview and scene each provide one roster per rank. The horn enemy is exclusive to the ascension encounters. The scorpion and cannon are exclusive to weapon EXP. The ascension preview includes an extra `eny_0026_agrange2` and the EXP preview includes an extra `eny_0023_aghornb`. The compatibility rule requires the full known preview for the corresponding Rift ID and an exact unique level-matched owner after removing that one entry. It preserves the data tables. This is a reviewed association from the Alpha export.

The dg011 graphs use `BlackboardSetIntInc` with `_incValue`. The old interpreter read only `_value`, leaving their wave counters at zero. There are 72 instances of this source shape in deployed level graphs. A server integration test loads weapon ascension D1, activates authored script 9, and verifies kills 525 and 526 reveal 656 and 657 at the original threshold. Rift deaths require an eligible, currently streamed enemy and are accepted once.

## Completion and remaining work

The finite combat rule covers 26 variants. Of those, 25 have fixed item bundles. New reward claims use the authored quantities (×1). An existing claim can still display its saved multiplier when retried. The three challenge rows have no fixed reward bundles in the deployed RewardTable. The source for their reward path remains open.

For the three puzzles, the extracted `data_int_dungeon_exit` template (`main/1b37a34405.ab`) exposes `GainDungeonReward` in a radius-two TriggerObserver sphere. A valid claim at the visible authored exit is the reconstructed completion gate. Tests cover early rejection, persistence and the once-only receipt. The player completed dg005 and claimed its reward in the client. For the latest verification by scene, see the [gameplay handoff](../CONTINUE_STORY.md).

Crisis No. 1 (`dung01_challenge02`, dg009/110000) uses six hidden roster slots as temporary enemy presets. Its arena trigger, six waves and exit are implemented on the server. The regression exercises both wave transitions, survivor restoration and the final exit. The player confirmed the first wave in the client. Crisis No. 2 (dg009/100000) has a different temporary-enemy graph and still needs its own implementation. Credits also use authored energy spawning and ignition. See [the current handoff](../CONTINUE_STORY.md#crisis-no-1---arena-load-and-waves) for the remaining Crisis No. 1 effects.

Reproduce the source inventory with `node tools/Alicia.Inspect/Audit-DungeonVariants.cjs assets docs/audits/rift-source/variant-audit.json`. Its `no-unique-exact-match` entries show unadjusted preview discrepancies. The server tests cover both reviewed weapon families and ambiguity rejection.

The original 2 December verification passed 605 tests, including 37 Rift tests, both smoke projects and all three synthetic scenarios. The replay emitted 301 and 24 for event 622, replacing the recorded entry rejection.

## Skill Rift context and camera — 5 December 2026

The 12:07:58 live entry is `dung01_skill01`, dg010/script10. Scripts10–13 share
PrepareSubBlackboard2 → SetFloat3: context `blackboard.ratio=1` is consumed by
the native attack buff in OnAnyEntityStart, alongside `buff_dung_maxpoisesetone`.
These reviewed context and enemy-buff nodes are client combat; server execution
still shows the exact authored first groups and reveals reinforcements on deaths.

Shared intro script15 owns camera/HUD/fade locally and projects gate state on the
server. BlendIntoCameraNoReturn and BlendOutFromCamera are client presentation.
Previously every explicit short wait, including the initial four seconds, ran
immediately. The server hid687, closed all gates and sent PlayCamera=false at
12:07:58.591, before native entity creation at 12:07:59–12:08:00. The reviewed
script15 now schedules its original WaitForSeconds values, including 4, 0.2,
0.5, 1 and 0.25 seconds, without the generic five-second minimum. Other scripts'
short-wait policy is unchanged. Due times are not early; actual delivery follows
the next server timer tick. The native camera keeps its own blend/fade timing.

Terminal SetBool27 no longer publishes PlayCamera=false from the server mirror;
the client owns camera completion and its normal property update. Existing saved
false values suppress replay of the intro and are not reset. SkillRiftGraphTests
check every projected gate/deadline, separate camera branches, hide687, lack of an
early completion flag, and the completed-intro condition. Client confirmation
after Hot Reload remains separate from these source-graph checks.

## Skill Rift final protection — 5 December 2026

At 12:09:31.198, death of993 completed the last group of script10. The original
path opens exit730 before AddBuffsToTargetSelves18 → WaitForSeconds19 (3 seconds)
→ FinishBuffs20. Scripts11–13 use the same protection at33–35. All three nodes
remain client combat, including the full native lifetime of
`buff_common_undeadable`; no server buff or duplicate expiry is fabricated.
Server death counters, exit and pass status remain independent. The old trace
already sent exit update28 and pass/challenge status305/309 despite the warnings.
Tests cover all four source ranks, reject early exit before the final group death,
and verify that the final native protection does not interrupt server completion.

## Operator ascension D1 combat ownership — 5 December 2026

`dung01_charbreak01` uses dg009/script10000. The 12:23:42 death trace warned at
SetFloat33 → AddBuffsToTargetSelves34 → FinishBuffs35. These nodes prepare
`blackboard.ratio=0.2`, apply native `buff_dung_healhp` to the squad and release
the handle. Final AddBuffsToTargetSelves42 → WaitForSeconds43 (3 seconds) →
FinishBuffs44 owns native `buff_common_undeadable`. The reviewed nodes are now
client combat; no server healing, duplicate buff or guessed expiry is added.

SpawnWait/WaitForOneFrame111 precedes local RaiseScriptEvent112/SpawnEnemy.
Previously the server walked through the native frame and immediately created
later waves: wave2 entered view at12:23:42.366 and wave3 at12:23:42.433 while
the first-wave death batch was still being processed. The native wave2 creation
request only arrived at12:23:43.479, wave3 at12:23:49.615. The source counter
mirror is not an authority to replace this native frame and spawn sequence.

Server traversal now defers at111 and acknowledges the native CreateEntity92
requests through the normal31/21 lifecycle. It does not turn a render frame into
an arbitrary timer or raise SpawnEnemy early. Existing source conditions and
native delays remain intact. Authored reinforcement death branches, validated
death persistence, finite-roster completion and normal client completion/exit
requests continue to work; no progress flag or save is forced.

AscensionRiftGraphTests check healing, nonterminal and terminal death branches,
the monster filter and the deferred frame. EntityLifecycleProtocolTests use all
six recorded native group-create bodies in authored group order, run the real
death handlers, reject early wave reveals/pass, require every selected enemy
including reinforcements to die, and check client completion plus exit creation
in an isolated save root. The D2 trace later showed the same early wave reveal
at 13:07:27.479, followed by the native CreateEntity request at 13:07:32.073.
The shared SpawnWait boundary now matches the terminal self-directed SpawnEnemy
chain across all eight operator ascension and Credits ranks. The later
[shared ownership audit](GRAPH_NATIVE_OWNERSHIP.md) replaces per-rank buff/context
lists with structural recognition of reviewed native contracts. New client behavior
after Hot Reload is not yet confirmed.
