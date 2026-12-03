# Актуальная карта восстановления Alicia

Обновлено 2 декабря 2026. Это навигатор по текущей реализации и ограничениям.
Правила работы определяет [AGENTS.md](../../AGENTS.md), последнюю задачу и проверки —
[CONTINUE_STORY.md](../CONTINUE_STORY.md). Старые разделы передачи — история изменений:
их координаты, статусы и числа тестов могут быть заменены более новыми записями.


## Состояние после завершения Face the Gorge

В баг-репорте от 2 декабря 2026 года сервер засчитал победу над Триангелом, финальную катсцену и диалог. Face the Gorge сохранена завершённой. Каталог отмечает её последней основной миссией главы. Серверный фикс снимает отслеживание при завершении и при загрузке старого сохранения. Последняя проверка сервера: 591 тест, оба smoke-теста и три синтетических сценария прошли. Запись с финальным диалогом повторена без ошибок обработчиков.

### Открытые задачи

- **Проверка в клиенте.** Подтвердить появление и атаки призванных помощников Триангела, дальний старт волн и возврат после попадания, исчезновение коллизии разрушенной стены и снятие строки завершённой миссии после загрузки. Серверные тесты и повтор записей подтверждают состояние и пакеты.
- **Скрытый этап Face the Gorge.** У q#002 есть исходное радиодействие, но зона mission_mai_e2m8_q002 и место запуска в цепочке не подтверждены. Девять других скрытых целей прибытия включены по восстановленной связи с q#default.
- **Аудит финальной миссии.** Проверка маршрута помечает отсутствие исходящего ребра из q#4 как риск зависания. Для этой миссии это ложное срабатывание: IsLastMission=true и NextMissions пуст в каталоге, а запись подтверждает завершение. Учесть явный финал главы при развитии аудитора.
- **Воспроизведение записей.** Сценарии из audits/chasm-wave-source и audits/old-mines-entry-source проверяют реальные локальные ZIP по их SHA256. Для повторения на другой машине нужен тот же архив и путь к нему. Синтетические сценарии в tests/Scenarios доступны без этих архивов.
- **Границы реализации.** Призыв реализован для двух зафиксированных шаблонов помощников Триангела. Связи запуска контроллеров волн и части скрытых целей восстановлены по исходным данным и проверены на записях. Общая поддержка произвольных призывов и выполнение клиентских продолжений скриптов требуют отдельных контрактов.

## Волны Анхора и границы триггеров

В Chasm радиус обычной загрузки по центру пропускал вход в большую зону ритма. Для активных исходных сценариев с OnMusicBeatEvent и OnSafeZoneScanHit добавлены ссылки графа на объекты int_gameplay_anchorwave и int_gameplay_anchorwave_securityzone своего владельца. Подробности и координаты в CONTINUE_STORY.md; сценарий проверки в audits/chasm-wave-source/wave-radius.scenario.json.

## Последнее: зависимости сценария вне AOI и точка возврата — 2 декабря 2026

Общий resolver исходных TeleportToPosition/GetTargetPropertyVector3 сохраняет int_save_group активных владельцев и core bool-getter зависимости вне AOI, с21before37. Nativezero return использует unique source vector property; ambiguityfailclosed. Отдельный reviewed startup e2m7 approach исправляет поздний quest gate; не общая автоактивация encounter scripts. Source/property/realRPC proof и ограничения: [разбор](../audits/CHASM_WAVE_PHASE_AND_RETURN.md). Клиентская проверка ранних волн/возврата pending.

## Последнее: волны Chasm/Анхор30164 — 2 декабря 2026

Восстановлен actual interactivebool getter во всех обычных quest/scene/proximity startup paths. Узкая source-hash projection исправляет уже ошибочный UsedTrue только у живого включённого core30164/30002 без признаков завершения. Native MusicBeat/SafeZone/damage/return исходные; assistant не симулирует волны и не завершает квест. [Разбор](../audits/CHASM_WAVE_STARTUP.md). User Hot Reload+movement; клиентская проверка pending.

## Последнее: общее правило входа для обеих веток — 2 декабря 2026

Распознавание reciprocal mission-state monitors из исходных JSON/tail покрывает e2m6 и e2m7 без списка runtimequest-ID. Source NotEqual1 сохранён через embedded evidence; catalog/shared defaults не изменены. Hidden-link — явно reconstructed policy, а не полный исходный server graph. Следующие реальные цели требуют обычного прохождения. [Разбор](../audits/BRANCH_ENTRY_GATE.md).

## Последняя проверка: вход e2m6 — 2 декабря 2026

Пустой7dfd17 восстановлен через существующий source-verified entry mechanism. Следующая цель600efc/area61 и hidden e2m7-monitor остаются незавершёнными. Strict231-input replay PASS, live saves не трогали. Hidden-связь явно reconstructed. Нужны user Hot Reload + движение/reconnect для визуальной проверки. [Разбор](../audits/OLD_MINES_ENTRY.md).

## Что прочитать при входе в проект

1. `../AGENTS.md` в корне workspace направляет в канонический `Alicia/AGENTS.md`.
2. Для gameplay сначала прочитать начало `CONTINUE_STORY.md`, затем эту карту.
3. По нужной подсистеме открыть аудит из таблицы ниже. Прочитать ограничения,
   происхождение данных и последние исправления, а не только заголовок «FIXED».
4. Для новой ошибки перечитать свежие логи/дамп: текущая игра может уже уйти дальше.
   Последний приложенный скриншот не заменяет актуальное состояние сессии.

## Текущая точка передачи

Новейшие изменения от 2 декабря 2026 — **археология контента, аудит условий/разрывов и жизненный цикл NPC**:
- В `Alicia.Inspect` добавлены команды `content-audit`, `discover` и `npc-lifecycle` (154 NPC, из них 106 `defaultHide=true`: `DefaultVisible` 48, `ScriptControlled` 5, `QuestTrackingOrPublicDialog` 43, `ReconstructedPopulationActive` 9, `ReconstructedAmbiguousOrSkipped` 6, `UnownedNoSignal` 43). Отчёт: [NPC_LIFECYCLE.md](../audits/npc-lifecycle/NPC_LIFECYCLE.md).
- В `EntityDemandAndJournalTracker` (`EntityVisibilityTracker` / `QuestSyncService.RefreshQuestDemands`) разделены временная квестовая видимость (`QuestDemands`) и постоянный `RevealedEntities`, чтобы квестовые NPC с `defaultHide=true` скрывались по завершении квеста. `ReconstructedPopulation.TryDisambiguate` разрешает дубликаты по `[JsonIgnore] LvEntityBase.SourceFile` и ближайшим `mission-area`.
- Исправлен AND `CombineCondition` для предметов (`MissionManager.WorldConditions.cs`, `mission_mai_e1m9_q#6049a2`); `GameEnums.SubmitSourceType` приведён к `proto_reference.rs` (`None=0, Mission=1, Interactive=2`), добавлена сдача `CheckQuestSubmitItem` в `WorldInteractionHandler.HandleSubmitItemAsync`; клиентские `OnBuildingPanelOpen` / `OnFacChooseItemInUnloader` выделены в `StoryIntegrityChecks.ClientReportedConditionTypes`.
- Восстановлены 12 областей `map01_lv006_lv_data_mission_areas_e2m7.json`, переходы `e2m9 -> e2m6/e2m7 -> e2m8` (`ResolveNextMissionId`), проверка `TrunkIdList` (`IsConfirmedChoiceDialog` для `dlg_e2m9q1_002`/`dlg_e2m9q2_002`) и закрытие `IsVerifiedEmptyHidden` для 3 подтверждённых пустых скрытых квестов. [Разбор](../audits/STORY_CONDITION_AND_GAP_AUDIT.md).
- Требуются закрытие `Alicia.App`, полная пересборка решения (так как менялся `Alicia.Core/Network/GameEnums.cs`) и пользовательская проверка в игре.

Предыдущая задача — двери выхода30472 после верхнейconsole30471. Свежий2740b32c
подтверждаетactual94/is_onTrue иq18, ноowner30007Enabled/doorOpenedFalse.
Reviewed pure-resume projection source37..40 восстанавливает3двери иterminal,
сbatchsaveдо49/28, безcamera/ownerstart/questcredit. Сохранённого нажатия хватает.
UserHotReload+movement/reconnect, actualdoorcollision пока не подтверждена.
[Разбор](../audits/OBSERVATION_POST_DOORS.md).

Предыдущий участок завершён пользователем: «всё работает считаем всё завершённым
дебаг сборка пускай будет». Волны с уроном/возвратом и сценарий у ядра работают
в текущем клиенте; не дублировать их серверным replay и не требовать новых тестов.
Актуальная диагностическая DLL E49DBA4A встроена в Alicia.ClientPatch и оставлена
установленной по явной просьбе.7Rusttests/release/install readback прошли;
version.dll/i18n/saves не менялись. Hash/rollback:
[manifest](../audits/anchor-core-source/clientpatch-diagnostics.json).
Это подтверждение текущего участка, не всех веток/карт. Более ранние ограничения
и source-only находки сохраняются отдельно.

Предыдущая задача — невидимое ядро30462/e2m5/q14. СерверVisible/alive/is_onTrue,
ноowner30001Enabled/noShapes. ReviewedSHA-bound startup допускает только actual
unusedcore и передаёт реальныйboolprovider, чтобы не выбрать UsedTruecutscene.
37Active безquestcredit/teleport; не общий force-start владельцев/respawn.
UserHotReload+movement/reconnect, клиентская модель ещё требует подтверждения.
[Разбор](../audits/ANCHOR_CORE_STARTUP.md).

Предыдущая задача — стена21599 у observation post. Source20026 проверяетswitch
20022.isDone (ужеTrue в свежемb50bea52), не смертьядра. Bounded source-derived
hide-only projection снимает6ownedбарьеров при flagTrue/ownerActive без replay
header/dialog/quest. Сохранение до22, idempotent, IOrollback. Нужны userHotReload
и движение/reconnect; фактический collider клиентом пока не подтверждён.
[Разбор](../audits/SWITCH_BARRIER_OPENING.md).

Предыдущая задача — первая меткаe2m5/q02 наmap01_lv006. В sparse-серверном экспорте
отсутствовала21исходная область; добавлены ONLYoriginalmission-area records из
retained gamedata/levelconfig, без scripts/NPCs/замены карты. Все19destinationUID
теперь uniquely связаны. Реальное движение у первой метки завершаетq02 и
открываетq03 incomplete. Вся дальнейшая цепочка не сертифицирована.
Нужны пользовательские Hot Reload и вход в метку/reconnect; откат не требуется.
[Разбор](../audits/FINAL_MAP_MISSION_AREAS.md).

Предыдущая задача — очередность Blighted Path: reviewed main01/05/10/20/40/45/50,
с обязательным боем3врагов ДО actualmap01_lv006 и next=e2m5 по исходному
map acceptance. Пользователь сам откатывает save наq40 или раньше; lateq45
и старыйq50 автоматически не мигрируют/не получают kills. Hot Reload и
повторная проверка в игре — пользователю. [Разбор](../audits/BLIGHTED_PATH_ORDER.md).

Предыдущая задача — переход после босса Research Center: реальная смерть40281
завершает q25, но сервер застревал на nonblocking radio q26. Reviewed terminal
q26 теперь завершает e2m3 и открывает e2m4 / Keep going down the road, сохраняя
настоящее условие следующей области. Exact sole-main q26 восстанавливается при
обычном scene load на исходной карте. Нужны пользовательские Hot Reload+reconnect
и проверка нового HUD. [Разбор](../audits/RESEARCH_BOSS_COMPLETION.md).

Предыдущая задача — расход цветов при улучшении навыков: старый45 лишь повышал ранг. Добавлены
исходные Character.skillLevelUp costs, проверки бюджета и сохранение до101/70/84.
Пелика3→4 требует38 материалов,1 цветок и307gold за каждый навык. Старые ранги
не откатываются и не оплачиваются задним числом. Нужны пользовательский
Hot Reload и проверка следующего доступного улучшения.
[Разбор](../audits/CHARACTER_SKILL_COSTS.md).

Предыдущая задача: после dlg_e2m2q11 сервер включал пустой q1_3 вместо завершения Peripheral Park.
Подготовлена reviewed terminal boundary и узкое восстановление exact sole-main
legacy-этапа на map01_lv005. Следующая e2m3 открывает реальную цель
Enter the Research Center (q1/ma_e2m3_01), без телепорта/пропуска области.
Нужны пользовательские Hot Reload+reconnect и проверка нового HUD.
[Разбор](../audits/PERIPHERAL_PARK_COMPLETION.md).

Предыдущая проблема Peripheral Park: после включения владельца30003 пользователь смог убить двух
врагов, но получил0/4. Новый отчёт0c5438ca/105145 содержит обе реальные87,
dead=true и по-прежнемуfalse у30038Dead/30041Dead. Добавлен ограниченный
producer объявленных свойств из реального dead-state и сверка при reconnect.
Реконструкция основана на полном совпадении пустого владельца, типизированных
свойств, его врагов и bool-условий текущего квеста. Нужны пользовательские
Hot Reload+reconnect и проверка2/4; смерти не отменяются, враги не респавнятся.
[Разбор](../audits/PERIPHERAL_PARK_ENEMIES.md).

Предыдущая задача — взрыв хрупкой стены: в отчёте5303706f/222650 событие стены
получало только ACK. Добавлено сохранение/отправка is_brokenTrue по исходному
контракту int_destructible_union; актёр остаётся жив, состояние разрушения
применяет оригинальный animator. Повтор не повторяет эффекты. Нужна проверка
прохода через стену после HotReload+reconnect+бомбы. [Разбор](../audits/DESTRUCTIBLE_WALLS.md).
Предупреждения114 ограничены одной записью за сессию с правильным именем.
Пакеты по-прежнему записываются; сама механика возврата ещё не реализована.
[Логирование114](../audits/REPATRIATE_LOGGING.md).

Предыдущая проблема:
Камера показывала хрупкую стену и не возвращает управление.
Отчёт65199313/221811 подтверждает отсутствие запуска обучения взрывчатке после
BombTutor. Добавлен приём исходного guide_group_start_bomb1 и восстановление по
сохранённому isDone после reconnect. Нужно HotReload+перезаход и фактическое
закрытие tutorial; только затем исходный клиентский сценарий возвращает камеру.
Принудительное завершение обучения/квеста не применяется. Клиентская проверка
ещё ожидается. [Разбор](../audits/BOMB_TUTORIAL_GUIDE.md).

Предыдущая проблема:
Пользователь проверял переход Quarry → Research Center; обнаружена отдельная ошибка
появления в воздухе. Новейший исследованный отчёт —95e2a1db/220636 (не усечён):
правильное прибытие387.54/96.6/296.26 было затёрто запоздавшим движением из Quarry
506.8242/138.37622/329.5373 до конца загрузки. Подготовлен общий ACK-only guard82
на PendingTeleportOnSceneLoad; движение снова принимается после88. Проверка
клиентом ещё ожидается. Повторить реальный переход послеHotReload: reconnect
сам по себе не исправляет ранее сохранённые плохие координаты. Подробности:
[SCENE_ARRIVAL_MOVEMENT](../audits/SCENE_ARRIVAL_MOVEMENT.md).

Предыдущая задача: граница миссии и перенос башни.
Отчёт предыдущей задачи — `episode-20261130-215440-286-c188e343f5894e8aa6afeeda91ef7d31.zip`.
Он показывает `map01_lv005`, ошибочно активный старый e2m1/q002 и героя в
`395.87064 / 95.66866 / 295.18268`. После этого отчёта подготовлено исправление;
пользователь ещё не подтвердил итоговый HUD и положение башни в игре.

- Реальный вход в `map01_lv005` завершает q20 миссии `mission_mai_e2m1` и принимает/
  отслеживает `mission_mai_e2m2`. Появляется q1 новой миссии.
- Для уже застрявшего q002 есть узкое восстановление на фактической карте назначения.
  Другие ранние/параллельные этапы и неправильная карта не разрешают пропуск.
- Скрытый q0_1 новой миссии сохраняется как отдельная ветка. Привязка рассмотрена
  как реконструкция; полного исходного серверного графа переходов нет.
- Входная башня Research Center перенесена на координаты героя выше, grid396/295.
  Сохранённый node33 / actor950008 обновляется с сохранением идентичности.
- Предыдущая коррекция башни выхода из Quarry: `501.84677 / 138.65918 / 326.0889`,
  grid502/326, actor950007. Старые координаты на скале больше не использовать.

Актуальный статус проверок и сценариев фиксируется в [VALIDATION](../audits/VALIDATION.md) (отдельно по каждому этапу; клиентское подтверждение остаётся за пользователем).

## Подсистемы и важные границы

| Подсистема | Как работает и что нельзя потерять | Подробности |
|---|---|---|
| Сюжет и переходы | Порядок словаря и числовой суффикс ID не являются исходным графом. Реальные условия/диалоги/прибытие (`CheckQuestSubmitItem`, AND `CombineCondition`, `TrunkIdList`, `IsVerifiedEmptyHidden`, ветка `e2m9 -> e2m6/e2m7 -> e2m8`); reviewed routes и terminal evidence отдельно от исходного каталога. Не переносить игрока при каждом CheckPlayerInMap. | [Research arrival](../audits/RESEARCH_ARRIVAL.md), [acceptance/travel](../audits/MISSION_ACCEPTANCE_TRAVEL.md), [ownership](../audits/MISSION_ENTRY_OWNERSHIP.md), [story gaps](../audits/STORY_CONDITION_AND_GAP_AUDIT.md) |
| Видимость сущностей | AOI, Hide, смерть, владение скриптом, временный квестовый спрос (`QuestDemands` в `EntityDemandAndJournalTracker`) и постоянный `RevealedEntities` — разные состояния; `ReconstructedPopulation.TryDisambiguate` использует `LvEntityBase.SourceFile` и `mission-area`. Один серверный streamed-флаг не доказывает созданную клиентскую модель. | [Lifecycle](../audits/SHARED_ENTITY_LIFECYCLE.md), [visibility](../audits/ENTITY_VISIBILITY_LIFECYCLE.md), [population](../audits/RECONSTRUCTED_POPULATION.md), [NPC lifecycle](../audits/npc-lifecycle/NPC_LIFECYCLE.md) |
| Починенная база / старый stealth | Retire ограничен старым владельцем сцены после завершения e1m3. Не удалять всех ранних врагов/неписей и не запускать заново старый stealth при произвольном событии. | [Stealth phase](../audits/STEALTH_SCENE_PHASE.md) |
| Барьеры | Сначала искать владельца и исходные writers. Исключение orphan barriers — отдельная согласованная реконструкция, не глобальное удаление стен. | [Ownership](../audits/BARRIER_OWNERSHIP.md), [battle boundary](../audits/QUARRY_BATTLE_START.md) |
| Смерть / отдых / revive | Восстанавливать клиентскую презентацию и PackedLevelScripts, сохраняя смерть/Hide/квесты/свойства. Глобальный restart скриптов и wipe истории убийств не реализованы как решение. | [Revival](../audits/REVIVAL_SCENE_RECOVERY.md), [rest](../audits/REST_LIFECYCLE.md) |
| Повтор босса | Учитывать реальную смерть выбранного отряда; подготовленный Active без InitialStartExecuted не равен запущенному бою. Узкая recovery стен не является полным reset AI/HP encounter. | [Boss retry](../audits/BOSS_RETRY.md) |
| Переключатели / платформы | Исходное владение, spatial StartShape, состояния скрипта и изменившиеся свойства. Разделять HeaderScript и Entity feedback; ClientOperate не должен создавать петлю переключения. Полный callback scheduler ещё частичный. | [Spatial](../audits/QUARRY_SPATIAL_MECHANISM.md), [feedback](../audits/QUARRY_SWITCH_FEEDBACK.md) |
| Телепорты | Реальная активация campfire, сохранённый is_enabled, исходная mark_id; Active2 открывает Teleport, Inactive1 даёт только Track. Между картами сохранять24→88→25. | [TP points](../audits/TELEPORT_POINTS.md) |
| Sector Scanner | 84/unlock открывает исходный area_id и сохраняет завершение сканера. 20/25/39 используют одну проекцию областей. Пакет 28 передаёт исходный флаг для анимации и окна результата. Значок 44/45 отображает сохранённое открытие зоны. Старое сохранение с открытой зоной может один раз завершить сканирование. | [Scanner](../audits/SECTOR_SCANNER.md) |
| Sector Relay Tower | 8 исходных endpoints на5 factory maps. PowerGate20 отличается от PowerPort19. Позиции реконструированы, две исправлены пользователем. ReconcilePlacement только для точного immutable preset. Передача энергии между картами пока не реализована. | [Towers](../audits/SECTOR_RELAY_TOWER.md), [latest correction](../audits/RESEARCH_ARRIVAL.md) |
| Фабрика / энергия | Логический region, scene, wire world test01 и area_id — разные ID. MainMesh — защищённая главная база, не вся доступная стройке земля: неправильный MainMesh сбрасывал бой/лечил врагов. Резерв накапливается во время сессии из избытка мощности и сохраняется по логическому региону. | [Combat boundary](../audits/FACTORY_COMBAT_BOUNDARY.md), [production](../audits/FACTORY_PRODUCTION.md), [transfers](../audits/FACTORY_CACHE_TRANSFERS.md), [резерв](CONTINUE_STORY-20261203.md#резервное-питание-базы) |
| Геометрия зданий | Rect mesh — две противоположные включительные клетки, не полигон из4вершин. WorldPosition в пакете сам по себе не доказывает позицию модели: клиент использует grid/terrain. | [Placement](../audits/ASSEMBLY_STATION_PLACEMENT.md), [towers](../audits/SECTOR_RELAY_TOWER.md) |
| Ремонт / крафт / технологии | Проверять физический узел, карту, рецепты/стоимость и все хранилища. Commit до публикации, rollback при ошибке; не выдавать технологии для обхода отсутствующего обработчика. | [Repair](../audits/FACTORY_REPAIR.md), [crafting](../audits/ASSEMBLY_STATION_CRAFTING.md), [technology](../audits/FACTORY_TECHNOLOGY.md) |
| Буровые / добыча | Настоящие узлы/состояние/добыча и исходные поля единиц UI. Данные панели и выполнение условия исследования — отдельные цепочки. | [Rig objective](../audits/MINING_RIG_OBJECTIVE.md), [production](../audits/MINING_RIG_PANEL_PRODUCTION.md), [units](../audits/MINING_UI_UNITS_DISCOVERY.md) |
| Прокачка персонажей | Auto Fill присылает валидные EXP-карты с count0. Проверять ID/stage, затем игнорировать нулевые строки; не ослаблять стоимость/стадии и не выдавать материалы для маскировки ошибки. | [Auto Fill](../audits/CHARACTER_AUTOFILL.md), [progression](../audits/CHARACTER_PROGRESSION.md) |
| Экипировка | EquipmentSlots, PartType и ShowingType — разные enum. Слоты Hand0/Body1/Kit2,3; старые записи согласовываются при normal login, загрузка сама по себе остаётся faithful. Не удваивать локально рассчитанные клиентом атрибуты. | [Gear](../audits/EQUIPMENT_SLOTS.md) |
| Энциклопедия / Source | Wiki bitsets по исходному wiki_id и реальному обнаружению. Пользователь явно отложил дальнейшую починку некликабельного Source; не возобновлять автоматически. | [Item Source](../audits/ITEM_SOURCE_NAVIGATION.md) |
| PRTS | Раздельные bitsets entry8/unread9/group10/terminal11. Только собранные исходные actors, literal UnlockPrts и явные terminal links. Не открывать всё по присутствию на карте. 3 панели/радио ещё требуют клиентского подтверждения. | [Archive](../audits/PRTS_ARCHIVE.md) |
| Rift | Отдельный run/save/return origin. Сопоставлены 28 боевых вариантов. Три головоломки принимают запрос награды у исходного выхода. Для Crisis No. 1 восстановлены шесть волн и появление выхода на сервере, нужна проверка в клиенте. У Crisis No. 2 отдельный граф временных спавнов. У всех трёх испытаний в каталоге отсутствуют записи наград. Новые предметные награды ×10, старые receipts сохраняют исходный множитель. | [Каталог](../audits/RIFT_CATALOG.md), [Lifecycle](../audits/RIFT_LIFECYCLE.md), [reward UI](../audits/RIFT_REWARD_UI.md), [×10](../audits/RIFT_REWARD_MULTIPLIER.md) |

## Что подтверждено, а что ещё нет

- В отчёте перед Research Center `areaId301` действительно сохранена и сканерный
  этап пройден. Это не доказывает все анимации сканеров на остальных картах.
- Башни в игре появились; пользователь подтвердил неверные первоначальные позиции
  у выхода Quarry и входа Research Center. Последние коррекции ещё проверяет.
- Последнее прибытие/новый HUD, PRTS rendering/radio и повтор босса после смерти
  нельзя объявлять повсеместно подтверждёнными только по зелёным тестам.
- Timer/callback scheduler, отдельные dynamic graph формы, полный reset encounter,
  недостающие archive producers и межкарточная передача энергии остаются частичными.

## Работа со сборкой и диагностикой

Игрой и Hot Reload управляет пользователь. Не запускать gameplay, не править
рабочие saves вручную, не сбрасывать прогресс и не использовать GM quest next
как исправление сюжетной ошибки. Нормальная оценка реального условия в обработчике
и узкая документированная recovery отличаются от произвольного завершения квеста.

Server можно собирать при открытой Alicia. Для Core нужен закрытый GUI и полная
пересборка решения; не спрашивать повторно, если пользователь уже закрыл его для
данной операции. Последний встроенный Core GUI/сервера совпадал:
`8A6F2545EF9210F848544AB6CF1B23EE333AE037863E2FC723B34A189EFA6FC9`.
Изменение `GameEnums.SubmitSourceType` (`None = 0, Mission = 1, Interactive = 2`) затронуло `Alicia.Core`, поэтому требуется закрытие `Alicia.App` и полная пересборка решения перед запуском. Клиентский diagnostic loader оставлен
по просьбе пользователя: сохранять rollback, не заменять DLL при открытой игре.
Standing request — read-only `@enemy-state|TAlpha|summary`.

Свежие отчёты: `%APPDATA%/Alicia/diagnostics/`; логи: `%APPDATA%/Alicia/logs/`;
read-only состояние: `http://127.0.0.1:21041/debug/state`. Проверять SessionId,
время, Truncated, engine/assets hashes и разницу frozen episode / latest dump.
Тесты/replay используют изолированные roots. Совпадение с записью может повторять
ошибку: обязательно проверять смысл результата, а не только точность replay.

Команды и проверки: [RESTORATION_TOOLS](../RESTORATION_TOOLS.md),
[VALIDATION](../audits/VALIDATION.md). Индекс/registry —
[audits/restoration/NEURAL_HANDOFF.md](../audits/restoration/NEURAL_HANDOFF.md).
Это генерируемый обзор возможностей инструментов, не текущая точка прохождения.
Не запускать перекрывающиеся полные test runs: они вызывали copy-retry/file-lock шум.

GM-меню не было добавлено. В консоли теперь доступны heal/healall/revive: полное
лечение, SP и воскрешение всех своих, включая запасных, с сохранением и native refresh.
Во время загрузки карты и внутри активного Rift команда отказывает (safe Rift refresh
ещё не реализован). Help выводится вертикальным списком.
[GM heal/help](../audits/GM_HEAL_AND_HELP.md). Ранее пользователь предпочёл команду
`give <itemId> [count]` в консоли Alicia. `level` меняет уровень аккаунта, не героев.
Ранее пользователю даны команды выдачи EXP/Glowderma/Hemoderma; новые выдачи требуют
его запроса, наличие команды не разрешает самостоятельно менять inventory.

Локализация живёт в отдельном `Alicia.RuTrans/`; сначала читать её собственные
AGENTS/LOCALIZATION_RULES. Gameplay-работа не разрешает менять переводы.

## Как поддерживать эту передачу

В AGENTS держать устойчивые правила/контракты. В начале CONTINUE_STORY — последнюю
задачу, изменённое поведение, результат проверок и ожидание клиента. В аудитах —
исходные факты/хэши, native interpretation, реконструкции и регрессии отдельно.
Эту карту обновлять при новой подсистеме, отменённом выводе или изменении ограничений.
Старое ошибочное утверждение помечать superseded рядом с ним; история не должна
выглядеть как несколько одновременно действующих взаимоисключающих инструкций.
