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
    │   │   ├── INetworkHandler.cs       # Network handler contracts
    │   │   ├── PacketSniffItem.cs       # Packet inspector model
    │   │   └── Packets/
    │   │       ├── CsHead.cs            # Protobuf request/response header
    │   │       ├── GamePackets.cs       # Scene, character, factory, movement & sync packets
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
    │   │   ├── MissionConfigLoader.cs   # Loads missions_catalog.json & TextTable fallbacks
    │   │   ├── PlayerSaveManager.cs     # Per-UID world, inventory, mission & script saves
    │   │   └── TableAssetsLoader.cs     # Loads SparkBuffer tables (Item, Scene, Enemy, etc.)
    │   ├── Game/
    │   │   ├── GameServer.cs            # TCP Game server host & session loop (port 1337)
    │   │   ├── GameServer.Combat.cs     # Monster/char kill, entity create/destroy, rest/revival, teleports
    │   │   ├── GameServer.Dispatch.cs   # Command routing, CsMergeMsg & leader movement/AOI
    │   │   ├── GameServer.Gm.cs         # Built-in GM command parser & execution
    │   │   ├── GameServer.Login.cs      # Login handshake & character/bag/scene sync
    │   │   ├── GameServer.Scene.cs      # Scene load finish, story teleports & spawn prep
    │   │   ├── GameServer.Story.cs      # LevelScript, mission, quest, dialog & guide handlers
    │   │   ├── LevelScriptManager.cs    # LevelScript states, proximity activation & saves
    │   │   ├── LevelScriptManager.Runtime.cs # Action-graph triggers, property updates & resets
    │   │   ├── LevelScriptGraphExecutor.cs   # EmbeddedActionMap interpreter
    │   │   ├── LevelScriptGraphExecutor.Getters.cs # Blackboard & condition getter evaluation
    │   │   ├── MissionManager.cs        # Episode/mission/quest state machine & condition eval
    │   │   └── SceneInterestManager.cs  # Spatial AOI visibility, reveal/hide & dead entity pool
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
        │   └── WindowStateManager.cs    # Window size, position, and maximize state manager
        ├── ViewModels/
        │   └── MainWindowViewModel.cs   # UI state, log dispatcher, sniffer buffer & metrics
        └── Views/
            └── MainWindow.axaml         # Main dashboard, live console & packet inspector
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
* **Inspect Client Logs:**
  ```powershell
  Get-Content "$env:USERPROFILE\AppData\LocalLow\Hypergryph\Endfield_TAlpha\Player.log" -Tail 100
  ```
