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

Verified installation, 1 December 2026: normal baseline `3F3DD9AD...`, current
collector-enabled `E49DBA4A...`. Full hashes and rollback directory are in
`Alicia/docs/audits/anchor-core-source/clientpatch-diagnostics.json`.

## Build & Test

```powershell
cargo test --workspace
cargo build --workspace --release
```

Or run `build.bat --no-pause` to test, build release, and update `dist\ext.dll` and `dist\version.dll`.

## Third-Party Notice

- `dist/ru_font.ttf` is an unmodified copy of **HarmonyOS Sans SC Medium** (Copyright 2021 Huawei Device Co., Ltd. & Hanyi Fonts), bundled under the HarmonyOS Sans Fonts License Agreement.
