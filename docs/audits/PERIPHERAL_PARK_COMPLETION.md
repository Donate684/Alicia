# Peripheral Park dialogue → Research Center mission — 1 December 2026

## Observed boundary

User reports that after the conversation `Troubles at the Peripheral Park`
remains as an empty HUD heading. Their Alpha/Kyostin comparison screenshot shows
the next mission `Deep in the Research Center / Enter the Research Center`.
This video comparison is user-supplied evidence; the agent did not independently
review the full video or recover the original server succession graph.

Fresh detailed log13:09:28.824 receives actual341/UpSeq473,
`dlg_e2m2q11`,15 trunk IDs.131 is already correctly sent before effects.
At13:09:28.886 the server completes q11, then13:09:29.023 activates q1_3.
That successor has no objectives. There is no old-mission completion/new-mission
acceptance. Fresh read-only state13:15:09 matches: map01_lv005,
623.095/100.835/542.531, tracked e2m2; sole visible main q1_3 plus hidden
q2_2/q2_5/q5_44. The old12:51 ZIP is a different episode and was not used as a
new dialogue recording. Current selected log lines/snapshot/hashes are retained
in peripheral-park-completion-source. No new ZIP was exported for this step.

## Source facts versus reviewed reconstruction

Original e2m2 source and catalog have q11's CheckTalkFinish(c1e21159,dlg_e2m2q11),
a terminal StartDialogAction on its client start port and explicit NextMissions
link to e2m3. The original dictionaries append q1_3 after q11 as the immediate
next nonhidden entry. Original q1_3 is AutoSucceed, actionless, objective-free,
without an area/level gate. Dictionary order is not original server succession.
The inspection tool labels StartDialogAction as outside its audio/radio
presentation whitelist; that is not evidence of a broken dialogue action.

Original e2m3/q0 is independently verified setup-only: no actions/conditions,
no hidden successors, first visible/AutoSucceed/trigger4. Existing entry evidence
already admits it. Its real successor q1 waits for ReachDestination(ma_e2m3_01),
condition69275694. It is not completed by accepting e2m3.

The user-observed ending is represented as a catalog-SHA-bound REVIEWED terminal
entry in mission-arrival-evidence.json (historical resource/class name retained).
It sets e2m2.CompletionQuestId=q11 and validates its sole exact talk condition,
map, explicit next mission and exact immediate empty legacy successor. This is
a bounded reconstruction of the terminal boundary, not a rewritten complete
e2m2 route or a global rule ending missions at their last numbered dialogue.
All original quest definitions/hidden content are retained. Ordinary mission end
retires remaining old-mission runtime entries using the existing cleanup policy.

## Normal flow and existing-save recovery

Real341 in the original map now completes the real q11 condition, ends e2m2,
grants its ordinary reward once, accepts/tracks e2m3 and exposes its real q1 area
goal after the verified q0 setup.131 still comes first. Same-map acceptance does
not teleport or satisfy the destination goal. The Rift×10 policy does not scale
ordinary mission rewards.

The exact sole visible legacy q1_3 on the same map proves the previous linear
server already passed q11. ReconcileTerminalQuests can restore that reviewed
terminal completion during ordinary requirement sync/load. It does not send a
new341 or publish q11Processing, so its start/dialogue is not replayed. It never
marks q1_3 itself complete or rewards it. Earlier/unfinished-dialog/parallel main/
wrong-map/unlisted later states do not recover. Generic LoadFromSave stays
faithful; the real production sync performs the bounded repair. Other empty
stages/missions and the complete order of e2m2 remain outside this correction.

## Verification

Nine PeripheralParkCompletionTests pass: production341 with the15 decoded log
trunks and473 correlation, normal completion and exact legacy88 recovery at the
fresh position, actual mission/objective notifications, next q1 incomplete,
no old q1_3/q11Processing publication, no24/46 travel, ordinary reward amounts
and duplicate/reload idempotence, five negative recovery states plus wrong actual
dialogue/map. Both positive cases failed before the correction. A full inventory
snapshot assertion was narrowed to reward quantities because ordinary first88
legitimately initializes factory quickbars; that is independent of reward replay.
Full454/454 tests, both external smokes and three pinned scenarios pass;
Server/Inspect builds0warnings/errors, audit/index15578/16806/698 regenerated.
The nine focused tests passed again after explicit next-HUD wire assertions.

This is production-handler regression using a request reconstructed from decoded
detailed log fields, not a new recorded-episode replay or simulated client render.
Actual next HUD still needs user Hot Reload and reconnect. No live-save edits,
GM progression, assistant gameplay/Hot Reload, Core/client/translation changes
or forced dialogue replay were performed.
