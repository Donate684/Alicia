using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    // AOI membership is transient. Script visibility and actual destruction must
    // survive leaving a scene, without leaking numeric IDs into another scene.
    private readonly Dictionary<string, SavedSceneEntityState> _inactiveSceneEntities = new(StringComparer.OrdinalIgnoreCase);

    private void SwitchEntityScene(string destination)
    {
        if (string.Equals(CurrentScene, destination, StringComparison.OrdinalIgnoreCase)) return;
        if (_deadEntities.Count > 0 || _revealedHiddenEntities.Count > 0)
            _inactiveSceneEntities[CurrentScene] = new()
            { Dead = [.. _deadEntities], Revealed = [.. _revealedHiddenEntities] };
        else _inactiveSceneEntities.Remove(CurrentScene);
        _deadEntities.Clear();
        _revealedHiddenEntities.Clear();
        if (_inactiveSceneEntities.Remove(destination, out var saved))
        {
            _deadEntities.UnionWith(saved.Dead);
            _revealedHiddenEntities.UnionWith(saved.Revealed);
        }
    }

    public LvEntityBase? FindSceneEntity(SceneData? scene, ulong id)
    {
        if (scene == null || !string.Equals(scene.SceneId, CurrentScene, StringComparison.OrdinalIgnoreCase)) return null;
        if (scene.EnemiesById.TryGetValue(id, out var enemy)) return enemy;
        if (scene.NpcsById.TryGetValue(id, out var npc)) return npc;
        if (scene.InteractivesById.TryGetValue(id, out var item)) return item;
        return EnumerateSceneInteractives(scene).FirstOrDefault(i => i.LevelLogicId == id);
    }

    private bool IsEligibleForStreaming(LvEntityBase entity) => !_deadEntities.Contains(entity.LevelLogicId) &&
        IsDungeonEntityAllowed(entity) && !IsRetiredStoryEntity(entity) &&
        !IsExplicitlyHidden(entity.LevelLogicId) && !IsReconstructedBarrierExcluded(entity) &&
        (!entity.DefaultHide || _revealedHiddenEntities.Contains(entity.LevelLogicId) || HasPopulationDemand(entity.LevelLogicId));

    private bool IsReconstructedBarrierExcluded(LvEntityBase entity) =>
        entity is LvInteractive { ReconstructedBarrierExclusion: true } &&
        !_revealedHiddenEntities.Contains(entity.LevelLogicId);

    public bool ResetSceneEntity(SceneData? scene, ulong id)
    {
        if (FindSceneEntity(scene, id) is not { } entity || IsRetiredStoryEntity(entity)) return false;
        _deadEntities.Remove(id);
        ClearExplicitHide(id);
        _revealedHiddenEntities.Add(id);
        return true;
    }
}
