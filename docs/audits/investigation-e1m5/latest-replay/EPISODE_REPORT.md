# Server restoration episode report

## Recording identity

Session: f5f76e3a6ceb46fe9e9bcc3fb8f15be3; UID: 000000001; format: 1.
Server fingerprint: 4B411C383C34C9124D36499B89D6308A0053EFE3240DD5986AD3DF66B89B9912; assets: 700; segments: 4; truncated: False.
Recorded logical commands: 112; first event: 1; last event: 112.

## Final recorded state and recent changes

Scene=map01_lv002 (ID=2), position=(270.95767,26.362858,9.020577), pending teleport=False.
Processing quests: mission_mai_e1m5_q#1-2, mission_mai_e1m5_q#2-1, mission_mai_e1m5_q#3
- Event 93: /World/RotY -> 247.79092
- Event 95: /World/PosX -> 270.15073
- Event 95: /World/PosZ -> 8.219063
- Event 95: /World/RotY -> 246.7768
- Event 96: /World/PosX -> 270.07544
- Event 96: /World/PosZ -> 8.25252
- Event 98: /World/PosX -> 271.1663
- Event 98: /World/PosZ -> 9.322065
- Event 98: /World/RotY -> 37.57384
- Event 99: /World/PosX -> 272.14267
- Event 99: /World/PosZ -> 10.787916
- Event 99: /World/RotY -> 32.684258
- Event 101: /World/PosX -> 271.7316
- Event 101: /World/PosZ -> 10.136985
- Event 101: /World/RotY -> 212.27695
- Event 103: /World/PosX -> 270.9952
- Event 103: /World/PosZ -> 9.073088
- Event 103: /World/RotY -> 215.89955
- Event 104: /World/PosX -> 270.95767
- Event 104: /World/PosZ -> 9.020577

## Recorded failures and boundaries

- map01_lv002/40001: action [blocked], 4 retained observations.
- map01_lv002/10014: OnScriptActive [blocked], 1 retained observations.
- map01_lv002/40004: action [blocked], 1 retained observations.
- map01_lv002/40007: action [blocked], 1 retained observations.
- map01_lv002/10014: OnServerDialogExit [blocked], 1 retained observations.

## Replay comparison

Assets compatible: True; recorded behavior matches: True; executed steps: 112.

## Limits and next investigation

- Server fingerprint is SHA256 of the assembly MVID.
- Captured commands cover server behavior only; client physics/UI cannot be emulated.
- Unsupported script actions and client callbacks remain visible in graph traces.
- Capture is session-local; concurrent cross-session global counter interleavings can appear as explicit replay divergences.
- Attached wall-clock log tails may contain other sessions; replay checkpoints/events are identified by this manifest session ID.
- A matching replay proves reproduction of recorded server behavior, including bugs; it does not prove original-client correctness.
- Events outside the retained window, client physics/UI state and unimplemented callbacks cannot be invented. Compare reference traces with provenance when available.

# Explanation: quest:mission_mai_e1m5_q#1-2

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#1-2]: config/missions_catalog.json / mission_mai_e1m5_q#1-2
- **recorded-fact** [quest:mission_mai_e1m5_q#1-2]: Quest state=2
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)

# Explanation: quest:mission_mai_e1m5_q#2-1

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#2-1]: config/missions_catalog.json / mission_mai_e1m5_q#2-1
- **recorded-fact** [quest:mission_mai_e1m5_q#2-1]: Quest state=2
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)

# Explanation: quest:mission_mai_e1m5_q#3

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#3]: config/missions_catalog.json / mission_mai_e1m5_q#3
- **recorded-fact** [quest:mission_mai_e1m5_q#3]: Quest state=2
- **exported-fact** [3b2bf040 CheckTalkFinish]: {"Type":"CheckTalkFinish","ConditionId":"3b2bf040","SceneId":null,"ScriptId":null,"PropertyKey":null,"TargetBool":null,"TargetInt":null,"BuildingState":null,"CompareOp":null,"AreaId":null,"DialogId":"dlg_e1m5q6","GuideGroupId":null,"TargetMissionId":null,"TargetQuestId":null,"ItemId":null,"SubmitId":null,"TargetId":null,"TargetIds":[],"SubConditions":[]}
- **recorded-fact** [3b2bf040 CheckTalkFinish]: Persisted objective state={
  "ConditionId": "3b2bf040",
  "IsComplete": false,
  "Values": {
    "3b2bf040": 0
  }
}
- **limitation** [3b2bf040 CheckTalkFinish]: Dialog requirement=dlg_e1m5q6; inspect retained incoming events and persisted objective state. Missing events before the recording window cannot be inferred.
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- entity:map01_lv002/10035 --owned-by--> script:map01_lv002/10011 (config/level_data; exported-reference)
- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- reward:reward_quest_e1m5_storager --grants--> item:item_port_storager_1 (tables/RewardTable.json; count=1)
- reward:reward_side_e1m1_1 --grants--> item:item_port_storager_1 (tables/RewardTable.json; count=2)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/3 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/10 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/3 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/4 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/5 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/6 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/7 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/8 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/9 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011/actionList/1 --references-entity--> entity:map01_lv002/10035 (config/level_data; scene-local-assumption; verify cross-scene parameters)
- script:map01_lv002/10011/actionList/2 --references-entity--> entity:map01_lv002/10035 (config/level_data; scene-local-assumption; verify cross-scene parameters)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
