# E1m5 Soth dialog investigation — 2026-11-28

## Open issue: guidance must lead to the actual interaction

The user explicitly rejected the manual instruction to walk elsewhere as a solution. Correct: the successful area entry establishes that the dialog can run, but does not establish correct navigation. The current task is to identify and repair the client's marker/actor/entry-area disagreement. Do not close this issue merely because a tester can find the area by coordinates.

Native collection for the actual MissionSystem tracking and pending mission-area methods has been prepared in isolation; tools/Alicia.NativeDiagnostics/guidance-targets.tsv contains the targeted request. At this handoff the client is still running and no diagnostic loader replacement has occurred. User was asked to close the game. Installation requires the ordinary verified-backup workflow, then a user-controlled launch; do not launch gameplay automatically. Existing exports and saves stay intact. The temporary collector is instrumentation, not a gameplay or navigation fix, and must be restored to the original loader once captures are complete.

## Client confirmation — 2026-11-29, 02:07 Kyiv

The next report (`episode-20261129-000345-994-f5f76e3a6ceb46fe9e9bcc3fb8f15be3.zip`) has112 commands and matches the corrected engine in offline replay. Detailed output confirms actor10035 already has the script-derived position267.21/26.34723/0.18. Thus this report does not demonstrate that SetNpcTransform is still unsupported.

After q#3 acceptance (event75), recorded leader positions came no closer than8.692956m to the original ma_e1m5_zoids center267.715/26.822678/-0.113 (event95:270.15073/26.362858/8.219063). The area has an explicit TriggerObserver shape2 and radius2. Original InteractiveTemplateData exports independently identify shape1 on data_int_mission_area_box (`main/47a60544a9.ab`) and shape2 on data_int_mission_area_sphere (`main/567bc7f274.ab`); template names alone are insufficient because the instance overrides shape.

Asked to walk another8–10m through the camp, the user confirmed the dialog starts there. At02:07:51.933 the real client sent CsFinishDialog dlg_e1m5q6 with7 trunks. Fresh live state then showed q#4 Processing, waiting on CheckBuildingStateInArea storager_1 in buildingarea_e1m5_storagebox. This is actual client confirmation of the area-driven dialog, without forcing the dialog, expanding its trigger, changing saves or completing a quest by GM.

Conclusion: approaching the visible actor in the reported trace had not entered the actual dialog-start area. The client can start this cutscene at the area. Do not diagnose this occurrence as a missing server hero teleport or scheduler failure. Exact visual tracking-marker/actor/trigger alignment is still not established; no UI/marker correction is claimed. The earlier reply-order and transform changes address separate server defects, but neither should be presented as sole proof of the original symptom's cause.

Independent remaining defect found during geometry inspection: MissionManager.ContainsLeader currently requires size and therefore does not recognize radius-only spheres server-side. It was not needed for this client's q#3 dialog start and was not changed in this follow-up. Future shape support should use the original template/instance geometry and tests, not broaden the live area as a workaround.

## Follow-up: SetNpcTransform — 2026-11-29

The user reported the blocker still present after the earlier ordering change. That change must not be described as fixing the reported conversation. Current live HTTP state was unavailable (server stopped); work used the newer exported episode `episode-20261128-202757-435-a59ba85b6543443c84438253a419ae8b.zip` and original assets. The earlier q#4 observation described a different session, not the current save.

Implemented the original SetNpcTransform action for constant logicId and finite constant vectors. Effects are merged through the production executor, stored per player/scene, used by initial/late NPC spawn and AOI, sent as movement for already-visible actors, and included in world saves and diagnostic checkpoints. Shared lv_data objects are not modified. Dynamic parameter forms explicitly block instead of reusing stale constant fields.

Tracked actors can arrive after the client executed OnScriptActive. Before revealing them, the server derives placement from their owning graph only when every action is a pure placement/control-flow action. It evaluates a cloned runtime through the same interpreter, respects disabled/quest gates, never activates the graph and never replays gameplay side effects. General graphs still require normal event execution; this is not a generic continuation scheduler.

On the actual 232-command recording, replay event75 now emits actor10035 at `(267.21,26.34723,0.18)` instead of `(269.785,26.345358,7.528818)`. The final checkpoint retains that original-script placement and leaves q#3 Processing. Exact old replay intentionally differs. The source branch is active for q#3..6, and its other branch sets `(269.529,26.34536,7.528818)`. No coordinates were guessed and no real dialog was auto-completed.

The original q#3 clientActionMap points to action17, a StartDialogAction for dlg_e1m5q6 (raw mission MonoBehaviour reference1002). The dialog's participant placement is expressed by client DialogTeleportEntityActionData. The server's MainCharMoveTo/client blocking boundary remains unchanged. There is no evidence yet that server-driven movement of the hero is the missing step. Yellow tracking graphics alone do not prove a specific trigger mechanism.

Validation:231 tests passed, both external smoke tests passed and all three scenario regressions passed. Tests assert the actual original q#3 coordinates both at scene load and after q#2 completion, plus isolation/AOI/world/checkpoint behavior and refusal to run impure placement graphs. The original scene-travel ZIP/hash is retained; its scenario explicitly allows the new transform state and asserts the pre-q#3 branch. This proves server placement correction, not successful original-client cutscene rendering or trigger completion. User gameplay verification remains required. No assistant game launch, Hot Reload, save edit or quest advancement.

## Observed evidence

- At 22:14:02 Kyiv time, real `CsFinishDialog dlg_e1m5q3` completed q#2. Before replying with `ScFinishDialog` (sequence349), Alicia sent q#3 Processing, its objective and actor10035 (`npc_0029_zoids_g01_i002`). The response arrived last. The user then reported the actor visible but no conversation interaction.
- Fresh state confirmed q#3 Processing, waiting for `dlg_e1m5q6`. No quest/save repair was performed.
- At 22:19 the user reconnected. At 22:19:22 a real `CsFinishDialog dlg_e1m5q6` arrived and q#4 became Processing. Reconnection preceded recovery; this does not by itself identify the client's internal failure.
- The original selector was recovered read-only from bundle `main/55ea11ed6c.ab` (main.json asset5997, bundle3240). It offers `dlg_e1m5Zoids`, conditioned on q#6 state3, rather than q#3's `dlg_e1m5q6`. Absence of a manual interaction at q#3 alone is therefore not proof of a broken selector. The latter dialog belongs to the quest's client action map (q#3 action17). The partial local selector JSON was a one-byte empty export, not usable evidence about original contents.
- Original level script10011 positions actor10035 at `(267.21,26.34723,0.18)` while q#3..6 is Processing. Alicia currently diagnoses SetNpcTransform as unsupported and sends the lv_data default `(269.785,26.345358,7.528818)`. This is a separate confirmed implementation gap, not resolved by the response-order change.

## Recording scope

The 22:14 Export button exported the episode stopped at 22:09:34, not the new failure. Copy Bug Report then saved `episode-20261128-201618-117-02913a4ec453499d9c20f6cdb2fe6e29.zip` under the user's Alicia diagnostics directory. Its rolling window has235 commands, events513..747, is truncated, and starts after the offending dialog transition. Both pre-fix and post-fix replay match that window. The transition evidence above is from the attached/export-time detailed packet log, not a replayed CsFinishDialog. Keep this distinction when using the generated reports. Real bundles stay outside Git; attached log tails may contain login credentials.

## Change and limits

HandleFinishDialogAsync now replies with the original correlation and dialog/trunks before dispatching OnServerDialogExit and quest/script/entity effects. This prevents the server from publishing a new dialog lifecycle while its previous completion RPC is still pending. It is a general ordering correction, also relevant to other graphs; the guide-completion handler already uses this pattern.

Two synthetic TCP cases failed before the change and pass afterward: E1m5 q#1→2 and q#2→3. They check the first response/correlation/payload, next stage, NPC10035 and no automatic completion of the next dialog. This establishes the ordering contract. It does **not** prove the original server's packet order or establish that this was the sole cause of the reported client symptom. No post-fix client confirmation or Hot Reload has been performed by the assistant.

## Prevention

- Scenario ExpectedFirstOutgoingCommands asserts input→first-output IDs per event, including rejection of a missing input. The existing dialog ZIP/hash is preserved; its scenario intentionally permits historical byte/order differences but requires341→131 first, the previous quest/barrier endpoint and required outputs. Two negative cases verify that the assertion detects the wrong response and absent input.
- Keep TCP lifecycle tests alongside endpoint tests. Matching endpoint state or a bug-preserving replay is insufficient.
- For a new error after Stop, use Copy Bug Report / `diag export-current`; ordinary Export prefers the frozen episode. Start before reproduction, Stop at the error, Export before Hot Reload. The user operates these buttons.
- Future preventive actor checks should follow quest→client action→dialog selector→actor→owning graph transforms, with original source validation. A visible tracking actor is not proof of a selectable conversation. Do not unlock every NPC, force dialogs, or complete quests as a workaround.
- Remaining work: implement/test general SetNpcTransform including late reveals, AOI, per-session isolation, save/reload and checkpoint replay; respect area-start gates for later quests; extend resource diagnostics to flag empty JSON exports. None of these gaps is claimed fixed here.
