# Chasm Ankhor: silent pulse waves — 2 December 2026

Fresh490597e7 report11:32:53 UTC,234inputs769..1002, matches screenshot
Pulsing through the Chasm, current e2m7/q6c5683, core30164 at
307.75998/60.104/717.01996, owner30002. The core is alive, visible, is_onTrue;
UsedTrue, TimeLineFinishedFalse, DialogFinishedFalse, blackboardstop0.
This is not the old e2m5/core30462 report. Before the new export, the latest
archived report was13:17; fresh live/production logs were also checked.

## Original behavior and defect

Source map01_lv006_lv_data_sub03.json, script30002 graph SHA256
303F847803FE336A84EA0E166262C22CFBC48D5ED14452D1833A19E731B1B06C.
OnMusicBeatEvent174/beat512 →175 tests Used, false permits the native wave chain.
OnSafeZoneScanHit149 inspects shelter proximity; its hit chain applies
buff_common_stunned and buff_levelscript_wavecore_damage, followed by the
original black screen/return sequence. Waves are authored, not inferred from art.

OnScriptActive179→180 is exactly Used = NOT GetTargetPropertyBool30164.is_on
(getter181→invert182). For the living on core the correct result is false.
Quest-linked activation logged13:29:45 correctly starts this owner. The initial
hypothesis of late activation was superseded: unlike e2m5, this quest directly
requires its owner's DialogFinished. The actual shared bug is missing live
getEntityBool in normal quest/scene/proximity activation calls. Legacy getter
fallbackfalse became invertTrue, producing an impossible UsedTrue live core.

The provider is now passed through normal quest and pre-scene startup, both
production proximity callers and the prepared-Active StartShape continuation.
Unknown values remain unknown through the real provider. This is a shared input
wiring correction; no global wave simulation or fake damage is added.

## Recovery of the already captured state

WaveCoreStartupStateService projects only the original pure assignment for the
exact source hash/quest/condition/actor/template/owner. Requires Active, visible
live core/is_onTrue, UsedTrue, both timeline/dialog flagsFalse, blackboardstop0,
no committed cache steps or consumed progression/server events. Dead/off/hidden/
progressed/changed-source cases are excluded. No script/header/event restart,
cutscene, quest credit, teleport, respawn or unrelated property change.

Detached level_scripts save is committed before runtime update or49 false
notification. Failure leaves UsedTrue and sends no correction; normal movement
can retry. Repeating after repair does nothing. User Hot Reload + movement (or
reconnect) uses the recovery through ordinary server code; no live saves edited.
Native wave timing/visual/damage/return still require user confirmation after49.
The full post-destruction cutscene/dialog sequence is not declared verified here.

## Verification

9 ChasmWaveCoreTests pass: actual production quest activation, exact captured
state/49/nativefalse/property durability/idempotence with unchanged missions,
dead/off/hidden/timeline/stopped/source rejection and failed-save retry.
Strict234-input real-report scenario pins original ZIP/hash and checksUsedFalse,
unchanged whole Missions, liveis_onTrue, no timeline/dialog completion, unchanged
deaths and coordinates. Fixture: chasm-wave-source/wave.scenario.json.

Final full suite567/567 PASS (2m21s); both required smokes,3synthetic scenarios
and strict234-input real replay PASS. No actual native wave confirmation yet.
