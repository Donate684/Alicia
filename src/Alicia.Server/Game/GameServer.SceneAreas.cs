using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Introductory single-area scenes have no authored area-unlock UI node.
    // UI-gated regions are deliberately excluded; entering a later map must not
    // silently scan every factory division on that map.
    private List<AreaUnlockInfo> BuildKnownSceneAreas(SceneInterestManager interest) => _tables.SceneAreas.Values
        .GroupBy(a => a.SceneId, StringComparer.OrdinalIgnoreCase)
        .Where(g => g.Count() == 1 && g.First() is { AreaIndex: 1, Bandwidth: 0, SpecialBuildingCount: 0, UiAreaNode.Length: 0 })
        .Where(g => g.Key == _tables.FactoryRegions.GetValueOrDefault(HomeFactoryRegion ?? "")?.LevelId ||
            string.Equals(g.Key, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) ||
            (_tables.GetSceneId(g.Key) is > 0 and <= uint.MaxValue &&
                interest.Bitsets.Contains((int)BitsetType.LevelHaveBeen, (uint)_tables.GetSceneId(g.Key))))
        .Select(g => new AreaUnlockInfo { SceneId = g.Key, UnlockAreaId = [g.Single().AreaId] }).ToList();

    private List<string> CurrentUnlockedAreas(SceneInterestManager interest) => BuildKnownSceneAreas(interest)
        .FirstOrDefault(a => string.Equals(a.SceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))?.UnlockAreaId ?? [];

    private async Task SyncCurrentSceneAreasAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        foreach (string area in CurrentUnlockedAreas(interest))
            await SendPacketAsync(stream, CmdId.ScSceneUnlockArea, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUnlockArea { SceneName = interest.CurrentScene, AreaId = area }, ct);
    }
}
