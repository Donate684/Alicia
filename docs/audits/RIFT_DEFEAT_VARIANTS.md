# Rift defeat and shared-scene combat variants

29 November 2026. User confirms actual entry and combat after transport fix, then
party wipe and indefinite black screen. This confirms arrival only, not challenge
completion/rewards. Fresh report213420/session6cde600b0ff041d88199a63217bab048,
SHA256 A5370EE915736051CDEE23B1B87DEDA2E9B34BC3A7B1F7F4D447BDF95C1E2207.
237 retained inputs,0 replay handler errors. No live saves or original assets edited.

## Two independent recorded failures

At23:33:48 the scene loaded dg010 with0 initial enemies, then the common script
activation emitted88 enemies at once. Shared scene contains EXP scripts2/3/4/5
(15/25/35/45), skill scripts10/11/12/13 (same levels, different template sets),
and challenge script16 (65/57). All nearby ActiveShapeList scripts could start;
the server had no selected-dungeon combat-script eligibility. This is not proof
that each entire group is one wave: script2 explicitly shows Group01..04 on start
across separate corridors. Do not replace its authored progression with a guessed
wave counter or artificially lower enemy stats/counts.

Deaths1/3/2 occurred23:34:00..04. All three states were dead in final checkpoint.
Every90 only produced32; no309 followed the final death. Original DungeonManager
Handle_SyncDungeonChallengeStatus260F410 routes failure to the UI. Original Lua
ui/panels/dungeontoast/dungeontoastctrl.lua OnDungeonChallengeStatusChange→
FailDungeon enables the failure panel and LeaveDungeon button. The displayed
leaveTs counter does NOT invoke LeaveDungeon automatically. No invented countdown
or timeout is required to show the panel; this implementation sends leaveTs0.

## General variant reconstruction and guards

DungeonTable.enemyIds/enemyLevels plus Enemy.json.enemyTable explicit templateId
identities identify authored enemy-script owner groups. Compare complete sets
of (canonical templateId, level), requiring exactly one matching owner among
competing groups. Do not strip `_dungeon`/other suffixes or use an ordinal/ID list.
Other combat owners are ineligible; ownerless/control scripts stay unchanged.
This is data-derived reconstruction, not recovered original server selection.

Current audit:9 exact matches on dg010,14 rows without competing authored enemy
owners,8 unknown matches on dg011. Those8 unknown shared-scene entries now reject
explicitly rather than start every variant. Their missing composition rules
remain future work. This does NOT establish the14 other rows' waves/gameplay.
Regenerate provenance and unknowns:

```
node tools/Alicia.Inspect/Audit-DungeonVariants.cjs assets docs/audits/rift-source/variant-audit.json
```

Policy is derived at scene preparation and offline checkpoint replay. It gates
packed script states, activation/client/cache/force/startup/active-event paths,
initial/AOI/reveal streaming and client92/111. It does not write permanent Hide,
death or incorrect Disabled save records for other variants. New explicit run/
restart resets instance state normally; leaving clears derived policy at ordinary
map preparation. Old captured88-enemy history is filtered on reconnect/load, not
rewritten in the live save. Scope/identity failure stays diagnosed, not guessed.

## Defeat, reconnect and recovery

Actual final death among active run.CharTeam sets persisted run.Failed and sends
309 isPass=false after ordinary32. No309 after partial/duplicate death, no reward,
pass, stamina-cost credit or automatic travel. Dead character profiles also save
through the normal handler; previously a final death could be lost on reconnect.
Failed run blocks further scene script/entity activity. Dungeon11 on scene25 has
isCalc=true/isPass=false; reconnect also replays309 to restore the failure panel.

Leave303→24 returns to the captured overworld position. Failed leave/restart
revives only dead members of that run at50% maxHP, using the existing ordinary
revival ratio and saved character-state pipeline. This is an explicit bounded
recovery policy, not a recovered original Rift revival percentage. Living/outside
characters are untouched. Restart clears Failed only through the actual372 and
fresh instance lifecycle. No GM heal or save mutation by the assistant.

Core includes original301..309/371..374 contracts needed by the lifecycle; adding
start/pass/reward schemas does NOT implement their producers/handlers. Challenge
timers, success/reward validation and CheckCostStamina remain unfinished.

## Validation and live boundary

230 tests pass,9 new DungeonDefeatTests cases. Exact variants for different EXP/
skill difficulties and challenge, invalid/missing identities, client/force/reveal
suppression/no hidden grants/no cross-map leakage, final-vs-partial death,
duplicate/no reward/no auto travel, persisted failure/reconnect/25 and halfHP
leave recovery are covered. Existing four DungeonTravelTests unchanged except
new unknown-variant entry rejection. Core/App/Server/Inspect clean; both external
smokes and3 pinned synthetic scenarios pass; audit/index regenerated.

Real237input replay: selected EXP scene-load event101 emits12 enemies instead of
88 (all from original owner2); final death197 emits32+309. No handler errors;
final scene dg010, Failed=true, all3 stilldead until an actual leave/restart,
pass list empty. Local hash-pinned rift-source/rift-defeat.scenario.json asserts
failure lifecycle; it is not a rewritten capture or client rendering simulation.
Initial data-schema/runtime differences before101 are expected when comparing
an older run checkpoint. Actual corrected failure panel/exit/monster composition
await user reopening Alicia and reconnecting; GUI was closed by user for Core.
