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
     * Must include `Detail.CharList` populated with active team operators.
     * Must include `UnlockArea = [ SceneName ]` (e.g. `["map01_dg003"]` or `["map01_lv001"]`).
     * Must include `SelfInfoReason = 0` (`EnterScene`).
     * Must include `Empty = new SceneImplEmpty()` (tag 12).
     * Must include `RevivalMode = 0` (tag 13).
  6. **`SceneMonster`, `SceneInteractive`, and `DynamicParameter` Serialization:**
     * `SceneMonster` MUST include `OriginId` (tag 2) and `Level` (tag 3).
     * `SceneInteractive` MUST include `OriginId` (tag 2) and `Properties` (tag 4).
     * **STRICT PROHIBITION:** Never write custom/partial `LvProperty` converters for interactives! Always reuse `LevelScriptManager.ConvertProperties` so `Vector3` (`type=11 -> ValueType=6, ValueFloatList[3]`), `Float` (`type=5 -> ValueType=5, ValueFloatList[1]`), and `Vector3List` (`type=12 -> ValueType=6`) serialize into the exact `ValueFloatList` field. Mismatches crash `GameplayNetwork._Handle_ObjectEnterView -> ParamVariableExtensions.ToVariable` with `ArgumentOutOfRangeException`.

### 2.3. Scene Load, Prologue & Login Handshake Sequences
1. **Login Handshake Sequence (`SendLoginSequenceAsync`):**
   * Step 1: `ScSyncBaseData` (CmdId: 2)
   * Step 2: `ScSyncWallet` (CmdId: 70)
   * Step 3: `ScItemBagSync` (CmdId: 100) — GridLimit = 30
   * Step 4: `ScSyncCharBagInfo` (CmdId: 60) — active squad (`chr_0003_endmin` in Prologue; 4 operators in Free-Roam) with full `SkillInfo` and `MemberInfo`
   * Step 5: `ScSyncAllUnlock` (CmdId: 160)
   * Step 6: `ScSyncAllGuide` (CmdId: 140)
   * Step 7: `ScSyncAllMission` (CmdId: 110) — real catalog missions/quests (`missions_catalog.json`)
   * Step 8: `ScSyncAttr` (CmdId: 150) & `ScCharSyncStatus` (CmdId: 87) for all owned operators
   * Step 9: `ScFactorySyncContext` (CmdId: 201)
   * Step 10: `ScSyncAllBitset` (CmdId: 165)
   * Step 11: `ScSyncAllMail` (CmdId: 400) — empty list `[]`. Do NOT send duplicate `ScNewMailNotify` on login to prevent dictionary key collision in Unity's `MailSystem`.
   * Step 12: `ScSyncAllRoleScene` (CmdId: 20)
   * Step 13: `ScEnterSceneNotify` (CmdId: 24) — new accounts start in `map01_dg003` (`SceneId=11`) at `(825.11, 14.602, 421.61)`; Free-Roam / completed Prologue spawns in `map01_lv001` (`SceneId=21`) at `(469.0, 107.11, 217.83)`.
2. **Prologue (`map01_dg003`) -> Free-Roam (`map01_lv001`) Cutoff (TAlpha 0.1.4 Client Limitation):**
   * *Endfield TAlpha 0.1.4* client bundles omit the InnerTower geometry/NavMesh at `(596.0, 10.0, 1163.0)` targeted by `Script 13` / `mission_mai_e0m1_q#17`.
   * Do NOT activate `Script 13`. When `is_FMV02_End=true` completes `q#99` (or when loading a save on `q#17` / `PosY < -50`), complete `mission_mai_e0m1` (`MissionState = 3`) and transition seamlessly to `map01_lv001` via `TransitionPrologueToFreeroamAsync`.
3. **Scene Load Finish Sequence (`CsSceneLoadFinish` -> CmdId 88):**
   * **Phase 1:** `PrepareSceneForActiveQuests` initializes active `LevelScript` graphs, mission areas, and disables stale prologue blocker scripts (`19`, `10000` past `q#13`; `20006` vs `10001`).
   * **Phase 2:** Server notification `ScObjectEnterView` (CmdId: 21) with `CharList`, visible `MonsterList`, and `InteractiveList`.
   * **Phase 3:** Server notifications `ScSyncAttr` (CmdId: 150) & `ScCharSyncStatus` (CmdId: 87) for characters 1..N.
   * **Phase 4:** RPC Response `ScSelfSceneInfo` (CmdId: 25) carrying `head.UpSeqId`, `LevelScripts`, `UnlockArea = [sceneName]`, `Empty`, `RevivalMode = 0`.
4. **Sub-Packet Framing (`CsMergeMsg` -> CmdId 500) & Dynamic Monster Spawning (`CsSceneCreateEntity` -> CmdId 92):**
   * Unpack `CsMergeMsg` sub-frames using `[subHeadLen: u8][subBodyLen: u16le]` and dispatch iteratively.
   * For `CsSceneCreateEntity` matching `SceneData.EnemiesById`, register via `TryRegisterExternalMonsterSpawn` (tracking wave `enemyCount`) and push `ScObjectEnterView`.

### 2.4. Universal State Storage ("One State = One File")
- ⚠️ **ATOMIC, CLEAN CONFIGURATION PERSISTENCE:**
  - Window metrics, positions, and user settings are persisted in `%APPDATA%\Alicia\window_state.json` via `WindowStateManager`.
  - Per-UID player saves live in `%APPDATA%\Alicia\saves\<uid>\` (`world.json`, `inventory.json`, `missions.json`, `level_scripts.json`) managed by `PlayerSaveManager`.
  - Safe, atomic write pattern: serialize to temp `.tmp` and `File.Move(..., overwrite: true)`.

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
├── assets/
│   ├── config/
│   │   ├── missions_catalog.json         # 164 missions & 1,147 quests decoded from VFS
│   │   ├── dialog/                       # 494 DialogTree JSONs
│   │   └── level_data/                   # 91 scene *_lv_data*.json files (22 scenes)
│   └── tables/                           # 91 SparkBuffer JSON tables (Char, Weapon, Scene, etc.)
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
    │   │       ├── GamePackets.cs       # Scene, entity, combat, factory, movement & sync packets
    │   │       ├── LoginPackets.cs      # Login handshake contracts
    │   │       └── StoryPackets.cs      # LevelScript, mission, quest, dialog & guide packets
    │   └── Server/
    │       └── IServerHost.cs           # Host contract for dynamic server loading
    │
    ├── Alicia.Server/                   # High-performance server implementation
    │   ├── Config/
    │   │   └── ConfigServer.cs          # HTTP Remote Config server (port 21041)
    │   ├── Data/
    │   │   ├── LevelDataLoader.cs       # Loads all *_lv_data*.json scenes
    │   │   ├── LevelDataModels.cs       # SceneData, LvShape, entity & property models
    │   │   ├── MissionConfigLoader.cs   # Loads missions_catalog.json & fallback tables
    │   │   ├── PlayerSaveManager.cs     # Atomic per-UID save persistence
    │   │   └── TableAssetsLoader.cs     # Loads SparkBuffer game tables
    │   ├── Game/
    │   │   ├── GameServer.cs            # TCP listener, session loop & asset bootstrap
    │   │   ├── GameServer.Combat.cs     # Combat, entity spawn/kill, triggers & teleports
    │   │   ├── GameServer.Dispatch.cs   # Command routing, CsMergeMsg & movement/AOI
    │   │   ├── GameServer.Gm.cs         # GM console command processor
    │   │   ├── GameServer.Login.cs      # Auth & login handshake sequence
    │   │   ├── GameServer.Scene.cs      # Scene load finish & prologue->freeroam transition
    │   │   ├── GameServer.Story.cs      # LevelScript, quest, dialog & guide handlers
    │   │   ├── LevelScriptGraphExecutor.cs         # Universal LevelScript action executor
    │   │   ├── LevelScriptGraphExecutor.Getters.cs # Condition/getter evaluator & blackboard
    │   │   ├── LevelScriptManager.cs               # Scene script state & property conversion
    │   │   ├── LevelScriptManager.Runtime.cs       # Runtime triggers & wave spawn tracking
    │   │   ├── MissionManager.cs                   # Quest state machine & condition evaluation
    │   │   └── SceneInterestManager.cs             # AOI spatial streaming & player state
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

* **Build Server While App Is Running:**
  When `Alicia.App.exe` is running and only `Alicia.Server` changed, build `Alicia.Server.csproj` directly (full `Alicia.slnx` fails to overwrite the running `Alicia.App.exe`):
  ```powershell
  dotnet build Alicia\src\Alicia.Server\Alicia.Server.csproj -c Debug
  ```
* **Build Full Solution (when `Alicia.App.exe` is closed):**
  ```powershell
  dotnet build Alicia\Alicia.slnx -c Debug
  ```
* **Windows PowerShell 5.1 Note:**
  Do not chain commands with `&&` in PowerShell 5.1 (use `;` and `$LASTEXITCODE -eq 0`), and note `rg` / `python` are not installed on `PATH` — use PowerShell (`Select-String`, `Get-ChildItem`) or `.NET` tooling.
* **Launch Server Application:**
  ```powershell
  .\START_ALICIA.bat
  # Or directly:
  dotnet run --project Alicia\src\Alicia.App\Alicia.App.csproj
  ```
* **Hot Reload:**
  When modifying `Alicia.Server` or `Alicia.Core`, run `dotnet build Alicia\Alicia.slnx -c Debug` while `Alicia.App` is running, then click the **⚡ Hot Reload** button in the UI. The updated server assembly loads in-place within milliseconds.
* **Inspect Client Logs:**
  ```powershell
  Get-Content "$env:USERPROFILE\AppData\LocalLow\Hypergryph\Endfield_TAlpha\Player.log" -Tail 100
  ```
