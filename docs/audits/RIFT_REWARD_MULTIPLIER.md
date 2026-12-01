# Rift item rewards ×10 — 1 December 2026

User explicitly requests tenfold Rift rewards to reduce grind. DungeonHandler
now multiplies every supported fixed item bundle by10 on a NEW reward claim.
This is a user balance policy, not an original Alpha value. Source reward tables,
world/chest/quest grants and inventory routing remain unchanged. For example,
EXP reward115/7/7/5 becomes1150/70/70/50 of the same four items. Existing
completion, selected-owner/death, failed-run, scene and onceReward gates remain.
The multiplier is the private RewardMultiplier constant in DungeonHandler.cs.

Each successful claim stores its actual multiplier in optional
InventorySaveState.DungeonRewardMultipliers, keyed by the existing claim receipt.
It commits atomically in inventory.json with items and DungeonRewardClaims.
Reset/load/export/checkpoint preserve it; failed inventory save restores both
items and metadata. A retry or reconnect reconstructs virtual popup amounts
using the RECEIPTED multiplier and never emits another inventory grant. Legacy
receipts without metadata mean×1, preserving their actual old payout/display.
New claims, including eligible onceReward claims, get×10; already claimed rewards
are not topped up or made claimable again. No live saves were edited or migrated.

Checked arithmetic aggregates duplicate item IDs before multiplication and
prevalidates existing inventory totals before any grant. Overflow rejects the
whole payout without partial items, receipt or reward-success packets.
Original260/101/261/308 ordering and260/261/308 display-only retry remain.

DungeonRewardTests now assert exact×10 inventory, repeat-popup and reconnect
amounts, disk rollback including multiplier metadata, repeat resource runs versus
onceReward, legacy×1 then new×10 and quantity/total overflow. Five focused cases
pass. Full445/445 tests, both external smokes, three pinned scenarios and both
real reward/reward-ui scenarios pass; Server/Inspect builds0warnings/errors.
Audit/index regenerated15578/16806/698. Full validation is in VALIDATION.md.

The retained real reward/reward-ui scenario ZIPs and SHA256 values are unchanged.
Desired endpoint totals are explicitly updated for the user policy:
151+1150=1301,107+70=177,0+70=70,0+50=50. This is a deliberate balance change,
not regeneration of old recordings or a claim of original-server correctness.
Both old captures predate three unrelated exported asset changes
(factory_interactives.json, factory_scene_nodes.json, guides_catalog.json).
Their scenarios explicitly allow that asset mismatch; source reward tables
still match. Original recording hashes and exact payout assertions remain.

User applies the Server build with Hot Reload; actual new reward popup/inventory
confirmation remains pending. Core/App/client/translation assets were not changed,
and no assistant gameplay, GM grant or direct profile edit was performed.
