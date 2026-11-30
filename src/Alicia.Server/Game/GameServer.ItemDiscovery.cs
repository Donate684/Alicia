using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private (List<uint> Items, List<uint> Wiki) ReconcileOwnedItemDiscovery(SceneInterestManager interest)
    {
        var before = interest.Bitsets.ExportSave();
        var added = OwnedItemDiscovery.Reconcile(interest.Inventory, interest.Bitsets, _tables);
        var wiki = ItemWikiDiscovery.Reconcile(interest.Bitsets, _tables);
        if ((added.Count > 0 || wiki.Count > 0) && !PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            return ([], []);
        }
        return (added, wiki);
    }

    private async Task SyncOwnedItemDiscoveryAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var (ids, wiki) = ReconcileOwnedItemDiscovery(interest);
        if (ids.Count > 0) await SendPacketAsync(stream, CmdId.ScBitsetAdd, Interlocked.Increment(ref _serverNotifySeqId),
            new ScBitsetAdd { Type = (int)BitsetType.FoundItem, Value = ids }, ct);
        await SendWikiUnlocksAsync(stream, wiki, ct);
    }
}
