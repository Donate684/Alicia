# GM all-operator heal/revive and vertical help

1 December2026. User requests GM healing/resurrection for all operators, then
reports the one-line help is clipped in console. Existing heal loop already used
computed maxHP/allOwnedChars/SP1 but published87only, did not save this command,
and reported stale hardcodedHP1500. Native status records alone do not guarantee
live squad resurrection (same established boundary as Rest lifecycle).

Commands heal/healall/revive now share an explicit GM helper. Every owned operator,
including benched ones, gets computed fullHP/SP1/IsDeadfalse and synced profile.
TrySaveWorld precedes87notifications. Failed persistence restores exact runtime
states/profile HP/SP/dead fields and sends no healed-state packets. After all87
records,25with SelfInfoReason2/ReviveChars/current squad/current PackedLevelScripts
refreshes native squad using the verified Rest contract. No30revival/46teleport,
checkpoint changes, quest completion, script restart or inventory grants. Existing
private heal helper for prologue/freeroam remains separate to preserve their wire
ordering. User invokes command; no GM healing was executed on the live player here.

Loading-scene requests are rejected until88completes. Active Rift requests are
also rejected with an explicit explanation: native dungeon25clears encounter actors;
encounter-safe live refreshing is not implemented for this new command. Do not
silently reset a Rift fight as a side effect of convenience healing. Ordinary-map
client resurrection confirmation remains pending userHotReload+command.

Help is a multiline raw string with one command per row and short descriptions,
including all heal aliases and account-vs-operator level distinction. Existing
Avalonia log template uses an auto-height TextBlock/Grid and supports line breaks;
no Core/App/UI deployment change is needed. Normal long unrelated logs unchanged.

Seven regressions cover3aliases, wounded/dead/benched statuses, computedHP/SP,
status-before-native-refresh, save contents/reload fields, unchangedposition/missions/
scripts, exact failed-save rollback, loading/Rift exclusion and help withoutsession.
Initial alias tests had an uninitialized scripts fixture; PackedLevelScripts seeded
source defaults. Fixture now represents an already loaded/synced scene rather than
requiring missing defaults to stay absent. No production skip was introduced.
Full/build/smoke/scenario result is recorded in current VALIDATION/handoff.

Final422/422fulltests pass,0warnings/errors; bothsmokes/3scenarios, builds/audit/
index15578/16806/698 anddiffcheck pass.
