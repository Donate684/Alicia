# Chasm progression: child objective and destroyed interactive

Follow-up: the user confirmed advancement but q#11-1 remained empty. Its full original chain is nonblocking audio/radio, not a dialog/callback wait; see PRESENTATION.md. The subsequent intentional fix changes the local jumpcore scenario endpoint to q#12 incomplete, retaining the same original ZIP/hash. Historical validation below describes the intermediate fix.

2026-11-29, Kyiv 12:37–12:49. This is server evidence; client confirmation after Hot Reload is still pending.

## Observed boundary

Fresh session 127.0.0.1:53720, logical session 6c49df1d543e40148798bb2db9778c91, map01_lv002. Screenshot shows the crossing objective; current /debug/state shows q#10-2 Processing, child02c38898 complete1, rootd1f4af52 incomplete0. The current position changed after the screenshot: do not use either as universal trigger coordinates.

Original q#10-2 condition is d1f4af52: `ReachDestination(ma_e1m5_jumpcore)` OR `CheckInteractiveDestroyed(1065)`. At12:36:52.443 the real client sent CsUpdateQuestObjective315, UpSeq73, questmission_mai_e1m5_q#10-2, child02c38898=1. Server replied116 with an extra standalone child objective complete and the original parent incomplete. The same wrong reply is present in the previous12:35 attempt. ApplyObjectiveOps treated every incoming condition ID as a root objective; it never resolved a child back to its owning condition tree. Trigger enlargement, player/NPC movement and camera changes cannot repair this contradiction.

Original ZIP: `%APPDATA%/Alicia/diagnostics/episode-20261129-103733-721-6c49df1d543e40148798bb2db9778c91.zip`, SHA256 FB33B4386CD9CE51753D36BBEC98B576E3E77CEA3F5515D7E9F6EF48C0B634DB,240 commands/8segments. Before the change it replayed exactly, demonstrating reproduction of the bug, not correctness.

The same recording actually destroys interactive1065 (event211), but no mission handler supported CheckInteractiveDestroyed. After fixing only child aggregation, replay correctly reached q#11 and then waited forever for this unsupported condition on the same already-dead actor. This was a second independently observed blocker, not a guessed future feature.

## Shared correction

- Resolve a reported root/descendant against the active quest's authored condition tree. Store descendants in the root's Values, recursively derive AND/OR with per-child thresholds, preserve distinct child progress, reject unknown IDs and updates to inactive quests. Never create phantom root objectives. Existing direct-root reports remain compatible.
- Matching area/dialog/property/guide/destroyed-state events now pass only matched leaf values through the same ApplyObjectiveOps path; unrelated events do not zero earlier children. Nested AND counts complete children, not repeated reports. Item and kill evaluation retain their specialized paths; this change is not a claim of complete semantics for every arbitrary mixed count expression.
- Persist optional SubConditionValues on SavedQuestObjective. Old root-only saves remain readable. Legacy extra child objectives are folded on the next actual matching update, without load-time quest completion or external save edits.
- Evaluate CheckInteractiveDestroyed against an authored interactive in the matching current scene and actual IsEntityDead. Handle real destroy packets and re-evaluate when a successor is accepted/requirements synchronized, including reconnect. Save normal world destruction state. Monster counters, missing actors, wrong scenes and living actors cannot substitute for this condition. No invented actor destruction or quest skip.
- Keep CsUpdateQuestObjective's correlated116 response before mission lifecycle notifications.

Code: MissionManager.Conditions.cs, MissionManager.CurrentState.cs, MissionManager.cs, PlayerSaveModels.cs, GameServer.Combat.cs, GameServer.QuestRequirements.cs. Regression: CompositeObjectiveTests (6 cases).

## Expected result and verification

The initial three new tests failed on the old handler. Final257 tests pass, both externalsmokes and three pinned synthetic scenarios pass; Server/Inspect builds have0 warnings/errors. Live-recording scenario also passes: same240 real inputs must end at q#11-1 Processing (after both real gates), with315→116 first-response ordering and required116/111 notifications. Exact historical output matching is intentionally disabled because it would require preserving the bug. No client rendering/callback correctness is inferred.

The local reproducible scenario is `%APPDATA%/Alicia/diagnostics/jumpcore.scenario.json`, referencing the untouched original ZIP by hash. Run `dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- scenario run <absolute-scenario-path>`. Real user logs remain in diagnostics rather than being copied into synthetic test fixtures. Before/after replay outputs: `%TEMP%/AliciaJumpBefore` / `AliciaJumpAfter` (the latter represents the intermediate aggregation-only fix); the final scenario exercises both fixes.

Before user-controlled Hot Reload, user exported episode-20261129-104808-967-6c49df1d543e40148798bb2db9778c91.zip at12:48:09. Core/App unchanged in this follow-up; no GUI closure needed. Diagnostic collector retained. Next: user Hot Reload and reconnect; check that the crossing stage clears and original next actions run. q#11-1 is a real client-action stage; server replay does not simulate that action or prove the remainder of the story works. Preserve its original gates if a new failure occurs.
