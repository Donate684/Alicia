# Localization moved to Alicia.RuTrans

The studio is now a standalone sibling project at `../Alicia.RuTrans/`.
Read its `AGENTS.md`, `README.md` and `docs/LOCALIZATION_RULES.md` before editing it.

Alicia server has no localization editor/library/CLI dependency. It keeps only
`src/Alicia.App/Services/GameLanguagePreferences.cs` and its ru/en UI selector.
The selector reads/writes Client/alicia_language.json without touching translator data.

Active translation database: `../Alicia.RuTrans/localization-workspace/`.
Old `localization-workspace.extracted-*` is a frozen SHA256-verified rollback copy.
Never edit both databases or re-import older discarded ASS translations.

Studio launch: workspace START_RUTRANS.bat, or Alicia.RuTrans/START_RUTRANS.bat.
Studio build/test: dotnet build Alicia.RuTrans.slnx / dotnet test in that directory.
CLI moved to Alicia.RuTrans/tools/Alicia.TextCatalog. Install remains explicit only.
The installed game dictionary, ru/en choice and native diagnostics were not changed.
