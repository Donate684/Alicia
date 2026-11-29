# Confirmed: external construction bounds incorrectly became protected main-base land

2026-11-29, Kyiv16:23–16:36. User confirmed after Hot Reload/reconnect: “всё работает фиксируй пожалуйста.” Gameplay confirmation is map01_lv002; generic code/tests cover the supported external regions, not every enemy feature on every map.

## Same instance resets, rather than repeated spawning

User returned from the working first-map comparison to recorded road position250/33.3/133.7. Fresh connection50456, sampled position251.255/33.283/128.969. Native samples1795962188880–1795962199652 show actor560 keeps object251EF4EFC00/instanceUID3649, movement/AI/AbilitySystem enabled(state7), no dead/finished flag. HP1786→1766.6906159→1786→1761.6906159→1786, inFight briefly1 then0. Thus the same actor heals/resets; this is not repeated server creation. Other patrol actors move, so “all actors never move” is not a precise description of runtime.

Before samples: investigation-e1m5/enemy-combat-series/*.txt. Working map1 sample: ENEMY_GOOD_MAP_SNAPSHOT.txt. Read-only bounded collector, no gameplay methods/hooks/writes. User supplied actual attacks. Previous rejected hypotheses/report provenance: MONSTER_MOVEMENT.md. Its movement-echo correction explicitly did NOT fix this symptom.

## Original AI and native consumer chain

Original bundle main/2b6d9adb4a.ab, typed source investigation-e1m5/source/FSM_CommonEnemy.json: Battle state1 transitions to state5 when CheckActorStatus3 OR8. State5 plays P_agtrinit_summon, ReturnToBornLocation(forceReturn=true), clears TargetActor, releases attack token. This accounts for the recreation-like visual.

Nested enum syntax: `Beyond.Gameplay.AI.Condition|CheckActorStatus/StatusType|@enum`. Status3=IsTooFarFromBornPos;8=IsInFactoryRegion. Native OnCheck25282C0 case8→2528594 gets remoteFactoryManager and calls IsWorldPositionInMainRegion2377B20 at2528606. Manager selects the actual world/scene and calls RemoteFactoryUtil.IsWorldPositionInMainRegion23BBCC0, which converts position to grid and tests main-region rectangles with IsPointInRangeList23BB8C0. Binary windows25282C0/2377B20/23BBCC0 retained beside snapshots; capture method maps remain in Client/AliciaDiagnostics. Original aiconf_eny_0029_lbmob from4befd7c385.ab also retained: maxRangeFromBorn60, pursue15. The failing actors were at their born points, not60m away.

## Server cause and shared correction

BuildClientBootstrapContext erroneously mapped every external authored BuildableRange(level<=1) to ScdFactorySyncScene.MainMesh. MainMesh is protected **main-base territory**, not generic construction availability. Original TotalFactoryRegions/merged LvFactoryRegion mark these regions isMainRegion=false. Map2 rectangle(-480,-313,465,534), rooted479.4/131.8/212.25, covers actors258/560 at247–250/33/129. AI sees protected factory land, immediately returns/heals on hits. This was an error in Alicia's generic construction context, not absent enemy AI or a need to script every mob server-side.

GameServer.FactoryRegions now populates MainMesh only when authored.IsMainRegion. External scenes keep level/world/scene, physical nodes, connections, bandwidth, scanned-area gates and original construction terrain. Existing small home compatibility main-base patch stays. No arbitrary safe radius, AI edits, guessed position/health, forced kill or direct save mutation. Exact original-server packet timing was not recovered, but original predicate semantics, serialized rectangles and successful intervention establish this defect.

## Regression and confirmation

FactoryCombatBoundaryTests failed on old MainMesh then passed: recorded actors258/560 lie inside original external buildable bounds and outside corrected MainMesh; existing storage node/scene and home main land preserved. Genuine authored mainflag still yields protected territory. Initial harness used node.SceneName instead of node.Transform.SceneName; fixed before measuring the old defect. ConstructionRegionTests' previous “all scenes must have MainMesh” assertion encoded the bug and now distinguishes home/external. All5 scenes and actual placement/area/storage tests retained.

Final146 server tests pass, both externalsmokes and3 pinned scenarios pass, Server/Inspect0warnings/errors, audit/index regenerated. No recording/fixture regenerated. Core/App unchanged; native diagnostics remain794EDC... with unchanged normal-loader rollback108578....

User pre-update report: episode-20261129-143512-652-6ba73827376f4092a9034793de01a413.zip16:35:12. User operated Hot Reload/reconnect; new connection64206/map2. Four control samples1795962964726–1795962970507: actor560 object252A5A00540/UID130949, HP1206.7323036 stays below1786, inFight1 persists. Saved with -fixed.txt suffix. Reconnect naturally changes instanceUID/address; compare within a session. User explicitly confirmed working gameplay; assistant performed no GM kill. Full factory packet log was truncated JSON, so it was not parsed as complete context proof.

All prior saves/localization/uncommitted work preserved. No automatic diagnostic removal. Future enemy/script failures still need independent evidence; do not repeat the earlier failed movement-echo hypothesis as this root cause.
