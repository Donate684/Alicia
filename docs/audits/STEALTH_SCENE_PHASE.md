# RESTORED RECONSTRUCTION: retire the old stealth phase after e1m3 — 30 November 2026

## Fresh evidence and user scope

User reports combat near the repaired base triggers the early stealth failure and
throws the squad below the map. They explicitly clarify that this scenario should
not operate in the repaired-base phase and ask to check stale scripts/NPC states.
This is the same scene map01_lv001, not accidental streaming of another scene ID.
LevelDataLoader merges original sub-level files by sceneId, retaining all authored
NPCs/enemies/scripts for later demand. This is a catalog, not proof they should all
exist now. Visibility/defaultHide/show/hide/quest ownership and state-event producers
must select the live phase. These gates are partially restored; no complete original
server phase/existence table has been recovered. File-name membership in an early
mission is insufficient to hide a later reused NPC or permanent world object.

Report717c23b6e2c149aba0ff19e6269d9424, file131855, is truncated (events161..389).
Retained event371/103/seq253 has body `CgttYXAwMV9sdjAwMRIAGgAgAQ==`: same scene,
explicit empty position/rotation messages, reason1. Server echoed46 with origin0;
subsequent movement falls to Y=-150.51535. Actual prior transform is
(374.15607,117.61993,383.6944). Event370/111 resets the ten original stealth enemies.
e1m3 is already missionState3; script70004 still has checkpoint propertypos4.
Old wall-clock log tails include other sessions: the retained event371 is primary.
ZIP SHA, exact request, scope and source checksums: stealth-phase-source/evidence.json.

## Source facts / limits

Original scene script70004 listens globally to OnSquadInFightChanged, checks that
e1m3q5 is not processing and the leader is outside safe triggers70777/70778. After
failure it resets ten quest angels and switches on self_bb.pos to GetEntityPosition
70719/70721/70723/70746, default70767. pos4 points to70746 at
(463.33548,106.747696,409.5592), not the origin. Native GameAction.GetEntityPosition
23E4A00 calls EntityPtr.GetEntity2708F90 and returns Vector3.zero when missing.
The network trace proves a zero request; missing target lookup is the native path
consistent with that request. It does not establish that all active-stage checkpoint
streaming is restored. Code window/checksum retained with source graph.

Crucially, original main scene script5 has OnMissionStateChanged(e1m3,state3)→11,
11 checks GetMissionState(e1m3)==3,12 TriggerServerEvent("MoveSneak"). OnScriptActive
also runs this condition, so reconnect expects the completed-phase producer too.
Alicia had no MoveSneak handling. Perlica code also provides no implementation.
Exact original server relocation, spawn/despawn list and script retirement semantics
remain unavailable. Therefore disabling the obsolete controller and its owned
objects is a narrow, user-requested RECONSTRUCTION of this missing phase producer,
not a claim of having recovered the original MoveSneak implementation.

## Implemented boundary

Only map01_lv001/controller70004 after actual e1m3 completion is retired. Source
ownership covers10enemies and11interactives, no NPCs. Ordinary later mobs and Qin
40037 are not in that ownership set. This confirms the user's stale-phase hypothesis
for the stealth subsystem; it does not prove every old NPC/subscene needs hiding.
No blanket retirement of all event subscribers or completed-mission actors.

Common script state/gates reject activation, force activation, cache re-enable and
runtime execution; full context publishes Disabled and preserves checkpoint properties.
Source MoveSneak events and real mission completion notify37 and stream eligible
leaves. Real mission completion is published before37, preserving the original
client subscriber's battle-music cleanup. Initial/reconnect/AOI filtering and explicit create/reveal/reset paths all
respect the same boundary. Objects remain in authored data, not dead/killed; no quest
credit, reset or persistent mass-hide grants. Other maps with numeric70004 remain
unaffected. Active/unaccepted e1m3 is not retired by this policy.

An already queued same-scene reason1 origin reset after this phase is acknowledged
with the current transform and originalUpSeq, so the client can finish its fade.
It cannot write the origin or clear AOI. This guard is deliberately limited to the
retired phase; valid map/checkpoint teleports are unchanged. It is not a general
fix for missing dynamic teleport parameters or active-stealth checkpoint streaming.
Already falling live saves are not edited or automatically rewound.

## Verification

Four new regressions cover active/completed/controller state, checkpoint property
and reconnect persistence, owned-actor leaves and reset/reveal rejection, normal
mobs/Qin/other-map preservation, the exact recorded103 ACK and valid early checkpoint
travel. Final full suite/build/smoke/scenario status is in CONTINUE_STORY.md.
Server-only change; user Hot Reload/reconnect required. Actual client combat/fade
confirmation remains pending. Native standing enemy targets restored; loader intact.
