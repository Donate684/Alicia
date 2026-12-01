# Skill upgrade material and gold consumption — 1 December 2026

## Report and original price contract

User reports Vitrolotus remains after upgrading Pelica's skills. Fresh episode
`episode-20261201-113209-948-301f9c6dd55b4ed7baf94dd77dd330b6.zip`, session
301f9c6dd55b4ed7baf94dd77dd330b6, is truncated but retains245 inputs929..1173,
including BOTH actual45 requests1117/1128. First request is obj2,
chr_0004_pelica_normal_skill/type1; second is her ultimate/type2. Detailed packet
times13:31:12.065/13:31:22.139, UpSeq762/763. Old handler sends only84, ranks3→4;
no inventory/wallet deduction occurs. Final original counts: one flower in bag
slot2 plus one in Factory,374 normal skill materials and986346gold; both ranks4.
Untouched ZIP/hash, decoded packets, source cost excerpt and manifest identity
are retained in skill-upgrade-source. Other earlier screenshots are not this run.

Original Character.json.characterTable[charId].skillLevelUp selects the row by
skillID,skillType and TARGET level. Pelica normal and ultimate rank4 each cost
38 item_mtl_skillup_normal_02,1 item_plant_orgplant_2 and307gold. Rank6 instead
costs43 item_mtl_skillup_rare_02,2 flowers and891gold. Original Lua
charinfoutils.getCharSkillLevelData indexes these rows; charinfoskillupgradectrl
uses[level+1], and skillupgradenode shows/checks itemBundle/goldCost before45.
The client availability check does not spend resources on the server's behalf.

## Defect and correction

The old server ignored the entire skillLevelUp table and all costs. It incremented
a saved skill dictionary entry and returned84, even for wrong types or missing
resources. Typed source cost rows are now loaded on CharacterDef.45 routes to the
standalone CharacterSkillUpgradeHandler, removing that unconditional increment.
No source prices, inventories or already obtained skill ranks were edited.

The handler validates owned character, skill ownership, current/global patch cap,
unique exact next-level/type cost row, known positive item costs, gold, aggregate
duplicate IDs and checked uint/sum bounds BEFORE mutation. It uses the shared
bag/Special/Factory/Mission material model and consumer, including partial costs
split between a bag slot and depot. No new substitute item IDs or free costs.

Planning uses a detached inventory and a copied target profile. Inventory, wallet
and world candidates are persisted before applying the same costs to live runtime
or publishing success. On ordinary write failure, previously committed resource
files are restored and runtime remains unchanged.17 focused cases include failure
of each file in turn and byte-identical prior files on rejection. This is ordinary
I/O rollback with per-file atomic replacement, not a crash-atomic transaction
across three files; abrupt termination/rollback-write failure remains a boundary.

Success publishes101 (depot leftovers/bag deletion),70gold, then correlated84 so
the skill-success UI event sees current resources. Profiles retain HP/SP/death,
level/EXP, gear, position and other skills. Actual inventory application preserves
unrelated factory runtime object identities. Failed requests keep the existing
correlated84-without-LevelInfo failure shape plus the error notification.

## Scope and verification

Seventeen CharacterSkillUpgradeTests cover both captured explicit-ID upgrades,
bag-first/depot-second flower use,76 total materials/614gold, correct rank6 rare
price with a2-flower split, resource deltas before success, correlation, save/reload,
all three save failure/retry paths, missing materials/gold, foreign/empty IDs,
wrong type/unknown character/cap/missing or duplicate price rows/overflow and
aggregate duplicate-item shortage. The initial15 cases failed on the old free
upgrade handler, then passed after correction; two additional price/aggregation
cases extend that regression. Final471/471 tests, both external smokes and three
pinned scenarios pass. Server/Inspect builds0warnings/errors; audit/index
15578/16806/698 regenerated. Full checks are in VALIDATION.md.

The local hash-pinned skill-costs.scenario.json reuses the original245-input ZIP.
Desired endpoint is normal4/ultimate4,298 normal materials,985732gold and no
flowers in bag/Factory. All245 retained inputs pass this scenario. Original ZIP/hash is unchanged; exact old free-upgrade
behavior is intentionally not required. This replay checks actual input handling,
not client rendering or UI animation.

This phase repairs explicit-ID paid skill ranks. Existing absolute SkillPatch
maximums remain; per-break-stage cap/unlock projection, talent semantics and the
client plural-skill empty-ID request need separate native/source contract work.
Empty IDs now fail closed instead of creating a phantom empty skill. No blanket
skill unlock, initial-cap guess or new grouped-response schema was introduced.

User applies Server Hot Reload and checks the next affordable upgrade. Existing
old ranks are neither rolled back nor charged retroactively. Core/App/client/
localization and live save files were not changed by the assistant; no GM grant,
game launch or Hot Reload was performed.
