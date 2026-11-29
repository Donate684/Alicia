# Script graph audit and runtime status

This report is intended for an AI engineer planning batch repairs. It inventories the local exported assets, not the original server implementation. Static handler presence is NOT proof of correct gameplay. Counts include unused/unreachable nodes and are not counts of live bugs. Regenerate after runtime or asset changes.

## Reproduction and evidence

Run from Alicia: dotnet run --project tools/Alicia.Inspect -c Debug -- script-audit docs/audits
The companion JSON contains every source/scene/script, graph SHA256, runtime source SHA256 fingerprints, node kind/type/ID/path/support and structural issue. Negative action targets are normal terminators. Unresolved getter references need inspection of paramSource; they are findings, not automatically corrupt data.
Companion JSON SHA256: 35E29C09A2DAF807DF0AB9230BD6356E22C75FED0E4F01603D080B65D98892DF

## Inventory

- Source level_data files: 91
- Script entries: 250; embedded graphs: 250; scenes: 17
- Source parse issues: 0; graph/structural findings: 341

| Category | Status | Occurrences | Distinct types |
|---|---|---:|---:|
| action | approximate-timing | 644 | 1 |
| action | client-boundary | 62 | 5 |
| action | implemented | 2689 | 20 |
| action | implemented-constant-parameters | 4 | 1 |
| action | unsupported-legacy-pass-through | 2233 | 104 |
| condition | implemented-in-GetConditionResult | 1 | 1 |
| condition | unsupported-blocks-evaluation | 7 | 3 |
| getter | implemented-partial-parameters | 1309 | 23 |
| getter | unsupported-blocks-evaluation | 592 | 39 |
| header | handler-only-missing-server-producer | 187 | 2 |
| header | not-dispatched-by-server-interpreter | 434 | 24 |
| header | server-dispatch | 657 | 9 |

## Runtime changes delivered in this audit

- Quest/mission state events execute their matching header branch, including when a subscriber is already active. They no longer replay unrelated OnScriptStart/OnScriptActive as a substitute for the event.
- Filtered quest/mission ID, new state and mission succeed ID are respected. Disabled scripts and existing prologue/quest activation gates are preserved. Event locals carry IDs/new state; old state is supplied only when known (production notifications currently do not provide it).
- Server dialog-exit dispatch supplies the actual dialog ID; graph StringEqual conditions can distinguish dialogues.
- Split2Action/Split3Action follow _oneID/_twoID/_threeID instead of the unrelated _idList field.
- Story getters read live quest/mission state. Completed removed quests use the existing catalog-order inference; this is a compatibility approximation, not an original quest-history ledger.
- Unknown bool/int getter types stop the current header with a diagnostic instead of becoming false/zero and potentially taking a wrong branch. Getter recursion and action traversal are bounded.
- Execution output records bounded header/action/condition/boundary/problem traces. Server logs report blocked/error/unsupported action steps with scene/script/header/node/type. The last 512 steps are available in /debug/state and Dump State under scriptGraphTrace; warnings are deduplicated and bounded per server instance. These diagnostics are NOT an execution replay scheduler.

## Important remaining gaps and compatibility behavior

1. Unsupported actions still use the historical pass-through behavior, now explicitly diagnosed. They are not implemented or proven client-owned. Do not count them as successful server actions. Stopping all of them globally needs an ownership audit first.
2. WaitForSeconds still approximates short delays by immediate traversal and stops long delays without a server continuation scheduler. Client-boundary nodes stop traversal; no generic callback/continuation persistence exists.
3. Header coverage lists only routes understood by this server interpreter. OnEntityDie/OnSpecificEntityDie currently have matcher code but no server event producer (only OnAnyEntityDie is delivered by combat). Other original headers may execute on the client or require missing server producers; they are not safe to activate indiscriminately.
4. Story-state providers are wired through LevelScriptManager; direct executor callers must supply context. Arbitrary cross-script property getters, entity-list parameter forms, nested conditions and many arithmetic/vector/entity operations remain partial or unsupported.
5. ShowSceneDecoration remains unsupported: GroupCar may remain visible after barrier70793 is disabled. Do not remove the proven barrier recovery until generic replay/state synchronization is verified.
6. Event delivery is per current scene; there is no global gameplay history reconstruction or durable wait scheduler. Separate offline diagnostic replay now captures private runtime/checkpoints and authenticated command episodes; see docs/RESTORATION_TOOLS.md. It reproduces recorded server behavior, not missing callbacks or original-server correctness.
7. This audit does not prove extraction completeness, protocol correctness, UI/native action behavior or spawn correctness. The map01_lv002 wrong-entry-position bug remains a separate unresolved live issue.

## Batch repair order

P0: inspect structural findings and unsupported predicates used by quest/mission branches. P1: classify server/client ownership of high-frequency unsupported actions, starting with entity state and decoration. P2: implement waits/callback continuations and durable recovery semantics. P3: add event producers for unsupported headers, then scenario replay tests using original graphs. Preserve existing protocol/prologue invariants throughout.

## Unsupported and approximate types, with source examples

| Kind | Type | Status | Count | Graphs | Examples (scene/script/node) |
|---|---|---|---:|---:|---|
| action | WaitForSeconds | approximate-timing | 644 | 121 | map01_dg001/1/21; map01_dg001/1/28; map01_dg001/1/37 |
| action | ShowUIToast_DevOnly | unsupported-legacy-pass-through | 345 | 61 | map01_dg003/2/7; map01_dg003/2/11; map01_dg003/2/17 |
| header | OnLeaderEnterTrigger | not-dispatched-by-server-interpreter | 213 | 87 | map01_dg001/10000/0; map01_dg001/10000/2; map01_dg001/10000/8 |
| header | OnEntityDie | handler-only-missing-server-producer | 159 | 25 | map01_dg001/10004/0; map01_dg009/100000/58; map01_dg009/100000/64 |
| action | PlayRadio | unsupported-legacy-pass-through | 126 | 59 | map01_dg001/1/48; map01_dg001/10000/4; map01_dg001/10000/6 |
| action | EntityMoveToWithDuration | unsupported-legacy-pass-through | 119 | 9 | map01_dg003/15/27; map01_dg003/19/21; map01_dg004/1/16 |
| getter | GetMainCharacter | unsupported-blocks-evaluation | 100 | 35 | map01_dg003/2/52; map01_dg003/2/46; map01_dg003/2/88 |
| action | BlackScreenSpecAction | unsupported-legacy-pass-through | 90 | 50 | map01_dg003/13/1; map01_dg003/14/4; map01_dg003/19/77 |
| getter | GetEntityPosition | unsupported-blocks-evaluation | 86 | 16 | map01_dg003/8/56; map01_dg003/10/16; map01_dg003/19/89 |
| action | BlendIntoCameraNoReturn | unsupported-legacy-pass-through | 82 | 22 | map01_dg003/2/6; map01_dg003/2/9; map01_dg003/2/12 |
| action | ShowHideEntireHUD | unsupported-legacy-pass-through | 81 | 32 | map01_dg003/20006/8; map01_dg003/20006/17; map01_dg005/2/35 |
| action | SetEnablePlayerAction | unsupported-legacy-pass-through | 65 | 30 | map01_dg003/10/6; map01_dg003/13/29; map01_dg003/14/15 |
| action | ManuallyStartGuideGroup | unsupported-legacy-pass-through | 55 | 36 | map01_dg001/1/29; map01_dg001/8/2; map01_dg003/5/19 |
| getter | MakeTrackingInfo | unsupported-blocks-evaluation | 54 | 2 | map01_lv006/90003/18; map01_lv006/90003/18; map01_lv006/90003/21 |
| action | PlayAudio | unsupported-legacy-pass-through | 52 | 20 | map01_dg001/1/10; map01_dg001/1/27; map01_dg003/20008/3 |
| action | AddBuffsToTargetSelves | unsupported-legacy-pass-through | 47 | 30 | map01_dg001/1/11; map01_dg001/1/32; map01_dg003/10000/167 |
| action | FinishBuffs | unsupported-legacy-pass-through | 46 | 30 | map01_dg001/1/58; map01_dg003/10000/168; map01_dg009/10000/35 |
| getter | GetSquadMembers | unsupported-blocks-evaluation | 46 | 29 | map01_dg001/1/59; map01_dg001/1/56; map01_dg009/10000/160 |
| header | OnLeaderLeaveTrigger | not-dispatched-by-server-interpreter | 44 | 19 | map01_dg003/2/62; map01_dg003/2/66; map01_dg003/5/32 |
| header | OnScriptEnd | not-dispatched-by-server-interpreter | 43 | 43 | map01_dg001/1/57; map01_dg001/10001/19; map01_dg003/5/42 |
| action | FinishEffect | unsupported-legacy-pass-through | 42 | 5 | map01_lv001/70005/3; map01_lv006/30001/60; map01_lv006/30001/68 |
| action | PushableBoxReset | unsupported-legacy-pass-through | 41 | 5 | map01_dg005/2/6; map01_dg005/2/7; map01_dg005/2/8 |
| action | SetEnablePlayerMove | unsupported-legacy-pass-through | 40 | 17 | map01_lv001/5/33; map01_lv001/5/38; map01_lv001/5/43 |
| action | SetFloat | unsupported-legacy-pass-through | 39 | 25 | map01_dg003/10000/135; map01_dg009/10000/33; map01_dg009/10000/157 |
| action | BlendOutFromCamera | unsupported-legacy-pass-through | 38 | 23 | map01_dg003/2/24; map01_dg003/2/36; map01_dg003/2/81 |
| action | AddBuffToTarget | unsupported-legacy-pass-through | 37 | 19 | map01_dg003/10/4; map01_dg003/13/22; map01_dg003/21/1 |
| action | TeleportToPosition | unsupported-legacy-pass-through | 37 | 26 | map01_dg003/2/2; map01_dg003/2/22; map01_dg003/8/5 |
| action | PrepareSubBlackboard | unsupported-legacy-pass-through | 33 | 23 | map01_dg003/10000/134; map01_dg009/10000/11; map01_dg009/20000/32 |
| getter | FloatNewCompare | unsupported-blocks-evaluation | 32 | 8 | map01_dg006/1/3; map01_dg006/1/45; map01_dg008/3/3 |
| action | SetCharacterGait | unsupported-legacy-pass-through | 31 | 12 | map01_dg003/2/53; map01_dg003/2/56; map01_dg003/2/86 |
| header | OnSpecificEntityDie | handler-only-missing-server-producer | 28 | 10 | map01_dg009/90000/0; map01_dg009/90000/14; map01_dg009/90000/24 |
| action | WaitForOneFrame | unsupported-legacy-pass-through | 28 | 20 | map01_dg003/13/13; map01_dg003/10000/39; map01_dg003/10000/160 |
| action | ChangeEnvironment | unsupported-legacy-pass-through | 27 | 11 | map01_dg003/7/57; map01_dg003/13/3; map01_dg003/19/4 |
| action | RaiseLevelEvent | unsupported-legacy-pass-through | 26 | 5 | map01_lv006/30001/15; map01_lv006/30001/138; map01_lv006/30001/139 |
| action | Vector3Extract | unsupported-legacy-pass-through | 26 | 2 | map01_dg006/1/2; map01_dg006/1/44; map01_dg008/3/2 |
| action | ExitCamera | unsupported-legacy-pass-through | 25 | 17 | map01_dg003/7/78; map01_dg003/13/18; map01_dg003/15/9 |
| action | SetCameraTarget | unsupported-legacy-pass-through | 25 | 17 | map01_dg003/7/75; map01_dg003/13/8; map01_dg003/15/5 |
| action | SwitchToCamera | unsupported-legacy-pass-through | 25 | 17 | map01_dg003/7/74; map01_dg003/13/7; map01_dg003/15/4 |
| action | OverrideCameraParams | unsupported-legacy-pass-through | 24 | 20 | map01_dg001/1/54; map01_dg001/10001/4; map01_dg003/5/81 |
| action | RestoreCharacterGait | unsupported-legacy-pass-through | 24 | 13 | map01_dg003/2/55; map01_dg003/2/47; map01_dg003/2/82 |
| getter | StringConcat | unsupported-blocks-evaluation | 24 | 6 | map01_dg004/4/10; map01_dg004/4/9; map01_dg009/1/14 |
| getter | EntityToString | unsupported-blocks-evaluation | 23 | 6 | map01_lv001/70006/7; map01_lv002/1/19; map01_lv002/1/29 |
| getter | GetLevelScriptPropertyBool | unsupported-blocks-evaluation | 22 | 18 | map01_dg003/20006/4; map01_lv001/70004/79; map01_lv001/10004/18 |
| action | ContextSetBool | unsupported-legacy-pass-through | 21 | 4 | map01_lv006/30001/13; map01_lv006/30001/144; map01_lv006/30001/146 |
| header | OnEntityCastSkill | not-dispatched-by-server-interpreter | 21 | 4 | map01_dg003/22/17; map01_dg003/10000/56; map01_dg003/10000/215 |
| getter | Vector3GetterPlus | unsupported-blocks-evaluation | 21 | 5 | map01_dg003/19/90; map01_dg004/1/72; map01_dg004/1/57 |
| action | SetMoveAxisLimit | unsupported-legacy-pass-through | 20 | 10 | map01_dg003/5/96; map01_dg003/5/98; map01_dg003/10/5 |
| action | ShowSceneDecoration | unsupported-legacy-pass-through | 20 | 6 | map01_lv001/5/3; map01_lv001/5/2; map01_lv001/5/6 |
| getter | GetCurrentCameraController | unsupported-blocks-evaluation | 19 | 18 | map01_dg001/1/55; map01_dg001/10001/26; map01_dg003/5/80 |
| action | SetCameraLookAt | unsupported-legacy-pass-through | 19 | 16 | map01_dg003/7/76; map01_dg003/13/9; map01_dg003/15/6 |
| action | SetTargetPropertyInt | unsupported-legacy-pass-through | 18 | 3 | map01_lv003/1/2; map01_lv003/1/12; map01_lv003/11/2 |
| action | BlendToCamera | unsupported-legacy-pass-through | 17 | 14 | map01_dg011/13/4; map01_lv001/30001/14; map01_lv002/4/3 |
| action | BoolCompare | unsupported-legacy-pass-through | 17 | 3 | map01_lv001/5/62; map01_lv002/1/32; map01_lv002/1/40 |
| action | CreateEffectAtPosition | unsupported-legacy-pass-through | 16 | 5 | map01_lv001/70005/2; map01_lv006/30001/61; map01_lv006/30001/159 |
| action | EntityMoveToWithSpeed | unsupported-legacy-pass-through | 16 | 2 | map01_dg012/1/4; map01_dg012/1/5; map01_dg012/1/18 |
| getter | GetEntityExist | unsupported-blocks-evaluation | 16 | 8 | map01_lv001/10008/33; map01_lv001/10008/34; map01_lv001/10008/35 |
| action | PlayEffectOnTarget | unsupported-legacy-pass-through | 16 | 10 | map01_dg003/20008/2; map01_dg003/20010/2; map01_dg003/20011/2 |
| action | SetLookatCameraHorizontalVerticalValue | unsupported-legacy-pass-through | 15 | 14 | map01_dg003/13/10; map01_dg003/15/7; map01_dg003/15/10 |
| action | ShowMapName | unsupported-legacy-pass-through | 15 | 15 | map01_dg001/1/30; map01_dg003/5/21; map01_dg004/4/20 |
| action | ShowUIToast | unsupported-legacy-pass-through | 15 | 9 | map01_dg005/2/14; map01_dg005/2/28; map01_dg005/2/65 |
| header | OnAnyEntityStart | not-dispatched-by-server-interpreter | 14 | 14 | map01_dg003/10000/202; map01_dg009/50000/98; map01_dg009/60000/105 |
| header | OnUIInteract | not-dispatched-by-server-interpreter | 14 | 9 | map01_lv001/20006/9; map01_lv002/20003/17; map01_lv003/6/0 |
| action | EntityPtrListAppendValue | unsupported-legacy-pass-through | 13 | 5 | map01_dg009/50000/81; map01_dg009/50000/83; map01_dg009/50000/85 |
| getter | MakeTrackingInfoList | unsupported-blocks-evaluation | 13 | 2 | map01_lv006/90003/19; map01_lv006/90003/22; map01_lv006/90003/25 |
| action | QuestSetObjectiveHUD | unsupported-legacy-pass-through | 13 | 2 | map01_lv006/90003/5; map01_lv006/90003/11; map01_lv006/90003/17 |
| action | SetTargetForceInFight | unsupported-legacy-pass-through | 13 | 8 | map01_dg001/1/23; map01_dg001/1/24; map01_lv001/70006/36 |
| action | SpawnEnergyShared | unsupported-legacy-pass-through | 13 | 5 | map01_dg003/10000/158; map01_dg009/50000/80; map01_dg009/50000/82 |
| action | ToggleUI_DevOnly | unsupported-legacy-pass-through | 13 | 5 | map01_dg003/2/42; map01_dg003/2/43; map01_dg003/2/44 |
| getter | FloatGetter | unsupported-blocks-evaluation | 12 | 5 | map01_dg004/1/23; map01_dg004/1/50; map01_dg004/1/82 |
| getter | GetCurSquadAllDead | unsupported-blocks-evaluation | 12 | 9 | map01_lv001/70006/5; map01_lv001/70006/21; map01_lv002/1/58 |
| header | OnBeingScanned | not-dispatched-by-server-interpreter | 12 | 8 | map01_lv006/90003/0; map01_lv006/90003/6; map01_lv006/90003/12 |
| header | OnNpcPatrolCheckpointReach | not-dispatched-by-server-interpreter | 12 | 10 | map01_dg003/20008/6; map01_dg003/20010/6; map01_dg003/20011/6 |
| action | CheckInt | unsupported-legacy-pass-through | 11 | 1 | map01_lv006/30010/87; map01_lv006/30010/95; map01_lv006/30010/101 |
| action | CameraShake | unsupported-legacy-pass-through | 10 | 10 | map01_dg003/10/2; map01_dg003/13/23; map01_dg003/21/28 |
| getter | GetCurrentRealTime | unsupported-blocks-evaluation | 10 | 6 | map01_dg004/4/0; map01_dg004/4/3; map01_dg009/1/9 |
| action | PlayAudiAtPosition | unsupported-legacy-pass-through | 10 | 4 | map01_dg003/10/3; map01_dg003/21/29; map01_lv005/40001/2 |
| action | RepeatAction | unsupported-legacy-pass-through | 10 | 7 | map01_dg009/50000/94; map01_dg009/60000/92; map01_dg009/70000/81 |
| action | BlockBattleMusic | unsupported-legacy-pass-through | 9 | 2 | map01_lv001/70004/4; map01_lv001/70004/46; map01_lv001/70004/51 |
| action | HideEntityList | unsupported-legacy-pass-through | 9 | 7 | map01_dg005/1/5; map01_lv001/30015/8; map01_lv001/20002/2 |
| getter | IntGetterRandom | unsupported-blocks-evaluation | 9 | 4 | map01_lv005/100013/22; map01_lv005/100022/35; map01_lv005/100022/7 |
| action | NpcPatrolStart | unsupported-legacy-pass-through | 9 | 7 | map01_dg003/20008/7; map01_dg003/20010/7; map01_dg003/20011/7 |
| header | OnBattleSignal | not-dispatched-by-server-interpreter | 9 | 5 | map01_lv001/70006/16; map01_lv002/1/34; map01_lv003/10/35 |
| action | PlayAudioOnTarget | unsupported-legacy-pass-through | 9 | 5 | map01_lv001/30001/17; map01_lv001/10012/4; map01_lv001/10012/14 |
| action | SetBoolInvert | unsupported-legacy-pass-through | 9 | 8 | map01_dg001/10000/7; map01_dg001/10004/5; map01_lv001/100000/4 |
| getter | Vector3Minus | unsupported-blocks-evaluation | 9 | 3 | map01_dg006/1/29; map01_dg006/1/31; map01_dg006/1/33 |
| action | WhileAction | unsupported-legacy-pass-through | 9 | 8 | map01_dg009/10000/89; map01_dg009/110000/15; map01_lv001/10008/21 |
| getter | EntityPtrListGetValue | unsupported-blocks-evaluation | 8 | 8 | map01_dg009/50000/96; map01_dg009/60000/94; map01_dg009/70000/83 |
| action | FinishBuff | unsupported-legacy-pass-through | 8 | 4 | map01_dg003/10/9; map01_dg003/21/6; map01_dg003/10000/3 |
| getter | GetTargetPropertyVector3 | unsupported-blocks-evaluation | 8 | 4 | map01_dg007/1/5; map01_dg007/1/7; map01_dg007/1/13 |
| action | RefreshSkillCooldown | unsupported-legacy-pass-through | 8 | 2 | map01_dg003/22/22; map01_dg003/10000/37; map01_dg003/10000/13 |
| getter | VectorThreeListGetValue | unsupported-blocks-evaluation | 8 | 8 | map01_dg011/4/65; map01_dg011/6/65; map01_dg011/7/65 |
| getter | GetTargetPropertyInt | unsupported-blocks-evaluation | 7 | 1 | map01_lv005/50000/103; map01_lv005/50000/92; map01_lv005/50000/94 |
| action | SetEntityPosition | unsupported-legacy-pass-through | 7 | 4 | map01_lv001/5/54; map01_lv001/5/60; map01_lv001/5/65 |
| action | SpawnTempEnemy | unsupported-legacy-pass-through | 7 | 2 | map01_dg009/100000/11; map01_dg009/100000/18; map01_dg009/100000/24 |
| action | BlackboardSetFloat | unsupported-legacy-pass-through | 6 | 4 | map01_dg004/4/1; map01_dg004/4/4; map01_dg009/1/7 |
| action | CheckBool | unsupported-legacy-pass-through | 6 | 5 | map01_lv001/70006/9; map01_lv002/1/21; map01_lv005/40007/8 |
| action | ClearMainCharFocusTarget | unsupported-legacy-pass-through | 6 | 6 | map01_dg003/5/103; map01_dg003/15/14; map01_dg003/17/13 |
| action | CreateEffectSafeZone | unsupported-legacy-pass-through | 6 | 3 | map01_lv006/30001/153; map01_lv006/30001/84; map01_lv006/30002/177 |
| getter | EntityGetter | unsupported-blocks-evaluation | 6 | 6 | map01_dg003/20008/0; map01_dg003/20010/0; map01_dg003/20011/0 |
| getter | FloatGetterMinus | unsupported-blocks-evaluation | 6 | 6 | map01_dg004/4/7; map01_dg009/1/11; map01_dg012/1/91 |
| getter | GetEntityEulerAngles | unsupported-blocks-evaluation | 6 | 2 | map01_dg003/8/57; map01_dg013/1/12; map01_dg013/1/21 |
| header | OnIntHpZero | not-dispatched-by-server-interpreter | 6 | 1 | map01_lv006/20013/0; map01_lv006/20013/2; map01_lv006/20013/5 |
| header | OnSquadInFightChanged | not-dispatched-by-server-interpreter | 6 | 6 | map01_dg009/90000/8; map01_lv001/70004/0; map01_lv001/70006/11 |
| action | ResetEntity | unsupported-legacy-pass-through | 6 | 3 | map01_lv001/70006/3; map01_lv005/40007/2; map01_lv005/40007/23 |
| action | SetAnimatorTrigger | unsupported-legacy-pass-through | 6 | 3 | map01_lv006/30001/143; map01_lv006/30001/176; map01_lv006/30002/73 |
| action | SetEnablePlayerMoveCamera | unsupported-legacy-pass-through | 6 | 3 | map01_dg001/1/15; map01_dg001/1/25; map01_dg003/20006/12 |
| action | SetEntityInCinematic | unsupported-legacy-pass-through | 6 | 1 | map01_dg001/1/19; map01_dg001/1/20; map01_dg001/1/38 |
| action | SetTriggerIsActive | unsupported-legacy-pass-through | 6 | 2 | map01_lv005/20000/10; map01_lv005/20000/16; map01_lv005/20000/23 |
| condition | CheckTalkFinish | unsupported-blocks-evaluation | 5 | 4 | map01_lv001/10003/; map01_lv001/40004/; map01_lv002/10014/ |
| action | DestroyAbilityEntity | unsupported-legacy-pass-through | 5 | 5 | map01_dg003/10000/159; map01_dg009/50000/95; map01_dg009/60000/93 |
| action | EntityPtrListRemoveValue | unsupported-legacy-pass-through | 5 | 5 | map01_dg009/50000/108; map01_dg009/60000/111; map01_dg009/70000/111 |
| getter | FloatGetterIntToFloat | unsupported-blocks-evaluation | 5 | 2 | map01_lv005/100013/23; map01_lv005/100022/36; map01_lv005/100022/8 |
| header | OnDialogEnter | not-dispatched-by-server-interpreter | 5 | 4 | map01_lv001/70004/68; map01_lv005/100013/27; map01_lv005/100022/9 |
| header | OnEntityStart | not-dispatched-by-server-interpreter | 5 | 3 | map01_lv002/3/10; map01_lv005/40000/39; map01_lv005/50022/30 |
| header | OnIgniteEnergyFusion | not-dispatched-by-server-interpreter | 5 | 5 | map01_dg003/10000/172; map01_dg009/50000/107; map01_dg009/60000/110 |
| action | PlayVoice | unsupported-legacy-pass-through | 5 | 2 | map01_lv001/10008/23; map01_lv001/10008/26; map01_lv001/10008/29 |
| action | SetMainCharFocusTarget | unsupported-legacy-pass-through | 5 | 5 | map01_dg003/5/101; map01_dg003/15/18; map01_dg003/17/5 |
| getter | CheckMissionQuestIdIsProcessing | unsupported-blocks-evaluation | 4 | 4 | map01_dg001/10002/4; map01_lv001/50000/0; map01_lv001/50001/5 |
| getter | EntityPtrListGetLength | unsupported-blocks-evaluation | 4 | 2 | map01_dg009/100000/38; map01_dg009/110000/26; map01_dg009/110000/27 |
| action | FillCharacterUsp | unsupported-legacy-pass-through | 4 | 2 | map01_dg003/22/33; map01_dg003/10000/42; map01_dg003/10000/100 |
| action | ManuallyStopGuideGroup | unsupported-legacy-pass-through | 4 | 3 | map01_dg003/5/16; map01_dg003/17/27; map01_dg003/19/67 |
| action | NpcSetCanTalk | unsupported-legacy-pass-through | 4 | 4 | map01_lv001/20004/3; map01_lv001/20006/3; map01_lv001/20007/3 |
| header | OnBBVariableChanged | not-dispatched-by-server-interpreter | 4 | 4 | map01_dg007/1/23; map01_lv006/30001/90; map01_lv006/30002/31 |
| header | OnDialogExit | not-dispatched-by-server-interpreter | 4 | 3 | map01_dg001/1/12; map01_lv005/100022/28; map01_lv005/100022/52 |
| header | OnSavepointReach | not-dispatched-by-server-interpreter | 4 | 1 | map01_lv001/70004/21; map01_lv001/70004/24; map01_lv001/70004/29 |
| action | ResetEntityList | unsupported-legacy-pass-through | 4 | 4 | map01_lv001/70004/12; map01_lv001/70008/13; map01_lv005/40005/1 |
| action | SetSquadMemberPosRot | unsupported-legacy-pass-through | 4 | 1 | map01_dg001/1/6; map01_dg001/1/7; map01_dg001/1/52 |
| action | SpawnTempEntity | unsupported-legacy-pass-through | 4 | 1 | map01_lv002/1/3; map01_lv002/1/4; map01_lv002/1/5 |
| getter | StringGetterFloatToString | unsupported-blocks-evaluation | 4 | 4 | map01_dg004/4/8; map01_dg009/1/12; map01_dg012/1/92 |
| action | CameraShakeAtPosition | unsupported-legacy-pass-through | 3 | 3 | map01_lv006/30001/80; map01_lv006/30002/120; map01_lv006/30003/134 |
| action | EntityAttachToParent | unsupported-legacy-pass-through | 3 | 1 | map01_lv005/50022/32; map01_lv005/50022/35; map01_lv005/50022/38 |
| action | FinishExecution | unsupported-legacy-pass-through | 3 | 1 | map01_lv001/70004/27; map01_lv001/70004/31; map01_lv001/70004/35 |
| getter | FloatGetterMultiply | unsupported-blocks-evaluation | 3 | 1 | map01_dg004/1/24; map01_dg004/1/51; map01_dg004/1/53 |
| getter | GetSquadInFight | unsupported-blocks-evaluation | 3 | 3 | map01_lv001/10009/6; map01_lv002/20000/12; map01_lv002/30001/7 |
| getter | IntNotEqual | unsupported-blocks-evaluation | 3 | 1 | map01_lv005/50000/87; map01_lv005/50000/89; map01_lv005/50000/91 |
| action | NpcPatrolPause | unsupported-legacy-pass-through | 3 | 1 | map01_lv005/50022/3; map01_lv005/50022/13; map01_lv005/50022/21 |
| header | OnMusicBeatEvent | not-dispatched-by-server-interpreter | 3 | 3 | map01_lv006/30001/150; map01_lv006/30002/174; map01_lv006/30003/180 |
| header | OnSafeZoneScanHit | not-dispatched-by-server-interpreter | 3 | 3 | map01_lv006/30001/124; map01_lv006/30002/149; map01_lv006/30003/163 |
| action | SafeZoneDoScan | unsupported-legacy-pass-through | 3 | 3 | map01_lv006/30001/82; map01_lv006/30002/121; map01_lv006/30003/135 |
| action | SetCheckpoint | unsupported-legacy-pass-through | 3 | 2 | map01_dg001/6/10; map01_lv001/70006/24; map01_lv001/70006/50 |
| action | TeleportToTarget | unsupported-legacy-pass-through | 3 | 3 | map01_dg003/14/6; map01_dg003/19/79; map01_dg003/10000/132 |
| action | BlockResetMusic | unsupported-legacy-pass-through | 2 | 1 | map01_lv001/70004/45; map01_lv001/70004/50 |
| getter | ComparePlayerHasItem | unsupported-blocks-evaluation | 2 | 1 | map01_lv001/40010/5; map01_lv001/40010/7 |
| action | DebugChangeTMPText | unsupported-legacy-pass-through | 2 | 1 | map01_dg009/10000/135; map01_dg009/10000/138 |
| action | EnterSplineMove | unsupported-legacy-pass-through | 2 | 2 | map01_dg003/13/28; map01_dg003/20000/3 |
| header | OnAnyEnemyPoiseZero | not-dispatched-by-server-interpreter | 2 | 2 | map01_dg003/22/28; map01_lv006/30010/73 |
| header | OnSpecificEntityListDie | not-dispatched-by-server-interpreter | 2 | 2 | map01_dg010/16/23; map01_lv001/50001/0 |
| action | PreLoadAction | unsupported-legacy-pass-through | 2 | 2 | map01_dg001/1/5; map01_lv006/20025/1 |
| action | SetEntityScale | unsupported-legacy-pass-through | 2 | 1 | map01_dg009/10000/83; map01_dg009/10000/94 |
| action | SetTargetPropertyString | unsupported-legacy-pass-through | 2 | 1 | map01_lv005/20000/4; map01_lv005/20000/27 |
| action | AddShortImmuneBuff | unsupported-legacy-pass-through | 1 | 1 | map01_lv002/20001/7 |
| action | ApplyHpDamage | unsupported-legacy-pass-through | 1 | 1 | map01_lv001/20008/2 |
| action | BranchAction | unsupported-legacy-pass-through | 1 | 1 | map01_lv002/1/10 |
| condition | CheckQuestState | unsupported-blocks-evaluation | 1 | 1 | map01_lv002/10016/ |
| action | ContextSetInt | unsupported-legacy-pass-through | 1 | 1 | map01_lv006/10000/18 |
| action | DebugSetTeamSquadMember | unsupported-legacy-pass-through | 1 | 1 | map01_dg001/1/8 |
| action | EntityPtrListClear | unsupported-legacy-pass-through | 1 | 1 | map01_dg009/50000/89 |
| getter | FloatGetterDivide | unsupported-blocks-evaluation | 1 | 1 | map01_dg004/1/83 |
| action | GetCameraParam | unsupported-legacy-pass-through | 1 | 1 | map01_dg003/13/11 |
| getter | GetEntityHp | unsupported-blocks-evaluation | 1 | 1 | map01_lv001/20008/4 |
| getter | GetEntityScale | unsupported-blocks-evaluation | 1 | 1 | map01_dg009/10000/99 |
| getter | GetIsLeaderInTrigger | unsupported-blocks-evaluation | 1 | 1 | map01_lv005/10000/24 |
| getter | GetIsLeaderInTriggerList | unsupported-blocks-evaluation | 1 | 1 | map01_lv001/70004/42 |
| action | LeaveSplineMove | unsupported-legacy-pass-through | 1 | 1 | map01_dg003/20001/1 |
| action | NpcPlayMontage | unsupported-legacy-pass-through | 1 | 1 | map01_lv002/10014/2 |
| header | OnAnyEntityChangeMode | not-dispatched-by-server-interpreter | 1 | 1 | map01_dg003/22/8 |
| header | OnPoiseZero | not-dispatched-by-server-interpreter | 1 | 1 | map01_dg003/10000/188 |
| header | OnSquadMemberUspReachMax | not-dispatched-by-server-interpreter | 1 | 1 | map01_dg003/10000/178 |
| condition | PlayerHasItemInItemBag | unsupported-blocks-evaluation | 1 | 1 | map01_lv002/10016/ |
| action | ScanInteractive | unsupported-legacy-pass-through | 1 | 1 | map01_lv006/90003/48 |
| action | ShowEndingToast | unsupported-legacy-pass-through | 1 | 1 | map01_lv006/100001/14 |
| getter | StringListContainsValue | unsupported-blocks-evaluation | 1 | 1 | map01_dg003/22/14 |
| getter | Vector3Getter | unsupported-blocks-evaluation | 1 | 1 | map01_dg009/10000/101 |

## Structural findings for batch triage

| Finding | Count | Examples (source: scene/script/path) |
|---|---:|---|
| unresolved-action | 276 | map01_dg001_lv_data_sub_e1m1.json: map01_dg001/10002/dataMap.actionList[0]._onFalseID; map01_dg003_lv_data_sub_01.json: map01_dg003/10000/dataMap.actionList[46]._defaultID; map01_dg004_lv_data.json: map01_dg004/2/dataMap.actionList[31]._onFalseID |
| duplicate-node-id | 65 | map01_dg003_lv_data.json: map01_dg003/10/getterList; map01_dg003_lv_data.json: map01_dg003/13/getterList; map01_dg003_lv_data.json: map01_dg003/21/getterList |

Repeated getter/action IDs are ambiguous because runtime IndexById retains the last definition. Missing action0 can be an exported default sentinel; inspect the original node and runtime action semantics before treating it as a broken edge. Full findings are in the JSON; no assets were rewritten to silence them.

## Per-scene overview

| Scene | Script entries | Nodes | Unsupported action occurrences | Unsupported getter occurrences | Structural findings |
|---|---:|---:|---:|---:|---:|
| map01_dg001 | 7 | 114 | 34 | 5 | 1 |
| map01_dg003 | 28 | 1022 | 373 | 85 | 6 |
| map01_dg004 | 3 | 256 | 70 | 27 | 2 |
| map01_dg005 | 3 | 107 | 45 | 0 | 1 |
| map01_dg006 | 5 | 131 | 27 | 37 | 5 |
| map01_dg007 | 1 | 36 | 10 | 4 | 1 |
| map01_dg008 | 2 | 363 | 190 | 48 | 0 |
| map01_dg009 | 12 | 1126 | 228 | 59 | 9 |
| map01_dg010 | 12 | 809 | 140 | 11 | 1 |
| map01_dg011 | 10 | 921 | 113 | 21 | 0 |
| map01_dg012 | 1 | 122 | 20 | 26 | 3 |
| map01_dg013 | 1 | 133 | 34 | 21 | 4 |
| map01_lv001 | 51 | 850 | 238 | 34 | 86 |
| map01_lv002 | 27 | 336 | 76 | 18 | 27 |
| map01_lv003 | 11 | 243 | 58 | 6 | 16 |
| map01_lv005 | 49 | 905 | 163 | 52 | 92 |
| map01_lv006 | 27 | 1345 | 414 | 138 | 87 |
