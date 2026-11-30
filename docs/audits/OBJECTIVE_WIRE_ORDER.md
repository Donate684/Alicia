# Mission HUD objective order — 2026-11-30

Report `episode-20261130-102047-953-f3a1904e1828492898f08612656f9420.zip`, SHA256
`5A9F1CB497C1B12FBB0235282FB42DDBA39709B0F17652ACF5A6834884F5989F`.
State12:20:47 +02:00/session58072/e1m9 d0d86g has quartz d7e0b683 completed/value52,
ore d91fc306 incomplete/value1. Final inventory has50 quartz in Bag plus7 in Depot,
one raw ore. The user's screenshot nevertheless shows Krystallite1/10. The initial
reply correctly read the server conditions but missed this client presentation bug.

Original quest definitions/EN descriptions pair obj0 with Originium Ore/d91fc306
and obj1 with Krystallite/d7e0b683. Internal QuestProgressState.Objectives is a
SortedDictionary by condition ID, producing the opposite order. All wire producers
previously enumerated its Values directly.

Original extracted UI/Panels/MissionHud/missionhudctrl.lua lines427-450 first checks
equal list counts, then uses the same csIdx for trackQuestInfo.objectiveList and
trackQuestData.questObjectives. It reads the description from the former and
completion/visibility from the latter; ordering is therefore part of the client
contract even though each wire entry also includes a conditionId. Screenshot's
swapped visible row is consistent with this positional mismatch. Source Lua SHA256:
F4CE42A85DAE4BD5BC698BC799C42B435C46FA115A167C6F5A93DAA12BB5E263.

Shared BuildClientObjectives now projects existing root states in the unchanged
authored Objectives list order. It is used by full110,116 updates, mission admission,
next/hidden quest notifications and area-stage admission. Missing known roots get
empty presentation entries; unknown legacy child entries remain on the server and
are not appended as extra HUD rows. Internal keyed state, save ordering, objective
values and quest progression remain unchanged. GM's pending-objective selector also
uses authored order; no GM operation was run. Unknown catalog fallback remains the
legacy keyed projection; production full-sync callers already pass the catalog.

Two ObjectiveWireOrderTests cover the actual asymmetric quartz50/ore1 case, native
protobuf-default consumer pairing, delta/login/reload, original preceding guide's
successor notification, no projection-time save changes, and real completion only
after ore reaches10. A catalog-wide check covers visible nonoptional multi-root
quests instead of an e1m9 condition-ID special case.

Test construction exposed an existing separate Core diagnostic quirk: its
QuestObjective constructor initializes IsComplete=true, whereas native protobuf's
omitted bool default isfalse. The wire consumer test therefore uses a minimal model
with the schema's actual defaults (update list tag4, root bool tag3). Initial
self-deserialization and a mistaken test list tag were corrected; Core bytes/types
were not changed for this server-only ordering fix. This is not a claim that the
Core constructor quirk was repaired.

Final validation is recorded in VALIDATION.md/CONTINUE_STORY.md. User Hot Reload/
reconnect is required; actual corrected HUD still needs client confirmation.
Expected after refresh: Krystallite complete/hidden, Originium Ore1/10 visible.
No source dictionary/localization edits, item grants, save edits or quest skips.
