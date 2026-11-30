# Compound building objectives — 2026-11-30

User confirms CON-Term crafting now works and both initial machines are visible.
The placement objective remains 0/2. Fresh report:
`episode-20261130-010633-069-30dc9ff6ffd8469db32e839fea4f3f96.zip`, SHA256
`E87F9F3FE5D544C5A585A492AC6BDB48CEA6FDCAF8A24365C1296A4E4F77B3DB`.
Session `127.0.0.1:53013`, dump 03:06:33 +02:00, map01_lv001.
Logs record successful placement of furnance_1/node14 at (299.12,115.21,375.52)
and grinder_1/node15 at (299.12,115.21,379.52), but active d0d80l/c57e5506 stays 0.

The unchanged original catalog defines c57e5506 as AND of 0abd6768 (one furnance_1
inside e1m9_furnance_area) and fa279003 (one grinder_1 inside e1m9_grinder_area).
Neither leaf requires power. Screenshot warning about power is a separate concern.
EvaluateBuildingConditions previously visited only root CheckBuildingStateInArea
conditions, ignoring both leaves underneath CombineCondition.

Building evaluation now uses the existing recursive leaf collector and shared
objective update/recomputation path. Each leaf retains its own count; required
building counts participate in nested AND/OR completion thresholds. Existing
template, scene, authored geometry and explicit power-state filters stay in place.
Active quest synchronization also evaluates actual persisted buildings, so reconnect
and newly accepted stages see already placed nodes. No synthetic placement events,
guide completion, guessed power state, asset changes or live-save edits.

Two BuildingCompositeTests verify the unchanged authored pair at the captured
coordinates, 1/2, duplicate type rejection, wrong scene/outside area, save/reload
and completion, plus nested OR/count2 mixed with a real guide event. Initial test
failures were fixture issues: aggregate updates are notifications rather than the
direct reply, and replacing a condition ID conflicts with cached ObjectiveKeys.
Fixtures now use the real root ID and notification collection.

Server verification and deployment status: VALIDATION.md and CONTINUE_STORY.md.
Actual client objective advancement after Hot Reload/reconnect remains pending.
