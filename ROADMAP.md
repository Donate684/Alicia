# Alicia — Дорожная карта и статус восстановления *Arknights: Endfield (TAlpha 0.1.4)*

> Живой трекер прогресса: что уже восстановлено из реальных ресурсов игры, что работает частично, чего пока нет и какой следующий шаг.
> Держим синхронную копию в корне (`ROADMAP.md`) и в репозитории (`Alicia/ROADMAP.md`).

---

## 1. Реальные ресурсы игры (VFS & Assets)

- [x] **VFS-ключ расшифровки извлечён** (`KeyDumper` -> ChaCha20 ключ найден, 8 `.blc` файлов = `9,976` записей, `main.json` = `20,577` ассетов в `9,877` `.ab` бандлах)
- [x] **Конфиги уровней** -> `Alicia/assets/config/level_data/` (`91` файл `*_lv_data*.json`, `22` сцены: `405` врагов, `2,581` интерактивных объектов, `LevelScripts`)
- [x] **Таблицы SparkBuffer** -> `Alicia/assets/tables/*.json` (`91` таблица: `9` персонажей, `31` оружие, `144` экипировки, `540` предметов, `415` наград, `32` сцены, `196` миссий)
- [x] **Глобальный каталог миссий и условий** -> `Alicia/assets/config/missions_catalog.json` (`164` миссии и `1,147` квестов декодированы из `170` бандлов `Gameplay/Mission/*.ab` с реальными hex `conditionId` и `ManagedReferencesRegistry`-условиями)
- [x] **Деревья диалогов** -> `Alicia/assets/config/dialog/` (`494` `DialogTree` JSON)
- [x] **Lua-скрипты клиента** -> `extracted/luascripts/` (`354` расшифрованных Lua-файла)

---

## 2. Матрица готовности систем сервера

| Подсистема | Статус | Что есть сейчас и где лежит | Чего ещё не хватает |
| :--- | :---: | :--- | :--- |
| **Сеть, Protobuf и Hot Reload UI** | ✅ | `ConfigServer.cs` (HTTP `:21041`), `GameServer.cs` (TCP `:1337`, fault-isolated dispatch), `FrameCodec.cs`, `CsMergeMsg`, Avalonia Dashboard + direction-aware Sniffer (`CmdIdHelper`), фильтр Ping/Move, **Copy Bug Report**, `%APPDATA%\Alicia\logs\latest.log` | Шифрование трафика (в TAlpha не требуется для локального сервера) |
| **Вход и Базовая синхронизация** | ✅ | `GameServer.Login.cs`: полный хендшейк (`ScSyncBaseData` .. `ScSyncAllRoleScene`, `ScEnterSceneNotify`), `StrIdNumTable.json`, 64-bit packed `BitsetManager` (`LevelHaveBeen` для `RegionMap`) | Расширенные таблицы наград/достижений |
| **Каноничный старт с нуля (Пролог)** | ✅ | `WorldSaveState.CreateNewStarter()`: `map01_dg003` (`SceneId=11`), `(825.11, 14.602, 421.61)`, `chr_0003_endmin`, `mission_mai_e0m1` (`q#1`), стартовый FMV-скрипт `10002` (`fmv_e0m1_1.usm`) -> `map01_dg001` (`e1m1`) -> `map01_lv001` (`e1m2`) | Дошлифовка поздних глав после `e1m2` |
| **Сохранения на диск (Per-UID)** | ✅ | `PlayerSaveManager.cs` + `SaveBackupManager.cs` + GUI Save Manager: `world.json` (включая `InteractivePropertiesByScene`), `inventory.json`, `missions.json`, `level_scripts.json`, `wallet.json`, `bitsets.json`, `mail.json` | Отдельные слоты настроек/фабрики по мере роста |
| **Сцены и AOI-стриминг** | ✅ | `GameServer.Scene.cs`, `SceneInterestManager.cs`: загрузка всех сущностей (включая `defaultHide`), пул раскрываемых объектов (`RevealEntities`/`HideEntities`), `ScObjectEnterView`/`ScObjectLeaveView`, гидрация сохранённых свойств интерактивов | Стриминг дочерних sub-level слоёв по редким триггерам |
| **LevelScripts (Скрипты уровня)** | ✅ | `LevelScriptGraphExecutor.cs`, `LevelScriptManager.Runtime.cs`: универсальный граф-раннер (`OnScriptStart`, `OnScriptActive`, `OnCustomEvent`, `OnAnyEntityDie`, `OnGuideGroupComplete`, `OnPropertyChanged`, `ShowEntity/List`, `SwitchInt`, `SetBool`, `SetIntIncrease`) | Доп. экшены для поздних глав/фабрики по мере тестирования |
| **Миссии, Квесты, Диалоги, Гайды** | ✅ | `missions_catalog.json` (`164` миссии, `1,147` квестов + `RewardId`), `MissionManager.cs`: авто-выдача наград (`reward_quest_e1m2_bfix`), `CombineCondition` AND (`q#74` `0..3`), `q#75` через `dlg_e1m2q7`, гайды (`use_item`, `watchmap`, `camp`) | Живой прогон `e1m2_q#80+` и следующих миссий (`e1m3+`) |
| **Интерактивы мира** | ✅ | Сбор дудадов (`picks_moss_1`), сундуки (`collection_essential` / лут из `RewardTable.json`), костры (`id=246`, safe-zone, rest), `CsSceneSubmitItem` починка (`int_fixable_battary` -> `is_broken=false`), персистентность свойств в `world.json` | Специфичные механизмы/головоломки поздних зон |
| **Боёвка и Враги** | 🔧 | `GameServer.Combat.cs`: `405` врагов по сценам, спавн через GM, базовое возрождение и синхронизация HP/SP (`ScSyncAttr`, `ScCharSyncStatus`) | Реальная формула урона, АИ/агро врагов, статусные эффекты, статы оружия/экипировки и дроп |
| **Персонажи, Оружие и Снаряжение** | ✅ | `9` персонажей, `31` оружие, `144` экипа; прокачка уровня/прорыва (`GameServer.Character.cs`), экипировка оружия/экипа (`GameServer.Equipment.cs`), `MemberInfo` / `SkillInfo` | Сетевые сет-бонусы и тонкая балансировка |
| **Инвентарь, Валюты, Склад и Крафт** | ✅ | `InventoryManager`: BagGrids (`30` слотов), `QuickBar` (3 слота), `FactoryDepot` ↔ `Bag` (`FactoryDepotToBagGrid`, `BagToFactoryDepot`), `UseItem` (хилки, `UseBlackboard`), `ManualCraft` (`handwork_plant_moss_powder_1`), трата по Bag+Depots включая `MissionItems` | Живая проверка трансфера Bag ↔ Depot после ответа `ScFactoryHs` на `CsFactoryHsFb` |
| **GM-консоль (UI & Чат)** | ✅ | `GameServer.Gm.cs`: `help`, `pos`, `heal`, `unlock`, `tp`, `spawn`, `give`, `prologue`, `freeroam`, `quest next`, `save`, `reload`, `cls` | Дополнение по мере появления новых систем |
| **Фабрика (AIC)** | 🔧 | `ScFactorySync`, `ScFactoryHs` ответ на `CsFactoryHsFb`, ручной крафт и склад фабрики (`FactoryItems`) | Постройки, конвейеры, энергосеть, тик автоматического производства |
| **Гача / Почта / Магазин / Данжи** | ❌ | Пустые списки на входе (`ScSyncAllMail` без дублей) | Баннеры, выдача писем с наградами, обменники, инстанс-волны |

Обозначения: `✅` работает как база · `🔧` каркас реализован, требуется доработка/проверка в клиенте · `❌` пока не реализовано.

---

## 3. Что сделано на текущем шаге (Старт с нуля / Пролог)

1. Добавлены контракты истории/квестов/скриптов в `Alicia/src/Alicia.Core/Network/Packets/StoryPackets.cs` и исправлены поля `ScSyncAllGuide` / `QuestObjective` в `GamePackets.cs`.
2. Реализованы загрузчик миссий `MissionConfigLoader.cs` (`196` миссий) и маппинг `SceneIds` (`32` сцены из `StrIdNumTable.json` -> `scene_name_id`).
3. Реализованы менеджеры `MissionManager.cs` и `LevelScriptManager.cs` + обработчики `GameServer.Story.cs` (подключены в `GameServer.Dispatch.cs`).
4. Новый профиль по умолчанию стартует в прологе (`map01_dg003`, `chr_0003_endmin`, `mission_mai_e0m1`), старые сейвы без `OwnedChars` сохраняют совместимость со свободным режимом (`map01_lv001`).
5. **Универсальный раннер `LevelScripts` и глобальный парсер миссий:**
   - Декодированы все `170` бандлов миссий VFS в `Alicia/assets/config/missions_catalog.json` (`164` миссии, `1,147` квестов, реальные 8-символьные `conditionId` и параметры).
   - `LevelDataLoader.cs` + `SceneInterestManager.cs` теперь сохраняют `defaultHide`-сущности и динамически спавнят их (`RevealEntities`/`HideEntities`) по событиям скриптов и квестов.
   - Реализован универсальный интерпретатор графов `LevelScriptGraphExecutor` (`ShowEntityList`, `ShowEntity`, `HideEntity`, `SwitchInt`, `IfElseAction`, `SetBool`, `SetIntIncrease`, `RaiseScriptEvent`, `OnAnyEntityDie`, `OnGuideGroupComplete`, `OnPropertyChanged`) — проверен сквозным тестом пролога от `q#1` через все 6 боевых волн арены `10000` до финала `q#17`.
5. Добавлены GM-команды:
   - `prologue` — мгновенный сброс активной сессии в начало пролога (`map01_dg003`, Эндмин, `mission_mai_e0m1`)
   - `freeroam` — переход в открытый мир (`map01_lv001`, отряд из 4 оперативников)
   - `quest next` — ручное продвижение активного шага отслеженного квеста (для отладки затыков)

---

## 4. Куда движемся дальше (План следующих этапов)

1. **Этап 1 (Следующий шаг): Живой тест Пролога в клиенте `Endfield_TAlpha`**
   - Запустить сервер, зайти на чистый профиль (или ввести `prologue` в GM-консоли).
   - Пройти первые шаги в `map01_dg003` (катсцены, движение, первые диалоги и триггеры).
   - Собрать из вкладки **Packet Sniffer** все `[UNHANDLED]` пакеты и недостающие флаги `LevelScript`/`Dialog` -> дозакрыть их в `GameServer.Story.cs`.
2. **Этап 2: Сюжетная связка, Интерактивы и Двери Пролога**
   - Подключить реальное срабатывание `CsSceneInteractiveEventTrigger` для терминалов, препятствий и первых сундуков в `map01_dg003` + сохранение состояния объектов.
3. **Этап 3: Боёвка и Прокачка отряда**
   - Подтянуть реальные статы из `Character.json` / `Weapon.json` / `Equip.json`, реализовать урон/смерть мобов/дроп и смену/добавление персонажей в отряд.
4. **Этап 4: Переход из Пролога в `map01_lv001` и дальнейшие миссии**
   - Обеспечить бесшовный переход после завершения `mission_mai_e0m1` в основную карту, авто-выдачу следующих квестов и сохранение открытых систем.
5. **Этап 5: Базовая Фабрика (AIC)**
   - Разобрать пакеты постройки/подключения и реализовать минимальный рабочий цикл производства.
