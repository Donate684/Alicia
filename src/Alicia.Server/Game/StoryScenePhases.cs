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
    internal const string CampMission = "mission_mai_e1m6";
    internal const string ParkTerminalMission = "mission_sid_e2m1";
    internal static readonly int[] ParkTerminalControllers = [50000, 50008];
    internal const string ResearchBossMission = "mission_mai_e2m3";
    internal const int ResearchBossController = 40007;

    public static bool IsRetiredStealth(string scene, int script, int missionState) =>
        scene == StealthScene && script == StealthController && missionState == 3;

    // The camp's radio controller has no exported action that retires its boundary wall.
    internal static bool IsRetiredCampBarrier(string scene, LvEntityBase entity, int missionState) =>
        scene == "map01_lv002" && missionState == 3 &&
        entity is LvInteractive { LevelLogicId: 20042, BelongLevelScriptId: 20004, EntityDataIdKey: "int_barrierwall_adv" };

    internal static bool IsRetiredParkTerminal(string scene, int script, int missionState) =>
        scene == RemainingSideMissions.Park && ParkTerminalControllers.Contains(script) && missionState == 3;

    internal static bool IsRetiredResearchBoss(string scene, int script, int missionState) =>
        scene == RemainingSideMissions.Park && script == ResearchBossController && missionState == 3;

    internal static bool IsResearchBossArenaActor(LvEntityBase entity) =>
        entity.BelongLevelScriptId == ResearchBossController &&
        entity is LvEnemy { LevelLogicId: 40281, EntityDataIdKey: "eny_0020_lbtough3" } or
            LvInteractive { LevelLogicId: 40321 or 40322 or 40323, EntityDataIdKey: "int_barrierwall_battle" };
}
