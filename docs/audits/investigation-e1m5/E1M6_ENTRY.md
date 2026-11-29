# E1m6 starts without a marker: actionless setup entry

2026-11-29, Kyiv13:08–13:14. User confirmed e1m5 completed, but the new mission had no marker. Fresh live session127.0.0.1:49316, logical ID1d153a747054497cbf218e023281fe95, map01_lv002, position266.059/35.749/133.238. State remained unchanged at13:13; no new gameplay inputs after the export. Active tracked missione1m6 had only visible q#680ddd Processing, no objectives.

Report: `%APPDATA%/Alicia/diagnostics/episode-20261129-110813-424-1d153a747054497cbf218e023281fe95.zip`,219 commands, SHA25650445462C9A2F0FBEC3550595EE936A4F77A11193EA0AA4E62F89D767B6B415F. It replayed exactly before the fix. This is a new mission entry problem, not the preceding e1m5 audio/radio stage or marker geometry.

## Original facts and first broken boundary

Asset index main.json: Assets/Beyond/DynamicAssets/Gameplay/Mission/Mission/mission_mai_e1m6, bundle6466, main/a806459b52.ab. Original typed quest data:

- q#680ddd is the first visible entry, autoSucceed1, trigger flags4 (OnlyRequirement), no objective, level requirement, area requirement, reward, hidden child or failed condition. It has **no clientActionMap entry on any port**. Thus there is no hidden dialog/radio/wait action for this entry to finish.
- Next q#5b7f97 has original dialog objective35997f4e (`dlg_e1m6q1`), original tracking EntityTrackingInfo20004 and area-start gatee1m6_1 in map01_lv002. Interactive20004 is the hidden int_mission_area at212.36/30.93/119.36, not an NPC. This supplies the authored marker and dialog-start boundary.
- The emulator accepted only q#680ddd and retained it indefinitely. AreaStarts' bootstrap recognition used the literal ordinal `default`; this hex-named entry did not qualify. Merely generalizing area acceptance would still leave the player without guidance until finding a hidden area. The missing boundary is acceptance of the real objective after the verified actionless setup entry.

Original JSON/tail retained under source/mission_mai_e1m6.json/.tail, with source hashes and inspection in E1M6_ENTRY_SOURCE.json. Reproduce without temporary helpers:

```powershell
node tools/Alicia.Inspect/Inspect-MissionStartActions.cjs docs/audits/investigation-e1m5/source/mission_mai_e1m6.json docs/audits/investigation-e1m5/source/mission_mai_e1m6.tail 'mission_mai_e1m6_q#680ddd'
```

The tool now reports explicit noClientActions/firstVisible facts for absent action-map entries instead of ambiguous results[]. It checks every port. Absence in an incomplete catalog alone is insufficient evidence: use the original typed asset.

## Correction and scope

Shared ReconcilePresentationStages now also supports a source-verified actionless setup entry via MissionPresentationStages.IsVerifiedEmptyEntry. Admission currently covers ONLY e1m6 q#680ddd/map2 for this new category. Besides the source record, runtime checks require first-visible entry identity, autoSucceed, visible, zero objectives, trigger4, no level/area requirement, no hidden-child count, reward or CompletionDialogId. It does not rely on ordinal spelling and does not blanket-complete other empty quests.

Normal quest notifications advance to q#5b7f97; existing actor-readiness/requirements emit20004 and preserve its original area/dlg_e1m6q1 gates. No invented marker, guessed position, expanded trigger, forced dialog or quest GM command. No direct save edit. This is a narrowly source-backed restoration policy; exact original-server notification timing is unknown. More setup entries need original absence-of-action proof before admission, not guesses from a random hex ID or empty objectives.

## Regression and handoff

MissionEntryTests initially failed and passed after correction. It asserts the real successor, incomplete dialog, required tracking20004 and areae1m6_1, wrong-scene rejection, no unrelated dialog completion/reward, reload and idempotence. Existing presentation/dialog/default/hidden/destination exclusions remain.

Local e1m6-entry.scenario.json under diagnostics pins the untouched219-command report and requires q#5b7f97 Processing,35997f4e incomplete, `/Visible/20004/EntityType=32`, outgoing21/111/116. It passes. Earlier presentation.scenario.json retains its ZIP/hash but now expects the real e1m6 objective instead of the previously broken680ddd endpoint, with marker and incomplete-dialog assertions. Jumpcore's distinct q#12-incomplete endpoint stays unchanged. All three local real-report scenarios and three pinned synthetic scenarios pass; no recording regeneration.

Final263 tests, both external smoke tests pass. Server/Inspect build0warnings/errors; audit/index regenerated and diff check performed. Core/App unchanged. Latest user export13:08:13 remains saved before future user Hot Reload. User must Hot Reload/reconnect and confirm actual HUD marker. Server output/visible-state assertions do not emulate client rendering. Diagnostic collector remains installed; all existing work uncommitted and preserved.
# Runtime follow-up — 2026-11-29

The handwritten e1m6 entry exception below is superseded by the generated
all-mission source evidence and shared catalog quest ownership. Historical source
proof remains valid. Use ../MISSION_ENTRY_OWNERSHIP.md and retained
../mission-entries/source for regeneration; do not extend the old ID allowlist.
