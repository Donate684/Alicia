# RESTORED: mining-rig placement objective and pole coverage — 30 November 2026

Later follow-up: miner panel components, HS feedback and user-approved base mining
reconstruction are now described in MINING_RIG_PANEL_PRODUCTION.md. Its explicit
limits supersede the earlier production-not-implemented status below.

Report episode-20261130-112628-200-bd1f411c73d6404a8d91305e9331b1f2.zip,
SHA256700698BC623BD997B9E46EFFBA580FEA72E570B47F32C1E1F174688563B4C840,
session127.0.0.1:64010. Snapshot d0d87a/a79804fd remains0/2, but miner_1 nodes19
and21 exist at408.12/103.02913/282.52 and423.12/102.21013/290.52. Node22 small
pole atgrid(-68,69) is linked to1101; miners usegrid(-72,68) and(-85,60).
This is report export-time state, not a manual save edit or universal UI proof.
The later mission establishes the PPE stage progressed in this session.

## Original conditions, not the English description's implied work requirement

Retained original mission-entries/source/mission_mai_e1m9.tail typed reference1132
contains literal conditiona79804fd, buildingminer_1, _facStateType10/Any, target2,
mission areae1m9_13, map01_lv001. All parameters are literal mode0 with empty suffix.
Source JSON SHA256C09770368B2CB0D09B8C3A079003FBF058B3AF7D811F2ACB9217A1C8EF7F42DF;
tail SHA25633F9FBE93231A63CC55BFF20B414377D18B9D042DBB92CAD581A577F73452A21.
Catalog omits explicit state10 (same Any semantics); no added production/power gate.

Original submission_e1m9 scene has40016/int_mission_area_sphere at413.63/101.06/
286.67, mission_area_uid=e1m9_13, radius floatbits1097859072=15. Its instance does
not override shape. Template sphere default2 was independently recovered earlier
from data_int_mission_area_sphere main/567bc7f274.ab (NPC_DIALOG.md); explicit
instance shape remains authoritative. Scene export SHA256
04A6D5860E8488A4C0C480D5094FD791B9E64CA67B252D4B407479E5A48543DA.

## Shared corrections

Building conditions previously searched only int_building_area/area_id, so this
mission area was missing and all counts were0. Resolve original mission_area_uid
through the existing scene lookup, retaining the original building-area fallback.
SceneTriggerGeometry now applies the known sphere template default when shape is
absent; explicit box/sphere override, radius, scale/yaw and unknown/missing geometry
checks are preserved. The second captured miner is outside the old box halfwidth5,
so fixing only area lookup would still leave1/2. Both are inside the source sphere.
Other scenes and out-of-area buildings still do not count. No catalog/quest/trigger
coordinates, radius or objective target changed. Normal reconnect reevaluation uses
the existing saved placements; no replacement craft/placement or forced completion.

Pole coverage previously visited only FactoryMachines/Producer nodes, excluding all
Collector miners. Include the native Collector kind in the same authored footprint
coverage test. Original collector InPower/PowerCost fields now reflect supplied
coverage. No wireless pole chaining, cross-scene supply, capacity/range expansion or
new generation. Captured node19 fits node22's footprint; node21 does not. The second
rig needs an ordinarily connected/positioned pole for power, independent of Any10.
This does NOT implement resource selection, ore depletion, mining progress/output,
collector buffers or full mining simulation. Do not claim production restored from
quest advancement/power alone; that remains separate work.

MiningRigObjectiveTests covers actual source condition/area, captured placements,
partial1/2 then2/2, wrong map/outside, reload/idempotence, pole coverage of collector,
out-of-range/other-scene exclusion, consumption and serialized component values,
plus explicit box override on a sphere template. Existing placement/storage/compound
and power tests remain. Final verification/status: VALIDATION.md/CONTINUE_STORY.md.
Server only; Core unchanged. User controls Hot Reload and reconnect/gameplay.

Final293/293 tests, both external smokes and three pinned scenarios pass.
Server/Inspect builds zero warnings/errors; script audit/index regenerated and
whitespace check clean. Core unchanged; user Hot Reload/reconnect/client check pending.
