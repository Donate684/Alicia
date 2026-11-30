# Assembly Station crafting restored — 2026-11-30

Follow-up: equipment output previously went directly to Depot3 and failed the original
physical-Bag quest. Shared route/persistence is corrected in ASSEMBLY_STATION_EQUIP_BAG.md;
that document supersedes the old result-location assumption. Other crafting policies remain.

## Evidence and scope

Report `episode-20261130-092925-090-efef6dd3798e4b28afa60eba6be6e364.zip`, SHA256
`CF721F6E36BF663A59DFA616B5D76EED0A7653B77CBED538B7A92BF83DED739B`.
Processor node18 now exists, both repairs are persisted, active d0d86h is the real
open-processor guide. User confirms the physical station and asks to restore its
crafting. The screenshot's blank list and ore99 widgets are uninitialized UI,
not a real recipe or cost from the server.

Original FacProcCtrl filters IsCraftUnlocked, visibleByLevel and usableLevel.
Native FacSpMachineSystem.IsCraftUnlocked288B800 reads craftList HashSet at+48;
SyncFactoryData288C540 fills it from FormulaMan.Unlocked. Merely registering
Processor.Machines or adding Visible formula IDs does not unlock its recipes.
Retained code/metadata: `processor-source/288B800.bin`, `288C540.bin` and symbols.

All200 processorCraftData entries are loaded with their original type, item gate,
visible level, usable level, ingredients, outcome and canRefine flag:

| Operation | Original recipes | Request |
|---|---:|---:|
| Item conversion | 2 | 230 |
| Equipment assembly | 98 | 231 |
| Gem combination | 60 | 232 |
| Gem recast | 40 | 233 |

Seven level1 equipment recipes have no item gate and are available initially.
Item-gated recipes are admitted from actual ownership, then remembered in the
existing durable UnlockedFormulas set. Recipes without item gates retain their
original level checks. This is an explicit restoration policy based on the authored
fields; exact original-server item-discovery history/timing remains unrecovered.
No building blueprint or technology is granted. Ownership synchronization runs only
with an existing processor, avoiding changes to unrelated clue interactions.

## Requests, transactions and persistence

New Core requests/217 modify packet match docs/proto_reference.rs, including unpacked
gem instance lists and processor refine fields11/12. Native ProcessorNode.MakeEquip
289C1F0 and MakeGem289C500 explicitly set count1; item conversion allows batches.
All handlers share validation of region/current scene, actual processor, repaired
state, enable state, recipe operation/unlock/levels, positive count and full costs.
Material rows are aggregated before mutation. Gem operations require the exact
authored types/counts of distinct owned, unlocked, unattached selected instances;
other inventory gems are not consumed. Catalyst costs are validated too.

Successful crafting creates actual equip/gem instances with unique IDs, original
equipment base attributes/part slots or normal stackable outcome. Deep rollback
snapshot protects mutable node state, inventory and instance counters. One atomic
inventory save precedes101 inventory delta,217 processor state and234 RPC reply with
the original UpSeqId. Failure produces no successful reward and restores materials,
instances and state. Real item objectives/blueprint sync run after the reply.
Last256 successful transport replies are cached per session/command/UpSeqId and body
hash. Retrying replays only234, not another grant. This cache is not a persistent
cross-session request ledger; a new session may restart UpSeqId.

Processor state and read markers persist. New stations start at source level1 with
zero refine points and current timestamp, not an imported test save's progression.
Refine recovery uses source14400 seconds/point and cap6, with lazy elapsed-time
projection; Lua explicitly uses GetCurrentTimestampBySeconds. No offline production
was enabled.229 read markers remove217 new-formula hints and survive reconnect.

## Explicit user-approved reconstructions

The user separately approved both policies in this chat:

* Gems: one primary passive-skill term and two distinct attribute terms from that
  template's original DropGemTable pool, all first-level. Selection is uniform
  within eligible source pools; this is NOT recovered Alpha roll probability.
  Source GemTable/GemTermTable/TermEffectTable determine classification and the
  minimum cost of the first-level bundle. Some first-level skills cost10, not1.
* Refined equipment: only a canRefine recipe, source minimum station level4 and
  at least one point may consume one point for +5% to base modifier values.
  All Alpha enhanceInfos[].ratios and affix tables were empty; +5% is user policy,
  not a source-derived enhancement distribution. Regular crafting does not use it.

Native ItemBundle constructor22C16E0 proves the wire term format: at22C1AC7 it splits
on ':' (0x3A), takes termId from segment0 and parses segment1 as integer cost.
Wire/save entries therefore use `termId:cost`; totalCost is the sum. Old saved gems
are preserved, not retroactively rerolled. The generated result is saved before
reply and reused across reconnect/retry. DiagnosticExecution.NextRandom preserves
recorded randomness during replay. An earlier draft used plain IDs and crypto RNG;
both were corrected before final deployment/verification of gem crafting.

## Verification and remaining boundaries

ProcessorCraftTests exercises every original recipe at its authored level with all
ingredients, actual dispatch/replies for all four operations, equipment attributes,
gem instance selection/lock/attachment, wrong scene/operation/count/region, broken
station, insufficient materials, atomic save failure, reply retries, persistence,
read markers, point recovery, approved policies and deterministic replay seed.
Final276/276 tests, both external smokes and three pinned scenarios pass;
Inspect/Server build has zero warnings/errors. Script audit/index regenerated and
diff whitespace check clean. Initial out-of-tree tests
could not find assets; isolated in-repo artifacts fixed that harness issue. A clue
regression revealed overly broad processor ownership synchronization; it is now
scoped to an existing station and passes unchanged. The all-recipe test caught the
source first-level skill-cost10 case, which now uses the source cost correctly.

Existing Core/GUI were rebuilt cleanly while Alicia and game were observed closed;
user then relaunched for read-only native checks. Core/App SHA256:
`8478A17E1790EBEF9C7E582540AB4384CB18AAC4BA2ECEF2A188E35F846E70C1`.
Later changes are Server-only. User Hot Reload/reconnect is needed for final build.
Collector target was restored to the previous enemy summary; no loader DLL change.
No user-save edits, grants, quest/guide skips or original asset/localization changes.

This restores all crafting recipe handlers, not every AIC subsystem. Processor
upgrade producers, worker skills/cost rebates and original historical discovery
remain separate. Current station level is preserved; higher-level tabs are not
force-opened. Server tests and native contracts do not replace user confirmation
of recipe display, reward UI, equipment use or high-level crafting in the client.
No Rust/SQL implementation was copied from Perlica; it was a capability comparison.
