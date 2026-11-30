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
