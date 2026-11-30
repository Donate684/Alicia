# Missing CON-Term beacon — 2026-11-30

## Recorded state and original acquisition evidence

Fresh report003902/sessionb027f57c8fba4bbeb1b4ceed5dde3404 SHA256
507E8FB8C69A133681FEEE9C2ECC3539023F1840C72E901655B55F330D22A40C.
Physical PAC repair is now completed in inventory (repair_sp_hub_1_1->8);
current main e1m9q#d0d80g requires CheckBuildingStateInArea2639e09b,
sp_workshop_1 in e1m9_hub_area. No beacon in bag/depots and no placed workshop.
The screenshot's tower beacons are electric poles, not the CON-Term.

FactoryTable.buildingItemReverseData identifies item_port_sp_workshop_1;
buildingData describes type7,4x4 footprint. English original I18nTextTable_EN
line3D255CE8C33B9B6F explicitly says the CON-Term FABPORT beacon is already in
the Bag and should be set up in the factory area. This supports a story provision,
not crafting a nonexistent recipe or treating ordinary poles as the terminal.
Item.obtainWayIds has the generic techtree hint, but no actual workshop STT node,
craft or RewardTable grant was found. Original server grant packet/timing remains
unavailable. One beacon is the explicit minimal restoration policy for this
singular named tutorial facility. No other starting resources/blueprints granted.

## Implementation

SyncFactoryStoryProvisionsAsync runs during normal active-quest requirements sync,
including scene-load/reconnect and transitions into the exact story stage. It
requires map01_lv001 and active d0d80g. A source-line keyed FactorySupplyClaims
receipt is persisted atomically with the bag item. Already owned beacon in bag or
depot, or a placed matching building, records receipt without adding a copy.
Full bag waits without recording a receipt; failed disk write restores both bag
and receipt and sends no item delta. No live save edit/GM or completion bypass.
The objective stays processing until the user's actual placement.

The missing placement path is also restored: table building type7 uses FCNodeType
Special17/SpecialDesc component25 at position10. Login200 Workshop includes every
placed workshop's region/node/template/level. Native wire world is test01; server
scene/region and footprint/cost/duplicate-operation checks are retained. Place
sends original210 ScFactoryModifyWorkshop machine before correlated223 response.
Dismantle returns the beacon through existing inventory transaction and sends
210 DelList. Move retains ID and the subsystem association. Core schema tags1/2
come from proto_reference.rs, existing ScdFactoryWorkshopMachine is reused.
No other specialized machine categories or STT unlocks are blanket-enabled.

## Verification and rollout

Four FactoryProvisionsTests cover stage gating, one bag grant/receipt, unchanged
placement quest, repeat/reload, existing depot item, full bag, disk failure, native
special component, actual placement+subsystem sync ordering, persisted node,
reconnect snapshot and dismantle+beacon return. The full test result is recorded
in CONTINUE_STORY.md/VALIDATION.md. Both external smokes and three pinned scenarios
pass; full Debug solution0warnings/errors. UserclosedAlicia and Core/GUI rebuilt.
Original assets, user saves and localization unchanged. Actual CON-Term panel,
placement visualization and following craft tutorial require client confirmation.

After reconnect at d0d80g: bag should receive one item_port_sp_workshop_1. Place
that beacon in the highlighted Core AIC Area; inspect next objective/panel. If the
bag is full, make a slot and reconnect. Do not grant another beacon manually.
