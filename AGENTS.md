# Alicia repository instructions

Start gameplay work with the [current handoff](docs/CONTINUE_STORY.md). Use the [subsystem map](docs/CURRENT_GAMEPLAY_STATE.md) for stable gameplay contracts, the [diagnostics runbook](docs/RESTORATION_TOOLS.md) for recordings and replays, and the [validation matrix](docs/audits/VALIDATION.md) for verification and deployment. The [archive](docs/archive/README.md) preserves historical evidence.

## Live session

- The user operates gameplay, Hot Reload, restarts, and save restoration. Preserve profiles and localization assets. Read live saves without modifying them. Fix the original mechanic without granting progress, forcing gates, replacing actors, or moving triggers as a workaround.
- Match logs, recording, scene, quest stage, build, and save. Export the failing window before Hot Reload or shutdown via Copy Bug Report or `diag export-current`. Recordings live under `%APPDATA%/Alicia/diagnostics`.
- Trace authored graph or data → client trigger → request → server state and save → response → client behavior. Use isolated replays and fixtures. Report server verification and observed client behavior separately. Keep unknown client/server ownership explicit.

## Code and protocol

- `src/Alicia.Core` owns protobuf contracts and framing, `src/Alicia.Server` owns gameplay, persistence and scene streaming, and `src/Alicia.App` owns the UI and collectible server loader. Preserve non-locking Hot Reload.
- Match Alpha command IDs, protobuf tags and scalar types, response sequences and packet order. Preserve framing, login and scene-load handshakes, double-valued attributes and mutually exclusive overworld/rift payloads. Check the [protocol reference](docs/proto_reference.rs) and native evidence or a TCP regression.
- Validate prerequisites. Commit related world, inventory and quest changes atomically before publishing success or rewards. Preserve retry behavior and the [checkpoint policy](docs/CURRENT_GAMEPLAY_STATE.md#профиль-и-сборка).
- Preserve authored quest, phase, spatial and callback gates. Use the squad leader's actual movement for AOI and triggers. Check streaming, client visibility and interaction separately. Acknowledge `CsFinishDialog` before exit effects. Preserve defeated and hidden actors, and unrelated encounter state.
- Resolve factory regions from the loaded scene. Keep `test01`, logical region, scene and area ID distinct. Keep virtual inventory node 1 separate from the physical Protocol Core, which registers through 219. Use authored footprints, connections and power sources. Preserve cargo, assignments and technology gates.

## Build and verification

Run focused tests before the full `Alicia.Tests` suite for gameplay changes. For story, scene and protocol changes, verify a recording or scenario, then confirm observable behavior in the original client. For docs, verify links and commands.

Build `Alicia.Server` for server-only changes. The user handles Hot Reload. Close Alicia before rebuilding shared Core or the app. The user closes Endfield before replacing a loaded client library. Follow the [native diagnostics runbook](tools/Alicia.NativeDiagnostics/README.md) and preserve the collector and rollback. Client source is in `subprojects/Alicia.ClientPatch/patch`. [Localization routing](docs/LOCALIZATION_RULES.md)
