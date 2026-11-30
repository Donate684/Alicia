using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private Dictionary<int, List<uint>> ReconcilePrts(SceneInterestManager interest, IEnumerable<string>? unlocked = null)
    {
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
        foreach (var (terminal, entry) in _tables.PrtsTerminalEntries)
            if (entry.Length > 0 && _tables.PrtsTerminalIds.TryGetValue(terminal, out uint terminalBit) &&
                interest.Bitsets.Contains((int)BitsetType.PrtsTerminalContent, terminalBit)) entries.Add(entry);
        var world = interest.ExportWorldSave();
        // Recovery uses actual collected source actors, never map presence or mission position.
        foreach (var (scene, actors) in world.InteractivePropertiesByScene)
        {
            var data = _levelData.GetScene(scene);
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
            if (_tables.PrtsEntryIds.TryGetValue(entry, out uint id) && _tables.PrtsEntries.ContainsKey(entry) &&
                !interest.Bitsets.Contains((int)BitsetType.Prts, id))
            {
                Add(BitsetType.Prts, id); Add(BitsetType.UnreadPrts, id);
            }
        foreach (var (entry, id) in _tables.PrtsEntryIds)
            if (interest.Bitsets.Contains((int)BitsetType.Prts, id) && _tables.PrtsEntries.TryGetValue(entry, out var info) &&
                _tables.PrtsFirstLevelIds.TryGetValue(info.FirstLvId, out uint parent)) Add(BitsetType.PrtsFirstLv, parent);
        if (additions.Count > 0 && !PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        { interest.Bitsets.LoadFromSave(before); return []; }
        return additions;
    }

    private async Task SyncPrtsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct, IEnumerable<string>? unlocked = null)
    {
        foreach (var (type, values) in ReconcilePrts(interest, unlocked).OrderBy(p => p.Key))
            await SendPacketAsync(stream, CmdId.ScBitsetAdd, Interlocked.Increment(ref _serverNotifySeqId),
                new ScBitsetAdd { Type = type, Value = values }, ct);
    }

    private async Task HandlePrtsMarkReadAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        string id = Serializer.Deserialize<CsPrtsMarkRead>(new MemoryStream(body)).PrtsId;
        if (!_tables.PrtsEntries.ContainsKey(id) || !_tables.PrtsEntryIds.TryGetValue(id, out uint bit) ||
            !interest.Bitsets.Contains((int)BitsetType.Prts, bit) || !interest.Bitsets.Contains((int)BitsetType.UnreadPrts, bit)) return;
        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Unset((int)BitsetType.UnreadPrts, [bit]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        { interest.Bitsets.LoadFromSave(before); return; }
        await SendPacketAsync(stream, CmdId.ScBitsetRemove, Interlocked.Increment(ref _serverNotifySeqId),
            new ScBitsetRemove { Type = (int)BitsetType.UnreadPrts, Value = [bit] }, ct);
    }

    private async Task HandlePrtsTerminalReadAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        string id = Serializer.Deserialize<CsPrtsMarkTerminalRead>(new MemoryStream(body)).TerminalContentId;
        if (!_tables.PrtsTerminalEntries.TryGetValue(id, out string? entry) || !_tables.PrtsTerminalIds.TryGetValue(id, out uint bit)) return;
        if (interest.Bitsets.Contains((int)BitsetType.PrtsTerminalContent, bit))
        { await SyncPrtsAsync(stream, interest, ct); return; }
        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Set((int)BitsetType.PrtsTerminalContent, [bit]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        { interest.Bitsets.LoadFromSave(before); return; }
        await SendPacketAsync(stream, CmdId.ScBitsetAdd, Interlocked.Increment(ref _serverNotifySeqId),
            new ScBitsetAdd { Type = (int)BitsetType.PrtsTerminalContent, Value = [bit] }, ct);
        // Some original terminal tabs explicitly unlock an archive entry; others are reading-only.
        if (entry.Length > 0) await SyncPrtsAsync(stream, interest, ct, [entry]);
    }
}
