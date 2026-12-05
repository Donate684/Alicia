# Evidence-аудит условий квестов и сюжетных разрывов (2026-12-01)

Источники фактов:
- `Alicia/docs/audits/mission-entries/source/*.json` и `*.tail` (оригинальные экспорты миссий, соответствующие `extracted/gameplay/mission/`)
- `Alicia/docs/audits/mission-sequence/episode-source/episode_mai_2.json` и `episode_mai_2.tail`
- `Alicia/assets/config/missions_catalog.json`, `Alicia/assets/config/level_data/map01_lv002*.json`, `map01_lv006*.json`
- `extracted/gamedata/levelconfig/map01_lv006/map01_lv006_lv_data_sub_e2m7.json`
- `extracted/luascripts/gameplay/factoryuihelper.lua`, `extracted/luascripts/ui/panels/submititem/submititemctrl.lua`
- `Alicia/docs/proto_reference.rs`

---

## 1. Фикс AND `CombineCondition` для предметов (`mission_mai_e1m9_q#6049a2`)

- **Причина бага**: `EvaluateItemConditionValue` в `Alicia/src/Alicia.Server/Game/MissionManager.WorldConditions.cs` при встрече `CombineCondition` возвращала результат первого дочернего условия, давшего ненулевой `int?`, передавая его как значение корня в `ApplyObjectiveOps` без сохранения дочерних `ConditionId` в `obj.Values` и без пересчёта через `RecomputeComposite`. Для `mission_mai_e1m9_q#6049a2` (`5c8bb174`, `({0} and {1} and {2} and {3} and {4})`) выполнение первого условия (`item_originium_ore >= 50`) сразу превышало порог корня (`5`) и преждевременно завершало квест.
- **Исправление**:
  - `EvaluateItemConditionsOnce` делегирует в `EvaluateMatchingConditions` -> `CollectConditionValues`, оценивая все листовые `PlayerHasItem` / `PlayerHasItemInItemBag` / `DepotHasItem` и передавая изменённые листовые `ConditionId` в `ApplyObjectiveOps`.
  - `EvaluateItemConditionValue` для каждого листа проверяет `CheckItemCompare(count, target, cond.CompareOp ?? 0)`: при `met == true` возвращает `Math.Max(capped, RequiredConditionCount(cond))`, при `met == false` — `Math.Min(capped, Math.Max(0, RequiredConditionCount(cond) - 1))` (чтобы строгие сравнения вроде `CompareOp = 2` (`>`) в `mission_msc_e1m7_q#4` на границе `5000 > 5000` не засчитывались как выполненные в `RecomputeComposite`).
  - `ApplyObjectiveOps` сохраняет каждый дочерний `ConditionId` в `obj.Values` и пересчитывает корень через `RecomputeComposite` (для AND — число выполненных дочерних узлов, для OR — `1` если выполнен хотя бы один).
  - Убрано устаревшее предупреждение про short-circuit из `StoryIntegrityChecks.cs` и статус `AutoSkipRisk` в `StoryWalkthroughPlan.cs`; добавлены тесты в `CompositeObjectiveTests.cs`.

---

## 2. Проверка `KillSpecificEnemy` в `mission_mai_e1m7_q2`

- **Факты в каталоге и `level_data`**:
  - `mission_mai_e1m7_q2` (`f62f118a`) в `Alicia/src/Alicia.Server/Data/kill-condition-evidence.json` (по `mission_mai_e1m7.tail`): `TargetIds = [959, 960, 961, 962, 963, 964, 965, 482]`, `TargetInt = 5`, `CompareOp = 3` (`>=`), `SceneId = "map01_lv002"`.
  - В `Alicia/assets/config/level_data/map01_lv002_lv_data.json` реально размещены ровно 5 врагов этого лагеря (координаты `121..138, 37, 243..249`): `482`, `959`, `960`, `964`, `965` (`DefaultHide = false`). ID `961`, `962`, `963` отсутствуют во всех `map01_lv002*.json` и в `extracted/gamedata/levelconfig/map01_lv002/` (в оригинальном списке кандидатов остались 8 слотов при 5 фактических спавнах и пороге 5).
- **Поведение в сервере и тестах**:
  - `RequiredConditionCount` (`MissionManager.Conditions.cs:294-296`) и `GetRequiredObjectiveTargetCount` (`MissionManager.Requirements.cs:205-210`) используют `TargetInt = 5` (приоритетнее длины `TargetIds`).
  - `MissionRouteTests.RestoredRoute_RequiresRealEarlyKills_BossSurvivorsChestExit_ThenAcceptsNextMission` проверяет убийство именно 5 существующих врагов `[482, 959, 960, 964, 965]`: 4 убийства оставляют `q2` в Processing, 5-е завершает `q2` и переводит в `q3`.
  - **Вывод**: квест **не софтлочится на 5/8** в runtime; фейковые враги или правки `KillSpecificEnemy` не требуются. (Прим.: `StoryIntegrityChecks.cs:207-209` по-прежнему отдельно перечисляет `961, 962, 963` как отсутствующие на карте, хотя фактических целей `5 >= TargetInt(5)` достаточно.)

---

## 3. Evidence-аудит сюжетных разрывов и контрактов

### a) Оригинальная структура `mission_mai_e2m9`, `e2m6`, `e2m7`, `e2m8`

1. **Почему отсутствует прямой переход `NextMissions` после `e2m9`**:
   - По `episode_mai_2.json` и `episode_mai_2.tail`:
     - `mission_mai_e2m5` (`requirePrev=1`, `isLastMission=0`, `acceptCondition=CheckPlayerInMap(dc55ee8b, map01_lv006)`).
     - `mission_mai_e2m9` (`requirePrev=1`, **`isLastMission=1`**, `acceptCondition=-2`). Флаг `isLastMission=1` и отсутствие `NextMissions` связаны с тем, что `e2m9` — точка ветвления по `SucceedId` (`CheckMissionSucceedId`), а не линейный переход:
       - `mission_mai_e2m7` (`requirePrev=0`, `isLastMission=0`, `acceptCondition rid=1003`): `CombineCondition(6af4b1f6, "{0} or {1}")` = **`CheckMissionSucceedId(d0f6b274, mission_mai_e2m9, succeedId=1)` OR `CheckMissionState(431b9795, mission_mai_e2m6, 3)`**.
       - `mission_mai_e2m6` (`requirePrev=0`, `isLastMission=0`, `acceptCondition rid=1004`): `CombineCondition(637a6809, "{0} or {1}")` = **`CheckMissionSucceedId(249a2639, mission_mai_e2m9, succeedId=0)` OR `CheckMissionState(74763cf4, mission_mai_e2m7, 3)`**.
       - `mission_mai_e2m8` (`requirePrev=1`, `isLastMission=1`, `episodeInfo.endMissionId="mission_mai_e2m8"`, `endMode=2`) идёт в `episode_mai_2` сразу после `e2m7`.
   - Кроме того, у `e2m6` и `e2m7` есть внутренние hidden-наблюдатели за завершением парной ветки: `mission_mai_e2m6_q#fae685` (`CheckMissionState(mission_mai_e2m7, 3)`) и `mission_mai_e2m7_q#b2db97` (`CheckMissionState(mission_mai_e2m6, 3)`).
2. **Структура `mission_mai_e2m9` (вход `q#634bd2`) и `EnterMissionAreaId`**:
   - `mission_mai_e2m9_q#634bd2`: `isHidden=0, autoSucceed=1, reason=4, nextHiddenQuestNum=3, enterMissionAreaId=""`, `objectiveList=[]`, `clientActionMap`: нет.
   - 4 остальных квеста миссии:
     - `mission_mai_e2m9_q#473cbd` (`isHidden=0, reason=4, enterArea=""`, obj: `CheckTalkFinish(dlg_e2m9q1)`).
     - `mission_mai_e2m9_q#d11590` (`isHidden=1, reason=4, enterArea=""`, obj: `CheckTalkFinish(dlg_e2m9q2)`).
     - `mission_mai_e2m9_q#1b7afe` (`isHidden=1, reason=4, enterArea="chenTalk", areaLevel="map01_lv006"`, obj: `CheckTalkFinish(dlg_e2m9q1)`, `clientActionMap`: `StopWave -> StartDialogAction(dlg_e2m9q1) -> BlackScreen -> TeleportToPosition -> StartWave`).
     - `mission_mai_e2m9_q#1c1c03` (`isHidden=1, reason=4, enterArea="pelicaTalk", areaLevel="map01_lv006"`, obj: `CheckTalkFinish(dlg_e2m9q2)`, `clientActionMap`: `StopWave -> StartDialogAction(dlg_e2m9q2) -> BlackScreen -> TeleportToPosition -> StartWave`).
   - В `Alicia/assets/config/level_data/map01_lv006_lv_data_sub_e2m9.json` присутствуют оба триггера (`120012` `chenTalk`, `120011` `pelicaTalk`) и NPC Chen (`120001`), Perlica (`120002`).
3. **`e2m6`, `e2m7`, `e2m8` — где находятся `EnterMissionAreaId` и разрыв в `level_data`**:
   - `mission_mai_e2m6`: вход `q#7dfd17` (`hidden=0, reason=4, nextHidden=1, enterArea="", obj=0`); области `61`, `62`, `68`, `63`, `yuanshi`, `65`, `69`, `CaveBattle`, `pass`, `67`, `WarningRadio`, `BatteryRadio2` прописаны на следующих видимых/скрытых квестах, и все 15 `int_mission_area_box` присутствуют в `map01_lv006_lv_data_sub_e2m6.json`. (Этапы `q#c26c4d` `CombineCondition`, `q#310b32` `dlg_e2m6q4`, `q#a32515` `is_opened`, `q#d4a60c` `is_broken`, `q#8a2025` `ReachDestination(66)`, `q#ce7a91` `30003.DialogFinished`, `q#fae685` `CheckMissionState(e2m7)` не используют `EnterMissionAreaId`.)
   - `mission_mai_e2m7`: вход `q#ef95dc` (`hidden=0, reason=4, nextHidden=1, enterArea="", obj=0`); области `1`, `talk1`, `2`, `3`, `up`, `gaotai`, `4`, `battle`, `6`, `5`, `hidden5` заданы на следующих квестах, НО **`Alicia/assets/config/level_data/map01_lv006_lv_data_sub_e2m7.json` пустой (`0` interactives)**, тогда как **`extracted/gamedata/levelconfig/map01_lv006/map01_lv006_lv_data_sub_e2m7.json` содержит все 12 областей** (`60000..60031`).
   - `mission_mai_e2m8`: входы `q#000` (`reason=0, obj=0`) и `q#default` (`reason=3, nextHidden=9, obj=0`); области `mission_mai_e2m8_q001`, `q0`, `q1`, `q11`, `q002`, `q0_1..q0_4`, `q21..q24` находятся на дочерних квестах (и все 14 `int_mission_area_box` есть в `map01_lv006_lv_data_sub_e2m8.json`). Этапы `q#1.5` (`30011.Fmv_1_Used`), `q#2` (`KillSpecificEnemy 30311`), `q#3` (`30011.Fmv_3_Used`), `q#4` (`dlg_e2m8q2`) используют условия вместо `EnterMissionAreaId`.

---

### b) `Hidden=true` 0-objective квесты в `e1m1..e1m5`, `e1m8`, `e2m1..e2m5`

Всего в этих 11 миссиях **47** квестов с `Hidden=true` и `Objectives.Count == 0` (в `e2m4` — `0`; 5 hidden-алиасов принадлежат отдельной записи `mission_e2m4`). Из них **35** напрямую активируются текущим `ResolveLinkedHiddenQuests` при `NextHiddenQuestNum > 0` родителя (помечены `[NextH -> <parent>]`) и остаются в `CurQuests` (`QuestState=2`) до конца миссии.

#### С `clientActionMap` (44 квеста: радио / камера / диалог / блокировка управления)

- **`mission_mai_e1m1`** (4, в текущем `ResolveLinkedHiddenQuests` активируются все 4):
  - `q#31` `[NextH -> q#3]`: `PlayRadio(radio_e1m1q9)`
  - `q#41` `[NextH -> q#4]`: `PlayRadio(radio_e1m1q1)`
  - `q#51` `[NextH -> q#5]`: `PlayRadio(radio_e1m1q4)`
  - `q#61` `[NextH -> q#6]`: `PlayRadio(radio_e1m1q6)`
- **`mission_mai_e1m2`** (7):
  - `q#70h1` (`area=ma_e1m2_02`, `reason=1`) `[NextH -> q#705]`: `PlayRadio(radio_e1m2q5_3)`
  - `q#80h1` `[NextH -> q#80]`: `WaitForSeconds -> PlayRadio(radio_e1m2q9_1)`
  - `q#90h1` `[NextH -> q#90]`: `PlayRadio(radio_e1m2q9_5)`
  - `112h1` `[NextH -> q#112]`: `PlayRadio(radio_e1m2q9_2)`
  - `112h3` (`NextH -> q#112h2`, hidden-цепочка): `PlayRadio(radio_e1m2q9_3) -> PlayRadio(radio_e1m2q9_4) -> PlayRadio(radio_e1m2q10_1)`
  - `q#114h1` `[NextH -> q#114]`: `PlayRadio(radio_e1m2q10_2)`
  - `q#113h2` (не связывается текущим `ResolveLinkedHiddenQuests`): `WaitForSeconds -> BlendToCamera`
- **`mission_mai_e1m3`** (1):
  - `q#8.2` (`area=doorFront01`, `reason=3`) `[NextH -> q#8]`: `PlayRadio(radio_e1m3q9_004)`
- **`mission_mai_e1m4`** (7, все 7 связываются через `NextHiddenQuestNum > 0`):
  - `q#4-1` `[NextH -> q#4]`: `PlayRadio(radio_e1m4q4)`
  - `q#5-1` (`area=ma_e1m4_landbreaker_fight2`, `reason=1`) `[NextH -> q#5]`: `PlayRadio(radio_e1m4q5)`
  - `q#5-2` (`area=ma_e1m4_landbreaker_fight`, `reason=1`) `[NextH -> q#5]`: `PlayRadio(radio_e1m4q5)`
  - `q#6-1` `[NextH -> q#6]`: `PlayRadio(radio_e1m4q6)`
  - `q#8-2` `[NextH -> q#8]`: `PlayRadio(radio_e1m4q8_2)`
  - `q#9-2` `[NextH -> q#9]`: `PlayRadio(radio_e1m4q9) -> WaitForSeconds -> PlayRadio(radio_e1m4q9_2)`
  - `q#13-1` `[NextH -> q#13]`: `WaitForSeconds -> PlayRadio(radio_e1m4q13)`
- **`mission_mai_e1m5`** (5 с `clientActionMap`):
  - `q#5-1` `[NextH -> q#5]`: `PlayRadio(radio_e1m5q5)`
  - `q#8-1` (`area=ma_e1m5_tothehole`, `reason=1`) `[NextH -> q#8]`: `PlayRadio(radio_e1m5q6)`
  - `q#10-1` `[NextH -> q#10]`: `PlayRadio(radio_e1m5q10) -> PlayRadio(radio_e1m5q11_1)`
  - `q#10-3` `[NextH -> q#10-2]`: `SetEnablePlayerMove -> SetEnablePlayerAction -> BlendToCamera -> SetEnablePlayerMove -> SetEnablePlayerAction`
  - `q#10-4` `[NextH -> q#10-2]`: `PlayRadio(radio_e1m5q11_2)`
- **`mission_mai_e1m8`** (3):
  - `q#da1350` `[NextH -> q#5beb88]`: `PlayRadio(radio_e1m8q5_001)`
  - `q#95bcca` (не связывается текущим `ResolveLinkedHiddenQuests`): `WaitForSeconds -> PlayRadio(radio_e1m8q10_001)`
  - `q#2` (`area=ma_e1m8_2ndfloor`, `reason=3`; area-start): `PlayRadio(radio_e1m8q1_004)`
- **`mission_mai_e2m1`** (7):
  - `q#1-2` `[NextH -> q#1]`: `PlayRadio(radio_e2m1q26)`
  - `q#3-1` `[NextH -> q#3]`: `PlayRadio(radio_e2m1q3_1)`
  - `q#6-1` `[NextH -> q#6]`: `PlayRadio(radio_e2m1q6)`
  - `q#11-1` `[NextH -> q#11]`: `PlayRadio(radio_e2m1q11)`
  - `q#e14b66` `[NextH -> q#16]`: `PlayRadio(radio_e2m1q16)`
  - `q#22-1` `[NextH -> q#22]`: `WaitForSeconds -> PlayRadio(radio_e2m1q28)`
  - `q#21-1` (не связывается текущим `ResolveLinkedHiddenQuests`): `PlayRadio(radio_e2m1q27)`
- **`mission_mai_e2m2`** (4 с `clientActionMap`):
  - `q#2_5` `[NextH -> q#2_1]`: `PlayRadio(radio_e2m2q5_001)`
  - `q#5_44` `[NextH -> q#5_4]`: `PlayRadio(radio_e2m2q9_010)`
  - `q#7_55` (не связывается): `PlayRadio(radio_e2m2q9_014)`
  - `q#0_2` (восстановлена связь с `q#0_1`): `PlayRadio(radio_e2m2q1_001)`. [Проверка входа в Институт](RESEARCH_ARRIVAL.md#entrance-radio)
- **`mission_mai_e2m3`** (2, не связываются `ResolveLinkedHiddenQuests`):
  - `q2_1`: `PlayRadio(radio_e2m3q2)`
  - `q4_91`: `PlayRadio(radio_e2m3q5_2)`
- **`mission_mai_e2m5`** (4):
  - `q#0401` `[NextH -> q#04]`: `PlayRadio(radio_e2m5q6)`
  - `q#0451` `[NextH -> q#045]`: `PlayRadio(radio_e2m5q15)`
  - `q#0901` `[NextH -> q#09]`: `RaiseLevelEvent(stop_wave_event) -> StartDialogAction(dlg_e2m5q4) -> RaiseLevelEvent(start_wave_event) -> WaitForSeconds -> PlayRadio(radio_e2m5q12)`
  - `q#075` (не связывается): `PlayRadio(radio_e2m5q10)`

#### Чисто пустые / служебные (`clientActionMap` отсутствует — 3 квеста)

- `mission_mai_e1m5_q#1-2` `[NextH -> mission_mai_e1m5_q#1]`: `trigger=1, auto=True, obj=0, clientActionMap=NONE`.
- `mission_mai_e1m5_q#2-1` `[NextH -> mission_mai_e1m5_q#2]`: `trigger=1, auto=True, obj=0, clientActionMap=NONE`.
- `mission_mai_e2m2_q#5_1` (не связывается): `trigger=1, auto=True, obj=0, clientActionMap=NONE`.

---

### c) Контракты клиента для `CheckQuestSubmitItem` и `OnBuildingPanelOpen`

1. **`CheckQuestSubmitItem`** (`mission_mai_e1m10_q#21`, `ConditionId=5523da52`, `SubmitId="submit_e1m10_stolenitems_1"`):
   - **Цепочка на клиенте**:
     - `dlg_e1m10q1.json` (node `$id=5`, `DialogTreeOpenUINode`) открывает панель `SubmitItem` с `param = { "submitId": "submit_e1m10_stolenitems_1", "questId": "mission_mai_e1m10_q#21" }`.
     - `extracted/luascripts/ui/panels/submititem/submititemctrl.lua:184-186` вызывает `GameInstance.player.inventory:SubmitItem(submitId, questId, objId, ...)`.
     - Клиент отправляет **`CsSceneSubmitItem`** (CmdId **`105`**, `proto_reference.rs:1658-1681, 7911`):
       - `submit_id = "submit_e1m10_stolenitems_1"`
       - `submit_item_list` = 4 квестовых предмета из `Alicia/assets/tables/Item.json:18903-19040` (`item_quest_e1m6_drug`, `item_quest_e1m6_tool`, `item_quest_e1m6_battery`, `item_quest_e1m6_needle`, по `1`)
       - `source_type = 1` (`SubmitSourceType.Mission`, `proto_reference.rs:7286`)
       - `submit_source_param.mission = SubmitSourceParamMission { quest_id = "mission_mai_e1m10_q#21" }`.
     - Далее диалог `dlg_e1m10q1.json` (node `$id=6`) проверяет `CheckQuestState("mission_mai_e1m10_q#21") == 2` (или завершение квеста).
   - **Нужен ли серверный evaluator?** **Да.** Сейчас `WorldInteractionHandler.HandleSubmitItemAsync` (`WorldInteractionHandler.cs:384-480`) обрабатывает `SourceType == 2` (`Interactive`), списывает предметы и вызывает только `EvaluateAndNotifyItemConditionsAsync`, не оценивая `CheckQuestSubmitItem` при `SourceType == 1` (`Mission`). (Примечание: в `Alicia.Core/Network/GameEnums.cs:176-179` `SubmitSourceType` объявлен как `Mission=0, Interactive=1`, что расходится с `proto_reference.rs:7284-7288` `NoneA06d=0, Mission=1, Interactive=2` — обработчик должен сверяться со значением `1` для `Mission`.)

2. **`OnBuildingPanelOpen`** (`mission_mai_e1m5_q#5` `ConditionId=5919fb27`, `mission_mai_e1m9_q#5dcc0d` `ConditionId=fdfccbc7`, также `mission_fac_e2m1#15` `c209f4ed`):
   - **Цепочка на клиенте**:
     - `extracted/luascripts/gameplay/factoryuihelper.lua:196, 200` при открытии панели постройки вызывает `CS.Beyond.Gameplay.Conditions.OnBuildingPanelOpen.Trigger(panelBuildingDataId, true/false)`.
     - Клиент сам вычисляет UI-условие и отправляет **`CsUpdateQuestObjective`** (CmdId **`315`**, `proto_reference.rs:1758`), который сервер уже принимает в `QuestSyncService.HandleUpdateQuestObjectiveAsync` -> `MissionManager.ApplyObjectiveOps`. (Дополнительно при открытии панели фабричной постройки клиент может отправлять `CsFactoryHsFb`, что не заменяет `CsUpdateQuestObjective`; выполнение `5919fb27` через клиент уже подтверждалось в `STORAGE_SUPPLIES.md`.)
   - **Нужен ли серверный evaluator?** **Нет.** Условие чисто клиентское (`UIManager:Open`), серверная оценка не нужна (достаточно существующего `CsUpdateQuestObjective` / `ApplyObjectiveOps`; в `StoryIntegrityChecks.SupportedConditionTypes` отсутствует только запись о том, что это клиентское условие, из-за чего аудит помечает его как "no server evaluator").
