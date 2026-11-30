using System.Runtime.CompilerServices;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Index is a reusable UI channel (e.g. CHANNEL_ITEM_TRANSFER), not a transaction ID.
    // Transport sequences restart on reconnect, so receipts belong to this session only.
    private readonly ConditionalWeakTable<SceneInterestManager,
        Dictionary<ulong, (string Hash, SavedFactoryReceipt Receipt)>> _factoryReplies = new();

    private bool SaveFactoryRequest(SceneInterestManager interest, CsFactoryOp request, CsHead head,
        uint nodeId = 0, ulong connectionIndex = 0)
    {
        if (!PlayerSaveManager.TrySaveInventory(interest.Uid, interest.ExportInventorySave())) return false;
        if (head.UpSeqId == 0) return true;
        using var bytes = new MemoryStream();
        Serializer.Serialize(bytes, request);
        string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes.ToArray()));
        var cache = _factoryReplies.GetOrCreateValue(interest);
        if (cache.Count >= 256) cache.Remove(cache.Keys.First());
        cache[head.UpSeqId] = (hash, new SavedFactoryReceipt(hash, nodeId, connectionIndex));
        return true;
    }
}
