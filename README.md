# Alicia Server Framework

A modern C# (`.NET 11`) & `Avalonia UI` private server emulator and developer suite for *Arknights: Endfield* (Alpha), engineered with a non-locking hot-reload architecture.

## Highlights
- **Non-Locking Dynamic Engine:** `Alicia.App` loads `Alicia.Server.dll` into memory using a collectible `AssemblyLoadContext`, allowing `dotnet build` and **⚡ Hot Reload** while the server and game client remain running.
- **Protocol & Framing:** Async TCP Game Server (`:1337`) with 3-byte binary Protobuf framing + HTTP Remote Config & Dispatch Server (`:21041`).
- **Built-in Developer Suite:** Live server console, Packet Sniffer & Inspector (`IN`/`OUT` + hex preview + clipboard export), and persistent window geometry.
- **Modular Architecture:**
  - `Alicia.Core` — Protocol contracts (`CmdId`, `CsHead`, `GamePackets`), framing codec, sniffer models.
  - `Alicia.Server` — Game server, login state machine, scene streaming, level data loader (`assets/config/level_data`), HTTP config server.
  - `Alicia.App` — Avalonia desktop GUI.

## Quick Start

```powershell
dotnet build Alicia.slnx -c Debug
dotnet run --project src/Alicia.App/Alicia.App.csproj
```

## Project documentation

- [Repository instructions](AGENTS.md) for architecture, protocol and operating rules.
- [Gameplay handoff](docs/CONTINUE_STORY.md) for the latest client verification and the fresh-profile route.
- [Subsystem status](docs/CURRENT_GAMEPLAY_STATE.md) for implemented behavior, boundaries and source audits.
- [Diagnostics](docs/RESTORATION_TOOLS.md) and [validation](docs/audits/VALIDATION.md) for capturing, replaying and checking regressions.
- [Roadmap](ROADMAP.md) for the next playthrough and the `.alice` save format.
- [Localization](docs/LOCALIZATION_RULES.md) for the separate Alicia.RuTrans project.
- [Historical snapshots](docs/archive/README.md) for investigation history.
