# Empty visible stage after the chasm

Follow-up: user confirmed e1m5 completed, then e1m6 stopped at its actionless setup entry680ddd. See E1M6_ENTRY.md. Shared reconciliation now also supports that independently source-verified category; local presentation scenario's updated endpoint is5b7f97 with real marker20004 and pending dialog, preserving its original ZIP/hash. Validation below describes the preceding stage of the fix.

2026-11-29, Kyiv 12:52–13:03. User confirmed that the earlier crossing objective advanced, but the next objective was absent. Fresh session127.0.0.1:51703, logical session63c9d8a62fac4d4aac5bec45d4ac44f9, map01_lv002. Live state and latest bundle agree on q#11-1 Processing with no objectives. Do not confuse this with the preceding q#10-2 composite bug.

## Source and native evidence

Original bundle242ab61d9e.ab yields clientActionMap OnStart(actionEnum0) q#11-1→55. Complete chain:

1. ref1008 PlayAudio55→56, au_music_002_cs_tense_ending.
2. ref1019 PlayRadio56→-1, radio_e1m5q11_3.

Quest autoSucceed1, hidden0, objectiveList empty, no required level/area before start. Native PlayAudio.Execute23EDC10 starts audio, writes its local playing ID, returns true at23EDD6D; PlayRadio.Execute2411090 invokes the local radio action and returns true at241111F. There is no dialog, wait or completion callback in this chain, and proto_reference.rs has no radio/quest-start-action-finished RPC. Native observation is specific to this build's base implementation (IFix override remains a general caveat), not an original-server trace.

Important correction to interpreting catalog fields: original questStartTriggerReason3 is a bitmask **NormalStatusChange1 | Login2**, not an enum value meaning “wait for a client completion.” Native ClientStartTriggerType also has OnlyRequirement4. RunQuestStartAction22D0060 tests these bits and optional requirements before running the start chain. Do not infer completion policy from TriggerReason3, QuestType3 or an empty objective list alone.

Permanent original typed JSON/tail retained in source/mission_mai_e1m5.json and .tail; hashes in PRESENTATION_SOURCE.json. Native excerpts and capture1795949739204 contract in PRESENTATION_NATIVE.txt; full runtime captures remain in workspace Client/AliciaDiagnostics. Re-run:

```powershell
node tools/Alicia.Inspect/Inspect-MissionStartActions.cjs docs/audits/investigation-e1m5/source/mission_mai_e1m5.json docs/audits/investigation-e1m5/source/mission_mai_e1m5.tail 'mission_mai_e1m5_q#11-1'
```

This read-only tool follows complete verified PlayAudio/PlayRadio chains, reports IDs/references/resources/source hashes and blocks on unknown actions, missing links or cycles. It does not automatically approve other stages. It is bounded to the verified exporter's small sequential reference-ID layout. Signed next ID is the low32-bit field at offset8; reading the whole padded8bytes produces4294967295 for the original-1 sentinel and falsely reports a missing action.

## Correction and boundaries

The emulator kept every empty nonterminal quest alive unless an explicit dialog completion rule applied. This stage can never satisfy that rule. Added shared ReconcilePresentationStages after normal quest-start/login synchronization and during movement processing for already stuck stages. MissionPresentationStages is an explicit source-backed registry: currently ONLY q#11-1/map01_lv002 has been proven and admitted. It also requires active, visible, autoSucceed, no objectives and no CompletionDialogId. Start notifications still precede completion; no invented audio-finished packet or duration. Unknown chains, hidden radios, dialogs, area/default entries and actual objectives are not blanket-completed. Additional stages require the same full-chain/native inspection before registry admission.

This is a restoration policy based on the authored autoSucceed/empty condition set and nonblocking action semantics; exact original-server timing is not recovered. It does not implement a general action scheduler or declare all empty stages equivalent. It preserves the next ReachDestination condition: q#12 remains incomplete outside ma_e1m5_landbreaker.

Source: MissionPresentationStages.cs, MissionManager.Presentation.cs, GameServer.QuestRequirements.cs; regressions MissionPresentationTests (5 cases: correct successor with incomplete destination/reload/idempotence/wrong scene; dialog, hidden, default and destination exclusions).

## Recordings, expected results and validation

Latest user export before the change: episode-20261129-105237-357-63c9d8a62fac4d4aac5bec45d4ac44f9.zip,12:52:37. Retained234 commands; exact old-engine replay matched. Fresh archive begins after some older commands were evicted; in particular it has no315. Do not add a315-first-response assertion to an episode lacking315.

With the fix, event152 (actual destroy93) advances to q#12 with3abad33c incomplete0. At event225 (actual movement82), the recorded route enters its destination and completes e1m5, accepting mission_mai_e1m6_q#680ddd. Final position later returns near the screenshot; final position alone cannot explain the earlier entry. Initial scenario expecting q#12 as final state was overly restrictive and failed because the actual route legitimately progressed further; assertion corrected from recorded ordered events, not by regenerating the original ZIP. No extra movement, death or quest completion input was synthesized.

Local `%APPDATA%/Alicia/diagnostics/presentation.scenario.json` pins this untouched report's hash and expected e1m6 successor. Earlier jumpcore.scenario.json retains its original ZIP/hash and now expects q#12 incomplete; both pass. Real user ZIP/logs stay under diagnostics, outside synthetic fixtures. Before/after reports: TEMP/AliciaPresentationBefore and AliciaPresentationAfter.

Final262 tests passed, both externalsmokes and three pinned synthetic scenarios passed; both real-report scenarios passed. Server/Inspect builds0 warnings/errors; audit/index regenerated. Core/App unchanged, no closure needed; diagnostic collector retained. No assistant gameplay/Hot Reload, direct live-save edits, GM grants or quest skipping. User still needs Hot Reload/reconnect and actual UI confirmation. New failures in later e1m6 actions must be investigated independently.
