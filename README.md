# Alicia.ClientPatch

Standalone native client patch workspace for *Arknights: Endfield* (`Endfield_TAlpha.exe`).

## Layout

- `patch/` — `ext.dll` (`beyond-patch`): FairGuard wait, HTTP redirect to `127.0.0.1:21041`, CrashSight/telemetry blocker, `MockLoginWithCallback` bypass, EN -> RU runtime localization (`alicia_ru.json`), RichText tag expansion, Cyrillic `TMP_FontAsset` fallback (`ru_font.ttf`), and item source link.
- `proxy/` — `version.dll` (`version-proxy`): WinMM/version proxy loader that loads `ext.dll` on game startup.
- `dist/` — release `ext.dll` and `version.dll` artifacts.

## Build & Test

```powershell
cargo test --workspace
cargo build --workspace --release
```

Or run `build.bat --no-pause` to test, build release, and update `dist\ext.dll` and `dist\version.dll`.
