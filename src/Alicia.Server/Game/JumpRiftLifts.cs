namespace Alicia.Server.Game;

internal static class JumpRiftLifts
{
    internal const string Scene = "map01_dg004";
    internal const string Dungeon = "dung01_puzzle02";

    internal static bool OwnsTrigger(string scene, int scriptId, string header) =>
        string.Equals(scene, Scene, StringComparison.OrdinalIgnoreCase) &&
        (scriptId is 1 or 2 || scriptId == 4 && header == "OnScriptStart");

    // These switches are inputs to the local lift cycle. The platforms and
    // switches start together from their authored state when the scene loads.
    internal static bool IsLocalSwitchState(string scene, ulong id, string key) =>
        string.Equals(scene, Scene, StringComparison.OrdinalIgnoreCase) &&
        (key == "is_on" && id is 30 or 31 or 60 or 93 or 96 or 101 ||
         key == "is_locked" && id is 93 or 96);
}
