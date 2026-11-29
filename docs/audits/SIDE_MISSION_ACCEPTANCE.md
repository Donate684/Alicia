# Source-backed automatic side-mission acceptance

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
