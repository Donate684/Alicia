# Battery/item-lock installation — 2026-11-29

## Fresh failure / item source

Sessione0bdf21d40814a92b0e232ebb1486d27, map01_lv002,
mission_mai_e1m6_q#e1be4f Processing requires1025.is_locked=false.
Player at111.354/32.044/175.545. Socket1025 is int_eswitch_lock,
is_locked=true, item_id=item_quest_common_battery. Inventory already contains
two batteries in MissionItems (quest depot), not the ordinary bag. No grant needed.

Source chest1026 has key=reward_quest_common_battery; RewardTable grants two
item_quest_common_battery. Socket369 also requests one battery. Do not confuse
this common battery with item_quest_e1m6_battery from the earlier supply boxes.

Real84/Unlock requests at19:09:22 onwards were only acknowledged56. No inventory
debit/property28 occurred. User report exported19:10:07 before update:
episode-20261129-171007-743-e0bdf21d40814a92b0e232ebb1486d27.zip,
SHA2569317CCF7FD0C85CF90A9D752B6F04DD4C38EAC3EAC50D15B9741555E8849C645.
235 retained inputs. Later19:10:40 attempts are outside that export, not replayed.

## Original source and shared contract

Installed asset main/5ba2648605.ab, data_int_eswitch_lock. Original typed JSON,
managed-reference tail, decoded settings/graph retained under
investigation-e1m5/item-lock-source/. Defaults: item_id common battery,count1,
is_locked=true,is_on=false. is_locked is an important saved key.

OnUIInteract while locked: PlayerHasItem(item_id,count)→Unlock server event,
or failure toast. Once unlocked: ContextSetBool(is_on,!is_on). OnPropertyChanged
is_on sets animator and ElectricNodeSetIsOnline. OnPropertyChanged is_locked
shows success/removes effect. Installation and switching power are distinct.
Client/source cost fields support spending the requested installation item;
original server implementation is unavailable. No server-side door/power bypass.

GameServer.ItemLocks handles exact int_eswitch_lock/Unlock on every map/ID:

- Existing scene validation plus live/streamed target; validate known item,
  positive bounded count from server properties/authored placement/template defaults.
  Request properties cannot replace cost. Insufficient items do not change state.
- Prevalidate inventory, consume cost, persist inventory and is_locked=false world
  state, send101 inventory delta and28/ClientOperate=false, correlated56, then
  ordinary property/script/mission evaluation. Already unlocked is ACK-only.
- Preserve is_on and door gates. Next normal Use toggles the switch through the
  original client graph. This fix does not claim a complete electrical simulation.

Inventory validation sums bag and three stackable depots, but the old consumption
used a single-depot helper. A split cost could pass validation yet remain unpaid.
ConsumeAcrossBagAndDepots now spends the same bag/depot sources validation counts,
producing deltas for each. Other single-depot helpers are not declared repaired;
callers still must prevalidate costs. No cross-file crash-atomicity claim.

Current assets contain six such sockets across map1/map2. Implementation has no
ID/map allowlist; synthetic other-map/arbitrary-ID test verifies authored cost.

## Verification / current boundary

Two positive production-handler tests failed before fix; all five now pass.
Checks both real sockets/one battery each, inventory/world saves, repeated
requests without extra debit, unchanged power/closed-door next objective,
arbitrary map/ID, split bag+three depots, ignored client cost override,
insufficient/dead/wrong-event no mutation.195 full tests pass, Inspect build
0warnings/errors,both external smokes/3pinned scenarios pass. Audit/index updated.

Original235-input report: first intentional difference229 now sends101/28.
0handler errors; repeated Unlock spends only one battery (2→1),1025 unlocked,
369 remains locked, next25f7d8 Processing with door objective incomplete.
Local item-lock.scenario.json pins original ZIP/hash/desired states, not the old
stalled baseline. Replay is not proof of visible installation/physical door opening.

Server-only changes; Core/App/client DLL/collector unchanged. Live saves/gameplay
and Hot Reload not operated by assistant. Before-update report retained. User
Hot Reload/reconnect then normal Use to install; later Use to switch power.
