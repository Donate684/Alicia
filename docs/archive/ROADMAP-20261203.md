# Alicia — статус и дорожная карта

Обновлено: 27 ноября 2026. Baseline: `bc92e63`, аннотированный тег `milestone-e1m2-before-tower`.

## Подтверждённое состояние baseline

- Полная сборка `Alicia.slnx`: 0 ошибок, 0 предупреждений. `Alicia.Tests`: 7 passed, 0 failed, 0 skipped.
- Пролог e0m1 и e1m1: реализованы графы LevelScript, миссии, диалоги и переходы к e1m2. Часть переходов пока поддерживается адресными серверными обходами; тесты не доказывают отсутствие этих обходов.
- e1m2: сбор мха, ручной крафт, использование предметов, карта, костёр, награда ремонта, SubmitItem и AND-условия ремонта батарей, последующие враги и выдача вышки. Есть тесты этих механизмов и сохранения interactive properties.
- Bag <-> Depot, MissionItems, quickbar, ManualCraft, FactoryHs: реализованы RPC и сохранения; требуется повторная проверка UI клиента.
- FactoryOp: Place/Dismantle/AddConnection/DelConnection и commit-пакет ScFactoryModify реализованы. Вышка появляется физически по предыдущему живому прогону. Полный цикл q#110–q#112 и питание ещё не подтверждены.
- Временный BlockedForceGuideGroups блокирует guide_group_ppole_qkbar; размещение вышки вручную завершает гайд. Это известный обход, подлежащий замене после установления причины.
- Alicia.Tests содержит schema guard, TCP roundtrip и E1m2 progression; Alicia.Inspect предоставляет quest/scene/proto/lua запросы по локальным ресурсам.
- Non-locking загрузка сервера, Avalonia GUI, directional sniffer, dump state и per-UID saves работают как инфраструктура.

## План рефакторинга

0. Сохранить baseline тегом, синхронизировать эту дорожную карту, проверить полное решение и тесты.
1. Установить причину блокировки quickbar guide по Lua/таблицам/протоколу; исправить синхронизацию и проверить стандартное завершение гайда и AddConnection.
2. Заменить адресные сюжетные обходы исполнением EmbeddedActionMap и условиями из missions_catalog/dialog/level_data. Добавить сквозные проверки e0m1/e1m1.
3. Перевести spawn, unlock и фабричные ноды/компоненты/регионы на таблицы, загрузить предустановленные объекты и вычислять питание графа.
4. Декомпозировать все исходники длиннее 500 строк по ответственности с сохранением wire-контрактов.

Каждый этап — отдельный коммит после полной сборки и тестов. Завершённость последующих этапов фиксируется только после проверки.

## Требует живого клиента

- Первый шаг guide_group_ppole_qkbar: снятие emptyMask, выбор ячейки, стандартные key-step/group-complete RPC.
- q#110–q#112: установка power_pole_2, доступность портов предустановленных объектов, создание/удаление провода и обновление питания.
- Пролог -> e1m1 -> e1m2 на чистом профиле: FMV, барьеры, NPC talk, состав отряда и переходы без GM-команд.
- Поздние главы, конвейеры, производство, полноценный бой, AI, гача и магазин остаются вне подтверждённого объёма.
## Отчёт о первой итерации ТЗ (состояние на fbb9aa3)

ТЗ целиком не завершено. Завершены baseline и независимая декомпозиция (этапы 0 и 4). В этапе 1 исправлен commit quickbar; критерии приёмки этапов 1–3 пока не выполнены.

| Коммит | Этап | Изменение |
| --- | --- | --- |
| e58380c | 0 | Проверенный baseline, актуальная дорожная карта; annotated tag milestone-e1m2-before-tower -> bc92e63 |
| 200cd80 | 1, часть | Commit ScFactoryModify после quickbar set/move до ответа RPC; проверка порядка пакетов и UpSeqId через TCP |
| e137580 | 4 | Декомпозиция шести крупных файлов по доменам; все исходные .cs в src <=500 строк |

### Изменения и оставшиеся обходы

- Этап 0: обновлены обе копии ROADMAP; код и протокол baseline сохранены.
- Этап 1: GameServer.InventoryAndCraft.cs / HandleFactoryQuickbarSetOneAsync и HandleFactoryQuickbarMoveOneAsync теперь завершают delta транзакцией ScFactoryModify. Это исправление протокола синхронизации, а не подтверждение причины первого шага гайда. Проверка: TcpProtocolIntegrationTests.Login_SceneLoad_MergeMsg_And_FactoryHsFb_WireRoundtrip.
- BlockedForceGuideGroups и ручные MarkGuideGroupCompleted пока сохранены: после переноса находятся в GameServer.DialogAndGuide.cs, GameServer.Factory.cs и GameServer.InventoryAndCraft.cs. Их удаление до воспроизведения готовности шага может вернуть постоянную блокировку клиента.
- Этап 2 не завершён: сюжетные обходы сохранены и перенесены вместе с исходными методами. NpcTalkPropertyRules теперь в GameServer.QuestRequirements.cs; условия MissionManager — в MissionManager.Conditions.cs; начальные состояния — в LevelScriptManager.cs. Это перенос, не data-driven замена.
- Этап 3 не завершён: GetMissionSpawnConfig, статичные unlocks, DefaultFactoryRegion, частная сборка компонентов и фиктивное питание остаются.
- Этап 4: MissionManager разделён на состояние/requirements/conditions/progression; GameServer.Story — LevelScripts/DialogAndGuide/Missions/QuestRequirements/effects; GamePackets — CharacterSync/SceneSync/FactoryContext/WorldInteraction/general; LevelScriptManager — состояние/spatial/triggers. Дополнительно разделены GameServer.Dispatch и SceneInterestManager, также превышавшие 500 строк. Namespace, атрибуты и тела методов сохранены.

### Проверенные источники и границы вывода

- Alicia.Inspect quest: q#110 требует CheckGuideGroupComplete(guide_group_ppole_qkbar), q#112 — guide_group_power_link, q#112h2 — CheckBuildingStateInArea.
- guidectrl.lua: ShowGuideEmptyMask включает блокирующую маску; ShowGuideStep снимает её. Lua не содержит C# GuideManager и определений шагов guide_group_ppole_qkbar. Поэтому источник ожидания шага пока не установлен.
- facquickbarctrl.lua: quickbar запрашивается через remoteFactory.core:GetQuickBar; тип выбирается по положению в main region.
- factoryutils.lua: питание определяется по ComponentPos и InPower компонента, а не только по наличию провода.
- FactoryMapTable.json содержит map01_lv001; текущий test01 не следует из этой таблицы.
- EmbeddedActionMap скрипта 20005 в map01_lv001_lv_data_sub_mission_e1m2.json содержит TriggerServerEvent(default) и проверки guide_group_repair_intro, но не AcceptGuideGroup. Требуется определить серверную обработку этого события из дополнительных исходных данных.
- GameSystem.json содержит gameSystemConfigTable с описаниями систем; условий открытия в нём нет. Их связанный источник ещё не установлен.

### Проверка

Перед каждым выполненным коммитом кода: полное Alicia.slnx, 0 warnings / 0 errors; Alicia.Tests: passed 7, failed 0, skipped 0.
При декомпозиции дополнительно сравнены через Roslyn токены 2525 деклараций до/после: идентичны.
Оба внешних smoke-проекта из AGENTS.md выполнены успешно: E1m2 inventory/gathering/crafting/battery repair и Story progression.
Клиент Endfield_TAlpha в этом сеансе не запускался; живой сценарий guide/power не подтверждён.

### Изменённые исходники (итоговые строки)
| Файл | Строк |
| --- | ---: |
| `src/Alicia.Core/Network/Packets/CharacterSyncPackets.cs` | 125 |
| `src/Alicia.Core/Network/Packets/FactoryContextPackets.cs` | 125 |
| `src/Alicia.Core/Network/Packets/GamePackets.cs` | 147 |
| `src/Alicia.Core/Network/Packets/SceneSyncPackets.cs` | 179 |
| `src/Alicia.Core/Network/Packets/WorldInteractionPackets.cs` | 218 |
| `src/Alicia.Server/Game/GameServer.DialogAndGuide.cs` | 122 |
| `src/Alicia.Server/Game/GameServer.Dispatch.cs` | 420 |
| `src/Alicia.Server/Game/GameServer.InventoryAndCraft.cs` | 479 |
| `src/Alicia.Server/Game/GameServer.LevelScripts.cs` | 231 |
| `src/Alicia.Server/Game/GameServer.Missions.cs` | 234 |
| `src/Alicia.Server/Game/GameServer.QuestRequirements.cs` | 138 |
| `src/Alicia.Server/Game/GameServer.Story.cs` | 164 |
| `src/Alicia.Server/Game/GameServer.Transport.cs` | 152 |
| `src/Alicia.Server/Game/LevelScriptManager.Spatial.cs` | 195 |
| `src/Alicia.Server/Game/LevelScriptManager.Triggers.cs` | 128 |
| `src/Alicia.Server/Game/LevelScriptManager.cs` | 315 |
| `src/Alicia.Server/Game/MissionManager.Conditions.cs` | 255 |
| `src/Alicia.Server/Game/MissionManager.Progression.cs` | 300 |
| `src/Alicia.Server/Game/MissionManager.Requirements.cs` | 174 |
| `src/Alicia.Server/Game/MissionManager.cs` | 234 |
| `src/Alicia.Server/Game/SceneInterestManager.Entities.cs` | 166 |
| `src/Alicia.Server/Game/SceneInterestManager.Visibility.cs` | 175 |
| `src/Alicia.Server/Game/SceneInterestManager.cs` | 222 |
| `tests/Alicia.Tests/TcpProtocolIntegrationTests.cs` | 179 |

## Продолжение: переходы, табличные спавны и питание фабрики

Коммит реализации: `498df2f`. Уточнённый запрос выполнен для поддерживаемых категорий нод. Предыдущий отчёт выше описывает состояние до этого коммита; полное исходное ТЗ по гайдам и всем LevelScripts всё ещё не закрыто.

| Запрос | Удалено / централизовано | Источник и новый механизм |
| --- | --- | --- |
| Дубли e0m1_q#17 | Ветви в GameServer.Login/Scene/Transport/LevelScripts | Единственная compatibility-политика MissionManager.ReconcileSceneTransition, вызываемая при mission update и reconnect. Обход collisionless-коридора сохранён один раз; это не восстановление физики коридора. |
| GetMissionSpawnConfig | Проверки имён сцен и литералы координат/отряда | SceneSpawnResolver: SceneTable.configPath -> assets/config/scenes/*.json -> playerInitPos/playerInitRot. Для startup-отряда и лидера используются достижимые DebugSetTeamSquadMember / SetSquadMemberPosRot из EmbeddedActionMap с экспортированными default-свойствами. |
| DefaultFactoryRegion / test01 | Фиксированный регион, фиктивный login-хаб и вручную заданная фабричная геометрия | lv_data.factoryRegions, FactoryTable.regionData, SceneTable.mapName, FactoryMapTable; fallback геометрии из buildableRange. При отсутствии региона RPC отклоняется. |
| BuildSyncNode / ResolveFcNodeType | Contains(power_pole), Contains(sp_hub), неизвестный тип -> 5; InPower=true | FactoryNodeBuilder и специализированные секции hubData/minerData/machineCrafterData/powerStationData/powerPoleData. Размеры и порты берутся из buildingData; компоненты получают уникальные IDs. |
| Питание | Безусловное питание и отсутствие пересчёта при изменении топологии | FactoryPowerGraph: обход от реальных источников, изоляция сцен, обработка циклов и dangling edges; перестроение после AddConnection/DelConnection/Dismantle и на login. ScFactoryModifyRegionComponents + ScFactoryModifyContext + ScFactoryModify перед RPC-ответом. |

18 конфигураций сцен скопированы без изменения содержимого из extracted/gamedata/levelconfig по путям SceneTable.configPath. Координаты новых сцен не выдумываются: отсутствующий экспорт выдаёт явную ошибку.

Поддержаны категории Hub, Collector, Producer, BurnPower, PowerPole. Неизвестные/ещё не реализованные категории явно отклоняются, а не объявляются вышками. Электрические связи сейчас моделируются между factory node IDs; привязка к interactive object IDs (power_port/power_gate) остаётся отдельной работой. В текущем lv001 factoryRegions.initialBuildings пуст: фиктивный хаб больше не добавляется, поэтому без фактического узла-источника вышки остаются без питания. Полный производственный тик расхода топлива/аккумулятора этим изменением не реализован; горящий источник учитывается только при валидном fuelItemData и положительном RemainingBurnProgress.

Проверки перед коммитом реализации: полная сборка решения, 0 warnings / 0 errors; 16 passed / 0 failed / 0 skipped. Оба внешних smoke-проекта из AGENTS.md прошли. В src нет исходных .cs длиннее 500 строк (исключая bin/obj).

Добавлено 9 тестов:
- 4 WorldProgressionTests: реальная последовательность условий e0m1, reconnect/idempotence q#17, e1m1 -> e1m2, чтение и изменение spawn-данных.
- 4 FactoryPowerTests: связность/циклы/разрыв/удаление/изолированные сцены, валидность источника, сериализация компонентов, категории/геометрия из таблиц, восстановление из save.
- 1 FactoryTopologyProtocolTests: реальные обработчики AddConnection/DelConnection/Dismantle через сокет, InPower в пакете 214, пакет commit перед ответом, сохранение UpSeqId, отказ для dangling endpoint.

Ручная проверка после перезапуска Alicia.App (изменён Alicia.Core):
1. Закончить fmv_e0m1_4; проверить один переход в dg001. Повторить вход с save на q#17.
2. Проверить старт dg001 с Endmin + Perlica и позицией лидера из startup-графа; переход в lv001 с playerInitPos из конфигурации.
3. В фабрике проверить region_102, отображение нод/портов/геометрии; соединить реальный источник с вышками, разорвать провод и убрать промежуточную вышку, затем перелогиниться.
4. Связи с interactive power_port/power_gate и guide_group_ppole_qkbar требуют отдельного восстановления/живого прогона; их готовность этот коммит не подтверждает.

### Файлы текущего изменения и итоговые строки
| Файл | Строк |
| --- | ---: |
| `assets/config/scenes/map01_dg001.json` | 47 |
| `assets/config/scenes/map01_dg002.json` | 45 |
| `assets/config/scenes/map01_dg003.json` | 47 |
| `assets/config/scenes/map01_dg004.json` | 45 |
| `assets/config/scenes/map01_dg005.json` | 45 |
| `assets/config/scenes/map01_dg006.json` | 45 |
| `assets/config/scenes/map01_dg007.json` | 45 |
| `assets/config/scenes/map01_dg008.json` | 45 |
| `assets/config/scenes/map01_dg009.json` | 56 |
| `assets/config/scenes/map01_dg010.json` | 45 |
| `assets/config/scenes/map01_dg011.json` | 45 |
| `assets/config/scenes/map01_dg012.json` | 45 |
| `assets/config/scenes/map01_dg013.json` | 45 |
| `assets/config/scenes/map01_lv001.json` | 75 |
| `assets/config/scenes/map01_lv002.json` | 53 |
| `assets/config/scenes/map01_lv003.json` | 50 |
| `assets/config/scenes/map01_lv005.json` | 59 |
| `assets/config/scenes/map01_lv006.json` | 58 |
| `src/Alicia.Core/Network/Packets/FactoryContextPackets.cs` | 125 |
| `src/Alicia.Core/Network/Packets/FactoryOpPackets.cs` | 171 |
| `src/Alicia.Core/Network/Packets/FactoryPowerPackets.cs` | 77 |
| `src/Alicia.Server/Data/LevelDataLoader.cs` | 93 |
| `src/Alicia.Server/Data/LevelDataModels.cs` | 224 |
| `src/Alicia.Server/Data/PlayerSaveModels.cs` | 291 |
| `src/Alicia.Server/Data/TableAssetModels.cs` | 386 |
| `src/Alicia.Server/Data/TableAssetsLoader.World.cs` | 80 |
| `src/Alicia.Server/Data/TableAssetsLoader.cs` | 387 |
| `src/Alicia.Server/Data/WorldTableModels.cs` | 69 |
| `src/Alicia.Server/Game/FactoryNodeBuilder.cs` | 66 |
| `src/Alicia.Server/Game/FactoryPowerGraph.cs` | 69 |
| `src/Alicia.Server/Game/GameServer.Factory.cs` | 342 |
| `src/Alicia.Server/Game/GameServer.FactorySync.cs` | 86 |
| `src/Alicia.Server/Game/GameServer.LevelScripts.cs` | 224 |
| `src/Alicia.Server/Game/GameServer.Login.cs` | 252 |
| `src/Alicia.Server/Game/GameServer.Missions.cs` | 236 |
| `src/Alicia.Server/Game/GameServer.Scene.cs` | 465 |
| `src/Alicia.Server/Game/GameServer.Transport.cs` | 139 |
| `src/Alicia.Server/Game/MissionManager.Progression.cs` | 308 |
| `src/Alicia.Server/Game/SceneSpawnResolver.cs` | 81 |
| `tests/Alicia.Tests/FactoryPowerTests.cs` | 109 |
| `tests/Alicia.Tests/FactoryTopologyProtocolTests.cs` | 131 |
| `tests/Alicia.Tests/WorldProgressionTests.cs` | 147 |
| `ROADMAP.md` и синхронная корневая копия | 170 |

## Регрессия первого входа на 20%: обязательный корень фабрики

Живой прогон выявил ArgumentOutOfRangeException в RemoteFactoryCoreSystem.SyncFactoryContext, затем NullReferenceException в RemoteFactoryNearBuildingQuery.InitCurScene. Контекст с CurrentRegion="" и пустыми Nodes несовместим с TAlpha даже при входе в пролог без фабрики.

FactoryBootstrap теперь инициализирует обязательный inventory hub из FactoryTable.hubData и выбирает home-region из FactoryMapTable/regionData. Корень сохраняется в inventory.json, позиция привязана к экспортированному origin фабричного региона. При повторном входе он не дублируется, существующие здания сохраняются. Неинициализированные регионы с пустыми Nodes не отправляются; CurrentRegion всегда присутствует в Regions. Точное физическое размещение bootstrap-хаба в открытом мире ещё требует живой проверки.

TCP login regression проверяет непустые Regions/Nodes/Scenes, валидный InventoryNodeId и Inventory-компонент. Отдельный тест проверяет idempotence, reload и инициализацию текущего региона. Итог: 17 passed, 0 failed, оба внешних smoke-теста прошли. Полное решение собрано с 0 warnings/0 errors в отдельный OutDir, поскольку запущенный Alicia.App блокирует собственные exe/dll. Alicia.Server.dll отдельно собрана в штатный bin/Debug/net11.0 для Hot Reload; Core не изменён. Снятие зависания в живом клиенте требует повторного входа после Hot Reload.
### Подтверждённое восстановление загрузки клиента

Первой правки 303d8a9 (непустой root/current-region), возврата Tms=0 и удаления неподтверждённых компонентов Hub оказалось недостаточно: живой клиент всё ещё падал в SyncFactoryContext. Перевод Transform.SceneName на region ID отдельно также не снял зависание.

Рабочий результат получен восстановлением полного стартового ScFactorySyncContext из bc92e63, включая wire-world alias test01, старую форму Hub и начальные power-поля. Пользователь подтвердил прохождение загрузки после Hot Reload и перезапуска клиента. Поэтому считать причиной только пустые Nodes или только один идентификатор нельзя: несовместимость локализована в новом bootstrap-профиле в целом; точное внутреннее ожидание native SyncFactoryContext пока не расшифровано.

Профиль вынесен в GameServer.FactoryBootstrapCompatibility.cs. Это явный временный откат начального пакета, а не завершённая data-driven замена bootstrap. Внутренние регионы остаются табличными; запросы/дельты домашнего региона переводятся в проверенное wire-имя, чтобы последующие factory RPC совпадали с загруженным контекстом. Переходы, спавны и граф питания сохранены. Полноценное табличное размещение стартового хаба и снятие compatibility-профиля остаются открытыми.

Проверено: 17 passed / 0 failed; полный solution build в отдельный OutDir — 0 warnings/0 errors; оба smoke-теста прошли. Live-клиент: первый вход прошёл 20% после восстановления baseline-профиля. Дальнейшую историю и q#110–q#112 нужно продолжить проверять отдельно.
## Выдача сюжетного оператора при переходе сцен

Живой e0m1 -> map01_dg001: в server save и Scene.CharList Перлика присутствовала (отряд [1,2]), но UI клиента её не получал. Player.log подтвердил ArgumentException / duplicate key 1 в CharBagSystem.Handle_SyncCharBag: повторный login snapshot ScSyncCharBagInfo пытался повторно добавить уже существующего Эндмина и прерывался до Перлики.

TransitionToSceneForStoryAsync теперь отправляет сначала новые weapon instances через ScItemBagSyncModify, затем отдельный ScCharBagAddChar (61) для каждого нового оператора, ScCharBagSetTeam (62), leader/current-team и после этого ScEnterSceneNotify. Полный ScSyncCharBagInfo остаётся в login sequence. Новое оружие также сохраняется в inventory.json. Состав берётся из startup-графа через SceneSpawnResolver; новых условий под ID миссий/персонажей нет.

TCP regression проверяет реальный обработчик перехода: отсутствие повторного cmd60, Character.ObjId=2, полный BattleInfo/SkillInfo, наличие referenced weapon instance, порядок gear -> add-char -> set-team -> enter-scene. Схема ScCharBagAddChar сверена с proto_reference.rs; повторные team IDs явно IsPacked=false. Полное решение: 0 warnings/0 errors, тесты 17 passed / 0 failed, оба внешних smoke-теста прошли. Изменён Alicia.Core, поэтому требуется полный перезапуск Alicia.App. Текущий профиль можно сохранить и продолжать: оператор уже есть в world.json.
## Сюжетный вход e1m1 -> e1m2 вместо общего спавна карты

Живой переход после dlg_e1m1q4 отправлял (469,107.11,217.83) из playerInitPos. Это общий спавн lv001, вне стартовой сферы вводного диалога, а не сюжетный вход. Исправлен ResolveStoryEntry: контекст missionId разрешается через каталог (включая next mission, ещё не принятую до CheckMapEnter), первая обязательная quest.EnterMissionAreaId связывается с lvl_data mission_area_uid. Для e1m2 это ma_e1m2_00 / объект 20012, координаты (518.77,105.95,218.43). Общий Resolve остаётся запасным вариантом. Литералов scene/quest/position в новой логике нет. Позиция главного актёра внутри dlg_e1m2q1 около (536.251,105.746,218.209) — отдельная постановочная точка, не общий playerInitPos.

Дополнительно HasRootHeader больше не требует _ID=0: ID заголовка локален для графа, и у скрипта 20009 OnScriptStart имеет ID=1. Иначе сервер не активировал вводный диалог даже в правильной зоне. Проверка квестовых предусловий сохранена.

Regression: TCP переход проверяет фактический ScEnterSceneNotify; unit test проверяет next mission, координаты из lv_data, сохранение общего spawn fallback, изменение данных без изменения кода, активацию реального скрипта 20009 и прежний spawn dg001. Полное решение: 0 warnings / 0 errors (OutDir вне запущенного GUI); тесты 18 passed / 0 failed; оба smoke-теста прошли. Core не менялся: достаточно Hot Reload. Для уже загруженного сохранения можно выполнить GM tp 518.77 105.95 218.43 без отката прогресса.
## Обучение ручному крафту и оставшиеся временные ограничения

Добавлен независимый guides_catalog.json и запуск штатного guide_group_hdwork_medic для активного e1m2 q#31. Семь UI-шагов подтверждены клиентским asset; серверная привязка к квесту реконструирована по смыслу и явно помечена provenance (оригинальных accept rules в asset нет). Resolver объединяет quest triggers с прежними CheckGuideGroupComplete, учитывает сцену и завершённые группы; повторный вход на текущем шаге поддержан. Core не изменён, сервер собран для Hot Reload.

19 тестов прошли, включая TCP accept-once/completion и сохранение состояния; полное решение собрано с 0 warnings/0 errors, оба smoke-теста прошли. Живое отображение подсветки пока не подтверждено.

Аудит временных ограничений: запрет ppole_qkbar сохранён из-за пустой маски ввода; baseline factory bootstrap сохранён после зависания на 20%; автообход e0m1 q#17 ещё нужен для коридора без коллизии. Защиты квестового порядка и повторного запуска ворот оставлены. Подробности и границы проверки: docs/guide_and_restriction_audit.md. Общего запрета крафтового обучения в проверенных точках запуска нет; прежний resolver просто не выбирал эту группу, так как q#31 завершается по предмету.

## Relay Towers: восстановлено штатное обучение и панель

Живая диагностика native TAlpha установила причину скрытого сбоя SyncFactoryContext: List требует 32 элемента (4 панели x 8), сервер отправлял 8. Дополнительно FCQuickBarType имеет только Inner=0 и Outer=1; Max=2 ошибочно отправлялся как третий тип. Native loop/RVA и значения enum зафиксированы в docs/factory_quickbar_wire.md. В общий login/GM unlock builder добавлен legacy SystemType.FacQuickBar=121, используемый Lua панели.

Теперь context и quickbar deltas отправляют ровно 32 позиции для двух типов. Старые списки дополняются без потери содержимого; сохранённый legacy type2 остаётся доступен для восстановления, но не попадает в wire. Set/move работают с плоскими индексами 0..31, неверные запросы получают Success=false без изменения состояния. Блок ppole_qkbar снят; обходы завершения q#110 при перетаскивании предмета и размещении башни удалены — завершение приходит от настоящего клиентского гайда.

Пользователь подтвердил: панель появляется, башня переносится, обучение идёт дальше. Проверка выполнена с исходными Lua и ext.dll. Пробная Lua-правка, не давшая результата, полностью отменена; временная диагностическая DLL заменена исходной. Итоговые изменения только серверные. 25 тестов прошли, full solution build 0 warnings/0 errors, оба smoke-теста прошли. Проверка следующего power-link этапа остаётся отдельной задачей.

## Диагностика native-клиента сохранена как отключаемый инструмент

В tools/Alicia.NativeDiagnostics сохранён обобщённый сборщик IL2CPP-метаданных и code windows. Цели задаются namespace|class|method в TSV, поддерживаются @enum и @methods; после установки диагностического загрузчика список можно менять в работающей игре без новых сборок/перезапусков. Вывод ограничен выбранными методами и константами; сохранение кода проверяет границу читаемой memory region. Это сборщик диагностики, не интерактивный отладчик с breakpoints.

Manage-Diagnostics.ps1 собирает отдельную копию Patch Client, умеет устанавливать DLL с проверенной per-installation резервной копией и возвращать исходную. Install/Restore требуют закрытой игры и проверяют SHA256. Финальная версия инструмента скомпилирована, но в рабочий клиент не установлена. Исходные Lua и ext.dll сохранены. Обобщённый background-режим пока проверен компиляцией; в живом клиенте ранее проверялся первоначальный адресный сборщик, которым получено доказательство формата 32 слотов. Материалы исходной диагностики сохранены локально в %APPDATA%/Alicia/native_diagnostics/evidence/relay_quickbar/.
