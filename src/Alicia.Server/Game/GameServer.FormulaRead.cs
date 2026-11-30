using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleReadFormulaRedDotsAsync(Stream stream, byte[] body, SceneInterestManager interest, CancellationToken ct)
    {
        var request = Serializer.Deserialize<CsRedDotReadFormula>(new MemoryStream(body));
        int type = (int)BitsetType.UnreadFormula;
        var ids = request.FormulaIds.Distinct().Where(id => interest.Bitsets.Contains(type, id)).ToList();
        if (ids.Count == 0) return;
        var before = interest.Bitsets.ExportSave();
        interest.Bitsets.Unset(type, ids);
        if (!PlayerSaveManager.TrySaveBitsets(interest.Uid, interest.Bitsets.ExportSave()))
        {
            interest.Bitsets.LoadFromSave(before);
            OnLog?.Invoke("WARN", "Formula", "Could not save read formula flags; unread state restored.");
            return;
        }
        await SendPacketAsync(stream, CmdId.ScBitsetRemove, Interlocked.Increment(ref _serverNotifySeqId),
            new ScBitsetRemove { Type = type, Value = ids }, ct);
    }
}
