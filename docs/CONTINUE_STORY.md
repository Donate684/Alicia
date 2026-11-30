# Alicia: актуальная передача сюжетной отладки

## RESTORED RECONSTRUCTION: missing Sector Relay Tower — 30 November 2026

Fresh report134739/session915d8ac1 ends on map01_lv001, e2m1_q#004,
position736.2577/100.1166/229.17908, with no power_gate_1 node. User's Alpha
reference shows tower during source40007/radio_e2m1q25/cameras40001/40002.
Original FactoryTable category19 → FCNodeType.PowerGate20, original interactive
int_fac_power_gate_1, DP InstKey map01_lv001_power_gate_2 → map01_lv003 gate1.
Exact original server position unavailable. User explicitly approved reconstruction:
world757.62/97.6898956/209.02, grid(-420,143), direction2; height from anchor40040,
offset5.58/0/-7.19. Config provenance labels this; actual model/height need client
confirmation. Stable bootstrap adds one node/actor950003, preserves player nodes
and IDs across save reload; no live save edits, quest credit or resource grants.
Original component enum has no PowerGate payload; native234CED0 wrapper has only
placeholder string. Minimal node20/transform/InstKey/interactive serialized; no
invented StablePower generation. Cross-map electricity and peer tower placement
remain separate, not declared restored by the source endpoint metadata alone.
316/316 full tests, both external smokes and three synthetic scenarios pass.
Storage test now hydrates its existing node like production to reserve ID7.
Synthetic scenarios explicitly opt into changed assets (AllowAssetMismatch=true),
retain original ZIP/SHA/inputs/endpoints; real report replay remains strict by default.
Server/Inspect builds zero warnings/errors; audit/index refreshed, diff clean.
Core unchanged26B4A012..., no GUI closure needed. Standing native enemy target
restored, collector/loader intact. User Hot Reload/reconnect then inspect rock;
actual original-client appearance/UI confirmation pending. Evidence/checksums:
audits/SECTOR_RELAY_TOWER.md and sector-relay-source/.


## RESTORED RECONSTRUCTION: repaired-base stealth phase retirement — 30 November 2026

User confirms old stealth behavior should not operate in repaired-base phase; asks
about stale scripts/NPCs. Same map01_lv001 contains merged source sub-levels; live
phase/state gates remain partial globally. Fresh717c23b6 report131855 is truncated;
retained event371/103/seq253 requests explicit zero position/reason1, echoed46 then
falls toY=-150.51535. e1m3 is already3; old70004 checkpointpos4 remains. Original
scene5 emits MoveSneak when e1m3 completes, also checks on reconnect. Handler was
missing; Perlica has no implementation. Native GetEntityPosition23E4A00 returnszero
for missing EntityPtr; authored pos4 anchor70746 is463.33548/106.747696/409.5592.
Exact MoveSneak relocation/retirement behavior is unavailable. User-requested
bounded RECONSTRUCTION retires only70004 and21owned objects (10enemies/11interactive,
NO NPCs) after actuale1m3 completion. Initial context/state/activate/force/cache,
AOI/create/reveal/reset share gate; no dead/kill/quest credit or mass-hide writes.
Normal mobs/Qin40037/other maps preserved; active early stealth stage stays allowed.
Actual mission completion publishes112 before37 so original client music cleanup
can run. Source MoveSneak and mission completion notify retirement; saved properties
survive. Queued same-scene reason1zero reset gets46 at unchanged transform/UpSeq,
no origin teleport. Already falling save is not edited/rewound. Active-stage missing
checkpoint streaming and general NPC/world phase completion remain separate work.
314/314 full tests pass (four new regressions), both external smokes and all three
pinned scenarios pass. Server/Inspect builds clean. Audit/index regenerated; diff
check clean. Core unchanged26B4A012..., no GUI closure needed. Native evidence saved,
standing enemy targets restored, loader intact. User Hot Reload/reconnect/test fight;
actual original-client confirmation pending. Do not generalize this policy to all
completed-mission actors. Details: audits/STEALTH_SCENE_PHASE.md and stealth-phase-source.


## FIXED AIC → Quarry acceptance must preserve the base-gate walk — 30 November 2026

Fresh nontruncated report125929/session69517b27a111404fbe311704c265918f proves event165
315/seq114 finishes e1m9 d0d84f/1994fa00 after Andre, accepts e2m1_q#001 then wrongly
emits24 to map01_lv003. Generic acceptance used Mission.SceneId as transport.
Original q#001 and its Qin tracking are at Hub Base; Qin40037 source position
573.817/106.034/202.171, both initial dialogue targets remain map01_lv001; q#004
later waits for actual quarry entry. No quest/catalog ordering change was needed.
Acceptance now preserves current map/position and demanded NPC/tracking; retain
only guarded established post-FMV e0m1-complete→e1m1 dg003→dg001 compatibility
handoff. Explicit client/script travel and reviewed e1m8 TravelStage stay separate.
No travel from map-objective activation alone. Already misplaced live character
and quest progress are not rewritten or automatically returned; player can use
ordinary map travel back to Hub Base and continue the still-active Qin objective.
Two new production-handler tests use exact report315 body, assert no24/88, actual
Qin40037, reconnect, both dialogues→q#004 still incomplete; preserve prologue trip.
Final310/310 tests, both external smokes and three pinned scenarios pass. Server/
Inspect builds zero warnings/errors; script audit/index refreshed, diff check clean.
Core unchanged (26B4A012... previously installed). User Hot Reload/reconnect needed;
actual corrected walk/client confirmation pending. No gameplay launch/save editing.
Details: audits/MISSION_ACCEPTANCE_TRAVEL.md and mission-acceptance-travel-source.json.


## RESTORED Basic FAC research lifecycle — 30 November 2026

Fresh report122828/session45b44bc10b374198a0ae5711ab841bda contains both saved
miner_1 nodes19/21 and current d0d92a/CheckUnlockTech(Basic FAC).200.Stt was empty;
211 and quest predicate had no implementation. Original32node projection now sends
saved states and504 placed-template progress/flags; placement/dismantle update204.
211 checks source pre-nodes/previous layer, actual materials and supported501action.
Cost25powder, blueprint1, pole10/diamond30 and technology/formulas commit atomically;
failed write rolls back, retry/reconnect cannot duplicate rewards. Zero-count UI
unlock reward is not a second grant. Basic building blueprint has no manual recipe
link; no invented205. Normal CheckUnlockTech(PropertyKey) advances real quest only
after actual research; reconnect evaluates persisted unlock. No live-save edits.
Scope: generic16regular501blueprint nodes when all gates met. Other502/2004/3000/5001
and special actions remain rejected;511production criteria remain false pending
original meaning/durable producer. Perlica useful count/action comparison, not proof
of entire server semantics. Native6010CheckInPowerMinerCount is unrelated to504.
Final full Debug suite308/308 passed, including six new research regressions:
count/reload, actual unlock/reward/quest/retry, failed-save rollback, invalid gates,
dismantle wire order and distinct composite leaves across reconnect. Both external
smokes and three pinned scenarios pass. User closed Alicia; full Debug solution
zero warnings/errors. Script audit/index regenerated; diff check clean.
Source/App Core SHA25626B4A01204D472536A4BF5B61B568E7B8C2BFF467C7EB4816C4C821885F6E0BB
matches. Native source evidence retained; standing enemy targets restored, loader
unchanged. User launch Alicia/reconnect/open Tech Tree: expect Basic FAC2/2; manually
research for25powder, then check rewards/quest. Original client confirmation pending.
Details: audits/FACTORY_TECHNOLOGY.md and technology-source/manifest.json.


## RESTORED mining timer units and discovered-beacon formulas — 30 November 2026

User confirms initialized rig/pickup but screenshot shows34560s and empty Formulas.
Fresh live log14:11:44 has221 rate15; the old114818 ZIP predates this state.
Native concrete get_generalTotalProgress2393E50 returns literal518400000 (1EE62800),
so original Lua total/(rate*1000) reproduces34560 exactly. Only outgoing collector
progress/rate now scale to native units: source30000→259200000,15→129600,4s/50%.
Saved progress/table60000 and approved four-second server cycle stay unchanged.
Local feedback is preloaded after context/scene and refreshed on power/cache sync
so once-only panel initialization does not precede its asynchronous202 response.
Miner references are gated by original IsItemFound(building beacon), not Visible.
Original item_id.dic now maps actual owned items/player-placed beacons to FoundItem1
bits; preserve history and unknown/unowned/recipe-only exclusion. Save before166,
login reconcile before165; no resource/unlock/quest grants. Numeric miner1beacon225.
302/302 tests pass (four new MiningUiContractTests), both external smokes and three
pinned scenarios pass. Server/Inspect builds zero warnings/errors. Script audit/index
regenerated and diff check clean. Core unchanged (51A7F103... preceding installed
version). Native source windows/checksums retained, standing enemy targets restored.
User Hot Reload/reconnect/open rig/Formulas; actual corrected duration/list pending.
Details: audits/MINING_UI_UNITS_DISCOVERY.md, superseding old15work/ms wire claim.


## RESTORED miner panel and approved mining reconstruction — 30 November 2026

Fresh report114818/session7d7c9354: placement quest advanced, d0d890c now awaits
real guide_group_open_miner. Player.log proves FacMinerCtrl:59 nil cacheTransport;
server sent only Collector. All collectors now have source-required outputcache51
and cacheTransport26, preserving collector16/component ID. Native234C460/Lua prove
unconditional consumption; original FactoryUIHelper only signals panel-open after
initialization. No guide completion is forced from focus202.
User explicitly authorized marked mining reconstruction.84 original scene/prototype
anchors select a compatible single mineral under original rotated footprint.
One ore/cycle; source speed250/tickBased60000 with existing reconstructed60frames/s
means4seconds at base rate. Exact density/depletion unknown: renewable deposits,
no density multiplier/offline accrual. Source buffer50/power/disable/overload gates,
atomic progress+output rollback, recharge resume, output12/14 and common belt source.
Miner1 works buffer/belt; miner2/3 wireless/drone toggle remains unsupported.
Original221 feedback now carries collector work/ms/current progress so UI can animate;
Undo/unmatched focus gets no collector entries. Core required user closure/rebuild.
298/298 tests pass (five new cases), both external smokes and three pinned scenarios
pass. Full Debug solution zero warnings/errors after user closed Alicia. Source/App
Core hash51A7F103F19E3AA531F8FE90E98B232EE6300051A4F7780D364400FE8DBE9DBC.
Script audit/index regenerated; diff check clean. Native evidence retained and standing
enemy collector targets restored; loader unchanged. User launch/reconnect/open powered
existing rig; expect initialized window and one ore per4seconds to output, then pickup.
Actual UI/guide/animation confirmation pending. No live-save/resource/quest edits.
Details: audits/MINING_RIG_PANEL_PRODUCTION.md and mining-source/source-manifest.json.


## Mining rigs0/2: original mission-area geometry — 30 November 2026

Fresh report112628/sessionbd1f411c has saved miner_1 nodes19/21 in e1m9_13 sphere15,
but building evaluator searched only int_building_area/area_id. Shared lookup now
also resolves original mission_area_uid; SceneTriggerGeometry uses known sphere
shape2 default when absent, retaining explicit instance overrides. Both captured
positions count; second was outside old default box halfwidth5. Original typed
reference1132/a79804fd explicitlystateAny10/count2: no invented production/power gate.
Pole footprint coverage now includes native Collector miners as well as Producer.
Captured small pole22 covers19, NOT21; normal wiring/coverage still needed for second
rig's power. Quest advancement/power is NOT mining simulation; resource selection,
progress/output/depletion remain separate. No save/catalog/target/coordinates edits.
293/293 tests pass (three new MiningRigObjectiveTests), both external smokes and all
three pinned scenarios pass. Server/Inspect builds zero warnings/errors; script
audit/index regenerated, diff check clean. Core unchanged. Server ready for user
Hot Reload/reconnect; existing saved rigs should be counted without rebuilding.
Actual HUD/power UI confirmation pending. PPE stage progressed in this session;
that is observed later quest state, not universal inventory UI confirmation.
Details: audits/MINING_RIG_OBJECTIVE.md with report/source hashes and limits.


## Assembly equipment physical Bag and formula-read warnings — 30 November 2026

Report110128/session4debc50d: building_unit_1_5 crafting succeeded (231→101/217/234),
but Active PPE I/InstId2 was routed directly to Depot3. Original d0d86f requires
physical PlayerHasItemInItemBag>=1; native22AC300/22AC5A0 call GetItemCountInBag22B1490,
which scans physical cells. Do not fake this predicate with total/depot ownership.
Shared98 equipment assembly outputs now retain an actual instance in Bag using
SavedEquipInstance.BagGridIndex,101/100 Bag.Inst, separate depot projection and single
ownership count. Preflight full Bag, reuse freed material slot without delete,
move/swap/tidy/stash/discard/reload/lock preserve identity. Stash writes and lock72
save failures roll back; lock72 no longer merely echoes. Bag gear is stashed before
EquipGear. Existing depot pieces stay untouched; user must craft a new piece normally
after reconnect to test. No resource grant or automatic quest completion. Gem/item
routing unchanged. Numeric432 clears only requested existing UnreadFormula14 bits,
with persisted rollback and167 removal, distinct from229 string read markers.
290/290 tests pass (six new cases), both external smokes and three pinned scenarios
pass. Full Debug solution clean, zero warnings/errors, built after user closed Alicia.
Core/App hashA80076FDB282D9D84B1AC8E94C867C982A788BD928A00121C4A70946D3E1DCEA.
Audits/index regenerated and diff check clean. Native read-only evidence retained;
standing enemy collector targets restored, loader/gameplay untouched. User launch
rebuilt Alicia/reconnect/new craft required; actual physical Bag/UI confirmation pending.
Details: audits/ASSEMBLY_STATION_EQUIP_BAG.md, including source/routing inference limits.


## Factory output cache transfers — 30 November 2026

RESTORED shared203 receipt semantics: CHANNEL_ITEM_TRANSFER is a reusable UI channel,
not a transaction ID. Report104358/acebe7c8 shows repeated identical payloads with
new UpSeqId receiving old success without mutation. Bounded256 session receipts
now use UpSeqId+canonical body hash; new clicks/replenished buffers execute, actual
retries replay and same-sequence/different-body rejects. Legacy saved receipts are
preserved/inert; there is no durable cross-connection retry guarantee.
Captured Op14/tag24 cache-to-Depot now has the original Core request/result schema
and an atomic validated server handler with101/factory-sync/223 then item evaluation.
284/284 tests pass (six new cases), both external smokes and all three pinned
scenarios pass. Full Debug solution built after user confirmed Alicia closed:
zero warnings/errors. Core hash85B6D01CE12F94F243495E8737577E0020F008241833D0748F97729E57E819F7
matches GUI copy. Script audit/index regenerated and whitespace check clean.
Initial checks used isolated in-repo artifacts while GUI open. An old construction
test reused a successful sequence for a different operation; corrected the fixture
to use a new sequence, preserving its original NoBuildingItem assertion.
User must launch rebuilt Alicia/reconnect; actual UI transfer remains pending.
No live-save edits, resources, quest skips or game/Hot Reload launches by assistant.
Details: audits/FACTORY_CACHE_TRANSFERS.md (report/source hashes and bounded scope).


## Resource HUD labels/counters swapped — 30 November

Report102047/sessionf3a1904e: d0d86g quartz complete52/ore incomplete1; inventory
quartz57/ore1. User screenshot shows Krystallite1/10, contradicting correct server
IDs. Original MissionHudCtrl pairs description list and state list by index; server
sent SortedDictionary condition-ID order, opposite authored ore/quartz order.
Shared BuildClientObjectives now supplies source order for110/116/admission/next/
hidden/area notifications. Stored values, save schema and progression unchanged.
Two tests cover asymmetric real pair, serialized native-default consumer, reconnect,
real guide successor and known multi-objective quests. Final278/278 tests, both
external smokes and three pinned scenarios pass. Inspect/Server clean build;
script audit/index regenerated and diff check clean. Core unchanged. User Hot Reload/reconnect after ready;
expect correct Originium Ore1/10, completed Krystallite hidden. Actual HUD pending.
Details: audits/OBJECTIVE_WIRE_ORDER.md, including separate Core constructor default caveat.

## Assembly Station crafting: all original recipes / approved rolls — 30 November

Report092925/sessionefef6dd3 confirms processor18 repaired and real d0d86h guide,
but blank recipe list. Native288B800/288C540 proves IsCraftUnlocked reads the
FormulaMan.Unlocked set. Seven initial level1 recipes now admitted; item-gated
recipes unlock from owned source items and persist, all original level gates kept.
Shared230/231/232/233 handler validates processor/repair/scene/region/type/count/
full materials/selected distinct unlocked unattached gems; creates real instances,
atomic save/rollback then101/217/234 and real quest reevaluation.229 read markers.
User explicitly approved gem1primary+2differentextra/first-level source effects and
refine+5% base attributes for1point at original allowed recipe/level; both are
RECONSTRUCTION, not recovered Alpha distributions. Exact native gem wire is
termId:cost (22C16E0); source first-level costs may be10. Saved terms/totalCost,
instance IDs and node points survive reconnect; recorded random seed reproduces rolls.
Current level1 remains; no upgrade/worker/technology/guide bypass was added.
Core/GUI rebuilt clean while observed closed, hash8478A17E1790EBEF9C7E582540AB4384C
B18AAC4BA2ECEF2A188E35F846E70C1; user relaunched for native read checks. Final276/276
tests pass, including all200 original recipes and approved reconstruction policies.
Both external smokes/three pinned scenarios pass; Inspect/Server clean build and
audit/index regenerated. Core remains same installed hash. User Hot Reload/reconnect/open station.
Actual final craft/render/reward confirmation pending. Native targets restored.
Details and explicit source/policy limits: audits/ASSEMBLY_STATION_CRAFTING.md.

## Assembly Station preplaced instance restored — 30 November

Report090752/sessiona45f7d06: d0d83f active, sp_proc_sta_1 absent, only hub repaired.
User requested original building restoration. Existing retained factory_state_3 has
processor at(21,-20)/face2/level1; exact text hash reverified. Single-state placement,
NOT hub-style consensus; snapshot broken=false is not imported. Original repair
row requires5 item_crystal_powder. Embedded selected placement now bootstraps one
repair-bound physical Special17/25 node; type20 registered in200 Processor.Machines
level1. No invented Interactive wrapper; no resource/progress/quest edits or grants.
Two new repair/context/reload/cost/retry tests; final260/260 tests, both external
smokes and three pinned scenarios pass. Inspect/Server clean build; audit/index
regenerated and diff check clean. Core unchanged.
After ready: user Hot Reload/reconnect, verify Assembly Station visible/Repair, pay
original five powder and observe actual quest transition. Actual UI pending.
Details: audits/ASSEMBLY_STATION_PLACEMENT.md; full processor crafting remains separate.

## RESTORED: global factory formula reference lists — 30 November

User explicitly requested all known buildings and a restoration note. Report090107
has empty Shredding formula panel; actual200 lacks machine recipe IDs. Original
FormulaCtrl -> FactoryUtils.getBuildingCrafts filters IsFormulaVisible. Shared200
Visible now covers all four authored recipe families: manual16/workshop22/machine60/
manufacture4, no building allowlist or Unlocked changes. Manufacture display does
not implement queues; technology execution restrictions remain separate. Fuel/miner
discovery and processor-specific UI retain original separate predicates.
FactoryFormulaVisibilityTests covers serialized200/all original collections/reload/
locked exclusions. Final258/258 tests, both smokes/three scenarios pass; Inspect/Server
build clean and script audit/index regenerated. Core unchanged. User Hot Reload/
reconnect/open Formulas after ready; actual display still awaits client confirmation.
Detailed restoration marker: audits/FACTORY_FORMULA_VISIBILITY.md.
Report also confirms Origocrust stage progressed to d0d82g.

## Origocrust in bag not credited — 30 November

Fresh report083801/session59b041f1 contains6 item_crystal_shell in Bag, confirmed
by actual101; d0d81i requires5 but remains0. Machine extraction and belt pickup
omitted item-condition evaluation. Both now use the existing item/blueprint
notification evaluator after successful committed operation/reply. Rejections and
receipt retries remain unchanged. Scene-load reevaluation already handles existing
bag contents. Two real-dispatch test cases cover original quest, invalid component,
buffer-not-bag, pickup, reply ordering, inventory/mission persistence and retry.
257/257 tests, both external smokes and three pinned scenarios pass. Inspect/Server
build clean; script audit/index regenerated; diff check clean. Core unchanged.
User Hot Reload/reconnect after ready.
Actual client advancement pending. See audits/FACTORY_PICKUP_QUESTS.md.
Latest report also confirms previous building objective has progressed beyond d0d80l.

## Refining/Shredding placed but objective 0/2 — 30 November

User confirms crafting and visible placement after the CON-Term level fix.
Report010633/session30dc9ff6 has successful nodes14/15 but active d0d80l remains0.
Original c57e5506 AND contains two CheckBuildingStateInArea leaves; old building
evaluator ignored nested conditions. Shared recursive leaf evaluation now preserves
counts/AND/OR and authored scene/area/power filters. Active quest sync reevaluates
persisted nodes on reconnect; no need to dismantle/rebuild. Two new tests include
captured coordinates, duplicate/wrong-scene/outside-area and nested count2/guide.
255/255 tests, both external smokes and three pinned scenarios pass. Server/Inspect
builds have zero warnings/errors; script audit/index regenerated. Core unchanged.
After ready: user Hot Reload/reconnect; actual quest advancement remains unconfirmed.
Evidence: audits/BUILDING_COMPOSITE_OBJECTIVES.md. No live saves/items/quests edited.

## CON-Term placed / blank recipes due to level0 — 30 November

Userconfirmedbeaconplacement+panel. Report005122/e5a75d8/SHA
DC84EC9DF2A6ABF55AF31CD3B586163B4D1D8DAEB25623CC57B78D820A6EB314.
Actual210test01/node13 omittedBuildingLevel->0. Formulaunlocks f/g present; Lua
requiresusableLevel1<=workshop.level, filtersallout, capturedFacCraftList141nil.
Originalbundledfactory_state_3workshoplevel1. Commonprojection fixes login/add/del
to1; no save/node/item/questchanges. Strengthenedexistingplacementtest checks actual
210/login/initialrecipes/lockedrecipe. Coreunchanged; Server/Inspectclean,smokespass;
253/253 tests and three pinned scenarios pass. Script audit/index regenerated.
UserHotReload/reconnect/open sameCON-Term thenverify
Refining/Shredding recipes andtutorial. Details: audits/CON_TERM_RECIPE_LEVEL.md.

## CON-Term missing story beacon / special workshop — 30 November

Report003902/sessionb027f57c/SHA507E8FB8C69A133681FEEE9C2ECC3539023F1840C72E901655B55F330D22A40C.
Repair persisted8; maind0d80g/sp_workshop_1 required, beaconabsent/noexistingnode.
OriginalENline3D255CE8C33B9B6F saysbeaconalreadyBag; noactualrewardproducerfound.
Restoredsingular1beaconstoryprovision atactivestage/map, source-keyedatomicreceipt,
owned/placed/fullbag/diskfail guards; noothergrant/questskip. Type7Special17 builder,
Workshopfullsync+210add/remove, node/cost/regionvalidationpreserved. Fournewtests.
UserclosedAlicia; Core/GUI rebuiltclean. Bothsmokes/3scenariospass; full253/253pass.
User confirmed beacon placement and terminal panel opening; blank recipe panel is
addressed above. Crafting/tutorial confirmation remains pending.
Details: audits/CON_TERM_PROVISION.md. Saves/localization/originalassetsuntouched.

## PAC visible / repair panel blocked by lost previous quest — 30 November

Report002042/session1d45cf6/SHA1D27906169C36CB26E60895C6D00635DB05863FA427C7BE03B50BC7FFBEA1C54.
Physicalhub nowuserconfirmedvisible. Repairbrokenmappingnode8sent, no225/repairdone.
Lua panelUnlock(cf0c57) runs beforeRepair lookup and plays screenshotFionahint.
NativeIsQuestCompleted onlyexplicitquest3 orwholemission3;110omittedpassedcf0c57.
General clienthistory projection now supplies passedvisible/nonoptionalmain stages
beforefirstactive using existingserverpassed predicate; no state/lifecycle/save/key
changes. Three tests/reload/future+hidden exclusions. Bothsmokes/3scenariospass;
226retainedreplaymatches0issues (NOlogin retained). Final249/249tests,Server/Inspect
builds0warnings/errors.
Coreunchanged; userHotReload/reconnect/PACmaininteraction required after ready.
Targetsrestored. Details: audits/AIC_REPAIR_PANEL_GATE.md.

## AIC repair contract — 30 November

Fresh233844/reportSHA44A9A4F03991E9EDC4A9D89A01847A8BFE3F27C1563DD68E2B1DA469BEE16A67,
sessionb14222ee/map1/e1m9q6049a1. Missing225/emptyRepair. NativeRepairSystem stores
BROKEN buildings;209RepairIds removes completed IDs (Perlica sync differs).
Added exact protocol, atomic material+completion save, duplicate/failure guards,
source-derived two repair conditions and reload reconciliation. UserclosedAlicia;
finalsolutionDebug0warnings/errors,246/246tests,bothsmokes/3scenarios pass.
Core/App rebuilt; user reopenGUI/reconnect/currenthubRepair check pending.
Found additional root cause: only virtual Inventory node1 was sent, physical Hubs
filtered out. Original bundled factory_state_3/4 agree hubcell31,-21/face1 inregion102.
Embedded source placement now creates one physical Hub+7components+original actor,
keeps sentinel separate, no doubled supply. Five newtests. No guessed pole instances or missing
processor spawn. Router placement exceptions in
same report are separate/unfixed. No live save edit/key grant/gameplay. Targets
restored. Details: audits/FACTORY_REPAIR.md.

## AIC — обычные станки и прямой конвейер, 30 ноября

Реализован серверный маршрут BAG → входной буфер → рецепт → груз ленты → второй станок. Состояние сохраняется вместе с инвентарём игрока. На отключённом клиенте выбрана пауза. Расчёт длительности, геометрия стыков и изображение груза требуют проверки в Alpha. После изменения Core нужен запуск пересобранной GUI и переподключение. Матрица Alicia/Perlica, контракты, ограничения и ручной сценарий — [FACTORY_PRODUCTION.md](audits/FACTORY_PRODUCTION.md).


## AIC constructions entry before Andre — 30 November

Report225145/sessionaf98316c/hash554065EC237CD8B5D6B09EBF726C113EE4764856F9E99A471B00D99C11C2ED8F.
Main e1m9empty680dde stuck; actualtrackedsidegpl4CheckCostStamina stillincomplete.
Sourcefirstvisibleautoempty/actionless/noheaders/gates/rewards/failure trigger3
wasexcluded solelybecauseentryadmissiononly1/4. Commonstrictadmission includes3,
all otherproofguardsretained. Generated6→8entries(e1m9,map1;e2m5,map6). Realnext
cf0c57ReachDestinatione1m9_1/af609050false tracksAndreNPC40035.234inputreplay
0errors,successorProcessing/Andrevisible/gpl4andtrackingunchanged.
237tests aftercorrecting newfixture02; bothsmokes/3pinnedpass,Server/Inspectclean.
UserHotReload/reconnect/SELECT AIC constructions in journal, thenverifygoal/marker.
Do notforcegpl4costcompletion or countinventoryviewasconfirmed; usercannotverify
EXPview, onlypopup/buttonsconfirmed. No live-save/GM/Core/App/native changes.
Details: audits/AIC_ENTRY.md.


## Rift reward UI confirmed / inventory location — 30 November

User explicitly confirms corrected popup/buttons work, then reports no inventory
grant. Freshreport224059/sessione4cc8711/SHA FD9A76EDD1057BC9F9EC97C06AC9EFD0662324CEE77C9903E8B3E958D71095BF.
InitialSpecialItems cards151/107/0/0→final266/114/7/5; same persistedliveinventory
atinspection.00:40:15 actual260/101Depot4absolute266/114/7/5/261/308,one runreceipt.
Afterreturn00:40:41CsItemBagTidyInBag is physical30slotbag, which correctly has
noEXPcards. OriginalUtils.getItemCount counts valuableTabType4 onlyinDepot;
ValuableDepot SpecialItem tab unlocked/normalItems; Enhance consumes same depot.
No lostgrant established; user should inspect SpecialItem materials/Enhance counts.
Do not regrant or routecardsbacktobag. No runtimechanges/testsneededthischeck.
If actualEnhance/ValuableDepotcount disagrees, investigate that nativeclientview
with exactitem/tab screenshot/report, not assume serverloss. Actual item UI count
confirmation stillpending; popup/buttonconfirmation nowactualuserfact.

## Rift empty reward popup / buttons — 30 November

Fresh report222355/session6eff5ddc/hashB2038A2DDCC673BEAFBD5EA4353AACE666143D3C2EE0DACCA7A42ADEDD043030.
Original263/101/264/308 didgrant4EXPbundles/one receipt, but wrongUIpack. Native
InventorySystem260creates m_latestRewardPackDict,101addsitems,261finalizes;
GetLatestRewardPack REMOVES entry. Now first260/101/261/308, retry260/261virtual4
items/308 NO101/regrant. Expireddeadline refreshonlyonclaim. Native evidence
rift-source/reward-ui. Emptylist skipBtn remainingactive is plausible blocked
button cause fromLua, NOTconfirmedraycast. Correctedvisual/manualbuttoncheck
pending. Laterlog00:24:30actual373/autoreturnmap1; oldreportendpoint earlier.
235tests pass,expanded2rewardtests pass,Server/Inspectclean,bothsmokes/3pinnedpass.
Real229replay0errors/777correct4frames/samecards266/114/7/5. Coreunchanged; noGUI
close; native targetsrestored. UserHotReload/reconnect/nextclaim needed if already
autoexited. No saveedit/regrant. Details: audits/RIFT_REWARD_UI.md.


## Rift fixed reward / progress HUD investigation — 30 November

Fresh report220507/session8bbc3df0/hashFFB8EE3D7B9203B2DD4DCB7FB196805CDCA03BD5C6BDC3360722A114C8FDAFCE.
All15selectedEXP enemies actuallydead; repeated374unhandled. Added finite unique
combatowner all-deaths completion (reconstruction)→305/309true and validated374.
Originalreward4EXPbundles via263sourceDungeon6→101→264→308UpSeq. Durable runkey
plus atomicinventoryreceipt prevents repeat/reconnect/crossfilecrash duplicate;
IOfailure restoresmemory/no success. Resourceperrun/onceRewardperdungeon. Popup
leaveTsnow+60s is explicitreviewpolicy, not recoveredoriginalduration.
235tests/2newrewardcasespass, bothsmokes/3pinnedpass,Server/Inspectclean. Real229
replay0errors,7134packframes,repeat1ACK;one receipt/cards266/114/7/5. NoCorechange,
GUIcloseunneeded. HotReload/reconnect/currentclaim/livepopupcheck pending.
SidebarX/Ymission NOTconfirmed: MissionHUDordinaryquests, DungeonToastoutcome.
Do not fabricatecounter.307startproducer/timer stillopen. gpl4CheckCostStamina
originalGreaterEqual3,target1 absentcatalog; no fakeexpense/questcompletion.
Puzzle/dynamic/unknowncombat/rewarddistribution stillunsupported. Native targets
restored,savesnotedited. Details: audits/RIFT_REWARDS.md.


## Rift Invalid parameter / stale run — 29 November

Fresh report215312/sessiond0d67c6f/hashEB548D32317CB5DA63F5EA3E4260D7D54FB58CDE616CA860631DD3824560D1D6.
Worldmap1 while dungeons.json stillhad dg010run from oldattempt;371rejected
active-run guard, NOT variantguard. ExactGUIrollback notcaptured. Core backup
extra-copy alreadyworked but oldsnapshot absence cleanup omitted dungeons.json;
overwritten slots kept absentknownfiles. Fixed recognized-file cleanup, flush/
reload and freeroam reset. Valid newoverworld entry replaces stale context only
after all requestchecks, no heal/pass/reward; nested/pending/current run guards
retained.233tests/3new,17Riftfilter pass; App/Core/Server/Inspectclean,bothsmokes/
3pinned pass.151input replay0errors, event100301+24;7retries301only; dg010pending
load/newreturn381.5122/107.12866/298.03558. No real88/arrival inoldfailurewindow.
User closedGUI for Corebackup fix; reopen/reconnect/buttoncheck pending. No live
saveedit/assistantgameplay. Details: audits/RIFT_STALE_CONTEXT.md.


## Rift wipe / overlapping variants — 29 November

User confirms actual Rift entry/combat, then all3dead/black screen. Fresh report
213420/session6cde600b/hashA5370EE915736051CDEE23B1B87DEDA2E9B34BC3A7B1F7F4D447BDF95C1E2207.
Original startup emitted88enemies from competing EXP/skill/difficulty/challenge
owners. Source Dungeon.enemyIds+levels and Enemy.enemyTable.templateId exact-set
resolver now admits unique combatowner, gates scripts/streaming/clientcreate/reset.
9exact matches;14noncompeting rows;8ambiguousdg011 entries explicitly reject,
not pretend restored. General source audit: rift-source/variant-audit.json.
Actual final90 now saves Failed and sends309false/leaveTs0 after32, no autoexit/
pass/reward. Original Lua provides failure panel/Leave button. Reconnect25isCalc
and309 restore failure; failed leave/restart recovers only dead run members at
existing50% revival ratio (bounded policy, not originalRift percentage proof).
230tests (9new),13targetedRift cases pass; App/Core/Server/Inspectclean; real237
replay0errors, event10112enemies vs88, death19732+309, Failedtrue/no pass.
Full timers/waves/success/rewards/CheckCostStamina remain unfinished. User closed
GUI for Core again; reopen/reconnect/livefailurepanel/exit check pending.
No assistant gameplay/saveedit. Details: audits/RIFT_DEFEAT_VARIANTS.md.


## Rift transport foundation — 29 November

Fresh report210915/sessioncefcd3d3/SHA D3CF5B6C202D2882C29BAAE050B4FE5AE9527C5F59CEB40ACE85F64AEFC043DB.
Side acceptance/guide now actual331/332 complete, main e1m9 active; button fails
because371 unhandled twice. Added source table-driven entry301→24, true Dungeon11/
Empty12 oneof, native self25→enemy21 ordering, persistent dungeons.json/diagnostic
checkpoint run, login context, restart302 and return303→24 to captured origin.
No pass/reward/CheckCostStamina credit. Challenge start/waves/victory/rewards remain
UNFINISHED.221tests,4new lifecycle cases; bothsmokes/3pinned scenarios pass; App/
Core/Server/Inspectclean. Original180input replay first differs172 (2outputs);174
only301/no statechange;0handlererrors, dg010pending target88 absent fromcapture.
User closed GUI to rebuildCore/App. User reopen/reconnect/To the Rift/loadcheck
pending; do not claim rendered arrival/fullsystem. Native targets restored, DLL
untouched; no live-save/gameplay. Evidence/next boundary: audits/RIFT_LIFECYCLE.md.


## Side-mission acceptance / Rift — 29 November

Fresh report205224 SHA414E9FDF5CD29740CA22151A7F52910D4D2AEF4A3B33D63840B4F2B5DFB3EBD2.
Common source-backed automatic acceptance now reads literal episode conditions:
3 verified rules,17 unknown candidates retained. Rift requires main e1m10 q30
Completed3 (actual area OR, not a dialogue). Scene requirement sync restores
availability on reconnect without changing current objectives or tracking. Real
guide_group_dungeon completion alone finishes Rift; actual side mission state3
then advances PAC40. No historical credit/GM/save mutation.217tests, bothsmokes,
3pinnedscenarios pass; Inspectclean;250input replay unchanged (no reconnect event
in window, NOT proof of fix execution). Native targets restored. User HotReload/
reconnect and Rift journal/marker/dungeon interaction still pending; all sidequest
NPC/gameplay contracts are NOT restored. Details: audits/SIDE_MISSION_ACCEPTANCE.md.


## Вариант Hub Base: починенная карта после полного рестарта — 29 ноября

User reported damaged/tutorial geometry at PAC stage; fresh report203918/session
fdcb3db5... SHA FD8CAE7BA414A56262574ECE0B8DD509CB8C4E514A640344A9A66CCDAA34D258
both initial/final showmap1/e1m8completed3/PAC20+hidden21active. Original config
map01_lv001.sceneStateConditions: damaged when quest9058d4 != Completed3;
otherwise defaultState map01_lv001_config, repaired scene. No separate map ID.

Read-only native _CalculateSceneState268A680 calls MissionSystem.GetQuestState
and applies original comparer. GetQuestState22CA2F0 returns explicit questdata
state when present, otherwise owningmissionCompleted3 ->questCompleted3; no need
to fabricate historical completedquest rows just for this selector. Native
windows/symbols retained docs/audits/scene-variant-source. Config/Index ownership
for9058d4 ->e1m8 verified. Protocol24hasname/id/position, no variantfield.

User performed FULL game restart (without save rollback/HotReload) and replied
"нет новая версия", interpreted/acknowledged as repaired/new version nowloaded.
This supports stale already-loaded client scene across server reconnect/reload;
exact live sceneState memory wasn't read (external readonly RPM unavailable),
so do not claim a captured cached field or an implemented scene-switch fix.
No runtime code/build changes this investigation, no save mutation, no clientDLL
replacement. Native targets backedup/restored; collector left installed.
New-session selection is user-confirmed; in-place damaged->default refresh is
NOT implemented/verified. Do not globally rename map, force repaired allstages,
send invented variant tag or rewrite nativeassets. Gameplay usercontrolled.

## Старый диалог Qin повторяется после возвращения — 29 ноября

User reports repeated old cutscenes on map1, currentPAC20 incomplete. Fresh
report201020/sessionfdcb3db5a2474a00ae3087a66e4bd594 retained,
SHA2480B3705FDC0EF150FCD5D069AB916EB00360F43FC91F3ED7B27807E05329D8.
Latest attached log22:08:16 finishesdlg_e1m2q1 while oldscript20009 has no quest
getter. Original map1/sub_mission_e1m2 graph: OnStart1 ->terminalStartDialog2,
dlg_e1m2q1; emptyOnActive0. Directowner e1m2q#10/5320e001, alreadypassed.
Script10003 mentioned in same log is an unrelated event subscriber, NOT the
producer of this old dialogue. Do not disable allsubscriptions/oldmissions.

Common LevelScriptManager.DialogOwnership derives ownership for pure entire
singleliteralterminaldialogue graphs with optionalemptyOnActive only, one same-map
nonhidden/nonoptional directCheckTalkFinish owner. Catalog is bound by interest;
unstarted/current/completed gate controls activation. SyncScene retires completed
script before packed/native load; derived retiredset prevents clienttrue/false,
cachecommit,force and runtime/reactivation. Existing Disabled save persists;
real first-time currentquest still runs. No new save schema, scene-specific ID
allowlist or quest completion. Mixed/event/branch/repeatable/ambiguous graphs
remain unclassified. Fullasset scancurrentlyONEcandidate20009, not all reported
cutscenes globally solved. Other exact failures need their captured producers.

214tests pass,2newCompletedDialogTriggerTests cover passed/current/future,
client/cache/force/proximity/save-reload and currentPACunchanged. Inspectclean,
both external smokes/3pinned scenarios pass; audit/index regenerated. Core/App/
nativecollector/localization untouched,savesnotedited, no assistantgameplay or
HotReload. PendinguserHotReload/reconnect/revisit sameplace; confirm realclient
stopsoldscene while PACdialogue still works. Return-toHubBase/PACHUD now observed
in user's new screenshot; exact arrival/audio not independentlyconfirmed.

## Возвращение в Hub Base / PAC initialization — 29 ноября

User reached e1m8 "Return to the Hub Base"; second frame is Kyostin reference,
not their live session, showing PAC initialization/Talk to Qin Jiangchi at base.
Fresh session36cf3aee68934a5396eea8411a0d9c53/report193750(hashD8F554941DE6C79E2DD1116F014F8BA9E1B70698715811E45FA2E54362EE4279)
retained before futureHotReload. Currentmap2/b56dc3 objectivee66c3410 incomplete,
hidden da1350 active.238retained inputs contain neither341 nor88; preceding
dlg_e1m8q5 finish21:34:10 is in attached live log, outside replay input window.
Do not claim that replay contains that original departure or original arrival.

Original b56dc3 has no client action ports; only CheckPlayerInMap(map1).
Preceding9058d4 requiresdlg_e1m8q5. Original dialogue contains private-actor
teleports INSIDE map2, not public cross-scene travel. Map1 default scene data
provides playerInit469/107.11/217.83,rotY60; portal456->70764 is a different
edge arrival162/116/396 and is not the reference Hub Base arrival. Exact video
landing coords not established. Explicit travel rule is reviewed reconstruction.

Common TryResumeStoryTravel: configured source/activewaiting/prerequisite/unique
known destination only; starts on actual newwaiting notification or resumes at
end of source SceneLoadFinish. Scene-enter24 starts real transport, map objective
stays incomplete until destination88/25, then normal map evaluation acceptsPAC.
Late old-map88 cannot undo pending transport. Authored scene arrival, no private
actor coords/GM call/new team/heal; current combat state preserved. Existing
5parameter story helper entry retained for compatibility, common body accepts
explicit reviewed spawn separately. No live save edits/gameplay/HotReload.

PAC first10 is original autoempty/noactions but nextHiddenNum1. Explicit route
keeps original main10,20,30,40 and hidden21 actual submit condition alongside20.
Entry generator/runtime admits only exact reviewed hidden set matching original
count, retains all other no-header/action/reward/failure/requirement guards.
Now6verified setup entries. Qin NPC80040/type256 appears with real objective
a88e8b61 incomplete; hidden submit5523da52 remains incomplete. Dialogue, items,
side mission and guide requirements are not credited or skipped.

Final212tests pass; Server/Inspect build0warnings/errors, both external smokes
and3pinned scenarios pass. Audit/index/inventory regenerated and JSON/MD hashes
normalized/verified. Tests cover actual dialogue ->24 ->destination88 ->PAC/Qin/NPC,
hidden submit untouched, pending-source reconnect, repeat/old88/scene guards,
authored spawn and roster/liveHP preservation. Initial tests caught helper HP
reinitialization (fixed for reviewed travel); marker assertion corrected from
interactive to actual NPC80040, not a visibility-policy relaxation. Existing TCP
test reflection signature retained. Actual client transfer still pending user
HotReload+reconnect; no rollback/repeated dialogue should be needed for b56dc3.

## Новая цепочка e1m7 и скрытые ветки — 29 ноября

User superseded exact-only constraint for this mission: q2 never appears in the
alpha video according to them; explicitly restore that five-kill content logically.
They confirm survivors -> parts chest -> Valley Pass after boss, then e1m8, and
ask to preserve hidden content. No historical kills/save repair authorized.

Reviewed catalog-hash-bound mission-routes.json + common MissionRouteDefinition/
MissionManager.Routes now use main q0,q1,q2,q3,q4,q5,q6,q7,q8,q10,q11. Original
dictionary/conditions/actions retained; other missions keep legacy sequence.
All14 definitions accounted: q#70ce10 actionless dialogue/area observer starts
afterq0 (server Processing only, actual completion sent; no competing blank HUD),
q2_1 original1027.is_enabled starts afterq1, then real condition starts q2_2
native1secondwait/radio. Linkage explicitly RECONSTRUCTED; no original-timing or
audio-confirmation claim. Branch completions persist state3, never imply main
progress; main terminal waits actualdlg_e1m7q9, cleans branches and accepts e1m8.

Original e1m8 empty first entry trigger1 was also blocking the next signal goal.
General source-entry scan now admits1/4 with exact trigger plus existing strict
all-port/no-header/no-objective/no-reward/no-failure/no-requirement/no-hidden-group
guards;5verified entries (old3 +e1m8+factorymap1). Arbitrary empty/wait/dialog still
not skipped. New tests reach signal objective59087d30 incomplete/marker40041.

Final209tests passed after ownership/visibility guard changes, Inspect build
0warnings/errors, both external smokes/3pinned scenarios pass. Original229-input
boss report175455/hash63C3408C... retained unchanged: first behavioral delta1814
on actual341,131first, q7 -> q8 incomplete/marker30031visible,0handlererrors.
Desired-state reviewed-boss-route.scenario.json in TEMP/AliciaE1m7ReviewedRouteReplay
pins original ZIP/hash and passes. Exact old replay intentionally differs, not
rebased. Main-to-e1m8 end-to-end route is tested with ordinary condition events,
not claimed captured full real-game playthrough. Audit/index regenerated,
script auditLF/hash normalized, inventory labels runtime reconstruction separately.
Full rationale KILL_OBJECTIVE_LATE_ACTIVATION; actual client sequence/audio pending.

No live save edits/HotReload/gameplay/Core/App/clientDLL changes. Latest read log
still session closed20:40:26; save remains lateq2. User must roll back themselves
before mission acceptance for all reconstructed branches; build doesn't migrate
already completed boss/kills or create a missed dialogue. Actualclientcheckpending.

## Уточнение по видео / восстановление очередности — 29 ноября

User supplied a frame from Kyostin's alpha walkthrough, explicitly NOT their live
game: completed e1m7 is followed by e1m8, "The other end of the passage", objective
"Find the source of the UWST signal" (des_e1m8_001). Catalog NextMissions already
matches this transition. Do not treat the frame as current save/progress or proof
that q11 is terminal. Evidence/hash/remaining exact questions are retained in
audits/mission-sequence/e1m7-observations.json. User asked to use local alpha data,
not internet research, and offered further walkthrough frames when needed.

Local bundle ddde0e4d2d was checked at object level: AssetBundle, MonoScript,
MissionRuntimeAsset MonoBehaviour only; no second embedded editor graph found.
Original q11 action chain is StartDialogAction(dlg_e1m7q9) then PlayRadio
(radio_e1m7q11), not an explicit next-quest instruction. Hidden q2_2 starts
WaitForSeconds then PlayRadio(radio_e1m7q2). These are client actions, not proof
of successor edges. Main order and hidden/auxiliary activation remain unresolved.
Text-matched q8 is "Look for survivors", q10 "Retrieve the PAC backup parts",
q11 "Go to the Valley Pass"; q2 five-enemy objective is currently accepted late.

Latest read-only session evidence: logs end Session closed & saved at20:40:26;
missions.json still tracks e1m7/q2. No rollback observed, no assistant save edit,
no Hot Reload or gameplay. No runtime ordering fix/build produced this turn.
Pending text question asks user to verify q1->q2 and the event immediately before
the e1m8 mission announcement in the original video. Need also verify q7/q8/q10
order. Do not substitute numeric/index sorting or historical death credit.

## User выбрал точный порядок, НЕ учёт прошлых смертей — 29 ноября

User rejectedgeneralhistoricalkillcredit;«яоткачусейв»самостоятельно,requestedexactorder/listallmissions. No live-save/GM/reconstructioncredit applied. Currenttask originalorder NOT achieved. NewAudit-MissionSequence read-onlyinventory all28originalepisodeassets/164catalogmissions/139originalmissions/1143questplacements,56orderdisagreements; filesdocs/audits/mission-sequence. OriginalIndex(bebd069a28)keyorderq0q1q2q3...q8q10q11 differsmissiondictq0q1q3...q11q2q8. Indexonlymapsmembership,notexplicittransitions;cannotdeclaresecondorderexact. OriginalQuestInfoallfields no predecessor/successor; nativeSucceedQuest22D0F90deactivatesconditions,doesnotchoose nextquest. Runtimeprefab b82422fb41 onlyemptyblackboard/system,notservertransitiongraph. Do not guess numeric sort or claim original graph recovered. SourcesepisodeJSON/tails+indexretained;collectorrequestrestored. Newinventorytools/docs only thisturn,prior205testthresholdbuildretained(notclaimedfullfix). Need originalservertransitionevidence or explicitreconstructionpolicy (usercurrentlyrequires exact),not another skip.

## e1m7_q2 после сундука: лимит исправлен, порядок НЕ исправлен — 29 ноября

Fresh4a5371.../report181242/hash7BD54DEA.../live20:13q2f62f118a0/5. OriginalObjective muteTracktrue/noTracking: отсутствие маркера authored. CatalogIsUseCurrentScope MISNAMEDmuteTrack,неhistoricalkills. Originalcondition1033requires5of8/map2/>=3;oldcatalogcount0/scenempty/runtime8. GeneralRestore-KillConditions+embeddedhashboundoverlay restores13knownconditions/24unknown; runtimecounthelpersfixed.205tests/2new,bothsmokes/3pinnedpass,Inspectclean,audit/indexupdated.

DEEPERBLOCK: dictorderq0,q1,q3..q11,hidden,q2,q8;ownerfixexposedearlycombatactivatedlate.3targets959/960/965alreadydead,482/964alive,961/962/963absentplacements.0/5cannotrecoverjustkilling2. No historicalcredit/respawn/GMskip/questIDsorting/saveedit. Sourceoriginaldependencyunknown,priorfullchainverificationgapacknowledgedtouser. Scope/typed/nativeevidence KILL_OBJECTIVE_LATE_ACTIVATION.md. Serverbuiltbutnotrequestedreloadascompletefix;currentquestnotfixed. Core/App/DLLunchanged,targetrestored;allpriorworkretained. Userresponded«обновленнымиправиламивскрылистарыебагисоскипами»;assistantconfirmedqualified+acknowledgedundercheckedintegration. Continueoriginalsequencinginvestigationorconcretereconstructionpolicyreview,preservestorygates.

## После босса: q7 потерял связь с завершением диалога — 29 ноября

Fresh0a708c... map2/q7empty; boss975kill19:54:20 засчитан,actualdlg_e1m7q7finish19:54:31 не завершилq7. Originalddde0e4d2d→OnStart17terminalStartDialogAction,notq0/killfailure. Generalgenerateddialogcompletionevidence scans139sources(singleportliteralterminalonly),oneverifiednewmapping; cataloghash/owner/scene/stage guards. Sharedcompletionandrequiredactors,131first preserved. Unknownchains/waitsnotpassed.

203tests/2new,bothsmokes/3pinnedscenarios pass,Server/Inspectclean,audit/indexupdated. Report175455/hash63C3408C... retained;229inputreplay1814→q10/1056visible/5752813aincomplete/0errors; localboss-dialog.scenario pinsoriginalhash/131first/desire. BOSS_DIALOG_COMPLETION.md has original layout/generator/limits. Core/App/DLL/collector/save/gameplay/GM unchanged. Serverbuilt; pendinguserHotReload/reconnect→originalq7dialogneedsactualfinishagain. Oldlive event alreadypassed,doNOTclaimreplayhealslive or GMcomplete; ifclientdoesnotrerundialogfreshreport/boundedrecoveryneeded.

## Общие владельцы квестов и пустые вводные этапы — 29 ноября

User прошёлбатареи, live19:25 ужеe1m7_q0empty, screenshotстарый. Fresh86a0cb.../report172448/hash27AA0A9B... preserved. Two commoncauses: `_q#` ownerparsing droppedq0/q1 etc(168/1143placements), manualentryallowlistonlye1m6. Catalogownershipnowsharedallruntimepaths+debug,20aliasIDs disambiguatedbyacceptedactive mission/unknowniftwoactive. No questIDprefix guessing.

Recovered139originalmissions/25unknown; retainedsources+allentryaudit. Generatedembeddedentryevidence strictnoactions/allports/noheaders/noobjectives/nohidden/startrequirements/rewards/failure,nonterminal+cataloghash guards;3safeentries e1m6/e1m7/map2+e2m3/map5. Runtimeordinaryprogression onlyafterquestnotification,actualgoal/dialoggatespreserved. Scope/tool/limits MISSION_ENTRY_OWNERSHIP.md; e1m7hiddenlink/order originalstillpartial,notbypassed.

201tests/6newownershipcases,Server/Inspectclean,bothsmokes/3pinnedscenarios passed.242inputreplay663q0→q1,30026visible/565f5abdincomplete/0errors/inventoryunchanged; localmission-entry-global.scenario pinsoriginalhash/desire. Audit/indexregenerated. Serverbuilt,noCore/App/DLL/collector/save/gameplay/GM/HotReload changes. PendinguserHotReload/reconnect/markercheck; originalreportretained. Allpreviousworkuncommittedpreserved.

## Батарейки / Unlock — 29 ноября

User progressed past reading, now e1be4f/1025.is_locked=false. Freshsessione0bdf... has2commonbatteries in MissionItems, sourcechest1026/reward2; no grant.84/Unlock onlyACK56 was missinghandler. Original5ba2648605 template: item_id/count(defaultcommonbattery1), locked→PlayerHasItem→Unlock; unlocked→toggleis_on→ElectricNode. CommonItemLocks nowvalidate/debit/save101+28false/56→normalquest; repeatedACKonly; no autoelectric/door. SharedConsumeAcrossBagAndDepots corrected split-depot payment to match validation.

195tests,5new (2positive red→green),bothsmokes/3pinnedscenarios pass,Inspectclean,audit/indexupdated. Report171007/hash9317CCF7... retained;235inputreplay0errors/event229debits2→1 exactlyonce,1025unlocked/369locked,next25f7d8doorobjectiveincomplete. Localitem-lock.scenario pinsoriginalhash/desiredstates. Source/evidence/limits ITEM_LOCK_INTERACTIONS.md. Serverbuilt,Core/App/clientDLL/collectorunchanged,no live-save/GM/gameplay/HotReload byassistant. PendinguserHotReload/reconnect/Use; afterinstallanotherUse toggles switch. Existing user report is preupdate; later19:10:40requests outside its window.

## Записка e1m6: пропущен default_empty — 29 ноября,19:06

Fresh session21e03e..., map2/dd7dhj needs20030.is_collected; original narrative template max_count1/readingpop. Real84/default_empty was onlyACK56, no property. Recovered2c661526d5 original source:localcount→IntCountCompare→default_empty(emptykey) vs default_key(reward), is_collected important savedkey. Common GameServer.Narrative now finite/free completion→save+28false→56UpSeq→ordinaryproperty/quest evaluation; no IDexceptions/secondcounter/rewards/GMskip. Guardsalive/streamed/collectable/idempotence; unlimited/keyed cases not treated as free.

190tests pass,2positive regressionsred→green/9newtotal,bothsmokes/3pinnedscenarios passed,Inspect0warnings/errors,audit/index regenerated. User report165943/hash0A448A91... retained,248inputreplay event369nowcollects,0errors,next3578f0 Processing/destinationc0bb71a9 incomplete. Localnarrative.scenario pinsoriginalhash/desiredstate. Evidence/limits/source NARRATIVE_INTERACTIONS.md. Core/App/collector unchanged,savesuntouched. PendinguserHotReload+reconnect+normalCheckagain; no retroactivecompletedread repair. Progress beyond previousbarrier observed,newquest; not a separate explicit physical-barrier confirmation.

## Барьер1095: согласованная общая реконструкция — 29 ноября

Fresh map2/session de9eef..., dd7bec Processing/e1m6_13 incomplete. Ordinary1095 enabled/streamed; separate network80004 already cleared18:31:55 afterdd7beb. Original source has no1095 lifetime/Show/Hide rule. Full asset/template/native facts BARRIER_OWNERSHIP.md, retained source barrier-ownership-source. All-map ownership tool:22scene keys/4162entities, only1095/map2+70458/map1 enabled visible advanced-wall candidates without exported owner/reference. Missing owner alone is not proof of bug.

User explicitly approved this separate orphan-wall policy after reviewing both candidates/limits. ReconstructedBarriers runs after merged-level load: only network-lock scenes, no script/reference/typed-list owner, no quest/mission property owner, enabled/default-visible advanced walls. External/malformed graph unknown retains walls. Derived streaming exclusion, no IDallowlist/proximitypairing, no defaultHide/property/save mutation. ExplicitShow/create92/Reset overrides; Hide/death win. Stationary stale-eligibility sweep removes old checkpoint actor22.

181tests,Server/Inspect/tests0warnings/errors,bothsmokes/3pinnedscenarios passed. Freshreport164451/hash559F9FE5... retained.229inputreplay removes1095 event2721,0errors,allotherVisible unchanged,currentquest/objective/trueproperty/dead/hiddensets unchanged. Local barrier-ownership.scenario.json pins originalhash/desiredassertions and passes. Core/App/collectorDLL untouched; targets restored; no live-save/gameplay/HotReload/GM action. Server built, actualphysicalclientcheck pending userHotReload+reconnect. Prior work preserved uncommitted; do not claim original rule recovered.

## Разрешённая общая реконструкция населения — 29 ноября,18:26

User явно разрешил реконструкциюпомиссии,затемпотребовалнаВСЕХкартах. ReconstructedPopulation commondata-drivenresolver:originaldialoghideActors+privateActors→missiondialogdependencies→uniqueunownedsceneentity/template/type. Покаmissionactive,derivedeligibility;notpersistentShow. Originalscriptowner/publicdialogdemandexcluded,explicitHide/deathhigherpriority. IntermediatepolicybrokeSothordering;exclusionsrestoredunchangedtest. Current16candidates4maps,algorithmallmaps/3kinds;notclaimallunknownownershipsolved.

Katia20008 nowactualreplay21event7/Visible,authoredcoords,currentdd7bea+incomplete4boxobjectiveunchanged/0errors. Old118inputZIP161433/hash234849...retained;localpopulation.scenario.jsondesiredpostconditionspasses,intentionalnonexact. Newuserexport162333/hashA6B753...saved18:23:33beforefutureHotReload. Fullpolicy/provenance/limits RECONSTRUCTED_POPULATION.md. Server/Inspectonly,Core/App/collectorretained,savesuntouched;actualuserclientcheckpendingHotReload/reconnect. Allpriorworkpreserved.

## Общий lifecycle объектов — 29 ноября,18:02

Sharedfixes for NPC/enemy/interactive,notKatiaexception.92раньшеspawnedтолькоenemies,остальнымfakeallocatedID;теперьknownauthoredtypes+wholebatchvalidation+31/21/stableID. NativeHide→93доказан, NPC/enemy93теперьreversiblehide32reason0 безdeath/kill;interactive93preservedrealdestructionbecausewirehasnoreason. Reset111/50exactCorecontracts+handler+ResetEntity/Listactions,normalShowcannotrevivedead. Native50handlesfoundenemy/itemonly;absent/NPCget21.

Travelstate optionalInactiveSceneEntityStates,dead/revealspermap;sharedeligibilityandlookuprejectforeignunknown. Common21senderappliessavedNPCtransform23AFTERspawn,includinglogin/AOI/reveal/reset. GeneralentityVisibilityDecisionsbounded256. OriginalKatiaworldruleSTILLunknown/noShowproducer,notclaimedfixed. Fullnative/source/limits/testdetails docs/audits/SHARED_ENTITY_LIFECYCLE.md.

173tests,13newEntityLifecycleProtocolcases,fullsolution/Inspect0warnings/errors,bothsmokes/3scenariospassed. Audits/indexregenerated. UserclosedAliciaforCore,ApprebuiltGUIabsent;game/HotReloaduserowned,noclientDLLreplace/savemutation/GM. LatestZIP17:20:59/0daf...stilllast;nonewerexportfounddespiteclosereply,laterlogsseparate. HEAD349f44e,currentdirtyworkpreserved,notcommitted. NextuserreopenAlicia/reconnect/testnormalflow/export;nativecollectorkept/targetsrestored.

## Анализ NPC по графам и пакетам — 29 ноября,17:37

User уточнил: нужен анализкогдаскриптпоказывает/скрываетNPC идоходитлидоклиента. Добавлен Inspect npc-audit scene|all --recordingZIP --outputDIR:exactheaders/branches/conditions/getters,source/enginehashes,clientboundaries,unknowns,recordedtracevswire21/22/32/finaleligibility. Generated npc-visibility/all +map01_lv002;описание NPC_SCRIPT_ANALYSIS.md.

154NPC,106defaultHidden,19withexplicitvisibility,8withShow,101hiddenwithoutliteralexportedShow НЕ101provenbugs;otherproducerspossible.7unknowntargets,19duplicateactionIDfindings;nooverwrittenShow/Hide. Katia20008нетShow/Hideвloadedgraphs/publicdemand,privatecutscenehideActorsseparate. Actualnewsession53271/report152059,84inputs,0NPCwire;notdead/notexplicitlyhidden/notrevealed. Userconfirmsвиднавcutscene,нетвмире. ИсходноеусловиежизниpublicNPCещёненайдено,необъявлятьfixed/невыдумыватьpermanentShow.

Newbounded256 npcVisibilityDecisions indebugreport,exactperIDorigin+dedup/dead/prepared/noLeave;resolvedvisibility-requesttrace. Никакихновыхspawnpolicy/packetflowизменений,Core/App/clientDLLunchanged.160tests,обаsmokes,3scenariospassed,Inspectclean. BeforefutureuserHotReload report152059alreadyretained. Journalпоявитсятолькопослеuserreload;previousexportsнеимеютэтойистории. Allpriorworkuncommittedpreserved.

## Общий цикл сущностей и область e1m6 — 29 ноября,17:16

Fresh session62743/report150242/c66d2733...: marker20004 areae1m6_1,6.27m,неNPC. User подошёл к marker и подтвердил запуск сцены;17:15 activequestdd7bea. dlg_e1m6q1 privateActors создаютсяклиентом,publicactors=[]/hideActorsKatia;неподменятьэто permanentNPC. Полные исходные факты/границы/ZIP hashes docs/audits/ENTITY_VISIBILITY_LIFECYCLE.md. Postscene report151035 тойжесессии сохранён до обновления.

Независимые общие дефекты исправлены:15literalShowList ранее молчапропускались,9HideList не поддерживались;sharedresolver поддерживаетlocalconstant/input/self_bb,unknown/callback/crossscene диагностирует. Show больше не подавляетсяlifetimeSpawnedIDs;последний Show/Hide побеждаетвoutput/merge. Explicit hideпереживаетAOI/load/travel черезoptionalHiddenEntitiesByScene отдельноотdeath;outofAOIhide сохраняетсябезLeave. Startup/required-scriptHide применяетсядостриминга. DebugvisibilityReason объясняетсервернуюпричину,неclaimclientrendering.

157tests,обаsmokes,3pinnedscenariospassed,Server/Inspect clean.9newregressions,6targetedfaultinjectionfailures;невыдаватьзаcleanoldcheckoutrun. Core/App/clientDLL неизменны,collector/priorwork сохранены. НикакихGM/live-save edits/gameplay/HotReload отассистента. Общие изменения pending userHotReload/reconnect;случайсобластьюужеработалдофиксов. Полный оригинальныйNPC-lifetime/visibilitycallbacks/unknownownership всёещёpartial.

## Rest у костра/вышки: исправлен пропущенный lifecycle — 29 ноября,16:55

Fresh report144417/66daffd9...,SHA2175BE8E... сохранён до обновления. Session57465/map2/camp58: CsSceneRest86/UpSeq364 приходит, server ставит maxHP/alive и сохраняет, но отправляет только87. Native Handle_CharSyncStats287BDE0 меняет CharInfo, не живого актора. Captured Proto.SELF_INFO_REASON_TYPE: Rest2; SelfSceneInfo→SquadManager→ResetCharacterState для reasons1/2 применяет HP. Подробности/полный hash/native: docs/audits/REST_LIFECYCLE.md.

SharedRest теперь87 всехowned,затем25/reason2 с active squad/currentposition/deadIDs/camp/unlocks/Empty/RevivalMode/UpSeq. SP и положение сохраняются, checkpoint/deathrevival не вызывается. 2regressions на map1/map2 red→green;148tests,обаsmokes,3scenarios passed. Core/App/clientDLL неизменны,collector оставлен,live saves вручную не трогали. Actual user HotReload/reconnect/Rest heal+revive pending. All previous dirty work preserved.

## ПОДТВЕРЖДЁН фикс мобов: MainMesh внешней фабрики — 29 ноября,16:36

User«всё работает фиксируй пожалуйста»послеHotReload/reconnect. Причина: externalBuildableRange ошибочно отправляли как MainMesh protectedmainbase. NativeFSMCommonEnemy status8=IsInFactoryRegion (3=TooFarFromBorn) запускаетforceReturn/heal/summonFX;25282C0→2377B20→23BBCC0 проверяетmainrectangles. Тотжеactor560/UID3649/объект держался,HP1786→1766→1786,бой1→0. НЕреспаун,AI существует. Before/fixedsnapshots,originalFSM/nativebin сохранены;полнаяцепь docs/audits/FACTORY_COMBAT_BOUNDARY.md.

SharedFactoryRegions:MainMesh толькоauthored.IsMainRegion. Externalterrain/scene/world/nodes/connections/scanlevels сохранены,homecompatbase тоже. FactoryCombatBoundaryTests red→green;oldallMainMesh assertionConstructionRegionTests содержалаошибку,исправленаhomevsnonmain.146tests,обаexternalsmokes,3pinnedscenariospassed,Server/Inspect0warnings/errors,audit/indexupdated. NoGMkill/AIpatch/HPoverride/directsaveedit,Core/Appunchanged.

BeforeHotReloaduserreport143512/6ba73827...16:35:12saved. Afterconnection64206/map2,560UID130949/HP1206.7323 неоткатывается1786,inFight1 держится4snapshots. Userconfirmed. Все прежние изменениясохраненыНЕзакоммичены,collector794EDC...+rollback108578...retained. Movementecho НЕбылрешениемэтогосимптома;неповторятьэтугипотезукакитог.

## Мобы: map1 работает, echo не устранил symptom; новый collector — 29 ноября,16:18

User подтвердил провал echoфикса и черезGMtp проверилmap1:бой/смерть работают. Freshsession64752/report141339/326c2c4c...16:13:39 содержитkill70754;последующийlog16:13:40kill70752 УЖЕ ПОСЛЕ export. Обаeny_0021_agmelee как failingmap2actor278,ноlevel1vs11/patrol/scene отличаются. Не объявлять “всеagmeleeсломаны”/“нетбоевойлогикинаследующихкартах” доказанным. Echoоставлен как contractfix,причинаисходногосбояоткрыта.

Prepared+installed read-only @enemy-state|TAlpha|summary (max4096dictentries/64enemies/128components):IDs+instanceUID,HP/inFight/AI,level/group,born/currentpositions. Rustreleasebuildpassed;старыйinstalled7A2625...,новый794EDC7767470C3E6E705B05EC6E176CA6081E6E9677A0A79D2DC3DF5A10FBB5;normalrollback108578...unchanged/readbackverified. Gameprocessужеотсутствовал(sessionclosed16:17:58),guardedInstallразрешён. targetsсохранёнenemy-targets-before-20261129.tsv вbaselineслоте,newtargetsскопирован. GameplaypatchновыйНЕделали,savesнеправили,игруне запускали.

Пользователь получил просьбу запуститьобычно/войти/ответить«зашёл». Ждёмдляпервоговалидногоснимка:startupможетпредшествоватьGameInstance;менятьcommentпослевхода. Snapshotimplementationещёнепровереннаживыхentities;zero/unavailableнеравноnone. Снятьgoodmap,потомuseroperatedmap2,badfight,repeatedsameinstanceHP/AItransition. README/AGENTS/MONSTER_MOVEMENT.mdupdated;workuncommittedpreserved.

## Мобы стоят/сбрасывают бой: неверный movement echo — 29 ноября,16:10

Прокачка подтверждена пользователем. Новый symptommap2: мобы стоят/не атакуют,damage numbers есть,как будто пересоздаются/выходят из боя. Fresh report140323/51912a3a...,251commands. Spawn на каждый удар НЕ доказан: есть обычный AOI leave16:02:31→reentry16:03:01–03,kill87 нет. В82 найдены enemy motion278/570; сервер echo5 ошибочно ServerNotify=true. Native22A5780 применяет позицию/rotation к root,приfalse сразуreturn. ОбщийACK исправлен наfalse,коррелированныйresponse/MoveInfo сохранены. AuthoredNPC moves остаютсяtrue. Это доказанный networkdefect,но причинность health/fightreset требует actualusercheck; не объявлять AI/HP полностью реализованными.

MovementAuthorityTests красныйoldflag→зелёный;145server tests,оба externalsmokes,3scenarios passed. Replay159movement/251inputs меняет толькоflag,0state differences/handler errors. Treefixture originalZIP/hash сохранён,oldexactflag intentionallydisabled,прочие assertionsоставлены. Core/App/clientcollector не менялись. MONSTER_MOVEMENT.md+nativeexcerpt+AGENTS содержатграницы.

Во время работы пользователь переподключился55577; новый report140958/be7cf05a...16:09:58сохранён перед будущимHotReload. NextuserHotReload+reconnect,testдвижение/атаки/HP/death того же моба. Postfixclientoutcomepending,loadedDLL не выводить из одного reconnect. Saves/gameplay/GMkills ассистент не трогал,вся работа сохранена.

## Прокачка персонажей / невидимые кассеты — 29 ноября,15:40+

Пользователь переключился с сюжета на Enhance. Fresh session62611:100 item_expcard_1 в bag1/11, SpecialItems пуст. Lua Utils.getItemCount для nonFactory valuables читает только depot; tablevaluableTabType4. Старый GrantToBagOrDepot ошибочно отправлял SpecialItems в bag по maxBackpackStackCount. Попытка factory stash65 реально отвергнута(notAll107), UI вводит в заблуждение “storage maxed”. Не просить удалять предметы/повторять перенос.

Исправлены shared grants и login-only ReconcileValuableBagItems: сохраняет общее количество, переносит известные SpecialItem stacks перед начальным sync, не трогает unknown/factory/gear/mission, повторно не начисляет. Generic checkpoint LoadFromSave не меняли. Handler41 теперь prevalidates весь запрос/duplicate counts/stage allowlist/overflow/gold перед списанием; stats/levelEXP/materials/wallet/save/RPC. CharacterConst.BreakData загружает original availableExpItems. Core/App неизменны. Breakthrough/skills/combatEXP не объявлены исправленными.

144 текущих server tests passed (локализационные ранее вынесены в Alicia.RuTrans),2 новых CharacterLevelUpTests. Оба externalsmokes и3 pinned scenarios passed. Scene-travel original ZIP/hash сохранён; неверные BagAtLeast50/52/42 заменены точными SpecialItems pointers с теми же counts. Server/Inspect0warnings/errors,audit/index regenerated. docs/audits/CHARACTER_PROGRESSION.md и AGENTS содержат доказательство/границы. Старые unrelated localization whitespace предупреждения полного diffcheck не стирали.

Пользователь экспортировал episode-20261129-134032-455-e90b45b42f9a497da58d66164410e2df.zip15:40:32 перед будущим Hot Reload. Дальше пользователь Hot Reload+reconnect: login исправляет размещение уже имеющихся кассет. Затем Enhance,1кассета,Upgrade: ожидаетсяLv1→4/EXP0,-1card,gold0 на исходнойstage0. Реальная UI-проверка пока pending. Ассистент saves напрямую/gameplay/HotReload не трогал, collector оставлен, все изменения сохранены.
## Студия локализации вынесена в Alicia.RuTrans — 29 ноября

По запросу пользователя студия вынесена в sibling Alicia.RuTrans: standalone
Avalonia UI, Alicia.Localization, Alicia.TextCatalog CLI, 19 файлов тестов,
reference/clipboard/ASS/TXT pipeline, EN/CN таблицы, missions catalog, native/Patch
source snapshot. Server solution больше не содержит библиотеку/CLI/editor,
не загружает переводческую базу; остался только независимый ru/en selector
GameLanguagePreferences. Его три теста сохранены в серверном suite.

Активная база: Alicia.RuTrans/localization-workspace. Все 5672 файла общей
длиной4530137304 байта скопированы и сверены SHA256. Manifest:
Alicia.RuTrans/docs/workspace-migration-sha256.json. Изменён только путь
settings.TranslatedDirectory. Проверка:17140/17140 ready, pending0/stale0,
18725 numbers,66 cards,992 terms. Старая база заморожена как
Alicia/localization-workspace.extracted-20261129-151559, не редактировать её.

Старые сборочные каталоги студии сохранены как *.retired-build после
автоматического отказа на удаление. Их не использовать для запуска/импорта.
Исходники из сервера удалены только после копирования в самостоятельный проект.
Все прочие незакоммиченные серверные изменения и gameplay-сохранения сохранены.

Сборки обеих solutions без warnings/errors;126studio +142server tests pass.
Deps проверены: server не ссылается на Localization, studio не ссылается на
Core/Server. Запуск обеих GUI проверен без визуальной автоматизации: процессы
живы после старта. Переводческий runtime audit:16879IDs/8905pairs, skipped
formatting56; это только аудит, игровой словарь НЕ переустанавливался.
Игровой ext.dll, alicia_ru.json и Mode=ru оставлены прежними, diagnostics
не снимали, игру не запускали. START_RUTRANS.bat в корне запускает отдельную
студию. Remote Git/backup для переводческих данных не создавался.


## E1m6 без маркера: пустой старт680ddd — 29 ноября,13:14

Пользователь подтвердил завершение e1m5, новая missione1m6 безцелевая. Fresh session49316/report110813/1d153a74...,219commands: active q#680ddd empty, exact replay до правки. Original bundlea806459b52.ab доказывает первый видимый autoSucceed/trigger4 entry без objective/requirements/reward/hidden children/clientActionMap на любом порту. Следующий5b7f97 имеет настоящий markerinteractive20004/e1m6_1 и pending dlg_e1m6q1. Существующий AreaStarts распознавал bootstrap только по имениdefault; hex entry не принимал реальную следующую цель.

Общий ReconcilePresentationStages расширен на source-verified actionless setup entry с first-visible и прочими runtime guards. В новом классе пока подтверждён толькоe1m6/680ddd; остальные пустые quests НЕ пропускаются автоматически. Переход принимает реальную цель до входа в её область, сохраняя original client area/dialog gate; emits20004 через existing readiness. No invented marker/coords/GM/forceddialog. Readonlytool теперь отличает доказанное отсутствие clientActionMap от пустого результата; оригинальные JSON/tail и hashes сохранены. E1M6_ENTRY.md, AGENTS обновлены.

MissionEntryTests красный→зелёный;263tests, оба externalsmokes,3 pinned и3 local real-report сценария прошли. Freshscenario assert5b7f97 Processing,dialog incomplete,Visible20004/type32. Предыдущий presentation ZIP/hash не менялся; теперь expected реальный5b7f97 вместо сломанного setup680ddd. Jumpcore endpoint q12incomplete сохранён. Build Server/Inspect0warnings/errors; Core/App не менялись. Currentlive position13:13 совпала с export13:08, новых gameplay inputs нет. Следующий шаг — пользователь Hot Reload/reconnect и подтверждение HUD marker. Collector оставлен, saves напрямую не менялись, вся работа незакоммичена.

## Пустой q#11-1 после разлома — 29 ноября,13:03

Пользователь подтвердил продвижение после прежнего фикса, но нет следующей цели. Fresh report105237/63c9d8a6...,234 retained commands, live session51703: q#11-1 Processing. Original clientActionMap55→56→-1 = музыка+radio_e1m5q11_3, оба native Execute неблокирующие. TriggerReason3 — flags NormalStatusChange1|Login2, НЕ ожидание callback. Раньше сервер оставлял пустой нетерминальный этап бессрочно. Добавлен общий ReconcilePresentationStages после normal start/login и при движении; explicit source-backed registry пока ТОЛЬКО q#11-1/map2, unknown/dialog/hidden/area/actual-objective gates не обходятся. Точные original-server timings неизвестны; это ограниченная restoration policy, не общий scheduler. Подробности PRESENTATION.md; исходные typed JSON/tail, tool output/native excerpts сохранены в audits, повторяемый readonly tool Inspect-MissionStartActions.cjs.

262 tests, оба externalsmokes,3 pinned synthetic scenarios и оба local real-report сценария прошли. Старый jumpcore ZIP/hash сохранён: теперь ожидается q#12 incomplete. Новый report сам проходит дальше: event152 открывает q#12 incomplete, event225 actual movement входит в цель и принимает e1m6_q#680ddd. Поэтому финальное ожидание q#12 для НОВОГО отчёта было неверным; исправлено по реальным ordered inputs, ZIP не перезаписывался. Новое UI продолжение ещё не подтверждено.

Баг-репорт12:52:37 сохранён перед будущим Hot Reload. Core/App не менялись; Server/Inspect собраны. Следующий шаг — пользователь Hot Reload и переподключается. Gameplay/saves/GM/loader ассистент не трогал. Все прежние изменения сохранены незакоммиченными.

## Разлом q#10-2: дочернее условие и уничтоженный объект — 29 ноября,12:49

Пользователь прошёл до jumpcore; это уже новый этап после ящика/лекарства. Fresh session53720 и ZIP episode-20261129-103733-721-6c49df1d543e40148798bb2db9778c91.zip:240 команд, exact replay до правки. Реальный315/UpSeq73 сообщил child02c38898=1, но сервер создавал лишнюю standalone objective, оставляя OR rootd1f4af52=0. Исправлены общий ApplyObjectiveOps: child→root, вложенные AND/OR, сохранение leafvalues, неизвестные/неактивные IDs, накопление серверных событий без обнуления предыдущих. Legacy orphan folds только при реальном update. Координаты/триггеры не менялись.

Replay выявил второй blocker: interactive1065 реально уничтожен event211, но CheckInteractiveDestroyed вообще не обрабатывался; следующий q#11 также смотрит на него. Добавлены actual authored interactive/current-scene/dead-state evaluation на destroy и при принятии/синхронизации следующего этапа, normal SaveWorld. Не выдавать это за GM completion: только реальные ранее зарегистрированные события/состояние. Server/Inspect собраны,257 тестов, оба externalsmokes,3 pinned сценария и новый local live-recording scenario прошли. Новый scenario закрепляет q#11-1 и315→116 ordering; клиентское выполнение q#11-1 пока не проверено. Подробности JUMPCORE.md, повторно используемые выводы в AGENTS.

Пользователь экспортировал свежий эпизод12:48:09: episode-20261129-104808-967-6c49df1d543e40148798bb2db9778c91.zip. Следующий шаг — пользователь Hot Reload и переподключается; Core/App в этом follow-up не менялись, закрывать GUI не нужно. Не запускать игру/Hot Reload ассистентом, не править saves, не снимать диагностический loader. Всё сохранено незакоммиченным.

## Q#5: пустые припасы / перенос лекарства — 29 ноября, после12:10

AGENTS.md дополнен полным повторно используемым triage: native runtime, source/schema vs semantics, test01 projection, ошибочные гипотезы часов/mesh, NPC ordering, source paths/регрессии/ограничения/rollback. Старые утверждения о причинности времени в CONSTRUCTION.md также исправлены, не только перекрыты новым абзацем.

Пользователь дошёл до `Drag and put the Oripathy Suppressant into the Bag`. Fresh /debug/state12:10: q#5, OnBuildingPanelOpen complete, medicine absent bag/depots; logs opening node7. Исходный dlg_e1m5q6 text29B1FD9F4792AE2A прямо говорит, что medicine/basic supplies находятся в размещаемом ящике. Рецепта/reward нет. У нас GridBox всегда пустой, переносы не реализованы. Добавлены persistent GridBoxItems и claims, normal login/operation reconciliation по explicit FactoryQuestSupplies rule, generic bag↔GridBox handler/пакеты43/44, no-mutation проверки и защита непустого dismantle. Лекарство НЕ попадает в bag автоматически, questadvance только после пользовательского drag. Количество1 — минимальное требование квеста; оригинальный stockcount/остальные supplies неизвестны, это явно описанная restoration policy. Не объявлять его оригинальным точным количеством.

Пользователь экспортировал episode-20261129-101439-816-1f18cb47d10b48d9b9fa0ef1e998c8b1.zip и закрыл Alicia; процесс игры тоже отсутствовал. Core/App/solution пересобраны (0 warnings/errors), game/Hot Reload ассистент не запускал. Финальная suite251 passed, оба external smoke и3 pinned scenarios passed, diff check прошёл, audit/index перегенерированы. Следующий шаг — пользователь открывает Alicia и игру, входит в save, открывает существующий ящик и перетаскивает medicine в пустуюbagячейку. Не ставить второй ящик, не править saves/queststates. UI outcome пока не подтверждён. Подробности: docs/audits/investigation-e1m5/STORAGE_SUPPLIES.md; проверки — VALIDATION.md. Всё незакоммичено.

## Найдено расхождение client world / logical region — 29 ноября, 12:03+

Collector после пользовательского входа работает: captures1795946342731 и1795946371819. Живой native manager выбрал test01/map01_lv002, selected region proto имеет5 nodes/1 scene (домашнюю), тогда как context.CurrentRegion=region_301/2 regions и контейнер находится в region_301. Очередь уже0. Оригинальный TotalFactoryRegions.json содержит5 authored regions, все isMainRegion=false; native StaticDataQuery создаёт fallback test01. Исправлено серверное сетевое представление: один test01 world, отдельные сцены/физические nodes с SceneName/соединения/границы; backend logical regions/питание/save/scan gates сохранены. Все factory deltas используют тот же alias; inbound test01 разрешается по текущей карте, не всегда home. Virtual inventory ID1, дополнительные bookkeeping Hub3 не показываются как здания. Три регрессии красные до правки и зелёные после, проверка всех5 карт/placement/revisit обновлена по native контракту. Прочитать docs/audits/investigation-e1m5/CONSTRUCTION.md.

Уточнение прежней причины времени: Tick обрабатывает queue по отдельному HG timer(+68), а полный context калибрует обычный timer(+60). Прежний вывод «Tms0 доказанно блокировал создание» был чрезмерным; сохранена правильная согласованность времени, tests/comments теперь не приписывают им полную эмуляцию клиента. Подтверждённый текущий blocker — разные выбранные wire worlds.

Пользователь сделал Copy Bug Report перед следующим Hot Reload: episode-20261129-100337-948-b1135c191e5e47ed9d1e697962ac3597.zip,12:03:38. Core/App не менялись, новый Server/Inspect собраны. Runtime loader7A2625... остаётся установлен, rollback108578... сохранён. Ассистент не запускал gameplay/Hot Reload, saves не трогал. Финальные проверки и следующий пользовательский Hot Reload/reconnect см. VALIDATION.md; реальное появление модели после этой правки ещё НЕ подтверждено. После входа обновить comment запроса @factory-state|TAlpha|summary и проверить, что выбранныйtest01 содержит текущую сцену/контейнер.

## Всё ещё не виден — 29 ноября, 11:42+, текущая незавершённая проверка

Обновление после пользовательского «закрыл»: новый collector УСТАНОВЛЕН штатным guarded Install, процесс игры был закрыт. Client/ext.dll и prepared.ext.dll совпали SHA2567A262502EE4E522C67D762D5D4375C872F45113B7CC303FE747752C065C5CE80; original backup по-прежнему108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD. Запрос factory-state-targets.tsv скопирован в Client/AliciaDiagnostics.targets.tsv. Следующий шаг — пользовательский запуск/вход, затем новый comment для снимка после появления персонажа. Прежнее «ещё не установлен/ждём закрытия» ниже историческое; повторная установка не нужна.

Пользователь подтвердил, что после исправленных Tms/mesh модель всё равно отсутствует. Новая запись episode-20261129-094252-180-beed869c8f994753bc22b255be6b2129.zip содержит21 команду, exact replay совпал. Attached packet log подтверждает epoch Tms и2 inclusive points3x3 уже на клиенте; есть новая успешная placement11:42:37 node7 grid(-203,-201), position275.9/26.403175/12.75. Текущий сеанс отличается от ночных snapshots; пользователь восстанавливал состояние/повторял placement сам. Ассистент saves не менял. Прежние wire-правки недостаточны для физического появления; не называть модель исправленной.

Проверены дальнейшие original native пути: node13 входит в IsNodeTypeBuilding; actual GameWorld.SpawnRemoteFactoryBuilding2660540 строит entity из factory template, но одного server node/RPC недостаточно. Требуется реальный снимок selected region/context/queue/world roots, а не ещё одна правка по предположению. External read-only OpenProcess отказан Windows (access denied); без повышения прав/обходов подготовлено расширение уже установленного in-process collector. Новый @factory-state|TAlpha|summary читает только фиксированные поля, валидирует native getter slot/runtime types/VirtualQuery, не вызывает gameplay methods и не пишет в память. Исходник tools/Alicia.NativeDiagnostics/alicia_diagnostics.rs; запрос factory-state-targets.tsv; документация README. Rust release build прошёл; prepared.ext.dll в verified baseline108578... slot обновлён, original rollback hash проверен. ЕЩЁ НЕ установлен.

Пользователю отправлена просьба закрыть только игру и ответить «закрыл»; Alicia может работать. Ждём именно этот ответ/фактическое завершение процесса, игру не убивать. Затем штатный Manage-Diagnostics.ps1 -Action Install -BaselineSha256108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD, скопировать factory-state-targets.tsv в Client/AliciaDiagnostics.targets.tsv, попросить пользовательский обычный запуск/вход. После ответа «зашёл» изменить comment запроса, потому что startup snapshot может предшествовать GameInstance. Прочитать новый symbols.log: currentRegion/currentScene, regionProto nodes, context/queue counts, timer origin, rootsInWorld. Никакого следующего gameplay fix или пользовательского Hot Reload пока не готовили. Диагностический loader остаётся по просьбе пользователя.

## Контейнер принят, но не виден — 29 ноября, 11:35+

Свежая жалоба относится к настоящей установке02:47:36, ZIP episode-20261129-004755-484-69cb349e67dc4002a63ef1d9c0bc4b7c.zip (71 commands, exact replay до новых правок). storager_1 node7 сохранён, предмет списан, q#4 штатно продвинут, но модель пользователь не увидел. Найдена общая причина неприменённых изменений: полный factory context имел Tms0, native SyncFactoryContext принудительно калибровал часы на0, а modify packets имели epoch milliseconds. Native Tick→ProcessToTms оставлял их в очереди. Исправлено единым DiagnosticExecution.UtcNow epoch-ms для полного контекста и deltas. Второй общий wire-дефект: Rect mesh должен содержать2 противоположных ВКЛЮЧИТЕЛЬНЫХ угла; прежние4 вершины давали4x1 для контейнера3x3. Builder теперь end=x+width-1/y+height-1. Ранняя формулировка «нулевая область/0 samples» была неверной и исправлена после native GridMath.TwoPointToRect (+1); не повторять её как факт.

Пользователь заново запустил Alicia/клиент11:31, текущий session отличается от ночного. Read-only проверка save подтвердила node7; live saves не менялись. Перед будущим Hot Reload пользователь экспортировал текущий session: episode-20261129-093500-532-bfe2722018ac4eeba9c55f9236461184.zip,11:35. Диагностический loader остаётся установлен по его просьбе. Игру/Hot Reload ассистент не трогал. Core/App не менялись, пересобран Server/Inspect. Новые7 регрессий: все категории×4 directions, node7 save reload/native9 cells, home/lv002 clock origin/readiness. Старый TCP login test требовал именно Tms0 (баг); заменён проверкой действительного epoch timestamp. Полный финальный прогон после этой проверки см. docs/audits/VALIDATION.md.

Финальный прогон243 tests passed, оба smoke и3 scenarios passed, Server/Inspect0 warnings/errors, diff check passed. При продолжении HEAD уже f0beeec (Update), прежняя работа сохранена; ассистент коммитов/reset не делал, новые правки незакоммичены.

Следующая проверка: пользователь нажимает Hot Reload и переподключается; нужно посмотреть УЖЕ установленный контейнер, не ставить второй и не выдавать новые предметы. Он сериализуется через исправленный builder. Визуальный результат ещё НЕ подтверждён. Подробные native RVA, временная цепочка, корректные границы и ограничения: docs/audits/investigation-e1m5/CONSTRUCTION.md.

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

