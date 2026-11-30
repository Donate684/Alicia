# RESTORED: repeated factory cache transfers — 30 November 2026

## Captured failure and original contract

Report `episode-20261130-104358-767-acebe7c8fb6348559c4f956f19d222fb.zip`,
SHA256 `A20C6C1DAD14C5C11E6D2E8699716EEEA776B52DC4911A59FB4C050591C9DAA7`,
session127.0.0.1:61741. This is export-time evidence, not an assumption about the
current running save. Raw203 requests seq517/529/538/599/658 have identical
Index=CHANNEL_ITEM_TRANSFER, OpType12, component1403, item_crystal_shell. They get
223 success alone, with no inventory/component delta. Screenshot still has44 in
output and room in Bag. The durable receipt key hashed only payload/logical region,
so any later legitimate click matched the old transfer forever (until eviction).
This was a shared factory operation bug, not a full-bag condition.

At12:43:01.902 seq545 explicitly sends OpType14/tag24/component1403/same item;
server logs Unsupported FactoryOpType14. Original proto_reference.rs defines
CSD_FACTORY_OP_MOVE_ITEM_CACHE_TO_DEPOT with component_id:uint32/tag1 and
item_id:string/tag2, request and empty result arms tag24. Original DepotContent.lua
OnDropItem lines605–613 calls Message_OpMoveItemCacheToDepot for Repository drag.
Lua SHA256 `204283D1E8CEA6AA68024E978D806E77EA13E78E362FC8D8F727EF80C1B34DE9`;
proto SHA256 `85877D15C76F0D3385305441B2990C81B88203F954593299373F2D4BE767A8AE`.

## Shared correction

Index remains the echoed UI channel, never a unique transaction key. Factory203
success receipts now belong to SceneInterestManager's connection, bounded256,
keyed by nonzero UpSeqId and canonical protobuf payload hash. Same sequence/body
returns its old223 including node/connection IDs without mutation; a changed body
on that sequence is rejected. A new sequence executes even with identical channel
and payload. New connections/Hot Reload start a new cache because transport
sequences may restart. UpSeq0 and receipts outside the window use current-state
validation only; this is not a durable cross-connection exactly-once guarantee.
Legacy saved FactoryReceipts are preserved but no longer consulted/appended.
Failed saves do not admit a successful receipt. This replaces the old payload-only
contract in FACTORY_PRODUCTION.md, including placement/storage/belt/cache handlers.

Op14 now validates the current scene's real machine/cache, positive quantity,
known Factory depot item and long overflow before moving the full cache stack to
the ordinary Factory depot. Inventory and copied machine buffer commit atomically;
failed save restores both.101 depot absolute count and shared factory sync precede
correlated223/tag24, then normal item-condition evaluation. Bag capacity is not
used for depot moves. No new depot capacity policy, invented items, quest skips,
manual save edits or resources are involved. Op13 depot-to-cache remains separate.

## Verification and deployment

FactoryCacheTransferTests covers both Bag and Depot:44 then replenished6, identical
channels/new sequences, actual retry, reused sequence after reconnect, old saved
receipt immunity, conflicting payload, failed-save retry, empty/invalid source,
partial/full Bag, wrong scene, non-Factory item and overflow. It decodes the exact
captured Op14 request and checks native tag24 empty result bytes and101 destination.
Existing storage/production/construction tests now give distinct operations distinct
transport sequences while actual retransmissions retain their sequence.

Core adds only the source-defined Op14 request/result arm. Tests run initially in
isolated bin/OutputCacheValidation while the user's GUI remains open. Final full
validation/deployment status belongs in VALIDATION.md and CONTINUE_STORY.md.
Actual UI transfer after installing Core and reconnecting still needs user checking.

Final verification:284/284 tests, both external smokes, three pinned scenarios pass.
Full Debug solution clean (zero warnings/errors) after user closed Alicia. Source
and App Core hashes both85B6D01CE12F94F243495E8737577E0020F008241833D0748F97729E57E819F7.
Audit/index regenerated; diff check clean. User launch/reconnect and UI check pending.
