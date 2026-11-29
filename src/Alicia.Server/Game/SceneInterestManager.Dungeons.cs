using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    public DungeonCombatVariant? DungeonVariant { get; private set; }
    private string _dungeonVariantScene = "";

    public void ConfigureDungeonVariant(SceneData? scene, TableAssetsLoader tables)
    {
        DungeonVariant = null;
        _dungeonVariantScene = "";
        LevelScripts.ScriptEligibility = null;
        if (scene == null || Dungeons.ActiveRun is not { } run || run.SceneName != scene.SceneId) return;
        _dungeonVariantScene = scene.SceneId;
        if (tables.Dungeons.TryGetValue(run.DungeonId, out var definition))
            DungeonVariant = DungeonCombatVariant.Resolve(definition, scene, tables);
        LevelScripts.ScriptEligibility = (name, script) => name != scene.SceneId ||
            !run.Failed && DungeonVariant?.ExcludedScripts.Contains(script) != true;
    }

    public bool IsDungeonEntityAllowed(LvEntityBase entity) => CurrentScene != _dungeonVariantScene ||
        Dungeons.ActiveRun is not { } run || !run.Failed &&
        (entity.BelongLevelScriptId <= 0 || DungeonVariant?.ExcludedScripts.Contains(entity.BelongLevelScriptId) != true);

    internal void ResetDungeonInstance(string scene, SceneData? data)
    {
        _inactiveSceneEntities.Remove(scene);
        _hiddenEntitiesByScene.Remove(scene);
        _savedInteractivePropsByScene.Remove(scene);
        _npcTransforms.Remove(scene);
        if (CurrentScene == scene)
        {
            _deadEntities.Clear();
            _revealedHiddenEntities.Clear();
            _interactiveProps.Clear();
        }
        LevelScripts.ResetScene(scene, data);
    }
}
