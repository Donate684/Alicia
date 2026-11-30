# Script runtime and restoration tooling: validation and deployment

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
Details: MINING_UI_UNITS_DISCOVERY.md, superseding old15work/ms wire claim.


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
Details: MINING_RIG_PANEL_PRODUCTION.md and mining-source/source-manifest.json.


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
Details: MINING_RIG_OBJECTIVE.md with report/source hashes and limits.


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
Details: ASSEMBLY_STATION_EQUIP_BAG.md, including source/routing inference limits.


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
Details: FACTORY_CACHE_TRANSFERS.md (report/source hashes and bounded scope).


## Mission objective wire order — 2026-11-30

278/278 tests pass. Two new ObjectiveWireOrderTests verify actual ore1/quartz50
progress/completion paired with authored descriptions after wire serialization,
full110/reconnect and real prior-guide successor notification; projection leaves
save state unchanged and the quest still needs the missing ore. A broader check
covers catalog multi-root visible/nonoptional quests. Client-consumer test uses
native protobuf defaultfalse rather than Core's historical true initializer.
Both external smokes/three pinned scenarios pass; Inspect/Server build has zero
warnings/errors, script audit/index regenerated and diff check clean. Server-only;
user Hot Reload/reconnect needed. Actual corrected HUD awaits confirmation.
See OBJECTIVE_WIRE_ORDER.md. No item/progress/localization/save edits.

## Assembly Station crafting — 2026-11-30

Final276/276 tests pass.16 ProcessorCraftTests cases cover every original200 recipes,
all four request handlers, actual instances/attrs/gem pools and verified id:cost
encoding, selected-gem ownership/lock/attachment, rejected operations, full costs,
failed-save rollback, read markers, point recovery, session retry, approved+5% and
one-primary/two-extra policies, persisted rolls and recorded random seed replay.
Unchanged NarrativeInteractionTests.RealClue passes after scoping processor ownership
sync to an actual station. Both external smokes/three pinned scenarios pass;
Inspect/Server build zero warnings/errors, audits regenerated, diff check clean.
Core/GUI solution was rebuilt cleanly while both apps were observed closed; user
reentered to permit native code checks. Core hash matches App copy (see detailed
audit). Final Server changes require user Hot Reload/reconnect; final rendered craft
and reward UI remain unconfirmed. ASSEMBLY_STATION_CRAFTING.md distinguishes source
facts, native contracts and both explicitly user-approved reconstructions.

## Assembly Station authored placement — 2026-11-30

260/260 tests pass; two added FactoryRepairTests exercise original(21,-20)/face2,
context Special17/25/no fake actor,200 Processor registration, stable ID/reload,
original repair quest and five-powder cost, rejection, actual225/209/save and retry.
Updated prior bootstrap total for the additional station; original hub regressions
pass. Both external smokes and three pinned scenarios pass; Inspect/Server build
zero warnings/errors, script audit/index regenerated and whitespace check clean.
Core unchanged. User Hot Reload/reconnect required; visible model and Repair panel
still await actual client confirmation. Single-state source placement limits are
documented in ASSEMBLY_STATION_PLACEMENT.md. Full processor crafting is separate.

## RESTORED: global factory formula references — 2026-11-30

258/258 tests pass after the manufacture visibility extension. New wire-level
FactoryFormulaVisibilityTests checks every authored machine craft and all102 IDs
across manual/workshop/machine/manufacture collections, unchanged unlocks, duplicate
exclusion and save/reload. Both external smokes/three pinned scenarios pass;
Inspect/Server build zero warnings/errors; script audit/index regenerated.
An overlapping earlier test host temporarily locked the test output DLL during
the second test build; MSBuild retries completed. This did not affect GUI/Core or
live saves. Actual formula-panel rendering after user reconnect remains pending.
See FACTORY_FORMULA_VISIBILITY.md for restored scope and remaining system limits.

## Factory pickup item objectives — 2026-11-30

257/257 tests pass. Two new real-dispatch FactoryItemQuestTests cases cover machine
extraction and belt pickup for the unchanged Origocrust quest: rejected component,
buffer/cargo exclusion, successful threshold, reply-before-quest ordering, persisted
bag/mission successor, and receipt retry without duplicate. Both external smokes
and three pinned scenarios pass; Inspect/Server clean build, script audit/index
regenerated and diff whitespace check clean. Core unchanged. Actual user quest
advancement after Hot Reload/reconnect pending. See FACTORY_PICKUP_QUESTS.md.

## Compound building objectives — 2026-11-30

255/255 tests pass, including two new BuildingCompositeTests. The unchanged e1m9
placement objective is tested with both captured node coordinates, partial1/2,
duplicate type, wrong map/outside authored area, save/reload and real completion.
Synthetic nested OR/count2 plus guide event checks recursive threshold handling.
Server/Inspect builds: zero warnings/errors. Both external smokes and three pinned
scenarios pass; script audit/index regenerated; diff whitespace check clean.
Core unchanged. User Hot Reload/reconnect needed for persisted building reevaluation;
actual client advancement pending. See BUILDING_COMPOSITE_OBJECTIVES.md.

## CON-Term recipe panel level — 2026-11-30

253/253 tests pass. Expanded existing placement regression checks level1 in the
actual210 packet and login snapshot, initial Refining/Shredding recipe eligibility
and exclusion of a locked recipe. Server/Inspect builds have zero warnings/errors;
both external smokes and three pinned scenarios pass. Script audit/index regenerated.
Original factory_state_3 supplies level1; captured client Lua/error explains the
empty panel at level0. User confirmed placement/panel opening before this fix;
recipe display/crafting tutorial after Hot Reload and reconnect remain unconfirmed.
Core unchanged. See CON_TERM_RECIPE_LEVEL.md.

## CON-Term story provision / special workshop — 2026-11-30

253/253 tests; four new FactoryProvisionsTests check one source-backed story beacon,
receipt/reload/owned/full-bag/failed-write guards, exact active quest retained,
real placement/cost/persistence, native Special17/25 component,210 machine sync
before223, reconnect and dismantle return. Both smokes/three scenarios pass;
full Debug solution0warnings/errors. UserclosedAlicia; Core/App rebuilt. Original
ENline3D255CE8C33B9B6F supports missing provision, original grant timing not recovered.
Actual bag grant/placement/panel/tutorial await user. See CON_TERM_PROVISION.md.

## PAC repair panel / reconnect quest history — 2026-11-30

249/249 tests; three new MissionClientHistoryTests on e1m9/e1m5 check passed main
stage projection, active/future/hidden exclusions, reload and unchanged save.
Server/Inspect clean. Both smokes/three pinned scenarios pass; fresh226-input replay
matches0issues but excludes login. Native IsQuestCompleted plus original Lua/table
shows missing previous quest blocks Repair panel. No repaired-save evidence.
Server-only; user HotReload/reconnect/mainPACinteraction pending. See
AIC_REPAIR_PANEL_GATE.md; actual repair/tutorial still unconfirmed.

## Factory repair contract — 2026-11-30

246/246 tests; five new FactoryRepairTests exercise request225 through dispatch,
native209 broken/removal semantics, original repair condition IDs, one-time cost,
reload, failed-write rollback and distinct physical Hub/sentinel/no doubled supply.
Original factory_state_3/4 agree on authored cell31,-21/face1. Physical hub now
included in context with seven components and original interactive. Updated old
bootstrap root/count assertion; placement embedded so original asset hashes stay
unchanged. Final solution Debug clean, both external smokes and three tests/Scenarios
pass. UserclosedGUI; Core/App rebuilt. Actual repair panel/effect/quest progression
awaits user reopen/reconnect. Other missing instances remain outside this fix.
See FACTORY_REPAIR.md.

## Factory machine production and conveyors — 2026-11-30

Baseline 237/237, final 241/241 with four new production and transport cases. Full Debug solution built with zero warnings and errors. Both external smoke projects, the three pinned scenarios and git diff --check passed. Receipt retries, partial-cycle and in-flight reload, failed persistence, a closed belt loop and region boundaries are covered. Original-client UI, timing and port orientation await user verification. See [FACTORY_PRODUCTION.md](FACTORY_PRODUCTION.md) for the implementation audit, reconstruction choices and outstanding machine types.

## AIC source-empty trigger3 entries — 2026-11-30

237tests pass,2new allmapentrycases; realAndretracking/incompletegoal/reloadguards.
Generator6→8strictverifiedentries,sourceactionful/gated/hidden guardsretained.
Real234inputreport225145 replay0errors,cf0c57incomplete/40035visible;sidegpl4/track
unchanged. Server/Inspectclean,bothsmokes/3pinnedpass. AIC_ENTRY.md describeshash/
initialfixture/scenarioassertioncorrections,scope and userHotReload/selectAICcheck.


## Rift native reward-pack UI correction — 2026-11-30

235tests pass; expanded2rewardtests then pass:260/101/261/308 + exactdisplay-only
virtualitems on retry, expiryrefresh/no101/regrant. Server/Inspectclean,bothsmokes/
3pinnedpass. Real229inputs0errors,original777nowcorrectpack/sameinventoryreceipt.
Prior263/264assumption superseded; nativeproof/UIbuttonuncertainty/livepending:
RIFT_REWARD_UI.md. NoCorechange/GUIclosure/nativepatch/live-saveedit.


## Finite Rift rewards — 2026-11-30

235tests,2new endtoend fixedreward/packorder/source6/UpSeq/alldeaths/duplicate/
receipt-reload/newresource/onceReward/IOfailure rollback casespass. Server/Inspect
clean,bothsmokes/3pinnedpass. Real229inputs0errors,one4bundlegrant/many308ACKs;
hash+desiredscenario/sidebaruncertainty/costeventboundary: RIFT_REWARDS.md.
Actualclientclaimpopup pendingHotReload/reconnect. Coreunchanged,GUIcloseunneeded.


## Rift stale context / save rollback — 2026-11-29

233tests,3new valid/invalid staleentry/nested/noheal and isolated old/new/overwritten
backup cases.17Rift-filtered pass. Core/App/Server/Inspectclean; bothsmokes/3pinned
pass. Real151input report215312 replay0errors;100301+24 then7retries301only.
No renderedarrival claim. Sourcehash/guards/livepending: RIFT_STALE_CONTEXT.md.


## Rift final death and variant selection — 2026-11-29

230tests pass,9newvariant/partial-final-duplicate-death/reconnect/halfHPrecovery
cases; targeted13Rift cases pass. Core/App/Server/Inspectclean. Original237input
report213420 hashA5370EE915736051CDEE23B1B87DEDA2E9B34BC3A7B1F7F4D447BDF95C1E2207:
replay0handlererrors, event101 emits12owner2enemies not88; death19732+309, no pass/
reward/autoleave. Localrift-defeat scenario pinsfailureendpoint, not oldoutputs.
Unknown8shared-scenevariantsreject;9exact reconstructed,14no competingowners.
Livecorrectedpanel/composition pending userreopen/reconnect. RIFT_DEFEAT_VARIANTS.md.


## Rift entry and instance transport — 2026-11-29

221tests,4new actual371body/UpSeq/301→24/retry/return/restart-two-maps/unchanged
world history/invalid gates/no pass/no reward/real25→enemy21 boundary cases pass.
Core/App/Server/Inspect0warnings/errors,bothsmokes/3pinned pass.180inputrealreport
replay0handlererrors, intentionalfirstdiff172; target88notcaptured, livearrival
pending. Details/hash/limitations RIFT_LIFECYCLE.md; fullchallenge/rewardNOTdone.


## Automatic side-mission availability — 2026-11-29

217tests pass (3new), both external smokes/3pinnedscenarios pass; Inspect0warnings/
errors. Acceptance evidence regenerates deterministically. Original250input report
replay compatible/matches/noissues, no reconnect in retainedwindow. General source
rule evaluation/current state dependencies/tracking preserved;3verified17unknown.
Client Rift availability/guide/dungeon remains pending userHotReload/reconnect.
Source/reporthash/limits: SIDE_MISSION_ACCEPTANCE.md.


## Completed pure dialogue trigger lifetime — 2026-11-29

- Freshreport201020/sessionfdcb3db5.../hash2480B3705FDC0EF150FCD5D069AB916EB00360F43FC91F3ED7B27807E05329D8 retained. Olddlg_e1m2q1 producer is originalmap1script20009 singleterminalStartDialog/no questgetter, not unrelatedeventsubscriber10003. General strict graph-to-direct-objective ownership classifies one current candidate; do not claim every recurring cutscene repaired.
- Shared SyncScene prepack retirement, quest-active activation gate, client/cache/force/runtime protection and existing Disabled-state persistence; no IDallowlist/all-dialog history suppression/live-save edit. Unknown/mixed/event/branch/repeatable/ambiguous graphs unchanged.214tests pass,2newfirst-time/current/future/completed/save/proximity/client/cache/force/currentPAC invariance cases. Inspect0warnings/errors,bothsmokes/3pinned pass,audit/index updated. Actual user HotReload/reconnect/oldscene-vs-currentdialogue confirmation pending.

## Hub Base return and PAC initialization — 2026-11-29

- Fresh report193750/session36cf3aee.../SHA256D8F554941DE6C79E2DD1116F014F8BA9E1B70698715811E45FA2E54362EE4279 preserved before update.238retained inputs contain no341/88; prior dlg_e1m8q5 finish21:34:10 is attached-log evidence outside the replay window. Currentmap2/b56dc3 map1goal incomplete, not proof of client teleport. Do not fabricate original departure/arrival input or claim an original full replay.
- Explicit catalog-hash-bound travel rule reconstructs missing producer for the reviewed map-return stage, not every CheckPlayerInMap. Destination defaultScene.playerInitPos469/107.11/217.83,rotY60; exact video landing is unknown. Real24/88/25 lifecycle, map goal completes only after targetload; persistedwaiting resumes after source reconnect handshake. No old-dialog replay/GMskip/live-save edit; current squad/liveHP/SP preserved. Old5argument story helper retained for compatibility.
- PAC original main10,20,30,40 retained, hidden21 actual submit condition preserved alongside20. Source-empty entry admission requires exact reviewed hidden-successor set matching original count1; all other strict source guards retained.6verified setup entries now, not blanket empty-quest completion. Actual Qin NPC80040/type256/goal a88e8b61 and hidden submit5523da52 remain incomplete.
- Final212tests pass,3new StoryReturnTravelTests:actualdialogue/lifecycle/arrival/QinNPC,hidden submit,no premature map completion,repeat/source-old88/scene guards,reconnectresume,authoredspawn,profile/squad/liveHP conservation. Initial tests exposed HP reinitialization in the reused helper; fixed for reviewed travel. Test fixture seeds existing earned recruits, and the visibility assertion correctly checks NPC lists (80040 is not interactive). Existing TCP integration signature issue corrected without weakening its test. Inspect0warnings/errors,both external smokes/3pinned scenarios pass. Audit/index/inventory regenerated; original assets and recording ZIP untouched. Core/App/nativeDLL/collector/localization unchanged; actual client confirmation pending user HotReload/reconnect. Evidence: mission-sequence/e1m8-return-evidence.json.

## Reviewed e1m7 route and hidden content — 2026-11-29

- User explicitly authorized logical restoration of the five-enemy objective absent from their reference video and confirmed the post-boss order. Generic embedded route model separates11main stages/3content branches; source14definitions unchanged, no numeric sorting. Only e1m7 has a reviewed route; other mission ordering remains legacy/unknown. Original hidden native wait/radio is retained, not auto-completed. No historical credit/respawn/save repair.
- Final209tests pass (3new MissionRouteTests +e1m8 setup theory); includes all five actual authored camp targets before boss, survivors before chest, actual exit into e1m8/signal marker40041 incomplete, real-condition branch activation/completion persistence, no blank observer HUD, invalid routes and no future-stage credit. Previous faulty-successor expectations changed explicitly to the user-reviewed route; they are not original-server evidence. Inspect0warnings/errors,both external smokes/3pinned scenarios pass.
- Original229input boss ZIP175455/hash63C3408C5F04BF173697A339E29FCAD13568877EA90E8DA21D55BAAA70159A5D preserved. Updated replay first differs at actual341/event1814;131first, q7->q8 incomplete, marker30031/type32visible,0handlererrors. Isolated TEMP/AliciaE1m7ReviewedRouteReplay/reviewed-boss-route.scenario.json pins hash/desiredstate and passes. Exact old replay intentionally differs; baseline not replaced. Full route to e1m8 is condition-event integration testing, not a captured original full run.
- Source entry scan now5safe entries under existing strict guards, supports exact original trigger1/4 including e1m8. Catalog/source assets untouched. Core/App/native DLL/collector/localization unchanged; user controls rollback and Hot Reload. Latest save remains lateq2 and is not migrated; actual client confirmation pending. Details KILL_OBJECTIVE_LATE_ACTIVATION.md and mission-sequence/e1m7-observations.json.

## Kill thresholds / late quest activation unresolved — 2026-11-29

-205tests pass,2newliteral5of8/mapscene/dedup/boss/othermap/nohistoricalcredit;Server/Inspectclean,bothsmokes/3pinnedpass. Generalhashboundoriginalconditionoverlay13known/24unsupported; originalassetsunchanged. count5/scenemap2restored,notall8candidatekills. Audit/indexregenerated.
-Currentreport181242/hash7BD54DEA6C58493F5F436A455D1489D282BDF97C59CBD037B6DD204BB812AA11 retained. OriginalmuteTrack/noTrackingexplainsnomarker;3targetsdeadbeforelateq2/2remain. Runtimeorderingstillsourcedictlinear,notcorrected;donotclaimlivefixed/reloadsolution/olddeathcredit. IsUseCurrentScopeexportmisnamesmuteTrack. NoGMkill/respawn/progressrewrite. KILL_OBJECTIVE_LATE_ACTIVATION.md recordsunresolvedboundaryandintegrationcoveragegap.

## Boss terminal-dialog completion — 2026-11-29

-203tests pass,2newactualdialog/wrongscene/wrongdialog/noempty-skip/q10incomplete/1056required/reload/repeat/futurestagerejection. Server/Inspect0warnings/errors,bothsmokes/3pinnedscenarios pass; audit/indexregenerated. General139source scan(singleterminal literalStartDialogAction/onlyport0) yieldsoneverifiedmapping,unknownchainsstaygated.
-Original229inputreport175455/hash63C3408C5F04BF173697A339E29FCAD13568877EA90E8DA21D55BAAA70159A5D untouched. Replay1814actual341→q10/1056visible/incompletecollection/0errors;localboss-dialog.scenario pinsoriginalhash/131first. Currentliveq7alreadyfinishedbeforefix: userreconnect/originaldialogreruncheckpending,notliveauto-recovery. BOSS_DIALOG_COMPLETION.md detailsboundary. NoCore/App/DLL/live-save/gameplay/GMchange.

## Catalog quest ownership / generated setup evidence — 2026-11-29

-201tests pass,6new QuestOwnershipTests:allcatalogformats,3sourceverifiedentries/twomaps,scene/gate/reward/idempotence,nonhashenemy/dialog/progression/reload,aliasesaccepteduniquevsactiveambiguous,staleevidence. Both external smokes/3pinned scenarios pass,Server/Inspect0warnings/errors. Unchangedolderentrytests pass. Original139missions retained/25unknown; generatedevidence deterministic hashchecked,3safeentries; runtimecataloghash guards.
-Original242inputreport172448/hash27AA0A9B7140AB63B86588E5C3D0BE8298D17F547848EA27A32B3033F6E03640 unchanged. Replaycompatible/0errors,663q0→q1/30026visible/565f5abdincomplete/inventoryunchanged. Localmission-entry-global.scenario desiredstate pinnedoriginalhash. Originalassets/fixturesnotrebased; engineembeddeddatachangesMVID. Audit/indexregenerated. ClientmarkercheckpendinguserHotReload/reconnect. NoCore/App/DLL/live-save/gameplay/GM changes. Fullscope/limits MISSION_ENTRY_OWNERSHIP.md.

## Item-lock installation — 2026-11-29

-195tests pass;5new ItemLockInteractionTests,2positive failedbeforefix. Bothreal sockets spendoneeach/savedstate/repeatidempotence/powerdoor gate retained; arbitrarymapID/authoredcost/clientcostignored/bag+3depots, insufficient/dead/wrongevent guards. Inspect0warnings/errors,bothsmokes/3pinnedscenarios pass; audit/index regenerated.
-Original235inputreport171007/hash9317CCF7FD0C85CF90A9D752B6F04DD4C38EAC3EAC50D15B9741555E8849C645 retained. Intentional229diff101+28is_lockedfalse; repeatedUnlockonlyonebattery2→1,369stilllocked,next25f7d8incomplete/0handlererrors. Localitem-lock.scenario pinsdesiredpostconditions. Nativeassets/originalcontract/limits ITEM_LOCK_INTERACTIONS.md. NoCore/App/DLL/live-save/gameplay/GMchange; actualuserHotReload/reconnect/Use checkpending.

## Narrative default_empty contract — 2026-11-29,19:06

-190tests pass,9new NarrativeInteractionTests (2positive failedbeforefix): real20030 serializedevent,28false/56UpSeq/persistence/normalquestnext/idempotence, arbitraryID/othermap/unrelatedquest, wrongevent/dead/disabled/repeatable/keyed guards. Inspect0warnings/errors,bothsmokes/3pinnedscenarios passed. Audit/index regenerated.
-Source recovered2c661526d5; real248inputreport165943/hash0A448A915C49951F399C70F5ED1045BFF197FA5E2DD05478ED840E5BFCE21503 preserved. Replay0errors,369collects20030,next3578f0/destinationincomplete. Localnarrative.scenario asserts desiredpostconditions,notoldstalledbaseline. Commonfinite/free narrativefamilyonly; no rewards/PRTS/fullscheduler claim. Core/App/DLL/save/gameplay/GM untouched; userHotReload/reconnect/Check verification pending. See NARRATIVE_INTERACTIONS.md.

## Authorized orphan network-barrier policy — 2026-11-29

-181tests pass (3new ReconstructedBarrierTests); Server/Inspect/tests builds0warnings/errors. Both external smokes/3pinned scenarios pass. All-map ownership inventory22scene keys/4162placements; only1095/map2+70458/map1 candidates. Original script/typed-list/property owners and unknown external/malformed graphs retained. This is user-approved reconstruction, not original-server behavior proof.
-Original229input report164451/hash559F9FE5A43262E270548F405FEB91285654ED623856F933992FF0C9C107DD12 retained. Intentional replay difference at2721:22removes1095 beforemovementACK.0handlererrors; desired scenario preserves allotherVisible,currentdd7bec/incompleteba2bf7dc,originalenabledproperty/dead/hiddensets. Local barrier-ownership.scenario.json passes. Script-audit/index regenerated. NoCore/App/clientDLL/save/gameplay/GMchange. Actual user HotReload/reconnect/physicalpassage verification pending. Evidence/policy BARRIER_OWNERSHIP.md, authorization recordedAGENTS.

## User-authorized all-map population reconstruction — 2026-11-29,18:27

-178tests pass, both external smokes/3pinned scenarios and local population.scenario.json pass.5new tests cover Katia/notpersistent,Hide/death,3entitykinds,missionend/independentShow,allscenes/ambiguous/owner exclusions. IntermediatepolicybrokeSothordering; corrected priority passes original unchanged regression. Server/Inspect0warnings/errors; audits/index regenerated.
-General fallback all loaded scenes,16candidates4maps; no actorIDexceptions. Knownowner/publicdemand/explicitHide/deathwin. Derivedeligibility/diagnosticprovenance,notpermanentsavegrant. Old118inputreport161433 preserved; intentionalreplayaddsKatia21event7/currentdd7bea/incomplete4boxobjective/0errors. Exactoldoutputdoesnotmatchbydesign,desiredstate scenario pinsoriginalhash. Newreport162333/18:23:33retainedbeforeuserHotReload. Actualclientconfirmationpending;exactoriginaltimingstillunknown. Authorization/scope/limits RECONSTRUCTED_POPULATION.md.

## Shared object lifecycle — 2026-11-29,18:02

-173tests pass,13new EntityLifecycleProtocolTests:bothcreateops/3types/stableID/dedup/save,transactionalforeignunknownwrongtypebatchrejection,NPC/enemyhidevsdeath/reset,noquestkill,interactive50livevsabsent,postspawnNPC23/reentry,maptravelJSONreload/isolation,reset→hide/unresolvedtarget. Both external smokes and3pinned scenarios pass. Fullsolution/Inspect0warnings/errors. Native/schema evidence SHARED_ENTITY_LIFECYCLE.md; allpriorfixturespreserved.
-Sharedcreate/reset/state/materialization fixes; noKatia-specificspawnpolicy. NewCore111/50payloads verified,GUIuserclosedbeforeApp/Corebuild. NativeHide→93 meansNPC/enemyreversible;interactive93ambiguity explicitlyopen,destruction/objectivepathkept. Generalentityjournalbounded256. Currentclientverificationpendinguserreopen/reconnect;lastZIP152059stilllatest. Noassistantgameplay/HotReload/directsave/DLLreplacement/commit. HEAD349f44epriorworkpreserved.

## NPC script-to-wire audit — 2026-11-29,17:37

-160tests, both external smokes and3pinned scenarios pass; Server/Inspect0warnings/errors.3new audit tests verify branch conditions/client boundary, unknown list, graph visits≠wire, malformed frame diagnostics, originalKatia and bounded journal/dead/dedup. Existing lifecycle test checks per-ID origin. Audit all154NPC +map2withfresh84-input report generated; source/engine fingerprints retained.
-Adds npc-audit CLI and read-only decision diagnostics, not guessedNPCspawnpolicy. New graph visibility-request follows target resolution, exactfinaloriginmerges, bounded256debugjournal. Katia stillnotshown: session53271/report1520590NPCwire,notdead/nothidden/noShowpath/publicdemand;privatecutscenevisibleconfirmed. Sourceunknown lifetime remainsopen. Evidence/commands NPC_SCRIPT_ANALYSIS.md. NoCore/App/DLL/save/gameplay/GMchange; userreload needed for newjournal. Prior work retained.

## Shared entity visibility lifecycle — 2026-11-29,17:16

-157tests, both external smokes and3pinned scenarios pass; Server/Inspect build0warnings/errors.9new EntityVisibilityLifecycleTests cover lists/validation/originalhide507, ordered/repeated/cross-scriptshow, AOI/travel/JSONreload/sceneIDisolation/death, real out-of-AOI persistence and startup-hide preparation. Targeted old-boundary fault injection caused6 failures, all9 pass restored; this was not a clean historical checkout run.
-Sharedhandler/list/output/merge/eligibility/persistence/startup fixes documented ENTITY_VISIBILITY_LIFECYCLE.md; fresh dumps include visibilityReason. E1m6 report150242 marker20004 is area,privatecutscene actors distinct; user actualapproachstarts scene,latestdd7bea. Postscene151035report preserved before update. No fabricatedpermanentNPC/questskip/defaultHide edits, noCore/App/DLL changes or assistantgameplay. Generalclientcheck pending userHotReload; originalcompleteNPCownership stillpartial.

## Rest lifecycle — 2026-11-29,16:55

-148tests passed, both external smokes and3pinned scenarios passed; Server/Inspect0warnings/errors. Two RestLifecycleTests failed without25 then passed: both maps, wounded/dead/benched, SP/HP/save, status-before-lifecycle reason2/UpSeq, repeat, unchanged position/quest/inventory/dead enemy. Original report144417/66daffd9... retained, fullhash/native evidence REST_LIFECYCLE.md.
-Native287BDE0 proves87 onlyupdatesCharInfo; original enum SlrReviveRest2 + SquadManager2743310 appliesactorHP. Sharedhandler adds25after87, active squad/currentpos/no checkpointteleport. Scene-load reason0 unchanged. Core/App/DLL untouched,collector kept,all previous work preserved. User client verification pending HotReload/reconnect/Rest; servertests are not proof of rendered resurrection.

## Confirmed factory-main-land combat boundary fix — 2026-11-29,16:36

-146server tests,обаexternalsmokes,3pinnedscenariospassed. FactoryCombatBoundaryTests failedold→passednew:258/560 insideauthoredexternalbounds but outsideMainMesh,storage/homebase preserved,trueauthoredmain stillprotects. ConstructionRegionTests replaceserroneousallMainMesh assertion,all5scene/placement/scan/storagechecksretained. Server/Inspect0warnings/errors,audit/indexupdated,task-owneddiffcheckpassed.
-Same-instance560 HP1786→1766→1786 andfight1→0 provedreset,notspawn. OriginalFSM/nativeenum/consumerchain:status8IsInFactoryRegion→forceReturn/heal,causedbynonmainboundsinMainMesh. Sharedprojectiononlyauthored.IsMainRegion;noAI/HP/coordinate/savehack. Fullsource/bins/snapshots FACTORY_COMBAT_BOUNDARY.md.
-Userexport143512/6ba73827...16:35:12retainedbeforeuserHotReload/reconnect64206. Fourfixedsnapshots560sameUID130949/HP1206.7323 belowmax1786/inFight1persisting. Userexplicitlyconfirmedworking. Gameplayconfirmationmap2;othermapsfeaturesnotuniversallyclaimed. Core/Appunchanged,collector/rollback/priorworkretaineduncommitted,noassistantgameplay/GMkill/directsave/localizationedit.

## Movement ACK versus server-authored correction — 2026-11-29,16:10

-145 currentserver tests passed, both externalsmokes and3pinned scenarios passed; Server/Inspect0warnings/errors. MovementAuthorityTests fails on oldtrueflag and passesfalse, checks serialized repeatedmonster ACK/UpSeq/no spawn/leave/reset, immutable authored position and actualdeath preventingAOIreentry. GenuineNPCplacements remaintrue.
-Real report140323/51912a3a...,251commands replayed:159movement replies change only ServerNotifytrue→false,0state differences/handlererrors. Native _Handle_ObjectMove22A5780 provesfalsebypasses actortransform setters;trueecho forces localposition/rotation. This does not prove explicithealth/fightreset or fullclientresolution. Evidence+limitationsMONSTER_MOVEMENT.md;AGENTS updated,audit/indexregenerated.
-Treeharvest originalZIP/hash and quest/inventory/requiredoutputs retained; exactoldflagcomparison intentionallydisabled. No blanket82firstoutputassertion:area/quest effects can legitimately precedeACK. Realclient symptom pending userHotReload/reconnect/check. Freshnewsessionreport140958/be7cf05a...saved16:09:58. Core/App/clientcollector unchanged,noassistant gameplay/directsave/GMkill.

## Character EXP material routing and transactional upgrade — 2026-11-29,15:40+

- Current server suite144 passed (localization suite moved separately to Alicia.RuTrans);2 new CharacterLevelUpTests. Verifies grant/reconciliation conservation/idempotence/reload/unknown+factory preservation; production serialized upgrade Lv1→4/EXP0 with1card, cap and invalid mix/negative/duplicate overspend/wrong-stage rejection without mutation, correlated reply/stats/level/material/save; stage1 insufficient gold no-mutation thenLv21/rem33/cost107/wallet persistence.
- Both externalsmokes and3 pinned scenarios pass. Scene-travel original ZIP/hash unchanged; intentional routing correction replaces wrong bag50/52/42 assertions with exact SpecialItems pointers. Existing scene/quest/NPC/output checks retained. Server/Inspect build0warnings/errors; audit/index regenerated. Full checkout diffcheck has older unrelated localization whitespace; task-owned files check separately.
- Fresh real state had100 cards in bag and0valuable depot; real stash65→107notAll explains misleading storage-full UI. Original Lua+tables prove nonFactory valuables ignore bag in Enhance. Normal-login reconciliation moves existing known SpecialItems conservatively before sync/save; generic checkpoint loads unchanged. User report134032/e90b45b4... retained before HotReload. User UI confirmation pending; needs HotReload+reconnect,then normal1card upgrade. No gameplay/GM grant/directsave mutation,Core/App changes or diagnostic removal. Scope/limits and evidence: CHARACTER_PROGRESSION.md; AGENTS updated.

## E1m6 source-verified actionless setup entry — 2026-11-29,13:14

- Final263 tests passed; new MissionEntryTests failed before the change and passed after it. Verifies actual successor, tracking20004/areae1m6_1, incomplete dialog, wrong scene, no reward/irrelevant-dialog skip, persistence/idempotence. Both externalsmokes,3 pinned synthetic and3 local real-report scenarios passed. Server/Inspect builds0warnings/errors; audit/index regenerated.
- Original typed a806459b52.ab proves680ddd has no actions on any port and is first visible/auto/empty/trigger4 without requirements/reward/linked hidden entries. Shared completion now admits that source-verified setup through explicit registry and runtime guards; unknown/dialog/hidden/objective/area stages retain gates. Permanent source/tail/hashes/tool output and evidence in E1M6_ENTRY.md. No global skip-empty policy or guessed waypoint.
- Freshreport110813/1d153a74...,219commands, exactly reproduced old missing-objective behavior. New local e1m6-entry scenario pins original hash and requires5b7f97 Processing,35997f4e incomplete,Visible20004/type32 and21/111/116. Previous presentation report now also expects5b7f97 and marker; original ZIP/hash unchanged. Jumpcore q12-incomplete assertion unchanged. User UI confirmation pending Hot Reload/reconnect.
- Report13:08:13 preserved; live position13:13 unchanged, no intervening gameplay inputs. Core/App unchanged, diagnostics retained, no assistant gameplay/Hot Reload/direct-save edit/GM completion. All prior work preserved uncommitted.

## Nonblocking presentation-only quest stage — 2026-11-29,13:03

- Final262 tests pass (5 new MissionPresentationTests); both externalsmokes,3 pinned synthetic scenarios and both local real-report scenarios pass. Server/Inspect builds0warnings/errors. Typed original graph and native Execute evidence retained; readonly graph inspection tool checked against chain55→56→-1. Audit/index regenerated. Post-change UI confirmation pending user Hot Reload/reconnect.
- Latest report105237/63c9d8a6...,234 retained commands, matched old behavior exactly before change. Fix exposes q#12 incomplete at event152; later actual movement225 reaches its authored area and accepts e1m6_q#680ddd. Updated local presentation scenario pins that intended final state, while older jumpcore scenario pins q#12 incomplete. Neither original ZIP/hash was regenerated. Initial fresh-report final-q#12 assertion was too narrow; inspected actual ordered StateChanges before correcting it.
- Shared reconciliation supports a narrowly verified source-backed registry (currently q#11-1/map2 only), after start/login/ordinary movement. Unknown/dialog/hidden/default/objective-bearing stages not blanket-completed. Native trigger3=NormalStatusChange1|Login2; audio/radio Execute return true with no completion RPC. Exact original-server timing remains unknown. Details/source hashes: investigation-e1m5/PRESENTATION.md. Core/App unchanged; diagnostic loader retained; no live-save edit, quest GM skip or assistant gameplay/Hot Reload.

## Chasm composite objective and real interactive destruction — 2026-11-29,12:49

- Original live episode103733 (240commands) matched exactly before the correction; packet315 reported child02c38898, while116 retained rootd1f4af52=0 and added a phantom child objective. Initial3 regression cases failed. Final6 CompositeObjectiveTests pass: both OR branches, nestedAND/repeated/unknown IDs, persistence, mixed server event kinds/wrong scene, legacy orphan recovery on real entry, real interactive destruction including a successor watching the same actor.
- Final257 tests pass, both externalsmokes and3 pinned scenarios pass; Server/Inspect builds0warnings/errors. Local live-recording scenario `%APPDATA%/Alicia/diagnostics/jumpcore.scenario.json` pins the untouched ZIP hash, desired q#11-1 endpoint and315→116 first response. It passes with both fixes; historical exact output is intentionally not required. No automatic fixture regeneration.
- CheckInteractiveDestroyed uses actual authored interactives and current-scene dead state; normal destroy producer and successor/reconnect synchronization now support it. Leaf progress persists in optional SubConditionValues. No trigger/position edits, invented death, GM quest skip or direct live-save mutation. Client actions/rendering are outside replay. Actual post-Hot-Reload confirmation pending.
- Fresh user export104808 at12:48:09 preserved before future user Hot Reload/reconnect. Core/App unchanged in this follow-up. Collector retained. Audit/index regenerated; details JUMPCORE.md and permanent AGENTS triage additions. All pre-existing changes preserved.

## Storage contents and normal medicine drag — 2026-11-29, after12:10

- Final full suite251 passed (8 new storage/provisioning/production-handler cases). Full solution/Core/App/Server/Inspect build0 warnings/errors; both external smoke and3 pinned scenarios passed. Diff check passed; audit/index regenerated. Previous fixtures/ZIPs retained.
- Original dialog text establishes suppressant in the deployed box; exact original stock quantity/basic-supply package is unknown. Explicit FactoryQuestSupplies policy restores the objective minimum1, gated by current q#5 and existing box in the authored area, with persistent per-profile claim. No direct bag grant/quest auto-completion; full box can retry without consuming its claim. Not a generic grant-from-objectives rule.
- GridBox contents/save/reload, bag↔storage transfer schema43/44, indexed/stack-limited validation, full/invalid no-mutation, nonempty dismantle rejection, paired persistence and bag/component/commit/RPC/quest ordering tested. Production handler test verifies old empty-box login reconciliation, normal withdrawal advances to q#6, duplicate withdrawal fails and reverse transfer works. Supplies cannot be farmed by reconnect/rebuild. Actual opcode values are not inferred from protobuf field tags; typed oneof dispatch echoes the client's OpType.
- User exported episode-20261129-101439-816-1f18cb47d10b48d9b9fa0ef1e998c8b1.zip and closed Alicia for Core rebuild. Game process was also absent. No assistant gameplay/Hot Reload, direct live-save edit or GM item/progress command. User reopening and actual drag still pending. Current UI opened node7, q#5 panel condition complete, bag condition incomplete before fix.
- Expanded AGENTS.md now contains the permanent triage/runbook, runtime/schema distinctions, native capture/snapshot instructions, world/scene/area IDs, payload geometry and timing corrections, rollback, NPC ordering, evidence/code/test locations and unimplemented boundaries. Corrected misleading historical clock paragraph in CONSTRUCTION.md as well. Detailed new evidence/policy: investigation-e1m5/STORAGE_SUPPLIES.md. All changes remain uncommitted.

## Live-selected factory world projection — 2026-11-29, 12:03+

- Live bounded collector successfully read native test01/map01_lv002 versus context region_301/2 regions, selected test01 proto5 nodes/1 scene, queued messages0. Snapshot retained in investigation-e1m5/FACTORY_STATE_BEFORE.txt; repeated capture1795946371819 agreed. Original TotalFactoryRegions data has five non-main regions; native23923D0 constructs the test01 fallback. This explains why serialized context validation alone missed the selected-world filter.
- Full contexts and incremental messages now use one native-compatible wire world with scene-tagged nodes/scenes/connections; logical server regions/power/save and genuine scan gates remain separate. Inbound test01 resolves against current scene; explicit foreign logical region is rejected without mutation. Bookkeeping hubs do not become physical wire buildings; inventory sentinel1 retained.
- Three updated construction cases failed before the correction and passed afterward. All five authored scenes are checked through the actual selected test01, preserving node/scene uniqueness, no-item/wrong-map/persistence/quest tests. No fresh synthetic fixtures were generated to bless the previous behavior.
- Final full suite243 passed; Server/Inspect build0 warnings/errors; both external smoke and3 pinned scenarios passed. Diff check passed, audit/index regenerated. Collector release build succeeded and guarded installation/readback verified; actual runtime snapshot worked. No further client DLL replacement is required for this server fix.
- Earlier clock causality was overstated: Manager.Tick uses HG timer(+68) for queue processing, while full context calibrates regular timer(+60). Tests/comments now assert time coherence, not a complete native queue simulation. The current queue is empty despite invisible placement; selected-world mismatch is the live-proven blocker.
- User exported current episode-20261129-100337-948-b1135c191e5e47ed9d1e697962ac3597.zip at12:03:38 before future Hot Reload. Actual model appearance after this correction remains pending user Hot Reload/reconnect. No save edits, gameplay operation, new placement, GM progression or assistant Hot Reload. All work remains uncommitted.

## Accepted construction visibility: clock origin and inclusive mesh — 2026-11-29, 11:35+

- Final full suite243 passed; Server/Inspect builds0 warnings/errors; both external smoke tests and all three pinned scenarios passed; diff check passed. Audit/index regenerated.
- Seven new cases (five geometry cases added before the user's continuation, two clock cases afterward) reproduce the original native contracts. Both clock cases failed with context.Tms0; final tests assert production context/delta clocks allow queued messages to become due. Geometry covers every supported table template/four directions and saved node7; final inclusive-corner conversion gives9 cells, not the old4x1 strip.
- Initial geometry explanation incorrectly claimed0 native samples: captured GridMath.TwoPointToRect adds1 on both axes. Final code/tests/documentation use two inclusive corners and do not claim mesh alone caused invisibility. Native context calibration plus ProcessToTms explains unapplied incremental node creation: origin0 versus epoch-stamped deltas.
- Existing TCP login test initially failed because it asserted the old zero timestamp. Updated to require a current epoch timestamp; all squad/region/wire/RPC assertions retained. A complete rerun then passed243 tests.
- Original report episode-20261129-004755-484-69cb349e67dc4002a63ef1d9c0bc4b7c.zip (71 commands) matched before the follow-up. User started a different session11:31 and exported it11:35 as episode-20261129-093500-532-bfe2722018ac4eeba9c55f9236461184.zip. The latter is preserved before user-controlled Hot Reload; rendered visibility still pending. No save mutation, item regrant, second placement, assistant Hot Reload or gameplay operation.
- Checkout HEAD on continuation is now f0beeec (Update); pre-existing work is present there. This follow-up remains uncommitted; assistant did not commit, reset or discard anything. Details/native RVAs: investigation-e1m5/CONSTRUCTION.md.

## General construction context and storage placement — 2026-11-29

- Final suite236 passed; full solution build0 warnings/errors, both external smoke tests and all three pinned scenarios passed. Diff check passed; audit/index regenerated.
- Five new ConstructionRegionTests cover all five authored factory regions, native DepositBox component bindings and protobuf roundtrip, original radius50 objective geometry, wrong-map/outside-area rejection, production handler placement/one-item consumption/save/quest advancement, no-item and invalid-scene rejection without mutation, post-reply region publication and existing-region switching. Test saves are isolated in temporary roots.
- Current original-client preview fails before a placement request reaches the server. Old context only described the home map; area sync used the wrong scene/area IDs. Fix initializes introductory base areas, partitions region context and implements storage placement representation. Later UI-gated scan areas remain locked; no claim of complete scanning, factory simulation, storage transfer or unrestricted construction on every map.
- User closed Alicia, Core/App rebuilt. Client placement check is pending user reopening/reconnecting; no gameplay launch, Hot Reload or live-save edit performed. Existing report ZIP retained. Details: investigation-e1m5/CONSTRUCTION.md.
- User confirmed Soth guidance fix and explicitly requested keeping the current diagnostic collector installed. Prior removal instructions below are superseded; verified normal-loader rollback remains preserved.

## Native-supported actor readiness — 2026-11-29, 02:22+

- Final full suite231 passed; both external smoke tests and all three scenarios passed. Server/Inspect build0 warnings/errors; diff check passed; audit/index fingerprints regenerated.
- Native captures show NPC spawn packets discard CommonInfo position/rotation, and client GameAction.SetNpcPosRot requires a live NPC/controller. PrepareQuestActorsBeforeNotificationsAsync now sends needed NPCs/mission areas before quest lifecycle notifications. DialogLifecycleTests assert actor10035+area10061 before q#3 Processing. No destination-map AOI is sent early.
- Earlier actor materialization exposed interactive-property persistence depending on later reveals; ApplyScriptEffectsAsync now persists property effects explicitly. Existing story-barrier regression failed on the intermediate version and passed after this correction.
- User exported episode-20261129-002227-355-09c7622393d84de9a3eff198526d4e3c.zip. User has now been asked to Hot Reload, reconnect and check guidance by following the normal marker. No post-change client confirmation yet. Temporary native collector remains installed with verified normal-loader rollback108578...; restore when collection/check ends. Detailed evidence: investigation-e1m5/NATIVE_GUIDANCE.md.

## Live Soth confirmation — 2026-11-29, 02:07 Kyiv

- Latest112-command episode matched the corrected engine. It showed the corrected NPC transform but no entry within the radius2 start area (closest recorded leader distance8.693m after q#3 acceptance).
- User walked into the area and confirmed the dialog starts. Actual CsFinishDialog dlg_e1m5q6 (7 trunks) at02:07:51.933 and fresh /debug/state confirmed progression to q#4.
- No additional gameplay code, save edits, GM completion or trigger widening in this follow-up. Existing231-test results remain the code baseline; this confirmation adds real-client evidence for the area's dialog start. Visual marker alignment is not verified. See investigation-e1m5/NPC_DIALOG.md.

## NPC transform follow-up — 2026-11-29

- Final suite:231 passed,0 failed/skipped; Server/Inspect build0 warnings/errors; both external smoke tests and three scenarios passed.
- SetNpcTransform supports constant logicId and finite constant vectors, per-player scene/AOI/spawn/save/checkpoint behavior. Pure placement graphs can reconstruct late tracked-actor placement without activating the script or replaying gameplay side effects. Dynamic forms explicitly block.
- Latest real episode:232 commands; event75 now sends Soth10035 at original script10011 q#3 position267.21/26.34723/0.18. Quest remains Processing, exact historical output/state intentionally differs. Scene-travel baseline ZIP/hash retained, desired placement assertions added explicitly.
- The user reported the prior reply-order change did not resolve the blocker. Current server was stopped; no post-transform client confirmation, launch, Hot Reload or live-save edit. Hero/dialog choreography remains client-owned and unverified here. See investigation-e1m5/NPC_DIALOG.md.

## E1m5 dialog lifecycle follow-up — 2026-11-28

- Final suite:225 passed,0 failed/skipped. Two new TCP cases failed before the change, then passed; two negative scenario assertion cases also passed.
- Server/Inspect build:0 warnings/errors. Both external smoke tests and all three pinned scenarios passed. `git diff --check` passed.
- ScFinishDialog now precedes dialog-exit/quest/script/entity effects. The dialog fixture ZIP/hash remains unchanged; its scenario permits this intentional ordering change while asserting341→131 first and preserving endpoint checks.
- Real current-window recording:235 commands matched both before and after the fix because the bounded retained window starts after CsFinishDialog. The offending transition is in the detailed log attachment; do not claim it was replayed. See investigation-e1m5/NPC_DIALOG.md.
- User reconnect preceded real dlg_e1m5q6 completion and q#4. Post-fix client behavior remains unconfirmed; response ordering is tested, sole causality for the UI symptom is not proven. SetNpcTransform remains unsupported. No assistant gameplay, Hot Reload, live-save modification, client or Core change. Existing uncommitted work preserved.

## Previous tooling validation

Verified on 2026-11-28 against baseline commit b1c0f87 plus the uncommitted audit/runtime/tooling changes in this checkout.

- Final full in-repository suite: 221 passed, 0 failed, 0 skipped.
- E1m2 inventory/gathering/crafting/repair external smoke: passed.
- Story progression external smoke: passed.
- Server/Inspect and final App builds: 0 warnings, 0 errors. App compiled bindings validated by build.
- All three pinned offline scenario regressions passed: movement/tree harvesting, dialog exit/barrier state, scene travel/load handshake.
- CLI end-to-end validation: replay matched the scene-travel fixture; recorded quest explanation and English episode reports generated; neutral reference export/import/semantic comparison matched; verification of 700 declared local exported resources returned no findings.
- Dependency index: 15,578 nodes, 16,806 links, 729 investigation findings. Findings are not proven bugs. Original graph inventory: 91 files, 250 embedded graphs, 17 scenes, zero source JSON parse failures.

The 12 new tooling cases cover private runtime checkpoint restoration, real TCP capture and same-handler replay, merged movement, live-save isolation, deliberate packet/state divergence, rolling eviction, stopped episode preservation and discontinuities, async-local time/RNG/save roots, archive integrity/version rejection, dependency links, reference normalization/provenance, resource mismatches and escaped state-change paths. Synthetic fixture generation is opt-in. The previous graph regressions remain in the full suite.

Alicia was closed by the user and rebuilt in its normal Debug output directory. The Diagnostics menu and Copy Bug Report integration are installed; the application has not been reopened automatically. Core contracts, client DLLs, localization and live player saves were not changed. No game launch, Hot Reload, GM advancement or in-game confirmation was performed. Working-tree changes remain uncommitted.

Generated English AI report: restoration/NEURAL_HANDOFF.md. Complete indexed payloads/dependencies/source hashes: restoration/restoration-index.json. Parameter/ownership evidence: restoration/capabilities.json. Commands and archive format/limits: ../RESTORATION_TOOLS.md. Audit runtime fingerprints and graph inventory were regenerated from current sources.

Important limits: offline replay reproduces recorded Alicia behavior, including bugs. It cannot establish original-client correctness or produce missing client callbacks. Replay is session-local; cross-session global-counter interleavings can diverge. Capture is bounded and memory-only until ZIP export; Hot Reload loses unexported captures. Stopped episode checkpoints are frozen; attached logs/state-dump reflect export time. Original resource extraction completeness needs an independently sourced inventory. Wait/callback scheduling, missing script event producers, ShowSceneDecoration/GroupCar and the deferred map01_lv002 spawn-position issue remain open gameplay work.
