# Alicia.ClientPatch

Standalone native client patch workspace for game about factories.

## Layout

- `patch/` — `ext.dll` (`beyond-patch`): FairGuard wait, HTTP redirect to `127.0.0.1:21041`, CrashSight/telemetry blocker, `MockLoginWithCallback` bypass, EN -> RU runtime localization (`alicia_ru.json`), RichText tag expansion, Cyrillic `TMP_FontAsset` fallback (`ru_font.ttf`), and item source link.
- `proxy/` — `version.dll` (`version-proxy`): WinMM/version proxy loader that loads `ext.dll` on game startup.
- `dist/` — release `ext.dll`, `version.dll`, and `ru_font.ttf` (`HarmonyOS Sans SC Medium`, unmodified).

## Build & Test

```powershell
cargo test --workspace
cargo build --workspace --release
```

Or run `build.bat --no-pause` to test, build release, and update `dist\ext.dll` and `dist\version.dll`.

## Third-Party Notice

- `dist/ru_font.ttf` is an unmodified copy of **HarmonyOS Sans SC Medium** (Copyright 2021 Huawei Device Co., Ltd. & Hanyi Fonts), bundled under the HarmonyOS Sans Fonts License Agreement.
