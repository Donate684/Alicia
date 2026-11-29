# Barrier ownership investigation — 2026-11-29

Status: original lifetime rule not established; user explicitly approved the
bounded all-map orphan-wall policy below after reviewing its candidates and limits.
Implemented as reconstruction, not a recovered original rule. Client check pending.

## Fresh evidence

Session de9eef780ea141488379d8b9e9a35353, map01_lv002, current quest
mission_mai_e1m6_q#dd7bec Processing, ReachDestination e1m6_13 incomplete.
Live position at18:36 Kyiv:182.107/26.387/177.601. Nearby ordinary barrier1095
is streamed, alive, defaultHide=false, is_enabled=true. Its authored transform is
180.06/26.5/181.06. These coordinates identify the object; none were guessed or edited.

Separate network quest lock80004 at178.37/25.54/190.83 names
mission_mai_e1m6_q#dd7beb. Log18:31:55.990 records clearing80004. The current
checkpoint marks80004 dead, while1095 remains enabled. Do not conflate removing
the quest lock with removal of the ordinary wall, or server visibility with rendered geometry.

User export before any future reload:
episode-20261129-164451-843-de9eef780ea141488379d8b9e9a35353.zip,
SHA256559F9FE5A43262E270548F405FEB91285654ED623856F933992FF0C9C107DD12.
229 inputs/8 segments, rolling capture truncated; original ZIP retained outside Git.

## Original assets checked

Recovered read-only from installed VFS using main.json asset index:

- main/f718ef62d5.ab: gameplay map2 level TextAssets. Original1095 also has
  is_enabled=true and no owner script. Its properties agree with exported data.
- main/059a80fa43.ab: map config and netfix TextAssets. No1095 graph reference.
- main/6e5dae3bc3.ab: data_int_barrierwall_adv. Its template graph handles
  OnEntityStart/OnPropertyChanged(is_enabled) by SetChildAnimatorBool(isEnabled),
  and OnDefaultEvent by ContextInvertBool(self_bb.is_enabled). No quest gate
  or reference to80004. Ordinary template default is false, placement overrides true.
- main/65ed725d4e.ab: data_int_barrierwall_questlocknetwork uses
  int_transparentcollider_postmodel and its own quest_id/mission_id completion
  check followed by HideEntity(self). It does not target1095.
- Original mission_e1m6 client action map: dd7beb WaitForSeconds10→PlayRadio,
  dd7bec PlayRadio. No wall command in these paths. Existing original JSON/tail
  retained in investigation-e1m5/source.

Native DebugQuestLockWallEnabled.Execute24096A0 returns true in the ordinary
non-hotfix branch. It is not evidence of a global ordinary-wall disable mechanism.
Read-only collector targets restored to their prior enemy-state request afterward.
Game, DLLs, live saves and Hot Reload were not operated.

## All-map prevention / policy boundary

Reusable read-only tool:

```powershell
node tools/Alicia.Inspect/Audit-EntityOwnership.cjs assets docs/audits/entity-ownership
```

22 exported scene keys (including unconfigured entries),4162 entity placements.
JSON preserves all three entity kinds, source hashes, owner IDs, literal graph
references and typed initial entity lists. Structural reference is not proof of
an executed branch. Missing literal reference is not proof of missing original logic.
Template graphs, dynamic inputs and original server-only ownership remain outside it.

Only two enabled, initially visible advanced-wall candidates have neither an
owner script nor exported literal graph references: map01_lv001/70458 and
map01_lv002/1095. Both scenes also have network quest locks. This is a candidate
classification, not a proven replacement relationship or permission to remove them.
Other barriers (1298,1161,20042 and map6 script-owned walls) are excluded.

User-approved general reconstruction policy: in network-lock scenes,
exclude only these structurally unowned enabled advanced walls, with original
script/reference ownership taking priority. It would apply by data on every map,
not an ID allowlist. Exact original timing and whether an unreferenced wall is
an intentional permanent boundary are unknown. No proximity pairing or guessed
quest-to-wall mapping is justified by current evidence.

User answered "Разрешаю такое общее правило" after reviewing the separate
boundary and both candidates. AGENTS records this narrow override of the earlier
"Do not globally remove barriers" instruction. All other unknown lifetimes remain unknown.

## Implementation and validation

`ReconstructedBarriers.Apply` classifies after all level files merge, so a reference
in another sub-level preserves its actor. Unavailable external/malformed graphs,
quest/mission property owners, default-hidden objects and script-owned/referenced
walls are retained. No map/actor ID exceptions in production. The derived marker
is JsonIgnore and never rewrites authored properties or saved state.

Common streaming eligibility excludes these walls; original Show, client create92
and Reset explicitly override the fallback through existing reveal permission.
Explicit Hide/death retain priority. AOI checks stale eligibility before its
movement threshold so old streamed actors/checkpoints receive22 while stationary.
No forced quest completion or geometric pairing with80004.

Three ReconstructedBarrierTests cover real candidates and intact80004, arbitrary
map/actor IDs, graph/typed-list ownership, unknown external/malformed graphs,
no-network scenes, stationary removal, Show/Reset/Hide/death, travel and properties.
181 tests passed; Server/Inspect/tests builds0 warnings/errors; both external
smokes and3pinned scenarios passed.

Original229-input user report replays with0handler errors. Intentional first
difference: event2721 now emits22 removing1095 before movement ACK; finalVisible
has no1095, every other recorded final visible actor is preserved. Current quest
dd7bec remains Processing, ba2bf7dc incomplete, original is_enabled=true unchanged,
dead/hidden sets unchanged. Local barrier-ownership.scenario.json pins the original
ZIP/hash and desired assertions rather than rebasing old output.

Server-only change; Core/App/client DLL untouched. Collector request restored.
User must Hot Reload/reconnect and verify physical passage; replay does not prove
rendering/collision. Preserve diagnostic export164451 before reload.
