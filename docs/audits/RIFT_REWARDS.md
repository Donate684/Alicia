# Finite combat Rift rewards and HUD investigation

Balance update1December2026: user requested×10 for new Rift payouts. Original
bundle counts below are historical source values; actual new grants now multiply
them by10. Receipts store their multiplier, legacy receipts retain×1 with no
top-up/regrant. See RIFT_REWARD_MULTIPLIER.md for scope and validation.

SUPERSEDED UI packet interpretation: RIFT_REWARD_UI.md establishes260/261, not
the263/264 sequence described in this first implementation. Item grant/receipt
tests alone did not establish client reward-pack display. Use current contract.

30 November 2026 (report filename uses UTC29Nov22:05). User completed the EXP
Rift, reward button sent unhandled374. User separately hypothesized a missing
sidebar dungeon-progress quest and explicitly did not assert that it exists.

Fresh report220507/session8bbc3df0f60441c2a02f5d0da5ed91ff, SHA256
FFB8EE3D7B9203B2DD4DCB7FB196805CDCA03BD5C6BDC3360722A114C8FDAFCE.
229 retained inputs. Final dead set contains every15 authored enemies owned by
the unique selected EXP combat script2; old run Failed=false/no completion/pass.
Client emitted repeated374 dungeon_id=dung01_exp01 with no handler/response.

## Implemented scope and reconstruction

ReconcileDungeonSuccess uses the existing exact-template/level combat resolver.
Only a unique finite authored combat owner with a nonempty list and real persisted
deaths for ALL owned enemies can complete. It runs after actual monster deaths,
scene-load reconciliation and reward requests (allowing this already-finished
run to recover through ordinary events). Records Completed and passed ID, sends
original305 and309true. This finite-enemy completion rule is reconstruction, not
recovered original server victory logic. Puzzle/dynamic/unresolved compositions
remain unsupported; entry/exit/client374 alone are never victory.

374 validates loaded matching run/not failed/not pending, known dungeon/type,
known fixed reward bundles/items and actual completion. Uses DungeonTable rewardId
and DungeonTypeTable.onceReward. No random reward distribution is invented;
missing/empty fixed rewards reject. EXP reward_dung_exp_20 has115item_expcard_1,
7item_expcard_2_1,7item_expcard_2_2,5item_expcard_2_3. Normal inventory routing
puts these valuable materials into SpecialItems, not physical bag/phantom copies.

Original RewardSourceType native enum Dungeon=6 (retained reward-enum-symbols.log).
Packet order263(source6,dungeonID)→101inventorydelta→264 forms a real reward pack;
then308 with requestUpSeq/dungeonID/isPass/leaveTs opens original Lua popup.
Native Handle_DungeonReward260F2C0 routes ID/timestamp to popup; original
RewardsPopUpForDungeon Lua reads latest inventory reward pack sourceDungeon.
Its leave countdown AUTOMATICALLY invokes LeaveDungeon, unlike failure toast.
Use now+60seconds as an explicit bounded review policy, not recovered original
duration. Original popup lets player exit/restart sooner. No server timer invented.

## Durable idempotence

Persist run claim key BEFORE grant. Resource keys identify one run using recorded
clock/random; onceReward keys identify dungeon. Item grant and receipt commit
atomically together in inventory.json (optional DungeonRewardClaims). Only after
successful persistence emit reward pack/success. Save failure restores in-memory
inventory and sends error; TrySave APIs expose failure rather than falsely ACK.
Cross-file crash after item receipt but before RewardClaimed survives retry using
inventory receipt: no duplicate grant. Repeated374 returns308 only, same timestamp.
Explicit restart clears run completion/claim key; resource earns a new claim,
onceReward uses persistent per-dungeon receipt. Failed/currently incomplete requests
cannot claim. Completed/RewardClaimed/leaveTs are reflected in Dungeon11 on reload.
This does not make all player files one transaction or repair arbitrary external
inventory/run rollback combinations. No player save edits, GM grant or gameplay.

## Sidebar investigation / remaining limitations

MissionHud listens to ordinary mission/quest/objective/track events. MainHUD has
dungeon-info and leave controls. DungeonToast listens to start307 and outcome309;
its completion state is a transient toast, not an X/Y kill objective. Authored
dg010 graphs have room groups/door triggers, developer toasts, elite guide and
challenge-start flag; no separate authored X/Y mission was found. This search is
NOT proof the entire alpha has no dungeon HUD. Do not fabricate a mission or
claim a repaired counter. Current implemented outcome notification is309true.
Start307 schema exists but actual producer/timer remains unfinished.

Following side mission gpl_e1m4 has CheckCostStamina. Original managed reference
1002/condition11219571 is comparerGreaterEqual3/progress1, confirmed native fields
and enum. Current catalog omits that payload. Unlimited stamina is user policy;
this change does not fabricate spending, complete that quest or change catalog.
Cost-event reconstruction and its HUD placement remain separate work; reward
claim is not silently equated with arbitrary mission completion.

## Verification

235tests pass,2new reward integration tests: all-deaths prerequisite/one survivor,
wrongrun/failed rejection, originalpack order/source6/308UpSeq, exact4bundles,
duplicate/cross-file receipt recovery, resource repeat-run vs onceReward, injected
inventory disk failure→no grant/no success→valid retry. Server/Inspect clean;
both external smokes and3pinned synthetic scenarios pass; audits/index regenerated.
Core was not modified this phase; appCore hashes remain equal. GUI close/rebuild
not needed. Native diagnostic targets restored; collector DLL unchanged.

Real229input replay0handlererrors,Completed/RewardClaimedtrue,one inventory receipt.
First374(event713) emits4frames263/101/264/308; retries one308each. EXP final counts
266/114/7/5 (includes preexisting151/107/0/0) verify one reward. Local hash-pinned
rift-source/rift-reward.scenario.json checks corrected endpoint/output. Outcome
effects differ intentionally from old unhandled baseline. Client popup/leave/restart
still requires userHotReload/reconnect/claim; no assistant live-confirmation claim.
