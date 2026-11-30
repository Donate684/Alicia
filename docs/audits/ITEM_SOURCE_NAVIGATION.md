# Item source navigation and owned-item encyclopedia

30 November 2026. User asks to make Source/database buttons work on Glowderma's
promotion card. Re-read current logs and saves: live player bitsets have neither
Wiki2 nor UnreadWiki3. No current291/292 request appears in latest.log; the exact
UI click was not captured. Do not claim a reproduced native click exception.

## Original contracts

`ItemObtainWays._RefreshObtainCell` only enables a gather-source button when its
`mapId` passes MapManager.HasMarkIcon. Its click closes ItemTips and calls
UIUtils.openMap(mapId), a SHOW_MAP notification, never a teleport. Glowderma uses
item_obtain_gather_001 whose original mapId is empty. Six mushroom/seed items share
this Western Wildlands source row. This is missing client navigation data, not an
unhandled server source RPC. Existing text/description/localization is unchanged.

ItemTips._ShowWiki emits SHOW_WIKI_ENTRY. WikiCtrl resolves the original item entry
and refuses status0. Native WikiSystem.QueryWikiEntryStatus22EDFE0 reads unlocked
set+18, unread set+20: absent=0, unlocked/unread=1, read=2 (IFix override branch also
exists). Enums Wiki2/UnreadWiki3 and original StrIdNumTable.wiki_id define the wire
namespace. Glowderma wiki_item_plant_mushroom_1=11, independent from item_id.
Native Message_UnlockWikiEntry22ED590 converts string ID through original table
then sends request291; Message_MarkWikiRead22ED340 builds292. Original proto_reference
defines291 single uint32/tag1,292 repeated uint32/tag1/packed=false. No dedicated
unlock/read response exists; original bitset166/167 notifications update the cache.

Sources and exact read-only native code captures are retained in
item-source-navigation-source/. Source file SHA256 manifest and bounded original
navigation inputs included. Captures1796054193428,1796054385593,1796054602839 show
the exact class/fields/method RVAs; getter20F4450 is distinct from get_id20F4410.

## Server change

TableAssetsLoader loads only original item-bound Wiki entries and wiki numeric IDs.
ItemWikiDiscovery derives eligible entries from real FoundItem1 discovery, populated
by existing owned-inventory/placed-beacon reconciliation. Normal login and inventory
updates unlock corresponding Wiki2 and set UnreadWiki3 only for newly opened entries.
Historical discovery and read state survive consumption/reconnect; recipe knowledge
alone is insufficient. No grant, quest completion, global encyclopedia unlock or
live-save edit. Inventory discovery and wiki additions save atomically in the same
bitsets.json transaction; rollback on persistence failure suppresses success updates.

Actual dispatch291 opens only a known item entry with real discovery;292 removes
UnreadWiki3 only for an unlocked entry, deduplicating and preserving unrelated bits.
Existing non-item entries already opened can be marked read. Enemy/tutorial unlock
producers and wiki pins293 remain outside this item restoration. Original unsigned
wire contracts live in Core, requiring GUI restart for deployment.

## Client change: explicit UI reconstruction

Sibling Patch Client adds separate ItemSources module, independent from localization.
It resolves exact Common.Beyond.dll/Beyond.Cfg.ItemObtainWayData instance zero-argument
string getters through metadata, checks ABI, and wraps only get_mapId. Original
result is called first. Only an empty destination for item_obtain_gather_001 gets
existing camp_lv001_61 (Hub Base west) as a regional map landmark. This is a
RECONSTRUCTED navigation link to Western Wildlands, NOT a recovered Alpha mapId,
not an exact spawn claim for every mushroom/seed sharing the source row. Existing
nonempty/other rows retain original results; nulls/metadata errors/managed exceptions
retain original behavior. No table memory writes, gameplay invocations or new map
marks. Original HasMarkIcon/cinematic/dungeon restrictions remain in charge.

IL2CPP string allocation and id getter invocation occur on the already attached
calling thread, never the background initialization thread. No Unity object creation,
Lua injection, hardcoded runtime addresses or language/dictionary changes. Collector
remains read-only and separate from this requested client functionality.

## Verification/deployment status

Three new production-dispatch/persistence tests cover original Glowderma ID, existing
depot ownership, delayed opening from historical discovery, read/retry/reconnect,
unknown/undiscovered rejection, original unpacked repeated292 and I/O rollback with
no success publication. Rust selector regression covers exact empty row, unknown
row and preservation of authored destination; all5 Rust tests and release build pass.
Full .NET/smoke/scenario results are recorded in current VALIDATION/handoff.

Prepared normal release and diagnostic-enabled release (same original108578251C20...
rollback slot) are built, not installed while the game is open. Existing installed
794EDC... diagnostic loader and original backups preserved. Standing enemy snapshot
request restored after metadata collection. Actual map navigation/database rendering
requires user close Alicia + game, deployment/restart and user check. No claim of
live client success before that check.

Deployment completed after user closure: solution Debug build zero warnings/errors;
GUI Core readback022AC7970C8C95B76064D96F3E7B3CF6CD5A876920048629D52F311C4664179F.
Installed diagnostic DLL readbackA751B69432AA69E6D9104FD5F6366C4A8D5C593204C86074C7B4A85940435143,
original rollback unchanged; previous diagnostic DLL/manifest retained separately in
%APPDATA%/Alicia/native_diagnostics/before-item-source-20261130-181104.
Dictionary/config hashes unchanged. Neither game nor GUI launched by assistant.
Actual user Source/wiki click confirmation remains pending. This deployment note
supersedes the prepared/not-installed status above.

User follow-up: Source remains unclickable after deployment; user explicitly defers
further Source work and requests leveling repair instead. Do not claim this link
working. Fresh session does contain292 ->167 successful encyclopedia read flow.
No further Source/client changes made during CHARACTER_AUTOFILL follow-up.
