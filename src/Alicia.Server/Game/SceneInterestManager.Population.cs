using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    private readonly Dictionary<string, Dictionary<ulong, string>> _populationDemands = new(StringComparer.OrdinalIgnoreCase);
    public List<string> PopulationIssues { get; } = [];
    public IReadOnlyDictionary<ulong, string> ReconstructedEntityDemands =>
        _populationDemands.GetValueOrDefault(CurrentScene) ?? new Dictionary<ulong, string>();
    private bool HasPopulationDemand(ulong id) =>
        _populationDemands.TryGetValue(CurrentScene, out var ids) && ids.ContainsKey(id);

    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshPopulation(SceneData scene,
        ReconstructedPopulation population, MissionConfigLoader catalog, bool stream)
    {
        if (scene.SceneId != CurrentScene) return (null, null);
        var previous = _populationDemands.GetValueOrDefault(CurrentScene) ?? [];
        PopulationIssues.Clear();
        var next = population.Resolve(scene, Missions, catalog, PopulationIssues).GroupBy(d => d.Id)
            .ToDictionary(g => g.Key, g => string.Join(" | ", g.Select(d => d.Source)));
        _populationDemands[CurrentScene] = next;
        if (!stream) return (null, null);
        var leaves = new List<LeaveObjectInfo>();
        foreach (ulong id in previous.Keys.Except(next.Keys))
            if (FindSceneEntity(scene, id) is { } entity && !IsEligibleForStreaming(entity) &&
                _visible.Remove(id, out var visible))
                leaves.Add(new() { ObjId = id, ObjType = visible.EntityType });
        // Recompute AOI immediately, even if the player stood still during a
        // mission transition. This does not grant persistent Show permission.
        _hasSwept = false;
        var update = UpdatePosition(scene, Position, Rotation);
        if (update.LeaveView != null) leaves.AddRange(update.LeaveView.ObjList);
        foreach (var (id, source) in next)
            RecordNpcVisibilityDecision(scene, [id], true, source, enter: update.EnterView);
        return (update.EnterView, leaves.Count == 0 ? null : new ScObjectLeaveView
            { SceneName = CurrentScene, SceneId = CurrentSceneId, ObjList = leaves });
    }
}
