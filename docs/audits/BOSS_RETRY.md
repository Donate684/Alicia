# Quarry boss: defeat cleanup and access for another attempt

30 November 2026. User reports full squad defeat returns to campfire and leaves
the living boss behind the entrance battle barrier. Fresh report164147/session
5c2c0ff0 is truncated65..292; it does NOT retain the original squad defeat itself.
Final position478.3671/123.3022/317.77502, q16 still Processing, script10 Enabled2,
timelineComplete=true/fightComplete=false, walls1560/1561 enabled. Re-read current
logs confirms these properties on reconnect; do not confuse this progressed retry
with the earlier q15 premature-first-start defect. Report SHA and source graph/
state excerpts: boss-retry-source/.

Original script10 has OnAnyEntityDie19 -> IfElse22 using OR(GetCurSquadAllDead25,
EntityCompare20/boss1557) -> setters23/24 opening1560/1561. Another all-dead getter40
controls defeat audio. Thus defeat already has an original wall-opening path;
global wall deletion, forced boss death, quest completion and fake OnScriptEnd
are unnecessary. Source startup reuses timelineComplete to skip the introductory
scene on another attempt; do not reset that property.

Server was missing both the GetCurSquadAllDead getter and character-death event
production. ScriptStateContext now queries the actual selected team, excluding
reserves. Empty/unknown members or unavailable death states return unknown and
block evaluation. Actual first transition through CsSceneKillChar marks the dead
state before dispatching OnAnyEntityDie to active scripts and applying/persisting
their original effects. Duplicate death requests do not produce another event.
Last real death opens original walls before119 healing; partial squad losses do
not. The existing revival presentation/50%HP/checkpoint path remains unchanged.

Character death carries entity kind through the interpreter. A character reference
from the death header cannot compare equal to a level logicId with the same number.
This prevents unrelated same-ID level actors being mistaken for killed targets.
No new wire/Core fields; this is server runtime context only.

For already saved stale walls, PreStartBattleBarriers extends its previous initial-
property proof ONLY to Enabled2/unstarted owners outside the original StartShape.
Progressed retry requires source OnAnyEntityDie with a literal non-monster filter,
no extra header validation, a predicate guaranteed true by GetCurSquadAllDead
(direct or OR), and a pure literal false wall-setting chain. The wall must still
be source-false, exact battle-wall template, opened by End, and closed only by
original Start: all target references/writes must be literal boolean is_enabled,
no other closing header or foreign graph owner. Duplicate node IDs/unknown or
dynamic forms fail closed. No runtime event is fabricated for this static proof.
All planning precedes property mutation; alive/started/inside/other-owner guards
remain. Current timeline/quest/boss death state is preserved. Normal scene
preparation persists the correction, so reconnect repairs existing affected saves.

Regressions use actual original graph and real KillChar/119 handlers: first/second
deaths keep walls, last opens, reserve survives, boss remains alive, q16 incomplete,
fightComplete false, and reopened walls persist through revival/save. Two normal
preparation cases cover first entry and timeline-seen retry. Negative proof cases
retain active/started/inside/other-closing-header/unproven defeat walls. Unknown
squad and same-numeric-ID character/level actor cases are covered separately.
Full suite and smoke/scenario results: current CONTINUE_STORY/VALIDATION.

Core/client unchanged; user Hot Reload/reconnect then retries entry/fight. Actual
client confirmation pending. This repairs source defeat effects and entrance
access, not a complete authoritative encounter retry/AI/HP reset system. No enemy
respawn, kill history wipe, cutscene replay, live save edit or gameplay invocation.

Final validation:371/371 full tests passed. After restricting static OR proof to
its guaranteed left short-circuit branch, all18 boundary tests passed again;
both external smokes and three pinned scenarios passed on final source. Server/
Inspect zero warnings/errors; audit/index refreshed and diffcheck clean. Core/
client unchanged. User HotReload/reconnect + actual retry confirmation pending.

## User failure follow-up: prepared Active is not Started

User confirms first fix did not help. Fresh170803/session71fd3004 (truncated)
proves new HotReload at19:04:22, login25 at19:05:55 has owner10Active3 but runtime
InitialStartExecuted=false/blackboard.started=false; walls still true, outside
StartShape at478.66278/123.43754/318.93466. No restore log. Thus the previous Enabled-
only admission rejected a prepared Active owner. The earlier server tests covered
Enabled retry and an actually Started Active owner, missing this legitimate state.

Recovery now admits Enabled OR prepared Active, still requiring !InitialStartExecuted,
outside StartShape and the same source-derived defeat/writer proof. Two new cases
cover exact report position through ordinary PrepareSceneForActiveQuests and
prepared-Active runtime directly. Started Active remains excluded; prior progressed
Active expectation updated only where it never started. No generic Active reset.
Actual retry/model confirmation still requires user check after final build.
Evidence: boss-retry-source/active-retry-report.json. This supersedes Enabled-only
wording above; the earlier patch alone was user-confirmed insufficient.

Follow-up final verification:373/373 full tests passed on corrected Active admission,
both external smokes and three pinned scenarios passed. Server/Inspect clean;
audit/index refreshed, diffcheck clean. Actual user retry still pending. The first
full run was interrupted without completion; only the completed rerun is counted.
