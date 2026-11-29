# Script runtime and restoration tooling: validation and deployment

## General construction context and storage placement — 2026-11-29

- Final suite236 passed; full solution build0 warnings/errors, both external smoke tests and all three pinned scenarios passed. Diff check passed; audit/index regenerated.
- Five new ConstructionRegionTests cover all five authored factory regions, native DepositBox component bindings and protobuf roundtrip, original radius50 objective geometry, wrong-map/outside-area rejection, production handler placement/one-item consumption/save/quest advancement, no-item and invalid-scene rejection without mutation, post-reply region publication and existing-region switching. Test saves are isolated in temporary roots.
- Current original-client preview fails before a placement request reaches the server. Old context only described the home map; area sync used the wrong scene/area IDs. Fix initializes introductory base areas, partitions region context and implements storage placement representation. Later UI-gated scan areas remain locked; no claim of complete scanning, factory simulation, storage transfer or unrestricted construction on every map.
- User closed Alicia, Core/App rebuilt. Client placement check is pending user reopening/reconnecting; no gameplay launch, Hot Reload or live-save edit performed. Existing report ZIP retained. Details: investigation-e1m5/CONSTRUCTION.md.
- User confirmed Soth guidance fix and explicitly requested keeping the current diagnostic collector installed. Prior removal instructions below are superseded; verified normal-loader rollback remains preserved.

## Native-supported actor readiness — 2026-11-29, 02:22+

- Final full suite231 passed; both external smoke tests and all three scenarios passed. Server/Inspect build0 warnings/errors; diff check passed; audit/index fingerprints regenerated.
- Native captures show NPC spawn packets discard CommonInfo position/rotation, and client GameAction.SetNpcPosRot requires a live NPC/controller. PrepareQuestActorsBeforeNotificationsAsync now sends needed NPCs/mission areas before quest lifecycle notifications. DialogLifecycleTests assert actor10035+area10061 before q#3 Processing. No destination-map AOI is sent early.
- Earlier actor materialization exposed interactive-property persistence depending on later reveals; ApplyScriptEffectsAsync now persists property effects explicitly. Existing story-barrier regression failed on the intermediate version and passed after this correction.
- User exported episode-20261129-002227-355-09c7622393d84de9a3eff198526d4e3c.zip. User has now been asked to Hot Reload, reconnect and check guidance by following the normal marker. No post-change client confirmation yet. Temporary native collector remains installed with verified normal-loader rollback108578...; restore when collection/check ends. Detailed evidence: investigation-e1m5/NATIVE_GUIDANCE.md.

## Live Soth confirmation — 2026-11-29, 02:07 Kyiv

- Latest112-command episode matched the corrected engine. It showed the corrected NPC transform but no entry within the radius2 start area (closest recorded leader distance8.693m after q#3 acceptance).
- User walked into the area and confirmed the dialog starts. Actual CsFinishDialog dlg_e1m5q6 (7 trunks) at02:07:51.933 and fresh /debug/state confirmed progression to q#4.
- No additional gameplay code, save edits, GM completion or trigger widening in this follow-up. Existing231-test results remain the code baseline; this confirmation adds real-client evidence for the area's dialog start. Visual marker alignment is not verified. See investigation-e1m5/NPC_DIALOG.md.

## NPC transform follow-up — 2026-11-29

- Final suite:231 passed,0 failed/skipped; Server/Inspect build0 warnings/errors; both external smoke tests and three scenarios passed.
- SetNpcTransform supports constant logicId and finite constant vectors, per-player scene/AOI/spawn/save/checkpoint behavior. Pure placement graphs can reconstruct late tracked-actor placement without activating the script or replaying gameplay side effects. Dynamic forms explicitly block.
- Latest real episode:232 commands; event75 now sends Soth10035 at original script10011 q#3 position267.21/26.34723/0.18. Quest remains Processing, exact historical output/state intentionally differs. Scene-travel baseline ZIP/hash retained, desired placement assertions added explicitly.
- The user reported the prior reply-order change did not resolve the blocker. Current server was stopped; no post-transform client confirmation, launch, Hot Reload or live-save edit. Hero/dialog choreography remains client-owned and unverified here. See investigation-e1m5/NPC_DIALOG.md.

## E1m5 dialog lifecycle follow-up — 2026-11-28

- Final suite:225 passed,0 failed/skipped. Two new TCP cases failed before the change, then passed; two negative scenario assertion cases also passed.
- Server/Inspect build:0 warnings/errors. Both external smoke tests and all three pinned scenarios passed. `git diff --check` passed.
- ScFinishDialog now precedes dialog-exit/quest/script/entity effects. The dialog fixture ZIP/hash remains unchanged; its scenario permits this intentional ordering change while asserting341→131 first and preserving endpoint checks.
- Real current-window recording:235 commands matched both before and after the fix because the bounded retained window starts after CsFinishDialog. The offending transition is in the detailed log attachment; do not claim it was replayed. See investigation-e1m5/NPC_DIALOG.md.
- User reconnect preceded real dlg_e1m5q6 completion and q#4. Post-fix client behavior remains unconfirmed; response ordering is tested, sole causality for the UI symptom is not proven. SetNpcTransform remains unsupported. No assistant gameplay, Hot Reload, live-save modification, client or Core change. Existing uncommitted work preserved.

## Previous tooling validation

Verified on 2026-11-28 against baseline commit b1c0f87 plus the uncommitted audit/runtime/tooling changes in this checkout.

- Final full in-repository suite: 221 passed, 0 failed, 0 skipped.
- E1m2 inventory/gathering/crafting/repair external smoke: passed.
- Story progression external smoke: passed.
- Server/Inspect and final App builds: 0 warnings, 0 errors. App compiled bindings validated by build.
- All three pinned offline scenario regressions passed: movement/tree harvesting, dialog exit/barrier state, scene travel/load handshake.
- CLI end-to-end validation: replay matched the scene-travel fixture; recorded quest explanation and English episode reports generated; neutral reference export/import/semantic comparison matched; verification of 700 declared local exported resources returned no findings.
- Dependency index: 15,578 nodes, 16,806 links, 729 investigation findings. Findings are not proven bugs. Original graph inventory: 91 files, 250 embedded graphs, 17 scenes, zero source JSON parse failures.

The 12 new tooling cases cover private runtime checkpoint restoration, real TCP capture and same-handler replay, merged movement, live-save isolation, deliberate packet/state divergence, rolling eviction, stopped episode preservation and discontinuities, async-local time/RNG/save roots, archive integrity/version rejection, dependency links, reference normalization/provenance, resource mismatches and escaped state-change paths. Synthetic fixture generation is opt-in. The previous graph regressions remain in the full suite.

Alicia was closed by the user and rebuilt in its normal Debug output directory. The Diagnostics menu and Copy Bug Report integration are installed; the application has not been reopened automatically. Core contracts, client DLLs, localization and live player saves were not changed. No game launch, Hot Reload, GM advancement or in-game confirmation was performed. Working-tree changes remain uncommitted.

Generated English AI report: restoration/NEURAL_HANDOFF.md. Complete indexed payloads/dependencies/source hashes: restoration/restoration-index.json. Parameter/ownership evidence: restoration/capabilities.json. Commands and archive format/limits: ../RESTORATION_TOOLS.md. Audit runtime fingerprints and graph inventory were regenerated from current sources.

Important limits: offline replay reproduces recorded Alicia behavior, including bugs. It cannot establish original-client correctness or produce missing client callbacks. Replay is session-local; cross-session global-counter interleavings can diverge. Capture is bounded and memory-only until ZIP export; Hot Reload loses unexported captures. Stopped episode checkpoints are frozen; attached logs/state-dump reflect export time. Original resource extraction completeness needs an independently sourced inventory. Wait/callback scheduling, missing script event producers, ShowSceneDecoration/GroupCar and the deferred map01_lv002 spawn-position issue remain open gameplay work.
