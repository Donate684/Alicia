# Alicia.ClientPatch

Standalone Rust workspace for the *Arknights: Endfield* (`Endfield_TAlpha.exe`) native client patch (`ext.dll`) and proxy loader (`version.dll`).

- Build & test:
  - `cargo test --workspace`
  - `cargo build --workspace --release`
  - `.\build.bat --no-pause` (builds and copies `ext.dll` and `version.dll` to `dist/`).
- Never deploy `ext.dll` or `version.dll` into `../../../Client/` while `Endfield_TAlpha.exe` is running; ask the user to close the game first and never kill gameplay processes.
- Keep `../../../Alicia.RuTrans/native/Patch` and `../../../Alicia.RuTrans/runtime/ext.dll` in sync if localization (`i18n`) hooks change.

- Native diagnostics now live in this current patch (`patch/src/alicia_diagnostics.rs`), started after IL2CPP readiness. Preserve the passive collector and keep its source synchronized with `../../tools/Alicia.NativeDiagnostics/alicia_diagnostics.rs`. Do not build diagnostics from the retired `../../../Patch Client` workspace.
