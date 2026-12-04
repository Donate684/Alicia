# RESTORED: Basic FAC research lifecycle — 30 November 2026

Fresh report `episode-20261130-122828-926-45b44bc10b374198a0ae5711ab841bda.zip`,
SHA256 `4CDDB28BA39CDEAEB3C7B1C94BA20946B2029AFF784E452D8B6E2D4B9851D77D`,
session45b44bc10b374198a0ae5711ab841bda, has original player-placed miner_1 nodes19
and21 on map01_lv001, grid(-72,68)/(-85,60). Current quest d0d92a/156725d3 is
CheckUnlockTech(PropertyKey=tech_tundra_1_basic_1). Report is truncated: do not
invent missing commands. Screenshot shows Basic FAC criterion0/2 and powder26/25.

## Evidence

FactorySTTree.facSTTNodeTable has31regular nodes and one separate special node.
Basic action501 names item_bp_power_pole_1; condition504 names miner_1/count2.
Cost25item_crystal_powder; positive rewards10item_port_power_pole_1 and30item_diamond.
Zero-count blueprint reward is the UI's unlock display, not an additional item grant.
Perlica stt.rs is useful comparison: it counts placed templates and grants a blueprint
from501, but its unknown predicates default(0,0), other actions are ignored and
prerequisite layer validation is absent. Those shortcuts were not copied.

Original FacTechTreeCtrl._RefreshConditions reads GetConditionProgress/TotalProgress;
_RefreshUnlockButton uses GetConditionIsCompleted, layer and pre-node guards.
Native2898B70 returnsfalse when the node/condition is absent. Native2898970 explicitly
compares current>=total for504/511. Native2899680 regards state0 as locked; nonzero
is unlocked. Native28991F0 requires all nodes in the preceding layer unlocked.
Native289A640 copies condition state/maps and detects state transition for unlock UI.
Proto source:211 contains node_id/string1;204 contains repeatedSCD_FACTORY_STT_NODE1;
node has id1/state2/values3/flags4. Retained code windows and source hashes are in
technology-source/manifest.json. CheckInPowerMinerCount returns6010, NOT504; its name
must not be used to invent a power requirement for this technology.

## Implementation and limits

Previously200.Stt was empty and211/CheckUnlockTech had no producer. Full200 now
projects only the32known table IDs, actual saved unlock state and condition maps.
504counts distinct actual player-placed matching templates in known factory scenes,
excluding virtual/preplaced/repair nodes and inventory beacons. This interpretation
is table/text plus Perlica evidence, not recovered original server source. Placement
and dismantle push204 progress; loading computes it again without granting history.

211validates known node, all source prerequisites/previous-layer nodes, predicates,
positive aggregated known costs and the supported501blueprint action before mutation.
Shared inventory routing handles rewards and full Bag overflow. Costs, rewards,
blueprint/formula reconciliation and unlocked technology persist in the SAME inventory
write; failure rolls back a deep snapshot and replies empty204.101precedes204/202;
205is sent only for actual new source-linked manual formulas. Basic's building
blueprint has NO manual formula link, so no invented handwork unlock is sent.
Persisted unlock makes retries/reconnect idempotent even with a new transport sequence.
Ordinary CheckUnlockTech evaluation uses the saved set and original PropertyKey,
including distinct composite leaves through the shared condition evaluator and
existing login/item evaluation. No fake guide, quest
completion, historical resources or live-save edits.

Generic501blueprint research supports16regular table nodes when all gates are met.
Other action types502/2004/3000/5001 and special node remain rejected before cost.
511production criteria remain explicit false/0 until their original meaning and
durable producer are restored; no guessed cumulative grants from inventory totals.
Researching a blueprint does not imply the corresponding building simulation is
complete. This is NOT restoration of the entire technology tree.

## Verification / deployment

Final full Debug suite308/308 passed, including six new research regressions.
Full solution build has zero warnings/errors. Final deployment results are also
recorded in CONTINUE_STORY.
Both external smoke tests and all three pinned scenarios passed. Tests cover actual
captured templates/positions, partial count, removal, reload, cost25/rewards, correlated
211→204, saved quest progression, distinct composite children, retries/reconnect,
wrong/unowned nodes, missing
materials/prerequisites, unknown actions and complete rollback on failed save.
Dismantle204 precedes202/223 so it cannot leak into the following RPC response.
Core gains211/204 contracts: user closed Alicia and the full Debug solution was rebuilt
with zero warnings/errors. Source/App Core SHA256 matches:
26B4A01204D472536A4BF5B61B568E7B8C2BFF467C7EB4816C4C821885F6E0BB.
Actual original-client counter/button/reward/quest confirmation remains pending.

### Smart Manufacturing

The December 4 log showed `tech_tundra_2_mfg_1` rejected by the technology handler. The authored action 5001 references one manufacturing station item, already present in the positive reward list. The handler validates that matching count and manufacturing building binding before accepting the action. It then uses the existing research transaction to charge 50 bottled restorative items and grant one station and 30 diamonds. The zero-count UI token is excluded. Tests cover missing prerequisites, save rollback, the correlated success reply and retry with no second charge or reward.

The next live request (`CsFactoryOp`, sequence 69) placed `sp_mfg_sta_1` in the Hub Base and was rejected because manufacture was missing from the supported building kinds. The station now uses a physical SpecialDesc node and a separate manufacture registry record at level 1. Placement and dismantling publish 207, and factory sync restores registered stations after reconnecting. The captured placement request is covered by a regression. The player confirmed placement and panel opening. The subsequent Player.log reports a Lua integer-formatting error in FacManufactCtrl line 307. The recipe row divided authored progress by a station speed of zero. The right panel still showed the authored recipe of 15 crystal powder per basic experience card.

The server now publishes the manufacture speed and batch state, and handles start, collect and cancel. A batch reserves recipe ingredients and keeps completed rounds in the station until collection. Cancellation returns materials for unfinished rounds and delivers completed output. The station derives elapsed work from its saved timestamp without writing every tick. An active batch continues while disconnected. Switching the station off freezes progress. Alicia uses 1,000 progress units per second, giving the first card a six-minute cycle. The reference Alpha speed, higher station levels and personnel bonuses still need independent verification.

The player confirmed the repaired recipe row, six-minute countdown and collection of the finished journal. The live start request 220, sequence 46, returned 232 and a station state update 207. After completion, request 221, sequence 787, returned 233 on the same sequence. A server regression exercises ingredient reservation, reconnect, failed-save rollback, collection, duplicate collection and cancellation with unspent ingredients. All 752 tests passed.

The personnel report showed Administrator assigned to station 101 while the recipe still displayed 15 crystal powder. The assignment was saved, but manufacture did not read the authored `facskill_mfg_exp_cost1_1` effect. Station sync now sends the cost modifiers in fields 21 and 22. The server rounds the scale to five decimals and rounds each discounted ingredient cost up, matching `FacManufactCtrl`. After reconnecting, the player confirmed that the basic journal now shows 13 with Administrator assigned. A running batch keeps its reserved cost until it ends or is cancelled. A subsequent batch uses the current assignment once the previous batch is no longer running.

### Portable Relay

The December 4 checkpoint contained completed winding technology `tech_tundra_1_winder_1` and the winding machine recipe. The Workshop Relay recipe `power_pole_2` was missing. The research lists the relay blueprint and ten finished relays. The blueprint maps to the Workshop output, which costs 20 `item_glass_coil`. Formula reconciliation now updates the recipe list from completed research, both when research finishes and at login with an older save. The server rejects a craft request for this recipe while locked.

After Hot Reload and reconnect, the player confirmed that the recipe appeared in Industrial Planning and produced a relay. Live workshop requests 46 and 66 each returned one `item_port_power_pole_2`.
