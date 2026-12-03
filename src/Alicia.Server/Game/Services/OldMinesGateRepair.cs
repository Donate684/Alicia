using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal static class OldMinesGateRepair
{
    private const string Scene = "map01_lv006";
    private const ulong Panel = 10020;
    private const string Battery = "item_quest_e2m6_battery";
    internal const string SubmitId = "submit_006_1";
    internal const string Board = "item_quest_e2m6_fixboard";
    internal const string SubmitSuccess = "submit_success";
    private const string RepairEnabled = "lock_dialog_id";
    private const string RepairQuest = "mission_mai_e2m6_q#a32515";

    public static bool Matches(string scene, LvInteractive? panel) =>
        scene == Scene && panel is
        {
            LevelLogicId: Panel, BelongLevelScriptId: 10000, EntityDataIdKey: "int_fixable_door"
        };

    public static async Task SyncAsync(SessionContext ctx, SceneData? scene, bool consumeBatteries = false)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != Scene || player.CurrentScene != Scene ||
            !player.Missions.IsQuestProcessing(RepairQuest) ||
            !scene.InteractivesById.TryGetValue(Panel, out var panel) || !Matches(Scene, panel) ||
            !player.IsEntityVisible(Panel) || player.IsEntityDead(Panel)) return;

        if (IsTrue(Panel, RepairEnabled))
        {
            // Older builds durably consumed the ORIC and wrote is_broken=false,
            // but omitted the success property that ends the native animation.
            if (!IsTrue(Panel, SubmitSuccess) && player.Inventory.GetTotalCount(Board) == 0 &&
                player.TryGetInteractiveBool(Panel, "is_broken", out bool broken) && !broken &&
                !IsTrue(10012, "is_opened") && IsTrue(30454, "is_collected") && IsTrue(30455, "is_collected"))
            {
                var before = player.SnapshotInteractiveProperties(Panel);
                var paid = new Dictionary<string, DynamicParameter> { [SubmitSuccess] = SuccessValue() };
                player.UpdateInteractiveProperties(Panel, paid);
                if (PlayerSaveManager.TrySaveWorld(player.Uid, player.ExportWorldSave()))
                {
                    await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                    {
                        SceneName = Scene, Id = Panel, Properties = paid, ClientOperate = false
                    });
                }
                else
                {
                    player.RestoreInteractiveProperties(Panel, before);
                }
            }
            return;
        }

        long count = player.Inventory.GetTotalCount(Battery);
        bool spend = consumeBatteries && count >= 2;
        // The earlier server saved the debit without the panel flag. Both one-time
        // chest receipts and the post-dialog quest distinguish that saved state.
        if (!spend && (count != 0 || !IsTrue(30454, "is_collected") || !IsTrue(30455, "is_collected"))) return;

        var beforeInventory = spend ? DiagnosticJson.Clone(player.ExportInventorySave()) : null;
        var beforePanel = player.SnapshotInteractiveProperties(Panel);
        var depots = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var grids = new List<ScdItemGrid>();
        var removed = new List<int>();
        if (spend)
            player.Inventory.ConsumeAcrossBagAndDepots([(Battery, 2)], depots, grids, removed);

        // Native int_fixable_door nodes 4/11/13 select StartMainCharFix after
        // battery use when this bool is true. The repair still takes Backup ORIC.
        var delta = new Dictionary<string, DynamicParameter>
        {
            [RepairEnabled] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        player.UpdateInteractiveProperties(Panel, delta);
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new PlayerSaveBatch
            {
                Inventory = spend ? player.ExportInventorySave() : null,
                World = player.ExportWorldSave()
            }))
        {
            if (beforeInventory != null)
                player.Inventory.LoadFromSave(beforeInventory, ctx.Tables);
            player.RestoreInteractiveProperties(Panel, beforePanel);
            return;
        }

        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = Scene, Id = Panel, Properties = delta, ClientOperate = false
        });
        if (spend)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                player.Inventory.BuildSyncModifyPacket(stackables: depots, bagGrids: grids, delBagGrids: removed));

        bool IsTrue(ulong actor, string key) =>
            player.TryGetInteractiveBool(actor, key, out bool value) && value;
    }

    internal static bool CanSubmit(SceneInterestManager player) =>
        player.Missions.IsQuestProcessing(RepairQuest) && player.IsEntityVisible(Panel) && !player.IsEntityDead(Panel) &&
        player.TryGetInteractiveBool(Panel, RepairEnabled, out bool enabled) && enabled;

    internal static DynamicParameter SuccessValue() =>
        new() { ValueType = 1, RealType = 1, ValueBoolList = [true] };
}
