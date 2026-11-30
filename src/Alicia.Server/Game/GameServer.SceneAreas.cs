using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Introductory single-area scenes have no authored area-unlock UI node.
    // UI-gated regions are deliberately excluded; entering a later map must not
    // silently scan every factory division on that map.
    private List<AreaUnlockInfo> BuildKnownSceneAreas(SceneInterestManager interest)
    {
        var initial = _tables.SceneAreas.Values
        .GroupBy(a => a.SceneId, StringComparer.OrdinalIgnoreCase)
        .Where(g => g.Count() == 1 && g.First() is { AreaIndex: 1, Bandwidth: 0, SpecialBuildingCount: 0, UiAreaNode.Length: 0 })
        .Where(g => g.Key == _tables.FactoryRegions.GetValueOrDefault(HomeFactoryRegion ?? "")?.LevelId ||
            string.Equals(g.Key, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) ||
            (_tables.GetSceneId(g.Key) is > 0 and <= uint.MaxValue &&
                interest.Bitsets.Contains((int)BitsetType.LevelHaveBeen, (uint)_tables.GetSceneId(g.Key))))
        .Select(g => g.Single().AreaId).ToHashSet(StringComparer.Ordinal);
        // Persisted IDs are still resolved through the original table: unknown or
        // removed areas must never become arbitrary scene unlocks on the wire.
        initial.UnionWith(interest.UnlockedSceneAreas);
        return _tables.SceneAreas.Values.Where(a => initial.Contains(a.AreaId))
            .GroupBy(a => a.SceneId, StringComparer.Ordinal)
            .Select(g => new AreaUnlockInfo { SceneId = g.Key, UnlockAreaId = g.Select(a => a.AreaId).Order(StringComparer.Ordinal).ToList() }).ToList();
    }

    private List<string> CurrentUnlockedAreas(SceneInterestManager interest) => BuildKnownSceneAreas(interest)
        .FirstOrDefault(a => string.Equals(a.SceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))?.UnlockAreaId ?? [];

    private async Task SyncCurrentSceneAreasAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        foreach (string area in CurrentUnlockedAreas(interest))
            await SendPacketAsync(stream, CmdId.ScSceneUnlockArea, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUnlockArea { SceneName = interest.CurrentScene, AreaId = area }, ct);
    }

    private async Task HandleSectorScannerAsync(Stream stream, CsHead head, SceneInterestManager interest,
        LvInteractive actor, string eventName, CancellationToken ct)
    {
        string? areaId = actor.Properties.FirstOrDefault(p => p.Key == "area_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (eventName != "unlock" || interest.IsEntityDead(actor.LevelLogicId) || !interest.IsEntityVisible(actor.LevelLogicId) ||
            string.IsNullOrEmpty(areaId) || !_tables.SceneAreas.TryGetValue(areaId, out var area) ||
            area.SceneId != interest.CurrentScene)
        {
            await ReplyAsync();
            return;
        }

        bool added = interest.UnlockedSceneAreas.Add(areaId);
        if (added && !PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            interest.UnlockedSceneAreas.Remove(areaId);
            OnLog?.Invoke("ERROR", "SectorScanner", $"Could not persist {areaId}; activation not published.");
            await ReplyAsync();
            return;
        }
        // The area notification is the authoritative state, rather than an
        // invented interactive boolean. Repeat requests repair missed sync only.
        await SendPacketAsync(stream, CmdId.ScSceneUnlockArea, Interlocked.Increment(ref _serverNotifySeqId),
            new ScSceneUnlockArea { SceneName = area.SceneId, AreaId = areaId }, ct);
        await ReplyAsync();
        OnLog?.Invoke("INFO", "SectorScanner", $"Unlocked scene={area.SceneId} area={areaId} actor={actor.LevelLogicId}, new={added}.");
        var update = interest.Missions.EvaluateSceneAreaConditions(
            BuildKnownSceneAreas(interest), _tables.Missions, BuildRoleBaseInfo(interest));
        if (update.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        Task ReplyAsync() => SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId,
            new ScSceneInteractiveEventTrigger(), ct);
    }
}
