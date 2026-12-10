# Alicia.ClientPatch

Standalone native client patch workspace for game about factories.

## Layout

- `patch/` — `ext.dll` (`beyond-patch`): FairGuard wait, HTTP redirect to `127.0.0.1:21041`, CrashSight/telemetry blocker, `MockLoginWithCallback` bypass, EN -> RU runtime localization (`alicia_ru.json`), RichText tag expansion, Cyrillic `TMP_FontAsset` fallback (`ru_font.ttf`), and item source link.
- `proxy/` — `version.dll` (`version-proxy`): WinMM/version proxy loader that loads `ext.dll` on game startup.
- `dist/` — release `ext.dll`, `version.dll`, and `ru_font.ttf` (`HarmonyOS Sans SC Medium`, unmodified).

## Read-only native diagnostics

The current patch includes the passive Alicia diagnostic collector after IL2CPP
initialization. It reads explicit requests from `Client/AliciaDiagnostics.targets.tsv`
and writes timestamped metadata/code windows under `Client/AliciaDiagnostics/`.
It does not invoke gameplay, install hooks, scan the heap or change player state.
The collector source is synchronized from
`Alicia/tools/Alicia.NativeDiagnostics/alicia_diagnostics.rs`; maintain both copies
when changing the collector. Existing localization and login modules are unchanged.

Use the current `Alicia.ClientPatch` workspace for all patch builds. The legacy
`Patch Client` workspace is retired for this installation. The server's
`Manage-Diagnostics.ps1` now stages this current package and retains verified
rollback slots. Never deploy a loaded DLL; close the game first.

Diagnostic installation on 1 December 2026: normal baseline `3F3DD9AD...`,
collector-enabled build `E49DBA4A...`. Full hashes and rollback directory are in
`Alicia/docs/audits/anchor-core-source/clientpatch-diagnostics.json`.

## Offline recompilation experiments

The [IntCompare experiment](experiments/intcompare/README.md) translates a captured native comparison routine to C, builds a standalone DLL and checks it against the original instructions. The camp gates use their original client logic. See the [Alicia investigation workflow](../Alicia/docs/RESTORATION_TOOLS.md#partial-recompilation-for-unresolved-client-behavior) for when to use the experiment and when a client patch is warranted.

## Rift map travel

The map shows tracking until the server confirms that the Rift entrance is
open. The same panel then shows the existing teleport button. The patch reads
the original map sync and modify messages. The game's bundled `require_ex` compiles source
with Lua `loadstring`. The patch adjusts the matching map controller source in
`Beyond.Lua.LuaManager.LoadLua`. The client applies the usual map travel restrictions and calls
`TeleportToEntity` through the existing scene teleport path. Alicia validates the discovered entrance
and loads its world position. Starting the encounter still uses the Rift menu.

## Alpha HUD

The client patch keeps the dedicated Alpha HUD panel closed. This hides the
technical-test notice and on-screen UID without changing the account ID.

## Warehouse entry hint

The mission HUD displays “Enter the warehouse” or “Пройдите в складскую зону”
on the empty introductory stage of “Warehouse Rescue”, using Alicia’s EN/RU
selection. The regular objectives take over when the player reaches the
authored warehouse trigger. The patch only supplies text to the HUD.

## Build & Test

```powershell
cargo test --workspace
cargo build --workspace --release
```

Or run `build.bat --no-pause` to test, build release, and update `dist\ext.dll` and `dist\version.dll`.

Run `build.bat --public --no-pause` for player DLLs in `dist\public`. This
build omits the patch console, diagnostic reports, native collector and the
proxy's locale experiment. The localization status used by the installer
remains available. Alicia's `build-public.bat` packs this variant into
`client.alice`.

## Third-Party Notice

- `dist/ru_font.ttf` is an unmodified copy of **HarmonyOS Sans SC Medium** (Copyright 2021 Huawei Device Co., Ltd. & Hanyi Fonts), bundled under the HarmonyOS Sans Fonts License Agreement.
