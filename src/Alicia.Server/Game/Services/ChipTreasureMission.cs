using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class ChipTreasureMission
{
    internal const string Map = "map01_lv005";
    internal const string Mission = "mission_sid_e2m6";
    internal const string Quest = Mission + "_q#10";
    internal const int Owner = 50006;
    private const string SourceHash = "7F5B5755B47FCD0F16BAA68F55BC68C3F64AF91F245F33E90EACDC586462B5C0";
    private const string Collected = "is_collected";
    private static readonly ulong[] Chests = [50497, 50372, 50631];

    // The three OnScriptActive branches in 50006 check the chip and its paired chest.
    internal static ulong ChipForChest(string scene, LvInteractive? actor) =>
        scene == Map && actor is { EntityDataIdKey: "int_trchest_common_unvisible" }
            ? actor.LevelLogicId switch { 50497 => 50361, 50372 => 50364, 50631 => 50365, _ => 0UL }
            : 0;

    internal static bool IsChip(string scene, LvInteractive? actor) => scene == Map &&
        actor is { EntityDataIdKey: "int_collection_side_part", LevelLogicId: 50361 or 50364 or 50365 };

    internal static bool IsCollected(SceneInterestManager player, ulong id) =>
        player.TryGetInteractiveBool(id, Collected, out bool value) && value;

    internal static bool MayReportChip(SceneInterestManager player, ulong id, DynamicParameter value) =>
        player.IsAuthenticated && !player.PendingTeleportOnSceneLoad && player.IsEntityVisible(id) &&
        !player.IsEntityDead(id) && value is { ValueType: 1, RealType: 1, ValueBoolList: [true] };

    internal static async Task TryAcceptAsync(SessionContext ctx, SceneData? scene, ISessionEventDispatcher events)
    {
        var player = ctx.Interest;
        var catalog = ctx.Tables.Missions;
        if (scene?.SceneId != Map || player.CurrentScene != Map || !player.IsAuthenticated ||
            player.PendingTeleportOnSceneLoad || player.Missions.HasMission(Mission) ||
            player.LevelScripts.GetScriptState(Map, Owner) != LevelScriptState.Active ||
            scene.ScriptsById.GetValueOrDefault(Owner)?.EmbeddedActionMap is not { Length: > 0 } graph ||
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(graph))) != SourceHash ||
            catalog.Get(Mission) is not { SceneId: Map, MissionType: 1, AcceptMode: 1, RequirePrev: false } definition ||
            definition.ProgressionQuests.FirstOrDefault() is not { QuestId: Quest, Objectives: [{ Condition: { ConditionId: "aa744df0" } }] } ||
            !HasSourcePickup(player, scene)) return;

        var before = player.Missions.ExportSave();
        var update = player.Missions.AcceptScriptSideMission(Mission, catalog, SessionContext.BuildRoleBaseInfo(player));
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = player.Missions.ExportSave() }))
        {
            player.Missions.LoadFromSave(before, catalog);
            return;
        }

        await events.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        ctx.Log("INFO", "Mission", $"Accepted '{Mission}' from the collected chips in {Map}/{Owner}.");
    }

    private static bool HasSourcePickup(SceneInterestManager player, SceneData scene)
    {
        bool heardFirstRadio = player.LevelScripts.GetProperty(Map, Owner, "foot_radio") is { } radio &&
            LevelScriptManager.IsBoolTrue(radio);
        foreach (ulong chest in Chests)
        {
            ulong chip = ChipForChest(Map, scene.InteractivesById.GetValueOrDefault(chest));
            if (chip != 0 && IsChip(Map, scene.InteractivesById.GetValueOrDefault(chip)) && IsCollected(player, chip) &&
                (heardFirstRadio || !IsCollected(player, chest))) return true;
        }
        return false;
    }
}
