using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    // Counts and prefab lists from the original mission_gpl_e2m3/e2m4 managed references.
    private static int? EndgameObjectiveTarget(ConditionDefinition condition) => (condition.Type, condition.ConditionId) switch
    {
        ("CheckSceneCollectionNum", "96a19ccd") => 20,
        ("CheckSceneCollectionNum", "bba96717") => 128,
        ("CheckSceneCollectionNum", "72c1d640") => 126,
        ("CheckInPowerMinerCount", "abd2b3fd") => 84,
        ("CheckTmpShopAlreadyBuyCount", "8c813ebb") => 11,
        _ => null
    };

    internal async Task<MissionUpdateResult> SyncEndgameProgressAsync(SessionContext ctx, RoleBaseInfo role)
    {
        if (!IsQuestProcessing("mission_gpl_e2m2_q#0") && !IsQuestProcessing("mission_gpl_e2m3_q#0") &&
            !IsQuestProcessing("mission_gpl_e2m4_q#0") && !IsQuestProcessing("mission_gpl_e2m5_q#0")) return new();

        var player = ctx.Interest;
        var catalog = ctx.Tables.Missions;
        var previous = ExportSave();
        var result = EvaluateEndgameProgress(ctx, role);
        result.AbsorbChild(EvaluateMatchingConditions(catalog, role, condition =>
            IsEndgameFinalCondition(condition) && condition.TargetMissionId is { } mission && GetScriptMissionState(mission) == 3
                ? 1 : null));
        if (result.CompletedRewardIds.Count == 0) return result;

        var previousInventory = DiagnosticJson.Clone(player.ExportInventorySave());
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        foreach (string id in result.CompletedRewardIds)
        {
            if (ctx.Tables.Rewards.TryGetValue(id, out var reward))
                foreach (var item in reward.ItemBundles)
                    player.Inventory.GrantToBagOrDepot(item.Id, item.Count, ctx.Tables, stacks, instances, bag);
        }
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { Missions = ExportSave(), Inventory = player.ExportInventorySave() }))
        {
            LoadFromSave(previous, catalog);
            player.Inventory.LoadFromSave(previousInventory, ctx.Tables);
            return new();
        }
        result.CompletedRewardIds.Clear();
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            player.Inventory.BuildSyncModifyPacket(stackables: stacks, addedInsts: instances, isNew: true, bagGrids: bag));
        await RewardWallet.SettleAsync(ctx);
        return result;
    }

    private MissionUpdateResult EvaluateEndgameProgress(SessionContext ctx, RoleBaseInfo role)
    {
        bool exploration = IsQuestProcessing("mission_gpl_e2m3_q#0");
        bool exchange = IsQuestProcessing("mission_gpl_e2m4_q#0");
        bool rifts = IsQuestProcessing("mission_gpl_e2m2_q#0");
        if (!exploration && !exchange && !rifts) return new();

        var player = ctx.Interest;
        int moons = 0, etherites = 0, chests = 0, miners = 0, purchases = 0;
        if (exploration)
        {
            foreach (var scene in ctx.LevelData.Scenes.Values.Where(scene =>
                ctx.Tables.CollectionMapIds.Contains(scene.SceneId) || scene.SceneId.StartsWith("map01_dg", StringComparison.Ordinal)))
            {
                moons += player.Collectibles.CountPrefab(scene, "int_collection_moon");
                etherites += player.Collectibles.CountPrefab(scene, "int_collection_coin") +
                    player.Collectibles.CountPrefab(scene, "int_collection_coin_puzzle");
                chests += SceneCollectibles.CountChestPrefab(player, scene, "int_trchest_common_low") +
                    SceneCollectibles.CountChestPrefab(player, scene, "int_trchest_common_normal") +
                    SceneCollectibles.CountChestPrefab(player, scene, "int_trchest_common_high");
            }
            var nodes = player.Inventory.FactoryNodes;
            var power = FactoryPowerGraph.Evaluate(nodes, player.Inventory.FactoryConnections, ctx.Tables);
            miners = FactoryStatistics.CountCoveredDeposits(
                nodes.Where(node => !node.Disabled && power.PoweredNodes.Contains(node.NodeId)), ctx.Tables,
                ctx.Tables.FactoryMineAnchors.ToLookup(anchor => anchor.Scene));
        }
        if (exchange)
            purchases = ctx.Tables.ExchangeOffers.Values.Sum(offer =>
                Math.Clamp(player.Wallet.ExchangePurchases?.GetValueOrDefault(offer.Id) ?? 0, 0, offer.AvailCount));

        return EvaluateMatchingConditions(ctx.Tables.Missions, role, condition =>
        {
            if (EndgameObjectiveTarget(condition) is int target)
            {
                int count = condition.ConditionId switch
                {
                    "96a19ccd" => moons,
                    "bba96717" => etherites,
                    "72c1d640" => chests,
                    "abd2b3fd" => miners,
                    _ => purchases
                };
                return Math.Min(count, target);
            }
            string? dungeon = EndgameDungeon(condition);
            return dungeon != null && player.Dungeons.PassedDungeonIds.Contains(dungeon) ? 1 : null;
        });
    }

    private static string? EndgameDungeon(ConditionDefinition condition) =>
        (condition.ConditionId, condition.SceneId, condition.ScriptId, condition.PropertyKey) switch
        {
            ("28b6004c", "map01_dg009", 110000, "isLevelFinish") => "dung01_challenge02",
            ("974a5f80", "map01_dg009", 100000, "isLevelComplete") => "dung01_challenge01",
            ("d3bde0d2", "map01_dg010", 16, "isLevelComplete") => "dung01_challenge03",
            _ => null
        };

    private static bool IsEndgameFinalCondition(ConditionDefinition condition) => condition is
        { Type: "CheckMissionState", TargetInt: 3, ConditionId: "034db960" or "eeb015bf" or "2f86b359" };
}
