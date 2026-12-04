> Historical snapshot from December 4, 2026. Current instructions are in the [repository guide](../../AGENTS.md).

# Repository Instructions for AI Assistants: Alicia Server Framework

Welcome to the **Alicia** repository. This document defines the operational context, architecture, design principles, protocol invariants, and AI ergonomics for the **Alicia** private server emulator for *Arknights: Endfield* (Alpha version).

This project strictly adheres to the modern C# / Avalonia engineering principles pioneered in the **Sonoko** framework.

For gameplay work, first read [the gameplay handoff](../CONTINUE_STORY.md) for the current verification status, then [the subsystem map](../CURRENT_GAMEPLAY_STATE.md) for known limits and source audits. Read **Gameplay diagnostics: required evidence and known client contracts** below before gameplay/client debugging. Use the [diagnostics runbook](../RESTORATION_TOOLS.md) to capture and replay failures. The [archive](README.md) preserves earlier handoffs and investigations as historical evidence.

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
     * `UnlockArea` contains actual `SceneAreaTable.areaId` values (e.g. `areaId101`, `areaId201`), never scene names. Preserve later scan/UI gates; entering a map does not unlock every division.
     * Must include `SelfInfoReason = 0` (`EnterScene`).
     * Ordinary maps include `Empty = new SceneImplEmpty()` (tag 12); an active Rift uses the mutually exclusive original `Dungeon` (tag 11), never both.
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
   * `CsMoveObjectMove` carries both leader and monster/NPC positions. `interest.Position`, AOI streaming, and proximity `LevelScript` triggers MUST ONLY track `m.ObjId == interest.LeaderObjId` — **STRICTLY PROHIBITED:** never fall back to `req.MoveInfo[0]`, or patrolling monsters will hijack player coordinates and corrupt the saved world state.
5. **LevelScript Gating, Cutscene & NPC Talk Invariants:**
   * All proximity script checks (`HandleMoveObjectMoveAsync`, `HandleLevelScriptEventTriggerAsync`, `SyncActiveQuestRequirementsAsync`) MUST pass `interest.Missions.IsQuestProcessing` so `CheckMissionQuestIdIsProcessing`-gated scripts (e.g. `map01_dg001` script `10002` for `q#810`) do not fire prematurely and stall in `Active`.
   * Do NOT skip client-cutscene scripts globally in `ActivateEligibleProximateScripts` (`map01_dg001` gate script `10001` relies on server `ScSceneLevelScriptStateNotify(..., Active)`).
   * Once one-shot gate/arena scripts are completed (`[19, 10000, 13]` in `map01_dg003` past `q#13`, `10001` in `map01_dg001` past `dlg_teleport` / `q#8`), keep them `Disabled` across `SetClientActive`, `CommitCacheStep`, and `HandleResetLevelScriptAsync`.
   * NPC talk-gating scripts (`NpcSetCanTalk` driven by blackboard bools defaulting to `false`, such as `map01_lv001` `20004` `canQinjcTalk`, `20006` `cantTalk`, `20007` `canworktalk`) MUST be synced via `SyncMissionNpcTalkProperties` both in `PrepareSceneForActiveQuests` (before `ScSelfSceneInfo`) and on quest transition via `ScSceneUpdateLevelScriptProperty`.
6. **Bitsets, Region Map & Persistent Interactive States:**
   * `BitsetManager.BuildSyncPacket()` MUST pack bits into 64-bit bitmask words (`List<ulong>` with `1UL << (bit % 64)`), and `BitsetType.LevelHaveBeen (12)` MUST include `CurrentSceneId` (e.g. `21` for `map01_lv001`) so `RegionMap` opens during `mission_mai_e1m2_q#53`.
   * Per-scene interactive properties (`WorldSaveState.InteractivePropertiesByScene` in the world save domain, including `id=246 int_campfire is_enabled`, `70708/70711/70712 int_fixable_battary is_broken`, chests) MUST persist via `SavedDynamicParam`, hydrate in `LoadSaves` / `TransitionToScene` / `InitializeScene`, and merge `lv_data` defaults with `TryAdd` so saved overrides are never overwritten.
7. **Bag, Depot, Manual Craft, SubmitItem & Sniffer Invariants:**
   * `InventoryManager.ValidateAcrossBagAndDepots` & `ValidateMaterials` MUST include `MissionItems` (`Depot[5]`), and `QuestDefinition.RewardId` from `missions_catalog.json` auto-grants rewards on quest completion (e.g. `reward_quest_e1m2_bfix` on `mission_mai_e1m2_q#71`).
   * `CsSceneSubmitItem` (`src=2` on `int_fixable_battary` / `submit_id`) must set `is_broken = false`, push `ScSceneUpdateInteractiveProperty`, commit the world save domain, and run `ProcessInteractivePropertyChangedAsync` so multi-entity `CombineCondition` AND objectives (`0..3` in `q#74`) advance; `mission_mai_e1m2_q#75` (0 objectives) completes on `dlg_e1m2q7` / `dlg_e1m2q7_2`.
   * Bag/Depot/ManualCraft/FactoryHS RPCs (`CsItemBagFactoryDepotToBagGrid`, `CsItemBagBagToFactoryDepot`, `CsFactoryHsFb` -> `ScFactoryHs`) MUST reply with `head.UpSeqId` and mark `IsPacked = false` where `proto_reference.rs` specifies `packed = "false"`.
   * Packet Sniffer MUST resolve command names directionally via `CmdIdHelper.ResolveName("IN"/"OUT", cmdId)` (`Cs*` vs `Sc*`) because `CmdId` enum values overlap across directions.

### 2.4. State persistence

- Store app settings separately, including window metrics in `%APPDATA%\Alicia\window_state.json` via `WindowStateManager`.
- Commit related gameplay domains together in `profile.alice`. Validate size, schema and checksum before using a snapshot. Stage a unique temporary file on the same volume and flush it before replacement. Preserve the previous archive if the commit fails.
- Keep authored interactive defaults in runtime. Persist explicit overrides, including values that intentionally restore an authored default. Diagnostic checkpoints retain the runtime properties needed for replay.
- Coalesce live factory simulation (machines, belt cargo, warehouse and power reserve), player transform, tracked mission and quickbar position by profile. Flush the pending fields together at the five-minute checkpoint or in the next explicit transaction. Explicit domains supersede queued values for those domains, and restore discards the full queue. Item/currency transactions and quest progression retain their immediate commit semantics. Clean disconnect and server stop flush the active profile. A manual backup must report a failed active-profile flush. Automatic checkpoints copy changed committed archives to a bounded ring; protected slots are excluded from rotation.

### 2.5. AI & LLM Ergonomics ("Goldilocks Zone" 150 – 400 Lines per File)
- ⚠️ **MANDATORY FILE SIZING & SINGLE RESPONSIBILITY PRINCIPLE (SRP):**
  - All source files, handlers, and view models must target the **150 to 400 line band**.
  - **Key Benefits:**
    1. **100% Single-Call Context (`read_file`):** Files fit into a single tool invocation without truncation.
    2. **Surgical Diff Modification (`edit_file`):** Prevents search-target ambiguity and collateral damage.
    3. **Domain Cohesion:** Each class owns a single distinct responsibility (e.g. `GamePackets.cs`, `WindowStateManager.cs`, `DynamicServerManager.cs`).
  - **God Object Prohibition:** Classes exceeding 600 lines must be refactored into domain services or cohesive modules.
  - **No Micro-`partial` Fragmentation:** Strictly forbidden to add new small `partial class GameServer` / `SceneInterestManager` / `MissionManager` fragments for new features. Implement new features as standalone domain services or handlers (under `Game/Services/`, `Game/Handlers/`, `Game/Factory/`, or `Game/State/`) with explicit dependencies (`IServerTransport`, `SessionContext`, `ISessionEventDispatcher`) rather than accessing private `GameServer` or `SceneInterestManager` fields.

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
    │   │   ├── LevelDataLoader.cs       # Merges *lv_data*.json across scenes & sets LvEntityBase.SourceFile
    │   │   ├── LevelDataModels.cs       # Scene, enemy, interactive, NPC & script models
    │   │   ├── MissionConfigLoader.cs   # Loads missions_catalog.json & Quest RewardId
    │   │   ├── PlayerSaveManager.cs     # Per-UID world, inventory, mission, wallet, bitset & script saves
    │   │   ├── PlayerSaveModels.cs      # Save schemas incl. InteractivePropertiesByScene & SavedDynamicParam
    │   │   ├── ReconstructedPopulation.cs # Reconstructed NPC population & SourceFile/area disambiguation
    │   │   ├── TableAssetModels.cs      # Typed SparkBuffer JSON table models
    │   │   └── TableAssetsLoader.cs     # Loads SparkBuffer tables (Item, Scene, Enemy, Doodad, Craft, etc.)
    │   ├── Diagnostics/                 # RestorationIndex, StoryIntegrity*, StoryWalkthrough*, ContentAudit* & NpcLifecycle*
    │   ├── Game/
    │   │   ├── BitsetAndMailManagers.cs # 64-bit mask BitsetManager & MailManager
    │   │   ├── SessionContext.cs        # Explicit transport/session context & ISessionEventDispatcher
    │   │   ├── GameServer.cs            # TCP host, lifecycle, backup/restore & ISessionEventDispatcher bridge
    │   │   ├── GameServer.Combat.cs     # Monster/char kill, revival, rest & teleports
    │   │   ├── GameServer.Debug.cs      # Live session state_dump.json & /debug/state snapshot builder
    │   │   ├── GameServer.Dispatch.cs   # Command routing, CsMergeMsg & HSFB
    │   │   ├── GameServer.EntityLifecycle.cs # Dynamic entity creation, reset & enter notifications
    │   │   ├── GameServer.Gm*.cs        # Built-in GM command parser, dispatch & heal helpers
    │   │   ├── GameServer.InventoryAndCraft.cs # Bag <-> Depot transfers, quickbar, use item & manual craft
    │   │   ├── GameServer.LevelScripts.cs # Client LevelScript activate/property/event handlers
    │   │   ├── GameServer.Login.cs      # Login handshake & initial player/bag/scene sync
    │   │   ├── GameServer.Mail.cs       # Mail read/claim/delete handlers
    │   │   ├── GameServer.Recording.cs  # Diagnostic session packet & state recording
    │   │   ├── GameServer.Replay.cs     # Deterministic session replay engine
    │   │   ├── GameServer.Scene.cs      # Scene load finish, story teleports & spawn prep
    │   │   ├── GameServer.Transport.cs  # Leader movement, AOI & proximity LevelScript dispatch
    │   │   ├── Factory/                 # Cohesive factory command, logistics, craft/tech & sync services
    │   │   │   ├── FactoryCommandHandler.cs
    │   │   │   ├── FactoryCraftAndTechHandler.cs
    │   │   │   ├── FactoryLogisticsHandler.cs
    │   │   │   └── FactorySyncAndSimulationService.cs
    │   │   ├── Handlers/                # Standalone packet/command domain handlers
    │   │   │   ├── CharacterProgressionHandler.cs
    │   │   │   ├── DialogAndGuideHandler.cs
    │   │   │   ├── DungeonHandler.cs
    │   │   │   ├── SquadAndEquipmentHandler.cs
    │   │   │   └── WorldInteractionHandler.cs
    │   │   ├── Services/                # Standalone cross-cutting domain services
    │   │   │   ├── BarrierVisibilityProjection.cs
    │   │   │   ├── ConsoleDoorStateService.cs
    │   │   │   ├── ProgressionArchiveService.cs
    │   │   │   ├── QuestActorStartupService.cs
    │   │   │   ├── QuestSyncService.cs
    │   │   │   ├── StoryProgressionService.cs
    │   │   │   └── WorldMechanicsService.cs
    │   │   ├── State/                   # Extracted sub-states composed by SceneInterestManager
    │   │   │   ├── CharacterRosterState.cs
    │   │   │   ├── EntityDemandAndJournalTracker.cs
    │   │   │   └── EntityVisibilityTracker.cs
    │   │   ├── PacketDebugFormatter.cs  # Compact JSON/wire payload formatter for packets_detail.log
    │   │   ├── InventoryManager*.cs     # Depots, BagGrids, QuickBar, Gear, Processor & Factory storage (4 files)
    │   │   ├── LevelScript*.cs          # LevelScript states, proximity activation & EmbeddedActionMap interpreter
    │   │   ├── MissionManager*.cs       # Episode/mission/quest state, progression, conditions & reconciliation (6 files)
    │   │   └── SceneInterestManager*.cs # Spatial AOI coordination, saves & interactive/dungeon facade (3 files)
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
        │   └── SaveManagerViewModel.cs  # Backup and restore for manual and automatic slots
        └── Views/
            └── MainWindow.axaml         # Main dashboard, live console, packet inspector & save manager

├── tests/
│   └── Alicia.Tests/                    # In-repo xUnit suite (ProtoSchemaGuard, TCP roundtrip, E1m2 progression)
│
└── tools/
    └── Alicia.Inspect/                  # Fast CLI asset/quest/scene/proto/lua/content-audit/discover/npc-lifecycle tool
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
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- content-audit <output_dir> [--kind all|missions|scenes|scripts|dialogs|tables] [--filter <substring>]
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- discover <query> [--depth <1..4>]
  dotnet run --project Alicia\tools\Alicia.Inspect\Alicia.Inspect.csproj -c Debug --no-build -- npc-lifecycle <scene|all> [--output dir]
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

Full factory contexts must carry epoch-millisecond Tms from the same DiagnosticExecution clock as modify packets. Context sync calibrates the regular factory timer; Manager.Tick processes queued changes using the separate HG timer, so zero context time alone does not prove stalled rendering. FCMeshType.Rect uses exactly two inclusive opposite corners, not polygon vertices: width/height are abs(delta)+1. Serialize existing saved buildings through the common builder; do not edit saves or synthesize scene interactive actors to compensate for rendering failures. TAlpha selects the fallback wire world test01 for the five authored non-main factory regions. Full contexts/deltas must project their scene-tagged nodes into that world, while server logical-region validation and power remain separate. Never map an inbound test01 operation unconditionally to the home map; resolve the current scene. Evidence: docs/audits/investigation-e1m5/CONSTRUCTION.md.

## Continuation rules — updated 2026-11-28

Treat saved coordinates and timestamps in the handoff and audits as snapshots. Re-read current saves and logs before modifying gameplay state.

### Prologue activation and progression

- `ActivateServerTriggeredScripts` MUST NOT treat the mere presence of `OnScriptActive` as permission to execute `OnScriptStart`. Scripts with both headers are excluded from this broad activation path. Prologue script 14 is quest-owned (`q#13`); starting it on an unrelated event teleports the player prematurely and can lock input.
- Prologue arena script 10000 may activate only during wave quests `mission_mai_e0m1_q#100..105`, through the shared `CanActivateScript` gate for client requests and spatial activation. Its large ActiveShapeList ranges alone do not authorize combat.
- Do not restore the removed `AdvancePrologueToQuestIfBehind(q#100)` call in `ApplyScriptEffectsAsync`. Starting a script must not silently complete unrelated mission objectives.
- Preserve the actual quest-linked activation of scripts such as 14. Do not globally skip client cutscenes or guides to avoid a freeze.
- Keep the TCP and asset regressions in `PrologueActivationTests.cs`: an early Patriot vista event must not start script 14 or skip q#5, while the legitimate arena/statue stages remain reachable.

### Localization

The localization studio, library, CLI, tests and database were extracted to sibling
`../Alicia.RuTrans/`. Read its AGENTS.md and docs/LOCALIZATION_RULES.md for studio
work. This server keeps only Services/GameLanguagePreferences and its ru/en selector;
do not add a dependency on the studio or open its translator database from the server.
`localization-workspace.extracted-*` is a frozen backup, never an active database.
Installed dictionaries and diagnostic DLLs remain untouched by this extraction.

### Gameplay and operating rules

- PRTS: entry8/unread9, parent10 and terminal11 use original prts_collect_id/prts_first_lv_id/prts_terminal_content_id namespaces. Login and actual narrative collection reconcile known source actor prts_id only when is_collected=true; literal UnlockPrts effects/explicit terminal links also unlock. Never infer archive completion from map presence or replay arbitrary story graphs.442 clears only unlocked unread9;443 records known unique tab11 and only explicit linked entries. Preserve read/history state and rollback failed bitset saves before notifications.61records catalog,41actorbindings; unbound unlock producers remain partial. Details: docs/audits/PRTS_ARCHIVE.md.

- Boss defeat: real first CsSceneKillChar transition dispatches OnAnyEntityDie after updating dead state. GetCurSquadAllDead reads the selected team (not reserves); empty/unknown members/state block, never mean all dead. Preserve character-vs-level entity kind in comparisons, including equal numeric IDs. Original death graph opens Quarry walls; no fake End, boss kill, quest completion or global encounter reset. Narrow legacy Enabled or prepared-Active/outside/unstarted retry recovery is source-proven and preserves timeline/quest/kill history. Details: docs/audits/BOSS_RETRY.md.

- Gear slots: original UI Hand0/Body1/Kit2/3 differ from Equip.partType Body0/Hand1/EDC2 and Item.showingType8/9. Use EquipmentSlots for grants, craft and puton validation; zero is Gloves, never an unspecified slot. Honor both Kit slots and remove an old owner binding by old slot/item identity before assigning the requested slot. Normal-login ReconcileEquipmentSlots repairs known legacy bindings before100/60, preserves items/attributes/valid Kit choice, and returns conflicting extra pieces to gear depot without loss; generic LoadFromSave stays faithful.51 validates original minWearLv and character. Paper UI calculates instance modifiers locally; do not blindly double-add gear to server stats. Evidence: docs/audits/EQUIPMENT_SLOTS.md.

- Character Auto Fill may include current-stage EXP card rows with omitted count0 (real stage1 request sends2_2=0,2_1=166,2_3=0). Validate original ID/stage/EXP first, then ignore zero rows for aggregation/consumption; require at least one positive row. Keep negative/unknown/wrong-stage/overflow/insufficient-card or gold rejection atomic. Do not grant missing materials or relax stage gates to mask the request-shape defect. Exact request and cap/cost/persistence regression: docs/audits/CHARACTER_AUTOFILL.md.

- Item encyclopedia: derive Wiki2/UnreadWiki3 from original wiki_id namespace and real FoundItem1 discovery, never item_id numeric identity or all recipes. Normal login/inventory reconciliation preserves read/history state and rolls back failed bitset persistence;291 item unlock validates discovery,292 removes only existing unlocked unread bits. Alpha item_obtain_gather_001.mapId is empty: Source navigation is a separate, explicitly reconstructed client link to existing west Hub Base landmark camp_lv001_61, retaining HasMarkIcon/cinematic/dungeon gates. It represents the region, not an exact spawn for all six mushroom/seed items sharing the row. Do not invent server Source RPCs or unlock hidden map points. Evidence/deployment boundaries: docs/audits/ITEM_SOURCE_NAVIGATION.md.

- Revival/rest25 must include PackedLevelScripts with current saved properties: native22A6810 calls OnLevelReviveOrRest2691950 and schedules local Enabled→Active recovery. After squad119, only transient interactive presentation is invalidated22 before25; checkpoint AOI re-enters eligible surviving actors21 after30 with saved properties. Preserve death/Hide/reveal/script/quest/inventory state and enemy/NPC membership, no global script restart or forced encounter completion. Existing checkpoint/50% ratio unchanged. Native evidence, report188 and repeated two-map regressions: docs/audits/REVIVAL_SCENE_RECOVERY.md. Actual local model callback/all-map confirmation remains separate.

- ActiveShape prepares a spatial script; it does not authorize OnScriptStart before StartShape. All startup entry paths use the current leader position; a prepared Active script may execute its pending original Start once on actual entry. Preserve Active-only mechanism initialization. PreStartBattleBarriers repairs source-false walls of unstarted/outside/initial-property owners with literal Start-on/End-off and no foreign graph references. A progressed Enabled or prepared-Active (InitialStartExecuted=false) retry additionally requires a source-proven all-squad-death opening chain and Start-only literal closing writers; other progressed/started/inside/unknown cases retain walls. No fake End, battle completion, boss respawn or global deletion. Source/normal-load regression and remaining callback limits: docs/audits/QUARRY_BATTLE_START.md.

- Property feedback: ScriptEvent.OnPropertyChanged (_propertyKey, script owner) and EntityEvent.OnPropertyChanged (_propertyPath, actual actor/list) are different subscribers despite the shared short name. Never wildcard an unresolved blackboard target list or coerce integer stage values to bool. Repeated typed values are not new changes; preserve correlated94→28/ClientOperate=true ACK (native handler skips it), publish only changed false corrections, persist script effects independently. Exact Quarry loop evidence and source-callback convergence regression: docs/audits/QUARRY_SWITCH_FEEDBACK.md. Full callback scheduling/old-value/nested property forms remain partial.

- Spatial mechanisms may have only OnScriptActive and a StartShape (Quarry11/12). ActivateEligibleProximateScripts accepts that root only when no root OnScriptStart exists, preserving spatial/quest/Disabled/dialog/phase guards. Native CollectInteractiveSpawnData2659200 gates owned actor start through AllowEntityToStart268FC10 (runtime6/7); server streamed=true does not prove a visible initialized model. Do not compensate by replacing templates, changing collision or force-showing all actors. SetTargetPropertyInt supports literal local target/single-key/literal integer only; unsupported dynamic/nested forms block. Client owns platform motion; generic callbacks/chained property scheduling remain partial. Evidence: docs/audits/QUARRY_SPATIAL_MECHANISM.md.

- TP points: original map UI requires Campfire MarkState.Active2 (Inactive1 is Track only); Map teleport reason0. A real int_campfire/activate must persist is_enabled and publish45 for its original scene+logicId+mark_id binding. Login44 projects all opened points from per-scene saves, including foreign maps; never unlock every visible icon or trust request mark_id/client101. Original TeleportToEntity resolves authored level transform/property overrides without destination AOI. Cross-map103 still requires24→88→25; no mission auto-travel. Current14 original map bindings; no invented mark for missing exports. Evidence: docs/audits/TELEPORT_POINTS.md.

- Sector Relay Tower: source building category19 maps to FCNodeType.PowerGate20, not PowerPort19. Original int_fac_power_gate_1 + DP InstKey select the source level endpoint. Earlier Hub Base gate2 placement is user-approved reconstruction from cameras40001/40002 and height anchor40040. Current all-map restoration covers all8original reciprocal endpoints on5factory maps: seven additional positions are explicitly reconstructed beside unique source int_teleport_zone exits using outLinkDirection/floor anchors, not original server coordinates. Preserve existing configured/saved towers except explicit ReconcilePlacement correction: only exact InstKey/template/actor and immutable PowerGate20 may update saved position/grid/direction. User corrected Quarry gate2 to hero20eb0e38 position501.84677/138.65918/326.0889 (grid502/326); old elevated placement superseded. Never generalize transform overwrite to player buildings/unflagged presets. Model/floor alignment on each map remains pending. Restore-SectorRelays.cjs rejects ambiguous/missing identities/peers/anchors; do not invent towers on other maps. No PowerGate component payload exists in exported enums; do not invent StablePower generation or claim cross-map transfer restored. Stable bootstrap preserves player IDs. See docs/audits/SECTOR_RELAY_TOWER.md.

- Reviewed repaired-base phase exception (user requested): original scene5 emits MoveSneak on e1m3 completion/reconnect; its server implementation is missing. Explicit reconstruction retires only map01_lv001/70004 and its21owned objects after mission_mai_e1m3 state3. Share script-state/activation and AOI/create/reveal/reset gates; preserve normal mobs, Qin, checkpoint properties and other maps. A queued reason1 origin reset is ACKed at the unchanged current transform, never applied to world0. Do not generalize this to every completed-mission script/NPC or claim original MoveSneak relocation recovered. Active-stage missing checkpoint streaming remains separate. Evidence: docs/audits/STEALTH_SCENE_PHASE.md.

- Mission acceptance is not scene travel: Mission.SceneId is principal-map metadata; early objectives may remain on the previous map (e2m1 Qin40037 at Hub Base before q#004 quarry entry). Never infer transport from a newly accepted tracked mission's different SceneId or from CheckPlayerInMap alone. Keep explicit client/script travel, reviewed TravelStages and the narrowly guarded existing e0m1→e1m1 post-FMV compatibility handoff. Details: docs/audits/MISSION_ACCEPTANCE_TRAVEL.md. Do not move already misplaced live characters or roll back their quest state automatically.

- Factory technology: full200.Stt and204 deltas must project only original FactorySTTree node IDs, saved unlock state and real condition values/flags.211 research commits costs/rewards/blueprint/unlock in one inventory transaction before success; retry/reconnect never grants twice. CheckUnlockTech reads the saved set through original PropertyKey, never fake guide completion. Basic FAC504 counts placed miner_1, not inventory beacons; unrelated native CheckInPowerMinerCount is6010. Preserve pre-node AND previous-layer gates.501 blueprint actions and the exact 2004 FacConveyor action on tech_tundra_2_belt_1 are implemented. Other 2004 actions, 511 production predicates, and 502/3000/5001/special actions remain fail-closed. Do not label the whole tree restored. Evidence: docs/audits/FACTORY_TECHNOLOGY.md and docs/CONTINUE_STORY.md.

- Read docs/CONTINUE_STORY.md first; it is the current handoff. docs/archive/ holds historical evidence, never current instructions. Re-read live saves/logs before changes; coordinates and quest stages are snapshots.
- User controls the game and Hot Reload. Do not launch/play the game, press Hot Reload, kill processes, reset the profile, skip guides or complete quests to bypass failures. Preserve unsaved translation replies before requesting an editor restart.
- Do not edit live saves. For an authorized targeted repair, disconnect first and back up affected files. Keep gameplay saves, localization data and native loader backups separate.
- Prefer Alicia.Inspect, fresh /debug/state, detailed packets and current client errors. Stale state_dump.json and old process logs are not current evidence.
- Server can be built with Alicia running; Core changes require closing Alicia, rebuilding the solution and relaunching. Native diagnostics are optional: tools/Alicia.NativeDiagnostics/README.md. Close the game before replacement. The user explicitly requested keeping the current read-only collector installed for continuing client debugging; preserve its verified rollback and do not remove it automatically.
- Blueprint unlocks follow original manualCraftData.itemId links from owned type12 items. Sync formula205 + commit202 before accepting the related guide; do not grant tutorial materials or bypass guide completion.
- Tree drops use Doodad.TreeTable.breakedDropRewardId, not guessed reward names. Grant actual wood into the bag and evaluate inventory conditions.
- Cross-map CsSceneTeleport resolves the target numeric scene ID, uses TransitionToScene, persists world and sends ScEnterSceneNotify. Wait for CsSceneLoadFinish before streaming destination entities/evaluating map-entered quests. Preserve request UpSeqId, destination transform, local teleports and per-scene properties.
- Barrier70793 recovery follows original map01_lv001 script5 and completed e1m4 q#13. Disabling it does not hide GroupCar; that decoration action remains unimplemented. Do not globally remove barriers.
- Report tests separately from actual client confirmation. The unresolved destination spawn issue is documented in the handoff; do not modify saves to hide it.

### Script graph audit and runtime events

- Completed pure dialogue triggers: LevelScriptManager.DialogOwnership classifies only the entire graph consisting of a single literal terminal StartDialogAction under OnScriptStart plus optional empty OnScriptActive. Exactly one nonhidden/nonoptional quest with a direct CheckTalkFinish objective on the same map must own it. Before/current/after quest gating uses shared quest state; completed owner retires the script before packed scene sync, blocks client reactivation/cache/force and runtime start paths, persists existing Disabled state. No dialogue-ID/script-ID allowlist; currently only map1/20009/dlg_e1m2q1 qualifies. Mixed graphs, event subscribers, branching, repeatable/ambiguous dialogues remain unchanged; this is NOT all-cutscenes-once restoration. Details CONTINUE_STORY. Never globally disable scripts from merely having a dialog or mark current quests complete to suppress old scenes.

- **Hub Base return / PAC start:** reviewed `TravelStages` in mission-routes.json explicitly links active e1m8 b56dc3/map-enter objective to completed9058d4/dialogue and source map2 -> map1. This is a reconstructed missing travel producer, NOT a generic teleport for every CheckPlayerInMap or a recovered original server action. Use destination Scene.playerInitPos/Rot (469,107.11,217.83/60deg), preserve current team/liveHP/SP. Emit real scene-enter lifecycle, wait target SceneLoadFinish before satisfying the map goal; resume persisted waiting intent after source-map reconnect handshake. No GM teleport, fake map completion, old-dialog replay, live-save edit or team override. Source/capture/video limits: mission-sequence/e1m8-return-evidence.json and CONTINUE_STORY.
- PAC e1m10 now has a reviewed route preserving original main10,20,30,40 and sole hidden21 submit condition after10. The strict source-empty-entry generator may admit a linked-hidden first entry ONLY when explicit reviewed route preserves exactly its original nextHiddenQuestNum hidden successors; runtime rechecks that exact set. Unresolved hidden groups remain blocked. Current6source-verified setup entries; hidden submit remains incomplete and real Qin dialogue/side-mission gates remain. Other unknown mission routes are not globally sorted or declared restored.

- **Latest user decision supersedes the exact-only boundary for e1m7:** user says the five-enemy objective never appears in Kyostin's alpha video and explicitly requests restoring it logically. They confirm the post-boss survivors -> parts chest -> Valley Pass -> e1m8 route, and want hidden content preserved. Embedded `mission-routes.json` is reviewed RECONSTRUCTION, not original graph proof: q0,q1,q2,q3,q4,q5,q6,q7,q8,q10,q11; all14 original quests classified (11main/3branches), no source dictionary edits/ID sorting. Generic route executor supports independent real-condition branches; original wait/radio q2_2 runs on client, is not auto-completed. Actionless no-HUD observer q#70ce10 is evaluated on server, sends actual completion, and does not compete for the client's main HUD while Processing. Actual branch completion persists as existing SavedQuest/state3; parallel positions never imply main progress. No live-save migration, historical kill credit, respawns or claimed all-map sequence recovery. Other missions retain legacy ordering until separately reviewed. See mission-sequence/e1m7-observations.json and CONTINUE_STORY for verification/current client status.
- Source-verified actionless first entries now admit trigger1 as well as4, with the same original all-ports/no-header/no-objective/no-reward/no-failure/no-requirement/no-hidden-group guards and an exact trigger match in generated evidence. This covers e1m8's real empty first entry; arbitrary empty/wait/dialog stages remain gated. Regenerate via Restore-MissionEntries.cjs; current5 verified entries, not the old3 count. Original scene and successor guards remain.

- **User decision after lateq2 (2026-11-29):** user REJECTED historical-death reconstruction, asked for exact original ordering and will roll back the save themselves. Do not implement/enable that credit, edit/restore live saves, respawn targets or treat guessed numeric sorting as authorization. Full inventory now docs/audits/mission-sequence/MISSION_SEQUENCE_INVENTORY.md +JSON:28originalepisodes/164catalogmissions/139originalmissionassets/1143questplacements.56catalog-vs-originalmembershipindex orderdisagreements; Index is ownership mapping, NOT a proven succession graph. OriginalQuestInfo fields lack successor/predecessor list; nativeSucceedQuest22D0F90 onlydeactivatesconditions,doesnotselectnext. Exactoriginalservertransitionchain is stillunrecovered. Do not claim "all mission order known" from either dictionary. Audit-MissionSequence.cjs reproduces inventory without gameplay; preserve distinct evidence layers.

- **Late killobjective trap/current known limit:** e1m7_q2 has original muteTrack=true/noTracking, so no marker is authored; catalog IsUseCurrentScope is a MISNAMED Objective.muteTrack flag, NOT permission to grant historicalkills. KillSpecificEnemy source1033 requires5of8 >= onmap2, oldcatalog0/emptyscene/runtimecandidatecount demanded8. General Restore-KillConditions.cjs+embeddedhashboundKillConditionEvidence restores13knownliteralconditioncounts/scenes,unknown/dynamiccomparersstayfindings. Runtime targethelpers nowuseexplicitpositive threshold,notcandidatecount. Details KILL_OBJECTIVE_LATE_ACTIVATION.md.
- Fixing catalogownership exposed old dictionary-order progression: q2 activatesafterq11,3targetsalreadydead/only2authoredsurvivors. Current0/5 is NOT resolved by countfix/HotReload/goingback. Do notrespawn/creditdead/skipstage/sortquestIDs bynumber; originaldependencychainnotrecovered. Existing IsUseCurrentScope mustnotbeused ashistoricalcreditrule. Userrequestedpreservestorygates/noautoquestcompletion; anygeneral historicalkillreconstruction requires an explicit policy review. Prior ownership tests validateddefinitions,notfulloriginal questorder; do not claimotherwise.

- Boss aftermath/empty dialog stages: do NOT skip merely because objectives=[] or because the boss died. Original e1m7q7 is OnStart→terminal literal StartDialogAction(dlg_e1m7q7); real341 finished but missingcatalog completionlink stalled it. General Restore-MissionDialogCompletions.cjs scans139retained originals, allows only singleport0/singleterminal literal dialog/nootherports/waits/branches/continuations. Embedded mission-dialog-evidence.json cataloghash guards; currentone new verified mapping. Shared ResolveCompletionDialog uses declared/acceptedowner, existingcatalogCompletionDialogIdpriority, scene/stage guards; actual341/131first→normalquestadvance, preparedrequiredparticipants. Newlyacceptedstage cannot be completedbythesameevent. Unknownchains remainunknown; no all-empty skip or invented completion. Regeneration/evidence/tests/current-save limit docs/audits/BOSS_DIALOG_COMPLETION.md.
- Already-stalled live q7 finished its dialog before the fix. Offline replay can prove corrected handling of that old event but cannot repair the live session. UserHotReload/reconnect then observe originaldialogrestart/finish; do not replaylogsintolive or GMcomplete. If originalclientdoesnotrerun, freshreport+boundedrecoveryinvestigationrequired. No claimlivefixedbeforecheck.

- **Quest ownership is catalog membership, never an ID separator/prefix.** MissionConfigLoader indexes declared owners; MissionManager.ResolveQuestOwner/ResolveQuestDefinition disambiguates duplicated IDs using the player's accepted active mission, unique-known fallback; two active owners stay unknown. Use this for progression/definitions/requirements/completed-state/cleanup/debug. Current1143placements include168non-`_q#` forms and20duplicate alias IDs. Remaining importer `_q#` parsing is legacy OrdinalKey, not ownership. Do not reintroduce string-split inference for q0/q1/#30/#q2/_q2_1.
- **Actionless setup entries use generated original-source evidence, not another manual quest-ID exception.** Restore-MissionEntries.cjs scans all original first-visible entries/all client ports, strict no-actions/no-globalheaders/no-objectives/no-requirements/no-reward/no-hiddengroup/nonterminal guards. Embedded mission-entry-evidence.json covers3verified entries across map2/map5; catalog SHA must match or fail closed. Runtime guards remain; dialogs/waits/unknown/hidden-container stages are NOT skipped. Regenerate from retained docs/audits/mission-entries/source using the command in docs/audits/MISSION_ENTRY_OWNERSHIP.md, then rebuild Server.139original missions retained/25unavailable; absence of source is unknown. This supersedes the handwritten e1m6/680ddd entry exception, preserves the separate proven e1m5 audio/radio case. q0→q1 must expose original30026 while565f5abd dialog remains incomplete. Hidden linkage/overall original quest ordering remain partial; do not infer new links by ordinal names.

- Before batch scenario repairs, read docs/audits/SCRIPT_GRAPH_AUDIT.md and docs/audits/VALIDATION.md; the companion JSON inventories every exported graph and runtime source fingerprint. Regenerate with Alicia.Inspect script-audit <output-directory>. Static node counts are not gameplay completeness.
- Production quest/mission/dialog state events use LevelScriptManager.DispatchStateEvent, including active subscribers. Never substitute OnScriptStart/OnScriptActive replay for the actual event branch. Preserve disabled/prologue/quest gates and client blocking boundaries.
- Unknown bool/int getters block their header with diagnostics. Unsupported actions still have explicitly diagnosed legacy pass-through; classify ownership before changing that policy. No generic gameplay continuation scheduler is implemented. Offline diagnostic replay is available; it reproduces recorded server behavior, including bugs.
- ScriptGraph logs and scriptGraphTrace in the debug snapshot provide bounded diagnostics. Preserve trace limits and critical errors when merging/truncating. OnEntityDie/OnSpecificEntityDie still lack server event producers; do not label a matcher as a fully connected event.

### Restoration tools

- Read docs/RESTORATION_TOOLS.md before recording/replaying failures. Session commands: diag start|stop|status|export|export-current. Stop freezes the explicit episode while rolling capture continues. Copy Bug Report exports the current window; it does not send the ZIP.
- Alicia.Inspect supports recording/replay, explain, index, scenario, reference and resources. Use the same production handlers with isolated save roots; never replay into a live GameServer or player save directory. Keep login credentials out of recorded inputs. Label log tails with their export-time/session limitations.
- Scenario fixtures in tests/Scenarios are synthetic Alicia captures, not original-server evidence. Run their suite after diagnostic changes. For intentional behavior changes specify desired endpoint assertions instead of silently regenerating old bugs as passing baselines.
- Generated English report: docs/audits/restoration/NEURAL_HANDOFF.md; full payload/dependency inventory: restoration-index.json; capability registry: capabilities.json. Regenerate with Alicia.Inspect index docs/audits/restoration. Unresolved links and static handler counts are investigation evidence, not proven gameplay defects/completeness.

## Gameplay diagnostics: required evidence and known client contracts

### Shared entity visibility and dialog ownership

- GM heal/healall/revive affects all owned operators including reserves: computed maxHP/SP1/deadfalse, sync profiles, successful world save before87then25RestReason2 with current squad/scripts and revivedIDs. Failed save rolls back runtime/profile fields, no publish. Preserve scene/checkpoint/missions/scripts; pending-load and activeRift reject (native dungeon25clears encounter actors). Do not reuse this refresh inside prologue/freeroam ordering; their legacy helper is separate. Help is multiline one-command-per-row, no App/Core change. See docs/audits/GM_HEAL_AND_HELP.md.


-114logging only: first CsSceneSetRepatriatePoint warning per session is retained, repeats suppressed with atomic weak-key state; incoming fallback names must use CmdIdHelper.ResolveName(IN), not ambiguous enum ToString (formerly ScMissionFailed). Raw capture/packet rows and all other unhandled warnings remain. No114repatriation semantics/ACK/save/teleport are implemented by this change. See docs/audits/REPATRIATE_LOGGING.md.


- Bomb-hit int_destructible_union uses84/default→persist is_brokenTrue→28/ClientOperatefalse→56→normal property/quest effects, all original placements. Original client event is gated on the two bomb-countdown skillIDs; wire has no independent skill proof. OnPropertyChanged/OnEntityStart drive AnimatorBool; do not replace this with32/death/Hide. Validate current/alive/streamed, ignore request overrides, save detached world before publication, failed IO retains state, repeat resync without replaying effects. Actual Unity collision still needs client confirmation.114repatriate spam is separate from explosion failure. See docs/audits/DESTRUCTIBLE_WALLS.md.


- Guide-gated cinematic continuation: owner100009 on Research Center disables controls/camera and sends BombTutor; its only release chain listens for actual guide_group_start_bomb1 completion. ScriptEventTriggers maps the exact source event to guide acceptance, guarded by Active owner and embedded graph SHA. ACK event before accepting popup, deduplicate per session; recover pending guide from source isDoneTrue marker after reconnect, never from map/quest alone. Completed guide must not reopen. Do not auto-complete tutorial/quest or fake camera/input flags; original client owns the popup/return chain. Evidence docs/audits/BOMB_TUTORIAL_GUIDE.md.


- Cross-map movement race: CsMoveObjectMove82 has no scene ID. While PendingTeleportOnSceneLoad, ACK23/ServerNotifyfalse only; never replace destination position/rotation or evaluate destination AOI/area/proximity scripts using late source motion.88completes the handshake,25/postload46 use preserved arrival and movement resumes. Correct103/24 alone does not prove correctspawn. Do not clamp all saved positions or move players to scene defaults; old contaminated coordinates need separate evidence. See docs/audits/SCENE_ARRIVAL_MOVEMENT.md.


- Reviewed arrival terminal evidence (catalog hash-bound) ends e2m1 at real q20/map01_lv005, not the appended legacyq002(map003). Only exact sole-main legacy successor on actual arrival can restore the already-passed terminal map objective; earlier/parallel/wrongmap never skip. Obsolete successor map condition is filtered; normal completion accepts/tracks e2m2 and retains reward idempotence. Actionless e2m2q0 uses explicit reviewed hiddenq0_1 linkage in entry evidence, checked both for setup admission and hidden activation. Original server graph unavailable; preserve reconstruction provenance and real hidden area/radio gates. Research entry tower was user-corrected to395.87064/95.66866/295.18268 (grid396/295), exact immutable preset reconciliation only. See docs/audits/RESEARCH_ARRIVAL.md.


- Sector Scanner84/int_factory_area_unlocker/unlock opens authored area_id through SceneAreaTable and39, persists UnlockedSceneAreas before publishing; never invent is_enabled/is_unlocked or open every division on scene entry.20/25/39 share table-validated projection. CheckSceneAreaUnlocked requires exact original scene+area (hash-bound tail evidence), evaluated from real saved areas on activation/requirements sync. Dead/hidden/foreign/wrong-event requests do not open; failed save rolls back; repeat resync only. Actual scanner cinematic/build UI confirmation remains separate. See docs/audits/SECTOR_SCANNER.md.


- Item locks/battery sockets: common GameServer.ItemLocks handles exact int_eswitch_lock +84/Unlock on every map/ID. Read cost item_id/count from server state/authored placement/original defaults(common battery,1), never request override. Validate then consume bag/depots, persist inventory+is_locked=false,101/28ClientOperate=false,56UpSeq before normal property/quest effects. Already unlocked ACK-only; insufficient/dead/notstreamed/invalidcost no mutation. Install does NOT set is_on/open doors: original subsequent UI interaction toggles power. No GM item grant. At e1m6 player already had2common batteries in MissionItems from chest1026/reward_quest_common_battery, separate from supply-box item_quest_e1m6_battery. Full original assets/report/hash/tests: docs/audits/ITEM_LOCK_INTERACTIONS.md.
- ValidateAcrossBagAndDepots sums bag+Special/Factory/Mission stores; ConsumeAcrossBagAndDepots must spend across the same stores. Old single-depot TryConsumeStackableAuto could leave a validated split cost unpaid; shared consumption now emits every affected store/bag delta. Callers must still prevalidate; other single-depot methods/duplicate-material validation/crash atomicity are not claimed repaired. Preserve item counts and unlock/power separation.

- Narrative reading/check interactions: original int_trigger_narrative_uber UI branch increments local count and sends84/default_empty at its finite max_count with empty reward key; popup display alone is local, not proof of completion. Common GameServer.Narrative now sets/persists is_collected, sends28/ClientOperate=false, correlated56, then normal property/quest evaluation. Exact template/event, all maps/IDs; alive/streamed/collectable, positive finite count, no reward key, repeat idempotence. Do not add a second server per-read counter or mark every default/popup as collected. default_key/rewards/unlock_prts/full template scheduler remain separate unsupported contracts. Original source/ZIP/hash/red→green/replay evidence: docs/audits/NARRATIVE_INTERACTIONS.md. Current inventory114 placements/7scene keys is not proof every interaction is implemented.

- **User-authorized orphan network-barrier policy (2026-11-29):** user explicitly approved excluding initially visible, enabled `int_barrierwall_adv*` placements with no owner script or exported graph/initial typed-list reference, only on scenes with network quest locks. `ReconstructedBarriers` classifies after all sub-level files merge; missing external/malformed graphs retain walls. Quest/mission property owners are excluded. This narrowly supersedes "Do not globally remove barriers" for this reviewed reconstruction. Current candidates1095/map2 and70458/map1 are data-derived, never an ID allowlist. No nearby-quest pairing or invented coordinates/timing.
- Exclusion is derived streaming eligibility (`reconstructed-unowned-network-barrier`), not changed defaultHide/is_enabled, persistent Hide, death or quest completion. Original Show/client-create/Reset permission wins; Hide/death still win. Reconcile stale streamed eligibility even when stationary, including old replay checkpoints, using ordinary22 leave. Dynamic/template/server-only ownership remains an uncertainty. Audit all entity kinds with `node tools/Alicia.Inspect/Audit-EntityOwnership.cjs assets docs/audits/entity-ownership`. Evidence/regressions/limits: docs/audits/BARRIER_OWNERSHIP.md. Do not repeat Show/Hide guesses for1095: no such original graph path was found.

- **User-authorized reconstruction supersedes the earlier no-inference boundary for this policy:** user allowed mission-based reconstruction and explicitly required all-map/general behavior. ReconstructedPopulation derives public world demand from original dialog hideActors+privateActors and active mission dialog dependencies on every loaded scene. Unique matching template/type, original coordinates, no NPC/map ID exceptions. Mark it reconstruction, not original-server proof. Source-unlinked/ambiguous entities remain unknown; do not blanket-show all hidden objects.
- Known original owners win: skip belongLevelScriptId placements and templates with existing public-dialog actor demand. Explicit Hide/death win. An intermediate unbounded policy broke Soth lifecycle ordering; exclusions restored the unchanged test. Derived demands must not enter persistent RevealedEntities; withdraw only the fallback when mission ends, preserve independent original Show. Recompute at load/reconnect/mission changes/replay, materialize before quest-start notifications.
- Debug reconstruction provenance: reconstructedEntityDemands, visibilityReason reconstructed-active-mission-demand, bounded reconstructionIssues128. NPC audit separates candidate fallback from actual original script path and wire events. Current16 candidates on4maps, algorithm all scenes/3entity kinds; not universal source completeness. New source providers extend this resolver; no per-NPC patch forest. Details/tests/report hashes: docs/audits/RECONSTRUCTED_POPULATION.md.

- Shared lifecycle follow-up (docs/audits/SHARED_ENTITY_LIFECYCLE.md): client92 must resolve authored NPCs/interactives as well as enemies; never return a fabricated ID while emitting no actor. Validate whole batch/current scene/type/op before mutation. Unknown temporary/template objects remain unsupported and fail diagnostically.0None/2Id are original op enum forms.31RPC preserves first requested ID/UpSeq;21 uses original IDs, dedup at scene visibility.
- Native HideEntity2432D80→GameAction23E35B0→GameplayNetwork229F640/229F860 uses generic93. Do not mark NPC/enemy93 as dead or grant kills: reversible hide/32reason0; actual combat death is CsSceneKillMonster. Interactive93 still retains verified destruction/objective behavior because its schema has no reason; generic interactive hide/death ambiguity remains open. Do not claim complete disambiguation.
- Reset111/50 is implemented using exact original payload tags (unpacked repeated IDs on Cs). Native50 respawns only a found enemy/interactive; absent objects and NPCs need21. ResetEntity/List graph actions explicitly clear dead/hidden eligibility, preserve final Hide, merge reset intent and apply at startup. Ordinary Show never revives true death. Callback waits, unknown dynamic targets and cross-scene requests remain diagnosed partial boundaries.
- Current dead/revealed state survives travel through optional InactiveSceneEntityStates, keyed by scene; current fields remain compatible and negative overrides stay HiddenEntitiesByScene. AOI membership remains transient. No guessed timer/respawn policy or direct legacy-save repair. FindSceneEntity/reveal reject foreign/unknown IDs without phantom reveal grants; all normal streaming uses one eligibility predicate.
- Every normal materialization path uses SendEntityEnterAsync:21 first, then saved authoritative23NPCtransform. Native spawn ignores packet transform; unchanged saved transform must still be reapplied to newly created actor after login/AOI/reveal/reset. Do not mistake ScPing5 for movement23. Initial/script/quest/client/reset/AOI paths preserve original gates and handshake.
- General entityVisibilityDecisions (bounded256) now records NPC/enemy/interactive eligibility/preparation; npcVisibilityDecisions remains filtered compatibility view.173tests,13new lifecycle protocol cases, both smokes/3scenarios passed. User closed GUI for Core/App rebuild; user reopen/reconnect/clientcheck pending. Katia's original producer/lifetime rule remains unresolved; no per-NPC permanentShow hack added.

- Run `Alicia.Inspect npc-audit <scene|all> [--recording episode.zip] [--output dir]` before another NPC spawn guess. Reports retain headers, exact branch edges/conditions/getters, waits/client boundaries, target resolution, source/engine hashes, other dialogue demand, actual21/22/32 observations and final recorded eligibility. Static path ≠ executed branch ≠ resolved visibility request ≠ outgoing packet ≠ rendered actor. Dynamic/duplicate/bounded-path findings are explicit; missing Show does not authorize global reveal.
- Live `npcVisibilityDecisions` (bounded256, debug/Copy Bug Report) gives final per-ID script/header/node origin or named quest source, prepared enter/leave versus duplicate/dead/not-materialized/no-leave suppression. Executor visibility-request trace follows successful resolution, not visitation. Journal is diagnostic-only, not persisted gameplay state. Export before user Hot Reload; historical missing decision logs cannot be reconstructed.
- Latest Katia20008 remains unresolved: session53271/report152059,84inputs,0NPC wire transitions; user confirms visible inside cutscene, absent outside. No explicit loaded LevelScript Show/Hide or public participant demand exists for20008; private replacement/hideActors is separate. Current stage tracks4boxes. Earlier common interpreter fixes do not supply this lifetime rule. Do not mark NPC fixed or invent permanent presence. Full results/repro: docs/audits/NPC_SCRIPT_ANALYSIS.md; generated npc-visibility/all and map01_lv002 reports.

- Missing NPC triage: resolve the marker's actual type first. E1m6 marker20004 is an area; user confirmed dlg_e1m6q1 starts on reaching it. That dialog has privateActors (client-created), actors=[] and a public Katia hideActors entry. Absence from dialog_scene_actors.json is intentional for private actors. Do not show private actors as permanent NPCs, move the area, change defaultHide or globally reveal hidden entities. Original pre/post-dialog public-NPC conditions remain separate evidence.
- Show/Hide are eligibility transitions, distinct from AOI streaming and actual death. Explicit hide overrides defaultHide=false through AOI/load; optional HiddenEntitiesByScene persists negative overrides with scene-local IDs. Later Show clears it; Show does not resurrect actual killed actors. Old saves without a recorded hide cannot reveal lost historical intent. Preserve old saves and use normal source-backed runtime events, not guessed repairs.
- Show intent must reach SceneInterestManager even when a script's SpawnedEntityIds already contains the ID: another script may have hidden it. Deduplicate actual enter packets at scene visibility, not lifetime execution history. Output/merged outputs must keep the final show/hide decision per entity; independent overlapping sets invert Show→Hide. Scene preparation must apply startup hides before AOI and persist hide outside AOI even when no Leave packet exists.
- ShowEntityList/HideEntityList support local literal [{logicId:...}], script input1 and self_bb4 lists; validate whole lists before side effects. Missing lists, callback waits and cross-scene forms diagnose/block instead of silently doing nothing.15 literal Show nodes and9 HideList nodes were previously missed. Capability catalogue labels the limited parameter coverage; it does not prove all NPC logic complete.
- Fresh nearbyEntities.visibilityReason separates dead / explicitly-hidden / default-hidden-awaiting-show / streamed / not-streamed. Streamed is a server fact, not proof of native actor/model existence. Details/report hashes/regressions/remaining ownership limits: docs/audits/ENTITY_VISIBILITY_LIFECYCLE.md. Nine EntityVisibilityLifecycleTests cover lifecycle/order/lists/AOI/persistence/startup/death, with6 targeted fault-injection failures. Do not claim the source-unknown full NPC lifetime model restored.

### Campfire / tower Rest: data status versus live actor

- CsSceneRest86 must publish ScCharSyncStatus87 records **before** ScSelfSceneInfo25 with native `Proto.SELF_INFO_REASON_TYPE.SlrReviveRest=2`. CharBagSystem.Handle_CharSyncStats287BDE0 updates stored CharInfo only; SquadManager._ResetCharacterState2743310 applies the stored HP to live actors for reasons1/2. Campfire rest revives at 10% of maximum HP, preserves living HP and preserves SP. Use active squad Detail.CharList, current position, previously dead IDs, camp/unlocks/Empty/RevivalMode and request UpSeqId. Persist the revival before publishing it. Keep the current scene and position.
- Exact captured reasons: EnterScene0, ReviveDead1, ReviveRest2, ChangeTeam3, ReviveByItem4, ResetDungeon5. SceneLoadFinish must still use0. Beyond.Gameplay.SetSceneInfoReason is a string constants class, **not** this enum; @enum on it produces meaningless pointer bits. Confirm metadata type before reading enum constants.
- RestLifecycleTests checks both maps, dead/wounded/benched operators, status-before-lifecycle wire order, exact reason/correlation, repeat, HP/save/SP and unrelated state conservation. Evidence/native captures/report hash and next-boundary guidance: docs/audits/REST_LIFECYCLE.md. Native/server checks are distinct from user-confirmed healing; no client confirmation yet for this fix.

### Start here; do not repeat packet-only guessing

- NPC lifecycle and ephemeral `QuestDemands`: `EntityDemandAndJournalTracker` (`EntityVisibilityTracker` / `QuestSyncService.RefreshQuestDemands`) separates temporary active-quest visibility (`QuestDemands`) from persistent `RevealedEntities`, so `defaultHide=true` quest NPCs do not stay permanently revealed in saves once their quest completes. `ReconstructedPopulation.TryDisambiguate` uses `[JsonIgnore] LvEntityBase.SourceFile` (populated by `LevelDataLoader` from `*lv_data*.json` filenames) and nearby `mission-area` matching (`SourceFileMatchesMission`). For read-only content archaeology across missions, scenes, scripts, dialogs, and NPCs, run `Alicia.Inspect` `content-audit`, `discover`, and `npc-lifecycle` (`docs/audits/npc-lifecycle/NPC_LIFECYCLE.md`); mark provenance (`[catalog]`, `[level_data]`, `[table]`, `[dialog-file]`, `[lua]`, etc.) and never treat dictionary order or ID suffixes as proven transitions.

- Condition evaluation, submit items, and `e2m9 -> e2m6/e2m7 -> e2m8`:
  - `MissionManager.WorldConditions.cs` (`EvaluateItemConditionsOnce` / `EvaluateItemConditionValue`) evaluates all leaf item predicates (`PlayerHasItem`, `PlayerHasItemInItemBag`, `DepotHasItem`) via `EvaluateMatchingConditions` / `CollectConditionValues` with `CheckItemCompare` and `RecomputeComposite` (fixes short-circuiting on the first non-zero leaf in `mission_mai_e1m9_q#6049a2`).
  - `Alicia.Core/Network/GameEnums.cs` defines `SubmitSourceType` as `None = 0`, `Mission = 1`, `Interactive = 2` (since `Alicia.Core` changed, updating requires closing `Alicia.App` and rebuilding the solution). `WorldInteractionHandler.HandleSubmitItemAsync` handles `SubmitSourceType.Mission` (`CheckQuestSubmitItem` via `TableAssetsLoader` item `SubmitItems` + `PlayerSaveManager.TrySaveBatch` rollback + `EvaluateQuestSubmitItemConditions`). Client UI conditions (`OnBuildingPanelOpen`, `OnFacChooseItemInUnloader`) are reported via `CsUpdateQuestObjective` (CmdId 315) and tracked in `StoryIntegrityChecks.ClientReportedConditionTypes` without a server evaluator.
  - `assets/config/level_data/map01_lv006_lv_data_mission_areas_e2m7.json` restores the 12 missing `e2m7` mission-area interactives; `MissionManager.Progression.cs` implements `ResolveNextMissionId` (`e2m9` `SucceedId == 1 ? e2m7 : e2m6`, and `e2m6`/`e2m7` pairing into `e2m8`) and completes `IsVerifiedEmptyHidden` (`Hidden=true`, `AutoSucceed=true`, `Objectives.Count==0`, no `clientActionMap`) stages; `MissionManager.Conditions.cs` / `DialogAndGuideHandler.cs` verify `TrunkIdList` (`IsConfirmedChoiceDialog`) for `dlg_e2m9q1_002`/`dlg_e2m9q2_002`. Evidence: `docs/audits/STORY_CONDITION_AND_GAP_AUDIT.md`.

- Observation-post exit doors: actual94 console30471/is_onTrue completesq17, but missedOpenDoor_Event leaves30007Enabled. ConsoleDoorStateService is a reviewed reconstructed input-to-controller bridge, sourcegraphSHA-EFFB1EC7-bound, using ONLY pure resume37..40 for3door is_openedTrue and30620collectable +doorOpenedTrue. Require real saved press, exact typed condition/map/mission/templates andEnabled owner; Activecamera/Disabled/unpressed/unknownsource do not recover. Use TrySaveBatch world+scripts before49/28/runtime, no camera/header/event replay, ownerstart, questcredit, narrative revival or unrelated door changes. This is not a general event broker. Evidence: docs/audits/OBSERVATION_POST_DOORS.md.

- Current native patch/diagnostics source is Alicia.ClientPatch/patch, not retired Patch Client. Passive collector integrated after IL2CPP ready; user explicitly says keep debug build installed and considers current core scenario completed (2026-12-01). Verified Client/dist/release extE49DBA4A, normal baseline3F3DD9AD, rollback181B2FA272A4-04D60269287D-3F3DD9ADBCA7; full hashes in docs/audits/anchor-core-source/clientpatch-diagnostics.json. New manager stages current source, uses Win32_Process CIM process guard; old Get-Process lookup missed the running game. Never overwrite loaded DLL; user owns closing/launch. Do not remove debug automatically or duplicate working native waves/cutscene on server. This is user confirmation of this section, not all-map certification.

- Reviewed Anchor-core startup: exact e2m5/q14 condition1c33252a→live visible30462/int_attacked_WaveCore/is_onTrue, owner30001Enabled/noShapes, graphSHA6362FDDF. OnStart selectsUsed=!is_on; missing getEntityBool wrongly meansfalse and enters used-core cutscene. ActivateScriptsWithRuntime now optionally accepts the real provider; QuestActorStartupService uses it only for the pinned eligible unused entry. Do not generically activate complex actor owners, resetUsed/dead/hidden/Disabled states or claim streamed/37 flags prove a model. Other callers retain legacy provider behavior. Actual client visualization still needs confirmation; if absent take bounded actor/owner native capture. Evidence: docs/audits/ANCHOR_CORE_STARTUP.md.

- BarrierVisibilityProjection reconciles ONLY a source-proven terminal hide-only true branch of one OnScriptActive→IfElse with external literal typed-bool getter, already Active owner, and only same-owner barriers/trigger volumes. Reject dynamic/foreign/callback/cyclic/other-effect paths; do not replay headers, infer core-death credit, start/reset scripts or auto quests. Observation-post20026 depends on20022.isDone, not mud20610; real108 already setTrue but active consumer stayed stale. Detached hidden-world commit precedes runtime22; IO failure leaves state unchanged; repeat/reload idempotent. This bounded visibility reconciliation is not a global dependency scheduler. Evidence: docs/audits/SWITCH_BARRIER_OPENING.md.

- Final-map e2m5 area restoration: sparse gameplay/scenes export lacks all21 mission-area UIDs; retained gamedata/levelconfig has original typed interactives. Additive map01_lv006_lv_data_mission_areas_e2m5 imports ONLY21unchanged UID records, after all-kind identity collision check. All19destination bindings are unique; existing geometry at captured point completesq02→q03, next incomplete. Never replace whole scene/scripts/NPCs or claim full mission chain restored from area coverage. Later destruction/talk/bool/hidden/client action semantics remain unconfirmed. No q02 save rollback/migration needed; normal real geometry sync only. Evidence: docs/audits/FINAL_MAP_MISSION_AREAS.md.

- Blighted Path reviewed route preserves main01/05/10/20/40 then45 actual3-enemy fight before50 actual map01_lv006. User explicitly chooses preserving combat and owns earlier-save rollback (q40 or earlier); never migrate lateq45 or credit oldq50/missing kills. Reviewed NextMissionId=e2m5 is backed by original episode ref1000 map acceptance; e2m7's actual gate needs e2m9 succeed1 OR e2m6 completed, so dictionary adjacency is invalid here. Generic reviewed-edge validation requires a different existing same-episode target. Original dictionary and separate mission_e2m4 hidden alias ownership remain unchanged/unresolved. Do not claim whole-route recovery. Evidence: docs/audits/BLIGHTED_PATH_ORDER.md.

- Reviewed nonblocking post-boss terminal: original e2m3 q26 has ONLY OnStart40→PlayRadio(ref1011,radio_e2m3q25)→-1, after real40281 kill q25. Catalog-hash-bound terminal metadata ends at q26 per user next-HUD observation and original e2m4 link; this boundary is reconstruction, not recovered full route. Preserve q26Processing before Completed on actual kill; exact sole-main q26 reconciles only on original map after normal sync, without fake kill/dialogue/start. Do not recover appended/earlier/parallel/wrong-map stages or globally complete empty/radio quests. Next q#01 area goal stays real. Evidence: docs/audits/RESEARCH_BOSS_COMPLETION.md.

- Skill upgrade45 uses original Character.skillLevelUp row keyed by exact skillID/type/TARGET level; the client availability check does not pay. Validate all materials/gold and aggregated duplicate costs before spending, include physical flower bag slots and depots, save before101/70/84. CharacterSkillUpgradeHandler plans detached state, preserves profile/factory identity and rolls back prior resource-file writes on ordinary failure; do not claim cross-file crash atomicity. No retroactive charge/skill rollback. Explicit-ID costs are restored; per-break cap/unlock projection, talents and plural empty-ID semantics are separate. Evidence: docs/audits/CHARACTER_SKILL_COSTS.md.

- Reviewed terminal boundaries may use an exact source talk condition as well as arrival. e2m2 q11/dlg_e2m2q11 ends Peripheral Park per user Alpha-video comparison; original NextMissions links e2m3. Only catalog-hash-bound exact condition/map/next/immediate-empty-successor metadata authorizes this boundary. Recovery from sole visible legacy q1_3 on that map must not publish terminal Processing/replay dialogue; earlier/parallel/wrong-map stages do not recover. Next e2m3 setupq0 is independently source-verified; its q1 area goal remains real/incomplete. Do not infer arbitrary mission endings from ID suffixes or globally skip empty stages. Evidence: docs/audits/PERIPHERAL_PARK_COMPLETION.md.

- Quest-owned script requirements recurse through all SubConditions, including CombineCondition leaves; the parent may have no scene/script. Preserve each leaf's scene and deduplicate owners. Initial packed state and later37 activation both matter: a streamed enemy with positiveHP can remain unstarted under an Enabled owner. Never repair this by marking Dead properties, replacing templates or globally activating empty graphs. Peripheral Park source/native/replay evidence and next-switch regression: docs/audits/PERIPHERAL_PARK_ENEMIES.md.

- A passing manual property-report test does not prove the real death producer. Peripheral Park follow-up receives87 and records dead actors while the original empty owner has no exported flag writer. EnemyDeathPropertyService is explicitly bounded reconstruction of declared scalar defaultfalse `{ownedId}Dead` current-state predicates: complete nonrespawnable owner/actor/property set, empty graph/blackboard/no shapes/ref, Active owner and explicit current-quest true bools on this scene. Persist actual death/script state before49/116; reconnect may reconcile this state. Living/Hide/unknown shapes never count. Do not generalize it to KillSpecificEnemy historical credit, arbitrary bool names or nonempty authored graphs. Verify actual87→HUD values, duplicate/reload and next real gate.

1. Read `docs/CONTINUE_STORY.md`, `docs/RESTORATION_TOOLS.md`, `docs/audits/VALIDATION.md`. Check current checkout/status, newest logs, episode timestamps/session IDs, actual loaded engine fingerprint and current state. A built DLL does not prove the user Hot Reloaded it. A screenshot, a frozen recording, an attached export-time log and a current save can describe different states; label each explicitly. Read saves only; never repair a visual symptom by editing progress or coordinates.
2. User operates gameplay, restores, game restarts and Hot Reload. Ask for one specific button/action when needed; do not launch/play/kill the game, auto-complete a quest, grant a replacement building or move a trigger to make a test pass. Do independently available analysis/builds first. Export the current episode **before** Hot Reload/server restart: unexported diagnostics are memory-only. Keep working handshake, quest gates, localization and all pre-existing work.
3. Use **Copy Bug Report** for the current rolling window. Export can select a previously stopped episode; Stop freezes that episode but rolling capture continues. `diag export-current` bypasses the frozen selection. ZIPs: `%APPDATA%/Alicia/diagnostics/`. Inspect manifest, checkpoint/event sequence, engine/assets and exact request/reply, not just the clipboard message or ZIP filename. A stopped endpoint and attached fresh state/logs have different time semantics.
4. Trace the first broken boundary: original quest/area data → client decision/request → server handler/validation → persisted state → full context/delta/commit/RPC → client-selected runtime context → created entity/transform → rendered model/interaction. If no request arrives, investigate client preview gates/unlocks/context. If an RPC succeeds, verify consumption, save, node payload, native selection and physical entity separately. Quest advancement is not evidence of a visible model. Do not ask the user to place a second building when the first is already saved.
5. `docs/proto_reference.rs` is the field/tag/type/repetition schema. `Alicia.Inspect proto <name>` and ProtoSchemaGuard check wire compatibility; they do not prove enum semantics, nested payload meaning, corner conventions, event ordering, clock ownership, runtime selection or rendering. Check the nested message types too. A successful deserialize or exact same-handler replay can faithfully reproduce a bug. Native metadata/code, authored assets, live state and explicit client confirmation answer different questions.
6. Prefer shared executor/handler/data fixes, with a regression that fails on the observed defect and asserts the desired behavior. Preserve the old recording/ZIP/hash; do not regenerate its bad behavior into a new passing baseline. Check actual consumer interpretation and failure/no-mutation paths, not only the producer's values. Run required tests/smokes/scenarios per `VALIDATION.md`; report server checks separately from client confirmation.
7. Read the original client graph or native code and correlate its branches with a live trace. Use [partial recompilation](../RESTORATION_TOOLS.md#partial-recompilation-for-unresolved-client-behavior) for narrow questions that still need an offline execution test. Fix the server when it diverges from the verified client contract. Change client gameplay code only for a confirmed client-side defect that the server cannot correct through the normal contract.

### Evidence locations and tools

- Server logs: `%APPDATA%/Alicia/logs/latest.log`, `packets_detail.log`, `state_dump.json`; live endpoint `http://127.0.0.1:21041/debug/state`. A dump has a timestamp and can be stale. Client log: `%USERPROFILE%/AppData/LocalLow/Hypergryph/Endfield_TAlpha/Player.log`. Preview material warnings and generic missing-script warnings alone do not establish the cause; correlate the relevant call path and session.
- CLI from repo: `dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- <command>`. Use `quest`, `scene --id/--script/--near`, `proto`, `recording report`, `replay --output`, `explain`, `index`, `scenario suite tests/Scenarios`. Replay uses isolated production handlers, not the running server/live saves. Client callbacks, physics, native selection and rendering are outside replay.
- Original scene/quest/table data: `assets/config/level_data/`, `assets/config/missions_catalog.json`, `assets/tables/FactoryTable.json`, `SceneAreaTable.json`. Original factory runtime registry: workspace `extracted/gamedata/levelgenforruntime/TotalFactoryRegions.json`. Asset index: `extracted/Build/Bundles/Windows/main.json`, original asset path → bundle index → bundle name. Read selected fields; a single-line JSON can be enormous. Do not dump entire region grid masks or all asset hashes into chat.
- Permanent native tool: `tools/Alicia.NativeDiagnostics/README.md`, `Manage-Diagnostics.ps1`, `alicia_diagnostics.rs`; requests in workspace `Client/AliciaDiagnostics.targets.tsv`; captures in `Client/AliciaDiagnostics/<timestamp>/targets.tsv`, `symbols.log`, `<RVA>.bin`. No dependence on a disposable `%TEMP%` disassembler is required: `.bin` filename is its image RVA; use Iced/x64 disassembly with symbols from the captured method map.

### Native capture and live snapshot procedure

- Enemy comparison now has bounded `@enemy-state|TAlpha|summary` (enemy-state-targets.tsv): runtime object+instanceUID+serverID, HP, fight flags/AI component, original level/group, born/current transform. Readme explains limits; snapshot metadata dictionaries/components are bounded, non-atomic and build-specific. Repeat same-instance samples; enemyCount0/missing fields are unknown, not proof of no enemies or zeroHP. Object address alone may be reused. No gameplay methods/hooks/writes/heap scan. Enemy diagnostic installed hash794EDC7767470C3E6E705B05EC6E176CA6081E6E9677A0A79D2DC3DF5A10FBB5, normal rollback108578... unchanged. Movement ACK fix was explicitly NOT sufficient per user; same templateagmelee dies onmap1. Do not repeat it as the confirmed root cause. MONSTER_MOVEMENT.md follow-up preserves good-vs-bad sessions and next native comparison.

- Collector remains installed at the user's explicit request for continuing client work. Server changes need only a Server build + user Hot Reload. Core/App changes require user closing Alicia + rebuild/reopen. Collector changes require user closing the **game**, then guarded Build/Install; never replace its loaded DLL. Do not remove diagnostics automatically.
- Verified normal-loader SHA256: `108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD`. Separate rollback slot: `%APPDATA%/Alicia/native_diagnostics/AF28B2E0D6E4-04D60269287D-108578251C20`. Use this exact `-BaselineSha256` with Build/Install/Restore; older slots/loaders are not interchangeable. Verify installation manifest, actual/prepared DLL hash and untouched original backup. Current diagnostic build/hash is recorded in the handoff; do not assume it never changes.
- Request syntax: `namespace|Class|Method`, `namespace|Class|@methods`, `@fields`, enum classes only `@enum`, `namespacePrefix|ClassFragment|@classes` (`*` namespace allowed). All three fields must be nonempty. `@literal|HEX_RVA|string_label` reads a bounded initialized UTF-16 string slot, not arbitrary objects/code. Unresolved means unknown/uninitialized/unreadable; it is not conclusive proof that a method never ran, especially with IFix overrides.
- Change the request text/comment to recapture; watcher checks each second. Existing comments are capture triggers, not timers. Code windows are bounded8KiB, may include neighboring methods and are not discovered function boundaries. RVAs, field offsets, generic layouts and IFix paths are specific to the verified client build; revalidate after an update. A loaded base address can change between launches without changing RVAs.
- `@factory-state|TAlpha|summary` (template `factory-state-targets.tsv`) reads bounded live factory fields without calling gameplay methods, hooks or memory writes. After the user says they entered, change a comment and read the **new** capture. Startup can precede GameInstance creation. `FACTORY STATE UNAVAILABLE` is not an empty state. Snapshots are non-atomic; repeat an important result before interpreting it.
- Compare `currentRegion/currentScene` (native manager), selected region proto name/nodes/scenes, server `contextTms/currentRegion/regions`, queued messages/waiting ops, regular timer origin, controller/world counts. Compare **the selected region's actual nodes and scene** with the placement; a server CurrentRegion string alone is insufficient. `rootsInWorld` counts all queried roots, not proof of a particular node/model. Zero pending prepare-list entries can simply mean the frame already processed them.
- External read-only OpenProcess was denied by Windows. Do not waste time retrying it or raising privileges; the installed in-process bounded collector is the supported path. Retain the original loader rollback and useful captures in audits. Example before-fix snapshot: `docs/audits/investigation-e1m5/FACTORY_STATE_BEFORE.txt`.

### Factory region, placement and visibility contracts (TAlpha)

- Assembly Station crafting restoration: ProcessorCraftData has200 recipes and seven initial level1 no-item-gate equipment recipes. Native IsCraftUnlocked288B800 uses FormulaMan.Unlocked (not Visible); SyncFactoryData288C540 seeds its set. Preserve source item/level gates, actual repaired type20 node/current scene/region, original operation type and exact full material/gem-instance validation. Native MakeEquip/MakeGem sends count1. Craft inventory+instance+processor state commit atomically before101/217/234; failed writes roll back; transport retries are session-scoped. Never let ownership sync modify unrelated clue-only inventory without a processor. Exact native gem encoding is termId:cost, confirmed in ItemBundle ctor22C16E0; plain term IDs crash parsing. User explicitly approved reconstructed gem rolls (one primary/two distinct extras, all first-level source bundles, whose costs can be10) and refined equipment(+5% base attrs for1point at allowed recipe/level). Persist rolls and use DiagnosticExecution RNG; never reroll on reconnect/retry or present these policies as original Alpha probabilities. Level upgrades and worker rebates remain separate. See docs/audits/ASSEMBLY_STATION_CRAFTING.md.

- Assembly Station sp_proc_sta_1 is an authored preplaced repair target, not a tutorial item grant. Selected factory_state_3 grid(21,-20)/face2/level1 is single-state evidence (unlike hub consensus). Import only placement, never its broken=false/progress/contents. Type20 uses Special17/25 and full200 Processor.Machines registration with the same node ID; no original separate Interactive wrapper exists, so never invent one. Repair row owns five item_crystal_powder cost and persisted completion. Preserve repeat-bootstrap/reload stable IDs. This restores initial placement/repair, not all processor crafting/recast/upgrade systems. See docs/audits/ASSEMBLY_STATION_PLACEMENT.md.

- RESTORED formula reference visibility: common200 FormulaMan.Visible must cover all original manual/workshop/machine/manufacture recipe IDs, not only craftable building beacons. FormulaCtrl/FactoryUtils filters IsFormulaVisible even for machine craftList. Visibility must not grant Unlocked formulas, technologies, materials or implement manufacture queues. Fuel/miner discovery and processor UI are separate predicates. Keep all-family wire/reload regression; details docs/audits/FACTORY_FORMULA_VISIBILITY.md.

- Assembly equipment goes to native Equip Depot3, which the character equipment screen uses. The original d0d86f/9f9af46a checks the physical Bag via GetItemCountInBag22B1490. Alicia deliberately overrides that one condition to check ownership of Active PPE I. Preserve the original dialogue gate in d0d87f. Normal login relocates legacy bag gear with the same instance, attributes and lock flag. Generic load preserves archived locations for replay. Gem/item routes are separate. Numeric432 reads only UnreadFormula14 bits with persisted rollback/167, distinct from229 string markers. See docs/audits/ASSEMBLY_STATION_EQUIP_BAG.md.

- Factory203 Index is a reusable UI channel (captured CHANNEL_ITEM_TRANSFER), not a transaction ID. Never deduplicate future clicks by channel+payload across sessions. Shared receipt cache is session-scoped, bounded256, nonzero UpSeqId+canonical payload hash; reject changed body at same sequence, replay only actual retry. New sequence/reconnect must permit replenished buffers. Legacy saved FactoryReceipts remain inert/preserved. Op14 cache-to-Factory-depot is source-defined tag24 (component1/item2). Op13 Factory-depot-to-cache is tag23 (item1/component2) and fills only valid input buffers to available capacity. Validate scene/cache/item/overflow, atomically save both sides,101+factory sync before223 then item evaluation. See docs/audits/FACTORY_CACHE_TRANSFERS.md.

- Machine-buffer extraction/insertion and belt pickup must call the shared item-condition/blueprint evaluator after a committed successful operation and its reply. A synced bag delta alone does not advance quests (e1m9 d0d81i needs5 Origocrust in Bag). Do not count machine buffers or belt cargo as bag contents; preserve failed-save/rejection and receipt idempotency. Existing scene-load item reevaluation recovers actual bag possession on reconnect. See docs/audits/FACTORY_PICKUP_QUESTS.md.

- Building objectives may be leaves inside CombineCondition (e1m9 d0d80l has separate furnace/grinder areas). Use shared recursive condition collection and root recomputation, retaining leaf TargetInt thresholds, authored scene/geometry and explicit power filters. Reevaluate actual persisted buildings during active quest sync/reconnect; never require dismantling an existing valid node or synthesize placement/guide events. See docs/audits/BUILDING_COMPOSITE_OBJECTIVES.md.

- CON-Term is item_port_sp_workshop_1 -> sp_workshop_1, not an electric-pole beacon. Original ENline3D255CE8C33B9B6F says its beacon is already in Bag before placement. Source-backed one-beacon story provision uses durable FactorySupplyClaims, exact active stage/map, existing owned/placed checks, full-bag retry and atomic inventory/receipt save. Never infer arbitrary grants from building objectives. Table type7 workshop uses native Special17/SpecialDesc25, login Workshop snapshot and210 add/remove machine sync; keep test01 wire alias separate from logical region. User confirmed placement/panel opening. Shared FactoryWorkshop projection must send BuildingLevel=1, matching original factory_state_3: zero filters every usableLevel1 recipe and crashes FacCraftList initialization, leaving ore99 prefab placeholders. This does not authorize unlocking other recipes or granting ingredients. See docs/audits/CON_TERM_PROVISION.md and CON_TERM_RECIPE_LEVEL.md.

- Native MissionSystem.IsQuestCompleted needs explicit quest state3 while its mission is still processing; absent old stages fall back only to whole-mission completion. Full mission sync must use BuildSyncMissionPacket(catalog), projecting already passed visible/nonoptional main stages without mutating server state. Otherwise original buildingPanelUnlockData gates can block Repair PAC after reconnect despite a correct broken repair mapping. Exclude route branches/hidden/optional/future stages; never force guide/quest completion to open the panel. Evidence: docs/audits/AIC_REPAIR_PANEL_GATE.md.

- RepairSystem's `ScdFactoryRepair.Buildings` and `ScFactoryModifyRepair.Buildings` contain **broken** mappings; `RepairIds` on209 removes completed IDs. Do not copy Perlica's completed-building sync semantics. Request225 must validate table/scene/bound physical node and full costs, atomically save materials plus completion, then publish inventory delta/209 before evaluating exact source-derived repair objectives. Never bind repair to virtual inventory sentinel1. Authored physical repair hubs are separate nodes retained in context, unlike bookkeeping roots. Current placement is sourced from bundled factory_state_3/4 consensus; no test-state inventory/progress is imported. See docs/audits/FACTORY_REPAIR.md. Native panel/rendering confirmation is still pending user.

- **MainMesh is protected main-base land, not all buildable terrain.** Serializing external BuildableRange(level<=1) into ScdFactorySyncScene.MainMesh caused confirmed map2 combat resets. Original regions isMainRegion=false must NOT populate it; shared projection now checks authored.IsMainRegion. Preserve home compatibility base, external scene/node/connection/level/scan data and original construction terrain. Native FSM_CommonEnemy Battle→forceReturn/heal uses status8=IsInFactoryRegion (3=TooFarFromBorn), calling2377B20→23BBCC0→IsPointInRangeList. A factory serialization bug can therefore look like missing AI/respawning: compare same object+UID/HP/inFight over time. Complete source/native/snapshots/user confirmation: docs/audits/FACTORY_COMBAT_BOUNDARY.md. FactoryCombatBoundaryTests/ConstructionRegionTests cover recorded actors258/560, all5scenes, storage/placement and genuine-main protection. Never restore the old “every scene needs nonempty MainMesh” assertion. Gameplay confirmed map2, not all enemies/maps universally.

- Distinguish a server logical region (`region_102/301/401/501/601`), a scene (`map01_lv001/002/003/005/006`), a client wire world (`test01`) and an unlocked area (`areaId101/201/...`). These are not interchangeable IDs. Native `RemoteFactoryStaticDataQuery._BuildRegionAndSceneDictIfNeeded` creates fallback `test01`; the five original TotalFactoryRegions records are all `isMainRegion=false`.
- Live failing state was native `test01/map01_lv002` with selected proto5 nodes/1 home scene, while context advertised `region_301`/2 regions and stored the container under region_301. Queue was0. Predictor filters region **and** scene, excluding that node. Current fix projects all entered supported scenes into one test01 wire world, preserving each node/connection's scene and server logical-region validation/power/save boundaries. This is a TAlpha compatibility contract, not a universal rule for other builds, main regions or unknown maps.
- Keep full context and **all** node/component/context/scene deltas consistent with the native-selected world. An inbound `Name=test01` must resolve to the current scene's logical region, never always home; reject explicit foreign logical regions. Check login, first visit, revisit, cross-map load and reconnect. No duplicate scene records/node IDs. Inventory root1 remains the virtual wire sentinel; extra server bootstrap hubs are bookkeeping, not physical client buildings. Do not emit them as duplicate Hub models or migrate/delete saves to hide projection errors.
- `ScSelfSceneInfo.UnlockArea` and `ScSyncAllRoleScene.UnlockAreaInfo` use actual SceneAreaTable IDs. `ScSceneUnlockArea` command39 is separate; native updates factory divisions. Intro single-area/no-UI/no-budget base areas are initialized on visit; preserve later UI/scanning gates (areaId301/501/601/602). A registry/buildable range does not prove the whole terrain is scanned/buildable. Missing authored factory terrain is not permission to invent it. Home compatibility mesh remains limited.
- Successful placement requires an implemented table category, correct current scene/region, owned building item, consumption and persistence, proper node/components, modify/commit/RPC ordering and objective evaluation. Node ID, component ID, component enum, component-position enum and protobuf tag are distinct. DepositBox=13; GridBox component19/slot81; CacheTransport component21/slot26; proto component payload tags25/18 respectively. storager_1 capacity6, transferCD18000 and consumption5 come from original tables. Empty initial components do not implement storage transfers, production or timed transport.
- `FCMeshType.Rect=0`: exactly **two opposite inclusive cell corners**, not a four-vertex polygon. Native width/height=`abs(delta)+1`; endpoint=`start+dimension-1`. Rotate footprint dimensions as authored; retain scene/grid transform. Earlier polygon's first two points made a3x3 container into4x1. The earlier claim of zero native samples was wrong. Native building view reads grid/face/mesh and queries the scene's original factory root/terrain height; correct packet WorldPosition alone does not prove final rendered placement. Never compensate by guessed coordinates or an invented scene interactive actor.
- Full context Tms and deltas use consistent DiagnosticExecution epoch milliseconds. **Do not repeat the disproven causal shortcut:** context calibrates regular factory timer(+60), while Manager.Tick feeds the separate HG timer(+68) into ProcessToTms. The latter dequeues only when its time exceeds a message timestamp. The earlier claim that context.Tms0 alone proves the rendering queue stalled was overstated; inspect the actual clock owner/queue. `ScFactoryModify` is empty in proto_reference.rs; do not invent a time field on it.
- Miner native UI total is518400000 (RemoteFactoryStaticDataQuery2393E50 literal1EE62800), NOT saved tickBased60000. Project collector progress and221 work/ms into native units together; source30000→259200000,15→129600 gives4s/50% instead of34560s. Keep saved simulation unchanged. Preload local mining feedback after context/scene and refresh on power/cache sync because UI initializes duration before async focus response. Miner Formulas uses IsItemFound(beacon), not Visible: derive FoundItem1 bits only from actual owned items/player-placed beacon mappings via original item_id.dic; preserve history, no recipe-only discovery. Save before166; login before165. See docs/audits/MINING_UI_UNITS_DISCOVERY.md; this supersedes the earlier unscaled15 wire-rate statement.

- Miner panel requires collector16 plus output cache51 and cacheTransport26 even on non-drone miner_1; native234C460 and Lua FacMinerCtrl:59 establish this. Skeleton UI/focus202→221 is not successful panel initialization; never auto-complete guide_group_open_miner. Mining uses original mine anchors and compatible minerals, source speed/60000 work and a reconstructed 60 Hz clock. Preserve disabled/capacity gates, atomic progress+buffer rollback, native HS rate in work/ms and no offline accrual. Zero-cost drills run without grid coverage/reserve. Op17/tag27 toggles wireless transport only on authored drone-capable miners; the powered cooldown delivers the output buffer to the factory depot and disables new conveyor pickup while enabled. Commit mode, progress, buffered items and depot mutations atomically. Manual deposit-box transport16, depletion and exact deposit geometry remain unsupported. Details: docs/audits/MINING_RIG_PANEL_PRODUCTION.md.

- Building-area conditions can reference mission_area_uid, not only int_building_area/area_id. Resolve existing mission-area lookup first, preserve authored TriggerObserver geometry. int_mission_area_sphere defaults to shape2 from original template567bc7f274; explicit instance shape overrides. d0d87a source1132 is miner_1 x2 in e1m9_13/40016 sphere15 with stateAny10: do not invent a working/power gate from description. Pole coverage includes native Collector as well as Producer with same scene/footprint limits. Quest/power support does not restore mining simulation. See docs/audits/MINING_RIG_OBJECTIVE.md.

- CheckBuildingStateInArea uses the named original TriggerObserver geometry, not fallback extents. Storage area10020 / buildingarea_e1m5_storagebox is a radius50 sphere; source float bits1112014848 decode to50, not48. Shared SceneTriggerGeometry supports authored box/sphere, scale/yaw; missing named area/position cannot satisfy the objective. Preserve scene and power-state predicates. Do not broaden triggers to work around bad actor/marker placement.
- Source map: `GameServer.FactoryRegions.cs` full wire projection; `FactorySync.cs` aliases/power/deltas; `Factory.cs` validation/place/dismantle; `FactoryBootstrapCompatibility.cs` sentinel/quickbar profile; `FactoryNodeBuilder.cs` native payload/mesh; `FactoryBootstrap.cs` persisted roots; `SceneAreas.cs` real area IDs; `Scene.cs` post-load sync; `SceneTriggerGeometry.cs` + `MissionManager.Items.cs` objectives. Regressions: ConstructionRegionTests, FactoryVisualGeometryTests, FactoryClockTests, FactoryTopologyProtocolTests, FactoryPowerTests, TCP login tests. Keep home quickbar/mail/handshake regressions.
- For a missing requested item, follow its original acquisition path before suggesting crafting or granting it to the bag. E1m5 q#5 explicitly needs OnBuildingPanelOpen plus item_quest_e1m5_inhibit in the **bag**. Original dlg_e1m5q6 text key29B1FD9F4792AE2A says the deployed storage contains suppressant/basic supplies; the item has no recipe/reward entry. Merely rendering an empty box does not implement this tutorial.
- GridBox contents now persist on SavedFactoryNode; generic bag↔GridBox transfers use protobuf payload tags43/44 (these are **not** proven opcode enum values), validate component/owner scene/index/capacity/stack limits, save both sides, publish bag+component+commit then correlated reply, and only afterward evaluate objectives. Full/invalid/different-item destinations reject without mutation; only empty/same-item destinations are currently supported. Reject dismantling nonempty storage. Depot↔GridBox, inner-slot swaps/splits and automatic transport are separate unsupported work.
- FactoryQuestSupplies contains an explicit source-backed restoration rule for the q#5 storage area. It places **one** suppressant in an existing authored-area box, never straight into the bag, and persists a per-profile supply claim to prevent duplicate/reload/rebuild farming. One is the quest minimum, **not** a recovered original stack count; other basic supplies/counts are unknown. Never derive generic item grants from every active objective. Existing owned medicine suppresses duplication; wrong stage/map/area and full storage do not grant. This policy and normal transfer need independent client confirmation. Tests: FactoryStorageTests and FactoryStorageProtocolTests; detailed evidence: `docs/audits/investigation-e1m5/STORAGE_SUPPLIES.md`.

### NPC, markers and client-action ordering lessons

- A first visible empty entry is not necessarily named `default`: e1m6 starts at680ddd. AreaStarts' literal default recognition excluded it, while retaining the empty entry also prevented any marker/objective from being sent. Original a806459b52.ab proves no actions on ANY clientActionMap port; next5b7f97 owns tracking interactive20004/e1m6_1 and pending dlg_e1m6q1. Shared reconciliation now additionally admits this source-verified **actionless setup** with first-visible/auto/empty/trigger4/no requirements/no reward/no hidden-child guards. Explicit source-backed registry remains narrow; unknown empty entries do not auto-complete. Inspect-MissionStartActions.cjs now emits noClientActions and firstVisible facts for missing entries. Preserve next-stage area/dialog gates, reveal the original mission area and test the pending condition and marker ID. No guessed marker coordinate. Evidence/source JSON/tail: investigation-e1m5/E1M6_ENTRY.md; regression MissionEntryTests; live e1m6-entry.scenario.json stays under diagnostics.

- For an empty visible stage, recover the **complete clientActionMap start chain** before deciding it must wait. TriggerReason3 is ClientStartTriggerType flags NormalStatusChange1|Login2, with OnlyRequirement4; it does not encode a completion handshake. Catalog QuestType3 is not evidence of a wait either. Verified q#11-1 is PlayAudio55→PlayRadio56→-1, both native Execute return true immediately; no radio-finished RPC exists. MissionPresentationStages admits this proven presentation stage to shared ReconcilePresentationStages after start/login and on ordinary movement; the separately verified actionless-entry category is documented above. Do not blanket-complete empty, hidden, dialog, default, unknown-action or objective-bearing stages. This source-backed restoration policy does not recover exact original-server timing or implement scheduler/callbacks. Tool Inspect-MissionStartActions.cjs + permanent typed JSON/tail and native excerpts in investigation-e1m5/PRESENTATION.md make the investigation repeatable without TEMP helpers. Missing/cyclic/unknown chains block classification. Next-ID-1 occupies the signed32-bit field, not the whole padded64-bit word.
- A replay can legitimately go past the expected next quest because its recorded movement already entered that successor's area. Inspect ordered StateChanges, not just final position or an assertion failure. In report105237, event152 accepts q#12 incomplete, event225 movement enters the target and accepts e1m6. Keep the original ZIP/hash and assert that actual intended route. An evicted-window recording can lack315 even when prior logs show315; first-response assertions require that input to exist. Preserve dialog/cutscene gates on later stages. See PRESENTATION.md and MissionPresentationTests.

- A stuck objective near a marker is not automatically bad geometry. Compare the client's CsUpdateQuestObjective315 ConditionId against the entire authored condition tree. TAlpha reports **child IDs**, too. Live jumpcore report02c38898=1 was mistakenly added as a separate complete objective while OR rootd1f4af52 remained0. Resolve descendants to the root, retain leaf Values, recursively recalculate AND/OR; unknown IDs must not create phantom objectives. Reply116 with original UpSeq before lifecycle effects. Repeated child reports must not count as different AND children. Persist SubConditionValues across reconnect, and do not clear earlier leaves on unrelated event kinds. Legacy orphan leaves fold on a real update, not by auto-completing quests during load. Tests: CompositeObjectiveTests; full evidence/replay hash: investigation-e1m5/JUMPCORE.md.
- After an objective correction, replay through the next boundary before declaring progress fixed. The same chasm recording destroys authored interactive1065, but CheckInteractiveDestroyed had no producer; q#11 also depended on1065 already being dead. Evaluate actual current-scene interactive death both on destroy packets and when accepting/synchronizing a successor. Preserve authored actor type/scene and living/missing rejection. Normal destroy state must persist. Do not manufacture death, reuse monster counters or skip the successor. Specialized item/kill evaluators and general scheduler remain separate limitations.

- Native `NPCTrackingInfo.GetTrackData` prefers the live NPC node position, otherwise falls back to level data. `GameWorld.CollectNpcSpawnData` copies id/template/belongScript but ignores CommonInfo position/rotation; SpawnNpc uses original LevelNpcData. A corrected server transform/packet can therefore coexist with the wrong visible actor and marker.
- Native `GameAction.SetNpcPosRot` requires an existing NPC/controller and does not defer placement for a future spawn. Materialize quest-required actors/areas **before** quest/script notifications start client placement (`PrepareQuestActorsBeforeNotificationsAsync`). Do not stream destination-map actors into the old map. Include late AOI reveal, reconnect/save and the owning graph's original placement branch in regressions.
- A late tracked NPC can reconstruct placement only from pure placement/control-flow graphs using cloned runtime; never replay arbitrary OnScriptStart/OnScriptActive to simulate an event or recover actors. Dynamic/unsupported transform forms block with diagnostics. Persistent NPC overrides remain per-player/per-scene; no global source asset edits or guessed transforms.
- Acknowledge CsFinishDialog with ScFinishDialog and the original UpSeqId **before** dialog-exit/quest/script effects. This ordering and actor readiness are separate defects; one passing test does not prove the other. `UpdatedInteractiveProperties` must persist explicitly, not incidentally through a later AOI reveal; earlier actor readiness exposed that barrier-save dependency.
- Walking to a hidden trigger can establish that the dialog works, but is not a navigation fix. Compare visible actor, live marker and authored trigger in the same stage/session. The Soth actor-readiness fix was user-confirmed; the final container projection still needs its own visual confirmation. Do not inherit confirmation between unrelated fixes.

### Evidence map, native landmarks and completion limits

- Multi-objective HUD order is a wire contract: original MissionHudCtrl pairs objectiveList[index] descriptions with questObjectives[index] states. Never serialize SortedDictionary.Values directly for110/116 or initial/successor/hidden/area objective notifications. Use BuildClientObjectives with the original catalog order, without changing keyed server/save values or adding unknown legacy child rows. e1m9 d0d86g source order is ore then quartz; lexical IDs reverse it and show Krystallite with ore1/10. Keep asymmetric count/completion and reconnect/transition regressions. Core QuestObjective's historical IsComplete=true initializer differs from native omitted-bool defaultfalse; consumer tests must respect native schema defaults, not mistake C# self-deserialization for client behavior. See docs/audits/OBJECTIVE_WIRE_ORDER.md.

- Stationary/unkillable mobs that appear to reset on hits: separate actual repeated Spawn/EnterView from AOI leave/re-entry and locally forced movement. CsMoveObjectMove82 contains enemy actors too. TAlpha native _Handle_ObjectMove22A5780 returns immediately when ServerNotify=false, but true sets local Entity.rootCom+78 position/rotation (set_position26D0D40). Echoing client movement with true re-applies locally simulated transforms as server corrections; ACKs now usefalse with originalUpSeq/MoveInfo, while genuinely authored NPC moves remaintrue. MovementAuthorityTests checks repeated real-handler ACKs and death/AOI non-respawn; source/native/report evidence: docs/audits/MONSTER_MOVEMENT.md. This proves a network-contract defect, NOT an explicit AI fight-reset/HP-reset or repeated spawn. Client confirmation is required; if still broken investigate EnemyController/EnemyGroup/return-to-born/native combat rather than adding arbitrary health or forced kills. Server does not implement full authoritative enemy AI/HP simulation; shared death/AOI logic exists on all maps.

- Character Enhance showing0 while EXP cards exist in the physical bag: inspect original Lua Utils.getItemCount first. All non-Factory valuableTabType items are counted ONLY in their native depot; maxBackpackStackCount does not authorize bag routing. item_expcard_1/type7/valuableTabType4 needs SpecialItems; ordinary Factory DEPOT transfer rejects it with notAll107, yielding misleading “storage maxed.” Do not delete items, enlarge depot capacity or fake a second inventory count. Shared GrantToBagOrDepot routes SpecialItems directly; normal login ReconcileValuableBagItems conserves known valuable bag stacks into SpecialItems before full sync/save. Generic checkpoint LoadFromSave remains faithful. Test old/new grant/reload/idempotence/count conservation and next UI consumer, not just transferRPC. Details: docs/audits/CHARACTER_PROGRESSION.md.
- Character leveling uses original characterConst.breakData[stage].availableExpItems and levelUpExp/levelUpGold (Lua charinfoutils/charupgradectrl). Positive expGain alone is not sufficient. Aggregate duplicate request IDs and prevalidate ALL cards/stage/counts/overflow/gold before consuming anything; reject mixed-invalid requests without partial loss. Initial1card=50EXP=Lv1→4, costs0; stage1 level20→21 costs117EXP/107gold. CharacterLevelUpTests checks production41→80 UpSeq/stats/82/inventory/wallet/save and cap/no-mutation paths. CharBreak/skill semantics, combat EXP and original overflow refunds remain separate work. Preserve a real report before Hot Reload; user reconnect is needed for login reconciliation.

- Detailed construction chain, corrected hypotheses and capture references: `docs/audits/investigation-e1m5/CONSTRUCTION.md`. NPC/marker evidence: `NPC_DIALOG.md`, `NATIVE_GUIDANCE.md` in that directory. Quickbar: `docs/factory_quickbar_wire.md`. Current validation/client status: `docs/audits/VALIDATION.md`, `docs/CONTINUE_STORY.md`. Start with the latest status; historical sections may describe superseded stages.
- Verified build landmarks (RVAs, not fixed process addresses): NPCTracking22AB3F0, CollectNpcSpawnData2659730, SpawnNpc265FCE0, SetNpcPosRot23E75E0; factory StaticDataQuery23923D0, Predictor._FillBuildingInfo2387400, GridMath.TwoPointToRect23AF540, controller spawn2360970/adjust235CF00, GameWorld factory spawn2660540; Core.SyncFactoryContext28A4F60/ProcessToTms28A4B90, Manager.Tick2379370. Use captured metadata to revalidate; IFix may override a base method.
- Mark each result as source/schema fact, native code interpretation, live snapshot, server regression/replay or actual user confirmation. Update contradictory conclusions in the reusable runbook, not just append another historical paragraph. Native/source/test evidence does not prove universal behavior on untested maps.
- Current remaining limits: late scanned-area producers/persistence, complete factory/storage/production/transport simulation, general scheduler/waits/callback continuations, some script event producers and ShowSceneDecoration/GroupCar. Do not claim those complete because context/placement works. If final model is still absent, compare the next live selected region/node/scene and creation/transform path before proposing another patch; do not repeat the already disproven guesses.

- Source-backed side-mission acceptance: see docs/audits/SIDE_MISSION_ACCEPTANCE.md. Automatic independent rules require literal original condition, known target and catalog SHA; current3verified/17unknown. Rift prerequisite e1m10q30 is an area milestone, not dialogue. Background acceptance must preserve even empty tracking and never start travel. Cross-mission objectives use real persisted state; acceptance is not completion. Do not claim NPC acceptance/dungeon gameplay/all side quests restored.

- Rift transport foundation: docs/audits/RIFT_LIFECYCLE.md. Source DungeonTable controls identity/scene/unlocks, not mission-name or map guesses.371→301 with originalUpSeq then24/88/25; Dungeon11 and Empty12 are a true oneof. Native DungeonManager.OnSelfSceneInfo clears enemies: initial dungeon enemies follow25. Persist separate dungeons.json plus nullable diagnostic checkpoint state; do not reset ordinary map history on instance restart. User closedGUI for Core/App rebuild. Entry/leave/restart are NOT victory; challenge/waves/pass/reward/CheckCostStamina remain unfinished. Preserve captured report and obtain actual client arrival before claiming full Rift restoration.

- Rift defeat/shared variants follow-up: docs/audits/RIFT_DEFEAT_VARIANTS.md. User confirmed entry/combat; original loaded88 overlapping enemies. Exact source enemy templateId+level sets choose unique combat owner, derived script/streaming/client92/111 policy, no persistent Hide/kill.9exact/14noncompeting/8ambiguous shared variants reject; do not claim all31 Rift gameplay restored. Actual final run-team death sends309false after32, persisted Failed/no reward/pass/autotravel; reconnect restores failure UI. Leave/restart revives dead run members at existing50% ratio as bounded recovery policy. Full success/waves/timers/rewards remain open. User closed GUI for Core309 rebuild.

- Rift stale-context/save rollback: docs/audits/RIFT_STALE_CONTEXT.md. dungeons.json is a recognized optional backup file; pre-Rift snapshot restores remove it, and slot overwrite preserves absence. SaveAllPlayerState/reload must include Dungeons. Valid new overworld entry may replace stale off-scene run only after full validation, without heal/pass/reward; never bypass loaded/pending/nested run guards. Backup integration tests use isolated temporary roots. No assistant live-save restore/edit. User closedGUI for Core replacement.

- Finite Rift fixed rewards: docs/audits/RIFT_REWARDS.md. Actual deaths of all authored selected combatowner enemies gate reconstructed completion305/309 and374grant.260Dungeon6→101→261→308 requestUpSeq; inventory receipts atomically commit with items, runkey first, no success on IOfailure. Resource perrun/onceReward perDungeon.60s popup leave timestamp is explicit policy, not originalproof. No sidebarX/Yquest found; do not invent it. CheckCostStamina sourceGreaterEqual3/target1 missingcatalog remains separate, no fakeexpense. Puzzle/dynamic/randomreward/start307timer remain unfinished. Coreunchanged; userHotReload/reconnect/livepopupcheck pending.

- Rift rewardUI correction supersedes old263/264 claims: docs/audits/RIFT_REWARD_UI.md. Native260createspack/cache;101appends positiveitems;261finalizes;308openspopup. GetLatestRewardPack removescacheentry; retry/reconnect reconstruct display via260/261virtual4items/308, never101/regrant. Blanklist mayleave skipoverlayactive (Lua inference), manualbutton/renderedfix stillneedsusercheck. Actual373autotimeoutreturn confirmedlaterlog, notmanualbuttons. Coreunchanged.

- User balance policy1December2026: new fixed Rift item rewards are×10, applied only inside DungeonHandler. DungeonRewardMultipliers stores the granted factor with the same atomic inventory receipt; retries/reconnect use it, legacy receipt without metadata means×1. Never multiply shared source reward tables or top up/regrant old claims. Preserve onceReward/death/completion guards and checked preflight quantities. See docs/audits/RIFT_REWARD_MULTIPLIER.md.

- AIC actionless entry: docs/audits/AIC_ENTRY.md. Strict generated setup admission allows trigger1/3/4 with unchanged full original proof guards;8verifiedentries, additions e1m9/map1 ande2m5/map6. Real Andre target40035/arrival af609050 remains incomplete. Current trackedgpl4CostStamina is separate; do not force track or cost completion. User chooses AIC journal. No arbitrary empty/dialog/hidden skips.
