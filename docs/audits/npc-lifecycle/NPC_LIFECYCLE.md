# NPC Lifecycle Audit

Scope: `all` | Total NPCs: **154** | `defaultHide=true`: **106** | `extracted/luascripts`: **True** | Unresolved dynamic script actions: **7**

## Summary by Category

| Category | Count | Share of Total |
|---|---|---|
| `DefaultVisible` | 48 | 31.2% |
| `ScriptControlled` | 5 | 3.2% |
| `QuestTrackingOrPublicDialog` | 43 | 27.9% |
| `ReconstructedPopulationActive` | 9 | 5.8% |
| `ReconstructedAmbiguousOrSkipped` | 6 | 3.9% |
| `UnownedNoSignal` | 43 | 27.9% |

## Summary by Scene

| Scene | Total | defaultHide | DefaultVisible | ScriptControlled | QuestTrackingOrPublicDialog | ReconstructedActive | ReconstructedSkipped | UnownedNoSignal |
|---|---|---|---|---|---|---|---|---|
| `map01_dg001` | 4 | 0 | 4 | 0 | 0 | 0 | 0 | 0 |
| `map01_dg003` | 6 | 4 | 2 | 0 | 0 | 0 | 0 | 4 |
| `map01_lv001` | 68 | 51 | 17 | 4 | 17 | 3 | 1 | 26 |
| `map01_lv002` | 34 | 23 | 11 | 0 | 11 | 4 | 3 | 5 |
| `map01_lv003` | 3 | 3 | 0 | 0 | 2 | 1 | 0 | 0 |
| `map01_lv005` | 28 | 18 | 10 | 1 | 6 | 1 | 2 | 8 |
| `map01_lv006` | 9 | 7 | 2 | 0 | 7 | 0 | 0 | 0 |
| `未在关卡表中配置` | 2 | 0 | 2 | 0 | 0 | 0 | 0 | 0 |

## Unowned / Skipped DefaultHide NPCs (49)

| Scene / ID | Name | Template | SourceFile | Classification | Clues / Skip Reason |
|---|---|---|---|---|---|
| `map01_dg003/167` | Pale Phantom | `npc_0000_pelica_g01_i002` | `map01_dg003_lv_data.json` | `UnownedNoSignal` | SourceFile=map01_dg003_lv_data.json; nearestArea=Area_GuidePost_06 (29.64m, inside=False) missions=[mission_mai_e0m1]; nearestShape=script 10000 ActiveShape (0m) |
| `map01_dg003/168` | Pale Phantom | `npc_0000_pelica_g01_i003` | `map01_dg003_lv_data.json` | `UnownedNoSignal` | SourceFile=map01_dg003_lv_data.json; nearestArea=Area_GuidePost_06 (9.06m, inside=False) missions=[mission_mai_e0m1]; nearestShape=script 10000 ActiveShape (0m) |
| `map01_dg003/170` | Pale Phantom | `npc_0000_pelica_g01_i005` | `map01_dg003_lv_data.json` | `UnownedNoSignal` | SourceFile=map01_dg003_lv_data.json; nearestArea=Area_GuidePost_07 (46.7m, inside=False) missions=[mission_mai_e0m1]; nearestShape=script 20011 ActiveShape (0m) |
| `map01_dg003/171` | Pale Phantom | `npc_0000_pelica_g01_i006` | `map01_dg003_lv_data.json` | `UnownedNoSignal` | SourceFile=map01_dg003_lv_data.json; nearestArea=Area_GuidePost_08 (3.94m, inside=False) missions=[mission_mai_e0m1]; nearestShape=script 20013 ActiveShape (0m) |
| `map01_lv001/10030` | Qin Jiangchi | `npc_0001_qinjc_g01_i001` | `map01_lv001_lv_data_sub_mission_e1m3.json` | `ReconstructedAmbiguousOrSkipped` | mission=mission_mai_e1m2;dialog=dlg_e1m2q11: excluded (template in OriginalPublicActorDemands); mission=mission_mai_e1m3;dialog=dlg_e1m3q11_2: excluded (template in OriginalPublicActorDemands); mission=mission_mai_e1m3;dialog=dlg_e1m3q12: excluded (template in OriginalPublicActorDemands); dialog=dlg_e1m3q11: in hideActors (no active-mission ReconstructedPopulation replacement); SourceFile=map01_lv001_lv_data_sub_mission_e1m3.json; dialogSelector=slctr_npc_e1m3_qinjc; nearestArea=mai_e1m3_endPoint (7.94m, inside=True) missions=[mission_mai_e1m3]; nearestShape=script 10002 StartShape (0m) |
| `map01_lv001/10043` | Hawthorne | `npc_2013_hawthrone_g01_i003` | `map01_lv001_lv_data_sub_mission_e1m3.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_mission_e1m3.json; dialogSelector=slctr_npc_2013_hawthrone_g01_i003; nearestArea=ma_e1m2_09 (7.89m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/20146` | Terminal | `npc_0011_terminal_g01_i002` | `map01_lv001_lv_data_sub_mission_e1m2.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_mission_e1m2.json; nearestArea=ma_e1m2_09 (9.09m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/40044` | Herbert | `npc_2001_Male01_g01_i004` | `map01_lv001_lv_data_submission_e1m9.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_submission_e1m9.json; dialogSelector=slctr_npc_e1m9_magath; nearestArea=ma_e2m1_gate (53.82m, inside=False) missions=[mission_mai_e2m1]; nearestShape=script 20004 ActiveShape (0m) |
| `map01_lv001/80037` | Local Affairs Operator | `npc_0038_male_g01_i003` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_001_Ursus_B; nearestArea=ma_msc_e1m1_005 (100.82m, inside=False) missions=[mission_msc_e1m1]; nearestShape=script 70001 ActiveShape (0m) |
| `map01_lv001/80039` | Local Affairs Operator | `npc_0043_scout_g01_i006` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_001_Endmin_B; nearestArea=side_e1m3_xueyaohua (94.41m, inside=False); nearestShape=script 4 StartShape (0m) |
| `map01_lv001/80050` | Gustavus | `npc_2035_male01_g01_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_2035_male01_g01_i001; nearestArea=side_e1m3_xueyaohua (98.94m, inside=False); nearestShape=script 30018 StartShape (0m) |
| `map01_lv001/80051` | Anka | `npc_3010_female01_g01_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; nearestArea=ma_e1m2_10 (60.73m, inside=True) missions=[mission_mai_e1m2]; nearestShape=script 20004 ActiveShape (0m) |
| `map01_lv001/80052` | Scythe | `npc_2037_male01_g01_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; nearestArea=ma_e1m2_08 (44.28m, inside=False); nearestShape=script 20004 ActiveShape (0m) |
| `map01_lv001/80053` | Grosshammer | `npc_2038_male01_g01_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; nearestArea=ma_e1m2_08 (45.66m, inside=False); nearestShape=script 20004 ActiveShape (0m) |
| `map01_lv001/80057` | Mount | `npc_2039_male01_g01_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_2039_male01_g01_i001; nearestArea=ma_e1m2_08 (121.78m, inside=False); nearestShape=script 20007 ActiveShape (0m) |
| `map01_lv001/80058` | Chaucer | `npc_2018_Male01_g02_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; nearestArea=mai_e1m3_endPoint (29.67m, inside=False) missions=[mission_mai_e1m3]; nearestShape=script 10002 StartShape (0m) |
| `map01_lv001/80059` | Leon | `npc_2032_repairman_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_la; nearestArea=ma_e1m2_10 (14.67m, inside=True) missions=[mission_mai_e1m2]; nearestShape=script 20007 StartShape (0m) |
| `map01_lv001/80060` | Bernard | `npc_2033_repairman_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_bnd; nearestArea=ma_e1m2_10 (10.05m, inside=True) missions=[mission_mai_e1m2]; nearestShape=script 20007 StartShape (0m) |
| `map01_lv001/80061` | Serra | `npc_3005_officer_female_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_sl; nearestArea=ma_e1m2_08 (7.87m, inside=False); nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80064` | Nikos | `npc_2031_guard_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_nks; nearestArea= (52.45m, inside=False); nearestShape=script 20007 ActiveShape (0m) |
| `map01_lv001/80065` | Yang | `npc_2030_guard_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_y; nearestArea=ma_msc_e1m9_001 (26.08m, inside=False) missions=[mission_msc_e1m9]; nearestShape=script 10009 StartShape (0m) |
| `map01_lv001/80067` | Vasso | `npc_2002_Male01_g01_i003` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e1m2_ws; nearestArea=ma_e1m2_09 (7.7m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80068` | Qin Jiangchi | `npc_0001_qinjc_g01_i005` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep2_qinjc_01; nearestArea=ma_e1m2_12 (3.68m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80069` | Korlek Fjall | `npc_0008_kholec_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep2_kholec_01; nearestArea=ma_e1m2_08 (24.29m, inside=False); nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80070` | Perlica | `npc_0004_perlica_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep1_perlica_01; nearestArea=mai_e1m3_endPoint (9.22m, inside=True) missions=[mission_mai_e1m3]; nearestShape=script 10002 StartShape (0m) |
| `map01_lv001/80071` | Chen Qianyu | `npc_0012_chen_g01_i003` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep1_chen_01; nearestArea=mai_e1m3_endPoint (13.21m, inside=True) missions=[mission_mai_e1m3]; nearestShape=script 10002 StartShape (0m) |
| `map01_lv001/80072` | Perlica | `npc_0004_perlica_g01_i003` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep2_perlica_02; nearestArea=ma_e1m2_02 (17.36m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 ActiveShape (0m) |
| `map01_lv001/80073` | Chen Qianyu | `npc_0012_chen_g01_i004` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep2_chen_02; nearestArea=ma_e1m2_08 (16.07m, inside=False); nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80079` | Angelina Ajimu | `npc_0001_aglina_quest_i001` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_aglina; nearestArea=ma_e1m2_09 (9.47m, inside=False) missions=[mission_mai_e1m2]; nearestShape=script 20004 StartShape (0m) |
| `map01_lv001/80087` | Trout | `npc_3006_Edmin_worker_rep_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e2m2_npc_3006; nearestArea=ma_msc_e2m10_001 (3.28m, inside=True) missions=[mission_sid_e2m10]; nearestShape=script 10009 StartShape (0m) |
| `map01_lv001/80088` | Kenny | `npc_2026_Ursus_worker_rep_g01_i002` | `map01_lv001_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv001_lv_data_sub_env_01.json; dialogSelector=slctr_npc_e2m2_npc_2026; nearestArea=ma_msc_e2m10_001 (4.3m, inside=True) missions=[mission_sid_e2m10]; nearestShape=script 10009 StartShape (0m) |
| `map01_lv002/30034` | Wounded Landbreaker | `npc_0002_lbmelee_g01_i001` | `map01_lv002_lv_data_sub_mission_bm.json` | `ReconstructedAmbiguousOrSkipped` | dialog=dlg_e1m7q4: in hideActors (no active-mission ReconstructedPopulation replacement); SourceFile=map01_lv002_lv_data_sub_mission_bm.json; nearestArea=ma_e1m7_04 (0.62m, inside=True) missions=[mission_mai_e1m7]; nearestShape=script 30009 ActiveShape (0m) |
| `map01_lv002/30035` | Wounded Landbreaker | `npc_0002_lbmelee_g01_i002` | `map01_lv002_lv_data_sub_mission_bm.json` | `UnownedNoSignal` | SourceFile=map01_lv002_lv_data_sub_mission_bm.json; dialogSelector=slctr_npc_e1m7_lbmelee; nearestArea=ma_e1m7_08 (0.72m, inside=True) missions=[mission_mai_e1m7]; nearestShape=script 1 StartShape (0m) |
| `map01_lv002/40011` | Petrov | `npc_2012_petrov_g01_i001` | `map01_lv002_lv_data_sub_mission_ll.json` | `ReconstructedAmbiguousOrSkipped` | mission=mission_mai_e1m8;dialog=dlg_e1m8q1_talk2xiaona: excluded (template in OriginalPublicActorDemands); SourceFile=map01_lv002_lv_data_sub_mission_ll.json; dialogSelector=slctr_npc_2012_petrov_g01_i001; nearestArea=ma_e1m8_talk01 (12.44m, inside=False) missions=[mission_mai_e1m8]; nearestShape=script 40004 StartShape (0m) |
| `map01_lv002/40020` | Petrov | `npc_2012_petrov_g01_i002` | `map01_lv002_lv_data_sub_mission_ll.json` | `ReconstructedAmbiguousOrSkipped` | mission=mission_mai_e1m8;dialog=dlg_e1m8q4_talk2xiaona: excluded (template in OriginalPublicActorDemands); SourceFile=map01_lv002_lv_data_sub_mission_ll.json; dialogSelector=slctr_npc_2012_petrov_g01_i002; nearestArea=ma_e1m8_talk04 (3.53m, inside=False) missions=[mission_mai_e1m8]; nearestShape=script 40007 ActiveShape (0m) |
| `map01_lv002/40049` | Shawna | `npc_9006_shawna_g01_i003` | `map01_lv002_lv_data_sub_mission_ll.json` | `UnownedNoSignal` | SourceFile=map01_lv002_lv_data_sub_mission_ll.json; nearestArea=ma_e1m8_talk02 (20.83m, inside=False) missions=[mission_mai_e1m8]; nearestShape=script 40007 ActiveShape (0m) |
| `map01_lv002/40050` | Petrov | `npc_2012_petrov_g01_i003` | `map01_lv002_lv_data_sub_mission_ll.json` | `UnownedNoSignal` | SourceFile=map01_lv002_lv_data_sub_mission_ll.json; dialogSelector=slctr_npc_2012_petrov_g01_i003; nearestArea=ma_e1m8_talk02 (20.96m, inside=False) missions=[mission_mai_e1m8]; nearestShape=script 40007 ActiveShape (0m) |
| `map01_lv002/40054` | Hawthorne | `npc_2013_hawthrone_g01_i002` | `map01_lv002_lv_data_sub_mission_ll.json` | `UnownedNoSignal` | SourceFile=map01_lv002_lv_data_sub_mission_ll.json; nearestArea=ma_e1m8_talk02 (2.08m, inside=True) missions=[mission_mai_e1m8]; nearestShape=script 40007 ActiveShape (0m) |
| `map01_lv002/50048` | Wulfgard | `npc_0014_wolfgd_g01_i003` | `map01_lv002_lv_data_sub_env_01.json` | `UnownedNoSignal` | SourceFile=map01_lv002_lv_data_sub_env_01.json; dialogSelector=slctr_npc_ep2_wolfgd_01; nearestArea=ma_e1m7_08 (15.11m, inside=False) missions=[mission_mai_e1m7]; nearestShape=script 1 StartShape (0m) |
| `map01_lv005/100056` | Crate | `npc_0029_e2m2_StrangeBox_01` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; dialogSelector=slctr_npc_e2m2_strangeBox; nearestArea=ma_e2m2q5 (2.92m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100138` | Valdyk | `npc_2003_e2m2_g01_i003` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; dialogSelector=slctr_npc_2003_e2m2_g01_i003; nearestArea=ma_act5_1_triggerDialogue (11.42m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100139` | Heidi | `npc_3001_e2m2_g01_i001` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; dialogSelector=slctr_npc_3001_e2m2_g01_i001; nearestArea=ma_act5_1_triggerDialogue (21.05m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100140` | Stacy | `npc_3002_e2m2_g01_i002` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; dialogSelector=slctr_npc_3002_e2m2_g01_i002; nearestArea=ma_act5_1_triggerDialogue (23.27m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100144` | - | `npc_2001_e2m2_g01_i001` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; nearestArea=ma_act5_1_triggerDialogue (8.68m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100145` | - | `npc_2002_e2m2_g01_i002` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; nearestArea=ma_act5_1_triggerDialogue (7.44m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/100167` | Crate | `npc_0029_e2m2_StrangeBox_01_0` | `map01_lv005_lv_data_sub_mission_e2m2.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m2.json; nearestArea=ma_e2m2q5 (2.87m, inside=True); nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/110029` | Korlek Fjall | `npc_0005_kholec_g01_i001` | `map01_lv005_lv_data_sub_mission_e2m3.json` | `ReconstructedAmbiguousOrSkipped` | dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement); SourceFile=map01_lv005_lv_data_sub_mission_e2m3.json; dialogSelector=slctr_npc_0005_kholec_g01_i001; nearestArea=ma_e2m3_16 (6.53m, inside=True) missions=[mission_mai_e2m3]; nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/110034` | Shawna | `npc_0005_shawna_g01_i001` | `map01_lv005_lv_data_sub_mission_e2m3.json` | `ReconstructedAmbiguousOrSkipped` | dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement); SourceFile=map01_lv005_lv_data_sub_mission_e2m3.json; dialogSelector=slctr_npc_0005_shawna_g01_i001; nearestArea=ma_e2m3_16 (7.21m, inside=True) missions=[mission_mai_e2m3]; nearestShape=script 20000 StartShape (0m) |
| `map01_lv005/110039` | Chaucer | `npc_0005_arknight_g01_i002` | `map01_lv005_lv_data_sub_mission_e2m3.json` | `UnownedNoSignal` | SourceFile=map01_lv005_lv_data_sub_mission_e2m3.json; nearestArea=ma_e2m3_16 (7.08m, inside=True) missions=[mission_mai_e2m3]; nearestShape=script 20000 StartShape (0m) |

## Full NPC Dossiers

### map01_dg001/10008 — Walker (`npc_2004_Male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(580.65, 106.00, 202.28), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg001_lv_data_sub_e1m1.json`
- **Dialog:** `dlg_e1_test` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m1q3` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_dg001/10001]
- **Dialog:** `dlg_e1m1q4` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_dg001/10002]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m1` quest=`mission_mai_e1m1_q#7` (scene=map01_dg001)
- **ReconstructedSkipped:** dialog=dlg_e1_test: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m1q3: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m1q4: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m2q1: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `e1m1_5` (`int_mission_area_box`#10004) dist=1.88m inside=True; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#7]
- **MissionArea:** `e1m1_6` (`int_mission_area_box`#10022) dist=29.83m inside=False; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#9]
- **NearbyShape (<=30m):** script `6` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `6` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10001` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10004` StartShape dist=16.75m inside=False; missions=[]
- **DuplicateSibling:** `10012` (`npc_2004_Male01_g01_i003`, name=`Walker`, defaultHide=False, script=0, file=`map01_dg001_lv_data_sub_e1m1.json`, reason=same-display-name)

### map01_dg001/10009 — Herbert (`npc_2001_Male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(580.17, 106.00, 203.50), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg001_lv_data_sub_e1m1.json`
- **Dialog:** `dlg_e1_test` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m1q3` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_dg001/10001]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedSkipped:** dialog=dlg_e1_test: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m1q3: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m2q1: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `e1m1_5` (`int_mission_area_box`#10004) dist=2.66m inside=True; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#7]
- **MissionArea:** `e1m1_6` (`int_mission_area_box`#10022) dist=28.80m inside=False; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#9]
- **NearbyShape (<=30m):** script `6` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `6` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10001` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10004` StartShape dist=17.23m inside=False; missions=[]
- **DuplicateSibling:** `10013` (`npc_2001_Male01_g01_i002`, name=`Herbert`, defaultHide=False, script=0, file=`map01_dg001_lv_data_sub_e1m1.json`, reason=same-display-name)

### map01_dg001/10012 — Walker (`npc_2004_Male01_g01_i003`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(574.27, 106.03, 194.21), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg001_lv_data_sub_e1m1.json`
- **MissionArea:** `e1m1_5` (`int_mission_area_box`#10004) dist=11.43m inside=True; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#7]
- **MissionArea:** `e1m1_6` (`int_mission_area_box`#10022) dist=30.26m inside=False; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#9]
- **NearbyShape (<=30m):** script `10001` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `6` StartShape dist=7.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `6` ActiveShape dist=7.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10004` StartShape dist=23.13m inside=False; missions=[]
- **DuplicateSibling:** `10008` (`npc_2004_Male01_g01_i001`, name=`Walker`, defaultHide=False, script=0, file=`map01_dg001_lv_data_sub_e1m1.json`, reason=same-display-name)

### map01_dg001/10013 — Herbert (`npc_2001_Male01_g01_i002`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(576.57, 106.10, 194.31), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg001_lv_data_sub_e1m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m1_workerAB`, `envTalkIds=[]`
- **MissionArea:** `e1m1_5` (`int_mission_area_box`#10004) dist=9.84m inside=True; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#7]
- **MissionArea:** `e1m1_6` (`int_mission_area_box`#10022) dist=31.70m inside=False; missions=[mission_mai_e1m1]; quests=[mission_mai_e1m1_q#9]
- **NearbyShape (<=30m):** script `10001` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m1]
- **NearbyShape (<=30m):** script `6` StartShape dist=7.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `6` ActiveShape dist=7.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10004` StartShape dist=20.83m inside=False; missions=[]
- **DuplicateSibling:** `10009` (`npc_2001_Male01_g01_i001`, name=`Herbert`, defaultHide=False, script=0, file=`map01_dg001_lv_data_sub_e1m1.json`, reason=same-display-name)

### map01_dg003/166 — Pale Phantom (`npc_0000_pelica_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(558.10, 20.38, 581.61), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_05` (`int_mission_area`#41) dist=0.04m inside=True; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#9]
- **MissionArea:** `Area_GuidePost_041` (`int_mission_area`#48) dist=46.81m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#8]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e0m1]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20010` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=16.45m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20010` StartShape dist=22.26m inside=False; missions=[]
- **DuplicateSibling:** `167` (`npc_0000_pelica_g01_i002`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `168` (`npc_0000_pelica_g01_i003`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `169` (`npc_0000_pelica_g01_i004`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `170` (`npc_0000_pelica_g01_i005`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `171` (`npc_0000_pelica_g01_i006`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_dg003/167 — Pale Phantom (`npc_0000_pelica_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(523.94, 22.12, 590.17), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_06` (`int_mission_area`#43) dist=29.64m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#14]
- **MissionArea:** `Area_GuidePost_05` (`int_mission_area`#41) dist=35.23m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#9]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e0m1]
- **NearbyShape (<=30m):** script `20010` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20010` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=13.04m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=13.04m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20011` StartShape dist=18.66m inside=False; missions=[]
- **DuplicateSibling:** `166` (`npc_0000_pelica_g01_i001`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `168` (`npc_0000_pelica_g01_i003`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `169` (`npc_0000_pelica_g01_i004`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `170` (`npc_0000_pelica_g01_i005`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `171` (`npc_0000_pelica_g01_i006`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_dg003/168 — Pale Phantom (`npc_0000_pelica_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(486.94, 31.14, 596.83), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_06` (`int_mission_area`#43) dist=9.06m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#14]
- **MissionArea:** `Area_GuidePost_07` (`int_mission_area`#44) dist=48.21m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#15]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e0m1]
- **NearbyShape (<=30m):** script `20010` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20011` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=2.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=22.67m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20010` StartShape dist=25.66m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20014` ActiveShape dist=28.04m inside=False; missions=[]
- **DuplicateSibling:** `166` (`npc_0000_pelica_g01_i001`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `167` (`npc_0000_pelica_g01_i002`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `169` (`npc_0000_pelica_g01_i004`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `170` (`npc_0000_pelica_g01_i005`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `171` (`npc_0000_pelica_g01_i006`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_dg003/169 — Pale Phantom (`npc_0000_pelica_g01_i004`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(462.55, 29.98, 623.40), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_07` (`int_mission_area`#44) dist=12.65m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#15]
- **MissionArea:** `Area_GuidePost_06` (`int_mission_area`#43) dist=43.49m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#14]
- **NearbyShape (<=30m):** script `20010` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20014` ActiveShape dist=1.83m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20011` StartShape dist=16.08m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=22.04m inside=False; missions=[mission_mai_e0m1]
- **DuplicateSibling:** `166` (`npc_0000_pelica_g01_i001`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `167` (`npc_0000_pelica_g01_i002`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `168` (`npc_0000_pelica_g01_i003`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `170` (`npc_0000_pelica_g01_i005`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `171` (`npc_0000_pelica_g01_i006`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_dg003/170 — Pale Phantom (`npc_0000_pelica_g01_i005`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(432.14, 30.62, 671.88), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_07` (`int_mission_area`#44) dist=46.70m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#15]
- **NearbyShape (<=30m):** script `20011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20014` ActiveShape dist=0.00m inside=True; missions=[]
- **DuplicateSibling:** `166` (`npc_0000_pelica_g01_i001`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `167` (`npc_0000_pelica_g01_i002`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `168` (`npc_0000_pelica_g01_i003`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `169` (`npc_0000_pelica_g01_i004`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `171` (`npc_0000_pelica_g01_i006`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_dg003/171 — Pale Phantom (`npc_0000_pelica_g01_i006`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(466.89, 35.63, 725.63), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_dg003_lv_data.json`
- **MissionArea:** `Area_GuidePost_08` (`int_mission_area`#45) dist=3.94m inside=False; missions=[mission_mai_e0m1]; quests=[mission_mai_e0m1_q#16, mission_mai_e0m1_q#99]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=14.66m inside=False; missions=[]
- **DuplicateSibling:** `166` (`npc_0000_pelica_g01_i001`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `167` (`npc_0000_pelica_g01_i002`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `168` (`npc_0000_pelica_g01_i003`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `169` (`npc_0000_pelica_g01_i004`, name=`Pale Phantom`, defaultHide=False, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)
- **DuplicateSibling:** `170` (`npc_0000_pelica_g01_i005`, name=`Pale Phantom`, defaultHide=True, script=0, file=`map01_dg003_lv_data.json`, reason=same-display-name)

### map01_lv001/10010 — Andre (`npc_0001_andrew_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(584.21, 118.45, 407.33), `defaultHide=False`, `belongLevelScriptId=10008`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m3.json`
- **Script:** `10002` (map01_lv001_lv_data_sub_mission_e1m3.json) ScriptAction/HideEntityList#29 (constant-list); headers=[]; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#9]
- **Script:** `10008` (map01_lv001_lv_data_sub_mission_e1m3.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnQuestStateChanged#0, OnScriptActive#6, OnPropertyChanged#12, OnScriptActive#15, OnCustomEvent#20]; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#8, mission_mai_e1m3_q#8.1]
- **Dialog:** `dlg_e1m3q10` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_lv001/10002]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m3` quest=`mission_mai_e1m3_q#8.5` (scene=map01_lv001)
- **ReconstructedSkipped:** dialog=dlg_e1m3q10: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `mai_e1m3_doorFront01.5` (`int_mission_area`#10018) dist=0.21m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#8.5]
- **MissionArea:** `doorFront01` (`int_mission_area`#10007) dist=11.03m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#8, mission_mai_e1m3_q#8.1, mission_mai_e1m3_q#8.2]
- **MissionArea:** `mai_e1m3_doorFront01.1` (`int_mission_area`#10020) dist=10.67m inside=False; missions=[]; quests=[]
- **MissionArea:** `doorFront01forInfo` (`int_mission_area`#10044) dist=14.64m inside=False; missions=[]; quests=[]
- **MissionArea:** `doorFront02` (`int_mission_area`#10008) dist=21.25m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10008` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10008` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `70004` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70005` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70005` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80001` StartShape dist=11.62m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=19.02m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `10003` StartShape dist=26.52m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `10012` (`npc_0001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `40035` (`npc_1001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `50034` (`npc_1001_andrew_g01_i001`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m4.json`, reason=same-display-name)
- **DuplicateSibling:** `60013` (`npc_0043_temp_side`, name=`Andre`, defaultHide=True, script=60000, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/10012 — Andre (`npc_0001_andrew_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m3_q#10,mission_mai_e1m3_q#11)
- **Placement:** pos=(549.51, 106.01, 276.96), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m3_andrew`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m3q11` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_lv001/10002]
- **Dialog:** `dlg_e1m3q11_2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10_1]; callers=[]
- **Dialog:** `dlg_e1m3q12` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#11]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m3` quest=`mission_mai_e1m3_q#10` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m3` quest=`mission_mai_e1m3_q#11` (scene=map01_lv001)
- **ReconstructedActive:** mission=mission_mai_e1m3;dialog=dlg_e1m3q11_2;unique-unowned
- **ReconstructedActive:** mission=mission_mai_e1m3;dialog=dlg_e1m3q12;unique-unowned
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=8.66m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=8.66m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=9.14m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=9.14m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=32.14m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` StartShape dist=5.48m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=14.32m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=16.38m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=28.12m inside=False; missions=[]
- **DuplicateSibling:** `10010` (`npc_0001_andrew_g01_i001`, name=`Andre`, defaultHide=False, script=10008, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `40035` (`npc_1001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `50034` (`npc_1001_andrew_g01_i001`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m4.json`, reason=same-display-name)
- **DuplicateSibling:** `60013` (`npc_0043_temp_side`, name=`Andre`, defaultHide=True, script=60000, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/10030 — Qin Jiangchi (`npc_0001_qinjc_g01_i001`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (mission=mission_mai_e1m2;dialog=dlg_e1m2q11: excluded (template in OriginalPublicActorDemands) \| mission=mission_mai_e1m3;dialog=dlg_e1m3q11_2: excluded (template in OriginalPublicActorDemands) \| mission=mission_mai_e1m3;dialog=dlg_e1m3q12: excluded (template in OriginalPublicActorDemands) \| dialog=dlg_e1m3q11: in hideActors (no active-mission ReconstructedPopulation replacement))
- **Placement:** pos=(548.05, 106.01, 276.02), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m3_qinjc`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2q11` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#140]; callers=[]
- **Dialog:** `dlg_e1m3q11` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_lv001/10002]
- **Dialog:** `dlg_e1m3q11_2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10_1]; callers=[]
- **Dialog:** `dlg_e1m3q12` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#11]; callers=[]
- **Dialog:** `dlg_e1m3qinjc_1` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q11: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e1m3;dialog=dlg_e1m3q11_2: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e1m3;dialog=dlg_e1m3q12: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1m3q11: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=7.94m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=7.94m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=10.00m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=10.00m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=33.42m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` StartShape dist=3.78m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=15.28m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=17.41m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=26.40m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=28.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=28.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=28.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=28.69m inside=False; missions=[mission_mai_e1m2]
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/10043 — Hawthorne (`npc_2013_hawthrone_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(501.79, 105.81, 218.65), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_2013_hawthrone_g01_i003`, `envTalkIds=[]`
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=7.89m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=9.21m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=16.98m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=33.29m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=33.30m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=14.97m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=29.03m inside=False; missions=[mission_mai_e1m10]

### map01_lv001/10047 — Qin Jiangchi (`npc_0001_qinjc_g01_i003`)

- **Classification:** `ScriptControlled` (LevelScript ShowEntity/ShowEntityList: 10013#5)
- **Placement:** pos=(550.48, 106.01, 283.35), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m3_qinjc_beforeRescue`, `envTalkIds=[]`
- **Script:** `10013` (map01_lv001_lv_data_sub_mission_e1m3.json) ScriptAction/ShowEntityList#5 (constant-list); headers=[OnServerDialogExit#0]; missions=[]; quests=[]
- **Dialog:** `dlg_e1m3qinjc_beforerescue` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=3.45m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=3.45m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=8.99m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=8.99m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=25.71m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=7.93m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=9.95m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20007` StartShape dist=10.26m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=27.02m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20002 — Vasso (`npc_2002_Male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(501.43, 105.81, 220.06), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_repair`, `envTalkIds=[]`
- **Dialog:** `dlg_e1_test` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2flk` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1_test: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=9.04m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=10.55m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=17.42m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=33.21m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=33.73m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=14.61m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=27.95m inside=False; missions=[mission_mai_e1m10]
- **DuplicateSibling:** `80067` (`npc_2002_Male01_g01_i003`, name=`Vasso`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20006 — Qin Jiangchi (`npc_0010_qinjc_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(518.90, 105.81, 218.30), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_qjc`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **Dialog:** `dlg_e1m2q2` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#20]; callers=[]
- **Dialog:** `dlg_e1m2q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#20]; callers=[]
- **Dialog:** `dlg_e1m2q3` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#40]; callers=[]
- **Dialog:** `dlg_e1m2q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#40]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#20` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#40` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#42` (scene=map01_lv001)
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=0.23m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=11.65m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=13.28m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=16.20m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=49.92m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=14.31m inside=False; missions=[]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20055 — Fedel (`npc_2005_Male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(527.59, 105.80, 227.63), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_cangku`, `envTalkIds=[]`
- **Dialog:** `dlg_e1_test` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2kn` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1_test: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=12.59m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=12.75m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=23.77m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=25.78m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=44.11m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=22.70m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=23.33m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=23.33m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10002` StartShape dist=29.86m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=29.86m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `30414` (`npc_2005_Male01_g01_i003`, name=`Fedel`, defaultHide=True, script=30012, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)
- **DuplicateSibling:** `30471` (`npc_2005_Male01_g01_i004`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)
- **DuplicateSibling:** `30474` (`npc_2005_Male01_g01_i0035`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv001/20056 — Tassia (`npc_3009_male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(508.78, 105.81, 221.82), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_wenyuan`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2yme` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=7.87m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=10.44m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=10.55m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=26.64m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=40.76m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=3.97m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=21.96m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=29.14m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=29.14m inside=False; missions=[]
- **DuplicateSibling:** `80066` (`npc_3009_male01_g01_i002`, name=`Tassia`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20075 — Terminal (`npc_0011_terminal_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(499.75, 106.92, 217.57), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_terminal`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2_terminal_notprepared` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2_terminal_opendoor` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#50]; callers=[]
- **Dialog:** `dlg_e1m2_terminal_opendoor` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#50]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#50` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=9.05m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=9.89m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=19.06m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=31.09m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=35.31m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=12.93m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=27.94m inside=False; missions=[mission_mai_e1m10]
- **DuplicateSibling:** `20146` (`npc_0011_terminal_g01_i002`, name=`Terminal`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40019` (`npc_2011_e1m9_fiona_PRTSterminal_01`, name=`Terminal`, defaultHide=False, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)

### map01_lv001/20104 — Leon (`npc_2032_repairman_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(418.53, 106.04, 234.94), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_worker`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2q5` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#71]; callers=[]
- **Dialog:** `dlg_e1m2q5` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#71]; callers=[]
- **Dialog:** `dlg_e1m2q8` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#80]; callers=[]
- **Dialog:** `dlg_e1m2q8` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#80]; callers=[]
- **Dialog:** `dlg_e1m2wxxd` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#71` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#80` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_03` (`int_mission_area_box`#20087) dist=1.45m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114, mission_mai_e1m2_q#71]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=11.44m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_1` (`int_mission_area`#100001) dist=21.88m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **MissionArea:** `e1m9_28` (`int_mission_area`#40056) dist=22.94m inside=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049h1]
- **MissionArea:** `ma_e1m4_start` (`int_mission_area_box`#50042) dist=24.99m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#0]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=4.13m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=4.13m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=5.17m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=5.17m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=5.17m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=5.17m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `10009` StartShape dist=16.02m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=16.02m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=18.34m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=28.29m inside=False; missions=[]
- **DuplicateSibling:** `80059` (`npc_2032_repairman_g01_i002`, name=`Leon`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20105 — Qin Jiangchi (`npc_0010_qinjc_g01_i003`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m2_q#51; PublicDialog=dlg_e1m2q4_end)
- **Placement:** pos=(505.83, 105.81, 214.38), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_qjc`, `envTalkIds=[]`
- **Script:** `10013` (map01_lv001_lv_data_sub_mission_e1m3.json) ScriptAction/HideEntityList#4 (constant-list); headers=[OnServerDialogExit#0]; missions=[]; quests=[]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **Dialog:** `dlg_e1m2q4_end` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]; callers=[]
- **Dialog:** `dlg_e1m2q4_end` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]; callers=[]
- **Dialog:** `dlg_e1m2qjc` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m3qinjc_3` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m2` quest=`mission_mai_e1m2_q#51` (scene=map01_lv001)
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=2.61m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=3.41m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=13.56m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=29.41m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=36.88m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=1.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=19.01m inside=False; missions=[]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20122 — Yang (`npc_2030_guard_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(528.46, 106.50, 207.52), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_qingshang`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2r` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=11.99m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=14.60m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=21.31m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=21.39m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=25.24m inside=False; missions=[]
- **DuplicateSibling:** `80065` (`npc_2030_guard_g01_i002`, name=`Yang`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20123 — Nikos (`npc_2031_guard_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(530.34, 107.44, 206.59), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_zhongshang`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2src` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=11.95m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=16.62m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=23.36m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=23.47m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=27.27m inside=False; missions=[]
- **DuplicateSibling:** `80064` (`npc_2031_guard_g01_i002`, name=`Nikos`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20124 — Bernard (`npc_2033_repairman_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(417.08, 106.03, 236.98), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_worker`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2q5` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#71]; callers=[]
- **Dialog:** `dlg_e1m2q5` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#71]; callers=[]
- **Dialog:** `dlg_e1m2wxxd` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_03` (`int_mission_area_box`#20087) dist=1.08m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114, mission_mai_e1m2_q#71]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=13.94m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_1` (`int_mission_area`#100001) dist=19.48m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **MissionArea:** `e1m9_28` (`int_mission_area`#40056) dist=20.49m inside=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049h1]
- **MissionArea:** `ma_e1m4_start` (`int_mission_area_box`#50042) dist=22.49m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#0]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=2.68m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=2.68m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=6.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=6.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=6.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=6.89m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `10009` StartShape dist=13.98m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=13.98m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=19.20m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `4` StartShape dist=29.19m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=29.19m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=29.74m inside=False; missions=[]
- **DuplicateSibling:** `80060` (`npc_2033_repairman_g01_i002`, name=`Bernard`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20125 — Serra (`npc_3005_officer_female_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(525.38, 105.81, 211.17), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_officer`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **Dialog:** `dlg_e1m2ss` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=9.82m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=11.61m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=17.56m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=17.87m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=21.60m inside=False; missions=[]
- **DuplicateSibling:** `80061` (`npc_3005_officer_female_i002`, name=`Serra`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/20144 — Herbert (`npc_2001_Male01_g01_i005`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(517.57, 105.81, 212.73), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_abb`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2abb` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=5.83m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=9.65m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=10.15m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=18.15m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=48.59m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=13.65m inside=False; missions=[]
- **DuplicateSibling:** `40044` (`npc_2001_Male01_g01_i004`, name=`Herbert`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)

### map01_lv001/20145 — Walker (`npc_2004_Male01_g01_i005`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(514.82, 105.81, 212.83), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_abb`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2abb` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedSkipped:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=6.85m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=6.94m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=7.45m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=20.79m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=45.84m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=10.91m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=28.00m inside=False; missions=[]
- **DuplicateSibling:** `40049` (`npc_2004_Male01_g01_i002`, name=`Walker`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)

### map01_lv001/20146 — Terminal (`npc_0011_terminal_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(499.71, 106.92, 217.57), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_mission_e1m2.json`
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=9.09m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=9.92m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=19.11m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=31.04m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=35.35m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=12.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=27.90m inside=False; missions=[mission_mai_e1m10]
- **DuplicateSibling:** `20075` (`npc_0011_terminal_g01_i001`, name=`Terminal`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40019` (`npc_2011_e1m9_fiona_PRTSterminal_01`, name=`Terminal`, defaultHide=False, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)

### map01_lv001/30414 — Fedel (`npc_2005_Male01_g01_i003`)

- **Classification:** `ScriptControlled` (LevelScript ShowEntity/ShowEntityList: 30012#8)
- **Placement:** pos=(542.27, 106.01, 286.59), `defaultHide=True`, `belongLevelScriptId=30012`, `sourceFile=map01_lv001_lv_data_sub_02.json`
- **NpcTable:** `dialogSelector=slctr_npc_sid_e1m9_malestaff`, `envTalkIds=[envTalk_Fedir_02]`
- **Script:** `30012` (map01_lv001_lv_data_sub_02.json) ScriptAction/ShowEntityList#8 (constant-list); headers=[OnCustomEvent#0]; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049a3]
- **Script:** `30012` (map01_lv001_lv_data_sub_02.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnCustomEvent#0, OnScriptActive#9, OnQuestStateChanged#13]; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049a3]
- **Dialog:** `dlg_side1m9q0` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#00, mission_sid_e1m9_q#01]; callers=[]
- **Dialog:** `dlg_side1m9q0` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#00, mission_sid_e1m9_q#01]; callers=[]
- **Dialog:** `dlg_side1m9q1` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01]; callers=[]
- **Dialog:** `dlg_side1m9q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m9` quest=`mission_sid_e1m9_q#00` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m9` quest=`mission_sid_e1m9_q#01` (scene=map01_lv001)
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=5.66m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=5.66m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=6.05m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=6.05m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=26.23m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=5.08m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=5.14m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=6.61m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=7.62m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=18.97m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=29.19m inside=False; missions=[]
- **DuplicateSibling:** `20055` (`npc_2005_Male01_g01_i001`, name=`Fedel`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `30471` (`npc_2005_Male01_g01_i004`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)
- **DuplicateSibling:** `30474` (`npc_2005_Male01_g01_i0035`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv001/30471 — Fedel (`npc_2005_Male01_g01_i004`)

- **Classification:** `ScriptControlled` (LevelScript ShowEntity/ShowEntityList: 30015#9)
- **Placement:** pos=(544.13, 106.01, 286.40), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_02.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_Fedir_01]`
- **Script:** `30015` (map01_lv001_lv_data_sub_02.json) ScriptAction/ShowEntityList#9 (constant-list); headers=[OnCustomEvent#0]; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=4.18m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=4.18m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=5.92m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=5.92m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=25.39m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=4.41m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=5.12m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=7.53m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20007` StartShape dist=7.76m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=20.39m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `20055` (`npc_2005_Male01_g01_i001`, name=`Fedel`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `30414` (`npc_2005_Male01_g01_i003`, name=`Fedel`, defaultHide=True, script=30012, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)
- **DuplicateSibling:** `30474` (`npc_2005_Male01_g01_i0035`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv001/30474 — Fedel (`npc_2005_Male01_g01_i0035`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e1m9_q#07; PublicDialog=dlg_side1m9q10)
- **Placement:** pos=(543.99, 106.01, 286.16), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_02.json`
- **NpcTable:** `dialogSelector=slctr_npc_sid_e1m9_malestaff`, `envTalkIds=[]`
- **Script:** `30015` (map01_lv001_lv_data_sub_02.json) ScriptAction/HideEntityList#8 (constant-list); headers=[OnCustomEvent#0]; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **Dialog:** `dlg_side1m9q10` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]; callers=[]
- **Dialog:** `dlg_side1m9q10` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m9` quest=`mission_sid_e1m9_q#07` (scene=map01_lv001)
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=4.31m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=4.31m inside=True; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=5.64m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=5.64m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=25.67m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=4.22m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=5.38m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20007` StartShape dist=7.49m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=7.79m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=20.47m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `20055` (`npc_2005_Male01_g01_i001`, name=`Fedel`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `30414` (`npc_2005_Male01_g01_i003`, name=`Fedel`, defaultHide=True, script=30012, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)
- **DuplicateSibling:** `30471` (`npc_2005_Male01_g01_i004`, name=`Fedel`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv001/40019 — Terminal (`npc_2011_e1m9_fiona_PRTSterminal_01`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(337.01, 113.20, 335.25), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_terminal`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m9q10` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q11` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q12` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m3` quest=`mission_fac_e2m3#2_1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m3` quest=`mission_fac_e2m3#2_2` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m2` quest=`mission_side_e1m2_q2_1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m3` quest=`mission_side_e1m3_q2_1` (scene=map01_lv001)
- **MissionArea:** `e1m9_10` (`int_mission_area`#40013) dist=2.32m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]
- **MissionArea:** `e1m9_3` (`int_mission_area`#40006) dist=2.39m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d80f]
- **MissionArea:** `e1m9_20` (`int_mission_area`#40038) dist=2.42m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198, mission_mai_e1m9_q#d0d92b]
- **MissionArea:** `e1m9_1` (`int_mission_area`#40002) dist=3.48m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#cf0c57]
- **MissionArea:** `ma_side_e1m1_q1_01` (`int_mission_area_sphere`#60001) dist=5.25m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m101, mission_fac_e2m201, mission_fac_e2m202, mission_fac_e2m2_1, mission_fac_e2m2_2, mission_fac_e2m3, mission_msc_e1m7, mission_sid_e1m2, mission_sid_e1m3]; quests=[mission_fac_e2m1#1, mission_fac_e2m1#10, mission_fac_e2m1#100, mission_fac_e2m1#15, mission_fac_e2m1#16, mission_fac_e2m1#160, mission_fac_e2m1#160_1, mission_fac_e2m1#17, mission_fac_e2m1#170, mission_fac_e2m1#2, mission_fac_e2m1#20, mission_fac_e2m1#3, mission_fac_e2m1#30, mission_fac_e2m2_1#11, mission_fac_e2m2_1#12, mission_fac_e2m2_1#13, mission_fac_e2m2_2#5, mission_fac_e2m2_2#6, mission_fac_e2m2_2#7, mission_fac_e2m3#2, mission_fac_e2m3#2_1, mission_fac_e2m3#2_2, mission_fac_e2m3#3, mission_fac_e2m3#4, mission_fac_e2m3#5, mission_fac_e2m3#6, mission_fac_e2m3#6_1, mission_fac_e2m3#7, mission_msc_e1m7_q#5, mission_msc_e1m7_q#6, mission_side_e1m2_q2, mission_side_e1m2_q2_1, mission_side_e1m2_q3, mission_side_e1m2_q4, mission_side_e1m2_q5, mission_side_e1m2_q6, mission_side_e1m3_q2, mission_side_e1m3_q2_1, mission_side_e1m3_q4, mission_side_e1m3_q5, mission_side_e1m3_q6]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `60000` StartShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `40010` StartShape dist=10.04m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` StartShape dist=18.37m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `10009` StartShape dist=27.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=27.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=28.62m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=29.46m inside=False; missions=[]
- **DuplicateSibling:** `20075` (`npc_0011_terminal_g01_i001`, name=`Terminal`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20146` (`npc_0011_terminal_g01_i002`, name=`Terminal`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/40035 — Andre (`npc_1001_andrew_g01_i002`)

- **Classification:** `ScriptControlled` (LevelScript ShowEntity/ShowEntityList: 60000#5)
- **Placement:** pos=(335.37, 113.03, 336.99), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m9_andrew`, `envTalkIds=[]`
- **Script:** `60000` (map01_lv001_lv_data_sub_side_e1m1.json) ScriptAction/ShowEntity#5 (constant-target); headers=[OnCustomEvent#4]; missions=[mission_fac_e2m1, mission_fac_e2m3]; quests=[mission_fac_e2m1#160, mission_fac_e2m3#6]
- **Dialog:** `dlg_e1m9q1` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q13` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q1end` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049z4]; callers=[]
- **Dialog:** `dlg_e1m9q2` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q2end` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]; callers=[]
- **Dialog:** `dlg_e1m9q3end` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q4` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198]; callers=[]
- **Dialog:** `dlg_e1m9q4end` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q5` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m9` quest=`mission_mai_e1m9_q#cf0c57` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m9` quest=`mission_mai_e1m9_q#d0d80f` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m9` quest=`mission_mai_e1m9_q#d0d87f` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m9` quest=`mission_mai_e1m9_q#d0d92b` (scene=map01_lv001)
- **ReconstructedSkipped:** mission=mission_mai_e1m9;dialog=dlg_e1m9q3: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e1m9;dialog=dlg_e1m9q4: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1m9q1: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q1end: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q2: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q2end: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q3end: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q4end: in hideActors (no active-mission ReconstructedPopulation replacement)
- **ReconstructedSkipped:** dialog=dlg_e1m9q5: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `e1m9_3` (`int_mission_area`#40006) dist=0.00m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d80f]
- **MissionArea:** `e1m9_20` (`int_mission_area`#40038) dist=0.24m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198, mission_mai_e1m9_q#d0d92b]
- **MissionArea:** `e1m9_10` (`int_mission_area`#40013) dist=0.29m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]
- **MissionArea:** `e1m9_1` (`int_mission_area`#40002) dist=1.16m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#cf0c57]
- **MissionArea:** `ma_side_e1m1_q1_01` (`int_mission_area_sphere`#60001) dist=2.90m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m101, mission_fac_e2m201, mission_fac_e2m202, mission_fac_e2m2_1, mission_fac_e2m2_2, mission_fac_e2m3, mission_msc_e1m7, mission_sid_e1m2, mission_sid_e1m3]; quests=[mission_fac_e2m1#1, mission_fac_e2m1#10, mission_fac_e2m1#100, mission_fac_e2m1#15, mission_fac_e2m1#16, mission_fac_e2m1#160, mission_fac_e2m1#160_1, mission_fac_e2m1#17, mission_fac_e2m1#170, mission_fac_e2m1#2, mission_fac_e2m1#20, mission_fac_e2m1#3, mission_fac_e2m1#30, mission_fac_e2m2_1#11, mission_fac_e2m2_1#12, mission_fac_e2m2_1#13, mission_fac_e2m2_2#5, mission_fac_e2m2_2#6, mission_fac_e2m2_2#7, mission_fac_e2m3#2, mission_fac_e2m3#2_1, mission_fac_e2m3#2_2, mission_fac_e2m3#3, mission_fac_e2m3#4, mission_fac_e2m3#5, mission_fac_e2m3#6, mission_fac_e2m3#6_1, mission_fac_e2m3#7, mission_msc_e1m7_q#5, mission_msc_e1m7_q#6, mission_side_e1m2_q2, mission_side_e1m2_q2_1, mission_side_e1m2_q3, mission_side_e1m2_q4, mission_side_e1m2_q5, mission_side_e1m2_q6, mission_side_e1m3_q2, mission_side_e1m3_q2_1, mission_side_e1m3_q4, mission_side_e1m3_q5, mission_side_e1m3_q6]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `60000` StartShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `40010` StartShape dist=7.67m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` StartShape dist=20.71m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `10009` StartShape dist=28.81m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=28.81m inside=False; missions=[]
- **DuplicateSibling:** `10010` (`npc_0001_andrew_g01_i001`, name=`Andre`, defaultHide=False, script=10008, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10012` (`npc_0001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `50034` (`npc_1001_andrew_g01_i001`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m4.json`, reason=same-display-name)
- **DuplicateSibling:** `60013` (`npc_0043_temp_side`, name=`Andre`, defaultHide=True, script=60000, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/40036 — Shawna (`npc_3002_shawna_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (PublicDialog=dlg_e2m1q1_new,dlg_e2m1q2_new)
- **Placement:** pos=(573.86, 106.03, 202.85), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **Dialog:** `dlg_e2m1q0` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m1q1_new` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#001]; callers=[]
- **Dialog:** `dlg_e2m1q1_new` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#001]; callers=[]
- **Dialog:** `dlg_e2m1q2_new` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003]; callers=[]
- **Dialog:** `dlg_e2m1q2_new` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003]; callers=[]
- **Dialog:** `dlg_e2m1q2_qinjc` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=41.49m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` StartShape dist=14.14m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=19.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=19.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=19.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=19.47m inside=False; missions=[mission_mai_e1m2]

### map01_lv001/40037 — Qin Jiangchi (`npc_0010_qinjc_g01_i005`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m1_q#001,mission_mai_e2m1_q#002,mission_mai_e2m1_q#003; PublicDialog=dlg_e2m1q1_new,dlg_e2m1q2_new)
- **Placement:** pos=(573.82, 106.03, 202.17), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m1_Qinjc`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m1q1_new` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#001]; callers=[]
- **Dialog:** `dlg_e2m1q1_new` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#001]; callers=[]
- **Dialog:** `dlg_e2m1q2_new` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003]; callers=[]
- **Dialog:** `dlg_e2m1q2_new` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003]; callers=[]
- **Dialog:** `dlg_e2m1q2_qinjc` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m1` quest=`mission_mai_e2m1_q#001` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m1` quest=`mission_mai_e2m1_q#002` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m1` quest=`mission_mai_e2m1_q#003` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=41.69m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` StartShape dist=14.26m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=19.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=19.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=19.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=19.69m inside=False; missions=[mission_mai_e1m2]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/40044 — Herbert (`npc_2001_Male01_g01_i004`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(597.04, 106.03, 206.20), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m9_magath`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m9magath` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e2m1_gate` (`int_mission_area_box`#40039) dist=53.82m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003-1]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40004` StartShape dist=22.72m inside=False; missions=[]
- **DuplicateSibling:** `20144` (`npc_2001_Male01_g01_i005`, name=`Herbert`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/40049 — Walker (`npc_2004_Male01_g01_i002`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m2;dialog=dlg_e1m2q1;unique-unowned)
- **Placement:** pos=(703.31, 102.74, 217.94), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m9.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalkDior1]`
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedActive:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1;unique-unowned
- **MissionArea:** `ma_e2m1_blockclear` (`int_mission_area_box`#40040) dist=49.02m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003-2]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=3.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=17.45m inside=False; missions=[mission_mai_e2m1]
- **DuplicateSibling:** `20145` (`npc_2004_Male01_g01_i005`, name=`Walker`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/50013 — Suspicious Nomad (`npc_0035_bigbro_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m4_q#7,mission_mai_e1m4_q#9; PublicDialog=dlg_e1m4q7,dlg_e1m4q9)
- **Placement:** pos=(190.93, 116.42, 415.21), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m4.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m4_refugees`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m4q4` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q7` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]; callers=[]
- **Dialog:** `dlg_e1m4q7` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]; callers=[]
- **Dialog:** `dlg_e1m4q7_refugee` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q9` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]; callers=[]
- **Dialog:** `dlg_e1m4q9` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]; callers=[]
- **Dialog:** `dlg_e1m4q9_refugee` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#7` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#9` (scene=map01_lv001)
- **ReconstructedSkipped:** dialog=dlg_e1m4q4: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m4_refugees_2` (`int_mission_area_box`#50026) dist=14.07m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]
- **MissionArea:** `ma_e1m4_ring` (`int_mission_area_box`#50043) dist=19.41m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#8-1]
- **MissionArea:** `ma_e1m4_refugees_1` (`int_mission_area_box`#50025) dist=32.59m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]
- **MissionArea:** `ma_msc_e1m1_001` (`int_mission_area_box`#80046) dist=34.62m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#2]
- **MissionArea:** `ma_e1m4_end` (`int_mission_area_box`#50036) dist=36.95m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#14]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=1.28m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50001` StartShape dist=9.83m inside=False; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50000` StartShape dist=22.70m inside=False; missions=[mission_mai_e1m4]

### map01_lv001/50016 — Henderson (`npc_0037_engineer_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(250.51, 100.50, 283.59), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m4.json`
- **NpcTable:** `dialogSelector=slctr_npc_0037_engineer_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m4_engineer` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4engineer` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q10` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#10]; callers=[]
- **Dialog:** `dlg_e1m4q10` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#10]; callers=[]
- **Dialog:** `dlg_e1m4q11` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q12` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q13` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#13]; callers=[]
- **Dialog:** `dlg_e1m4q13` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#13]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#10` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#13` (scene=map01_lv001)
- **MissionArea:** `ma_msc_e1m1_002` (`int_mission_area_box`#80048) dist=51.78m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#3]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=3.33m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `70001` ActiveShape dist=16.32m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80002` ActiveShape dist=16.46m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=17.36m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=28.57m inside=False; missions=[]

### map01_lv001/50024 — Sleazy Nomad (`npc_0036_littlebro_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (PublicDialog=dlg_e1m4q7,dlg_e1m4q9)
- **Placement:** pos=(189.93, 116.40, 416.39), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m4.json`
- **Dialog:** `dlg_e1m4q4` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q7` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]; callers=[]
- **Dialog:** `dlg_e1m4q7` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]; callers=[]
- **Dialog:** `dlg_e1m4q7_refugee` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q9` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]; callers=[]
- **Dialog:** `dlg_e1m4q9` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]; callers=[]
- **Dialog:** `dlg_e1m4q9_refugee` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** dialog=dlg_e1m4q4: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m4_refugees_2` (`int_mission_area_box`#50026) dist=13.73m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#9]
- **MissionArea:** `ma_e1m4_ring` (`int_mission_area_box`#50043) dist=20.87m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#8-1]
- **MissionArea:** `ma_e1m4_refugees_1` (`int_mission_area_box`#50025) dist=34.12m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]
- **MissionArea:** `ma_msc_e1m1_001` (`int_mission_area_box`#80046) dist=36.03m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#2]
- **MissionArea:** `ma_e1m4_end` (`int_mission_area_box`#50036) dist=37.43m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#14]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=1.67m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50001` StartShape dist=11.23m inside=False; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50000` StartShape dist=24.14m inside=False; missions=[mission_mai_e1m4]

### map01_lv001/50034 — Andre (`npc_1001_andrew_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m4_q#0,mission_mai_e1m4_q#1)
- **Placement:** pos=(374.84, 101.34, 256.01), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m4.json`
- **Dialog:** `dlg_e1m4q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#1]; callers=[]
- **Dialog:** `dlg_testturn` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_testwalk` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_testwalkchen` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#0` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#1` (scene=map01_lv001)
- **ReconstructedActive:** mission=mission_mai_e1m4;dialog=dlg_e1m4q1;unique-unowned
- **MissionArea:** `ma_e1m4_foundation_gate` (`int_mission_area_box`#50020) dist=1.30m inside=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#1]
- **MissionArea:** `ma_e1m4_start` (`int_mission_area_box`#50042) dist=30.04m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#0]
- **MissionArea:** `` (`int_mission_area_box`#20119) dist=33.46m inside=False; missions=[]; quests=[]
- **MissionArea:** `e1m9_28` (`int_mission_area`#40056) dist=34.44m inside=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#6049h1]
- **MissionArea:** `e1m10_1` (`int_mission_area`#100001) dist=36.49m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=1.08m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `100000` StartShape dist=3.37m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=14.81m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=14.81m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=28.83m inside=False; missions=[]
- **DuplicateSibling:** `10010` (`npc_0001_andrew_g01_i001`, name=`Andre`, defaultHide=False, script=10008, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10012` (`npc_0001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `40035` (`npc_1001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `60013` (`npc_0043_temp_side`, name=`Andre`, defaultHide=True, script=60000, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/50037 — Wulfgard (`npc_0014_wolfgd_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m4_q#3,mission_mai_e1m4_q#3-2; PublicDialog=dlg_e1m4q15)
- **Placement:** pos=(173.54, 113.37, 380.70), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_submission_e1m4.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m4_wolfgd`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m4q15` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#3-2]; callers=[]
- **Dialog:** `dlg_e1m4q15` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#3-2]; callers=[]
- **Dialog:** `dlg_e1m4q16` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m4q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#3]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#3` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m4` quest=`mission_mai_e1m4_q#3-2` (scene=map01_lv001)
- **ReconstructedSkipped:** mission=mission_mai_e1m4;dialog=dlg_e1m4q3: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m4_truck` (`int_mission_area_box`#50018) dist=2.35m inside=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#3]
- **MissionArea:** `ma_e1m4_end` (`int_mission_area_box`#50036) dist=4.34m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#14]
- **MissionArea:** `ma_e1m4_ring` (`int_mission_area_box`#50043) dist=29.38m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#8-1]
- **MissionArea:** `ma_e1m4_refugees_1` (`int_mission_area_box`#50025) dist=42.07m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=0.00m inside=True; missions=[]

### map01_lv001/60013 — Andre (`npc_0043_temp_side`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_fac_e2m1#160,mission_fac_e2m1#160_1,mission_fac_e2m1#30,mission_fac_e2m1#10,mission_fac_e2m1#3,mission_fac_e2m2_1#9,mission_fac_e2m2_1#9_1,mission_fac_e2m2_2#6,mission_fac_e2m3#2,mission_fac_e2m3#6,mission_fac_e2m3#6_1; PublicDialog=dlg_side_e1m1q1,dlg_side_e1m1q2,dlg_side_e1m3q1,dlg_side_e1m3q2,dlg_side_e1m3q3,dlg_side_new_e1m1q1,dlg_side_new_e1m1q2)
- **Placement:** pos=(335.37, 113.12, 336.99), `defaultHide=True`, `belongLevelScriptId=60000`, `sourceFile=map01_lv001_lv_data_sub_side_e1m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_factoryNpc`, `envTalkIds=[]`
- **Script:** `60000` (map01_lv001_lv_data_sub_side_e1m1.json) ScriptAction/HideEntity#6 (constant-target); headers=[OnCustomEvent#4]; missions=[mission_fac_e2m1, mission_fac_e2m3]; quests=[mission_fac_e2m1#160, mission_fac_e2m3#6]
- **Script:** `60000` (map01_lv001_lv_data_sub_side_e1m1.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnScriptActive#0, OnCustomEvent#4, OnQuestStateChanged#7, OnQuestStateChanged#13, OnScriptActive#23]; missions=[mission_fac_e2m1, mission_fac_e2m3]; quests=[mission_fac_e2m1#160, mission_fac_e2m3#6]
- **Dialog:** `dlg_e1m9q2` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m9q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]; callers=[]
- **Dialog:** `dlg_e1m9q4` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198]; callers=[]
- **Dialog:** `dlg_side_e1m1q1` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m101]; quests=[mission_fac_e2m1#3]; callers=[]
- **Dialog:** `dlg_side_e1m1q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m101]; quests=[mission_fac_e2m1#3]; callers=[]
- **Dialog:** `dlg_side_e1m1q2` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m101]; quests=[mission_fac_e2m1#10, mission_side_e1m1_q7_1]; callers=[]
- **Dialog:** `dlg_side_e1m1q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m101]; quests=[mission_fac_e2m1#10, mission_side_e1m1_q7_1]; callers=[]
- **Dialog:** `dlg_side_e1m3q1` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m3, mission_sid_e1m3]; quests=[mission_fac_e2m3#2, mission_side_e1m3_q2_1]; callers=[]
- **Dialog:** `dlg_side_e1m3q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m3, mission_sid_e1m3]; quests=[mission_fac_e2m3#2, mission_side_e1m3_q2_1]; callers=[]
- **Dialog:** `dlg_side_e1m3q2` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m3]; quests=[mission_fac_e2m3#2_2]; callers=[]
- **Dialog:** `dlg_side_e1m3q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m3]; quests=[mission_fac_e2m3#2_2]; callers=[]
- **Dialog:** `dlg_side_e1m3q3` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m3]; quests=[mission_fac_e2m3#6]; callers=[]
- **Dialog:** `dlg_side_e1m3q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m3]; quests=[mission_fac_e2m3#6]; callers=[]
- **Dialog:** `dlg_side_facnpc1` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_side_new_e1m1q1` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m1]; quests=[mission_fac_e2m1#30]; callers=[]
- **Dialog:** `dlg_side_new_e1m1q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m1]; quests=[mission_fac_e2m1#30]; callers=[]
- **Dialog:** `dlg_side_new_e1m1q2` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m1]; quests=[mission_fac_e2m1#160]; callers=[]
- **Dialog:** `dlg_side_new_e1m1q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m1]; quests=[mission_fac_e2m1#160]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m1` quest=`mission_fac_e2m1#160` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m1` quest=`mission_fac_e2m1#160_1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m1` quest=`mission_fac_e2m1#30` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m101` quest=`mission_fac_e2m1#10` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m101` quest=`mission_fac_e2m1#3` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m201` quest=`mission_fac_e2m2_1#9` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m201` quest=`mission_fac_e2m2_1#9_1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2_1` quest=`mission_fac_e2m2_1#9` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2_1` quest=`mission_fac_e2m2_1#9_1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2_2` quest=`mission_fac_e2m2_2#6` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m3` quest=`mission_fac_e2m3#2` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m3` quest=`mission_fac_e2m3#6` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m3` quest=`mission_fac_e2m3#6_1` (scene=map01_lv001)
- **ReconstructedSkipped:** mission=mission_mai_e1m9;dialog=dlg_e1m9q3: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e1m9;dialog=dlg_e1m9q4: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1m9q2: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `e1m9_3` (`int_mission_area`#40006) dist=0.08m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d80f]
- **MissionArea:** `e1m9_20` (`int_mission_area`#40038) dist=0.32m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198, mission_mai_e1m9_q#d0d92b]
- **MissionArea:** `e1m9_10` (`int_mission_area`#40013) dist=0.37m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]
- **MissionArea:** `e1m9_1` (`int_mission_area`#40002) dist=1.16m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#cf0c57]
- **MissionArea:** `ma_side_e1m1_q1_01` (`int_mission_area_sphere`#60001) dist=2.91m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m101, mission_fac_e2m201, mission_fac_e2m202, mission_fac_e2m2_1, mission_fac_e2m2_2, mission_fac_e2m3, mission_msc_e1m7, mission_sid_e1m2, mission_sid_e1m3]; quests=[mission_fac_e2m1#1, mission_fac_e2m1#10, mission_fac_e2m1#100, mission_fac_e2m1#15, mission_fac_e2m1#16, mission_fac_e2m1#160, mission_fac_e2m1#160_1, mission_fac_e2m1#17, mission_fac_e2m1#170, mission_fac_e2m1#2, mission_fac_e2m1#20, mission_fac_e2m1#3, mission_fac_e2m1#30, mission_fac_e2m2_1#11, mission_fac_e2m2_1#12, mission_fac_e2m2_1#13, mission_fac_e2m2_2#5, mission_fac_e2m2_2#6, mission_fac_e2m2_2#7, mission_fac_e2m3#2, mission_fac_e2m3#2_1, mission_fac_e2m3#2_2, mission_fac_e2m3#3, mission_fac_e2m3#4, mission_fac_e2m3#5, mission_fac_e2m3#6, mission_fac_e2m3#6_1, mission_fac_e2m3#7, mission_msc_e1m7_q#5, mission_msc_e1m7_q#6, mission_side_e1m2_q2, mission_side_e1m2_q2_1, mission_side_e1m2_q3, mission_side_e1m2_q4, mission_side_e1m2_q5, mission_side_e1m2_q6, mission_side_e1m3_q2, mission_side_e1m3_q2_1, mission_side_e1m3_q4, mission_side_e1m3_q5, mission_side_e1m3_q6]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `60000` StartShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `40010` StartShape dist=7.67m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` StartShape dist=20.72m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `10009` StartShape dist=28.81m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=28.81m inside=False; missions=[]
- **DuplicateSibling:** `10010` (`npc_0001_andrew_g01_i001`, name=`Andre`, defaultHide=False, script=10008, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10012` (`npc_0001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `40035` (`npc_1001_andrew_g01_i002`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `50034` (`npc_1001_andrew_g01_i001`, name=`Andre`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m4.json`, reason=same-display-name)

### map01_lv001/60018 — Kaynes (`npc_0043_temp_side002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_fac_e2m2_1#12,mission_fac_e2m2_1#6; PublicDialog=dlg_side_e1m2q5,dlg_side_e1m2q7)
- **Placement:** pos=(200.85, 101.07, 251.23), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_side_e1m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_factoryNpc2`, `envTalkIds=[]`
- **Dialog:** `dlg_side_e1m2q5` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m201]; quests=[mission_fac_e2m2_1#6]; callers=[]
- **Dialog:** `dlg_side_e1m2q5` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m201]; quests=[mission_fac_e2m2_1#6]; callers=[]
- **Dialog:** `dlg_side_e1m2q7` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#12]; callers=[]
- **Dialog:** `dlg_side_e1m2q7` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#12]; callers=[]
- **Dialog:** `dlg_side_facnpc2` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m201` quest=`mission_fac_e2m2_1#12` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m201` quest=`mission_fac_e2m2_1#6` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2_1` quest=`mission_fac_e2m2_1#12` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2_1` quest=`mission_fac_e2m2_1#6` (scene=map01_lv001)
- **MissionArea:** `area_sid_e2m11_2` (`int_mission_area`#80084) dist=4.84m inside=True; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_msc_e1m1_002` (`int_mission_area_box`#80048) dist=15.83m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#3]
- **MissionArea:** `side_area_lockDoor` (`int_mission_area_sphere`#60016) dist=24.82m inside=False; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#10_1]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `70001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80002` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80002` StartShape dist=2.14m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=7.12m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70001` StartShape dist=8.43m inside=False; missions=[]
- **DuplicateSibling:** `60020` (`npc_0043_temp_side003`, name=`Kaynes`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/60019 — Rorke (`npc_2036_male01_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(219.55, 100.80, 248.95), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_side_e1m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_2036_male01_g01_i001`, `envTalkIds=[]`
- **Script:** `5` (map01_lv001_lv_data.json) ScriptAction/HideEntity#36 (constant-target); headers=[OnServerDialogExit#30]; missions=[mission_mai_e1m3, mission_mai_e1m4, mission_mai_e1m8, mission_mai_e2m1, mission_sid_e1m1]; quests=[mission_mai_e1m4_q#13, mission_mai_e1m8_q#b56dc3, mission_mai_e2m1_q#003]
- **Script:** `5` (map01_lv001_lv_data.json) ScriptAction/HideEntity#46 (constant-target); headers=[OnServerDialogExit#40]; missions=[mission_mai_e1m3, mission_mai_e1m4, mission_mai_e1m8, mission_mai_e2m1, mission_sid_e1m1]; quests=[mission_mai_e1m4_q#13, mission_mai_e1m8_q#b56dc3, mission_mai_e2m1_q#003]
- **Dialog:** `dlg_side1m1q1` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_side1m1q2` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m1]; quests=[mission_sid_e1m1_q#20c10c]; callers=[]
- **Dialog:** `dlg_side1m1q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m1]; quests=[mission_sid_e1m1_q#20c10c]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m1` quest=`mission_sid_e1m1_q#20c10c` (scene=map01_lv001)
- **MissionArea:** `ma_msc_e1m1_002` (`int_mission_area_box`#80048) dist=5.42m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#3]
- **MissionArea:** `side_area_lockDoor` (`int_mission_area_sphere`#60016) dist=19.00m inside=False; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#10_1]
- **MissionArea:** `area_sid_e2m11_2` (`int_mission_area`#80084) dist=23.66m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_msc_e1m1_005` (`int_mission_area_box`#80049) dist=45.90m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#7]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `70001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80002` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80002` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `70001` StartShape dist=6.15m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=21.55m inside=False; missions=[]

### map01_lv001/60020 — Kaynes (`npc_0043_temp_side003`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_fac_e2m2#3,mission_fac_e2m2_2#6; PublicDialog=dlg_side_e1m2q1,dlg_side_e1m2q2,dlg_side_e1m2q3,dlg_side_e1m2q4,dlg_side_e1m2q6,dlg_side_e1m2q8)
- **Placement:** pos=(336.62, 113.22, 334.08), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_side_e1m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_factoryNpc3`, `envTalkIds=[]`
- **Dialog:** `dlg_side_e1m2q1` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m2, mission_sid_e1m2]; quests=[mission_fac_e2m2#3, mission_side_e1m2_q2_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m2, mission_sid_e1m2]; quests=[mission_fac_e2m2#3, mission_side_e1m2_q2_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q2` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m2]; quests=[mission_fac_e2m2#3_1_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m2]; quests=[mission_fac_e2m2#3_1_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q3` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m2]; quests=[mission_fac_e2m2#3_2_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m2]; quests=[mission_fac_e2m2#3_2_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q4` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#6]; callers=[]
- **Dialog:** `dlg_side_e1m2q4` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#6]; callers=[]
- **Dialog:** `dlg_side_e1m2q6` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#9_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q6` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#9_1]; callers=[]
- **Dialog:** `dlg_side_e1m2q8` role=`actors` dialog_scene_actors=True; missions=[mission_fac_e2m202, mission_fac_e2m2_2]; quests=[mission_fac_e2m2_2#6]; callers=[]
- **Dialog:** `dlg_side_e1m2q8` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_fac_e2m202, mission_fac_e2m2_2]; quests=[mission_fac_e2m2_2#6]; callers=[]
- **Dialog:** `dlg_side_facnpc3` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m2` quest=`mission_fac_e2m2#3` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_fac_e2m202` quest=`mission_fac_e2m2_2#6` (scene=map01_lv001)
- **MissionArea:** `e1m9_10` (`int_mission_area`#40013) dist=3.13m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87f]
- **MissionArea:** `e1m9_3` (`int_mission_area`#40006) dist=3.17m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d80f]
- **MissionArea:** `e1m9_20` (`int_mission_area`#40038) dist=3.20m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#65d198, mission_mai_e1m9_q#d0d92b]
- **MissionArea:** `ma_side_e1m1_q1_01` (`int_mission_area_sphere`#60001) dist=6.07m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m101, mission_fac_e2m201, mission_fac_e2m202, mission_fac_e2m2_1, mission_fac_e2m2_2, mission_fac_e2m3, mission_msc_e1m7, mission_sid_e1m2, mission_sid_e1m3]; quests=[mission_fac_e2m1#1, mission_fac_e2m1#10, mission_fac_e2m1#100, mission_fac_e2m1#15, mission_fac_e2m1#16, mission_fac_e2m1#160, mission_fac_e2m1#160_1, mission_fac_e2m1#17, mission_fac_e2m1#170, mission_fac_e2m1#2, mission_fac_e2m1#20, mission_fac_e2m1#3, mission_fac_e2m1#30, mission_fac_e2m2_1#11, mission_fac_e2m2_1#12, mission_fac_e2m2_1#13, mission_fac_e2m2_2#5, mission_fac_e2m2_2#6, mission_fac_e2m2_2#7, mission_fac_e2m3#2, mission_fac_e2m3#2_1, mission_fac_e2m3#2_2, mission_fac_e2m3#3, mission_fac_e2m3#4, mission_fac_e2m3#5, mission_fac_e2m3#6, mission_fac_e2m3#6_1, mission_fac_e2m3#7, mission_msc_e1m7_q#5, mission_msc_e1m7_q#6, mission_side_e1m2_q2, mission_side_e1m2_q2_1, mission_side_e1m2_q3, mission_side_e1m2_q4, mission_side_e1m2_q5, mission_side_e1m2_q6, mission_side_e1m3_q2, mission_side_e1m3_q2_1, mission_side_e1m3_q4, mission_side_e1m3_q5, mission_side_e1m3_q6]
- **MissionArea:** `e1m9_1` (`int_mission_area`#40002) dist=4.08m inside=False; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#cf0c57]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `60000` StartShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=0.00m inside=True; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `40010` StartShape dist=10.74m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` StartShape dist=17.94m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `10009` StartShape dist=27.56m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=27.56m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=28.67m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=29.07m inside=False; missions=[]
- **DuplicateSibling:** `60018` (`npc_0043_temp_side002`, name=`Kaynes`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_side_e1m1.json`, reason=same-display-name)

### map01_lv001/80035 — Task Terminal (`npc_5001_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(418.28, 106.26, 276.10), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_blocMission`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m100` quest=`mission_blc_e1m100_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m100` quest=`mission_blc_e1m100_q#2` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_gpl_e1m1` quest=`mission_gpl_e1m1_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m10` quest=`mission_sid_e2m10_q#2` (scene=map01_lv001)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m10` quest=`mission_sid_e2m10_q#4` (scene=map01_lv001)
- **MissionArea:** `ma_msc_e2m10_001` (`int_mission_area_box`#80080) dist=2.68m inside=True; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]
- **MissionArea:** `e1m9_13` (`int_mission_area_sphere`#40016) dist=12.67m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87a, mission_mai_e1m9_q#d0d890a]
- **MissionArea:** `side_e1m2_yuanshi` (`int_mission_area_sphere`#60014) dist=13.22m inside=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#3]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=50.67m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_2` (`int_mission_area`#100002) dist=8.83m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `100000` StartShape dist=2.71m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20007` StartShape dist=3.92m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` StartShape dist=5.52m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=5.52m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=6.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=13.36m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=16.51m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=16.85m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=17.64m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=17.64m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=17.64m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=17.64m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=23.77m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` StartShape dist=28.59m inside=False; missions=[]

### map01_lv001/80036 — Local Affairs Operator (`npc_0038_male_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m2_q#1,mission_blc_e1m4_q#1,mission_blc_e1m5_q#1,mission_blc_e1m5_q#3)
- **Placement:** pos=(167.38, 114.11, 376.35), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_001_Ursus_A`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m2` quest=`mission_blc_e1m2_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m4` quest=`mission_blc_e1m4_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m5` quest=`mission_blc_e1m5_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m5` quest=`mission_blc_e1m5_q#3` (scene=map01_lv001)
- **MissionArea:** `ma_e1m4_truck` (`int_mission_area_box`#50018) dist=6.78m inside=True; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#3]
- **MissionArea:** `ma_e1m4_end` (`int_mission_area_box`#50036) dist=8.68m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#14]
- **MissionArea:** `ma_e1m4_ring` (`int_mission_area_box`#50043) dist=36.85m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#8-1]
- **MissionArea:** `ma_e1m4_refugees_1` (`int_mission_area_box`#50025) dist=49.18m inside=False; missions=[mission_mai_e1m4]; quests=[mission_mai_e1m4_q#7]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `50001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m4]
- **NearbyShape (<=30m):** script `70010` ActiveShape dist=0.00m inside=True; missions=[]
- **DuplicateSibling:** `80037` (`npc_0038_male_g01_i003`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i005`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80039` (`npc_0043_scout_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80037 — Local Affairs Operator (`npc_0038_male_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(247.06, 125.27, 108.31), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_001_Ursus_B`, `envTalkIds=[]`
- **MissionArea:** `ma_msc_e1m1_005` (`int_mission_area_box`#80049) dist=100.82m inside=False; missions=[mission_msc_e1m1]; quests=[mission_msc_e1m1_q#7]
- **NearbyShape (<=30m):** script `70001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30001` StartShape dist=1.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70001` StartShape dist=15.35m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80002` ActiveShape dist=25.09m inside=False; missions=[]
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i002`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i005`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80039` (`npc_0043_scout_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80038 — Local Affairs Operator (`npc_0043_scout_g01_i005`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m1_q#1,mission_blc_e1m3_q#1)
- **Placement:** pos=(410.21, 106.04, 188.95), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_001_Endmin_A`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m1` quest=`mission_blc_e1m1_q#1` (scene=map01_lv001)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m3` quest=`mission_blc_e1m3_q#1` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=40.09m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m9_19` (`int_mission_area_sphere`#40027) dist=45.53m inside=False; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_1` (`int_mission_area`#80083) dist=47.87m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e1m2_03` (`int_mission_area_box`#20087) dist=47.88m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114, mission_mai_e1m2_q#71]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=49.69m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.40m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` StartShape dist=2.25m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=2.25m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=2.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=16.87m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=16.87m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=16.87m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=16.87m inside=False; missions=[mission_mai_e1m2]
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i002`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80037` (`npc_0038_male_g01_i003`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80039` (`npc_0043_scout_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80039 — Local Affairs Operator (`npc_0043_scout_g01_i006`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(375.16, 127.65, 499.43), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_001_Endmin_B`, `envTalkIds=[]`
- **MissionArea:** `side_e1m3_xueyaohua` (`int_mission_area_sphere`#60008) dist=94.41m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `4` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30018` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30018` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=18.11m inside=False; missions=[]
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i002`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80037` (`npc_0038_male_g01_i003`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i005`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80040 — Qin Jiangchi (`npc_0001_qinjc_g01_i004`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m10_q#20; PublicDialog=dlg_e1m10q1)
- **Placement:** pos=(506.78, 105.35, 210.20), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m10_qjc`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m10q1` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#20]; callers=[]
- **Dialog:** `dlg_e1m10q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#20]; callers=[]
- **Dialog:** `dlg_e1m10q4` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.EntityId` mission=`mission_mai_e1m10` quest=`mission_mai_e1m10_q#20` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=1.81m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=4.44m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=14.56m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=29.24m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=37.92m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=3.46m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=19.96m inside=False; missions=[]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80068` (`npc_0001_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80050 — Gustavus (`npc_2035_male01_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(393.11, 127.70, 503.66), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_2035_male01_g01_i001`, `envTalkIds=[envTalk_Gustaf_01, envTalk_Gustaf_02, envTalk_Gustaf_03]`
- **Dialog:** `dlg_npc_2035_g01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `side_e1m3_xueyaohua` (`int_mission_area_sphere`#60008) dist=98.94m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `30018` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30018` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=2.70m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=2.70m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` StartShape dist=5.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=5.11m inside=False; missions=[]

### map01_lv001/80051 — Anka (`npc_3010_female01_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(438.89, 106.14, 166.70), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_Ankh_01, envTalk_Ankh_02, envTalk_Ankh_03, envTalk_Ankh_04]`
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=60.73m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=48.56m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=7.93m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=28.53m inside=False; missions=[mission_mai_e1m10]

### map01_lv001/80052 — Scythe (`npc_2037_male01_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(568.82, 106.03, 188.88), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_Sickle_01, envTalk_Sickle_02, envTalk_Sickle_03]`
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=44.28m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40004` StartShape dist=9.63m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=13.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=22.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=22.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=22.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=22.05m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=27.65m inside=False; missions=[]

### map01_lv001/80053 — Grosshammer (`npc_2038_male01_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(568.80, 106.03, 186.77), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=45.66m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `40004` StartShape dist=11.74m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=14.49m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=23.36m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=23.36m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=23.36m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=23.36m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=28.13m inside=False; missions=[]

### map01_lv001/80056 — Cherry (`npc_3011_female01_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m2;dialog=dlg_e1m2q1;unique-unowned)
- **Placement:** pos=(474.60, 106.04, 245.21), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_Cherry_01, envTalk_Cherry_02, envTalk_Cherry_03]`
- **Dialog:** `dlg_e1m2q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10]; callers=[map01_lv001/20009]
- **ReconstructedActive:** mission=mission_mai_e1m2;dialog=dlg_e1m2q1;unique-unowned
- **MissionArea:** `ma_e1m2_05` (`int_mission_area_box`#20111) dist=28.94m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=32.71m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_q1_07` (`int_mission_area_box`#20078) dist=37.45m inside=False; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_1` (`int_mission_area`#80083) dist=38.05m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=38.83m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `10009` StartShape dist=5.75m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=5.75m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=21.23m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=28.49m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=28.49m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=28.49m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=28.49m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=28.58m inside=False; missions=[mission_mai_e1m3]

### map01_lv001/80057 — Mount (`npc_2039_male01_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(559.86, 106.03, 98.31), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_2039_male01_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_npc_2039_g01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=121.78m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=21.74m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=21.74m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=21.74m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=21.74m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=25.53m inside=False; missions=[]

### map01_lv001/80058 — Chaucer (`npc_2018_Male01_g02_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(520.86, 124.16, 291.53), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_Chaucer_01, envTalk_Chaucer_02, envTalk_Chaucer_03, envTalk_Chaucer_04]`
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=29.67m inside=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=29.67m inside=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=33.36m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=33.36m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=34.07m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=2.73m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20007` StartShape dist=2.88m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=5.09m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=7.31m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `30015` StartShape dist=17.17m inside=False; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=19.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=20.97m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=25.20m inside=False; missions=[mission_mai_e1m10]

### map01_lv001/80059 — Leon (`npc_2032_repairman_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(417.95, 105.20, 213.48), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_la`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2bnd` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2la` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=14.67m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `ma_e1m2_03` (`int_mission_area_box`#20087) dist=22.76m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114, mission_mai_e1m2_q#71]
- **MissionArea:** `e1m9_19` (`int_mission_area_sphere`#40027) dist=28.84m inside=False; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_1` (`int_mission_area`#80083) dist=31.13m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=36.01m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=3.55m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=3.55m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=5.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=5.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=5.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=5.11m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `80000` StartShape dist=26.21m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=28.87m inside=False; missions=[]
- **DuplicateSibling:** `20104` (`npc_2032_repairman_g01_i001`, name=`Leon`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80060 — Bernard (`npc_2033_repairman_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(418.03, 105.24, 219.41), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_bnd`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2bnd` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m2la` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=10.05m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `ma_e1m2_03` (`int_mission_area_box`#20087) dist=16.83m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114, mission_mai_e1m2_q#71]
- **MissionArea:** `e1m9_19` (`int_mission_area_sphere`#40027) dist=28.78m inside=False; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_1` (`int_mission_area`#80083) dist=30.89m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=36.52m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=3.63m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=3.63m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=4.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=4.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=4.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=4.79m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `80000` StartShape dist=23.83m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=28.79m inside=False; missions=[]
- **DuplicateSibling:** `20124` (`npc_2033_repairman_g01_i001`, name=`Bernard`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80061 — Serra (`npc_3005_officer_female_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(529.73, 105.81, 223.27), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_sl`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2sl` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=7.87m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=11.98m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=23.53m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=25.16m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=48.97m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=24.86m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=27.69m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=27.69m inside=False; missions=[]
- **DuplicateSibling:** `20125` (`npc_3005_officer_female_i001`, name=`Serra`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80064 — Nikos (`npc_2031_guard_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(342.09, 99.93, 178.61), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_nks`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2nks` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `` (`int_mission_area_box`#20119) dist=52.45m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=11.43m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20005` StartShape dist=17.60m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20005` ActiveShape dist=17.60m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=24.94m inside=False; missions=[]
- **DuplicateSibling:** `20123` (`npc_2031_guard_g01_i001`, name=`Nikos`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80065 — Yang (`npc_2030_guard_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(514.95, 106.00, 291.85), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_y`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2y` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=26.08m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=29.00m inside=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=29.00m inside=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=33.85m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=33.85m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `10002` StartShape dist=2.43m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=2.43m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=6.23m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=16.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30015` StartShape dist=17.36m inside=False; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=18.25m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=21.39m inside=False; missions=[]
- **DuplicateSibling:** `20122` (`npc_2030_guard_g01_i001`, name=`Yang`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80066 — Tassia (`npc_3009_male01_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e2m7_q#20; PublicDialog=dlg_lv001_dn6)
- **Placement:** pos=(509.66, 105.81, 221.55), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_txy`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2txy` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv001_dn4` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv001_dn5` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv001_dn6` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e2m7]; quests=[mission_sid_e2m7_q#20]; callers=[]
- **Dialog:** `dlg_lv001_dn6` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m7]; quests=[mission_sid_e2m7_q#20]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m7` quest=`mission_sid_e2m7_q#20` (scene=map01_lv001)
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=7.73m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=9.63m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=10.32m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=25.73m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=41.57m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=4.87m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=22.84m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=29.41m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=29.41m inside=False; missions=[]
- **DuplicateSibling:** `20056` (`npc_3009_male01_g01_i001`, name=`Tassia`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80067 — Vasso (`npc_2002_Male01_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(500.74, 105.81, 215.94), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m2_ws`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m2ws` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=7.70m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=8.14m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=18.20m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=31.90m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=34.37m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=13.92m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=29.68m inside=False; missions=[mission_mai_e1m10]
- **DuplicateSibling:** `20002` (`npc_2002_Male01_g01_i001`, name=`Vasso`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)

### map01_lv001/80068 — Qin Jiangchi (`npc_0001_qinjc_g01_i005`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(510.43, 105.38, 209.47), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep2_qinjc_01`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2qinjc01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=3.68m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=5.43m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=12.25m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=25.94m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=41.61m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=7.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` StartShape dist=23.61m inside=False; missions=[]
- **DuplicateSibling:** `10030` (`npc_0001_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `10047` (`npc_0001_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m3.json`, reason=same-display-name)
- **DuplicateSibling:** `20006` (`npc_0010_qinjc_g01_i001`, name=`Qin Jiangchi`, defaultHide=False, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `20105` (`npc_0010_qinjc_g01_i003`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_mission_e1m2.json`, reason=same-display-name)
- **DuplicateSibling:** `40037` (`npc_0010_qinjc_g01_i005`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_submission_e1m9.json`, reason=same-display-name)
- **DuplicateSibling:** `80040` (`npc_0001_qinjc_g01_i004`, name=`Qin Jiangchi`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80069 — Korlek Fjall (`npc_0008_kholec_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(544.31, 119.39, 235.98), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep2_kholec_01`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2kholec01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=24.29m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=33.78m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=44.08m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=46.08m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=46.99m inside=False; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=4.82m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=14.98m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=14.98m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10002` StartShape dist=21.52m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=21.52m inside=False; missions=[mission_mai_e1m3]

### map01_lv001/80070 — Perlica (`npc_0004_perlica_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(536.47, 106.01, 273.44), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep1_perlica_01`, `envTalkIds=[]`
- **Dialog:** `dlg_ep1perlica01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep1perlica02` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=9.22m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=9.22m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=17.27m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=17.27m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `ma_msc_e1m9_001` (`int_mission_area_box`#80092) dist=29.74m inside=False; missions=[mission_msc_e1m9]; quests=[mission_msc_e1m9_q#141]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=15.91m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=18.77m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=21.56m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20004` StartShape dist=23.22m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=23.22m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=23.22m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=23.22m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=25.40m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `80072` (`npc_0004_perlica_g01_i003`, name=`Perlica`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80071 — Chen Qianyu (`npc_0012_chen_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(552.21, 106.01, 272.80), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep1_chen_01`, `envTalkIds=[]`
- **Dialog:** `dlg_ep1chen01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep1chen02` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `mai_e1m3_endPoint` (`int_mission_area`#10014) dist=13.21m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#10, mission_mai_e1m3_q#10_1, mission_mai_e1m3_q#10_2, mission_mai_e1m3_q#11, mission_mai_e1m3_q#13]
- **MissionArea:** `mai_e1m3_q_12` (`int_mission_area`#10040) dist=13.21m inside=True; missions=[mission_mai_e1m3]; quests=[mission_mai_e1m3_q#12]
- **MissionArea:** `sid_e1m9_02` (`int_mission_area`#30460) dist=13.79m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#01.1]
- **MissionArea:** `sid_e1m9_07` (`int_mission_area`#30472) dist=13.79m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#07]
- **MissionArea:** `sid_e1m9_02.2` (`int_mission_area`#30292) dist=35.71m inside=False; missions=[mission_sid_e1m9]; quests=[mission_sid_e1m9_q#02.2]
- **NearbyShape (<=30m):** script `10002` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `30015` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m9]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20007` StartShape dist=5.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10003` ActiveShape dist=18.47m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=20.39m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20004` StartShape dist=27.32m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=27.32m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=27.32m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=27.32m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=27.76m inside=False; missions=[]
- **DuplicateSibling:** `80073` (`npc_0012_chen_g01_i004`, name=`Chen Qianyu`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80072 — Perlica (`npc_0004_perlica_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(485.70, 105.06, 217.31), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep2_perlica_02`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2perlica01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep2perlica02` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep2perlica03` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=17.36m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=22.63m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=22.72m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_11` (`int_mission_area_box`#20136) dist=32.80m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=33.10m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=0.12m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=2.66m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=12.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=12.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=12.27m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=12.27m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=16.77m inside=False; missions=[mission_mai_e1m10]
- **DuplicateSibling:** `80070` (`npc_0004_perlica_g01_i002`, name=`Perlica`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80073 — Chen Qianyu (`npc_0012_chen_g01_i004`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(543.95, 107.12, 230.91), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep2_chen_02`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2chen01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep2chen02` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_ep2chen03` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=16.07m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=28.13m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=39.60m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=41.30m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=2.20m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` StartShape dist=20.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=20.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10002` StartShape dist=26.59m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `10002` ActiveShape dist=26.59m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=29.98m inside=False; missions=[]
- **DuplicateSibling:** `80071` (`npc_0012_chen_g01_i003`, name=`Chen Qianyu`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80079 — Angelina Ajimu (`npc_0001_aglina_quest_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(500.84, 105.81, 220.02), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_aglina`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2aglina01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m2_09` (`int_mission_area_box`#20121) dist=9.47m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#51]
- **MissionArea:** `ma_e1m2_12` (`int_mission_area_box`#20147) dist=10.87m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h1]
- **MissionArea:** `ma_e1m2_00` (`int_mission_area_box`#20012) dist=18.00m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#10, mission_mai_e1m2_q#42]
- **MissionArea:** `ma_e1m2_02` (`int_mission_area_box`#20088) dist=32.63m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#53h2, mission_mai_e1m2_q#70h1]
- **MissionArea:** `ma_e1m2_08` (`int_mission_area_box`#20113) dist=34.32m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20009` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `20012` StartShape dist=14.02m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=27.48m inside=False; missions=[mission_mai_e1m10]

### map01_lv001/80081 — Trout (`npc_3006_Edmin_worker_rep_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_sid_e2m10;dialog=dlg_side2m10q2;unique-unowned)
- **Placement:** pos=(416.86, 106.26, 274.73), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_npc_3006`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m10q2` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_side2m10q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]; callers=[]
- **ReconstructedActive:** mission=mission_sid_e2m10;dialog=dlg_side2m10q2;unique-unowned
- **MissionArea:** `ma_msc_e2m10_001` (`int_mission_area_box`#80080) dist=3.13m inside=True; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]
- **MissionArea:** `e1m9_13` (`int_mission_area_sphere`#40016) dist=13.42m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87a, mission_mai_e1m9_q#d0d890a]
- **MissionArea:** `side_e1m2_yuanshi` (`int_mission_area_sphere`#60014) dist=14.14m inside=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#3]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=49.55m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_2` (`int_mission_area`#100002) dist=10.75m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `100000` StartShape dist=2.26m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `4` StartShape dist=4.10m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=4.10m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=4.20m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=6.10m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=14.75m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=16.41m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=18.31m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=18.31m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=18.31m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=18.31m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=18.46m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=25.71m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` StartShape dist=29.96m inside=False; missions=[]
- **DuplicateSibling:** `80087` (`npc_3006_Edmin_worker_rep_g01_i002`, name=`Trout`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80082 — Kenny (`npc_2026_Ursus_worker_rep_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e2m10_q#1)
- **Placement:** pos=(435.44, 106.11, 273.11), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_npc_2026`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m10q3` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m10` quest=`mission_sid_e2m10_q#1` (scene=map01_lv001)
- **ReconstructedSkipped:** dialog=dlg_e1m10q3: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=48.16m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_2` (`int_mission_area`#100002) dist=16.27m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **MissionArea:** `ma_e1m2_q1_07` (`int_mission_area_box`#20078) dist=16.76m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_msc_e2m10_001` (`int_mission_area_box`#80080) dist=16.85m inside=False; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]
- **MissionArea:** `ma_e1m2_05` (`int_mission_area_box`#20111) dist=20.23m inside=False; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#114]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=1.09m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=1.09m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=1.09m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=1.09m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=9.89m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` StartShape dist=11.38m inside=False; missions=[]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=17.11m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `100000` StartShape dist=19.25m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `4` StartShape dist=22.68m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=22.68m inside=False; missions=[]
- **DuplicateSibling:** `80088` (`npc_2026_Ursus_worker_rep_g01_i002`, name=`Kenny`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80087 — Trout (`npc_3006_Edmin_worker_rep_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(416.66, 106.26, 274.63), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_npc_3006`, `envTalkIds=[]`
- **MissionArea:** `ma_msc_e2m10_001` (`int_mission_area_box`#80080) dist=3.28m inside=True; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]
- **MissionArea:** `e1m9_13` (`int_mission_area_sphere`#40016) dist=13.46m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87a, mission_mai_e1m9_q#d0d890a]
- **MissionArea:** `side_e1m2_yuanshi` (`int_mission_area_sphere`#60014) dist=14.20m inside=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#3]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=49.49m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_2` (`int_mission_area`#100002) dist=10.95m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `100000` StartShape dist=2.15m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `4` StartShape dist=3.90m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=3.90m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20007` StartShape dist=4.30m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=6.16m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=14.95m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=16.30m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=18.44m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=18.44m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=18.44m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=18.44m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=18.66m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=25.91m inside=False; missions=[mission_mai_e1m3]
- **DuplicateSibling:** `80081` (`npc_3006_Edmin_worker_rep_g01_i001`, name=`Trout`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv001/80088 — Kenny (`npc_2026_Ursus_worker_rep_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(421.41, 106.11, 277.42), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv001_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_npc_2026`, `envTalkIds=[]`
- **MissionArea:** `ma_msc_e2m10_001` (`int_mission_area_box`#80080) dist=4.30m inside=True; missions=[mission_sid_e2m10]; quests=[mission_sid_e2m10_q#2]
- **MissionArea:** `e1m9_13` (`int_mission_area_sphere`#40016) dist=13.10m inside=True; missions=[mission_mai_e1m9]; quests=[mission_mai_e1m9_q#d0d87a, mission_mai_e1m9_q#d0d890a]
- **MissionArea:** `side_e1m2_yuanshi` (`int_mission_area_sphere`#60014) dist=13.43m inside=True; missions=[mission_fac_e2m201, mission_fac_e2m2_1]; quests=[mission_fac_e2m2_1#3]
- **MissionArea:** `ma_e1m2_10` (`int_mission_area_box`#20120) dist=51.63m inside=True; missions=[mission_mai_e1m2]; quests=[mission_mai_e1m2_q#705]
- **MissionArea:** `e1m10_2` (`int_mission_area`#100002) dist=6.38m inside=False; missions=[mission_mai_e1m10]; quests=[mission_mai_e1m10_q#30]
- **NearbyShape (<=30m):** script `10009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `80000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `100000` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20007` StartShape dist=2.34m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100000` StartShape dist=4.78m inside=False; missions=[mission_mai_e1m10]
- **NearbyShape (<=30m):** script `20012` ActiveShape dist=5.41m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` StartShape dist=8.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=8.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `80000` StartShape dist=10.27m inside=False; missions=[mission_mai_e1m8, mission_sid_e2m7]
- **NearbyShape (<=30m):** script `70004` ActiveShape dist=13.58m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20004` ActiveShape dist=15.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20006` ActiveShape dist=15.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20008` ActiveShape dist=15.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20009` ActiveShape dist=15.47m inside=False; missions=[mission_mai_e1m2]
- **NearbyShape (<=30m):** script `60000` ActiveShape dist=18.81m inside=False; missions=[mission_fac_e2m1, mission_fac_e2m3]
- **NearbyShape (<=30m):** script `70006` ActiveShape dist=20.84m inside=False; missions=[mission_mai_e1m3]
- **NearbyShape (<=30m):** script `20012` StartShape dist=25.58m inside=False; missions=[]
- **DuplicateSibling:** `80082` (`npc_2026_Ursus_worker_rep_g01_i001`, name=`Kenny`, defaultHide=True, script=0, file=`map01_lv001_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv002/10004 — Breaker Brute (`npc_0016_earthshatter_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned)
- **Placement:** pos=(357.82, 27.13, 28.73), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **Dialog:** `dlg_e1m5q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned
- **MissionArea:** `ma_e1m5_radio2` (`int_mission_area_box`#10033) dist=4.39m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-1]
- **MissionArea:** `ma_e1m5_start` (`int_mission_area`#10014) dist=4.50m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]
- **MissionArea:** `area_sid_e2m11_3` (`int_mission_area`#50054) dist=48.89m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=12.26m inside=False; missions=[mission_mai_e1m5]

### map01_lv002/10006 — Soth (`npc_0029_zoids_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m5_q#1)
- **Placement:** pos=(356.58, 27.14, 27.06), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **Dialog:** `dlg_e1m5q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]; callers=[]
- **Dialog:** `dlg_e1m5q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m5` quest=`mission_mai_e1m5_q#1` (scene=map01_lv002)
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q3;unique-unowned
- **MissionArea:** `ma_e1m5_radio2` (`int_mission_area_box`#10033) dist=4.49m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-1]
- **MissionArea:** `ma_e1m5_start` (`int_mission_area`#10014) dist=4.83m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]
- **MissionArea:** `area_sid_e2m11_3` (`int_mission_area`#50054) dist=49.66m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=10.75m inside=False; missions=[mission_mai_e1m5]
- **DuplicateSibling:** `10034` (`npc_0029_zoids_g01_i004`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `10035` (`npc_0029_zoids_g01_i002`, name=`Soth`, defaultHide=True, script=10011, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `70040` (`npc_0029_zoids_g01_i005`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv002/10008 — Ginny (`npc_0033_aji_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(269.38, 26.43, 12.47), `defaultHide=False`, `belongLevelScriptId=10014`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_aji`, `envTalkIds=[]`
- **Script:** `10014` (map01_lv002_lv_data_sub_mission_sl.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnServerDialogExit#0, OnScriptActive#5]; missions=[]; quests=[]
- **Dialog:** `dlg_e1m5q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]; callers=[]
- **Dialog:** `dlg_e1m5q7` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_lv002/10016]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m5` quest=`mission_mai_e1m5_q#6` (scene=map01_lv002)
- **ReconstructedSkipped:** mission=mission_mai_e1m5;dialog=dlg_e1m5q3: excluded (BelongLevelScriptId=10014)
- **ReconstructedSkipped:** dialog=dlg_e1m5q7: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=0.37m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=12.70m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=17.40m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=28.90m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=46.24m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=4.46m inside=False; missions=[]

### map01_lv002/10010 — Dirk (`npc_0030_refugee_male_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m5_q#8)
- **Placement:** pos=(295.12, 31.54, 54.45), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **Dialog:** `dlg_e1m5q8` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#8]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m5` quest=`mission_mai_e1m5_q#8` (scene=map01_lv002)
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q8;unique-unowned
- **MissionArea:** `ma_e1m5_intersection` (`int_mission_area_box`#10009) dist=1.73m inside=True; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#8]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=4.71m inside=True; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=33.09m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=41.54m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_corruption` (`int_mission_area_box`#10072) dist=48.85m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#8-2]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=22.09m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10014` StartShape dist=29.18m inside=False; missions=[]
- **DuplicateSibling:** `10069` (`npc_0030_refugee_male_g01_i001`, name=`Dirk`, defaultHide=False, script=10012, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv002/10034 — Soth (`npc_0029_zoids_g01_i004`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned \| mission=mission_mai_e1m5;dialog=dlg_e1m5q3;unique-unowned)
- **Placement:** pos=(356.27, 27.15, 27.19), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **Dialog:** `dlg_e1m5q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]; callers=[]
- **Dialog:** `dlg_e1m5q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q3;unique-unowned
- **MissionArea:** `ma_e1m5_radio2` (`int_mission_area_box`#10033) dist=4.21m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-1]
- **MissionArea:** `ma_e1m5_start` (`int_mission_area`#10014) dist=5.16m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]
- **MissionArea:** `area_sid_e2m11_3` (`int_mission_area`#50054) dist=50.00m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=10.46m inside=False; missions=[mission_mai_e1m5]
- **DuplicateSibling:** `10006` (`npc_0029_zoids_g01_i001`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `10035` (`npc_0029_zoids_g01_i002`, name=`Soth`, defaultHide=True, script=10011, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `70040` (`npc_0029_zoids_g01_i005`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv002/10035 — Soth (`npc_0029_zoids_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m5_q#3)
- **Placement:** pos=(269.79, 26.35, 7.53), `defaultHide=True`, `belongLevelScriptId=10011`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_zoids`, `envTalkIds=[]`
- **Script:** `10011` (map01_lv002_lv_data_sub_mission_sl.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnScriptActive#0, OnCustomEvent#10, OnQuestStateChanged#18]; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3, mission_mai_e1m5_q#4, mission_mai_e1m5_q#5, mission_mai_e1m5_q#6]
- **Dialog:** `dlg_e1m5q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]; callers=[]
- **Dialog:** `dlg_e1m5q3` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]; callers=[]
- **Dialog:** `dlg_e1m5q7` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[map01_lv002/10016]
- **Dialog:** `dlg_e1m5zoids` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m5` quest=`mission_mai_e1m5_q#3` (scene=map01_lv002)
- **ReconstructedSkipped:** mission=mission_mai_e1m5;dialog=dlg_e1m5q1: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e1m5;dialog=dlg_e1m5q3: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** dialog=dlg_e1m5q7: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=4.72m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=7.93m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=18.15m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=30.46m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=2.95m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=3.17m inside=False; missions=[]
- **DuplicateSibling:** `10006` (`npc_0029_zoids_g01_i001`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `10034` (`npc_0029_zoids_g01_i004`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `70040` (`npc_0029_zoids_g01_i005`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_02.json`, reason=same-display-name)

### map01_lv002/10038 — Landbreaker Crony (`npc_2009lb1_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned)
- **Placement:** pos=(356.45, 27.05, 29.22), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **Dialog:** `dlg_e1m5q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e1m5;dialog=dlg_e1m5q1;unique-unowned
- **MissionArea:** `ma_e1m5_radio2` (`int_mission_area_box`#10033) dist=2.95m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-1]
- **MissionArea:** `ma_e1m5_start` (`int_mission_area`#10014) dist=5.89m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=11.01m inside=False; missions=[mission_mai_e1m5]

### map01_lv002/10046 — Peggy (`npc_0041_refugee_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(267.93, 26.35, 6.29), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_peggie`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m5peggie` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=6.21m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=6.42m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=20.33m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=32.68m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=1.11m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10016` StartShape dist=4.54m inside=False; missions=[mission_mai_e1m5]

### map01_lv002/10047 — Male Nomad (`npc_0039_refugee_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(281.09, 26.43, 7.46), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=8.68m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=12.38m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=15.38m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=21.15m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=47.03m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=10.12m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=14.30m inside=False; missions=[]
- **DuplicateSibling:** `10048` (`npc_0040_refugee_g01_i001`, name=`Male Nomad`, defaultHide=False, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv002/10048 — Male Nomad (`npc_0040_refugee_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(279.71, 26.41, 8.23), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalkLu1, envTalkLuDie1]`
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=9.12m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=10.81m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=14.62m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=21.71m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=46.59m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=8.54m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=13.05m inside=False; missions=[]
- **DuplicateSibling:** `10047` (`npc_0039_refugee_g01_i001`, name=`Male Nomad`, defaultHide=False, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv002/10049 — Judy (`npc_0038_refugee_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(272.76, 26.51, 16.50), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_judy`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m5judy` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=5.25m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=14.16m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=17.36m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=24.57m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=41.14m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=2.85m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=9.39m inside=False; missions=[]

### map01_lv002/10050 — Mira (`npc_0042_refugee_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(261.05, 26.44, 6.63), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_mila`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m5mila` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=9.49m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=10.30m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=26.72m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=38.75m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10013` StartShape dist=3.45m inside=False; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10016` StartShape dist=8.73m inside=False; missions=[mission_mai_e1m5]

### map01_lv002/10068 — Wulfgard (`npc_0014_wolfgd_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m5_q#7; PublicDialog=dlg_e1m5q7_2)
- **Placement:** pos=(283.37, 26.38, 14.43), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_wolfgd`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m5q7_2` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7]; callers=[]
- **Dialog:** `dlg_e1m5q7_2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m5` quest=`mission_mai_e1m5_q#7` (scene=map01_lv002)
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=3.36m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=13.87m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=15.26m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=21.38m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=39.81m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=11.46m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=18.14m inside=False; missions=[]
- **DuplicateSibling:** `50048` (`npc_0014_wolfgd_g01_i003`, name=`Wulfgard`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv002/10069 — Dirk (`npc_0030_refugee_male_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(275.74, 26.42, 17.22), `defaultHide=False`, `belongLevelScriptId=10012`, `sourceFile=map01_lv002_lv_data_sub_mission_sl.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m5_dirk`, `envTalkIds=[]`
- **Script:** `10012` (map01_lv002_lv_data_sub_mission_sl.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnScriptActive#0, OnCustomEvent#8, OnQuestStateChanged#12]; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7, mission_mai_e1m5_q#8]
- **Dialog:** `dlg_e1m5dirk` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m8dirk` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m5_aji` (`int_mission_area_box`#10021) dist=7.84m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#6, mission_mai_e1m5_q#7]
- **MissionArea:** `ma_e1m5_campentrance` (`int_mission_area_box`#10026) dist=11.41m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#2]
- **MissionArea:** `ma_e1m5_zoids` (`int_mission_area_box`#10061) dist=19.10m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#3]
- **MissionArea:** `ma_e1m5_hidedirk` (`int_mission_area_box`#10077) dist=21.52m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#7-1]
- **MissionArea:** `ma_e1m5_barrier` (`int_mission_area_box`#10062) dist=39.30m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#1-3]
- **NearbyShape (<=30m):** script `10011` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10011` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10013` StartShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10013` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e1m4]
- **NearbyShape (<=30m):** script `10014` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10016` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10016` StartShape dist=5.41m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `50000` StartShape dist=12.32m inside=False; missions=[]
- **DuplicateSibling:** `10010` (`npc_0030_refugee_male_g01_i002`, name=`Dirk`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv002/20008 — Karja (`npc_0034_katia_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e1m6;dialog=dlg_e1m6q1;unique-unowned)
- **Placement:** pos=(206.77, 30.38, 121.04), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_bl.json`
- **Dialog:** `dlg_e1m6q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#5b7f97]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e1m6;dialog=dlg_e1m6q1;unique-unowned
- **MissionArea:** `area_sid_e2m11_4` (`int_mission_area`#50055) dist=4.90m inside=True; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `e1m6_1` (`int_mission_area`#20004) dist=5.86m inside=True; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#5b7f97]
- **MissionArea:** `e1m6_2` (`int_mission_area`#20005) dist=0.62m inside=False; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#dd7bea]
- **MissionArea:** `e1m6_4` (`int_mission_area_sphere`#20000) dist=23.75m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m5_landbreaker` (`int_mission_area_box`#10071) dist=49.06m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#12]
- **NearbyShape (<=30m):** script `70000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m9, mission_mai_e2m1]
- **NearbyShape (<=30m):** script `20001` ActiveShape dist=10.09m inside=False; missions=[]

### map01_lv002/30034 — Wounded Landbreaker (`npc_0002_lbmelee_g01_i001`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (dialog=dlg_e1m7q4: in hideActors (no active-mission ReconstructedPopulation replacement))
- **Placement:** pos=(175.43, 41.81, 289.75), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_bm.json`
- **Dialog:** `dlg_e1m7q4` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** dialog=dlg_e1m7q4: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e1m7_04` (`int_mission_area_box`#30028) dist=0.62m inside=True; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q4]
- **MissionArea:** `ma_e1m7_05` (`int_mission_area_box`#30029) dist=16.15m inside=False; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q5]
- **MissionArea:** `ma_e1m7_03` (`int_mission_area_box`#30027) dist=23.73m inside=False; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q3]
- **MissionArea:** `area_sid_e2m11_5` (`int_mission_area`#50056) dist=40.26m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `1` StartShape dist=9.97m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `1` ActiveShape dist=9.97m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` StartShape dist=28.17m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=28.17m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `30035` (`npc_0002_lbmelee_g01_i002`, name=`Wounded Landbreaker`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_bm.json`, reason=same-display-name)

### map01_lv002/30035 — Wounded Landbreaker (`npc_0002_lbmelee_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(251.96, 44.03, 307.59), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_bm.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m7_lbmelee`, `envTalkIds=[]`
- **MissionArea:** `ma_e1m7_08` (`int_mission_area_box`#30031) dist=0.72m inside=True; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q8]
- **MissionArea:** `ma_e1m7_11` (`int_mission_area_box`#30032) dist=6.95m inside=False; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q11]
- **MissionArea:** `ma_e1m8_start1` (`int_mission_area_box`#40041) dist=29.80m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5a8fff]
- **MissionArea:** `ma_e1m8_start2` (`int_mission_area_box`#40040) dist=42.30m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#495402]
- **NearbyShape (<=30m):** script `1` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `1` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `10` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `10` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `30009` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30001` StartShape dist=15.12m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=15.12m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `30034` (`npc_0002_lbmelee_g01_i001`, name=`Wounded Landbreaker`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_bm.json`, reason=same-display-name)

### map01_lv002/40010 — Shawna (`npc_9006_shawna_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m8_q#5beb88,mission_mai_e1m8_q#aedf40)
- **Placement:** pos=(337.95, 68.07, 368.39), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_9006_shawna_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m8q1_shawna_a` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m8q1_talk2xiaona` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5beb88]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#5beb88` (scene=map01_lv002)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#aedf40` (scene=map01_lv002)
- **ReconstructedSkipped:** mission=mission_mai_e1m8;dialog=dlg_e1m8q1_talk2xiaona: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m8_talk01` (`int_mission_area_box`#40043) dist=10.81m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#aedf40]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=27.47m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **MissionArea:** `ma_e1m8_start3` (`int_mission_area_box`#40037) dist=32.13m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#82c1e4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=37.94m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=49.76m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=6.96m inside=False; missions=[]
- **DuplicateSibling:** `40014` (`npc_9006_shawna_g01_i002`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40049` (`npc_9006_shawna_g01_i003`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40011 — Petrov (`npc_2012_petrov_g01_i001`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (mission=mission_mai_e1m8;dialog=dlg_e1m8q1_talk2xiaona: excluded (template in OriginalPublicActorDemands))
- **Placement:** pos=(335.24, 68.08, 368.11), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_2012_petrov_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m8q1_petrov_a` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m8q1_talk2xiaona` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5beb88]; callers=[]
- **ReconstructedSkipped:** mission=mission_mai_e1m8;dialog=dlg_e1m8q1_talk2xiaona: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m8_talk01` (`int_mission_area_box`#40043) dist=12.44m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#aedf40]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=28.02m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **MissionArea:** `ma_e1m8_start3` (`int_mission_area_box`#40037) dist=32.54m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#82c1e4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=38.65m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=4.61m inside=False; missions=[]
- **DuplicateSibling:** `40020` (`npc_2012_petrov_g01_i002`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40050` (`npc_2012_petrov_g01_i003`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40012 — Hawthorne (`npc_2013_hawthrone_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m8_q#4512c0,mission_mai_e1m8_q#a38049)
- **Placement:** pos=(373.12, 77.89, 310.80), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **Dialog:** `dlg_e1m8q2_talk2pilot` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#4512c0]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#4512c0` (scene=map01_lv002)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#a38049` (scene=map01_lv002)
- **ReconstructedActive:** mission=mission_mai_e1m8;dialog=dlg_e1m8q2_talk2pilot;unique-unowned
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=2.08m inside=True; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=19.98m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=32.25m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=43.96m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40006` StartShape dist=11.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=15.85m inside=False; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `11` StartShape dist=29.45m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=29.45m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `40054` (`npc_2013_hawthrone_g01_i002`, name=`Hawthorne`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40014 — Shawna (`npc_9006_shawna_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m8_q#4_item,mission_mai_e1m8_q#eac4a4)
- **Placement:** pos=(355.76, 74.87, 325.20), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **Dialog:** `dlg_e1m8q4_shawna_a` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m8q4_talk2xiaona` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#044129, mission_mai_e1m8_q#4_item, mission_mai_e1m8_q#eac4a4]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#4_item` (scene=map01_lv002)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#eac4a4` (scene=map01_lv002)
- **ReconstructedSkipped:** mission=mission_mai_e1m8;dialog=dlg_e1m8q4_talk2xiaona: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=2.91m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=10.09m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=22.23m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=24.09m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_start3` (`int_mission_area_box`#40037) dist=38.06m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#82c1e4]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=12.82m inside=False; missions=[]
- **NearbyShape (<=30m):** script `11` StartShape dist=19.33m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=19.33m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `40006` StartShape dist=20.68m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` StartShape dist=25.44m inside=False; missions=[mission_mai_e1m8]
- **DuplicateSibling:** `40010` (`npc_9006_shawna_g01_i001`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40049` (`npc_9006_shawna_g01_i003`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40020 — Petrov (`npc_2012_petrov_g01_i002`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (mission=mission_mai_e1m8;dialog=dlg_e1m8q4_talk2xiaona: excluded (template in OriginalPublicActorDemands))
- **Placement:** pos=(356.34, 74.85, 326.40), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_2012_petrov_g01_i002`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m8q4_petrov_a` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e1m8q4_talk2xiaona` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#044129, mission_mai_e1m8_q#4_item, mission_mai_e1m8_q#eac4a4]; callers=[]
- **ReconstructedSkipped:** mission=mission_mai_e1m8;dialog=dlg_e1m8q4_talk2xiaona: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=3.53m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=9.48m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=21.63m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=24.54m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_start3` (`int_mission_area_box`#40037) dist=37.57m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#82c1e4]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=13.44m inside=False; missions=[]
- **NearbyShape (<=30m):** script `11` StartShape dist=19.58m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=19.58m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `40006` StartShape dist=20.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` StartShape dist=24.58m inside=False; missions=[mission_mai_e1m8]
- **DuplicateSibling:** `40011` (`npc_2012_petrov_g01_i001`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40050` (`npc_2012_petrov_g01_i003`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40042 — Davy (`npc_2002_david_g01_i002`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(395.10, 71.25, 336.02), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_2002_david_g01_i002`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m8q1_david` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m8_end` (`int_mission_area_box`#40034) dist=22.88m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#9058d4]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=35.68m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=39.50m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=45.21m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **NearbyShape (<=30m):** script `40006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` StartShape dist=15.04m inside=False; missions=[mission_mai_e1m8]

### map01_lv002/40046 — Grayhart (`npc_2002_crestfallen_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(398.32, 60.35, 330.90), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_2002_crestfallen_g01_i001`, `envTalkIds=[]`
- **Script:** `40003` (map01_lv002_lv_data_sub_mission_ll.json) ScriptAction/ShowEntityList#1 (constant-list); headers=[OnScriptStart#0]; missions=[]; quests=[]
- **Dialog:** `dlg_crestfallen1` role=`actors` dialog_scene_actors=True; missions=[]; quests=[]; callers=[map01_lv002/40006]
- **Dialog:** `dlg_crestfallen1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[]; quests=[]; callers=[map01_lv002/40006]
- **Dialog:** `dlg_e1m8crestfallen` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m1crestfallen` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m4crestfallen` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m8crestfallen` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m8_end` (`int_mission_area_box`#40034) dist=29.48m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#9058d4]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=37.86m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=43.52m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **NearbyShape (<=30m):** script `40006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.66m inside=False; missions=[mission_mai_e1m8]

### map01_lv002/40047 — Franka (`npc_2002_sister_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(401.53, 60.28, 305.68), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **Script:** `40003` (map01_lv002_lv_data_sub_mission_ll.json) ScriptAction/ShowEntityList#1 (constant-list); headers=[OnScriptStart#0]; missions=[]; quests=[]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=33.55m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=49.15m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **NearbyShape (<=30m):** script `40006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]

### map01_lv002/40048 — Franz (`npc_2002_brother_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(400.70, 60.28, 304.83), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **Script:** `40003` (map01_lv002_lv_data_sub_mission_ll.json) ScriptAction/ShowEntityList#1 (constant-list); headers=[OnScriptStart#0]; missions=[]; quests=[]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=32.94m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=48.73m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **NearbyShape (<=30m):** script `40006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]

### map01_lv002/40049 — Shawna (`npc_9006_shawna_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(354.25, 74.98, 300.30), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=20.83m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=23.23m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=33.47m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=43.82m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=12.60m inside=False; missions=[]
- **NearbyShape (<=30m):** script `11` StartShape dist=19.15m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=19.15m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `40010` (`npc_9006_shawna_g01_i001`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40014` (`npc_9006_shawna_g01_i002`, name=`Shawna`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40050 — Petrov (`npc_2012_petrov_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(353.45, 74.98, 301.98), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_2012_petrov_g01_i003`, `envTalkIds=[]`
- **Dialog:** `dlg_e1m8q9petrov` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=20.96m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=21.73m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=31.72m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=42.06m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=11.59m inside=False; missions=[]
- **NearbyShape (<=30m):** script `11` StartShape dist=19.14m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=19.14m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `40006` StartShape dist=29.86m inside=False; missions=[]
- **DuplicateSibling:** `40011` (`npc_2012_petrov_g01_i001`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)
- **DuplicateSibling:** `40020` (`npc_2012_petrov_g01_i002`, name=`Petrov`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/40052 — Tracer (`npc_2001_arknight_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e1m8_q#11; PublicDialog=dlg_e1m8q11)
- **Placement:** pos=(397.71, 60.28, 306.64), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=slctr_npc_e1m8_arknight`, `envTalkIds=[envTalk_tracer_01, envTalk_tracer_02, envTalk_tracer_03]`
- **Dialog:** `dlg_e1m8q11` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#11]; callers=[]
- **Dialog:** `dlg_e1m8q11` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#11]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e1m8` quest=`mission_mai_e1m8_q#11` (scene=map01_lv002)
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=30.30m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=45.43m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **NearbyShape (<=30m):** script `40006` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]

### map01_lv002/40054 — Hawthorne (`npc_2013_hawthrone_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(373.12, 77.89, 310.80), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_mission_ll.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_hawthrone_01]`
- **MissionArea:** `ma_e1m8_talk02` (`int_mission_area_sphere`#40017) dist=2.08m inside=True; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#a38049]
- **MissionArea:** `ma_e1m8_talk04` (`int_mission_area_box`#40025) dist=19.98m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#eac4a4]
- **MissionArea:** `mai_e1m8_q_5.5` (`int_mission_area_box`#40056) dist=32.25m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5.5]
- **MissionArea:** `ma_e1m8_2ndfloor` (`int_mission_area_box`#40038) dist=43.96m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#2, mission_mai_e1m8_q#5ffb18]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `40006` StartShape dist=11.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=15.85m inside=False; missions=[mission_mai_e1m8]
- **NearbyShape (<=30m):** script `11` StartShape dist=29.45m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=29.45m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `40012` (`npc_2013_hawthrone_g01_i001`, name=`Hawthorne`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_ll.json`, reason=same-display-name)

### map01_lv002/50042 — Local Affairs Operator (`npc_0043_scout_g01_i007`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m6_q#1,mission_blc_e1m8_q#1,mission_blc_e1m9_q#1)
- **Placement:** pos=(121.11, 31.15, 136.36), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_002_Endmin`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m6` quest=`mission_blc_e1m6_q#1` (scene=map01_lv002)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m8` quest=`mission_blc_e1m8_q#1` (scene=map01_lv002)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m9` quest=`mission_blc_e1m9_q#1` (scene=map01_lv002)
- **MissionArea:** `e1m6_11` (`int_mission_area`#20021) dist=49.68m inside=False; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#d0ef73]
- **NearbyShape (<=30m):** script `20001` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `4` StartShape dist=21.01m inside=False; missions=[]
- **NearbyShape (<=30m):** script `4` ActiveShape dist=21.01m inside=False; missions=[]
- **DuplicateSibling:** `50043` (`npc_0038_male_g01_i004`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv002/50043 — Local Affairs Operator (`npc_0038_male_g01_i004`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m10_q#1,mission_blc_e1m7_q#1)
- **Placement:** pos=(316.10, 33.27, 125.77), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_002_Ursus`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m10` quest=`mission_blc_e1m10_q#1` (scene=map01_lv002)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m7` quest=`mission_blc_e1m7_q#1` (scene=map01_lv002)
- **MissionArea:** `ma_e1m5_jumpstart` (`int_mission_area_box`#10051) dist=16.91m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#10]
- **MissionArea:** `ma_e1m5_holestart` (`int_mission_area_box`#10037) dist=17.38m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#9]
- **MissionArea:** `ma_e1m5_jumpcore` (`int_mission_area_box`#10054) dist=29.47m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#10-2]
- **MissionArea:** `ma_e1m5_corruption` (`int_mission_area_box`#10072) dist=32.33m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#8-2]
- **NearbyShape (<=30m):** script `12` StartShape dist=21.16m inside=False; missions=[]
- **NearbyShape (<=30m):** script `12` ActiveShape dist=21.16m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=21.17m inside=False; missions=[mission_mai_e1m5]
- **NearbyShape (<=30m):** script `10014` ActiveShape dist=27.69m inside=False; missions=[]
- **DuplicateSibling:** `50042` (`npc_0043_scout_g01_i007`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv002/50048 — Wulfgard (`npc_0014_wolfgd_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(245.48, 45.72, 294.08), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_ep2_wolfgd_01`, `envTalkIds=[]`
- **Dialog:** `dlg_ep2wolfgd01` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e1m7_08` (`int_mission_area_box`#30031) dist=15.11m inside=False; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q8]
- **MissionArea:** `ma_e1m7_11` (`int_mission_area_box`#30032) dist=21.74m inside=False; missions=[mission_mai_e1m7]; quests=[mission_mai_e1m7_q11]
- **MissionArea:** `ma_e1m8_start1` (`int_mission_area_box`#40041) dist=44.82m inside=False; missions=[mission_mai_e1m8]; quests=[mission_mai_e1m8_q#5a8fff]
- **NearbyShape (<=30m):** script `1` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `1` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `10` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `10` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `11` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `30009` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30009` StartShape dist=6.09m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30001` StartShape dist=28.63m inside=False; missions=[mission_mai_e1m7]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=28.63m inside=False; missions=[mission_mai_e1m7]
- **DuplicateSibling:** `10068` (`npc_0014_wolfgd_g01_i002`, name=`Wulfgard`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv002/70040 — Soth (`npc_0029_zoids_g01_i005`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e1m4#q2,mission_sid_e1m4#q996; PublicDialog=dlg_sid_e1m4q1,dlg_sid_e1m4q2)
- **Placement:** pos=(207.87, 30.23, 119.81), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv002_lv_data_sub_02.json`
- **NpcTable:** `dialogSelector=slctr_npc_0029_zoids_g01_i005`, `envTalkIds=[]`
- **Dialog:** `dlg_sid_e1m4q1` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m4]; quests=[mission_sid_e1m4#q996]; callers=[]
- **Dialog:** `dlg_sid_e1m4q1` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m4]; quests=[mission_sid_e1m4#q996]; callers=[]
- **Dialog:** `dlg_sid_e1m4q2` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e1m4]; quests=[mission_sid_e1m4#q2]; callers=[]
- **Dialog:** `dlg_sid_e1m4q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e1m4]; quests=[mission_sid_e1m4#q2]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m4` quest=`mission_sid_e1m4#q2` (scene=map01_lv002)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e1m4` quest=`mission_sid_e1m4#q996` (scene=map01_lv002)
- **MissionArea:** `e1m6_1` (`int_mission_area`#20004) dist=4.57m inside=True; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#5b7f97]
- **MissionArea:** `e1m6_2` (`int_mission_area`#20005) dist=2.10m inside=False; missions=[mission_mai_e1m6]; quests=[mission_mai_e1m6_q#dd7bea]
- **MissionArea:** `area_sid_e2m11_4` (`int_mission_area`#50055) dist=5.94m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `e1m6_4` (`int_mission_area_sphere`#20000) dist=24.12m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e1m5_landbreaker` (`int_mission_area_box`#10071) dist=48.40m inside=False; missions=[mission_mai_e1m5]; quests=[mission_mai_e1m5_q#12]
- **NearbyShape (<=30m):** script `70000` StartShape dist=0.00m inside=True; missions=[mission_mai_e1m9, mission_mai_e2m1]
- **NearbyShape (<=30m):** script `20001` ActiveShape dist=11.55m inside=False; missions=[]
- **DuplicateSibling:** `10006` (`npc_0029_zoids_g01_i001`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `10034` (`npc_0029_zoids_g01_i004`, name=`Soth`, defaultHide=True, script=0, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)
- **DuplicateSibling:** `10035` (`npc_0029_zoids_g01_i002`, name=`Soth`, defaultHide=True, script=10011, file=`map01_lv002_lv_data_sub_mission_sl.json`, reason=same-display-name)

### map01_lv003/10021 — Scott (`npc_0043_scout_g01_i001`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e2m1;dialog=dlg_e2m1q1;unique-unowned)
- **Placement:** pos=(272.80, 132.78, 315.69), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv003_lv_data_submission_e2m1.json`
- **Dialog:** `dlg_e2m1q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e2m1;dialog=dlg_e2m1q1;unique-unowned
- **MissionArea:** `ma_e2m1_endfieldworker` (`int_mission_area_box`#10000) dist=2.21m inside=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1]
- **MissionArea:** `area_sid_e2m11_6` (`int_mission_area`#30033) dist=11.80m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e2m1_crane` (`int_mission_area_box`#10025) dist=21.70m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#004-2]
- **MissionArea:** `ma_e2m1_intersection1` (`int_mission_area_box`#10026) dist=31.97m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1-1]
- **MissionArea:** `ma_e2m1_start` (`int_mission_area_box`#10024) dist=45.60m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003, mission_mai_e2m1_q#004-1]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `30000` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m1, mission_sid_e2m8]
- **DuplicateSibling:** `10044` (`npc_0043_scout_g01_i011`, name=`Scott`, defaultHide=True, script=0, file=`map01_lv003_lv_data_submission_e2m1.json`, reason=same-display-name)

### map01_lv003/10022 — Korlek (`npc_0008_kholec_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m1_q#1)
- **Placement:** pos=(271.25, 132.76, 316.07), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv003_lv_data_submission_e2m1.json`
- **Dialog:** `dlg_e2m1q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m1` quest=`mission_mai_e2m1_q#1` (scene=map01_lv003)
- **ReconstructedActive:** mission=mission_mai_e2m1;dialog=dlg_e2m1q1;unique-unowned
- **MissionArea:** `ma_e2m1_endfieldworker` (`int_mission_area_box`#10000) dist=3.30m inside=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1]
- **MissionArea:** `area_sid_e2m11_6` (`int_mission_area`#30033) dist=10.56m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e2m1_crane` (`int_mission_area_box`#10025) dist=22.70m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#004-2]
- **MissionArea:** `ma_e2m1_intersection1` (`int_mission_area_box`#10026) dist=31.44m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1-1]
- **MissionArea:** `ma_e2m1_start` (`int_mission_area_box`#10024) dist=44.42m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003, mission_mai_e2m1_q#004-1]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `30000` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m1, mission_sid_e2m8]

### map01_lv003/10044 — Scott (`npc_0043_scout_g01_i011`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e2m8_q#20)
- **Placement:** pos=(269.13, 132.80, 314.99), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv003_lv_data_submission_e2m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_scout`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2scout` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv003_dn1` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv003_dn2` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m8` quest=`mission_sid_e2m8_q#20` (scene=map01_lv003)
- **MissionArea:** `ma_e2m1_endfieldworker` (`int_mission_area_box`#10000) dist=5.67m inside=True; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1]
- **MissionArea:** `area_sid_e2m11_6` (`int_mission_area`#30033) dist=8.18m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e2m1_crane` (`int_mission_area_box`#10025) dist=22.82m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#004-2]
- **MissionArea:** `ma_e2m1_intersection1` (`int_mission_area_box`#10026) dist=32.42m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#1-1]
- **MissionArea:** `ma_e2m1_start` (`int_mission_area_box`#10024) dist=42.04m inside=False; missions=[mission_mai_e2m1]; quests=[mission_mai_e2m1_q#003, mission_mai_e2m1_q#004-1]
- **NearbyShape (<=30m):** script `10012` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m1]
- **NearbyShape (<=30m):** script `30000` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m1, mission_sid_e2m8]
- **NearbyShape (<=30m):** script `10009` ActiveShape dist=0.51m inside=False; missions=[mission_mai_e2m1]
- **DuplicateSibling:** `10021` (`npc_0043_scout_g01_i001`, name=`Scott`, defaultHide=True, script=0, file=`map01_lv003_lv_data_submission_e2m1.json`, reason=same-display-name)

### map01_lv005/10000 — Edel (`npc_lv005_LazyWorker_01`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(841.16, 82.62, 316.52), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_sid_e2m4.json`
- **NpcTable:** `dialogSelector=slctr_npc_005_lazyworker`, `envTalkIds=[]`
- **Dialog:** `dlg_lv005_dn15` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv005_dn15_2` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv005_dn15_3` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `BaseArea` (`int_mission_area`#120023) dist=11.30m inside=True; missions=[]; quests=[]
- **MissionArea:** `FarmArea` (`int_mission_area`#10016) dist=39.38m inside=False; missions=[]; quests=[]
- **MissionArea:** `WholeArea` (`int_mission_area`#10001) dist=48.78m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `10000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `140002` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140004` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140005` ActiveShape dist=9.58m inside=False; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `50011` StartShape dist=23.96m inside=False; missions=[]

### map01_lv005/20001 — Ryan (`npc_lv005_YuanshiArea_01`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(453.20, 82.11, 415.42), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_sid_e2m1.json`
- **NpcTable:** `dialogSelector=slctr_npc_lv005_YuanshiArea_01_01`, `envTalkIds=[]`
- **Dialog:** `dlg_lv005_Dn8` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m1]; quests=[mission_sid_e2m1_q#6]; callers=[]
- **Dialog:** `dlg_lv005_dn7` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv005_dn7_intro` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_lv005_dn8` role=`actors` dialog_scene_actors=False; missions=[mission_sid_e2m1]; quests=[mission_sid_e2m1_q#6]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m1` quest=`mission_sid_e2m1_q#6` (scene=map01_lv005)
- **MissionArea:** `sid_e2m1_import2` (`int_mission_area_box`#20019) dist=30.83m inside=False; missions=[]; quests=[]
- **MissionArea:** `area_01` (`int_mission_area`#50383) dist=34.30m inside=False; missions=[mission_dgn_e01004m1, mission_dgn_e01005m1, mission_dgn_e01006m1, mission_dgn_e01009m1, mission_dgn_e01010m1, mission_dgn_e01010m2, mission_dgn_e01010m3, mission_dgn_e01010m4, mission_dgn_e01010m5, mission_dgn_e01010m6, mission_dgn_e01010m7, mission_dgn_e01010m8, mission_dgn_e01011m1, mission_dgn_e01011m2, mission_dgn_e01011m3, mission_dgn_e01011m4, mission_dgn_e01011m5, mission_dgn_e01011m6, mission_dgn_e01011m7, mission_dgn_e01011m8]; quests=[mission_dgn_e01004m1_q#11, mission_dgn_e01005m1_q#92ee83, mission_dgn_e01006m1_q#bf0487, mission_dgn_e01009m1_q#1, mission_dgn_e01010m1_q#1912ff, mission_dgn_e01010m2_q#a0747c, mission_dgn_e01010m3_q#2abf7f, mission_dgn_e01010m4_q#d4815c, mission_dgn_e01010m5_q#0a24bc, mission_dgn_e01010m6_q#5afc31, mission_dgn_e01010m7_q#657279, mission_dgn_e01010m8_q#fed583, mission_dgn_e01011m1_q#4e0b44, mission_dgn_e01011m2_q#07efc5, mission_dgn_e01011m3_q#759c26, mission_dgn_e01011m4_q#f74f37, mission_dgn_e01011m5_q#ff0d51, mission_dgn_e01011m6_q#6c736f, mission_dgn_e01011m7_q#d04038, mission_dgn_e01011m8_q#f82a3e]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20003` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50008` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]

### map01_lv005/50417 — Bunny (`npc_0077_rabbit_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(819.90, 91.43, 365.51), `defaultHide=False`, `belongLevelScriptId=50022`, `sourceFile=map01_lv005_lv_data_sub03.json`
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) ScriptAction/HideEntity#7 (constant-target); headers=[]; missions=[]; quests=[]
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnLeaderEnterTrigger#0, OnLeaderLeaveTrigger#2, OnNpcPatrolCheckpointReach#4, OnLeaderEnterTrigger#10, OnLeaderLeaveTrigger#12, OnNpcPatrolCheckpointReach#14, OnLeaderLeaveTrigger#20, OnLeaderEnterTrigger#22, OnNpcPatrolCheckpointReach#24, OnEntityStart#30, OnEntityStart#33, OnEntityStart#36]; missions=[]; quests=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m501` quest=`mission_sid_e2m501_q#10` (scene=map01_lv005)
- **MissionArea:** `BaseArea` (`int_mission_area`#120023) dist=55.49m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `140002` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140004` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140005` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `50001` StartShape dist=8.00m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50001` ActiveShape dist=8.00m inside=False; missions=[]
- **DuplicateSibling:** `50423` (`npc_0077_rabbit_g01_i002`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)
- **DuplicateSibling:** `50424` (`npc_0077_rabbit_g01_i003`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)

### map01_lv005/50423 — Bunny (`npc_0077_rabbit_g01_i002`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(767.46, 81.99, 319.16), `defaultHide=False`, `belongLevelScriptId=50022`, `sourceFile=map01_lv005_lv_data_sub03.json`
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) ScriptAction/HideEntity#16 (constant-target); headers=[]; missions=[]; quests=[]
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnLeaderEnterTrigger#0, OnLeaderLeaveTrigger#2, OnNpcPatrolCheckpointReach#4, OnLeaderEnterTrigger#10, OnLeaderLeaveTrigger#12, OnNpcPatrolCheckpointReach#14, OnLeaderLeaveTrigger#20, OnLeaderEnterTrigger#22, OnNpcPatrolCheckpointReach#24, OnEntityStart#30, OnEntityStart#33, OnEntityStart#36]; missions=[]; quests=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m501` quest=`mission_sid_e2m501_q#10` (scene=map01_lv005)
- **MissionArea:** `WholeArea` (`int_mission_area`#10001) dist=25.74m inside=False; missions=[]; quests=[]
- **MissionArea:** `FarmArea` (`int_mission_area`#10016) dist=41.97m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `140002` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140004` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140005` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `50006` StartShape dist=1.22m inside=False; missions=[]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=3.15m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50011` ActiveShape dist=8.56m inside=False; missions=[]
- **DuplicateSibling:** `50417` (`npc_0077_rabbit_g01_i001`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)
- **DuplicateSibling:** `50424` (`npc_0077_rabbit_g01_i003`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)

### map01_lv005/50424 — Bunny (`npc_0077_rabbit_g01_i003`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(790.46, 83.80, 253.85), `defaultHide=False`, `belongLevelScriptId=50022`, `sourceFile=map01_lv005_lv_data_sub03.json`
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) ScriptAction/HideEntity#26 (constant-target); headers=[]; missions=[]; quests=[]
- **Script:** `50022` (map01_lv005_lv_data_sub03.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnLeaderEnterTrigger#0, OnLeaderLeaveTrigger#2, OnNpcPatrolCheckpointReach#4, OnLeaderEnterTrigger#10, OnLeaderLeaveTrigger#12, OnNpcPatrolCheckpointReach#14, OnLeaderLeaveTrigger#20, OnLeaderEnterTrigger#22, OnNpcPatrolCheckpointReach#24, OnEntityStart#30, OnEntityStart#33, OnEntityStart#36]; missions=[]; quests=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m501` quest=`mission_sid_e2m501_q#10` (scene=map01_lv005)
- **MissionArea:** `RabitArea` (`int_mission_area`#120020) dist=23.03m inside=False; missions=[]; quests=[]
- **MissionArea:** `FarmArea` (`int_mission_area`#10016) dist=49.08m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `140002` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140004` ActiveShape dist=9.66m inside=False; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=9.67m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50013` StartShape dist=28.92m inside=False; missions=[]
- **DuplicateSibling:** `50417` (`npc_0077_rabbit_g01_i001`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)
- **DuplicateSibling:** `50423` (`npc_0077_rabbit_g01_i002`, name=`Bunny`, defaultHide=False, script=50022, file=`map01_lv005_lv_data_sub03.json`, reason=same-display-name)

### map01_lv005/100053 — Talk (`npc_2002_e2m2_FCollinsQuest_01`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m2_q#2,mission_mai_e2m2_q#2_consumeItem)
- **Placement:** pos=(448.51, 85.67, 322.51), `defaultHide=True`, `belongLevelScriptId=100022`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_Fcollins`, `envTalkIds=[]`
- **Script:** `100022` (map01_lv005_lv_data_sub_mission_e2m2.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnCustomEvent#0, OnDialogEnter#9, OnCustomEvent#19, OnDialogExit#28, OnScriptStart#33, OnScriptActive#39, OnScriptEnd#41, OnDialogEnter#48, OnDialogExit#52]; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#0, mission_mai_e2m2_q#1, mission_mai_e2m2_q#2, mission_mai_e2m2_q#3]
- **Dialog:** `dlg_e2m2q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m2` quest=`mission_mai_e2m2_q#2` (scene=map01_lv005)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m2` quest=`mission_mai_e2m2_q#2_consumeItem` (scene=map01_lv005)
- **ReconstructedSkipped:** mission=mission_mai_e2m2;dialog=dlg_e2m2q2: excluded (BelongLevelScriptId=100022)
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=5.78m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=9.04m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=13.46m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=13.90m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=30.72m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=18.58m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=20.39m inside=False; missions=[]

### map01_lv005/100054 — Aleeza Collins (`npc_0010_e2m2_ACollins_01`)

- **Classification:** `ReconstructedPopulationActive` (mission=mission_mai_e2m2;dialog=dlg_e2m2q2;unique-unowned)
- **Placement:** pos=(447.04, 85.64, 321.84), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **Dialog:** `dlg_e2m2q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e2m2;dialog=dlg_e2m2q2;unique-unowned
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=4.80m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=8.24m inside=True; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=14.95m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=15.05m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=29.20m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=19.29m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=21.81m inside=False; missions=[]
- **DuplicateSibling:** `100135` (`npc_0010_e2m2_ACollins_02`, name=`Aleeza Collins`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)

### map01_lv005/100056 — Crate (`npc_0029_e2m2_StrangeBox_01`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(611.41, 102.20, 433.23), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_strangeBox`, `envTalkIds=[]`
- **Script:** `100017` (map01_lv005_lv_data_sub_mission_e2m2.json) ScriptAction/HideEntityList#2 (constant-list); headers=[OnScriptActive#0]; missions=[mission_sid_e2m202]; quests=[mission_sid_e2m202_q#05]
- **Script:** `100017` (map01_lv005_lv_data_sub_mission_e2m2.json) ScriptAction/HideEntityList#8 (constant-list); headers=[OnQuestStateChanged#4]; missions=[mission_sid_e2m202]; quests=[mission_sid_e2m202_q#05]
- **Dialog:** `dlg_e2m2q10` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m2q9_a` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_e2m2q5` (`int_mission_area_box`#100055) dist=2.92m inside=True; missions=[]; quests=[]
- **MissionArea:** `ma_e2m2q4_indoorout1` (`int_mission_area_box`#100154) dist=14.40m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_44]
- **MissionArea:** `mai_e2m2_q_5_8` (`int_mission_area_box`#100147) dist=17.54m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#5_8]
- **MissionArea:** `ma_e2m2q4_underRadio_0` (`int_mission_area_box`#100153) dist=34.33m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_00]
- **MissionArea:** `ma_e2m2_puzzle1` (`int_mission_area_box`#100066) dist=46.17m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100013` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m202]
- **NearbyShape (<=30m):** script `100009` ActiveShape dist=3.57m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100026` StartShape dist=5.10m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100026` ActiveShape dist=5.10m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100012` ActiveShape dist=5.38m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30002` ActiveShape dist=7.08m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=8.88m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=9.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100010` ActiveShape dist=19.40m inside=False; missions=[]
- **DuplicateSibling:** `100146` (`npc_0029_e2m2_StrangeBox_02`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)
- **DuplicateSibling:** `100167` (`npc_0029_e2m2_StrangeBox_01_0`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)

### map01_lv005/100134 — Fabian Collins (`npc_2002_e2m2_FCollins_01`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m2_q#2_q3; PublicDialog=dlg_e2m2q3)
- **Placement:** pos=(447.19, 85.79, 322.96), `defaultHide=True`, `belongLevelScriptId=100022`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_2002_e2m2_FCollins_01`, `envTalkIds=[]`
- **Script:** `100022` (map01_lv005_lv_data_sub_mission_e2m2.json) BelongLevelScriptId/Owner#0 (belongLevelScriptId); headers=[OnCustomEvent#0, OnDialogEnter#9, OnCustomEvent#19, OnDialogExit#28, OnScriptStart#33, OnScriptActive#39, OnScriptEnd#41, OnDialogEnter#48, OnDialogExit#52]; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#0, mission_mai_e2m2_q#1, mission_mai_e2m2_q#2, mission_mai_e2m2_q#3]
- **Dialog:** `dlg_e2m2collins` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m2q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]; callers=[]
- **Dialog:** `dlg_e2m2q3` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2_q3]; callers=[map01_lv005/100025]
- **Dialog:** `dlg_e2m2q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2_q3]; callers=[map01_lv005/100025]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m2` quest=`mission_mai_e2m2_q#2_q3` (scene=map01_lv005)
- **ReconstructedSkipped:** mission=mission_mai_e2m2;dialog=dlg_e2m2q2: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=4.40m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=7.67m inside=True; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=13.84m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=14.62m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=29.47m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=18.18m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=20.83m inside=False; missions=[]

### map01_lv005/100135 — Aleeza Collins (`npc_0010_e2m2_ACollins_02`)

- **Classification:** `QuestTrackingOrPublicDialog` (PublicDialog=dlg_e2m2q3)
- **Placement:** pos=(448.56, 85.69, 322.62), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_2002_e2m2_FCollins_01`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2collins` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m2q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]; callers=[]
- **Dialog:** `dlg_e2m2q3` role=`actors` dialog_scene_actors=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2_q3]; callers=[map01_lv005/100025]
- **Dialog:** `dlg_e2m2q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2_q3]; callers=[map01_lv005/100025]
- **ReconstructedSkipped:** mission=mission_mai_e2m2;dialog=dlg_e2m2q2: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=5.79m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=9.02m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=13.39m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=13.79m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=30.78m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=18.47m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=20.27m inside=False; missions=[]
- **DuplicateSibling:** `100054` (`npc_0010_e2m2_ACollins_01`, name=`Aleeza Collins`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)

### map01_lv005/100138 — Valdyk (`npc_2003_e2m2_g01_i003`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(442.28, 86.66, 338.46), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_2003_e2m2_g01_i003`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2vadik` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=11.42m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=13.94m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=9.80m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=22.78m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=31.30m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=3.17m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=12.57m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50008` ActiveShape dist=29.63m inside=False; missions=[mission_sid_e2m1]

### map01_lv005/100139 — Heidi (`npc_3001_e2m2_g01_i001`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(443.45, 86.96, 348.01), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_3001_e2m2_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2hedy` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=21.05m inside=True; missions=[]; quests=[]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=14.62m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=23.47m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=28.32m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=38.82m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=5.28m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50008` ActiveShape dist=20.07m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=25.51m inside=False; missions=[mission_sid_e2m1]

### map01_lv005/100140 — Stacy (`npc_3002_e2m2_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(436.19, 86.92, 349.94), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_3002_e2m2_g01_i002`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2stacey` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=23.27m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=26.32m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=20.91m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=34.70m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=36.23m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=9.73m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50008` ActiveShape dist=18.56m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=23.83m inside=False; missions=[mission_sid_e2m1]

### map01_lv005/100144 — npc_2001_e2m2_g01_i001

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(439.92, 86.63, 335.77), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_kai_01, envTalk_kai_02, envTalk_kai_03, envTalk_kai_04]`
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=8.68m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=11.69m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=11.84m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=23.56m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=27.80m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=6.11m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=16.11m inside=False; missions=[]

### map01_lv005/100145 — npc_2002_e2m2_g01_i002

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(440.32, 86.49, 334.56), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=7.44m inside=True; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=10.41m inside=True; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=11.53m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=22.73m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=27.41m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=7.25m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=16.69m inside=False; missions=[]

### map01_lv005/100146 — Crate (`npc_0029_e2m2_StrangeBox_02`)

- **Classification:** `ScriptControlled` (LevelScript ShowEntity/ShowEntityList: 100017#3, 100017#9)
- **Placement:** pos=(611.41, 102.20, 433.23), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_strangeBox_02`, `envTalkIds=[]`
- **Script:** `100017` (map01_lv005_lv_data_sub_mission_e2m2.json) ScriptAction/ShowEntityList#3 (constant-list); headers=[OnScriptActive#0]; missions=[mission_sid_e2m202]; quests=[mission_sid_e2m202_q#05]
- **Script:** `100017` (map01_lv005_lv_data_sub_mission_e2m2.json) ScriptAction/ShowEntityList#9 (constant-list); headers=[OnQuestStateChanged#4]; missions=[mission_sid_e2m202]; quests=[mission_sid_e2m202_q#05]
- **MissionArea:** `ma_e2m2q5` (`int_mission_area_box`#100055) dist=2.92m inside=True; missions=[]; quests=[]
- **MissionArea:** `ma_e2m2q4_indoorout1` (`int_mission_area_box`#100154) dist=14.40m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_44]
- **MissionArea:** `mai_e2m2_q_5_8` (`int_mission_area_box`#100147) dist=17.54m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#5_8]
- **MissionArea:** `ma_e2m2q4_underRadio_0` (`int_mission_area_box`#100153) dist=34.33m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_00]
- **MissionArea:** `ma_e2m2_puzzle1` (`int_mission_area_box`#100066) dist=46.17m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100013` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m202]
- **NearbyShape (<=30m):** script `100009` ActiveShape dist=3.57m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100026` StartShape dist=5.10m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100026` ActiveShape dist=5.10m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100012` ActiveShape dist=5.38m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30002` ActiveShape dist=7.08m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=8.88m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=9.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100010` ActiveShape dist=19.40m inside=False; missions=[]
- **DuplicateSibling:** `100056` (`npc_0029_e2m2_StrangeBox_01`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)
- **DuplicateSibling:** `100167` (`npc_0029_e2m2_StrangeBox_01_0`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)

### map01_lv005/100160 — Borreal (`npc_2040_e2m2_borrell_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (PublicDialog=dlg_e2m2q4)
- **Placement:** pos=(461.08, 87.19, 327.17), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_e2m2_borrell`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m2q4` role=`actors` dialog_scene_actors=True; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid, mai_e2m2_q#2_sidReward]; callers=[]
- **Dialog:** `dlg_e2m2q4` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid, mai_e2m2_q#2_sidReward]; callers=[]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=1.12m inside=True; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=12.84m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=18.23m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=20.31m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=43.67m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=9.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=14.57m inside=False; missions=[mission_sid_e2m1]

### map01_lv005/100167 — Crate (`npc_0029_e2m2_StrangeBox_01_0`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(611.65, 102.83, 433.23), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m2.json`
- **NpcTable:** `dialogSelector=`, `envTalkIds=[envTalk_StrangeBox_01, envTalk_StrangeBox_01]`
- **MissionArea:** `ma_e2m2q5` (`int_mission_area_box`#100055) dist=2.87m inside=True; missions=[]; quests=[]
- **MissionArea:** `ma_e2m2q4_indoorout1` (`int_mission_area_box`#100154) dist=14.43m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_44]
- **MissionArea:** `mai_e2m2_q_5_8` (`int_mission_area_box`#100147) dist=17.46m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#5_8]
- **MissionArea:** `ma_e2m2q4_underRadio_0` (`int_mission_area_box`#100153) dist=34.79m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#4_00]
- **MissionArea:** `mission_area_act5_4_showstructure` (`int_mission_area_box`#80004) dist=46.01m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `100013` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m202]
- **NearbyShape (<=30m):** script `100009` ActiveShape dist=3.59m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100026` StartShape dist=5.23m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100026` ActiveShape dist=5.23m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100012` ActiveShape dist=5.38m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30002` ActiveShape dist=7.18m inside=False; missions=[]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=9.15m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=9.29m inside=False; missions=[]
- **NearbyShape (<=30m):** script `100010` ActiveShape dist=19.41m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=29.97m inside=False; missions=[mission_mai_e2m3]
- **DuplicateSibling:** `100056` (`npc_0029_e2m2_StrangeBox_01`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)
- **DuplicateSibling:** `100146` (`npc_0029_e2m2_StrangeBox_02`, name=`Crate`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m2.json`, reason=same-display-name)

### map01_lv005/110024 — Kazrila (`npc_0005_NPC_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(716.55, 130.05, 460.24), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=2.84m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=2.84m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=6.57m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `ma_e2m3_17` (`int_mission_area`#110031) dist=8.40m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q17]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=10.06m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40001` StartShape dist=6.83m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.49m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40006` StartShape dist=7.89m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=17.57m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=19.78m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=21.28m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=28.20m inside=False; missions=[]

### map01_lv005/110025 — Nea (`npc_0005_NPC_g01_i002`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(723.13, 130.40, 468.40), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_0005_NPC_g01_i002`, `envTalkIds=[]`
- **MissionArea:** `ma_e2m3_18` (`int_mission_area`#110032) dist=0.99m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q18]
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=7.79m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=7.79m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=9.31m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=13.01m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.84m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=7.85m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=7.85m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=10.59m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40006` StartShape dist=16.25m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=19.51m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=20.17m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=24.15m inside=False; missions=[]

### map01_lv005/110026 — Albert (`npc_0005_NPC_g01_i003`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(708.88, 130.37, 460.26), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_0005_NPC_g01_i003`, `envTalkIds=[]`
- **MissionArea:** `ma_e2m3_17` (`int_mission_area`#110031) dist=1.16m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q17]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=7.84m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=8.13m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=9.62m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=9.62m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40006` StartShape dist=1.52m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.81m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40005` StartShape dist=9.90m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=12.62m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=14.91m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=28.12m inside=False; missions=[]

### map01_lv005/110027 — James (`npc_0005_NPC_g01_i004`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(712.13, 130.05, 466.78), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_0005_NPC_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m3q19` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=7.62m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=2.34m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=2.34m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=7.62m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **MissionArea:** `ma_e2m3_17` (`int_mission_area`#110031) dist=8.34m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q17]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=5.42m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=5.42m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40006` StartShape dist=6.32m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.49m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40000` StartShape dist=12.06m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=13.15m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=14.66m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=27.86m inside=False; missions=[]

### map01_lv005/110029 — Korlek Fjall (`npc_0005_kholec_g01_i001`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement))
- **Placement:** pos=(714.21, 130.05, 467.39), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_0005_kholec_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m3q19` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=6.53m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=1.52m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=4.12m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=6.53m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **MissionArea:** `ma_e2m3_18` (`int_mission_area`#110032) dist=9.74m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q18]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=6.03m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=6.03m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.49m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40006` StartShape dist=8.24m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=13.24m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=13.85m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=15.23m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=26.36m inside=False; missions=[]

### map01_lv005/110034 — Shawna (`npc_0005_shawna_g01_i001`)

- **Classification:** `ReconstructedAmbiguousOrSkipped` (dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement))
- **Placement:** pos=(714.74, 130.05, 468.57), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_0005_shawna_g01_i001`, `envTalkIds=[]`
- **Dialog:** `dlg_e2m3q19` role=`hideActors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **ReconstructedSkipped:** dialog=dlg_e2m3q19: in hideActors (no active-mission ReconstructedPopulation replacement)
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=7.21m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=2.58m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=4.64m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=7.21m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **MissionArea:** `ma_e2m3_18` (`int_mission_area`#110032) dist=9.07m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q18]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=7.21m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=7.21m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.49m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40006` StartShape dist=9.19m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=12.95m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=14.51m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=15.76m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=26.46m inside=False; missions=[]

### map01_lv005/110035 — Chaucer (`npc_0005_arknight_g01_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(724.42, 130.47, 439.88), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **Dialog:** `dlg_e2m3q7_1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q7_1]; callers=[]
- **ReconstructedActive:** mission=mission_mai_e2m3;dialog=dlg_e2m3q7_1;unique-unowned
- **MissionArea:** `ma_e2m3_08` (`int_mission_area`#110030) dist=0.77m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q8]
- **MissionArea:** `ma_e2m3_15` (`int_mission_area`#110009) dist=11.47m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q15]
- **MissionArea:** `ma_e2m3_24` (`int_mission_area`#110014) dist=14.18m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q24]
- **MissionArea:** `ma_e2m3_13` (`int_mission_area`#110008) dist=16.10m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q13]
- **MissionArea:** `ma_e2m3_06` (`int_mission_area`#110004) dist=16.18m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q6]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=4.76m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=4.76m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=7.87m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.95m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=8.64m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40006` StartShape dist=16.65m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40005` StartShape dist=25.45m inside=False; missions=[]
- **NearbyShape (<=30m):** script `140005` ActiveShape dist=27.42m inside=False; missions=[mission_sid_e2m5]
- **DuplicateSibling:** `110039` (`npc_0005_arknight_g01_i002`, name=`Chaucer`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_mission_e2m3.json`, reason=same-display-name)

### map01_lv005/110039 — Chaucer (`npc_0005_arknight_g01_i002`)

- **Classification:** `UnownedNoSignal` (defaultHide=true with no ShowEntity, tracking, public dialog, or ReconstructedPopulation demand)
- **Placement:** pos=(711.66, 130.05, 464.75), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_mission_e2m3.json`
- **MissionArea:** `ma_e2m3_16` (`int_mission_area`#110010) dist=7.08m inside=True; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q16]
- **MissionArea:** `ma_e2m3_20` (`int_mission_area`#110033) dist=3.12m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q20]
- **MissionArea:** `mission_area_machine_controller` (`int_mission_area_box`#80010) dist=3.58m inside=False; missions=[]; quests=[]
- **MissionArea:** `ma_e2m3_17` (`int_mission_area`#110031) dist=6.35m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q17]
- **MissionArea:** `ma_e2m3_19` (`int_mission_area`#110011) dist=7.08m inside=False; missions=[mission_mai_e2m3]; quests=[mission_mai_e2m3_q19]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `40000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40001` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40005` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40006` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `40007` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40004` StartShape dist=3.39m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40004` ActiveShape dist=3.39m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40006` StartShape dist=5.10m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40007` StartShape dist=7.49m inside=False; missions=[mission_mai_e2m3]
- **NearbyShape (<=30m):** script `40005` StartShape dist=12.68m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40000` StartShape dist=13.14m inside=False; missions=[]
- **NearbyShape (<=30m):** script `40001` StartShape dist=13.47m inside=False; missions=[]
- **NearbyShape (<=30m):** script `130002` ActiveShape dist=27.39m inside=False; missions=[]
- **DuplicateSibling:** `110035` (`npc_0005_arknight_g01_i001`, name=`Chaucer`, defaultHide=False, script=0, file=`map01_lv005_lv_data_sub_mission_e2m3.json`, reason=same-display-name)

### map01_lv005/120045 — Local Affairs Operator (`npc_0038_male_g01_i005`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m16_q#1,mission_blc_e1m18_q#1,mission_blc_e1m18_q#3,mission_blc_e1m20_q#1)
- **Placement:** pos=(426.85, 93.19, 356.55), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_005_Ursus`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m16` quest=`mission_blc_e1m16_q#1` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m18` quest=`mission_blc_e1m18_q#1` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m18` quest=`mission_blc_e1m18_q#3` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m20` quest=`mission_blc_e1m20_q#1` (scene=map01_lv005)
- **MissionArea:** `area_sid_e2m11_8` (`int_mission_area`#120067) dist=32.94m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `ma_act5_1_triggerDialogue` (`int_mission_area_box`#80015) dist=33.24m inside=False; missions=[]; quests=[]
- **MissionArea:** `mai_e2m2_q_2` (`int_mission_area_box`#100136) dist=36.69m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#2, mission_mai_e2m2_q#2_consumeItem]
- **MissionArea:** `ma_e2m2q1` (`int_mission_area_box`#100050) dist=39.06m inside=False; missions=[mission_mai_e2m2]; quests=[mission_mai_e2m2_q#1]
- **MissionArea:** `mai_e2m2_q_2newSid` (`int_mission_area_box`#100161) dist=46.46m inside=False; missions=[mai_e2m2]; quests=[mai_e2m2_q#2_sid]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20003` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `100022` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `100022` StartShape dist=0.10m inside=False; missions=[mission_mai_e2m2]
- **NearbyShape (<=30m):** script `30001` ActiveShape dist=13.38m inside=False; missions=[]
- **NearbyShape (<=30m):** script `50008` ActiveShape dist=13.73m inside=False; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50000` ActiveShape dist=18.94m inside=False; missions=[mission_sid_e2m1]
- **DuplicateSibling:** `120046` (`npc_0043_scout_g01_i008`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv005/120046 — Local Affairs Operator (`npc_0043_scout_g01_i008`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m15_q#1,mission_blc_e1m17_q#1,mission_blc_e1m17_q#3,mission_blc_e1m19_q#1)
- **Placement:** pos=(853.82, 82.62, 328.76), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv005_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_005_Endmin`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m15` quest=`mission_blc_e1m15_q#1` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m17` quest=`mission_blc_e1m17_q#1` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m17` quest=`mission_blc_e1m17_q#3` (scene=map01_lv005)
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m19` quest=`mission_blc_e1m19_q#1` (scene=map01_lv005)
- **MissionArea:** `BaseArea` (`int_mission_area`#120023) dist=8.24m inside=True; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `10000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `10000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m1]
- **NearbyShape (<=30m):** script `50011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `50013` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `140002` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `140004` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m5]
- **NearbyShape (<=30m):** script `50011` StartShape dist=6.76m inside=False; missions=[]
- **NearbyShape (<=30m):** script `140005` ActiveShape dist=16.27m inside=False; missions=[mission_sid_e2m5]
- **DuplicateSibling:** `120045` (`npc_0038_male_g01_i005`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv005_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv006/80035 — Local Affairs Operator (`npc_0038_male_g01_i006`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m22_q#1)
- **Placement:** pos=(445.01, 54.97, 410.13), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_006_Ursus_A`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m22` quest=`mission_blc_e1m22_q#1` (scene=map01_lv006)
- **MissionArea:** `area_sid_e2m11_12` (`int_mission_area`#80042) dist=36.56m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `e2m5_11` (`int_mission_area_box`#50017) dist=41.10m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#15]
- **MissionArea:** `e2m5_12` (`int_mission_area_box`#50018) dist=47.73m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#16]
- **MissionArea:** `e2m5_13` (`int_mission_area_box`#50019) dist=48.85m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#18]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90008` ActiveShape dist=11.06m inside=False; missions=[]
- **NearbyShape (<=30m):** script `120001` ActiveShape dist=13.61m inside=False; missions=[mission_mai_e2m9]
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i007`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80037` (`npc_0043_scout_g01_i009`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i010`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv006/80036 — Local Affairs Operator (`npc_0038_male_g01_i007`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m24_q#1)
- **Placement:** pos=(254.74, 63.33, 724.32), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_006_Ursus_B`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m24` quest=`mission_blc_e1m24_q#1` (scene=map01_lv006)
- **MissionArea:** `6` (`int_mission_area_box`#60011) dist=87.55m inside=False; missions=[mission_mai_e2m7, misson_mai_e2m6]; quests=[mission_mai_e2m7_q#b4c9c5, misson_mai_e2m6_q#8a20115, misson_mai_e2m6_q#8a2025]
- **DuplicateSibling:** `80035` (`npc_0038_male_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80037` (`npc_0043_scout_g01_i009`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i010`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv006/80037 — Local Affairs Operator (`npc_0043_scout_g01_i009`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m21_q#1)
- **Placement:** pos=(450.59, 56.23, 314.14), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_006_Endmin_A`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m21` quest=`mission_blc_e1m21_q#1` (scene=map01_lv006)
- **MissionArea:** `area_sid_e2m11_12` (`int_mission_area`#80042) dist=67.56m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90004` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90004` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90008` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `110000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `90007` ActiveShape dist=4.45m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20026` ActiveShape dist=12.06m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90008` StartShape dist=16.77m inside=False; missions=[]
- **NearbyShape (<=30m):** script `110000` StartShape dist=24.74m inside=False; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `90009` ActiveShape dist=27.60m inside=False; missions=[]
- **DuplicateSibling:** `80035` (`npc_0038_male_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i007`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80038` (`npc_0043_scout_g01_i010`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv006/80038 — Local Affairs Operator (`npc_0043_scout_g01_i010`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_blc_e1m23_q#1)
- **Placement:** pos=(621.68, 52.14, 483.25), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_env_01.json`
- **NpcTable:** `dialogSelector=slctr_npc_006_Endmin_B`, `envTalkIds=[]`
- **Catalog:** `Tracking.EntityId` mission=`mission_blc_e1m23` quest=`mission_blc_e1m23_q#1` (scene=map01_lv006)
- **MissionArea:** `e2m5_8` (`int_mission_area_box`#50014) dist=70.81m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#10]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=1.25m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90010` ActiveShape dist=9.98m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90000` ActiveShape dist=12.50m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90000` StartShape dist=26.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90012` ActiveShape dist=29.85m inside=False; missions=[]
- **DuplicateSibling:** `80035` (`npc_0038_male_g01_i006`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80036` (`npc_0038_male_g01_i007`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)
- **DuplicateSibling:** `80037` (`npc_0043_scout_g01_i009`, name=`Local Affairs Operator`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_env_01.json`, reason=same-display-name)

### map01_lv006/90015 — Norbert (`npc_0029_rubbishKing_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(678.79, 59.29, 379.86), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_side_e2m3.json`
- **NpcTable:** `dialogSelector=slctr_npc_rubbishKing`, `envTalkIds=[]`
- **Dialog:** `dlg_sid_e2m3q2` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e2m3]; quests=[mission_sid_e2m3_q#0]; callers=[]
- **Dialog:** `dlg_sid_e2m3q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m3]; quests=[mission_sid_e2m3_q#0]; callers=[]
- **Dialog:** `dlg_sid_e2m3q3` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_sid_e2m3q4` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e2m3]; quests=[mission_sid_e2m3_q#6]; callers=[]
- **Dialog:** `dlg_sid_e2m3q4` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m3]; quests=[mission_sid_e2m3_q#6]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m3` quest=`mission_sid_e2m3_q#0` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m3` quest=`mission_sid_e2m3_q#4` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m3` quest=`mission_sid_e2m3_q#6` (scene=map01_lv006)
- **MissionArea:** `area_phase1` (`int_mission_area`#90016) dist=28.41m inside=False; missions=[]; quests=[]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90003` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m3]
- **NearbyShape (<=30m):** script `90010` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90011` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90012` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90010` StartShape dist=9.79m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20026` ActiveShape dist=11.73m inside=False; missions=[]
- **NearbyShape (<=30m):** script `90012` StartShape dist=19.51m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20025` ActiveShape dist=23.92m inside=False; missions=[mission_mai_e2m5]

### map01_lv006/110003 — Jonas (`npc_2013_crazyWang_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_sid_e2m2_q#0_1,mission_sid_e2m2_q#0_2,mission_sid_e2m2_q#0_3,mission_sid_e2m2_q#0_4,mission_sid_e2m2_q#1_2,mission_sid_e2m2_q#1_3,mission_sid_e2m2_q#1_4,mission_sid_e2m2_q#2,mission_sid_e2m8_q#10_1,mission_sid_e2m8_q#10_2; PublicDialog=dlg_sid_e2m2q3)
- **Placement:** pos=(593.62, 47.91, 296.72), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_sid_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_crazyWang2`, `envTalkIds=[]`
- **Dialog:** `dlg_sid_e2m2q3` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e2m2]; quests=[mission_sid_e2m2_q#2]; callers=[]
- **Dialog:** `dlg_sid_e2m2q3` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m2]; quests=[mission_sid_e2m2_q#2]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#0_1` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#0_2` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#0_3` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#0_4` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#1_2` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#1_3` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#1_4` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#2` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m8` quest=`mission_sid_e2m8_q#10_1` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m8` quest=`mission_sid_e2m8_q#10_2` (scene=map01_lv006)
- **MissionArea:** `area_sid_e2m11_11` (`int_mission_area`#80041) dist=7.62m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `e2m5_5` (`int_mission_area_box`#50012) dist=14.82m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#07]
- **MissionArea:** `e2m5_4` (`int_mission_area`#50005) dist=41.47m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#06]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20025` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m5]
- **NearbyShape (<=30m):** script `20026` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `90007` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `110000` StartShape dist=12.98m inside=False; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `110000` ActiveShape dist=12.98m inside=False; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `90012` ActiveShape dist=20.05m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20026` StartShape dist=21.08m inside=False; missions=[]
- **DuplicateSibling:** `110004` (`npc_2013_crazyWang_i001`, name=`Jonas`, defaultHide=False, script=0, file=`map01_lv006_lv_data_sub_sid_e2m2.json`, reason=same-display-name)

### map01_lv006/110004 — Jonas (`npc_2013_crazyWang_i001`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(494.36, 39.10, 195.84), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_sid_e2m2.json`
- **NpcTable:** `dialogSelector=slctr_npc_crazyWang`, `envTalkIds=[]`
- **Dialog:** `dlg_sid_e2m2q2` role=`actors` dialog_scene_actors=True; missions=[mission_sid_e2m2]; quests=[mission_sid_e2m2_q#0, mission_sid_e2m2_q#0_1]; callers=[]
- **Dialog:** `dlg_sid_e2m2q2` role=`dialog_scene_actors` dialog_scene_actors=True; missions=[mission_sid_e2m2]; quests=[mission_sid_e2m2_q#0, mission_sid_e2m2_q#0_1]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_sid_e2m2` quest=`mission_sid_e2m2_q#0` (scene=map01_lv006)
- **MissionArea:** `area_sid_e2m11_11` (`int_mission_area`#80041) dist=146.22m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **NearbyShape (<=30m):** script `20000` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `110000` StartShape dist=0.00m inside=True; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `110000` ActiveShape dist=0.00m inside=True; missions=[mission_sid_e2m2]
- **NearbyShape (<=30m):** script `90007` ActiveShape dist=27.09m inside=False; missions=[]
- **DuplicateSibling:** `110003` (`npc_2013_crazyWang_i002`, name=`Jonas`, defaultHide=True, script=0, file=`map01_lv006_lv_data_sub_sid_e2m2.json`, reason=same-display-name)

### map01_lv006/120001 — Chen Qianyu (`npc_0012_chen_g01_i002`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m9_q#1b7afe,mission_mai_e2m9_q#473cbd)
- **Placement:** pos=(436.59, 61.03, 517.00), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_e2m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_0012_chen_g01_i002`, `envTalkIds=[]`
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#5 (constant-target); headers=[OnServerDialogExit#0]; missions=[mission_mai_e2m9]; quests=[]
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#15 (constant-target); headers=[OnServerDialogExit#10]; missions=[mission_mai_e2m9]; quests=[]
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#22 (constant-target); headers=[OnScriptActive#20]; missions=[mission_mai_e2m9]; quests=[]
- **Dialog:** `dlg_e2m5q17` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m9q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1b7afe, mission_mai_e2m9_q#473cbd]; callers=[]
- **Dialog:** `dlg_e2m9q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1c1c03, mission_mai_e2m9_q#d11590]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m9` quest=`mission_mai_e2m9_q#1b7afe` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m9` quest=`mission_mai_e2m9_q#473cbd` (scene=map01_lv006)
- **ReconstructedSkipped:** mission=mission_mai_e2m9;dialog=dlg_e2m9q1: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e2m9;dialog=dlg_e2m9q2: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `chenTalk` (`int_mission_area_box`#120012) dist=5.29m inside=True; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1b7afe]
- **MissionArea:** `mission_mai_e2m8_q001` (`int_mission_area_box`#100016) dist=15.65m inside=True; missions=[mission_mai_e2m8]; quests=[mission_mai_e2m8_q#001]
- **MissionArea:** `e2m5_15` (`int_mission_area_box`#50021) dist=10.43m inside=False; missions=[]; quests=[]
- **MissionArea:** `e2m5_14` (`int_mission_area_box`#50020) dist=18.69m inside=False; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#19, mission_mai_e2m5_q#1901]
- **MissionArea:** `mission_mai_e2m8_q11` (`int_mission_area_box`#100009) dist=19.64m inside=False; missions=[mission_mai_e2m8]; quests=[mission_mai_e2m8_q#11]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30012` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m5]
- **NearbyShape (<=30m):** script `120001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m9]
- **NearbyShape (<=30m):** script `120001` StartShape dist=0.62m inside=False; missions=[mission_mai_e2m9]

### map01_lv006/120002 — Perlica (`npc_0004_perlica_g01_i001`)

- **Classification:** `QuestTrackingOrPublicDialog` (Tracking=mission_mai_e2m9_q#1b7afe,mission_mai_e2m9_q#473cbd)
- **Placement:** pos=(460.93, 60.79, 510.53), `defaultHide=True`, `belongLevelScriptId=0`, `sourceFile=map01_lv006_lv_data_sub_e2m9.json`
- **NpcTable:** `dialogSelector=slctr_npc_0004_perlica_g01_i001`, `envTalkIds=[]`
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#6 (constant-target); headers=[OnServerDialogExit#0]; missions=[mission_mai_e2m9]; quests=[]
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#16 (constant-target); headers=[OnServerDialogExit#10]; missions=[mission_mai_e2m9]; quests=[]
- **Script:** `120001` (map01_lv006_lv_data_sub_e2m9.json) ScriptAction/HideEntity#23 (constant-target); headers=[OnScriptActive#20]; missions=[mission_mai_e2m9]; quests=[]
- **Dialog:** `dlg_e2m5q17_2` role=`actors` dialog_scene_actors=False; missions=[]; quests=[]; callers=[]
- **Dialog:** `dlg_e2m9q1` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1b7afe, mission_mai_e2m9_q#473cbd]; callers=[]
- **Dialog:** `dlg_e2m9q2` role=`hideActors` dialog_scene_actors=False; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1c1c03, mission_mai_e2m9_q#d11590]; callers=[]
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m9` quest=`mission_mai_e2m9_q#1b7afe` (scene=map01_lv006)
- **Catalog:** `Tracking.NpcId` mission=`mission_mai_e2m9` quest=`mission_mai_e2m9_q#473cbd` (scene=map01_lv006)
- **ReconstructedSkipped:** mission=mission_mai_e2m9;dialog=dlg_e2m9q1: excluded (template in OriginalPublicActorDemands)
- **ReconstructedSkipped:** mission=mission_mai_e2m9;dialog=dlg_e2m9q2: excluded (template in OriginalPublicActorDemands)
- **MissionArea:** `pelicaTalk` (`int_mission_area_box`#120011) dist=5.32m inside=True; missions=[mission_mai_e2m9]; quests=[mission_mai_e2m9_q#1c1c03]
- **MissionArea:** `mission_mai_e2m8_q001` (`int_mission_area_box`#100016) dist=9.59m inside=True; missions=[mission_mai_e2m8]; quests=[mission_mai_e2m8_q#001]
- **MissionArea:** `e2m5_14` (`int_mission_area_box`#50020) dist=13.14m inside=True; missions=[mission_mai_e2m5]; quests=[mission_mai_e2m5_q#19, mission_mai_e2m5_q#1901]
- **MissionArea:** `area_sid_e2m11_13` (`int_mission_area`#80043) dist=6.16m inside=False; missions=[mission_gpl_e2m1]; quests=[mission_gpl_e2m1_#0]
- **MissionArea:** `mission_mai_e2m8_q11` (`int_mission_area_box`#100009) dist=21.24m inside=False; missions=[mission_mai_e2m8]; quests=[mission_mai_e2m8_q#11]
- **NearbyShape (<=30m):** script `20000` ActiveShape dist=0.00m inside=True; missions=[]
- **NearbyShape (<=30m):** script `30012` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m5]
- **NearbyShape (<=30m):** script `120001` StartShape dist=0.00m inside=True; missions=[mission_mai_e2m9]
- **NearbyShape (<=30m):** script `120001` ActiveShape dist=0.00m inside=True; missions=[mission_mai_e2m9]
- **NearbyShape (<=30m):** script `20000` StartShape dist=17.15m inside=False; missions=[]
- **NearbyShape (<=30m):** script `20013` StartShape dist=28.53m inside=False; missions=[]

### 未在关卡表中配置/767 — Pavba (`npc_01fac_A`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(0.49, 0.26, 56.12), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_fc001_lv_data.json`

### 未在关卡表中配置/768 — Fiona (`npc_01fac_terminal`)

- **Classification:** `DefaultVisible` (defaultHide=false)
- **Placement:** pos=(30.42, -0.03, 53.98), `defaultHide=False`, `belongLevelScriptId=0`, `sourceFile=map01_fc001_lv_data.json`

## Unresolved Dynamic Actions & Issues

- map01_dg003/script=20008/node=1:HideEntity (unresolved-target)
- map01_dg003/script=20010/node=1:HideEntity (unresolved-target)
- map01_dg003/script=20011/node=1:HideEntity (unresolved-target)
- map01_dg003/script=20012/node=1:HideEntity (unresolved-target)
- map01_dg003/script=20013/node=1:HideEntity (unresolved-target)
- map01_dg003/script=20014/node=1:HideEntity (unresolved-target)
- map01_lv001/script=20002/node=2:HideEntityList (unresolved-dynamic-list:targetList)
- config/level_data/map01_dg005_lv_data.json/1: duplicate action ID 8; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_02.json/30003: duplicate action ID 2; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_mission_e1m2.json/20004: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_mission_e1m2.json/20006: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_mission_e1m2.json/20007: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_mission_e1m3.json/10011: duplicate action ID 54; runtime uses the last definition.
- config/level_data/map01_lv001_lv_data_sub_mission_e1m3.json/10011: duplicate action ID 38; runtime uses the last definition.
- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10011: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10012: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10014: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv003_lv_data.json/6: duplicate action ID 2; runtime uses the last definition.
- config/level_data/map01_lv003_lv_data.json/6: duplicate action ID 2; runtime uses the last definition.
- config/level_data/map01_lv003_lv_data.json/6: duplicate action ID 2; runtime uses the last definition.
- config/level_data/map01_lv005_lv_data_sub03.json/50000: duplicate action ID 71; runtime uses the last definition.
- config/level_data/map01_lv005_lv_data_sub03.json/50000: duplicate action ID 72; runtime uses the last definition.
- config/level_data/map01_lv005_lv_data_sub03.json/50008: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv006_lv_data_sub03.json/30001: duplicate action ID 53; runtime uses the last definition.
- config/level_data/map01_lv006_lv_data_sub03.json/30001: duplicate action ID 54; runtime uses the last definition.
- config/level_data/map01_lv006_lv_data_sub03.json/30001: duplicate action ID 59; runtime uses the last definition.
