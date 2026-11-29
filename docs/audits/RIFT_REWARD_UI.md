# Rift reward UI packet contract correction

30 November 2026. User screenshot shows blank FINAL REWARDS / All rewards claimed
and nonclickable Exit/Try again. Earlier235 server tests proved grants/receipts,
but incorrectly pinned scene-reward packets as the UI reward-pack protocol.

Fresh report222355/session6eff5ddcd58f4b468bf77c93f969471c, SHA256
B2038A2DDCC673BEAFBD5EA4353AACE666143D3C2EE0DACCA7A42ADEDD043030.
229 retained inputs, real374 at777. Original263/101/264/308 did grant the4EXP
bundles: final counts266/114/7/5,one receipt,Completed/RewardClaimedtrue. Empty
popup is not proof of lost items. No LuaException retained in client log.

## Original native consumer

InventorySystem._HandleRewardToastBegin22BB510 creates RewardPack, sets source
enum, pushes m_rewardPackStack(+90) and inserts m_latestRewardPackDict(+98).
InventorySystem._HandleInventoryModify22B92F0 tests get_rewardToastBegin22BFED0
and adds incoming positive inventory changes to get_latestRewardPack22BFDE0.
_HandleRewardToastEnd22BB6F0 consumes reward_virtual_list as display ItemBundles.
GetLatestRewardPack22B1B10 reads by source enum and REMOVES the dict entry before
returning it. Native windows/symbols retained rift-source/reward-ui/.

Therefore Dungeon6 latest pack requires260(begin),101(actualinventory),261(end)
before308(popup).263/264 are different world-reward controls. Corrected first
grant uses260/101/261/308 with empty virtual list (actual101 already contributes
all4bundles). No duplicate display quantities from passing both delta and virtual.
Retry/reconnect of an already-receipted claim uses260/261(virtual4bundles)/308,
NO101/second grant. This reconstructs transient display state consumed by Lua,
not player inventory. Expired review deadline refreshes to now+60 on actual claim;
current future deadline stays unchanged. Old claim receipt remains authoritative.

## Button evidence boundary

Original RewardsPopUpForDungeon._ShowRewards sets skipBtn active unconditionally.
Its only automatic disable is rewardsScrollList.onGraduallyShowFinish. Missing
pack chooses hasGetRewardNode and never starts list gradual show. A lingering skip
overlay is a plausible reason for blocked buttons, inferred from Lua; native UI
raycast/actual rect not captured, so don't claim independent confirmed button fix.
Displaying a proper4-item pack restores the normal list/animation completion path.
No Lua/client asset patches were made. Exit/restart handlers were already present.

Later live log at00:24:30.852 receives373 and normal return; at00:24:40 player is
on map1. This confirms automatic timeout exit works, not manual button clicking.
Original report endpoint00:23:55 predates it. Do not mix that later state into
recording/replay or tell user they remain in the same run after autoexit.

## Verification

235tests passed after packet fix; expanded2DungeonRewardTests then pass with
original260/101/261/308 ordering/source6, virtual list exact4IDs/counts on consumed
cache retry/reconnect, no101/regrant, expired timestamp renewal. Existing fixed
bundle/onceReward/newrun/IOfailure/partialdeath guards retained. One attempted
overlapping test build hit testhost's locked outputDLL; after original suite
finished, targeted tests rebuilt/passed without warnings. No process killed.
Server/Inspect clean, bothsmokes/3pinnedsynthetic scenarios pass; audit/index
regenerated. Current runtime Core unchanged; no GUI close needed.

Real229input replay0handlererrors,777 now260/101/261/308; final same one receipt/
same266/114/7/5. Local scenario reward-ui/reward-ui.scenario.json pins original
ZIP/hash and desired packet presence/endpoint, not client UI rendering. Earlier
rift-reward.scenario updated to corrected260/261 desired contract (ZIP/hash and
inventory assertions preserved). Actual proper list/animation/manual buttons need
userHotReload/reconnect/newclaim confirmation. Native targets restored, collector
unchanged, no live save edits, grants or gameplay by assistant.

## Subsequent user confirmation and grant verification

User confirms popup/buttons functional. Report224059/sessione4cc8711/hash
FD9A76EDD1057BC9F9EC97C06AC9EFD0662324CEE77C9903E8B3E958D71095BF confirms
actual SpecialItems EXP counts151/107/0/0→266/114/7/5 and101Depot4 matching
absolute totals; live saved inventory agrees. User then sorted physical bag61,
which contains no EXP cards by original valuableTabType routing. Original Lua
Utils.getItemCount and ValuableDepot SpecialItem.normalItems/Enhance use depot4.
Do not duplicate grant or move cards to bag. Actual native materialtab/Enhance
count needs usercheck if still apparently absent. No codechange for a demonstrated
correct persisted grant. Popup/buttons confirmation does not automatically prove
every other Rift type/timer/sidequest-cost contract.
