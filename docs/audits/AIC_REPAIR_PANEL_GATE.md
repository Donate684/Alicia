# Repair PAC panel blocked after reconnect — 2026-11-30

## Current evidence

User confirms physical PAC is visible but offers output ports/facility details;
video reference instead highlights the whole PAC and opens repair/tutorial.
Fresh report002042/session1d45cf6baa75425cba7ea07d1dfeb222 SHA256
1D27906169C36CB26E60895C6D00635DB05863FA427C7BE03B50BC7FFBEA1C54.
Map01_lv001, current main e1m9q6049a1, repair objective e6f24c33=0.
Login200 sends Repair.Buildings=[repair_sp_hub_1_1,node8]; no completed repair
or request225 is established. Thus a repaired save is not the observed cause.
The visible model establishes only that physical placement now renders.

## Original client gate

FactoryTable.buildingPanelUnlockData.sp_hub_1 requires completed cf0c57 and
otherwise plays radio_e1m9_hub_hint. Original factoryuihelper.lua checks that
gate BEFORE GetBuildingRepairId and FacRepairBuilding. User screenshot subtitle
matches this hint. Original native MissionSystem.IsQuestCompleted22CCEC0 reads
GetQuestData22CA030; existing quest must have state3. If absent, it checks whether
the WHOLE owning mission is completed. It does not infer completion from a later
current quest. GetQuestState22CA2F0 has the same fallback.
Read-only captures are retained in factory-repair-source/panel-gate/; previous
collector target file was restored. No client code changes, hooks or gameplay.

Actual login110 contains only active gpl4q1/e1m9q6049a1 and mission e1m9state2.
cf0c57 is absent. Server CompleteQuestAndAdvance/AdvanceReviewedRoute removes
finished main stages from _curQuests; IsQuestCompletedOrPassed knows those stages
are passed, but BuildSyncMissionPacket never projected them to the client. Therefore
client panel admission loses the required conversation after reconnect.

## General server fix

BuildSyncMissionPacket(catalog) now merges a presentation-only history into110:
for processing missions, source/reviewed ProgressionQuests before the first active
main stage, non-hidden/non-optional, already satisfying IsQuestCompletedOrPassed.
Existing explicit states win. Route-excluded branches, future stages, hidden and
optional content are not inferred. No processing-state mutation, lifecycle calls,
rewards, key charges or persistent quest edits. All three server producers (login,
GM sync and session sync) supply the actual catalog.

Repair remains state2 until the user's actual request225 succeeds. No skipGuide,
forced quest completion, blanket unlock or model state override was introduced.
The optional catalog-less overload preserves callers that only need stored states.

## Validation

Three MissionClientHistoryTests cover e1m9 and another map/stage e1m5, exact past3,
active2, future/hidden/optional exclusions, reload and byte-equivalent exported save.
Full suite and final build are recorded in CONTINUE_STORY.md/VALIDATION.md.
Both external smokes and three pinned scenarios pass. Real226 retained-input replay
matches with0issues; its retained window excludes login, so it proves unchanged
ongoing gameplay, not the new login packet or actual repair UI.

## Client confirmation

User Hot Reload and reconnect (Server only; Core unchanged), approach same PAC,
select its main facility interaction, verify Repair panel/one-key cost. The current
stage must stay Repair PAC until actual repair, then continue with authored dialogue
and tutorial. Actual click/cutscene/tutorial remain unconfirmed. If the repair panel
still fails, capture the next report and inspect exact nodeId/level repair lookup;
do not assume this server test establishes final original-client behavior.
