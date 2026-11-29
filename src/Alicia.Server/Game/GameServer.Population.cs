using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task SyncReconstructedPopulationAsync(Stream stream, SceneInterestManager interest,
        SceneData scene, CancellationToken ct)
    {
        var result = interest.RefreshPopulation(scene, _tables.Population, _tables.Missions, stream: true);
        if (result.Leave != null)
            await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), result.Leave, ct);
        if (result.Enter != null)
            await SendEntityEnterAsync(stream, interest, result.Enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
    }
}
