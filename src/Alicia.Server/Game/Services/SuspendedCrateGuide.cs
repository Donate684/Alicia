using System.Security.Cryptography;
using System.Text;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class SuspendedCrateGuide
{
    internal const string Map = "map01_lv001";
    internal const int Script = 80002;
    private const string SourceGraphHash = "ADD16B21E6C8C863C7B67958D89CBC7AC74D815D56B49ED2A8E7ED9F60724B5B";

    internal static bool Matches(SceneData? scene, int script, string eventName) =>
        scene?.SceneId == Map && script == Script && eventName == "default" &&
        scene.ScriptsById.GetValueOrDefault(Script)?.EmbeddedActionMap is { Length: > 0 } graph &&
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(graph))) == SourceGraphHash;

    internal static async Task RecordShownAsync(SessionContext ctx, SceneData scene)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad ||
            player.LevelScripts.GetScriptState(Map, Script) != LevelScriptState.Active)
            return;

        // The source sends this event after ManuallyStartGuideGroup. Record the
        // one-use trigger, without acknowledging completion of the guide itself.
        player.LevelScripts.ForceSetState(Map, Script, LevelScriptState.Disabled, scene);
        if (!PlayerSaveManager.TrySaveLevelScripts(player.Uid, player.LevelScripts.ExportSave()))
        {
            player.LevelScripts.ForceSetState(Map, Script, LevelScriptState.Active, scene);
            return;
        }

        await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, Map, [Script]);
    }
}
