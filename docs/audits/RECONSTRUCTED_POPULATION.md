# User-authorized population reconstruction — 2026-11-29,18:26 Kyiv

Authorization: user explicitly selected “Разрешаю общую реконструкцию по миссии”,
then requested the same reconstruction everywhere/all maps instead of per-case
fixes. This supersedes earlier prohibitions against inferring world presence from
dialog hideActors **for this bounded general policy**, not arbitrary permanent
spawns. The exact original-server lifetime rule remains unknown; do not relabel
this as recovered original behavior.

## One policy for all loaded scenes and supported entity kinds

ReconstructedPopulation loads original dialog derivedData. A dialog with private
actors and hideActors identifies public scene entities temporarily hidden for the
dialog replacement. Mission objective dialog dependencies (including nested
conditions and completion dialogs) link these templates to missions.

For every active mission on its declared scene, resolve original template ID and
object type against loaded NPC/enemy/interactive placements. A unique unowned
placement becomes a reconstructed eligibility demand while that mission is active.
The same resolver is applied to all loaded maps, with no list of map/NPC IDs and
no guessed positions. It does not turn on every hidden entity.

Original owners have priority: placements with belongLevelScriptId are excluded;
templates already covered by ordinary public-dialog actor demand are excluded.
Explicit Hide and actual death override reconstructed demand. An ambiguous or
missing placement produces no arbitrary spawn; bounded128 reconstructionIssues
records the unresolved relation. Known source-independent lifetime mechanisms
remain outside this policy rather than being silently declared restored.

SceneInterestManager stores derived demands separately from RevealedEntities and
explicit hide. Mission completion removes only reconstructed eligibility, never
an original Show permission. InitializeScene/AOI use the common predicate.
Refresh handles stationary-player mission transitions; before quest notifications
it prepares actors so original client actions can find them. Load/reconnect and
isolated replay recompute from current mission state. No new permanent save grant,
quest completion, rewards or coordinates. Original private actors stay client-owned.

Debug/Copy Bug Report includes reconstructedEntityDemands with provenance
mission/dialog/template and reconstructionIssues. Visibility reason explicitly
labels reconstructed-active-mission-demand. Packet preparation and rendered actor
remain distinct evidence. NPC audit JSON/Markdown now lists reconstruction
candidates separately from original script paths; candidates assume a mission
could be active, not that all are active simultaneously.

## Findings and regression

Current exports yield16 NPC candidates across map01_lv001,lv002,lv003,lv005,
covering several main and side missions. The resolver runs on all loaded scenes;
no candidate elsewhere means no usable replacement relation, not guaranteed
completeness of those maps. Synthetic tests also exercise enemy and interactive
types through the same code.

An intermediate broad version showed Soth10035 early, breaking the existing
DialogLifecycleTests actor-order assertion. Original-owner/public-demand exclusions
corrected that conflict; the existing test passes without weakening it. This is
why reconstruction is a fallback, not a replacement for known gates.

5 ReconstructedPopulationTests cover current Katia, no persistent Show, hide/death
precedence, all3 entity kinds, mission-end withdrawal versus independent Show,
all-scene candidates and ambiguous/owned placement rejection with diagnostics.
Original desired lifecycle protocol tests remain unchanged.

User failure report episode-20261129-161433-639-0d9ba79d66f04c25b54af3c3b7f634db.zip,
SHA256234849DE2703E27EE49082CA41A589B1369659983F66114D7086F9F867602E43,
118inputs. New replay intentionally differs at event7:21 gains Katia20008 at
authored206.77/30.377638/121.04001. Final Visible/20008 exists, current e1m6_dd7bea
and its incomplete4ce1fd3f supply objective are preserved,0handler errors. Local
diagnostics/population.scenario.json pins the untouched ZIP/hash and these intended
postconditions; exact old output is deliberately not required. It passes.

Latest user pre-update export at18:23:33:
episode-20261129-162333-823-0d9ba79d66f04c25b54af3c3b7f634db.zip,
SHA256A6B753F2F68A07CE490CEB6CFD1FB63650579B192F6685C132419D9697AB7EA5.
Server/Inspect only changed in this follow-up; Core/App/client collector retained.
User Hot Reload/reconnect and actual client appearance are still pending. No live
save edit or assistant gameplay/Hot Reload. All prior dirty work preserved.

Remaining limits: exact original timing, ambiguous duplicates, source-unlinked
population and dynamic temporary objects, visibility callbacks/general scheduler,
generic interactive removal ambiguity. No policy can safely reconstruct a relation
absent from all supplied data; new dependency sources should extend this shared
resolver with explicit provenance rather than add per-actor special cases.
