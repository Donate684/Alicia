# Script runtime and restoration tooling: validation and deployment

## Chasm wave trigger streaming at the reported boundary

Fresh 09cfbe61 replay (248 commands), wave-radius.scenario.json: same final position and missions, original emitter and beat zones streamed. ChasmWaveArrivalTests uses the recorded crossing outside the ordinary center AOI and checks objects arrive before controller activation. Full suite 574 passed, both external smokes and all three synthetic scenarios passed. Native beat and rendering after reload require a client pass.


> Актуальный навигатор по подсистемам и ограничениям: [CURRENT_GAMEPLAY_STATE](../CURRENT_GAMEPLAY_STATE.md).
> Записи ниже идут от новых к старым. Последняя коррекция заменяет прежние координаты
> и выводы; старые результаты тестов не являются текущим статусом.

## Chasm earlier phase, native dependency AOI and return point — 2 December 2026

Full574/574 tests PASS (2m21s), including16focused Chasm cases (7new). They verify
far approach startup, native core/group21before37, AOI retention, source vector
property rather than actor transform, unchanged quest progress, native zero RPC
correction, hidden/dead/ambiguous/invalid vectors and ordinary nonzero requests.
Both required smokes and3synthetic scenarios PASS. Server/Inspect build clean.

Strict243-input early approach scenario PASS: Active30002 and streamed30201,
unchanged whole Missions/deaths/position. Strict233-input return replay produced
0handler errors; decoded actual event779 response46 is421.87/62.08/520.98, not0.
Later captured client movement continues the old fall, so final replay position
is not corrected-client confirmation. Original ZIPs/hash preserved. Proof and
scenario: chasm-wave-source/. No asset replacement or assistant live-save edits.

General resolver/streaming uses source dependencies, not map-wide AOI inflation.
Earlier e2m7 phase is separately reviewed reconstruction, source-hash guarded;
not a global encounter autostart. Audit250scripts/93files, index15611/16806/698.
User Hot Reload and earlier valid save/position for native wave/return confirmation.
See CHASM_WAVE_PHASE_AND_RETURN.md.

## Chasm wave-core live getter and startup-state correction — 2 December 2026

Final full suite567/567 PASS (2m21s).

ChasmWaveCoreTests9/9 PASS: production quest startup reads actualis_onTrue and
keepsUsedFalse; captured live-core UsedTrue is corrected only through the original
pure assignment, save-before49/nativefalse, no script restart/quest/death changes,
idempotence, progressed/dead/off/hidden/source guards, failed-save retry.
Strict real490597e7/234-input replay PASS: original assets/hash, whole Missions,
positions/deaths unchanged; core alive/on, UsedFalse, timeline/dialogFalse,49.
Both required smoke projects and all3 synthetic scenarios PASS. Server/Inspect
build0warnings/errors; diff-check clean. Audit250scripts/93files; index15611/
16806/698 regenerated. Native pulse/damage/return needs user Hot Reload + movement
confirmation. No live saves/Core/App/client edits. See CHASM_WAVE_STARTUP.md.

## Reciprocal branch setup and original comparers — 2 December 2026

Final full suite:558/558 tests PASS (2m44s), including both branch orders and
original NotEqual predicates with incomplete/completed peer state.

Both real reports PASS with strict assets:6beb15c4/255inputs (e2m7 first) and
6eb8bb39/231inputs (e2m6 first). Original ZIP hashes retained. Assertions include
111/116, visible source area60000 or10000/type32, unfinished visible destination,
unchanged tracked mission, mission-state list, deaths and coordinates.
The older scenario now honors original NotEqual1 instead of the catalog's lost
comparer; that hidden helper can finish without completing a real branch.

Node generator tests4/4 PASS: reciprocal admission, both original comparers,
source actions, dynamic/unknown/truncated predicates, ambiguity and catalog
mismatch. Regeneration is byte-identical. Server/Inspect build0warnings/errors;
both required smokes and3synthetic scenarios pass. Audit250scripts/93files;
index15611nodes/16806links/698findings. See BRANCH_ENTRY_GATE.md for reconstructed
linkage policy versus original facts. User Hot Reload/movement/reconnect pending.

## Old Mines first objective — 2 December 2026

Final full suite:555/555 tests pass (2m25s), including the Old Mines entry regression.

Embedded entry evidence now admits original actionless e2m6/7dfd17 with an
explicit reviewed hidden monitor binding fae685. All runtime guards unchanged.
Real6eb8bb39 replay:231inputs, strict assets, original ZIP/hash preserved, PASS.
Checks111/116, visible original area10000/type32, pending600efc andfae685,
unchanged mission-state list, deaths and coordinates. No fabricated completion
of the destination, monitored mission or unrelated stamina objective.

Server/Inspect build successful. Both external smoke projects and all3 synthetic
scenarios pass. Evidence regeneration is byte-identical. Updated script inventory:
250scripts/93files; restoration index15611nodes/16806links/698findings (includes
previously added e2m7 areas from the latest refactor). Rendered marker remains
user-confirmation pending after Hot Reload + movement/reconnect.
Details: OLD_MINES_ENTRY.md; local fixture: old-mines-entry-source/entry.scenario.json.

## Observation-post upper console exit doors — 1 December 2026

Final532/532 tests pass (2m33s), including8ObservationPostDoorTests. They cover
exact captured94/event421, originalUpSeq28first,
three typed door28deltas and linked narrative property, durable world+controller,
pending q18/no camera replay or owner activation, idempotence and saved-press
movement recovery. Unpressed/source-changed/Disabled/Active-camera cases reject.
world.json and level_scripts.json stage failures leave runtime opening unapplied;
valid retry works. Existing TrySaveBatch is used before runtime49/28 publication.

Server/Inspect builds0warnings/errors. Both required smoke projects and all3
pinned synthetic scenarios pass. Real2740b32c/228inputs observation-door-source/
doors.scenario.json passes with strict assets, original ZIP/hash unchanged:
three is_openedTrue, narrative is_collectableTrue, controller doorOpenedTrue,
unchanged whole Missions, deaths and position, plus28/49. Audit250/92 and
index15599/16806/698 regenerated.

The input→controller link is explicitly reviewed reconstruction from exact real
console+q17 condition/user observation/original pure-resume branch; the original
console-template event emitter was not recovered. No general event broker,
camera sequence, forced progression, unrelated door opening or native patch
change is claimed. UserHotReload+movement/reconnect for real collider confirmation.
Details: OBSERVATION_POST_DOORS.md; evidence under observation-door-source/.

## User-confirmed core scenario and current ClientPatch diagnostics - 1 December 2026

User confirms pre-core wave damage/checkpoint return and then explicitly states
all works, task complete, keep debug build. No new gameplay changes or duplicate
server cinematic/event bridge were added after the reviewed core startup fix.
No new final-death recording supplied; prior server524/524 result remains valid.

Current Alicia.ClientPatch now contains unchanged passive diagnostic collector
and starts it after IL2CPP ready. cargo test --workspace:7passed; workspace
release build passed. Manager Build now stages current package (not retired
Patch Client); guarded Install after user closed game and CIM confirmed absence.
Client/dist/release ext hashE49DBA4A verified; normal3F3DD9AD backup verified.
version.dll/localization hooks/data/live saves unchanged. Fresh native capture
sees map01_lv006; old process-name lookup had missed the running game. Full
hashes/rollback: anchor-core-source/clientpatch-diagnostics.json. Debug stays
installed by explicit user decision; source/README/operating rules updated.

## Anchor core30462 owner initialization — 1 December 2026

Final524/524 tests pass (2m10s), including8AnchorCoreStartupTests: actual movement near captured target makes
only pinned owner30001Active with37, live visible core, UsedFalse and
TimeLineFinishedFalse; unchanged Missions, no24/46/111/131, script save and no
repeat37. Earlier/dead/off/hidden/Disabled/Used/changed-graph cases do not start.
This bounded entry deliberately supplies actual getEntityBool to the runtime
activation API; the old omitted provider would incorrectly choose UsedTrue.

Server/Inspect builds0warnings/errors. Both external smoke projects and all3
pinned synthetic scenarios pass. Real85c61512/226inputs core-startup.scenario.json
passes with strict asset matching and original ZIP/hash: Active3/flagsFalse,
whole Missions, hidden/dead state and final coordinates unchanged. No baseline
regeneration. Script audit250/92, index15599/16806/698 regenerated.

This is one reviewed SHA-bound missing startup producer, not a full wave graph
recovery or blanket actor-owner activation. Native model/hit confirmation still
requires user Hot Reload then movement/reconnect; already streamed target is
not proof of rendered model. No assistant gameplay/live-save/Core/App/client/
localization changes. Evidence/scope: ANCHOR_CORE_STARTUP.md, anchor-core-source/.

## Observation post switch barrier visibility — 1 December 2026

Final516/516 tests pass (2m14s), including11SourceBarrierOpeningTests. Exact real
108/20022/isDoneTrue replies49 with original UpSeq before source hide22; all six
owned targets hidden, unrelated21419 retained, no quest/dialog/travel effects,
no barrier deaths. Repeated update/reload is idempotent. SavedTrue movement
recovers visibility. False switch, Disabled owner, mud deaths alone and
callback/foreign-target/side-effect/cycle/dynamic-getter shapes reject. Ordinary
world I/O failure leaves runtime and saved bytes unchanged; valid retry opens.

Server/Inspect builds0warnings/errors. Both required external smoke projects and
all3 pinned synthetic scenarios pass. Script audit250/92; index15599/16806/698.
Fresh reportb50bea52 has227inputs673..899 with strict asset match. Raw replay
shows desired first divergence at710:49then22, exactly six source targets removed.
Original ZIP/hash unchanged. Initial scenario failure was ordered hidden-array
assertion: event710 must add six targets BEFORE later actual722 adds21329. The
assertion now follows original event chronology; no old stuck baseline rewritten.
Final strict-asset227-input scenario PASS. Results/evidence: switch-barrier-source/; SWITCH_BARRIER_OPENING.md.

This is a bounded source-derived visibility reconciliation, not original event
recovery/global scheduler. No header/start/dialog replay or core-death substitution.
Detached hidden-world commit precedes runtime22. Client collider confirmation
requires user Hot Reload then movement/reconnect. No live-save/Core/App/client/
localization edits or assistant gameplay/Hot Reload.

## Final-map e2m5 missing mission areas — 1 December 2026

Final505/505 tests pass (2m9s), including4FinalMapAreaTests. Both positive cases
failed before restoring the original area data. Actual production movement at
recorded689.9587/66.54141/140.93683 sends111q02Completed/q03Processing and keeps
next e72089d9 goal incomplete; save/reload preserves progress, no24/46. All19
ReachDestinationUIDs bind uniquely; original first box admits the captured point
and rejects spawn/outside height. Outside/nonleader movement leaves quests intact.

Server/Inspect builds0warnings/errors. Both external smoke projects and all3
pinned synthetic scenarios pass. Local final-map-source/first-marker.scenario.json
passes all229inputs of immutable report0d9073ef, hash unchanged. It explicitly
allows intended asset drift (one new21-area level-data file), asserts exact next
incomplete objective+side quest and unchanged final coordinates, requires111/116.
Existing sparse e2m5 export is retained; imported areas come from separately
hash-pinned gamedata/levelconfig source and all21IDs have no scene collisions.

Script audit:250scripts/92files; index15599nodes/16806links/698findings. Area
coverage is not whole-chain proof: later destruction/talk/bool/hidden goals and
client action writers/order need independent confirmation. No new quest route,
script/NPC wholesale import, live-save/Core/App/client/localization edits or
assistant gameplay/Hot Reload. User Hot Reload+re-enter first marker/reconnect;
no q02 rollback required. Details: FINAL_MAP_MISSION_AREAS.md.

## Blighted Path combat before departure — 1 December 2026

Final501/501 in-repo tests pass (2m14s), including all four focused cases.

Four BlightedPathOrderTests cover exact real315/event222 → mandatory q45,
three distinct87s (repeat does not count), q50 only after combat, actual103/88
arrival, explicit e2m5 next112 and real incomplete q02/10a6ec16, no e2m7,
no forced travel on kill, durable state and no duplicate reward across reload.
Other early and already-late stages/maps are not migrated by reconciliation.
Old server failed both route/order assertions; route alone exposed the wrong
e2m7 fallback. Original episode ref1000 map acceptance backs reviewed e2m5 edge.

Server/Inspect builds0warnings/errors. Both external smoke projects and all3
pinned synthetic scenarios pass. Real d33c1d44/227inputs strict-asset local
blighted-path-source/late-entry.scenario.json passes with immutable ZIP/hash.
It proves no fabricated kills or progress migration, while the production test
separately proves the corrected path from a pre-battle checkpoint. Audit/index
regenerated250scripts/91files and15578nodes/16806links/698findings.

User explicitly retains required combat and owns save rollback to q40 or earlier.
This reviewed local route/next edge is reconstruction from authored conditions,
original acceptance and user decision, not a recovered whole quest graph.
Five foreign hidden aliases remain unchanged under mission_e2m4 and unresolved.
No assistant live-save/Core/App/client/localization changes, Hot Reload or game
launch. Client verification after user rollback+Hot Reload remains pending.
Details: BLIGHTED_PATH_ORDER.md and blighted-path-source/.

## Research Center boss radio terminal → e2m4 — 1 December 2026

Final497/497 in-repo tests pass (2m30s), including8 ResearchBossCompletionTests.
Both positive production cases failed on the prior server. Final tests assert
actual87 q25→q26Processing→q26Completed, next112/116 HUD, incomplete415a1216,
no24/46/movement, durable mission state and once-only reward across reload/repeat.
Saved exact-q26 scene-load recovery does not replay q25 or q26Processing.
Wrong enemy, early/appended stage, wrong map and parallel-main rejection pass.

Server/Inspect builds0warnings/errors. Both required external E1m2/story smoke
projects pass; all3 pinned synthetic scenarios pass. Real233-input report285f2b48
passes research-boss-source/boss-transition.scenario.json with strict assets,
original ZIP/SHA unchanged. Desired assertions are e2m3Completed/e2m4Processing,
tracking, exact next incomplete objective+side quest, unchanged counted kills
and final coordinates. Old stuck packets/state are intentionally not baseline.
Script audit/index regenerated250/91 and15578/16806/698; capability status refresh
also reflects the already committed core refactor, not new executor changes here.

Reviewed terminal placement is reconstruction based on user next-HUD observation
and original NextMissions/nonblocking radio chain. Full-route reconstruction and
client radio/HUD confirmation are separate. User Hot Reload+reconnect pending;
no assistant gameplay/GM/live-save/Core/App/client/localization edits.
Details: RESEARCH_BOSS_COMPLETION.md; fresh source/hash/event evidence under
research-boss-source/. Current base was clean f6d7f97 Core Refactoring.

## Paid skill upgrade costs — 1 December 2026

Final471/471 tests pass without warnings/errors; both external smokes and three
pinned synthetic scenarios pass.17 CharacterSkillUpgradeTests cover captured
normal/ultimate3→4, source rank6 rare price/two-flower split, exact resource/gold
remainders, correlation/order, persistence/reload, each of inventory/wallet/world
write failures with prior-file rollback/retry, full prevalidation, foreign/type/
cap/cost-row/overflow guards and aggregate duplicate-item shortage. Initial15
regressions failed against the old unconditional increment. Intermediate469
suite passed; final471 includes direct45 routing and two additional cost cases.

Fresh real report301f9c6d/113209 is truncated but retains245 inputs929..1173,
including actual45 at1117/1128. Hash-pinned skill-costs.scenario.json passes the
unchanged ZIP with both ranks4, material374→298, gold986346→985732 and both
flower stores empty, plus101/70/84. Exact old unpaid output intentionally differs;
no recording or source prices were regenerated. Server/Inspect builds clean;
audit/index15578/16806/698 regenerated. No live-save/Core/client changes.
Ordinary multi-file I/O rollback is tested; abrupt-crash atomicity is not claimed.
User Hot Reload/actual material UI confirmation remains pending. Scope/limits:
CHARACTER_SKILL_COSTS.md, skill-upgrade-source/.

## Peripheral Park terminal dialogue → e2m3 — 1 December 2026

Full454/454 tests pass; both required external smokes and three pinned synthetic
scenarios pass. Nine PeripheralParkCompletionTests cover actual341/131-first473,
new mission/objective wire notifications, exact legacy88 recovery at current
position, next q1 incomplete/no24/46, mission reward once across repeat/reload,
earlier/parallel/wrong-map/unlisted/unfinished dialogue rejection and wrong actual
dialogue/map. Focused9 pass again after explicit HUD notification assertions.
Server/Inspect builds0warnings/errors; script audit/index15578/16806/698 regenerated.

Evidence is the fresh13:09 detailed dialogue log plus live state13:15 and original
typed JSON/tails; no new episode ZIP was available/exported for this boundary.
The production test request reproduces the15 decoded trunk fields, not a claimed
full session replay. Both positive cases failed before the correction. Reviewed
terminal metadata is catalog-SHA-bound and explicitly reconstructed from user
video observation plus original talk/next-mission facts. Legacy recovery never
publishes terminalProcessing/replays its dialogue. Source definitions remain.
User Hot Reload+reconnect/new HUD confirmation pending; no live-save/Core/client
changes or assistant gameplay/GM progression. See PERIPHERAL_PARK_COMPLETION.md.

## User-selected Rift rewards ×10 — 1 December 2026

Full445/445 tests pass; both required external smokes and three pinned scenarios
pass. Five focused DungeonRewardTests assert×10 grant/display/reload, durable
receipt/multiplier rollback, onceReward/repeated resource runs, legacy×1 receipts
and checked bundle/inventory overflow. Server/Inspect builds0warnings/errors;
audit/index regenerated15578/16806/698.

Both retained real reward and reward-ui scenarios pass with intended new totals
1301/177/70/50 from151/107/0/0 plus one×10 EXP payout. Original ZIP/hash/order
assertions preserved; expected amounts explicitly changed for user balance policy.
An initial strict attempt rejected asset drift: factory_interactives.json,
factory_scene_nodes.json and guides_catalog.json differ from these old captures.
Scenarios now explicitly allow those unrelated migrations; reward source tables
match. No record was regenerated and no live items were granted by the assistant.
User Hot Reload/new claim remains the actual client confirmation boundary.
See RIFT_REWARD_MULTIPLIER.md.

## Peripheral Park real death producer/reconnect — 1 December 2026

Full442/442 tests pass; both external smokes and three pinned scenarios pass.
Server/Inspect build0warnings/errors; script audit/index15578/16806/698 regenerated.
Sixteen new EnemyDeathPropertyTests cover actual87→32→49→116,1/4→2/4,
duplicate/reload/no dead spawn, fourth death then original q7_4 switch gate,
old false flags and saved true flags with missing mission progress, all guarded
negative shapes and failed script save. Two positive paths reproduced0 before
the producer; initial negative fixture snapshots included unrelated quest-sync
activation and were refined to call only the standalone service.

Real report0c5438ca/105145 is truncated to256 inputs, but retains BOTH kills
(events331/369, actors30038/30041). Local hash-pinned death-report.scenario.json
passes all256 inputs, requires q7Processing/root2, ownerActive3, true flags for
those two deaths and false flags for both survivors, plus32/49/116. Original
ZIP/hash retained; exact old0/4 comparison is intentionally disabled. No recording
was regenerated. Association of original declarations/ownership/quest predicates
is explicit bounded reconstruction, not recovered server graph; no general
KillSpecificEnemy historical credit added. User's combat confirms prior spawn
fix for these actors; final2/4 HUD awaits user Hot Reload+reconnect.
No assistant gameplay/GM/Hot Reload/live-save/Core/client changes.
Details: PERIPHERAL_PARK_ENEMIES.md, peripheral-park-source/death-report-evidence.json.

## Peripheral Park nested script requirements — 1 December 2026

Full426/426 tests pass; both external smokes and three pinned scenarios pass.
Server/Inspect build0warnings/errors. Four new focused cases reproduce missing
nested owner discovery before correction, then pass scene-load/transition/reload,
scene/stage/dedup guards and four property reports followed by pending q7_4 switch.
Focused suite passed again after explicit next-boundary assertions were added.
Real report6ac9f960 replay executes166 inputs; event49 now emits37/30003/Active3
while endpoint remains q7 Processing/0, original false death flags and position.
Exact historical comparison intentionally differs. Source hashes/native samples,
replay summary/local pinned scenario: peripheral-park-source/.
Script audit/index regenerated15578/16806/698. Client rendering/death-report
confirmation pending user Hot Reload+reconnect. No live-save/Core/client changes.
See PERIPHERAL_PARK_ENEMIES.md.

## BUILT GM full heal/revive and vertical command help — 1 December 2026

Userrequests all-owned heal/resurrection plus verticalhelp. heal/healall/revive now
full computedHP/SP1/deadfalse forowned+reserves, syncprofiles, savebefore87records,
then25RestReason2/currentPackedScripts/squad/ReviveChars for nativeactors. Onsavefail
restore runtime/profilefields andnopublish. No checkpoint/position/questreset/item
changes. Pendingload rejects; activeRift rejects because native25wouldclearencounter
actors and safeRiftrefresh is notimplemented. Legacyprologue/freeroamhelper untouched.
Help now onecommandperline withbriefusage, no one-linepipeoverflow; existingGUI
TextBlocksupportsnewlines withoutApp/Corechanges. Seven regressions (3aliases,
rollback,help,nativeorder/reserve/IDs/position/progress,loading/Riftguards); fixture
scripts initializedbeforecheckingpreservation. Final422/422fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
No liveGMexecution/saveedit. UserHotReload thenhelp andheal (orrevive). Actualclient
nativehealing/helplayoutconfirmationpending. Evidence docs/audits/GM_HEAL_AND_HELP.md.


## BUILT periodic114 warning deduplication — 1 December 2026

Userrequests spam114fix. Logging-only: first114persession warns with correct
CsSceneSetRepatriatePoint name, fields/hex and explicit suppression/unimplemented
notice; later114WARNs suppressed. AtomicConditionalWeakTable keyedby session avoids
retention. Otherunknowncommand warnings unchanged. Incomingfallbackuses directional
CmdIdHelper (oldambiguousenum namedit ScMissionFailed). Packetrecording/packetrows
remain; no114response/parser/gameplay/savechanges or Core/client changes.
Two tests pass20reports/onewarning/newsession/nooutgoing/noWorldmutation/otherunknowns.
Final415/415fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload. Do not claim114repatriation behavior is implemented. Normalpacket
snifferrows canstillshow; only repeatedconsoleWARNs removed. Evidence
REPATRIATE_LOGGING.md. Wallcollisionclientconfirmation remains pending separately.


## BUILT destructible-union bomb state producer — 1 December 2026

Userbombdoesnothing; fresh5303706f report/logs show84/default30203onlyACK56.
Original4291ab5952 template gates event on2bomb-countdown skillIDs; important saved
is_broken drives Animator onpropertychange/entitystart. q4requires30203/is_broken,
notdeath. Common exacttemplate/default handler validatescurrent/live/streamed,
ignoresreqprops, savesdetachedworldcandidate before runtime/28ClientOperatefalse,
correlated56 thenactualproperty/questeffects. Repeatresynconly, failwrite nomutation.
No32/entitykill/collisiondelete/questskip/bombgrant/live-save/Core/clientchanges.
Sevennewtests pass actualq4/repeat/reload/maliciousprops/othermap/negative/IOfailure.
Final413/413fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
Actualmodel/colliderconfirmationpending HotReload+reconnect+bomb.114periodicreturnpoint
spam remains separate. Actual332bombguidecompletion→movement→bombhits observed in
freshsession; camera-lockchain passed, not universalrenderingproof. Evidence
DESTRUCTIBLE_WALLS.md + destructible-wall-source/. Do not replace brokenanimatorstate
with genericdeath or hide the whole map geometry.


## BUILT fragile-wall BombTutor guide producer/recovery — 1 December 2026

Fresh65199313 nontruncated report:Research Center q4, owner100009Active/isDoneTrue,
no bombguide. Original owner locks move/action/camera, sends109/BombTutor then
isDoneTrue; only OnGuideGroupComplete(guide_group_start_bomb1) returns camera/input.
Original server-accepted guideasset a0cc2a4542 has one media step, Freeze/UnFreeze,
no start/finish conditions. Missing server accept producer reconstructed explicitly
in guides_catalog.ScriptEventTriggers; exactscene/script/event/Active owner+source
embeddedgraphSHA guards.109ACK before ScAcceptGuideGroup, sessionduplicateguard,
actualcompletion only (no guide/questskip/walldestroy/bombgrant). Required-guide sync
recovers from matching savedisDoneTrue on reconnect; completedguides never reopen.
New6tests pass producer/repeat/ACK/completion/persistence/recovery/negativepaths.
Final406/406fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
Core/client/native loader unchanged, no live-save edit or gameplay invocation.
UserHotReload+reconnect then close originaltutorial to drive source camera/control
release. Actualpopup/release confirmation pending; callback scheduler/otherguides
andunrelated114repatriate/100015warnings remain separate. Evidence BOMB_TUTORIAL_GUIDE.md
and bomb-tutorial-source/. Do not "fix" this by completing q4 or guide automatically.


## BUILT cross-map arrival protected from late source movement — 1 December 2026

Userreports airborne Research Center entry. Fresh95e2a1db nontruncated report proves
103event33 chooses correct387.54/96.6/296.26, PendingTeleporttrue; late82event34
replaces it with Quarry506.8242/138.37622/329.5373;88event43 then spawns/46teleports
at those wrong sourcecoordinates in targetmap. Samechain seen twice inlatest.log.
Shared82handler now ACK-only(ServerNotifyfalse/correlated23) whileloading: no player
transform/AOI/area/proximity effects. After88movement resumes. No guessedclamp,
towerchange, questreset, saveedit or Core/clientchange. Actual103→late82→88→82
regression checks preservedarrival/ACK/noeffects/target25+46/resumedmovement.
SpatialMechanism isolatedfixture corrected to completed-loadphase; initialfull
finds that one phaseassumption. Final400/400fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload thenrepeat actualQuarryentrance; reconnectalone mayretainpreviously
savedbadposition. No blanketmigrationof contaminatedcoordinates. Actualclientfix
pending; freshreport also has restorednewmissionserverstate, not universalHUDproof.
Evidence: docs/audits/SCENE_ARRIVAL_MOVEMENT.md + scene-arrival-source/recorded-race.json.


## BUILT Research Center arrival mission boundary and tower correction — 1 December 2026

Latest c188e343/215440 nontruncated report:map01_lv005 hero395.87064/95.66866/
295.18268, olde2m1/q002stillProcessing. Actual q20 map005condition completed but
catalog legacy order started appended q002(map003). Uservideo requires e2m1end→e2m2.
Hash-bound reviewed terminal evidence marksq20 completion boundary; exact mapgoal
still evaluated only on real88arrival. Existing sole-main legacyq002on targetmap
restores q20objective then normal condition/missionend, no fakeq002completion.
Earlier/parallel/wrongmap reject; obsoleteq002condition filtered. Source nextmission
linke2m2 preserved, normal notifications/rewards/track/reload idempotence retained.
Actionless source e2m2q0 entry proof extended with explicit reviewed hiddenq0_1
link (one authored hidden destination); q1main goalstarts, hidden realarea/radio
stillwaits. Original fullservergraph unknown; reviewed linkage labeledreconstruction,
not fullroute rewrite. Tower node33/actor950008 relocated fromfloating388.3352/
98.74/290.2348 tohero395.87064/95.66866/295.18268 grid396/295 viaexistingoptin.
Old savednodecorrected withsameIDs; othernodes/connections unchanged. No live-save
edits/GM/gameplay/client/Corechanges. Targeted15/15pass after obsoleteconditionguard
and assertionof actualhiddenactivation (area mayalreadycompleteit legitimately).
Final399/399fulltests pass,0warnings/errors; bothsmokes/3scenarios pass, Server/Inspectclean, audit/index15578/16806/698 anddiffclean.
UserHotReload+reconnect:checknewmissionHUDandgroundedtower; actualclientconfirmation
pending. Evidence docs/audits/RESEARCH_ARRIVAL.md + research-arrival-source/ and
sector-relay-source/research-arrival-report.json/research-entry-review.json.


## BUILT Quarry tower placement corrected to hero — 30 November 2026

User rejects earlier gate2 position (tower on high rock), explicitly requests hero
position in latest20eb0e38 report. Nontruncated report finalmap01_lv003 hero501.84677/
138.65918/326.0889; existing node31/actor950007 at497.17/138.87/332.35 grid497/332.
Preset anchor1555 offset corrected to(-7.32323,-0.21082,-3.2611), grid502/326.
This is user-directed reconstruction, not recovered originalserverposition.
Old EnsureSceneNodes intentionally preserved saved transforms, so config-only change
would not move node31. New opt-in ReconcilePlacement applies only to exact matching
InstKey/template/actor and immutable PowerGate20 (!CanDelete), recomputes grid+world
position/direction on existing instance. Defaultsfalse; other saved nodes untouched.
Normal bootstrap saves changed inventory before context; no live-save edits, ID
replacement, quest/inventory grants, connection reset or Core/client change.
Regression replays recorded old transform, verifies hero/world+grid/wire, stable
IDs, identical other nodes, save/reload/idempotence and unflagged preset preservation.
Prior targeted8/9 found only missing RECONSTRUCTION word in new provenance; restored
explicit label, no behavior change. Final393/393fulltests pass, bothsmokes/3scenarios pass, builds0warnings/errors; audit/index15578/16806/698 anddiffclean.
Bothsmokes/3scenarios andServer/Inspectbuild results recorded below; physical floor/
model alignment still requires userHotReload+reconnect. Standingnative untouched.
Evidence: docs/audits/sector-relay-source/quarry-position-correction.json and
SECTOR_RELAY_TOWER.md correction section. Earlier497.17/138.87/332.35 is superseded.


## BUILT all original Sector Relay Tower endpoints — 30 November 2026

User requests missing tower near Quarry→Research Center plus all maps. Fresh
cb4a2c2a truncated report ends map01_lv003495.6151/139.03848/329.93585 with only
old HubBase gate2; saved areaId301/q22 advanced also confirms scanner progression.
Original factoryPredefineData + specialPowerPole prove8endpoints/4reciprocalpairs
on5factorymaps, not towers on every scene. Restore-SectorRelays.cjs validates source
identity/reciprocalscene/unique int_teleport_zone peer and finite heading; preserves
prior approved HubBase gate2. Adds7missing power_gate_1/int_fac_power_gate_1 presets,
actor950004..950010. New positions are marked RECONSTRUCTION:12m inward+3m beside
source exit using outLinkDirection and nearby floor height. Exact original server
positions unavailable (also inspected originalconfig/five temporaryfactorystates).
Quarry gate2 actor950007 is497.17/138.87/332.35 near report. Common bootstrap/wire/AOI
already support definitions; no engine/Core/client/protocol changes. Stable existing
nodes preserved, no quests/items/tech/power/links granted or live saves edited.
Cross-scene power simulation remains unfinished; each model/floor alignment needs
actualclientverification. Sixnewtests cover5maps/all8nodes, wire/normalactorenter,
reload/traversal/IDs/preservedtower/noinventedpower. Targeted8/8pass. Initialfull391/
392 found one stale total-node assertion (home now has2gates): expected6/7→7/8 fixed.
Final full392/392pass,0warnings/errors (2m09s).
Bothsmokes/3scenarios pass; Server/Inspect0warnings/errors,audit/index15578/16806/698.
Standing enemy native target unchanged. HotReload+reconnect materializes new current
scene nodes; user should check physical placement before treating it as video-exact.
Evidence: docs/audits/SECTOR_RELAY_TOWER.md + sector-relay-source/all-map-*.json.


## BUILT Sector Scanner activation and saved scene areas — 30 November 2026

Fresh45b727d4 report (truncated) +84/20031/unlock logs prove Quarry scanner
was ACK-only:39 absent and q22/404ba8a7 remained0. Exact original tail1117
restores literal map01_lv003/areaId301 parameters omitted from catalog; embedded
hash-bound evidence generated by Restore-SceneAreaConditions, no catalog rewrite.
Common int_factory_area_unlocker/unlock handler uses authored area_id+SceneAreaTable,
current scene/live streamed actor; request props ignored. Saves new nullable world
UnlockedSceneAreas before39/correlated56; IOfailure rolls back and publishes no39.
Repeated unlock resends39, no duplicate progress/resources. Known areas merge into
20/25/39 from source table; introductory areas unchanged, later divisions never
open from map presence. Real persisted-area quest evaluator also runs at normal
active-requirements sync. No invented scanner bool, quest skip or live-save edits.
Six new tests cover all4original scanners, save/reload/travel/repeat, forged props,
wrongevent/foreign/dead/hidden/failedsave and exact condition scene+area.386/386full,
both smokes,3scenarios pass; Server/Inspect0warnings/errors, audit/index refreshed
15578/16806/698,diffclean. Existing Core/client unchanged; standing enemy native
target restored. User HotReload+reconnect then F scanner. Actual animation/model,
construction UI and live quest progression confirmation pending; bandwidth/power
and full interactive graph scheduling are not newly validated by these tests.
Evidence: docs/audits/SECTOR_SCANNER.md + sector-scanner-source/.


## DEPLOYED PRTS Collection / Intel / Media archive — 30 November 2026

User requests archive restoration while continuing leveling. Original UI exists;
missing server bitset/reading producers. Source61entries(51text/8docs/2media),37groups,
15terminaltabIDs,41actorprtsbindings. Current saved8/9/10/11absent despite collected
world actors. Server loads original prts_collect/first_lv/terminal_content namespaces.
Normal login before165 and real collected narrative84 derive entry8/unread9 and
parent10 from source actor prts_id; cross-map historical collected actors recovered.
Never opens from map presence, quest position or arbitrary grants. Read442 clears
only known unlocked unread9;443 records original unique tab11 and only explicit
PrtsReading.prtsId link (unknown targets rejected). New unread added only with new
entry; read/history survives reload. IOfailure rolls back bitsets/no success packets;
existing11retries linked unlock. Literal UnlockPrts action emits/merges/applies
original ID effects; dynamic forms block and unknown IDs rejected. Source native
UnlockPrts242F820/PRTSSystem22E6E20/22E6D60 confirms string IDs/cache kinds. No full
historical mission-graph replay;20unbound-entry unlock producers remain partial.
Texts/radio/images are original client data; no new client DLL or localization edits.
7new tests: real84/442record+bothmedia, parents/read/retry/reload, crossmap collected
vsuncollected, original443tab+linkedIntel+unrelated rejection, mergedliteralgraph,
61numeric/groupbindings and entry/read/terminalIOfailure rollback. Initialfull379/380
caught missing StrIdNumTable guard in partial-assets synthetic audit; corrected.
Completedfull380/380pass (6MSBuild copy-retry warnings from earlier testhost overlap,
not compiler warnings), both smokes,3scenarios pass. Server/Inspect clean, audit/index
15578/16806/698 refreshed,diffclean. Standingenemy native target restored. No live
saves edited/gameplay invoked. Core adds CsPrtsMarkRead442/CsPrtsMarkTerminalRead443;
User closed Alicia; process absence verified. Rebuilt Alicia.slnx Debug successfully,
0warnings/0errors. GUI/server Core match built SHA
8A6F2545EF9210F848544AB6CF1B23EE333AE037863E2FC723B34A189EFA6FC9.
Client diagnostic DLL remains A751B694... and standing enemy targets unchanged.
No gameplay/client launch or live-save edits. User launches Alicia normally, then
reconnects game and inspects3panels/read/play. Actual client rendering/radio
confirmation remains pending.
Evidence: docs/audits/PRTS_ARCHIVE.md + prts-source/. Prior boss/gear changes retained.


## CORRECTED Boss retry recovery for prepared Active owner — 30 November 2026

User confirms previous boss-barrier fix DID NOT help. Fresh170803/session71fd3004
report (truncated) proves HotReload19:04:22, login25at19:05:55 owner10Active3,
InitialStartExecuted=false/started=false, timelineTrue/fightFalse, wall1560True,
player478.66278/123.43754/318.93466 outside StartShape. No restoration log. Previous
Enabled-only retry admission omitted prepared Active, which is not actual Started.
Recovery now admits Enabled or prepared Active with unchanged outside/unstarted,
source-defeat-opening/Start-only-closing/sourcefalse/foreignownership proofs. Started
Active, inside, unknown and unproven owners still retainwalls. No fakeEnd/questskip,
scriptreset, bosskill/respawn/HPreset, live-save edit or client changes. Two added
cases exercise actual ordinary preparation at fresh coordinates and prepared Active
runtime. Existing progressed-not-started expectation corrected, startedActive guard
retained. First full run interrupted without summary on user continuation; completed
rerun373/373passes. Both externalsmokes and3pinned scenarios pass; Server/Inspect
zero warnings/errors, audit/index15578/16806/698 and diffclean. Core still matches
GUI022AC797..., standing diagnostics preserved. Source update built for userHotReload
and reconnect; actualclient retry confirmation still pending. Earlier FIXED heading
below describes the insufficient first patch, not user-confirmed resolution.
Evidence: docs/audits/BOSS_RETRY.md + boss-retry-source/active-retry-report.json.


## FIXED Quarry squad-defeat walls and old retry access — 30 November 2026

User dies at Landbreaker, returns to camp and finds closed entrance. Fresh164147/
5c2c0ff0 report is truncated65..292: death itself NOT retained. Current state q16,
owner10Enabled2/timelineCompleteTrue/fightCompleteFalse, walls1560/1561True and
outside StartShape. Original10 death19->22 OR(allSquadDead25,boss1557)->23/24 opens
walls. Server lacked GetCurSquadAllDead and actual character death event producer.
StateContext now queries selected team/dead flags, excludes reserves; empty/unknown
membership/state blocks. First real KillChar transition emits source OnAnyEntityDie
after dead state update and applies/persists effects. Last dead member opens walls,
partial losses do not. Character entity kind prevents false equality with a same-
number level logicId.119 healing/presentation/checkpoint unchanged; no fakeEnd,
questcompletion, bosskill, enemyrespawn/HPreset or kill-history wipe.
Old stale override recovery extends PreStartBattleBarriers only for Enabled,
unstarted,outside source-proven retry: real allDead opening chain (direct/left
short-circuitOR), literalfalse exact battle walls, Start-only literal closing
writers, original End opening/sourcefalse and no foreignreferences. Unknown/
dynamic/duplicate proof nodes reject; active/inside/started/nonproven retainwalls.
Preserve timelineTrue and q16; ordinary preparation persists corrected wall props.
371/371 full tests pass; final conservative predicate restriction followed by18/18
battle-boundary tests, both smokes and3pinned scenarios pass on final source.
Tests actual3KillChar/119/save, reservealive, no bossdeath/questskip; normal reload
both firstentry and timeline-seen retry; negativeownership/proof/active/inside/
started/unknown-state and entity-kind collision. Builds zero warnings/errors.
Audit/index refreshed15578/16806/698; diffclean. Core matches installed022AC797...,
client/diagnostic loader untouched, standing enemy target preserved. UserHotReload
and reconnect then walk into arena and retry fight; actualclient confirmation
pending. Full authoritative encounter reset/AI/HP/callback scheduler remain separate.
Evidence: docs/audits/BOSS_RETRY.md + boss-retry-source/.


## FIXED Equipment UI slots and legacy bindings — 30 November 2026

User screenshot shows armor in Gloves. Fresh nontruncated162450/session51d9533e
report and current inventory: owned gloves1/3 Slot8, armor2 Slot0, armor4/5 Slot9.
Original UI Hand0/Body1/Kit2/3 differs from native/source PartTypeBody0/Hand1/EDC2
and Item.showingType8/9. Grant stored showingType; craft overwrote with partType;
EquipGear treated0 as unspecified and used saved slot instead of requested slot.
EquipmentSlots now separates identities for grants/craft/compatibility. EquipGear
honors requested slot, validates type (0 is Gloves), moves Kits across2/3 or owners
by removing previous slot/item binding; preserves displaced items and suit counts.
51 validates real character/original minWearLv. Normal-login reconciliation before
100/60 repairs known legacy slots, preserves instanceIDs/attributes/locks/new flags,
reserves valid bindings and returns conflicting extra pieces to gear depot, keeping
all items. Unknown/unsupported parts unchanged. Generic LoadFromSave stays faithful.
Native287C7E0/287E980 confirms90 oldowner removal searches map by equipmentID, so
same-owner Kit moves need no new Core fields. Lua paper stats calculate real instance
modifiers on client; no speculative double addition to server attributes. Complete
authoritative battle modifiers/passives/gear enhancement remain separate boundaries.
11new tests including2real login handshakes, saved migration/idempotence, threegrant
categories, real51 minimumlevel/slot cases, twoKit moves/suits/conflict preservation.
361/361full tests, bothsmokes and3pinned scenarios pass. Server/Inspect zero warnings,
audit/index refreshed15578/16806/698, diffclean. Core remains installed022AC797...;
no GUI/game closure or client replacement. Standing native enemy target restored.
UserHotReload/reconnect then inspect Armor/Gloves and operate bothKit slots. Actual
new client screenshot/click confirmation pending; no live-save editing or gameplay.
Current session also shows previous AutoFill upgrade packets succeeded: Pelica30,
Endmin25; Source remains explicitly deferred. Evidence/native/source/report hashes:
docs/audits/EQUIPMENT_SLOTS.md + equipment-slots-source/.


## FIXED Character stage1 Auto Fill zero-count rows — 30 November 2026

User reports20..30 upgrade rejected despite available new-family materials; Source
still does not click and user explicitly postpones it. Do not continue Source fixes
or claim its navigation user-confirmed. Current original client/diagnostics retained.
Fresh nontruncated9e03abcf report161426 and current detailed log show Chen obj3
break42/seq32->stage1, then41seq33/34/65bytes:2_2=0,2_1=166,2_3=0. Both rejected
error4 before spending. Original client includes unselected omitted-count zero rows.
HandleCharLevelUp now validates original ID/stage/exp, ignores valid zero rows in
aggregation/consumption, requires at least1positive row. Negative/unknown/wrongstage
(including zero), overflow, aggregate count and gold validation stay atomic. No grant,
resource migration, promotion bypass, live-save edits, Core/client change or restart.
Exact request tests20->30 spend166of246 and1474gold; belowcap12->21/3EXP/107gold.
Verify notifications/UpSeq33/saved profile/inventory/wallet, absent unused card keys;
4negative variants unchanged. All8 character tests,350/350full tests, both external
smokes and3pinned scenarios pass. Server/Inspect zero warnings/errors; audit/index
refreshed15578/16806/698; diffcheck clean. BuiltCore matches installedAppCore
022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
User HotReload/reconnect then retry actual upgrade. Actual client confirmation
pending. Source is DEFERRED after user failure report; wiki292->167 read flow seen
in fresh session but does not prove Source navigation. Evidence/source/ZIP hash:
docs/audits/CHARACTER_AUTOFILL.md + character-autofill-source/.


## DEPLOYED Item Source navigation and owned-item encyclopedia — 30 November 2026

User requests Source/database clicks on Glowderma card. Current save has no Wiki2
or UnreadWiki3; latest.log lacks291/292, so exact native click error not captured.
Original Lua disables gather Source when empty mapId; gather_001 original empty,
shared by6WesternWildlands mushrooms/seeds. WikiCtrl rejects status0; native
22EDFE0 confirms unlocked/unread sets. Original wiki_id namespace maps Glowderma11.
Server now loads original item-bound wiki map, derives Wiki2/UnreadWiki3 from real
FoundItem1 after owned-inventory reconciliation, preserves historical/read state,
saves additions atomically/rolls back IOfailure. Actual291 validates known discovered
item;292 clears only unlocked unread, dedupes and persists. No grants/quest skips,
all-entry unlock or direct live-save edits. Enemy/tutorial unlock and pins separate.
Source requires client change: separate metadata/ABI-guarded ItemSources hook on
ItemObtainWayData.get_mapId; original-first empty gather_001 ONLY gets original west
HubBase camp_lv001_61 as REGIONAL map landmark. Explicit UI reconstruction, not
recovered original mapId or exact spawn of all6items. Other/authored/null/error
results preserved; original HasMarkIcon/cinematic/dungeon restrictions remain.
No teleport/markunlock/Lua injection/table-memory edits/localization changes.
344/344 .NET tests (3new),5/5Rust tests, both smokes and3pinned scenarios pass.
Existing guide TCP assertion now selects FoundItem166 by type because wiki166
notifications legitimately accompany it; initial full run caught that old assumption.
Server/Inspect zero warnings/errors; normal and diagnostic Rust release builds pass.
Audit/index refreshed (15578nodes/16806links/698findings), both repo diff checks pass.
User closed Alicia and game. Verified both absent; rebuilt Alicia.slnx Debug:
0warnings/0errors. Installed diagnostic-enabled client through guarded installer,
readback SHA A751B69432AA69E6D9104FD5F6366C4A8D5C593204C86074C7B4A85940435143.
GUI Core matches built Core SHA022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
DynamicServerManager selects rebuilt src/Alicia.Server/bin/Debug/net11.0 server.
Original108578251C20 rollback preserved; previous794EDC...diagnostic DLL + old
installation manifest backed up separately in %APPDATA%/Alicia/native_diagnostics/
before-item-source-20261130-181104. Localization dictionary/config hashes unchanged.
Standing enemy snapshot target preserved. Normal native release SHA38FE2746DD7B0F512CE0B2FDE52228CD47D1B82D2147CBB8A03495D3B599AB2E
remains built; Client uses diagnostic variant above. No launch/gameplay/HotReload
or live-save edit. User starts Alicia + game normally, then checks Glowderma Source
and wiki icon; actual UI rendering/navigation confirmation remains PENDING. Regional
Source link is explicit reconstruction, not an exact gatherable tracker. Details:
docs/audits/ITEM_SOURCE_NAVIGATION.md + item-source-navigation-source/.


## FIXED Overworld revival scene/script presentation recovery — 30 November 2026

User reports mechanism disappearing after full squad defeat; asks about stronger
reset. Reports153807/153915 share f3e002df, both truncated33..283 and257..489,
together retain deaths88/124/179 and119revival188/UpSeq125. Checkpoint move from
490.32916/117.9065/287.4533 to428.37/120.68/421.19; old packets87/25reason1(no
LevelScripts,charsonly)/30/21charsonly. Final owner12Active3/stage0, lifters1552/1553
and switches1267/1268 serverstreamed/alive despite clientabsence. Native22A6810
applies suppliedscripts then2691950queues local Enabled→Active recovery;26900B0/
268FE10cache/reactivate originalactiveIDs. Exact failed modelcallback remains
unknown; packet omission/stale serverpresentation membership are observable.
Revival25 and rest25 now include saved PackedLevelScripts.119 invalidates only
transient interactivepresentation22before25, re-evaluates checkpointAOI and re-enters
eligible surviving interactives21after25/30, preserving sourceIDs/transforms and
savedprops. Enemy/NPC membership not invalidated; ordinary AOIchange atcheckpoint
still applies. No globalStart/Active replay, fakeEnd, quest skip, death/Hide/reveal
wipe, enemyrespawn/HPreset or livefileedit. Existingcheckpoint and50%ratio unchanged.
341/341 fulltests (3new), both externalsmokes and threepinnedscenarios pass.
Two-map/repeated119tests check25scripts,22→25→30→21order, props/dead/hidden, no
37restart/quest/TP, stable savedstate and no duplicate nextAOIenter. Separate live
enemy/NPC membership invariant. Server/Inspectclean; audit/index refreshed,diffclean.
Core source/schema unchanged (App26B4A012...), GUIclosure unnecessary. Nativeenemy
target restored, collector/loaderpreserved. UserHotReload/reconnect then die/revive
and inspect/operate platform; actualclient repeateddeath/modelconfirmation pending.
Source/native/report hashes: audits/REVIVAL_SCENE_RECOVERY.md + revival-scene-source/.
Full encounter retry/cross-scene checkpoint travel/generalNPCreset remain separate.


## FIXED Quarry premature battle entrance barrier — 30 November 2026

Fresh nontruncated152012/session8cea16ef report: map01_lv003479.349/123.31/317.375,
e2m1_q#15, battle wall1560 savedtrue; nearby50006/q19 is a different questlock.
Owner10Active3, timelineComplete/fightCompletefalse. SourceStartShape30m center
484.77/117.93087/281.03; player~37m away, inside105m/75m ActiveShapes. Legacy
server executed OnScriptStart on activation and closed1560/1561 before the smaller
native start zone. CentralStart guard now uses bound leader position/all startup
entry paths; missingposition defers spatial Start. Active-only mechanisms preserved.
AlreadyActive pendingStart executesonce when entering originalStartShape, through
normal movement effects, no Active replay. Source-false old battle walls reproject
at normal scene preparation only outside/unstarted/initial-public-property owner,
literal reachable Start-on/End-off + no other graph references. Unknown/malformed/
external/bounded evidence retainswalls; planbeforemutation. Progressed/started/
inside cases and unrelatedquestlocks remain. No fakeEnd, questcompletion, bosskill,
respawn, actorReveal cleanup or livesavefile edit. SourcecallbackShow1557/AI/death/
GetCurSquadAllDead remain partialserver boundaries; originalclient owns cutscene.
Final338/338 full tests (8new cases), both external smokes and three pinned
scenarios pass. Tests exact54/107preparation only, actualstart/walls + original
clientcutscene/callbackboundaries, no repeat, normal preparation/persisted old
wall repair and unchanged q15/timeline/position, negativeguard/idempotence.
Server/Inspect buildclean, audit/index refreshed, diffclean. Coreunchanged; standing
native enemy target remains installed; noGUIclosure. UserHotReload/reconnect and
walk toward sound, then confirm cutscene/nextstage; actualclient result pending.
Evidence: audits/QUARRY_BATTLE_START.md and quarry-battle-start-source/.
Switch appearance confirmed earlier; stable switch-motion check remains separate.


## FIXED Quarry switch property-feedback loop — 30 November 2026

User confirms switch/platform appearance after spatial-owner fix, but interaction
loops continuously. Fresh150219/session6c133b48 report is truncated257..495,
164command94/zero104. Retained292 is580.is_on=true; old response28ACK+four28
mechanism corrections+49stage. Header short-name collision treated ScriptEvent
_propertyKey=stage as an entity is_on subscriber, and unparsed blackboard list as
wildcard. This reset switches/floors at old stage, then changedstage; native client
replied again. Header values also incorrectly coerced integer stage to bool.
Match separate script/entity owner, actual key and resolved actor/list. Unknown
lists block, never wildcard. Preserve scalar header value type. Typed same-value
sets do not generate new public script effects;94 unchanged fields ACK-only with
originalUpSeq/ClientOperate=true. Native22A7170+Proto metadata confirms that flag
is skipped on client; keep authoritative changed correctionsfalse. Publish only
actual changed interactive values; persist changed script properties separately.
Foreign-scene94 ACK-only, no same-number currentactor mutation. No per-switch
cooldown/inputlock/forcedfloor/timer or live-save reset. Full callback/nested/old-
value/property event scheduling remains partial; client owns stagecallback/motion.
QuarrySwitchFeedbackTests use exact retained94 and original stage callback to model
both directions and prove finite convergence, duplicateACKonly, unrelatedowner12,
typed/key/list isolation, savedstage/noquest/noTP. Initial full329/330 had5s travel
TCPtimeout; that test passes alone, repeated fullwithout parallelbuild330/330pass.
Both external smokes and three pinned scenarios pass; Server/Inspect clean.
Script audit/index refreshed, diff clean; standing native enemy target restored,
collector/loader intact. Core source/schema unchanged; no GUI closure needed.
User Hot Reload/reconnect, press once and wait for platforms; stable original-
client switch response/animation still pending. Appearance is confirmed, not full
interaction. Evidence audits/QUARRY_SWITCH_FEEDBACK.md + quarry-switch-feedback-source/.


## FIXED Quarry switch/stone-platform spatial owner activation — 30 November 2026

Fresh report143933/sessionab1c3eb6 ends at map01_lv003352.276/118.508/271.301.
Switch580/588 and lifters1549/1551 are alive/defaultHidefalse/streamed, but original
owner11 remains Enabled2. Its source40m StartShape contains the player; graph has
OnScriptActive, no OnScriptStart. Native CollectInteractiveSpawnData2659200 gates
owned actor start via AllowEntityToStart268FC10, permits runtime6/7. Thus server
streamed is not proof of visible model initialization. Collision is static separate
source content. Spatial activation incorrectly required rootOnScriptStart while
the nonspatial activation path excludes scripts with shapes. Fallback to root
OnScriptActive now preserves spatial/quest/Disabled/phase/dialog/root guards;
OnScriptStart-present scripts still use their own start guard. No forcedglobal
activation/show, source template/position/collision edit, quest skip or save edit.
Source inventory30Active-only spatial graphs, not a claim every branch restored.
SetTargetPropertyInt now supports only literal local target/single-key/literal
integer, dynamic/nested forms block. Original11 stage0/1 restore branches publish
and persist current_floor/is_on; client owns motion/UI/timing. General callbacks
and chained property-event scheduling remain separate partial limits.
Final328/328 full tests (5new), both external smokes and three pinned scenarios
pass. Includes actual production leader-move37-before28/persistence/noquest/noTP,
range/Disabled/quest guards, stage0/1 and reload, unsupported integer forms.
Server/Inspect builds clean; audit/index refreshed; standing native enemy target
restored, loader intact. Core source/schema unchanged; no GUI closure needed.
User Hot Reload/reconnect and walk slightly near switch580 to trigger proximity;
actual original-client model/switch response/moving-platform confirmation pending.
Evidence: audits/QUARRY_SPATIAL_MECHANISM.md and quarry-mechanism-source/.
Previous TP and Sector Relay client confirmations remain separate/pending.


## FIXED Tele-Protocol Point activation and map availability — 30 November 2026

Fresh report142336/session6700246d event162/84/seq98 activates Quarry514;
server saved is_enabled/checkpoint and sent28/56, but never45. Source mapctrl
requires Campfire marker Active2; default Inactive1 only offers Track. Native
enums confirm states and TeleportReason.Map0. Original TeleportToEntity23E9D50
uses destination level/entity data + authored position/rotation properties,
not destination AOI. Actual living/streamed int_campfire activate now sends45
with original static marker2, not request mark_id; other events/dead/not-visible
reject. Login44 derives old openings from per-scene is_enabled including foreign
maps, without save migration or automatic activation. Client101 cannot unlock or
undo authoritative activation. All14 original Campfire mark bindings on5maps
covered; no invented marks for map7/unnamed source actors lacking table entries.
323/323 full tests (7new), both external smokes and three pinned scenarios pass.
Includes exact report84 body, saved legacy opening across map login, all14bindings,
forged request mark_id, invalid activation and local/cross-map Map0 request path.
Existing103/46 and24→88→25 lifecycle preserved; no live save edit/quest credit.
Server/Inspect build clean; audit/index refreshed; native enemy target restored.
No Core source/schema changes. App Core SHA26B4A012... remains installed. Current
build Core SHA411F06FB... differs only in AssemblyInformationalVersion (Git revision
53b49ecb→55c0a806); PE comparison confirms identical type/method signatures, method
IL and other custom attributes. No GUI replacement/closure required for this fix.
User Hot Reload/reconnect then inspect Teleport button and actual arrival; client
appearance/interactive trip confirmation pending. Evidence: audits/TELEPORT_POINTS.md
and teleport-point-source/. Sector Relay Tower client appearance still unconfirmed.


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

Baseline 237/237, final 241/241 with four new production and transport cases. Full Debug solution built with zero warnings and errors. Both external smoke projects, the three pinned scenarios and git diff --check passed. Receipt retries, partial-cycle and in-flight reload, failed persistence, a closed belt loop and region boundaries are covered. Original-client UI, timing and port orientation await user verification. See [FACTORY_PRODUCTION.md](../audits/FACTORY_PRODUCTION.md) for the implementation audit, reconstruction choices and outstanding machine types.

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
