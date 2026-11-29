# Boss aftermath: terminal dialog without an objective — 2026-11-29

Fresh session0a708c18121f430aa10cdc20f2b782fd, map01_lv002,
mission_mai_e1m7_q7 Processing/0objectives. Boss975 kill recorded19:54:20 Kyiv;
dlg_e1m7q7 finished19:54:31, yet q7 remained Processing. This is not a missing
kill or permission to skip the boss. The final dialog event lacked a quest link.

User report19:54:55 retained before update:
episode-20261129-175455-007-0a708c18121f430aa10cdc20f2b782fd.zip,
SHA25663C3408C5F04BF173697A339E29FCAD13568877EA90E8DA21D55BAAA70159A5D.
229 retained inputs, including actual CsFinishDialog. Old world/save state has
no objective or CompletionDialogId for q7. Do not confuse this with actionlessq0.

Original source mission_mai_e1m7 JSON/tail already retained in mission-entries/source,
bundle main/ddde0e4d2d.ab. OnStart port0→action17/ref1003 StartDialogAction,
literal dlg_e1m7q7, next=-1. No other port or continuation owns this empty stage.
The client did run and finish it. Next original catalog stageq10 requires
1056.is_collected=true, with condition5752813a. It must remain incomplete.

## General restoration mechanism

Restore-MissionDialogCompletions.cjs scans all139 retained original missions.
It admits only auto/visible/zero-objective stages with exactly one client port:
OnStart→one literal terminal StartDialogAction. Dynamic IDs, waits, branches,
additional ports and continuations are excluded. Current scan yields one new
verified mapping(q7), not an assertion that all dialogs are restored. Existing
catalog CompletionDialogId remains supported and takes priority. Unknown cases
must not be guessed or declared complete merely because their objective list is empty.

```powershell
node tools/Alicia.Inspect/Restore-MissionDialogCompletions.cjs docs/audits/mission-entries/source assets/config/missions_catalog.json src/Alicia.Server/Data/mission-dialog-evidence.json docs/audits/mission-entries/mission-dialog-audit.json
```

Reader reuses the original managed-reference action parser. Typed layout for this
build: base16, serialized bool parameter12, string parameter source at28,
length-prefixed dialog literal at32. The first implementation incorrectly treated
32 as source and yielded0entries; correcting against actual per-offset body
integers recovered the literal. Source hash/name/action/type/terminal are retained.

Generated evidence is embedded in Server and bound to catalogSHA, preserving
original asset hashes and untouched fixture ZIPs. MissionDialogEvidence fails
closed on missing/stale sources, unknown owner, invalid stage or wrong scene.
MissionManager.ResolveCompletionDialog feeds actual EvaluateDialogConditions and
required-dialog actor preparation, using shared catalog/accepted ownership.
Only stages already Processing when the event arrived can complete; a dialog
cannot complete a later stage accepted by that same event. ScFinishDialog131
still precedes quest notifications and actor effects. No blanket presentation skip.

## Validation and current-save boundary

203tests pass,2new MissionDialogCompletionTests:wrongdialog/wrongscene/noempty-skip,
actual exit→q10,1056required,incompletecollection,noreward,repeat/reload and
dialog-before-stage rejection. Both external smokes/3pinned scenarios pass,
Server/Inspect0warnings/errors. Audit/index regenerated.

Original229-input replay changes event1814 on actual CsFinishDialog;0handlererrors,
q10Processing,1056visible/type32/authored252.49/43.69/314.27,
5752813aincomplete. Localboss-dialog.scenario.json pins originalZIP/hash,131-first
ordering and desiredpostconditions, not a rewritten stalled baseline.
1056 was already present in the recording checkpoint, so the scenario requires
final visibility rather than a fabricated new21. Initial overstrict21 assertion
failed and was corrected without changing the original recording or desired state.

The old live save already passed this dialog before the fix. This change does not
invent a new finish event or rewrite progress from diagnostic logs. User should
Hot Reload/reconnect so the original active q7 client action can run again, and
finish that dialog normally. Whether the client replays the action on reconnect
must be checked; if not, collect a fresh report and investigate a bounded recovery
path without replaying the entire boss/GM completion. Do not claim live recovery
solely because the older recording now replays correctly.

Core/App/clientDLL/collector unchanged; no assistant gameplay, Hot Reload, live
save edit or GM completion. All previous dirty work preserved.
