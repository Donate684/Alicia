# Repository Instructions for AI Assistants: Alicia Server Framework

Welcome to the **Alicia** repository. This document defines the operational context, architecture, design principles, protocol invariants, and AI ergonomics for the **Alicia** private server emulator for *Arknights: Endfield* (Alpha version).

This project strictly adheres to the modern C# / Avalonia engineering principles pioneered in the **Sonoko** framework.

---

## 1. Project Tech Stack & Rules

* **Target Framework:** `.NET 11.0` (C# 15)
* **UI Framework:** `Avalonia UI 11.2+` with Fluent theme and compiled bindings enabled (`x:DataType` is required on all views and data templates).
* **Network & Serialization:**
  * Asynchronous TCP Game Server (`System.Net.Sockets.TcpListener`) on port `1337`.
  * HTTP Remote Config & Dispatch Server (`System.Net.HttpListener`) on port `21041`.
  * Binary framing protocol: 3-byte header `[head_len: u8][body_len: u16le]` followed by `CsHead` Protobuf message and body Protobuf payload.
  * Protobuf Serialization via `protobuf-net` (v3+).
* **Architecture:** Multi-project layered modular architecture:
  * `Alicia.Core` — Protocol definitions, contracts (`CmdId`, `CsHead`, `GamePackets`), framing codecs, sniffer models, and server host interfaces. Zero UI dependencies.
  * `Alicia.Server` — Game server logic, session dispatching, remote config HTTP server, login state machine, scene manager, and hot-reloadable engine.
  * `Alicia.App` — Avalonia desktop management GUI, live server console, packet sniffer & inspector, window state persistence, and dynamic non-locking server loader.
* **Core Rules & Invariants:**
  * `<Nullable>enable</Nullable>` is enabled across all projects.
  * `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` is enabled.
  * Non-locking dynamic execution: `Alicia.App` never locks `Alicia.Server.dll` on disk, allowing live `dotnet build` while the server and GUI are running.

---

## 2. Mandatory Core Invariants (Strict Enforcement)

### 2.1. Dynamic Non-Locking Engine (`DynamicServerManager`)
- ⚠️ **MANDATORY IN-MEMORY ASSEMBLY LOADING:**
  - Windows file locking prevents recompiling assemblies currently in use by a process.
  - `Alicia.App` MUST ALWAYS load `Alicia.Server.dll` into memory using `File.ReadAllBytes()` and a collectible `AssemblyLoadContext` (`NonLockingAssemblyLoader`).
  - `Alicia.App.csproj` references `Alicia.Server` with `Private="false"` and `ExcludeAssets="runtime"` so MSBuild never attempts to copy or lock the assembly in the App output directory.
  - When the user presses **⚡ Hot Reload**, the old `AssemblyLoadContext` is unloaded, garbage-collected, and the newly built `Alicia.Server.dll` is instantiated seamlessly.

### 2.2. Protobuf Wire-Format & Tag Invariants
- ⚠️ **EXACT PROTOBUF COMPLIANCE WITH ENDFIELD IL2CPP CLIENT:**
  The Unity client (`GameAssembly.dll` / `global-metadata.dat`) has strict deserialization expectations. Any field tag mismatch or wire-type mismatch will cause unhandled client exceptions and freeze the loading screen.
  
  1. **`AttrInfo` Wire Type (Wire Type 1 / 64-bit Fixed):**
     * `AttrType` (tag 1) = `int` (varint).
     * `BasicValue` (tag 2) = `double` (64-bit fixed, wire type 1). **STRICTLY PROHIBITED:** Never declare as `float` (wire type 5), which causes Protobuf deserialization failure on character stats.
     * `Value` (tag 3) = `double` (64-bit fixed, wire type 1).
  2. **`CharInfo` Tag Alignment (Tags 1..13):**
     * `ObjId` (tag 1) = `ulong`
     * `TemplateId` (tag 2) = `string`
     * `Level` (tag 3) = `int`
     * `Exp` (tag 4) = `int`
     * `FinishBreakStage` (tag 5) = `int`
     * `EquipCol` (tag 6) = `Dictionary<int, ulong>`
     * `NormalSkill` (tag 7) = `string` (must be `"{templateId}_normal_skill"`, never empty)
     * `IsDead` (tag 8) = `bool`
     * `BattleInfo` (tag 9) = `BattleInfo` (HP, SP) — **NEVER NULL**
     * `SkillInfo` (tag 10) = `SkillInfo` (`NormalSkill`, `LevelInfo`) — **NEVER NULL** (client constructor crashes with `NullReferenceException` if null)
     * `EquipSuit` (tag 11) = `Dictionary<string, int>`
     * `WeaponId` (tag 12) = `ulong` (defaults to `0`)
     * `OwnTime` (tag 13) = `long` (timestamp ms)
  3. **`CharTeamInfo` and `MemberInfo`:**
     * `MemberInfo` (tag 4) in `CharTeamInfo` MUST contain entries for all character IDs in the team mapping to `CharTeamMemberInfo { NormalSkillId = "{templateId}_normal_skill" }`.
  4. **`ScSyncAllRoleScene` Tag Order:**
     * `SubmitEtherLevel` (tag 1) = `int`
     * `SubmitEtherCount` (tag 2) = `int`
     * `UnlockAreaInfo` (tag 3) = `List<AreaUnlockInfo>`
  5. **`ScSelfSceneInfo` Requirements:**
     * Must include `Detail.CharList` populated with the 4 squad operators.
     * Must include `UnlockArea = [ SceneName ]` (e.g. `["map01_lv001"]`).
     * Must include `SelfInfoReason = 0` (`EnterScene`).
     * Must include `Empty = new SceneImplEmpty()` (tag 12).
     * Must include `RevivalMode = 0` (tag 13).

### 2.3. Scene Load & Login Handshake Sequences
1. **Login Handshake Sequence (`SendLoginSequenceAsync`):**
   * Step 1: `ScSyncBaseData` (CmdId: 2)
   * Step 2: `ScSyncWallet` (CmdId: 70)
   * Step 3: `ScItemBagSync` (CmdId: 100) — GridLimit = 30
   * Step 4: `ScSyncCharBagInfo` (CmdId: 60) — 4 characters with full `SkillInfo` and `MemberInfo`
   * Step 5: `ScSyncAllUnlock` (CmdId: 160)
   * Step 6: `ScSyncAllGuide` (CmdId: 140)
   * Step 7: `ScSyncAllMission` (CmdId: 110)
   * Step 8: `ScSyncAttr` (CmdId: 150) & `ScCharSyncStatus` (CmdId: 87) for all 4 operators
   * Step 9: `ScFactorySyncContext` (CmdId: 201)
   * Step 10: `ScSyncAllBitset` (CmdId: 165)
   * Step 11: `ScSyncAllMail` (CmdId: 400) — empty list `[]`. Do NOT send duplicate `ScNewMailNotify` on login to prevent dictionary key collision in Unity's `MailSystem`.
   * Step 12: `ScSyncAllRoleScene` (CmdId: 20)
   * Step 13: `ScEnterSceneNotify` (CmdId: 24) with spawn coordinates `(469.0, 107.11, 217.83)`
2. **Scene Load Finish Sequence (`CsSceneLoadFinish` -> CmdId 88):**
   * **Phase 1:** Server notification `ScObjectEnterView` (CmdId: 21) with `CharList` (squad operators named `"Player"`).
   * **Phase 2:** Server notification `ScSyncAttr` (CmdId: 150) with full stat list (Level, HP, Atk, Def, Speed) for characters 1..4.
   * **Phase 3:** Server notification `ScCharSyncStatus` (CmdId: 87) with `BattleInfo` for characters 1..4.
   * **Phase 4:** RPC Response `ScSelfSceneInfo` (CmdId: 25) carrying the request's original `head.UpSeqId`.
3. **Sub-Packet Framing (`CsMergeMsg` -> CmdId 500):**
   * When client merges multiple sub-commands into a single packet, unpack sub-frames using `[subHeadLen: u8][subBodyLen: u16le]` and dispatch iteratively.
4. **Movement & AOI Isolation (`HandleMoveObjectMoveAsync`):**
   * `CsMoveObjectMove` carries both leader and monster/NPC positions. `interest.Position`, AOI streaming, and proximity `LevelScript` triggers MUST ONLY track `m.ObjId == interest.LeaderObjId` — **STRICTLY PROHIBITED:** never fall back to `req.MoveInfo[0]`, or patrolling monsters will hijack player coordinates and corrupt `world.json`.
5. **LevelScript Gating, Cutscene & NPC Talk Invariants:**
   * All proximity script checks (`HandleMoveObjectMoveAsync`, `HandleLevelScriptEventTriggerAsync`, `SyncActiveQuestRequirementsAsync`) MUST pass `interest.Missions.IsQuestProcessing` so `CheckMissionQuestIdIsProcessing`-gated scripts (e.g. `map01_dg001` script `10002` for `q#810`) do not fire prematurely and stall in `Active`.
   * Do NOT skip client-cutscene scripts globally in `ActivateEligibleProximateScripts` (`map01_dg001` gate script `10001` relies on server `ScSceneLevelScriptStateNotify(..., Active)`).
   * Once one-shot gate/arena scripts are completed (`[19, 10000, 13]` in `map01_dg003` past `q#13`, `10001` in `map01_dg001` past `dlg_teleport` / `q#8`), keep them `Disabled` across `SetClientActive`, `CommitCacheStep`, and `HandleResetLevelScriptAsync`.
   * NPC talk-gating scripts (`NpcSetCanTalk` driven by blackboard bools defaulting to `false`, such as `map01_lv001` `20004` `canQinjcTalk`, `20006` `cantTalk`, `20007` `canworktalk`) MUST be synced via `SyncMissionNpcTalkProperties` both in `PrepareSceneForActiveQuests` (before `ScSelfSceneInfo`) and on quest transition via `ScSceneUpdateLevelScriptProperty`.
6. **Bitsets, Region Map & Persistent Interactive States:**
   * `BitsetManager.BuildSyncPacket()` MUST pack bits into 64-bit bitmask words (`List<ulong>` with `1UL << (bit % 64)`), and `BitsetType.LevelHaveBeen (12)` MUST include `CurrentSceneId` (e.g. `21` for `map01_lv001`) so `RegionMap` opens during `mission_mai_e1m2_q#53`.
   * Per-scene interactive properties (`WorldSaveState.InteractivePropertiesByScene` in `world.json`, including `id=246 int_campfire is_enabled`, `70708/70711/70712 int_fixable_battary is_broken`, chests) MUST persist via `SavedDynamicParam`, hydrate in `LoadSaves` / `TransitionToScene` / `InitializeScene`, and merge `lv_data` defaults with `TryAdd` so saved overrides are never overwritten.
7. **Bag, Depot, Manual Craft, SubmitItem & Sniffer Invariants:**
   * `InventoryManager.ValidateAcrossBagAndDepots` & `ValidateMaterials` MUST include `MissionItems` (`Depot[5]`), and `QuestDefinition.RewardId` from `missions_catalog.json` auto-grants rewards on quest completion (e.g. `reward_quest_e1m2_bfix` on `mission_mai_e1m2_q#71`).
   * `CsSceneSubmitItem` (`src=2` on `int_fixable_battary` / `submit_id`) must set `is_broken = false`, push `ScSceneUpdateInteractiveProperty`, save `world.json`, and run `ProcessInteractivePropertyChangedAsync` so multi-entity `CombineCondition` AND objectives (`0..3` in `q#74`) advance; `mission_mai_e1m2_q#75` (0 objectives) completes on `dlg_e1m2q7` / `dlg_e1m2q7_2`.
   * Bag/Depot/ManualCraft/FactoryHS RPCs (`CsItemBagFactoryDepotToBagGrid`, `CsItemBagBagToFactoryDepot`, `CsFactoryHsFb` -> `ScFactoryHs`) MUST reply with `head.UpSeqId` and mark `IsPacked = false` where `proto_reference.rs` specifies `packed = "false"`.
   * Packet Sniffer MUST resolve command names directionally via `CmdIdHelper.ResolveName("IN"/"OUT", cmdId)` (`Cs*` vs `Sc*`) because `CmdId` enum values overlap across directions.

### 2.4. Universal State Storage ("One State = One File")
- ⚠️ **ATOMIC, CLEAN CONFIGURATION PERSISTENCE:**
  - Window metrics, positions, and user settings are persisted in `%APPDATA%\Alicia\window_state.json` via `WindowStateManager`.
  - Never dump disparate state into a single monolithic config blob.
  - Safe, atomic write pattern: serialize to memory, write atomically, handle missing or corrupt files gracefully with defaults.

### 2.5. AI & LLM Ergonomics ("Goldilocks Zone" 150 – 400 Lines per File)
- ⚠️ **MANDATORY FILE SIZING & SINGLE RESPONSIBILITY PRINCIPLE (SRP):**
  - All source files, handlers, and view models must target the **150 to 400 line band**.
  - **Key Benefits:**
    1. **100% Single-Call Context (`read_file`):** Files fit into a single tool invocation without truncation.
    2. **Surgical Diff Modification (`edit_file`):** Prevents search-target ambiguity and collateral damage.
    3. **Domain Cohesion:** Each class owns a single distinct responsibility (e.g. `GamePackets.cs`, `WindowStateManager.cs`, `DynamicServerManager.cs`).
  - **God Object Prohibition:** Classes exceeding 600 lines must be refactored into domain services or partial classes.

### 2.6. Avalonia UI/UX Standards (Sonoko Design System)
- **TitleBar Isolation:**
  - `PointerPressed="OnTitleBarPressed"` MUST ONLY be attached to the dedicated TitleBar header element (`Border` / `Grid`).
  - **STRICT PROHIBITION:** NEVER attach `PointerPressed="OnTitleBarPressed"` to the root window `<Grid>`! Doing so hijacks pointer events from child controls and breaks `ComboBox`, `NumericUpDown`, and context menu popups.
- **Visual Hierarchy & Styling:**
  - Clean light interface with dark console output.
  - Rounded cards (`CornerRadius="6"`, `BorderThickness="1"`).
  - Status badges (`BadgeSuccess`, `BadgeInfo`, `BadgeMuted`).
  - Compact table headers (`Padding="6,4"`) and right-docked scrollbars to prevent text overlap and column clipping.
  - Clipboard support: context menus with TSV export, hex snippet copying, and log copying (`ClipboardHelper`).

---

## 3. Solution Layout Quick Reference

```
Alicia/
│
├── Alicia.slnx                           # Modern XML solution definition (.NET 11)
│
└── src/
    ├── Alicia.Core/                     # Shared protocol contracts, framing & interfaces
    │   ├── Network/
    │   │   ├── CmdId.cs                 # Enum of all Endfield command IDs (1..500)
    │   │   ├── FrameCodec.cs            # 3-byte binary header encoder/decoder
    │   │   ├── GameEnums.cs             # BitsetType, ItemDepotType, SubmitSourceType & error codes
    │   │   ├── INetworkHandler.cs       # Network handler contracts
    │   │   ├── PacketSniffItem.cs       # Packet inspector model + CmdIdHelper (direction-aware & noise filter)
    │   │   └── Packets/
    │   │       ├── CharacterAndSocialPackets.cs # Char/team/equip/weapon packets
    │   │       ├── CsHead.cs            # Protobuf request/response header
    │   │       ├── FactoryAndCraftPackets.cs    # Bag/Depot transfers, quickbar, manual craft & HSFB
    │   │       ├── GamePackets.cs       # Scene, character, movement, bitset & sync packets
    │   │       ├── InventoryAndGearPackets.cs   # ItemBag/Depot sync & modify deltas
    │   │       ├── LoginPackets.cs      # Login handshake contracts
    │   │       └── StoryPackets.cs      # LevelScript, mission, quest, dialog & guide contracts
    │   └── Server/
    │       ├── IServerHost.cs           # Host contract for dynamic server loading
    │       └── SaveBackupManager.cs     # Pre-migration & safety save backups
    │
    ├── Alicia.Server/                   # High-performance server implementation
    │   ├── Config/
    │   │   └── ConfigServer.cs          # HTTP Remote Config server (port 21041)
    │   ├── Data/
    │   │   ├── LevelDataLoader.cs       # Merges *lv_data*.json across scenes
    │   │   ├── LevelDataModels.cs       # Scene, enemy, interactive, NPC & script models
    │   │   ├── MissionConfigLoader.cs   # Loads missions_catalog.json & Quest RewardId
    │   │   ├── PlayerSaveManager.cs     # Per-UID world, inventory, mission, wallet, bitset & script saves
    │   │   ├── PlayerSaveModels.cs      # Save schemas incl. InteractivePropertiesByScene & SavedDynamicParam
    │   │   ├── TableAssetModels.cs      # Typed SparkBuffer JSON table models
    │   │   └── TableAssetsLoader.cs     # Loads SparkBuffer tables (Item, Scene, Enemy, Doodad, Craft, etc.)
    │   ├── Game/
    │   │   ├── BitsetAndMailManagers.cs # 64-bit mask BitsetManager & MailManager
    │   │   ├── GameServer.cs            # TCP Game server host & fault-isolated session loop (port 1337)
    │   │   ├── GameServer.Character.cs  # Character level-up, break & squad sync handlers
    │   │   ├── GameServer.Combat.cs     # Monster/char kill, entity create/destroy, rest/revival, teleports
    │   │   ├── GameServer.Debug.cs      # Live session state_dump.json & /debug/state snapshot builder
    │   │   ├── GameServer.Dispatch.cs   # Command routing, CsMergeMsg, HSFB & leader movement/AOI
    │   │   ├── GameServer.Equipment.cs  # Weapon & equipment puton/putoff handlers
    │   │   ├── GameServer.Gm.cs         # Built-in GM command parser & execution (incl. dump)
    │   │   ├── GameServer.Interactive.cs # Gather/doodads, chests, SubmitItem repairs & interactive props
    │   │   ├── GameServer.InventoryAndCraft.cs # Bag <-> Depot transfers, quickbar, use item & manual craft
    │   │   ├── GameServer.Login.cs      # Login handshake & character/bag/scene sync
    │   │   ├── GameServer.Mail.cs       # Mail read/claim/delete handlers
    │   │   ├── GameServer.Scene.cs      # Scene load finish, story teleports & spawn prep
    │   │   ├── GameServer.Story.cs      # LevelScript, mission, quest, dialog & guide handlers
    │   │   ├── PacketDebugFormatter.cs  # Compact JSON/wire payload formatter for packets_detail.log
    │   │   ├── InventoryManager.cs      # Depots, BagGrids, QuickBar & Validate/Consume across Bag+Depots
    │   │   ├── InventoryManager.Bag.cs  # Bag grid moves, splits & Bag <-> FactoryDepot transfers
    │   │   ├── InventoryManager.Gear.cs # Weapon/gem/equip instance storage
    │   │   ├── LevelScriptManager.cs    # LevelScript states, proximity activation & saves
    │   │   ├── LevelScriptManager.Runtime.cs # Action-graph triggers, property updates & resets
    │   │   ├── LevelScriptGraphExecutor.cs   # EmbeddedActionMap interpreter
    │   │   ├── LevelScriptGraphExecutor.Getters.cs # Blackboard & condition getter evaluation
    │   │   ├── MissionManager.cs        # Episode/mission/quest state machine & CombineCondition eval
    │   │   ├── MissionManager.Items.cs  # Item & interactive property condition evaluation
    │   │   ├── SceneInterestManager.cs  # Spatial AOI visibility, reveal/hide & dead entity pool
    │   │   └── SceneInterestManager.Profile.cs # Save hydration/export incl. per-scene interactive state
    │   ├── HotReload/
    │   │   ├── HotReloadEngine.cs       # Server cluster lifecycle controller
    │   │   └── NonLockingAssemblyLoader.cs # Collectible AssemblyLoadContext
    │   └── ServerHost.cs                # Implements IServerHost for external hosts
    │
    └── Alicia.App/                      # Avalonia 11 desktop GUI
        ├── App.axaml                    # Application resources and Fluent styling
        ├── Controls/
        │   └── TitleBarButtons.axaml    # Window caption buttons (Minimize, Maximize, Close)
        ├── Converters/
        │   └── IntEqualsConverter.cs    # Navigation tab selection converter
        ├── Helpers/
        │   └── ClipboardHelper.cs       # Quick-copy helpers for logs and packets
        ├── Services/
        │   ├── DynamicServerManager.cs  # Non-locking byte-loader & live hot-reload service
        │   ├── SessionLogWriter.cs      # Clean rolling %APPDATA%\Alicia\logs\latest.log writer
        │   └── WindowStateManager.cs    # Window size, position, and maximize state manager
        ├── ViewModels/
        │   ├── MainWindowViewModel.cs   # UI state, log dispatcher, filtered sniffer & CopyBugReport
        │   └── SaveManagerViewModel.cs  # Backup/restore master & named save slots UI
        └── Views/
            └── MainWindow.axaml         # Main dashboard, live console, packet inspector & save manager

├── tests/
│   └── Alicia.Tests/                    # In-repo xUnit suite (ProtoSchemaGuard, TCP roundtrip, E1m2 progression)
│
└── tools/
    └── Alicia.Inspect/                  # Fast CLI asset/quest/scene/proto/lua query tool
```

---

## 4. Verification & Operational Commands

* **Build Solution (Debug, .NET 11):**
  ```powershell
  dotnet build Alicia\Alicia.slnx -c Debug
  ```
* **Launch Server Application:**
  ```powershell
  .\START_ALICIA.bat
  # Or directly:
  dotnet run --project Alicia\src\Alicia.App\Alicia.App.csproj
  ```
* **Hot Reload:**
  When modifying `Alicia.Server` or `Alicia.Core` while `Alicia.App` is running, build `Alicia.Server` (avoid overwriting the running `Alicia.App.exe`), then click **⚡ Hot Reload** in the UI:
  ```powershell
  dotnet build Alicia\src\Alicia.Server\Alicia.Server.csproj -c Debug
  ```
* **Run In-Repo Tests (Proto schema guard + TCP wire roundtrip + E1m2 progression):**
  ```powershell
  dotnet test Alicia\Alicia.slnx -c Debug --no-build
  ```
* **Fast Asset & Protocol Inspection CLI (`Alicia.Inspect`) — prefer this over ad-hoc JSON parsing:**
  ```powershell
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- quest <mission_or_quest_id>
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- scene <scene> --id <objId>
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- scene <scene> --script <scriptId>
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- scene <scene> --near <x> <y> <z> [radius]
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- proto <StructOrCmdId>
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- lua <keyword>
  ```
* **Live State Dump & Detailed Packet Logs:**
  * GM command `dump` or UI button **Dump State** writes `%APPDATA%\Alicia\logs\state_dump.json` (also exposed live at `http://127.0.0.1:21041/debug/state`).
  * **Copy Bug Report** automatically dumps state and copies Console + clean Packets (with `Detail`) + `state_dump.json` + client `Player.log` errors/tail.
  * Previous session logs are rotated to `prev.log` / `packets_detail.prev.log`.
  ```powershell
  Get-Content "$env:APPDATA\Alicia\logs\latest.log" -Tail 120
  Get-Content "$env:APPDATA\Alicia\logs\packets_detail.log" -Tail 80
  Get-Content "$env:APPDATA\Alicia\logs\state_dump.json"
  Get-Content "$env:USERPROFILE\AppData\LocalLow\Hypergryph\Endfield_TAlpha\Player.log" -Tail 100
  ```
* **Smoke Tests (run after Server/Core edits):**
  ```powershell
  dotnet run --project "$env:USERPROFILE\.gemini\antigravity\brain\627e4d63-9ec2-4c26-abf2-27edfd723a05\scratch\E1m2SmokeTest\E1m2SmokeTest.csproj" -c Debug --no-restore
  dotnet run --project "$env:USERPROFILE\.gemini\antigravity\brain\e8ce4552-f863-4472-a56e-514ffad5671a\scratch\StoryProgressionSmokeTest\StoryProgressionSmokeTest.csproj" -c Debug --no-restore
  ```

### Factory quickbar wire layout (verified TAlpha native)

`ScdFactorySyncQuickbar.List` contains 32 flattened entries: 4 bars x 8 slots. Send only `FCQuickBarType.Inner=0` and `Outer=1`; `Max=2` is a sentinel. Native `SyncFactoryContext` reads all 32 entries unconditionally, even though the Lua UI currently opens bar 0 only. Login and GM unlock sync include legacy `SystemType.FacQuickBar=121`. Relay Tower `guide_group_ppole_qkbar` is enabled; never complete it merely because an item was placed in a slot or a building was placed. Live panel, drag and tutorial progression were confirmed on the original client. Details: docs/factory_quickbar_wire.md.

## Continuation rules — updated 2026-11-27

Read the story handoff before continuing gameplay debugging: `Alicia/docs/CONTINUE_STORY.md` from the workspace root, or `docs/CONTINUE_STORY.md` from the Git repository. It records evidence, current progression, known workarounds, localization migration, and uncommitted changes. Treat saved coordinates and timestamps as a snapshot; re-read current saves/logs before modifying anything.

### Prologue activation and progression

- `ActivateServerTriggeredScripts` MUST NOT treat the mere presence of `OnScriptActive` as permission to execute `OnScriptStart`. Scripts with both headers are excluded from this broad activation path. Prologue script 14 is quest-owned (`q#13`); starting it on an unrelated event teleports the player prematurely and can lock input.
- Prologue arena script 10000 may activate only during wave quests `mission_mai_e0m1_q#100..105`, through the shared `CanActivateScript` gate for client requests and spatial activation. Its large ActiveShapeList ranges alone do not authorize combat.
- Do not restore the removed `AdvancePrologueToQuestIfBehind(q#100)` call in `ApplyScriptEffectsAsync`. Starting a script must not silently complete unrelated mission objectives.
- Preserve the actual quest-linked activation of scripts such as 14. Do not globally skip client cutscenes or guides to avoid a freeze.
- Keep the TCP and asset regressions in `PrologueActivationTests.cs`: an early Patriot vista event must not start script 14 or skip q#5, while the legitimate arena/statue stages remain reachable.

### Localization exchange uses Chinese-only ASS (user request, 2026-11-28)

- GUI and CLI use `AssExchange` for export/import and watch `*.ass`. `LocalizationWorkspace.Update` defaults to ASS, layout version 17; catalog grouping version 7.
- Dialogue Text and the main UI source column contain Chinese only, without EN:/CN: labels. English stays in the catalog/manifest for exact EN → RU runtime mappings and original hash validation. Chinese variants of an exact EN duplicate remain visible in one row. Protected tokens occur once and restore the English formatting/parameters; retain them in Russian. Missing Chinese is marked 【中文缺失】, never filled with English. Leave such rows untouched. Chinese reference changes regenerate exports without staling Russian translations. Before replacing active filename mappings, AssOriginalStore pins metadata-stripped translated files to their previous bundle/key and backs up the modified ASS; historical bilingual translations remain importable.
- Translate only Dialogue Text. Preserve Alicia-Bundle/Alicia-File headers, row count, ordering, synthetic times, and AliciaSection separator styles. Name contains the speaker; protected tokens must remain intact.
- Exact duplicate source texts share translation rows within each export partition; preserve all occurrences, contexts and target IDs in the catalog/manifest. Do not normalize similar text.
- Validate source freshness, formatting tokens and batch conflicts. A malformed file must not be partially applied.
- When replacing generated TXT originals, back them up under `backups/before-ass-*` first. Preserve `txt-mapping.json`, translations and the translated directory. TXT APIs remain for compatibility via `UpdateLegacyTxt`.
- ASS manifests/history remain persistent import mappings; do not reset or discard them.
- If an editor removes Alicia-Bundle/Alicia-File, resolve the active mapping by the original ASS filename only. Title may be overwritten or removed. Require an unambiguous filename match and retain all structural/source/token checks.

### Applying translations to the game — agent workflow (user-confirmed 2026-11-27)

When the user asks «применить перевод», «добавить перевод в игру», «вшить перевод» or equivalent, complete the installation, not just ASS import or JSON export. The v2 implementation is confirmed working by the user; fresh runtime evidence showed Loaded=true, KeyHook=true, GetterHook=true, Hits=61. These values and counts are historical evidence, not current-state assumptions.

1. Read `%APPDATA%\Alicia\localization\settings.json` for TranslatedDirectory and ClientDirectory. Default client is `<workspace>\Client`; runtime snapshot is `alicia_ru.json` beside Endfield_TAlpha.exe. The exported database `ru_RU.json` alone is NOT the runtime installation.
2. If the user supplied new ASS files outside TranslatedDirectory, copy them there preserving their original filenames. Back up an existing same-name file before replacing it. Do not rename ASS to match Title: SONOKO can rewrite/remove Title and service comments. Import resolves missing metadata by the original filename only.
3. Use the existing installer, which imports ASS, checks errors/conflicts, builds the runtime snapshot, backs up replaced client files, installs the bundled DLL when needed, and persists the client directory. From the Alicia repository run:

   ```powershell
   dotnet tools\Alicia.TextCatalog\bin\Debug\net11.0\Alicia.TextCatalog.dll install
   ```

   For another client use `install --client "ABSOLUTE_CLIENT_DIRECTORY"`; use `--database` / `--translated` only when the user intends a different workspace. GUI equivalent: «Локализация» → «Применить в игре». Stop and diagnose actual import errors/conflicts; never bypass validation or apply an incomplete broken file.
4. For dictionary-only updates, do NOT rebuild Rust or rescan/regroup all assets. If the installed DLL matches the bundled DLL, installation can update the snapshot while the game runs. The patch reloads it within about 2 seconds; cached/open screens may require reopening, scene reload, or restarting the game.
5. If native source changed or the packaged DLL is missing/stale, first build the patch, then build App and CLI so both package the CURRENT release DLL:

   ```powershell
   cargo build --manifest-path "Patch Client\Cargo.toml" --release
   dotnet build Alicia\Alicia.slnx -c Debug
   ```

   These build commands run from the workspace root. If the running Alicia GUI locks its assemblies, prepare the build and coordinate its restart; do not silently leave the old GUI bundle installed. Before replacing Client/ext.dll the game must be closed. Ask the user to close it if running; never kill their active gameplay. The installer refuses DLL replacement while the game is running. A refused install is NOT a completed update.
6. After a patch update, compare SHA256 of `Client\ext.dll`, `Patch Client\target\release\ext.dll`, and `Alicia\src\Alicia.App\bin\Debug\net11.0\ClientPatch\ext.dll`. All must correspond to the same current build; ensure the CLI's ClientPatch/ext.dll is current too. Preserve version.dll, ru_font.ttf and uid.txt. Old DLL/snapshot backups live under the localization database's `backups/client-install-*`.
7. Verify snapshot mappings for examples from the actual supplied translation. Runtime uses exact EN/CN → RU pairs (`ByText`) plus ID lookup (`ById`). Unambiguous translations propagate to all exact English duplicates without modifying the translator database; known conflicting variants stay ID-specific. Do not introduce substring replacement, fuzzy matching, whitespace normalization, or hardcoded translations for individual game entities.
8. The user performs live game checks. Do NOT automatically launch/play the game or change saves/quests for localization testing. Give one concrete example to check (e.g. Perlica → Перлика / Wulfgard → Вульфгард for the NPC names file). Read fresh `Client\alicia_localization_status.json` after their run: verify ProcessId belongs to the current game process, PatchVersion=alicia-localization-v2, Loaded=true, expected Entries, empty Error and increasing Hits. A stale status file or Loaded=true with zero hits is not proof of displayed translation. Distinguish «installed» from «confirmed in game» in the response.
9. Report actual installation result and any needed restart/reopen action concisely. If the user wants to disable the translation, GUI «Отключить перевод» or CLI `disable` emits an empty snapshot and preserves ASS, mappings and saved translations. Never clear the profile/catalog/mappings or regenerate sources merely to install a translation.

### Working state and diagnostics

- Do not edit live session saves: disconnect first, back up the affected state, and repair only the affected step. Do not reset the profile or auto-complete a quest without an explicit reason and the user's authorization.
- Prefer fresh saves, detailed packets and the existing `Alicia.Inspect` CLI before guessing at protocol/UI logic. `state_dump.json` can be stale; check its timestamp.
- Optional native metadata/code collector: `tools/Alicia.NativeDiagnostics/README.md` in the repository. It is not an always-installed debugger. Close the game before replacing/restoring the client loader and restore the original after diagnostics.
- Distinguish test success from live client confirmation. Quickbar panel/drag/tutorial is confirmed; subsequent power-link progression still needs live verification.
