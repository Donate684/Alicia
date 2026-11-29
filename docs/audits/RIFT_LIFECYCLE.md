# Rift lifecycle: entry, reconnect, restart and return

29 November 2026. Follow-up defeat/variant fixes and actual entry confirmation are documented in RIFT_DEFEAT_VARIANTS.md. This phase restores transport and instance identity. Challenge
start/timers/waves, victory validation, stamina-cost objectives and reward claims
are still separate unfinished contracts. Do not call the full Rift system restored.

## Recorded failure and original contracts

Report episode-20261129-210915-274-cefcd3d30c284f92b114c4bf79647815.zip,
SHA256 D3CF5B6C202D2882C29BAAE050B4FE5AE9527C5F59CEB40ACE85F64AEFC043DB,
session cefcd3d30c284f92b114c4bf79647815. 180 inputs, no truncation. Events172/174
are CsEnterDungeon371, body EgxkdW5nMDFfZXhwMDE= (dung01_exp01, no charTeam).
Both were unhandled, produced zero output and no state changes. Source HUD/guide
did work: actual331/332 completed guide_group_dungeon; final quests gpl_e1m4_q#1
(CheckCostStamina) and main e1m9_q#680dde. Acceptance was not the current defect.

Original proto_reference.rs: request371 charTeam1 unpacked uint64, dungeonId2;
response301 charTeam1/unpacked, teamIdx2/uint64, dungeonId3, sceneId4/string.
Restart372/302 and leave373/303 have dungeonId1. ScSelfSceneInfo uses a true oneof:
Dungeon11 or Empty12. SceneImplDungeon fields are original1..6. C# setters clear
the other alternative, including during deserialization; ordinary maps retain Empty.

Original Lua DungeonDetails opens CharFormation; that panel calls DungeonManager
EnterDungeon. DungeonTable maps exp01 to map01_dg010 (scene numeric20), not dg005.
Authored playerInitPos0/16.25/-254.75, rotation0/0/0. Loader covers31 rows on6maps,
without a map/instance ID allowlist. CompleteMission/CompleteQuest/PassDungeon
unlock conditions are required; unsupported predicates reject entry.

Read-only native _Handle_EnterDungeon260FEF0 sets current dungeon ID. Native
OnSelfSceneInfo260FD70 sets reward flag and calls GameWorld.ClearEnemyAndAbilityEntities
2658C20. Retained native windows/symbols: rift-source/. Therefore initial monsters
must be materialized AFTER dungeon self-scene25. Ordinary maps keep their prior
21/attributes/status/25 order. This is native interpretation, not rendered proof.

## Implemented scope

371 validates table/scene/unlocks and an owned configured squad. Empty squad uses
current team, as in the real capture. Explicit squad must match an existing team.
Reply301 with request UpSeq precedes normal transport24; actual scene88/25 still
completes load. No story team grant, heal, quest skip or victory is synthesized.
Repeated pending entry ACKs the same run without reinitialization/return overwrite.
Nested/conflicting/unknown/locked/transporting requests reject without mutation.

Each explicit entry/restart resets only destination instance entities/properties/
script runtime. Ordinary map entity history remains intact. Return scene and actual
position/rotation are captured at entry, not guessed from a portal or mission.
Leave acknowledges303 then returns through normal24/88/25; no pass/reward credit.
Restart acknowledges302 then reloads authored spawn with fresh instance state.

dungeons.json separately persists active run and pass ledger via existing atomic
file helpers. No pass is currently granted. Login restores run and sends301 context
before scene transport; scene25 includes Dungeon11. Diagnostic checkpoints include
nullable Dungeons only when nonempty (old capture hashes stay stable otherwise),
deep clone/restore it; state dump exposes dungeons. Existing scene/world/squad saves
remain normal. Cross-file world/run saving is not a transaction; stale/corrupt or
externally manipulated scene/run pairs are not automatically repaired or completed.

## Validation and next step

221 tests pass, four new DungeonTravelTests cases cover exact captured empty-squad
body,301/24 order/UpSeq/authored spawn, retry/no duplicate reset, incomplete quests,
no rewards/pass/heal/recruit, checkpoint recovery, native25→enemy21 boundary,
disk return state, leave, restart on two different maps and other-map death history,
locked/unknown/invalid squad/wrong run rejection. First round exposed default Empty
surviving deserialize alongside Dungeon; actual oneof setters corrected that.
Core/App/Server/Inspect builds pass without warnings/errors. Both external smokes
and three pinned synthetic scenarios pass. Audit/index regenerated.

Original replay intentionally differs first at172:301+24 instead of nothing;
174 emits301 only, no state change.180 steps,0 handler errors, final dg010/pending
load/run exp01, return map1 captured381.03464/107.163895/298.7965. No target88 exists
in the original failure capture: this does NOT prove live arrival or Rift gameplay.
Local hash-pinned rift-source/rift-entry.scenario.json asserts corrected outputs
and endpoint, not a rewritten historical baseline. Its ZIP stays in user diagnostics.

User exported report and closed Alicia GUI to permit Core/App replacement.
User reopening Alicia/reconnecting/pressing To the Rift and reporting actual load
is pending. Native targets restored; DLL unchanged, no assistant gameplay or live
save edits. Full waves/completion/reward restoration must follow original scene
graphs and a real next client report, not count entry/exit as victory or grant
reward simply because374 is received. Current resource map script17 emits
TriggerServerEvent(default); source script16 exposes isLevelComplete and controls
exit981. Exact server challenge producer and other maps' completion remain open.
