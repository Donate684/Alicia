# Отчёт археологии контента Alicia (`content-audit`)

Фильтр: `kind=all`, `filter=(none)`.
Опциональные дампы: `extracted/luascripts=True`, `extracted/gamedata=True`.

> **Правила происхождения данных:** порядок ключей словаря и числовые суффиксы ID никогда не выдаются за доказанный граф переходов. Каждая связь помечена источником (`[catalog]`, `[level_data]`, `[acceptance-evidence]`, `[route-reconstruction]`, `[table]`, `[dialog-file]`, `[lua]`, `[gamedata]`). Элементы без входящих триггеров честно помечены `orphaned / no-incoming-trigger`.

## Общая сводка

| Категория | Всего | В основной ветке (`MainStoryChain`) | Побочное/ветки (`LinkedSideOrBranch`) | Сироты/вырезанное (`OrphanedOrCut`) |
|---|---:|---:|---:|---:|
| Эпизоды | 28 | 3 | 9 | 16 |
| Миссии | 164 | 17 | 55 | 92 |
| Сцены | 34 | 7 | 6 | 21 |
| Данжи | 31 | 0 | 31 | 0 |
| LevelScript | 250 | 68 | 174 | 8 |
| Диалоги | 378 | 63 | 48 | 267 |
| Таблица: Bloc | 2 | 0 | 2 | 0 |
| Таблица: Character | 9 | 0 | 2 | 7 |
| Таблица: Contract | 6 | 0 | 6 | 0 |
| Таблица: Enemy | 64 | 0 | 47 | 17 |
| Таблица: Equip | 144 | 0 | 98 | 46 |
| Таблица: FactoryBuilding | 33 | 0 | 33 | 0 |
| Таблица: FactoryTech | 32 | 0 | 32 | 0 |
| Таблица: Item | 356 | 0 | 303 | 53 |
| Таблица: Mail | 18 | 0 | 0 | 18 |
| Таблица: PRTS | 61 | 0 | 41 | 20 |
| Таблица: Radio | 511 | 0 | 108 | 403 |
| Таблица: Weapon | 31 | 0 | 26 | 5 |
| `DefaultHide` без Show/Reset/Dialog/Mission | 458 | 0 | 0 | 458 |

## Эпизоды и миссии (`OrphanedOrCut` и `LinkedSideOrBranch`)

- **episode_0** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_e0m1]
- **episode_1** (`OrphanedOrCut`, type=0, missions=6): orphaned / no-incoming-trigger — [mission_e1m5, mission_e1m6, mission_e1m7, mission_e1m8, mission_e1m9, mission_e1m10_July]
- **episode_2** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_e2m2]
- **episode_dgn_01004** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_dgn_e01004m1]
- **episode_dgn_01005** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_dgn_e01005m1]
- **episode_dgn_01006** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_dgn_e01006m1]
- **episode_dgn_01007** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_dgn_e01007m1]
- **episode_dgn_01008** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_dgn_e01008m1]
- **episode_dgn_01009** (`OrphanedOrCut`, type=5, missions=11): orphaned / no-incoming-trigger — [mission_dgn_e01009m1, mission_dgn_e01009m2, mission_dgn_e01009m3, mission_dgn_e01009m4, mission_dgn_e01009m5, mission_dgn_e01009m6, mission_dgn_e01009m7, mission_dgn_e01009m8]
- **episode_dgn_01010** (`OrphanedOrCut`, type=5, missions=9): orphaned / no-incoming-trigger — [mission_dgn_e01010m1, mission_dgn_e01010m2, mission_dgn_e01010m3, mission_dgn_e01010m4, mission_dgn_e01010m5, mission_dgn_e01010m6, mission_dgn_e01010m7, mission_dgn_e01010m8]
- **episode_dgn_01011** (`OrphanedOrCut`, type=5, missions=8): orphaned / no-incoming-trigger — [mission_dgn_e01011m1, mission_dgn_e01011m2, mission_dgn_e01011m3, mission_dgn_e01011m4, mission_dgn_e01011m5, mission_dgn_e01011m6, mission_dgn_e01011m7, mission_dgn_e01011m8]
- **episode_fac_1** (`OrphanedOrCut`, type=2, missions=2): orphaned / no-incoming-trigger — [mission_fac_e1m1, mission_fac_e1m2]
- **episode_side_005** (`OrphanedOrCut`, type=1, missions=5): orphaned / no-incoming-trigger — [mission_005_gameplay_repair, mission_005_gameplay_farm, mission_005_gameplay_rabit, mission_005_gameplay_scan, mission_005_gameplay_scanGuide]
- **episode_side_1** (`OrphanedOrCut`, type=2, missions=3): orphaned / no-incoming-trigger — [mission_side_e1m1, mission_side_e1m2, mission_side_e1m3]
- **episode_temp** (`OrphanedOrCut`, type=5, missions=1): orphaned / no-incoming-trigger — [mission_e1m4]
- **episode_tut** (`OrphanedOrCut`, type=0, missions=6): orphaned / no-incoming-trigger — [mission_etutm1, mission_etutm2, mission_etutm3, mission_etutm4, mission_etutm5, mission_etutm6]

### Непривязанные / вырезанные / альтернативные миссии

- **mai_e2m2** (mai_e2m2, ep=`none`, scene=`map01_lv005`): in=[orphaned / no-incoming-trigger]; quests=2
- **mission_005_gameplay_farm** (mission_005_gameplay_farm, ep=`episode_side_005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_005_gameplay_rabit** (mission_005_gameplay_rabit, ep=`episode_side_005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_005_gameplay_repair** (mission_005_gameplay_repair, ep=`episode_side_005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_005_gameplay_scan** (mission_005_gameplay_scan, ep=`episode_side_005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_005_gameplay_scanGuide** (mission_005_gameplay_scanGuide, ep=`episode_side_005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_blc_e1m100** (Area Stability Project, ep=`episode_blc_1`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=2
- **mission_dgn_e01004m1** (Bounce test, ep=`episode_dgn_01004`, scene=``): in=[orphaned / no-incoming-trigger]; quests=3
- **mission_dgn_e01005m1** (Pressure sensitive, ep=`episode_dgn_01005`, scene=``): in=[orphaned / no-incoming-trigger]; quests=3
- **mission_dgn_e01006m1** (External detonation, ep=`episode_dgn_01006`, scene=``): in=[orphaned / no-incoming-trigger]; quests=3
- **mission_dgn_e01007m1** (mission_dgn_e01007m1, ep=`episode_dgn_01007`, scene=``): in=[orphaned / no-incoming-trigger]; quests=1
- **mission_dgn_e01008m1** (mission_dgn_e01008m1, ep=`episode_dgn_01008`, scene=``): in=[orphaned / no-incoming-trigger]; quests=1
- **mission_dgn_e01009m1** (Explore Rift: Promotions D1, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_dgn_e01009m10** (Explore Rift: Crisis, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m11** (Explore Rift: Crisis, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m2** (Explore Rift: Promotions D2, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m3** (Explore Rift: Promotions D3, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m4** (Explore Rift: Promotions D4, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m5** (Explore Rift: Credits D1, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m6** (Explore Rift: Credits D2, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m7** (Explore Rift: Credits D3, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m8** (Explore Rift: Credits D4, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01009m9** (Explore Rift: Essence D1, ep=`episode_dgn_01009`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m1** (Explore Rift: Experience D1, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m2** (Explore Rift: Experience D2, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m3** (Explore Rift: Experience D3, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m4** (Explore Rift: Experience D4, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m5** (Explore Rift: Skill Up D1, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m6** (Explore Rift: Skill Up D2, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m7** (Explore Rift: Skill Up D3, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m8** (Explore Rift: Skill Up D4, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01010m9** (Explore Rift: Crisis, ep=`episode_dgn_01010`, scene=``): in=[orphaned / no-incoming-trigger]; quests=4
- **mission_dgn_e01011m1** (Explore Rift: Weapon Up D1, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_dgn_e01011m2** (Explore Rift: Weapon Up D2, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_dgn_e01011m3** (Explore Rift: Weapon Up D3, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_dgn_e01011m4** (Explore Rift: Weapon Up D4, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_dgn_e01011m5** (Explore Rift: Weapon Tune D1, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=5
- **mission_dgn_e01011m6** (Explore Rift: Weapon Tune D2, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=5
- **mission_dgn_e01011m7** (Explore Rift: Weapon Tune D3, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=5
- **mission_dgn_e01011m8** (Explore Rift: Weapon Tune D4, ep=`episode_dgn_01011`, scene=``): in=[orphaned / no-incoming-trigger]; quests=5
- **mission_e0m1** (mission_e0m1, ep=`episode_0`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_e1m10_July** (mission_e1m10_July, ep=`episode_1`, scene=``): in=[[catalog] PrevMissions:mission_e1m9]; quests=1
- **mission_e1m4** (mission_e1m4, ep=`episode_temp`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_e1m5** (mission_e1m5, ep=`episode_1`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_e1m6** (mission_e1m6, ep=`episode_1`, scene=``): in=[[catalog] PrevMissions:mission_e1m5]; quests=0
- **mission_e1m7** (mission_e1m7, ep=`episode_1`, scene=``): in=[[catalog] PrevMissions:mission_e1m6]; quests=0
- **mission_e1m8** (mission_e1m8, ep=`episode_1`, scene=``): in=[[catalog] PrevMissions:mission_e1m7]; quests=0
- **mission_e1m9** (mission_e1m9, ep=`episode_1`, scene=``): in=[[catalog] PrevMissions:mission_e1m8]; quests=0
- **mission_e2m2** (mission_e2m2, ep=`episode_2`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_e2m4** (mission_e2m4, ep=`none`, scene=`map01_lv005`): in=[orphaned / no-incoming-trigger]; quests=5
- **mission_etutm1** (mission_etutm1, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_etutm2** (mission_etutm2, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_etutm3** (mission_etutm3, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_etutm4** (mission_etutm4, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_etutm5** (mission_etutm5, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_etutm6** (mission_etutm6, ep=`episode_tut`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0
- **mission_fac_e1m1** (mission_fac_e1m1, ep=`episode_fac_1`, scene=``): in=[orphaned / no-incoming-trigger]; quests=58
- **mission_fac_e1m2** (mission_fac_e1m2, ep=`episode_fac_1`, scene=``): in=[orphaned / no-incoming-trigger]; quests=13
- **mission_fac_e2m101** (Transport Belt Basics, ep=`episode_fac_2`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=18
- **mission_fac_e2m2** (Basics of advanced mining, ep=`episode_fac_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_tut_e1m10]; quests=8
- **mission_fac_e2m201** (Basics of advanced mining, ep=`episode_fac_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_tut_e1m10]; quests=18
- **mission_fac_e2m202** (Basics of advanced mining, ep=`episode_fac_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_tut_e1m10]; quests=7
- **mission_fac_e2m2_1** (mission_fac_e2m2_1, ep=`none`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=14
- **mission_fac_e2m2_2** (mission_fac_e2m2_2, ep=`none`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_gpl_e1m1** (Area Stability Project initiated, ep=`episode_gpl_1`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=1
- **mission_gpl_e1m2** (Trading initiated, ep=`episode_gpl_1`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=2
- **mission_gpl_e2m1** (mission_gpl_e2m1, ep=`episode_gpl_2`, scene=``): in=[orphaned / no-incoming-trigger]; quests=1
- **mission_gpl_e2m2** (Crisis investigator, ep=`episode_gpl_2`, scene=`multiple`): in=[[catalog] PrevMissions:mission_gpl_e2m1; [catalog] RequiredByCondition:mission_gpl_e2m5]; quests=1
- **mission_mai_e2m6** (Waltzing in the Old Mines, ep=`episode_mai_2`, scene=`map01_lv006`): in=[[catalog] RequiredByCondition:mission_mai_e2m7; [catalog] WaitsOnCondition:mission_mai_e2m7]; quests=21
- **mission_mai_e2m7** (Pulsing through the Chasm, ep=`episode_mai_2`, scene=`map01_lv006`): in=[[catalog] RequiredByCondition:mission_mai_e2m6; [catalog] WaitsOnCondition:mission_mai_e2m6]; quests=18
- **mission_msc_e1m8** (mission_msc_e1m8, ep=`episode_msc_1`, scene=``): in=[orphaned / no-incoming-trigger]; quests=2
- **mission_sid_e1m2** (mission_sid_e1m2, ep=`none`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=7
- **mission_sid_e1m3** (mission_sid_e1m3, ep=`none`, scene=`map01_lv001`): in=[orphaned / no-incoming-trigger]; quests=6
- **mission_sid_e2m10** (Trust through cooperation, ep=`episode_sid_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_tut_e1m9]; quests=5
- **mission_sid_e2m4** (Field cultivation report, ep=`episode_sid_2`, scene=`map01_lv005`): in=[orphaned / no-incoming-trigger]; quests=3
- **mission_sid_e2m5** (Terrell of the meteorological station, ep=`episode_sid_2`, scene=`map01_lv005`): in=[[catalog] RequiredByCondition:mission_sid_e2m501; [catalog] WaitsOnCondition:mission_sid_e2m501]; quests=25
- **mission_sid_e2m501** (Treasure of a chip, ep=`episode_sid_2`, scene=`map01_lv005`): in=[[catalog] RequiredByCondition:mission_sid_e2m5; [catalog] WaitsOnCondition:mission_sid_e2m5]; quests=9
- **mission_sid_e2m6** (Treasure of a chip, ep=`episode_sid_2`, scene=`map01_lv005`): in=[orphaned / no-incoming-trigger]; quests=1
- **mission_sid_e2m9** (Hero's memento, ep=`episode_sid_2`, scene=`map01_lv006`): in=[orphaned / no-incoming-trigger]; quests=3
- **mission_side_e1m1** (mission_side_e1m1, ep=`episode_side_1`, scene=``): in=[orphaned / no-incoming-trigger]; quests=0

### Побочные и ветвящиеся миссии (`LinkedSideOrBranch`)

- **mission_blc_e1m1** (Aggeloi bounty, ep=`episode_blc_1`, scene=`map01_lv001`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m1]; quests=2
- **mission_blc_e1m10** (Ridding the occupants, ep=`episode_blc_1`, scene=`map01_lv002`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m10]; quests=2
- **mission_blc_e1m11** (Data gathering, ep=`episode_blc_1`, scene=`map01_lv003`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m11]; quests=1
- **mission_blc_e1m12** (Data finding, ep=`episode_blc_1`, scene=`map01_lv003`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m12]; quests=1
- **mission_blc_e1m13** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv003`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m13]; quests=1
- **mission_blc_e1m14** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv003`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m14]; quests=1
- **mission_blc_e1m15** (Aggeloi bounty, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m15]; quests=2
- **mission_blc_e1m16** (Landbreaker bounty, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m16]; quests=2
- **mission_blc_e1m17** (Key data, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m17]; quests=3
- **mission_blc_e1m18** (Forced data retrieval, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m18]; quests=3
- **mission_blc_e1m19** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m19]; quests=2
- **mission_blc_e1m2** (Landbreaker bounty, ep=`episode_blc_1`, scene=`map01_lv001`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m2]; quests=2
- **mission_blc_e1m20** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv005`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m20]; quests=2
- **mission_blc_e1m21** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv006`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m21]; quests=2
- **mission_blc_e1m22** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv006`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m22]; quests=2
- **mission_blc_e1m23** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv006`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m23]; quests=2
- **mission_blc_e1m24** (Handling hostiles, ep=`episode_blc_1`, scene=`map01_lv006`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m24]; quests=2
- **mission_blc_e1m3** (Construction sentinel, ep=`episode_blc_1`, scene=`map01_lv001`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m3]; quests=2
- **mission_blc_e1m4** (Safe testing, ep=`episode_blc_1`, scene=`map01_lv001`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m4]; quests=2
- **mission_blc_e1m5** (Data organization, ep=`episode_blc_1`, scene=`map01_lv001`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m5]; quests=3
- **mission_blc_e1m6** (Landbreaker bounty, ep=`episode_blc_1`, scene=`map01_lv002`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m6]; quests=2
- **mission_blc_e1m7** (Aggeloi bounty, ep=`episode_blc_1`, scene=`map01_lv002`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m7]; quests=2
- **mission_blc_e1m8** (Preventive attack, ep=`episode_blc_1`, scene=`map01_lv002`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m8]; quests=2
- **mission_blc_e1m9** (Ridding the occupants, ep=`episode_blc_1`, scene=`map01_lv002`): in=[[table] Bloc.blocMissionTable:mission_blc_e1m9]; quests=2
- **mission_fac_e2m1** (Transport Belt Basics, ep=`episode_fac_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_fac_e2m3; [catalog] RequiredByCondition:mission_tut_e1m10; [catalog] WaitsOnCondition:mission_fac_e2m3; [level_data] ScriptReference:map01_lv001/60000]; quests=10
- **mission_fac_e2m3** (Basics of field mobility tech, ep=`episode_fac_2`, scene=`map01_lv001`): in=[[catalog] RequiredByCondition:mission_fac_e2m1; [catalog] RequiredByCondition:mission_msc_e1m7; [catalog] WaitsOnCondition:mission_fac_e2m1; [level_data] ScriptReference:map01_lv001/60000]; quests=10
- **mission_gpl_e1m3** (Rift, ep=`episode_gpl_1`, scene=`map01_lv001`): in=[[acceptance-evidence] CheckQuestState:mission_mai_e1m10_q#30; [catalog] RequiredByCondition:mission_mai_e1m10]; quests=1
- **mission_gpl_e1m4** (mission_gpl_e1m4, ep=`episode_gpl_1`, scene=``): in=[[catalog] PrevMissions:mission_gpl_e1m3]; quests=1
- **mission_gpl_e1m5** (mission_gpl_e1m5, ep=`episode_gpl_1`, scene=``): in=[[catalog] PrevMissions:mission_gpl_e1m4]; quests=1
- **mission_gpl_e2m3** (Conquest of nature, ep=`episode_gpl_2`, scene=`multiple`): in=[[acceptance-evidence] CheckMissionState:mission_gpl_e2m1; [catalog] RequiredByCondition:mission_gpl_e2m5]; quests=1
- **mission_gpl_e2m4** (Total exchange, ep=`episode_gpl_2`, scene=`multiple`): in=[[acceptance-evidence] CheckMissionState:mission_gpl_e2m1; [catalog] RequiredByCondition:mission_gpl_e2m5]; quests=1
- **mission_gpl_e2m5** (mission_gpl_e2m5, ep=`episode_gpl_2`, scene=``): in=[[catalog] WaitsOnCondition:mission_gpl_e2m2; [catalog] WaitsOnCondition:mission_gpl_e2m3; [catalog] WaitsOnCondition:mission_gpl_e2m4]; quests=1
- **mission_mai_e2m8** (Face the Gorge, ep=`episode_mai_2`, scene=`map01_lv006`): in=[[catalog] PrevMissions:mission_mai_e2m7; [catalog] RequiredByCondition:mission_msc_e1m9; [catalog] RequiredByCondition:mission_tut_e1m11; [level_data] ScriptReference:map01_lv006/100001]; quests=19
- **mission_msc_e1m1** (mission_msc_e1m1, ep=`episode_msc_1`, scene=`map01_lv001`): in=[[catalog] WaitsOnCondition:mission_mai_e2m1; [catalog] WaitsOnCondition:mission_mai_e1m5]; quests=13
- **mission_msc_e1m2** (mission_msc_e1m2, ep=`episode_msc_1`, scene=`map01_lv002`): in=[[catalog] WaitsOnCondition:mission_mai_e1m9]; quests=9
- **mission_msc_e1m3** (mission_msc_e1m3, ep=`episode_msc_1`, scene=`map01_lv003`): in=[[catalog] WaitsOnCondition:mission_mai_e2m5]; quests=14
- **mission_msc_e1m4** (mission_msc_e1m4, ep=`episode_msc_1`, scene=`map01_lv005`): in=[[catalog] WaitsOnCondition:mission_mai_e2m5]; quests=6
- **mission_msc_e1m5** (mission_msc_e1m5, ep=`episode_msc_1`, scene=`map01_lv006`): in=[[catalog] WaitsOnCondition:mission_mai_e2m9]; quests=4
- **mission_msc_e1m6** (mission_msc_e1m6, ep=`episode_msc_1`, scene=`map01_lv001`): in=[[catalog] WaitsOnCondition:mission_mai_e2m5]; quests=11
- **mission_msc_e1m7** (mission_msc_e1m7, ep=`episode_msc_1`, scene=`map01_lv001`): in=[[catalog] WaitsOnCondition:mission_mai_e2m5; [catalog] WaitsOnCondition:mission_fac_e2m3]; quests=9
- **mission_msc_e1m9** (mission_msc_e1m9, ep=`episode_msc_1`, scene=`map01_lv001`): in=[[catalog] WaitsOnCondition:mission_mai_e2m9; [catalog] WaitsOnCondition:mission_mai_e0m1; [catalog] WaitsOnCondition:mission_mai_e1m3; [catalog] WaitsOnCondition:mission_mai_e1m5]; quests=19
- **mission_msc_e2m1** (mission_msc_e2m1, ep=`episode_msc_2`, scene=``): in=[[catalog] WaitsOnCondition:mission_mai_e1m3]; quests=2
- **mission_sid_e1m1** (Duty bound, ep=`episode_sid_1`, scene=`map01_lv001`): in=[[level_data] ScriptReference:map01_lv001/5]; quests=13
- **mission_sid_e1m4** (The rogue trader, ep=`episode_sid_1`, scene=``): in=[[level_data] ScriptReference:map01_lv002/10013]; quests=10
- **mission_sid_e1m9** (Warehouse reboot, ep=`episode_sid_1`, scene=`map01_lv001`): in=[[level_data] ScriptReference:map01_lv001/30003; [level_data] ScriptReference:map01_lv001/30015; [level_data] ScriptReference:map01_lv001/70008]; quests=21
- **mission_sid_e2m1** (Prevention is better than cure, ep=`episode_sid_2`, scene=`map01_lv005`): in=[[level_data] ScriptReference:map01_lv005/20000; [level_data] ScriptReference:map01_lv005/20003; [level_data] ScriptReference:map01_lv005/50000; [level_data] ScriptReference:map01_lv005/50008]; quests=12
- **mission_sid_e2m2** (Inedible wild fungus, ep=`episode_sid_2`, scene=`map01_lv006`): in=[[level_data] ScriptReference:map01_lv006/110000]; quests=13
- **mission_sid_e2m202** (One in the box, ep=`episode_sid_2`, scene=`map01_lv005`): in=[[level_data] ScriptReference:map01_lv005/100013; [level_data] ScriptReference:map01_lv005/100014; [level_data] ScriptReference:map01_lv005/100015; [level_data] ScriptReference:map01_lv005/100016]; quests=10
- **mission_sid_e2m3** (Recovery expert of the ruins, ep=`episode_sid_2`, scene=`map01_lv006`): in=[[level_data] ScriptReference:map01_lv006/90003]; quests=26
- **mission_sid_e2m7** (Things about reading, ep=`episode_sid_2`, scene=``): in=[[level_data] ScriptReference:map01_lv001/80000]; quests=2
- **mission_sid_e2m8** (Recovering lost chips, ep=`episode_sid_2`, scene=`map01_lv003`): in=[[level_data] ScriptReference:map01_lv003/30000]; quests=11
- **mission_tut_e1m10** (mission_tut_e1m10, ep=`episode_tut_1`, scene=``): in=[[catalog] WaitsOnCondition:mission_fac_e2m1; [catalog] WaitsOnCondition:mission_fac_e2m2; [catalog] WaitsOnCondition:mission_fac_e2m201; [catalog] WaitsOnCondition:mission_fac_e2m202]; quests=1
- **mission_tut_e1m11** (mission_tut_e1m11, ep=`episode_tut_1`, scene=``): in=[[catalog] WaitsOnCondition:mission_mai_e2m8]; quests=1
- **mission_tut_e1m13** (mission_tut_e1m13, ep=`episode_tut_1`, scene=``): in=[[catalog] WaitsOnCondition:mission_mai_e1m9]; quests=4
- **mission_tut_e1m8** (mission_tut_e1m8, ep=`episode_tut_1`, scene=``): in=[[catalog] WaitsOnCondition:mission_mai_e1m8]; quests=1

## Сцены и данжи

| Сцена | Название | level_data | Достижимость | Скрипты / NPC / Враги / Интерактивы | Входы (`EntryPaths`) |
|---|---|---:|---|---|---|
| `MovementDev` | TEST scene for movement | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_BingganTest_lv000_BGlv00` | TEST scene for art | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_LevelTest_Luli` | TEST scene for art | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_arcade01` | TEST scene for beating levels | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_enemytest01` | TEST scene for monsters | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_guiderecord` | GUIDE: For recording combat tutorials | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_guidetest` | GUIDE: For recording action/combat tutorials | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_prototype_yukikaze` | Mine Pit | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_prototyping_only` | Circular Area | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `ld_tasktest01` | TEST scene for missions | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `map01_dg001` | East Passage | да | `MainStoryChain` | 7 / 4 / 7 / 27 | [catalog] MissionScene:mission_mai_e1m1 MainStoryChain |
| `map01_dg002` | Seraph Scene | да | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `map01_dg003` | ??? | да | `MainStoryChain` | 28 / 6 / 17 / 95 | [catalog] starter-scene:mission_mai_e0m1 WorldSaveState.CreateNewStarter; [catalog] MissionScene:mission_mai_e0m1 MainStoryChain |
| `map01_dg004` | Unstable Rift | да | `LinkedSideOrBranch` | 3 / 0 / 0 / 33 | [table] DungeonEntry:dung01_puzzle02 mark=map01_lv003/1528 (361.5,102.7,394.1) |
| `map01_dg005` | Unstable Rift | да | `LinkedSideOrBranch` | 3 / 0 / 0 / 38 | [table] DungeonEntry:dung01_puzzle01 mark=map01_lv001/30006 (351.3,127.6,515.5) |
| `map01_dg006` | Unstable Rift | да | `LinkedSideOrBranch` | 5 / 0 / 0 / 21 | [table] DungeonEntry:dung01_puzzle03 mark=map01_lv005/50534 (1585.8,95.3,427.6) |
| `map01_dg007` | map01_dg007 | да | `OrphanedOrCut` | 1 / 0 / 0 / 32 | orphaned / no-incoming-trigger |
| `map01_dg008` | map01_dg008 | да | `OrphanedOrCut` | 2 / 0 / 0 / 57 | orphaned / no-incoming-trigger |
| `map01_dg009` | Unstable Rift | да | `LinkedSideOrBranch` | 12 / 0 / 152 / 23 | [table] DungeonEntry:dung01_challenge01 mark=map01_lv003/1527 (447.9,138.0,308.7); [table] DungeonEntry:dung01_challenge02 mark=map01_lv005/50629 (1715.9,116.5,529.4); [table] DungeonEntry:dung01_charbreak01 mark=map01_lv002/1147 (311.3,33.3,143.0); [table] DungeonEntry:dung01_charbreak02 mark=map01_lv002/1147 (311.3,33.3,143.0) |
| `map01_dg010` | Unstable Rift | да | `LinkedSideOrBranch` | 12 / 0 / 125 / 25 | [table] DungeonEntry:dung01_challenge03 mark=map01_lv006/30529 (411.5,61.3,617.1); [table] DungeonEntry:dung01_exp01 mark=map01_lv001/30007 (381.1,107.1,298.1); [table] DungeonEntry:dung01_exp02 mark=map01_lv001/30007 (381.1,107.1,298.1); [table] DungeonEntry:dung01_exp03 mark=map01_lv001/30007 (381.1,107.1,298.1) |
| `map01_dg011` | Unstable Rift | да | `LinkedSideOrBranch` | 10 / 0 / 168 / 20 | [table] DungeonEntry:dung01_wpbreak01 mark=map01_lv001/30333 (295.3,99.9,215.9); [table] DungeonEntry:dung01_wpbreak02 mark=map01_lv001/30333 (295.3,99.9,215.9); [table] DungeonEntry:dung01_wpbreak03 mark=map01_lv001/30333 (295.3,99.9,215.9); [table] DungeonEntry:dung01_wpbreak04 mark=map01_lv006/21249 (377.5,54.0,356.2) |
| `map01_dg012` | map01_dg012 | да | `OrphanedOrCut` | 1 / 0 / 14 / 20 | orphaned / no-incoming-trigger |
| `map01_dg013` | map01_dg013 | да | `OrphanedOrCut` | 1 / 0 / 16 / 21 | orphaned / no-incoming-trigger |
| `map01_lv000` | Overall Map | да | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `map01_lv001` | Hub Base | да | `MainStoryChain` | 51 / 68 / 132 / 579 | [level_data] int_teleport_zone:未在关卡表中配置/2 at (7.4,3.4,81.3) -> targetLogic=688; [level_data] int_teleport_zone:map01_lv002/456 at (426.3,31.2,3.7) -> targetLogic=70764; [level_data] int_teleport_zone:map01_lv003/684 at (221.1,138.7,299.4) -> targetLogic=70577; [route-reconstruction] TravelStage:mission_mai_e1m8_q#b56dc3 map01_lv002 -> map01_lv001 |
| `map01_lv002` | Valley Pass | да | `MainStoryChain` | 27 / 34 / 53 / 327 | [level_data] int_teleport_zone:map01_lv001/70576 at (156.7,118.9,404.2) -> targetLogic=457; [catalog] MissionScene:mission_blc_e1m10 LinkedSideOrBranch; [catalog] MissionScene:mission_blc_e1m6 LinkedSideOrBranch; [catalog] MissionScene:mission_blc_e1m7 LinkedSideOrBranch |
| `map01_lv003` | Quarry | да | `MainStoryChain` | 11 / 3 / 56 / 286 | [level_data] int_teleport_zone:map01_lv001/70579 at (775.9,100.3,209.7) -> targetLogic=685; [level_data] int_teleport_zone:map01_lv005/50499 at (376.4,98.7,287.0) -> targetLogic=1554; [catalog] MissionScene:mission_blc_e1m11 LinkedSideOrBranch; [catalog] MissionScene:mission_blc_e1m12 LinkedSideOrBranch |
| `map01_lv005` | Originium Research Park | да | `MainStoryChain` | 49 / 28 / 101 / 579 | [level_data] int_teleport_zone:map01_lv003/1555 at (509.2,138.9,329.4) -> targetLogic=50498; [level_data] int_teleport_zone:map01_lv006/21164 at (684.9,68.9,116.6) -> targetLogic=50478; [catalog] MissionScene:mai_e2m2 OrphanedOrCut; [catalog] MissionScene:mission_blc_e1m15 LinkedSideOrBranch |
| `map01_lv006` | Blight Zone | да | `MainStoryChain` | 27 / 9 / 97 / 804 | [level_data] int_teleport_zone:map01_lv005/50476 at (693.9,54.3,602.2) -> targetLogic=21201; [catalog] MissionScene:mission_blc_e1m21 LinkedSideOrBranch; [catalog] MissionScene:mission_blc_e1m22 LinkedSideOrBranch; [catalog] MissionScene:mission_blc_e1m23 LinkedSideOrBranch |
| `map01_lv007` | LV007 | да | `OrphanedOrCut` | 0 / 0 / 1 / 63 | orphaned / no-incoming-trigger |
| `testbed_interactive` | TEST scene for interactives | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `testbed_npc` | TEST scene for NPC | нет | `OrphanedOrCut` | 0 / 0 / 0 / 0 | orphaned / no-incoming-trigger |
| `tut01_lv001` | tut01_lv001 | да | `OrphanedOrCut` | 0 / 0 / 0 / 35 | orphaned / no-incoming-trigger |
| `未在关卡表中配置` | 未在关卡表中配置 | да | `OrphanedOrCut` | 0 / 2 / 0 / 5 | orphaned / no-incoming-trigger |

### Данжи (`DungeonTable`)

- **dung01_challenge01** (Rift: Crisis No.2, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1527 id=dgpoint_lv003_4 pos=(447.9,138.0,308.7); [table] CompleteMission:mission_mai_e2m8
- **dung01_challenge02** (Rift: Crisis No.1, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv005/50629 id=dgpoint_lv005_4 pos=(1715.9,116.5,529.4); [table] CompleteMission:mission_mai_e2m8
- **dung01_challenge03** (Rift: Crisis No.3, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/30529 id=dgpoint_lv006_6 pos=(411.5,61.3,617.1); [table] CompleteMission:mission_mai_e2m8
- **dung01_charbreak01** (Rift: Promotions D1, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv002/1147 id=dgpoint_lv002_1 pos=(311.3,33.3,143.0)
- **dung01_charbreak02** (Rift: Promotions D2, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv002/1147 id=dgpoint_lv002_1 pos=(311.3,33.3,143.0); [table] PassDungeon:dung01_charbreak01
- **dung01_charbreak03** (Rift: Promotions D3, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv002/1147 id=dgpoint_lv002_1 pos=(311.3,33.3,143.0); [table] PassDungeon:dung01_charbreak02
- **dung01_charbreak04** (Rift: Promotions D4, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/21250 id=dgpoint_lv006_2 pos=(530.4,48.5,293.9); [table] PassDungeon:dung01_charbreak03
- **dung01_embedding** (Rift: Essence D1, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/30528 id=dgpoint_lv006_1 pos=(635.2,52.8,478.6)
- **dung01_exp01** (Rift: Experience D1, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30007 id=dgpoint_lv001_1 pos=(381.1,107.1,298.1)
- **dung01_exp02** (Rift: Experience D2, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30007 id=dgpoint_lv001_1 pos=(381.1,107.1,298.1); [table] PassDungeon:dung01_exp01
- **dung01_exp03** (Rift: Experience D3, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30007 id=dgpoint_lv001_1 pos=(381.1,107.1,298.1); [table] PassDungeon:dung01_exp02
- **dung01_exp04** (Rift: Experience D4, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv005/50487 id=dgpoint_lv005_1 pos=(1781.7,81.8,469.0); [table] PassDungeon:dung01_exp03
- **dung01_gold01** (Rift: Credits D1, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1526 id=dgpoint_lv003_1 pos=(350.4,117.6,257.1)
- **dung01_gold02** (Rift: Credits D2, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1526 id=dgpoint_lv003_1 pos=(350.4,117.6,257.1); [table] PassDungeon:dung01_gold01
- **dung01_gold03** (Rift: Credits D3, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1526 id=dgpoint_lv003_1 pos=(350.4,117.6,257.1); [table] PassDungeon:dung01_gold02
- **dung01_gold04** (Rift: Credits D4, scene=`map01_dg009`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/30532 id=dgpoint_lv006_4 pos=(678.7,59.6,718.5); [table] PassDungeon:dung01_gold03
- **dung01_puzzle01** (Rift: Unstable No.1, scene=`map01_dg005`, type=`challenge`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30006 id=dgpoint_lv001_4 pos=(351.3,127.6,515.5)
- **dung01_puzzle02** (Rift: Unstable No.2, scene=`map01_dg004`, type=`challenge`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1528 id=dgpoint_lv003_3 pos=(361.5,102.7,394.1)
- **dung01_puzzle03** (Rift: Unstable No.3, scene=`map01_dg006`, type=`challenge`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv005/50534 id=dgpoint_lv005_3 pos=(1585.8,95.3,427.6)
- **dung01_skill01** (Rift: Skill Up D1, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1522 id=dgpoint_lv003_2 pos=(252.0,134.1,404.8)
- **dung01_skill02** (Rift: Skill Up D2, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1522 id=dgpoint_lv003_2 pos=(252.0,134.1,404.8); [table] PassDungeon:dung01_skill01
- **dung01_skill03** (Rift: Skill Up D3, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv003/1522 id=dgpoint_lv003_2 pos=(252.0,134.1,404.8); [table] PassDungeon:dung01_skill02
- **dung01_skill04** (Rift: Skill Up D4, scene=`map01_dg010`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/30530 id=dgpoint_lv006_5 pos=(411.5,61.3,617.1); [table] PassDungeon:dung01_skill03
- **dung01_wpbreak01** (Rift: Weapon Tune D1, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30333 id=dgpoint_lv001_3 pos=(295.3,99.9,215.9)
- **dung01_wpbreak02** (Rift: Weapon Tune D2, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30333 id=dgpoint_lv001_3 pos=(295.3,99.9,215.9); [table] PassDungeon:dung01_wpbreak01
- **dung01_wpbreak03** (Rift: Weapon Tune D3, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30333 id=dgpoint_lv001_3 pos=(295.3,99.9,215.9); [table] PassDungeon:dung01_wpbreak02
- **dung01_wpbreak04** (Rift: Weapon Tune D4, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv006/21249 id=dgpoint_lv006_3 pos=(377.5,54.0,356.2); [table] PassDungeon:dung01_wpbreak03
- **dung01_wpexp01** (Rift: Weapon Up D1, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30203 id=dgpoint_lv001_2 pos=(211.9,115.6,314.8)
- **dung01_wpexp02** (Rift: Weapon Up D2, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30203 id=dgpoint_lv001_2 pos=(211.9,115.6,314.8); [table] PassDungeon:dung01_wpexp01
- **dung01_wpexp03** (Rift: Weapon Up D3, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv001/30203 id=dgpoint_lv001_2 pos=(211.9,115.6,314.8); [table] PassDungeon:dung01_wpexp02
- **dung01_wpexp04** (Rift: Weapon Up D4, scene=`map01_dg011`, type=`resource`, `LinkedSideOrBranch`): [table] MapMarkInsTable:map01_lv005/50488 id=dgpoint_lv005_2 pos=(1581.7,87.4,564.7); [table] PassDungeon:dung01_wpexp03

## LevelScript вне основной цепи и `DefaultHide`-сироты

Скриптов вне `MainStoryChain`: 182 (из 250 в выборке). Показаны первые 100 с триггерами и поддержкой сервера:

- **`map01_dg001/6`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnAnyEntityDie, OnScriptStart]; shapes=[StartShape(563.6,108.9,209.6 r=15.0), ActiveShape(563.6,108.9,209.6 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=1, boundary=0, notDispatched=0, unsupported=1]
- **`map01_dg001/8`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart]; shapes=[StartShape(692.4,103.1,205.5 r=15.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=0, unsupported=1]
- **`map01_dg001/10000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=10010), OnLeaderEnterTrigger(target=10018), OnLeaderEnterTrigger(target=10020), OnLeaderEnterTrigger(target=10021), OnPropertyChanged(scriptProp=barrierwall_open)]; shapes=[]; show=6; dlg=[]; radio=[radio_e1m1q7,radio_e1m1q8]; server=[impl=6, partial=4, boundary=0, notDispatched=4, unsupported=3]
- **`map01_dg001/10004`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie]; shapes=[StartShape(657.4,104.4,204.7 r=50.0)]; show=0; dlg=[]; radio=[radio_e1m1q5]; server=[impl=4, partial=3, boundary=0, notDispatched=0, unsupported=2]
- **`map01_dg003/2`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=4), OnLeaderLeaveTrigger(target=4), OnLeaderLeaveTrigger(target=5), OnLeaderEnterTrigger(target=11), OnLeaderEnterTrigger(target=18), OnLeaderEnterTrigger(target=17), OnLeaderEnterTrigger(target=19), OnLeaderEnterTrigger(target=25), OnLeaderEnterTrigger(target=29)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=26, partial=46, boundary=0, notDispatched=9, unsupported=87]
- **`map01_dg003/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=1, boundary=0, notDispatched=0, unsupported=0]
- **`map01_dg003/5`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderLeaveTrigger(target=4), OnLeaderEnterTrigger(target=4), OnLeaderLeaveTrigger(target=5), OnScriptEnd, OnScriptStart, OnGuideGroupComplete, OnCustomEvent(eventKey=BeginTL), OnCustomEvent(eventKey=BeginGuide)]; shapes=[]; show=0; dlg=[]; radio=[radio_e0m1_01]; server=[impl=19, partial=17, boundary=1, notDispatched=3, unsupported=25]
- **`map01_dg003/6`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptEnd, OnScriptStart]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=7, partial=3, boundary=0, notDispatched=0, unsupported=7]
- **`map01_dg003/7`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=11), OnLeaderEnterTrigger(target=17), OnLeaderEnterTrigger(target=18), OnLeaderEnterTrigger(target=19), OnLeaderEnterTrigger(target=25), OnLeaderEnterTrigger(target=29), OnLeaderEnterTrigger(target=104)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=12, partial=20, boundary=0, notDispatched=7, unsupported=43]
- **`map01_dg003/8`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=2, boundary=0, notDispatched=0, unsupported=11]
- **`map01_dg003/13`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd, OnLeaderEnterTrigger(target=102), OnLeaderEnterTrigger(target=159)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=2, boundary=0, notDispatched=2, unsupported=25]
- **`map01_dg003/15`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=11), OnScriptStart, OnScriptEnd]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=8, boundary=0, notDispatched=1, unsupported=22]
- **`map01_dg003/17`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=18), OnScriptStart, OnScriptEnd, OnLeaderEnterTrigger(target=17), OnLeaderEnterTrigger(target=156)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=7, boundary=0, notDispatched=3, unsupported=13]
- **`map01_dg003/18`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=25), OnLeaderEnterTrigger(target=188), OnScriptStart, OnScriptEnd]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=2, boundary=0, notDispatched=2, unsupported=2]
- **`map01_dg003/21`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=125), OnLeaderEnterTrigger(target=196), OnCustomEvent(eventKey=CameraShake), OnCustomEvent(eventKey=CameraWait)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=4, boundary=0, notDispatched=2, unsupported=18]
- **`map01_dg003/22`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd, OnAnyEntityChangeMode, OnEntityCastSkill, OnAnyEnemyPoiseZero, OnGuideGroupComplete]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=10, partial=8, boundary=0, notDispatched=3, unsupported=19]
- **`map01_dg003/20000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd]; shapes=[StartShape(655.3,22.4,544.1 r=15.0), ActiveShape(655.3,22.4,544.1 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=2, boundary=0, notDispatched=0, unsupported=1]
- **`map01_dg003/20001`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd]; shapes=[StartShape(636.5,23.6,560.9 r=15.0), ActiveShape(636.5,23.6,560.9 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=0, boundary=0, notDispatched=0, unsupported=1]
- **`map01_dg003/20002`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptEnd]; shapes=[StartShape(655.3,22.4,544.1 r=8.0), ActiveShape(655.3,22.4,544.1 r=83.0)]; show=0; dlg=[]; radio=[]; server=[impl=6, partial=2, boundary=0, notDispatched=0, unsupported=9]
- **`map01_dg003/20006`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnLeaderEnterTrigger(target=20012)]; shapes=[]; show=1; dlg=[]; radio=[]; server=[impl=10, partial=4, boundary=4, notDispatched=1, unsupported=13]
- **`map01_dg003/20008`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(569.5,20.4,583.3 r=30.0), ActiveShape(569.5,20.4,583.3 r=105.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg003/20010`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(523.9,22.1,590.2 r=13.0), ActiveShape(523.9,22.1,590.2 r=88.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg003/20011`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(486.9,31.1,596.8 r=20.0), ActiveShape(486.9,31.1,596.8 r=95.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg003/20012`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(462.9,31.0,623.1 r=13.0), ActiveShape(462.9,31.0,623.1 r=88.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg003/20013`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(432.3,30.6,671.4 r=15.0), ActiveShape(432.3,30.6,671.4 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg003/20014`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnNpcPatrolCheckpointReach, OnScriptStart]; shapes=[StartShape(475.4,35.6,729.3 r=30.0), ActiveShape(475.4,35.6,729.3 r=105.0)]; show=0; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg004/1`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=31 prop=is_on), OnCustomEvent(eventKey=LMove), OnCustomEvent(eventKey=RMove), OnPropertyChanged(entity=30 prop=is_on), OnCustomEvent(eventKey=LReset), OnPropertyChanged(entity=101 prop=is_on), OnLeaderEnterTrigger(target=109), OnLeaderEnterTrigger(target=110), OnLeaderEnterTrigger(target=111), OnLeaderEnterTrigger(target=116), OnLeaderLeaveTrigger(target=110), OnLeaderLeaveTrigger(target=116)]; shapes=[ActiveShape(-21.9,0.3,10.0 r=75.0), ActiveShape(-4.0,7.9,0.0 r=75.0), ActiveShape(-14.2,3.7,2.5 r=75.0), ActiveShape(-0.9,8.0,4.4 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=27, partial=27, boundary=0, notDispatched=6, unsupported=30]
- **`map01_dg004/2`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=60 prop=is_on), OnCustomEvent(eventKey=LMove), OnScriptStart, OnCustomEvent(eventKey=LWait), OnPropertyChanged(entity=93 prop=is_on), OnPropertyChanged(entity=96 prop=is_on), OnCustomEvent(eventKey=RMove), OnCustomEvent(eventKey=RWait), OnLeaderEnterTrigger(target=112), OnLeaderEnterTrigger(target=113), OnLeaderEnterTrigger(target=114), OnLeaderEnterTrigger(target=119), OnLeaderLeaveTrigger(target=120), OnLeaderLeaveTrigger(target=117), OnLeaderLeaveTrigger(target=119), OnLeaderEnterTrigger(target=120), OnLeaderEnterTrigger(target=117), OnCustomEvent(eventKey=CameraTime)]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=68, partial=22, boundary=0, notDispatched=9, unsupported=44]
- **`map01_dg004/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnPropertyChanged(entity=105 prop=is_interacted), OnScriptStart, OnScriptActive]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=7, partial=7, boundary=0, notDispatched=0, unsupported=9]
- **`map01_dg005/1`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=83), OnLeaderEnterTrigger(target=507), OnPropertyChanged(entity=331 prop=is_on), OnPropertyChanged(entity=335 prop=is_on), OnLeaderEnterTrigger(target=506), OnScriptStart, OnScriptActive]; shapes=[]; show=3; dlg=[]; radio=[]; server=[impl=14, partial=7, boundary=0, notDispatched=3, unsupported=5]
- **`map01_dg005/2`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=336 prop=is_on), OnPropertyChanged(entity=326 prop=is_on), OnPropertyChanged(entity=405 prop=is_on), OnPropertyChanged(entity=406 prop=is_on), OnPropertyChanged(entity=511 prop=is_on), OnScriptStart]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=21, partial=13, boundary=0, notDispatched=0, unsupported=36]
- **`map01_dg005/8`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=518), OnScriptStart]; shapes=[StartShape(6.9,7.9,-45.9 r=15.0), ActiveShape(6.9,7.9,-45.9 r=90.0), ActiveShape(16.0,6.1,-44.9 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=1, boundary=0, notDispatched=1, unsupported=3]
- **`map01_dg006/1`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=8 prop=is_on), OnPropertyChanged(entity=29 prop=is_on), OnScriptStart, OnPropertyChanged(entity=32 prop=is_on), OnScriptActive]; shapes=[StartShape(40.0,14.0,40.0 r=0.0)]; show=0; dlg=[]; radio=[]; server=[impl=27, partial=7, boundary=0, notDispatched=0, unsupported=28]
- **`map01_dg006/3`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=17 prop=is_on)]; shapes=[StartShape(40.0,14.0,40.0 r=0.0)]; show=0; dlg=[]; radio=[]; server=[impl=6, partial=1, boundary=0, notDispatched=0, unsupported=2]
- **`map01_dg006/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=21 prop=is_on), OnPropertyChanged(entity=21 prop=is_on)]; shapes=[StartShape(40.0,20.0,40.0 r=0.0)]; show=0; dlg=[]; radio=[]; server=[impl=12, partial=2, boundary=0, notDispatched=0, unsupported=4]
- **`map01_dg006/5`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=9 prop=is_on)]; shapes=[StartShape(40.0,33.0,40.0 r=0.0)]; show=0; dlg=[]; radio=[]; server=[impl=6, partial=5, boundary=0, notDispatched=0, unsupported=24]
- **`map01_dg006/6`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=0, unsupported=4]
- **`map01_dg007/1`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=51), OnCustomEvent(eventKey=a), OnLeaderEnterTrigger(target=51), OnScriptStart, OnBBVariableChanged, OnCustomEvent(eventKey=OK_1), OnCustomEvent(eventKey=OK_3), OnCustomEvent(eventKey=OK_1)]; shapes=[ActiveShape(0.0,0.0,0.0 r=15.0), ActiveShape(0.0,0.0,0.0 r=75.0), ActiveShape(0.7,98.8,-13.7 r=75.0), ActiveShape(23.4,93.8,-41.7 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=11, partial=8, boundary=0, notDispatched=3, unsupported=14]
- **`map01_dg008/3`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=0 prop=is_on), OnPropertyChanged(entity=0 prop=is_on), OnPropertyChanged(entity=0 prop=is_on), OnPropertyChanged(entity=0 prop=is_on)]; shapes=[ActiveShape(1.6,0.0,4.9 r=15.0), ActiveShape(1.6,0.0,4.9 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=63, partial=47, boundary=0, notDispatched=0, unsupported=180]
- **`map01_dg008/7`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=476 prop=is_on), OnPropertyChanged(entity=475 prop=is_on), OnPropertyChanged(entity=474 prop=is_on), OnPropertyChanged(entity=477 prop=is_on), OnPropertyChanged(entity=478 prop=is_on), OnPropertyChanged(entity=422 prop=is_opened)]; shapes=[ActiveShape(19.0,4.5,-8.5 r=15.0), ActiveShape(19.0,4.5,-8.5 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=23, partial=16, boundary=0, notDispatched=0, unsupported=34]
- **`map01_dg009/1`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnPropertyChanged(entity=21 prop=is_on)]; shapes=[ActiveShape(0.0,10.0,0.0 r=75.0), ActiveShape(0.0,10.0,0.0 r=75.0), ActiveShape(-0.0,10.0,0.0 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=7, boundary=0, notDispatched=0, unsupported=8]
- **`map01_dg009/10000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=60), OnAnyEntityDie, OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=CircleShrink), OnCustomEvent(eventKey=CircleWait), OnCustomEvent(eventKey=SpawnWait), OnCustomEvent(eventKey=OverTime), OnPropertyChanged(entity=10023 prop=is_on), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=Poison), OnCustomEvent(eventKey=PoisonWait), OnAnyEntityDie, OnScriptActive]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-1.5,10.0,6.8 r=75.0), ActiveShape(1.5,10.0,6.8 r=75.0)]; show=21; dlg=[]; radio=[]; server=[impl=69, partial=68, boundary=0, notDispatched=1, unsupported=34]
- **`map01_dg009/20000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnAnyEntityDie, OnScriptStart, OnLeaderEnterTrigger(target=60), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=Poison), OnCustomEvent(eventKey=PoisonWait), OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnWait), OnAnyEntityDie, OnScriptActive]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-1.5,10.0,6.8 r=75.0), ActiveShape(1.5,10.0,6.8 r=75.0)]; show=21; dlg=[]; radio=[]; server=[impl=37, partial=47, boundary=0, notDispatched=1, unsupported=20]
- **`map01_dg009/30000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnAnyEntityDie, OnLeaderEnterTrigger(target=60), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=Poison), OnCustomEvent(eventKey=PoisonWait), OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnWait), OnAnyEntityDie, OnScriptStart, OnScriptActive]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-1.5,10.0,6.8 r=75.0), ActiveShape(1.5,10.0,6.8 r=75.0)]; show=21; dlg=[]; radio=[]; server=[impl=37, partial=47, boundary=0, notDispatched=1, unsupported=20]
- **`map01_dg009/40000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnAnyEntityDie, OnLeaderEnterTrigger(target=60), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=Poison), OnCustomEvent(eventKey=PoisonWait), OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnWait), OnAnyEntityDie, OnScriptStart, OnScriptActive]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-1.5,10.0,6.8 r=75.0), ActiveShape(1.5,10.0,6.8 r=75.0)]; show=21; dlg=[]; radio=[]; server=[impl=37, partial=47, boundary=0, notDispatched=1, unsupported=20]
- **`map01_dg009/50000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=60), OnAnyEntityDie, OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=SpawnEnergy), OnCustomEvent(eventKey=SpawnEnergyRepeat), OnCustomEvent(eventKey=SpawnEnergyWait), OnAnyEntityStart, OnCustomEvent(eventKey=SpawnWait), OnIgniteEnergyFusion, OnScriptActive]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(1.0,10.0,6.8 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-6.6,10.0,-3.5 r=75.0)]; show=14; dlg=[]; radio=[]; server=[impl=34, partial=39, boundary=0, notDispatched=3, unsupported=37]
- **`map01_dg009/60000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=60), OnAnyEntityDie, OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=LevelClear), OnCustomEvent(eventKey=SpawnEnergy), OnCustomEvent(eventKey=SpawnEnergyRepeat), OnCustomEvent(eventKey=SpawnEnergyWait), OnCustomEvent(eventKey=SpawnWait), OnScriptActive, OnAnyEntityStart, OnIgniteEnergyFusion]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(1.0,10.0,6.8 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-6.6,10.0,-3.5 r=75.0)]; show=14; dlg=[]; radio=[]; server=[impl=34, partial=39, boundary=0, notDispatched=3, unsupported=36]
- **`map01_dg009/70000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=60), OnAnyEntityDie, OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnEnergy), OnCustomEvent(eventKey=SpawnEnergyRepeat), OnCustomEvent(eventKey=SpawnEnergyWait), OnCustomEvent(eventKey=SpawnWait), OnScriptStart, OnCustomEvent(eventKey=LevelClear), OnScriptActive, OnAnyEntityStart, OnIgniteEnergyFusion]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(1.0,10.0,6.8 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-6.6,10.0,-3.5 r=75.0)]; show=14; dlg=[]; radio=[]; server=[impl=34, partial=39, boundary=0, notDispatched=3, unsupported=36]
- **`map01_dg009/80000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=60), OnAnyEntityDie, OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnEnergy), OnCustomEvent(eventKey=SpawnEnergyRepeat), OnCustomEvent(eventKey=SpawnEnergyWait), OnCustomEvent(eventKey=SpawnWait), OnScriptStart, OnCustomEvent(eventKey=LevelClear), OnScriptActive, OnAnyEntityStart, OnIgniteEnergyFusion]; shapes=[ActiveShape(-4.0,10.0,5.3 r=75.0), ActiveShape(1.0,10.0,6.8 r=75.0), ActiveShape(4.0,10.0,5.3 r=75.0), ActiveShape(-6.6,10.0,-3.5 r=75.0)]; show=14; dlg=[]; radio=[]; server=[impl=34, partial=39, boundary=0, notDispatched=3, unsupported=36]
- **`map01_dg009/90000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnSpecificEntityDie(target=90001), OnScriptActive, OnSquadInFightChanged, OnScriptStart, OnSpecificEntityDie(target=90001), OnSpecificEntityDie(target=90007)]; shapes=[ActiveShape(0.0,10.0,0.0 r=75.0), ActiveShape(7.3,10.0,-10.4 r=75.0), ActiveShape(0.0,10.0,0.0 r=75.0)]; show=3; dlg=[]; radio=[]; server=[impl=17, partial=6, boundary=0, notDispatched=1, unsupported=4]
- **`map01_dg009/100000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnCustomEvent(eventKey=SpawnElite), OnAnyEntityDie, OnLeaderEnterTrigger(target=60), OnEntityDie(target=100000), OnEntityDie(target=100001), OnEntityDie(target=100002), OnScriptActive]; shapes=[]; show=7; dlg=[]; radio=[]; server=[impl=44, partial=22, boundary=0, notDispatched=1, unsupported=11]
- **`map01_dg009/110000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=60), OnCustomEvent(eventKey=SpawnEnemy), OnCustomEvent(eventKey=SpawnWait), OnCustomEvent(eventKey=SpawnWaitTick), OnAnyEntityDie, OnAnyEntityStart, OnScriptActive]; shapes=[ActiveShape(-10.5,10.0,-5.9 r=75.0), ActiveShape(-9.4,10.0,7.5 r=75.0), ActiveShape(0.9,10.0,11.7 r=75.0), ActiveShape(12.1,10.0,5.1 r=75.0)]; show=1; dlg=[]; radio=[]; server=[impl=31, partial=15, boundary=0, notDispatched=2, unsupported=19]
- **`map01_dg010/1`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnScriptActive, OnPropertyChanged(entity=637 prop=is_on), OnScriptStart, OnLeaderEnterTrigger(target=688), OnLeaderEnterTrigger(target=691), OnLeaderEnterTrigger(target=690), OnLeaderEnterTrigger(target=689)]; shapes=[ActiveShape(0.0,17.8,-243.8 r=75.0), ActiveShape(0.0,21.3,-221.6 r=75.0), ActiveShape(0.0,19.8,-220.7 r=75.0), ActiveShape(0.0,23.3,-178.5 r=75.0)]; show=5; dlg=[]; radio=[]; server=[impl=22, partial=3, boundary=0, notDispatched=4, unsupported=0]
- **`map01_dg010/2`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnCustomEvent(eventKey=GuideTipsEvent), OnEntityDie(target=670), OnEntityDie(target=728), OnEntityDie(target=729), OnAnyEntityStart, OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+)]; shapes=[ActiveShape(-1.1,19.8,-201.9 r=75.0), ActiveShape(1.0,19.8,-201.9 r=75.0), ActiveShape(-0.0,19.8,-203.2 r=75.0), ActiveShape(-1.1,22.0,-146.0 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=35, partial=25, boundary=0, notDispatched=5, unsupported=14]
- **`map01_dg010/3`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnCustomEvent(eventKey=GuideTipsEvent), OnEntityDie(target=1021), OnEntityDie(target=1028), OnEntityDie(target=1029), OnAnyEntityStart, OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+)]; shapes=[ActiveShape(-1.1,19.8,-201.9 r=75.0), ActiveShape(1.0,19.8,-201.9 r=75.0), ActiveShape(-0.0,19.8,-203.2 r=75.0), ActiveShape(-1.1,22.0,-146.0 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=35, partial=25, boundary=0, notDispatched=5, unsupported=14]
- **`map01_dg010/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnCustomEvent(eventKey=GuideTipsEvent), OnEntityDie(target=1040), OnEntityDie(target=1047), OnEntityDie(target=1048), OnAnyEntityStart, OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+)]; shapes=[ActiveShape(-1.1,19.8,-201.9 r=75.0), ActiveShape(1.0,19.8,-201.9 r=75.0), ActiveShape(-0.0,19.8,-203.2 r=75.0), ActiveShape(-1.1,22.0,-146.0 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=35, partial=25, boundary=0, notDispatched=5, unsupported=14]
- **`map01_dg010/5`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnCustomEvent(eventKey=GuideTipsEvent), OnEntityDie(target=1101), OnEntityDie(target=1108), OnEntityDie(target=1109), OnAnyEntityStart, OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+)]; shapes=[ActiveShape(-1.1,19.8,-201.9 r=75.0), ActiveShape(1.0,19.8,-201.9 r=75.0), ActiveShape(-0.0,19.8,-203.2 r=75.0), ActiveShape(-1.1,22.0,-146.0 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=35, partial=25, boundary=0, notDispatched=5, unsupported=14]
- **`map01_dg010/10`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnAnyEntityStart, OnCustomEvent(eventKey=GuideTipsEvent), OnSpecificEntityDie(target=956), OnSpecificEntityDie(target=987), OnSpecificEntityDie(target=948), OnSpecificEntityDie(target=957), OnSpecificEntityDie(target=998), OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+), OnEntityDie(Group04++), OnEntityDie(Group04+++)]; shapes=[ActiveShape(-2.9,19.8,-203.1 r=75.0), ActiveShape(2.8,19.8,-203.1 r=75.0), ActiveShape(1.0,22.0,-144.4 r=75.0), ActiveShape(-0.2,22.0,-142.9 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=37, partial=33, boundary=0, notDispatched=5, unsupported=17]
- **`map01_dg010/11`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnAnyEntityStart, OnCustomEvent(eventKey=GuideTipsEvent), OnSpecificEntityDie(target=1063), OnSpecificEntityDie(target=1064), OnSpecificEntityDie(target=1058), OnSpecificEntityDie(target=1059), OnSpecificEntityDie(target=1065), OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+), OnEntityDie(Group04++), OnEntityDie(Group04+++)]; shapes=[ActiveShape(-2.9,19.8,-203.1 r=75.0), ActiveShape(2.8,19.8,-203.1 r=75.0), ActiveShape(1.0,22.0,-144.4 r=75.0), ActiveShape(-0.2,22.0,-142.9 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=37, partial=33, boundary=0, notDispatched=5, unsupported=17]
- **`map01_dg010/12`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnAnyEntityStart, OnCustomEvent(eventKey=GuideTipsEvent), OnSpecificEntityDie(target=1082), OnSpecificEntityDie(target=1083), OnSpecificEntityDie(target=1077), OnSpecificEntityDie(target=1078), OnSpecificEntityDie(target=1084), OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+), OnEntityDie(Group04++), OnEntityDie(Group04+++)]; shapes=[ActiveShape(-2.9,19.8,-203.1 r=75.0), ActiveShape(2.8,19.8,-203.1 r=75.0), ActiveShape(1.0,22.0,-144.4 r=75.0), ActiveShape(-0.2,22.0,-142.9 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=37, partial=33, boundary=0, notDispatched=5, unsupported=17]
- **`map01_dg010/13`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnAnyEntityStart, OnCustomEvent(eventKey=GuideTipsEvent), OnSpecificEntityDie(target=1124), OnSpecificEntityDie(target=1125), OnSpecificEntityDie(target=1119), OnSpecificEntityDie(target=1120), OnSpecificEntityDie(target=1126), OnLeaderEnterTrigger(target=1091), OnEntityDie(Group01), OnLeaderEnterTrigger(target=1092), OnEntityDie(Group02), OnLeaderEnterTrigger(target=1093), OnEntityDie(Group03), OnEntityDie(Group03+), OnLeaderEnterTrigger(target=1094), OnEntityDie(Group04), OnEntityDie(Group04+), OnEntityDie(Group04++), OnEntityDie(Group04+++)]; shapes=[ActiveShape(-2.9,19.8,-203.1 r=75.0), ActiveShape(2.8,19.8,-203.1 r=75.0), ActiveShape(1.0,22.0,-144.4 r=75.0), ActiveShape(-0.2,22.0,-142.9 r=75.0)]; show=15; dlg=[]; radio=[]; server=[impl=37, partial=33, boundary=0, notDispatched=5, unsupported=17]
- **`map01_dg010/15`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=687), OnCustomEvent(eventKey=PlayCameraEvent), OnScriptStart]; shapes=[StartShape(-0.1,15.8,-245.6 r=15.0), ActiveShape(-0.1,15.8,-245.6 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=17, partial=9, boundary=0, notDispatched=1, unsupported=11]
- **`map01_dg010/16`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnEntityDie(target=1133), OnEntityDie(target=1134), OnScriptStart, OnSpecificEntityListDie, OnCustomEvent(eventKey=LevelComplete), OnCustomEvent(eventKey=advSpawn)]; shapes=[]; show=5; dlg=[]; radio=[]; server=[impl=22, partial=16, boundary=0, notDispatched=0, unsupported=13]
- **`map01_dg010/17`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=1, boundary=0, notDispatched=0, unsupported=3]
- **`map01_dg011/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(target=426), OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderLeaveTrigger(target=415), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderLeaveTrigger(target=414), OnLeaderLeaveTrigger(target=413), OnLeaderLeaveTrigger(target=416), OnScriptStart, OnSpecificEntityDie(target=352), OnEntityDie(Group04+), OnCustomEvent(eventKey=GuideEvent), OnScriptActive]; shapes=[ActiveShape(25.1,40.7,168.4 r=75.0), ActiveShape(21.5,40.7,169.1 r=75.0), ActiveShape(28.4,40.6,168.6 r=75.0), ActiveShape(19.1,40.7,171.5 r=75.0)]; show=18; dlg=[]; radio=[]; server=[impl=45, partial=26, boundary=0, notDispatched=9, unsupported=13]
- **`map01_dg011/6`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(target=472), OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderLeaveTrigger(target=415), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderLeaveTrigger(target=414), OnLeaderLeaveTrigger(target=413), OnLeaderLeaveTrigger(target=416), OnScriptStart, OnSpecificEntityDie(target=710), OnEntityDie(Group04+), OnCustomEvent(eventKey=GuideEvent)]; shapes=[ActiveShape(25.1,40.7,168.4 r=75.0), ActiveShape(21.5,40.7,169.1 r=75.0), ActiveShape(28.4,40.6,168.6 r=75.0), ActiveShape(19.1,40.7,171.5 r=75.0)]; show=18; dlg=[]; radio=[]; server=[impl=44, partial=26, boundary=0, notDispatched=9, unsupported=13]
- **`map01_dg011/7`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(target=491), OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderLeaveTrigger(target=415), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderLeaveTrigger(target=414), OnLeaderLeaveTrigger(target=413), OnLeaderLeaveTrigger(target=416), OnScriptStart, OnSpecificEntityDie(target=727), OnEntityDie(Group04+), OnCustomEvent(eventKey=GuideEvent)]; shapes=[ActiveShape(25.1,40.7,168.4 r=75.0), ActiveShape(21.5,40.7,169.1 r=75.0), ActiveShape(28.4,40.6,168.6 r=75.0), ActiveShape(19.1,40.7,171.5 r=75.0)]; show=18; dlg=[]; radio=[]; server=[impl=44, partial=26, boundary=0, notDispatched=9, unsupported=13]
- **`map01_dg011/8`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(target=518), OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderLeaveTrigger(target=415), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderLeaveTrigger(target=414), OnLeaderLeaveTrigger(target=413), OnLeaderLeaveTrigger(target=416), OnScriptStart, OnSpecificEntityDie(target=805), OnEntityDie(Group04+), OnCustomEvent(eventKey=GuideEvent)]; shapes=[ActiveShape(52.3,46.7,203.4 r=75.0), ActiveShape(25.1,40.7,168.4 r=75.0), ActiveShape(21.5,40.7,169.1 r=75.0), ActiveShape(28.4,40.6,168.6 r=75.0)]; show=18; dlg=[]; radio=[]; server=[impl=44, partial=26, boundary=0, notDispatched=9, unsupported=13]
- **`map01_dg011/9`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnScriptStart, OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderEnterTrigger(target=655), OnCustomEvent(eventKey=BuffOn), OnEntityDie(Group02+), OnEntityDie(Group02++), OnEntityDie(Group03+), OnEntityDie(target=540), OnEntityDie(target=538), OnEntityDie(target=651), OnEntityDie(Group04+), OnEntityDie(Group04++), OnScriptActive, OnScriptStart]; shapes=[ActiveShape(23.3,40.7,171.1 r=75.0), ActiveShape(27.0,40.7,171.0 r=75.0), ActiveShape(20.5,40.7,173.0 r=75.0), ActiveShape(30.2,40.6,171.7 r=75.0)]; show=24; dlg=[]; radio=[]; server=[impl=61, partial=42, boundary=0, notDispatched=6, unsupported=18]
- **`map01_dg011/10`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderEnterTrigger(target=655), OnCustomEvent(eventKey=BuffOn), OnEntityDie(Group02+), OnEntityDie(Group02++), OnEntityDie(Group03+), OnEntityDie(target=751), OnEntityDie(target=752), OnEntityDie(target=753), OnEntityDie(Group04+), OnEntityDie(Group04++), OnScriptStart, OnScriptActive, OnScriptStart]; shapes=[ActiveShape(23.3,40.7,171.1 r=75.0), ActiveShape(27.0,40.7,171.0 r=75.0), ActiveShape(20.5,40.7,173.0 r=75.0), ActiveShape(30.2,40.6,171.7 r=75.0)]; show=24; dlg=[]; radio=[]; server=[impl=61, partial=42, boundary=0, notDispatched=6, unsupported=18]
- **`map01_dg011/11`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderEnterTrigger(target=655), OnCustomEvent(eventKey=BuffOn), OnEntityDie(Group02+), OnEntityDie(Group02++), OnEntityDie(Group03+), OnEntityDie(target=781), OnEntityDie(target=782), OnEntityDie(target=783), OnEntityDie(Group04+), OnEntityDie(Group04++), OnScriptStart, OnScriptActive, OnScriptStart]; shapes=[ActiveShape(23.3,40.7,171.1 r=75.0), ActiveShape(27.0,40.7,171.0 r=75.0), ActiveShape(20.5,40.7,173.0 r=75.0), ActiveShape(30.2,40.6,171.7 r=75.0)]; show=24; dlg=[]; radio=[]; server=[impl=61, partial=42, boundary=0, notDispatched=6, unsupported=18]
- **`map01_dg011/12`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnEntityDie(Group01), OnEntityDie(Group02), OnEntityDie(Group03), OnEntityDie(Group04), OnLeaderEnterTrigger(target=412), OnLeaderEnterTrigger(target=415), OnLeaderEnterTrigger(target=414), OnLeaderEnterTrigger(target=413), OnLeaderEnterTrigger(target=416), OnLeaderEnterTrigger(target=655), OnCustomEvent(eventKey=BuffOn), OnEntityDie(Group02+), OnEntityDie(Group02++), OnEntityDie(Group03+), OnEntityDie(target=827), OnEntityDie(target=828), OnEntityDie(target=829), OnEntityDie(Group04+), OnEntityDie(Group04++), OnScriptStart, OnScriptActive, OnScriptStart]; shapes=[ActiveShape(23.3,40.7,171.1 r=75.0), ActiveShape(27.0,40.7,171.0 r=75.0), ActiveShape(20.5,40.7,173.0 r=75.0), ActiveShape(30.2,40.6,171.7 r=75.0)]; show=24; dlg=[]; radio=[]; server=[impl=61, partial=42, boundary=0, notDispatched=6, unsupported=18]
- **`map01_dg011/13`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=616), OnScriptActive, OnLeaderEnterTrigger(target=655), OnScriptStart, OnCustomEvent(eventKey=HideCameraTrigger)]; shapes=[ActiveShape(27.8,41.0,156.2 r=75.0), ActiveShape(48.0,43.7,159.7 r=75.0), ActiveShape(92.3,44.8,168.9 r=75.0), ActiveShape(97.0,45.4,180.0 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=24, partial=4, boundary=0, notDispatched=2, unsupported=6]
- **`map01_dg011/14`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart, OnScriptActive]; shapes=[StartShape(-9.1,42.1,200.1 r=15.0), ActiveShape(-9.1,42.1,200.1 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=1, boundary=0, notDispatched=0, unsupported=4]
- **`map01_dg012/1`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=21), OnLeaderEnterTrigger(target=20), OnLeaderEnterTrigger(target=22), OnLeaderEnterTrigger(target=23), OnCustomEvent(eventKey=GateOpen), OnCustomEvent(eventKey=Key3GoR), OnCustomEvent(eventKey=Key3GoL), OnCustomEvent(eventKey=Key2Go), OnCustomEvent(eventKey=Key1Go), OnEntityDie(target=40), OnEntityDie(target=48), OnEntityDie(F0Enemy), OnPropertyChanged(entity=2 prop=is_on), OnScriptStart, OnScriptEnd, OnEntityDie(F3Enemy), OnEntityDie(F2Enemy)]; shapes=[]; show=2; dlg=[]; radio=[]; server=[impl=43, partial=35, boundary=0, notDispatched=4, unsupported=40]
- **`map01_dg013/1`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnScriptStart, OnLeaderEnterTrigger(target=12), OnLeaderEnterTrigger(target=13), OnLeaderEnterTrigger(target=14), OnLeaderEnterTrigger(target=15), OnCustomEvent(eventKey=SpawnEnemy), OnEntityDie(EnemyList1), OnEntityDie(EnemyList2), OnEntityDie(EnemyList3), OnEntityDie(EnemyList4), OnLeaderEnterTrigger(target=36), OnPropertyChanged(entity=38 prop=is_on)]; shapes=[]; show=20; dlg=[]; radio=[]; server=[impl=38, partial=41, boundary=0, notDispatched=5, unsupported=49]
- **`map01_lv001/4`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptEnd, OnScriptStart]; shapes=[StartShape(362.8,115.2,319.0 r=0.0), StartShape(213.0,115.2,389.5 r=200.0), ActiveShape(362.8,115.2,319.0 r=75.0), ActiveShape(213.0,115.2,389.5 r=275.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=0, boundary=0, notDispatched=0, unsupported=2]
- **`map01_lv001/10006`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnCustomEvent(eventKey=e1m3BossPlay), OnQuestStateChanged(quest= state=10)]; shapes=[StartShape(477.2,101.1,377.7 r=15.0), ActiveShape(477.2,101.1,377.7 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=0, boundary=0, notDispatched=0, unsupported=0]
- **`map01_lv001/10009`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnQuestStateChanged(quest= state=10), OnScriptActive, OnCustomEvent(eventKey=e1m3Audio), OnScriptEnd]; shapes=[StartShape(489.2,93.0,376.0 r=15.0), ActiveShape(489.2,93.0,376.0 r=90.0)]; show=0; dlg=[]; radio=[]; server=[impl=7, partial=2, boundary=0, notDispatched=0, unsupported=1]
- **`map01_lv001/10013`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[OnServerDialogExit]; shapes=[]; show=1; dlg=[]; radio=[]; server=[impl=4, partial=3, boundary=0, notDispatched=0, unsupported=0]
- **`map01_lv001/20004`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnPropertyChanged(scriptProp=canQinjcTalk)]; shapes=[StartShape(527.8,105.8,220.9 r=30.0), ActiveShape(527.8,105.8,220.9 r=105.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=0, unsupported=4]
- **`map01_lv001/20005`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=0 prop=is_broken), OnGuideGroupComplete, OnScriptActive]; shapes=[StartShape(384.4,107.3,216.2 r=30.0), ActiveShape(384.4,107.3,216.2 r=105.0)]; show=0; dlg=[]; radio=[radio_e1m2q7_1]; server=[impl=15, partial=21, boundary=0, notDispatched=0, unsupported=1]
- **`map01_lv001/20006`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnPropertyChanged(scriptProp=cantTalk), OnUIInteract]; shapes=[StartShape(527.8,105.8,220.9 r=30.0), ActiveShape(527.8,105.8,220.9 r=105.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=1, unsupported=4]
- **`map01_lv001/20007`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnPropertyChanged(scriptProp=canworktalk)]; shapes=[StartShape(483.2,93.0,224.6 r=80.0), ActiveShape(483.2,93.0,224.6 r=155.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=0, unsupported=4]
- **`map01_lv001/20008`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive]; shapes=[StartShape(527.8,105.8,220.9 r=30.0), ActiveShape(527.8,105.8,220.9 r=105.0)]; show=0; dlg=[]; radio=[]; server=[impl=2, partial=1, boundary=0, notDispatched=0, unsupported=4]
- **`map01_lv001/20012`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=20128), OnScriptEnd]; shapes=[StartShape(466.8,110.2,214.5 r=0.0), ActiveShape(466.8,110.2,214.5 r=75.0), ActiveShape(469.0,107.3,212.6 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=5, partial=1, boundary=0, notDispatched=1, unsupported=7]
- **`map01_lv001/20013`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=20135), OnScriptEnd]; shapes=[StartShape(425.6,106.1,226.0 r=0.0), ActiveShape(425.6,106.1,226.0 r=75.0), ActiveShape(429.9,106.6,225.9 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=5, partial=1, boundary=0, notDispatched=1, unsupported=7]
- **`map01_lv001/30001`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=30277 prop=is_on)]; shapes=[StartShape(249.0,122.5,124.1 r=15.0)]; show=0; dlg=[]; radio=[]; server=[impl=6, partial=5, boundary=0, notDispatched=0, unsupported=8]
- **`map01_lv001/30003`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnQuestStateChanged(quest=mission_sid_e1m9_q#01 state=3)]; shapes=[]; show=8; dlg=[]; radio=[]; server=[impl=5, partial=4, boundary=0, notDispatched=0, unsupported=0]
- **`map01_lv001/30009`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnPropertyChanged(entity=30412 prop=is_on)]; shapes=[]; show=0; dlg=[]; radio=[radio_sid_e1m1q5]; server=[impl=3, partial=8, boundary=0, notDispatched=0, unsupported=11]
- **`map01_lv001/30015`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnCustomEvent(eventKey=Finish_side1m9), OnScriptActive, OnQuestStateChanged(quest= state=10)]; shapes=[StartShape(546.4,106.0,284.3 r=15.0)]; show=1; dlg=[]; radio=[]; server=[impl=10, partial=8, boundary=0, notDispatched=0, unsupported=5]
- **`map01_lv001/30018`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderLeaveTrigger(target=70608), OnScriptEnd]; shapes=[StartShape(370.6,128.2,491.1 r=25.0), ActiveShape(370.6,128.2,491.1 r=100.0), ActiveShape(384.4,131.1,476.9 r=75.0), ActiveShape(383.0,131.1,475.1 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=1, partial=0, boundary=0, notDispatched=1, unsupported=16]
- **`map01_lv001/40000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnGuideGroupComplete, OnScriptEnd]; shapes=[StartShape(320.3,115.2,395.6 r=100.0)]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=4, boundary=0, notDispatched=0, unsupported=8]
- **`map01_lv001/40004`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnServerDialogExit]; shapes=[StartShape(568.4,106.0,204.5 r=6.0), ActiveShape(568.4,106.0,204.5 r=81.0)]; show=0; dlg=[]; radio=[]; server=[impl=3, partial=1, boundary=0, notDispatched=0, unsupported=0]
- **`map01_lv001/40005`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderEnterTrigger(target=40055)]; shapes=[StartShape(748.6,96.1,142.4 r=10.0), ActiveShape(748.6,96.1,142.4 r=85.0), ActiveShape(748.6,96.1,142.4 r=75.0)]; show=0; dlg=[]; radio=[radio_e2m1q24]; server=[impl=2, partial=0, boundary=0, notDispatched=1, unsupported=1]
- **`map01_lv001/40010`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptStart]; shapes=[StartShape(300.4,115.2,382.8 r=50.0)]; show=0; dlg=[]; radio=[radio_e1m9q14]; server=[impl=3, partial=2, boundary=0, notDispatched=0, unsupported=4]
- **`map01_lv001/60000`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnScriptActive, OnCustomEvent(eventKey=Hide_facAndrew), OnQuestStateChanged(quest=mission_fac_e2m1#160 state=3), OnQuestStateChanged(quest=mission_fac_e2m3#6 state=3), OnScriptActive]; shapes=[StartShape(328.5,111.6,333.7 r=15.0), ActiveShape(328.5,111.6,333.7 r=90.0), ActiveShape(335.4,113.1,337.0 r=75.0)]; show=1; dlg=[]; radio=[]; server=[impl=17, partial=12, boundary=0, notDispatched=0, unsupported=2]
- **`map01_lv001/70001`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderLeaveTrigger(target=70608), OnScriptEnd]; shapes=[StartShape(193.7,99.9,167.8 r=15.0), ActiveShape(193.7,99.9,167.8 r=90.0), ActiveShape(153.3,102.1,200.1 r=75.0), ActiveShape(166.6,99.9,217.6 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=1, partial=0, boundary=0, notDispatched=1, unsupported=5]
- **`map01_lv001/70009`** (`OrphanedOrCut`, disabled=False, tick=False): headers=[]; shapes=[]; show=0; dlg=[]; radio=[]; server=[impl=0, partial=0, boundary=0, notDispatched=0, unsupported=0]
- **`map01_lv001/70010`** (`LinkedSideOrBranch`, disabled=False, tick=False): headers=[OnLeaderLeaveTrigger(target=70608), OnScriptEnd]; shapes=[StartShape(132.2,110.7,332.9 r=25.0), ActiveShape(132.2,110.7,332.9 r=100.0), ActiveShape(132.4,110.6,332.7 r=75.0)]; show=0; dlg=[]; radio=[]; server=[impl=1, partial=0, boundary=0, notDispatched=1, unsupported=2]

### `DefaultHide` без Show/Reset/Dialog/Mission (458, показаны первые 80)

- `map01_dg001/10000` [Interactive] `int_mission_area_box` (int_mission_area_box) at (744.0,93.9,167.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg001/10004` [Interactive] `int_mission_area_box` (int_mission_area_box) at (582.4,106.6,202.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg001/10015` [Interactive] `int_trigger_narrative_uber` (int_trigger_narrative_uber) at (747.7,96.7,142.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg001/10022` [Interactive] `int_mission_area_box` (int_mission_area_box) at (555.0,106.2,217.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/167` [Npc] `npc_0000_pelica_g01_i002` (Pale Phantom) at (523.9,22.1,590.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/168` [Npc] `npc_0000_pelica_g01_i003` (Pale Phantom) at (486.9,31.1,596.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/170` [Npc] `npc_0000_pelica_g01_i005` (Pale Phantom) at (432.1,30.6,671.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/171` [Npc] `npc_0000_pelica_g01_i006` (Pale Phantom) at (466.9,35.6,725.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/36` [Interactive] `int_mission_area` (int_mission_area) at (755.5,17.6,432.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/38` [Interactive] `int_mission_area` (int_mission_area) at (695.2,17.8,482.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/39` [Interactive] `int_mission_area` (int_mission_area) at (653.0,21.2,543.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/40` [Interactive] `int_mission_area` (int_mission_area) at (614.3,28.0,590.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/41` [Interactive] `int_mission_area` (int_mission_area) at (558.1,20.4,581.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/43` [Interactive] `int_mission_area` (int_mission_area) at (495.8,29.8,595.3), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/44` [Interactive] `int_mission_area` (int_mission_area) at (451.5,28.9,629.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/45` [Interactive] `int_mission_area` (int_mission_area) at (465.7,35.2,721.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/48` [Interactive] `int_mission_area` (int_mission_area) at (603.5,30.7,586.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/97` [Interactive] `int_mission_area` (int_mission_area) at (636.7,23.2,591.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/101` [Interactive] `int_mission_area` (int_mission_area) at (577.6,10.1,1158.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg003/113` [Interactive] `int_mission_area` (int_mission_area) at (731.5,18.2,473.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg004/103` [Interactive] `int_mission_area` (int_mission_area) at (3.2,19.7,-3.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg004/104` [Interactive] `int_mission_area` (int_mission_area) at (74.0,15.0,3.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg005/510` [Interactive] `int_mission_area_box` (int_mission_area_box) at (13.2,3.0,-5.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg005/516` [Interactive] `int_mission_area_box` (int_mission_area_box) at (13.2,12.2,31.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg006/510` [Interactive] `int_mission_area_box` (int_mission_area_box) at (55.0,14.7,46.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg006/513` [Interactive] `int_mission_area_box` (int_mission_area_box) at (13.0,29.2,73.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100003` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (0.1,10.0,12.9), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100004` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (6.2,10.0,10.5), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100005` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (12.9,10.0,-4.4), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100006` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (9.3,10.0,-10.5), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100007` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (-10.5,10.0,-4.9), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/100008` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (-14.1,10.0,1.2), script=100000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110000` [Enemy] `eny_0022_agmelee2_dungeon` (eny_0022_agmelee2_dungeon) at (-10.5,10.0,-5.9), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110001` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (-9.4,10.0,7.5), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110002` [Enemy] `eny_0025_agrange_dungeon` (eny_0025_agrange_dungeon) at (0.9,10.0,11.7), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110003` [Enemy] `eny_0022_agmelee2_dungeon` (eny_0022_agmelee2_dungeon) at (12.1,10.0,5.1), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110004` [Enemy] `eny_0021_agmelee_dungeon` (eny_0021_agmelee_dungeon) at (12.7,10.0,-6.0), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/110005` [Enemy] `eny_0025_agrange_dungeon` (eny_0025_agrange_dungeon) at (1.7,10.0,-10.9), script=110000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/52` [Interactive] `int_mission_area` (int_mission_area) at (0.0,10.0,0.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/62` [Interactive] `int_mission_area` (int_mission_area) at (0.0,10.0,0.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg009/90002` [Interactive] `int_dungeon_exit` (int_dungeon_exit) at (0.0,10.0,0.0), script=90000 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg010/52` [Interactive] `int_mission_area` (int_mission_area) at (0.0,26.0,2.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg011/418` [Interactive] `int_mission_area_box` (int_mission_area_box) at (15.2,43.0,202.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_dg011/419` [Interactive] `int_mission_area_box` (int_mission_area_box) at (51.9,47.7,220.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/40044` [Npc] `npc_2001_Male01_g01_i004` (Herbert) at (597.0,106.0,206.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/40049` [Npc] `npc_2004_Male01_g01_i002` (Walker) at (703.3,102.7,217.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80037` [Npc] `npc_0038_male_g01_i003` (Local Affairs Operator) at (247.1,125.3,108.3), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80039` [Npc] `npc_0043_scout_g01_i006` (Local Affairs Operator) at (375.2,127.7,499.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80050` [Npc] `npc_2035_male01_g01_i001` (Gustavus) at (393.1,127.7,503.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80051` [Npc] `npc_3010_female01_g01_i001` (Anka) at (438.9,106.1,166.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80052` [Npc] `npc_2037_male01_g01_i001` (Scythe) at (568.8,106.0,188.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80053` [Npc] `npc_2038_male01_g01_i001` (Grosshammer) at (568.8,106.0,186.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80056` [Npc] `npc_3011_female01_g01_i001` (Cherry) at (474.6,106.0,245.2), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80057` [Npc] `npc_2039_male01_g01_i001` (Mount) at (559.9,106.0,98.3), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80058` [Npc] `npc_2018_Male01_g02_i001` (Chaucer) at (520.9,124.2,291.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80059` [Npc] `npc_2032_repairman_g01_i002` (Leon) at (418.0,105.2,213.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80060` [Npc] `npc_2033_repairman_g01_i002` (Bernard) at (418.0,105.2,219.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80061` [Npc] `npc_3005_officer_female_i002` (Serra) at (529.7,105.8,223.3), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80064` [Npc] `npc_2031_guard_g01_i002` (Nikos) at (342.1,99.9,178.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80065` [Npc] `npc_2030_guard_g01_i002` (Yang) at (515.0,106.0,291.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80067` [Npc] `npc_2002_Male01_g01_i003` (Vasso) at (500.7,105.8,215.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80068` [Npc] `npc_0001_qinjc_g01_i005` (Qin Jiangchi) at (510.4,105.4,209.5), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80069` [Npc] `npc_0008_kholec_g01_i002` (Korlek Fjall) at (544.3,119.4,236.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80070` [Npc] `npc_0004_perlica_g01_i002` (Perlica) at (536.5,106.0,273.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80071` [Npc] `npc_0012_chen_g01_i003` (Chen Qianyu) at (552.2,106.0,272.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80072` [Npc] `npc_0004_perlica_g01_i003` (Perlica) at (485.7,105.1,217.3), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80073` [Npc] `npc_0012_chen_g01_i004` (Chen Qianyu) at (544.0,107.1,230.9), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80079` [Npc] `npc_0001_aglina_quest_i001` (Angelina Ajimu) at (500.8,105.8,220.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80081` [Npc] `npc_3006_Edmin_worker_rep_g01_i001` (Trout) at (416.9,106.3,274.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80087` [Npc] `npc_3006_Edmin_worker_rep_g01_i002` (Trout) at (416.7,106.3,274.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/80088` [Npc] `npc_2026_Ursus_worker_rep_g01_i002` (Kenny) at (421.4,106.1,277.4), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/20146` [Npc] `npc_0011_terminal_g01_i002` (Terminal) at (499.7,106.9,217.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/10030` [Npc] `npc_0001_qinjc_g01_i001` (Qin Jiangchi) at (548.0,106.0,276.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/10043` [Npc] `npc_2013_hawthrone_g01_i003` (Hawthorne) at (501.8,105.8,218.6), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50001` [Interactive] `int_mission_area_box` (int_mission_area_box) at (318.3,115.2,352.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50018` [Interactive] `int_mission_area_box` (int_mission_area_box) at (171.4,113.4,381.7), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50020` [Interactive] `int_mission_area_box` (int_mission_area_box) at (375.7,101.2,257.0), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50022` [Interactive] `int_mission_area_box` (int_mission_area_box) at (131.4,109.1,311.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50025` [Interactive] `int_mission_area_box` (int_mission_area_box) at (213.9,116.6,392.1), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)
- `map01_lv001/50026` [Interactive] `int_mission_area_box` (int_mission_area_box) at (198.9,116.6,426.8), script=0 — DefaultHide=true, no ShowEntity/ResetEntity/dialog/mission ref (orphaned / no-incoming-trigger)

## Непривязанные / тестовые / вырезанные диалоги (`OrphanedOrCut`)

- **`dlg_audio_test`** (type=2): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_blackscreen_test`** (type=0): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_blc_e1m10q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m11q1`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m11q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m12q1`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m12q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m13q1`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m13q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m14q1`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m14q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m15q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m16q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m19q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m1q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m20q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m21q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m22q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m23q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m24q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m2q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m3q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m4q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m6q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m7q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m8q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_blc_e1m9q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_branch_test`** (type=2): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_cam_test`** (type=1): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_cutscene_test`** (type=2): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_dungeon_001`** (type=1): NPC=[npc_9001_male02test_g01_i01 (male02test)]; orphaned / no-incoming-trigger
- **`dlg_e0m1q101`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q102`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q103`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q104`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q105`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q106`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q107`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e0m1q108`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1_test`** (type=2): NPC=[none]; Test dialog; orphaned / no-incoming-trigger
- **`dlg_e1m10q2`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m10q3`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m10q4`** (type=1): NPC=[npc_0001_qinjc_g01_i004 (Qin Jiangchi)]; orphaned / no-incoming-trigger
- **`dlg_e1m10q5`** (type=1): NPC=[chr_0003_endmin, npc_0001_andrew_g01_i003 (Andre)]; orphaned / no-incoming-trigger
- **`dlg_e1m1q5`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m1q6`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m1q7`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m1q8`** (type=0): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m2_terminal_notprepared`** (type=1): NPC=[chr_0003_endmin (Terminal), npc_0011_terminal_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2abb`** (type=1): NPC=[chr_0003_endmin (Herbert), npc_2001_Male01_g01_i005 (Walker), npc_2004_Male01_g01_i005 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2bnd`** (type=1): NPC=[chr_0003_endmin (Leon), npc_2032_repairman_g01_i002 (chr_0003_endmin), npc_2033_repairman_g01_i002 (Bernard)]; orphaned / no-incoming-trigger
- **`dlg_e1m2flk`** (type=1): NPC=[chr_0003_endmin (Vasso), npc_2002_Male01_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2kn`** (type=1): NPC=[chr_0003_endmin (Fedel), npc_2005_Male01_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2la`** (type=1): NPC=[chr_0003_endmin (Leon), npc_2032_repairman_g01_i002 (chr_0003_endmin), npc_2033_repairman_g01_i002 (Bernard)]; orphaned / no-incoming-trigger
- **`dlg_e1m2nks`** (type=1): NPC=[chr_0003_endmin (Nikos), npc_2031_guard_g01_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2q7`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m2q7_2`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m2qjc`** (type=1): NPC=[chr_0003_endmin (Qin Jiangchi), npc_0010_qinjc_g01_i003 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2r`** (type=1): NPC=[chr_0003_endmin (Yang), npc_2030_guard_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2sl`** (type=1): NPC=[chr_0003_endmin (Serra), npc_3005_officer_female_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2src`** (type=1): NPC=[chr_0003_endmin, npc_2031_guard_g01_i001 (Nikos)]; orphaned / no-incoming-trigger
- **`dlg_e1m2ss`** (type=1): NPC=[chr_0003_endmin (Serra), npc_3005_officer_female_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2txy`** (type=1): NPC=[chr_0003_endmin, npc_3009_male01_g01_i002 (Tassia)]; orphaned / no-incoming-trigger
- **`dlg_e1m2ws`** (type=1): NPC=[chr_0003_endmin (Vasso), npc_2002_Male01_g01_i003 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2wxxd`** (type=1): NPC=[chr_0004_pelica (Leon), npc_2032_repairman_g01_i001 (Bernard), npc_2033_repairman_g01_i001 (chr_0004_pelica)]; orphaned / no-incoming-trigger
- **`dlg_e1m2y`** (type=1): NPC=[chr_0003_endmin (Yang), npc_2030_guard_g01_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m2yme`** (type=1): NPC=[chr_0003_endmin (Tassia), npc_3009_male01_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m3q2`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m3qinjc_1`** (type=1): NPC=[chr_0003_endmin, npc_0001_qinjc_g01_i001 (Qin Jiangchi)]; orphaned / no-incoming-trigger
- **`dlg_e1m3qinjc_3`** (type=1): NPC=[chr_0003_endmin, npc_0010_qinjc_g01_i003 (Qin Jiangchi)]; orphaned / no-incoming-trigger
- **`dlg_e1m3qinjc_beforerescue`** (type=1): NPC=[chr_0003_endmin (Qin Jiangchi), npc_0001_qinjc_g01_i003 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4_engineer`** (type=1): NPC=[chr_0003_endmin (Henderson), npc_0037_engineer_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4engineer`** (type=1): NPC=[chr_0003_endmin (Henderson), npc_0037_engineer_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4q11`** (type=1): NPC=[chr_0003_endmin (Henderson), npc_0037_engineer_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4q12`** (type=1): NPC=[chr_0003_endmin (Henderson), npc_0037_engineer_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4q16`** (type=1): NPC=[chr_0003_endmin (Wulfgard), npc_0014_wolfgd_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4q2`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m4q3_note`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m4q4`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m4q7_refugee`** (type=1): NPC=[chr_0003_endmin (Suspicious Nomad), npc_0035_bigbro_g01_i001 (Sleazy Nomad), npc_0036_littlebro_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m4q9_refugee`** (type=1): NPC=[chr_0003_endmin (Suspicious Nomad), npc_0035_bigbro_g01_i001 (Sleazy Nomad), npc_0036_littlebro_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m5aji`** (type=1): NPC=[chr_0004_pelica]; orphaned / no-incoming-trigger
- **`dlg_e1m5dirk`** (type=1): NPC=[chr_0003_endmin (Dirk), npc_0030_refugee_male_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m5judy`** (type=1): NPC=[chr_0003_endmin, npc_0038_refugee_g01_i001 (Judy)]; orphaned / no-incoming-trigger
- **`dlg_e1m5mila`** (type=1): NPC=[chr_0003_endmin (Mira), npc_0042_refugee_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m5peggie`** (type=1): NPC=[chr_0003_endmin (Peggy), npc_0041_refugee_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m5zoids`** (type=1): NPC=[chr_0003_endmin (Soth), npc_0029_zoids_g01_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m7q11`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m7q3`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m7q4`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m7q7`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m7q8`** (type=1): NPC=[chr_0003_endmin]; orphaned / no-incoming-trigger
- **`dlg_e1m7q8_1`** (type=1): NPC=[chr_0003_endmin]; orphaned / no-incoming-trigger
- **`dlg_e1m8crestfallen`** (type=1): NPC=[chr_0003_endmin, npc_2002_crestfallen_g01_i001 (Grayhart)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q11rhodes`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m8q1_david`** (type=1): NPC=[chr_0003_endmin, npc_2002_david_g01_i002 (Davy)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q1_petrov_a`** (type=1): NPC=[chr_0003_endmin (Petrov), npc_2012_petrov_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q1_shawna_a`** (type=1): NPC=[chr_0003_endmin (Shawna), npc_9006_shawna_g01_i001 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q2radio`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m8q2radio_after`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m8q4_petrov_a`** (type=1): NPC=[chr_0003_endmin (Petrov), npc_2012_petrov_g01_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q4_shawna_a`** (type=1): NPC=[chr_0003_endmin (Shawna), npc_9006_shawna_g01_i002 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m8q9petrov`** (type=1): NPC=[chr_0003_endmin, npc_2012_petrov_g01_i003 (Petrov)]; orphaned / no-incoming-trigger
- **`dlg_e1m9kn`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9magath`** (type=1): NPC=[chr_0003_endmin (Herbert), npc_2001_Male01_g01_i004 (chr_0003_endmin)]; orphaned / no-incoming-trigger
- **`dlg_e1m9q1`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9q10`** (type=1): NPC=[npc_2011_e1m9_fiona_PRTSterminal_01 (Terminal)]; orphaned / no-incoming-trigger
- **`dlg_e1m9q11`** (type=1): NPC=[npc_2011_e1m9_fiona_PRTSterminal_01 (Terminal)]; orphaned / no-incoming-trigger
- **`dlg_e1m9q12`** (type=1): NPC=[npc_2011_e1m9_fiona_PRTSterminal_01 (Terminal)]; orphaned / no-incoming-trigger
- **`dlg_e1m9q13`** (type=1): NPC=[npc_1001_andrew_g01_i002 (Andre)]; orphaned / no-incoming-trigger
- **`dlg_e1m9q2`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9q2end`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9q3end`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9q4end`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e1m9q5`** (type=2): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e2m1_5q01_talkwithcolins`** (type=2): NPC=[npc_map01_lv005_act5_1_endmin01 (Endministrator (PLAYER)), npc_map01_lv005_act5_1_qin01 (Madam Qin (Treat as Collins))]; orphaned / no-incoming-trigger
- **`dlg_e2m1crestfallen`** (type=1): NPC=[chr_0003_endmin, npc_2002_crestfallen_g01_i001 (Grayhart)]; orphaned / no-incoming-trigger
- **`dlg_e2m1hawthrone`** (type=1): NPC=[none]; orphaned / no-incoming-trigger
- **`dlg_e2m1q0`** (type=1): NPC=[npc_3002_shawna_g01_i001 (Shawna)]; orphaned / no-incoming-trigger
- **`dlg_e2m1q13`** (type=2): NPC=[none]; orphaned / no-incoming-trigger

## Табличный контент без известных источников/применения (`OrphanedOrCut`)

### Character (7 без привязки, показаны первые 40)

- `chr_0004_pelica` (Perlica) — orphaned / no-incoming-trigger
- `chr_0006_wolfgd` (Wulfgard) — orphaned / no-incoming-trigger
- `chr_0008_kholec` (Fjall) — orphaned / no-incoming-trigger
- `chr_0009_azrila` (Ember) — orphaned / no-incoming-trigger
- `chr_0011_seraph` (Xaihi) — orphaned / no-incoming-trigger
- `chr_0012_avywen` (Avywenna) — orphaned / no-incoming-trigger
- `chr_0013_aglina` (Angelina) — orphaned / no-incoming-trigger

### Enemy (17 без привязки, показаны первые 40)

- `eny_0015_mimicw2_dungeon` (eny_0015_mimicw2_dungeon) — orphaned / no-incoming-trigger
- `eny_0018_lbtough_dungeon` (eny_0018_lbtough_dungeon) — orphaned / no-incoming-trigger
- `eny_0020_lbtough3_dungeon` (eny_0020_lbtough3_dungeon) — orphaned / no-incoming-trigger
- `eny_0021_agmelee_agtrinit` (eny_0021_agmelee_agtrinit) — orphaned / no-incoming-trigger
- `eny_0021_agmelee_dummy` (eny_0021_agmelee_dummy) — orphaned / no-incoming-trigger
- `eny_0023_aghornb_agtrinit` (eny_0023_aghornb_agtrinit) — orphaned / no-incoming-trigger
- `eny_0025_agrange_agtrinit` (eny_0025_agrange_agtrinit) — orphaned / no-incoming-trigger
- `eny_0027_agscorp_agtrinit` (eny_0027_agscorp_agtrinit) — orphaned / no-incoming-trigger
- `eny_0028_agscorp2_dungeon` (eny_0028_agscorp2_dungeon) — orphaned / no-incoming-trigger
- `eny_0031_lbmob3_dungeon` (eny_0031_lbmob3_dungeon) — orphaned / no-incoming-trigger
- `eny_0032_lbmob4_dungeon` (eny_0032_lbmob4_dungeon) — orphaned / no-incoming-trigger
- `eny_0035_lbhunt3_dungeon` (eny_0035_lbhunt3_dungeon) — orphaned / no-incoming-trigger
- `eny_0039_agcanno` (eny_0039_agcanno) — orphaned / no-incoming-trigger
- `eny_0041_ergori2` (eny_0041_ergori2) — orphaned / no-incoming-trigger
- `eny_0041_ergori2_dungeon` (eny_0041_ergori2_dungeon) — orphaned / no-incoming-trigger
- `eny_0042_erhedge_dungeon` (eny_0042_erhedge_dungeon) — orphaned / no-incoming-trigger
- `eny_0043_erhedge2_dungeon` (eny_0043_erhedge2_dungeon) — orphaned / no-incoming-trigger

### Equip (46 без привязки, показаны первые 40)

- `item_unit_t4_parts_body_01_eh` (Light Plates) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_body_02_eh` (Cobbled Plates) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_body_03_eh` (Cobbled Chains) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_body_04_eh` (Fine Cuirass) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_edc_01_eh` (Handy TAC-Torch) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_edc_02_eh` (Hardy TAC-Dirk) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_edc_03_eh` (Fine Tag Kit) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_edc_04_eh` (Light Tag Kit) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_hand_01_eh` (Resistant Gauntlets) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_hand_02_eh` (Hardened Gauntlets) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_hand_03_eh` (Tough Mech Gloves) — orphaned / no-incoming-trigger
- `item_unit_t4_parts_hand_04_eh` (Hardy Mech Gloves) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_01_body_01_eh` (EF-ED PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_01_edc_01_eh` (EF-ED Riot Kit IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_01_edc_02_eh` (EF-ED Riot Kit IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_02_edc_01_eh` (Bulwark Guard Kit IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_02_hand_01_eh` (Bulwark Gloves IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_03_edc_01_eh` (Active Tag Kit IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_03_hand_01_eh` (Active Gloves IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_04_body_01_eh` (Marthe PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_04_edc_01_eh` (Marthe Ratchet IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_05_body_01_eh` (HSSM PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_05_edc_01_eh` (HSSM Stylus IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_05_edc_02_eh` (HSSM Stylus IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_05_hand_01_eh` (HSSM Gloves IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_06_body_01_eh` (Wildbound PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_06_edc_01_eh` (Wildbound Ratchet IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_06_edc_02_eh` (Wildbound Ratchet IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_06_hand_01_eh` (Wildbound Gloves IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_07_body_01_eh` (Lynx PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_07_edc_01_eh` (Lynx Tag Kit IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_07_edc_02_eh` (Lynx Tag Kit IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_07_hand_01_eh` (Lynx Gloves IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_08_body_01_eh` (Pulse PPE IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_08_body_02_eh` (Pulse PPE IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_08_edc_01_eh` (Pulse Riot Kit IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_08_edc_02_eh` (Pulse Riot Kit IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_09_edc_01_eh` (FFF Mech-claw IV) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_09_edc_02_eh` (FFF Mech-claw IV+) — orphaned / no-incoming-trigger
- `item_unit_t4_suit_09_hand_01_eh` (FFF Gloves IV) — orphaned / no-incoming-trigger

### Item (53 без привязки, показаны первые 40)

- `item_003_chips_4` (Tassia's Collection Card) — orphaned / no-incoming-trigger
- `item_ap` (Sanity) — orphaned / no-incoming-trigger | `[lua]` common/utils/jsonconst.lua, const/uiconst.lua
- `item_book_002_01` (Real Estate Ad) — orphaned / no-incoming-trigger
- `item_book_002_02` (Mossfield Survivalist Manual) — orphaned / no-incoming-trigger
- `item_bp_filter_1` (Filter Unit STA) — orphaned / no-incoming-trigger
- `item_bp_furnance_1` (Refining Unit STA) — orphaned / no-incoming-trigger
- `item_bp_grinder_1` (Shredding Unit STA) — orphaned / no-incoming-trigger
- `item_bp_loader_1` (Unloader STA) — orphaned / no-incoming-trigger
- `item_bp_miner_1` (Originium Rig STA) — orphaned / no-incoming-trigger
- `item_bp_unloader_1` (Unloader STA) — orphaned / no-incoming-trigger
- `item_collection_frag` (Æther Manifest Shard) — orphaned / no-incoming-trigger
- `item_e1m1_treasure` (TEMP: Super Valuable Cargo) — orphaned / no-incoming-trigger
- `item_factech_proc_unlock` (Assembly Station Access) — orphaned / no-incoming-trigger
- `item_grid` (Bag Slot) — orphaned / no-incoming-trigger
- `item_log_router` (Allocator) — orphaned / no-incoming-trigger
- `item_minepoint_iron_ore` (Oriron Ore Mining Spot) — orphaned / no-incoming-trigger
- `item_minepoint_originium_ore` (Originium Ore Mining Spot) — orphaned / no-incoming-trigger
- `item_minepoint_quartz_sand` (Krystallite Mining Spot) — orphaned / no-incoming-trigger
- `item_paper_001_01` (Torn Safety Warning) — orphaned / no-incoming-trigger
- `item_paper_001_02` (Letter) — orphaned / no-incoming-trigger
- `item_paper_002_01` (Bloodied Note I) — orphaned / no-incoming-trigger
- `item_paper_002_02` (Bloodied Note II) — orphaned / no-incoming-trigger
- `item_paper_002_03` (Wrinkled Note) — orphaned / no-incoming-trigger
- `item_plant_bbflower_seed_1` (Aketine Seed) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_1` (Glowderma Mycelia) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_2` (Hemoderma Mycelia) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_3` (Alboderma Mycelia) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_4` (Slatecap Spores) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_5` (Rockcap Spores) — orphaned / no-incoming-trigger
- `item_plant_mushroom_seed_6` (Coppercap Spores) — orphaned / no-incoming-trigger
- `item_plant_orgplant_seed_1` (Vitroleaf Rhizome) — orphaned / no-incoming-trigger
- `item_plant_orgplant_seed_2` (Vitrolotus Rhizome) — orphaned / no-incoming-trigger
- `item_plant_orgplant_seed_3` (Vitrolily Rhizome) — orphaned / no-incoming-trigger
- `item_plant_tundra_insect_powder_1` (Glowbug Powder) — orphaned / no-incoming-trigger
- `item_plant_tundra_insect_powder_2` (Flintbug Powder) — orphaned / no-incoming-trigger
- `item_port_filter_1` (Filter Unit) — orphaned / no-incoming-trigger
- `item_port_power_gate_1` (Sector Relay Tower) — orphaned / no-incoming-trigger
- `item_port_power_port_1` (Relay Coil) — orphaned / no-incoming-trigger
- `item_port_power_terminal_1` (Relay Coil) — orphaned / no-incoming-trigger
- `item_port_soil_1` (Soil) — orphaned / no-incoming-trigger

### Mail (18 без привязки, показаны первые 40)

- `cbt1_questionnaire_1` (Survey: The AIC Factory Experience #1) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_10` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_11` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_12` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_2` (Survey #3) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_3` (Survey #2) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_4` (Survey #1) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_5` (Survey #4) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_6` (Survey: The AIC Factory Experience #2) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_7` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_8` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_questionnaire_9` (Survey Completion Rewards) — orphaned / no-incoming-trigger
- `cbt1_reward_mail_1` (Special Supplies from Endfield #1) — orphaned / no-incoming-trigger
- `cbt1_reward_mail_2` (Special Supplies from Endfield #2) — orphaned / no-incoming-trigger
- `cbt1_reward_mail_3` (Special Supplies from Endfield #3) — orphaned / no-incoming-trigger
- `cbt1_reward_mail_4` (Special Supplies from Endfield #4) — orphaned / no-incoming-trigger
- `storage_cache` (Missing Items) — orphaned / no-incoming-trigger
- `storage_cache_sp` (Missing Important Items) — orphaned / no-incoming-trigger

### PRTS (20 без привязки, показаны первые 40)

- `nar_col_1` (nar_col_1) — orphaned / no-incoming-trigger
- `nar_col_10` (nar_col_10) — orphaned / no-incoming-trigger
- `nar_col_2` (nar_col_2) — orphaned / no-incoming-trigger
- `nar_col_3` (nar_col_3) — orphaned / no-incoming-trigger
- `nar_col_4` (nar_col_4) — orphaned / no-incoming-trigger
- `nar_col_5` (nar_col_5) — orphaned / no-incoming-trigger
- `nar_col_6` (nar_col_6) — orphaned / no-incoming-trigger
- `nar_col_7` (nar_col_7) — orphaned / no-incoming-trigger
- `nar_col_8` (nar_col_8) — orphaned / no-incoming-trigger
- `nar_col_9` (nar_col_9) — orphaned / no-incoming-trigger
- `nar_col_doc_endField_1` (Overview) — orphaned / no-incoming-trigger
- `nar_col_doc_endField_2` (Divisions and Departments) — orphaned / no-incoming-trigger
- `nar_col_doc_endField_3` (Engineering Division) — orphaned / no-incoming-trigger
- `nar_col_doc_organization_1` (Rhodes Island) — orphaned / no-incoming-trigger
- `nar_col_doc_organization_2` (United Workers' Syndicates of Talos II) — orphaned / no-incoming-trigger
- `nar_col_doc_talos_1` (Talos-II) — orphaned / no-incoming-trigger
- `nar_col_doc_talos_2` (Originium) — orphaned / no-incoming-trigger
- `nar_col_doc_talos_3` (Blight) — orphaned / no-incoming-trigger
- `nar_col_message_001_e1m3` (nar_col_message_001_e1m3) — orphaned / no-incoming-trigger
- `nar_col_message_2` (nar_col_message_2) — orphaned / no-incoming-trigger

### Radio (403 без привязки, показаны первые 40)

- `radio_002_dn1` ((A voice recording)) — orphaned / no-incoming-trigger
- `radio_003_findchips_1` ((Scott is looking for this chip—it's actually pretty well hidden...)) — orphaned / no-incoming-trigger
- `radio_003_findchips_2` ((Hah! Scott's chip—! Thankfully the fall didn't break it.)) — orphaned / no-incoming-trigger
- `radio_003_findchips_3` ((Scott seems to have a pretty good dorm mate.)) — orphaned / no-incoming-trigger
- `radio_e0m1_02` (After reviewing their long civilization, humanity has concluded that violence is their most effective solution.) — orphaned / no-incoming-trigger
- `radio_e0m1_03` (Fortune, wealth, glory...) — orphaned / no-incoming-trigger
- `radio_e0m1_04` (When legends fall, the world trembles with their passing.) — orphaned / no-incoming-trigger
- `radio_e0m1_05` (Death awaits for all.) — orphaned / no-incoming-trigger
- `radio_e0m1_06` (Yet we remain hopeful, having faith that people will step away, move on, and leave their suffering behind.) — orphaned / no-incoming-trigger
- `radio_e0m1_08` (You...) — orphaned / no-incoming-trigger
- `radio_e0m1_09` (Please, do not approach that tower.) — orphaned / no-incoming-trigger
- `radio_e0m1_10` (Do as I say. You can still return to...) — orphaned / no-incoming-trigger
- `radio_e0m1_11` (Various names have been inscribed upon the surrounding tombstones. Only one name—Trevor Friston, remains legible...) — orphaned / no-incoming-trigger
- `radio_e0m1_12` (Various names have been inscribed upon the surrounding tombstones—Ace, Scout, Outcast, Whitesmith, FrostNova, Atro...) — orphaned / no-incoming-trigger
- `radio_e0m1_13` (Various names have been inscribed upon the surrounding tombstones—Theresa...) — orphaned / no-incoming-trigger
- `radio_e0m1_14` (Various names have been inscribed upon the surrounding tombstones—Alina, Buldrokkas'tee, Eno, Sasha, Misha, Alex...) — orphaned / no-incoming-trigger
- `radio_e0m1_15` (Various names have been inscribed upon the surrounding tombstones—Bad Tom, Kerg, Hard Brick, Woodspoon, Seventeen, Brown Nose, Green Pea...) — orphaned / no-incoming-trigger
- `radio_e1m10_1` (That Aggelos is very strong, Endministrator. Perhaps we should upgrade our AIC tech and arm ourselves with better weapons and gear?) — orphaned / no-incoming-trigger
- `radio_e1m10q1` (It's Director Qin. She looks worried.) — orphaned / no-incoming-trigger
- `radio_e1m10q2` (Supervisor Perlica, we've detected a rift at the Hub Base. There are also signals of useful supplies within it. Sending you the coordinates.) — orphaned / no-incoming-trigger
- `radio_e1m1q1` (Perlica! You alright? Did something happen to the Endmin?) — orphaned / no-incoming-trigger
- `radio_e1m1q2` (Also, Miss Chen is already heading to your place. It's definitely her way of doing things. Fast and direct.) — orphaned / no-incoming-trigger
- `radio_e1m1q4` (More Aggeloi... We can choose to fight, or charge right through them.) — orphaned / no-incoming-trigger
- `radio_e1m1q6` (The Hub Base... I didn't expect it to end up like this.) — orphaned / no-incoming-trigger
- `radio_e1m1q9` (This is the second time such an accident has happened... I don't think this is a coincidence.) — orphaned / no-incoming-trigger
- `radio_e1m2q10_1` (The next step is to drag the Relay Tower cable to the warehouse gate.) — orphaned / no-incoming-trigger
- `radio_e1m2q10_2` (Unfortunately, standard Endfield cables are only 80 meters long. We'll have to <@qu.key>place another Relay Tower</> along the way.) — orphaned / no-incoming-trigger
- `radio_e1m2q11` (Let's open the warehouse gate.) — orphaned / no-incoming-trigger
- `radio_e1m2q5` (We'll have to fight the Aggeloi within the Base itself to reach the batteries.) — orphaned / no-incoming-trigger
- `radio_e1m2q5_1` (We have yet to fully understand what's going on at the Base. This won't be easy.) — orphaned / no-incoming-trigger
- `radio_e1m2q5_2` (Endministrator, we should first activate the <@qu.key>Tele-Protocol Point</> over there. The TP can also be used for resting.) — orphaned / no-incoming-trigger
- `radio_e1m2q5_3` (I see someone, it's probably the repair team!) — orphaned / no-incoming-trigger
- `radio_e1m2q6` (Endministrator, here are the coordinates of the batteries that need repairs. Sorry to trouble you with this.) — orphaned / no-incoming-trigger
- `radio_e1m2q7` (This is what the files mentioned. The Endministrator's signature Originium Arts... They proved to be crucial at this time.) — orphaned / no-incoming-trigger
- `radio_e1m2q8` (Repairing the batteries can restore power to the Relay Coil. But we will need <@qu.key>Relay Towers</> to transmit electricity all the way to the warehouse gate. You can find several Relay Towers over there.) — orphaned / no-incoming-trigger
- `radio_e1m2q9` (Good job, Endministrator. We'll now need to drag the electric transmission cables and connect them to the warehouse gate.) — orphaned / no-incoming-trigger
- `radio_e1m2q9_1` (Comms are back online. The repair team just gave me the latest update on the situation!) — orphaned / no-incoming-trigger
- `radio_e1m2q9_2` (Connect it to a powered Relay Tower to start transmitting electricity.) — orphaned / no-incoming-trigger
- `radio_e1m2q9_3` (That's right! That's how you do it!) — orphaned / no-incoming-trigger
- `radio_e1m2q9_4` (We still have to transmit the power to the warehouse. More Relay Towers must be set up to create a transmission line.) — orphaned / no-incoming-trigger

### Weapon (5 без привязки, показаны первые 40)

- `wpn_0015` (EF.01 Sword) — orphaned / no-incoming-trigger
- `wpn_0016` (EF.01 Great Sword) — orphaned / no-incoming-trigger
- `wpn_0017` (EF.01 Staff) — orphaned / no-incoming-trigger
- `wpn_0018` (EF.01 Lance) — orphaned / no-incoming-trigger
- `wpn_0039` (Worn Replica T-a Staff) — orphaned / no-incoming-trigger

