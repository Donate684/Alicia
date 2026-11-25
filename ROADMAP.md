# Alicia — Дорожная карта и статус восстановления *Arknights: Endfield (TAlpha 0.1.4)*

> Живой трекер прогресса: что уже восстановлено из реальных ресурсов игры, что работает частично, чего пока нет и какой следующий шаг.
> Держим синхронную копию в корне (`ROADMAP.md`) и в репозитории (`Alicia/ROADMAP.md`).

---

## 1. Реальные ресурсы игры (VFS & Assets)

- [x] **VFS-ключ расшифровки извлечён** (`KeyDumper` -> ChaCha20 ключ найден, 8 `.blc` файлов = `9,976` записей, `main.json` = `20,577` ассетов в `9,877` `.ab` бандлах)
- [x] **Конфиги уровней** -> `Alicia/assets/config/level_data/` (`91` файл `*_lv_data*.json`, `22` сцены: `939` врагов, `3,069` интерактивных объектов, `LevelScripts`)
- [x] **Таблицы SparkBuffer** -> `Alicia/assets/tables/*.json` (`91` таблица: `9` персонажей, `31` оружие, `144` экипировки, `540` предметов, `415` наград, `32` сцены)
- [x] **Глобальный каталог миссий и условий** -> `Alicia/assets/config/missions_catalog.json` (`164` миссии и `1,147` квестов декодированы из `170` бандлов `Gameplay/Mission/*.ab` с реальными hex `conditionId` и `ManagedReferencesRegistry`-условиями)
- [x] **Деревья диалогов** -> `Alicia/assets/config/dialog/` (`494` `DialogTree` JSON)
- [x] **Lua-скрипты клиента** -> `extracted/luascripts/` (`354` расшифрованных Lua-файла)

---

## 2. Матрица готовности систем сервера

| Подсистема | Статус | Что есть сейчас и где лежит | Чего ещё не хватает |
| :--- | :---: | :--- | :--- |
| **Сеть, Protobuf и Hot Reload UI** | ✅ | `ConfigServer.cs` (HTTP `:21041`), `GameServer.cs` (TCP `:1337`), `FrameCodec.cs`, `CsMergeMsg`, Avalonia Dashboard + Sniffer + неблокирующий Hot Reload (`HotReloadEngine.cs`) | Шифрование трафика (в TAlpha не требуется для локального сервера) |
| **Вход и Базовая синхронизация** | ✅ | `GameServer.Login.cs`: полный хендшейк (`ScSyncBaseData` .. `ScSyncAllRoleScene`, `ScEnterSceneNotify`), `StrIdNumTable.json` (`scene_name_id`) | Расширенные таблицы наград/достижений/гайдов |
| **Каноничный пролог (`map01_dg003`) -> Выход в мир** | ✅ | Полный живой проход от `10002` (вводный ролик) через `q#1..q#10`, барьер `107`, 6 волн арены `10000` (`CsSceneCreateEntity`), сферу `115`, `q#14..q#99`, оба финальных FMV `10001` -> авто-переход в `map01_lv001` (в 0.1.4 отсутствует геометрия InnerTower `(596, 10, 1163)`) | По желанию — авто-выдача первой сюжетной ветки в открытом мире |
| **Сохранения на диск (Per-UID)** | ✅ | `PlayerSaveManager.cs`: `world.json`, `inventory.json`, `missions.json`, `level_scripts.json` в `%APPDATA%\Alicia\saves\<uid>\` | Отдельные сейвы экипировки, прокачки отряда, фабрики и почты |
| **Сцены и AOI-стриминг** | ✅ | `GameServer.Scene.cs`, `SceneInterestManager.cs`: `RevealEntities`/`HideEntities`, `ScObjectEnterView`/`ScObjectLeaveView`, полная конвертация свойств `Vector3`/`Float` (`ConvertProperties`) | Доп. фильтрация или стриминг особых слоёв в `map01_lv001`/`lv002` |
| **LevelScripts (Скрипты уровня)** | ✅ | `LevelScriptGraphExecutor.cs`, `LevelScriptManager.Runtime.cs`: универсальный граф-раннер + `PropertiesByScene` persistence + деактивация одноразовых скриптов | Доп. экшены для поздних глав/фабрики по мере тестирования |
| **Миссии, Квесты, Диалоги, Гайды** | ✅ | `missions_catalog.json` (`164` миссии, `1,147` квестов), `MissionManager.cs`: авто-оценка реальных `conditionId` + авто-раскрытие `int_mission_area` + `CsBitsetAdd`/`ScBitsetAdd` | Награды за квесты, авто-цепочки между главами и разблокировка систем по сюжету |
| **Интерактивы мира** | 🔧 | Загружено `3,069` интерактивов, базовый обработчик триггеров и `ConvertProperties` (вкл. `Vector3` и `Float`) | Индивидуальная логика сундуков, дверей, терминалов, телепортов и выдача лута из `RewardTable.json` |
| **Боёвка и Враги** | 🔧 | `GameServer.Combat.cs`: `939` врагов по сценам, волны через `CsSceneCreateEntity`/`ScSceneCreateEntity`, базовое возрождение и синхронизация HP/SP | Реальная формула урона, ИИ/агро врагов, статусные эффекты, статы оружия/экипировки и дроп |
| **Персонажи, Оружие и Снаряжение** | 🔧 | `9` персонажей, `31` оружие, `144` экипа загружены; переключение `prologue` / `freeroam` | Пакеты прокачки уровня, прорыва, смены отряда, надевания оружия/экипировки |
| **Инвентарь и Валюты** | 🔧 | `ScItemBagSync`, `ScSyncWallet`, `give` GM-команда, сохранение `inventory.json` | Автоматический подбор лута, расходники, крафт |
| **GM-консоль (UI & Чат)** | ✅ | `GameServer.Gm.cs`: `help`, `pos`, `heal`, `unlock`, `tp`, `spawn`, `give`, `prologue`, `freeroam`, `quest next`, `save`, `reload`, `cls` | Дополнение по мере появления новых систем |
| **Фабрика (AIC)** | ❌ | Только минимальная заглушка `ScFactorySyncContext` при логине | Постройки, конвейеры, энергосеть, рецепты, тик симуляции |
| **Гача / Почта / Магазин / Данжи** | ❌ | Пустые списки на входе (`ScSyncAllMail` без дублей) | Баннеры, выдача писем с наградами, обменники, инстанс-волны |

Обозначения: `✅` работает как база · `🔧` каркас реализован, требуется доработка/проверка в клиенте · `❌` пока не реализовано.

---

## 3. Что уже закрыто (Пролог + Движок скриптов/миссий)

1. Контракты истории/сущностей/скриптов в `StoryPackets.cs` и `GamePackets.cs` (`SceneMonster` `OriginId`/`Level`, `SceneInteractive` `OriginId`/`Properties`, `CsSceneCreateEntity`, `CsSceneDestroyEntity`, `CsBitsetAdd`, `CsSceneMoveStateSet`).
2. Глобальный каталог миссий `missions_catalog.json` (`164` миссии, `1,147` квестов) + `MissionConfigLoader.cs` + `MissionManager.cs` + `LevelScriptGraphExecutor` + `LevelScriptManager.Runtime.cs`.
3. Живой пролог `map01_dg003` пройден полностью в клиенте `Endfield_TAlpha 0.1.4`: вводный FMV `10002`, триггеры, барьер `107`, 6 волн арены `10000`, сфера `115` (`deact [19, 10000]`), два финальных FMV `10001` (`fmv_e0m1_3`, `fmv_e0m1_4`) и автоматический переход в `map01_lv001` (коммит `526484f`).
4. Исправлена сериализация `Vector3`/`Float`-свойств интерактивов в `SceneInterestManager` (реюз `LevelScriptManager.ConvertProperties`, устранён клиентский краш `_Handle_ObjectEnterView`).

---

## 4. Куда движемся дальше (План следующих этапов)

1. **Этап 1 (Следующий шаг): Живой тест открытого мира `map01_lv001` (Valley IV)**
   - Проверить спавн и перемещение в `map01_lv001` с отрядом из 4 операторов.
   - Собрать из **Packet Sniffer** `[UNHANDLED]` пакеты (взаимодействие с телепортами/лагерями/сундуками/NPC, `CsFactory*`, смена лидера отряда).
2. **Этап 2: Интерактивы мира, Диалоги NPC и Награды**
   - Подключить реальную выдачу лута (`RewardTable.json` / `RewardDropTable.json`) для сундуков/квестов и обработчики `CsSceneRest` / репатриации / телепорт-точек.
3. **Этап 3: Боёвка, Статы и Прокачка отряда**
   - Подтянуть реальные статы из `Character.json` / `Weapon.json` / `Equip.json`, реализовать урон/смерть мобов/дроп и смену/добавление персонажей в отряд.
4. **Этап 4: Сюжетная ветка `map01_lv001` / `map01_dg001` и разблокировка систем**
   - Настроить авто-выдачу/проверку доступных миссий в открытом мире, `ScSyncAllUnlock` и награды.
5. **Этап 5: Базовая Фабрика (AIC)**
   - Разобрать пакеты постройки/подключения (`ScFactorySyncContext`, `CsFactory*`) и реализовать минимальный рабочий цикл производства.
