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

The December 4 report at 11:20 showed two previous-stage areas still streamed on `map01_lv002` while `mission_mai_e1m7_q3` tracked area `30027`. The earlier lifetime rule covered the box and sphere templates and omitted the plain `int_mission_area` used by areas `20004` and `20005`. The plain template now participates in the same temporary quest demand. Legacy reveal cleanup checks parsed entity IDs and exact area names so a similarly numbered script reference does not retain a stale area. Replay removed both old actors from view and retained the four supply chest records. The original client still needs a visual check.

### Wulfgard

Wulfgard joins the operator roster after the follow-up conversation to the first meeting in the Western Wildlands (`dlg_e1m4q15`, `mission_mai_e1m4_q#3-2`). The player sets the active squad manually. Saves that already passed the conversation receive the missing operator on login. Slot 63 was removed from the server exchange and client storefront. The player confirmed the offer was gone.

### Valley crossing encounter

On entry to `map01_lv002`, the HUD showed only the quest title. The authored `mission_mai_e1m5_q#default` stage is empty. The next objective starts in `ma_e1m5_start`. The client patch adds “Continue along the path” to the empty entry stage. The player confirmed the hint after reconnect.

After `dlg_e1m5q1`, the group by the stairs stayed visible because restored visibility lasted for the entire mission. Two of its templates also appear in the campsite cutscene's `hideActors`. The server removes temporary visibility for the first encounter's original actors during the objective to follow Sos to the wanderers' camp. Replay of the December 3 recording at 22:23 removed actors `10004`, `10006`, `10034`, and `10038` from view when the dialogue finished. `q#2` remained active.

After Ajia's injection in `dlg_e1m5q7`, the client sets `10016.isdone` in `map01_lv002`. The server consumes one `item_quest_e1m5_inhibit` from the backpack and saves the consumption marker with the inventory. Replay confirmed the deduction on the treatment event. The player confirmed the dose disappeared from the existing profile after Hot Reload and reconnect. The follow-up conversation with Wulfgard (`dlg_e1m5q7_2`) remains a separate objective.

### Camp gate switches

On return from the Hub Base during `mission_mai_e2m1`, the live state showed gates 72 and 81 open and the enabled advanced barrier 20042 within 1.7 m of the leader. The owner, script 20004, handles radio triggers including `first_in_barrier`. The exported scene graphs contain no action targeting barrier 20042. Alicia treats this specific wall as retired after `mission_mai_e1m6` completes. The early camp path and the radio controller keep their authored behavior. Tests cover first load, removal from view after quest completion and return without changing the save's interactive state. The player confirmed the barrier disappeared and the passage was open after reconnecting.

In the December 3 report at 23:24, switch `1025` accepted `is_on` while gate `72` stayed closed. The server derives gate state from the authored `ElectricNode` links through the wire and receiver. Opening requires a battery-unlocked switch in the on position. Replay opened gate `72` and advanced to the objective to reach the second floor. The player confirmed both after Hot Reload. Upper switch `369` powers gate `81` on a separate circuit.

The December 4 client snapshot confirmed `369 → 1098 → 1061 → 81` and gate input `359`. The graphs for gates `72` and `81` animate on `OnElectricSignal`. They check the previous `is_opened` value, move the gate, then write the new value. A server write to a loaded gate could precede the handler and skip animation. Forced respawn also broke both connections to gate `81` in the snapshot. The server now saves the derived state and sends it on spawn. During play, the original power signal drives the animation.

At 00:07 the player confirmed that the upper gate closed and opened in one session. The client sent `81.is_opened=false` and then `true`. The server acknowledged both. The powered snapshot showed phase 1 and both connections to node `81`.

The December 4 report at 11:30 captured a separate failure on approach. Gate `81` entered view with `is_opened=true` at 11:29:15.089. The client reported it closed at 11:29:15.150, before input `359` arrived at 11:29:17.104 and switch `369` and wire `1098` arrived at 11:29:18.607. Gate `72` also reported closed shortly after entering. Alicia resolves power using the entire authored scene. Its distance-based actor streaming split the electrical circuit on the client. The authored camp switch, wire, inputs and gates now enter with the scene and stay available across AOI sweeps, subject to normal actor eligibility. The server test verifies streaming; visual confirmation is pending.

The temporary comparison hook was removed from the installed client patch. Gate logic runs through the original client graph, with the synchronization fix in Alicia. The [partial recompilation workflow](RESTORATION_TOOLS.md#partial-recompilation-for-unresolved-client-behavior) links to the offline experiment.

### Whole-scene streaming experiment

The initial trial on `map01_lv002` showed no noticeable change in loading time. The player reported door sound issues and asked to extend the trial to all maps. Set `%APPDATA%/Alicia/scene-streaming.full` to `all` for every map or to an exact scene ID for a single map, then reconnect. Eligible enemies, NPCs and interactives stay streamed across movement. Normal quest, script, collection and death eligibility still applies. Packet bodies stay within the 16-bit framing limit, and the camp circuits share the first packet with the squad. In active Rifts, only eligible enemies are sent and their packets still follow the dungeon scene-load reply. Remove the flag file and reconnect to restore proximity streaming. The flag is local runtime configuration and is not part of the profile archive.

## Client verification

- In Quarry, the live `dlg_e2m1q1` reply completed `mission_mai_e2m1_q#1` and advanced to `q#2`, but both meeting actors were still visible. Once the conversation is earned, Alicia retires only the meeting copies of Scott (10021) and Kholec (10022), and grants `chr_0008_kholec` through the same roster and starter-weapon path as Wulfgard. Old saves past the conversation reconcile on login, and a previously acquired Kholec is preserved. The server rejects retired Exchange offer 64. The client shop patch filters the card from the original table. In the live retry the server granted Kholec as operator 5 and removed both actors immediately after the conversation. The player confirmed all three changes, including the Exchange list.

- The Quarry entry relay (actor 950006, `map01_lv003_power_gate_1`) reconciles to the December 4 live player position (234.533, 136.015, 289.955). Its original reciprocal connection to the eastern Hub Base relay now participates in power reachability, so the existing Hub Base wire feeds the Quarry endpoint. The player showed it operating. The network panel sums connected generation and consumption, and excludes virtual inventory roots outside the main base from generation. The factory budgets surplus continuous generation against connected demand. Fuel generation and stored reserve are accounted for locally. The reserve display uses the current region's storage, including the Hub Base's 100,000 J limit.

- The December 4 Hub Base report showed the eastern Sector Relay Tower (node 4, actor 950003) with no local wire target. The native connection builder reads PowerPole at component position 22 for non-Hub nodes. Alicia now projects that connector on PowerGate nodes. After Hot Reload the player connected pole 62 to the tower, and server connection 22 set the tower's PowerPole to `InPower=true`. [Details](audits/SECTOR_RELAY_TOWER.md#local-wire-endpoint).

- Campfire rest (86) now revives fallen characters with 10% of their maximum HP and preserves living characters' HP and everyone’s SP. It keeps the verified status (87) before rest refresh (25, reason 2) and saves the revived state before projecting it. Repeating rest with everyone alive leaves their health unchanged. Client confirmation of the new balance is pending.

- The December 4 Medical Tower placement at (37, -35), direction 2, was rejected because `medicData` had no factory node registration. The authored tower uses `int_fac_medic_1`, native node type 14, component type 20, position 25, and protobuf payload tag 21. The packet replay checks placement, item debit, the saved actor, and 5 Wg consumption when covered by a connected pole. The player placed tower 57 at (37, -36) and opened its menu.

- Tower 57 reported `InPower=true` with zero charge. Factory simulation now accumulates the authored 600 powered frames per point up to 50 points, and saves partial charge through the existing factory autosave. Component sync and HS feedback include points and progress. Tests verify partial charge, power loss, resume, autosave and the cap. The live HS feedback showed five points and advancing partial progress, and the player confirmed that the charge increased.

- The follow-up report for tower 57 captured operation 19 with component 5701 and count 1. Alicia previously rejected it. Native `MedicFunction.Run` attaches the client effect callback when sending the request. Alicia validates the tower, power and charge, commits the debit, correlates the reply with the used count, and publishes the new charge. The regression replays the one-point healing request and the two-point ability charge request. It also verifies out-of-range rejection, rollback on write failure, and a duplicate reply without another debit. The player confirmed both effects. In the live packets, character 1 reached 1086.3 HP after one-point replies and reported successive ultimate SP values 2, 3 and 4 after two-point replies. The existing character status handler clamps stored ultimate SP to 1, so those higher values are only verified in the running client.

- The December 4 Facility List showed the merger, conveyor bridge and splitter before research. The saved profile had only the slow conveyor research, but login packet 160 advertised all four logistics systems. The native list filters using those system flags. Alicia now derives the flags from the four authored action 2004 rows in `FactorySTTree`, and sends the new snapshot after research saves successfully. Tests cover each device before research, immediately after research and after reload. The next live login included 107 and omitted 109–111, and the player confirmed that only the slow conveyor was visible.

- The December 4 3D Assembly II report captured two rejected requests for `tech_tundra_2_proc_1` with its prerequisite already completed. Its authored action 502 raises `sp_proc_sta_1` to level 2. Alicia applies processor upgrades with the research debit in the same save and sends the new station level before the research acknowledgement. In the live retry, packet 217 projected station 7 at level 2 and packet 204 acknowledged the unlock. The player confirmed both in the client.

- The December 4 zipline report captured placement of `travel_pole_1` at (31, 9) on Hub Base. The server rejected the authored building type before creating a node. Alicia now projects both authored travel-pole templates with native node type 15, component 23 at position 28, and their original interactive wrappers. The regression reuses the captured placement request and checks the beacon debit, actor association and persisted node. After reconnecting, the player confirmed that the pole appeared and its menu opened. Zipline links and travel are outside this placement check.

- The December 4 Thermal Bank report recorded node 47 at (34, -24), in range of wired pole 18, with no fuel cache or active burn. Native `BuildingUIInfo_BurnPower.OnUpdateBuilding` reads cache position 41. Alicia now accepts authored fuel from the backpack, warehouse, compatible caches and conveyors, and adds the authored 100 Wg while connected and burning. The server uses the Alpha recipe timing of eight seconds per ore at 60 Hz and sends the native progress scale and feedback. The player verified fuel insertion, countdown and generation after reconnecting.
- Factory research condition 511 now uses connected generation in the authored target scene. The 200 Wg Base Expansion and 400 Wg successor update when supply changes. Action 3000 uses the saved research unlock to select the authored zone tier. A live request at 200/200 committed Base Expansion and sent the level 2, 48×48 mesh. The player confirmed that the research opened.

- Live factory simulation, position, mission selection and quickbar selection now accumulate in memory until the five-minute autosave or the next explicit archive commit. The periodic save backs up the changed committed profile in the existing rotating slots. Quest and item transactions keep their immediate save, and both disconnect and server stop flush the session. The December 4 live comparison saw 34 profile replacements in 35 seconds before the change and zero in 35 seconds after Hot Reload, while the factory sent 33 component updates and 21 warehouse deltas. The first live periodic backup matched the committed profile. Tests verify the interval, deduplicated backups, atomic belt/warehouse persistence, and the stop-time flush.

- The December 4 personnel report had four owned operators and no saved assignments. The client aborted `FacAssignCharCtrl.OnCreate` in `GetCharList` because the physical Protocol Core existed in the factory world but was missing from the special-building registry. TAlpha's handler for `ScFactorySyncRegionNodes` (219) calls `FacSpMachineSystem.SyncHubData`. Alicia sends each physical core once through 219 after the base context, before the login assignment snapshot. The inventory root remains in the base context. The TCP regression checks the packet order, node identity, and absence of duplicate nodes. After reconnecting, the player confirmed that candidates appeared and the assignment persisted when reopening the window. Live packets confirmed two operators assigned to core 6.

- The December 4 CON-Term report contained an owned inlay-machine blueprint and completed research, but no unlocked `component_mc_1` formula. Alicia now links owned machine blueprints to workshop outputs using the original `machineBlueprint2MachineItemTable`. Login restores missing formula unlocks for existing blueprints and research publishes new formula IDs immediately. The player confirmed the inlay machine and electric drill appeared in their respective terminal categories.

- The December 4 dismantle report showed Originium drill 19 at 50/50 and operation 3 rejected because its output cache was occupied. Dismantling a drill now returns its buffered ore to the factory depot and the building item through the normal refund path in the same save. Fractional mining progress does not block removal. A retry cannot refund twice. The player confirmed the drill disappeared and its ore reached the depot after reconnecting.

- The electric drill wireless toggle sends factory operation 17 for cache transport 26. Alicia persists the selected mode, projects the transport timer, and delivers buffered ore to the factory depot after each powered cycle. The authored cooldown of 600 is interpreted on the server's 60 Hz simulation clock. Switching back restores local buffer and conveyor pickup. Mining tests cover save failure, power loss, reconnect, and mode switching. Replay of the December 4 report moved all 14 quartz from drill 24 to the factory depot. Live packets showed the timer advancing and a completed transfer depositing 50 quartz.

- A direct transfer of Originium ore from the factory depot to smelter input component 1702 sent factory operation 13, previously rejected as unsupported. The server now commits both sides of the move together, up to the input buffer's capacity. Retried transport sequences return the same acknowledgement without moving another stack. The player confirmed the direct transfer after restarting Alicia.

- The December 4 Production Efficiency panel repeatedly sent `CsFactoryStatisticRequire` (237). Alicia now replies on the original sequence with 243 and the requested rank. Production samples count completed mining and factory recipe cycles and their actual ingredient use after the save commits. Stock movements do not count as production. Charts use the original rank windows and point counts. Samples begin when the session connects, and a catch-up batch is recorded in the bucket where it commits. The client displayed nonzero Originium ore production and the sniffer warnings for 237 stopped after restarting Alicia.

- The December 4 Originium drill capture resolved the ore vein at both placements, but the server sent zero mining speed outside a powered pole's range. The authored basic drill consumes zero power and now produces ore on a valid vein without a pole. Higher-tier drills retain their power requirement. Server tests cover the output buffer, native panel rate, belt simulation, reconnect and pickup.

- Assembly Station equipment goes to the equipment depot. Andrew's Active PPE I objective accepts ownership across inventories and still requires the original follow-up dialogue. Existing backpack gear moves into the equipment depot on login with the same instance and attributes. The December 4 live packets show Active PPE I delivered to Depot3, followed by completion of the original `dlg_e1m9q3` objective. The player confirmed that the armor appeared in the character equipment picker and the dialogue worked without transferring it to the backpack.

- The December 4 smelter report left 50 quartz in node 17 while an unfinished Originium recipe had no ore left. Alicia now cancels a partial producer cycle when its required input is removed and uses the authored recipe for the remaining input. Full output and power loss preserve valid progress. The original client displays zero-count recipe hints in empty slots. Replay produced four quartz glass from the recorded state. After Hot Reload and reconnect, the player confirmed production and pickup. Live packets recorded five quartz glass produced and the other 45 quartz returned to the backpack.

- Recipe pinning in the December 4 client sent `CsWikiPin` (293), type 1, with `grinder_crystal_powder`. Alicia persists formulas and buildings in independent slots and answers with a sparse `ScSyncWikiPin` (450) snapshot. An empty request removes that slot. TAlpha `PinSystem._HandlePinMessage` at RVA `22E7AC0` clears a cached slot when its key is absent and skips an explicitly empty value. The factory HUD still respects its factory-mode and main-region conditions. Clicking a card opens the result's Wiki page when available, with the existing formula panel as fallback for a locked page. TCP regressions cover replacement, clearing, login and backup restoration.

- Rotated standard poles and the distant story pole attach wires at their mount points. Two machines receive power when both footprints overlap a connected electric pylon's area. Reserve charge rises when there is surplus power.
- The Hub Base displayed `10/50` capacity and `0/12` transport poles. The Quarry showed limits of 70 and 12. The Research Park showed 60 and 12 after one +10 bonus.
- The Research Park global scanner played its activation, displayed the result, and updated its map icon.
- The global relay at the western Hub Base exit (`map01_lv001_power_gate_1`, actor `950004`) moved to the rocks at the player's position `(164.079, 116.46, 400.312)`. On login, the server updates the position in existing saves while preserving its identifiers. The player confirmed ground placement after Hot Reload and reconnect.
- Basic conveyors persist after placement. Individual and bulk dismantling work. The E prompt was absent in a profile with basic conveyor technology locked. Existing belts survived the fix.
- PAC output 6 accepted a resource selection. A server test confirmed that the port fed depot material through a conveyor into a crusher.
- The December 4 conveyor episode recorded smelter 17 with 50 crystal shells in its output and an empty return belt 40. The belt reaches an authored intake on the rotated Protocol Core 6. Alicia now resolves these intake ports on repaired physical cores and credits the warehouse within the authored stack limit. The server regression reuses the captured layout and verifies blocked delivery, save rollback, and the warehouse delta. After Hot Reload and reconnect, the player confirmed that the same belt delivered shells to the warehouse.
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
