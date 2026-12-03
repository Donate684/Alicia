# Sector Scanner: real area activation

The current Quarry scanner actor20031 is visible and interactive, but the generic
84 handler previously ACKed `unlock` without changing area state. Latest ZIP is
truncated and cannot prove every earlier event; report-summary.json preserves
session/hash/current position/q22. Fresh latest.log shows repeated84/unlock with
56 only. Source scanner properties area_id/data_key/mark_id are already present.

## Source and wire facts

- Four authored int_factory_area_unlocker actors: lv003/20031→areaId301,
  lv005/140060→areaId501, lv006/70001→areaId601, lv006/70173→areaId602.
- SceneAreaTable binds areas to their scenes;301 bandwidth70, others50.
- Original mission_mai_e2m1.tail reference1117 CheckSceneAreaUnlocked has condition
  404ba8a7, literal map01_lv003, literal areaId301. The typed quest q22 references
  objective1058. The binary body, hash and exact decoded values are retained in
  conditions-raw.json. Native metadata confirms _sceneId/_areaId Param<string>.
- Existing original39 is SceneName tag1/string, AreaId tag2/string.20 carries area
  groups and25 carries current area's actual IDs. No Core contract edits needed.

Reproduce the evidence with:

```
node tools/Alicia.Inspect/Restore-SceneAreaConditions.cjs docs/audits/mission-entries/source assets/config/missions_catalog.json src/Alicia.Server/Data/scene-area-condition-evidence.json docs/audits/sector-scanner-source
```

## Change and preservation

Handle only exact template/unlock and current alive visible source actor. Bind
area from authored placement and reject scene/table mismatch. Ignore all request
property overrides. Nullable world UnlockedSceneAreas preserves schema compatibility;
normal scene travel, login area groups,25,39 share source-validated projection.
No scanned area is inferred from having visited a map or tracked a quest. Save
before notification, rollback on IO failure; retry can resend missed39. No item
rewards or quest completion RPCs are fabricated. Quest evaluator consumes actual
(scene,area) pairs. Active-requirements sync recovers a saved activation after a
missed mission notification. Catalog hash guard prevents stale evidence application.

No invented scanner property, forced model visibility, map-wide unlock, automatic
quest skip, save edit, enemy reset, client patch or gameplay invocation. Existing
intro single-area behavior remains. Standing enemy diagnostic targets restored.

## Validation and limits

Six added tests cover four real84 requests with malicious area override, correlated
56+39, only one area, duplicate activation, inventory preservation, disk/reload,
travel, wrongevent/foreign/unknown/hidden/dead requests, failed-save rollback, and
exact source condition scene+area matching. Initial test expectation incorrectly
assumed source area_id absent from initialized properties; corrected to assert
unchanged original value, which directly checks forged request rejection.
386/386 full tests pass,0buildwarnings/errors. Both externalsmokes,3TCPscenarios,
Inspect build/audit/index and diffcheck pass. Restoration index15578/16806/698.

User must HotReload and reconnect then activate F. Actual original scanner animation,
construction UI and live successor quest confirmation remain pending. These server
checks do not prove full template callback scheduling, cross-scene power transfer,
bandwidth enforcement or all factory operations. Map marker state is left to its
existing source client flow; no speculative server marker state was introduced.

## Client completion transition (3 December)

The Park scanner 140060 accepted requests and persisted areaId501, but kept the
interact prompt. The original `data_int_factory_area_unlocker` in
`main/f7fd0252b0.ab` defaults `is_available=true`. Graph nodes 6–13 consume the
false transition to hide interaction 0, play the stock sound, await the cutscene
from `data_key`, and open factory region unlock UI for `area_id`.
Nodes 21–22 and 25–27 drive the animator from the same property.
The placement supplies the cutscene and area independently for each actor.

Alicia persists the area's unlock and the original actor property together. 39
arrives before 56 and the server-originated 28 so the local cutscene and popup
can read the area state. Already-unlocked saves without the actor transition
can complete it once through the normal interaction. Subsequent requests
acknowledge and resync the area. A reconnect includes the saved actor property
in the initial view so the animation does not need to replay. The original
construction-capacity system is separate from this transition. The player
confirmed the scan, result panel and hidden prompt for areaId501.

All four scanner marks start at Inactive=1 and the original mark template
provides a dedicated Active icon. Alicia projects Active=2 from the exact
saved area for 44/45 and echoes authoritative state on 101. Existing
areaId501 saves acquire the active icon through normal login. The player
confirmed the new icon in the Park after Hot Reload and reconnect.
