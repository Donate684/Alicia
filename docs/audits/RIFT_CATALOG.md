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

The finite combat rule covers 26 variants. Of those, 25 have fixed item bundles. Weapon ascension D1 uses the existing ×10 policy and grants 210 of each of its two materials after completion. The three challenge rows have no fixed reward bundles in the deployed RewardTable. The source for their reward path remains open.

For the three puzzles, the extracted `data_int_dungeon_exit` template (`main/1b37a34405.ab`) exposes `GainDungeonReward` in a radius-two TriggerObserver sphere. A valid claim at the visible authored exit is the reconstructed completion gate for the three enemy-free puzzle maps. The test rejects an early claim outside that sphere, verifies persistence and the once-only reward receipt, and checks that arriving alone does not set completion. These tests exercise the server claim, while the native interaction prompt and physical puzzles still need a client pass.

Crisis No. 1 (`dung01_challenge02`, dg009/110000) uses six hidden roster slots as temporary enemy presets. Its arena trigger, six waves and exit are implemented on the server. The regression exercises both wave transitions, survivor restoration and the final exit. The player confirmed the first wave in the client. Crisis No. 2 (dg009/100000) has a different temporary-enemy graph and still needs its own implementation. Credits also use authored energy spawning and ignition. See [the current handoff](../CONTINUE_STORY.md#crisis-no-1--загрузка-арены-и-запуск-волн) for the remaining Crisis No. 1 effects.

Reproduce the source inventory with `node tools/Alicia.Inspect/Audit-DungeonVariants.cjs assets docs/audits/rift-source/variant-audit.json`. Its `no-unique-exact-match` entries show unadjusted preview discrepancies. The server tests cover both reviewed weapon families and ambiguity rejection.

Verification: 605 tests passed, including 37 Rift tests. The two smoke projects and all three synthetic scenarios passed. The fresh replay emits 301 and 24 for event 622, in place of the recorded entry rejection.
