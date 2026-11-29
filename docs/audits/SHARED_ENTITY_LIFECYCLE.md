# Shared object lifecycle — 2026-11-29,18:02 Kyiv

Follow-up18:27: user authorized general reconstruction for all maps. The separate
ReconstructedPopulation resolver now supplies bounded mission/dialog-derived
demand, without a Katia ID rule; real-report replay shows Katia. See
RECONSTRUCTED_POPULATION.md. Original exact lifetime timing remains unknown;
the earlier source-only limitation below is historical, not a ban on the newly
authorized fallback.

This follow-up addresses common object lifecycle defects across NPCs, enemies and
interactives. It does not invent Katia's original population rule or globally show
default-hidden actors. The earlier NPC script audit remains valid: Katia20008 has
no explicit loaded Show path, and the retained report contains no create request
that would prove this handler defect caused her absence.

## Contracts and first broken boundaries

| Operation | Previous server behavior | Shared correction |
| --- | --- | --- |
|Client CreateEntity92 for authored NPC/interactive|Only enemies were looked up; other types received an allocated ID but no actor packet|Resolve every supported authored type in the loaded scene, validate entire batch,31RPC then21 with stable IDs|
|Repeated Show/create|Scene visibility deduplication|Retained; no duplicate actor packet and no resurrection from actual death|
|Client generic removal93 of NPC/enemy|Always marked dead; fired death/kill logic|Reversible explicit hide,32/reason0; actual enemy death remains87KillMonster path|
|Script Show/Hide/list|Prior common visibility implementation|Retained with shared eligibility and explicit unknown-target/callback/cross-scene diagnostics|
|ResetEntity111 / ResetEntity,List actions|No handler or graph implementation|Explicit reset state + native50, with normal21 when absent or for NPCs|
|Travel away and back|Current dead/revealed sets cleared, losing positive visibility and death suppression|Scene-local inactive state stored/restored separately from AOI; old current-scene fields remain compatible|
|NPC materialized after saved transform|Native spawn ignored packet position; repeated unchanged transform yielded no move|Shared21 sender emits saved authoritative23 transform after actor enters, including login/AOI/quest/create/reset paths|
|Visibility diagnostics|NPC-only decisions|Bounded256 general entityVisibilityDecisions; NPC subset remains compatible|

The generic removal schema has scene_name/id_list only, no removal reason. For
interactive objects, old destructive handling is retained because actual jumpcore
destruction and objectives rely on it. Therefore generic interactive Hide versus
real destruction is **not fully disambiguated**. Script Hide is reversible and
explicit Reset recovers state; never claim all93 packets are deaths or all are hides.

## Native and schema evidence

- ENTITY_OP_TYPE enum0None/2Id, matching proto_reference.rs. Existing authored
  requests accept these forms and optional matching object type; dynamic unknown
  templates are explicitly rejected, not acknowledged with a fabricated actor ID.
- GameplayNetwork.ShowEntity22A1C00 constructs entity request records using logic
  IDs. HideEntity.ExecuteWithCallback2432D80 calls
  GameAction.DestroyEntity23E35B0, which calls GameplayNetwork.DestroyEntity229F640
  →229F860. A generic removal request can therefore originate in Hide, not combat.
- GameplayNetwork._Handle_DestroyEntity22A4A30 branches on reason0 (ordinary actor
  removal) versus1 (death path with different interactive handling).
- _Handle_ResetEntity22A5EA0 removes a found actor then respawns type16Enemy and
  type32Interactive only. It returns for an absent actor and has no NPC spawn
  branch. Shared reset therefore sends50 correlated to the request, then21 for
  absent objects/NPCs; a live enemy/interactive needs only50.
- Reset messages111/50 already have command IDs. Added Core payload contracts
  exactly match proto_reference.rs: Cs scene1, unpacked repeated u64 IDs2; Sc
  scene1, single u64 ID2. No guessed tags/command IDs or handshake changes.
- Original LevelEntityData has dependencyGroupId but current exported data does
  not supply a Katia population condition. Its presence in metadata is not enough
  to invent a group activation rule. Native LevelData has ordinary object lists
  and lookup dictionaries, not an exposed generic existence-condition table.

Code windows and disassembly: investigation-e1m5/entity-lifecycle-native/. Windows
contain adjacent methods; read method boundaries and respect build-specific RVAs.
NPC transform contract evidence remains NATIVE_GUIDANCE.md (native spawn ignores
common_info.position/rotation, SetNpcPosRot needs a live actor).

## State model and persistence

SceneInterestManager separates: authored entity identity, current requested
eligibility (default/revealed/explicit hide), actual dead state and transient
streamed membership. InitializeScene and UpdatePosition share the eligibility
predicate. FindSceneEntity rejects foreign scenes and supports authored NPC,
enemy, interactive and saved factory-interactive lookup. Foreign/unknown reveal
does not leave a phantom positive permission in the save.

Optional InactiveSceneEntityStates stores Dead/Revealed for maps not currently
loaded. Current-scene DeadEntities/RevealedEntities remain the compatibility
source; HiddenEntitiesByScene already stores negative overrides. Load clones
sets; scene switch snapshots current state, restores destination and keeps numeric
IDs isolated. Empty new dictionaries are omitted from old-format saves/checkpoints.
Existing lost historical reveals cannot be recovered by guessing; no live file
was edited or migrated directly. No timed respawn policy is inferred: explicit
script Reset clears dead/hidden state; respawn schedules remain separate work.

ResetEntity/List graph effects validate local target/context, retain reset intent
and final visibility separately, merge reset intent, and preserve final Hide.
Startup/required-script preparation also applies resets before streaming.
Unknown single targets now block with diagnostics instead of silently emitting
nothing. Callback waits/cross-scene forms remain unsupported, explicitly diagnosed.

Create validation is transactional before eligibility/ID changes: unknown IDs,
foreign map, mismatched type, unsupported op and mixed invalid batches fail. This
replaces previous false-success dynamic allocation; full temporary/template-based
creation is not implemented. Actor types outside the existing level model require
their own verified packet representation.

## Verification and operating state

EntityLifecycleProtocolTests adds13 cases: both authored create modes on all3
types, identity/repeated dedup/save, whole-batch no-mutation rejection, reversible
NPC/enemy removal without kill progression, actual-death Show suppression and
explicit reset, live/absent interactive reset, native NPC transform ordering on
reentry, map roundtrip/JSONreload/isolation, reset→hide and unknown target blocking.
Expected serialized commands use CmdId; ScMoveObjectMove is23 (5 is ScPing).

Final173 tests pass; both external smokes and3pinned scenarios pass. Full solution
and Inspect build0warnings/errors; graph/index/NPC audit regenerated, scoped diff
check clean. The prior171 count preceded the last2regressions. Existing jumpcore
and story tests remain intact; no fixture rebasing or baseline regeneration.

The unchanged last real report also replays compatibly and exactly:84inputs,
0issues. That window has no relevant create/reset request; it confirms preserved
behavior, not a real-client demonstration of these corrected paths.

User explicitly closed Alicia for Core rebuild. Latest available report remains
17:20:59 episode152059/0daf841d...; no newer ZIP appeared despite the close reply.
Later log lines are not falsely included in that episode. Native collector kept,
target request restored to enemy-state template; normal rollback untouched. HEAD
349f44e, existing work retained; no assistant commit/reset/gameplay/GM/save edit or
Hot Reload. Core/App rebuilt while GUI absent. User must reopen Alicia, reconnect
and provide the next real episode for client validation.

Katia's original pre/post-dialog world-presence rule remains unresolved. These
shared fixes eliminate proven generic failures; they do not prove that actor will
appear where no actual producer requests it. Continue from script/ownership →
resolved request → eligibility →21/23 →native actor, not a permanent NPC exception.
