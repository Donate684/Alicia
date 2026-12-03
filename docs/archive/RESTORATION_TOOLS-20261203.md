# Restoration diagnostics and regression workflow

Start with [current gameplay state](../CURRENT_GAMEPLAY_STATE.md) and the latest
[story handoff](../CONTINUE_STORY.md); this document describes tooling, not live progress.

## Intentional scenario asset migration

Scenario JSON now supports `AllowAssetMismatch` (default false), the explicit
equivalent of replay's `--allow-assets`. The three synthetic tests/Scenarios
fixtures opt in after adding the reconstructed Sector Relay Tower configuration.
Their original ZIPs, SHA256 pins, inputs and endpoint assertions remain unchanged;
this is a regression experiment against changed assets, not an exact old replay.
No-final-state failures include original replay issues so fingerprint rejection is
visible. Real reports retain strict asset matching unless explicitly requested.

## Strict source-empty trigger3 entries

Restore-MissionEntries.cjs now admits trigger1/3/4 only with every original
autoempty/actionless/noheaders/nogates/noreward/nofailure/firstentry/successor/
reviewedhiddenlink guard. Current9verifiedentries, including the reviewed Research Center setup linkage.
The optional reviewed-link file explicitly retains source hiddenq0_1 for e2m2;
see audits/RESEARCH_ARRIVAL.md. This is separate from full mission-route proof.
AIC nativegoal/recordedstate/localhashscenario/limits: audits/AIC_ENTRY.md.
No per-IDpatch or sidequestcost autocompletion; manualtrackselection preserved.


## Native reward-pack consumption

Rift UI uses260/101/261 before308, not worldreward263/264. GetLatestRewardPack
consumes/removes nativecacheentry; retries rebuild via260/261virtualitems without
101/regrant. Evidence/nativewindows and currentclient-validation limits:
audits/RIFT_REWARD_UI.md. Never equate inventorygrant tests with renderedpopup.


## Fixed Rift reward claim receipts

Finite unique authored combatowner requires actual all-enemy deaths; unknown
puzzle/dynamic completion stays unsupported. Durable inventory DungeonRewardClaims
commit with items; run claimkey persists before inventorywrite. IOfailure tests
use isolated roots; no live-save mutation. Original report/local scenario:
audits/rift-source/rift-reward.scenario.json. Evidence/limits/HUDinvestigation:
audits/RIFT_REWARDS.md. No invented sidebar quest or CheckCostStamina credit.


## Rift save rollback and stale context

dungeons.json is a recognized optional backup file; absence in an older snapshot
removes newer state. Slot overwrite also preserves absence. Core backup tests use
SaveBackupManager.UseIsolatedRoot; never exercise restore against real users.
New validated overworld entry can replace stale off-scene run, not nested/current
instances. Fresh local scenario: audits/rift-source/rift-stale-entry.scenario.json.
Evidence and limits: audits/RIFT_STALE_CONTEXT.md.


## Shared Rift combat variants and defeat

Audit-DungeonVariants.cjs assets docs/audits/rift-source/variant-audit.json records
source hashes/exact enemy-template-level owner matches and unknowns.9matches,
14noncompeting,8unresolved entries reject rather than spawn all variants. No ID
suffix/ordinal/best-match inference. Real failure capture is pinned by local
rift-source/rift-defeat.scenario.json; source/lifecycle/remaining contract limits
and actual source-vs-replay-vs-user boundaries: audits/RIFT_DEFEAT_VARIANTS.md.


## Rift protocol and instance transport

Rift entry uses original DungeonTable and protocol371/301 plus24/88/25; table
unlocks and owned configured squad are required. dungeons.json preserves run and
return origin; checkpoints also capture it. Original report hash-pinned local
scenario: audits/rift-source/rift-entry.scenario.json. Native25clears enemy actors,
so dungeon initial enemies follow25. Scope/evidence: audits/RIFT_LIFECYCLE.md.
Challenge timers/waves/victory/reward contracts remain open; do not treat entry
or a374request as proof of completion. User closedGUI for Core/App rebuild.


## Side-mission acceptance evidence

Restore-MissionAcceptance.cjs extracts strict literal automatic acceptance from
retained episode JSON/tails, bound to catalogSHA. Three verified rules,17unknown
candidates; never infer acceptance from a story requirement. Generation command,
current coverage and verification: audits/SIDE_MISSION_ACCEPTANCE.md.


## Original mission setup evidence

Reviewed runtime routes/travel are embedded in `src/Alicia.Server/Data/mission-routes.json`,
catalog-SHA-bound and shown separately by Audit-MissionSequence. They are explicitly
reconstruction, not original-server transition proof. The Hub Base return waits
for an actual target scene-load event; its persisted map-waiting state can resume
on reconnect. Source/video/capture limits: audits/mission-sequence/e1m8-return-evidence.json.
There is no generic transport for arbitrary map goals or historical credit.
Strict source-empty entry admission now supports linked hidden groups only when
the reviewed route preserves exactly the original hidden count and target set;
unknown groups stay blocked. Do not delete hidden branches to retire an entry.

`Restore-MissionEntries.cjs` generates the embedded runtime evidence and all-mission
entry audit from retained typed original JSON/tails, checking all client action
ports. Regeneration command and guards: audits/MISSION_ENTRY_OWNERSHIP.md. Do not
hand-add a quest ID or classify arbitrary empty/hidden/wait/dialog stages as safe.
Catalog SHA mismatch disables generated entry retirement; regenerate and rebuild.
Source unavailable remains unknown. Quest runtime ownership uses declared catalog
membership plus unique accepted-owner disambiguation, never `_q#`/prefix guesses.

## All-map entity ownership triage

`node tools/Alicia.Inspect/Audit-EntityOwnership.cjs assets docs/audits/entity-ownership`
records every enemy/NPC/interactive placement with source hashes, declared owner,
literal graph and initial typed entity-list references. Reports orphan enabled
advanced-wall candidates separately. Missing references are unknown, not authority
to change visibility or evidence that a branch ran. Template/dynamic/server-only
owners remain outside structural analysis. User approved a bounded network-scene
orphan-wall policy; exact scope/native evidence/regressions: audits/BARRIER_OWNERSHIP.md.

## NPC script-to-wire audit

User-authorized general replacement reconstruction now has separate candidates in
NPC audit, and live reconstructedEntityDemands/reconstructionIssues with provenance.
These are fallback decisions, not original script execution. See
audits/RECONSTRUCTED_POPULATION.md; public-dialog/script owners and explicit Hide/death
retain priority. The shared resolver applies all loaded scenes and all3entity kinds.

`npc-audit <scene|all> [--recording episode.zip] [--output directory]` writes
NPC_VISIBILITY.md and npc-visibility.json: NPC defaults, explicit script paths,
branch conditions/getters, bounded reachability, unsupported/dynamic references,
dialog ownership, recorded graph visits versus actual21/22/32 packets and final
eligibility. No live gameplay/replay/save mutation. Live debug/Copy Bug Report also
includes bounded npcVisibilityDecisions with exact per-ID script origin and
suppression/preparation outcome after user Hot Reload. Prepared is not delivered
or rendered. Details/results/limitations: audits/NPC_SCRIPT_ANALYSIS.md.

Implemented on 2026-11-28. These tools make failures reproducible and inspectable; they do not implement the remaining game mechanics or prove original-server correctness. See `audits/SCRIPT_GRAPH_AUDIT.md` for graph coverage and `audits/restoration/NEURAL_HANDOFF.md` for the generated English capability report.

## Record a failure

After the user enters the game, use Alicia's **Diagnostics** menu or session GM commands:

```text
diag status
diag start
diag stop
diag export
diag export-current
```

Start immediately before reproducing a problem; Stop freezes that episode. Export exports the frozen episode if present, otherwise the active window. Repeated Stop preserves the frozen episode. Background recording continues after Stop; export-current always exports that rolling window. Start replaces the previous episode. Re-authentication and external save restoration invalidate the previous window explicitly. Capture is memory-only until export; stopping the server or Hot Reload loses unexported events.

Automatic capture keeps up to eight 32-command checkpoint segments / 16 MiB. Explicit recording keeps up to 64 segments / 64 MiB. Old whole segments are evicted, preserving the starting checkpoint of the retained events. A stopped episode is retained separately while the smaller rolling window continues. Oversized segments are discarded and truncation is reported; this is bounded capture, not an unlimited history. No periodic timer events are synthesized.

Archives are saved under `%APPDATA%/Alicia/diagnostics/`. Copy Bug Report exports the current window and includes its path, plus a fresh state dump when available. The clipboard text is not the ZIP itself. Bundle contents:

- Versioned manifest, logical session ID / UID, assembly MVID fingerprint, exported-asset SHA256 values and attachment integrity hashes.
- Initial checkpoints per segment, authenticated logical inputs including movement, ordered output frames, command time/random seed, script traces, handler outcomes and before/after state changes.
- Final checkpoint, state dump, English episode report and bounded server/client log tails. Login inputs are excluded; attached logs can contain other sessions and should be reviewed before sharing.

For a frozen episode, final-state.json is its frozen endpoint; state-dump.json and attached log tails describe export time and may be later. The episode report uses the checkpoint endpoint. Capture faults are reported and disable capture without preventing the underlying game handler.

## Offline CLI

Run from the repository root. Build `tools/Alicia.Inspect/Alicia.Inspect.csproj` first. The examples below abbreviate the command prefix as `inspect`:

```powershell
dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- <arguments>
```

```text
recording inspect <episode.zip>
recording report <episode.zip> --output <directory>
replay <episode.zip> --output <directory>
index <directory>
explain quest mission_mai_e1m4_q#15 --recording <episode.zip> --output <directory>
explain entity map01_lv001 70576 --output <directory>
explain script map01_lv001 5 --output <directory>
```

Replay uses the same production command handlers, an offline server instance, in-memory output transport and a unique temporary save directory. It does not connect to the live server or restore the player's saves. Checkpoints include private mission/script runtime, AOI, character state, guides, interactive properties and pending teleports. Login/merge envelopes are not replay inputs: authenticated merge children are captured once in order. Safe session GM mutations are supported; external backup operations are rejected.

Each command uses its captured time and seeded random scope. Output frames and complete server-state hashes are compared; the first differing packets and available field paths are reported in replay-result.json and EPISODE_REPORT.md. Assets must match unless the explicit `--allow-assets` experiment option is supplied. Engine changes are reported and allowed so a fix can be compared. Session-local capture cannot promise exact reproduction of concurrent sessions interleaving global counters. Client physics, rendering, UI and callback generation are outside replay. It is possible to reproduce a bug exactly.

The dependency index contains original payloads, source hashes and bidirectional links across quests, conditions, scripts, entities, dialog actor candidates, guides, items, rewards and formulas. Explicit cross-map teleport targets are linked. Scene-local inferred references are labelled; unresolved references are investigation candidates, not proof of corrupt extraction. Explain separates exported facts, recorded facts, approximations and unknowns. Static indexes alone do not establish live visibility or quest completion.

## Scenarios and reference traces

```text
scenario create <episode.zip> <name.scenario.json> --label <description>
scenario run <name.scenario.json>
scenario suite tests/Scenarios
reference from-recording <episode.zip> <trace.json> --provenance <description>
reference import <external-trace.json> <validated-trace.json>
reference compare <reference.json> <episode.zip-or-trace.json> --semantic --output <result.json>
resources from-index <inventory.json>
resources verify <inventory.json> --root <export-directory> --output <result.json>
```

Scenarios pin a bundle hash and final scene, quest states, minimum bag contents and required outgoing commands. ExpectedStatePointers adds arbitrary JSON Pointer assertions against the final checkpoint; values are JSON encoded strings (for example `"/World/SceneName": "\"map01_lv002\""`). RequireExactReplay defaults to true. For intentional fixes set it false and specify desired postconditions; do not regenerate a failing baseline just to make a test green. Empty scenario suites fail. CLI exit codes are 0 success, 1 mismatch/assertion failure, 2 invalid input.

ExpectedFirstOutgoingCommands maps an input command ID to its required first output for every matching event, and fails when the input is absent. Example: `"ExpectedFirstOutgoingCommands": { "341": 131 }` requires ScFinishDialog before effects of each recorded CsFinishDialog. This checks server lifecycle ordering; it does not emulate the client's UI.

Neutral reference format v1 requires Provenance, Scope and Packets of Direction (`IN`/`OUT`) plus FrameBase64 containing complete framed bytes. Alicia-derived traces are explicitly labelled reconstructed evidence. Exact comparison preserves all bytes. Limited semantic comparison ignores only header sequence and ServerTime/Tms/ServerTs; entity IDs, transforms, item counts, packet order and other fields remain significant. A trace from Alicia is not an original-server reference.

Resource inventory v1 requires Provenance, BuildId and Resources containing Id, ExportPath, Sha256 and Dependencies. Verification checks declared files/hashes/dependency IDs/duplicates and prevents paths outside the chosen root. From-index inventories the exports available here; it cannot prove that the original client extraction is complete. Importing a trustworthy original inventory or reference capture remains external work.

## Current boundaries

All eight diagnostic capabilities are implemented: identity/fingerprints, bounded capture/export, isolated replay, explanation, dependency/resource index, capability registry, scenario regression suite and neutral reference comparison. Parameter/ownership classifications explicitly remain partial where no evidence exists. Wait/callback scheduling, missing script event producers, unsupported decoration actions and durable gameplay continuation are separate implementation work. The deferred map01_lv002 spawn problem remains unresolved. User controls gameplay and Hot Reload; tools do not auto-complete quests or repair live saves.
