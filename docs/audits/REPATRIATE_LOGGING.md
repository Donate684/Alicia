# Periodic114 console warning deduplication

1 December2026. User explicitly requests fixing114spam. Schema defines114 as
CsSceneSetRepatriatePoint with Position(message/tag1) and PointType(int32/tag2).
The dispatcher has no repatriation handler; its old Enum.ToString lookup could
mislabel this incoming command as ScMissionFailed because IN/OUT IDs overlap.

This change is logging only. First114per SceneInterestManager session emits one
correctly named warning with rawfields/hex, notes suppression of repeats and states
that repatriation remains unimplemented. Later114warnings in that session are
suppressed. A ConditionalWeakTable holds atomic first-warning state without keeping
disconnected sessions alive. New session/server reload can warn once again.

Packet sniffing/recording occurs outside and before DispatchCommandCoreAsync; it
is unchanged. Normal packet rows may still appear when packet logging is enabled.
No114parser/response/save/teleport/revival/return-point semantics are invented.
Other unhandled commands keep every warning. Incoming fallback names now use
CmdIdHelper.ResolveName(IN) instead of the ambiguous enum representation.

Two regressions verify20reports→one warning, correct incoming name, no outgoing
frames or worldstate mutation, a new session warning and repeated unknown-command
warnings. Targeted2/2pass. Full/smoke/scenario outcomes in current VALIDATION.
Server-only update; Core/client/native/saves unchanged. UserHotReload to apply.
Actual114return-point support remains a separate task requiring its native type/
lifetime/consumer contract; this log fix must not be recorded as gameplay support.

Final415/415fulltests pass,0warnings/errors; bothsmokes/3scenarios, builds/audit/
index15578/16806/698 anddiffcheck pass.
