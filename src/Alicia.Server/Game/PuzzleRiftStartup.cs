using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class PuzzleRiftStartup
{
    internal const string BoxScene = "map01_dg005";
    private static readonly int[] BoxControllers = [1, 2];
    private static readonly int[] LiftControllers = [2, 4];

    internal static async Task StartControllersAsync(SessionContext ctx, SceneData? scene, StoryProgressionService story)
    {
        var player = ctx.Interest;
        var run = player.Dungeons.ActiveRun;
        if (scene == null || player.CurrentScene != scene.SceneId || player.PendingTeleportOnSceneLoad ||
            run is not { Failed: false, Completed: false } || run.SceneName != scene.SceneId)
            return;

        int[] controllers = (run.DungeonId, scene.SceneId) switch
        {
            ("dung01_puzzle01", BoxScene) => BoxControllers,
            (JumpRiftLifts.Dungeon, JumpRiftLifts.Scene) => LiftControllers,
            _ => []
        };
        if (controllers.Length == 0) return;

        // These authored controllers start without a spatial gate. Publish their
        // activation after the client has received its scene snapshot.
        var ready = controllers.Where(id => player.LevelScripts.GetScriptState(scene.SceneId, id) == LevelScriptState.Enabled &&
            scene.ScriptsById.TryGetValue(id, out var script) && script.ActiveShapeList.Count == 0 &&
            script.StartShapeList.Count == 0 && script.GetParsedGraph()?.HasHeader("OnScriptStart") == true);
        var (started, effects) = player.LevelScripts.ActivateScriptsWithRuntime(scene.SceneId, ready, scene);
        await story.ApplyScriptEffectsAsync(ctx, scene.SceneId, started, effects);
    }

    internal static bool IsLocalSwitchState(string scene, ulong id, string key) =>
        JumpRiftLifts.IsLocalSwitchState(scene, id, key) ||
        (scene == BoxScene && key == "is_on" && id is 326 or 336 or 405 or 406 or 511);
}
