# Source-backed automatic side-mission acceptance

## Triage on 2 December 2026

Run the structural audit separately from the acceptance extractor:

```powershell
$auditDir = Join-Path $env:TEMP 'alicia-side-missions-audit'
dotnet run --project tools/Alicia.Inspect -- content-audit $auditDir --kind missions
node tools/Alicia.Inspect/Restore-MissionAcceptance.cjs docs/audits/mission-sequence/episode-source assets/config/missions_catalog.json (Join-Path $auditDir 'mission-acceptance.json')
```

The audit classified 8 of the 17 `mission_sid_*` entries as `OrphanedOrCut`.
The other 9 have structural links, which can include consumers of mission
state. Neither category establishes that the player can accept the mission.
The acceptance extractor still emitted 3 supported rules and 17 issues across
the independent automatic mission families.

- **Duty bound** (`mission_sid_e1m1`): original `episode_sid_1` reference 1002
  is `CheckTalkFinish(dlg_side1m1q1)`. The dialog names the Hub Base logistics
  machinist, placed as actor 60019 on `map01_lv001`. The exported NPC dialog
  selector is a two-byte placeholder. The first visible quest
  `q#945c67` has no objectives or client actions and declares five hidden
  successors. Verify the selector and successor ownership before wiring live
  acceptance so that the mission can actually proceed.
- **Warehouse reboot** (`mission_sid_e1m9`): original reference 1001 is
  `CheckTalkFinish(dlg_side1m9q0)`; the episode also has a mode parameter.
  Resolve that parameter and the two initial dialog objectives together.
- **The rogue trader** (`mission_sid_e1m4`): original reference 1003 checks
  `mission_mai_e1m9 == Completed`. The episode and catalog both leave the
  scene field empty. Valley Pass script 70000 also emits
  `acceptmission_sid_e1m4` on a branch of the `mission_mai_e2m1` completion
  event. Trace both paths before treating the episode condition alone as the
  full activation contract.

The 8 entries under `mission_side_*` and `mission_005_gameplay_*` have no
quest definitions in the current catalog. The current save had no accepted
`mission_sid_*` missions at the time of the audit. This pass changed neither
gameplay behavior nor saves.

29 November 2026. User requests restoration of side missions, starting with PAC
initialization waiting for Rift. This is a common acceptance layer, not a claim
that all side-mission gameplay or NPC acceptance has been restored.

Original episode_gpl_1 managed reference 1001 is CheckQuestState: literal
mission_mai_e1m10_q#30 == Completed(3). The quest itself is ReachDestination
e1m10_1 OR e1m10_2, not CheckTalkFinish. AcceptMode.Automatic is 2; enum None0,
NotDefined1 and NPC3 are distinct. No synthetic acceptance derived from a HUD
dependency or quest ID. Original episode JSON/tails are retained under
mission-sequence/episode-source; their SHA256s accompany each generated rule.

Restore-MissionAcceptance.cjs reads original managed references, accepts only
literal known CheckQuestState/CheckMissionState completed-equality, no unresolved
mode parameters/external forbid, matching catalog type/mode/scene/requirePrev.
Generated evidence is bound to the entire catalog SHA. Regenerate from Alicia:

```
node tools/Alicia.Inspect/Restore-MissionAcceptance.cjs docs/audits/mission-sequence/episode-source assets/config/missions_catalog.json src/Alicia.Server/Data/mission-acceptance-evidence.json
```

Three verified rules: gpl_e1m3 after main e1m10 q30; gpl_e2m3 and gpl_e2m4 after
gpl_e2m1 completion. Seventeen automatic independent candidates remain unknown:
unsupported/missing conditions, unresolved forbids/parameters, catalog mismatch
or absent scene. These are listed in generated Issues and are not autoaccepted.
NPC/manual acceptance, other side quest event types, dungeon combat and rewards
are not established by this change.

MissionManager reconciles eligible independent missions after normal updates and
when synchronizing scene requirements on reconnect. Acceptance persists through
the ordinary save path. Background acceptance preserves tracking, including empty
tracking, and does not initiate scene travel. Side continuation cannot steal
tracked main mission. Existing main progression still tracks its successor.
Cross-mission state objectives reevaluate actual persisted states; accepting Rift
does not complete PAC q40. Actual guide_group_dungeon completion uses the existing
guide event, mission completion and reward pipeline. No grant/GM/save rewrite.

Rift original target is entity30007/int_dungeon_entry on map1/sub02, authored
381.106262/107.137253/298.102142. Existing tracking resolver returns it; existing
guide requirement resolver requests guide_group_dungeon. Client marker/UI and
subsequent dungeon gameplay still need live validation.

Fresh pre-update report episode-20261129-205224-344-ef47060e7c584b77b4fe9e77fb7d5797.zip
SHA256 414E9FDF5CD29740CA22151A7F52910D4D2AEF4A3B33D63840B4F2B5DFB3EBD2.
Isolated replay: compatible, 250 retained inputs, no issues or output/state
differences. It lacks a new reconnect/scene-requirements event, so unchanged replay
is regression evidence, not proof that the acceptance fix ran in that window.
Three new tests cover premature rejection, actual area milestone, tracking,
entity/guide demand, real guide completion/reward, main continuation, persisted
reconnect and repeated calls; later-map independent mission gates and unknown
rules also covered. 217 tests pass; Inspect builds without warnings/errors;
both external smoke tests and three pinned scenarios pass. Audit/index regenerated.
Native diagnostic targets restored; collector DLL unchanged. User operates Hot
Reload/reconnect; live saves, Core/App, localization and original assets untouched.
