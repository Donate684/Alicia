# RESTORED: miner UI and user-approved mining reconstruction — 30 November 2026

Correction: native collector wire uses518400000 total; the earlier15work/ms wire
claim below was incorrect and is superseded by MINING_UI_UNITS_DISCOVERY.md.
Saved simulation remains60000/fourseconds; outgoing progress/rate alone are scaled.
Miner discovery/reference recovery and initial feedback are also covered there.

The December 4 capture showed that the basic Originium drill resolved a valid ore
anchor but sent a zero progress rate while outside the power grid. Its authored
`powerConsume` is 0. Alicia now advances zero-cost drills and publishes their
collector feedback independently of grid reachability and power reserves. Miner
2 and 3 each consume 2 and retain the grid and reserve checks.

## Actual first broken boundary

Report episode-20261130-114818-410-7d7c9354e5e74a9a84e744f9dba5352b.zip,
SHA25625B0B018B488B48BA3D684A9B9BEDB426080C033B9F2068A8B2E252CEEAF9F28,
session127.0.0.1:59202. Both rigs are saved; stage has advanced tod0d890c,
CheckGuideGroupComplete guide_group_open_miner. Client Player.log repeatedly says
FacMinerCtrl:59 attempt to index nil cacheTransport. The skeleton panel visible in
the screenshot is not a successfully initialized detail window.202 focus→221 alone
cannot prove panel initialization or complete the guide.

Original Lua FacMinerCtrl.OnCreate unconditionally reads cacheTransport.inUse,
collector, rate and output cache. FactoryUIHelper emits OnBuildingPanelOpen true
only after UIManager.Open completes/animation callback. Native234C460 independently
requests output cache position51, collector16 and cacheTransport26; before the fix
server sent only Collector. Native FBUtil.Synthesis23C26C0 defaults progress rate0
without HS collector feedback. Relevant bounded native windows/manifests retained
in mining-source; loader is unchanged and standing target request was restored.

## Shared panel correction

All native Collector building kinds now include Collector16/type7 (existing ID kept),
output Cache51/type5 and CacheTransport26/type21. Existing buffer contents project
without a grant; no synthetic guide completion or objective update on mere focus.
Full snapshot and component deltas use the same builder. Source221/HS fb_list3,
componentId1, Collector arm4/rate1/progress2, CacheTransport arm6 now synchronize
rate/current progress for requested local miners; Undo/unmatched scene/region has
no focus entries. Time remains epoch milliseconds. This requires a Core update.
The real client tutorial event, not server202, must complete guide_group_open_miner.

## Explicit reconstruction authorized by user

User chose: “Да, восстановить добычу с пометкой реконструкции” after being told
original density/deposit rules and donor mining implementation are incomplete.
This is NOT a claim of original Alpha simulation fidelity.

Retained generated registry contains84 exact mine anchors/scene/region/prototype
from original TotalFactoryRegions.json; source/output hashes and explicit mapping
are in mining-source/source-manifest.json. Three known prototype→item mappings are
reconstructed from mineral identities, original miner.mineable entries and tables.
A miner selects an item only if its original rotated footprint covers an authored
anchor in the same scene, compatible with its source mineable list. No guess from
a single allowed item or nearest deposit. Multiple different compatible minerals
fail closed; no free ore away from deposits. Prototype face/height/deposit shape
and fractional density cells are not reconstructed. This anchor-footprint policy
is an approximation, not full spatial deposit coverage.

One ore per cycle, base table speed per logical frame, source tickBasedTotalProgress
60000 and existing reconstructed60frames/s. For source speed250 this is4seconds/cycle.
Exact Alpha density/worker/technology modifiers are not applied; native UI's original
world density display may differ from this base-rate policy. HS rate is work/ms
(speed*60/1000,15 for current tables). No finite depletion rule recovered: anchors
are renewable in this reconstruction. Offline production is paused (existing policy).

For a drill with positive power cost, normal power graph and overload gates apply
before simulation. The disabled flag applies to every drill. Progress and
output use copied SavedFactoryMachine state; original table buffer limit50 stops
production without overflow/loss. Power loss/full output preserve partial progress.
Moving onto an incompatible mineral cannot convert partial work into another item;
return to the original deposit is needed for that unfinished work. Atomic inventory
save commits progress/output together; failed write rolls back and retains elapsed
frame interval for retry. Reconnect restores progress/cargo without offline accrual.
No live-save edits, resource grants, forced quest completion or gameplay launch.

Common output transfers12/14 and cache-to-cache can now resolve collector output;
input into miner output remains rejected. Belt routes may source collector51 via
original output ports and common cargo simulation. Enable6 now supports miners.
The December 4 electric drill capture sends operation 17/tag 27 with transport
component 2403 and enable=true. Alicia now stores the selected mode and remaining
cycle progress for miner2/3. The reconstructed transport interprets the authored
cooldown 600 on the existing 60 Hz factory clock (10 seconds). A completed
transport delivers buffered ore to the factory depot. A power outage pauses
both mining and transport. Wireless mode disables conveyor pickup from that
drill while existing conveyor cargo continues. Inventory and machine state
commit together; switching back restores normal buffer/belt mode. Manual
deposit-box operation 16, exact density, depletion and full mine footprints
remain outside this restoration.

## Verification and deployment

CollectorPanelTests verifies all known collector templates' native UI dependencies,
stable original collector ID, serialized payloads and no invented guide/ore.
MiningProductionTests covers actual original node19 deposit, progress/cycles/capacity,
wrong scene/away from deposit, power/disable pause, failed save rollback, reconnect
without offline accrual, real202→221 feedback, Undo, real203 buffer pickup and retry,
output replenishment and common conveyor ownership. Existing native guide completion
path is exercised separately; actual corrected UI/animation still needs user checking.
Final test/build status: VALIDATION.md/CONTINUE_STORY.md. Core GUI must be replaced
only after user closes Alicia, then user launches/reconnects and opens the same rig.

Final298/298 tests, both external smokes and all three pinned scenarios pass.
Full Debug solution zero warnings/errors after user closed Alicia. Core/App both
51A7F103F19E3AA531F8FE90E98B232EE6300051A4F7780D364400FE8DBE9DBC.
Audits regenerated; actual user window/guide/progress/pickup check pending.
