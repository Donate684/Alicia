using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SendStorySquadChangesAsync(Stream stream, SceneInterestManager interest,
        int previousOwnedCount, IReadOnlySet<ulong> previousWeaponIds, CancellationToken ct)
    {
        // Gear must exist on the client before the new CharInfo references its instance ID.
        var gear = interest.Inventory.BuildAddedWeaponSync(previousWeaponIds);
        if (gear.Depot.Count > 0)
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId), gear, ct);

        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        for (int index = previousOwnedCount; index < interest.OwnedChars.Count; index++)
        {
            await SendPacketAsync(stream, CmdId.ScCharBagAddChar, Interlocked.Increment(ref _serverNotifySeqId),
                new ScCharBagAddChar { Character = CreateCharInfo((ulong)index + 1, interest.OwnedChars[index], interest, now) }, ct);
        }

        var team = interest.Teams[interest.CurrTeamIndex];
        await SendPacketAsync(stream, CmdId.ScCharBagSetTeam, Interlocked.Increment(ref _serverNotifySeqId),
            new ScCharBagSetTeam { TeamIndex = interest.CurrTeamIndex, CharTeam = [.. team.CharTeam] }, ct);
        await SendPacketAsync(stream, CmdId.ScCharBagSetTeamLeader, Interlocked.Increment(ref _serverNotifySeqId),
            new ScCharBagSetTeamLeader { TeamIndex = interest.CurrTeamIndex, LeaderId = team.LeaderId }, ct);
        await SendPacketAsync(stream, CmdId.ScCharBagSetCurrTeamIndex, Interlocked.Increment(ref _serverNotifySeqId),
            new ScCharBagSetCurrTeamIndex { CurrTeamIndex = interest.CurrTeamIndex }, ct);
    }
}
