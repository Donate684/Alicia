using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class RemainingSideMissionWorld
{
    internal static IEnumerable<ulong> DutyReportActors(SceneData scene, MissionManager missions)
    {
        // Script 5 hides this actor after the introduction. The report uses
        // the same authored placement and the final dialogue hides it again.
        if (scene.SceneId == RemainingSideMissions.Hub &&
            missions.IsQuestProcessing(RemainingSideMissions.DutyReport) &&
            scene.NpcsById.GetValueOrDefault(60019UL) is { EntityDataIdKey: "npc_2036_male01_g01_i001" })
            yield return 60019;
    }

    internal static string? FindReward(string scene, LvInteractive? actor)
    {
        if (actor?.EntityDataIdKey != "int_trigger_narrative_uber") return null;
        return (scene, actor.LevelLogicId) switch
        {
            (RemainingSideMissions.Pass, 70045) => "reward_sid_e1m4_powerstation",
            (RemainingSideMissions.Chasm, 30620) => "reward_item_quest_e2m5_headdress",
            _ => null
        };
    }

    internal static RewardDef? ResolveFind(SessionContext ctx, LvInteractive actor, string expected)
    {
        if (expected == "reward_sid_e1m4_powerstation" &&
            !ctx.Interest.Missions.IsQuestProcessing(RemainingSideMissions.TraderFind)) return null;
        string? key = actor.Properties.FirstOrDefault(p => p.Key == "key")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        return key == expected ? ctx.Tables.Rewards.GetValueOrDefault(expected) : null;
    }

    internal static IEnumerable<ulong> Demands(string scene, SceneInterestManager player, MissionConfigLoader catalog)
    {
        var missions = player.Missions;
        if (scene == RemainingSideMissions.Hub)
        {
            if (!missions.HasMission(RemainingSideMissions.Warehouse) &&
                missions.GetScriptQuestState(RemainingSideMissions.WarehousePrerequisite, catalog) == 3 ||
                missions.IsQuestProcessing(RemainingSideMissions.Warehouse + "_q#00") ||
                missions.IsQuestProcessing(RemainingSideMissions.Warehouse + "_q#01"))
                yield return 30414;
            if (missions.IsQuestProcessing(RemainingSideMissions.Warehouse + "_q#07"))
                yield return 30474;
            if (missions.IsQuestProcessing(RemainingSideMissions.TrustFindKenny))
                yield return 80082;
        }
        if (scene == RemainingSideMissions.Pass)
        {
            if (missions.IsQuestProcessing(RemainingSideMissions.Trader + "#q996") ||
                missions.IsQuestProcessing(RemainingSideMissions.Trader + "#q2"))
                yield return 70040;
            if (missions.IsQuestProcessing(RemainingSideMissions.TraderFind))
                yield return 70045;
        }
        if (scene == RemainingSideMissions.Park)
        {
            if (missions.GetScriptMissionState("mission_mai_e2m2") == 3 && !missions.HasMission(RemainingSideMissions.Trust))
                yield return 100160;
            // Script 100017 swaps the quest actor for the standby actor after q#05 succeeds.
            if (missions.IsQuestProcessing(RemainingSideMissions.Box + "_q#01") ||
                missions.IsQuestProcessing(RemainingSideMissions.Box + "_q#03") ||
                missions.IsQuestProcessing(RemainingSideMissions.Box + "_q#04") ||
                missions.IsQuestProcessing(RemainingSideMissions.Box + "_q#05"))
                yield return 100056;
            if (missions.IsQuestProcessing(RemainingSideMissions.Box + "_q#02"))
            {
                yield return 100071;
                yield return 100159;
            }
        }
        if (scene == RemainingSideMissions.Chasm && missions.GetScriptMissionState(RemainingSideMissions.Memento) == 2)
            yield return 50024;
    }

    internal static bool IsTrustRecoveryDialog(SessionContext ctx, SceneData? scene, string dialog, IReadOnlyList<string> trunks)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != RemainingSideMissions.Park || dialog != "dlg_e2m2q4" ||
            !trunks.Contains("dlg_e2m2q4_007", StringComparer.Ordinal) ||
            player.Missions.GetScriptMissionState("mission_mai_e2m2") != 3 ||
            !player.IsEntityVisible(100160) ||
            scene.NpcsById.GetValueOrDefault(100160UL) is not { EntityDataIdKey: "npc_2040_e2m2_borrell_g01_i001" } actor) return false;

        return EntityDemandAndJournalTracker.DistanceSq(actor.Position, player.Position) <= 8 * 8;
    }

    internal static MissionUpdateResult Evaluate(SessionContext ctx, SceneData? scene, RoleBaseInfo role)
    {
        var player = ctx.Interest;
        var catalog = ctx.Tables.Missions;
        var missions = player.Missions;
        var update = new MissionUpdateResult();
        if (scene == null || player.PendingTeleportOnSceneLoad || !player.IsAuthenticated) return update;

        update.AbsorbChild(missions.EvaluateSideMissionKills(player, catalog, role));

        if (player.CurrentScene == RemainingSideMissions.Park &&
            scene.FindInteractiveByMissionArea("mai_e2m2_q_2newSid") is { LevelLogicId: 100161 } area &&
            MissionManager.ContainsLeader(area, player.Position))
            update.AbsorbChild(missions.StartBorrellPrerequisite(catalog, role));

        if (player.CurrentScene == RemainingSideMissions.Hub)
        {
            ReconcileGuide(RemainingSideMissions.Trust + "_q#3", "guide_group_bloc");
            ReconcileGuide(RemainingSideMissions.Trust + "_q#4", "guide_group_bloc_mission");
            ReconcileGuide("mission_fac_e2m5#2", "guide_group_open_sp_rec");
        }

        if (player.CurrentScene == RemainingSideMissions.Park && !missions.HasMission(RemainingSideMissions.Box) &&
            scene.ScriptsById.TryGetValue(100013, out var owner) &&
            owner.StartShapeList.Any(shape => LevelScriptManager.ShapeContains(shape, player.Position)) &&
            BoxEnemiesPermitEntry(player, owner))
            update.AbsorbChild(missions.AcceptRemainingSideMission(RemainingSideMissions.Box, catalog, role));

        return update;

        void ReconcileGuide(string quest, string guide)
        {
            if (missions.IsQuestProcessing(quest) && missions.IsGuideGroupCompleted(guide))
                update.AbsorbChild(missions.EvaluateGuideConditions(guide, catalog, role));
        }
    }

    private static bool BoxEnemiesPermitEntry(SceneInterestManager player, LvLevelScript owner)
    {
        // The episode reads this property before the box's radio graph, whose
        // own start branches already test the accepted quest.
        var current = player.LevelScripts.GetProperty(RemainingSideMissions.Park, owner.ScriptId, "countEnemy");
        if (current != null)
            return current is { ValueType: 3, ValueIntList: [>= 0 and < 3] };
        return owner.Properties.FirstOrDefault(property => property.Key == "countEnemy")?.Value is
            { Type: 3, ValueArray: [{ ValueBit64: >= 0 and < 3 }] };
    }
}
