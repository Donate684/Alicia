# Missing goals: quest ownership and actionless mission entries — 2026-11-29

## Fresh failure and two common causes

User confirmed progression past the battery stage. The attached image still
shows the earlier objective; live19:25 Kyiv state instead has mission_mai_e1m7
tracked, mission_mai_e1m7_q0 Processing with no objectives, map01_lv002.
Use the new session86a0cb3848984ff29c5f8802b751cb02, not the battery screenshot.

Original user export before update:
episode-20261129-172448-410-86a0cb3848984ff29c5f8802b751cb02.zip,
SHA25627AA0A9B7140AB63B86588E5C3D0BE8298D17F547848EA27A32B3033F6E03640.
242 retained logical inputs; preserved outside Git. No live save edit/GM advance.

1. MissionManager.FindQuestDef and TryAdvanceToNextQuest split IDs at `_q#`.
   IsQuestCompletedOrPassed, enemy/item scene dependencies and debug definitions
   also relied on that separator. q0/q1, factory #30 and other forms lost their
   definition/owner even though they were present in the catalog. There are1143
   quest placements,168 without `_q#`, and20 duplicated quest IDs among aliases.
2. The prior actionless-entry fix was a handwritten exception for e1m6/680ddd.
   Original e1m7/q0 is the same kind of first visible auto-empty setup with no
   client action on any port. Without retiring it, the actual q1/dialog area is
   never exposed. Merely broadening the entry exception would still leave q1's
   definition/progression broken by the ID parser.

Original e1m7 asset main/ddde0e4d2d.ab was recovered read-only. q0 has autoSucceed1,
trigger4,0objectives,0linkedhidden,no level/area/reward/failure condition, no
clientActionMap entry. q1 owns ma_e1m7_01 and dlg_e1m7q1; its real dialog gate
must remain incomplete. Source JSON/tail hashes are in generated evidence.

## Global ownership fix

MissionConfigLoader builds the quest→declared owner/definition index from actual
catalog membership, independent of naming. Duplicate owners are diagnosed and
not arbitrarily selected. MissionManager.ResolveQuestOwner uses an explicitly
accepted active mission to disambiguate aliases; two matching active owners
remain unknown. Completed/known owner fallback is unique-only.

Progression, ordinary condition definitions, save-objective hydration,
completed/passed queries, tracked-quest selection, completion cleanup, enemy/item
scene dependencies and debug snapshots use this shared resolution. The remaining
`_q#` parsing in catalog import extracts legacy OrdinalKey only, not ownership.
Prologue-specific controls/gates remain intact. Unknown quest IDs do not acquire
an owner just because they share a prefix.

## General source-verified entry evidence

Restore-MissionEntries.cjs examines the original typed first visible entry and
all its clientActionMap ports. It does not infer safety from an empty objective
array in the reconstructed catalog.139 original missions available,25 unavailable
among164 catalog missions. Retained139 JSON+tail pairs under mission-entries/source
allow regeneration without the original temporary tools or a running game.

Only strict candidates qualify: first visible/auto-empty/trigger4, no global
headers or client action ports, no start requirements/reward/failure condition,
no linked hidden entries, known scene and matching nonterminal catalog successor.
Three entries qualify across two maps: e1m6/680ddd, e1m7/q0, e2m3/q0. The latter
prevents the same failure on map01_lv005 without another handwritten ID patch.
Every other source entry has explicit exclusion reasons in mission-entry-audit.json.

```powershell
node tools/Alicia.Inspect/Restore-MissionEntries.cjs docs/audits/mission-entries/source assets/config/missions_catalog.json src/Alicia.Server/Data/mission-entry-evidence.json docs/audits/mission-entries docs/audits/mission-entries/reviewed-entry-links.json
```

Deterministic regeneration verified by SHA256. The generated JSON is embedded
in Alicia.Server: it changes the engine fingerprint without changing original
asset fingerprints or invalidating historical fixture files. At runtime its
catalog SHA256 must match; stale/missing evidence fails closed with a warning.
Runtime scene/current definition/first-entry/successor guards still apply.

ReconcilePresentationStages runs after quest-start/login notifications. It
retires only verified AutoSucceed setup entries through normal progression, then
ordinary requirement materialization publishes the actual original area. No
fabricated marker/coordinates, dialog completion or mission reward is introduced.
The separate already-verified e1m5 audio/radio rule is retained; this change does
not claim a generic presentation/wait/callback scheduler.

## Verification and limits

201 total tests pass;6new QuestOwnershipTests check every catalog ID's declared
ownership, all3 verified entries/two maps, wrong-scene/repeat/reward/dialog guards,
non-hash enemy dependencies/dialog progression/save reload/completed queries,
ambiguous aliases (one accepted owner vs two active owners), stale evidence.
Server/Inspect builds0warnings/errors; both external smokes/3pinned scenarios pass.
Audit/index regenerated. Earlier MissionEntryTests stays unchanged and passes.

Original242-input report replay: compatible assets, intentional event663
difference; q0→q1 Processing,565f5abd incomplete, original area30026 visible/type32,
0handler errors. Inventory unchanged. Local mission-entry-global.scenario.json
pins original ZIP/hash and these desired assertions, not a rebased stalled trace.
Replay does not prove HUD rendering. User Hot Reload/reconnect/client marker check
remains pending; pre-update report already retained.

This fixes global owner lookup and a proven class of empty setup entries, not all
possible missing markers. Entries with actions/dialogs/waits/area requirements,
hidden groups, no source or unknown ownership remain gated. In particular, original
e1m7 exports hidden q2_1/q2_2 later in dictionary order; existing hidden-link/ordinal
inference and overall reconstructed quest ordering are not declared recovered by
this work. Do not invent links or skip these stages based on numeric names.

Core/App/client DLL/collector unchanged; no assistant gameplay, Hot Reload, quest
cheat or live-save mutation. All previous work retained uncommitted.
