# Observation post barrier: switch property → authored visibility

## Fresh report, 1 December 2026

User is blocked at map01_lv006 near571.6945/54.23699/327.55618 while tracking
e2m5/q085, after destroying mud core20610. Fresh live21:26 agrees. Report
`episode-20261201-192509-253-b50bea5297eb492ea619c8f90cc04702.zip`, SHA256
`8B5AAD0EB71A0ABCAFC3DACD99069AEA92FCF8163AB9E236E60395DEB890D0F7`, retains
227inputs673..899 (truncated), serverCCC4DCD7,701assets. This is a new failure,
not the earlier missing-area q02. No live-save edits are needed or performed.

Selected immutable events, final source properties and barrier visibility are
retained in `switch-barrier-source/report-evidence.json`. Event709 is the actual
94/21279/is_onTrue. Event710 is108/20022/isDoneTrue; exact body is
`CgttYXAwMV9sdjAwNhC2nAEaEQoGaXNEb25lEgcIARABGgEB`.
The final state still streams all six barrier-group actors despite source flag
20022.isDoneTrue. Core20610 and mud20915 are genuinely dead. They are not the
condition for these barriers.

## Original owner and consumer

Nearest actor21599 is int_barrierwall_adv,2.4m from the recorded player, owned by
script20026. Original source is map01_lv006_lv_data_sub01.json, hashAA40B1C7;
exact retained22/26 graphs and hash are in `original-scripts.json` and evidence.

Script20022's actual switch21279 OnUIInteract sets self_bb.isDoneTrue, then starts
dlg_e2m5q3_2 and swaps the broken/repaired switch models. Source script20026 has
OnScriptActive→IfElseAction→GetLevelScriptPropertyBool(20022,isDone). Its true
branch is ONLY the terminal nonwaiting HideEntity chain for
21292/21593/21598/21599/21600/21601. False branch shows the barriers. A separate
leader-trigger branch plays cooldown radio; that branch must not be replayed.

In the capture,20026 was alreadyActive when flag20022 became true. There is no
exported property-change subscriber on20026; simply updating the producer flag
does not rerun its initial visibility consumer. Replaying all OnScriptActive
headers would run unrelated effects. The missing dependency reconciliation is
implemented separately and explicitly, not disguised as a new original event.

## Bounded source-derived projection

`BarrierVisibilityProjection` recognizes the entire allowed opening shape from
the cached original graph: one OnScriptActive root, terminal IfElseAction on an
external literal known-script bool property, followed by a finite hide-only true
branch. Every target must be an interactive owned by that same script, limited
to barrier templates or its trigger volumes, with at least one actual barrier.
Literal reason0, waitFalse and current_scene_id are required. Cycles, dynamic
getters, callbacks, foreign targets, other actions and unknown action paths reject.
The owner must already be Active and the typed source flag must actually beTrue.

Only this branch's current visibility is projected. No graph header is replayed,
no script is started/reset, and no bool is fabricated. Source/dependent runtime,
dialogs, cooldown, quest/kill/mud history, unrelated barriers and map/position
remain unchanged. Existing author-driven Show/Hide paths retain their meaning.

Hook after normal script-effect application covers the live108 update; ordinary
quest/area synchronization covers an already-completed saved switch during
movement or reconnect. Reconciliation is idempotent. It writes detached world
hidden-state before mutating runtime visibility or publishing22; failed I/O
leaves runtime/file contents unchanged, and a later valid retry works. Successful
22 removes streamed actors using the established HideEntity presentation path;
actors are not marked dead. Persistent hidden state survives reconnect/AOI.

This is deliberately not a general script dependency scheduler or proof that all
barrier conditions/maps are restored. Client collider disappearance still needs
the user to confirm after applying the build.

## Validation

Eleven cases cover the exact real108/49-first correlated ACK then22, all six
source targets, unrelated21419 retained, no quest/dialog/travel effects,
idempotence, saved-true real movement and world reload, unfinished switch and
Disabled owner, actual mud deaths without switch credit, save failure/retry,
and callback/foreign-target/side-effect/cycle/dynamic-getter rejection.

The local hash-pinned `switch-opening.scenario.json` uses all227 original inputs
with strict asset matching. Assertions require the two original hidden actors
plus exactly six reviewed targets, unchanged whole Missions and DeadEntities,
and outgoing22/49. The old ZIP/trace is unchanged; stuck barrier behavior is
intentionally not a baseline. Final516/516 tests, both required smokes and all3 pinned synthetic scenarios
pass; Server/Inspect builds0warnings/errors. Audit250/92 and index15599/16806/698
regenerated. Full real-scenario results are in VALIDATION.md. Server-only builds; Core/App/client/localization untouched.

User applies Hot Reload, then moves or reconnects at the blocked point. The
already saved switchTrue can reopen its authored passage without repeating the
dialogue or destroying the mud again. Assistant did not launch gameplay, press
Hot Reload, move the player or modify live saves.
