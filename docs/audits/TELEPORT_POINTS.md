# Tele-Protocol Points: activation → map marker → travel — 30 November 2026

User reports opened TP points only offer Track on the map. The fresh report
episode-20261130-142336-784-6700246da6b24625baf35cec9cf7bd6e.zip contains command84
event162/seq98 activating Quarry actor514 with mark_id=camp_lv003_514. Server emits
28/is_enabled=true and56, persists the actor/checkpoint, but sends no45/active mark.
The default marker remains Inactive1, matching the screenshot's missing button.
This is a real captured activation, not an assumption that all visible icons open.

## Original contract

Original mapctrl.lua ShowMarkInfo shows Teleport only for MarkState.Active and
Campfire (or the separately implemented HUB path). Active Campfire invokes
GameAction.TeleportToEntity(TeleportReason.Map, markData.levelId, markData.logicId).
Read-only native enums confirm Invisible0/Inactive1/Active2 and Map0/Action1.
Native TeleportToEntity23E9D50 resolves destination level/interactive data through
25A1210/25A1460, starts with authored transform and checks position/rotation
properties before TeleportToPosition23EA550. It does not require an already
streamed destination actor in the current scene. Method names for the two lookup
calls are not independently resolved; their role is interpretation of the call
chain and returned entity layout, not a full recovered symbol map.

MapMarkInsTable links14 Campfire marks on five named scenes to original
int_campfire actors whose mark_id matches. Source position/rotation properties
provide arrivals; no estimated coordinate or nearest-point pairing is added.
One campfire in map01_lv007 and one unnamed/unconfigured export lack corresponding
Campfire map records in this table; no marker or destination is fabricated for them.
These are source coverage limits, not a claim every possible Alpha TP is restored.

## Change and persistence

Actual activate on a living, streamed int_campfire sets/persists is_enabled and
checkpoint as before, then sends45 with its original static mark at Active2 and
the correlated56 ACK. Request mark_id is not trusted; actor+scene+original table
select the marker. Other events, dead actors and absent AOI do not unlock it.

Login44 derives TP activation from existing per-scene interactive saves. Previously
opened points are repaired by projection during normal login, including opened
foreign-map points; no live save migration/edit, resource grant or quest credit.
Unopened foreign-map marks retain existing filtering; unrelated markers unchanged.
Transient client101 cannot replace authoritative TP activation. No new save schema
or Core contract is needed. Custom mark persistence remains separate old behavior.

The existing103/46 path handles local movement and cross-scene24→88→25 lifecycle.
No generic mission-acceptance travel or origin-reset workaround is reused here.
Current map forbids (combat/playerController.forbidMapTeleport) remain original
client restrictions. Tests prove server projection/handler behavior; actual button
and final rendered arrival still require user Hot Reload/reconnect confirmation.

## Verification and retained evidence

TeleportPointTests: exact report84 body→28/45/56, persisted old activation across
other-map login, all14 source-linked points, forged request mark_id, invalid/dead/
unstreamed activation, client101 cannot unlock/undo, same-map and cross-map Map0
travel with authored arrival and no destination21 before scene load. Tests reveal
story-hidden actors explicitly to represent a legitimate original Show; production
does not reveal or activate hidden points automatically.

teleport-point-source/ retains report SHA/request summary, source14 point bindings,
original Lua, native enums/code and file hashes. Collector remains installed;
standing enemy target restored after collection. No gameplay launch or live-save edit.

Final checks:323/323 full tests, both required external smoke tests and all three
pinned scenarios pass. Server/Inspect build zero warnings/errors; script audit and
restoration index regenerated. No Core protocol change: installed26B4A012 and
rebuilt411F06FB differ only in informational Git revision attribute; PE comparison
of type/method signatures, IL and all remaining attributes is identical. No GUI
replacement required. User-operated Hot Reload/reconnect/client travel pending.
