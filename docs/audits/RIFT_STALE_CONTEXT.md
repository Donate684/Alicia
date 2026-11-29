# Stale Rift context after overworld/save rollback

29 November 2026. Fresh report215312/sessiond0d67c6fd5b442bab78889a0b1831937,
SHA256 EB548D32317CB5DA63F5EA3E4260D7D54FB58CDE616CA860631DD3824560D1D6.
151 captured inputs. Actual world map01_lv001, persisted active run map01_dg010
from the previous defeated attempt. Eight371 inputs were rejected as an already
active run, producing generic Invalid parameter entered. This was NOT the
ambiguous combat-variant guard. Exact GUI rollback action is outside capture;
the mismatching state is directly observed.

Audit found two persistence omissions: SaveBackupManager copied dungeons.json
as an extra JSON file, but omitted it from the known-file deletion list when
restoring an older snapshot where the file did not exist. Overwriting a snapshot
also retained a previously stored known optional file when absent in live data.
SaveAllPlayerState and server-side save reload did not flush/load Dungeons.

Core now registers dungeons.json for absence-aware restore, removes absent known
files from overwritten slots, and has an async-local isolated root for functional
backup tests. Normal extra-JSON copy behavior is retained. Server flush/reload
includes Dungeons; free-roam reset clears run state like prologue reset. No
assistant backup/restore, player-save edit or replay into live data was performed.

A validated new entry from an overworld scene can replace stale off-scene context
after validating dungeon/unlocks/combat identity/team. Invalid entry leaves old
state unchanged. Existing loaded/pending/other-dungeon instances remain protected;
pending same-run retry remains301 only. New return point is the current actual
overworld position, not old stored coordinates. No old failed-run revival, pass,
reward or quest credit is applied. Replacing context is a consequence of the
player's new entry request, not a guessed login-time repair.

233 tests pass. Three new cases cover stale overworld invalid/valid/nested entry
and no recovery credit, old snapshot deletion/new snapshot round-trip, absence
on slot overwrite. Backup tests operate wholly under isolated temporary roots.
17 dungeon-filtered cases pass; Core/App/Server/Inspect clean; both external
smokes/3 pinned synthetic scenarios pass. Audit/index regenerated.

Real151input replay has0 handler errors. Event100 now301+24; events103/122/123/
124/125/127/131 each301 only. Final dg010/pendingload, new return point
381.5122/107.12866/298.03558, no pass. Local hash-pinned
rift-source/rift-stale-entry.scenario.json specifies desired entry behavior.
No target88 in this old rejected-entry capture; do not claim rendered arrival.
User closed GUI to replace Core; reopening/reconnect/live button check pending.
Prior defeat/variant fix still awaits corrected live composition/failure panel;
victory/timers/rewards and8 unknown shared combat compositions remain unfinished.
