# Character materials invisible in Enhance — 2026-11-29

Follow-up1December2026: explicit-ID skill upgrade material/gold spending is now
implemented separately; see CHARACTER_SKILL_COSTS.md. The historical scope below
describes the earlier character-leveling fix, not current skill-cost behavior.

User confirmation16:02: leveling works. The next active investigation is enemy movement/combat interruption, documented in MONSTER_MOVEMENT.md. Earlier pending UI status below is historical.

## Current evidence (15:37–15:40 Kyiv)

User switched scope from story to character leveling. Screenshots show level1/20, no selectable Intel Cassette I, but bag slots1 and11 each contain50. Fresh /debug/state session127.0.0.1:62611 agrees: bag100 item_expcard_1, SpecialItems empty. Ordinary depot contains factory materials only. No actual CsCharLevelUp41 arrived: the first broken boundary is client material selection, not an ignored upgrade request.

At15:38:23 and15:38:27 the user tried moving slot1 to the depot. Real CsItemBagBagToFactoryDepot65 was received; server MoveBagToFactoryDepot rejected non-Factory inventory with notAll=True and sent107. Client displayed “storage is maxed.” This text is misleading here: the rejection is inventory category, not evidence of a full store. Do not ask the user to destroy items or make repeated transfers.

User exported at15:40:32: episode-20261129-134032-455-e90b45b42f9a497da58d66164410e2df.zip; SHA2567A4E84793A095763E4AE670E506D9B6E7604DB5BA3A5B8A7A238C10517E8271C. Original ZIP retained under APPDATA/Alicia/diagnostics. No gameplay/Hot Reload by assistant.

## Proven original contract

Original extracted Lua (workspace extracted/luascripts):

- ui/panels/charupgrade/charupgradectrl.lua357/467/514 calls Utils.getItemCount for card availability; OnUpgradeConfirm calls charBag:CharLevelUp(instId, itemCostDict).
- common/utils/utils.lua281–310: if valuableTabType is not Factory, count ONLY GetItemCountInDepot; physical bag slots are ignored. Factory items count bag plus depot only in safe zone/isAllCount. Money uses wallet.
- common/utils/charinfoutils.lua79: availableExpItems and maxLevel come from characterConst.breakData[breakStage]. Do not infer card eligibility solely from any positive expGain.
- charupgradectrl.lua615+: gold cost is accumulated from characterConst.levelUpGold for the levels crossed. Original initial-stage costs are0; level20→21 costs107.

Original Item.json: item_expcard_1 type7, valuableTabType4=SpecialItem, maxBackpackStackCount50; expItemDataMap gives50EXP. MaxBackpackStackCount is a capacity, **not** permission to route valuables into the bag. Weapon upgrade/breakthrough/skill materials with valuableTabType4 have the same counting contract. The left DEPOT/BAG panel is the Factory depot, not the SpecialItem store.

Original Character.json: breakData0 allows only item_expcard_1/max20; breakData1 allows expcard_2_1/2_2/2_3/max30; further stages use their authored lists. Level1→4 requires10+18+22=50EXP. Level20→21 requires117EXP and107gold. Experience from combat was not implemented or inferred during this task.

## Corrections

1. GrantToBagOrDepot now routes SpecialItem valuables directly through GrantItem to their native depot, alongside existing gear/mission handling. Factory materials retain bag behavior. This corrects rewards, GM test grants and other callers using the shared grant path.
2. ReconcileValuableBagItems runs ONLY in normal HandleLogin after LoadSaves and before initial inventory sync. It moves known SpecialItem bag stacks to the same player's SpecialItems, conserving counts, removing their old slots and persisting through the normal server save path. Unknown, factory, mission and gear slots are untouched. It is idempotent and refuses overflowing addition. No external live-save edits, duplicate grants or source item-table changes. Generic LoadFromSave/checkpoint import remains faithful: replay loading alone must not silently normalize the original recording.
3. HandleCharLevelUp now prevalidates the complete request before mutation: positive quantities, original stage's card list, total counts including duplicate IDs, overflow, SpecialItem availability and gold. Invalid mixed requests no longer partially consume valid entries. Successful requests sync stats/levelEXP, exact remaining material counts, wallet when charged, correlated80/UpSeq, and save world/inventory/wallet. Stage level caps remain. No protocol/Core change.

This task does not repair CharBreak/material/talent/skill semantics wholesale. Existing breakthrough/skill handlers have separate limitations and require their own source-backed work. Nor does this establish combat EXP, original overflow-card refund behavior, timed UI callbacks or exact original-server packet order. Current successful cap behavior retains the existing cap policy; normal UI limits its selection.

## Verification and next action

CharacterLevelUpTests2 cases cover new valuables grant, old two-stack migration+existing depot total, no loss/duplicate on retry/reload, factory/unknown preservation; real serialized production upgrade handler checks Lv1→4 from1card, invalid mix/negative/duplicate overspend/wrong-stage no-mutation, persistence, attribute/level sync and UpSeq77 response; cap20 rejects consumption; stage1 no-gold rejects all, then150EXP producesLv21/rem33 and deducts107gold with wallet sync/persistence.

Full current server solution144 tests passed. The previous263 included localization tests now moved by the user's separate task to Alicia.RuTrans; tests were not deleted for this fix. Both externalsmokes and3 pinned synthetic scenarios pass, Server/Inspect build0warnings/errors. Scene-travel ZIP/hash unchanged: its old expectation of valuable cards in BagAtLeast was the bug, changed to explicit SpecialItems counts50/52/42. Other scene/NPC/handshake/output assertions remain. Exact old same-handler replay is not an original-client validation. Audit/index regenerated.

User needs Hot Reload and reconnect (normal login performs the inventory reconciliation). No GUI closure needed, Core/App unchanged. Then open Enhance, select one Intel Cassette I and press Upgrade. Expected initialLv1→4/EXP0,1card consumed, remaining99 for the observed100-card inventory (if unchanged), gold unchanged at this initial stage. Actual UI selection/upgrade confirmation is pending. Diagnostic collector retained and all prior work preserved uncommitted.

Diff check on task-owned code/new docs/scenario passed. Full checkout also reports pre-existing trailing CR/blank whitespace in docs/LOCALIZATION_RULES.md and an older tail of CONTINUE_STORY.md from the parallel localization work; do not discard unrelated edits to make the check appear clean.
