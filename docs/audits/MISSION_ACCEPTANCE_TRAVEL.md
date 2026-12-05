# FIXED: AIC completion must preserve the walk to the base gate — 30 November 2026

Report `episode-20261130-125929-448-69517b27a111404fbe311704c265918f.zip`,
SHA256 `66D251EC57915E7D29508B9B28090E99F9A529081974298B30E48221E25C3213`,
session69517b27a111404fbe311704c265918f is not truncated. Event165 is315/seq114,
body `ChltaXNzaW9uX21haV9lMW05X3EjZDBkODRmEgwKCDE5OTRmYTAwEAE=`.
It finishes AIC d0d84f/1994fa00, accepts e2m1_q#001 and immediately emits24 to
map01_lv003. Andre dlg_e1m9q4/341 finished at14:58:57; offending event is14:59:05.
No player cross-map teleport request authorized that transition. Final state is
quarry, while q#001 still tracks Qin at Hub Base, reproducing the user's screenshot.

## Original source and defect

Mission.SceneId=map01_lv003 is mission-level metadata. It does not describe every
objective's location and does not authorize travel. Original retained e2m1 JSON
q#001 has missionAreaLevelId=map01_lv001; objective reference1035. Catalog q#001
requires dlg_e2m1q1_new and NPCTrackingInfo npc_0010_qinjc_g01_i005/map01_lv001;
q#003 requires dlg_e2m1q2_new with the same tracking. Only q#004 then requires actual
entry into map01_lv003, tracking interactive70579 at the Hub Base departure.
Dialog-scene-actors table names the same Qin and Shawna for both dialogues.
Original map01_lv001_lv_data_submission_e1m9 exports Qin40037 at
(573.817,106.034,202.171). Distance314m is the user's reference viewpoint, not a
fixed navigation radius or a replacement coordinate. Source files/hashes retained
in mission-acceptance-travel-source.json.

DispatchMissionUpdateNotificationsAsync formerly teleported whenever a newly
accepted tracked mission's SceneId differed from the current scene. This wrongly
treated metadata as an action, skipped the walk and moved the player away from
the still-incomplete base objective. No quest/catalog ordering change is needed
for this defect; it does not establish all later mission succession as original.

## Change and operational boundary

Acceptance still publishes mission/quest/tracking and prepares demanded actors,
but no longer creates generic transport from SceneId. Preserve the established
post-FMV prologue handoff only when completed e0m1 accepts e1m1, source dg003 and
destination dg001 both match. This is the existing compatibility route narrowed
to its actual boundary, not an original general transport rule. Reviewed e1m8
TravelStage and explicit client/script scene travel remain separate producers.
Activating CheckPlayerInMap alone never teleports or completes it.

Server-only change; Core unchanged. User controls Hot Reload/reconnect. Already
misplaced characters are not automatically moved back, and progress is not rolled
back or rewritten. Ordinary player-requested map travel remains available; return
to Hub Base normally to continue the still-active Qin objective. Actual client
confirmation of the corrected walk remains pending.

## Verification

Two regressions use the report's actual315body through the production handler,
assert preserved base position/no24or88, e2m1_q#001 incomplete, original Qin40037,
reconnect preservation, both real dialogue completions, q#004 still waiting for
actual quarry entry. The second pins the established prologue acceptance travel.
Existing reviewed-return tests also pass. Final full suite, smoke tests and builds
are recorded in CONTINUE_STORY.md.

## Dialog-exit condition

The 16:54:29 Kaynes dialog was acknowledged and correctly advanced mining.
The warning came from an independent listener, script 40004. Its literal
`CheckTalkFinish` requires `dlg_e2m1q2_new` and trunk `dlg_e2m1q2_003`.
The server passes the acknowledged packet's trunk list to the graph and
evaluates it for the current exit event. A different dialog or a missing
trunk takes the empty branch. A matching exit emits the authored graph event,
whose target is still unverified. Existing scene travel remains in effect.
This evaluation does not reconstruct dialog history for other headers.
