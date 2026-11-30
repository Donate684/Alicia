# Quarry entrance battle barrier: preparation is not start — 30 November 2026

Fresh nontruncated report episode-20261130-152012-306-8cea16ef9c6d44bf8832908615dfa284.zip
ends at map01_lv003 (479.349,123.31,317.375), e2m1_q#15. Actor1560 is
int_barrierwall_battle, visible/alive, saved is_enabled=true. Nearby50006 is a
different questlocknetwork barrier for q#19; it is not the blocking actor here.
Owner10 is Active3, properties timelineComplete=false/fightComplete=false.

## Original boundaries and root defect

Script10 StartShape is a30m sphere at (484.77,117.93087,281.03). ActiveShapes are
105m and75m spheres. The player is within preparation range but approximately37m
from the StartShape center, so cannot yet trigger the original start behind1560.
Native LevelScript runtime distinguishes activation/init from
WaitForPlayerEnterStartArea6/Started7 (retained earlier native evidence in
quarry-mechanism-source/). Wide ActiveShape alone does not authorize OnScriptStart.

Server activation paths executed OnScriptStart immediately on Active, including
client107 and reconnect initialization. Original Start graph gates q#15/q#16,
starts dlg_e2m1_Timeline_001 and enables1560/1561, while both walls are authored
is_enabled=false. The server's early execution enabled the entrance wall before
the player reached the smaller source start area. Retained16/107 disables owner10;
54/107 enables it again. This is not an orphan wall or permission to delete battle
barriers globally. Reconstructed-unowned-advanced-wall policy does not apply.

## Change

OnScriptStart now checks the original StartShape centrally across activation,
client event, quest-required and reconnect paths, using the bound current leader
position. Unknown position defers a spatial start. OnScriptActive remains separate
so the earlier switch/platform initialization fix is preserved. Already Active
scripts with a pending start run their original Start header once after actual
entry, through the normal movement/effect path. No OnScriptActive replay is used
to simulate entry. Nonspatial scripts retain their existing behavior.

For old premature saved walls, ordinary scene preparation restores source defaults
only for an unstarted spatial owner outside StartShape, with every original public
property still at its initial value. It requires a source-false exact battle-wall
actor, literal single-key is_enabled=true reachable from original OnScriptStart,
false reachable from OnScriptEnd and no other exported graph reference. Unknown
external/malformed/bounded graph evidence retains walls. Planning completes before
mutation; no partial cleanup. This is source-derived correction of an invalid
pre-start override, not a guessed quest lifetime, live-file edit or synthetic End.

Real progress, an already started owner, an actor inside StartShape, another owner,
unrelated/default-true/quest-lock walls do not qualify.1560/1561 remain ordinary
encounter barriers after actual start. The player's quest/position/team/dead-enemy
state is not rewound or completed. Callback ShowEntity1557 and authoritative battle
AI/death/getters are still partial server contracts; original client owns the
cutscene/callback sequence. This fix does not prove full boss combat restoration
or remove historical early actor reveals. Do not invent timelineComplete/fightComplete.

## Regression coverage

BattleStartBoundaryTests use the actual source graph and report coordinates:
wide-area preparation without closing walls/spawning boss; reconnect admission;
actual smaller-area entry enables original walls and defers at original client
cutscene/callback boundaries, without fabricating their completion; no repeated
Start; exact54/107 remains preparation only. Source-default recovery checks before,
inside, progressed, started, another owner and idempotence. A production scene
preparation test verifies persistence of corrected old override, still-processing
q#15, unchanged timeline flag and position. Existing prologue/mechanism tests remain.

Evidence/checksums: quarry-battle-start-source/. Actual user Hot Reload/reconnect,
approach/cutscene/next-stage confirmation remains pending. Core unchanged.

Final validation:338/338 full tests, both required external smoke tests and all
three pinned scenarios pass. Server/Inspect builds zero warnings/errors; script
audit/index regenerated, diff clean. Core unchanged. User-operated Hot Reload/
reconnect and original-client approach/cutscene confirmation pending.

Later squad-defeat follow-up supersedes the unconditional progressed-state exclusion:
BOSS_RETRY.md adds source-proven Enabled/outside/unstarted retry-wall recovery when
original squad-defeat cleanup opens the same walls and only Start may close them.
Active/progressed, inside, already-started, unknown/unproven and foreign-owned walls
remain excluded. The first-entry boundary/initial-state proof is unchanged.
