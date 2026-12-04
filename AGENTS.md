# Alicia repository instructions

Start with the [gameplay handoff](docs/CONTINUE_STORY.md), then use the [subsystem map](docs/CURRENT_GAMEPLAY_STATE.md) and [diagnostics runbook](docs/RESTORATION_TOOLS.md). [Archives](docs/archive/README.md) are historical evidence.

## Working on a live session

- The user operates gameplay, Hot Reload, restarts, and save restoration. Preserve every existing profile and localization asset. Keep live saves read-only during investigation. Resolve the underlying mechanic without granting progress, forcing gates, replacing actors, or moving triggers as a workaround.
- Match the latest logs and recorded session to the map, quest stage, engine build, and save. A screenshot, a frozen recording, and the logs attached at export can describe different moments. Export the failing window before Hot Reload or shutdown. Use Copy Bug Report or `diag export-current` for the rolling capture under `%APPDATA%/Alicia/diagnostics`.
- Trace authored data → client action → request → server state and save → response → client result. When the request is missing, inspect client conditions and context. Use isolated replays and fixtures. Separate server verification from observed client behavior and distinguish reconstructed rules from Alpha evidence.

## Code and deployment

- `src/Alicia.Core` owns protobuf contracts and framing. `src/Alicia.Server` owns gameplay, persistence, and scene streaming. `src/Alicia.App` owns the Avalonia UI and the collectible in-memory server loader. Keep completed server DLLs non-locking for Hot Reload.
- Server-only changes need a Server build and user Hot Reload. Close Alicia before rebuilding shared Core or the app. The user closes Endfield before replacing any loaded client library. Follow the [native diagnostics runbook](tools/Alicia.NativeDiagnostics/README.md) and preserve the installed collector and verified rollback. Client patch source is the sibling `Alicia.ClientPatch/patch`. Localization belongs to the sibling Alicia.RuTrans. [Localization routing](docs/LOCALIZATION_RULES.md)
- Match TAlpha command IDs, member tags, scalar wire types, correlated sequences and packet order. Keep the TCP framing, login sequence, and scene-load handshake. Attribute base/value fields use protobuf doubles. Preserve mutually exclusive overworld/rift payloads. Use the [proto reference](docs/proto_reference.rs) and the relevant native evidence or TCP regression.
- Validate requests and their prerequisites before accepting changes. Commit related inventory, world, and quest changes atomically before publishing a successful response or reward. Preserve rollback and retry behavior. Keep passive production and player position on the coalesced five-minute checkpoint, with immediate commits for transactions and quest progression and a flush at disconnect or server stop.

## Gameplay contracts

- Factory world alias `test01`, logical region, scene name, and area ID are distinct. Resolve the region from the loaded scene. Keep the virtual inventory node 1 distinct from the physical Protocol Core. The latter registers through 219 before assignments. Calculate placement and power from authored footprints, connections, and sources. Respect technology gates and keep existing cargo, inventory, and assignments on reload. [Factory status and contracts](docs/CURRENT_GAMEPLAY_STATE.md#фабрика)
- For movement-driven events and AOI, use the squad leader's actual movement. Respect authored quest, phase, spatial, and callback gates and the order of quest objectives. Check streamed actor, native visibility, and interaction separately. Persist explicit interactive property changes and acknowledge `CsFinishDialog` before exit effects. Keep defeated/hidden entities and unrelated encounter state intact. [Story and world contracts](docs/CURRENT_GAMEPLAY_STATE.md#сюжет-и-мир)

## Verification

```powershell
dotnet build Alicia.slnx -c Debug
dotnet test tests/Alicia.Tests -c Debug --no-restore
dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- scenario suite tests/Scenarios
```

Run focused tests first and the full test suite for gameplay changes. For protocol, story, and visibility changes, check a recorded request or scenario, then confirm the observable behavior in the original client. Verify documentation links and commands for docs-only edits. [Validation matrix](docs/audits/VALIDATION.md)
