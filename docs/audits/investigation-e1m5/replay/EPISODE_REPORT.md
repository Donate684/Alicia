# Server restoration episode report

## Recording identity

Session: be497a01a9714efeb5393283da40b0a7; UID: 000000001; format: 1.
Server fingerprint: 5DDA8465FC727E2DDEAEDCF5775754F82F456B0FBCFF663FC06DCBFE108E7145; assets: 700; segments: 2; truncated: False.
Recorded logical commands: 41; first event: 1; last event: 41.

## Final recorded state and recent changes

Scene=map01_lv002 (ID=2), position=(410.32996,28.469082,5.94), pending teleport=False.
Processing quests: mission_mai_e1m5_q#default
- Event 21: /Visible/57 -> {
      "EntityType": 32,
      "Position": {
        "x": 404.88,
        "y": 27.9,
        "z": 15.78
      }
    }
- Event 21: /Visible/60134 -> {
      "EntityType": 32,
      "Position": {
        "x": 351.4425,
        "y": 28.34723,
        "z": 38.37881
      }
    }
- Event 21: /Visible/60135 -> {
      "EntityType": 32,
      "Position": {
        "x": 352.6904,
        "y": 27.76403,
        "z": 36.097557
      }
    }
- Event 21: /Visible/60137 -> {
      "EntityType": 32,
      "Position": {
        "x": 349.85602,
        "y": 27.868443,
        "z": 36.38667
      }
    }
- Event 21: /Visible/60139 -> {
      "EntityType": 32,
      "Position": {
        "x": 356.80518,
        "y": 28.336092,
        "z": 38.17901
      }
    }
- Event 21: /Visible/60146 -> {
      "EntityType": 32,
      "Position": {
        "x": 340.23254,
        "y": 28.652758,
        "z": 37.71453
      }
    }
- Event 21: /World/InteractivePropertiesByScene/map01_lv002 -> {
        "57": {
          "position": {
            "ValueType": 6,
            "RealType": 11,
            "ValueBoolList": [],
            "ValueIntList": [],
            "ValueFloatList": [
              404.24536,
              27.766989,
              7.13428
            ],
      ...(see full events.jsonl)
- Event 21: /World/RevealedEntities -> [
      10014
    ]
- Event 28: /ScriptRuntime/map01_lv002/10/State -> 2
- Event 28: /Scripts/StatesByScene/map01_lv002/10 -> 2
- Event 29: /ScriptRuntime/map01_lv002/11/State -> 2
- Event 29: /Scripts/StatesByScene/map01_lv002/11 -> 2
- Event 30: /ScriptRuntime/map01_lv002/30001/State -> 2
- Event 30: /Scripts/StatesByScene/map01_lv002/30001 -> 2
- Event 31: /ScriptRuntime/map01_lv002/10011/State -> 2
- Event 31: /Scripts/StatesByScene/map01_lv002/10011 -> 2
- Event 32: /ScriptRuntime/map01_lv002/10012/State -> 2
- Event 32: /Scripts/StatesByScene/map01_lv002/10012 -> 2
- Event 41: /World/PosX -> 410.32996
- Event 41: /World/PosY -> 28.469082

## Recorded failures and boundaries

- map01_lv002/40001: action [blocked], 2 retained observations.
- map01_lv002/10011: SetNpcTransform [unsupported-continued], 2 retained observations.
- map01_lv002/10012: SetNpcTransform [unsupported-continued], 2 retained observations.

## Replay comparison

Assets compatible: True; recorded behavior matches: True; executed steps: 41.

## Limits and next investigation

- Server fingerprint is SHA256 of the assembly MVID.
- Captured commands cover server behavior only; client physics/UI cannot be emulated.
- Unsupported script actions and client callbacks remain visible in graph traces.
- Capture is session-local; concurrent cross-session global counter interleavings can appear as explicit replay divergences.
- Attached wall-clock log tails may contain other sessions; replay checkpoints/events are identified by this manifest session ID.
- A matching replay proves reproduction of recorded server behavior, including bugs; it does not prove original-client correctness.
- Events outside the retained window, client physics/UI state and unimplemented callbacks cannot be invented. Compare reference traces with provenance when available.

# Explanation: quest:mission_mai_e1m5_q#default

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#default]: config/missions_catalog.json / mission_mai_e1m5_q#default
- **recorded-fact** [quest:mission_mai_e1m5_q#default]: Quest state=2
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m4_q#15 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10011/1]: OnQuestStateChanged: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/3]: OnQuestStateChanged: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m4_q#15 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10012/1]: OnQuestStateChanged: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/3]: OnQuestStateChanged: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.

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
