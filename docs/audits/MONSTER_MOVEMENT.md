# Monster fight interruptions: movement ACK marked as authoritative

## Resolved separately: confirmed factory main-land mapping defect

Echo correction did not solve the reported symptom. Same-instance snapshots and original AI graph later identified external construction bounds wrongly sent as protected MainMesh, forcing return/heal while UID remained unchanged. Shared factory projection corrected; user confirmed working combat onmap2. See FACTORY_COMBAT_BOUNDARY.md for full causal chain/regressions/before-after. Historical hypotheses below are not the final cause.

## Follow-up16:14+: ACK correction did not fix the symptom

User explicitly reports the same failure after the echo correction. Treat it as a preserved network-contract correction, NOT the established root cause of unkillable mobs. User GM-teleported to map01_lv001 and confirmed normal movement/combat/killing. Fresh session64752, report141339/326c2c4c...16:13:39: actual87 kills70754 at16:13:36; later live log also records70752 at16:13:40. Both are eny_0021_agmelee, same template as failing map2 actor278, although level1 versus11 and authored scene/AI/patrol data differ. This rules out blanket failure of that species/shared death handler, not every per-scene runtime problem. The second death occurred AFTER the report endpoint; do not attribute it to that ZIP.

Collected original client LevelEnemyData/EnemyController/AbilitySystem/BattleManager/GameWorld metadata and spawn/lookup native methods. No new speculative gameplay patch. Prepared read-only enemy-state snapshot mode for bounded dictionary/component fields (see NativeDiagnostics README). Game process was already absent and session saved/closed16:17:58; guarded Install completed with verified actual hash794EDC.../unchanged normal rollback108578.... Prior targets preserved. User asked to launch normally, enter save and say “зашёл”; gameplay/Hot Reload not launched by assistant. Next step is current-map native snapshot, then comparison with failing map2, using identical serverID+instanceUID/HP/inFight/AI/current-vs-born positions. Actual snapshot not yet validated. Root cause remains open.

2026-11-29, Kyiv16:02–16:10. User confirms character leveling works. New symptom: mobs on map01_lv002 appear stationary, do not attack, display damage numbers but seem to reinitialize/leave and re-enter combat on hits. Actual post-change client outcome remains pending.

## Evidence and distinction from respawn

Fresh initial session127.0.0.1:55032/logical51912a3aa9aa41899f1ca9078e6b40a9. User reproduced and exported episode-20261129-140323-165-51912a3aa9aa41899f1ca9078e6b40a9.zip (16:03:23),251 retained commands, SHA256BEB533D6E5C9D1261BAC6A366CD58BC49054A34B27BB7F7B951F7FDB94006C28. Prior export140036 is older; screenshot/current position differ.

The server did not continually send new actors on every hit. Visible-log example: enemies570/278/569/1050/1051/277 leave at16:02:31.986, then570/278/569/1050/1051 re-enter16:03:01–03 when player approaches again. This is AOI leave/re-entry, not proof of a death/resurrection loop. No KillMonster87 input arrived for this attempted fight. Server death handling and AOI guards are shared across maps; there is no separate “second-map mobs cannot die” branch. The server does not implement full authoritative enemy AI/HP simulation; original client EnemyController and native combat own much of the live fight.

Recording movement input82 includes **enemy actors**278/570, not just the leader. Server HandleMoveObjectMoveAsync echoed all motion as5/ScMoveObjectMove with ServerNotify=true. This flag is not merely an acknowledgement marker.

Original native _Handle_ObjectMove22A5780 (fresh current-build capture; see investigation-e1m5/MOVEMENT_NATIVE.txt):

- msg+20 ServerNotify=false jumps directly to epilogue22A5C43.
- true enumerates actor IDs, gets the local Entity and its rootCom+78, applies position via RootComponent.set_position26D0D40 and Euler rotation via26D0B80.
- Client-provided motion was therefore being returned as forced server correction to the same locally simulated actors on every movement update. This is a proven inappropriate transform reapplication, consistent with motion jitter/AI interruption. It does **not** by itself prove an explicit fight-state or health-reset call; user must confirm whether it explains the reported unkillable symptom. Do not call it proven repeated SpawnEnemy or invent a combatHP value.

Player.log also contains _Handle_ObjectMove NullReferenceException during earlier login/unload transitions. It is corroborating evidence of the dangerous path, not a timestamped proof of this exact enemy's failure. Original Enemy table gives agmelee level11 HP595/DEF35; numbers displayed alone do not establish correct HP reduction.

## Correction and verification

Common client-motion handler now sends ServerNotify=false while retaining MoveInfo, command5 and original UpSeq. Native client ignores transform reapplication for this ACK. Actual source-authored NPC placement remains ServerNotify=true in GameServer.Story.cs. No AI hack, one-hit kill, guessed health, enemy movement override, respawn timer or source actor changes.

MovementAuthorityTests uses serialized production input/output for map2 monster570, repeated3 times: expected flagfalse, UpSeq77, only ACK/no spawn/leave/reset; original level-data positions remain immutable and an actually dead actor cannot AOI re-enter. It failed specifically on old flagtrue, passes after fix. One initial test harness typo in the private method name was corrected before measuring the old defect.

145 current-server tests, both externalsmokes and3 pinned scenarios passed. Server/Inspect builds0warnings/errors. Tree-harvest original ZIP/hash retained; exact old flag comparison intentionally disabled, scene/quest/inventory/output assertions kept. MovementAuthorityTests checks the actual corrected flag. Do not require ACK as the first output of every leader movement: normal area/quest effects can precede it. Attempting that blanket assertion correctly failed and it was removed without changing production notification order.

Replay of251 real commands:159 movement packets changed only Body.ServerNotify true→false;0 server-state differences,0 handler errors; all318 issue lines are the expected packet-difference descriptions. It does not emulate AI/physics/health and cannot prove client symptom resolution. Output TEMP/AliciaMonsterEchoAfter. Audit/index regenerated; no recording was regenerated.

User started a different connection55577 during investigation. Before next update user exported episode-20261129-140958-512-be7cf05afdf540a6b34eee69e63eff1c.zip at16:09:58. Do not treat it as the older session or proof of which DLL is loaded. Next user action: Hot Reload, reconnect and test one stationary nearby enemy: movement/attacks, HP decrease, actual death. If still broken, inspect that fresh episode/native enemy fight/return-to-born paths rather than assuming this correction fixed everything. Core/App/client diagnostics unchanged; no game control, direct live-save edits or GM kill by assistant. All prior work preserved uncommitted.
