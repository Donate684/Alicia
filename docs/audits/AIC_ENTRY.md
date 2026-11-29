# AIC constructions: actionless entry before Andre

30 November 2026. User reports blank AIC constructions /0/1 after Rift sidequest,
expects Meet Andre. Fresh report225145/sessionaf98316c71834a25a47fa25ea2095cf7,
SHA256 554065EC237CD8B5D6B09EBF726C113EE4764856F9E99A471B00D99C11C2ED8F.
234 retained inputs, truncated window. Live save/report actually tracks
mission_gpl_e1m4 (CheckCostStamina11219571 incomplete), with main e1m9 entry
680dde Processing/0objectives. Screenshots do not establish both panels belong
to same tracked mission: distinguish stuck main entry and unfinished side stage.

## Original evidence and common correction

Original mission_mai_e1m9 JSON SHA c09770368b2cb0d09b8c3a079003fbf058b3af7d811f2acb9217a1c8ef7f42df,
tail SHA33f9fbe93231a63cc55bff20b414377d18b9d042dbb92cad581a577f73452a21.
680dde is first visible autoSucceed1, trigger3,0objectives/0objectiveconditions,
no client action ports, no mission global headers, no level/area requirement,
no reward/failure, no linked hidden successor. Existing generated entry audit
excluded it solely as other-start-trigger; runtime allowed only1/4.
Next cf0c57 has actual ReachDestination af609050/e1m9_1/map1 and tracks NPC40035
npc_1001_andrew_g01_i002 at335.37/113.034/336.99. This supports user expectation.
Next catalog LevelId=map2 differs from its objective/map1; do not globally rewrite
scene data based on that field. The already-processing destination objective is
scene/map1 and remains unfulfilled until actual arrival.

Generator and runtime strict entry admission now also accept trigger3 when ALL
existing source-empty/auto/actionless/noheader/nogate/noreward/nofailure/firstentry/
successor/hidden-link/hash guards hold. No ID exception, blanket empty completion,
dialog skip or historical mission completion. Current verified entries6→8:
e1m9 and e2m5/01 added. The latter independently satisfies identical original
guards on map6; its actual successor02 remains incomplete. All unknown/actionful/
gated/nonempty stages remain blocked. ReconcilePresentationStages executes after
initial sync/real quest updates/movement through existing production paths.

No TrackMission rewrite: chosen gpl4 stays tracked. User must choose AIC
constructions in journal to see Andre objective. Source-backed empty-entry
retirement is not completion of the real arrival/dialogue. Source-defined gpl4
stamina comparator/progress remains separate unfinished contract; do not fake
cost/deplete user unlimited stamina/finish Rift side continuation to hide0/1.

## Verification and live boundary

237tests pass after correcting new e2m5 fixture successor11→02; first pass had
236pass/one incorrect fixture assertion. Added two all-map source entry theory
cases (e1m9/map1,e2m5/map6); AIC asserts actual40035tracking, incomplete arrival,
wrong-map rejection, save-reload/idempotence and unrelated-dialog noncompletion.
Existing stale-source/actionful/real-dialog/hidden route tests preserved. Server/
Inspect clean, both external smokes/3pinnedsynthetic scenarios pass, audit/index
regenerated. NoCore/App/nativeDLL changes or GUI closure required.

Real234input replay0handlererrors; finalmaincf0c57Processing/af609050false,
Andre40035visible/type256, gpl4Processing and track unchanged. Original entry
leaves runtime map on transition, so local hash-pinned aic-entry.scenario.json
asserts real successor/marker/side unchanged, not an invented retained completed
row. First scenario revision incorrectly asserted historical entry row; corrected
to actual persistence shape without changing original ZIP/hash. Replay does not
prove rendered marker, conversation placement or future full AIC production.
UserHotReload/reconnect/select AIC/livegoal check pending. No live save editing,
questGM, inventory grant or assistant gameplay.
