# Quarry door after cross-map teleport

## Source and recorded failure

On December 4 the player reported that door 1239 near terminal 1403 closed on returning to `map01_lv003` by teleport and opened after reconnecting. The level defines it as `int_edoor_experbase_v1`. The unique direct source 1269 has positive generation and links to 1239 through `ElectricNode.connected_node_list`. Script 10009 copies the terminal state to the source on its authored start branch. On a terminal change its original branch can wait for `dlg_e2m1q7`. The correction respects the source state and leaves both branches in place.

The saved report `episode-20261204-181735-886-bf770fc7903445b9b14d3a4bf46659ce.zip` contains the inbound teleport at event 424. Event 432 sends both actors together in packet 21, with 1269 `is_on=true` and 1239 `is_opened=true`. Packet 25 then completes scene loading and packet 46 places the party at the requested destination. Event 444 reports `is_opened=false` from the client. The server rejects that value and returns `is_opened=true` in authoritative packet 28. The earlier reconnect at 20:12:52 sent the same 908-byte circuit enter packet and had no post-load packet 46. The player stood closer to the door at reconnect, so the capture alone does not isolate the native callback that closes it.

## Arrival range

Moving the circuit's packet after packet 46 passed the server tests but failed in the live client. On the 20:26 return, the client again reported `is_opened=false` at 20:26:28.914 and the visual door remained closed after the property correction. Both failing arrivals placed the player at `(251.99, 134.11, 404.82)`, about 33 m from the centre of script 10009's authored 15 m start sphere. The successful reconnect at `(277.85, 133.46, 404.91)` was inside it. Replay recorded the controller deferring `OnScriptStart` until the original start shape on the failing arrival.

The server holds the saved-on direct Quarry circuit until the player enters that authored shape. The actors then enter together through ordinary AOI with the saved source and derived door state, and they remain streamed when the player walks away. A cold circuit still enters closed. The regression drives a cross-map return and checks both streaming modes, including crossing the boundary in less than the usual AOI sweep distance.

In two live returns the door/source pair entered 5.93 s and 7.12 s after scene load, when the leader reached the start sphere. In both cases the client reported its initial closed state about 50 ms after that packet and then acknowledged the corrected state. The player confirmed passage and reported the terminal model missing. Terminal 1403 now follows the same grouping and arrival timing as the door and source. The grouped terminal keeps its one-use properties and original interaction.

At 22:08:17 the live client received door 1239, source 1269 and terminal 1403 together when the player approached. The player confirmed the actors appeared and the passage worked. The same return also logged a stale closed report from the other Quarry door, 1240. Its direct source 1270, terminal 1423 and script 10011 form the same authored pattern with a separate 15 m start sphere.

In the final live test, the whole-scene stream began at 22:20:34. Packet 21 carried the first circuit at 22:20:40 and the second at 22:21:22 as the leader reached each start sphere. The player confirmed both doors passed after returning by teleport. Those circuits are the scoped exception to the existing whole-scene stream and can visibly appear on approach. All 764 tests passed.

## Arrival distance tuning

Preloading the door and terminal at 50 m and delivering their source separately at 15 m made the actors visible earlier, but the player reported a closed passage. The server now sends each complete circuit together at 30 m from its authored controller center. The 30 m distance belongs to server streaming. The original script start shapes and quest conditions retain their authored values.

After returning by teleport, the player confirmed earlier appearance and an open passage at 30 m. The live trace shows scene-load completion at 22:45:42.659 and one packet containing actors 1239, 1269, and 1403 at 22:45:46.373.
