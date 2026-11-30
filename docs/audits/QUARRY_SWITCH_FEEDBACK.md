# Quarry mechanism follow-up: property feedback loop — 30 November 2026

The user confirms the switch/platform models now appear after the spatial-owner
fix, but both mechanisms click/toggle continuously after interaction. Appearance
is confirmed; stable interaction/animation was not established by the prior tests.

Fresh report episode-20261130-150219-385-6c133b483ae040dda4a5227f1e5e5fb4.zip is
truncated, retains events257..495, including164 command94 updates and no104.
For example retained292 sends580.is_on=true; old server produces6 frames:28ACK,
four28mechanism-property changes and49stage. Subsequent packets alternate580/588
true/false. This window proves a repeating exchange, not the original first click.
Report SHA, representative exact packets and source/native proof are retained in
quarry-switch-feedback-source/. Old captured client inputs are consequences of
the old server's replies; replaying them as an independent click stream would
not establish that a new closed client/server exchange converges.

## Root defects

Script11 has two different namespaces with the same short header OnPropertyChanged:
ScriptEvent uses _propertyKey="stage"; EntityEvent uses _propertyPath="is_on",
with a literal actor or the original blackboard switches list. Server matched only
the short name, ignored _propertyKey and treated an unresolved list as wildcard.
An entity is_on event therefore ran the script stage handler at the old stage and
wrote the switches/floors back, then changed stage. The original client reacted
to those server corrections and generated another batch of property updates.
The same false broadcast could reach unrelated puzzle subscribers as well.

Header _value was also coerced to bool for every type; stage is an integer. Repeated
property values and repeated public-script assignments still published new effects.
Together these defects amplified an ordinary property transition into a feedback
cycle. A time delay, per-switch exception, input lock or forced floor would hide
the source mismatch rather than implement the original event contract.

Native _Handle_SyncInteractiveProperty22A7170 skips ClientOperate=true packets,
while false applies the values locally. The existing true94→28 correlated ACK is
preserved; authoritative generated corrections remain false. No flag reversal or
new protocol field was needed. Native code/metadata are source interpretation,
not a full native animation trace.

## Shared correction

- Match script versus entity owner, exact property key and actual literal actor/
  resolved blackboard entity list. Unknown list forms fail diagnostically; empty
  and missing lists do not subscribe to every actor. Preserve integer/bool/string/
  float scalar type for header _value. General nested paths/old-value getters and
  full property callback scheduling remain partial; do not label those restored.
- Repeated typed values do not emit a new public-script property effect.94 still
  gets its original UpSeq28/ClientOperate=true, but unchanged fields are excluded
  from event dispatch. Actual changes persist. Queued foreign-scene94 is ACK-only
  and cannot change the current scene's same numeric actor.
- Publish only changed generated interactive values; persist changed script
  properties independently of activation. Original client executes its stage
  callback and platform motion; server does not invent a movement timer or floor.

QuarrySwitchFeedbackTests use exact retained292 body, actual handlers and original
stage callback graph to model the client's response. One actual change produces
one49stage, source stage callback responses and repeated same-value packets are
ACK-only; the opposite operation converges too. Check unrelated active owner12,
no backwards correction, saved stage, no quest/teleport mutation, wrong entity/key,
typed stage and unknown-list rejection. Spatial test now permits omission of no-op
initial floor values while still requiring owner37 before any changed28 value.

User must Hot Reload/reconnect, then test one switch press and wait for motion.
Actual stable original-client switch response/platform animation remains pending.
No live save edit/reset or quest completion; Core unchanged.

Final validation:330/330 full tests, both required external smokes and three pinned
scenarios pass; Server/Inspect builds zero warnings/errors. The initial full run
had329/330 with one5s TCP travel timeout; isolated travel and the repeated full run
without parallel builds pass. Audit/index regenerated; diff clean. Standing enemy
native target restored. Original-client stable interaction/animation check pending.
