# Передача работы: Alicia / Endfield TAlpha

## E1m4 реальный выход70576: отсутствовал scene handshake — 28 ноября,17:18

Пользователь подтвердил исчезновение синего барьера; вагон GroupCar остался,
но его можно перепрыгнуть. Скрытие ShowSceneDecoration GroupCar по-прежнему
НЕ реализовано, не объявлять устранённым. Основной новый блок — переход карты.
Живые17:17:21/27 и17:18:03 CsSceneTeleport запрашивают map01_lv002,
pos410.33/28.46908/5.94,rotY288.57852,reason1. Старый обработчик просто
InitializeScene с CurrentSceneId=21 и ScSceneTeleport, без ScEnterSceneNotify:
сервер уже стримил сущности map01_lv002 в ещё открытую map01_lv001 клиента.

HandleSceneTeleportAsync теперь для другой карты проверяет существование
scene data/числового ID, вызывает TransitionToScene с целевым ID, сохраняет
world и после RPC ScSceneTeleport(исходный UpSeqId) отправляет
ScEnterSceneNotify. Целевые сущности отправляются только после CsSceneLoadFinish;
существующий PendingTeleportOnSceneLoad восстанавливает точный вход/rotation,
EvaluateMapEnteredConditions завершает q#15 после загрузки. Для той же карты
сохранился AOI/local teleport путь. ObjIdList соответствует числу OwnedChars.
Никакой команды непосредственного завершения квеста/правки live saves не было.

SceneTravelTests проверяет реальный TCP: q#15 остаётся Processing до load finish,
верный ID новой карты, сохранённый вход,3 оператора в RPC, отсутствие преждевременного
AOI, завершение q#15 после загрузки, local teleport без reload и обратный переход
с сохранением выключенного70793.197 тестов и оба внешних smoke прошли;
Server build0 warnings/errors. Core/клиент не менялись. Пользователь сам
нажимает Hot Reload и перезаходит. Живая загрузка новой карты ещё не подтверждена.

## E1m4 выход в map01_lv002: барьер70793 — 28 ноября,17:11

Древесина после предыдущего исправления получена, игрок дошёл до q#15.
Свежий debug:map01_lv001,pos168.983/113.909/388.38, q#15 Processing,
CheckPlayerInMap map01_lv002. Перед переходом70576 стоит70793
int_barrierwall_adv с исходным is_enabled=true. Оригинальный map01_lv001
script5: OnQuestStateChanged(mission_mai_e1m4_q#13,state3) -> action6
ShowSceneDecoration GroupCar false ->action7 SetTargetPropertyBool
(70793,is_enabled,false). OnScriptActive также имеет recovery HideEntity70793,
но CompareQuestState/GetQuestState не исполняется текущим интерпретатором.
Существующий OnQuestStateChanged серверный путь лишь активирует script,
затем выполняет OnScriptStart/OnScriptActive, а не совпавший event header.
Общий интерпретатор событий этим исправлением НЕ переписан.

Добавлен точечный SyncCompletedStoryBarriers по доказанному исходному условию
q#13 completed/passed: выключает только70793 на map01_lv001, сохраняет world.
Вызов до scene snapshot и при SyncActiveQuestRequirements, с property delta
для живого перехода. Повторный вызов не отправляет повторную дельту.
StoryBarrierTests TCP: q#12/q#13 ещё закрыто; CsFinishDialog dlg_e1m4q13
передаёт is_enabled=false; загрузка q#15 сразу открывает, повторный scene load
сохраняет состояние, world содержит false.196 тестов+оба внешних smoke прошли.
Core/клиент не меняли, live saves руками не редактировали, Hot Reload не нажимали.
Пользователь сам загружает сборку и перезаходит; живая проходимость пока не подтверждена.

## E1m4 q#11: дерево падает без древесины — 28 ноября

Живые пакеты17:01:12/14 и17:01:45/48: CsSceneInteractTree с
TreeTypeId=picks_tundra_tree_3, сначала IsBreaked=false, затемtrue.
HandleInteractTreeAsync уже вызывал GrantWorldDropsAsync на падении, но
ResolveDoodadBundles возвращал пустой список: загрузчик читал только
Doodad.GeneralTable, игнорируя TreeTable и breakedDropRewardId.
В оригинальном TreeTable все5 tundra_tree вариантов ссылаются на
reward_doodad_tree_1 =5 item_plant_tundra_wood.

Исправлено чтение TreeTable и явной ссылки на награду, без подбора количества
или бесплатной выдачи. Существующий путь GrantWorldDrops отправляет bag delta,
сохраняет инвентарь и проверяет реальные предметные условия миссии.
TreeHarvestTests проверяет все5 вариантов и TCP: удар без падения ничего
не выдаёт; падение даёт5 древесины в BAG и с5 руды переводит q#11 в q#12.
193 теста, оба внешних smoke и сборка Server прошли,0 warnings/errors.
Core/клиент/сохранения игрока не меняли; Alicia и игру не перезапускали,
Hot Reload не нажимали. Пользователю нужно самому загрузить сборку и срубить
ещё одно дерево. Ранее упавшие деревья задним числом не компенсированы.
Живое получение древесины после Hot Reload пока НЕ подтверждено.

## Gear/AIC клики: чистый запуск клиента подтвердил прохождение — 28 ноября, 17:00

Пользователь сообщил, что вкладки Gear/AIC уже появились, но гайд срабатывает
нестабильно и остаётся на уже выбранной вкладке. Player.log старого процесса:
NullReferenceException в GuideSystem._StartCurForceGuideStep из
GameCondition.set_result -> ClientTriggerCondition._Trigger ->
UIScrollList.StopGraduallyShow / Update. Исходный guide_group_hdwork_equip
действительно ждёт OnUIScrollListGraduallyShowFinished на шагах5/8 (rid точные
1036030684121006802 и6803; JS JSON long нельзя использовать как точный ID).
Исходный Lua forwards клики через GuideCtrl fake button/UIToggle; его не меняли.

Проверка Get-Process показала старый Endfield PID15680 StartTime16:18:06:
все последние «перезаходы» были в одном клиентском процессе, включая уже
сломанные диалоги/гайды. Попросили ПОЛНОСТЬЮ закрыть и запустить игру, без
новых исправлений/установки диагностики/отключения обучения. Пользователь
ответил «Перезапустил, обучение прошло». Новый PID6340 StartTime16:59:23.
В свежем Player.log0 вхождений GuideSystem._StartCurForceGuideStep.

Живое подтверждение:17:00:16.788 CsCompleteGuideGroup guide_group_hdwork_equip;
17:00:16.801 q#10-1 state3;17:00:16.804 q#11 state2. Значит исправление
чертежа/вкладок и прохождение штатного гайда подтверждены реальным клиентом.
Дополнительные патчи Guide/Toggle/UI/клиентской DLL НЕ делались, тесты заново
не гоняли (код не менялся). Последняя suite192 +2 внешних smoke остаётся актуальной
к серверной сборке из предыдущего раздела, не выдавать это за новый запуск тестов.

Текущая цель q#11: иметь в BAG5 item_originium_ore и5 item_plant_tundra_wood.
В свежем debug уже2 руды,0 древесины. Никаких материалов не выдали, профиль
не меняли. Если после предыдущего исключения Guide снова ведёт себя странно,
проверять StartTime и новый Player.log; обычный logout/login не равен чистому
перезапуску процесса. Не объявлять это доказательством отсутствия всех ошибок
гайдов на будущем прохождении.

## E1m4 q#10-1: вкладка Gear скрыта из-за нераскрытого чертежа — 28 ноября, 16:52

Пользователь прошёл диалог братьев и дошёл до инженера/обучения экипировке:
q#10-1 CheckGuideGroupComplete guide_group_hdwork_equip. На скриншоте гайд требует
Tab_ManualCraftEquip, но есть только Meds. Это подтверждает продолжение после
прежнего dialog-actor исправления; конкретный повтор Skip отдельно не проверялся.

Lua FacManualCraftCtrl._InitFilterTypeTab показывает категории ТОЛЬКО когда
GetUnlockedFormulaByType(type).Count>0. RewardTable.reward_quest_e1m4_handwork_equip
даёт1 item_bp_handwork_equip_1 за q#10/dlg_e1m4q10. В реальном inventory и packet
16:44:48 этот blueprint уже есть FactoryItems1, но FormulaMan.Unlocked содержит
лишь defaults, ни одного Gear-рецепта. Исходный FactoryTable.manualCraftData.itemId
связывает этот чертёж (Item.type12, useItem отсутствует) с:
handwork_crystal_shell_1 (showingType11), handwork_unit_05_1 и _05_2 (showingType12).
ManualCraftFormulaDef раньше вообще не читал itemId.

Добавлен UnlockItemId и InventoryManager.UnlockOwnedBlueprintFormulas: разблокировка
только по действительно полученному itemId типа12 в bag/depots; обычные ресурсы
в itemId других рецептов не считаются чертежами. Blueprint не тратится и не
выдаётся повторно, unlocks сохраняются в inventory.json, вызов идемпотентен.
Login восстанавливает earned unlocks старого save до полного ScFactorySync.
Live SyncOwnedBlueprintFormulasAsync выдаёт исходный205 ScFactoryModifyFormulaMan
и commit202 до ScAcceptGuideGroup в SyncActiveQuestRequirements; также вызывается
при проверке предметов/крафте. Core контракты уже существовали, Core НЕ менялась.
Manual craft теперь отклоняет закрытый рецепт, ожидая blueprint/явный unlock.

Оригинальный guide f622068c05.ab: 11 шагов, сначала Gear и рецепт
handwork_unit_05_2, затем Factory и handwork_crystal_shell_1, затем учебное видео.
Он сам НЕ создаёт экипировку. Материалы не выдумываем: оболочка требует1
item_originium_ore; перчатки требуют5 item_plant_tundra_wood +5 item_crystal_shell.
Существующий manual-craft handler остаётся немедленным изготовлением, полноценную
таймерную очередь здесь не реализовывали. Это не повод отключать гайд или
завершать q#10-1 сервером — нужен настоящий client guide-complete.

192 теста и оба smoke прошли. BlueprintCraftTests проверяют отсутствие раннего
unlock, три точных рецепта/сохранение/повтор, TCP live q#10 reward205+202 ДО гайда,
legacy q#10-1 полный sync с Gear, изготовление настоящего SavedEquipInstance
item_unit_t05_suit_01_hand_01 со списанием5+5, сохранение и отказ повторного крафта
без материалов. Гайд остаётся Processing. Server build готов, GUI не закрывать
ради Core; пользователь сам делает Hot Reload и заново входит/открывает панель.
Backup4files SHA: AppData/Alicia/backups/before-gear-blueprint-20261128-165227.
Live saves вручную не менялись, перевод/клиентская DLL не менялись. Живое
появление Gear и дальнейшее обучение этой сборкой ещё требуют подтверждения.

## E1m4 q#7: чёрный экран при Skip и отсутствующий участник диалога — 28 ноября, 16:41

После исправленного порядка хайдаута пользователь дошёл до братьев у сундука,
нажал Skip и получил чёрный экран. Сервер остаётся на q#7 CheckTalkFinish
dlg_e1m4q7, позиция (190.91,116.41,415.99). CsFinishDialog для него НЕ пришёл.
Player.log: ArgumentOutOfRangeException в DialogManager.GenActionData ->
TrunkHandle._PlayAnimation -> SKipToNextShowNode / _DoSkipCoroutine.

Исходный dlg_e1m4q7 (main/ae7b7c3349.ab) derivedData: hideSquad=true,
actors=[NPC npc_0035_bigbro_g01_i001, NPC npc_0036_littlebro_g01_i001,
Character chr_0004_pelica], privateActors=[]. Текущий сервер показывал50013
(старший, единственный NPCTrackingInfo), но50024 (младший) visible=false на
расстоянии1.06м. Диалог требует ОБОИХ, включая actorIndex1/2 и lookAtIndex2;
исходный граф/Skip не изменять, не завершать q#7 искусственно.

Из 126 доступных исходных диалоговых assets (из 128 запрошенных conditions и
StartDialogAction LevelScripts) восстановлены публичные NPC actors для47 диалогов,
53 ссылки. Новый assets/config/dialog_scene_actors.json хранит SourceBundle/NpcIds.
Утилита tools/Alicia.Inspect/Restore-DialogSceneActors.cjs читает exports _serializedGraph
и индекс{id,bundle}; берёт ТОЛЬКО derivedData.actors с actorType256. privateActors
и squad characters не дублирует. Повторная генерация changed=false.
Временные exports и dialog-source-assets.json лежат в %TEMP%/AliciaRelayGuideInspect.

TableAssetsLoader.Dialogs загружает данные. MissionManager.Dialogs собирает
диалоги CheckTalkFinish/CheckRepeatableTalkFinish активных quests текущей миссии/сцены.
CollectMissionRequiredEntityIds теперь раскрывает их существующие scene NPCs
наряду с основной меткой при принятии q#7 и scene reload. Оба брата поступают
до взаимодействия; ни один квест/диалог/Skip не отключён. Для чисто скриптового
StartDialog без активного talk-condition данные уже могут быть извлечены, но
автоматического раскрытия всех ветвей графа тут НЕТ — не обещать это покрытие.

189 тестов и оба внешних smoke прошли. DialogSceneActorTests проверяет исходный
bundle/оба NPC, отсутствие раннего раскрытия по q#6/другой сцене, реальный TCP
legacy-save с50013 -> оба50013/50024 без дублей; q#7 остаётся Processing до
настоящего CsFinishDialog. Клиентский Skip ещё требует живой проверки.
Backup4files SHA: AppData/Alicia/backups/before-dialog-scene-actors-20261128-164125.
Изменения только Server/data/tests, Core/клиентская DLL не менялись. Пользователь
сам делает Hot Reload, ПОЛНОСТЬЮ перезапускает зависший клиент и повторяет разговор.
Live saves вручную не редактировались. Не советовать продолжать зависший DialogManager
в том же клиентском процессе: ошибка уже нарушила его cinematic state.

## E1m4: порядок зона → бой → ящик и уже собранный ящик — 28 ноября, 16:34

После предыдущей правки пользователь сообщил: враги появились ТОЛЬКО после
открытия ящика, убийства не продолжили сюжет. Свежий лог подтвердил:
16:29:01 CsSceneInteractiveEventTrigger50052 default завершил q#5 и принял q#6;
16:29:20..25 CsSceneKillMonster70689/90/91; q#6 всё ещё Processing.
В world.json50052.is_collected=true действительно сохранено (проверено16:33).
Предыдущая привязка RequiredEnemyIds восстанавливала группу, но НЕ причину порядка.

Две причины:
1. ProcessAreaQuestStarts проверял лишь старт pending area-quests в миссиях с
default-entry, но НЕ ReachDestination уже активных quests. E1m4 не имеет такого
default, поэтому вход в исходные combat boxes50022/50035 не завершал q#5.
Его исходный OR с collected50052 срабатывал позже при открытии, только тогда
принимался q#6 и появлялись враги.
2. EvaluateInteractiveConditions использует снимок активных quests. Событие ящика
завершало q#5, но только что принятый q#6 на том же is_collected не перепроверялся.
Нового delta после убийств нет, ведь цель q#6 — припасы, не KillSpecificEnemy.

MissionManager.CurrentState разделяет эти механизмы: EvaluateCurrentMissionAreas
проверяет исходные rotated TriggerObserver.size/Scale/height для активных областей,
даже без default-entry; вызывается на принятом движении ЛИДЕРА и scene/quest sync.
EvaluateCurrentInteractiveState читает реальные уже гидратированные свойства
активных CheckInteractiveBool targets (включая CombineCondition) после раскрытия
требований. Это проверка существующих условий, не CompleteQuestDirect/выдача
фиктивных убийств. Сохранённый collected=true теперь законно удовлетворяет q#6
при загрузке, без повторного открытия и без повторной награды ящика.

187 тестов и оба внешних smoke прошли. Новые TCP regressions в HideoutEncounterTests:
движение моба не продвигает q#5; реальный вход лидера в боевую зону продвигает q#5
и отправляет трёх врагов ДО открытия ящика; реальные kill RPC сохраняют ожидание
припасов, открытие завершает q#6. Legacy saves q#5 И q#6 с collected=true и тремя
мёртвыми врагами восстанавливают переход без ScRewardToSceneBegin и воскрешения.
Остальные прежние тесты сохранены. Server build готов, Core не менялась.
Backup4files с SHA проверкой: AppData/Alicia/backups/before-hideout-order-20261128-163348.
Live saves вручную не редактировались. Пользователь сам нажимает Hot Reload и
перезаходит. Живая проверка исправленного порядка ещё требуется; текущий save
должен учесть фактически открытый ящик и продолжить сюжет без сброса.

## E1m4 q#6: скрытые бойцы у припасов — 28 ноября, 16:24

Пользователь прошёл после сюжетного ящика q#4 к q#6 и сообщил, что мобов нет.
Текущая точка map01_lv001 (149.92,113.04,303.85), q#6 ждёт
50052.is_collected=true; hidden q#4-1/q#5-1/q#5-2 — клиентские radio actions.
q#5 — исходный OR входа в ma_e1m4_landbreaker_fight/fight2 либо уже собранного
ящика. Ни KillSpecificEnemy, ни LevelScript spawn-связи для q#6 в клиентских
графах нет. Потому сбор требований по условиям не находил охрану.

Живой debug подтверждает 70689/70690/70691: defaultHide=true, visible=false,
dead=false. Они существуют в map01_lv001_lv_data_sub01: eny_0029_lbmob, level6,
позиции (135.973709,107.652931,293.8123), (135.932968,107.751129,296.4007),
(133.539764,107.846161,297.943665), рядом с ящиком50052 (133.05,107.632683,295.88).
Не путать с обычным патрулём70001 (70364/70338/70602), который уже visible.
Во всех поставленных lv_data scripts нет ссылок на эту скрытую тройку;
исходные clientActionMap q#5-1/q#5-2 содержат только radio_e1m4q5.

В каталоге q#6 теперь RequiredEnemyIds=[70689,70690,70691]. Это ЯВНО восстановленная
серверная привязка по скрытому кластеру в месте боя/цели, а не извлечённый
оригинальный server graph. Позиции/шаблоны/уровни взяты из оригинального lv_data.
GetRequiredEnemyIds добавляет такую конфигурацию только для Processing quest
в его сцене. Существующий общий reveal-путь проверяет IsEntityDead, поэтому
перезаход не воскрешает убитых. Не раскрывать глобально всех defaultHide enemies
по близости. Квест/условия/гайды не завершаются этим кодом; q#6 всё ещё ждёт
настоящего сбора ящика. Не добавляли выдуманную блокировку ящика/kill objective.

184 теста и оба smoke прошли. HideoutEncounterTests: нет раннего запуска на q#4,
нет запуска в чужой сцене, исходные координаты/level6 в реальных TCP пакетах,
q#6 остаётся pending; два повторных scene load сохраняют уже убитого70690 мёртвым.
Backup текущих четырёх save files с SHA проверкой:
AppData/Alicia/backups/before-hideout-enemies-20261128-162355.
Изменения только Server/data/tests, Core не менялась. Server DLL готова;
пользователь сам делает Hot Reload и перезаходит. Живой бой этой сборкой ещё
не подтверждён. Прохождение после q#4 подтверждено; Sanity160/160 на экране
пользователь отдельно ещё не подтверждал.

## E1m4 первый хайдаут и бесконечная Sanity — 28 ноября, 16:17

Пользователь подтвердил восстановленных NPC и продолжение после Вульфгарда.
Точка: q#4, map01_lv001, (210.38,115.47,314.19). Цель CheckInteractiveBool
50050.is_collected=true; это int_trchest_common_quest defaultHide=true в
(201.57,114.48,310.09), reward_doodad_quartz_sand. Открытый пользователем
Rift: Weapon Up D1 — другой, ресурсный объект; для текущего сюжета вход туда не нужен.
Tracking цели — позиция, а не actor ящика, поэтому одно восстановление Tracking
не раскрывает его. MissionManager.Tracking теперь рекурсивно собирает точные
CheckInteractiveBool targets в текущей сцене (включая CombineCondition) и раскрывает
существующие интерактивы. Условия не выполняет; квест проходит через реальное
открытие ящика и штатный HandleChestOpen/ProcessInteractivePropertyChanged.

Пользователь разрешил бесконечную Sanity для разработки. Причина 0/0: сервер
вообще не отправлял ScSyncFullDungeonStatus. Добавлены точные Core контракты
306 ScSyncFullDungeonStatus, 304 ScSyncStamina и 375 CsDungeonRecoverAp по proto_reference.
DungeonConst.json: initStaminaLimit160, maxStaminaLimit300, apRecoverValue40,
recoverApItemId item_ap_supply_nlt, staminaRecoverDuration540. Загружается типизированно.
Текущая политика намеренно только бесконечная: всегда полный базовый запас160/160,
nextRecoverTime0, recovery не тратит сироп, не пишет фиктивный item_ap в wallet.
375 отвечает304 с исходным UpSeqId. PassedDungeonIds не выдумываются.
Это синхронизация Sanity, НЕ реализация полного lifecycle ресурсных Rift:
CsEnterDungeon/Restart/Leave/Reward/End по-прежнему не реализованы. Не заявлять,
что вход/бой/награды Rift проверены или работают после одного исправления160/160.
Нормальный расход/регенерация/сохранение stamina также пока не реализованы, потому
что пользователь разрешил бесконечный режим. Привязать эту политику к будущим
реальным обработчикам расхода, когда появится dungeon lifecycle.

181 тест и оба внешних smoke прошли. Новые TCP tests проверяют полный stamina
sync, безопасные повторные recovery даже при ulong.MaxValue (без списаний/overflow),
исходный UpSeqId, раскрытие50050 и ожидание настоящего открытия перед q#5.
Пользователь закрыл игру И Alicia; full solution build0 warnings/errors завершён.
Core в App output и Core/bin совпадают SHA256
7C21B10B4F153CA2314DE59AC85377CDC1E9CEA22C4313F8763B72DA0438376A.
Alicia запущена заново, игру запускает пользователь. Старый Hot Reload для этой
Core-сборки НЕ использовать. Backup всего UID: AppData/Alicia/backups/before-sanity-hideout-20261128-161714.
Live saves вручную не менялись. Отображение160/160 и сюжетный ящик требуют
следующей живой проверки. Клиентская DLL локализации/диагностика не менялась.

## Общие сюжетные NPC и E1m4 Вульфгард — 28 ноября, 16:07

Пользователь подтвердил переход после письма к E1m4; новая точка UID000000001,
map01_lv001, q#3-2 CheckTalkFinish dlg_e1m4q15, позиция (179.83,112.65,379.27).
Маркер есть, Вульфгарда нет. Он УЖЕ существует в оригинальном lv_data_submission_e1m4:
actor50037 npc_0014_wolfgd_g01_i001, defaultHide=true, (173.536,113.373795,380.7).
NpcTable задаёт slctr_npc_e1m4_wolfgd. Начальные q#0/q#1 E1m4 аналогично отслеживают
actor50034 npc_1001_andrew_g01_i001. Поэтому пользователь мог идти по точкам после
письма, но не видел NPC. Не добавлять синтетические координаты или отдельные
Wulfgard/Andrew-правила: исходные NPCTrackingInfo прежде отсутствовали в каталоге.

Восстановлен tracking из ВСЕХ доступных оригинальных mission assets (139 миссий,
1135 quests, 924 objectives): 270 EntityTrackingInfo, 94 NPCTrackingInfo,
53 PosTrackingInfo. Существующие условия/награды/порядок/локальные поля сохранены.
Semantic diff с HEAD после исключения Tracking содержит ТОЛЬКО прежние три поля
CompletionDialogId q140, CharacterRewardIds q9 и CompletionQuestId E1m3.
Повторный импорт: changed=0. Каталог существенно вырос именно за счёт исходного tracking.

Инструмент tools/Alicia.Inspect/Restore-MissionTracking.cjs и MISSION_TRACKING.md
делают восстановление повторяемым: исходные MonoBehaviour JSON + raw .tail,
проверка layouts/числа objectives, dry-run по умолчанию, atomic --write. Нужны
экспорты исходных assets; это не native DLL и не live saves. Текущие временные
экспорты: %TEMP%/AliciaRelayGuideInspect/bin/Debug/net9.0. Все mission bundle names
получены из extracted/Build/Bundles/Windows/main.json, 140 assets; 139 совпадают
с каталогом. Отсутствующие source-файлы остаются неизменными.

MissionManager.Tracking теперь разрешает quest через его реально принятую миссию,
а не по предположению о формате _q#: есть factory #30/#q2 и side _q2_1.
Раскрываются только tracking entities Processing quests текущей сцены. Условия
разговоров остаются незавершёнными до настоящего CsFinishDialog. Общий путь уже
вызывается на переходе квеста и при загрузке сцены. Скриптовые HideEntity/ShowEntity
остаются в силе; это не безусловное раскрытие всех NPC всех карт.

93 NPC references имеют точные акторы в поставленных lv_data. Одна исходная ссылка
mission_sid_e2m9_q#1 -> npc_2025_richard_g01_i001 (map01_lv006) не имеет актора;
не подставлять похожего NPC или выдуманную позицию. Такие неполные исходные данные
и неописанные tracking-ом участники cutscenes требуют отдельного разбора графов.

179 тестов и оба smoke прошли, Server build 0 warnings/errors. StoryNpcTrackingTests
проверяет все 94 NPC references (93 resolves + 1 известный missing), нестандартные
quest IDs, правильную сцену и реальные TCP actor50034/50037 без завершения квеста.
Backup текущих missions/inventory/world/level_scripts, SHA копий проверен:
AppData/Alicia/backups/before-global-npc-tracking-20261128-160706.
Live saves вручную не менялись, диагностика не устанавливалась. Сборка готова,
пользователь сам нажимает Hot Reload и перезаходит; Вульфгард ещё ждёт живой проверки.

## E1m3: письмо Перлики и финальный q#13 — 28 ноября, 15:54

Пользователь подтвердил успешное продолжение после исправления default/маркеров:
реальный клиент дошёл через разговор с Эндрю до полноэкранного письма Перлики.
Свежий лог: dlg_e1m3q12 завершён 15:48:59; q#12 принят и ЗАВЕРШЁН сервером за
11 мс, затем q#13 навсегда остался Processing без целей (hidden q#8.2 тоже active).

Исходный LevelScript10007: OnScriptStart -> If !isDone -> ShowUIReadingPopPanel
text_e1m3_1 -> PlayRadio radio_e1m3q11_001 -> WaitForSeconds3 -> SetBool isDone=true.
Сервер раньше проходил ShowUIReadingPopPanel как неизвестный no-op и короткое
ожидание мгновенно, публикуя isDone до выполнения клиентом цепочки. Теперь этот
узел, как диалог/cutscene, останавливает серверный обход; ждём настоящий клиентский
CsSceneUpdateLevelScriptProperty(10007,isDone=true). Чтение/радио не отключены.

Исходный questDic q#13: AutoSucceed=true, 0 objectives, без clientActionMap entry.
Добавлено явное CompletionQuestId=mission_mai_e1m3_q#13 на миссию. Это восстановленная
серверная связь финала, а не новое поле, извлечённое из клиентского mission asset:
серверного action graph в клиентском asset нет. Она не даёт ошибочно пройти поздние
несортированные ветки q#7.5/q#2.5/q#8.5 после финала. ReconcileTerminalQuests применим
только к явно указанному уже принятому, видимому, autoSucceed zero-objective этапу.
Никаких обычных целей/гайдов/диалогов он не выполняет. При q#12 остаётся ожидание
клиентского isDone; q#13 завершает E1m3, выдаёт reward_mission_main_e1m3 один раз,
принимает E1m4. В старом save с уже принятым q#13 тот же механизм срабатывает после
ScSelfSceneInfo через SyncActiveQuestRequirements, с нормальными пакетами и наградой.

175 тестов и оба внешних smoke прошли. Новые WarehouseLetterTests: реальная graph
не устанавливает isDone до клиента; TCP fresh q#12 ждёт свойства, legacy q#13
восстанавливается после scene load, повторный isDone не выдаёт награду снова.
Backup с проверкой SHA копий: AppData/Alicia/backups/before-warehouse-terminal-20261128-155422
(missions, inventory, world, level_scripts). Live saves вручную не менялись.
Исходная ext.dll остаётся восстановленной, диагностика выключена. Server DLL
собрана; Hot Reload и вход выполняет пользователь. Новый переход ещё не подтверждён
на живом клиенте.

## E1m3: native-причина пустой цели подтверждена — 28 ноября, 15:44

Предыдущей отправки tracking actors оказалось недостаточно: пользователь подтвердил
пустой HUD; свежий сервер находился на q#7, а не на следующем q#8. Нажатие N
не восстанавливало строку цели. Из клиентского native capture 1795873239016:
MissionSystem.GetProcessingQuestId RVA22C9DF0 перечисляет cntQuests (+70),
возвращает ПЕРВЫЙ questState=2 (+18) того же missionId с QuestInfo.isHidden=false
(+50); число objectives не проверяется. Capture1795873288084 подтверждает поля
QuestInfo и обработчики Handle_QuestStateUpdate RVA22CB260 / SucceedQuest22D0F90.
Пустой видимый default оставался Processing и перехватывал выбор после прошлого
подэтапа. Поэтому более ранний marker мог работать после reload (порядок dictionary),
а при переходе пропадали и строка цели, и маркер.

MissionManager.AreaStarts теперь завершает ТОЛЬКО autoSucceed, zero-objective,
TriggerReason4 default-entry после фактического принятия конкретного видимого
этапа. Нет вызова TryAdvance, наград, выполнения условий настоящих этапов.
До входа в исходную зону entry остаётся Processing; скрытый radio-entry его
не погашает. LoadFromSave восстанавливает тот же инвариант для старых сохранений,
где default и конкретный этап уже активны одновременно. q#7 остаётся незавершённым
до выключения излучателя. Предыдущую инструкцию сохранять default Processing
параллельно сюжетному этапу считать ОШИБОЧНОЙ и не восстанавливать.

171 тест и оба внешних smoke прошли; Server DLL собрана. Новая регрессия проверяет
legacy default + q#5.5 -> q#7, единственный видимый Processing и сохранение
неисполненного условия q#7. WarehouseAreaStartTests обновлены на правильный lifecycle.
После закрытия игры в 15:44 исходная ext.dll 108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD
восстановлена и SHA проверен; диагностические targets архивированы в binding rollback,
прежние targets возвращены. Backup: AppData/Alicia/backups/before-mission-entry-20261128-154455.
Live saves вручную не редактировались. Пользователь сам нажмёт Hot Reload и запустит
игру; UI не автоматизировать. Отображение цели этой сборкой ещё требует живой проверки.

## E1m3: пропавшие маркеры и разговор после оружия — 28 ноября

Пользователь подтвердил получение/появление Чэнь и прохождение team/weapon guides.
В предыдущем живом прогоне сервер дошёл до q#11 после guide_weapon (15:18:36),
но HUD был без цели. Затем пользователь сам загрузил раннее сохранение для
повторения: q#7 и два персонажа в 15:24 — это не потеря прогресса сервером.

Доказанная причина первого пропавшего маркера: q#8 ReachDestination использует
doorFront01, а его исходный EntityTrackingInfo ссылается на ДРУГОЙ объект 10044,
doorFront01forInfo, defaultHide=true. Прежний сервер раскрывал только условие
завершения и игнорировал tracking references. В каталог восстановлены все 14
непустых tracking lists E1m3 из оригинального managed-reference tail
mission_mai_e1m3 (bundle 8e153e7167.ab): scene/type/entity/NPC/position/radius.
NPCTrackingInfo q#10/q#11 указывает npc_0001_andrew_g01_i002 (actor 10012),
который тоже defaultHide. NpcTable задаёт slctr_npc_e1m3_andrew; оригинальный
selector e852c49a8c.ab содержит dlg_e1m3q12 и CheckQuestState q#11.
Это ручной разговор с Эндрю; начало клиентского action q#11 — музыка, не диалог.

QuestTrackingDefinition и MissionManager.Tracking раскрывают точные существующие
акторы только processing quests в совпадающей сцене. PosTrackingInfo остаётся
клиентским; он не создаёт синтетические объекты. Общий CollectMissionRequiredEntityIds
применяет это при переходе этапа и входе в сцену. Условия квестов не менялись.
Также удалены повторные ScMissionStateUpdate(Processing) при каждом завершении
подэтапа: MissionHudCtrl.OnMissionStateChange трактует их как New Mission.
Пакеты состояния миссии сохраняются при реальном принятии/завершении миссии.

170 тестов и оба внешних smoke прошли, Server build без ошибок/предупреждений.
Новые TCP regressions проверяют 10044 после реального выключения излучателя,
отсутствие повторного принятия миссии, NPC 10012 при reload q#11 и сохранение
ожидания настоящего dlg_e1m3q12. Живое отображение после этой сборки ещё не
подтверждено. Hot Reload выполняет пользователь; агент UI не нажимал и live saves
не редактировал. Для проверки загрузить сборку вручную и заново войти в сцену.

## Справочник копируется ЦЕЛИКОМ — 28 ноября

Последний явный запрос пользователя: «ВЕСЬ глосарий и ВСЕ карточки», без
фильтра по тексту. Кнопка «Карточки + глоссарий» вызывает BuildFullContext:
все сохранённые карточки с полным телом, все термины/алиасы/примечания и
сохранённые общие правила. Выбор раздела, галочка PendingOnly и предыдущие
копирования не влияют на содержимое справочника. Удалены referenceScope и
его обновления при копировании оригинала/перепроверки. Подсказки и счётчики
UI обновлены. Старый фильтруемый BuildContext оставлен как legacy API.

157 тестов прошли, full build без ошибок/предупреждений. Alicia была закрыта,
приложение обновлено и открыто без дополнительного запроса. Все файлы
reference-data, translations.json и cn-txt-mapping.json побайтово сохранены.

## Копирование для перепроверки CN/RU — 28 ноября

Кнопка «Перепроверка» копирует сохранённые переводы всего выбранного раздела,
включая скрытые галочкой PendingOnly. ПКМ по кнопке -> «Перепроверить выделенное»
берёт выделенные строки. Непереведённые и активные NotRequired не копируются.
ЯВНОЕ УТОЧНЕНИЕ ПОЛЬЗОВАТЕЛЯ: никаких инструкций, промптов, меток CN/RU или
пояснений в буфере. Только `#123 китайский текст`, ниже `#123 русский текст`,
пустая строка между парами. Несколько сохранённых вариантов выводятся отдельными
русскими строками с тем же номером; не склеиваются в выдуманную строку через /.

ChineseReviewExchange использует обычный CopyRows для выделения тех же
постоянных номеров/правил дублей, затем читает реальный сохранённый RU из базы.
Сценовые заголовки и говорящие в review-буфер не добавляются. Обычный ответ
`#номер исправленный русский` принимается существующим differential clipboard
импортом: пропущенные номера не меняют сохранённое. Исходный двойной review-блок
сам не является патчем для приёма. Scope справочника обновляется по копированию.

156 тестов прошли, full build без ошибок/предупреждений. Alicia уже была закрыта;
обновлена и открыта без дополнительного запроса. translations.json и numerical
mapping до/после совпали побайтово. Игровой словарь не переустанавливался.

## Clipboard: Markdown escapes, двоеточия реплики и полные ошибки — 28 ноября

Пользователь прислал #13160 без говорящего с `<@qu.key>...\</>` и двоеточиями
внутри предложения. Причины отказа: строгий Unescape не принимал `\<`, а
первое двоеточие могло отрезать начало реплики как будто это имя. Clipboard
теперь допускает Markdown-экранирование пунктуации; TXT-файлы остаются строгими.
Перед двоеточием длинный фрагмент/разметка/пунктуация предложения сохраняются
как текст, а не имя. Точное исходное имя и обычные короткие переведённые имена
по-прежнему распознаются. Это эвристика неоднозначного необязательного имени;
не считать её полноценным распознаванием имён во всех языках.

Защищённые теги/параметры проверяются после декодирования; потеря разметки
остаётся ошибкой. Неизвестный escape показывает саму последовательность.
Колонка «Изменение» в preview теперь шире, переносит Status и имеет tooltip
с полным текстом ошибки. Ответ пользователя автоматически не импортировали.

153 теста прошли, full build без ошибок/предупреждений. Alicia обновлена и
открыта после закрытия пользователем. translations.json и cn-txt-mapping.json
до/после совпали побайтово. Предыдущий фильтр/копирование также установлены.

## Непереведённое фильтруется по строкам; список копирует только незавершённое — 28 ноября

Новый явный запрос пользователя заменяет прежнее поведение «показывать всю
незавершённую сцену». При PendingOnly сюжет фильтруется по NeedsTranslation
так же, как остальные категории: готовые и NotRequired скрыты; частичные,
устаревшие и конфликтующие остаются. Без PendingOnly сюжетный поиск по-прежнему
показывает целые подходящие сцены. Исходные сцены/файлы/порядок/номера не меняются.

«Копировать список» всегда отбирает NeedsTranslation из видимого списка,
независимо от галочки. Если незавершённых нет, сообщает об этом и не меняет
буфер. «Копировать выделенное» остаётся явным способом скопировать готовые
строки. Scope справочника соответствует реально скопированным строкам.
Обновлён tooltip. GUI собран и установлен без ошибок и предупреждений;
переводы и постоянные номера при обновлении не менялись.

## Имя говорящего необязательно во вставке UI — 28 ноября

По запросу пользователя clipboard принимает `#123 Перевод` и для строк с
известным говорящим. TranslationPayload больше не требует двоеточия в ответе
без имени. Старый `#123 Имя: Перевод` (в том числе переведённое имя) поддержан;
двоеточия после разделителя имени остаются частью перевода. Идентичность —
постоянный номер. Проверки актуальности CN, токенов и конфликтов сохранены;
строгий файловый импорт не изменён. Подсказки UI обновлены.

152 теста прошли, full build без ошибок/предупреждений. Пользователь закрыл
Alicia после просьбы сохранить текст ответа; приложение пересобрано и открыто.
translations.json и cn-txt-mapping.json до/после совпали побайтово. Сам ответ
нейронки агент не импортировал: пользователь повторно вставит его в редактор.

## EN → RU и переключатель ru/en подтверждены, фиксируем в Git — 28 ноября

Пользователь сообщил «всё работает» и запросил commit/push/завершение.
Текущий runtime status процесса 22044 показывает Mode=en, EngineLanguage=Unchanged,
SourceOverride=false, TranslationEnabled=false, Hits=0, Error пустой; словарь
загружен с 7554 ID, оба key/getter hooks активны. Это соответствует проверке
английского режима без русских подстановок. Пользователь подтвердил работу
итогового решения; ожидания теста ниже читать как историю.

Проверенный EN-runtime путь теперь используется обычной CLI командой install
для CN каталога. install-en-test сохранена как совместимый явный тестовый вход,
выбирающий ru. Обычный install сохраняет существующий выбор ru/en и создаёт ru
только при отсутствии настроек. Chinese-only workflow редактора неизменен.
Не возвращать CN runtime snapshot в обычную установку; статический старый
BuildSnapshot оставлен для совместимости legacy API/tests.

Рабочие словари/исходники, настройки языка, реестр и переводческая база при
финальной фиксации не меняются. Коммитить только исходники, тесты и документацию.
Нативная часть зафиксирована в Alicia.Patch:
0453ac0022df36e7c57b47ca6c0d16530858a409. Финальная проверка: 151 .NET-тест,
4 Rust-теста прошли, CLI собран без ошибок и предупреждений.

## ТЕСТ: английский клиент, переводчик CN, словарь EN → RU — 28 ноября

Последний запрос пользователя заменяет прежний CN-runtime pipeline: не
переключать клиент на китайский. Редактор, китайские оригиналы, постоянные
номера, справочник и пользовательские переводы остаются без изменений.
EnglishTranslationBridge читает настоящую I18nTextTable_EN.json и связывает
готовый RU с EN по точному игровому ID. По одинаковому CN допускается прежнее
однозначное распространение. Токены/разметка EN сравниваются с RU: несовпадение
пропускается. Конфликтующие и частично покрытые дубли EN используют ById;
ByText содержит только полностью однозначные точные EN → RU пары.

Экспериментальная установка: Alicia.TextCatalog install-en-test. Обычный install
пока исторический CN-путь; до подтверждения теста использовать именно новый
явный install-en-test, без повторного импорта/сброса базы. Его русский словарь
сейчас имеет 7554 ById и 2816 ByText, missing EN=0, skipped formatting=8,
ambiguous text groups=117 (они обслуживаются по ID). Трансляторские записи
при построении и установке не меняются. 151 .NET-тест и 4 Rust-теста прошли.

Из native убраны модули language/source_table и их вызовы. Нет SwitchEnvLang,
GetEnvLang hooks, CN source override или prototype string replacements.
mode.rs читает Client/alicia_language.json с Mode=ru/en, включает/выключает
только русский словарь. Alicia сохраняет этот выбор атомарно; старый
TranslationEnabled читается для совместимости. Mode en всегда отключает
подмену, Mode ru включает. Настройка читается при запуске игры.

Выяснена причина оставшегося китайского: настоящий game PlayerPrefs
HKCU/Software/Hypergryph/Endfield_TAlpha, PLDK_curI18nEnvType_h2487544166,
DWORD=0 (CN). При закрытой игре значение сохранено и возвращено в 1 (EN).
Это однократный возврат настроек игры, системная локаль Windows не менялась.
Скриптом Restore-LocaleTest восстановлен исходный version.dll SHA256
7B4DECA1566AA25BF61B2D8F7EEC3E6E514E8AEBE242B7EE995E454777A856A9.

Бэкап перед тестом: localization-workspace/backups/before-en-bridge-20261128-102521
(старые DLL, словари, language config и game-text-language.json с прежним
значением реестра). Новый ext.dll SHA256 во всех четырёх копиях:
108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD.
Full build успешен без ошибок/предупреждений, translations.json побайтово
сохранён. Выбран Mode=ru. Агент игру не запускал; живой тест ещё впереди.
Старые статусы CN/EnvLang ниже исторические; новый language_status содержит
Mode, EngineLanguage=Unchanged, SourceOverride=false и новый PID.

## Выбор Русский / English в Alicia — 28 ноября

Над кнопками сервера добавлен ComboBox «Язык игры», GameLanguageViewModel.
Он читает/атомарно сохраняет Client/alicia_language.json через
ClientLanguagePreferences, без загрузки каталога и без импорта/установки перевода.
Выбор сохраняется сразу и применяется при следующем запуске игры. При ошибке
записи возвращается предыдущий выбор. Старый файл настроек перед изменением
сохраняется в Client/language-backups/<guid>.json. Словари и база не меняются.

Русский: TextLanguage=ChineseSimplified, TranslationEnabled=true. English:
TextLanguage=English, TranslationEnabled=false. Native language.rs распознаёт
EN по имени enum, вызывает SwitchEnvLang на Update и проверяет реальный getter.
Режим English отключает translate_id/translate_text и prototype UI replacements;
Chinese source routing разрешён только при явно выбранном русском режиме.
Настройка загружается один раз на процесс, поэтому после изменения нужен новый
запуск игры. Status содержит Requested и TranslationEnabled соответственно.
Default остаётся совместимым старым режимом; отсутствие TranslationEnabled
означает true, но явный English всегда отключает перевод даже при true в файле.

Пользователь закрыл Alicia. Full build без ошибок/предупреждений, 148 .NET-
и 8 Rust-тестов прошли. CLI install обновил native patch, hashes Client/release/
App bundle/CLI bundle совпали:
4634C7751FAF538E2D991DA02872BC97001A758B641EA4412C07F8432EBFDF9F.
translations.json, alicia_ru.json, текущая настройка языка и version.dll не
изменились. Сохранён текущий русский режим. Новый переключатель/English режим
в самой игре пользователь ещё не проверял. Игру агент не запускал.

## CN → RU подтверждён в игре — 28 ноября

Пользователь сообщил «работает» и запросил commit/push. Свежие статусы одного
процесса 21568: EnvLang=CN(0), Phase=Confirmed; Chinese sources Loaded=true,
Entries=17140, Requests=299, Matches=287; русский словарь Loaded=true,
KeyHook=true, GetterHook=true, Hits=725, Error пустой. Непокрытые обращения
содержали пустой ID; они остаются на исходном пути. Считать ожидание проверки
ниже историческим: видимый результат текущей версии подтверждён пользователем.

При первой CN-установке CLI создаёт alicia_language.json с ChineseSimplified,
если настройки ещё нет. Существующую настройку (включая Default) сохраняет.
Ресурс CN, русские пары и настройка имеют отдельные файлы и резервные копии.
Рабочую базу, переводы, игровые файлы и backups не коммитить. Изменения
локализации сохраняются отдельно в репозиториях Alicia и Alicia.Patch.
Нативная часть: Alicia.Patch commit 542842f536d1912ebcd4e7dbc5d10cb52f451aaa
(Load Chinese source tables for Russian localization). Перед установкой
собирать этот патч release, затем CLI/App, чтобы bundled ext.dll совпадал.
Перед фиксацией повторно прошли 145 .NET- и 8 Rust-тестов; App собрана
в отдельную временную папку без замены запущенного GUI, ошибок/предупреждений 0.

## EnvLang сменился, текст остался EN: добавлен ресурс CN по ID — 28 ноября

Пользователь проверил предыдущий патч: текст английский. Свежий статус процесса
22424 подтвердил Before=EN(1), After=CN(0), SwitchCalled=true; Hits=0. Значит,
успешный getter не доказывает смену фактически выдаваемого текста. Не выдавать
тот статус Confirmed за успешную визуальную локализацию.

Добавлен отдельный Client/alicia_cn.json: Version=1, ById содержит китайские
ОРИГИНАЛЫ из CN каталога (17140 ID), без русских переводов. CLI install формирует
и резервирует его независимо от alicia_ru.json. В русском словаре по-прежнему
ById пуст, только 2954 точных CN -> RU пары. Исходные EN строки не используются
для подбора переводов. Непереведённые и «Не требует перевода» получают CN оригинал.

В нативных хуках GetText(I18nText) и I18nText.get_text новый source_table ищет
CN по точному get_id, затем пропускает CN через обычный переводчик. Это включено
лишь после успешного SwitchEnvLang и пока настоящий getter продолжает возвращать
выбранный CN; getter не подменяется, EN режим не перехватывается. Неизвестные
ID остаются на исходном пути. Если игра сбросит язык, Update перепроверяет его
раз в 120 кадров; общий лимит переключений три. Источник подхватывает атомарные
обновления и удерживает последнюю валидную версию при повреждении нового файла.
Client/alicia_cn_status.json показывает PID/Entries/Requests/Matches/Error и
первые 12 неизвестных ID; смотреть вместе с language_status и Hits перевода.

Новая версия установлена при закрытой игре. SHA256 Client/release/App bundle/
CLI bundle: EC0873BA6EFCFE63BBD8547E445B0DFB52A90D888FBD3393ACA0CBC6F14BCE06.
Бэкап: localization-workspace/backups/client-install-20261128-080304-5560594.
translations.json, alicia_ru.json и version.dll до/после совпали побайтово.
Восемь Rust-тестов, 145 .NET-тестов и CLI build без ошибок/предупреждений.
App оставалась запущена; её DLL не заменяли, обновили только native bundle.
Новую версию пользователь ещё не проверил. Запуск обычный, без locale-test BAT.

## Прямое переключение EnvLang установлено, ждёт запуска — 28 ноября

Новый модуль Patch Client/src/modules/i18n/language.rs использует штатный
I18nUtils.SwitchEnvLang(EnvLang). Число китайского значения определяет при
запуске из Int32 enum по имени; неизвестные/неоднозначные варианты не угадывает.
Вызов на Unity main thread через GameApp.Update после первого text lookup;
после вызова проверяет curEnvLang. Максимум три попытки через 120 Update.
Не перехватывает getter языка и не трогает isOversea/аудио/системную локаль.

Client/alicia_language.json содержит TextLanguage=ChineseSimplified. Default
или отсутствие файла отключает прямое переключение после перезапуска игры.
Новый Client/alicia_language_status.json появится при следующем запуске:
PID, Phase, EnumValues, Before/Target/After, SwitchCalled, Error.
Confirmed подтверждает только curEnvLang; отображение пользователь проверяет.

Пять Rust-тестов и сборка release успешны. CLI install завершился при закрытой
игре: 2954 CN-подстановки, translations.json и alicia_ru.json побайтово не
изменились, version.dll сохранён. Native SHA256 во всех четырёх копиях:
D7BAABD2FECCFF23F25D66E27CA261E47B4BAF4346145C9E1A33B41F5499EE99.
Бэкап: localization-workspace/backups/before-env-language-20261128-095748.
CLI пересобран; App bundle ext.dll обновлён без замены запущенной App DLL.

К этому моменту пользователь вручную установил тестовый version.dll (SHA256
9ED8EB968DB9BFE414DEF264E694E7BE05B3DD6FAD1001CD433B820EF9E81E72),
есть Proxy Loader/locale-test-install.json. Старую запись «НЕ установлен» ниже
читать как историческую. Для проверки нового EnvLang запускать игру обычно,
без START_GAME_ZH_TEST.bat / ALICIA_LOCALE_TEST. Игру агент не запускал;
не утверждать, что смена таблиц и русский текст уже проверены в клиенте.

## Эксперимент с локалью подготовлен, НЕ установлен — 28 ноября

Пользователь разрешил проверить подмену локали только для процесса игры.
В Proxy Loader добавлен opt-in ALICIA_LOCALE_TEST=zh-CN: перехват 10 Win32
locale/language getters до загрузки ext.dll, счётчики в alicia_locale_test.log.
Обычный запуск без флага не ставит хуки. Реестр/Windows/словарь не меняются.
Два Rust-теста и реальная загрузка release DLL в отдельном probe-процессе
прошли: без флага en-US/0x0409, с флагом zh-CN/0x0804. Игру не запускали.

Автоматическая замена Client/version.dll была отклонена инструментом:
blocked by policy, без подробной причины. Команда не исполнялась; клиентский
loader остаётся исходным. Не утверждать, что эксперимент уже установлен.
Для явного ручного запуска подготовлены INSTALL_GAME_LOCALE_TEST.bat,
START_GAME_ZH_TEST.bat и RESTORE_GAME_LOCALE_TEST.bat в корне workspace.
Install/Restore скрипты Proxy Loader проверяют hashes и сохраняют оригинал
под localization-workspace/backups/locale-test-*. Манифест создаётся лишь
при ручной установке. Проверка реального выбора языка игры ещё впереди.

## Текущий CN → RU установлен для ручной проверки — 28 ноября

По явному запросу пользователя выполнен CLI install: Client/alicia_ru.json
содержит 2954 точных CN → RU подстановки, ById пуст. translations.json не
изменился (SHA256 до/после совпал). version.dll, ru_font.ttf, uid.txt сохранены.
SHA256 ext.dll в клиенте, release и обеих сборках App/CLI совпадает:
D08B229F6DF6DEAFA22AE05BA1DC252D2C55E74684C07CD74A539018F89CFC9F.
Предыдущий словарь сохранён в backups/client-install-*. Игра при установке
была закрыта; её запуск и проверку отображения выполняет пользователь.
Нужен китайский язык текста клиента. Живой результат этого набора пока
не подтверждён; не принимать старый runtime status за новую проверку.

## Явная отметка «Не требует перевода» — 28 ноября

В панели списка добавлены «Не требует перевода» и «Снять отметку» для
выделенных строк (Ctrl/Shift). TranslationCompletion применяет действие ко
всем точным оригиналам со всеми ID. Отметка хранится как NotRequiredHash
в TranslationRecord; учитывается в общем/групповом прогрессе и фильтрах,
но не создаёт строк в игровом словаре. После изменения оригинала отметка
требует повторной проверки. Старые базы не требуют миграции.

Существующий перевод, его OriginalHash и происхождение сохраняются при
установке/снятии отметки. Приём настоящего перевода снимает отметку даже
при совпадении текста с сохранённым переводом. Пропуск строки в ответе
или возврат оригинала отметку не меняет. Сохранение и backups используют
обычный атомарный SaveTranslations. Рабочая база при разработке не менялась.
144 теста прошли; полная сборка без ошибок и предупреждений.

## Сюжет по заданиям и графам — 28 ноября, TXT layout 105

StorySequenceOrganizer собирает каждую SectionKey целиком из прежних пакетов.
Порядок заданий берётся из missions_catalog.json / OrderIndex, точные связи
диалогов — из ссылок заданий. Привязка по имени остаётся явно обозначенным
предположением; между диалогами одного задания точная очередность не доказана.
Неустановленные связи, подземелья и тестовые диалоги выделены отдельно.
DialogFlowOrder размещает общий узел после всех альтернативных веток.
Циклические диалоги имеют стабильный обход, а не доказанную хронологию.

Повторы сюжетных реплик сохраняются в UI/clipboard ради целой сцены; вне
сюжета точные CN-дубли по-прежнему объединяются. Имена/подписи идут в конце
сцены. Копирование добавляет === Сцена / Выбор / Альтернативная ветка /
Общее продолжение ===; оба импорта игнорируют такие заголовки. Старые номера
и ответы без заголовков поддерживаются. Поиск/фильтр незавершённых показывает
целую подходящую сцену. Сюжетные пакеты не перемещаются вниз по прогрессу.

Рабочая база: 55 пакетов, 18 сюжетных; разделённых сцен 0, потерянных occurrence
IDs 0. Бэкап: localization-workspace/backups/before-story-order-20261128-092510.
translations.json совпал с бэкапом побайтово. Проверочный импорт всех 55 новых
TXT в отдельную временную базу: 17321 оригинал пропущен, 0 переводов,
0 ошибок и конфликтов. 139 тестов прошли; полная сборка без предупреждений
и ошибок. Игру не запускали и перевод автоматически не устанавливали.

## Неизвестный говорящий без 旁白 — 28 ноября

По запросу пользователя placeholder 旁白 больше не показывается и не копируется.
Новый формат неизвестного говорящего: `#123 Текст`; известного — `#123 Имя: Текст`.
Каталог очищен от placeholder в Speaker, UI и glossary scope тоже его скрывают.
Legacy Speaker=旁白 остаётся только внутри старых numerical identities/mappings,
чтобы номера не изменились. Новый TXT layout 104. Clipboard и файловый импорт
принимают и безымянные строки, и старый префикс 旁白:; двоеточие внутри настоящего
безымянного текста («Примечание: ...») не отбрасывает начало перевода.

Рабочие 60 TXT обновлены: 0 экспортируемых префиксов 旁白. Номера проверены
относительно бэкапа, translations.json совпадает побайтово. Бэкап:
localization-workspace/backups/before-no-narrator-20261128-034835.
136 тестов прошли; full build без ошибок/предупреждений.

## Дополнительно разбиты архив и строки без контекста — 28 ноября

По явному запросу пользователя разрешено дробить oversized-разделы категорий
«Архив и документы» и «Без установленного контекста» по 300 уникальных CN.
SplitReferenceSections затрагивает только пакеты >300; меньшие разделы сохраняют
имена/ID/положение. Повторы и aliases одного оригинала остаются в одной части.
Сюжетные сценки и остальные категории не меняются. TXT layout теперь 103.

Рабочий результат: «Архив и документы — 03» 490 → 300 + 190;
«Без установленного контекста — 01» 635 → 300 + 168 + 167 (малый хвост
перераспределён между двумя последними частями). Всего 60 разделов.
Бэкап: localization-workspace/backups/before-reference-parts-20261128-033413.
Номера clipboard, переводы и справочник сохраняются, исходные mappings/history
не сбрасываются. 134 теста прошли; full build без ошибок и предупреждений.

## Интерфейс разбит по 300 уникальных строк — 28 ноября

Пользователь явно разрешил дробить большой раздел «Интерфейс»; запрет дробить
сюжетные сценки сохраняется. ChineseCatalog.SplitInterface собирает одинаковые
китайские оригиналы со всеми их ID/использованиями в одну часть и ограничивает
каждую часть 300 уникальными строками. Остаток меньше 100 перераспределяется
между двумя последними частями. UI и TXT интерфейса показывают точные дубли
один раз. Полные occurrence-данные остаются в каталоге.

Рабочая база обновлена до TXT layout 102: 10 интерфейсных частей — 9 по 300,
последняя на 103 уникальные строки; всего 57 разделов. Уже организованные CN
каталоги мигрируют только интерфейс, без пересборки/перестановки других сцен.
Числовые идентичности берутся из прежней карты, история старых файлов остаётся.
Бэкап: localization-workspace/backups/before-interface-300-20261128-032538.
В тестах проверены все occurrence IDs, номера clipboard, сохранённые переводы,
стайлгид/карточки и неизменная сцена на 450 строк. Полная сборка успешна без
предупреждений; 132 теста прошли. GUI/игра автоматически не запускались.

## Стайлгид, все карточки и глоссарий по тексту — 28 ноября

Последнее требование пользователя: карточки НУЖНЫ и всегда копируются ВСЕ.
Только глоссарий фильтруется по наличию термина/алиаса в выбранном китайском
исходнике или имени говорящего. Это правило заменяет промежуточную реплику
об отказе от карточек. Изучены parser/patch/slicer/styleguide Mimori из
E:/Projects/Sonoko (исходники Sonoko не менялись).

В Alicia добавлена вкладка «Стайлгид» с «Правила», «Карточки», «Глоссарий»,
«Патч». Отдельная кнопка «Карточки + глоссарий» копирует сохранённые общие
правила и все карточки целиком, затем только подходящие термины/алиасы.
Область поиска — последний скопированный набор оригинальных строк; если
оригиналы ещё не копировали — текущий список. При нуле совпадений глоссарий
вообще не включается. Для ASCII-терминов учитываются границы слова; строки
не склеиваются для поиска. Это контекст переводчика, не runtime replacement.

DSL по образцу Mimori: секции [glossary], [cards], [style]; + добавляет,
+= дополняет, = заменяет, ~ старое -> новое переименовывает, - удаляет.
Термин: [tag] 中文=алиас: Перевод (примечание). Карточка: Имя: текст,
переносы — литеральный \n. «Копировать формат патча» выдаёт инструкцию нейронке.
Есть просмотр Было/Станет и принятие. Ошибка отклоняет весь reference-патч,
отсутствующие записи не удаляются, stale preview не перетирает новые данные.

Хранение: localization-workspace/reference-data/styleguide.md, glossary.json,
characters/<hash>.json (одна карточка — один файл). Сохранение всей версии
идёт через staging с резервной копией в backups/references-*; оригиналы,
переводы, числовые привязки и игровой snapshot не затрагиваются.
Карточки/термины не заполнялись выдуманными сведениями — пользователь создаёт
их вручную или патчем. Тесты TranslationReferenceTests покрывают copy scope,
aliases, все карточки, патчи, backups, stale writes, malformed batch и пути.

По запросу убрана кнопка «Применить в игре» и её background status watcher.
CLI install остаётся явным инструментом для будущей установки, без автозапуска.

## Компактный UI и база рядом с сервером — 28 ноября

По запросу пользователя удалены верхняя служебная панель (scan/export/import/
dictionary/disable) и весь Expander «Папки и настройки». Большие карточки прогресса
заменены компактным счётчиком рядом с заголовком. «Применить в игре» находится
в редакторе рядом с «Принять перевод» и устанавливает сохранённую базу напрямую,
без скрытого импорта TXT. GUI больше не следит за папкой TXT; CLI сохраняет API.
Первичная база при отсутствии каталога создаётся автоматически из найденных ресурсов.

Default LocalizationWorkspace теперь использует Alicia/localization-workspace
(рядом с Alicia.slnx; опубликованный сервер — рядом с исполняемым файлом).
LocalizationStorage делает проверенное SHA256 копирование из старого AppData,
включая оригиналы, переводы, привязки, reports и всю историю backups. Старый
AppData остаётся нетронутым. Уже существующая полноценная локальная база или
локальные переводы не перезаписываются. Устаревшая локальная папка сохраняется
рядом под localization-workspace.before-migration-*. storage-migration.json
предотвращает повторное копирование старого состояния поверх новых переводов.
Пути translated и файлов-источников переводов перебазируются на новую папку.
Явный CLI --database по-прежнему поддерживается.

Реальный перенос выполнен: текущая база содержит 17140 ID, 0 переводов;
49 TXT-оригиналов, каталог, cn-txt-mapping и translations.json совпали по SHA256
со старой копией. Ничего не сбрасывалось. Папка AppData и прежняя локальная
база сохранены. Проверено 123 тестами, full build без ошибок/предупреждений.
GUI/игра автоматически не запускались; пользователь проверит внешний вид сам.

## Редактор перевода в UI и скрытие точных дублей — 28 ноября

По новому запросу пользователя основной рабочий путь теперь без внешних файлов:
«Копировать список» / «Копировать выделенное» → ответ нейронки →
«Вставить из буфера» (либо Ctrl+V в поле) → «Проверить изменения» → «Принять перевод».
Последняя кнопка также проверяет актуальное состояние повторно; предварительный
просмотр не обязателен. Есть таблица Китайский / Было / Станет / статус.
Формат #номер Имя: Текст, номера в UI совпадают с постоянными номерами привязок.
В UI номер определяет строку; переведённое имя говорящего не ломает приём.
Поддерживаются Markdown code fences и экранированный \#.

CatalogPresentation.UniqueRows показывает точный китайский исходник один раз
на раздел, сохраняя все ID, использования и контексты. CopyRows дополнительно
убирает повторы в копируемом наборе. Исходный каталог/сценки и TXT не разрезаются
и не теряют повторяющиеся реплики. Один принятый перевод применяется ко всем
точным CN-дублям во всём каталоге; похожие строки/разметка не нормализуются.

UI-приём дифференциальный: порядок/полнота ответа не обязательны. Отсутствующие
номера не меняются (существующий перевод не удаляется). Неизменённый оригинал
пропускается. Неизвестные/устаревшие номера, потерянные параметры и конфликтующие
варианты отмечаются ошибкой и не применяются; остальные корректные строки
сохраняются. Строгий файловый импорт остаётся прежним отдельным API.
SourceFile для новых записей — UI clipboard, отчёты — *-clipboard.json.
Установка в клиент по-прежнему отдельной кнопкой «Применить в игре» (CN → RU).

Проверено 117 тестами (включая новый ChineseClipboardTests), полная сборка
без ошибок/предупреждений. Пользователь закрыл Alicia для замены сборки.
Автоматически UI не открывался и буфер пользователя не менялся.
Рабочие переводы/игровой snapshot этой правкой не изменялись.

## Полный перезапуск перевода: китайский → русский, TXT — 28 ноября

Это АКТУАЛЬНОЕ требование, заменяющее все записи ниже про ASS и EN → RU.
Пользователь явно отказался от четырёх готовых переводов: их не переносить.
Он уточнил формат `#1 Имя: Текст` и строгий запрет дробить сценки между файлами.
Минимум 100 строк достигается объединением целых коротких сцен, большие не режутся.

Созданы ChineseCatalog и ChineseTxtExchange. Default Workspace.Update формирует
CN-каталог; UI/CLI/watch используют TXT layout 101. SectionKey собирается в целую
сцену до упаковки. Все повторы реплик сохранены, в UI строки не сортируются отдельно
от сцены. Номера стабильные, имена китайские (неизвестный говорящий — 旁白), переводится
только текст после двоеточия. Привязки cn-txt-mapping.json вне TXT. Импорт проверяет
CN-оригинал, номера/имя/параметры/разметку и конфликты; повреждённый batch не применяется.
Старые API остаются только для явной совместимости и тестов, не для текущего UI.

Рабочая база сброшена после закрытия Alicia пользователем. Старые ASS, привязки,
translations.json и словарь архивированы в localization/backups/
before-cn-txt-reset-20261128-022518; catalog/settings также сохранены.
Активных переводов 0. Client/alicia_ru.json пустой (ById={}, ByText={}) — старый перевод
отключён. Новые оригиналы: 49 TXT, 18725 строк, 107–3453 строки на файл,
17140 игровых ID. Автоматическая проверка: 0 SectionKey, разделённых между файлами.
Обратный импорт всех исходных TXT в отдельной тестовой базе: 0 переводов и ошибок.

Установка новых переводов формирует точный CN → RU ByText и пустой ById, чтобы
английский того же ID не заменялся. Существующий native v2 это поддерживает;
Rust и клиентская DLL не менялись. В игре нужен китайский язык текста.
Новый словарь устанавливается обычным CLI install или «Применить в игре».
Проверено 110 тестами и полной сборкой без ошибок/предупреждений, включая
CN TXT → импорт → установленный snapshot без английских ключей/ID overrides.
Пользователь сам откроет GUI и проверит игру; автоматически их не запускали.

## Китайский исходник для перевода — актуальное требование 28 ноября

Пользователь попросил убрать английский из материалов для переводчика.
ASS layout 17: Text содержит китайский без EN:/CN:, UI показывает китайский
в основной колонке исходника. Английский остаётся в каталоге/manifest и служит
ключом точной связи EN → RU при установке. 485 строк без китайского помечены
【中文缺失】; английского fallback нет. Токены выводятся одним комплектом,
соответствуют английским параметрам/разметке; разные CN-варианты видны в одной строке.
AssOriginalStore перед заменой active mapping дописывает старые bundle/key в
готовые ASS без метаданных (с бэкапом), чтобы старые двуязычные файлы продолжали
импортироваться. Тексты четырёх готовых файлов не менялись, 913 переводов
в translations.json побайтово совпадают с резервной копией.

Экспортированы 93 ASS, 11784 переводимые строки, 0 меток EN:/CN:.
После обновления импорт четырёх готовых файлов: 913 без изменений, 5 оригиналов,
0 ошибок/конфликтов. Бэкап: localization/backups/before-chinese-only-20261128-014922.
103 теста прошли; сборка без ошибок и предупреждений. Клиентский словарь/патч
не требовали изменения; пользователь проверяет UI сам. Старые записи ниже про
двуязычный экспорт описывают прежний формат и заменены этим требованием.

## Локализация: объединение небольших частей и четыре перевода — 28 ноября

По запросу пользователя grouping v7 / ASS layout 16 объединяет небольшие близкие
разделы (до 120 переводимых строк в исходной части, пакеты примерно до 320,
без разрыва отдельных профилей/разговоров). Каталог: 122 → 93 раздела,
оригиналы: 118 → 93 ASS. Сохраняются контексты, ID, aliases и графы.
UI помещает разделы с готовыми переводами вниз; готовые строки внутри — тоже вниз.
Порядок экспорта ASS этим отображением не меняется.

До миграции сохранена полная копия localization под
`%APPDATA%/Alicia/localization/backups/before-merge-20261128-014350`.
Все четыре файла из translated импортированы и установлены штатным install:
913 переводов в базе, 4624 игровых ID в Client/alicia_ru.json с точными дублями.
В map01_dg001 пустая реплика Перлики на 0:02:25 (оригинал «......»)
заполнена «……» по явному выбору пользователя. После regroup повторный импорт
четырёх ASS: 913 без изменений, 5 оригиналов, 0 ошибок/конфликтов.
SHA256 ext.dll совпадает между клиентом, release, App и CLI.
Проверено 101 тестом; full solution build без ошибок/предупреждений.
Пользователь сам проверяет UI и игру; автоматического запуска не было.
Пример новой реплики для проверки: «Ничего страшного, жить будет.».

## Фабрика: повторная проверка источника и кабеля — 28 ноября

### Дошли до Чэнь: добавлена сюжетная выдача персонажа

Пользователь подтвердил большой прогресс Warehouse rescue и сообщил отсутствие
Чэнь в ростере. Текущий UID1: q#10_2, завершены team guide и dlg_e1m3q11_2;
OwnedChars=[endmin,pelica]. Оружие wpn_0019/0021 действительно получено через
reward_mission_mai_e1m3_q10_1. Исходная RewardTable у этой награды содержит только
два оружия, не персонажа. Пакет ScCharBagAddChar и создание профилей существовали,
но подключены были лишь к стартовой смене сцен/отряда, а не к этому присоединению.

Исходный Dialog.json: dlg_e1m3q11_004 (EN key980E6641AEE19ED5) — Чэнь прямо
говорит, что присоединяется к команде. Последующий _005 — предложение оружия.
Исходные dialog bundles009c961ef4/5e9bf0e022 содержат npc_0005_chen, без Wulfgard.
Живые пакеты показывают: после CsFinishDialog dlg_e1m3q11 приходит script10002
isDone=true, завершается q#9 и принимается q#10/team guide. Новая серверная связка
CharacterRewardIds=[chr_0005_chen] добавлена в q#9 каталога; это восстановленная
логика присоединения по диалогу/этапу, НЕ выдуманный элемент исходной RewardTable.

StoryCharacterRewards.Reconcile выдаёт только заработанных и ещё не имеющихся
персонажей. В зачёт пройденного основного этапа идут его Completed state,
Completed миссия или более поздний активный VISIBLE этап. Независимый hidden8.2
с поздним индексом не является доказательством прохождения q#9. Проверено: q#8,
q#9 и Failed миссия не выдают Чэнь раньше времени. Старое сохранение q#10_2 с
недополученной Чэнь восстанавливается при login до полного ScSyncCharBagInfo.
Квесты/гайды не завершаются и не сбрасываются. Профиль пока вручную не менялся.

Для новой выдачи DispatchMissionUpdateNotifications сначала сохраняет ростер и
оружие, отправляет gear delta → ScCharBagAddChar → attr/status → следующий этап
и guide. Существующая инициализация профиля выделена в EnsureOwnedCharProfile и
применяется только к новому персонажу: прежние HP/SP, экипировка, ID и выбранные
команды не меняются. Чэнь не ставится автоматически в отряд — обычный team-edit
RPC обучения делает это сам. Повтор/relogin не размножает персонажа или оружие.

166 тестов, оба внешних smoke, server build и diff check прошли. TCP проверил
gear-before-char-before-guide, полный CharInfo, сохранение, реальное добавление
в активную команду через CsCharBagSetTeam и ScObjectEnterView с Чэнь. Новый Core
не менялся. DLL сервера собрана; пользователь сам делает Hot Reload и повторный
вход. Живое появление Чэнь ещё не подтверждено. Клиентская диагностика не нужна,
DLL перевода/данные локализации не менялись.

### Warehouse rescue: исправлен запуск начальных зон E1m3

Пользователь подтвердил завершение E1m2 после q#140/диалога. Теперь активна
mission_mai_e1m3_q#default, HUD только Warehouse rescue. Исходный e1m3: default
не имеет целей/действий, а q#0 и q#1 имеют TriggerReason4 и входные зоны.
Сервер показывал/оценивал лишь уже активные этапы, поэтому не раскрывал и не
запускал эти зоны. EvaluateAreaEnteredConditions вообще не имел caller в server.

Добавлен MissionManager.AreaStarts: для миссий с исходным area/default-entry
раскрываются только начальные hidden-входы и первый visible-вход; после запуска
конкретного этапа — его следующие hidden-входы. Уже выполненные/активные этапы и
дальние будущие visible-части не запускаются. На движении ТОЛЬКО лидера и после
ScSelfSceneInfo проверяется фактическое попадание в rotated TriggerObserver box,
с исходным size, Scale и Y. Default остаётся Processing, не завершается и не
переписывается. При входе в q#1 запускается настоящий этап, его Script10003.isDone
остаётся невыполненным до оригинального клиентского события. Для hidden area
radio-entry состояние Completed сохраняется в той же missions.json, чтобы
повторный вход/reload не запускал однократную реплику заново.

GetRequiredMissionAreaIds включает pending entry areas. В конце SceneLoadFinish
теперь SyncActiveQuestRequirementsAsync после ScSelfSceneInfo: одного AOI не хватало
для дальней зоны10000. Первоначальный TCP-тест поймал этот недостающий spawn;
после правки зоны10000 и10019 реально отправляются клиенту. Проверены входы,
неверная сцена/непринятая миссия, reload радио, высота и поворот зоны; TCP доказывает,
что движение монстра не начинает q#1, а движение лидера начинает без завершения
default/q#1. 163 теста и оба внешних smoke прошли. Сервер собран, Core не менялся.

Игровой прогон после этой правки ещё НЕ подтверждён. Пользователь сам нажимает
Hot Reload. После повторного входа идти внутрь склада: hintMessage id10019 у
(557.12,106.19,318.55), затем longshot id10000 у (552.94,100.02,374.54).
У самых ворот default может показывать лишь название до входа в реальные зоны.
Не пропускать его или cutscene вручную ради маркера. Живые сохранения не правились.

### Ворота открыты, исправлен выход из финального диалога E1m2

Пользователь подтвердил физический приёмник, подключение и открытые ворота.
Свежие пакеты: 70693.is_enabled=true, затем is_on=true; q#120 завершена и
q#140 принята. 14:34:53 клиент прислал CsFinishDialog dlg_e1m2q11, но q#140
осталась Processing без целей, поэтому HUD показывает только название миссии.

Оригинальный mission_mai_e1m2 из bundle1d195b717e.ab подтверждает: clientActionMap
(q#140, actionEnum0)=58. Rid1006 WaitForSeconds: ID58, next59, 2sec; rid1016
StartDialogAction: ID59, next=-1, dialog=dlg_e1m2q11. Objectives у q#140 действительно
пусты, отсутствующая цель не была потеряна парсером. Отсутствовала серверная связь
окончания этого клиентского действия с нулевым этапом (аналогично прежнему q#75).

Добавлен CompletionDialogId=dlg_e1m2q11 только в q#140 каталога (1 строка;
сохранены остальные записи/CRLF). QuestDefinition/loader читают это поле.
EvaluateDialogConditions делает snapshot уже активных AutoSucceed/zero-objective
этапов с точной привязкой к диалогу и сцене; после реального диалогового события
завершает только эти этапы штатным CompleteQuestAndAdvance. Не завершает пустые
этапы при входе, открытии ворот или по таймеру; не проглатывает новый этап тем же
событием. Старые специальные q#75 и e1m1q#1 в handler не менялись.

TCP регрессия: неверный диалог не завершает q#140; верный CsFinishDialog даёт
ScFinishDialog с исходным UpSeqId, q#140 Completed, E1m2 Completed, E1m3 Processing.
Повтор не продвигает сюжет ещё раз. 159 тестов и оба внешних smoke прошли;
diff check чистый. Серверная DLL собрана в стандартный output, Core не менялся.
Пользователь сам нажимает Hot Reload. Текущая игра ещё использует старую сессию;
нужен повторный вход/повтор финального диалога после reload. Живые saves не правились,
повторный прогон на клиенте ещё не подтверждён. Если финальный диалог не повторится
на входе, исследовать клиентский запуск actionMap, не завершать q#140 по логам.

Следующая миссия принимает q#default. Исходный mission_mai_e1m3 (8e153e7167.ab)
имеет q#default triggerReason4, zero objectives, без clientActionMap, затем q#0
hintMessage и q#1 longshot с входными зонами. Их реальный lifecycle ещё не проверен;
НЕ пропускать default и следующие этапы вручную ради маркера. Временные исходники/
дампы есть в %TEMP%/AliciaRelayGuideInspect, оригиналы в локальных client bundles.

### Подключение заработало; добавлен приёмник склада — 28 ноября

Пользователь подтвердил переход к Pull the electric cable to the Warehouse Gate.
Свежие логи содержат реальные CsFactoryOp AddConnection: type=0,
ports type=1 с ID компонентов (например 301→501). factory_inst_id исправил
живую механику провода; прежние записи «провод не подтверждён» исторические.
Текущая q#115 требует CheckInteractiveBool(70693, is_enabled=true), не счётчик
построек. Выключатель 70693 int_eswitch_experbase_2 управляет gate 70692 и имеет
ElectricNode.connected_node_list=[70737]. Физический приёмник склада отсутствовал:
в factory_scene_nodes.json был только источник power_terminal_1.

Добавлен power_port_1, InstKey map01_lv001_power_port_1, actor950002 с
int_fac_power_port_1, якорь20138/Offset.Y=-3 (536.597,106.046,282). Координаты
РЕКОНСТРУИРОВАНЫ ниже сюжетного маркера, высота совпадает с кабелем70737 в пределах
4см; не извлечены из оригинального snapshot. Связь с цепью подтверждена lv_data.
Оригинальный int_fac_power_port_1.OnFactoryInstSetup читает FacIntGetDpTarget,
сохраняет target и вызывает ElectricNodeSetConnection(self,target,true) только
при Normal=4; при смене состояния переключает это соединение. Поэтому добавлены
LogicTargetId=70737 в preset/save/bootstrap и DynamicProperty.Values[3].UintValue
(protobuf oneof tag3) в builder. InstKey остаётся property2/StringValue tag5.
Не превращать receiver в источник; питание только от реальных factory connections.
Ни gate, ни switch, ни quest вручную не завершаются/включаются.

158 тестов прошли в изолированных obj/warehouse-validation outputs. Добавлена
регрессия появления/binding/save-reload/UInt protobuf/непитающего receiver и
питания через native component endpoints с потерей питания после удаления связи.
Оба внешних smoke прошли; full solution build в obj/warehouse-build без warnings/
errors. Diff check чистый. Текущая работающая Alicia всё ещё использует старые
DLL. Изменён Core: нужно закрыть игру И Alicia, собрать стандартные output paths
и открыть Alicia. Пользователь сам нажимает Hot Reload — GUI не автоматизировать.
Проверить на клиенте появление receiver, подключение и штатное взаимодействие с
выключателем. Прямая электрическая цепь клиента ещё не проверена на этом исправлении.

### Исправлен отсутствующий factory_inst_id — 28 ноября, 14:20

Capture Client/AliciaDiagnostics/1795868439661 после входа в сцену прочитал
строковый slot RVA6E8AFA8: ТОЧНО `factory_inst_id`. Другие подтверждённые строки:
ON_FACTORY_INST_SETUP, factory_inst_type, factory_inst_state. Первый capture до
входа показывал unresolved — меняем комментарий targets после инициализации.
Native wrapper.OnInit (2628B90) читает этот uint из blackboard сущности в +0x70;
OnStart (2628CF0) использует ID для состояния здания и setup event. Наши синтетические
акторы получали Properties={}, поэтому ID не передавался, несмотря на корректный
ScdFactorySyncNode.InteractiveObject. Это конкретный пропуск инициализации.

SceneInterestManager.Factory.BuildFactoryInteractive теперь добавляет
LvProperty factory_inst_id, Type=17, ValueBit64=NodeId (НЕ actor/component ID).
RevealFactoryInteractive также сливает default properties перед ToSceneInteractive,
чтобы существующий map свойств не скрывал binding при размещении. Login/AOI уже
выполняли это слияние. Расширены существующие тесты: source + relay на входе,
возврат AOI, размещение с существующими свойствами, protobuf roundtrip, реальный
TCP пакет размещения. 157 тестов и оба внешних smoke прошли; diff --check чистый.
Сервер собран. Core не менялся. Исправление пока НЕ загружено в работающую Alicia
и работа провода на реальном клиенте ещё НЕ подтверждена. Нужны закрытие игры для
возврата original.ext.dll 108578... из binding rollback, Hot Reload и вход снова.
Никакие координаты, профиль, квесты/гайды вручную не менялись. Исходная точная
позиция терминала относительно кабеля по-прежнему требует проверки.

_GetPath из native подтверждает путь Factory/RegionDivide/data_<scene>.asset
(slots 6EA9590/6E90270/6EE5C60); это ранее извлечённый data_map01_lv001, не новый
источник неизвестных координат. Не выдавать приблизительную позицию за оригинал.

Свежий packets_detail.log 14:02:19 подтверждает, что последняя версия уже
загружена: node=2/type=18/power_terminal_1, InstKey=map01_lv001_power_terminal_1,
actor=950001; tower node=3/type=11 имеет actor=1000003. Пользователь по-прежнему
не видит действия провода. Не предлагать ещё раз тот же Hot Reload как исправление.

Оригинальный bundle 5702fbdf6b.ab содержит prefab power_terminal_1: модель
P_interactive_power_port+1_001_01_vat, высота 6.3, отдельный Transform wire_point.
Это подтверждает семейство модели, но НЕ исходную сценовую позицию/поворот.
Смещение от маркера 20140 по-прежнему реконструкция. Кабель 70706 — отдельный
int_test_ewire_dynamic; его ElectricNode.connected_node_list=[70712,70711,70708],
is_terminal=true, power_signal_threshold_list=[299]. Связь нового factory node с
этим ElectricNode не доказана; не подставлять LogicTarget наугад.

Нужно исследовать FactoryBuildingWrapperComponent.OnInit/OnStart/LogicTick и
GetNodeHandlerByInteractiveServerId: исходный terminal action graph устанавливает
factory_inst_id через OnFactoryInstSetup и подпись действия через
OnFactoryInstOptionAdded. Отсутствие действия ещё не доказывает конкретную ошибку
binding. Read-only OpenProcess текущего клиента отказал Win32=5.

Пользователь закрыл игру; диагностическая DLL УСТАНОВЛЕНА с проверкой SHA256.
Отдельный rollback: %APPDATA%/Alicia/native_diagnostics/binding-20261128-108578251C20/
installation.json и original.ext.dll (108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD).
Installed diagnostic SHA256=DE0CC29EC559EE5F7F00FAD0D58F2B27AB1E782DAE192834CB756D85A8925CC3.
Targets из binding-targets.tsv установлены; предыдущие targets сохранены рядом
как original.targets.tsv. После запуска дождаться нового capture, затем восстановить
именно эту текущую DLL при закрытой игре. Ниже запись до установки — историческая.
Диагностическая DLL пересобрана на ТЕКУЩИХ источниках локализации, но НЕ
установлена. Targets подготовлены в %TEMP%/AliciaRelayGuideInspect/binding-targets.tsv.
Текущая рабочая DLL сохранена в binding-baseline/original.ext.dll рядом,
SHA256=108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD.
Старый installation.json хранит прежний D08B...; штатный Install/Restore должен
отказать для новой DLL. НЕ восстанавливать старую локализацию поверх текущей.
При установке после закрытия игры создать отдельную проверяемую пару backup/
manifest для текущей DLL. Клиент пока работает с исходной DLL. Профиль и серверный
код в этой проверке не менялись, незакоммиченные изменения переводилки сохранены.

## Фабрика: native-типы исправлены, wire-интерактивы — проверка 28 ноября

Пользователь подтвердил появление стационарной Relay Coil и правильного окна
Relay Tower (вместо интерфейса производственной машины), но провод не начинался.
Свежий лог 28 ноября 01:15 не содержит AddConnection: сбой до сетевого запроса.

Native-диагностика 27 ноября прочитала реальные enum из Common.Beyond.dll:
FCNodeType Inventory=1, Hub=3, Collector=4, Producer=5, BurnPower=10, PowerPole=11,
PowerTerminal=18, PowerPort=19. FCComponentType PowerPole=17, StablePower=22,
Collector=7, Producer=8, BurnPower=16. FCComponentPos PowerPole=22, StablePower=27,
Collector=16, Producer=17, BurnPower=21. Это НЕ protobuf oneof tags
(PowerPole=20, StablePower=19, Collector=13, Producer=14, BurnPower=17).
FCConnectionType Power=0; FCConnectionPortType Hub=0, PowerPole=1, Logic=2.
FCPropertyKey InstKey=2, LogicTarget=3. FCBuildingStateShowType Normal=0,
NoInPowerNet=5, Any=10. Исходный CheckBuildingStateInArea f473c1f0 действительно
имеет _facStateType Normal=0 и targetCount=1: q#112h2 требует питания, не размещения.
Builder, condition catalog/evaluator и регрессии исправлены. Корень совместимости
nodeId=1/type=1 остаётся Inventory: не превращать его вслепую в физический Hub.

Дампы: Client/AliciaDiagnostics/1795808927900 и следующие каталоги до
1795809267911. Сборщик расширен @classes, @fields, типами возврата; только metadata.
После диагностики исходный локализационный ext.dll ВОССТАНОВЛЕН, SHA256
D08B229F6DF6DEAFA22AE05BA1DC252D2C55E74684C07CD74A539018F89CFC9F совпал с
release, App/ClientPatch и CLI/ClientPatch. Не оставлять диагностический загрузчик
постоянно. Бэкап профиля: %APPDATA%/Alicia/backups/before-factory-native-20261127-220129.
Полная сборка после изменения Core прошла с 0 warnings/errors; GUI перезапущен.

В первой реконструкции ошибочно использован power_port_1 как источник. EN в
FactoryTable.specialPowerPole однозначно различает: map01_lv001_power_port_1 —
warehouse receiver, map01_lv001_power_terminal_1 — Relay Coil (Temporary Power Unit),
источник для остальных реле. Нельзя продолжать выдавать питание любому PowerPort.
Конфиг factory_scene_nodes.json теперь создаёт power_terminal_1/type=18 и
int_fac_power_terminal_1 у якоря 20140, со смещением Y=-2. Позиция РЕКОНСТРУИРОВАНА,
а не извлечена из оригинального серверного snapshot; требует проверки на клиенте.
Старый ошибочный узел actor=950001 обновляется до terminal с сохранением NodeId.

Вторая причина отсутствия провода подтверждена исходными ассетами интерактивов:
LinkWireBeginLink находится в eventActionMap int_fac_powerpole_large и
int_fac_power_terminal_1; обычное окно статистики модели эту механику не запускает.
У пользовательской вышки InteractiveObject отсутствовал. Добавлен отдельный
factory_interactives.json (power_pole_2 → int_fac_powerpole_large, 80m;
power_pole_1 → int_fac_powerpole_small, 30m), actor ID=1000000+NodeId и binding
ScdFactorySyncNode.InteractiveObject. Legacy-вышки получают привязку на входе,
новые — при размещении. Акторы стримятся через session-local SceneInterestManager,
не добавляются в общий SceneData; уход/возврат AOI и удаление здания учтены.
Сервер не запускает клиентские действия проводов сам и не завершает q#112h2 вручную.

Последняя server-only сборка находится на диске, нужна загрузка через Hot Reload
после выхода до входа и затем повторный вход. Проверить F/действие начала провода
у Temporary Power Unit и Relay Tower; успешная попытка должна дать реальный
CsFactoryOp AddConnection. Если его нет, исследовать OnFactoryInstSetup/binding
актора; если есть — сверить типы/ID endpoints по фактическому пакету.
Появление terminal и работа провода с этой последней правкой ещё НЕ подтверждены.

## Обучение Relay Tower подтверждено пользователем

После исправления порядка completion → следующий accept пользователь сообщил:
«работает отлично». Свежие миссии и лог сессии 21:39 подтверждают штатное
завершение ppole_place и power_link, активны mission_mai_e1m2_q#112h2 и
mission_mai_e1m2_112h1. Продолжение обучения и размещение подтверждены на
реальном клиенте. Предыдущие записи об ожидании этой проверки — исторические.
95 тестов и оба внешних smoke после изменения порядка прошли.

Следующая проблема: у маркера Transmit electricity to the Relay Towers (0/1)
отсутствует исходная стационарная вышка/порт питания, от которого нужно тянуть
провод к пользовательскому power_pole_2. Не завершать эту цель по самому факту
размещения: требуется восстановить источник, соединение и питание.

## Переход между гайдами: порядок RPC — следующая проверка

Пользователь повторно подтвердил отсутствие продолжения обучения после quickbar.
Свежая сессия 21:35 уже отправляет 20078 с ma_e1m2_q1_07 до ppole_place;
значит предыдущая правка зоны загружена, но её одной недостаточно.
Никакого CsCompleteGuideGroup для ppole_place по-прежнему нет. Обе установки
вышек успешны. В 21:35:16.325 сервер отправляет ScAcceptGuideGroup(ppole_place),
а только в 21:35:16.327 — ответ ScCompleteGuideGroup(ppole_qkbar), seq=35.

Изменён HandleCompleteGuideGroupAsync: ответ на завершение текущего гайда
теперь отправляется до скриптовых эффектов и уведомлений о переходе миссии,
чтобы следующий guide accept не опережал завершение старого pending RPC.
Сервер не синтезирует ни завершение гайда, ни установку здания.
TCP-тест читает до ответа на следующий Ping и проверяет, что completion идёт
первым, с исходными UpSeqId и GuideGroupId, перед переходом и новым accept;
зона по-прежнему отправляется до accept. Аналогичный порядок проверен для
ppole_place → power_link. Сервер собран, отдельный TCP-тест прошёл.

Это проверенная перестановка пакетов, но объяснение зависания через native
жизненный цикл гайдов пока гипотеза: native GuideSystem не инструментировался.
Не объявлять исправление подтверждённым до живой проверки. Не предлагать
пользователю повторно ставить две башни, пока не появилось само продолжение
обучения. Сохранения и клиент не менялись. Для новой сборки нужен Hot Reload.

## Relay Tower: отсутствующая зона размещения — следующий живой прогон

После предыдущей правки пользователь подтвердил: симптом остался. Обучение
визуально проходит, две башни появляются, цель Deploy the Relay Towers не меняется.
Лог новой сессии 21:24 подтверждает успешные CsFactoryOp/ScFactoryOpRet для узлов
2 и 3, ScFactoryModify после дельт. CsCompleteGuideGroup для ppole_place не пришёл;
активен q#111. Две башни сохранены в inventory.json, предметов вышки в сумке нет.
Повторного ошибочного запуска ремонтного обучения в этой сессии нет.

Прочитан оригинальный клиентский гайд из VFS (без изменения файлов клиента):
main/3240fe0668.ab, Assets/Beyond/DynamicAssets/Gameplay/Guide/guide_group_ppole_place.
Шаг 2 ждёт OnFacPrepareBuildingEnterArea, condition cf1ff31a, power_pole_2,
ma_e1m2_q1_07. ToggleBuildingPosHint (actions 10/13) включает/выключает подсказку
этой зоны. Шаг 3 ждёт OnFacPlaceBuilding, condition f5fe35dc, power_pole_2.
Зону представляет defaultHide-сущность 20078 int_mission_area_box в
(438.97, 106.0, 256.73), mission_area_uid=ma_e1m2_q1_07. Она отсутствует в
последнем наборе видимых сущностей: сервер искал зоны только в условиях миссий,
а q#111 содержит только CheckGuideGroupComplete.

Добавлена data-driven SceneRequirements в guides_catalog.json, с provenance
из оригинального ассета. CollectMissionRequiredEntityIds учитывает зоны активных
гайдов, отправляя 20078 до ScAcceptGuideGroup и при загрузке сцены на q#111.
Нет синтетического завершения гайда/квеста, правки клиентского гайда или сохранений.
TCP-тест расширен: зона отсутствует на q#110, отправляется до ppole_place,
восстанавливается после SceneLoadFinish, требуется только в правильной сцене
и перестаёт требоваться после завершения гайда. 95 тестов и оба smoke прошли.

Server пересобран; текущая живая сессия ещё использует предыдущую сборку.
Следующий шаг: выйти до экрана входа, Hot Reload и войти тем же профилем;
при необходимости штатно разобрать одну башню и проверить подсказку места
и размещение. Ожидается настоящий CsCompleteGuideGroup ppole_place → q#112.
Отображение подсказки и прохождение с этой правкой ещё НЕ подтверждены клиентом.
Извлечённые диагностические JSON/tail/ab находятся во временной папке
%TEMP%/AliciaRelayGuideInspect/bin/Debug/net9.0; клиент не модифицировался.

## Проверка зависания Relay Tower — 27 ноября, 21:21

Свежий `/debug/state` подтверждает UID `000000001`, `map01_lv001`, позицию
`(437.757, 106.018, 261.2)`, основной активный `mission_mai_e1m2_q#111`.
В сохранённом inventory две `item_port_power_pole_2` в сумке и только стартовый
узел `sp_hub_1`; в последнем пакетом логе запросов размещения ещё нет.
Ранее ротированный лог уже содержит завершение `guide_group_power_link` и переход
на `q#112h2`: не считать эту старую сессию текущим состоянием.

В последней сессии завершение `guide_group_ppole_qkbar` в 21:16:55 активировало
скрипты 20005 и 10004. `OnGuideGroupCompleted` безусловно запускал все скрипты
с заголовком `OnGuideGroupComplete`, затем исполнялись их стартовые графы.
Это повторно отправляло `guide_group_repair_intro` одновременно с новым обучением
`guide_group_ppole_place`. Скрипт 10004 по asset относится к e1m3.

Исправление Server: событие завершения гайда доставляется только уже активным
скриптам с реальным GuideGroupId и callback состояния интерактивов/гайдов.
Массовая активация по наличию заголовка удалена. Штатные условия миссий,
принятие/завершение гайдов, сохранения и фабричные операции не обходятся.
TCP-регрессия сначала упала на прежней реализации; после исправления проверяет
отсутствие посторонних запусков и переходы q#110 → q#111 → q#112 только по
клиентским сообщениям завершения. Отдельно проверен настоящий обработчик
завершения ремонта у активного 20005.

Проверка: 95 in-repo тестов и оба внешних smoke (E1m2, StoryProgression) прошли;
Server собран. На начало работы Git был чистым, HEAD `a2605c1`; нынешние изменения
не закоммичены. Сохранения игрока не менялись.

Игра и Alicia оставались запущены; новая DLL ещё НЕ загружена в текущий сервер.
Для следующего прогона выйти до входа, нажать Hot Reload и войти тем же UID:
проверить обучение размещению и затем power-link без лишнего ремонтного гайда.
Связь исправленной ошибки с полным симптомом «после двух вышек висит» пока
не подтверждена живым прогоном; при повторении сопоставить CsFactoryOp,
ScFactoryOpRet, ScFactoryModify и реальные CsCompleteGuideGroup.

Текущая инструкция пользователя: переводилку не трогать, не возвращать ASS.
Остальные записи о локализации ниже — исторический контекст; в этой работе
миграция форматов и установка перевода не выполнялись.

Актуализировано 27 ноября 2026, Europe/Kiev. Это снимок состояния, а не замена свежим логам и сохранениям.

## Цель следующего чата

Продолжать прохождение сюжета на реальном клиенте вместе с пользователем и исправлять сервер по фактам. Восстанавливать штатные миссии, обучение, сущности и питание фабрики. Не заменять прохождение автозавершением заданий, массовой разблокировкой, отключением гайдов или телепортами через проблемное место.

Рабочая папка: `C:\Users\ASUS\Desktop\Endfield Alpha`; Git-репозиторий: её подпапка `Alicia`. Прочитать оба `AGENTS.md`. Пользователь общается по-русски, предпочитает самостоятельное выполнение работы и короткие обновления. Не просить повторно разрешить уже согласованное исправление. Перед заменой заблокированной DLL объяснять, какое приложение нужно закрыть и почему.

## Проверенная точка продолжения

На момент передачи сохранение `%APPDATA%\Alicia\saves\000000001\` содержит:

- Сцена `map01_lv001`, позиция `(443.42554, 106.01762, 256.9579)`.
- Отслеживаемая миссия `mission_mai_e1m2`.
- Основное активное задание `mission_mai_e1m2_q#111`: `CheckGuideGroupComplete`, группа `guide_group_ppole_place`.
- Также активны скрытые `q#70h1`, `q#80h1`, `q#90h1`; не удалять их как якобы лишние.
- Следующий `q#112`: обучение соединению питания `guide_group_power_link`; далее проверка `CheckBuildingStateInArea` на `building_area_e1m2`.
- Последняя сессия закрылась и сохранилась в 18:34:06; сервер остановлен в 18:41:08. Перед продолжением проверить процессы и новые записи, эти времена могут устареть.

Сохранение уже прошло новый пролог после исправления арены и дошло до e1m2. Это подтверждает дальнейшее продвижение по сохранению, но не доказывает корректность каждой катсцены и ветки. Отдельного подтверждения пользователя о каждом исправленном моменте нет. Не возвращать пользователя на начало без необходимости.

## Последняя регрессия пролога и исправление

Пользователя телепортировало к арене во время раннего пролога, после чего блокировалось управление. Логи 17:50 показали следующую цепочку:

1. На `q#5` событие `dg003_enterspline_patriot_over` вызывало `ActivateServerTriggeredScripts`.
2. Метод принимал наличие `OnScriptActive` за разрешение начать весь скрипт. У скрипта 14 есть также `OnScriptStart`, телепортирующий на арену; этот скрипт нужен на `q#13`.
3. Активация боевого скрипта 10000 запускала старый `AdvancePrologueToQuestIfBehind(q#100)`, пропуская промежуточные задания.

Внесённые изменения:

- `LevelScriptManager.Triggers.cs`: общий запуск по `OnScriptActive` исключает скрипты с `OnScriptStart`; их запускают соответствующие условия, миссия или клиент.
- `GameServer.Story.cs`: удалён принудительный перескок до `q#100` при активации 10000.
- `LevelScriptManager.Spatial.cs`: арена 10000 допускается только на волновых заданиях `q#100..105`; проверка действует и для клиентской активации, и для серверного поиска по близости. Большие ActiveShapeList арены нельзя считать достаточным условием начала боя.
- `PrologueActivationTests.cs`: TCP-воспроизведение события у статуи и попытки ранней активации, а также проверка штатного запуска арены и скрипта 14 на правильных этапах.

Старый сломанный профиль пользователь сам удалил для нового прогона. Текущее сохранение — уже новый прогон. Не пытаться восстановить удалённый старый профиль поверх него.

## Инварианты фабрики и обучения

- Не возвращать старые 8 слотов или тип quickbar Max: wire содержит только Inner=0 и Outer=1, каждый по 32 строки (4 панели x 8 слотов).
- Обязательна legacy-разблокировка `SystemType.FacQuickBar=121`.
- `guide_group_ppole_qkbar` включён. Пользователь подтвердил панель, перенос Relay Tower в слот и дальнейшее обучение на исходном клиенте.
- Изменение слота или размещение здания не должны синтезировать завершение гайда. Завершение приходит штатным запросом клиента.
- После factory region/node deltas нужен `ScFactoryModify` для фиксации изменений и появления 3D-сущностей.
- `FCNodeType` не равен `FacBuildingType`; компонент PowerPole имеет oneof tag/type 20 и уникальный ComponentId.
- Физическое появление `power_pole_2` уже реализовано; полноценное живое прохождение power-link на `q#112` ещё требует проверки. Не объявлять питание полностью рабочим только по unit-тестам.
- Рабочий стартовый factory context с wire-region `test01` сохранён как совместимость: попытка заменить его ранее ломала загрузку нового профиля на 20%. Не удалять этот путь без отдельной проверки нового профиля на клиенте.
- Централизованный обход e0m1 `q#17` для коридора без коллизии остаётся в `ReconcileSceneTransition`; это известный обход, а не восстановленная физика. Другие сюжетные special cases тоже остаются: полного снятия всех временных ограничений не было.

Подробнее: `docs/factory_quickbar_wire.md`, `docs/guide_and_restriction_audit.md`.

## Диагностика и порядок следующей работы

1. Проверить `git status --short`; сохранить существующие изменения. Git находится в `Alicia`, не в родительской папке.
2. Прочитать свежие `missions.json`, `world.json`, `level_scripts.json` нужного UID и хвосты логов. `state_dump.json` — снимок; сверять timestamp, не принимать старый за текущий.
3. Для нового застревания сопоставить последнюю активную миссию, ожидаемый guide/event/property и реально полученные пакеты.
4. Сначала использовать `Alicia.Inspect` для quest/scene/script/proto/lua. Для сетевой ошибки сверять `docs/proto_reference.rs`, unpacked Lua и, при необходимости, native-метод.
5. Исправлять причину и добавлять содержательный регрессионный тест. Не исправлять интерфейс клиента обходным патчем до проверки протокола и enum/layout.
6. При Server-only правке собрать Server и попросить Hot Reload. При изменении Core/App/Localization работающий GUI блокирует DLL: подготовить проверяемую сборку отдельно, затем закрыть Alicia для обновления.
7. Проверить реальное прохождение с пользователем. Разделять «собрано», «проверено тестами» и «подтверждено клиентом».

Логи: `%APPDATA%\Alicia\logs\latest.log`, `packets_detail.log`, `state_dump.json`; клиент: `%USERPROFILE%\AppData\LocalLow\Hypergryph\Endfield_TAlpha\Player.log`. Кнопка Copy Bug Report собирает дополнительный снимок. При работающем сервере доступен `http://127.0.0.1:21041/debug/state`.

Не править сохранения активной сессии: при отключении сервер перезапишет их. Если адресный ремонт нужен, сначала сохранить резервную копию и дождаться отключения клиента. Не сбрасывать весь профиль ради одного шага.

## Опциональная native-диагностика

`tools/Alicia.NativeDiagnostics/README.md` и `Manage-Diagnostics.ps1` — сохранённый переиспользуемый сборщик IL2CPP enum, методов и окон native-кода из памяти. Это не полноценный интерактивный отладчик. Позволяет исследовать упакованный GameAssembly.

Диагностический загрузчик не должен оставаться установленным постоянно. Последнее зафиксированное рабочее состояние: исходные Lua и ext.dll восстановлены; установка/возврат DLL выполняются при закрытой игре. На всякий случай проверять фактическое состояние скриптом инструмента. SHA256 исходной ext.dll: `20AE7F3676927A8CDCA499E89EBC4CBE540822B7921709286BC2EC46A2482847`.

## Переводилка: снова ASS по запросу пользователя 27 ноября

Актуальный запрос пользователя заменяет прежнее требование TXT. GUI, CLI и автопроверка папки переводов работают с ASS через `AssExchange`. `LocalizationWorkspace.Update` использует ASS по умолчанию, `ExportLayoutVersion=15`.

- В Text одной реплики экспортируются EN: и CN: по одному и тому же игровому ID, разделённые ASS-переносом \N. Ответ — один русский текст без языковых меток, с одним комплектом токенов из EN. Китайский — справка; его разметка не заменяет английскую. Если CN отсутствует, остаётся прежний одиночный оригинал. Несколько CN у точного дубля EN перечисляются в той же строке. Неизменённые сырцы пропускаются, частично переведённая пара с метками отклоняется. Обновление CN обновляет экспорт, но не делает готовый русский перевод устаревшим.
- Переводить поле Text строк Dialogue. Name содержит говорящего; времена синтетические.
- Сохранять Alicia-Bundle/Alicia-File, количество и порядок строк, времена и стиль разделителей AliciaSection. Текст разделителей можно менять; в игровой перевод они не попадают.
- Токены ⟦P…⟧ защищают параметры, разметку и исходные обратные слеши. Их нельзя удалять или дублировать.
- Точные повторы внутри файла объединены. Все исходные использования и целевые ID остаются в каталоге/manifest; перевод распространяется через привязки.
- Импорт проверяет свежесть оригинала, структуру файла, токены и конфликты. Повреждённый файл не применяется частично.
- Сгенерированные TXT-оригиналы перед заменой архивируются в `backups/before-ass-*` вместе с txt-mapping/settings/translations, если они существуют. После успешной генерации ASS старые TXT из mapping удаляются из originals.
- `txt-mapping.json`, сохранённые переводы и содержимое translated не удаляются. TXT API оставлен для совместимости через `UpdateLegacyTxt`; прежние ASS manifests сохраняются.
- Оригиналы: `%APPDATA%\Alicia\localization\originals`; готовые .ass класть в настроенную папку translated. README.txt в originals — инструкция, не файл перевода.

CLI из корня репозитория:

```powershell
dotnet tools\Alicia.TextCatalog\bin\Debug\net11.0\Alicia.TextCatalog.dll status
dotnet tools\Alicia.TextCatalog\bin\Debug\net11.0\Alicia.TextCatalog.dll regroup
dotnet tools\Alicia.TextCatalog\bin\Debug\net11.0\Alicia.TextCatalog.dll export
dotnet tools\Alicia.TextCatalog\bin\Debug\net11.0\Alicia.TextCatalog.dll import
```

`regroup` обновляет существующий каталог без повторного сканирования ресурсов. `scan` нужен при изменении ресурсов. Счётчики GUI отражают покрытие игровых ID; число переводимых строк меньше числа ID за счёт объединения точных повторов.

## Проверки и Git

SONOKO удаляет комментарии Alicia-Bundle/Alicia-File при сохранении. Импорт теперь восстанавливает только активную привязку из originals/index.json по исходному имени .ass; Title не участвует в поиске и может меняться/удаляться. Не подбирать историческую привязку только по числу строк; проверки порядка/времён/токенов остаются обязательными. Тесты покрывают отсутствие обоих заголовков и одного Alicia-File, изменённого/удалённого Title, а также отклонение изменённых имени/времени. Первый пользовательский файл «Названия NPC и противников-3522A5ED.ass» успешно импортирован: 407 игровых ID обновлено, 4 исходные строки пропущены, ошибок/конфликтов 0. Итог: 86 тестов прошли, full solution build без предупреждений и ошибок.

После добавления EN/CN в ASS: full solution build без предупреждений/ошибок, 81 тест прошёл. Обновлены 122 ASS (12 032 переводимые строки, из них 11 547 с китайской справкой). Проверочный импорт всего набора в отдельную временную базу пропустил все 12 032 оригинала: 0 импортированных переводов, 0 ошибок, 0 конфликтов. Перед обновлением создан `backups/before-bilingual-ass-*`; готовые файлы translated не менялись. Существующих записей translations.json на момент этой проверки не было.

Последние завершённые проверки: full solution build без предупреждений и ошибок; 69 тестов прошли. После последней небольшой правки TXT повторно прошли 69 тестов и сборки App/CLI. Реальный внешний редактор TXT отдельно не автоматизировался; содержимое созданных файлов проверено чтением.

В Git остаются незакоммиченные изменения исправления пролога и TXT, включая новые `TxtExport.cs`, `TxtImport.cs`, `LocalizationTxtTests.cs`, `PrologueActivationTests.cs`. Это намеренные изменения текущей работы, не мусор. Не откатывать их и не считать отсутствие коммита отсутствием исправления. Последние более ранние коммиты: `4ebbe17 Update`, `6734ba1` native diagnostics, `9782f3f` quickbar, `3bebce6` treatment guide.

```powershell
# Из C:\Users\ASUS\Desktop\Endfield Alpha\Alicia
dotnet build src\Alicia.Server\Alicia.Server.csproj -c Debug
dotnet test tests\Alicia.Tests\Alicia.Tests.csproj -c Debug --no-restore
# Полную сборку при закрытом GUI:
dotnet build Alicia.slnx -c Debug
```

В AGENTS также указаны внешние smoke-проекты: проверить наличие перед использованием. Последняя отчётность о 69 тестах относится к in-repo suite, а не к новому запуску этих внешних smoke.

## Проверка локализации v2 — ожидается ручная проверка пользователя

Предыдущая DLL v1 загружала 407 ID, но KeyHook=false, Hits=0. Фактический GetText принимает Beyond.Cfg.I18nText, а не System.String. Исправлена сигнатура; get_text делает точный lookup по get_id. Дополнительно работают точные EN/CN → RU пары на getter/API/UI путях и string-overloads SetText.

Runtime snapshot теперь распространяет однозначный перевод на все точные дубли EN: 3427 ID и 384 исходных текста из 407 импортированных записей. В словаре проверены Perlica=Перлика, Wulfgard=Вульфгард. Пользовательская база не расширяется искусственно. Конфликтующие переводы одинакового оригинала сохраняются по индивидуальным ID и не используются как текстовый fallback.

Игра была закрыта, CLI install завершился успешно. SHA256 Client/ext.dll, release/ext.dll и App/ClientPatch/ext.dll совпал: D08B229F6DF6DEAFA22AE05BA1DC252D2C55E74684C07CD74A539018F89CFC9F. Alicia пересобрана и открыта. Сборка без предупреждений, 94 .NET + 3 Rust теста прошли. Живой результат v2 ещё НЕ подтверждён. Пользователь сам проверит названия Перлики/Вульфгарда; запускать игру и управлять ей автоматически не нужно. После его запуска читать свежий alicia_localization_status.json (PatchVersion v2, Hits, KeyHook, GetterHook). Не менять сохранения ради проверки перевода.
## Локализация v2 подтверждена пользователем

Пользователь сообщил «работает отлично». Свежий status после его проверки: ProcessId=3004, PatchVersion=alicia-localization-v2, Loaded=true, Entries=3427, KeyHook=true, GetterHook=true, Hits=61, Error пустой. Считать предыдущую запись об ожидании проверки исторической: отображение текущего перевода подтверждено. Для новых сеансов всё равно сверять процесс/время/status. Пошаговая инструкция установки по запросу пользователя сохранена в обоих AGENTS.md в разделе Applying translations to the game. Игровые проверки выполняет пользователь; автоматический запуск/управление игрой ему не нужны.

### Native wrapper capture 28 ноября, 14:14

Получен Client/AliciaDiagnostics/1795868042939 (base=7FFAE4080000), дополнительные
captures 1795868139024 и 1795868170102. FactoryBuildingWrapperComponent.OnInit
RVA2628B90 читает uint из owner+0x50 (blackboard), key — строковый slot RVA6E8AFA8,
и сохраняет в factoryInstId (+0x70). OnStart RVA2628CF0 использует этот ID в вызове
23E0A60 и отправляет OnFactoryInstSetup с тем же key. Нынешние синтетические
акторы отправляются с Properties={} — это конкретная отсутствующая часть
настройки, но ТОЧНОЕ ИМЯ key пока не прочитано. НЕ считать предполагаемый
factory_inst_id доказанным именем на основании переменной action graph.

Сборщик расширен read-only запросом @literal|hexRVA|label (bounded UTF16 through
initialized slot, VirtualQuery checks, no gameplay calls). Rust release build
прошёл. Новая DLL пока НЕ установлена; подготовлена под
%APPDATA%/Alicia/native_diagnostics/binding-20261128-108578251C20/prepared-literals.ext.dll,
SHA256=190DEDA3E98F5E55384BBFCAF7EFD161187760D2B5896A16BB3B0E4A56CCF54F;
рядом literal-targets.tsv с wrapper key и строками _GetPath. Для замены нужно
закрытие игры, затем обновить DiagnosticSha256 в ЭТОМ manifest. OriginalSha256
остаётся 108578... Текущая установленная диагностика ещё DE0CC29E... . Серверный
код/сохранения не менялись. Следующая проверка может потребовать входа в сцену,
если string slots не инициализированы в меню; меняем комментарий targets для retry.

Пользователь закрыл игру повторно; сборщик с @literal УСТАНОВЛЕН и проверен.
Текущий Client/ext.dll SHA256=190DEDA3E98F5E55384BBFCAF7EFD161187760D2B5896A16BB3B0E4A56CCF54F.
installation.json в binding-20261128-108578251C20 обновлён; original.ext.dll
108578... проверен и не изменён. literal-targets.tsv установлен. Ожидается запуск
клиента и вход тем же UID для инициализации wrapper/string slots; игроку не нужно
ставить новые здания. После сбора восстановить original.ext.dll при закрытой игре.

После закрытия игры original.ext.dll 108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD
ВОССТАНОВЛЕНА и проверена. Диагностика отключена. Полный literal request сохранён
как completed-literal-targets.tsv в binding rollback, прежние targets возвращены.
Пользователь сказал «я сам нажму не надо» относительно Hot Reload: агент НЕ нажимал
Hot Reload. Было только чтение дерева Alicia через sky (tree undefined), больше
UI не трогать. Исправленная серверная DLL готова, пользователь сам загрузит её.
Затем нужна живая проверка действия кабеля и фактического CsFactoryOp AddConnection.
