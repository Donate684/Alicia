using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // User-selected unlimited Sanity for development. This is a fixed policy,
    // not a saved currency: do not consume syrup or write artificial wallet items.
    // Dungeon entry/completion and rewards have their own protocol lifecycle.
    private ScSyncFullDungeonStatus BuildDungeonStatus() => new()
    {
        CurStamina = _tables.DungeonConst.InitStaminaLimit,
        MaxStamina = _tables.DungeonConst.InitStaminaLimit,
        NextRecoverTime = 0
    };

    private Task SyncUnlimitedStaminaAsync(NetworkStream stream, CsHead head, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScSyncStamina, head.UpSeqId, new ScSyncStamina
        {
            CurStamina = _tables.DungeonConst.InitStaminaLimit,
            MaxStamina = _tables.DungeonConst.InitStaminaLimit,
            NextRecoverTime = 0,
            Delta = 0
        }, ct);
}
