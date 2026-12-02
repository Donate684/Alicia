using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class RuinsQuestFinds
{
    internal const string Map = "map01_lv006";
    private const string Quest = "mission_sid_e2m3_q#";
    internal const string SecondTalk = Quest + "6";
    internal const string Ending = Quest + "7";
    internal const string SecondDialog = "dlg_sid_e2m3q4";
    private static readonly (ulong Box, string Branch, string Item)[] Finds =
    [
        (90005, "3_1", "item_rubbishKing_tool1"),
        (90006, "3_2", "item_rubbishKing_tool2"),
        (90007, "3_3", "item_rubbishKing_tool3")
    ];

    // The dialog opens these exact quest IDs; the catalog also contains aliases
    // with equivalent item conditions that the dialog never references.
    private static readonly (ulong Box, string Branch, string Item, string Submit)[] SecondFinds =
    [
        (90011, "4_1", "item_rubbishKing_compressor", "submit_006_rubbishKing_compressor"),
        (90010, "4_2", "item_rubbishKing_camera", "submit_006_rubbishKing_camera"),
        (90009, "4_3", "item_rubbishKing_cd", "submit_006_rubbishKing_cd")
    ];

    internal static bool IsSecondSubmitQuest(string questId) => SecondFinds.Any(find => questId == Quest + find.Branch + "_2");

    internal static bool SecondSubmissionsComplete(MissionManager missions) => SecondFinds.All(find =>
        missions.ActiveQuests.TryGetValue(Quest + find.Branch + "_2", out var quest) && quest.QuestState == 3);

    internal static async Task SyncAsync(SessionContext ctx, SceneData scene)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        if (scene.SceneId != Map || player.CurrentScene != Map || player.PendingTeleportOnSceneLoad ||
            player.Missions.GetScriptMissionState(SideMissionScriptAcceptance.MissionId) != 2) return;
        if (player.Missions.IsQuestProcessing(SecondTalk) || player.Missions.IsQuestProcessing(Ending))
        {
            await SyncSecondHandInAsync(ctx, scene);
            return;
        }

        if (!player.Missions.IsQuestProcessing(Quest + "4") ||
            tables.Missions.GetQuest(Quest + "4")?.Objectives.SingleOrDefault()?.Condition is not
                { Type: "CheckQuestSubmitItem", SubmitId: "submit_006_rubbishKing_1" }) return;

        // The original hidden collection branches award these exact finds.
        // Older saves can reach the hand-in with completed box properties alone.
        if (Finds.Any(find => !HasCollectedFind(ctx, scene, find.Box, find.Branch, find.Item))) return;

        await CommitAsync(ctx, Finds.Select(find => find.Item));
    }

    private static bool HasCollectedFind(SessionContext ctx, SceneData scene, ulong box, string branch, string item) =>
        scene.InteractivesById.GetValueOrDefault(box)?.EntityDataIdKey == "int_trchest_garbageking_questlock" &&
        ctx.Interest.TryGetInteractiveBool(box, "is_collected", out bool collected) && collected &&
        ctx.Tables.Missions.GetQuest(Quest + branch)?.Objectives.SingleOrDefault()?.Condition is
            { Type: "CheckInteractiveBool", SceneId: Map, PropertyKey: "is_collected", TargetBool: true } condition &&
        condition.TargetId == (int)box &&
        ctx.Tables.Missions.GetQuest(Quest + branch + "_1") is { Hidden: true, RewardId: { Length: > 0 } reward } &&
        ctx.Tables.Rewards.TryGetValue(reward, out var definition) &&
        definition.ItemBundles is [{ Count: 1 } bundle] && bundle.Id == item && ctx.Tables.Items.ContainsKey(item);

    private static async Task SyncSecondHandInAsync(SessionContext ctx, SceneData scene)
    {
        var missions = ctx.Interest.Missions;
        if (SecondSubmissionsComplete(missions)) return;
        var tables = ctx.Tables;
        if (tables.Missions.GetQuest(SecondTalk)?.Objectives.SingleOrDefault()?.Condition is not
            { Type: "CheckTalkFinish", DialogId: SecondDialog }) return;

        foreach (var find in SecondFinds)
        {
            if (!HasCollectedFind(ctx, scene, find.Box, find.Branch, find.Item) ||
                tables.Missions.GetQuest(Quest + find.Branch + "_2") is not { Hidden: true } quest ||
                quest.Objectives.SingleOrDefault()?.Condition is not { Type: "CheckQuestSubmitItem" } condition ||
                condition.SubmitId != find.Submit || !tables.SubmitItems.TryGetValue(find.Submit, out var costs) ||
                costs is not [{ Count: 1 }] || costs[0].ItemId != find.Item) return;
        }

        var before = missions.ExportSave();
        var pending = SecondFinds.Where(find => missions.ActiveQuests.GetValueOrDefault(Quest + find.Branch + "_2")?.QuestState != 3).ToList();
        var update = missions.PrepareRuinsSecondHandIn(tables.Missions, pending.Select(find => Quest + find.Branch + "_2"),
            SessionContext.BuildRoleBaseInfo(ctx.Interest));
        await CommitAsync(ctx, pending.Select(find => find.Item), update, before);
    }

    private static async Task CommitAsync(SessionContext ctx, IEnumerable<string> items,
        MissionUpdateResult? update = null, MissionsSaveState? beforeMissions = null)
    {
        var player = ctx.Interest;
        var tables = ctx.Tables;
        var missing = items.Where(item => player.Inventory.GetTotalCount(item) == 0).ToList();
        bool missionsChanged = update?.HasAnyChange == true;
        if (missing.Count == 0 && !missionsChanged) return;

        var before = missing.Count > 0 ? DiagnosticJson.Clone(player.ExportInventorySave()) : null;
        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var grids = new List<ScdItemGrid>();
        foreach (var item in missing)
            player.Inventory.GrantToBagOrDepot(item, 1, tables, stackables, instances, grids);

        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new()
        {
            Inventory = before != null ? player.ExportInventorySave() : null,
            Missions = missionsChanged ? player.Missions.ExportSave() : null
        }))
        {
            if (before != null) player.Inventory.LoadFromSave(before, tables);
            if (missionsChanged && beforeMissions != null) player.Missions.LoadFromSave(beforeMissions, tables.Missions);
            return;
        }

        if (before != null)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                InventoryManager.BuildSyncModifyPacket(stackables: stackables, addedInsts: instances, isNew: true, bagGrids: grids));
        if (!missionsChanged) return;
        if (beforeMissions!.Quests.Any(q => q.QuestId == Ending && q.QuestState == 2))
        {
            await ctx.NotifyAsync(CmdId.ScSyncAllMission, player.Missions.BuildSyncMissionPacket(tables.Missions));
            return;
        }
        foreach (var state in update!.StateUpdates) await ctx.NotifyAsync(CmdId.ScQuestStateUpdate, state);
        foreach (var objectives in update.NotifyObjectiveUpdates) await ctx.NotifyAsync(CmdId.ScQuestObjectivesUpdate, objectives);
    }
}
