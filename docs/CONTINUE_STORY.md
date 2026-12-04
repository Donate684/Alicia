# New playthrough handoff

The previous profile is preserved. It cleared Face the Gorge and verified selected factory and map scenarios. The new playthrough reached the warehouse gate at the Hub Base.

The server baseline is commit `6facb97`, with 667 passing Alicia.Tests tests.

## E1m2 warehouse gate

In the December 3 report at 20:11, the final connection `901 → 301` succeeded in `q#115`. Packet 214 powered the warehouse receiver and relay. Switch `70693` still lacked `is_enabled`, and gate `70692` loaded without an explicit state.

The server derives switch state from the actual receiver circuit, bound to cable `70737`. The player operates the switch in `q#120`. Until then, the server sends the closed gate state.

A client snapshot showed `Inited` for the gate and switch and `Started` for the visible cable. After scene load, the server now starts their original script `70008` in `q#115` and `q#120` on the ruined Hub Base map. The map's `sceneStateConditions` switches variants when `mission_mai_e1m8_q#9058d4` completes. Tests cover activation after scene load, reconnect, the closed state before interaction, and the restored map. After Hot Reload and reconnect, the player saw the closed gate and switch. Operating the switch opened the gate and advanced the objective.

### Entering the warehouse zone

The December 3 report at 20:41 shows `mission_mai_e1m3_q#default` tracked at the open gate. Its authored entry stage has no objective or marker. Inside the passage, `mai_e1m3_hintMessage` triggers a hidden voice line. Farther in, `mai_e1m3_longshot` starts `q#1`, which has description `des_e1m3_001` and a marker. `WarehouseAreaStartTests` covers the sequence and requires entry into each area.

The client patch displays “Enter the warehouse” in the HUD for the empty `q#default` only. The player confirmed the hint at the gate. The authored quest sequence and area triggers remain in the original data.

### Level-up tutorial input lock

The December 3 report at 21:04 shows `q#4` and an `upgradeTutor` event from `map01_lv001/10004`. The client script locks movement and actions before the event and restores them when `guide_group_char_levelup` completes. The server acknowledged the event but omitted the guide acceptance packet.

The catalog binds this event to the guide in `q#3` and `q#4`. On reconnect, recovery requires the active script, its authored area, `10005.isDone=true`, and `10004.isDone=false`. The updated replay sends guide acceptance. The player completed the tutorial and regained control after Hot Reload and reconnect.

### Areas from previous quest stages

The report for “Meet Wulfgard” still showed areas `50001` and `50020` from previous stages. Hidden quest areas now load according to current quest and guide requirements and leave view when no requirement remains. Loading an older save clears persistent reveals with neither an owner nor a discovered scene-script reference. After Hot Reload and reconnect, the player confirmed that the old beam disappeared and Wulfgard's marker remained.

### Wulfgard

Wulfgard joins the operator roster after the follow-up conversation to the first meeting in the Western Wildlands (`dlg_e1m4q15`, `mission_mai_e1m4_q#3-2`). The player sets the active squad manually. Saves that already passed the conversation receive the missing operator on login. Slot 63 was removed from the server exchange and client storefront. The player confirmed the offer was gone.

### Valley crossing encounter

On entry to `map01_lv002`, the HUD showed only the quest title. The authored `mission_mai_e1m5_q#default` stage is empty. The next objective starts in `ma_e1m5_start`. The client patch adds “Continue along the path” to the empty entry stage. The player confirmed the hint after reconnect.

After `dlg_e1m5q1`, the group by the stairs stayed visible because restored visibility lasted for the entire mission. Two of its templates also appear in the campsite cutscene's `hideActors`. The server removes temporary visibility for the first encounter's original actors during the objective to follow Sos to the wanderers' camp. Replay of the December 3 recording at 22:23 removed actors `10004`, `10006`, `10034`, and `10038` from view when the dialogue finished. `q#2` remained active.

After Ajia's injection in `dlg_e1m5q7`, the client sets `10016.isdone` in `map01_lv002`. The server consumes one `item_quest_e1m5_inhibit` from the backpack and saves the consumption marker with the inventory. Replay confirmed the deduction on the treatment event. The player confirmed the dose disappeared from the existing profile after Hot Reload and reconnect. The follow-up conversation with Wulfgard (`dlg_e1m5q7_2`) remains a separate objective.

### Camp gate switches

In the December 3 report at 23:24, switch `1025` accepted `is_on` while gate `72` stayed closed. The server derives gate state from the authored `ElectricNode` links through the wire and receiver. Opening requires a battery-unlocked switch in the on position. Replay opened gate `72` and advanced to the objective to reach the second floor. The player confirmed both after Hot Reload. Upper switch `369` powers gate `81` on a separate circuit.

The December 4 client snapshot confirmed `369 → 1098 → 1061 → 81` and gate input `359`. The graphs for gates `72` and `81` animate on `OnElectricSignal`. They check the previous `is_opened` value, move the gate, then write the new value. A server write to a loaded gate could precede the handler and skip animation. Forced respawn also broke both connections to gate `81` in the snapshot. The server now saves the derived state and sends it on spawn. During play, the original power signal drives the animation.

At 00:07 the player confirmed that the upper gate closed and opened in one session. The client sent `81.is_opened=false` and then `true`. The server acknowledged both. The powered snapshot showed phase 1 and both connections to node `81`.

The temporary comparison hook was removed from the installed client patch. Gate logic runs through the original client graph, with the synchronization fix in Alicia. The [partial recompilation workflow](RESTORATION_TOOLS.md#partial-recompilation-for-unresolved-client-behavior) links to the offline experiment.

## Client verification

- Rotated standard poles and the distant story pole attach wires at their mount points. Two machines receive power when both footprints overlap a connected electric pylon's area. Reserve charge rises when there is surplus power.
- The Hub Base displayed `10/50` capacity and `0/12` transport poles. The Quarry showed limits of 70 and 12. The Research Park showed 60 and 12 after one +10 bonus.
- The Research Park global scanner played its activation, displayed the result, and updated its map icon.
- The global relay at the western Hub Base exit (`map01_lv001_power_gate_1`, actor `950004`) moved to the rocks at the player's position `(164.079, 116.46, 400.312)`. On login, the server updates the position in existing saves while preserving its identifiers. The player confirmed ground placement after Hot Reload and reconnect.
- Basic conveyors persist after placement. Individual and bulk dismantling work. The E prompt was absent in a profile with basic conveyor technology locked. Existing belts survived the fix.
- PAC output 6 accepted a resource selection. A server test confirmed that the port fed depot material through a conveyor into a crusher.
- The repaired Protocol Core and Assembly Station can be moved. After the fix, the moved core can start a power line. Its port menu requires both `FacConveyor=107` and `FacTransferPort=108`. The checked save had only 108. The moved core's port still needs verification with both technologies unlocked.
- A completed Research Park side quest stopped replaying its cutscene. The player reported better stability. Extended load testing is pending.

## Playthrough checks

1. Start a separate profile and retain access to the previous one. On first login, check zero starting Gold and Oroberyl, the Endministrator's EF.01 sword, and Perlica's EF.01 staff when she joins. Starting weapons follow the training series and weapon type. The exact original TAlpha starting loadout remains unknown.
2. Follow the story. At the first discrepancy, export a report from Alicia before reconnecting or using Hot Reload. Note the map, active objective, action, and observed result.
3. At the factory, repair the core and station, unlock the technologies in their normal order, and check the E prompt. Configure a PAC output, run material over a conveyor, and verify it again after reconnecting.
4. After unlocking both technologies, move the core and check the output menu, saved resource selection, and power. For belt rotation and dismantling, verify the route state after reconnecting.

## Crisis No. 1 - arena load and waves

The player confirmed the first group of six enemies three seconds after entering the trigger. Server tests cover all six waves and the exit. Full client completion, fog, the resilience bonus, and brief final invulnerability are pending. Crisis No. 2 and No. 3 have separate graphs. [Rift catalog](audits/RIFT_CATALOG.md).

## LV007

The client stalled in `LevelScriptManager.OnAfterLevelDataLoaded` after entering `map01_lv007`. The checked manifests contain configuration and placements. The scene files referenced by the editor config are missing. Further verification needs a client package that includes those files. [Report and manifests](archive/CONTINUE_STORY-20261203.md#проверка-загрузки-lv007).

[Subsystem map](CURRENT_GAMEPLAY_STATE.md) · [Diagnostics](RESTORATION_TOOLS.md) · [Fix history](archive/CONTINUE_STORY-20261203.md)
