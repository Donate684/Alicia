using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class ItemWikiDiscovery
{
    public static bool CanUnlock(uint wikiId, BitsetManager bits, TableAssetsLoader tables) =>
        tables.ItemWikiEntries.TryGetValue(wikiId, out string? itemId) &&
        tables.ItemNumericIds.TryGetValue(itemId, out uint itemNumericId) &&
        bits.Contains((int)BitsetType.FoundItem, itemNumericId);

    public static List<uint> Reconcile(BitsetManager bits, TableAssetsLoader tables)
    {
        var added = tables.ItemWikiEntries.Keys.Where(id => !bits.Contains((int)BitsetType.Wiki, id) && CanUnlock(id, bits, tables)).Order().ToList();
        bits.Set((int)BitsetType.Wiki, added);
        bits.Set((int)BitsetType.UnreadWiki, added);
        return added;
    }
}
