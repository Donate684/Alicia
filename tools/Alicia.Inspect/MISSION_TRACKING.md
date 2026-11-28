# Restoring original objective tracking

The catalog exporter originally omitted `Objective.trackingInfo`. Conditions alone
are insufficient: a ReachDestination area and its marker can be different actors,
and a CheckTalkFinish dialog does not identify the NPC instance to reveal.

`Restore-MissionTracking.cjs` restores EntityTrackingInfo, NPCTrackingInfo and
PosTrackingInfo from original mission MonoBehaviour exports. It expects each
`mission_id.json` (type-tree fields through clientActionMap, without references)
and `mission_id.tail` (the remaining managed-reference bytes) in one directory.
These are offline asset exports, not player saves or native process captures.

```powershell
node tools/Alicia.Inspect/Restore-MissionTracking.cjs --source-dir C:/exports/missions --catalog assets/config/missions_catalog.json
# Review the report and diff; only this form writes the catalog:
node tools/Alicia.Inspect/Restore-MissionTracking.cjs --source-dir C:/exports/missions --catalog assets/config/missions_catalog.json --write
```

The utility validates matching quest/objective counts and supported reference
layouts before writing atomically. It preserves conditions, descriptions, rewards,
quest order and existing local fields. Repeating the same import reports zero
changes. Missing source files are left untouched. Unknown layouts fail the import.

The 2026-11-28 restoration inspected 139 original mission assets, 1135 quests and
924 objectives: 270 entity, 94 NPC and 53 position tracking references. Runtime
visibility resolves only Processing quests from accepted missions in the current
scene; quest name formats are not inferred. NPCs use existing level-data actors.
93 NPC references resolve to supplied map actors. The original reference to
`npc_2025_richard_g01_i001` in `mission_sid_e2m9_q#1` has no matching actor in the
supplied map01_lv006 data; no replacement coordinates or NPC are invented.

## Public dialog participants

A tracking NPC can be only one of several scene participants. The original
`dlg_e1m4q7` requires both brothers; exposing only its tracking speaker causes a
native DialogManager actor-index failure during Skip.

`Restore-DialogSceneActors.cjs SOURCE_DIR INDEX_JSON OUTPUT_JSON` reads original
dialog MonoBehaviour JSON exports and an index `[{id,bundle}]`. It extracts only
`_serializedGraph.derivedData.actors` entries with actorType256 into
`assets/config/dialog_scene_actors.json`, retaining their bundle provenance.
Private actors and characters are intentionally left to their client lifecycle.
The import is deterministic and atomic; identical input reports changed=false.
The current extraction checked126 available dialog assets and recovered47 dialog
entries with53 public NPC references. Runtime resolves them for active talk
objectives in the original scene. Purely script-owned dialogs without an active
talk objective require separate activation integration; do not reveal every
possible dialogue branch or every NPC globally.
