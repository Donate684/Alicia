# Alicia: актуальная передача сюжетной отладки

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
