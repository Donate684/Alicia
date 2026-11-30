# Overworld revival: restore scene presentation without wiping progress — 30 November 2026

User reports the moving mechanism disappears after squad defeat, and asks whether
a stronger death reset would help. Two fresh reports share sessionf3e002df:
episode-20261130-153807-094-f3e002df3c2c478ea381c77c0859d68a.zip retains33..283,
and153915 retains257..489. Both are truncated, but together retain all three deaths
at88/124/179, command119 revival188/UpSeq125 and subsequent travel back toward the
mechanism. The second ends map01_lv003(428.199,120.221,395.999), e2m1q16.

Owner12 is still Active3/stage0. Lifters1552/1553 and switches1267/1268 remain
server-streamed/alive/defaultHide=false. This rejects persistent script deletion
or ordinary server Hide as the demonstrated cause. It does not prove native actor
existence. Revival188 moved the player from(490.32916,117.9065,287.4533) to saved
checkpoint(428.37,120.68,421.19), sent healed87records,25reason1 with only squad
characters and no LevelScripts,30 and a second character-only21. Server AOI still
remembered old interactives; it did not rebuild them merely because the client
reset their presentation. Subsequent107 only toggles other nearby owners, not12.

## Native lifecycle / evidence limits

_Handle_SelfSceneInfo22A6810 applies supplied LevelScripts for nonzero reasons,
then for reasons1/2/5 calls LevelScriptManager.OnLevelReviveOrRest2691950.
That method queues enable/active recovery flags. CheckMarkLevelReviveOrRestSetEnabled
26900B0 records the active script IDs, updates them to Enabled; the corresponding
SetActive268FE10 restores those cached IDs to Active3 later. Native
WaitForSubEntityInit/ActiveActionRunning/WaitForSubEntityStarted are distinct states
of owner initialization. These are native code interpretations, not a captured
post-death actor heap diff; the exact failed local model callback remains unknown.
The packet omission and stale server presentation membership are independently
observable defects. No arbitrary new global reset policy is inferred from them.

## Correction

Revival25 includes the original packed current-scene script states and saved
properties. Rest25reason2 includes the same snapshot, preserving its existing heal
lifecycle. No server OnScriptStart/OnScriptActive replay, forced script state, fake
End or quest completion is performed to reconstruct the client lifecycle.

Overworld revival invalidates only transient streamed interactive membership:
send22 for old live interactive presentation before25, then after25/30 reconcile
checkpoint AOI and send ordinary21 for eligible surviving interactives with saved
properties. This explicit leave/re-enter prevents duplicate local IDs and works
without movement. Shared eligibility retains dead/hidden/quest/phase gates.
Original source IDs/transforms/model properties remain; factory interactive actors
use the same enumeration. This is bounded presentation rematerialization, not a
wipe of scene saves. Live enemy/NPC membership is not invalidated by this step;
their ordinary distance/eligibility AOI updates still run at the new checkpoint.
Dead enemies remain dead. No new enemy health reset/respawn rule is introduced.

Checkpoint position and existing50% revival ratio remain unchanged. Character21
keeps original119 request UpSeq. Script/mission/inventory/factory progress and
interactive properties remain; no world.json edit outside the ordinary save path.
Already invisible client objects recover through the next real revival or a normal
user reconnect. Full authoritative encounter failure/retry, cross-scene checkpoint
travel, general NPC reset and native dynamic-model callback timing remain separate.

## Tests and client confirmation

RevivalSceneRecoveryTests exercise actual119 handler on Quarry and Hub Base, two
successive requests, original saved script values in25,22-before25 and21-after30,
stable IDs/properties, dead/hidden rejection, checkpoint save and no repeated AOI
enter after the sync. No37restart/24travel/46teleport/111quest change occurs. A
separate assertion ensures invalidation preserves live enemy/NPC membership.
Existing RestLifecycleTests continue validating heal/status order.

Reports/native/checksums: revival-scene-source/. Actual user Hot Reload/reconnect,
then defeat/revival and platform appearance/operation check remain pending. Passing
server regression does not prove every native model resets correctly on all maps.

Final validation:341/341 full tests, both required external smoke tests and all
three pinned scenarios pass. Server/Inspect builds zero warnings/errors; script
audit/index regenerated, diff clean. Core unchanged; standing enemy native target
restored. Actual original-client repeated defeat/platform recovery check pending.
