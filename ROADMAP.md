# Alicia Server Framework — Development Roadmap

This document tracks the strategic roadmap for bringing *Arknights: Endfield (Alpha)* to a fully playable state on the **Alicia** C# (.NET 11 + Avalonia) private server.

---

## Phase 1: Connectivity & World Entry (COMPLETED)
- [x] HTTP Remote Config & Dispatch Server (`ConfigServer` on port `21041`).
- [x] TCP Game Server (`GameServer` on port `1337`) with 3-byte binary Protobuf framing.
- [x] Non-locking dynamic hot-reload engine (`DynamicServerManager` + `NonLockingAssemblyLoader`).
- [x] Full 13-step login handshake (`ScSyncBaseData` -> `ScEnterSceneNotify`).
- [x] 4-phase scene load finish (`ScObjectEnterView` -> `ScSyncAttr` -> `ScCharSyncStatus` -> `ScSelfSceneInfo`).
- [x] Resolved 85% loading freeze (`CharInfo.SkillInfo` non-null, `MailSystem` duplicate key fix).
- [x] Avalonia GUI with live console, Packet Sniffer, clipboard export, and window state persistence.

---

## Phase 2: Foundation Transfer (Living World & Core Systems) — COMPLETED
Goal: Port the proven sandbox foundation from `Server Rust` using `assets/tables/*.json` and `assets/config/level_data/*.json`, while adhering to Sonoko engineering standards (150–400 lines/file, SRP).

1. **Architecture Refactoring (Goldilocks Zone):**
   - [x] Split `GameServer.cs` (756 lines) into focused handlers (`GameServer.Dispatch.cs`, `GameServer.Login.cs`, `GameServer.Scene.cs`, `GameServer.Combat.cs`, `GameServer.Gm.cs`).
2. **Asset & LevelData Loaders (`Alicia.Server/Data/`):**
   - [x] Load `assets/config/level_data/*_lv_data*.json` (enemies, interactives, NPCs).
   - [x] Load core JSON tables (`Character.json`, `Weapon.json`, `Equip.json`, `Item.json`, `RewardTable.json`) via `TableAssetsLoader`.
3. **World Streaming & Movement:**
   - [x] Track player position & rotation on `CsMoveObjectMove`.
   - [x] Stream nearby entities (`ScObjectEnterView` / `ScObjectLeaveView`) using spatial distance checks (`SceneInterestManager`).
   - [x] Spawn resident/nearby interactives and enemies on scene load.
4. **Combat, Progression & Interactives:**
   - [x] Handle `CsSceneKillMonster` / `CsSceneKillChar` (`ScSceneDestroyEntity`), `CsSceneRest`, `CsSceneRevival`.
   - [x] Handle `CsSceneInteractiveEventTrigger`, `CsSceneUpdateInteractiveProperty`, `CsSceneTeleport`.
   - [x] Handle `CsCharBagSetTeamLeader`, `CsCharBagSetCurrTeamIndex`, `CsCharSetBattleInfo`.
5. **GM Console & Persistence:**
   - [x] Wire Alicia GUI GM command input (`tp`, `heal`, `give`, `spawn`, `pos`, `unlock`, `save`, `help`) to active sessions.
   - [x] Atomic per-subsystem state persistence ("One State = One File") in `%APPDATA%\Alicia\saves\{uid}\` (`PlayerSaveManager`).

---

## Phase 3: Client VFS Extraction & Missing Data — COMPLETED
Goal: Obtain the missing map data (e.g., prologue `map01_dg003`, `map01_lv002`) and quest/dialog definitions.
- [x] Extracted TAlpha VFS ChaCha20 key from live `Endfield_TAlpha.exe` process memory via `KeyDumper` (`794D5CBBE31842269875585EAD1CD5F3AA6FFCDFE5214FFD80893EE67E558F86`).
- [x] Decrypted all 8 VFS `.blc` manifests (`9,976` entries) & `main.json` (`20,577` assets across `9,877` `.ab` bundles) using `ArknightsEndfieldCB1` bundle loader.
- [x] Extracted 94 `*_lv_data*.json` files across 22 scenes (`405` enemies, `2,581` interactives) into `Alicia/assets/config/level_data/`.
- [x] Decoded all 91 SparkBuffer `TableCfg` tables into `Alicia/assets/tables/*.json`, 494 `DialogTree` JSONs into `Alicia/assets/config/dialog/`, and 354 plaintext Lua scripts.

---

## Phase 4: Storyline Restoration (Data-Driven Quest & LevelScript Engine)
Goal: Close the event-driven loop between client presentation and server state.
- [ ] **LevelScript Engine (`LevelScriptManager`):** Track script states (`Disabled`/`Enabled`/`Active`), properties (`isFMVOver`, `isTimelineOver`, `isOver`, etc.), and trigger zones (`startShape`).
- [ ] **Mission & Quest Engine (`MissionManager`):** Data-driven quest progression (`ScQuestStateUpdate`, `ScQuestObjectivesUpdate`, `ScMissionStateUpdate`).
- [ ] **Dialog & Guide Handlers:** `CsFinishDialog` -> `ScFinishDialog`, `CsCompleteGuideGroup` -> `ScCompleteGuideGroup`.
- [ ] Iterative live-testing of prologue & Valley IV chapters using Alicia's Packet Sniffer + ⚡ Hot Reload.

---

## Phase 5: AIC / Factory System
Goal: Implement the factory simulation over the existing `Factory*.json` tables.
- [ ] Factory grid, buildings, power networks, and item production ticks (`CsFactoryHsInout`, `ScFactorySyncContext`, etc.).
