namespace Alicia.Server.Game;

internal static class JumpRiftLifts
{
    internal const string Scene = "map01_dg004";
    internal const string Dungeon = "dung01_puzzle02";
    private static readonly int[] StartupControllers = [2, 4];

    internal static bool OwnsTrigger(string scene, int scriptId, string header) =>
        string.Equals(scene, Scene, StringComparison.OrdinalIgnoreCase) &&
        (scriptId is 1 or 2 || scriptId == 4 && header == "OnScriptStart");

    // These switches are inputs to the local lift cycle. The platforms and
    // switches start together from their authored state when the scene loads.
    internal static bool IsLocalSwitchState(string scene, ulong id, string key) =>
        string.Equals(scene, Scene, StringComparison.OrdinalIgnoreCase) &&
        (key == "is_on" && id is 30 or 31 or 60 or 93 or 96 or 101 ||
         key == "is_locked" && id is 93 or 96);

    internal static async Task StartControllersAsync(SessionContext ctx, Data.SceneData? scene, StoryProgressionService story)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != Scene || player.CurrentScene != Scene || player.PendingTeleportOnSceneLoad ||
            player.Dungeons.ActiveRun is not { DungeonId: Dungeon, SceneName: Scene, Failed: false, Completed: false })
            return;

        // Both authored OnScriptStart handlers are unconditional and have no
        // spatial start shape. Start them after the client's scene snapshot.
        var ready = StartupControllers.Where(id => player.LevelScripts.GetScriptState(Scene, id) == LevelScriptState.Enabled &&
            scene.ScriptsById.TryGetValue(id, out var script) && script.ActiveShapeList.Count == 0 &&
            script.StartShapeList.Count == 0 && script.GetParsedGraph()?.HasHeader("OnScriptStart") == true);
        var (started, effects) = player.LevelScripts.ActivateScriptsWithRuntime(Scene, ready, scene);
        await story.ApplyScriptEffectsAsync(ctx, Scene, started, effects);
    }
}
