using Alicia.Server.Data;

namespace Alicia.Server.Game;

// Reviewed reconstruction of the missing script5 MoveSneak server event.
// The original event's implementation/relocation coordinates are unavailable.
// Retire only its obsolete stealth controller and objects owned by that controller.
public static class StoryScenePhases
{
    public const string StealthScene = "map01_lv001";
    public const string StealthMission = "mission_mai_e1m3";
    public const int StealthController = 70004;

    public static bool IsRetiredStealth(string scene, int script, int missionState) =>
        scene == StealthScene && script == StealthController && missionState == 3;
}

public sealed partial class SceneInterestManager
{
    public bool IsRetiredStoryEntity(LvEntityBase entity) => StoryScenePhases.IsRetiredStealth(
        CurrentScene, entity.BelongLevelScriptId, Missions.GetScriptMissionState(StoryScenePhases.StealthMission));
}
