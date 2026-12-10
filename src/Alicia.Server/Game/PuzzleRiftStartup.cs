using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class PuzzleRiftStartup
{
    internal const string BoxScene = "map01_dg005";
    internal const string PlatformScene = "map01_dg006";
    private static readonly int[] BoxControllers = [1, 2];
    private static readonly int[] LiftControllers = [2, 4];
    private static readonly int[] PlatformIntro = [6];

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
            ("dung01_puzzle03", PlatformScene) => PlatformIntro,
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
        (scene == PlatformScene && key == "is_on" && id is 8 or 9 or 17 or 21 or 29 or 32) ||
        (scene == BoxScene && key == "is_on" && id is 326 or 336 or 405 or 406 or 511);

    internal static bool OwnsPlatformTrigger(string scene, int script, string header) =>
        scene == PlatformScene &&
        (script is 1 or 3 or 4 or 5 && header is "OnScriptStart" or "OnScriptActive" or "OnPropertyChanged" ||
         script == 6 && header == "OnScriptStart");
}
