# Alicia: актуальная передача сюжетной отладки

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

Общий интерпретатор событий не переписан: OnQuestStateChanged пока активирует скрипт, затем выполняет OnScriptStart/OnScriptActive вместо конкретного event header. CompareQuestState/GetQuestState не покрыты для recovery script5. Исправление барьера точечное и привязано к доказанному условию. Не активировать все события/не отключать все барьеры ради обхода.

Ранее подтверждённые сюжетные исправления (NPC tracking, Chen, dialog actors, E1m3 terminal, area/chest/enemy ordering, infinite sanity) уже были в базе перед этими изменениями. Детали в архиве. Infinite sanity не означает реализованный Rift lifecycle.

## Следующий чат

1. Прочитать эту передачу и AGENTS, затем свежие /debug/state, world/mission saves, packets_detail.log и Player.log с проверкой времени/процесса.
2. Воспроизведение делает пользователь. Проверить фактический CsSceneLoadFinish, ScSelfSceneInfo, post-load ScSceneTeleport, world position и camera/spawn на map01_lv002. Сравнить target_logic_id457, исходный transform и поведение PendingTeleportOnSceneLoad. Это направления проверки, а не установленная причина.
3. Сохранить работающий handshake и q#15 progression. Не назначать наугад координаты, не править live saves, не телепортировать GM ради сокрытия ошибки. Автоматический запуск игры и нажатие Hot Reload запрещены предпочтением пользователя.
4. Server-only сборку можно делать при работающей Alicia. Core требует закрытия GUI и полной пересборки. Клиентскую DLL не трогали; диагностика не установлена.

Локальный коммит создаётся при завершении этого чата; точный hash см. git log. Push не запрошен. Корневой workspace AGENTS.md находится вне Git Alicia и перенаправляет на единственный канонический Alicia/AGENTS.md.
