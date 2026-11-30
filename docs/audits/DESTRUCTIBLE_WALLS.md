# Bomb hit on destructible union: persistent broken state

1 December2026. User reports bombs/logspam and wall collision remaining.
Fresh5303706f/222650 report plus latest.log record84/default on30203 twice with56
ACK only. e2m2q4 checks exact30203/is_brokenTrue, not actor death. See retained
report SHA/requests/state in destructible-wall-source/report-evidence.json.

## Original client contract

Original data_int_destructible_union from bundle4291ab5952 has defaultis_brokenFalse
and an important save key for it. OnIntReceiveAttack gates TriggerServerEvent(default)
on skillId matching buff_common_character_bomb_countdown OR its_2 variant. No skill
ID is carried in the observed84 request; the reported hit is client-gated, not a new
server damage simulation. OnPropertyChanged(is_broken) and OnEntityStart both call
SetAnimatorBool(is_broken,self_bb.is_broken). The original model/animator owns the
visual/collision transition; deleting the entity is not that template contract.
Full original typed asset including configJson/graph is retained in original-template.

## Server implementation

Exact int_destructible_union+default now handles every source placement/map, not an
ID30203 special case. Require alive/streamed actor/current scene; request property
overrides are ignored. Build detached world candidate with is_brokenTrue; successful
TrySaveWorld precedes runtime update and28/ClientOperatefalse, then correlated56 and
normal real property/quest/script evaluation. Failed save retains old runtime state,
publishes no break/quest effect. Repeat resends true property+ACK only, without
replaying property events/rewards. Actor remains alive; no32/delete/fakekill/hide.
Normal reload/startup restores true property to source initializer, preserving
broken world state. No bomb grant, arbitrary static geometry removal, quest skip,
manual live-save edit, Core/client/native changes or broad attack bypass.

## Separate noise

Repeated114 is CsSceneSetRepatriatePoint, an unhandled periodic return-point update;
legacy fallback labels it ScMissionFailed because command numbers overlap by
direction. This was already present before the bombs and is not proof of an explosion
failure. Its protocol/persistence/logging cleanup is separate and unchanged.
Previous bomb-guide fix now has real332completion followed by movement and84hits;
this is observed progress beyond the locked-camera point, not an all-client guarantee.

## Verification and limits

Seven regressions: real30203/default with forged unrelated/requestfalseprops,
true28/ClientOperatefalse/correlated56, actualq4condition progression, noactor death,
disk/reload, repeat no script/reward notifications; other-map same-template contract;
wrongevent/foreign/hidden/dead rejection and failedsave exactworld preservation.
Targeted7/7pass. Initial analyzer warning on repeated constant-array assertion was
removed; final full/build/smoke/scenario outcomes in current VALIDATION/handoff.

Actual client animation/collision passability remains to be confirmed after HotReload,
reconnect and another bomb. These server tests prove persisted/wire/quest behavior,
not Unity collider state or authoritative verification of actual bomb skill hits.

Final full413/413pass,0warnings/errors; bothsmokes/3scenarios, Server/Inspect,
audit/index15578/16806/698 anddiffcheck pass.
