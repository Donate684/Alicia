# TAlpha factory quickbar protocol

The client stores four bars of eight slots for each `FCQuickBarType`. `ScdFactorySyncQuickbar.List` is flattened: `index = bar * 8 + slot`, length 32. The current Lua UI calls `GetQuickBar(type, 0)`, displaying only eight slots; this does not reduce the wire payload to eight entries.

## Native evidence

Read-only diagnostics in the existing client loader queried IL2CPP metadata and saved the relevant native method instructions. No diagnostic hooks or asset patches remain installed.

- `Common.Beyond.dll`, `Beyond.GEnums.FCQuickBarType`: `Inner=0`, `Outer=1`, `Max=2`. Max is not a valid quickbar type.
- `Gameplay.Beyond.dll`, `RemoteFactoryCoreSystem.SyncFactoryContext`, GameAssembly RVA `0x28A4F60`: loop at `0x28A5240` compares bar index with 4; inner loop compares slot index with 8 at `0x28A5275`; `0x28A527A` computes `slot + bar*8` before repeated-field indexing at `0x28A5291`.
- `GetQuickBar`, RVA `0x28A0800`, returns the selected bar from the per-type storage.
- Legacy `Beyond.GEnums.SystemType.FacQuickBar=121`. `FacQuickBarCtrl.ShowFacQuickBar` still checks `PlayerDataUtil.IsSystemUnlocked` with this enum. The login unlock list previously omitted 121.

The old server sent three types (0,1,2), each with just eight strings. Native initialization threw `ArgumentOutOfRangeException` in `SyncFactoryContext` when reading the next bar. The scene could still load, hiding this failure until the tutorial opened inventory.

## Resulting behavior

Login sends two quickbar types, each with 32 strings including empty slots. Existing shorter saves are padded without losing configured items. Unknown legacy storage entries are retained in saves for recovery and excluded from wire sync. Set/move support all flattened indices 0..31; invalid types and indices return an unsuccessful RPC response without mutation or factory deltas. A valid delta is followed by `ScFactoryModify` before the RPC response.

The previous explicit block of `guide_group_ppole_qkbar` has been removed. Quickbar edits and tower placement no longer synthesize guide completion. The normal client guide callback advances q#110. Login and GM unlock use one shared builder, including the legacy quickbar unlock.

## Verification

25 in-repo tests passed, including actual TCP login/guide/quickbar/completion, 32-slot protobuf payloads, unsuccessful invalid RPC, cross-bar move, old save padding and persistence. Full solution build: 0 warnings, 0 errors. E1m2 and StoryProgression smoke passed.

The user confirmed that the panel appears, the Relay Tower can be dragged into a slot, and tutorial progression works. This confirmation used the original client Lua and original ext.dll.

A preliminary Lua gate replacement did not resolve the issue and was fully rolled back. Temporary client diagnostics were also removed; the original loader SHA256 is `20AE7F3676927A8CDCA499E89EBC4CBE540822B7921709286BC2EC46A2482847`. Diagnostic sources and rollback copies remain outside the repository under `%APPDATA%/Alicia/client_patches/`.
