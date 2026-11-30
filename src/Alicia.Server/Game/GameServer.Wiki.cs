using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SendWikiUnlocksAsync(Stream stream, List<uint> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return;
        foreach (var type in new[] { BitsetType.Wiki, BitsetType.UnreadWiki })
            await SendPacketAsync(stream, CmdId.ScBitsetAdd, Interlocked.Increment(ref _serverNotifySeqId),
                new ScBitsetAdd { Type = (int)type, Value = ids }, ct);
    }

    private async Task HandleUnlockItemWikiAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        var req = Serializer.Deserialize<CsUnlockWiki>(new MemoryStream(body));
        if (!ItemWikiDiscovery.CanUnlock(req.WikiId, interest.Bitsets, _tables) ||
            interest.Bitsets.Contains((int)BitsetType.Wiki, req.WikiId)) return;
        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Set((int)BitsetType.Wiki, [req.WikiId]);
        interest.Bitsets.Set((int)BitsetType.UnreadWiki, [req.WikiId]);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return;
        }
        await SendWikiUnlocksAsync(stream, [req.WikiId], ct);
    }

    private async Task HandleMarkWikiReadAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        var req = Serializer.Deserialize<CsMarkWikiRead>(new MemoryStream(body));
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
        await SendPacketAsync(stream, CmdId.ScBitsetRemove, Interlocked.Increment(ref _serverNotifySeqId),
            new ScBitsetRemove { Type = (int)BitsetType.UnreadWiki, Value = ids }, ct);
    }
}
