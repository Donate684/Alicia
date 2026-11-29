# Native NPC guidance evidence — 2026-11-29

The user requested a real guidance correction, not directions to a hidden trigger. Captures below use the original TAlpha methods through the temporary read-only native collector. They do not patch gameplay methods. Local source evidence: Client/AliciaDiagnostics/1795911371736 through1795911626155; symbol maps include class/method names and RVA, with bounded code windows. Process base during collection was7FFB14C70000. No game operation, save restoration or quest completion was performed by the assistant.

| Original method | RVA | Observed behavior |
|---|---|---|
| NPCTrackingInfo.GetTrackData |22AB3F0|Tries live NpcManager lookup by trackerNPCId (26F4540); reads actor root component and its node position. The alternative path obtains level NPC data via266E2A0 and26A5080. A correct packet alone does not prove a correct client marker. |
| GameplayNetwork._Handle_ObjectEnterView |22A5400|Collects NPC spawn data via2659730, then invokes SpawnNpcs265FE10. |
| GameWorld.CollectNpcSpawnData |2659730|Copies only common_info.templateid_ (+28), id_ (+18) and belongLevelScriptId_ (+40) into the spawn request. It does not copy common_info.position_ (+30) or rotation_ (+38). These field offsets were queried from Proto.SCENE_OBJECT_COMMON_INFO. |
| GameWorld.SpawnNpc |265FCE0|Uses LevelNpcData position (+34) and rotation (+40); matching field offsets were queried from LevelEntityData. Sending a corrected CommonInfo position is insufficient for this path. |
| SetNpcTransform.Execute |2418D10|Evaluates target/position/rotation parameters and calls GameAction.SetNpcPosRot23E75E0. |
| GameAction.SetNpcPosRot |23E75E0|Resolves EntityPtr.GetEntity2708F90, then its NPC root/controller; branches directly to return if the actor/controller is absent. Calls controller placement249C6C0 only for a live actor. No deferred application to a later actor is scheduled in this method. |

## Packet ordering correction

Update: the user subsequently confirmed the actor-readiness navigation correction, then reached storage placement q#4. The collector remains installed at the user's explicit request for ongoing client work; do not automatically restore it after this confirmation. Earlier pending-confirmation/removal wording below is historical. Construction follow-up: CONSTRUCTION.md.

The real episode at02:03 sent q#3 Processing and script events before actor10035 / area10061 appeared. Therefore the original client placement action could run while its target did not exist. Earlier server-side SetNpcTransform work corrected server state and packet fields, but the native spawn path above ignored those fields. This explains why packet-only regressions could pass without fixing the rendered actor or marker.

PrepareQuestActorsBeforeNotificationsAsync now materializes required NPCs and mission areas before publishing state changes that start client actions. It derives server placement through the existing pure-placement resolver. It does not expose unrelated enemies/interactives/barriers, activate arbitrary scripts, replay dialog completions or stream a newly accepted cross-map destination into the old scene. This ordering lets the client's own original SetNpcTransform find the actor and move the NPC/controller used by live tracking.

DialogLifecycleTests now require actor10035 and area10061 to precede the q#3 notification, alongside the previous RPC correlation/placement/no-auto-completion assertions. Initial test run exposed another dependency: barrier properties were only incidentally persisted by a later reveal. ApplyScriptEffectsAsync now explicitly persists changed interactive properties regardless of AOI/reveal activity; the existing barrier persistence regression then passed.

This is a native-supported explanation and a tested server packet-order change. Final rendered NPC/marker/trigger alignment still requires the user's post-Hot-Reload check. Do not label the navigation issue solved until that check. Exact read-only capture and restore instructions are in tools/Alicia.NativeDiagnostics/README.md; the current loader rollback uses baseline108578251C20BFADEAD8F52AEA869ED6C2DB1A392BE1A051F9AE7187C19764AD, not the older historical loader.
