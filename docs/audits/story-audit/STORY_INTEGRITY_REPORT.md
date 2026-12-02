# Отчёт целостности основной сюжетной линии (`story-audit`)

- Стартовая миссия: `mission_mai_e0m1`
- Catalog SHA-256: `3ACA4A4F48532B1F18C93CE8A7526CED3ABB7ADA8F4D7541399B4CA39E062347`
- Локальные исходники: `OriginalIndex=True`, `OriginalMissionExports=True`

> **Provenance:** `[catalog]`, `[route-reconstruction]`, `[entry-evidence]`, `[missing-edge]`. Алфавитная сортировка и числовые суффиксы ID никогда не используются как переходы.

## Сводка

| Метрика | Значение |
|---|---:|
| Достижимых миссий в цепочке | 17 |
| Миссий разрыва в эпизоде (`GapUnlinked`) | 3 |
| Проанализировано квестов | 471 |
| Миссий с `MissionRouteDefinition` (`mission-routes.json`) | 3 |
| Миссий с противоречием порядка (`catalog` vs `Index`/dict) | 18 |
| Квестов с риском авто-скипа (`AutoSkipRisk`) | 79 |
| Квестов с авто-закрытием при accept/reconcile | 11 |
| Квестов с риском софтлока (`SoftlockRisk`) | 62 |
| Шагов с reconstruction-маркерами | 41 |
| Всего находок (`CriticalFindings`) | 92 |

## Маршрут основной сюжетной ветки

| # | Миссия | Эпизод | Сцена | Маршрутизация | Следующая миссия (Provenance) | Порядок | Квесты | AutoSkip | Softlock | Реконструкции |
|---:|---|---|---|---|---|---|---:|---:|---:|---|
| 1 | `mission_mai_e0m1` | `episode_mai_0` | `map01_dg003` | `CatalogFallback` | [catalog] `mission_mai_e1m1` (NextMissions) | `CONTRADICTION` | 22 | 1 | 11 | ReconcileSceneTransition |
| 2 | `mission_mai_e1m1` | `episode_mai_1` | `map01_dg001` | `CatalogFallback` | [catalog] `mission_mai_e1m2` (NextMissions) | `CONTRADICTION` | 16 | 4 | 1 | - |
| 3 | `mission_mai_e1m2` | `episode_mai_1` | `map01_lv001` | `CatalogFallback` | [catalog] `mission_mai_e1m3` (NextMissions) | `CONTRADICTION` | 37 | 9 | 2 | - |
| 4 | `mission_mai_e1m3` | `episode_mai_1` | `map01_lv001` | `CatalogFallback` | [catalog] `mission_mai_e1m4` (NextMissions) | `CONTRADICTION` | 25 | 4 | 4 | - |
| 5 | `mission_mai_e1m4` | `episode_mai_1` | `map01_lv001` | `CatalogFallback` | [catalog] `mission_mai_e1m5` (NextMissions) | `CONTRADICTION` | 26 | 7 | 1 | - |
| 6 | `mission_mai_e1m5` | `episode_mai_1` | `` | `CatalogFallback` | [catalog] `mission_mai_e1m6` (NextMissions) | `CONTRADICTION` | 27 | 9 | 5 | - |
| 7 | `mission_mai_e1m6` | `episode_mai_1` | `map01_lv002` | `CatalogFallback` | [catalog] `mission_mai_e1m7` (NextMissions) | `CONTRADICTION` | 17 | 1 | 2 | [entry-evidence] mission-entry-evidence.json |
| 8 | `mission_mai_e1m7` | `episode_mai_1` | `map01_lv002` | `ReviewedRoute` | [catalog] `mission_mai_e1m8` (NextMissions) | `CONTRADICTION` | 14 | 3 | 1 | [entry-evidence] mission-entry-evidence.json, mission-dialog-evidence.json, mission-routes.json |
| 9 | `mission_mai_e1m8` | `episode_mai_1` | `map01_lv002` | `CatalogFallback` | [catalog] `mission_mai_e1m10` (NextMissions) | `CONTRADICTION` | 19 | 4 | 0 | TravelStage, [entry-evidence] mission-entry-evidence.json |
| 10 | `mission_mai_e1m10` | `episode_mai_1` | `map01_lv001` | `ReviewedRoute` | [catalog] `mission_mai_e1m9` (NextMissions) | `ok` | 5 | 1 | 1 | [entry-evidence] mission-entry-evidence.json, mission-routes.json |
| 11 | `mission_mai_e1m9` | `episode_mai_1` | `map01_lv001` | `CatalogFallback` | [catalog] `mission_mai_e2m1` (NextMissions) | `CONTRADICTION` | 39 | 3 | 2 | [entry-evidence] mission-entry-evidence.json |
| 12 | `mission_mai_e2m1` | `episode_mai_2` | `map01_lv003` | `CatalogFallback` | [catalog] `mission_mai_e2m2` (NextMissions) | `CONTRADICTION` | 48 | 7 | 4 | mission-arrival-evidence.json |
| 13 | `mission_mai_e2m2` | `episode_mai_2` | `map01_lv005` | `CatalogFallback` | [catalog] `mission_mai_e2m3` (NextMissions) | `CONTRADICTION` | 42 | 9 | 1 | EnemyDeathPropertyService, [entry-evidence] mission-entry-evidence.json, mission-arrival-evidence.json |
| 14 | `mission_mai_e2m3` | `episode_mai_2` | `map01_lv005` | `CatalogFallback` | [catalog] `mission_mai_e2m4` (NextMissions) | `CONTRADICTION` | 34 | 4 | 0 | [entry-evidence] mission-entry-evidence.json, mission-arrival-evidence.json |
| 15 | `mission_mai_e2m4` | `episode_mai_2` | `map01_lv005` | `ReviewedRoute` | [route-reconstruction] `mission_mai_e2m5` (Route.NextMissionId) | `CONTRADICTION` | 7 | 0 | 1 | mission-routes.json |
| 16 | `mission_mai_e2m5` | `episode_mai_2` | `map01_lv006` | `CatalogFallback` | [catalog] `mission_mai_e2m9` (NextMissions) | `CONTRADICTION` | 30 | 5 | 0 | BarrierVisibilityProjection, ConsoleDoorStateService, QuestActorStartupService, [entry-evidence] mission-entry-evidence.json |
| 17 | `mission_mai_e2m9` | `episode_mai_2` | `map01_lv006` | `CatalogFallback` | [missing-edge] `MissingNextEdge` | `ok` | 5 | 1 | 2 | - |
| GAP | `mission_mai_e2m7` | `episode_mai_2` | `map01_lv006` | `CatalogFallback` | [catalog] `mission_mai_e2m8` (NextMissions) | `CONTRADICTION` | 18 | 2 | 16 | - |
| GAP | `mission_mai_e2m8` | `episode_mai_2` | `map01_lv006` | `CatalogFallback` | [missing-edge] `MissingNextEdge` | `CONTRADICTION` | 19 | 3 | 5 | - |
| GAP | `mission_mai_e2m6` | `episode_mai_2` | `map01_lv006` | `CatalogFallback` | [missing-edge] `MissingNextEdge` | `CONTRADICTION` | 21 | 2 | 3 | - |

## Критические риски скипа, софтлоков, порядка и разрывов

| Severity | Категория | Миссия | Квест | Суть | Детали |
|---|---|---|---|---|---|
| `Medium` | `OrderContradiction` | `mission_mai_e0m1` | `-` | Visible quest order contradiction in 'mission_mai_e0m1' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=True |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#1` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#1' | Script map01_dg003/10002 has unsupported nodes: BlackScreenSpecAction. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#6` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#6' | Script map01_dg003/19 uses 7 client-physics TriggerObserver header(s).; Script map01_dg003/19 has unsupported nodes: BlackScreenSpecAction, ChangeEnvironment, ClearMainCharFocusTarget, EntityMoveToWithDuration, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, ManuallyStopGuideGroup, RestoreCharacterGait, SetCharacterGait, SetEnablePlayerAction, SetMainCharFocusTarget, ShowUIToast_DevOnly, TeleportToTarget, Vector3GetterPlus. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#10` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#10' | Script map01_dg003/10 has unsupported nodes: AddBuffToTarget, CameraShake, FinishBuff, GetEntityPosition, GetMainCharacter, PlayAudiAtPosition, SetEnablePlayerAction, SetMoveAxisLimit, ShowUIToast_DevOnly. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#100` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#100' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#101` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#101' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#102` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#102' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#103` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#103' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#104` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#104' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#105` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#105' | Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#13` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#13' | Script map01_dg003/14 uses 1 client-physics TriggerObserver header(s).; Script map01_dg003/14 has unsupported nodes: BlackScreenSpecAction, GetCurrentCameraController, OverrideCameraParams, SetEnablePlayerAction, SetMoveAxisLimit, ShowUIToast_DevOnly, TeleportToTarget. |
| `Medium` | `SoftlockRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#99` | Softlock / missing-producer risk on 'mission_mai_e0m1_q#99' | Script map01_dg003/10001 has unsupported nodes: BlackScreenSpecAction, ClearMainCharFocusTarget. |
| `Medium` | `AutoSkipRisk` | `mission_mai_e0m1` | `mission_mai_e0m1_q#17` | Auto-skip / auto-close risk on 'mission_mai_e0m1_q#17' (ReconcileSceneTransition(map01_dg003)) | Completed by ReconcileSceneTransition in map01_dg003 (post-FMV corridor workaround). |
| `Medium` | `OrderContradiction` | `mission_mai_e1m1` | `-` | Visible quest order contradiction in 'mission_mai_e1m1' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m1` | `mission_mai_e1m1_q#701` | Softlock / missing-producer risk on 'mission_mai_e1m1_q#701' | EnterMissionAreaId 'hiddenQuestMA01' missing in scene 'map01_dg001'.; Script map01_dg001/10001 has unsupported nodes: GetCurrentCameraController, OverrideCameraParams, PlayRadio. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m2` | `-` | Visible quest order contradiction in 'mission_mai_e1m2' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m2` | `mission_mai_e1m2_q#40` | Softlock / missing-producer risk on 'mission_mai_e1m2_q#40' | EnterMissionAreaId 'ma_e1m2_q1_04' missing in scene 'map01_lv001'. |
| `High` | `SoftlockRisk` | `mission_mai_e1m2` | `mission_mai_e1m2_q#45` | Softlock / missing-producer risk on 'mission_mai_e1m2_q#45' | EnterMissionAreaId 'ma_e1m2_q1_04' missing in scene 'map01_lv001'. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m3` | `-` | Visible quest order contradiction in 'mission_mai_e1m3' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m3` | `mission_mai_e1m3_q#1` | Softlock / missing-producer risk on 'mission_mai_e1m3_q#1' | Script map01_lv001/10003 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, ManuallyStartGuideGroup, SetEnablePlayerAction, SetEnablePlayerMove. |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m3` | `mission_mai_e1m3_q#5.1` | Softlock / missing-producer risk on 'mission_mai_e1m3_q#5.1' | Script map01_lv001/10011 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, PlayRadio, SetEnablePlayerAction, SetEnablePlayerMove. |
| `High` | `SoftlockRisk` | `mission_mai_e1m3` | `mission_mai_e1m3_q#9` | Softlock / missing-producer risk on 'mission_mai_e1m3_q#9' | EnterMissionAreaId 'doorFront01.1' missing in scene 'map01_lv001'.; Script map01_lv001/10002 has unsupported nodes: GetCurrentCameraController, OverrideCameraParams, SetEnablePlayerAction, SetEnablePlayerMove, TeleportToPosition. |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m3` | `mission_mai_e1m3_q#12` | Softlock / missing-producer risk on 'mission_mai_e1m3_q#12' | Script map01_lv001/10007 has unsupported nodes: PlayRadio. |
| `Medium` | `AutoSkipRisk` | `mission_mai_e1m3` | `mission_mai_e1m3_q#13` | Auto-skip / auto-close risk on 'mission_mai_e1m3_q#13' (ReconcileTerminalQuests(CompletionQuestId)) | CompletionQuestId with AutoSucceed & 0 objectives auto-closes immediately inside DispatchMissionUpdateNotificationsAsync when in matching scene. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m4` | `-` | Visible quest order contradiction in 'mission_mai_e1m4' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m4` | `mission_mai_e1m4_q#10` | Softlock / missing-producer risk on 'mission_mai_e1m4_q#10' | EnterMissionAreaId 'ma_e1m4_endfieldNPC' missing in scene 'map01_lv001'. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m5` | `-` | Visible quest order contradiction in 'mission_mai_e1m5' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#4` | Softlock / missing-producer risk on 'mission_mai_e1m5_q#4' | EnterMissionAreaId 'ma_e1m5_storagebox' missing in scene 'map01_lv002'. |
| `High` | `SoftlockRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#5` | Softlock / missing-producer risk on 'mission_mai_e1m5_q#5' | EnterMissionAreaId 'ma_e1m5_storagebox' missing in scene 'map01_lv002'.; Condition 'OnBuildingPanelOpen' (5919fb27) has no server evaluator. |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#6` | Softlock / missing-producer risk on 'mission_mai_e1m5_q#6' | Script map01_lv002/10016 uses 1 client-physics TriggerObserver header(s).; Script map01_lv002/10016 has unsupported nodes: PlayRadio, ShowUIToast. |
| `High` | `AutoSkipRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#11-1` | Auto-skip / auto-close risk on 'mission_mai_e1m5_q#11-1' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=3, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `High` | `SoftlockRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#11-1` | Softlock / missing-producer risk on 'mission_mai_e1m5_q#11-1' | Zero-objective visible quest 'mission_mai_e1m5_q#11-1' has no completion producer (stalls progression). |
| `High` | `SoftlockRisk` | `mission_mai_e1m5` | `mission_mai_e1m5_q#8-1` | Softlock / missing-producer risk on 'mission_mai_e1m5_q#8-1' | EnterMissionAreaId 'ma_e1m5_tothehole' missing in scene 'map01_lv002'. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m6` | `-` | Visible quest order contradiction in 'mission_mai_e1m6' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m6` | `mission_mai_e1m6_q#bfb1a2` | Softlock / missing-producer risk on 'mission_mai_e1m6_q#bfb1a2' | Script map01_lv002/20003 uses 3 client-physics TriggerObserver header(s).; Script map01_lv002/20003 has unsupported nodes: PlayRadio, SetBoolInvert. |
| `Medium` | `SoftlockRisk` | `mission_mai_e1m6` | `mission_mai_e1m6_q#63e8ea` | Softlock / missing-producer risk on 'mission_mai_e1m6_q#63e8ea' | Script map01_lv002/20003 uses 3 client-physics TriggerObserver header(s).; Script map01_lv002/20003 has unsupported nodes: PlayRadio, SetBoolInvert. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m7` | `-` | Visible quest order contradiction in 'mission_mai_e1m7' | Route=ReviewedRoute; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m7` | `mission_mai_e1m7_q2` | Softlock / missing-producer risk on 'mission_mai_e1m7_q2' | KillSpecificEnemy '961' missing in scene 'map01_lv002'.; KillSpecificEnemy '962' missing in scene 'map01_lv002'.; KillSpecificEnemy '963' missing in scene 'map01_lv002'. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m8` | `-` | Visible quest order contradiction in 'mission_mai_e1m8' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m10` | `mission_mai_e1m10_q#21` | Softlock / missing-producer risk on 'mission_mai_e1m10_q#21' | Condition 'CheckQuestSubmitItem' (5523da52) has no server evaluator. |
| `Medium` | `OrderContradiction` | `mission_mai_e1m9` | `-` | Visible quest order contradiction in 'mission_mai_e1m9' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e1m9` | `mission_mai_e1m9_q#6049a2` | Softlock / missing-producer risk on 'mission_mai_e1m9_q#6049a2' | AND CombineCondition '5c8bb174' has 5 item subconditions; EvaluateItemConditionValue short-circuits on the first child. |
| `High` | `SoftlockRisk` | `mission_mai_e1m9` | `mission_mai_e1m9_q#5dcc0d` | Softlock / missing-producer risk on 'mission_mai_e1m9_q#5dcc0d' | Condition 'OnBuildingPanelOpen' (fdfccbc7) has no server evaluator. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m1` | `-` | Visible quest order contradiction in 'mission_mai_e2m1' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e2m1` | `mission_mai_e2m1_q#001` | Softlock / missing-producer risk on 'mission_mai_e2m1_q#001' | EnterMissionAreaId 'ma_e2m1_shawna' missing in scene 'map01_lv001'. |
| `Medium` | `SoftlockRisk` | `mission_mai_e2m1` | `mission_mai_e2m1_q#2` | Softlock / missing-producer risk on 'mission_mai_e2m1_q#2' | Script map01_lv003/10012 uses 1 client-physics TriggerObserver header(s).; Script map01_lv003/10012 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, PlayRadio, SetEnablePlayerAction, SetEnablePlayerMove. |
| `High` | `SoftlockRisk` | `mission_mai_e2m1` | `mission_mai_e2m1_q#15` | Softlock / missing-producer risk on 'mission_mai_e2m1_q#15' | EnterMissionAreaId 'ma_e2m1_bossfight' missing in scene 'map01_lv003'.; Script map01_lv003/10 uses 2 client-physics TriggerObserver header(s).; Script map01_lv003/10 has unsupported nodes: BlackScreenSpecAction, EntityToString, PlayAudio, PlayRadio, SetTargetForceInFight, TeleportToPosition, WaitForOneFrame. |
| `High` | `SoftlockRisk` | `mission_mai_e2m1` | `mission_mai_e2m1_q#16` | Softlock / missing-producer risk on 'mission_mai_e2m1_q#16' | EnterMissionAreaId 'ma_e2m1_bossfight' missing in scene 'map01_lv003'. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m2` | `-` | Visible quest order contradiction in 'mission_mai_e2m2' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e2m2` | `mission_mai_e2m2_q#2_q3` | Softlock / missing-producer risk on 'mission_mai_e2m2_q#2_q3' | EnterMissionAreaId 'mai_e2m2_q_2)q3' missing in scene 'map01_lv005'. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m3` | `-` | Visible quest order contradiction in 'mission_mai_e2m3' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `Medium` | `OrderContradiction` | `mission_mai_e2m4` | `-` | Visible quest order contradiction in 'mission_mai_e2m4' | Route=ReviewedRoute; IndexDisagrees=True; DictDisagrees=False |
| `High` | `SoftlockRisk` | `mission_mai_e2m4` | `mission_mai_e2m4_q#20` | Softlock / missing-producer risk on 'mission_mai_e2m4_q#20' | EnterMissionAreaId 'ma_e2m4_view1' missing in scene 'map01_lv005'. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m5` | `-` | Visible quest order contradiction in 'mission_mai_e2m5' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `MissingEdge` | `mission_mai_e2m9` | `-` | Main story chain terminates at 'mission_mai_e2m9' without outgoing link | No NextMissions, Route.NextMissionId, or non-terminal Episode successor (IsLastMission=True). Episode 'episode_mai_2' declares EndMissionId='mission_mai_e2m8'. |
| `High` | `AutoSkipRisk` | `mission_mai_e2m9` | `mission_mai_e2m9_q#634bd2` | Auto-skip / auto-close risk on 'mission_mai_e2m9_q#634bd2' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=4, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `High` | `SoftlockRisk` | `mission_mai_e2m9` | `mission_mai_e2m9_q#634bd2` | Softlock / missing-producer risk on 'mission_mai_e2m9_q#634bd2' | Zero-objective visible quest 'mission_mai_e2m9_q#634bd2' has no completion producer (stalls progression). |
| `High` | `SoftlockRisk` | `mission_mai_e2m9` | `mission_mai_e2m9_q#473cbd` | Softlock / missing-producer risk on 'mission_mai_e2m9_q#473cbd' | Terminal quest 'mission_mai_e2m9_q#473cbd' has no outgoing mission edge ([missing-edge]). |
| `Medium` | `OrderContradiction` | `mission_mai_e2m7` | `-` | Visible quest order contradiction in 'mission_mai_e2m7' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `AutoSkipRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#ef95dc` | Auto-skip / auto-close risk on 'mission_mai_e2m7_q#ef95dc' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=4, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#ef95dc` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#ef95dc' | Zero-objective visible quest 'mission_mai_e2m7_q#ef95dc' has no completion producer (stalls progression). |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#b21388` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#b21388' | EnterMissionAreaId '1' missing in scene 'map01_lv006'.; ReachDestination area '1' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#03489d` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#03489d' | EnterMissionAreaId 'talk1' missing in scene 'map01_lv006'.; ReachDestination area 'talk1' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#03232` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#03232' | EnterMissionAreaId '2' missing in scene 'map01_lv006'.; ReachDestination area '2' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#5d119d` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#5d119d' | EnterMissionAreaId '3' missing in scene 'map01_lv006'.; ReachDestination area '3' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#96a6ba` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#96a6ba' | EnterMissionAreaId 'up' missing in scene 'map01_lv006'.; ReachDestination area 'up' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#9b878a` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#9b878a' | EnterMissionAreaId 'gaotai' missing in scene 'map01_lv006'.; ReachDestination area 'gaotai' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#584953` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#584953' | EnterMissionAreaId '4' missing in scene 'map01_lv006'.; ReachDestination area '4' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#25e2e4` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#25e2e4' | EnterMissionAreaId 'battle' missing in scene 'map01_lv006'.; ReachDestination area 'battle' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#b4c9c5` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#b4c9c5' | EnterMissionAreaId '6' missing in scene 'map01_lv006'.; ReachDestination area '6' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#2a5404` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#2a5404' | EnterMissionAreaId '5' missing in scene 'map01_lv006'.; ReachDestination area '5' missing in scene 'map01_lv006'. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#2a33` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#2a33' | EnterMissionAreaId '5' missing in scene 'map01_lv006'.; ReachDestination area '7' missing in scene 'map01_lv006'. |
| `Medium` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#6c5683` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#6c5683' | Script map01_lv006/30002 uses 8 client-physics TriggerObserver header(s).; Script map01_lv006/30002 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#a84576` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#a84576' | EnterMissionAreaId 'hidden5' missing in scene 'map01_lv006'. |
| `Medium` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#6c56` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#6c56' | Script map01_lv006/30002 uses 8 client-physics TriggerObserver header(s).; Script map01_lv006/30002 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition. |
| `High` | `SoftlockRisk` | `mission_mai_e2m7` | `mission_mai_e2m7_q#b2db97` | Softlock / missing-producer risk on 'mission_mai_e2m7_q#b2db97' | Mutual/external gate on 'mission_mai_e2m6' without incoming main edge. |
| `High` | `MissingEdge` | `mission_mai_e2m7` | `-` | Unlinked episode mission 'mission_mai_e2m7' | Present in 'episode_mai_2' (EndMissionId=mission_mai_e2m8) without a declared incoming transition from the main chain. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m8` | `-` | Visible quest order contradiction in 'mission_mai_e2m8' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `AutoSkipRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#000` | Auto-skip / auto-close risk on 'mission_mai_e2m8_q#000' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=0, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `High` | `SoftlockRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#000` | Softlock / missing-producer risk on 'mission_mai_e2m8_q#000' | Zero-objective visible quest 'mission_mai_e2m8_q#000' has no completion producer (stalls progression). |
| `High` | `AutoSkipRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#default` | Auto-skip / auto-close risk on 'mission_mai_e2m8_q#default' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=3, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `Medium` | `SoftlockRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#1.5` | Softlock / missing-producer risk on 'mission_mai_e2m8_q#1.5' | Script map01_lv006/30011 uses 5 client-physics TriggerObserver header(s).; Script map01_lv006/30011 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, BlockBattleMusic, ContextSetBool, CreateEffectAtPosition, EntityToString, FinishEffect, GetCurrentCameraController, GetMainCharacter, OverrideCameraParams, PlayAudio, PrepareSubBlackboard, RaiseLevelEvent, SetFloat, ShowUIToast_DevOnly, TeleportToPosition. |
| `Medium` | `SoftlockRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#3` | Softlock / missing-producer risk on 'mission_mai_e2m8_q#3' | Script map01_lv006/30011 uses 5 client-physics TriggerObserver header(s).; Script map01_lv006/30011 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, BlockBattleMusic, ContextSetBool, CreateEffectAtPosition, EntityToString, FinishEffect, GetCurrentCameraController, GetMainCharacter, OverrideCameraParams, PlayAudio, PrepareSubBlackboard, RaiseLevelEvent, SetFloat, ShowUIToast_DevOnly, TeleportToPosition. |
| `High` | `SoftlockRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#4` | Softlock / missing-producer risk on 'mission_mai_e2m8_q#4' | Terminal quest 'mission_mai_e2m8_q#4' has no outgoing mission edge ([missing-edge]). |
| `High` | `SoftlockRisk` | `mission_mai_e2m8` | `mission_mai_e2m8_q#002` | Softlock / missing-producer risk on 'mission_mai_e2m8_q#002' | EnterMissionAreaId 'mission_mai_e2m8_q002' missing in scene 'map01_lv006'. |
| `High` | `MissingEdge` | `mission_mai_e2m8` | `-` | Unlinked episode mission 'mission_mai_e2m8' | Present in 'episode_mai_2' (EndMissionId=mission_mai_e2m8) without a declared incoming transition from the main chain. |
| `Medium` | `OrderContradiction` | `mission_mai_e2m6` | `-` | Visible quest order contradiction in 'mission_mai_e2m6' | Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False |
| `High` | `AutoSkipRisk` | `mission_mai_e2m6` | `mission_mai_e2m6_q#7dfd17` | Auto-skip / auto-close risk on 'mission_mai_e2m6_q#7dfd17' (UnprotectedZeroObjectiveAutoSucceed) | 0-objective AutoSucceed visible stage (TriggerReason=4, EntryVerified=False, CompletionDialogId=none) has no safe producer or guard. |
| `High` | `SoftlockRisk` | `mission_mai_e2m6` | `mission_mai_e2m6_q#7dfd17` | Softlock / missing-producer risk on 'mission_mai_e2m6_q#7dfd17' | Zero-objective visible quest 'mission_mai_e2m6_q#7dfd17' has no completion producer (stalls progression). |
| `High` | `SoftlockRisk` | `mission_mai_e2m6` | `mission_mai_e2m6_q#ce7a91` | Softlock / missing-producer risk on 'mission_mai_e2m6_q#ce7a91' | Script map01_lv006/30003 uses 10 client-physics TriggerObserver header(s).; Script map01_lv006/30003 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition.; Terminal quest 'mission_mai_e2m6_q#ce7a91' has no outgoing mission edge ([missing-edge]). |
| `High` | `SoftlockRisk` | `mission_mai_e2m6` | `mission_mai_e2m6_q#fae685` | Softlock / missing-producer risk on 'mission_mai_e2m6_q#fae685' | Mutual/external gate on 'mission_mai_e2m7' without incoming main edge. |
| `High` | `MissingEdge` | `mission_mai_e2m6` | `-` | Unlinked episode mission 'mission_mai_e2m6' | Present in 'episode_mai_2' (EndMissionId=mission_mai_e2m8) without a declared incoming transition from the main chain. |

## Детализация квестов по миссиям

### `mission_mai_e0m1` — The Opening (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=True
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e0m1_q#1` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_dg003/10002 has unsupported nodes: BlackScreenSpecAction. | - |
| `mission_mai_e0m1_q#2` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#92` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#3` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#4` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#5` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#6` | `Main` | нет | да | 1 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_dg003/19 uses 7 client-physics TriggerObserver header(s).; Script map01_dg003/19 has unsupported nodes: BlackScreenSpecAction, ChangeEnvironment, ClearMainCharFocusTarget, EntityMoveToWithDuration, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, ManuallyStopGuideGroup, RestoreCharacterGait, SetCharacterGait, SetEnablePlayerAction, SetMainCharFocusTarget, ShowUIToast_DevOnly, TeleportToTarget, Vector3GetterPlus. | - |
| `mission_mai_e0m1_q#8` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#9` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#10` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_dg003/10 has unsupported nodes: AddBuffToTarget, CameraShake, FinishBuff, GetEntityPosition, GetMainCharacter, PlayAudiAtPosition, SetEnablePlayerAction, SetMoveAxisLimit, ShowUIToast_DevOnly. | - |
| `mission_mai_e0m1_q#100` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#101` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#102` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#103` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#104` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#105` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyInt | None | Medium: Script map01_dg003/10000 uses 8 client-physics TriggerObserver header(s).; Script map01_dg003/10000 has unsupported nodes: AddBuffToTarget, AddBuffsToTargetSelves, BlackScreenSpecAction, DestroyAbilityEntity, FillCharacterUsp, FinishBuff, FinishBuffs, GetCurrentCameraController, GetEntityPosition, GetMainCharacter, ManuallyStartGuideGroup, OverrideCameraParams, PrepareSubBlackboard, RefreshSkillCooldown, SetEnablePlayerAction, SetFloat, SetMoveAxisLimit, ShowUIToast_DevOnly, SpawnEnergyShared, TeleportToTarget, WaitForOneFrame. | - |
| `mission_mai_e0m1_q#13` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_dg003/14 uses 1 client-physics TriggerObserver header(s).; Script map01_dg003/14 has unsupported nodes: BlackScreenSpecAction, GetCurrentCameraController, OverrideCameraParams, SetEnablePlayerAction, SetMoveAxisLimit, ShowUIToast_DevOnly, TeleportToTarget. | - |
| `mission_mai_e0m1_q#14` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#15` | `Main` | нет | нет | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#16` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e0m1_q#99` | `Main` | нет | нет | 1 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_dg003/10001 has unsupported nodes: BlackScreenSpecAction, ClearMainCharFocusTarget. | - |
| `mission_mai_e0m1_q#17` | `Main` | нет | нет | 1 | 1 | ReachDestination | Medium: ReconcileSceneTransition(map01_dg003) | None | ReconcileSceneTransition |

### `mission_mai_e1m1` — The scorched path (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m1_q#1` | `Main` | нет | нет | 1 | 0 | - | None | None | - |
| `mission_mai_e1m1_q#2` | `Main` | нет | нет | 3 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e1m1_q#3` | `Main` | нет | нет | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#4` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#5` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#6` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#7` | `Main` | нет | нет | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#701` | `Branch` | да | да | 4 | 1 | CheckLevelScriptPropertyBool | None | High: EnterMissionAreaId 'hiddenQuestMA01' missing in scene 'map01_dg001'.; Script map01_dg001/10001 has unsupported nodes: GetCurrentCameraController, OverrideCameraParams, PlayRadio. | - |
| `mission_mai_e1m1_q#8` | `Main` | нет | нет | 3 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e1m1_q#9` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m1_q#810` | `Main` | нет | да | 3 | 1 | CheckPlayerInMap | None | None | - |
| `mission_mai_e1m1_q#61` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m1_q#51` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m1_q#41` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m1_q#31` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m1_q#21` | `Branch` | да | да | 3 | 1 | CheckTalkFinish | None | None | - |

### `mission_mai_e1m2` — Order in Base Command (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m2_q#10` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#20` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#30` | `Main` | нет | да | 1 | 1 | PlayerHasItem | None | None | - |
| `mission_mai_e1m2_q#31` | `Main` | нет | да | 1 | 1 | PlayerHasItem | None | None | - |
| `mission_mai_e1m2_q#40` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | High: EnterMissionAreaId 'ma_e1m2_q1_04' missing in scene 'map01_lv001'. | - |
| `mission_mai_e1m2_q#41` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_q#42` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#45` | `Main` | нет | да | 1 | 1 | PlayerHasItem | None | High: EnterMissionAreaId 'ma_e1m2_q1_04' missing in scene 'map01_lv001'. | - |
| `mission_mai_e1m2_q#50` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#51` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#53` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_q#70` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m2_q#62` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_q#705` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m2_q#70h1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#71` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#74` | `Main` | нет | да | 1 | 1 | CombineCondition, CheckInteractiveBool | None | None | - |
| `mission_mai_e1m2_q#75` | `Main` | нет | да | 1 | 0 | - | Low: DialogAndGuideHandler(dlg_e1m2q7) | None | - |
| `mission_mai_e1m2_q#80` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m2_q#90` | `Main` | нет | да | 1 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e1m2_q#100` | `Main` | нет | да | 1 | 1 | PlayerHasItem | None | None | - |
| `mission_mai_e1m2_q#110` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_q#111` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_q#112` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m2_112h1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#112h2` | `Main` | нет | да | 1 | 1 | CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m2_112h3` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#114` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m2_q#115` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m2_q#120` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m2_q#140` | `Main` | нет | да | 1 | 0 | - | Low: CompletionDialogId | None | - |
| `mission_mai_e1m2_q#114h1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#113h2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#90h1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#80h1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m2_q#53h1` | `Branch` | да | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m2_q#53h2` | `Branch` | да | да | 4 | 1 | CheckInteractiveBool | None | None | - |

### `mission_mai_e1m3` — Warehouse rescue (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m3_q#default` | `Main` | нет | да | 4 | 0 | - | Low: ReconcileAreaEntryQuests(default) | None | - |
| `mission_mai_e1m3_q#0` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#1` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv001/10003 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, ManuallyStartGuideGroup, SetEnablePlayerAction, SetEnablePlayerMove. | - |
| `mission_mai_e1m3_q#1.5` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#3` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#4` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#5` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e1m3_q#6` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#6.1` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#5.1` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv001/10011 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, PlayRadio, SetEnablePlayerAction, SetEnablePlayerMove. | - |
| `mission_mai_e1m3_q#5.5` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#7` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m3_q#8` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#9` | `Main` | нет | да | 3 | 1 | CheckLevelScriptPropertyBool | None | High: EnterMissionAreaId 'doorFront01.1' missing in scene 'map01_lv001'.; Script map01_lv001/10002 has unsupported nodes: GetCurrentCameraController, OverrideCameraParams, SetEnablePlayerAction, SetEnablePlayerMove, TeleportToPosition. | - |
| `mission_mai_e1m3_q#10` | `Main` | нет | да | 4 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m3_q#10_1` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m3_q#10_2` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m3_q#11` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m3_q#12` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv001/10007 has unsupported nodes: PlayRadio. | - |
| `mission_mai_e1m3_q#13` | `Main` | нет | да | 3 | 0 | - | Medium: ReconcileTerminalQuests(CompletionQuestId) | None | - |
| `mission_mai_e1m3_q#8.1` | `LegacyAfterTerminal` | да | да | 4 | 1 | CheckLevelScriptPropertyBool | None | None | - |
| `mission_mai_e1m3_q#8.2` | `LegacyAfterTerminal` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m3_q#7.5` | `LegacyAfterTerminal` | нет | да | 1 | 0 | - | Low: Legacy post-terminal 0-objective stage; unreachable unless save already stalled there. | None | - |
| `mission_mai_e1m3_q#2.5` | `LegacyAfterTerminal` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m3_q#8.5` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e1m4` — Scouting the Western Wildlands (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m4_q#0` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m4_q#1` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#2` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m4_q#3` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#3-2` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#4` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m4_q#5` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination, CheckInteractiveBool | None | None | - |
| `mission_mai_e1m4_q#6` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m4_q#6-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#7` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#8-1` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m4_q#8` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m4_q#8-2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#9` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#10` | `Main` | нет | да | 1 | 1 | CheckTalkFinish | None | High: EnterMissionAreaId 'ma_e1m4_endfieldNPC' missing in scene 'map01_lv001'. | - |
| `mission_mai_e1m4_q#10-1` | `Main` | нет | да | 1 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m4_q#11` | `Main` | нет | да | 4 | 2 | PlayerHasItemInItemBag | None | None | - |
| `mission_mai_e1m4_q#12` | `Main` | нет | да | 4 | 1 | PlayerHasItem | None | None | - |
| `mission_mai_e1m4_q#13` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m4_q#13-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#14` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m4_q#15` | `Main` | нет | да | 4 | 1 | CheckPlayerInMap | None | None | - |
| `mission_mai_e1m4_q#9-2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#5-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#5-2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m4_q#4-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |

### `mission_mai_e1m5` — Valley Pass encounters (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m5_q#default` | `Main` | нет | да | 4 | 0 | - | Low: ReconcileAreaEntryQuests(default) | None | - |
| `mission_mai_e1m5_q#1` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m5_q#2` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m5_q#2-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#3` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m5_q#4` | `Main` | нет | да | 1 | 1 | CheckBuildingStateInArea | None | High: EnterMissionAreaId 'ma_e1m5_storagebox' missing in scene 'map01_lv002'. | - |
| `mission_mai_e1m5_q#5` | `Main` | нет | да | 1 | 2 | OnBuildingPanelOpen, PlayerHasItemInItemBag | None | High: EnterMissionAreaId 'ma_e1m5_storagebox' missing in scene 'map01_lv002'.; Condition 'OnBuildingPanelOpen' (5919fb27) has no server evaluator. | - |
| `mission_mai_e1m5_q#6` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv002/10016 uses 1 client-physics TriggerObserver header(s).; Script map01_lv002/10016 has unsupported nodes: PlayRadio, ShowUIToast. | - |
| `mission_mai_e1m5_q#7` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m5_q#8` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m5_q#9` | `Main` | нет | да | 4 | 1 | CombineCondition, CheckTalkFinish, CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e1m5_q#10` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination, CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e1m5_q#10-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#10-2` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination, CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e1m5_q#10-3` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#10-4` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#11` | `Main` | нет | да | 1 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e1m5_q#11-1` | `Main` | нет | да | 3 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | High: Zero-objective visible quest 'mission_mai_e1m5_q#11-1' has no completion producer (stalls progression). | - |
| `mission_mai_e1m5_q#12` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m5_q#8-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | High: EnterMissionAreaId 'ma_e1m5_tothehole' missing in scene 'map01_lv002'. | - |
| `mission_mai_e1m5_q#8-2` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m5_q#7-1` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m5_q#5-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#1-1` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m5_q#1-2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m5_q#1-3` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m5_q#0` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e1m6` — The taken and the abandoned (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m6_q#680ddd` | `Main` | нет | да | 4 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e1m6_q#5b7f97` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m6_q#dd7bea` | `Main` | нет | да | 4 | 1 | CombineCondition, CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#dd7beb` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m6_q#dd7bec` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m6_q#dd7dhj` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#3578f0` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m6_q#bfb1a2` | `Main` | нет | да | 3 | 1 | CombineCondition, ReachDestination, CheckLevelScriptPropertyBool | None | Medium: Script map01_lv002/20003 uses 3 client-physics TriggerObserver header(s).; Script map01_lv002/20003 has unsupported nodes: PlayRadio, SetBoolInvert. | - |
| `mission_mai_e1m6_q#11c011` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#63e8ea` | `Main` | нет | да | 3 | 1 | CombineCondition, ReachDestination, CheckLevelScriptPropertyBool | None | Medium: Script map01_lv002/20003 uses 3 client-physics TriggerObserver header(s).; Script map01_lv002/20003 has unsupported nodes: PlayRadio, SetBoolInvert. | - |
| `mission_mai_e1m6_q#e1be4f` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#25f7d8` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#1778bc` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m6_q#d0ef73` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m6_q#9e4172` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#609574` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e1m6_q#fa2993` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e1m7` — Between a Cliff and hard places (`Reachable`, `ReviewedRoute`)

- **Противоречие порядка:** Route=ReviewedRoute; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m7_q0` | `Main` | нет | да | 4 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | mission-routes.json, [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e1m7_q1` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | mission-routes.json |
| `mission_mai_e1m7_q3` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e1m7_q4` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e1m7_q5` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e1m7_q6` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | None | mission-routes.json |
| `mission_mai_e1m7_q7` | `Main` | нет | да | 1 | 0 | - | Low: DialogEvidence | None | mission-routes.json, mission-dialog-evidence.json |
| `mission_mai_e1m7_q10` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | mission-routes.json |
| `mission_mai_e1m7_q11` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | mission-routes.json |
| `mission_mai_e1m7_q2_1` | `Branch` | да | да | 4 | 1 | CheckInteractiveBool | None | None | mission-routes.json |
| `mission_mai_e1m7_q2_2` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | mission-routes.json |
| `mission_mai_e1m7_q2` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | High: KillSpecificEnemy '961' missing in scene 'map01_lv002'.; KillSpecificEnemy '962' missing in scene 'map01_lv002'.; KillSpecificEnemy '963' missing in scene 'map01_lv002'. | mission-routes.json |
| `mission_mai_e1m7_q8` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e1m7_q#70ce10` | `Branch` | нет | да | 4 | 1 | CombineCondition, CheckTalkFinish, ReachDestination | None | None | mission-routes.json |

### `mission_mai_e1m8` — The other end of the passage... (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m8_q#f88e35` | `Main` | нет | да | 1 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e1m8_q#5a8fff` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#495402` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#82c1e4` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#5ffb18` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#aedf40` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#5beb88` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#da1350` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m8_q#5.5` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#a38049` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m8_q#4512c0` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#eac4a4` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#11` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#9058d4` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#b56dc3` | `Main` | нет | да | 1 | 1 | CheckPlayerInMap | None | None | TravelStage |
| `mission_mai_e1m8_q#044129` | `Branch` | да | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#95bcca` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m8_q#4_item` | `Branch` | да | да | 3 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m8_q#2` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |

### `mission_mai_e1m10` — PAC initialization (`Reachable`, `ReviewedRoute`)

| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m10_q#10` | `Main` | нет | да | 1 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | mission-routes.json, [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e1m10_q#20` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | None | mission-routes.json |
| `mission_mai_e1m10_q#30` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination | None | None | mission-routes.json |
| `mission_mai_e1m10_q#40` | `Main` | нет | да | 3 | 1 | CheckMissionState | None | None | mission-routes.json |
| `mission_mai_e1m10_q#21` | `Branch` | да | да | 3 | 1 | CheckQuestSubmitItem | None | High: Condition 'CheckQuestSubmitItem' (5523da52) has no server evaluator. | mission-routes.json |

### `mission_mai_e1m9` — AIC constructions (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e1m9_q#680dde` | `Main` | нет | да | 3 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e1m9_q#cf0c57` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m9_q#6049a1` | `Main` | нет | да | 3 | 1 | CheckRepairBuilding | None | None | - |
| `mission_mai_e1m9_q#6049z4` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m9_q#6049f1` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#6049a2` | `Main` | нет | да | 3 | 1 | CombineCondition, PlayerHasItem | None | High: AND CombineCondition '5c8bb174' has 5 item subconditions; EvaluateItemConditionValue short-circuits on the first child. | - |
| `mission_mai_e1m9_q#6049h1` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m9_q#6049a3` | `Main` | нет | да | 3 | 1 | CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m9_q#d0d80f` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m9_q#d0d80g` | `Main` | нет | да | 4 | 1 | CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m9_q#d0d80a` | `Main` | нет | да | 4 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d80b` | `Main` | нет | да | 4 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d80l` | `Main` | нет | да | 3 | 1 | CombineCondition, CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m9_q#d0d81l` | `Main` | нет | да | 3 | 1 | CombineCondition, CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m9_q#d0d81g` | `Main` | нет | да | 3 | 1 | CombineCondition, CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d81i` | `Main` | нет | да | 3 | 1 | PlayerHasItemInItemBag | None | None | - |
| `mission_mai_e1m9_q#d0d82g` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d82i` | `Main` | нет | да | 3 | 1 | PlayerHasItemInItemBag | None | None | - |
| `mission_mai_e1m9_q#d0d83f` | `Main` | нет | да | 3 | 1 | CheckRepairBuilding | None | None | - |
| `mission_mai_e1m9_q#d0d86h` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d86g` | `Main` | нет | да | 3 | 2 | PlayerHasItem | None | None | - |
| `mission_mai_e1m9_q#d0d83z` | `Main` | нет | да | 3 | 2 | PlayerHasItem | None | None | - |
| `mission_mai_e1m9_q#d0d86f` | `Main` | нет | да | 3 | 1 | PlayerHasItemInItemBag | None | None | - |
| `mission_mai_e1m9_q#d0d87f` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m9_q#d0d88f` | `Main` | нет | да | 4 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d89f` | `Main` | нет | да | 3 | 1 | PlayerHasItemInItemBag | None | None | - |
| `mission_mai_e1m9_q#d0d890a` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m9_q#d0d87b` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d87a` | `Main` | нет | да | 3 | 1 | CheckBuildingStateInArea | None | None | - |
| `mission_mai_e1m9_q#d0d890c` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d91a` | `Main` | нет | да | 3 | 1 | PlayerHasItem | None | None | - |
| `mission_mai_e1m9_q#d0d92a` | `Main` | нет | да | 3 | 1 | CheckUnlockTech | None | None | - |
| `mission_mai_e1m9_q#d0d92b` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e1m9_q#65d198` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e1m9_q#d0d97b` | `Main` | нет | да | 3 | 1 | CheckGuideGroupComplete | None | None | - |
| `mission_mai_e1m9_q#d0d8ff` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m9_q#5dcc0d` | `Branch` | да | да | 4 | 1 | OnBuildingPanelOpen | None | High: Condition 'OnBuildingPanelOpen' (fdfccbc7) has no server evaluator. | - |
| `mission_mai_e1m9_q#6049a4` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e1m9_q#d0d84f` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e2m1` — Lost in the Quarry (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m1_q#001` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | High: EnterMissionAreaId 'ma_e2m1_shawna' missing in scene 'map01_lv001'. | - |
| `mission_mai_e2m1_q#003` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m1_q#004` | `Main` | нет | да | 4 | 1 | CheckPlayerInMap | None | None | - |
| `mission_mai_e2m1_q#1` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m1_q#2` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv003/10012 uses 1 client-physics TriggerObserver header(s).; Script map01_lv003/10012 has unsupported nodes: BlendIntoCameraNoReturn, BlendOutFromCamera, PlayRadio, SetEnablePlayerAction, SetEnablePlayerMove. | - |
| `mission_mai_e2m1_q#3` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#3-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#4` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#5` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#6` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#7` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#8` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination | None | None | - |
| `mission_mai_e2m1_q#9` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#10` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#11` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#11-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#12` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#13a` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#13b` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#14` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#15` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | High: EnterMissionAreaId 'ma_e2m1_bossfight' missing in scene 'map01_lv003'.; Script map01_lv003/10 uses 2 client-physics TriggerObserver header(s).; Script map01_lv003/10 has unsupported nodes: BlackScreenSpecAction, EntityToString, PlayAudio, PlayRadio, SetTargetForceInFight, TeleportToPosition, WaitForOneFrame. | - |
| `mission_mai_e2m1_q#16` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | High: EnterMissionAreaId 'ma_e2m1_bossfight' missing in scene 'map01_lv003'. | - |
| `mission_mai_e2m1_q#e14b66` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#17a` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#17b` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#21` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#22` | `Main` | нет | да | 4 | 1 | CheckSceneAreaUnlocked | None | None | - |
| `mission_mai_e2m1_q#22-1` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#18` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#18-2` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#19` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m1_q#20` | `Main` | нет | да | 4 | 1 | CheckPlayerInMap | None | None | mission-arrival-evidence.json |
| `mission_mai_e2m1_q#21-1` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#13` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#13-4` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#13-1` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#13-2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#8-1` | `LegacyAfterTerminal` | да | да | 4 | 1 | CombineCondition, ReachDestination | None | None | - |
| `mission_mai_e2m1_q#6-1` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#3-2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#1-1` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#1-2` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m1_q#004-1` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#004-2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#003-1` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#003-2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#003-3` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m1_q#002` | `LegacyAfterTerminal` | нет | да | 4 | 1 | CheckPlayerInMap | None | None | - |

### `mission_mai_e2m2` — Troubles at the Peripheral Park (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m2_q#0` | `Main` | нет | да | 3 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e2m2_q#1` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#2` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m2_q#2_q3` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | High: EnterMissionAreaId 'mai_e2m2_q_2)q3' missing in scene 'map01_lv005'. | - |
| `mission_mai_e2m2_q#2_1` | `Main` | нет | да | 1 | 1 | CombineCondition, ReachDestination, CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#2_2` | `Branch` | да | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#2_5` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m2_q#2_3` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination, CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#3` | `Main` | нет | да | 1 | 1 | CombineCondition, ReachDestination, CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#4` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#4_11` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#4_3` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_3` | `Main` | нет | да | 1 | 1 | CombineCondition, ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_4` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_44` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m2_q#6_0` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#6` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#7` | `Main` | нет | да | 3 | 1 | CombineCondition, CheckLevelScriptPropertyBool | None | None | EnemyDeathPropertyService |
| `mission_mai_e2m2_q#7_5` | `Branch` | да | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#7_55` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m2_q#7_4` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m2_q#8` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#11` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | mission-arrival-evidence.json |
| `mission_mai_e2m2_q#5_7` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_1` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m2_q#5_8` | `LegacyAfterTerminal` | да | да | 0 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_indoor2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#4_33` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#4_00` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#4_44` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#2_6` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#2_3sid` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#2_consumeItem` | `LegacyAfterTerminal` | да | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m2_q#0_1` | `LegacyAfterTerminal` | да | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#0_2` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m2_q#1_3` | `LegacyAfterTerminal` | нет | да | 1 | 0 | - | Low: Legacy post-terminal 0-objective stage; unreachable unless save already stalled there. | None | - |
| `mission_mai_e2m2_q#4_0` | `LegacyAfterTerminal` | нет | да | 1 | 0 | - | Low: Legacy post-terminal 0-objective stage; unreachable unless save already stalled there. | None | - |
| `mission_mai_e2m2_q#5_5` | `LegacyAfterTerminal` | нет | да | 1 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#5_6` | `LegacyAfterTerminal` | нет | да | 1 | 0 | - | Low: Legacy post-terminal 0-objective stage; unreachable unless save already stalled there. | None | - |
| `mission_mai_e2m2_q#5_2` | `LegacyAfterTerminal` | нет | да | 1 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m2_q#3_0` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m2_q#4_22` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e2m3` — Deep in the Research Center (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m3_q0` | `Main` | нет | да | 4 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e2m3_q1` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q2` | `Main` | нет | да | 1 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e2m3_q3` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q4` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q5` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q6` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q7` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e2m3_q7_1` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m3_q8` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q9` | `Main` | нет | да | 1 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m3_q10` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q11` | `Main` | нет | да | 4 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m3_q12` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q14` | `Main` | нет | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m3_q19` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q20` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q21` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q22` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q23` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q24` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q25` | `Main` | нет | да | 4 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e2m3_q26` | `Main` | нет | да | 1 | 0 | - | Low: ReconcileTerminalQuests(ArrivalRadio) | None | mission-arrival-evidence.json |
| `mission_mai_e2m3_q4_1` | `LegacyAfterTerminal` | да | да | 1 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m3_q4_91` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m3_q3_1` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q3_2` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q3_3` | `LegacyAfterTerminal` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q2_1` | `LegacyAfterTerminal` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m3_q13` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q15` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q16` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q18` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m3_q17` | `LegacyAfterTerminal` | нет | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e2m4` — Blitzing down the Blighted Path (`Reachable`, `ReviewedRoute`)

- **Противоречие порядка:** Route=ReviewedRoute; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m4_q#01` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e2m4_q#05` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e2m4_q#10` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e2m4_q#20` | `Main` | нет | да | 1 | 1 | ReachDestination | None | High: EnterMissionAreaId 'ma_e2m4_view1' missing in scene 'map01_lv005'. | mission-routes.json |
| `mission_mai_e2m4_q#40` | `Main` | нет | да | 1 | 1 | ReachDestination | None | None | mission-routes.json |
| `mission_mai_e2m4_q#50` | `Main` | нет | да | 1 | 1 | CheckPlayerInMap | None | None | mission-routes.json |
| `mission_mai_e2m4_q#45` | `Main` | нет | да | 1 | 1 | KillSpecificEnemy | None | None | mission-routes.json |

### `mission_mai_e2m5` — Hoisting the Observation Post Ankhor (`Reachable`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m5_q#01` | `Main` | нет | да | 3 | 0 | - | Low: ReconcilePresentationStages(EntryEvidence) | None | [entry-evidence] mission-entry-evidence.json |
| `mission_mai_e2m5_q#02` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#03` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#035` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#04` | `Main` | нет | да | 3 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m5_q#0401` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m5_q#045` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#05` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#051` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#06` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#07` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#08` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#081` | `Main` | нет | да | 3 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m5_q#085` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | BarrierVisibilityProjection |
| `mission_mai_e2m5_q#09` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#0901` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m5_q#10` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#11` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#12` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#13` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#14` | `Main` | нет | да | 3 | 1 | CheckInteractiveDestroyed | None | None | QuestActorStartupService |
| `mission_mai_e2m5_q#15` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#16` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#17` | `Main` | нет | да | 3 | 1 | CheckInteractiveBool | None | None | ConsoleDoorStateService |
| `mission_mai_e2m5_q#18` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#19` | `Main` | нет | да | 3 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m5_q#1901` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m5_q#075` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m5_q#0451` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m5_q#036` | `Branch` | да | да | 4 | 1 | CheckTalkFinish | None | None | - |

### `mission_mai_e2m9` — Blight Zone intersection (`Reachable`, `CatalogFallback`)

| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m9_q#634bd2` | `Main` | нет | да | 4 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | High: Zero-objective visible quest 'mission_mai_e2m9_q#634bd2' has no completion producer (stalls progression). | - |
| `mission_mai_e2m9_q#d11590` | `Branch` | да | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m9_q#473cbd` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | High: Terminal quest 'mission_mai_e2m9_q#473cbd' has no outgoing mission edge ([missing-edge]). | - |
| `mission_mai_e2m9_q#1b7afe` | `Branch` | да | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m9_q#1c1c03` | `Branch` | да | да | 4 | 1 | CheckTalkFinish | None | None | - |

### `mission_mai_e2m7` — Pulsing through the Chasm (`GapUnlinked`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m7_q#ef95dc` | `Main` | нет | да | 4 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | High: Zero-objective visible quest 'mission_mai_e2m7_q#ef95dc' has no completion producer (stalls progression). | - |
| `mission_mai_e2m7_q#b21388` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '1' missing in scene 'map01_lv006'.; ReachDestination area '1' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#03489d` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId 'talk1' missing in scene 'map01_lv006'.; ReachDestination area 'talk1' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#03232` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '2' missing in scene 'map01_lv006'.; ReachDestination area '2' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#5d119d` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '3' missing in scene 'map01_lv006'.; ReachDestination area '3' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#78695b` | `Main` | нет | да | 4 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m7_q#96a6ba` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId 'up' missing in scene 'map01_lv006'.; ReachDestination area 'up' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#9b878a` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId 'gaotai' missing in scene 'map01_lv006'.; ReachDestination area 'gaotai' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#584953` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '4' missing in scene 'map01_lv006'.; ReachDestination area '4' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#25e2e4` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId 'battle' missing in scene 'map01_lv006'.; ReachDestination area 'battle' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#b4c9c5` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '6' missing in scene 'map01_lv006'.; ReachDestination area '6' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#2a5404` | `Main` | нет | да | 4 | 1 | CombineCondition, ReachDestination, CheckInteractiveDestroyed | None | High: EnterMissionAreaId '5' missing in scene 'map01_lv006'.; ReachDestination area '5' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#9727f4` | `Main` | нет | да | 4 | 1 | CheckInteractiveDestroyed | None | None | - |
| `mission_mai_e2m7_q#2a33` | `Main` | нет | да | 4 | 1 | ReachDestination | None | High: EnterMissionAreaId '5' missing in scene 'map01_lv006'.; ReachDestination area '7' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#6c5683` | `Main` | нет | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv006/30002 uses 8 client-physics TriggerObserver header(s).; Script map01_lv006/30002 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition. | - |
| `mission_mai_e2m7_q#a84576` | `Branch` | да | да | 4 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | High: EnterMissionAreaId 'hidden5' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m7_q#6c56` | `Branch` | да | да | 4 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv006/30002 uses 8 client-physics TriggerObserver header(s).; Script map01_lv006/30002 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition. | - |
| `mission_mai_e2m7_q#b2db97` | `Branch` | да | да | 4 | 1 | CheckMissionState | None | High: Mutual/external gate on 'mission_mai_e2m6' without incoming main edge. | - |

### `mission_mai_e2m8` — Face the Gorge (`GapUnlinked`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m8_q#000` | `Main` | нет | да | 0 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | High: Zero-objective visible quest 'mission_mai_e2m8_q#000' has no completion producer (stalls progression). | - |
| `mission_mai_e2m8_q#001` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#default` | `Main` | нет | да | 3 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | None | - |
| `mission_mai_e2m8_q#0` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#1` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#1.5` | `Main` | нет | да | 3 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv006/30011 uses 5 client-physics TriggerObserver header(s).; Script map01_lv006/30011 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, BlockBattleMusic, ContextSetBool, CreateEffectAtPosition, EntityToString, FinishEffect, GetCurrentCameraController, GetMainCharacter, OverrideCameraParams, PlayAudio, PrepareSubBlackboard, RaiseLevelEvent, SetFloat, ShowUIToast_DevOnly, TeleportToPosition. | - |
| `mission_mai_e2m8_q#2` | `Main` | нет | да | 3 | 1 | KillSpecificEnemy | None | None | - |
| `mission_mai_e2m8_q#3` | `Main` | нет | да | 3 | 1 | CheckLevelScriptPropertyBool | None | Medium: Script map01_lv006/30011 uses 5 client-physics TriggerObserver header(s).; Script map01_lv006/30011 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, BlockBattleMusic, ContextSetBool, CreateEffectAtPosition, EntityToString, FinishEffect, GetCurrentCameraController, GetMainCharacter, OverrideCameraParams, PlayAudio, PrepareSubBlackboard, RaiseLevelEvent, SetFloat, ShowUIToast_DevOnly, TeleportToPosition. | - |
| `mission_mai_e2m8_q#4` | `Main` | нет | да | 3 | 1 | CheckTalkFinish | None | High: Terminal quest 'mission_mai_e2m8_q#4' has no outgoing mission edge ([missing-edge]). | - |
| `mission_mai_e2m8_q#11` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#002` | `Branch` | да | да | 3 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | High: EnterMissionAreaId 'mission_mai_e2m8_q002' missing in scene 'map01_lv006'. | - |
| `mission_mai_e2m8_q#0_1` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#0_2` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#0_3` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#0_4` | `Branch` | да | да | 2 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#21` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#22` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#23` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m8_q#24` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |

### `mission_mai_e2m6` — Waltzing in the Old Mines (`GapUnlinked`, `CatalogFallback`)

- **Противоречие порядка:** Route=CatalogFallback; IndexDisagrees=True; DictDisagrees=False
| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |
|---|---|---:|---:|---:|---:|---|---|---|---|
| `mission_mai_e2m6_q#7dfd17` | `Main` | нет | да | 4 | 0 | - | High: UnprotectedZeroObjectiveAutoSucceed | High: Zero-objective visible quest 'mission_mai_e2m6_q#7dfd17' has no completion producer (stalls progression). | - |
| `mission_mai_e2m6_q#600efc` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#4e0870` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#f43841` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#c26c4d` | `Main` | нет | да | 4 | 1 | CombineCondition, CheckInteractiveBool | None | None | - |
| `mission_mai_e2m6_q#310b32` | `Main` | нет | да | 4 | 1 | CheckTalkFinish | None | None | - |
| `mission_mai_e2m6_q#a32515` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m6_q#3ee2bd` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#b6ef7f` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#3333` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#06510a` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#d4a60c` | `Main` | нет | да | 4 | 1 | CheckInteractiveBool | None | None | - |
| `mission_mai_e2m6_q#8a2025` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#040f48` | `Branch` | да | да | 1 | 0 | - | Low: Hidden 0-objective AutoSucceed branch/auxiliary stage. | None | - |
| `mission_mai_e2m6_q#a36317` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#3cc10a` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#8a20115` | `Main` | нет | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#ce7a91` | `Main` | нет | да | 1 | 1 | CheckLevelScriptPropertyBool | None | High: Script map01_lv006/30003 uses 10 client-physics TriggerObserver header(s).; Script map01_lv006/30003 has unsupported nodes: AddBuffToTarget, BlackScreenSpecAction, CameraShakeAtPosition, ContextSetBool, CreateEffectAtPosition, CreateEffectSafeZone, FinishEffect, GetMainCharacter, GetTargetPropertyVector3, PlayAudio, PlayAudioOnTarget, PlayEffectOnTarget, PlayRadio, PrepareSubBlackboard, RaiseLevelEvent, SafeZoneDoScan, SetAnimatorTrigger, SetFloat, ShowHideEntireHUD, ShowUIToast_DevOnly, TeleportToPosition.; Terminal quest 'mission_mai_e2m6_q#ce7a91' has no outgoing mission edge ([missing-edge]). | - |
| `mission_mai_e2m6_q#8927db` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#fe5704` | `Branch` | да | да | 4 | 1 | ReachDestination | None | None | - |
| `mission_mai_e2m6_q#fae685` | `Branch` | да | да | 4 | 1 | CheckMissionState | None | High: Mutual/external gate on 'mission_mai_e2m7' without incoming main edge. | - |

