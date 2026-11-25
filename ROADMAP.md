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
| **Сеть, Protobuf и Hot Reload UI** | ✅ | `ConfigServer.cs` (HTTP `:21041`), `GameServer.cs` (TCP `:1337`), `FrameCodec.cs`, `CsMergeMsg`, Avalonia Dashboard + Sniffer + неблокирующий Hot Reload (`HotReloadEngine.cs`) | Шифрование трафика (в TAlpha не требуется для локального сервера) |
| **Вход и Базовая синхронизация** | ✅ | `GameServer.Login.cs`: полный хендшейк (`ScSyncBaseData` .. `ScSyncAllRoleScene`, `ScEnterSceneNotify`), `StrIdNumTable.json` (`scene_name_id`) | Расширенные таблицы наград/достижений/гайдов |
| **Каноничный старт с нуля (Пролог)** | ✅ | `WorldSaveState.CreateNewStarter()`: `map01_dg003` (`SceneId=11`), `(825.11, 14.602, 421.61)`, `chr_0003_endmin`, `mission_mai_e0m1` (`q#1`), стартовый FMV-скрипт `10002` (`fmv_e0m1_1.usm`) -> по `isBeginFMVOver` переход в `q#2` (`Area_GuidePost_01`) + запуск `5`, `20006` | Живой прогон клиентом до выхода из пролога и дошлифовка тонких UX-деталей |
| **Сохранения на диск (Per-UID)** | ✅ | `PlayerSaveManager.cs`: `world.json`, `inventory.json`, `missions.json`, `level_scripts.json` в `%APPDATA%\Alicia\saves\<uid>\` | Отдельные сейвы экипировки, прокачки отряда, фабрики и почты |
| **Сцены и AOI-стриминг** | ✅ | `GameServer.Scene.cs`, `SceneInterestManager.cs`: загрузка всех сущностей (включая `defaultHide`), пул раскрываемых объектов (`RevealEntities`/`HideEntities`), `ScObjectEnterView`/`ScObjectLeaveView` | Стриминг дочерних sub-level слоёв по редким триггерам |
| **LevelScripts (Скрипты уровня)** | ✅ | `LevelScriptGraphExecutor.cs`, `LevelScriptManager.Runtime.cs`: универсальный граф-раннер (`OnScriptStart`, `OnScriptActive`, `OnCustomEvent`, `OnAnyEntityDie`, `OnGuideGroupComplete`, `OnPropertyChanged`, `ShowEntity/List`, `SwitchInt`, `SetBool`, `SetIntIncrease`) | Доп. экшены для поздних глав/фабрики по мере тестирования |
| **Миссии, Квесты, Диалоги, Гайды** | ✅ | `missions_catalog.json` (`164` миссии, `1,147` квестов), `MissionManager.cs`: авто-оценка реальных `conditionId` (`CheckLevelScriptPropertyBool/Int`, `ReachDestination`, `CheckTalkFinish`, `CheckGuideGroupComplete`, `CheckInteractiveBool`, `KillSpecificEnemy`) и авто-раскрытие `int_mission_area` | Награды за квесты, авто-цепочки между главами и разблокировка систем по сюжету |
| **Интерактивы мира** | 🔧 | Загружено `2,581` интерактивов (`81` в `map01_dg003`), базовый обработчик триггеров и свойств | Индивидуальная логика сундуков, дверей, терминалов, телепортов и выдача лута из `RewardTable.json` |
| **Боёвка и Враги** | 🔧 | `GameServer.Combat.cs`: `405` врагов по сценам, спавн через GM, базовое возрождение и синхронизация HP/SP (`ScSyncAttr`, `ScCharSyncStatus`) | Реальная формула урона, АИ/агро врагов, статусные эффекты, статы оружия/экипировки и дроп |
| **Персонажи, Оружие и Снаряжение** | 🔧 | `9` персонажей, `31` оружие, `144` экипа загружены; переключение `prologue` / `freeroam` | Пакеты прокачки уровня, прорыва, смены отряда, надевания оружия/экипировки |
| **Инвентарь и Валюты** | 🔧 | `ScItemBagSync`, `ScSyncWallet`, `give` GM-команда, сохранение `inventory.json` | Автоматический подбор лута, расходники, крафт |
| **GM-консоль (UI & Чат)** | ✅ | `GameServer.Gm.cs`: `help`, `pos`, `heal`, `unlock`, `tp`, `spawn`, `give`, `prologue`, `freeroam`, `quest next`, `save`, `reload`, `cls` | Дополнение по мере появления новых систем |
| **Фабрика (AIC)** | ❌ | Только минимальная заглушка `ScFactorySyncContext` при логине | Постройки, конвейеры, энергосеть, рецепты, тик симуляции |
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
