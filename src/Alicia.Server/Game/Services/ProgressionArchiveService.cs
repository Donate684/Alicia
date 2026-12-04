using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Manages PRTS archive entries, item discovery/wiki bitsets, formula red-dots,
/// blueprint formula unlocks, generic bitset updates, and system unlock snapshots.
/// </summary>
public sealed class ProgressionArchiveService(IServerTransport transport)
{
    // FacQuickBarCtrl still queries legacy GEnums.SystemType.FacQuickBar (121).
    // The value was read from the running TAlpha Common.Beyond.dll enum metadata.
    private const int LegacyFactoryQuickbarUnlock = 121;

    private readonly IServerTransport _transport = transport;

    public static ScSyncAllUnlock BuildClientUnlocks(InventoryManager inventory, TableAssetsLoader tables)
    {
        var logistics = tables.FactoryTechNodes.Values.Where(node => inventory.UnlockedTechnologies.Contains(node.TechId))
            .Select(FactoryTechnology.LogisticsUnlock).ToHashSet();
        return new()
        {
            UnlockSystems = [.. Enum.GetValues<UnlockSystemType>()
                .Where(system => !FactoryTechnology.IsLogisticsSystem(system) || logistics.Contains(system))
                .Select(system => (int)system), LegacyFactoryQuickbarUnlock]
        };
    }

    // ── PRTS Archive ─────────────────────────────────────────────────────────

    public Dictionary<int, List<uint>> ReconcilePrts(SceneInterestManager interest, IEnumerable<string>? unlocked = null)
    {
        var tables = _transport.Tables;
        var levelData = _transport.LevelData;
        var before = interest.Bitsets.ExportSave();
        var additions = new Dictionary<int, List<uint>>();

        void Add(BitsetType type, uint id)
        {
            if (interest.Bitsets.Contains((int)type, id)) return;
            interest.Bitsets.Set((int)type, [id]);
            if (!additions.TryGetValue((int)type, out var values)) additions[(int)type] = values = [];
            values.Add(id);
        }

        var entries = (unlocked ?? []).ToHashSet(StringComparer.Ordinal);
        foreach (var (terminal, entry) in tables.PrtsTerminalEntries)
            if (entry.Length > 0 && tables.PrtsTerminalIds.TryGetValue(terminal, out uint terminalBit) &&
                interest.Bitsets.Contains((int)BitsetType.PrtsTerminalContent, terminalBit))
                entries.Add(entry);

        var world = interest.ExportWorldSave();
        // Recovery uses actual collected source actors, never map presence or mission position.
        foreach (var (scene, actors) in world.InteractivePropertiesByScene)
        {
            var data = levelData.GetScene(scene);
            if (data == null) continue;
            foreach (var (id, properties) in actors)
                if (properties.GetValueOrDefault("is_collected")?.ValueBoolList.FirstOrDefault() == true &&
                    data.InteractivesById.TryGetValue(id, out var actor) && actor.EntityDataIdKey == "int_trigger_narrative_uber")
                {
                    string? prts = actor.Properties.FirstOrDefault(p => p.Key == "prts_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
                    if (!string.IsNullOrEmpty(prts)) entries.Add(prts);
                }
        }

        foreach (string entry in entries)
            if (tables.PrtsEntryIds.TryGetValue(entry, out uint id) && tables.PrtsEntries.ContainsKey(entry) &&
                !interest.Bitsets.Contains((int)BitsetType.Prts, id))
            {
                Add(BitsetType.Prts, id);
                Add(BitsetType.UnreadPrts, id);
            }

        foreach (var (entry, id) in tables.PrtsEntryIds)
            if (interest.Bitsets.Contains((int)BitsetType.Prts, id) && tables.PrtsEntries.TryGetValue(entry, out var info) &&
                tables.PrtsFirstLevelIds.TryGetValue(info.FirstLvId, out uint parent))
                Add(BitsetType.PrtsFirstLv, parent);

        if (additions.Count > 0 && !PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return [];
        }
        return additions;
    }

    public async Task SyncPrtsAsync(SessionContext ctx, IEnumerable<string>? unlocked = null)
    {
        foreach (var (type, values) in ReconcilePrts(ctx.Interest, unlocked).OrderBy(p => p.Key))
            await ctx.NotifyAsync(CmdId.ScBitsetAdd, new ScBitsetAdd { Type = type, Value = values });
    }

    public async Task HandlePrtsMarkReadAsync(SessionContext ctx, byte[] body)
    {
        string id = Serializer.Deserialize<CsPrtsMarkRead>(new MemoryStream(body)).PrtsId;
        var tables = _transport.Tables;
        var interest = ctx.Interest;
        if (!tables.PrtsEntries.ContainsKey(id) || !tables.PrtsEntryIds.TryGetValue(id, out uint bit) ||
            !interest.Bitsets.Contains((int)BitsetType.Prts, bit) || !interest.Bitsets.Contains((int)BitsetType.UnreadPrts, bit))
            return;

        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Unset((int)BitsetType.UnreadPrts, [bit]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return;
        }
        await ctx.NotifyAsync(CmdId.ScBitsetRemove, new ScBitsetRemove { Type = (int)BitsetType.UnreadPrts, Value = [bit] });
    }

    public async Task<string?> HandlePrtsTerminalReadAsync(SessionContext ctx, byte[] body)
    {
        string id = Serializer.Deserialize<CsPrtsMarkTerminalRead>(new MemoryStream(body)).TerminalContentId;
        var tables = _transport.Tables;
        var interest = ctx.Interest;
        if (!tables.PrtsTerminalEntries.TryGetValue(id, out string? entry) || !tables.PrtsTerminalIds.TryGetValue(id, out uint bit))
            return null;

        if (interest.Bitsets.Contains((int)BitsetType.PrtsTerminalContent, bit))
        {
            await SyncPrtsAsync(ctx);
            return id;
        }

        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Set((int)BitsetType.PrtsTerminalContent, [bit]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return null;
        }

        await ctx.NotifyAsync(CmdId.ScBitsetAdd, new ScBitsetAdd { Type = (int)BitsetType.PrtsTerminalContent, Value = [bit] });
        // Some original terminal tabs explicitly unlock an archive entry; others are reading-only.
        if (entry.Length > 0) await SyncPrtsAsync(ctx, [entry]);
        return id;
    }

    // ── Item Discovery & Wiki ────────────────────────────────────────────────

    public (List<uint> Items, List<uint> Wiki) ReconcileOwnedItemDiscovery(SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        var before = interest.Bitsets.ExportSave();
        var added = OwnedItemDiscovery.Reconcile(interest.Inventory, interest.Bitsets, tables);
        var wiki = ItemWikiDiscovery.Reconcile(interest.Bitsets, tables);
        if ((added.Count > 0 || wiki.Count > 0) && !PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return ([], []);
        }
        return (added, wiki);
    }

    public async Task SyncOwnedItemDiscoveryAsync(SessionContext ctx)
    {
        var (ids, wiki) = ReconcileOwnedItemDiscovery(ctx.Interest);
        if (ids.Count > 0)
            await ctx.NotifyAsync(CmdId.ScBitsetAdd, new ScBitsetAdd { Type = (int)BitsetType.FoundItem, Value = ids });
        await SendWikiUnlocksAsync(ctx, wiki);
    }

    public async Task HandleUnlockItemWikiAsync(SessionContext ctx, byte[] body)
    {
        var req = Serializer.Deserialize<CsUnlockWiki>(new MemoryStream(body));
        var interest = ctx.Interest;
        if (!ItemWikiDiscovery.CanUnlock(req.WikiId, interest.Bitsets, _transport.Tables) ||
            interest.Bitsets.Contains((int)BitsetType.Wiki, req.WikiId))
            return;

        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Set((int)BitsetType.Wiki, [req.WikiId]);
        interest.Bitsets.Set((int)BitsetType.UnreadWiki, [req.WikiId]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return;
        }
        await SendWikiUnlocksAsync(ctx, [req.WikiId]);
    }

    public static async Task HandleMarkWikiReadAsync(SessionContext ctx, byte[] body)
    {
        var req = Serializer.Deserialize<CsMarkWikiRead>(new MemoryStream(body));
        var interest = ctx.Interest;
        var ids = req.WikiIds.Distinct().Where(id => interest.Bitsets.Contains((int)BitsetType.Wiki, id) &&
            interest.Bitsets.Contains((int)BitsetType.UnreadWiki, id)).ToList();
        if (ids.Count == 0) return;

        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Unset((int)BitsetType.UnreadWiki, ids);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return;
        }
        await ctx.NotifyAsync(CmdId.ScBitsetRemove, new ScBitsetRemove { Type = (int)BitsetType.UnreadWiki, Value = ids });
    }

    private static async Task SendWikiUnlocksAsync(SessionContext ctx, List<uint> ids)
    {
        if (ids.Count == 0) return;
        foreach (var type in new[] { BitsetType.Wiki, BitsetType.UnreadWiki })
            await ctx.NotifyAsync(CmdId.ScBitsetAdd, new ScBitsetAdd { Type = (int)type, Value = ids });
    }

    // ── Formulas, Blueprints & Generic Bitsets ───────────────────────────────

    public static async Task HandleReadFormulaRedDotsAsync(SessionContext ctx, byte[] body)
    {
        var request = Serializer.Deserialize<CsRedDotReadFormula>(new MemoryStream(body));
        var interest = ctx.Interest;
        int type = (int)BitsetType.UnreadFormula;
        var ids = request.FormulaIds.Distinct().Where(id => interest.Bitsets.Contains(type, id)).ToList();
        if (ids.Count == 0) return;

        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Unset(type, ids);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            ctx.Log("WARN", "Formula", "Could not save read formula flags; unread state restored.");
            return;
        }
        await ctx.NotifyAsync(CmdId.ScBitsetRemove, new ScBitsetRemove { Type = type, Value = ids });
    }

    public async Task SyncOwnedBlueprintFormulasAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var unlocked = interest.Inventory.UnlockOwnedBlueprintFormulas(_transport.Tables);
        if (unlocked.Count == 0) return;
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        await ctx.NotifyAsync(CmdId.ScFactoryModifyFormulaMan, new ScFactoryModifyFormulaMan { NewUnlocked = unlocked });
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
    }

    public static async Task HandleBitsetAddAsync(SessionContext ctx, CsHead head, byte[] body)
    {
        var req = Serializer.Deserialize<CsBitsetAdd>(new MemoryStream(body));
        ctx.Interest.Bitsets.Set(req.Type, req.Value);
        PlayerSaveManager.SaveBitsets(ctx.Interest.Uid, ctx.Interest.Bitsets.ExportSave());
        await ctx.SendAsync(CmdId.ScBitsetAdd, head.UpSeqId, new ScBitsetAdd
        {
            Type = req.Type,
            Value = req.Value
        });
    }

    public static async Task HandleBitsetRemoveAsync(SessionContext ctx, CsHead head, byte[] body)
    {
        var req = Serializer.Deserialize<CsBitsetRemove>(new MemoryStream(body));
        ctx.Interest.Bitsets.Unset(req.Type, req.Value);
        PlayerSaveManager.SaveBitsets(ctx.Interest.Uid, ctx.Interest.Bitsets.ExportSave());
        await ctx.SendAsync(CmdId.ScBitsetRemove, head.UpSeqId, new ScBitsetRemove
        {
            Type = req.Type,
            Value = req.Value
        });
    }

    public static void HandleBitsetRemoveAll(SceneInterestManager interest, byte[] body)
    {
        var req = Serializer.Deserialize<CsBitsetRemoveAll>(new MemoryStream(body));
        interest.Bitsets.RemoveAll(req.Type);
        PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
    }
}
