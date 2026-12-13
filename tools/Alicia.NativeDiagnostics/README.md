# Optional TAlpha native diagnostics

## Enemy runtime comparison (2026-11-29)

`@enemy-state|TAlpha|summary` reads bounded live enemy state; template `enemy-state-targets.tsv`. Change a comment after the user enters, then compare snapshots around the same fight and between maps. It validates the fixed GameInstance code/slot/runtime classes, reads GameWorld/ObjectContainer dictionary entries through closed runtime field metadata (max4096 per dictionary/64 enemies), and bounded component lists(max128). Outputs runtime object address+instanceUID+serverID, dead/finished/cinematic flags, root/current/born position, original level/group/AI override, AbilitySystem HP and EnemyController inFight/hatred/AI component state. No gameplay invocation, hooks, writes or arbitrary heap scan. Class layouts are specific to this verified TAlpha build.

Snapshots are non-atomic; repeat important observations. `UNAVAILABLE` is not empty state, and enemyCount0 is not proof of no mobs: metadata/layout/bounds can exclude objects. Reused addresses require instanceUID comparison; changing serverID alone does not establish recreation. HP/fight transitions require repeated samples for the same instance. Missing component data is unknown, not zero or disabled.

After user-requested item Source navigation restoration (2026-11-30), the installed
diagnostic-enabled loader is SHA256A751B69432AA69E6D9104FD5F6366C4A8D5C593204C86074C7B4A85940435143.
Read-only collector/standing enemy request remain; separate requested ItemSources
module supplies a reconstructed regional map link. Original108578251C20 rollback
slot unchanged; previous DLL/manifest in before-item-source-20261130-181104.
Localization hashes unchanged. Actual user click confirmation pending.

Previous enemy build SHA256794EDC7767470C3E6E705B05EC6E176CA6081E6E9677A0A79D2DC3DF5A10FBB5. Normal-loader rollback remains108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD in the existing baseline slot. Previous target request saved there as enemy-targets-before-20261129.tsv. Installation was guarded and readback-verified with game process absent, at16:18. User launches/controls gameplay. Diagnostics stay installed by user request; no automatic restore.

This collector queries IL2CPP metadata and saves native code windows from the running client. It is useful when `GameAssembly.dll` is packed on disk. It does not pause the process, set breakpoints, modify gameplay state, or dump the player heap. It is a diagnostics collector rather than a full interactive debugger.

The original collector exposed the Relay Tower failure: `FCQuickBarType.Inner=0`, `Outer=1`, `Max=2`; native `SyncFactoryContext` reads four bars of eight slots per type. The resulting fix is server-only; the working client retains its original loader and Lua.

## Current-loader rollback slots

When the normal loader has legitimately been rebuilt, the historical installation slot must refuse to overwrite it. Verify the current DLL against its trusted normal build/backup first, then pass `-BaselineSha256 <full SHA256>` to select a separate rollback slot for Build, Install and Restore. A new slot accepts only that exact current DLL, and an existing slot must retain the same full original hash. Earlier slots/backups are preserved. Do not change an old manifest to bypass its guard.

For the Soth guidance investigation installed on2026-11-29, the verified normal-loader baseline is `108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD`. Its separate slot is `%APPDATA%/Alicia/native_diagnostics/AF28B2E0D6E4-04D60269287D-108578251C20`. The client DLL matched both the normal `Patch Client/target/release/ext.dll` and the existing binding-20261128 backup. Restore and reinstall were hash-verified before the user-controlled game launch. With the game closed, restore this baseline using:

```powershell
.\tools\Alicia.NativeDiagnostics\Manage-Diagnostics.ps1 -Action Restore -BaselineSha256 108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD
```

Guidance targets: `guidance-targets.tsv`. The previous client request file was saved in that slot as `guidance-targets-before-20261129-021543.tsv`. Restore the previous request file as well when collection ends. Instrumentation is temporary and is not a gameplay/navigation fix.

## Build, enable, restore

From the Alicia repository in PowerShell:

```powershell
.\tools\Alicia.NativeDiagnostics\Manage-Diagnostics.ps1 -Action Build
# Close the game before the next command. Alicia may stay open.
.\tools\Alicia.NativeDiagnostics\Manage-Diagnostics.ps1 -Action Install
# Launch the game normally; examine Client/AliciaDiagnostics/<capture>/.
# Close the game before restoring the original loader.
.\tools\Alicia.NativeDiagnostics\Manage-Diagnostics.ps1 -Action Restore
```

Build compiles a copy of the existing `Patch Client` project. It leaves the project's real sources and output untouched. Install verifies a per-installation rollback copy under `%APPDATA%/Alicia/native_diagnostics/`; Restore refuses to overwrite a DLL that differs from the recorded original or diagnostic version. The collector is not installed by a server build or Hot Reload.

## Select targets without rebuilding

Edit `Client/AliciaDiagnostics.targets.tsv` while a diagnostic loader is running. The background collector checks once per second and captures each changed request into a new directory. To request the same targets again, change a comment. Remove the request file to leave the collector idle.

Each non-comment line has three fields separated by `|`:

```text
Beyond.Gameplay|RemoteFactoryCoreSystem|SyncFactoryContext
Beyond.Gameplay|RemoteFactoryCoreSystem|@methods
Beyond.GEnums|FCQuickBarType|@enum
```

An exact method name saves RVAs and up to 8 KiB of code for each matching overload, bounded by the readable memory region. `@methods` lists methods without saving their code. `@enum` reads literal values of a 32-bit enum; use it only with actual enum classes. Targets are searched across the loaded IL2CPP images, so the script is not tied to a specific assembly name.

`@fields` lists field names, offsets and types without reading object instances.
`@gate-state|TAlpha|70692,70693,70737,950002` captures up to 12 explicitly
named actors. It reports their electric links and signal phases and reads
the initialized interactive graphs when their JSON is available. Capture the
same actors before and after a gate closes and compare with packets 21 and 94.
`@camp-gate-state|TAlpha|summary` reads the camp's two battery circuits in
`map01_lv002`. Compare snapshots with the switch off and on. The output lists
loaded actors, links between electric nodes, signal phases, and interactive
action JSON when present. Matching the linked node addresses to the printed node
addresses shows which authored connections the client actually instantiated.
`@classes` treats the namespace as a prefix (or `*`) and the class column as a
case-sensitive name fragment, listing matching loaded classes. Method captures
also report return types. These modes query metadata without changing game state.

For an exact string-literal slot identified in saved native code, use
`@literal|6E8AFA8|wrapper_property_key` (hexadecimal GameAssembly RVA, diagnostic
label). This reads a bounded UTF-16 string through the initialized slot; it never
calls a gameplay method or initializes an unresolved slot. An unresolved result
may require entering the relevant scene and changing a request comment to retry.
This mode requires the collector build that includes `read_string_slot`.

Each capture contains `targets.tsv`, `symbols.log`, and `<RVA>.bin`. Addresses in the log are RVAs relative to the loaded GameAssembly. A code window may contain neighbouring functions; use the method map to identify boundaries. The collector does not automatically resolve called methods or interpret protobuf layouts.

For offline disassembly, open a saved code window in an x64 disassembler using its filename RVA as the base address. The first collector's source, saved code windows and original DLL backup also remain under the local client diagnostics/backup directories.

## Validation

### Bounded factory state snapshot (2026-11-29)

`@factory-state|TAlpha|summary` reads a fixed set of live factory fields: selected region/scene, context node counts, timer origin, queued changes, and world/controller counts. This is a non-atomic snapshot, not a heap dump. It invokes no gameplay methods, changes no game state and installs no hooks. It validates the known TAlpha manager-getter slot and runtime object types, and bounds each memory read with VirtualQuery. Unknown layouts or missing instances produce `FACTORY STATE UNAVAILABLE`; never interpret that as an empty game state. Original code/metadata modes still work.

Use factory-state-targets.tsv and change its comment after the user enters gameplay: an initial startup capture can precede GameInstance creation. The expanded collector must be rebuilt and installed with the game closed using the current verified baseline slot. Keep the original loader backup. The user has requested retaining diagnostics while client restoration continues.

The original collector was exercised against the real TAlpha client and its output led to the verified quickbar fix. The reusable collector and isolated build script are compiled as a separate development tool. Installing the generalized collector is optional; it is left disabled in the working client.
