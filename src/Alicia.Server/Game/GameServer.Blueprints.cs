using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SyncOwnedBlueprintFormulasAsync(NetworkStream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var unlocked = interest.Inventory.UnlockOwnedBlueprintFormulas(_tables);
        if (unlocked.Count == 0) return;
        PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        await SendPacketAsync(stream, CmdId.ScFactoryModifyFormulaMan, Interlocked.Increment(ref _serverNotifySeqId),
            new ScFactoryModifyFormulaMan { NewUnlocked = unlocked }, ct);
        await SendPacketAsync(stream, CmdId.ScFactoryModify, Interlocked.Increment(ref _serverNotifySeqId), new ScFlushSync(), ct);
    }
}
