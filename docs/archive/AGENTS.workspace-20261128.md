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
8. **Factory Building, QuickBar & PowerLink Invariants:**
   * `ScdFactorySyncNode.NodeType` uses `GEnums.FCNodeType` (`Hub=3`, `Collector=4`, `Producer=5`, `BurnPower=10`, `PowerPole=11`, `PowerTerminal=18`, `PowerPort=19`; native-verified 2026-11-27), **NOT** `FactoryTable.buildingData[id].type` (`FacBuildingType`, where `power_pole_2` is `2`).
   * `ScdFactorySyncComponent` for `PowerPole` uses `ComponentType = 17`, protobuf oneof tag `20`, a globally unique `ComponentId` per node (`nodeId * 100 + 1`), and `ComponentPos[22]` (`FCComponentPos.PowerPole`) mapping to that ComponentId. These three numeric domains MUST remain distinct (native-verified 2026-11-27). The compatibility root node with type `1` is Inventory, not a physical Hub.
   * Every `ScFactoryModifyRegionNodes` (`213`) or `ScFactoryModifyRegionScene` (`215`) delta MUST be followed by `ScFactoryModify` (`CmdId=202`, empty `{}`) so `RemoteFactoryGameWorldController` commits and spawns the 3D building entity.
   * `FactoryTable.json` maps building IDs to item IDs under `buildingItemData` (not `buildingItemMap`).
   * `InventoryManager.BuildFactoryQuickbars()` MUST send exactly 32 flattened slots (4 bars x 8 slots) for `FCQuickBarType.Inner=0` and `Outer=1`; `Max=2` is a sentinel, never a wire entry. TAlpha native `SyncFactoryContext` indexes `List[bar * 8 + slot]` for all four bars. Login/GM unlock sync also includes legacy `SystemType.FacQuickBar=121`, which `FacQuickBarCtrl` still checks. `guide_group_ppole_qkbar` is enabled; q#110 completes only through the actual client guide-complete request. Do not restore the former 8-slot/three-type workaround or skip the tutorial on quickbar edit/building placement. Live panel/drag/tutorial progression confirmed on the original client.
   * `MissionManager.EvaluateBuildingConditions` evaluates `CheckBuildingStateInArea` (`q#112h2`) against `Inventory.FactoryNodes` `WorldPosition` inside the `TriggerObserver.size` box of `int_building_area` (`building_area_e1m2`).
   * **Open E1m2 factory work:** `power_pole_2` spawns physically, while `q#112` power-wire linking (`guide_group_power_link`, `112h1`, exact `FCComponentPos.PowerPole` key / `ScdFactorySyncInteractiveObject` + pre-placed `power_port_1`/`sp_hub_1` in `map01_lv001`) still needs verification.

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
    │   │   │       ├── FactoryOpPackets.cs          # CsFactoryOp/ScFactoryOpRet & ScFactoryModifyRegion*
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
    │   │   ├── GameServer.Factory.cs    # CsFactoryOp (Place/Dismantle/AddConnection/DelConnection)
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
  When modifying `Alicia.Server` while `Alicia.App` is running, build `Alicia.Server` (avoid overwriting the running `Alicia.App.exe`), then click **⚡ Hot Reload** in the UI (if `Alicia.Core` changed, close `Alicia.App.exe`, build `Alicia.slnx`, and relaunch):
  ```powershell
  dotnet build Alicia\src\Alicia.Server\Alicia.Server.csproj -c Debug
  ```
* **Run In-Repo Tests (Proto schema guard + TCP wire roundtrip + E1m2 progression):**
  ```powershell
  dotnet test Alicia\tests\Alicia.Tests\Alicia.Tests.csproj -c Debug --no-restore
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
* **Where to Look Up Protocol, Game Assets, Client UI Logic & Saves:**
  * **Protobuf schema (`Cs*`/`Sc*`, tags, `packed = "false"`, enums):** `Alicia\docs\proto_reference.rs`
  * **Client Lua UI & logic (`FacQuickBarCtrl`, `GuideCtrl`, `FacConst`, `FactoryUtils`):** `extracted\luascripts\`
  * **Game data tables (`FactoryTable.json`, `Item.json`, `RewardTable.json`, `I18nTextTable_*.json`):** `Alicia\assets\tables\` (and `extracted\TableCfg_Json\`)
  * **Missions, LevelScripts & interactive entities:** `Alicia\assets\config\missions_catalog.json` and `Alicia\assets\config\level_data\`
  * **Live player saves & backups:** `%APPDATA%\Alicia\saves\<UID>\` (`world.json`, `inventory.json`, `missions.json`, `level_scripts.json`, etc.) and `%APPDATA%\Alicia\backups\`
  * **Windows PowerShell note:** `rg` is not installed and PowerShell 5.1 does not support `&&` — use `Select-String` (or `Alicia.Inspect`) and chain commands with `; if ($LASTEXITCODE -eq 0) { ... }`.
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

## Continuation rules — updated 2026-11-27

Read the story handoff before continuing gameplay debugging: `Alicia/docs/CONTINUE_STORY.md` from the workspace root, or `docs/CONTINUE_STORY.md` from the Git repository. It records evidence, current progression, known workarounds, localization migration, and uncommitted changes. Treat saved coordinates and timestamps as a snapshot; re-read current saves/logs before modifying anything.

### Prologue activation and progression

- `ActivateServerTriggeredScripts` MUST NOT treat the mere presence of `OnScriptActive` as permission to execute `OnScriptStart`. Scripts with both headers are excluded from this broad activation path. Prologue script 14 is quest-owned (`q#13`); starting it on an unrelated event teleports the player prematurely and can lock input.
- Prologue arena script 10000 may activate only during wave quests `mission_mai_e0m1_q#100..105`, through the shared `CanActivateScript` gate for client requests and spatial activation. Its large ActiveShapeList ranges alone do not authorize combat.
- Do not restore the removed `AdvancePrologueToQuestIfBehind(q#100)` call in `ApplyScriptEffectsAsync`. Starting a script must not silently complete unrelated mission objectives.
- Preserve the actual quest-linked activation of scripts such as 14. Do not globally skip client cutscenes or guides to avoid a freeze.
- Keep the TCP and asset regressions in `PrologueActivationTests.cs`: an early Patriot vista event must not start script 14 or skip q#5, while the legitimate arena/statue stages remain reachable.

### Localization exchange uses Chinese TXT (user request, 2026-11-28)

- Unknown-speaker cleanup (2026-11-28): never display/copy the placeholder 旁白. Unknown speaker lines are #123 Text; known speakers remain #123 Name: Text (TXT layout 104). Accept legacy 旁白: input as well, and preserve ordinary colons in nameless translations. Old placeholder values remain only in persistent identity/mapping internals to keep every original number stable; do not renumber them. Exclude the placeholder from glossary matching scope.

- Additional explicit split exceptions (2026-11-28): oversized «Архив и документы» and «Без установленного контекста» sections also use at most 300 unique Chinese rows per part (TXT layout 103). SplitReferenceSections changes only sections above 300 and leaves smaller sections/story scenes intact. Current requested splits: archive 490 → 300+190; unclassified 635 → 300+168+167. Retain every occurrence, alias, persistent number, translation and reference record.

- Interface-only exception (2026-11-28): the user requested splitting oversized interface text into parts of at most 300 UNIQUE Chinese originals. ChineseCatalog.SplitInterface keeps exact duplicates/all IDs together; tiny tails below 100 are balanced across the final two parts. Story scenes remain whole and unchanged. TXT layout is now 102. Current interface output: 10 parts (9 x 300 plus 103), 57 total groups; persistent numbers/translations/reference data must not be reset.

- Reference editor (latest user clarification, 2026-11-28): character cards ARE required and are always all copied, together with saved general styleguide rules. Only glossary terms/aliases are filtered against the last copied source batch (Chinese text and speakers); before any source copy, use the visible list. Omit the entire glossary block if no terms match. Do not infer or filter cards by scene membership.
- Reference UI has Rules/Cards/Glossary/Patch tabs and a separate «Карточки + глоссарий» copy action. Mimori-like patch sections are [glossary], [cards], [style], with +, +=, =, ~ old -> new, - operations and before/after preview. Invalid reference patches are atomic failures; unlike translation clipboard acceptance, they do not partially save. No omitted entry is deleted.
- Reference data lives in localization-workspace/reference-data: styleguide.md, glossary.json, characters/<hash>.json. Each card has its own file; full-version backups are under backups/references-*. Keep original catalog, translation records, numerical mappings and runtime dictionary independent. Never populate fake character facts or glossary entries automatically.
- «Применить в игре» was explicitly removed from the UI. No automatic installation or game launch. CLI install remains available only for explicit installation requests. Do not restore the install button or status polling.

- Storage and UI update (2026-11-28): default translator data is now local to the server: Alicia/localization-workspace beside Alicia.slnx, or localization-workspace beside a published executable. LocalizationStorage migrates the full AppData workspace with SHA256 checks and keeps the old source. Do not default back to AppData or overwrite an established local database. storage-migration.json makes migration one-time; explicit CLI --database remains supported.
- UI is intentionally compact: no upper scan/export/import/dictionary/disable toolbar or folder/settings expander. Keep copy/paste/review/accept in the editor, The install button was subsequently removed; do not silently install or import old TXT. No folder watcher in the GUI. CLI import/export/scan/disable remain available explicitly.

- Primary translator workflow now lives in the UI: copy the visible list or selected rows, paste #number Name: RussianText into the editor, preview differences and accept. Exact Chinese duplicates appear once in the UI/clipboard with all IDs/occurrences retained; full source scenes/TXT keep their original repeated lines. A translated speaker name in a UI reply is accepted because identity is the stable number.
- Clipboard acceptance is differential: missing numbers preserve saved state, untouched originals are skipped, invalid/stale/parameter-damaged or conflicting rows are marked and skipped while other valid rows are saved. This explicitly differs from strict all-or-nothing file batch import. Do not require complete model replies or delete existing translations for omitted numbers. Installation in the game remains a separate action.

- The user explicitly discarded the four earlier translations and requested a fresh Chinese → Russian pipeline. Active translations were reset to zero and the runtime dictionary disabled; the old files and metadata are archived under localization/backups/before-cn-txt-reset-20261128-022518. Do not re-import those ASS files or migrate their Russian text back into the new database.
- Default LocalizationWorkspace.Update converts the catalog to SourceLanguage=CN. Only actual Chinese localization values are included; English-only entries are excluded. Translation freshness and formatting validation use Chinese, not English.
- CLI exports/imports TXT (layout 104); the GUI uses the clipboard editor. Each line is exactly #1 ChineseSpeaker: ChineseText; translate only the text after the colon. Preserve the number and speaker. Unknown/no speaker has no label: #123 Text. Known speakers use #123 Name: Text. Escaped \n, \r, \\ represent embedded newlines/backslashes; preserve game parameters and markup.
- STRICT: never split a story scene/conversation/source section between files. Interface text is the explicit user-authorized exception: at most 300 unique originals per part. ChineseCatalog reunites SectionKey units before packaging. Keep repeated dialogue lines and their original order. Combine whole short units into packages targeting about 300 rows, minimum 100 when the catalog is large enough. Large scenes/sections remain whole, with no maximum line limit. Current live output: 49 TXT, 107–3453 rows, 18725 occurrences, zero split scenes.
- Stable numbers, Chinese source text, speaker and all exact-CN target IDs live in cn-txt-mapping.json outside the translator files. Files may be renamed; unknown numbers, changed Chinese sources, lost parameters, changed speaker, conflicting batch translations and missing rows in original-named complete files are rejected. A failed batch never partially saves.
- UI shows the same Chinese packages and retains scene order. Sections with translations appear at the bottom; individual translated lines must not be moved away from their scene.
- Runtime installation emits exact CN → RU ByText only, with empty ById so the same ID in English is not overridden. Existing native v2 supports this; no native rebuild is needed for dictionary updates. The client must use Chinese text language. No fuzzy matching, substring replacements or whitespace normalization.
- Legacy ASS/TXT APIs remain explicit compatibility paths only. Do not automatically return to ASS or English source identity. New default behavior is covered by ChinesePipelineTests.

### Applying translations to the game — agent workflow

LATEST full reference copy override (2026-11-28): «Карточки + глоссарий» ALWAYS copies the entire saved glossary (all terms/aliases/notes), ALL complete character cards and saved styleguide rules via BuildFullContext. No matching against copied text, selected rows, current section or PendingOnly. referenceScope was removed from UI. This explicit user request supersedes all earlier smart glossary filtering instructions. Filtered BuildContext remains only a legacy API; do not reconnect it to the button.

Review copy (2026-11-28): «Перепроверка» copies saved translations for the entire selected section regardless of PendingOnly; its context menu supports selected rows. The user STRICTLY forbids instructions/prompts/CN-RU labels in the clipboard. Output only #number Chinese then #same-number saved Russian, with blank lines between pairs. Preserve exact stable numbers; omit untranslated/active NotRequired rows. Multiple saved variants are separate Russian lines, never invented slash-joined text. Returned corrections use the existing differential clipboard path. Do not import the double original/review block itself as a patch.

Clipboard formatting tolerance (2026-11-28): UI replies allow Markdown punctuation escapes, including \< and \#; strict TXT-file unescaping is unchanged. For known-speaker replies with omitted names, preserve sentence/markup prefixes before a colon (current heuristic: >64 chars or sentence/markup punctuation unless exact original speaker). Do not weaken protected markup/parameter validation. Error Status in preview wraps and has a full tooltip; unknown escape errors include the actual sequence. Keep stable identities and translation data unchanged during parser/UI upgrades.

Latest explicit UI filtering override (2026-11-28): PendingOnly hides completed/NotRequired ROWS even in story scenes; keep partial/stale/conflicting rows. Whole-scene search remains only when PendingOnly is off. Copy list always copies only NeedsTranslation from the visible list, even with PendingOnly off. Copy selected remains explicit and may include ready rows. Empty copy-list reports that nothing needs translation and leaves clipboard unchanged. This user request overrides older UI whole-scene filtering rules; stored story scenes/TXT/order/numbers remain whole and unchanged.

Optional clipboard speaker (2026-11-28): accept #123 Translation for known speakers too, without requiring a colon/name. Keep accepting #123 Name: Translation and translated display names. Persistent numbers identify rows; source freshness, tokens and conflicts remain validated. Strict TXT file speaker validation is unchanged. Before asking to restart the editor for an update, remind the user to preserve any unsaved model reply so it can be pasted again.

FINAL CONFIRMED English runtime (2026-11-28): the user confirmed EN -> RU and requested commit/push. Ordinary CLI install now builds EnglishTranslationBridge for CN catalogs and preserves existing Mode=ru/en; it creates ru only when the settings file is absent. install-en-test remains a compatible explicit test command selecting ru. Old static BuildSnapshot/CN runtime notes below are legacy API/history, not the active CLI path. Keep Chinese-only translator data and EN runtime mapping separate. English disables dictionary replacement without locale/source swaps. Do not restore the old Chinese client pipeline.

LATEST English-client experiment (2026-11-28, explicit user override): translation editor remains Chinese-only, but runtime now uses exact EN -> RU pairs and exact game IDs via EnglishTranslationBridge. Use CLI install-en-test for the current experimental native build; normal install still creates the historical CN snapshot and must not overwrite the test until migration is completed. Conflicting/partially covered EN duplicates use only ById; EN/RU token mismatches are skipped. No CN source override or SwitchEnvLang remains in native. Client language file now stores Mode=ru/en, toggling only dictionary replacement. Original version.dll restored; game PlayerPrefs PLDK_curI18nEnvType was backed up and restored from CN=0 to EN=1 once. Preserve CN translation identities/data and all backups. New test awaits user confirmation; older CN runtime sections are historical.

Language selector (2026-11-28): main sidebar offers Русский / English. ClientLanguagePreferences atomically saves the one client language file, backing up previous settings under Client/language-backups. Russian selects ChineseSimplified + TranslationEnabled=true; English selects English + false. Native resolves/verifies both EnvLang values, disables all Russian dictionary/prototype replacements in English, and gates Chinese source routing by the explicit Chinese selection. Settings apply on next game launch; never delete translation data/dictionaries to switch languages or auto-launch gameplay. Preserve existing language settings during CLI install. Legacy missing TranslationEnabled remains compatible.

CN source resource (2026-11-28): SwitchEnvLang changed EN=1 to CN=0 but the user still saw English (Hits=0). CLI install now independently exports/backups alicia_cn.json (Version=1, ById=Chinese ORIGINALS from CN catalog). Runtime GetText/get_text resolves exact ID -> Chinese source -> normal CN/RU pair only while the real EnvLang getter reports the successfully selected CN. Russian alicia_ru.json keeps ById empty; do not turn this into EN-ID Russian overrides. Unknown IDs keep the original path. alicia_cn_status.json supplies PID/source lookup counters/errors. Preserve both resources independently; a successful language getter is not proof of visible translation.

Review completion (2026-11-28): the UI actions «Не требует перевода» / «Снять отметку» operate on selected rows and all exact-original IDs. TranslationRecord.NotRequiredHash counts as ready only while it matches the current original; changed sources require review. Preserve actual saved Text/OriginalHash/provenance when toggling. These markers never enter the game dictionary. A real accepted translation clears the marker, including an explicit resubmission of the same saved translation. Omitted rows and unchanged originals preserve it. Old databases need no migration or reset.

Latest story ordering (2026-11-28, TXT layout 105): StorySequenceOrganizer reunites whole SectionKey scenes and orders quests by missions_catalog OrderIndex, then dialogue nodes by DialogFlowOrder. Shared continuations follow all alternatives. Name-based links and same-quest dialogue ordering are fallbacks, not proven gameplay chronology; unlinked/test/dungeon material is separate. Preserve repeated spoken dialogue in story UI/clipboard (non-story exact duplicate folding remains). Put speaker-name/channel metadata at scene end. Scene/branch headers are ignored by both imports; all old stable numbers and headerless replies remain valid. Search/pending filters retain the entire matching scene; translated story packages must stay in chronological position. Never reset translations or reference data when regrouping. Current layout has 55 packages, 18 story packages, zero split scenes.

1. Read Alicia/localization-workspace/settings.json for TranslatedDirectory and ClientDirectory. Put new translated TXT into that directory, preserving existing files with backups when replacing them.
2. From Alicia run: dotnet tools/Alicia.TextCatalog/bin/Debug/net11.0/Alicia.TextCatalog.dll install. It imports Chinese TXT, rejects validation errors/conflicts, builds the exact CN → RU runtime snapshot, backs up replaced client files and installs the bundled DLL only when needed. ru_RU.json alone is not installation; runtime reads alicia_ru.json beside Endfield_TAlpha.exe.
3. Dictionary-only updates do not require scanning assets or rebuilding Rust. If the DLL matches the bundle, the snapshot can update while the game runs; allow about two seconds and reopen cached screens.
4. If native source changed, build Patch Client release first, then App/CLI so ClientPatch/ext.dll is current. Before replacing the client DLL the game must be closed; ask the user to close it, never kill gameplay. A refused installation is not completed work. Compare SHA256 of client, release, App and CLI bundled DLLs. Preserve version.dll, ru_font.ttf and uid.txt.
5. User performs live checks. Do not launch/play the game or change saves for localization. Check fresh runtime ProcessId, Loaded, Error and increasing Hits. For CN text-only snapshots native status Entries counts IDs and can be zero: UI also reads the ByText count. Loaded alone is not proof of displayed translation.
6. GUI «Отключить перевод» / CLI disable emits an empty runtime snapshot while preserving new translator work. Never reset translations again unless the user explicitly requests it.

### Working state and diagnostics

- Do not edit live session saves: disconnect first, back up the affected state, and repair only the affected step. Do not reset the profile or auto-complete a quest without an explicit reason and the user's authorization.
- Prefer fresh saves, detailed packets and the existing `Alicia.Inspect` CLI before guessing at protocol/UI logic. `state_dump.json` can be stale; check its timestamp.
- Optional native metadata/code collector: `tools/Alicia.NativeDiagnostics/README.md` in the repository. It is not an always-installed debugger. Close the game before replacing/restoring the client loader and restore the original after diagnostics.
- Distinguish test success from live client confirmation. Quickbar panel/drag/tutorial is confirmed; subsequent power-link progression still needs live verification.
