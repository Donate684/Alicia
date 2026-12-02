# Waltzing in the Old Mines: missing first objective — 2 December 2026

Superseded for hidden-link generation/comparer semantics by BRANCH_ENTRY_GATE.md.
The original monitor uses NotEqual1, not the old catalog equality default.

Fresh report `6eb8bb39` (11:01:36 UTC), 231 logical inputs641..871, ends on
map01_lv006 at454.98/60.25698/511.4. Live13:06 Kyiv state agrees:
mission_mai_e2m6 accepted/tracked, q#7dfd17 Processing, zero objectives.
The preceding e2m9 is Completed/SucceedId0. This is not a stale door/core report.

Original retained mission JSON/tail proves first-visible7dfd17 is AutoSucceed1,
trigger4, no objectives, requirements, reward, failure condition or client actions
on ANY port; no mission-global headers. The next visible600efc owns original
ReachDestination0febeae7/area61. Area10000 already exists in sub_e2m6 with original
TriggerObserver geometry. No area/position/template replacement is needed.

The entry was excluded from generated admission because nextHiddenQuestNum=1
had no reviewed link. Add the source-verified entry to existing embedded,
catalog-SHA-bound MissionEntryEvidence; no new general empty-quest bypass.

The hidden binding is explicitly REVIEWED RECONSTRUCTION, not recovered server
ordering: fae685 is the sole hidden trigger4 with no area gate, monitoring real
mission_e2m7 completion. Preserve it alongside600efc. Other hidden stages have
WarningRadio/BatteryRadio2 area gates or trigger1 radio_e2m6q12; do not start or
complete those to make the HUD appear. The original server linkage is unavailable.
The monitor remains incomplete while e2m7 is incomplete.

Reproducible reviewed links (including pre-existing e2m2/e2m9) are retained in
mission-entries/reviewed-entry-links.json. Regenerate with:

```powershell
node tools/Alicia.Inspect/Restore-MissionEntries.cjs docs/audits/mission-entries/source assets/config/missions_catalog.json src/Alicia.Server/Data/mission-entry-evidence.json docs/audits/mission-entries docs/audits/mission-entries/reviewed-entry-links.json
```

Original hashes are recorded in the generated entry; JSON05e77f91, tailcd7909f7.
Catalog/assets unchanged. Existing notification/reconciliation path completes
only the setup and sends111/116 for the unfinished destination. Movement or
reconnect after user Hot Reload reconciles the already accepted setup.
No live saves, client DLL, Core, App or localization were edited.

## Verification

MissionEntryTests checks wrong scene, source area binding, actual captured point
outside destination, pending destination/monitor, preserved tracking, no rewards,
idempotence and save/reload. Real231-input replay entry.scenario.json passes with
strict assets and original ZIP SHA,111/116, both goals pending, unchanged mission
list, deaths and coordinates. This is server replay evidence; rendered client
marker still requires user Hot Reload and movement/reconnect.

The strict real-report scenario also verifies /Visible/10000/EntityType=32: the
original area actor is streamed to the client, not just present in definitions.
