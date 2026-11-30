# Cross-map arrival overwritten by late movement

1 December2026. User reports entering Research Center in the air after a previously
normal entrance. Fresh nontruncated report95e2a1db confirms the first broken boundary;
this is a transition race, not evidence that the source entry position moved.

## Recorded evidence

`scene-arrival-source/recorded-race.json` retains report SHA, exact103/82/88 bodies,
outputs and state deltas. Actual consecutive events:

-33:103 switches map01_lv003→map01_lv005 and sets position387.54/96.6/296.26,
  PendingTeleporttrue. Source destination is correct.
-34:late82 leader movement overwrites position with506.8242/138.37622/329.5373,
  still PendingTeleporttrue. These are source-map coordinates.
-43:88 loads target map and uses the overwritten position for25 and post-load46;
  PendingTeleport becomesfalse. The next movement frames show falling heights.

Latest.log independently records the same sequence twice:00:05:24→31 and00:06:15→22.
No tower position field participates in this overwrite. A correct teleport ACK and
24alone did not prove a correct25/spawn after delayed source movement.

## Change

82has no scene identity. While PendingTeleportOnSceneLoad istrue, ACK remains23
with originalUpSeq/ServerNotifyfalse; the request does not update position/rotation,
AOI, area objectives or proximity scripts. Shared handler applies to all transitions
using this flag.88retains actual target position and sends the ordinary25/postload46;
normal movement resumes after loading. No new timeout, heuristic height clamp,
guessed safe coordinate, teleport-point mutation, quest reset or live-save rewrite.

This fixes future handshakes; it does not identify and migrate every previously
saved contaminated coordinate. User should HotReload then repeat the actual Quarry
entrance. A reconnect alone can retain a previously saved bad position. Do not
silently move arbitrary existing players to scene defaults to conceal the defect.
Frames arriving after the loading boundary have no old/new scene marker; broader
client scheduling cases remain outside this recorded regression.

## Validation

New regression sends real103, late82, then88 and subsequent82. It checks destination
world position stays fixed, late movement emits only correlated nonauthoritative23,
no mission/script state changes, target25/postload46 at correctheight and resumed
movement after loading. Existing SpatialMechanism unit fixture directly simulated
InitializeScene after TransitionToScene but left PendingTeleporttrue; it now
explicitly represents the completed-handshake phase. Production movement semantics
are not relaxed to keep a pre-load fixture passing.

Initial6/6ResearchArrival tests pass; full/smoke/scenario results are in current
handoff/VALIDATION. Actual client corrected arrival remains pending. Server-only
change; Core/client/standing diagnostics unchanged.

Final full rerun400/400pass after correcting the isolated movement fixture phase;
zero warnings/errors, bothsmokes/3scenarios, builds/audit/index/diffcheck pass.
