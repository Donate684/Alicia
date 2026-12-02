# Chasm wave phase and missing native return entity — 2 December 2026

This supersedes the inference that correcting Used alone restores the entire
approach. User rolled back and saw no waves, then confirmed they start around
40m and that a hit sends the squad to world origin. Existing Used correction is
still valid; the additional defects are different.

## Fresh evidence

68730492/11:45:53 UTC:243inputs385..627, q9727f4 (destroy30245), core30164
alive/on; script30002 Enabled, UsedFalse, all progress flagsFalse. At11:46:28,
actual315 completesq2a33; quest-linked startup activates30002 forq6c5683.
That is a late quest-demand gate, not an AOI40m constant. Generic entity AOI is
80m enter/120m leave. User confirms native waves work after that activation.

68730492/11:47:18 UTC:233inputs641..873, source event779/CsSceneTeleport103
UpSeq567 has same map/reason1/empty Position (zero). Server accepted0/0/0 and
later client movement records the fall. No fabricated server teleport caused
the initial request; it comes from the original native hit-return action.

Source30002 header149/SafeZoneScanHit damage/stun →black screen29/wait30 →
TeleportToPosition16 reads getter15: GetTargetPropertyVector3(target BBsaveGroupId,
propertyposition). BBsaveGroupId is authored EntityPtr30201. The int_save_group
actor is placed576.23/46.62/378.75, outside AOI; it is absent from Visible.
Its actual typed position property (RealType11, float list) is421.87/62.08/520.98.
Use that property, never the actor transform or a guessed checkpoint.

## General dependency and return repair

ScriptReturnPointResolver scans original active-owner local TeleportToPosition
references to literal GetTargetPropertyVector3(position), resolving literal entity
or typed runtime EntityPtr. It admits only same-owner, default-visible original
int_save_group actors; unknown/dynamic/foreign/missing references are not guessed.
Duplicate relevant action IDs or getter ambiguity block, while unrelated original
30001 duplicate action IDs do not invalidate its unique return node29/getter28.

These save groups, plus same-owner source GetTargetPropertyBool(is_on) WaveCore
actors of unused controllers, are transient native script dependencies. AOI and
scene initialization keep eligible dependencies regardless of distance. Before
37 activation, original dependency21 is sent. No permanent Revealed/Hide journal
changes, enemy/NPC radius changes or disabled-owner starts are introduced.
Original death/explicit Hide/variant/retired gates remain authoritative.

A same-map reason1 zero request with active original return references resolves
only a unique eligible unused-owner group with finite nonzero source Vector3.
Ambiguous/hidden/dead/invalid candidates ACK the unchanged current transform;
ordinary nonzero teleports and cross-map behavior remain unchanged. A consumed
UsedTrue controller is excluded from selecting a return point, although retaining
its harmless service actor does not authorize restarting it.

## Earlier wave phase (explicit reconstruction)

Original e2m7 entry first radio is b21388; later talk1/2/gaotai OnStart chains
already stop_wave_event → real dialog → start_wave_event. The controller must
exist before those commands, not only when the final quest requires DialogFinished.
ChasmWavePhaseService provides a reviewed missing startup admission during main
approach b21388 through6c5683, preserving every actual objective. This phase link
is reconstructed from source client actions; the original server start graph was
not recovered. Do not describe it as a universal rule for all encounter owners.

Guards include accepted/current source-verified mission entry/catalog proof,
exact source graph SHA303F8478, actor/template/owner/no spatial shapes, Enabled,
alive/on/eligible core and allUsed/timeline/dialog flagsFalse. Materialize core21
before startup; use the real bool provider, retain native MusicBeat/SafeZone
wave/damage/return execution. No periodic server damage or quest completion.

## Verification and limits

16 focused Chasm tests pass. Seven new cases cover startup beyond AOI with source
core/group21 before37, unchanged missions, distance retention, source property
return421.87/62.08/520.98, hidden/dead/ambiguous/invalid rejection and ordinary
nonzero teleport. Existing9 Used/startup/save-failure tests remain green.

Real233-input replay has strict compatible assets and0handler errors. Decoded
actual response at event779 is46→421.87/62.08/520.98, not origin; proof is retained
in chasm-wave-source/return-replay-proof.json. Later recorded client movement still
contains the old fall, so replay final position cannot certify corrected-client
physics. Original ZIP/hash unchanged; no baseline was silently regenerated.
The separate243-input early-approach scenario asserts Active30002, group30201
streamed, unchanged Missions/deaths/position and21/37 against the original report.

No live saves, game controls, Hot Reload, Core/App/native patch or localization
were modified. After user Hot Reload, test from an earlier valid position/save if
still falling. Earlier wave timing and native return need client confirmation.

Final574/574 tests PASS (2m21s), both required smokes/3synthetic scenarios and
strict243-input early approach scenario PASS; return replay wire proof verified.
