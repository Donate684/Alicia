# PRTS archive: Collection, Intel and Media

30 November 2026. User requests restoration of the three archive panels while
continuing gameplay. Original PRTSMain buttons already open PRTSRecord,
PRTSDocument and PRTSMultimedia. Their lists query player.prts unlocked entries
and first-level groups; reading calls MarkRead. Current saved8/9/10/11bitsets
are absent despite collected interactives in world state. No user grants or
blanket archive unlock were requested.

## Source and protocol

PrtsAllItem contains61 entries:51 text records,8 documents,2 multimedia records.
PrtsFirstLv defines37 groups. Original StrIdNumTable namespaces are
prts_collect_id (entry bits8/9),prts_first_lv_id (group bits10), and
prts_terminal_content_id (read tabs11). They are not item/wiki IDs.
PrtsReading defines15 unique terminal tab IDs and only three nonempty archive
links on test terminal term_test_1; its organization_3 target is absent from the
61-entry archive and therefore stays rejected. Reading a known tab records it,
but never opens other unrelated archive entries or invented content.

Original Lua renders richContent for records/documents and radioTable for Media.
MarkRead sends442/prts_id string/tag1; PRTSTerminalRead sends443/terminal_content_id
string/tag1. No dedicated SCrpc reply exists in original schema; bitset166add /
167remove synchronizes native caches. Native PRTSSystem fields18/20/28/30 contain
entry/group/unread/terminal string sets; UnlockPRTS22E6E20/FirstLv22E6D60 add to
the corresponding set and dispatch UI notifications. UnlockPrts.Execute242F820
resolves _prtsId and calls UnlockPRTS, returning true immediately. Original IFix
branches exist; source/native interpretation is not a live rendered-UI claim.
Metadata/code/source hashes are retained under prts-source/.

## Implemented paths

TableAssetsLoader loads entry/group/terminal numeric maps and the original
terminal-to-entry links. ReconcilePrts derives entry8/unread9 only from real
collected int_trigger_narrative_uber source actors and explicit UnlockPrts effects
or terminal links. Cross-map recovery reads preserved world actor properties and
original actor prts_id; actor visibility, map presence and mission position alone
never open an entry.41 authored actor bindings were found, including both Media
radios (ValleyPass50003,Quarry30011). Seen-entry state remains historical after
consumption/scene travel. Unread9 is added only on a genuinely new8bit. Parent10
is repaired for any known open entry, preserving read state. Login reconciles
before165; actual completed collection synchronizes live166 after normal56ACK.

442 validates a known unlocked unread entry, clears9, persists before167; repeated
or unknown/locked reads are no-ops.443 validates an original unique tab, saves11
before166, and processes only its explicit archive link. Existing11 is sufficient
to retry/recover linked unlocks if a subsequent archive save failed. Every bitset
mutation is rolled back on failed persistence and success publication is withheld.
Existing other bitsets stay untouched. Core adds the exact two string contracts.

The interpreter supports literal UnlockPrts._prtsId, merges its output through
LevelScriptManager and applies it through ordinary GameServer script effects;
unknown IDs are rejected by the catalog and dynamic parameter forms block. This
does not replay historical arbitrary mission graphs. Current exported scene
graphs have no literal UnlockPrts nodes, so unavailable original unlock producers
for the20entries without actor bindings remain a boundary. Support for the panels
and known event paths is not a claim that all61entries should already be unlocked.
Source-authored text/images/radios remain client-owned; no manufactured content.

## Verification and operating boundary

Seven new tests cover actual interactive84 collection/read442 for one record and
both Media actors, parent10/unread9 persistence and no new red dot after read;
cross-map historical recovery excluding uncollected actors;443 original unique ID,
linked Intel entry and unrelated-entry rejection; literal script unlock through
merged execution/application; all61 entry/group mappings; unknown/locked/repeated
reads and failed-save rollback for entry/read/tab with no success notification.
Full suite/smokes/scenarios are recorded in CONTINUE_STORY/VALIDATION. A synthetic
audit with absent tables caught a missing-file guard; the loader now keeps that
supported partial-assets workflow. Test data never touches live saves.

Core442/443 additions require user closure of Alicia, solution rebuild/restart;
the game may stay open. Do not Hot Reload an old GUI Core. Actual user collection,
three-panel rendering/text/radio playback remains unconfirmed before deployment.
No client DLL changes. Standing read-only enemy diagnostics restored after metadata
capture. Save/profile/localization/loader backups preserved.

Final verification before GUI deployment:380/380 full tests passed, both external
smokes and three pinned scenarios passed. Initial full run379/380 exposed missing
optional StrIdNumTable guard, corrected. Final build reported6temporary MSBuild
copy-retry warnings while initial testhost still held output; compilation succeeded,
all tests passed. Server/Inspect have no compiler warnings/errors; audit/index
regenerated15578nodes/16806links/698findings, diffcheck clean. New Core not deployed
to running GUI yet; user closure/rebuild/restart is the required next step.

Deployment completed after user closed Alicia: absence checked, solution Debug
rebuild succeeded with zero warnings/errors. App/server/built Core SHA match
8A6F2545EF9210F848544AB6CF1B23EE333AE037863E2FC723B34A189EFA6FC9.
No client DLL replacement (installed diagnostic A751B694... unchanged), no game
launch or live-save modification. User normal GUI launch/reconnect + actual
three-panel rendering/read/radio check remain pending. This supersedes the
pre-deployment status above.
