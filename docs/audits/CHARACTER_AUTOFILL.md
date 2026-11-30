# Character level-up: zero-count Auto Fill rows

30 November 2026. User postpones the still-unclickable Source link and requests
repair of operator leveling after first promotion, where the material family changes.

## Evidence

Fresh report episode-20261130-161426-164-9e03abcf32474d1c846808f116293ba3.zip
is nontruncated. Current detailed log shows42/seq32 promoting chr_0005_chen/obj3
to stage1, then two identical41 requests seq33/34. Their65-byte body contains:

- item_expcard_2_2: omitted count = 0
- item_expcard_2_1: 166
- item_expcard_2_3: omitted count = 0

Both received error4, details `invalid level-up materials, stage or insufficient
resources`, followed by correlated80 without level change. Source/raw request and
ZIP/source table hashes are retained in character-autofill-source/.

Original CharUpgradeCtrl sends m_upgradeItemCostDict to charBag:CharLevelUp.
It calculates selected EXP using Item.expItemDataMap; stage1 admits the2_1/2_2/2_3
family with10/50/250EXP. The recorded client emits unselected zero entries too.
Legacy server rejected ResCount<=0 before examining positive requests. This is
not a missing item grant or invented need for a new resource.

## Change and verification

For an original valid current-stage EXP item, zero count is now ignored for
aggregation/consumption. Unknown IDs, wrong-stage items (including zero rows),
negative counts, empty/all-zero requests, aggregate overflow, insufficient cards
and money remain rejected before any mutation. Existing SpecialItem depot routing,
cost tables, caps and reply ordering are unchanged. No inventory/world reset or
manual live-save modification; no new Core/client code.

Six new cases use the exact request with the actual third operator and stage1:
166cards ->20..30/cost1474/remaining80 from246, and12cards ->21/3EXP/cost107.
They verify stats/level/inventory/wallet notifications, request UpSeq33, saved
profile/inventory/wallet, and absent zero-card stacks without dictionary errors.
All-zero/negative/unknown-zero/wrong-stage-zero cases prove complete rejection
without resource/level mutation. All8 CharacterLevelUpTests pass. Full verification
and deployment status are in current CONTINUE_STORY/VALIDATION.

User operates Hot Reload/reconnect and actual level-up. Client result remains
unconfirmed until their retry; do not claim screenshot success from server tests.
