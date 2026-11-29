# E1m5 storage supplies and normal bag transfer — 2026-11-29

## Observed next-stage failure

After the wire-world projection change, the user reached `Drag and put the Oripathy Suppressant into the Bag` and reported no medicine/crafting option. Fresh12:10 /debug/state (session endpoint58899) showed q#5 Processing, OnBuildingPanelOpen complete, PlayerHasItemInItemBag(item_quest_e1m5_inhibit)>=1 incomplete. Current bag/depot snapshot contained no suppressant. Logs showed repeated CsFactoryHsFb opening/closing node7. These establish accepted panel interaction, not a new explicit user confirmation of every visual/transform detail.

Before Core changes the user exported current episode `episode-20261129-101439-816-1f18cb47d10b48d9b9fa0ef1e998c8b1.zip` and closed Alicia (the game process was also absent at inspection). No assistant gameplay, restore, direct live-save edit, item command or quest completion occurred.

## Original acquisition evidence and limits

- Quest q#5 requires the building panel event and one medicine in the bag. q#3's reward_quest_e1m5_storager contains only one item_port_storager_1. No exported crafting recipe or reward entry yields this medicine.
- Original dlg_e1m5q6 text key29B1FD9F4792AE2A says to deploy a protocol storage box containing basic supplies and Oripathy Suppressant. This is the acquisition intent; the user is not expected to craft the quest medicine. Source text is in assets/tables/I18nTextTable_CN.json. Item name keyE3F399735438051A; description key7CA2AD0C21757871.
- FactoryTable.itemData declares the medicine with buildingBufferStackLimit=-1 and showInHub=false. Item.itemTable declares type8, valuableTabType6, maxBackpackStackCount1, explore obtain hint. The numeric item-ID mapping is488; do not confuse it with a quantity or operation enum.
- The original stack quantity and complete basic-supply package are **not** recovered. FactoryQuestSupplies restores exactly the objective minimum **one**, through a narrowly explicit rule for this quest, map, storager_1 and authored area. This is a partial-server restoration policy supported by the dialog intent, not evidence of the original server's exact initialization algorithm or stock amount. Other supplies are not invented. Do not generalize automatic grants to every item objective.

## Resulting implementation

SavedFactoryNode.GridBoxItems persists indexed contents. InventorySaveState.FactorySupplyClaims is a per-profile one-shot journal; both optional fields omit null values for older-save/recording compatibility. Supply reconciliation occurs while building the normal login context and after factory operations. It requires q#5 Processing and a real existing storage in buildingarea_e1m5_storagebox. It puts the item in an empty container slot, not the bag. Full storage does not consume the claim; it can retry after space becomes available. Existing owned medicine prevents a second copy. Once claimed, withdrawing/dismantling/rebuilding/reloading cannot replenish it. Rules for other scenarios must be added with their own source evidence.

FactoryNodeBuilder sends saved GridBox contents instead of recreating six empty cells on every sync. Existing old empty-container saves are reconciled through the server's normal context build, without external file edits or progress reset.

New Core contracts follow proto_reference.rs exactly: CsdFactoryOpMoveItemBagToGridBox payload tag43 and CsdFactoryOpMoveItemGridBoxToBag tag44, corresponding empty success payloads on ScFactoryOpRet. The handler dispatches by the typed protobuf operation payload and echoes the client's positive OpType; field tags are not assumed to be native opcode enum values. Multiple modeled operation payloads reject. Actual client enum numeric values remain a metadata follow-up; unit inputs33/34 are not an enum capture.

The generic transfer handler validates component binding to a DepositBox in the current logical region/scene, indexes, item definition, bag capacity and authored stack limit. It supports empty/same-item destinations and partial stacking; invalid/full/different-item targets do not mutate. It saves both sides, sends bag changes and storage component/context/commit, then correlated success, then normal item-objective evaluation. An already emptied source fails repeated withdrawal. Nonempty storage cannot be dismantled and lose contents. Supply provisioning itself does not advance the quest; the user's normal drag into the bag does.

Original Lua confirms the UI path: extracted/luascripts/ui/panels/facstorage/facstoragectrl.lua initializes storageContent from BuildingUIInfo_DepositBox.gridBox; ui/widgets/itembagcontent.lua invokes Message_OpMoveItemGridBoxToBag with component ID, source index and destination bag index. The existing empty ScFactoryHs response is not a storage simulation. This change does not claim depot↔GridBox, inner swaps/splits, production or timed transport.

## Validation and next live check

FactoryStorageTests cover source-backed one-shot provisioning, stage/map/area guards, no bag grant/no quest auto-advance, profile/save/rebuild behavior, full-box retry, original medicine bag stack limit1, invalid/full bag/index rejection, and reverse transfer. FactoryStorageProtocolTests exercise serialized production handlers for login content, component validation, nonempty dismantle rejection, paired persistence, bag/component/commit/RPC/quest ordering, exact UpSeqId, repeated withdrawal and reverse drag. Schema guard checks all added tags/types.

Core/App require reopening Alicia after the rebuild. User should open the existing storage, see one suppressant in its contents and drag it to an empty bag slot. The quest should advance normally. Client result is pending; if absent, export a fresh current bundle, inspect the actual node7 GridBox payload/slot and request before making another grant or changing gates. The diagnostic loader stays installed as requested.
