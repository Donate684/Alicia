# Campfire / tower Rest lifecycle — 2026-11-29

## Observed failure and cause

User reports Rest neither heals nor revives. Fresh session 127.0.0.1:57465,
map01_lv002, campfire58. At16:44:14.437 CsSceneRest86/UpSeq364 arrives inside
CsMergeMsg; old handler sets all owned character records to maxHP/alive and saves,
but sends only three ScCharSyncStatus87 notifications. The following interactive
event84/UpSeq365 is a separate request, not the healing implementation.

Preserved original report:
`%APPDATA%/Alicia/diagnostics/episode-20261129-144417-990-66daffd959bb403db32991f89226a6b9.zip`
SHA256 `2175BE8EA0CE6C9A5643C4803716D1BD2DA65065E58FCFB630DC79110266EC89`.
Report exported16:44:18; later logs are separate live evidence.

Native CharBagSystem.Handle_CharSyncStats287BDE0 writes CharInfo.IsDead and replaces
its BattleInfo only. It does not set HP on a live actor or recreate a dead actor.
Thus the old server persistence was correct but the client lifecycle was missing.
This is a shared handler defect, not missing campfire-specific quest logic.

## Original client contract, not guessed packet values

Captured `Proto.SELF_INFO_REASON_TYPE`:

| Value | Original name |
| --- | --- |
|0|SlrEnterScene|
|1|SlrReviveDead|
|2|SlrReviveRest|
|3|SlrChangeTeam|
|4|SlrReviveByItem|
|5|SlrResetDungeon|

Do not confuse Beyond.Gameplay.SetSceneInfoReason with this enum: it is a class
containing a string REVIVE. Reading that string through @enum yielded a pointer
fragment, not a valid enum value. @enum is only appropriate for confirmed enums.

- GameplayNetwork.RestAtCampfire22A08D0 sends CsSceneRest, with no local healing.
- GameplayNetwork._Handle_SelfSceneInfo22A6810 checks current scene, records camp,
  then calls SquadManager.OnServerSpawnSquad273D990.
- OnServerSpawnSquad accepts reasons0..4, gets the new main position and starts
  _SpawnNewCharacters27441E0. That calls _ClearUnusedCharacters,
  _RefreshCharacterInst27426D0, RefreshMembers, _ResetCharacterState2743310.
- _ResetCharacterState tests reason1..2, resolves squad CharInfo.BattleInfo.Hp and
  applies it to the actor's ability system (call2541080 at2743592). This is the
  missing path for Rest2; reason4 has a separate item-revival branch.
- _GetNewMainPos2741910 selects the leader position from Detail.CharList; server
  supplies the current position, without invoking death/checkpoint teleport.
- Reason0 remains the scene-load handshake. Never replace it globally with2, or
  send EnterSceneNotify/restart the scene to simulate healing.

Raw capture windows and disassembly are in `investigation-e1m5/rest-native/`.
`.bin` names are image RVAs, not process addresses. Disassembly windows include
adjacent methods: respect method boundaries. IFix can override native base code;
wire/native tests still require actual user confirmation.

## Fix and preventive regression

GameServer.Combat.HandleRestAsync first publishes all healed status records with
preserved SP, then sends correlated ScSelfSceneInfo25 with SelfInfoReason2,
current scene/position, active squad characters, previously dead IDs, camp,
unlocked areas, Empty and RevivalMode. It saves healed profiles as before.
No unrelated monster/NPC respawn, inventory grant, quest advance or save repair.
Core schema and client DLL do not change.

RestLifecycleTests exercises the production handler and serialized frames on
map01_lv001 and map01_lv002: wounded + dead active characters, benched dead
character healed without spawning it, nondefault team order/leader, all status
packets before25, exact reason2 and UpSeq77, repeat/idempotence, SP conservation,
persisted HP/alive, unchanged position despite a different checkpoint, unchanged
inventory/missions and killed enemy state. Both tests failed without the new25
response and passed with it. Full148 tests, both external smokes and three pinned
scenarios passed; Server/Inspect build clean. Actual client Rest result pending
user-controlled Hot Reload/reconnect/check.

For future healing failures compare stored CharInfo and live actor lifecycle
separately. A successful status packet and saved maxHP do not prove the actor was
healed. Check reason enum and packet ordering, plus active squad versus all owned
records, before changing HP calculations or scene coordinates. Team swap reason3,
item revival4 and dungeon reset5 are separate contracts; this patch changes Rest
only. Combat damage/EXP and enemy AI remain separate from this recovery path.
