# Fragile-wall cinematic waits for missing bomb guide

1 December2026. User reaches Research Center fragile wall and camera never returns.
Fresh65199313/221811 report is not truncated; player614.84064/93.047424/316.4007,
main e2m2q4 Destroy fragile wall, owner100009Active/isDoneTrue, no accepted/completed
bomb guide. Same BombTutor event is seen twice in latest.log. Evidence/raw original
guide/owner graph/report SHA are retained in bomb-tutorial-source/.

## Exact source continuation

Original map01_lv005 owner100009 OnLeaderEnterTrigger100157:
checkself_bb.isDone → disable player movement/action → camera100048 → radio →
2s wait → camera100056 → radio →5s wait → TriggerServerEvent(BombTutor) →
setself_bb.isDoneTrue. It does NOT directly return the camera after this event.
The same owner OnGuideGroupComplete(guide_group_start_bomb1) runs BlendOutFromCamera
1.5s → SetEnablePlayerMoveTrue → SetEnablePlayerActionTrue. This is the missing
continuation prerequisite, not proof that generic camera blending needs a new RPC.
Unrelated server warning100015/Missing action0 is not used as the cause of this lock.

Original asset guide_group_start_bomb1 in bundlea0cc2a4542 has clientOnly0,
nullstart/autoClose/finish conditions, one type2media step with bomb/spawner pages,
GuideFreezeWorld start and GuideUnFreezeWorld end. Thus it expects server guide
acceptance and actual user completion. It is not an automatically fulfilled quest.

## Producer and recovery

Server previously ACKed109/BombTutor only. New data-driven ScriptEventTriggers
binding connects exact scene/script/event to the original guide. This missing
server accept producer is marked reconstruction: original client graph proves its
dependency and continuation, not the absent original server rule implementation.
Binding is guarded by exact SHA256 of the authored owner graph and Active owner.
ScSceneLevelScriptEventTrigger ACK remains before ScAcceptGuideGroup.
Wrong scene/script/event, inactive owner, stalegraph and already completed guides
do not accept. AcceptedGuideGroups prevents duplicate popup in one session.

Normal required-guide sync can recover after reconnect only from this exact source
owner's savedisDoneTrue marker and matching graph/Active state. Source writes it
after BombTutor; mere scene presence or quest position is insufficient. It does
not replay the camera/radios, mark a guide/quest complete, destroy wall, grant bombs
or force input/camera state. Actual client CompleteGuideGroup produces existing
ACK before normal OnGuideGroupComplete processing. Completed guide persists and
never reopens on reconnect. Original client owns popup/freeze and camera/input
release. Runtime/native release remains a client confirmation, not a server-test claim.

## Verification

Six new regressions: actual109 producer+ACK-before-accept, repeat no reopen,
real guide completion persisted/no quest skip; savedmarker recovery/idempotence,
completed recovery exclusion; unseen/inactive/wrongevent/foreign rejection.
Targeted6/6 pass. Full/smoke/scenario outcomes are recorded in current handoff.
No Core/client/live-save changes; userHotReload+reconnect should recover popup,
then closing the original tutorial should drive the source control-release chain.
Generic callback scheduler/camera actions, other tutorials and direct client-state
unlock are not implemented by this change.114repatriate warnings remain separate.

Final406/406 full tests pass,0warnings/errors; both externalsmokes/3scenarios,
Server/Inspect,audit/index15578/16806/698 anddiffcheck pass.
