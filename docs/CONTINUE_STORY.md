# Alicia: актуальная передача сюжетной отладки

> Актуальный навигатор по подсистемам и ограничениям: [CURRENT_GAMEPLAY_STATE](CURRENT_GAMEPLAY_STATE.md).
> Записи ниже идут от новых к старым. Последняя коррекция заменяет прежние координаты
> и выводы; старые результаты тестов не являются текущим статусом.

## Редкие цветы для навыков

В таблице стоимости навыков найдены три вида: кристальный багрянолист, железолот и перохвост. На картах `map01_lv003`, `map01_lv005` и `map01_lv006` размещены 40 исходных растений с соответствующими `doodad_id`. Сбор исходного растения выдаёт ×10. При новом входе сервер снимает состояние сбора с этих растений на всех картах, включая точки из старых сохранений. Переход между картами сохраняет состояние до выхода из игры. Сценарная видимость остаётся по исходным правилам.

В логе `gain_pickable` для `140134` и соседних точек выдавал `picks_mushroom_2` (кровяник). В Alpha фиолетовую редкость 5 имеют три грибных ресурса со сбором по одному: светогриб, кровяник и белянка. Их 72 исходные точки включены в те же правила сбора по 10 и восстановления при новом входе.

## Rift: быстрый переход к открытому входу

На мировой карте у активной метки разлома добавлена штатная кнопка телепорта. Она использует оригинальный `TeleportToEntity(Map, levelId, logicId)`, сохраняет отслеживание и ограничения карты. Сервер связывает метки с размещёнными `int_dungeon_entry` и `int_dungeon_entry_hard` через `mark_id`, сохраняет штатное `activate` и показывает метку на других картах. Телепорт ведёт к трансформу входа. Боевой инстанс, сложность и отряд выбираются обычным путём. Серверные тесты проходят для обычного и сложного входа, включая отказ до активации и другой регион. Отображение и переход в Unity проверяются после Hot Reload и запуска клиента.

Первый клиентский перехват `xluaL_loadbuffer` не затронул меню карты. В этой сборке `require_ex` читает контроллер через `Beyond.Lua.LuaManager.LoadLua` и компилирует строку Lua-вызовом `loadstring`. Перехват перенесён на `LoadLua`, подтверждённый стеком `Player.log` и пассивными символами. Hot Reload серверной части подтверждён в 17:40, исправленная DLL установлена в 17:45 после закрытия игры. В 17:46 пользователь подтвердил кнопку и прибытие ко входу. Логи записали переходы Map0 к оружейному опыту (`30203`) и возвышению оружия (`30333`) на Узловой базе.

У ещё не активированного входа клиент мог уже считать метку `Active`. В 17:47 на `dgpoint_lv002_1` запрос 103 получил ошибку 4 до действия `activate`. После активации сервер отправил 28 и 45, и следующий переход прошёл. Клиент теперь выбирает «Отслеживать» или «Телепорт» по исходным серверным пакетам 44 и 45. Открытые точки восстанавливаются при входе из полной синхронизации. При устаревшем клике клиент повторно проверяет статус перед запросом перехода.

Исправленная DLL установлена в 18:17. После перезапуска пользователь проверил оба состояния кнопки в игре. Пассивная проверка подтвердила установку клиентских обработчиков загрузки карты, полной синхронизации и изменения меток.

## Rift: оружейный D1 и каталог разломов

В отчёте a130c3a8 ошибка входа вызвана расхождением `DungeonTable` с группами в `map01_dg011`. По исходным составам сопоставлены восемь оружейных вариантов, а по объединённым данным уровня подтверждены ещё двадцать боевых вариантов. Счётчик `BlackboardSetIntInc` теперь читает исходный `_incValue`, тест D1 подтверждает подкрепление после двух убийств. Три головоломки принимают явный запрос награды у исходного выхода. Статический состав недостаточен для зачёта испытаний 1 и 2 с временными врагами. Остаются временные спавны, награды испытаний и проверка маршрутов в клиенте после Hot Reload. [Аудит каталога Rift](audits/RIFT_CATALOG.md).


## Face the Gorge: завершение и сброс отслеживания

Отчёт fdf212e9 от 16:41 подтверждает гибель 30311, Fmv_3_Used и завершение dlg_e2m8q2. Миссия сохранена завершённой, но TrackMissionId сохранял её имя и оставлял пустую строку HUD. После уведомления о завершении сервер сбрасывает отслеживание, если оно всё ещё указывает на завершённую миссию. При загрузке старого сейва действует та же проверка. Повтор 256 команд подтвердил событие 3661 с уведомлением о завершении и очисткой отслеживания без ошибок.

## Face the Gorge: призыв помощников Триангела

Отчёт fdf212e9 содержит 230 команд и десять запросов CsSceneSpawnMonster (98) от босса 30311 на этапе q#2. Старый сервер игнорировал все десять. Клиент запрашивает eny_0021_agmelee_agtrinit и eny_0025_agrange_agtrinit уровня 50. Поддержана эта форма запроса с проверкой владельца, уровня, активной цели и положения в исходной области арены 30616. Ограничение 32 одновременно живых помощников выбрано для сервера. Поле владельца есть во входящем запросе, в исходящей записи SceneMonster используются штатные поля динамического спавна.

Помощники получают уникальные временные ID. Их смерть не влияет на цель по боссу. Оставшиеся помощники удаляются при смерти, сбросе или скрытии босса, а временные записи очищаются при загрузке сцены. Повтор обработал 230 команд без ошибок. Все десять запросов получили пакет появления 21, цель убийства Триангела осталась активной. Появление и атаки помощников предстоит подтвердить в клиенте.

## Face the Gorge: маркер спуска после лагеря

Отчёт 7caf1e43 за 16:09. Событие 582 завершает прибытие к лагерю q#001. Следующий q#default является служебной стадией без действий, целей и награды и объявляет девять скрытых стадий. В исходном экспорте ровно девять скрытых целей прибытия с зонами на карте. Их привязка к этому шагу восстановлена по числу и типу целей. Отдельная q#002 не имеет цели прибытия, содержит радиодействие и не входит в восстановленную связку.

Проверенный переход открывает q#0 Go further into the depths и его исходную область 100007. Скрытые цели остаются незавершёнными до входа в соответствующие зоны. Повтор 226 команд сохраняет положение Эндмина и отслеживание Face the Gorge, передаёт маркер и оставляет спуск активным. Ошибок обработчиков нет. Отображение метки проверяется после Hot Reload.

## Face the Gorge: первая цель и дальний маркер

Свежий отчёт b8171fa3 за 15:50 показывает принятую e2m8 на пустом q#000. Исходная запись AutoSucceed с нулевым маском клиентского старта, без действий, награды или скрытых связей. Добавлена проверенная привязка ровно этого вводного шага в mission-entry-evidence. Переход включает q#001 с исходной целью прибытия в mission_mai_e2m8_q001. Актор 100016 уже есть на карте.

Маркер примерно в 283 м от точки отчёта. При первой проверке событие 390 подгружало его перед уведомлением о цели, но при движении 405 обычный AOI сразу выгружал область. Теперь области, на которые ссылаются активные цели, удерживаются за пределами радиуса подгрузки. В повторе 234 команд цель q#001 остаётся незавершённой, маркер остаётся загруженным до конца. В записи есть GM-команда revive, изолированный повтор пропускает её с ошибкой и продолжает обработку сетевых команд. Визуальная проверка после Hot Reload остаётся за клиентом.

## Старые шахты: ложная катсцена при перезаходе

Отчёт 18e85b0b за 15:40. Перед загрузкой контроллер 30003 Active, ядро 30165 живо и is_on=true, Used и оба флага финала ложны. На запросе 10 CsSceneLoadFinish повторная инициализация активного графа вызывается без чтения свойств мира. Исходное присваивание Used = !is_on получает false по умолчанию. Пакет 25 передаёт Used=true, а ядро выпадает из зависимостей загрузки. Запросы 63 и 73 уже содержат результаты ошибочно запущенной катсцены и диалога.

Загрузка активных графов теперь читает свойства нужной сцены в общих OnScriptStart и OnScriptActive. Повтор 114 команд подтвердил на запросе 10 пакет 21 с ядром до пакета 25 и все три флага false в пакете 25. Позднейшие записанные клиентские команды относятся к старому поведению и сохраняют его флаги в конце повтора. В копии master от 15:32:52 сохранён этап у стены d4a60c и активное ядро с тремя ложными флагами. Текущее сохранение не редактировалось. Пользователь может восстановить master после применения исправленного сервера.

## Старые шахты: разрушаемая стена

Отчёт 3cbdfa41 поймал два попадания бомбой по 30576, события 384 и 423. Стена использует int_destructible_rock4. Шаблон из 7a8ed40673.ab, PathID 2821159500781728711, конфигурация SHA256 501B5546C47DF50EC3B24015E3F6B029CE7EECB3B482FBC34208B02221F3212F. Узлы 10/13/14 принимают исходные навыки бомбы и отправляют default. Узлы 0/1 и 2–6 применяют is_broken при обновлении и при создании объекта. Этот контракт совпадает с уже поддерживаемым int_destructible_union.

Оба шаблона используют один серверный обработчик. Повтор 242 команд сохраняет is_broken=true на первом попадании, переводит цель d4a60c в завершённую и запускает 8a2025. Повторное попадание отправляет состояние и подтверждение без повторного продвижения. Ошибок обработчика нет. Профильные тесты проверяют оба шаблона, сохранение и повтор. Отображение и коллизия стены проверяются в игре после Hot Reload и нового попадания.

## Старые шахты: волны за открытыми воротами

Отчёт 7dd85b5d после открытия 10012 и прохода на цель b6ef7f. В точке игрока, примерно в 121 м от излучателя, исходная зона 30191 уже охватывает Эндмина. Контроллер 30003 оставался Enabled и не запускал музыку по входу в зону. Исходный граф SHA256 71CCFEAC7D62F13DE349AB56FBA9A50313C3AB5A44354EB2F635B6BEE6961C38 привязывает ритм 512 к волнам с центром 700.69 / 47.339 / 636.63. Привязка активации к открытию ворот и этапам 3ee2bd–ce7a91 восстановлена по расположению оригинальной зоны и маршруту квеста.

AnchorWavePhaseService использует общий механизм Chasm и включает исходный контроллер 30003 только после открытия ворот при живом ядре 30165 и активной цели этого участка. Повтор 187 команд активирует контроллер на исходном событии 26 открытия ворот. Излучатели 30035/30036, триггеры и точка возврата 30202 передаются до уведомления об активации. Цели клиента не продвигаются за счёт запуска волн. Реальное появление эффектов и урон проверяются в игре.

## Старые шахты: подтверждение ремонта ворот

В отчёте 0c1c5fe8 запрос 55 сдаёт Backup ORIC по submit_006_1 у панели 10020. Сервер списывает плату и подтверждает сдачу, но оставляет submit_success ложным. В шаблоне панели узлы 21–24 по этому флагу завершают анимацию ремонта. Сценарий 10000 по тому же флагу запускает dlg_e2m6q3, после диалога идёт штатное открытие ворот 10012. Обработчик сохраняет submit_success вместе с оплатой и передаёт флаг после ответа на сдачу. Для сохранений с уже принятой платой проверяются состояние панели, текущая цель и обе собранные батареи. В повторе 111 команд подтверждено списание и отправка флага на запросе 55, ошибок нет. Проверка анимации и диалога требуется в игре.

## Старые шахты: переход от батарей к ремонту

Отчёт d4b30674 подтвердил регрессию после списания батарей. Панель 10020 оставалась с ложным lock_dialog_id, поэтому при нулевом количестве батарей её клиентский сценарий выдавал Insufficient power. Оригинальный шаблон data_int_fixable_door, CAB PathID -6658609040151264795, конфигурация SHA256 D7EFF3D432FB2E30F6EDD84C588AB4048CF260267C9F9C9D2D3DB003437B5447. Его узлы 4/11/13 при нехватке батарей и истинном lock_dialog_id выбирают StartMainCharFix.

OldMinesGateRepair сохраняет этот флаг вместе со списанием. Для ранее списанных батарей флаг восстанавливается при синхронизации возле панели на этапе a32515, когда в сохранении зафиксированы оба собранных контейнера и батарей осталось ноль. Backup ORIC остаётся для штатного ремонта. Повтор 229 команд подтвердил флаг на запросе 335 и сохранение платы, ошибок обработчика нет. Четыре профильных теста покрывают списание, повтор, восстановление и неполные данные. Переход к ремонту проверяется в игре после Hot Reload.

## Старые шахты: использование батарей у ворот

Отчёт cdec8df0 за 14:35 местного времени содержит два запроса consume_battery к панели 10020 в событиях 1481 и 1505. Диалог dlg_e2m6q4 завершён, текущая цель a32515 ждёт is_opened у двери 10012. Сервер подтверждал запросы панели, оставляя обе батареи в инвентаре. Для этого этапа добавлено списание двух батарей из двух сюжетных контейнеров с сохранением перед отправкой обновления инвентаря. Повтор 228 команд подтвердил списание 2 → 0 на первом запросе и отсутствие списания на втором. Backup ORIC остаётся для предусмотренной данными сдачи submit_006_1. Переход к ремонту на клиенте предстоит проверить после Hot Reload.

## Chasm: вход в зону ритма на дальнем подходе

Отчёт 09cfbe61, 14:13 местного времени, 248 команд. В событии 504 сценарий 30002 уже активен. В 517 персонаж входит в исходный объём 30105 в 103,8 м от центра, в 562 сервер впервые передаёт эту зону (76,5 м). В конечной точке 409,23 / 61,25 / 521,04 отдельный излучатель 30033 отсутствует. Вход в зону увеличивает stop, его переход к 1 запускает музыку; событие ритма 512 запускает последовательность заряда и сканирования. Объекты волны и зоны, на которые ссылается активный исходный граф, теперь передаются до активации на клиенте и удерживаются вне обычного AOI. Для проверки в игре после Hot Reload пересечь границу заново. Запись подтверждает порядок пакетов, воспроизведение музыки и эффектов проверяется в клиенте.

## Chasm: дальний старт волн и возврат из нуля — 2 декабря 2026

Пользователь после rollback: волны только около40м, удар→origin/fall. Свежие68730492/114553(243inputs) и114718(233inputs): доq6c5683 owner30002Enabled/UsedFalse; при315q2a33 активируется. Это поздний quest gate, не AOI40 (общий80/120). Source scripts уже stop/start wave в ранних диалогах: reviewed ChasmWavePhaseService включает только source-hash-bound e2m7 approach безquestcredit. Native hit16/getter15 читает BBsaveGroupId30201.position; actor далеко и неstreamed, клиент103reason1zero принят. Общий ScriptReturnPointResolver pins original active-owner save groups + core getter dependencies вне AOI,21before37/scene init. Нулевой native local return берёт unique finite typed property421.87/62.08/520.98; неоднозначность сохраняет current transform, ordinary/crossmap unchanged. Source actor transform576/46/378 не destination. 16профильных tests PASS; real233inputs strict replay response779 исправлен/0handlererrors, последующие recorded old-fall движения ограничивают finalstate replay. Подробности: audits/CHASM_WAVE_PHASE_AND_RETURN.md. User Hot Reload, earlier valid save/position if still falling; native timing/return pending.

Итог:574/574 tests PASS (2m21s),16focused Chasm cases, оба smoke/3synthetic, strict243-input scenario PASS. Return replay233inputs/0errors/response779 decoded to source421.87/62.08/520.98; old recorded fall limits finalstate assertion.

## Анхор Chasm: ошибочный Used=True глушил волны — 2 декабря 2026

Свежий490597e7/234inputs: e2m7/q6c5683, core30164 жив/visible/is_onTrue, owner30002Active, UsedTrue при timeline/dialogFalse иstop0. Sourcewaves подтверждены MusicBeat174 и SafeZone149/damage/return. Причина: нормальные quest/scene/proximity activation не передавали liveboolprovider; !fallbackfalse ошибочно ставил UsedTrue. Все эти production paths теперь передают actual getter. Bounded sourceHash projection восстанавливает только UsedFalse для exact живого ещё непройденного core, save до49, без replay/reset/questcredit. Исходная гипотеза про позднюю активацию опровергнута логами. 9профильных тестов PASS; пользователь Hot Reload+movement, nativewave клиентом ещё не подтверждена. Подробнее: audits/CHASM_WAVE_STARTUP.md.

Итог:567/567 tests PASS (2m21s), оба smoke/3synthetic и strict234-input replay PASS. Nativewave после user Hot Reload+movement ещё требует подтверждения.

## Обе ветки Чэнь/Перлики: общий вход и исходные операторы — 2 декабря 2026

Свежий6beb15c4/255inputs и live13:18: e2m9SucceedId1 → e2m7/qef95dc безцелей. Другая ветка повторила тот же entry-gap. Resolve-EntryMonitors.cjs теперь выводит взаимную пару без runtimequest-ID исключений: strict original actionless entries + unique reciprocal hidden predicates. Связь startup→hidden явно reconstructed; исходный server graph не найден. В бинарных условиях обеих веток обнаружен NotEqual1, утраченный каталогом; embedded MonitorCondition сохраняет его, runtime применяет только при совпадении source/catalog/owner. Это заменяет прежнее утверждение про equality/pending hidden helper в OLD_MINES_ENTRY. Реальные destination/dialog/mission не завершаются этим правилом. Пользователь Hot Reload + движение/reconnect. Подробности: audits/BRANCH_ENTRY_GATE.md.

Итог:558/558 C# tests,4/4 Node tests, оба smoke/3synthetic и оба strict-real сценария PASS. Server/Inspect собраны, diff-check чистый.

## Waltzing in the Old Mines: пустой вход e2m6 — 2 декабря 2026

Свежий6eb8bb39/231inputs и live13:06: e2m6/q7dfd17 безцелей. Original auto/actionless entry блокировался непроверенной hidden-связью. Добавлена embedded source/hash-bound admission: q600efc/исходная area61 (10000 уже есть), pending monitor fae685/e2m7. Hidden startup binding — явно reviewed reconstruction, не исходный серверный граф. Реальный strict-assets replay прошёл:111/116, обе цели pending, позиции/deaths/mission list сохранены. Сейвы/Core/App/client не менялись. Пользователь Hot Reload + движение/reconnect; визуальная метка пока не подтверждена. Подробности: audits/OLD_MINES_ENTRY.md.

## Археология контента, аудит условий (`e1m9`/`e1m10`/`e2m6..e2m9`) и жизненный цикл NPC — 2 декабря 2026

1. **Инструменты археологии (`Alicia.Inspect`)**:
   - Добавлены read-only команды `content-audit <output_dir> [--kind ...] [--filter ...]`, `discover <query> [--depth <1..4>]` (`ContentAuditBuilder` / `ContentDiscoverer` / `ContentAuditCommand.cs`) и `npc-lifecycle <scene|all> [--output dir]` (`NpcLifecycleAnalyzer` / `NpcLifecycleIndex` / `NpcLifecycleQuery.cs`).
   - Прогон `npc-lifecycle all` по реальным ассетам (`audits/npc-lifecycle/NPC_LIFECYCLE.md`): 154 NPC, 106 с `defaultHide=true` (`DefaultVisible` 48, `ScriptControlled` 5, `QuestTrackingOrPublicDialog` 43, `ReconstructedPopulationActive` 9, `ReconstructedAmbiguousOrSkipped` 6, `UnownedNoSignal` 43).
2. **Условия квестов и сюжетное ветвление (`audits/STORY_CONDITION_AND_GAP_AUDIT.md`)**:
   - В `MissionManager.WorldConditions.cs` исправлен AND `CombineCondition` по предметам (`EvaluateItemConditionsOnce` / `EvaluateItemConditionValue` через `EvaluateMatchingConditions` + `CheckItemCompare` + `RecomputeComposite`, убран ранний выход на первом ненулевом листе в `mission_mai_e1m9_q#6049a2`).
   - `Alicia.Core/Network/GameEnums.cs`: `SubmitSourceType` приведён к `proto_reference.rs` (`None = 0, Mission = 1, Interactive = 2`); в `WorldInteractionHandler.HandleSubmitItemAsync` добавлена серверная сдача по `CheckQuestSubmitItem` (`Mission = 1`, `SubmitItems` из `Item.json`, `PlayerSaveManager.TrySaveBatch` с откатом); клиентские `OnBuildingPanelOpen` и `OnFacChooseItemInUnloader` выделены в `StoryIntegrityChecks.ClientReportedConditionTypes`.
   - Восстановлены 12 недостающих областей в `assets/config/level_data/map01_lv006_lv_data_mission_areas_e2m7.json`; в `MissionManager.Progression.cs` реализованы `ResolveNextMissionId` для `e2m9 -> e2m6/e2m7 -> e2m8` (по `SucceedId`) и завершение 3 подтверждённых пустых скрытых квестов (`IsVerifiedEmptyHidden`); в `MissionManager.Conditions.cs` / `DialogAndGuideHandler.cs` добавлена проверка `TrunkIdList` (`IsConfirmedChoiceDialog`) для развилки `dlg_e2m9q1_002`/`dlg_e2m9q2_002`.
3. **Временная видимость квестовых NPC и устранение неоднозначностей**:
   - В `EntityDemandAndJournalTracker` / `EntityVisibilityTracker` / `QuestSyncService.RefreshQuestDemands` эфемерные `QuestDemands` отделены от постоянного `RevealedEntities`.
   - В `LevelDataModels.cs` добавлено `[JsonIgnore] LvEntityBase.SourceFile` (заполняется в `LevelDataLoader.cs` именем `*lv_data*.json`), используемое в `ReconstructedPopulation.TryDisambiguate` (`SourceFileMatchesMission` / ближайшие `mission-area`).
4. **Что нужно от пользователя**: так как менялся `Alicia.Core` (`GameEnums.SubmitSourceType`), нужно закрыть `Alicia.App`, выполнить полную пересборку решения и проверить участки в игре (Hot Reload подхватывает только `Alicia.Server`).

## Observation post: двери после верхней консоли — 1 декабря 2026

Свежий2740b32c/200459,228inputs385..612: actual94/event421 console30471.is_onTrue,
q17Completed→q18/выйти вниз. У двери30472 нетis_opened, source30007Enabled,
doorOpenedFalse. SourceOpenDoor_Event включает3двери30542/30463/30472 и30620
collectable; его resumeOnStart35→doorOpened→37..40 чистый, безcamera/waits.

Добавлен standaloneConsoleDoorStateService: exactscene/acceptedmission/realconsole
True/typedq17condition/ownerEnabled/sourceGraphSHA-EFFB1EC7/targettemplates.
Связь console→controller — reviewed реконструкция missingeventproducer, не
доказанный исходный eventbroker. Восстанавливает только source-resume свойства
иdoorOpenedTrue. ExistingTrySaveBatch(world+scripts) до runtime/49/28; IO failure
безopening иretry. Не replaycamera/header, не включаетowner, не продвигаетq18.
Activecamera/Disabled/changedsource/unpressed не трогает; повторidempotent.
Финальные532/532 тестов, оба smoke и3сценария прошли;8профильных случаев.
Real228input strict-assets сценарий прошёл; результаты — VALIDATION.md.
Source/hash/разбор: audits/OBSERVATION_POST_DOORS.md, observation-door-source/.
UserHotReload+movement/reconnect у двери; нажимать кнопку/откатывать заново
не нужно. Клиентская collision пока ожидает подтверждения. Live saves/Core/App/
client/localization не меняли; debugDLL оставлена как попросил пользователь.

## Завершено пользователем: сценарий ядра + актуальная debug DLL — 1 декабря 2026

После просьбы восстановить полный сценарий пользователь уточнил: волна до
уничтожения уже работает с уроном и возвратом. После установки актуального
диагностического патча и проверки возле ядра ответил: «всё работает считаем всё
завершённым дебаг сборка пускай будет». Это пользовательское подтверждение
работающего текущего участка; дальнейших изменений gameplay не требуется.
Не дублировать нативные эффекты/катсцену серверным replay, не просить ещё проверки.
Нового отдельного финального death ZIP не получено, оригинальную полную цепочку
по всем картам/веткам этим не сертифицировали. Предыдущий startup524tests остаётся.

Выяснено, почему старая диагностика молчала: актуальный Client/ext.dll совпадал
с Alicia.ClientPatch3F3DD9AD, а passivecollector был только в старом Patch Client.
Игра реально работала (Win32_Process), прежний Get-Process вывод был ошибочным.
В текущий Alicia.ClientPatch/patch интегрирован unchangedalicia_diagnostics.rs,
послеIL2CPPready.7Rusttests+workspaceRelease прошли. По явному пользовательскому
«закрыл» проверено отсутствиепроцесса и установлен новыйextE49DBA4A; Client/dist/
release hashes совпадают. version.dll/i18n hooks/data/live saves не менялись.
Manage-Diagnostics.ps1 теперь собирает currentAlicia.ClientPatch/patch и проверяет
закрытую игру черезCIM, не возвращается к retiredPatch Client.

Полные хэши/проверки: audits/anchor-core-source/clientpatch-diagnostics.json.
Rollbackслот181B2FA272A4-04D60269287D-3F3DD9ADBCA7 содержит оригинал3F3DD9AD;
старые108578rollbackслоты сохранены. DebugDLL оставить по явному решению юзера.
Свежийколлектор видитmap01_lv006 и снимает nativePlayCutsceneAction/ContextSetBool/
RaiseLevelEvent codewindows; визуальную цепочку выполняет клиент. Дополнительных
новых серверных изменений ядра после startup в этой задаче не внесено.

## ЯдроАнхора30462: reviewed startup владельца30001 — 1 декабря 2026

Свежий85c61512/194311,226inputs961..1186: map01_lv006/e2m5/q14, герой
495.34418/53.66629/420.5385. Core30462 живой/is_onTrue/серверVisible, owner30001
Enabled2 безspatialshapes. Streamed не доказывает клиентскую модель. Source
OnStart3→Exists→Used=!core.is_on→UsedFalse14/15; UsedTrue ветка скрывает ядро,
играетcutscene/teleport. В ActivateScriptsWithRuntime не передавалсяgetEntityBool,
поэтому legacygetterfalse ошибочно выбирал быUsedTrue при слепой активации.

Добавлен optionalrealboolprovider для Start/Active executor и отдельный
QuestActorStartupService с1reviewedgraphSHA-boundentry (6362FDDF). Только точные
map/quest/condition/actor/template/owner, Enabled+eligible/noShapes, actualcore
visible/alive/is_onTrue, ownerUsedFalse. Otherstage/hidden/dead/off/Used/Disabled/
changedgraph не запускаются. Это локальная реконструкция missingproducer,
НЕ общий запуск владельцев и НЕ восстановленный весь wavegraph.
Финальные524/524 тестов, оба smoke и3сценария прошли;8профильных случаев:
37Active, flagsFalse, corealive, noquestcredit/teleport,
persistence/norepeat; real226input strict-assets scenario — VALIDATION.md.
Подробности/хэши: audits/ANCHOR_CORE_STARTUP.md, anchor-core-source/.

Нужны пользовательские Hot Reload и движение/reconnect у ядра. Реальная модель
и попадания ещё не подтверждены; если нет, свежая native actor/owner диагностика,
не повторять streamedflag как доказательство. Никаких respawn/Usedoverride/GM/
live-save/Core/App/client/localization изменений, игру/Hot Reload не запускали.

## Observation post: барьер после switch21279 — 1 декабря 2026

Свежийb50bea52/192509,227inputs673..899: герой571.6945/54.23699/327.55618,
e2m5/q085. Core20610/mud20915dead. Ближайший21599 принадлежит20026; исходный
OnScriptActive проверяет20022.isDone, а не ядро. Реальный108/event710 уже
поставилisDoneTrue, но20026alreadyActive и6barriers остались видимыми.

Добавлен standaloneBarrierVisibilityProjection: из cachedoriginalgraph выводит
ТОЛЬКО конечную hide-onlytrueветку OnScriptActive/IfElse/external literalbool,
только ownedbarriers+trigger, bounded/cyclefree/no callbacks/no othereffects.
Не запускает headers/scripts, не подменяетswitch/mud/quests/dialogs. Сохранение
detachedhiddenworld до runtime/22; IO failure без мутации/retry. Live108 после
ACK49→22; savedTrue сверяется при обычном movement/area sync/reconnect.
Финальные516/516 тестов, оба smoke и3сценария прошли;11профильных случаев.
Real227input strict-assets scenario прошёл, сохраняет всёMissions/
DeadEntities и ожидает только6sourcehides. Полные проверки — VALIDATION.md.
Разбор/границы/хэши: audits/SWITCH_BARRIER_OPENING.md, switch-barrier-source/.

Нужны пользовательский Hot Reload и движение/reconnect. Повторно ломать ядро
или проигрывать диалог не нужно. Клиентский collider ещё требует подтверждения.
Live saves/Core/App/client/localization не меняли, игру/Hot Reload не запускали.

## Последняя карта e2m5: восстановлена21исходная область — 1 декабря 2026

Пользователь прошёл исправленный участок и достиг map01_lv006/e2m5/q02.
Свежий0d9073ef/191305:229inputs289..517, truncated, first destination10a6ec16
/e2m5_1 не срабатывает при689.9587/66.54141/140.93683. Fresh live21:13 тот же
q02. Это не предыдущий lateq45 и не доказательство неверной очередности.

Серверный sparse e2m5 export содержит1interactive/1script и0mission_area_uid.
Другой retained original gamedata/levelconfig e2m5 имеет21типизированную область.
Добавлен отдельный additive level-data ONLY21originalmission-area records без
изменений ID/transform/geometry/defaultHide. ВсеIDs проверены на отсутствие
конфликтов. Не импортировали старые/альтернативные scripts/NPCs/остальную карту.
Все19ReachDestination missionUID теперь привязаны uniquely; existing geometry
срабатывает на реальной точке отчёта и переводитq02→q03, оставляяq03 incomplete.
Финальные505/505 тестов, оба smoke и3сценария прошли;4профильные регрессии.
Реальный229input replay прошёл с явным allow-assets для21новой области.
Audit250/92, index15599/16806/698; общие результаты — VALIDATION.md.
Подробности/хэши/границы: audits/FINAL_MAP_MISSION_AREAS.md, final-map-source/.

Это восстановление областей, НЕ всей цепочки:3destruction/2talk/1bool goals,
hidden actions/переходы/клиентские callbackи далее ещё требуют подтверждения.
Нужен пользовательский Hot Reload и снова войти в метку (или обычный reconnect
на текущей точке); откат дляq02 не требуется. Live saves/Core/App/client/
localization не меняли, игру/Hot Reload не запускали.

## Blighted Path: три врага ДО перехода, затем e2m5 — 1 декабря 2026

Свежий d33c1d44/185832 содержит227inputs65..291:315/event222 после q40
включает q50;103/event257 и88/event268 загружают map01_lv006, после чего
ошибочно включается старый q45/0из3. Все три исходных врага50427/28/29 живы.
Пользователь ВЫБРАЛ сохранить бой и САМ откатить save. Не делать migration,
GM completion, historical credit, respawn или rollback за пользователя.

Reviewed route сохраняет01/05/10/20/40, затем45→50. Нужно3разных реальных
убийства до перехода. Сохранение для пользовательского отката — q40 или раньше;
старый q50 уже пропустил бой и не доказывает kills. Поздний текущий save
автоматически дальше не продвигается. Original dictionary/hidden alias owners
не менялись;5hidden aliases в mission_e2m4 остаются отдельной известной проблемой.

При проверке обнаружен следующий сбой: legacy episode adjacency выбиралаe2m7.
Оригинал episode_mai_2/ref1000 принимаетe2m5 на map01_lv006, тогда какe2m7
требуетe2m9 succeed1 OR e2m6 completed. Reviewed next edgee2m4→e2m5, existing
setupq01→realq02/10a6ec16. Это локально обоснованная реконструкция, не весь граф.
Финальные501/501 тестов, оба smoke и3сценария прошли;4профильных случая.
Реальный227-input strict-assets replay оставляет unfinished
late fight без фиктивныхkills. Полные проверки — audits/VALIDATION.md.
Разбор/ограничения — audits/BLIGHTED_PATH_ORDER.md. User rollback+Hot Reload,
затем пройти3мобов до перехода; клиентский результат пока не подтверждён.
Live saves/Core/App/client/localization не меняли, игру/Hot Reload не запускали.

## Research Center: босс засчитан, переход с радио на e2m4 — 1 декабря 2026

Свежий отчёт285f2b48/153205 (233inputs801..1033, truncated) содержит реальный
87/event995/40281/UpSeq661: q25Completed, затем вечный пустой q26Processing.
Read-only live-state подтверждает тот же q26 на map01_lv005. Рефакторинг учтён:
чистая исходная база f6d7f97, исправление в текущей mission orchestration.
Оригинальный q26 имеет единственный OnStart40→PlayRadio(ref1011,radio_e2m3q25)→-1;
nonblocking Execute2411090 уже проверен. Пользователь показал ожидаемый следующий
Blitzing down the Blighted Path / Keep going down the road; original next=e2m4.

Добавлена reviewed radio terminal boundary q26 в catalog-SHA-bound metadata,
с source hashes, kill predecessor и точным appended legacy-set. Полный маршрут
не восстановлен: это явно обозначенная реконструкция терминальной границы.
Настоящий бой остаётся обязательным; q26Processing для радио сохраняется до
Completed. Exact sole-main q26 на исходной карте завершается при обычном
scene-load sync без повторного kill/dialogue/start. Следующий реальный area-goal
q#01/415a1216 остаётся невыполненным. Другие стадии/карты/parallel не пропускаются.
Реальный233-input сценарий прошёл со строгими asset hashes;8профильных случаев.
Финальные497/497 тестов, оба smoke и три pinned-сценария прошли; сборка чистая.
Общие проверки — audits/VALIDATION.md; разбор — audits/RESEARCH_BOSS_COMPLETION.md.
Нужны пользовательские Hot Reload+reconnect и проверка HUD. Live saves/Core/App/
client/localization не меняли; игру/GM/Hot Reload не запускали.

## Прокачка навыков: исходная стоимость и списание цветов — 1 декабря 2026

Отчёт301f9c6d/113209 усечён, но сохраняет245 входов929..1173, включая45
на1117/1128: Пелика normal/ultimate3→4. Старый обработчик вообще не списывал
ресурсы/золото. Исходная стоимость каждого —38 normal-материалов,1 цветок,
307gold. Добавлены typed Character.skillLevelUp и отдельный handler: точный
skillID/type/next-level, проверка полного бюджета, aggregate/overflow, расход
из bag+depots,101/70 до84. Подготовленные inventory/wallet/world сохраняются
до runtime/success; обычная ошибка записи откатывает уже записанные файлы.
Crash-atomic многoфайловая транзакция не заявляется. Старые ранги/ресурсы
задним числом не меняются.17 профильных случаев; финальная suite471/471,
оба smoke и три закреплённых сценария прошли. Server/Inspect0warnings/errors,
audit/index15578/16806/698 обновлены. Реальный245-input replay-сценарий прошёл:
оба ранга4, материалов298, gold985732, оба цветка потрачены. ZIP/hash неизменны.

Реальный ZIP/hash/пакеты/цены и локальный replay-сценарий:
audits/skill-upgrade-source/. Целевой итог записи: оба ранга4, normal-материалы298,
gold985732, оба цветка потрачены. Исходные цены не менялись. Пока исправлен
явный skillID path; per-break caps/unlocks, talents и plural empty-ID требуют
отдельного контракта. Подробности: audits/CHARACTER_SKILL_COSTS.md.
После сборки нужен пользовательский Hot Reload и проверка следующей доступной
прокачки. Live saves/Core/client/localization не меняли, GM/игру не запускали.

## Peripheral Park: завершение после разговора и следующая миссия — 1 декабря 2026

Пользователь сравнил видео Kyostin: после разговора нужна Deep in the Research
Center / Enter the Research Center. Свежий лог13:09:28 получает настоящий
dlg_e2m2q11/341/UpSeq473, завершает q11 и ошибочно включает пустой q1_3.
Read-only state13:15:09: map01_lv005, sole-main q1_3 и три старые hidden-ветки,
e2m2 ещё Processing. Это новый эпизод; старый ZIP12:51 не описывает этот диалог.

Добавлена reviewed terminal boundary q11→e2m3, catalog-SHA-bound, в существующий
mission-arrival-evidence. Исходный CheckTalkFinish/NextMissions — факты, выбор
конца — реконструкция по пользовательскому видео, не полный исходный граф.
Нормальный341 завершает старую миссию; существующая verified setup-entry q0
следующей открывает q1/ReachDestination(ma_e2m3_01), не выполняя его. Для уже
застрявшего exact sole-main q1_3 на правильной карте есть узкая recovery при
обычном sync/reconnect, без q11Processing/повторного разговора/GM/телепорта.
Ранние, параллельные, неизвестные этапы и чужая карта не пропускаются.

Девять профильных тестов прошли, включая повтор после явных wire-проверок HUD.
Финальная suite454/454, оба smoke и три закреплённых сценария прошли;
Server/Inspect0warnings/errors, script audit/index15578/16806/698 обновлены.
Свежие decoded packet fields/снимок/исходные JSON+tail hashes сохранены;
нового ZIP этого эпизода не было. Полные проверки — VALIDATION. После сборки нужны
пользовательские Hot Reload+reconnect и проверка нового HUD. Подробности:
audits/PERIPHERAL_PARK_COMPLETION.md. Live saves/Core/client не меняли.

## Награды рифтов ×10 по просьбе пользователя — 1 декабря 2026

DungeonHandler умножает все поддержанные фиксированные item bundles новых
получений на10. EXP115/7/7/5 →1150/70/70/50. Исходные reward tables и награды
мира/квестов не менялись. Множитель сохраняется рядом с receipt в inventory.json;
retry/reconnect показывают реально выданный размер без нового101. Старые receipts
без метаданных остаются×1 и не доплачиваются. onceReward, реальные смерти,
провал/загрузка и порядок260/101/261/308 сохранены; переполнение отвергается до
выдачи. Пять профильных DungeonRewardTests и полная suite445/445 прошли;
оба smoke, три закреплённых сценария и оба реальных Rift reward/reward-ui replay
прошли. В реальных записях новый итог1301/177/70/50; ZIP/hash сохранены,
явно разрешены три старых несовпадения factory/guide assets. Server/Inspect
без предупреждений/ошибок; audit/index15578/16806/698 обновлены.
Подробности: audits/RIFT_REWARD_MULTIPLIER.md. Нужен пользовательский Hot Reload;
фактический новый popup/начисление ещё не подтверждены. Live saves/Core/client
не меняли, GM-выдач и запусков игры не было.

## Peripheral Park: исправлен зачёт реальных смертей — 1 декабря 2026

Пользователь убил двоих после предыдущей правки, но HUD0/4. Свежий отчёт
0c5438ca/105145 усечён до256 входов, однако оба настоящих87 сохранены:
event331/30038 и369/30041. Оба dead=true, owner30003Active3, все четыре
`idDead` остаютсяfalse. Клиент не отправляет эти свойства; исходный граф пуст.

Добавлен отдельный EnemyDeathPropertyService: ограниченная реконструкция
связи реального dead-state с исходными объявленными bool-предикатами текущего
задания. Требуются полное совпадение владельца/набора свойств/owned actors,
неповторяемые враги, пустой граф/blackboard, отсутствие shapes/refgraph,
Active owner и явные true-условия текущего квеста на той же карте. Есть вызов
из реального87 и при обычном requirement-sync/reconnect. Уже убитые двое
должны дать2/4 без респавна/ручной правки saves. KillSpecificEnemy и политика
исторического зачёта e1m7 не менялись. Это реконструкция отсутствующего
producer, не восстановленный исходный серверный граф.

16 профильных проверок прошли: реальные87,1/4→2/4, повтор, reload, четыре
смерти→ожидание переключателя q7_4, guards и ошибка сохранения. Финальная
suite442/442, оба smoke и три закреплённых сценария прошли. Новый локальный
replay-сценарий всех256 сохранённых входов отчёта прошёл с q7Processing/2,
двумяtrue/twofalse death-флагами и49/116. Server/Inspect0warnings/errors,
script audit/index15578/16806/698 обновлены; diff check чистый.
Native/Core/App/localization не меняли;
игрой/Hot Reload управляет пользователь. После сборки нужны Hot Reload+
переподключение и проверка HUD2/4. Разбор: audits/PERIPHERAL_PARK_ENEMIES.md.

## Исправлено включение четырёх врагов Peripheral Park — 1 декабря 2026

Свежий отчёт 6ac9f960/102758: map01_lv005, e2m2/q7, четыре живых актёра
30038/30041/30042/30169 отправлены клиенту, но их владелец30003 остаётся Enabled2.
Два native-снимка подтверждают те же instanceUID, HP>0 и component state5 против7
у соседних врагов. GetRequiredActiveScriptIds пропускал ссылки внутри CombineCondition.
Теперь общий сборщик рекурсивно обходит SubConditions, сохраняет сцену каждого
узла и убирает дубли; штатные scene-load/quest-sync включают владельца Active3.
Смерти/квесты не подделываются, assets и live saves не менялись, Core не менялся.

426/426 тестов, оба smoke и три закреплённых сценария прошли; Server/Inspect
без предупреждений/ошибок. Четыре профильных теста дополнительно проверяют
переход q6→q7, reconnect, реальные по форме property reports и ожидание
переключателя q7_4 после четырёх смертей. Replay166 входов меняется на event49:
добавлен37/30003/Active; финал сохраняет q7/0, false Dead и позицию героя.
Hash-pinned local scenario и native-снимки: audits/peripheral-park-source/.
Индекс15578/16806/698 обновлён. Подробности: audits/PERIPHERAL_PARK_ENEMIES.md.
Пользователь нажимает Hot Reload и переподключается; модели/бой/отчёты смерти
ещё требуют проверки в игре. Игру и Hot Reload не запускали.

## BUILT GM full heal/revive and vertical command help — 1 December 2026

Userrequests all-owned heal/resurrection plus verticalhelp. heal/healall/revive now
full computedHP/SP1/deadfalse forowned+reserves, syncprofiles, savebefore87records,
then25RestReason2/currentPackedScripts/squad/ReviveChars for nativeactors. Onsavefail
restore runtime/profilefields andnopublish. No checkpoint/position/questreset/item
changes. Pendingload rejects; activeRift rejects because native25wouldclearencounter
actors and safeRiftrefresh is notimplemented. Legacyprologue/freeroamhelper untouched.
Help now onecommandperline withbriefusage, no one-linepipeoverflow; existingGUI
TextBlocksupportsnewlines withoutApp/Corechanges. Seven regressions (3aliases,
rollback,help,nativeorder/reserve/IDs/position/progress,loading/Riftguards); fixture
scripts initializedbeforecheckingpreservation. Final422/422fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
No liveGMexecution/saveedit. UserHotReload thenhelp andheal (orrevive). Actualclient
nativehealing/helplayoutconfirmationpending. Evidence docs/audits/GM_HEAL_AND_HELP.md.


## BUILT periodic114 warning deduplication — 1 December 2026

Userrequests spam114fix. Logging-only: first114persession warns with correct
CsSceneSetRepatriatePoint name, fields/hex and explicit suppression/unimplemented
notice; later114WARNs suppressed. AtomicConditionalWeakTable keyedby session avoids
retention. Otherunknowncommand warnings unchanged. Incomingfallbackuses directional
CmdIdHelper (oldambiguousenum namedit ScMissionFailed). Packetrecording/packetrows
remain; no114response/parser/gameplay/savechanges or Core/client changes.
Two tests pass20reports/onewarning/newsession/nooutgoing/noWorldmutation/otherunknowns.
Final415/415fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload. Do not claim114repatriation behavior is implemented. Normalpacket
snifferrows canstillshow; only repeatedconsoleWARNs removed. Evidence
REPATRIATE_LOGGING.md. Wallcollisionclientconfirmation remains pending separately.


## BUILT destructible-union bomb state producer — 1 December 2026

Userbombdoesnothing; fresh5303706f report/logs show84/default30203onlyACK56.
Original4291ab5952 template gates event on2bomb-countdown skillIDs; important saved
is_broken drives Animator onpropertychange/entitystart. q4requires30203/is_broken,
notdeath. Common exacttemplate/default handler validatescurrent/live/streamed,
ignoresreqprops, savesdetachedworldcandidate before runtime/28ClientOperatefalse,
correlated56 thenactualproperty/questeffects. Repeatresynconly, failwrite nomutation.
No32/entitykill/collisiondelete/questskip/bombgrant/live-save/Core/clientchanges.
Sevennewtests pass actualq4/repeat/reload/maliciousprops/othermap/negative/IOfailure.
Final413/413fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
Actualmodel/colliderconfirmationpending HotReload+reconnect+bomb.114periodicreturnpoint
spam remains separate. Actual332bombguidecompletion→movement→bombhits observed in
freshsession; camera-lockchain passed, not universalrenderingproof. Evidence
DESTRUCTIBLE_WALLS.md + destructible-wall-source/. Do not replace brokenanimatorstate
with genericdeath or hide the whole map geometry.


## BUILT fragile-wall BombTutor guide producer/recovery — 1 December 2026

Fresh65199313 nontruncated report:Research Center q4, owner100009Active/isDoneTrue,
no bombguide. Original owner locks move/action/camera, sends109/BombTutor then
isDoneTrue; only OnGuideGroupComplete(guide_group_start_bomb1) returns camera/input.
Original server-accepted guideasset a0cc2a4542 has one media step, Freeze/UnFreeze,
no start/finish conditions. Missing server accept producer reconstructed explicitly
in guides_catalog.ScriptEventTriggers; exactscene/script/event/Active owner+source
embeddedgraphSHA guards.109ACK before ScAcceptGuideGroup, sessionduplicateguard,
actualcompletion only (no guide/questskip/walldestroy/bombgrant). Required-guide sync
recovers from matching savedisDoneTrue on reconnect; completedguides never reopen.
New6tests pass producer/repeat/ACK/completion/persistence/recovery/negativepaths.
Final406/406fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
Core/client/native loader unchanged, no live-save edit or gameplay invocation.
UserHotReload+reconnect then close originaltutorial to drive source camera/control
release. Actualpopup/release confirmation pending; callback scheduler/otherguides
andunrelated114repatriate/100015warnings remain separate. Evidence BOMB_TUTORIAL_GUIDE.md
and bomb-tutorial-source/. Do not "fix" this by completing q4 or guide automatically.


## BUILT cross-map arrival protected from late source movement — 1 December 2026

Userreports airborne Research Center entry. Fresh95e2a1db nontruncated report proves
103event33 chooses correct387.54/96.6/296.26, PendingTeleporttrue; late82event34
replaces it with Quarry506.8242/138.37622/329.5373;88event43 then spawns/46teleports
at those wrong sourcecoordinates in targetmap. Samechain seen twice inlatest.log.
Shared82handler now ACK-only(ServerNotifyfalse/correlated23) whileloading: no player
transform/AOI/area/proximity effects. After88movement resumes. No guessedclamp,
towerchange, questreset, saveedit or Core/clientchange. Actual103→late82→88→82
regression checks preservedarrival/ACK/noeffects/target25+46/resumedmovement.
SpatialMechanism isolatedfixture corrected to completed-loadphase; initialfull
finds that one phaseassumption. Final400/400fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload thenrepeat actualQuarryentrance; reconnectalone mayretainpreviously
savedbadposition. No blanketmigrationof contaminatedcoordinates. Actualclientfix
pending; freshreport also has restorednewmissionserverstate, not universalHUDproof.
Evidence: docs/audits/SCENE_ARRIVAL_MOVEMENT.md + scene-arrival-source/recorded-race.json.


## BUILT Research Center arrival mission boundary and tower correction — 1 December 2026

Latest c188e343/215440 nontruncated report:map01_lv005 hero395.87064/95.66866/
295.18268, olde2m1/q002stillProcessing. Actual q20 map005condition completed but
catalog legacy order started appended q002(map003). Uservideo requires e2m1end→e2m2.
Hash-bound reviewed terminal evidence marksq20 completion boundary; exact mapgoal
still evaluated only on real88arrival. Existing sole-main legacyq002on targetmap
restores q20objective then normal condition/missionend, no fakeq002completion.
Earlier/parallel/wrongmap reject; obsoleteq002condition filtered. Source nextmission
linke2m2 preserved, normal notifications/rewards/track/reload idempotence retained.
Actionless source e2m2q0 entry proof extended with explicit reviewed hiddenq0_1
link (one authored hidden destination); q1main goalstarts, hidden realarea/radio
stillwaits. Original fullservergraph unknown; reviewed linkage labeledreconstruction,
not fullroute rewrite. Tower node33/actor950008 relocated fromfloating388.3352/
98.74/290.2348 tohero395.87064/95.66866/295.18268 grid396/295 viaexistingoptin.
Old savednodecorrected withsameIDs; othernodes/connections unchanged. No live-save
edits/GM/gameplay/client/Corechanges. Targeted15/15pass after obsoleteconditionguard
and assertionof actualhiddenactivation (area mayalreadycompleteit legitimately).
Final399/399fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload+reconnect:checknewmissionHUDandgroundedtower; actualclientconfirmation
pending. Evidence docs/audits/RESEARCH_ARRIVAL.md + research-arrival-source/ and
sector-relay-source/research-arrival-report.json/research-entry-review.json.


## BUILT Quarry tower placement corrected to hero — 30 November 2026

User rejects earlier gate2 position (tower on high rock), explicitly requests hero
position in latest20eb0e38 report. Nontruncated report finalmap01_lv003 hero501.84677/
138.65918/326.0889; existing node31/actor950007 at497.17/138.87/332.35 grid497/332.
Preset anchor1555 offset corrected to(-7.32323,-0.21082,-3.2611), grid502/326.
This is user-directed reconstruction, not recovered originalserverposition.
Old EnsureSceneNodes intentionally preserved saved transforms, so config-only change
would not move node31. New opt-in ReconcilePlacement applies only to exact matching
InstKey/template/actor and immutable PowerGate20 (!CanDelete), recomputes grid+world
position/direction on existing instance. Defaultsfalse; other saved nodes untouched.
Normal bootstrap saves changed inventory before context; no live-save edits, ID
replacement, quest/inventory grants, connection reset or Core/client change.
Regression replays recorded old transform, verifies hero/world+grid/wire, stable
IDs, identical other nodes, save/reload/idempotence and unflagged preset preservation.
Prior targeted8/9 found only missing RECONSTRUCTION word in new provenance; restored
explicit label, no behavior change. Final393/393fulltests pass, bothsmokes/3scenarios pass, builds0warnings/errors; audit/index15578/16806/698 anddiffclean.
Bothsmokes/3scenarios andServer/Inspectbuild results recorded below; physical floor/
model alignment still requires userHotReload+reconnect. Standingnative untouched.
Evidence: docs/audits/sector-relay-source/quarry-position-correction.json and
SECTOR_RELAY_TOWER.md correction section. Earlier497.17/138.87/332.35 is superseded.


## BUILT all original Sector Relay Tower endpoints — 30 November 2026

User requests missing tower near Quarry→Research Center plus all maps. Fresh
cb4a2c2a truncated report ends map01_lv003495.6151/139.03848/329.93585 with only
old HubBase gate2; saved areaId301/q22 advanced also confirms scanner progression.
Original factoryPredefineData + specialPowerPole prove8endpoints/4reciprocalpairs
on5factorymaps, not towers on every scene. Restore-SectorRelays.cjs validates source
identity/reciprocalscene/unique int_teleport_zone peer and finite heading; preserves
prior approved HubBase gate2. Adds7missing power_gate_1/int_fac_power_gate_1 presets,
actor950004..950010. New positions are marked RECONSTRUCTION:12m inward+3m beside
source exit using outLinkDirection and nearby floor height. Exact original server
positions unavailable (also inspected originalconfig/five temporaryfactorystates).
Quarry gate2 actor950007 is497.17/138.87/332.35 near report. Common bootstrap/wire/AOI
already support definitions; no engine/Core/client/protocol changes. Stable existing
nodes preserved, no quests/items/tech/power/links granted or live saves edited.
Cross-scene power simulation remains unfinished; each model/floor alignment needs
actualclientverification. Sixnewtests cover5maps/all8nodes, wire/normalactorenter,
reload/traversal/IDs/preservedtower/noinventedpower. Targeted8/8pass. Initialfull391/
392 found one stale total-node assertion (home now has2gates): expected6/7→7/8 fixed.
Final full392/392pass,0warnings/errors (2m09s).
Bothsmokes/3scenarios pass; Server/Inspect0warnings/errors,audit/index15578/16806/698.
Standing enemy native target unchanged. HotReload+reconnect materializes new current
scene nodes; user should check physical placement before treating it as video-exact.
Evidence: docs/audits/SECTOR_RELAY_TOWER.md + sector-relay-source/all-map-*.json.


## BUILT Sector Scanner activation and saved scene areas — 30 November 2026

Fresh45b727d4 report (truncated) +84/20031/unlock logs prove Quarry scanner
was ACK-only:39 absent and q22/404ba8a7 remained0. Exact original tail1117
restores literal map01_lv003/areaId301 parameters omitted from catalog; embedded
hash-bound evidence generated by Restore-SceneAreaConditions, no catalog rewrite.
Common int_factory_area_unlocker/unlock handler uses authored area_id+SceneAreaTable,
current scene/live streamed actor; request props ignored. Saves new nullable world
UnlockedSceneAreas before39/correlated56; IOfailure rolls back and publishes no39.
Repeated unlock resends39, no duplicate progress/resources. Known areas merge into
20/25/39 from source table; introductory areas unchanged, later divisions never
open from map presence. Real persisted-area quest evaluator also runs at normal
active-requirements sync. No invented scanner bool, quest skip or live-save edits.
Six new tests cover all4original scanners, save/reload/travel/repeat, forged props,
wrongevent/foreign/dead/hidden/failedsave and exact condition scene+area.386/386full,
both smokes,3scenarios pass; Server/Inspect0warnings/errors, audit/index refreshed
15578/16806/698,diffclean. Existing Core/client unchanged; standing enemy native
target restored. User HotReload+reconnect then F scanner. Actual animation/model,
construction UI and live quest progression confirmation pending; bandwidth/power
and full interactive graph scheduling are not newly validated by these tests.
Evidence: docs/audits/SECTOR_SCANNER.md + sector-scanner-source/.


## DEPLOYED PRTS Collection / Intel / Media archive — 30 November 2026

User requests archive restoration while continuing leveling. Original UI exists;
missing server bitset/reading producers. Source61entries(51text/8docs/2media),37groups,
15terminaltabIDs,41actorprtsbindings. Current saved8/9/10/11absent despite collected
world actors. Server loads original prts_collect/first_lv/terminal_content namespaces.
Normal login before165 and real collected narrative84 derive entry8/unread9 and
parent10 from source actor prts_id; cross-map historical collected actors recovered.
Never opens from map presence, quest position or arbitrary grants. Read442 clears
only known unlocked unread9;443 records original unique tab11 and only explicit
PrtsReading.prtsId link (unknown targets rejected). New unread added only with new
entry; read/history survives reload. IOfailure rolls back bitsets/no success packets;
existing11retries linked unlock. Literal UnlockPrts action emits/merges/applies
original ID effects; dynamic forms block and unknown IDs rejected. Source native
UnlockPrts242F820/PRTSSystem22E6E20/22E6D60 confirms string IDs/cache kinds. No full
historical mission-graph replay;20unbound-entry unlock producers remain partial.
Texts/radio/images are original client data; no new client DLL or localization edits.
7new tests: real84/442record+bothmedia, parents/read/retry/reload, crossmap collected
vsuncollected, original443tab+linkedIntel+unrelated rejection, mergedliteralgraph,
61numeric/groupbindings and entry/read/terminalIOfailure rollback. Initialfull379/380
caught missing StrIdNumTable guard in partial-assets synthetic audit; corrected.
Completedfull380/380pass (6MSBuild copy-retry warnings from earlier testhost overlap,
not compiler warnings), both smokes,3scenarios pass. Server/Inspect clean, audit/index
15578/16806/698 refreshed,diffclean. Standingenemy native target restored. No live
saves edited/gameplay invoked. Core adds CsPrtsMarkRead442/CsPrtsMarkTerminalRead443;
User closed Alicia; process absence verified. Rebuilt Alicia.slnx Debug successfully,
0warnings/0errors. GUI/server Core match built SHA
8A6F2545EF9210F848544AB6CF1B23EE333AE037863E2FC723B34A189EFA6FC9.
Client diagnostic DLL remains A751B694... and standing enemy targets unchanged.
No gameplay/client launch or live-save edits. User launches Alicia normally, then
reconnects game and inspects3panels/read/play. Actual client rendering/radio
confirmation remains pending.
Evidence: docs/audits/PRTS_ARCHIVE.md + prts-source/. Prior boss/gear changes retained.


## CORRECTED Boss retry recovery for prepared Active owner — 30 November 2026

User confirms previous boss-barrier fix DID NOT help. Fresh170803/session71fd3004
report (truncated) proves HotReload19:04:22, login25at19:05:55 owner10Active3,
InitialStartExecuted=false/started=false, timelineTrue/fightFalse, wall1560True,
player478.66278/123.43754/318.93466 outside StartShape. No restoration log. Previous
Enabled-only retry admission omitted prepared Active, which is not actual Started.
Recovery now admits Enabled or prepared Active with unchanged outside/unstarted,
source-defeat-opening/Start-only-closing/sourcefalse/foreignownership proofs. Started
Active, inside, unknown and unproven owners still retainwalls. No fakeEnd/questskip,
scriptreset, bosskill/respawn/HPreset, live-save edit or client changes. Two added
cases exercise actual ordinary preparation at fresh coordinates and prepared Active
runtime. Existing progressed-not-started expectation corrected, startedActive guard
retained. First full run interrupted without summary on user continuation; completed
rerun373/373passes. Both externalsmokes and3pinned scenarios pass; Server/Inspect
zero warnings/errors, audit/index15578/16806/698 and diffclean. Core still matches
GUI022AC797..., standing diagnostics preserved. Source update built for userHotReload
and reconnect; actualclient retry confirmation still pending. Earlier FIXED heading
below describes the insufficient first patch, not user-confirmed resolution.
Evidence: docs/audits/BOSS_RETRY.md + boss-retry-source/active-retry-report.json.


## FIXED Quarry squad-defeat walls and old retry access — 30 November 2026

User dies at Landbreaker, returns to camp and finds closed entrance. Fresh164147/
5c2c0ff0 report is truncated65..292: death itself NOT retained. Current state q16,
owner10Enabled2/timelineCompleteTrue/fightCompleteFalse, walls1560/1561True and
outside StartShape. Original10 death19->22 OR(allSquadDead25,boss1557)->23/24 opens
walls. Server lacked GetCurSquadAllDead and actual character death event producer.
StateContext now queries selected team/dead flags, excludes reserves; empty/unknown
membership/state blocks. First real KillChar transition emits source OnAnyEntityDie
after dead state update and applies/persists effects. Last dead member opens walls,
partial losses do not. Character entity kind prevents false equality with a same-
number level logicId.119 healing/presentation/checkpoint unchanged; no fakeEnd,
questcompletion, bosskill, enemyrespawn/HPreset or kill-history wipe.
Old stale override recovery extends PreStartBattleBarriers only for Enabled,
unstarted,outside source-proven retry: real allDead opening chain (direct/left
short-circuitOR), literalfalse exact battle walls, Start-only literal closing
writers, original End opening/sourcefalse and no foreignreferences. Unknown/
dynamic/duplicate proof nodes reject; active/inside/started/nonproven retainwalls.
Preserve timelineTrue and q16; ordinary preparation persists corrected wall props.
371/371 full tests pass; final conservative predicate restriction followed by18/18
battle-boundary tests, both smokes and3pinned scenarios pass on final source.
Tests actual3KillChar/119/save, reservealive, no bossdeath/questskip; normal reload
both firstentry and timeline-seen retry; negativeownership/proof/active/inside/
started/unknown-state and entity-kind collision. Builds zero warnings/errors.
Audit/index refreshed15578/16806/698; diffclean. Core matches installed022AC797...,
client/diagnostic loader untouched, standing enemy target preserved. UserHotReload
and reconnect then walk into arena and retry fight; actualclient confirmation
pending. Full authoritative encounter reset/AI/HP/callback scheduler remain separate.
Evidence: docs/audits/BOSS_RETRY.md + boss-retry-source/.


## FIXED Equipment UI slots and legacy bindings — 30 November 2026

User screenshot shows armor in Gloves. Fresh nontruncated162450/session51d9533e
report and current inventory: owned gloves1/3 Slot8, armor2 Slot0, armor4/5 Slot9.
Original UI Hand0/Body1/Kit2/3 differs from native/source PartTypeBody0/Hand1/EDC2
and Item.showingType8/9. Grant stored showingType; craft overwrote with partType;
EquipGear treated0 as unspecified and used saved slot instead of requested slot.
EquipmentSlots now separates identities for grants/craft/compatibility. EquipGear
honors requested slot, validates type (0 is Gloves), moves Kits across2/3 or owners
by removing previous slot/item binding; preserves displaced items and suit counts.
51 validates real character/original minWearLv. Normal-login reconciliation before
100/60 repairs known legacy slots, preserves instanceIDs/attributes/locks/new flags,
reserves valid bindings and returns conflicting extra pieces to gear depot, keeping
all items. Unknown/unsupported parts unchanged. Generic LoadFromSave stays faithful.
Native287C7E0/287E980 confirms90 oldowner removal searches map by equipmentID, so
same-owner Kit moves need no new Core fields. Lua paper stats calculate real instance
modifiers on client; no speculative double addition to server attributes. Complete
authoritative battle modifiers/passives/gear enhancement remain separate boundaries.
11new tests including2real login handshakes, saved migration/idempotence, threegrant
categories, real51 minimumlevel/slot cases, twoKit moves/suits/conflict preservation.
361/361full tests, bothsmokes and3pinned scenarios pass. Server/Inspect zero warnings,
audit/index refreshed15578/16806/698, diffclean. Core remains installed022AC797...;
no GUI/game closure or client replacement. Standing native enemy target restored.
UserHotReload/reconnect then inspect Armor/Gloves and operate bothKit slots. Actual
new client screenshot/click confirmation pending; no live-save editing or gameplay.
Current session also shows previous AutoFill upgrade packets succeeded: Pelica30,
Endmin25; Source remains explicitly deferred. Evidence/native/source/report hashes:
docs/audits/EQUIPMENT_SLOTS.md + equipment-slots-source/.


## FIXED Character stage1 Auto Fill zero-count rows — 30 November 2026

User reports20..30 upgrade rejected despite available new-family materials; Source
still does not click and user explicitly postpones it. Do not continue Source fixes
or claim its navigation user-confirmed. Current original client/diagnostics retained.
Fresh nontruncated9e03abcf report161426 and current detailed log show Chen obj3
break42/seq32->stage1, then41seq33/34/65bytes:2_2=0,2_1=166,2_3=0. Both rejected
error4 before spending. Original client includes unselected omitted-count zero rows.
HandleCharLevelUp now validates original ID/stage/exp, ignores valid zero rows in
aggregation/consumption, requires at least1positive row. Negative/unknown/wrongstage
(including zero), overflow, aggregate count and gold validation stay atomic. No grant,
resource migration, promotion bypass, live-save edits, Core/client change or restart.
Exact request tests20->30 spend166of246 and1474gold; belowcap12->21/3EXP/107gold.
Verify notifications/UpSeq33/saved profile/inventory/wallet, absent unused card keys;
4negative variants unchanged. All8 character tests,350/350full tests, both external
smokes and3pinned scenarios pass. Server/Inspect zero warnings/errors; audit/index
refreshed15578/16806/698; diffcheck clean. BuiltCore matches installedAppCore
022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
User HotReload/reconnect then retry actual upgrade. Actual client confirmation
pending. Source is DEFERRED after user failure report; wiki292->167 read flow seen
in fresh session but does not prove Source navigation. Evidence/source/ZIP hash:
docs/audits/CHARACTER_AUTOFILL.md + character-autofill-source/.


## DEPLOYED Item Source navigation and owned-item encyclopedia — 30 November 2026

User requests Source/database clicks on Glowderma card. Current save has no Wiki2
or UnreadWiki3; latest.log lacks291/292, so exact native click error not captured.
Original Lua disables gather Source when empty mapId; gather_001 original empty,
shared by6WesternWildlands mushrooms/seeds. WikiCtrl rejects status0; native
22EDFE0 confirms unlocked/unread sets. Original wiki_id namespace maps Glowderma11.
Server now loads original item-bound wiki map, derives Wiki2/UnreadWiki3 from real
FoundItem1 after owned-inventory reconciliation, preserves historical/read state,
saves additions atomically/rolls back IOfailure. Actual291 validates known discovered
item;292 clears only unlocked unread, dedupes and persists. No grants/quest skips,
all-entry unlock or direct live-save edits. Enemy/tutorial unlock and pins separate.
Source requires client change: separate metadata/ABI-guarded ItemSources hook on
ItemObtainWayData.get_mapId; original-first empty gather_001 ONLY gets original west
HubBase camp_lv001_61 as REGIONAL map landmark. Explicit UI reconstruction, not
recovered original mapId or exact spawn of all6items. Other/authored/null/error
results preserved; original HasMarkIcon/cinematic/dungeon restrictions remain.
No teleport/markunlock/Lua injection/table-memory edits/localization changes.
344/344 .NET tests (3new),5/5Rust tests, both smokes and3pinned scenarios pass.
Existing guide TCP assertion now selects FoundItem166 by type because wiki166
notifications legitimately accompany it; initial full run caught that old assumption.
Server/Inspect zero warnings/errors; normal and diagnostic Rust release builds pass.
Audit/index refreshed (15578nodes/16806links/698findings), both repo diff checks pass.
User closed Alicia and game. Verified both absent; rebuilt Alicia.slnx Debug:
0warnings/0errors. Installed diagnostic-enabled client through guarded installer,
readback SHA A751B69432AA69E6D9104FD5F6366C4A8D5C593204C86074C7B4A85940435143.
GUI Core matches built Core SHA022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
DynamicServerManager selects rebuilt src/Alicia.Server/bin/Debug/net11.0 server.
Original108578251C20 rollback preserved; previous794EDC...diagnostic DLL + old
installation manifest backed up separately in %APPDATA%/Alicia/native_diagnostics/
before-item-source-20261130-181104. Localization dictionary/config hashes unchanged.
Standing enemy snapshot target preserved. Normal native release SHA38FE2746DD7B0F512CE0B2FDE52228CD47D1B82D2147CBB8A03495D3B599AB2E
remains built; Client uses diagnostic variant above. No launch/gameplay/HotReload
or live-save edit. User starts Alicia + game normally, then checks Glowderma Source
and wiki icon; actual UI rendering/navigation confirmation remains PENDING. Regional
Source link is explicit reconstruction, not an exact gatherable tracker. Details:
docs/audits/ITEM_SOURCE_NAVIGATION.md + item-source-navigation-source/.


## FIXED Overworld revival scene/script presentation recovery — 30 November 2026

User reports mechanism disappearing after full squad defeat; asks about stronger
reset. Reports153807/153915 share f3e002df, both truncated33..283 and257..489,
together retain deaths88/124/179 and119revival188/UpSeq125. Checkpoint move from
490.32916/117.9065/287.4533 to428.37/120.68/421.19; old packets87/25reason1(no
LevelScripts,charsonly)/30/21charsonly. Final owner12Active3/stage0, lifters1552/1553
and switches1267/1268 serverstreamed/alive despite clientabsence. Native22A6810
applies suppliedscripts then2691950queues local Enabled→Active recovery;26900B0/
268FE10cache/reactivate originalactiveIDs. Exact failed modelcallback remains
unknown; packet omission/stale serverpresentation membership are observable.
Revival25 and rest25 now include saved PackedLevelScripts.119 invalidates only
transient interactivepresentation22before25, re-evaluates checkpointAOI and re-enters
eligible surviving interactives21after25/30, preserving sourceIDs/transforms and
savedprops. Enemy/NPC membership not invalidated; ordinary AOIchange atcheckpoint
still applies. No globalStart/Active replay, fakeEnd, quest skip, death/Hide/reveal
wipe, enemyrespawn/HPreset or livefileedit. Existingcheckpoint and50%ratio unchanged.
341/341 fulltests (3new), both externalsmokes and threepinnedscenarios pass.
Two-map/repeated119tests check25scripts,22→25→30→21order, props/dead/hidden, no
37restart/quest/TP, stable savedstate and no duplicate nextAOIenter. Separate live
enemy/NPC membership invariant. Server/Inspectclean; audit/index refreshed,diffclean.
Core source/schema unchanged (App26B4A012...), GUIclosure unnecessary. Nativeenemy
target restored, collector/loaderpreserved. UserHotReload/reconnect then die/revive
and inspect/operate platform; actualclient repeateddeath/modelconfirmation pending.
Source/native/report hashes: audits/REVIVAL_SCENE_RECOVERY.md + revival-scene-source/.
Full encounter retry/cross-scene checkpoint travel/generalNPCreset remain separate.


## FIXED Quarry premature battle entrance barrier — 30 November 2026

Fresh nontruncated152012/session8cea16ef report: map01_lv003479.349/123.31/317.375,
e2m1_q#15, battle wall1560 savedtrue; nearby50006/q19 is a different questlock.
Owner10Active3, timelineComplete/fightCompletefalse. SourceStartShape30m center
484.77/117.93087/281.03; player~37m away, inside105m/75m ActiveShapes. Legacy
server executed OnScriptStart on activation and closed1560/1561 before the smaller
native start zone. CentralStart guard now uses bound leader position/all startup
entry paths; missingposition defers spatial Start. Active-only mechanisms preserved.
AlreadyActive pendingStart executesonce when entering originalStartShape, through
normal movement effects, no Active replay. Source-false old battle walls reproject
at normal scene preparation only outside/unstarted/initial-public-property owner,
literal reachable Start-on/End-off + no other graph references. Unknown/malformed/
external/bounded evidence retainswalls; planbeforemutation. Progressed/started/
inside cases and unrelatedquestlocks remain. No fakeEnd, questcompletion, bosskill,
respawn, actorReveal cleanup or livesavefile edit. SourcecallbackShow1557/AI/death/
GetCurSquadAllDead remain partialserver boundaries; originalclient owns cutscene.
Final338/338 full tests (8new cases), both external smokes and three pinned
scenarios pass. Tests exact54/107preparation only, actualstart/walls + original
clientcutscene/callbackboundaries, no repeat, normal preparation/persisted old
wall repair and unchanged q15/timeline/position, negativeguard/idempotence.
Server/Inspect buildclean, audit/index refreshed, diffclean. Coreunchanged; standing
native enemy target remains installed; noGUIclosure. UserHotReload/reconnect and
walk toward sound, then confirm cutscene/nextstage; actualclient result pending.
Evidence: audits/QUARRY_BATTLE_START.md and quarry-battle-start-source/.
Switch appearance confirmed earlier; stable switch-motion check remains separate.


## FIXED Quarry switch property-feedback loop — 30 November 2026

User confirms switch/platform appearance after spatial-owner fix, but interaction
loops continuously. Fresh150219/session6c133b48 report is truncated257..495,
164command94/zero104. Retained292 is580.is_on=true; old response28ACK+four28
mechanism corrections+49stage. Header short-name collision treated ScriptEvent
_propertyKey=stage as an entity is_on subscriber, and unparsed blackboard list as
wildcard. This reset switches/floors at old stage, then changedstage; native client
replied again. Header values also incorrectly coerced integer stage to bool.
Match separate script/entity owner, actual key and resolved actor/list. Unknown
lists block, never wildcard. Preserve scalar header value type. Typed same-value
sets do not generate new public script effects;94 unchanged fields ACK-only with
originalUpSeq/ClientOperate=true. Native22A7170+Proto metadata confirms that flag
is skipped on client; keep authoritative changed correctionsfalse. Publish only
actual changed interactive values; persist changed script properties separately.
Foreign-scene94 ACK-only, no same-number currentactor mutation. No per-switch
cooldown/inputlock/forcedfloor/timer or live-save reset. Full callback/nested/old-
value/property event scheduling remains partial; client owns stagecallback/motion.
QuarrySwitchFeedbackTests use exact retained94 and original stage callback to model
both directions and prove finite convergence, duplicateACKonly, unrelatedowner12,
typed/key/list isolation, savedstage/noquest/noTP. Initial full329/330 had5s travel
TCPtimeout; that test passes alone, repeated fullwithout parallelbuild330/330pass.
Both external smokes and three pinned scenarios pass; Server/Inspect clean.
Script audit/index refreshed, diff clean; standing native enemy target restored,
collector/loader intact. Core source/schema unchanged; no GUI closure needed.
User Hot Reload/reconnect, press once and wait for platforms; stable original-
client switch response/animation still pending. Appearance is confirmed, not full
interaction. Evidence audits/QUARRY_SWITCH_FEEDBACK.md + quarry-switch-feedback-source/.


## FIXED Quarry switch/stone-platform spatial owner activation — 30 November 2026

Fresh report143933/sessionab1c3eb6 ends at map01_lv003352.276/118.508/271.301.
Switch580/588 and lifters1549/1551 are alive/defaultHidefalse/streamed, but original
owner11 remains Enabled2. Its source40m StartShape contains the player; graph has
OnScriptActive, no OnScriptStart. Native CollectInteractiveSpawnData2659200 gates
owned actor start via AllowEntityToStart268FC10, permits runtime6/7. Thus server
streamed is not proof of visible model initialization. Collision is static separate
source content. Spatial activation incorrectly required rootOnScriptStart while
the nonspatial activation path excludes scripts with shapes. Fallback to root
OnScriptActive now preserves spatial/quest/Disabled/phase/dialog/root guards;
OnScriptStart-present scripts still use their own start guard. No forcedglobal
activation/show, source template/position/collision edit, quest skip or save edit.
Source inventory30Active-only spatial graphs, not a claim every branch restored.
SetTargetPropertyInt now supports only literal local target/single-key/literal
integer, dynamic/nested forms block. Original11 stage0/1 restore branches publish
and persist current_floor/is_on; client owns motion/UI/timing. General callbacks
and chained property-event scheduling remain separate partial limits.
Final328/328 full tests (5new), both external smokes and three pinned scenarios
pass. Includes actual production leader-move37-before28/persistence/noquest/noTP,
range/Disabled/quest guards, stage0/1 and reload, unsupported integer forms.
Server/Inspect builds clean; audit/index refreshed; standing native enemy target
restored, loader intact. Core source/schema unchanged; no GUI closure needed.
User Hot Reload/reconnect and walk slightly near switch580 to trigger proximity;
actual original-client model/switch response/moving-platform confirmation pending.
Evidence: audits/QUARRY_SPATIAL_MECHANISM.md and quarry-mechanism-source/.
Previous TP and Sector Relay client confirmations remain separate/pending.


## FIXED Tele-Protocol Point activation and map availability — 30 November 2026

Fresh report142336/session6700246d event162/84/seq98 activates Quarry514;
server saved is_enabled/checkpoint and sent28/56, but never45. Source mapctrl
requires Campfire marker Active2; default Inactive1 only offers Track. Native
enums confirm states and TeleportReason.Map0. Original TeleportToEntity23E9D50
uses destination level/entity data + authored position/rotation properties,
not destination AOI. Actual living/streamed int_campfire activate now sends45
with original static marker2, not request mark_id; other events/dead/not-visible
reject. Login44 derives old openings from per-scene is_enabled including foreign
maps, without save migration or automatic activation. Client101 cannot unlock or
undo authoritative activation. All14 original Campfire mark bindings on5maps
covered; no invented marks for map7/unnamed source actors lacking table entries.
323/323 full tests (7new), both external smokes and three pinned scenarios pass.
Includes exact report84 body, saved legacy opening across map login, all14bindings,
forged request mark_id, invalid activation and local/cross-map Map0 request path.
Existing103/46 and24→88→25 lifecycle preserved; no live save edit/quest credit.
Server/Inspect build clean; audit/index refreshed; native enemy target restored.
No Core source/schema changes. App Core SHA26B4A012... remains installed. Current
build Core SHA411F06FB... differs only in AssemblyInformationalVersion (Git revision
53b49ecb→55c0a806); PE comparison confirms identical type/method signatures, method
IL and other custom attributes. No GUI replacement/closure required for this fix.
User Hot Reload/reconnect then inspect Teleport button and actual arrival; client
appearance/interactive trip confirmation pending. Evidence: audits/TELEPORT_POINTS.md
and teleport-point-source/. Sector Relay Tower client appearance still unconfirmed.


## RESTORED RECONSTRUCTION: missing Sector Relay Tower — 30 November 2026

Fresh report134739/session915d8ac1 ends on map01_lv001, e2m1_q#004,
position736.2577/100.1166/229.17908, with no power_gate_1 node. User's Alpha
reference shows tower during source40007/radio_e2m1q25/cameras40001/40002.
Original FactoryTable category19 → FCNodeType.PowerGate20, original interactive
int_fac_power_gate_1, DP InstKey map01_lv001_power_gate_2 → map01_lv003 gate1.
Exact original server position unavailable. User explicitly approved reconstruction:
world757.62/97.6898956/209.02, grid(-420,143), direction2; height from anchor40040,
offset5.58/0/-7.19. Config provenance labels this; actual model/height need client
confirmation. Stable bootstrap adds one node/actor950003, preserves player nodes
and IDs across save reload; no live save edits, quest credit or resource grants.
Original component enum has no PowerGate payload; native234CED0 wrapper has only
placeholder string. Minimal node20/transform/InstKey/interactive serialized; no
invented StablePower generation. Cross-map electricity and peer tower placement
remain separate, not declared restored by the source endpoint metadata alone.
316/316 full tests, both external smokes and three synthetic scenarios pass.
Storage test now hydrates its existing node like production to reserve ID7.
Synthetic scenarios explicitly opt into changed assets (AllowAssetMismatch=true),
retain original ZIP/SHA/inputs/endpoints; real report replay remains strict by default.
Server/Inspect builds zero warnings/errors; audit/index refreshed, diff clean.
Core unchanged26B4A012..., no GUI closure needed. Standing native enemy target
restored, collector/loader intact. User Hot Reload/reconnect then inspect rock;
actual original-client appearance/UI confirmation pending. Evidence/checksums:
audits/SECTOR_RELAY_TOWER.md and sector-relay-source/.


## RESTORED RECONSTRUCTION: repaired-base stealth phase retirement — 30 November 2026

User confirms old stealth behavior should not operate in repaired-base phase; asks
about stale scripts/NPCs. Same map01_lv001 contains merged source sub-levels; live
phase/state gates remain partial globally. Fresh717c23b6 report131855 is truncated;
retained event371/103/seq253 requests explicit zero position/reason1, echoed46 then
falls toY=-150.51535. e1m3 is already3; old70004 checkpointpos4 remains. Original
scene5 emits MoveSneak when e1m3 completes, also checks on reconnect. Handler was
missing; Perlica has no implementation. Native GetEntityPosition23E4A00 returnszero
for missing EntityPtr; authored pos4 anchor70746 is463.33548/106.747696/409.5592.
Exact MoveSneak relocation/retirement behavior is unavailable. User-requested
bounded RECONSTRUCTION retires only70004 and21owned objects (10enemies/11interactive,
NO NPCs) after actuale1m3 completion. Initial context/state/activate/force/cache,
AOI/create/reveal/reset share gate; no dead/kill/quest credit or mass-hide writes.
Normal mobs/Qin40037/other maps preserved; active early stealth stage stays allowed.
Actual mission completion publishes112 before37 so original client music cleanup
can run. Source MoveSneak and mission completion notify retirement; saved properties
survive. Queued same-scene reason1zero reset gets46 at unchanged transform/UpSeq,
no origin teleport. Already falling save is not edited/rewound. Active-stage missing
checkpoint streaming and general NPC/world phase completion remain separate work.
314/314 full tests pass (four new regressions), both external smokes and all three
pinned scenarios pass. Server/Inspect builds clean. Audit/index regenerated; diff
check clean. Core unchanged26B4A012..., no GUI closure needed. Native evidence saved,
standing enemy targets restored, loader intact. User Hot Reload/reconnect/test fight;
actual original-client confirmation pending. Do not generalize this policy to all
completed-mission actors. Details: audits/STEALTH_SCENE_PHASE.md and stealth-phase-source.


## FIXED AIC → Quarry acceptance must preserve the base-gate walk — 30 November 2026

Fresh nontruncated report125929/session69517b27a111404fbe311704c265918f proves event165
315/seq114 finishes e1m9 d0d84f/1994fa00 after Andre, accepts e2m1_q#001 then wrongly
emits24 to map01_lv003. Generic acceptance used Mission.SceneId as transport.
Original q#001 and its Qin tracking are at Hub Base; Qin40037 source position
573.817/106.034/202.171, both initial dialogue targets remain map01_lv001; q#004
later waits for actual quarry entry. No quest/catalog ordering change was needed.
Acceptance now preserves current map/position and demanded NPC/tracking; retain
only guarded established post-FMV e0m1-complete→e1m1 dg003→dg001 compatibility
handoff. Explicit client/script travel and reviewed e1m8 TravelStage stay separate.
No travel from map-objective activation alone. Already misplaced live character
and quest progress are not rewritten or automatically returned; player can use
ordinary map travel back to Hub Base and continue the still-active Qin objective.
Two new production-handler tests use exact report315 body, assert no24/88, actual
Qin40037, reconnect, both dialogues→q#004 still incomplete; preserve prologue trip.
Final310/310 tests, both external smokes and three pinned scenarios pass. Server/
Inspect builds zero warnings/errors; script audit/index refreshed, diff check clean.
Core unchanged (26B4A012... previously installed). User Hot Reload/reconnect needed;
actual corrected walk/client confirmation pending. No gameplay launch/save editing.
Details: audits/MISSION_ACCEPTANCE_TRAVEL.md and mission-acceptance-travel-source.json.


## RESTORED Basic FAC research lifecycle — 30 November 2026

Fresh report122828/session45b44bc10b374198a0ae5711ab841bda contains both saved
miner_1 nodes19/21 and current d0d92a/CheckUnlockTech(Basic FAC).200.Stt was empty;
211 and quest predicate had no implementation. Original32node projection now sends
saved states and504 placed-template progress/flags; placement/dismantle update204.
211 checks source pre-nodes/previous layer, actual materials and supported501action.
Cost25powder, blueprint1, pole10/diamond30 and technology/formulas commit atomically;
failed write rolls back, retry/reconnect cannot duplicate rewards. Zero-count UI
unlock reward is not a second grant. Basic building blueprint has no manual recipe
link; no invented205. Normal CheckUnlockTech(PropertyKey) advances real quest only
after actual research; reconnect evaluates persisted unlock. No live-save edits.
Scope: generic16regular501blueprint nodes when all gates met. Other502/2004/3000/5001
and special actions remain rejected;511production criteria remain false pending
original meaning/durable producer. Perlica useful count/action comparison, not proof
of entire server semantics. Native6010CheckInPowerMinerCount is unrelated to504.
Final full Debug suite308/308 passed, including six new research regressions:
count/reload, actual unlock/reward/quest/retry, failed-save rollback, invalid gates,
dismantle wire order and distinct composite leaves across reconnect. Both external
smokes and three pinned scenarios pass. User closed Alicia; full Debug solution
zero warnings/errors. Script audit/index regenerated; diff check clean.
Source/App Core SHA25626B4A01204D472536A4BF5B61B568E7B8C2BFF467C7EB4816C4C821885F6E0BB
matches. Native source evidence retained; standing enemy targets restored, loader
unchanged. User launch Alicia/reconnect/open Tech Tree: expect Basic FAC2/2; manually
research for25powder, then check rewards/quest. Original client confirmation pending.
Details: audits/FACTORY_TECHNOLOGY.md and technology-source/manifest.json.


## RESTORED mining timer units and discovered-beacon formulas — 30 November 2026

User confirms initialized rig/pickup but screenshot shows34560s and empty Formulas.
Fresh live log14:11:44 has221 rate15; the old114818 ZIP predates this state.
Native concrete get_generalTotalProgress2393E50 returns literal518400000 (1EE62800),
so original Lua total/(rate*1000) reproduces34560 exactly. Only outgoing collector
progress/rate now scale to native units: source30000→259200000,15→129600,4s/50%.
Saved progress/table60000 and approved four-second server cycle stay unchanged.
Local feedback is preloaded after context/scene and refreshed on power/cache sync
so once-only panel initialization does not precede its asynchronous202 response.
Miner references are gated by original IsItemFound(building beacon), not Visible.
Original item_id.dic now maps actual owned items/player-placed beacons to FoundItem1
bits; preserve history and unknown/unowned/recipe-only exclusion. Save before166,
login reconcile before165; no resource/unlock/quest grants. Numeric miner1beacon225.
302/302 tests pass (four new MiningUiContractTests), both external smokes and three
pinned scenarios pass. Server/Inspect builds zero warnings/errors. Script audit/index
regenerated and diff check clean. Core unchanged (51A7F103... preceding installed
version). Native source windows/checksums retained, standing enemy targets restored.
User Hot Reload/reconnect/open rig/Formulas; actual corrected duration/list pending.
Details: audits/MINING_UI_UNITS_DISCOVERY.md, superseding old15work/ms wire claim.


## RESTORED miner panel and approved mining reconstruction — 30 November 2026

Fresh report114818/session7d7c9354: placement quest advanced, d0d890c now awaits
real guide_group_open_miner. Player.log proves FacMinerCtrl:59 nil cacheTransport;
server sent only Collector. All collectors now have source-required outputcache51
and cacheTransport26, preserving collector16/component ID. Native234C460/Lua prove
unconditional consumption; original FactoryUIHelper only signals panel-open after
initialization. No guide completion is forced from focus202.
User explicitly authorized marked mining reconstruction.84 original scene/prototype
anchors select a compatible single mineral under original rotated footprint.
One ore/cycle; source speed250/tickBased60000 with existing reconstructed60frames/s
means4seconds at base rate. Exact density/depletion unknown: renewable deposits,
no density multiplier/offline accrual. Source buffer50/power/disable/overload gates,
atomic progress+output rollback, recharge resume, output12/14 and common belt source.
Miner1 works buffer/belt; miner2/3 wireless/drone toggle remains unsupported.
Original221 feedback now carries collector work/ms/current progress so UI can animate;
Undo/unmatched focus gets no collector entries. Core required user closure/rebuild.
298/298 tests pass (five new cases), both external smokes and three pinned scenarios
pass. Full Debug solution zero warnings/errors after user closed Alicia. Source/App
Core hash51A7F103F19E3AA531F8FE90E98B232EE6300051A4F7780D364400FE8DBE9DBC.
Script audit/index regenerated; diff check clean. Native evidence retained and standing
enemy collector targets restored; loader unchanged. User launch/reconnect/open powered
existing rig; expect initialized window and one ore per4seconds to output, then pickup.
Actual UI/guide/animation confirmation pending. No live-save/resource/quest edits.
Details: audits/MINING_RIG_PANEL_PRODUCTION.md and mining-source/source-manifest.json.


## Mining rigs0/2: original mission-area geometry — 30 November 2026

Fresh report112628/sessionbd1f411c has saved miner_1 nodes19/21 in e1m9_13 sphere15,
but building evaluator searched only int_building_area/area_id. Shared lookup now
also resolves original mission_area_uid; SceneTriggerGeometry uses known sphere
shape2 default when absent, retaining explicit instance overrides. Both captured
positions count; second was outside old default box halfwidth5. Original typed
reference1132/a79804fd explicitlystateAny10/count2: no invented production/power gate.
Pole footprint coverage now includes native Collector miners as well as Producer.
Captured small pole22 covers19, NOT21; normal wiring/coverage still needed for second
rig's power. Quest advancement/power is NOT mining simulation; resource selection,
progress/output/depletion remain separate. No save/catalog/target/coordinates edits.
293/293 tests pass (three new MiningRigObjectiveTests), both external smokes and all
three pinned scenarios pass. Server/Inspect builds zero warnings/errors; script
audit/index regenerated, diff check clean. Core unchanged. Server ready for user
Hot Reload/reconnect; existing saved rigs should be counted without rebuilding.
Actual HUD/power UI confirmation pending. PPE stage progressed in this session;
that is observed later quest state, not universal inventory UI confirmation.
Details: audits/MINING_RIG_OBJECTIVE.md with report/source hashes and limits.


## Assembly equipment physical Bag and formula-read warnings — 30 November 2026

Report110128/session4debc50d: building_unit_1_5 crafting succeeded (231→101/217/234),
but Active PPE I/InstId2 was routed directly to Depot3. Original d0d86f requires
physical PlayerHasItemInItemBag>=1; native22AC300/22AC5A0 call GetItemCountInBag22B1490,
which scans physical cells. Do not fake this predicate with total/depot ownership.
Shared98 equipment assembly outputs now retain an actual instance in Bag using
SavedEquipInstance.BagGridIndex,101/100 Bag.Inst, separate depot projection and single
ownership count. Preflight full Bag, reuse freed material slot without delete,
move/swap/tidy/stash/discard/reload/lock preserve identity. Stash writes and lock72
save failures roll back; lock72 no longer merely echoes. Bag gear is stashed before
EquipGear. Existing depot pieces stay untouched; user must craft a new piece normally
after reconnect to test. No resource grant or automatic quest completion. Gem/item
routing unchanged. Numeric432 clears only requested existing UnreadFormula14 bits,
with persisted rollback and167 removal, distinct from229 string read markers.
290/290 tests pass (six new cases), both external smokes and three pinned scenarios
pass. Full Debug solution clean, zero warnings/errors, built after user closed Alicia.
Core/App hashA80076FDB282D9D84B1AC8E94C867C982A788BD928A00121C4A70946D3E1DCEA.
Audits/index regenerated and diff check clean. Native read-only evidence retained;
standing enemy collector targets restored, loader/gameplay untouched. User launch
rebuilt Alicia/reconnect/new craft required; actual physical Bag/UI confirmation pending.
Details: audits/ASSEMBLY_STATION_EQUIP_BAG.md, including source/routing inference limits.


## Factory output cache transfers — 30 November 2026

RESTORED shared203 receipt semantics: CHANNEL_ITEM_TRANSFER is a reusable UI channel,
not a transaction ID. Report104358/acebe7c8 shows repeated identical payloads with
new UpSeqId receiving old success without mutation. Bounded256 session receipts
now use UpSeqId+canonical body hash; new clicks/replenished buffers execute, actual
retries replay and same-sequence/different-body rejects. Legacy saved receipts are
preserved/inert; there is no durable cross-connection retry guarantee.
Captured Op14/tag24 cache-to-Depot now has the original Core request/result schema
and an atomic validated server handler with101/factory-sync/223 then item evaluation.
284/284 tests pass (six new cases), both external smokes and all three pinned
scenarios pass. Full Debug solution built after user confirmed Alicia closed:
zero warnings/errors. Core hash85B6D01CE12F94F243495E8737577E0020F008241833D0748F97729E57E819F7
matches GUI copy. Script audit/index regenerated and whitespace check clean.
Initial checks used isolated in-repo artifacts while GUI open. An old construction
test reused a successful sequence for a different operation; corrected the fixture
to use a new sequence, preserving its original NoBuildingItem assertion.
User must launch rebuilt Alicia/reconnect; actual UI transfer remains pending.
No live-save edits, resources, quest skips or game/Hot Reload launches by assistant.
Details: audits/FACTORY_CACHE_TRANSFERS.md (report/source hashes and bounded scope).


## Resource HUD labels/counters swapped — 30 November

Report102047/sessionf3a1904e: d0d86g quartz complete52/ore incomplete1; inventory
quartz57/ore1. User screenshot shows Krystallite1/10, contradicting correct server
IDs. Original MissionHudCtrl pairs description list and state list by index; server
sent SortedDictionary condition-ID order, opposite authored ore/quartz order.
Shared BuildClientObjectives now supplies source order for110/116/admission/next/
hidden/area notifications. Stored values, save schema and progression unchanged.
Two tests cover asymmetric real pair, serialized native-default consumer, reconnect,
real guide successor and known multi-objective quests. Final278/278 tests, both
external smokes and three pinned scenarios pass. Inspect/Server clean build;
script audit/index regenerated and diff check clean. Core unchanged. User Hot Reload/reconnect after ready;
expect correct Originium Ore1/10, completed Krystallite hidden. Actual HUD pending.
Details: audits/OBJECTIVE_WIRE_ORDER.md, including separate Core constructor default caveat.

## Assembly Station crafting: all original recipes / approved rolls — 30 November

Report092925/sessionefef6dd3 confirms processor18 repaired and real d0d86h guide,
but blank recipe list. Native288B800/288C540 proves IsCraftUnlocked reads the
FormulaMan.Unlocked set. Seven initial level1 recipes now admitted; item-gated
recipes unlock from owned source items and persist, all original level gates kept.
Shared230/231/232/233 handler validates processor/repair/scene/region/type/count/
full materials/selected distinct unlocked unattached gems; creates real instances,
atomic save/rollback then101/217/234 and real quest reevaluation.229 read markers.
User explicitly approved gem1primary+2differentextra/first-level source effects and
refine+5% base attributes for1point at original allowed recipe/level; both are
RECONSTRUCTION, not recovered Alpha distributions. Exact native gem wire is
termId:cost (22C16E0); source first-level costs may be10. Saved terms/totalCost,
instance IDs and node points survive reconnect; recorded random seed reproduces rolls.
Current level1 remains; no upgrade/worker/technology/guide bypass was added.
Core/GUI rebuilt clean while observed closed, hash8478A17E1790EBEF9C7E582540AB4384C
B18AAC4BA2ECEF2A188E35F846E70C1; user relaunched for native read checks. Final276/276
tests pass, including all200 original recipes and approved reconstruction policies.
Both external smokes/three pinned scenarios pass; Inspect/Server clean build and
audit/index regenerated. Core remains same installed hash. User Hot Reload/reconnect/open station.
Actual final craft/render/reward confirmation pending. Native targets restored.
Details and explicit source/policy limits: audits/ASSEMBLY_STATION_CRAFTING.md.

## Assembly Station preplaced instance restored — 30 November

Report090752/sessiona45f7d06: d0d83f active, sp_proc_sta_1 absent, only hub repaired.
User requested original building restoration. Existing retained factory_state_3 has
processor at(21,-20)/face2/level1; exact text hash reverified. Single-state placement,
NOT hub-style consensus; snapshot broken=false is not imported. Original repair
row requires5 item_crystal_powder. Embedded selected placement now bootstraps one
repair-bound physical Special17/25 node; type20 registered in200 Processor.Machines
level1. No invented Interactive wrapper; no resource/progress/quest edits or grants.
Two new repair/context/reload/cost/retry tests; final260/260 tests, both external
smokes and three pinned scenarios pass. Inspect/Server clean build; audit/index
regenerated and diff check clean. Core unchanged.
After ready: user Hot Reload/reconnect, verify Assembly Station visible/Repair, pay
original five powder and observe actual quest transition. Actual UI pending.
Details: audits/ASSEMBLY_STATION_PLACEMENT.md; full processor crafting remains separate.

## RESTORED: global factory formula reference lists — 30 November

User explicitly requested all known buildings and a restoration note. Report090107
has empty Shredding formula panel; actual200 lacks machine recipe IDs. Original
FormulaCtrl -> FactoryUtils.getBuildingCrafts filters IsFormulaVisible. Shared200
Visible now covers all four authored recipe families: manual16/workshop22/machine60/
manufacture4, no building allowlist or Unlocked changes. Manufacture display does
not implement queues; technology execution restrictions remain separate. Fuel/miner
discovery and processor-specific UI retain original separate predicates.
FactoryFormulaVisibilityTests covers serialized200/all original collections/reload/
locked exclusions. Final258/258 tests, both smokes/three scenarios pass; Inspect/Server
build clean and script audit/index regenerated. Core unchanged. User Hot Reload/
reconnect/open Formulas after ready; actual display still awaits client confirmation.
Detailed restoration marker: audits/FACTORY_FORMULA_VISIBILITY.md.
Report also confirms Origocrust stage progressed to d0d82g.

## Origocrust in bag not credited — 30 November

Fresh report083801/session59b041f1 contains6 item_crystal_shell in Bag, confirmed
by actual101; d0d81i requires5 but remains0. Machine extraction and belt pickup
omitted item-condition evaluation. Both now use the existing item/blueprint
notification evaluator after successful committed operation/reply. Rejections and
receipt retries remain unchanged. Scene-load reevaluation already handles existing
bag contents. Two real-dispatch test cases cover original quest, invalid component,
buffer-not-bag, pickup, reply ordering, inventory/mission persistence and retry.
257/257 tests, both external smokes and three pinned scenarios pass. Inspect/Server
build clean; script audit/index regenerated; diff check clean. Core unchanged.
User Hot Reload/reconnect after ready.
Actual client advancement pending. See audits/FACTORY_PICKUP_QUESTS.md.
Latest report also confirms previous building objective has progressed beyond d0d80l.

## Refining/Shredding placed but objective 0/2 — 30 November

User confirms crafting and visible placement after the CON-Term level fix.
Report010633/session30dc9ff6 has successful nodes14/15 but active d0d80l remains0.
Original c57e5506 AND contains two CheckBuildingStateInArea leaves; old building
evaluator ignored nested conditions. Shared recursive leaf evaluation now preserves
counts/AND/OR and authored scene/area/power filters. Active quest sync reevaluates
persisted nodes on reconnect; no need to dismantle/rebuild. Two new tests include
captured coordinates, duplicate/wrong-scene/outside-area and nested count2/guide.
255/255 tests, both external smokes and three pinned scenarios pass. Server/Inspect
builds have zero warnings/errors; script audit/index regenerated. Core unchanged.
After ready: user Hot Reload/reconnect; actual quest advancement remains unconfirmed.
Evidence: audits/BUILDING_COMPOSITE_OBJECTIVES.md. No live saves/items/quests edited.

## CON-Term placed / blank recipes due to level0 — 30 November

Userconfirmedbeaconplacement+panel. Report005122/e5a75d8/SHA
DC84EC9DF2A6ABF55AF31CD3B586163B4D1D8DAEB25623CC57B78D820A6EB314.
Actual210test01/node13 omittedBuildingLevel->0. Formulaunlocks f/g present; Lua
requiresusableLevel1<=workshop.level, filtersallout, capturedFacCraftList141nil.
Originalbundledfactory_state_3workshoplevel1. Commonprojection fixes login/add/del
to1; no save/node/item/questchanges. Strengthenedexistingplacementtest checks actual
210/login/initialrecipes/lockedrecipe. Coreunchanged; Server/Inspectclean,smokespass;
253/253 tests and three pinned scenarios pass. Script audit/index regenerated.
UserHotReload/reconnect/open sameCON-Term thenverify
Refining/Shredding recipes andtutorial. Details: audits/CON_TERM_RECIPE_LEVEL.md.

## CON-Term missing story beacon / special workshop — 30 November

Report003902/sessionb027f57c/SHA507E8FB8C69A133681FEEE9C2ECC3539023F1840C72E901655B55F330D22A40C.
Repair persisted8; maind0d80g/sp_workshop_1 required, beaconabsent/noexistingnode.
OriginalENline3D255CE8C33B9B6F saysbeaconalreadyBag; noactualrewardproducerfound.
Restoredsingular1beaconstoryprovision atactivestage/map, source-keyedatomicreceipt,
owned/placed/fullbag/diskfail guards; noothergrant/questskip. Type7Special17 builder,
Workshopfullsync+210add/remove, node/cost/regionvalidationpreserved. Fournewtests.
UserclosedAlicia; Core/GUI rebuiltclean. Bothsmokes/3scenariospass; full253/253pass.
User confirmed beacon placement and terminal panel opening; blank recipe panel is
addressed above. Crafting/tutorial confirmation remains pending.
Details: audits/CON_TERM_PROVISION.md. Saves/localization/originalassetsuntouched.

## PAC visible / repair panel blocked by lost previous quest — 30 November

Report002042/session1d45cf6/SHA1D27906169C36CB26E60895C6D00635DB05863FA427C7BE03B50BC7FFBEA1C54.
Physicalhub nowuserconfirmedvisible. Repairbrokenmappingnode8sent, no225/repairdone.
Lua panelUnlock(cf0c57) runs beforeRepair lookup and plays screenshotFionahint.
NativeIsQuestCompleted onlyexplicitquest3 orwholemission3;110omittedpassedcf0c57.
General clienthistory projection now supplies passedvisible/nonoptionalmain stages
beforefirstactive using existingserverpassed predicate; no state/lifecycle/save/key
changes. Three tests/reload/future+hidden exclusions. Bothsmokes/3scenariospass;
226retainedreplaymatches0issues (NOlogin retained). Final249/249tests,Server/Inspect
builds0warnings/errors.
Coreunchanged; userHotReload/reconnect/PACmaininteraction required after ready.
Targetsrestored. Details: audits/AIC_REPAIR_PANEL_GATE.md.

## AIC repair contract — 30 November

Fresh233844/reportSHA44A9A4F03991E9EDC4A9D89A01847A8BFE3F27C1563DD68E2B1DA469BEE16A67,
sessionb14222ee/map1/e1m9q6049a1. Missing225/emptyRepair. NativeRepairSystem stores
BROKEN buildings;209RepairIds removes completed IDs (Perlica sync differs).
Added exact protocol, atomic material+completion save, duplicate/failure guards,
source-derived two repair conditions and reload reconciliation. UserclosedAlicia;
finalsolutionDebug0warnings/errors,246/246tests,bothsmokes/3scenarios pass.
Core/App rebuilt; user reopenGUI/reconnect/currenthubRepair check pending.
Found additional root cause: only virtual Inventory node1 was sent, physical Hubs
filtered out. Original bundled factory_state_3/4 agree hubcell31,-21/face1 inregion102.
Embedded source placement now creates one physical Hub+7components+original actor,
keeps sentinel separate, no doubled supply. Five newtests. No guessed pole instances or missing
processor spawn. Router placement exceptions in
same report are separate/unfixed. No live save edit/key grant/gameplay. Targets
restored. Details: audits/FACTORY_REPAIR.md.

## AIC — обычные станки и прямой конвейер, 30 ноября

Реализован серверный маршрут BAG → входной буфер → рецепт → груз ленты → второй станок. Состояние сохраняется вместе с инвентарём игрока. На отключённом клиенте выбрана пауза. Расчёт длительности, геометрия стыков и изображение груза требуют проверки в Alpha. После изменения Core нужен запуск пересобранной GUI и переподключение. Матрица Alicia/Perlica, контракты, ограничения и ручной сценарий — [FACTORY_PRODUCTION.md](audits/FACTORY_PRODUCTION.md).


## AIC constructions entry before Andre — 30 November

Report225145/sessionaf98316c/hash554065EC237CD8B5D6B09EBF726C113EE4764856F9E99A471B00D99C11C2ED8F.
Main e1m9empty680dde stuck; actualtrackedsidegpl4CheckCostStamina stillincomplete.
Sourcefirstvisibleautoempty/actionless/noheaders/gates/rewards/failure trigger3
wasexcluded solelybecauseentryadmissiononly1/4. Commonstrictadmission includes3,
all otherproofguardsretained. Generated6→8entries(e1m9,map1;e2m5,map6). Realnext
cf0c57ReachDestinatione1m9_1/af609050false tracksAndreNPC40035.234inputreplay
0errors,successorProcessing/Andrevisible/gpl4andtrackingunchanged.
237tests aftercorrecting newfixture02; bothsmokes/3pinnedpass,Server/Inspectclean.
UserHotReload/reconnect/SELECT AIC constructions in journal, thenverifygoal/marker.
Do notforcegpl4costcompletion or countinventoryviewasconfirmed; usercannotverify
EXPview, onlypopup/buttonsconfirmed. No live-save/GM/Core/App/native changes.
Details: audits/AIC_ENTRY.md.


## Rift reward UI confirmed / inventory location — 30 November

User explicitly confirms corrected popup/buttons work, then reports no inventory
grant. Freshreport224059/sessione4cc8711/SHA FD9A76EDD1057BC9F9EC97C06AC9EFD0662324CEE77C9903E8B3E958D71095BF.
InitialSpecialItems cards151/107/0/0→final266/114/7/5; same persistedliveinventory
atinspection.00:40:15 actual260/101Depot4absolute266/114/7/5/261/308,one runreceipt.
Afterreturn00:40:41CsItemBagTidyInBag is physical30slotbag, which correctly has
noEXPcards. OriginalUtils.getItemCount counts valuableTabType4 onlyinDepot;
ValuableDepot SpecialItem tab unlocked/normalItems; Enhance consumes same depot.
No lostgrant established; user should inspect SpecialItem materials/Enhance counts.
Do not regrant or routecardsbacktobag. No runtimechanges/testsneededthischeck.
If actualEnhance/ValuableDepotcount disagrees, investigate that nativeclientview
with exactitem/tab screenshot/report, not assume serverloss. Actual item UI count
confirmation stillpending; popup/buttonconfirmation nowactualuserfact.

## Rift empty reward popup / buttons — 30 November

Fresh report222355/session6eff5ddc/hashB2038A2DDCC673BEAFBD5EA4353AACE666143D3C2EE0DACCA7A42ADEDD043030.
Original263/101/264/308 didgrant4EXPbundles/one receipt, but wrongUIpack. Native
InventorySystem260creates m_latestRewardPackDict,101addsitems,261finalizes;
GetLatestRewardPack REMOVES entry. Now first260/101/261/308, retry260/261virtual4
items/308 NO101/regrant. Expireddeadline refreshonlyonclaim. Native evidence
rift-source/reward-ui. Emptylist skipBtn remainingactive is plausible blocked
button cause fromLua, NOTconfirmedraycast. Correctedvisual/manualbuttoncheck
pending. Laterlog00:24:30actual373/autoreturnmap1; oldreportendpoint earlier.
235tests pass,expanded2rewardtests pass,Server/Inspectclean,bothsmokes/3pinnedpass.
Real229replay0errors/777correct4frames/samecards266/114/7/5. Coreunchanged; noGUI
close; native targetsrestored. UserHotReload/reconnect/nextclaim needed if already
autoexited. No saveedit/regrant. Details: audits/RIFT_REWARD_UI.md.


## Rift fixed reward / progress HUD investigation — 30 November

Fresh report220507/session8bbc3df0/hashFFB8EE3D7B9203B2DD4DCB7FB196805CDCA03BD5C6BDC3360722A114C8FDAFCE.
All15selectedEXP enemies actuallydead; repeated374unhandled. Added finite unique
combatowner all-deaths completion (reconstruction)→305/309true and validated374.
Originalreward4EXPbundles via263sourceDungeon6→101→264→308UpSeq. Durable runkey
plus atomicinventoryreceipt prevents repeat/reconnect/crossfilecrash duplicate;
IOfailure restoresmemory/no success. Resourceperrun/onceRewardperdungeon. Popup
leaveTsnow+60s is explicitreviewpolicy, not recoveredoriginalduration.
235tests/2newrewardcasespass, bothsmokes/3pinnedpass,Server/Inspectclean. Real229
replay0errors,7134packframes,repeat1ACK;one receipt/cards266/114/7/5. NoCorechange,
GUIcloseunneeded. HotReload/reconnect/currentclaim/livepopupcheck pending.
SidebarX/Ymission NOTconfirmed: MissionHUDordinaryquests, DungeonToastoutcome.
Do not fabricatecounter.307startproducer/timer stillopen. gpl4CheckCostStamina
originalGreaterEqual3,target1 absentcatalog; no fakeexpense/questcompletion.
Puzzle/dynamic/unknowncombat/rewarddistribution stillunsupported. Native targets
restored,savesnotedited. Details: audits/RIFT_REWARDS.md.


## Rift Invalid parameter / stale run — 29 November

Fresh report215312/sessiond0d67c6f/hashEB548D32317CB5DA63F5EA3E4260D7D54FB58CDE616CA860631DD3824560D1D6.
Worldmap1 while dungeons.json stillhad dg010run from oldattempt;371rejected
active-run guard, NOT variantguard. ExactGUIrollback notcaptured. Core backup
extra-copy alreadyworked but oldsnapshot absence cleanup omitted dungeons.json;
overwritten slots kept absentknownfiles. Fixed recognized-file cleanup, flush/
reload and freeroam reset. Valid newoverworld entry replaces stale context only
after all requestchecks, no heal/pass/reward; nested/pending/current run guards
retained.233tests/3new,17Riftfilter pass; App/Core/Server/Inspectclean,bothsmokes/
3pinned pass.151input replay0errors, event100301+24;7retries301only; dg010pending
load/newreturn381.5122/107.12866/298.03558. No real88/arrival inoldfailurewindow.
User closedGUI for Corebackup fix; reopen/reconnect/buttoncheck pending. No live
saveedit/assistantgameplay. Details: audits/RIFT_STALE_CONTEXT.md.


## Rift wipe / overlapping variants — 29 November

User confirms actual Rift entry/combat, then all3dead/black screen. Fresh report
213420/session6cde600b/hashA5370EE915736051CDEE23B1B87DEDA2E9B34BC3A7B1F7F4D447BDF95C1E2207.
Original startup emitted88enemies from competing EXP/skill/difficulty/challenge
owners. Source Dungeon.enemyIds+levels and Enemy.enemyTable.templateId exact-set
resolver now admits unique combatowner, gates scripts/streaming/clientcreate/reset.
9exact matches;14noncompeting rows;8ambiguousdg011 entries explicitly reject,
not pretend restored. General source audit: rift-source/variant-audit.json.
Actual final90 now saves Failed and sends309false/leaveTs0 after32, no autoexit/
pass/reward. Original Lua provides failure panel/Leave button. Reconnect25isCalc
and309 restore failure; failed leave/restart recovers only dead run members at
existing50% revival ratio (bounded policy, not originalRift percentage proof).
230tests (9new),13targetedRift cases pass; App/Core/Server/Inspectclean; real237
replay0errors, event10112enemies vs88, death19732+309, Failedtrue/no pass.
Full timers/waves/success/rewards/CheckCostStamina remain unfinished. User closed
GUI for Core again; reopen/reconnect/livefailurepanel/exit check pending.
No assistant gameplay/saveedit. Details: audits/RIFT_DEFEAT_VARIANTS.md.


## Rift transport foundation — 29 November

Fresh report210915/sessioncefcd3d3/SHA D3CF5B6C202D2882C29BAAE050B4FE5AE9527C5F59CEB40ACE85F64AEFC043DB.
Side acceptance/guide now actual331/332 complete, main e1m9 active; button fails
because371 unhandled twice. Added source table-driven entry301→24, true Dungeon11/
Empty12 oneof, native self25→enemy21 ordering, persistent dungeons.json/diagnostic
checkpoint run, login context, restart302 and return303→24 to captured origin.
No pass/reward/CheckCostStamina credit. Challenge start/waves/victory/rewards remain
UNFINISHED.221tests,4new lifecycle cases; bothsmokes/3pinned scenarios pass; App/
Core/Server/Inspectclean. Original180input replay first differs172 (2outputs);174
only301/no statechange;0handlererrors, dg010pending target88 absent fromcapture.
User closed GUI to rebuildCore/App. User reopen/reconnect/To the Rift/loadcheck
pending; do not claim rendered arrival/fullsystem. Native targets restored, DLL
untouched; no live-save/gameplay. Evidence/next boundary: audits/RIFT_LIFECYCLE.md.


## Side-mission acceptance / Rift — 29 November

Fresh report205224 SHA414E9FDF5CD29740CA22151A7F52910D4D2AEF4A3B33D63840B4F2B5DFB3EBD2.
Common source-backed automatic acceptance now reads literal episode conditions:
3 verified rules,17 unknown candidates retained. Rift requires main e1m10 q30
Completed3 (actual area OR, not a dialogue). Scene requirement sync restores
availability on reconnect without changing current objectives or tracking. Real
guide_group_dungeon completion alone finishes Rift; actual side mission state3
then advances PAC40. No historical credit/GM/save mutation.217tests, bothsmokes,
3pinnedscenarios pass; Inspectclean;250input replay unchanged (no reconnect event
in window, NOT proof of fix execution). Native targets restored. User HotReload/
reconnect and Rift journal/marker/dungeon interaction still pending; all sidequest
NPC/gameplay contracts are NOT restored. Details: audits/SIDE_MISSION_ACCEPTANCE.md.


## Вариант Hub Base: починенная карта после полного рестарта — 29 ноября

User reported damaged/tutorial geometry at PAC stage; fresh report203918/session
fdcb3db5... SHA FD8CAE7BA414A56262574ECE0B8DD509CB8C4E514A640344A9A66CCDAA34D258
both initial/final showmap1/e1m8completed3/PAC20+hidden21active. Original config
map01_lv001.sceneStateConditions: damaged when quest9058d4 != Completed3;
otherwise defaultState map01_lv001_config, repaired scene. No separate map ID.

Read-only native _CalculateSceneState268A680 calls MissionSystem.GetQuestState
and applies original comparer. GetQuestState22CA2F0 returns explicit questdata
state when present, otherwise owningmissionCompleted3 ->questCompleted3; no need
to fabricate historical completedquest rows just for this selector. Native
windows/symbols retained docs/audits/scene-variant-source. Config/Index ownership
for9058d4 ->e1m8 verified. Protocol24hasname/id/position, no variantfield.

User performed FULL game restart (without save rollback/HotReload) and replied
"нет новая версия", interpreted/acknowledged as repaired/new version nowloaded.
This supports stale already-loaded client scene across server reconnect/reload;
exact live sceneState memory wasn't read (external readonly RPM unavailable),
so do not claim a captured cached field or an implemented scene-switch fix.
No runtime code/build changes this investigation, no save mutation, no clientDLL
replacement. Native targets backedup/restored; collector left installed.
New-session selection is user-confirmed; in-place damaged->default refresh is
NOT implemented/verified. Do not globally rename map, force repaired allstages,
send invented variant tag or rewrite nativeassets. Gameplay usercontrolled.

## Старый диалог Qin повторяется после возвращения — 29 ноября

User reports repeated old cutscenes on map1, currentPAC20 incomplete. Fresh
report201020/sessionfdcb3db5a2474a00ae3087a66e4bd594 retained,
SHA2480B3705FDC0EF150FCD5D069AB916EB00360F43FC91F3ED7B27807E05329D8.
Latest attached log22:08:16 finishesdlg_e1m2q1 while oldscript20009 has no quest
getter. Original map1/sub_mission_e1m2 graph: OnStart1 ->terminalStartDialog2,
dlg_e1m2q1; emptyOnActive0. Directowner e1m2q#10/5320e001, alreadypassed.
Script10003 mentioned in same log is an unrelated event subscriber, NOT the
producer of this old dialogue. Do not disable allsubscriptions/oldmissions.

Common LevelScriptManager.DialogOwnership derives ownership for pure entire
singleliteralterminaldialogue graphs with optionalemptyOnActive only, one same-map
nonhidden/nonoptional directCheckTalkFinish owner. Catalog is bound by interest;
unstarted/current/completed gate controls activation. SyncScene retires completed
script before packed/native load; derived retiredset prevents clienttrue/false,
cachecommit,force and runtime/reactivation. Existing Disabled save persists;
real first-time currentquest still runs. No new save schema, scene-specific ID
allowlist or quest completion. Mixed/event/branch/repeatable/ambiguous graphs
remain unclassified. Fullasset scancurrentlyONEcandidate20009, not all reported
cutscenes globally solved. Other exact failures need their captured producers.

214tests pass,2newCompletedDialogTriggerTests cover passed/current/future,
client/cache/force/proximity/save-reload and currentPACunchanged. Inspectclean,
both external smokes/3pinned scenarios pass; audit/index regenerated. Core/App/
nativecollector/localization untouched,savesnotedited, no assistantgameplay or
HotReload. PendinguserHotReload/reconnect/revisit sameplace; confirm realclient
stopsoldscene while PACdialogue still works. Return-toHubBase/PACHUD now observed
in user's new screenshot; exact arrival/audio not independentlyconfirmed.

## Возвращение в Hub Base / PAC initialization — 29 ноября

User reached e1m8 "Return to the Hub Base"; second frame is Kyostin reference,
not their live session, showing PAC initialization/Talk to Qin Jiangchi at base.
Fresh session36cf3aee68934a5396eea8411a0d9c53/report193750(hashD8F554941DE6C79E2DD1116F014F8BA9E1B70698715811E45FA2E54362EE4279)
retained before futureHotReload. Currentmap2/b56dc3 objectivee66c3410 incomplete,
hidden da1350 active.238retained inputs contain neither341 nor88; preceding
dlg_e1m8q5 finish21:34:10 is in attached live log, outside replay input window.
Do not claim that replay contains that original departure or original arrival.

Original b56dc3 has no client action ports; only CheckPlayerInMap(map1).
Preceding9058d4 requiresdlg_e1m8q5. Original dialogue contains private-actor
teleports INSIDE map2, not public cross-scene travel. Map1 default scene data
provides playerInit469/107.11/217.83,rotY60; portal456->70764 is a different
edge arrival162/116/396 and is not the reference Hub Base arrival. Exact video
landing coords not established. Explicit travel rule is reviewed reconstruction.

Common TryResumeStoryTravel: configured source/activewaiting/prerequisite/unique
known destination only; starts on actual newwaiting notification or resumes at
end of source SceneLoadFinish. Scene-enter24 starts real transport, map objective
stays incomplete until destination88/25, then normal map evaluation acceptsPAC.
Late old-map88 cannot undo pending transport. Authored scene arrival, no private
actor coords/GM call/new team/heal; current combat state preserved. Existing
5parameter story helper entry retained for compatibility, common body accepts
explicit reviewed spawn separately. No live save edits/gameplay/HotReload.

PAC first10 is original autoempty/noactions but nextHiddenNum1. Explicit route
keeps original main10,20,30,40 and hidden21 actual submit condition alongside20.
Entry generator/runtime admits only exact reviewed hidden set matching original
count, retains all other no-header/action/reward/failure/requirement guards.
Now6verified setup entries. Qin NPC80040/type256 appears with real objective
a88e8b61 incomplete; hidden submit5523da52 remains incomplete. Dialogue, items,
side mission and guide requirements are not credited or skipped.

Final212tests pass; Server/Inspect build0warnings/errors, both external smokes
and3pinned scenarios pass. Audit/index/inventory regenerated and JSON/MD hashes
normalized/verified. Tests cover actual dialogue ->24 ->destination88 ->PAC/Qin/NPC,
hidden submit untouched, pending-source reconnect, repeat/old88/scene guards,
authored spawn and roster/liveHP preservation. Initial tests caught helper HP
reinitialization (fixed for reviewed travel); marker assertion corrected from
interactive to actual NPC80040, not a visibility-policy relaxation. Existing TCP
test reflection signature retained. Actual client transfer still pending user
HotReload+reconnect; no rollback/repeated dialogue should be needed for b56dc3.

## Новая цепочка e1m7 и скрытые ветки — 29 ноября

User superseded exact-only constraint for this mission: q2 never appears in the
alpha video according to them; explicitly restore that five-kill content logically.
They confirm survivors -> parts chest -> Valley Pass after boss, then e1m8, and
ask to preserve hidden content. No historical kills/save repair authorized.

Reviewed catalog-hash-bound mission-routes.json + common MissionRouteDefinition/
MissionManager.Routes now use main q0,q1,q2,q3,q4,q5,q6,q7,q8,q10,q11. Original
dictionary/conditions/actions retained; other missions keep legacy sequence.
All14 definitions accounted: q#70ce10 actionless dialogue/area observer starts
afterq0 (server Processing only, actual completion sent; no competing blank HUD),
q2_1 original1027.is_enabled starts afterq1, then real condition starts q2_2
native1secondwait/radio. Linkage explicitly RECONSTRUCTED; no original-timing or
audio-confirmation claim. Branch completions persist state3, never imply main
progress; main terminal waits actualdlg_e1m7q9, cleans branches and accepts e1m8.

Original e1m8 empty first entry trigger1 was also blocking the next signal goal.
General source-entry scan now admits1/4 with exact trigger plus existing strict
all-port/no-header/no-objective/no-reward/no-failure/no-requirement/no-hidden-group
guards;5verified entries (old3 +e1m8+factorymap1). Arbitrary empty/wait/dialog still
not skipped. New tests reach signal objective59087d30 incomplete/marker40041.

Final209tests passed after ownership/visibility guard changes, Inspect build
0warnings/errors, both external smokes/3pinned scenarios pass. Original229-input
boss report175455/hash63C3408C... retained unchanged: first behavioral delta1814
on actual341,131first, q7 -> q8 incomplete/marker30031visible,0handlererrors.
Desired-state reviewed-boss-route.scenario.json in TEMP/AliciaE1m7ReviewedRouteReplay
pins original ZIP/hash and passes. Exact old replay intentionally differs, not
rebased. Main-to-e1m8 end-to-end route is tested with ordinary condition events,
not claimed captured full real-game playthrough. Audit/index regenerated,
script auditLF/hash normalized, inventory labels runtime reconstruction separately.
Full rationale KILL_OBJECTIVE_LATE_ACTIVATION; actual client sequence/audio pending.

No live save edits/HotReload/gameplay/Core/App/clientDLL changes. Latest read log
still session closed20:40:26; save remains lateq2. User must roll back themselves
before mission acceptance for all reconstructed branches; build doesn't migrate
already completed boss/kills or create a missed dialogue. Actualclientcheckpending.

## Уточнение по видео / восстановление очередности — 29 ноября

User supplied a frame from Kyostin's alpha walkthrough, explicitly NOT their live
game: completed e1m7 is followed by e1m8, "The other end of the passage", objective
"Find the source of the UWST signal" (des_e1m8_001). Catalog NextMissions already
matches this transition. Do not treat the frame as current save/progress or proof
that q11 is terminal. Evidence/hash/remaining exact questions are retained in
audits/mission-sequence/e1m7-observations.json. User asked to use local alpha data,
not internet research, and offered further walkthrough frames when needed.

Local bundle ddde0e4d2d was checked at object level: AssetBundle, MonoScript,
MissionRuntimeAsset MonoBehaviour only; no second embedded editor graph found.
Original q11 action chain is StartDialogAction(dlg_e1m7q9) then PlayRadio
(radio_e1m7q11), not an explicit next-quest instruction. Hidden q2_2 starts
WaitForSeconds then PlayRadio(radio_e1m7q2). These are client actions, not proof
of successor edges. Main order and hidden/auxiliary activation remain unresolved.
Text-matched q8 is "Look for survivors", q10 "Retrieve the PAC backup parts",
q11 "Go to the Valley Pass"; q2 five-enemy objective is currently accepted late.

Latest read-only session evidence: logs end Session closed & saved at20:40:26;
missions.json still tracks e1m7/q2. No rollback observed, no assistant save edit,
no Hot Reload or gameplay. No runtime ordering fix/build produced this turn.
Pending text question asks user to verify q1->q2 and the event immediately before
the e1m8 mission announcement in the original video. Need also verify q7/q8/q10
order. Do not substitute numeric/index sorting or historical death credit.

## User выбрал точный порядок, НЕ учёт прошлых смертей — 29 ноября

User rejectedgeneralhistoricalkillcredit;«яоткачусейв»самостоятельно,requestedexactorder/listallmissions. No live-save/GM/reconstructioncredit applied. Currenttask originalorder NOT achieved. NewAudit-MissionSequence read-onlyinventory all28originalepisodeassets/164catalogmissions/139originalmissions/1143questplacements,56orderdisagreements; filesdocs/audits/mission-sequence. OriginalIndex(bebd069a28)keyorderq0q1q2q3...q8q10q11 differsmissiondictq0q1q3...q11q2q8. Indexonlymapsmembership,notexplicittransitions;cannotdeclaresecondorderexact. OriginalQuestInfoallfields no predecessor/successor; nativeSucceedQuest22D0F90deactivatesconditions,doesnotchoose nextquest. Runtimeprefab b82422fb41 onlyemptyblackboard/system,notservertransitiongraph. Do not guess numeric sort or claim original graph recovered. SourcesepisodeJSON/tails+indexretained;collectorrequestrestored. Newinventorytools/docs only thisturn,prior205testthresholdbuildretained(notclaimedfullfix). Need originalservertransitionevidence or explicitreconstructionpolicy (usercurrentlyrequires exact),not another skip.

## e1m7_q2 после сундука: лимит исправлен, порядок НЕ исправлен — 29 ноября

Fresh4a5371.../report181242/hash7BD54DEA.../live20:13q2f62f118a0/5. OriginalObjective muteTracktrue/noTracking: отсутствие маркера authored. CatalogIsUseCurrentScope MISNAMEDmuteTrack,неhistoricalkills. Originalcondition1033requires5of8/map2/>=3;oldcatalogcount0/scenempty/runtime8. GeneralRestore-KillConditions+embeddedhashboundoverlay restores13knownconditions/24unknown; runtimecounthelpersfixed.205tests/2new,bothsmokes/3pinnedpass,Inspectclean,audit/indexupdated.

DEEPERBLOCK: dictorderq0,q1,q3..q11,hidden,q2,q8;ownerfixexposedearlycombatactivatedlate.3targets959/960/965alreadydead,482/964alive,961/962/963absentplacements.0/5cannotrecoverjustkilling2. No historicalcredit/respawn/GMskip/questIDsorting/saveedit. Sourceoriginaldependencyunknown,priorfullchainverificationgapacknowledgedtouser. Scope/typed/nativeevidence KILL_OBJECTIVE_LATE_ACTIVATION.md. Serverbuiltbutnotrequestedreloadascompletefix;currentquestnotfixed. Core/App/DLLunchanged,targetrestored;allpriorworkretained. Userresponded«обновленнымиправиламивскрылистарыебагисоскипами»;assistantconfirmedqualified+acknowledgedundercheckedintegration. Continueoriginalsequencinginvestigationorconcretereconstructionpolicyreview,preservestorygates.

## После босса: q7 потерял связь с завершением диалога — 29 ноября

Fresh0a708c... map2/q7empty; boss975kill19:54:20 засчитан,actualdlg_e1m7q7finish19:54:31 не завершилq7. Originalddde0e4d2d→OnStart17terminalStartDialogAction,notq0/killfailure. Generalgenerateddialogcompletionevidence scans139sources(singleportliteralterminalonly),oneverifiednewmapping; cataloghash/owner/scene/stage guards. Sharedcompletionandrequiredactors,131first preserved. Unknownchains/waitsnotpassed.

203tests/2new,bothsmokes/3pinnedscenarios pass,Server/Inspectclean,audit/indexupdated. Report175455/hash63C3408C... retained;229inputreplay1814→q10/1056visible/5752813aincomplete/0errors; localboss-dialog.scenario pinsoriginalhash/131first/desire. BOSS_DIALOG_COMPLETION.md has original layout/generator/limits. Core/App/DLL/collector/save/gameplay/GM unchanged. Serverbuilt; pendinguserHotReload/reconnect→originalq7dialogneedsactualfinishagain. Oldlive event alreadypassed,doNOTclaimreplayhealslive or GMcomplete; ifclientdoesnotrerundialogfreshreport/boundedrecoveryneeded.

## Общие владельцы квестов и пустые вводные этапы — 29 ноября

User прошёлбатареи, live19:25 ужеe1m7_q0empty, screenshotстарый. Fresh86a0cb.../report172448/hash27AA0A9B... preserved. Two commoncauses: `_q#` ownerparsing droppedq0/q1 etc(168/1143placements), manualentryallowlistonlye1m6. Catalogownershipnowsharedallruntimepaths+debug,20aliasIDs disambiguatedbyacceptedactive mission/unknowniftwoactive. No questIDprefix guessing.

Recovered139originalmissions/25unknown; retainedsources+allentryaudit. Generatedembeddedentryevidence strictnoactions/allports/noheaders/noobjectives/nohidden/startrequirements/rewards/failure,nonterminal+cataloghash guards;3safeentries e1m6/e1m7/map2+e2m3/map5. Runtimeordinaryprogression onlyafterquestnotification,actualgoal/dialoggatespreserved. Scope/tool/limits MISSION_ENTRY_OWNERSHIP.md; e1m7hiddenlink/order originalstillpartial,notbypassed.

201tests/6newownershipcases,Server/Inspectclean,bothsmokes/3pinnedscenarios passed.242inputreplay663q0→q1,30026visible/565f5abdincomplete/0errors/inventoryunchanged; localmission-entry-global.scenario pinsoriginalhash/desire. Audit/indexregenerated. Serverbuilt,noCore/App/DLL/collector/save/gameplay/GM/HotReload changes. PendinguserHotReload/reconnect/markercheck; originalreportretained. Allpreviousworkuncommittedpreserved.

## Батарейки / Unlock — 29 ноября

User progressed past reading, now e1be4f/1025.is_locked=false. Freshsessione0bdf... has2commonbatteries in MissionItems, sourcechest1026/reward2; no grant.84/Unlock onlyACK56 was missinghandler. Original5ba2648605 template: item_id/count(defaultcommonbattery1), locked→PlayerHasItem→Unlock; unlocked→toggleis_on→ElectricNode. CommonItemLocks nowvalidate/debit/save101+28false/56→normalquest; repeatedACKonly; no autoelectric/door. SharedConsumeAcrossBagAndDepots corrected split-depot payment to match validation.

195tests,5new (2positive red→green),bothsmokes/3pinnedscenarios pass,Inspectclean,audit/indexupdated. Report171007/hash9317CCF7... retained;235inputreplay0errors/event229debits2→1 exactlyonce,1025unlocked/369locked,next25f7d8doorobjectiveincomplete. Localitem-lock.scenario pinsoriginalhash/desiredstates. Source/evidence/limits ITEM_LOCK_INTERACTIONS.md. Serverbuilt,Core/App/clientDLL/collectorunchanged,no live-save/GM/gameplay/HotReload byassistant. PendinguserHotReload/reconnect/Use; afterinstallanotherUse toggles switch. Existing user report is preupdate; later19:10:40requests outside its window.

## Записка e1m6: пропущен default_empty — 29 ноября,19:06

Fresh session21e03e..., map2/dd7dhj needs20030.is_collected; original narrative template max_count1/readingpop. Real84/default_empty was onlyACK56, no property. Recovered2c661526d5 original source:localcount→IntCountCompare→default_empty(emptykey) vs default_key(reward), is_collected important savedkey. Common GameServer.Narrative now finite/free completion→save+28false→56UpSeq→ordinaryproperty/quest evaluation; no IDexceptions/secondcounter/rewards/GMskip. Guardsalive/streamed/collectable/idempotence; unlimited/keyed cases not treated as free.

190tests pass,2positive regressionsred→green/9newtotal,bothsmokes/3pinnedscenarios passed,Inspect0warnings/errors,audit/index regenerated. User report165943/hash0A448A91... retained,248inputreplay event369nowcollects,0errors,next3578f0 Processing/destinationc0bb71a9 incomplete. Localnarrative.scenario pinsoriginalhash/desiredstate. Evidence/limits/source NARRATIVE_INTERACTIONS.md. Core/App/collector unchanged,savesuntouched. PendinguserHotReload+reconnect+normalCheckagain; no retroactivecompletedread repair. Progress beyond previousbarrier observed,newquest; not a separate explicit physical-barrier confirmation.

## Барьер1095: согласованная общая реконструкция — 29 ноября

Fresh map2/session de9eef..., dd7bec Processing/e1m6_13 incomplete. Ordinary1095 enabled/streamed; separate network80004 already cleared18:31:55 afterdd7beb. Original source has no1095 lifetime/Show/Hide rule. Full asset/template/native facts BARRIER_OWNERSHIP.md, retained source barrier-ownership-source. All-map ownership tool:22scene keys/4162entities, only1095/map2+70458/map1 enabled visible advanced-wall candidates without exported owner/reference. Missing owner alone is not proof of bug.

User explicitly approved this separate orphan-wall policy after reviewing both candidates/limits. ReconstructedBarriers runs after merged-level load: only network-lock scenes, no script/reference/typed-list owner, no quest/mission property owner, enabled/default-visible advanced walls. External/malformed graph unknown retains walls. Derived streaming exclusion, no IDallowlist/proximitypairing, no defaultHide/property/save mutation. ExplicitShow/create92/Reset overrides; Hide/death win. Stationary stale-eligibility sweep removes old checkpoint actor22.

181tests,Server/Inspect/tests0warnings/errors,bothsmokes/3pinnedscenarios passed. Freshreport164451/hash559F9FE5... retained.229inputreplay removes1095 event2721,0errors,allotherVisible unchanged,currentquest/objective/trueproperty/dead/hiddensets unchanged. Local barrier-ownership.scenario.json pins originalhash/desiredassertions and passes. Core/App/collectorDLL untouched; targets restored; no live-save/gameplay/HotReload/GM action. Server built, actualphysicalclientcheck pending userHotReload+reconnect. Prior work preserved uncommitted; do not claim original rule recovered.

## Разрешённая общая реконструкция населения — 29 ноября,18:26

User явно разрешил реконструкциюпомиссии,затемпотребовалнаВСЕХкартах. ReconstructedPopulation commondata-drivenresolver:originaldialoghideActors+privateActors→missiondialogdependencies→uniqueunownedsceneentity/template/type. Покаmissionactive,derivedeligibility;notpersistentShow. Originalscriptowner/publicdialogdemandexcluded,explicitHide/deathhigherpriority. IntermediatepolicybrokeSothordering;exclusionsrestoredunchangedtest. Current16candidates4maps,algorithmallmaps/3kinds;notclaimallunknownownershipsolved.

Katia20008 nowactualreplay21event7/Visible,authoredcoords,currentdd7bea+incomplete4boxobjectiveunchanged/0errors. Old118inputZIP161433/hash234849...retained;localpopulation.scenario.jsondesiredpostconditionspasses,intentionalnonexact. Newuserexport162333/hashA6B753...saved18:23:33beforefutureHotReload. Fullpolicy/provenance/limits RECONSTRUCTED_POPULATION.md. Server/Inspectonly,Core/App/collectorretained,savesuntouched;actualuserclientcheckpendingHotReload/reconnect. Allpriorworkpreserved.

## Общий lifecycle объектов — 29 ноября,18:02

Sharedfixes for NPC/enemy/interactive,notKatiaexception.92раньшеspawnedтолькоenemies,остальнымfakeallocatedID;теперьknownauthoredtypes+wholebatchvalidation+31/21/stableID. NativeHide→93доказан, NPC/enemy93теперьreversiblehide32reason0 безdeath/kill;interactive93preservedrealdestructionbecausewirehasnoreason. Reset111/50exactCorecontracts+handler+ResetEntity/Listactions,normalShowcannotrevivedead. Native50handlesfoundenemy/itemonly;absent/NPCget21.

Travelstate optionalInactiveSceneEntityStates,dead/revealspermap;sharedeligibilityandlookuprejectforeignunknown. Common21senderappliessavedNPCtransform23AFTERspawn,includinglogin/AOI/reveal/reset. GeneralentityVisibilityDecisionsbounded256. OriginalKatiaworldruleSTILLunknown/noShowproducer,notclaimedfixed. Fullnative/source/limits/testdetails docs/audits/SHARED_ENTITY_LIFECYCLE.md.

173tests,13newEntityLifecycleProtocolcases,fullsolution/Inspect0warnings/errors,bothsmokes/3scenariospassed. Audits/indexregenerated. UserclosedAliciaforCore,ApprebuiltGUIabsent;game/HotReloaduserowned,noclientDLLreplace/savemutation/GM. LatestZIP17:20:59/0daf...stilllast;nonewerexportfounddespiteclosereply,laterlogsseparate. HEAD349f44e,currentdirtyworkpreserved,notcommitted. NextuserreopenAlicia/reconnect/testnormalflow/export;nativecollectorkept/targetsrestored.

## Анализ NPC по графам и пакетам — 29 ноября,17:37

User уточнил: нужен анализкогдаскриптпоказывает/скрываетNPC идоходитлидоклиента. Добавлен Inspect npc-audit scene|all --recordingZIP --outputDIR:exactheaders/branches/conditions/getters,source/enginehashes,clientboundaries,unknowns,recordedtracevswire21/22/32/finaleligibility. Generated npc-visibility/all +map01_lv002;описание NPC_SCRIPT_ANALYSIS.md.

154NPC,106defaultHidden,19withexplicitvisibility,8withShow,101hiddenwithoutliteralexportedShow НЕ101provenbugs;otherproducerspossible.7unknowntargets,19duplicateactionIDfindings;nooverwrittenShow/Hide. Katia20008нетShow/Hideвloadedgraphs/publicdemand,privatecutscenehideActorsseparate. Actualnewsession53271/report152059,84inputs,0NPCwire;notdead/notexplicitlyhidden/notrevealed. Userconfirmsвиднавcutscene,нетвмире. ИсходноеусловиежизниpublicNPCещёненайдено,необъявлятьfixed/невыдумыватьpermanentShow.

Newbounded256 npcVisibilityDecisions indebugreport,exactperIDorigin+dedup/dead/prepared/noLeave;resolvedvisibility-requesttrace. Никакихновыхspawnpolicy/packetflowизменений,Core/App/clientDLLunchanged.160tests,обаsmokes,3scenariospassed,Inspectclean. BeforefutureuserHotReload report152059alreadyretained. Journalпоявитсятолькопослеuserreload;previousexportsнеимеютэтойистории. Allpriorworkuncommittedpreserved.

## Общий цикл сущностей и область e1m6 — 29 ноября,17:16

Fresh session62743/report150242/c66d2733...: marker20004 areae1m6_1,6.27m,неNPC. User подошёл к marker и подтвердил запуск сцены;17:15 activequestdd7bea. dlg_e1m6q1 privateActors создаютсяклиентом,publicactors=[]/hideActorsKatia;неподменятьэто permanentNPC. Полные исходные факты/границы/ZIP hashes docs/audits/ENTITY_VISIBILITY_LIFECYCLE.md. Postscene report151035 тойжесессии сохранён до обновления.

Независимые общие дефекты исправлены:15literalShowList ранее молчапропускались,9HideList не поддерживались;sharedresolver поддерживаетlocalconstant/input/self_bb,unknown/callback/crossscene диагностирует. Show больше не подавляетсяlifetimeSpawnedIDs;последний Show/Hide побеждаетвoutput/merge. Explicit hideпереживаетAOI/load/travel черезoptionalHiddenEntitiesByScene отдельноотdeath;outofAOIhide сохраняетсябезLeave. Startup/required-scriptHide применяетсядостриминга. DebugvisibilityReason объясняетсервернуюпричину,неclaimclientrendering.

157tests,обаsmokes,3pinnedscenariospassed,Server/Inspect clean.9newregressions,6targetedfaultinjectionfailures;невыдаватьзаcleanoldcheckoutrun. Core/App/clientDLL неизменны,collector/priorwork сохранены. НикакихGM/live-save edits/gameplay/HotReload отассистента. Общие изменения pending userHotReload/reconnect;случайсобластьюужеработалдофиксов. Полный оригинальныйNPC-lifetime/visibilitycallbacks/unknownownership всёещёpartial.

## Rest у костра/вышки: исправлен пропущенный lifecycle — 29 ноября,16:55

Fresh report144417/66daffd9...,SHA2175BE8E... сохранён до обновления. Session57465/map2/camp58: CsSceneRest86/UpSeq364 приходит, server ставит maxHP/alive и сохраняет, но отправляет только87. Native Handle_CharSyncStats287BDE0 меняет CharInfo, не живого актора. Captured Proto.SELF_INFO_REASON_TYPE: Rest2; SelfSceneInfo→SquadManager→ResetCharacterState для reasons1/2 применяет HP. Подробности/полный hash/native: docs/audits/REST_LIFECYCLE.md.

SharedRest теперь87 всехowned,затем25/reason2 с active squad/currentposition/deadIDs/camp/unlocks/Empty/RevivalMode/UpSeq. SP и положение сохраняются, checkpoint/deathrevival не вызывается. 2regressions на map1/map2 red→green;148tests,обаsmokes,3scenarios passed. Core/App/clientDLL неизменны,collector оставлен,live saves вручную не трогали. Actual user HotReload/reconnect/Rest heal+revive pending. All previous dirty work preserved.

## ПОДТВЕРЖДЁН фикс мобов: MainMesh внешней фабрики — 29 ноября,16:36

User«всё работает фиксируй пожалуйста»послеHotReload/reconnect. Причина: externalBuildableRange ошибочно отправляли как MainMesh protectedmainbase. NativeFSMCommonEnemy status8=IsInFactoryRegion (3=TooFarFromBorn) запускаетforceReturn/heal/summonFX;25282C0→2377B20→23BBCC0 проверяетmainrectangles. Тотжеactor560/UID3649/объект держался,HP1786→1766→1786,бой1→0. НЕреспаун,AI существует. Before/fixedsnapshots,originalFSM/nativebin сохранены;полнаяцепь docs/audits/FACTORY_COMBAT_BOUNDARY.md.

SharedFactoryRegions:MainMesh толькоauthored.IsMainRegion. Externalterrain/scene/world/nodes/connections/scanlevels сохранены,homecompatbase тоже. FactoryCombatBoundaryTests red→green;oldallMainMesh assertionConstructionRegionTests содержалаошибку,исправленаhomevsnonmain.146tests,обаexternalsmokes,3pinnedscenariospassed,Server/Inspect0warnings/errors,audit/indexupdated. NoGMkill/AIpatch/HPoverride/directsaveedit,Core/Appunchanged.

BeforeHotReloaduserreport143512/6ba73827...16:35:12saved. Afterconnection64206/map2,560UID130949/HP1206.7323 неоткатывается1786,inFight1 держится4snapshots. Userconfirmed. Все прежние изменениясохраненыНЕзакоммичены,collector794EDC...+rollback108578...retained. Movementecho НЕбылрешениемэтогосимптома;неповторятьэтугипотезукакитог.

## Мобы: map1 работает, echo не устранил symptom; новый collector — 29 ноября,16:18

User подтвердил провал echoфикса и черезGMtp проверилmap1:бой/смерть работают. Freshsession64752/report141339/326c2c4c...16:13:39 содержитkill70754;последующийlog16:13:40kill70752 УЖЕ ПОСЛЕ export. Обаeny_0021_agmelee как failingmap2actor278,ноlevel1vs11/patrol/scene отличаются. Не объявлять “всеagmeleeсломаны”/“нетбоевойлогикинаследующихкартах” доказанным. Echoоставлен как contractfix,причинаисходногосбояоткрыта.

Prepared+installed read-only @enemy-state|TAlpha|summary (max4096dictentries/64enemies/128components):IDs+instanceUID,HP/inFight/AI,level/group,born/currentpositions. Rustreleasebuildpassed;старыйinstalled7A2625...,новый794EDC7767470C3E6E705B05EC6E176CA6081E6E9677A0A79D2DC3DF5A10FBB5;normalrollback108578...unchanged/readbackverified. Gameprocessужеотсутствовал(sessionclosed16:17:58),guardedInstallразрешён. targetsсохранёнenemy-targets-before-20261129.tsv вbaselineслоте,newtargetsскопирован. GameplaypatchновыйНЕделали,savesнеправили,игруне запускали.

Пользователь получил просьбу запуститьобычно/войти/ответить«зашёл». Ждёмдляпервоговалидногоснимка:startupможетпредшествоватьGameInstance;менятьcommentпослевхода. Snapshotimplementationещёнепровереннаживыхentities;zero/unavailableнеравноnone. Снятьgoodmap,потомuseroperatedmap2,badfight,repeatedsameinstanceHP/AItransition. README/AGENTS/MONSTER_MOVEMENT.mdupdated;workuncommittedpreserved.

## Мобы стоят/сбрасывают бой: неверный movement echo — 29 ноября,16:10

Прокачка подтверждена пользователем. Новый symptommap2: мобы стоят/не атакуют,damage numbers есть,как будто пересоздаются/выходят из боя. Fresh report140323/51912a3a...,251commands. Spawn на каждый удар НЕ доказан: есть обычный AOI leave16:02:31→reentry16:03:01–03,kill87 нет. В82 найдены enemy motion278/570; сервер echo5 ошибочно ServerNotify=true. Native22A5780 применяет позицию/rotation к root,приfalse сразуreturn. ОбщийACK исправлен наfalse,коррелированныйresponse/MoveInfo сохранены. AuthoredNPC moves остаютсяtrue. Это доказанный networkdefect,но причинность health/fightreset требует actualusercheck; не объявлять AI/HP полностью реализованными.

MovementAuthorityTests красныйoldflag→зелёный;145server tests,оба externalsmokes,3scenarios passed. Replay159movement/251inputs меняет толькоflag,0state differences/handler errors. Treefixture originalZIP/hash сохранён,oldexactflag intentionallydisabled,прочие assertionsоставлены. Core/App/clientcollector не менялись. MONSTER_MOVEMENT.md+nativeexcerpt+AGENTS содержатграницы.

Во время работы пользователь переподключился55577; новый report140958/be7cf05a...16:09:58сохранён перед будущимHotReload. NextuserHotReload+reconnect,testдвижение/атаки/HP/death того же моба. Postfixclientoutcomepending,loadedDLL не выводить из одного reconnect. Saves/gameplay/GMkills ассистент не трогал,вся работа сохранена.

## Прокачка персонажей / невидимые кассеты — 29 ноября,15:40+

Пользователь переключился с сюжета на Enhance. Fresh session62611:100 item_expcard_1 в bag1/11, SpecialItems пуст. Lua Utils.getItemCount для nonFactory valuables читает только depot; tablevaluableTabType4. Старый GrantToBagOrDepot ошибочно отправлял SpecialItems в bag по maxBackpackStackCount. Попытка factory stash65 реально отвергнута(notAll107), UI вводит в заблуждение “storage maxed”. Не просить удалять предметы/повторять перенос.

Исправлены shared grants и login-only ReconcileValuableBagItems: сохраняет общее количество, переносит известные SpecialItem stacks перед начальным sync, не трогает unknown/factory/gear/mission, повторно не начисляет. Generic checkpoint LoadFromSave не меняли. Handler41 теперь prevalidates весь запрос/duplicate counts/stage allowlist/overflow/gold перед списанием; stats/levelEXP/materials/wallet/save/RPC. CharacterConst.BreakData загружает original availableExpItems. Core/App неизменны. Breakthrough/skills/combatEXP не объявлены исправленными.

144 текущих server tests passed (локализационные ранее вынесены в Alicia.RuTrans),2 новых CharacterLevelUpTests. Оба externalsmokes и3 pinned scenarios passed. Scene-travel original ZIP/hash сохранён; неверные BagAtLeast50/52/42 заменены точными SpecialItems pointers с теми же counts. Server/Inspect0warnings/errors,audit/index regenerated. docs/audits/CHARACTER_PROGRESSION.md и AGENTS содержат доказательство/границы. Старые unrelated localization whitespace предупреждения полного diffcheck не стирали.

Пользователь экспортировал episode-20261129-134032-455-e90b45b42f9a497da58d66164410e2df.zip15:40:32 перед будущим Hot Reload. Дальше пользователь Hot Reload+reconnect: login исправляет размещение уже имеющихся кассет. Затем Enhance,1кассета,Upgrade: ожидаетсяLv1→4/EXP0,-1card,gold0 на исходнойstage0. Реальная UI-проверка пока pending. Ассистент saves напрямую/gameplay/HotReload не трогал, collector оставлен, все изменения сохранены.
## Студия локализации вынесена в Alicia.RuTrans — 29 ноября

По запросу пользователя студия вынесена в sibling Alicia.RuTrans: standalone
Avalonia UI, Alicia.Localization, Alicia.TextCatalog CLI, 19 файлов тестов,
reference/clipboard/ASS/TXT pipeline, EN/CN таблицы, missions catalog, native/Patch
source snapshot. Server solution больше не содержит библиотеку/CLI/editor,
не загружает переводческую базу; остался только независимый ru/en selector
GameLanguagePreferences. Его три теста сохранены в серверном suite.

Активная база: Alicia.RuTrans/localization-workspace. Все 5672 файла общей
длиной4530137304 байта скопированы и сверены SHA256. Manifest:
Alicia.RuTrans/docs/workspace-migration-sha256.json. Изменён только путь
settings.TranslatedDirectory. Проверка:17140/17140 ready, pending0/stale0,
18725 numbers,66 cards,992 terms. Старая база заморожена как
Alicia/localization-workspace.extracted-20261129-151559, не редактировать её.

Старые сборочные каталоги студии сохранены как *.retired-build после
автоматического отказа на удаление. Их не использовать для запуска/импорта.
Исходники из сервера удалены только после копирования в самостоятельный проект.
Все прочие незакоммиченные серверные изменения и gameplay-сохранения сохранены.

Сборки обеих solutions без warnings/errors;126studio +142server tests pass.
Deps проверены: server не ссылается на Localization, studio не ссылается на
Core/Server. Запуск обеих GUI проверен без визуальной автоматизации: процессы
живы после старта. Переводческий runtime audit:16879IDs/8905pairs, skipped
formatting56; это только аудит, игровой словарь НЕ переустанавливался.
Игровой ext.dll, alicia_ru.json и Mode=ru оставлены прежними, diagnostics
не снимали, игру не запускали. START_RUTRANS.bat в корне запускает отдельную
студию. Remote Git/backup для переводческих данных не создавался.


## E1m6 без маркера: пустой старт680ddd — 29 ноября,13:14

Пользователь подтвердил завершение e1m5, новая missione1m6 безцелевая. Fresh session49316/report110813/1d153a74...,219commands: active q#680ddd empty, exact replay до правки. Original bundlea806459b52.ab доказывает первый видимый autoSucceed/trigger4 entry без objective/requirements/reward/hidden children/clientActionMap на любом порту. Следующий5b7f97 имеет настоящий markerinteractive20004/e1m6_1 и pending dlg_e1m6q1. Существующий AreaStarts распознавал bootstrap только по имениdefault; hex entry не принимал реальную следующую цель.

Общий ReconcilePresentationStages расширен на source-verified actionless setup entry с first-visible и прочими runtime guards. В новом классе пока подтверждён толькоe1m6/680ddd; остальные пустые quests НЕ пропускаются автоматически. Переход принимает реальную цель до входа в её область, сохраняя original client area/dialog gate; emits20004 через existing readiness. No invented marker/coords/GM/forceddialog. Readonlytool теперь отличает доказанное отсутствие clientActionMap от пустого результата; оригинальные JSON/tail и hashes сохранены. E1M6_ENTRY.md, AGENTS обновлены.

MissionEntryTests красный→зелёный;263tests, оба externalsmokes,3 pinned и3 local real-report сценария прошли. Freshscenario assert5b7f97 Processing,dialog incomplete,Visible20004/type32. Предыдущий presentation ZIP/hash не менялся; теперь expected реальный5b7f97 вместо сломанного setup680ddd. Jumpcore endpoint q12incomplete сохранён. Build Server/Inspect0warnings/errors; Core/App не менялись. Currentlive position13:13 совпала с export13:08, новых gameplay inputs нет. Следующий шаг — пользователь Hot Reload/reconnect и подтверждение HUD marker. Collector оставлен, saves напрямую не менялись, вся работа незакоммичена.

## Пустой q#11-1 после разлома — 29 ноября,13:03

Пользователь подтвердил продвижение после прежнего фикса, но нет следующей цели. Fresh report105237/63c9d8a6...,234 retained commands, live session51703: q#11-1 Processing. Original clientActionMap55→56→-1 = музыка+radio_e1m5q11_3, оба native Execute неблокирующие. TriggerReason3 — flags NormalStatusChange1|Login2, НЕ ожидание callback. Раньше сервер оставлял пустой нетерминальный этап бессрочно. Добавлен общий ReconcilePresentationStages после normal start/login и при движении; explicit source-backed registry пока ТОЛЬКО q#11-1/map2, unknown/dialog/hidden/area/actual-objective gates не обходятся. Точные original-server timings неизвестны; это ограниченная restoration policy, не общий scheduler. Подробности PRESENTATION.md; исходные typed JSON/tail, tool output/native excerpts сохранены в audits, повторяемый readonly tool Inspect-MissionStartActions.cjs.

262 tests, оба externalsmokes,3 pinned synthetic scenarios и оба local real-report сценария прошли. Старый jumpcore ZIP/hash сохранён: теперь ожидается q#12 incomplete. Новый report сам проходит дальше: event152 открывает q#12 incomplete, event225 actual movement входит в цель и принимает e1m6_q#680ddd. Поэтому финальное ожидание q#12 для НОВОГО отчёта было неверным; исправлено по реальным ordered inputs, ZIP не перезаписывался. Новое UI продолжение ещё не подтверждено.

Баг-репорт12:52:37 сохранён перед будущим Hot Reload. Core/App не менялись; Server/Inspect собраны. Следующий шаг — пользователь Hot Reload и переподключается. Gameplay/saves/GM/loader ассистент не трогал. Все прежние изменения сохранены незакоммиченными.

## Разлом q#10-2: дочернее условие и уничтоженный объект — 29 ноября,12:49

Пользователь прошёл до jumpcore; это уже новый этап после ящика/лекарства. Fresh session53720 и ZIP episode-20261129-103733-721-6c49df1d543e40148798bb2db9778c91.zip:240 команд, exact replay до правки. Реальный315/UpSeq73 сообщил child02c38898=1, но сервер создавал лишнюю standalone objective, оставляя OR rootd1f4af52=0. Исправлены общий ApplyObjectiveOps: child→root, вложенные AND/OR, сохранение leafvalues, неизвестные/неактивные IDs, накопление серверных событий без обнуления предыдущих. Legacy orphan folds только при реальном update. Координаты/триггеры не менялись.

Replay выявил второй blocker: interactive1065 реально уничтожен event211, но CheckInteractiveDestroyed вообще не обрабатывался; следующий q#11 также смотрит на него. Добавлены actual authored interactive/current-scene/dead-state evaluation на destroy и при принятии/синхронизации следующего этапа, normal SaveWorld. Не выдавать это за GM completion: только реальные ранее зарегистрированные события/состояние. Server/Inspect собраны,257 тестов, оба externalsmokes,3 pinned сценария и новый local live-recording scenario прошли. Новый scenario закрепляет q#11-1 и315→116 ordering; клиентское выполнение q#11-1 пока не проверено. Подробности JUMPCORE.md, повторно используемые выводы в AGENTS.

Пользователь экспортировал свежий эпизод12:48:09: episode-20261129-104808-967-6c49df1d543e40148798bb2db9778c91.zip. Следующий шаг — пользователь Hot Reload и переподключается; Core/App в этом follow-up не менялись, закрывать GUI не нужно. Не запускать игру/Hot Reload ассистентом, не править saves, не снимать диагностический loader. Всё сохранено незакоммиченным.

## Q#5: пустые припасы / перенос лекарства — 29 ноября, после12:10

AGENTS.md дополнен полным повторно используемым triage: native runtime, source/schema vs semantics, test01 projection, ошибочные гипотезы часов/mesh, NPC ordering, source paths/регрессии/ограничения/rollback. Старые утверждения о причинности времени в CONSTRUCTION.md также исправлены, не только перекрыты новым абзацем.

Пользователь дошёл до `Drag and put the Oripathy Suppressant into the Bag`. Fresh /debug/state12:10: q#5, OnBuildingPanelOpen complete, medicine absent bag/depots; logs opening node7. Исходный dlg_e1m5q6 text29B1FD9F4792AE2A прямо говорит, что medicine/basic supplies находятся в размещаемом ящике. Рецепта/reward нет. У нас GridBox всегда пустой, переносы не реализованы. Добавлены persistent GridBoxItems и claims, normal login/operation reconciliation по explicit FactoryQuestSupplies rule, generic bag↔GridBox handler/пакеты43/44, no-mutation проверки и защита непустого dismantle. Лекарство НЕ попадает в bag автоматически, questadvance только после пользовательского drag. Количество1 — минимальное требование квеста; оригинальный stockcount/остальные supplies неизвестны, это явно описанная restoration policy. Не объявлять его оригинальным точным количеством.

Пользователь экспортировал episode-20261129-101439-816-1f18cb47d10b48d9b9fa0ef1e998c8b1.zip и закрыл Alicia; процесс игры тоже отсутствовал. Core/App/solution пересобраны (0 warnings/errors), game/Hot Reload ассистент не запускал. Финальная suite251 passed, оба external smoke и3 pinned scenarios passed, diff check прошёл, audit/index перегенерированы. Следующий шаг — пользователь открывает Alicia и игру, входит в save, открывает существующий ящик и перетаскивает medicine в пустуюbagячейку. Не ставить второй ящик, не править saves/queststates. UI outcome пока не подтверждён. Подробности: docs/audits/investigation-e1m5/STORAGE_SUPPLIES.md; проверки — VALIDATION.md. Всё незакоммичено.

## Найдено расхождение client world / logical region — 29 ноября, 12:03+

Collector после пользовательского входа работает: captures1795946342731 и1795946371819. Живой native manager выбрал test01/map01_lv002, selected region proto имеет5 nodes/1 scene (домашнюю), тогда как context.CurrentRegion=region_301/2 regions и контейнер находится в region_301. Очередь уже0. Оригинальный TotalFactoryRegions.json содержит5 authored regions, все isMainRegion=false; native StaticDataQuery создаёт fallback test01. Исправлено серверное сетевое представление: один test01 world, отдельные сцены/физические nodes с SceneName/соединения/границы; backend logical regions/питание/save/scan gates сохранены. Все factory deltas используют тот же alias; inbound test01 разрешается по текущей карте, не всегда home. Virtual inventory ID1, дополнительные bookkeeping Hub3 не показываются как здания. Три регрессии красные до правки и зелёные после, проверка всех5 карт/placement/revisit обновлена по native контракту. Прочитать docs/audits/investigation-e1m5/CONSTRUCTION.md.

Уточнение прежней причины времени: Tick обрабатывает queue по отдельному HG timer(+68), а полный context калибрует обычный timer(+60). Прежний вывод «Tms0 доказанно блокировал создание» был чрезмерным; сохранена правильная согласованность времени, tests/comments теперь не приписывают им полную эмуляцию клиента. Подтверждённый текущий blocker — разные выбранные wire worlds.

Пользователь сделал Copy Bug Report перед следующим Hot Reload: episode-20261129-100337-948-b1135c191e5e47ed9d1e697962ac3597.zip,12:03:38. Core/App не менялись, новый Server/Inspect собраны. Runtime loader7A2625... остаётся установлен, rollback108578... сохранён. Ассистент не запускал gameplay/Hot Reload, saves не трогал. Финальные проверки и следующий пользовательский Hot Reload/reconnect см. VALIDATION.md; реальное появление модели после этой правки ещё НЕ подтверждено. После входа обновить comment запроса @factory-state|TAlpha|summary и проверить, что выбранныйtest01 содержит текущую сцену/контейнер.

## Всё ещё не виден — 29 ноября, 11:42+, текущая незавершённая проверка

Обновление после пользовательского «закрыл»: новый collector УСТАНОВЛЕН штатным guarded Install, процесс игры был закрыт. Client/ext.dll и prepared.ext.dll совпали SHA2567A262502EE4E522C67D762D5D4375C872F45113B7CC303FE747752C065C5CE80; original backup по-прежнему108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD. Запрос factory-state-targets.tsv скопирован в Client/AliciaDiagnostics.targets.tsv. Следующий шаг — пользовательский запуск/вход, затем новый comment для снимка после появления персонажа. Прежнее «ещё не установлен/ждём закрытия» ниже историческое; повторная установка не нужна.

Пользователь подтвердил, что после исправленных Tms/mesh модель всё равно отсутствует. Новая запись episode-20261129-094252-180-beed869c8f994753bc22b255be6b2129.zip содержит21 команду, exact replay совпал. Attached packet log подтверждает epoch Tms и2 inclusive points3x3 уже на клиенте; есть новая успешная placement11:42:37 node7 grid(-203,-201), position275.9/26.403175/12.75. Текущий сеанс отличается от ночных snapshots; пользователь восстанавливал состояние/повторял placement сам. Ассистент saves не менял. Прежние wire-правки недостаточны для физического появления; не называть модель исправленной.

Проверены дальнейшие original native пути: node13 входит в IsNodeTypeBuilding; actual GameWorld.SpawnRemoteFactoryBuilding2660540 строит entity из factory template, но одного server node/RPC недостаточно. Требуется реальный снимок selected region/context/queue/world roots, а не ещё одна правка по предположению. External read-only OpenProcess отказан Windows (access denied); без повышения прав/обходов подготовлено расширение уже установленного in-process collector. Новый @factory-state|TAlpha|summary читает только фиксированные поля, валидирует native getter slot/runtime types/VirtualQuery, не вызывает gameplay methods и не пишет в память. Исходник tools/Alicia.NativeDiagnostics/alicia_diagnostics.rs; запрос factory-state-targets.tsv; документация README. Rust release build прошёл; prepared.ext.dll в verified baseline108578... slot обновлён, original rollback hash проверен. ЕЩЁ НЕ установлен.

Пользователю отправлена просьба закрыть только игру и ответить «закрыл»; Alicia может работать. Ждём именно этот ответ/фактическое завершение процесса, игру не убивать. Затем штатный Manage-Diagnostics.ps1 -Action Install -BaselineSha256 108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD, скопировать factory-state-targets.tsv в Client/AliciaDiagnostics.targets.tsv, попросить пользовательский обычный запуск/вход. После ответа «зашёл» изменить comment запроса, потому что startup snapshot может предшествовать GameInstance. Прочитать новый symbols.log: currentRegion/currentScene, regionProto nodes, context/queue counts, timer origin, rootsInWorld. Никакого следующего gameplay fix или пользовательского Hot Reload пока не готовили. Диагностический loader остаётся по просьбе пользователя.

## Контейнер принят, но не виден — 29 ноября, 11:35+

Свежая жалоба относится к настоящей установке02:47:36, ZIP episode-20261129-004755-484-69cb349e67dc4002a63ef1d9c0bc4b7c.zip (71 commands, exact replay до новых правок). storager_1 node7 сохранён, предмет списан, q#4 штатно продвинут, но модель пользователь не увидел. Найдена общая причина неприменённых изменений: полный factory context имел Tms0, native SyncFactoryContext принудительно калибровал часы на0, а modify packets имели epoch milliseconds. Native Tick→ProcessToTms оставлял их в очереди. Исправлено единым DiagnosticExecution.UtcNow epoch-ms для полного контекста и deltas. Второй общий wire-дефект: Rect mesh должен содержать2 противоположных ВКЛЮЧИТЕЛЬНЫХ угла; прежние4 вершины давали4x1 для контейнера3x3. Builder теперь end=x+width-1/y+height-1. Ранняя формулировка «нулевая область/0 samples» была неверной и исправлена после native GridMath.TwoPointToRect (+1); не повторять её как факт.

Пользователь заново запустил Alicia/клиент11:31, текущий session отличается от ночного. Read-only проверка save подтвердила node7; live saves не менялись. Перед будущим Hot Reload пользователь экспортировал текущий session: episode-20261129-093500-532-bfe2722018ac4eeba9c55f9236461184.zip,11:35. Диагностический loader остаётся установлен по его просьбе. Игру/Hot Reload ассистент не трогал. Core/App не менялись, пересобран Server/Inspect. Новые7 регрессий: все категории×4 directions, node7 save reload/native9 cells, home/lv002 clock origin/readiness. Старый TCP login test требовал именно Tms0 (баг); заменён проверкой действительного epoch timestamp. Полный финальный прогон после этой проверки см. docs/audits/VALIDATION.md.

Финальный прогон243 tests passed, оба smoke и3 scenarios passed, Server/Inspect0 warnings/errors, diff check passed. При продолжении HEAD уже f0beeec (Update), прежняя работа сохранена; ассистент коммитов/reset не делал, новые правки незакоммичены.

Следующая проверка: пользователь нажимает Hot Reload и переподключается; нужно посмотреть УЖЕ установленный контейнер, не ставить второй и не выдавать новые предметы. Он сериализуется через исправленный builder. Визуальный результат ещё НЕ подтверждён. Подробные native RVA, временная цепочка, корректные границы и ограничения: docs/audits/investigation-e1m5/CONSTRUCTION.md.

## Строительство / storager_1 — 29 ноября, актуальный статус

Пользователь подтвердил исправление наведения после actor-readiness и попросил ОСТАВИТЬ диагностический loader для дальнейшей клиентской отладки. Более старые указания ниже о его автоматическом удалении/ожидании подтверждения Сота устарели. Не менять установленный loader без необходимости; verified rollback108578... сохранён.

Следующая проблема: q#4, storager_1, клиентское `Cannot construct. Area not yet scanned.`. Свежий ZIP episode-20261129-002842-776-4cc0301f0a2040beb02f569c8646e5f8.zip; placement до сервера не дошёл. Найдены first-map-only context/unlock sync и отсутствие серверной категории DepositBox. Исправление общее для пяти authored factory maps: раздельные регионы/текущий регион/level-one ranges, actual SceneAreaTable IDs, base-area initialization только introductory single-area сцен без UI gates, sync при первом входе и revisit после load reply. Поздние сканируемые зоны НЕ открываются автоматически, настоящий scan producer ещё не реализован. Home test01 compatibility mesh сохранён. Добавлены storage node13, GridBox19/slot81 и CacheTransport21/slot26 по native/proto/table данным. Начальные пустые components НЕ означают реализацию хранения/автотранспорта.

Общая проверка building conditions теперь использует настоящую box/sphere геометрию вместо выдуманных40/10/20; storage area10020 имеет radius50. Новые5 регрессий проверяют все регионы, wire layout, сферу/неверную карту, production placement/consumption/save/quest transition, порядок первого load и переключение revisit. Полная suite236 passed, оба external smoke и3 pinned scenarios passed; solution build0 warnings/errors, diff check прошёл. Все прежние незакоммиченные изменения сохранены. Подробнее: docs/audits/investigation-e1m5/CONSTRUCTION.md.

Пользователь закрыл Alicia для Core rebuild; solution уже пересобрана. Игру, GUI и Hot Reload ассистент не запускал, live saves не менял. Следующий шаг — пользователь открывает Alicia, переподключается и пробует установить контейнер обычным способом. Клиентский результат строительства пока НЕ подтверждён. Если сообщение остаётся — новый Copy Bug Report, свежие client/native данные; не обходить задание GM-командами.

## Ожидается пользовательская проверка наведения

Финальные checks actor-readiness исправления завершены:231 passed, оба внешних smoke и три scenarios passed, Server/Inspect0 warnings/errors, diff check passed; audit/index перегенерированы. Пользователь получил просьбу нажать Hot Reload, переподключиться и пройти до Talk to Soth ТОЛЬКО по обычной жёлтой метке, без поиска скрытой области. Ждём результат фактического положения NPC/маркера и запуска разговора. Не считать исправление клиентски подтверждённым до ответа. После проверки нужно вернуть временный diagnostic loader к baseline108578... по команде README при закрытой игре и восстановить предыдущий targets.

## Нативная причина потерянного размещения — 29 ноября, 02:22+

Пользователь запустил diagnostic loader и вошёл; первые captures1795911371736..1795911626155 сняты. Подтверждено нативным кодом: CollectNpcSpawnData читает из common_info только id/template/belongScript, игнорирует position/rotation; SpawnNpc берёт исходный LevelNpcData. GameAction.SetNpcPosRot ничего не делает, если NPC/controller ещё не создан. NPCTrackingInfo берёт живую node-position, а при отсутствии актора — данные карты. Реальная последовательность отправляла quest/script события ДО появления Сота. Исправлено общим PrepareQuestActorsBeforeNotificationsAsync: нужные NPC и areas идут перед lifecycle-уведомлениями, cross-map destination не раскрывается преждевременно. Регрессия проверяет NPC10035+area10061 ДО q#3 Processing. Также world-save для UpdatedInteractiveProperties отвязан от случайного позднего reveal (существующая barrier-regression выявила эту зависимость). Подробные RVA/факты: docs/audits/investigation-e1m5/NATIVE_GUIDANCE.md. Пользователь сделал Copy Bug Report перед предстоящим Hot Reload: episode-20261129-002227-355-09c7622393d84de9a3eff198526d4e3c.zip. Hot Reload пока НЕ просили/НЕ нажимали; финальная suite идёт. Следующий шаг — после checks попросить пользовательский Hot Reload и проверить обычное наведение на q#3, без указания скрытых координат. Native collector временно установлен; после проверки нужен пользовательский выход и Restore с baseline108578..., затем восстановить прежний targets. Исправление наведения ещё НЕ подтверждено клиентом.

## Клиентская диагностика установлена — 29 ноября, 02:15

Пользователь закрыл игру для установки и получил просьбу запустить её обычным способом, зайти в save и написать «зашёл». Установлен подготовленный collector; targets=tools/Alicia.NativeDiagnostics/guidance-targets.tsv (скопирован в Client/AliciaDiagnostics.targets.tsv). Первая установка через исторический slot отказалась: normal loader уже обновлён. Текущий ext.dll точно совпал с Patch Client/target/release/ext.dll и binding-20261128 backup: SHA256108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD. Добавлен явный -BaselineSha256, создан отдельный rollback slot AF28B2E0D6E4-04D60269287D-108578251C20, прежние backups сохранены. Restore→Install проверены хешами. После сбора вернуть original через штатный Restore С ЭТИМ BaselineSha256, также вернуть прежний targets из guidance-targets-before-20261129-021543.tsv в новомslot. Точная команда в tools/Alicia.NativeDiagnostics/README.md. Клиент сам не запускался; saves и progress не менялись. Следующий шаг: дождаться пользовательского входа, прочитать новые Client/AliciaDiagnostics/<capture>/symbols.log, методы MissionSystem/nav и обнаруженные NPCTrackingInfo классы, затем продолжить реальное исправление наведения. Проблема ещё НЕ решена.

## Наведение всё ещё НЕ исправлено — 29 ноября

Пользователь справедливо указал: ручной совет пройти в другую точку не решает проблему неверного наведения. Успешный запуск диалога02:07 подтверждает только работающую область/катсцену. Требуется исправить расхождение жёлтого маркера/видимого NPC и области, без подсказок координат или расширения триггера наугад. Начата клиентская диагностика MissionSystem.GetObjectiveTrackData/GetMissionTrackDataForScene/RefreshMapTracker и pending mission-area actions. Подготовлен новый временный native collector через Manage-Diagnostics.ps1 -Action Build (изолированная копия, исходники loader не менялись). Клиентская ext.dll ЕЩЁ НЕ заменена: игра работает, пользователь получил просьбу закрыть её и написать «закрыл». После этого установить сборщик штатным Install с verified rollback, сохранить/заменить targets на tools/Alicia.NativeDiagnostics/guidance-targets.tsv и попросить обычный запуск. Игру/Hot Reload контролирует пользователь; текущий эпизод уже экспортирован. Не представлять текущее состояние как окончательно решённую ошибку наведения.

## Подтверждён запуск разговора с Сотом — 29 ноября, 02:07

После новой жалобы проверен свежий bundle episode-20261129-000345-994-f5f76e3a6ceb46fe9e9bcc3fb8f15be3.zip:112 команд, replay совпал; сервер уже отправляет исправленный transform10035. После принятия q#3 минимальное расстояние записанного ГГ до центра ma_e1m5_zoids было8.693м, при radius2. По просьбе пройти ещё8–10м вглубь лагеря пользователь подтвердил «запускается разговор там». Свежий лог02:07:51.933: настоящий CsFinishDialog dlg_e1m5q6,7 trunks; /debug/state подтвердил q#4 Processing. Таким образом запуск этого диалога/катсцены работает при входе в реальную область; близость к видимому NPC недостаточна. НЕ называть причиной отсутствие перемещения ГГ сервером или сломанный scheduler. Не расширяли триггер, не добавляли принудительный диалог/новые gameplay-правки, saves не меняли. Визуальное совпадение маркера/видимого актора с областью отдельно не доказано. Следующая реальная цель q#4 — CheckBuildingStateInArea storager_1, buildingarea_e1m5_storagebox. Подробности: docs/audits/investigation-e1m5/NPC_DIALOG.md.

## Сот / SetNpcTransform — 29 ноября

Пользователь сообщил, что прежняя правка порядка ответа НЕ устранила блокировку. Текущая доступная запись: episode-20261128-202757-435-a59ba85b6543443c84438253a419ae8b.zip (232 команды); /debug/state недоступен, сервер выключен. Реализован общий SetNpcTransform для постоянных logicId/position/rotation: отдельные transforms на игрока/карту, spawn/AOI, world-save/checkpoint/replay. Перед появлением отслеживаемого NPC восстанавливается положение из исходного owning graph только для чистых placement/control-flow графов, без активации и повторного запуска gameplay-действий. На event75 записи Сот10035 теперь отправляется в (267.21,26.34723,0.18) из исходного script10011 q#3..6 вместо default позиции в ~8м. Квест остаётся q#3; автоматического диалога/завершения нет. 231 тест, оба smoke, три сценария прошли. Клиентское подтверждение ещё требуется. Динамические параметры SetNpcTransform, общий scheduler, area gates последующих квестов остаются отдельными задачами. Подробности: docs/audits/investigation-e1m5/NPC_DIALOG.md. Прежнюю запись q#4 не считать текущим save. Все изменения сохранены незакоммиченными; игрой/Hot Reload управляет пользователь.

## E1m5 / Сот — 28 ноября, 22:19+

Пользователь подтвердил переход и старт сюжетки после входа в область; затем на q#3 не мог поговорить с Сотом. После пользовательского reconnect пришёл реальный dlg_e1m5q6 и активировался q#4. Исправлен общий порядок HandleFinishDialogAsync: ScFinishDialog с исходным UpSeqId теперь ДО событий/квестов/новых NPC. Две TCP-регрессии проверяют порядок и не дают завершить следующий диалог автоматически. Это исправление порядка, не доказательство единственной причины UI-блокировки; post-fix gameplay ещё не подтверждён. Подробные факты, ограничения записи и профилактика: docs/audits/investigation-e1m5/NPC_DIALOG.md. SetNpcTransform остаётся неподдержанным. Пользователь управляет диагностическими кнопками и Hot Reload; к live saves не прикасались. Все прежние незакоммиченные изменения сохранены.

## Диагностика восстановления — 28 ноября, последнее состояние

По поручению «делай абсолютно всё» реализованы все восемь инструментальных направлений. Инструкция: docs/RESTORATION_TOOLS.md. Отдельный английский отчёт для нейросети: docs/audits/restoration/NEURAL_HANDOFF.md; полные payload/связи/fingerprint: restoration-index.json; статусы/ownership/ограничения параметров: capabilities.json. Индекс:15578 объектов,16806 связей,729 находок. Находки не равны доказанным багам.

Сервер пишет ограниченные checkpoint-сегменты с аутентифицированными логическими пакетами (включая движение и merge children), выходными фреймами, временем/RNG, private runtime, graph trace и изменениями состояния. diag start/stop/status/export/export-current; Stop сохраняет отдельный замороженный эпизод, фоновое окно продолжается. Copy Bug Report экспортирует текущее окно и прикладывает путь ZIP. Данные до экспорта в памяти: Hot Reload/перезапуск их теряет. Логин исключён из событий, но хвосты логов нужно просматривать перед передачей.

Offline replay выполняет те же production handlers в отдельном GameServer без сокета, с async-local временным каталогом saves. Сравнивает пакеты/полный state hash и доступные поля; не трогает live saves. CLI также умеет explain, index, scenario suite, reference import/compare и resources verify. Три закреплённых синтетических эпизода в tests/Scenarios; они не являются записями оригинального сервера. Актуальные числа проверок и статус установки — docs/audits/VALIDATION.md.

Это инструменты для пакетного восстановления, не завершение механик игры. Scheduler/waits/callbacks, missing event producers, GroupCar/ShowSceneDecoration остаются открытыми. Проблему spawn на map01_lv002 не расследовали. Новых запусков игры/Hot Reload, правки сохранений, клиентской DLL и локализации не было. Изменения аудита/инструментов остаются в рабочем дереве, не закоммичены; база b1c0f87.

## Предыдущий аудит общего исполнителя — 28 ноября

Пользователь поручил аудит и общие исправления, затем попросил ОТДЕЛЬНЫЙ АНГЛИЙСКИЙ отчёт для нейросети и последующего пакетного решения оставшихся проблем.

Отчёт: docs/audits/SCRIPT_GRAPH_AUDIT.md; полная машиночитаемая инвентаризация: docs/audits/script-graph-audit.json; проверка/ограничения: docs/audits/VALIDATION.md. В JSON есть карта/файл/скрипт/узел/путь/статус, SHA256 графов и исходников runtime. Перегенерация: dotnet run --project tools/Alicia.Inspect -c Debug -- script-audit docs/audits.

Охват:91 исходный level_data,250 embedded графов,17 карт;0 ошибок чтения JSON. Статические находки и неподдерживаемые типы НЕ равны числу реальных игровых багов: включают неиспользуемые ветки и клиентские операции. Порядок пакетного исправления указан в английском отчёте.

В рабочем дереве добавлены DispatchStateEvent для реальных OnQuestStateChanged/OnMissionStateChanged/OnServerDialogExit (включая уже Active скрипты, фильтры и dialogId); живой контекст GetQuestState/GetMissionState и соответствующие сравнения; исправлены Split2/3 (_oneID/_twoID/_threeID). Неизвестные bool/int getters теперь останавливают текущий header с диагностикой вместо ложной ветки. Границы выполнения/циклы ограничены. Последние512 шагов доступны в /debug/state и Dump State как scriptGraphTrace; предупреждения ScriptGraph ограничены/дедуплицированы.

Глобально не включали неизвестные события, не убирали барьеры и не воспроизводили историю квестов. Unsupported actions пока явно диагностируются и сохраняют прежний pass-through. ShowSceneDecoration/GroupCar, scheduler/callback continuations и producers OnEntityDie/OnSpecificEntityDie остаются не реализованы. Последние два имеют matcher, но combat отправляет только OnAnyEntityDie — учтено отдельным статусом отчёта. Старую точечную recovery70793 не удаляли.

Последняя полная suite209 passed, оба внешних smoke passed. После последнего изменения только лимита диагностики повторно12 профильных тестов passed; Inspect/Server build0 warnings/errors. Отчёты перегенерированы с итоговыми fingerprint. Новой проверки в игре нет. Core/клиент/live saves не меняли, Hot Reload не нажимали. Текущие изменения ещё НЕ закоммичены; b1c0f87 — исходная база этой задачи. Ошибку точки появления на map01_lv002 в этой задаче не расследовали.


Обновлено 28 ноября 2026. История и исходные версии AGENTS сохранены в docs/archive/*20261128.md. Архив — доказательства и хронология, не актуальные инструкции. Перед работой читать AGENTS.md; локализация имеет отдельные docs/LOCALIZATION_RULES.md.

## Где остановились

Пользователь подтвердил: переход из map01_lv001 в map01_lv002 теперь загружает новую карту, но появляется «где-то в ебенях». Положение/точку входа и дальнейший сюжет решаем В СЛЕДУЮЩЕМ ЧАТЕ. В этом чате диагностику этой ошибки не продолжать.

Последний запрос перехода в packets_detail.log: CsSceneTeleport map01_lv002, position410.33/28.46908/5.94, rotationY288.57852, reason1. Это трансформ из клиентского запроса, а не доказанно правильная точка появления. Исходный переход70576 на map01_lv001 содержит scene_id=map01_lv002,target_logic_id=457. Обратный456 на map01_lv002 ведёт в map01_lv001,target_logic_id=70764.

ВАЖНО: свежий /debug/state при фиксации показывает UID000000001, map01_lv001 (ID21), position179.671/111.788/372.538, видимый q#14 mission_mai_e1m4. Это отличается от подтверждённого пользователем входа в новую карту и прежнего q#15. Причина расхождения не исследовалась: не считать текущую копию старого сохранения или скриншот достоверным описанием следующего сеанса. Сначала заново читать живое состояние и последние пакеты.

Резервная копия7 файлов текущего UID с проверкой SHA256 и отдельным debug snapshot:
C:/Users/ASUS/AppData/Roaming/Alicia/backups/story-handoff-20261128-172606.
Это снимок текущего сохранения, не обещание состояния после перехода. Сохранения не изменяли и не восстанавливали.

## Исправления этой серии

- Чертёж: ManualCraftFormulaDef.UnlockItemId читает manualCraftData.itemId. InventoryManager.Blueprints раскрывает рецепты по реально полученному type12 blueprint. Formula205 + commit202 приходят до guide; login восстанавливает старые saves. Craft требует реально открытого рецепта и материалы. Никаких бесплатных материалов/скипа обучения.
- Gear/AIC: после полного перезапуска игры пользователь прошёл штатный guide_group_hdwork_equip. Старый GuideSystem NullReferenceException был в прежнем клиентском процессе; дополнительных UI/native патчей не делали.
- Древесина: загрузчик теперь читает Doodad.TreeTable и breakedDropRewardId. Падение tundra_tree даёт исходную reward_doodad_tree_1:5 древесины в BAG. Квест q#11 после реального сбора пройден пользователем.
- Барьер70793: SyncCompletedStoryBarriers восстанавливает is_enabled=false после q#13 по исходному map01_lv001 script5. Клиент подтвердил исчезновение синего блока. Вагон GroupCar остался: ShowSceneDecoration не реализован, его можно перепрыгнуть; не называть визуальную часть исправленной.
- Переход: HandleSceneTeleportAsync раньше делал InitializeScene с ID старой карты и только ScSceneTeleport. Теперь на другой карте использует TransitionToScene с целевым ID, сохраняет world, отвечает ScSceneTeleport с исходным UpSeqId и отправляет ScEnterSceneNotify. До CsSceneLoadFinish не стримит destination AOI. После load штатные map conditions продвигают q#15. Local teleport и обратный переход проверены. Загрузка новой карты подтверждена, фактическая точка появления НЕВЕРНА по сообщению пользователя.

## Проверки и ограничения

Последняя проверка кода:197 in-repo тестов, оба внешних smoke, Server build0 warnings/errors, diff --check прошли. Новые регрессии: BlueprintCraftTests, TreeHarvestTests, StoryBarrierTests, SceneTravelTests. Последние правки передачи/AGENTS — только документы, повторных прогонов из-за них нет.

Историческое ограничение перед аудитом (теперь частично устранено): события квестов подменялись запуском скрипта, GetQuestState/CompareQuestState отсутствовали. Текущее поведение см. в разделе аудита выше. Барьер70793 всё ещё имеет точечную recovery; все события/барьеры массово не включать.

Ранее подтверждённые сюжетные исправления (NPC tracking, Chen, dialog actors, E1m3 terminal, area/chest/enemy ordering, infinite sanity) уже были в базе перед этими изменениями. Детали в архиве. Infinite sanity не означает реализованный Rift lifecycle.

## Следующий чат

1. Прочитать эту передачу и AGENTS, затем свежие /debug/state, world/mission saves, packets_detail.log и Player.log с проверкой времени/процесса.
2. Воспроизведение делает пользователь. Проверить фактический CsSceneLoadFinish, ScSelfSceneInfo, post-load ScSceneTeleport, world position и camera/spawn на map01_lv002. Сравнить target_logic_id457, исходный transform и поведение PendingTeleportOnSceneLoad. Это направления проверки, а не установленная причина.
3. Сохранить работающий handshake и q#15 progression. Не назначать наугад координаты, не править live saves, не телепортировать GM ради сокрытия ошибки. Автоматический запуск игры и нажатие Hot Reload запрещены предпочтением пользователя.
4. Server-only сборку можно делать при работающей Alicia. Core требует закрытия GUI и полной пересборки. Клиентскую DLL не трогали; диагностика не установлена.

Локальный коммит создаётся при завершении этого чата; точный hash см. git log. Push не запрошен. Корневой workspace AGENTS.md находится вне Git Alicia и перенаправляет на единственный канонический Alicia/AGENTS.md.

