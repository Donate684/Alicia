using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class SurveyMap
{
    internal const int OfferId = 91001;
    internal const int Price = 1;
    internal const string RequiredMission = "mission_mai_e2m8";
    private const string Prefix = "alicia_survey_";

    internal static bool OwnsMark(string id) => id.StartsWith(Prefix, StringComparison.Ordinal);
    internal static bool Purchased(WalletSaveState wallet) => wallet.ExchangePurchases?.GetValueOrDefault(OfferId) > 0;
    internal static bool CanBuy(MissionManager missions) => missions.GetScriptMissionState(RequiredMission) == 3;

    internal static Dictionary<string, SceneMapMark> Build(SceneInterestManager player, TableAssetsLoader tables,
        LevelDataLoader levels)
    {
        var marks = new Dictionary<string, SceneMapMark>(StringComparer.Ordinal);
        if (!Purchased(player.Wallet)) return marks;

        foreach (var scene in levels.Scenes.Values.Where(scene => tables.CollectionMapIds.Contains(scene.SceneId)))
        foreach (var actor in scene.Interactives)
        {
            string prefab = actor.EntityDataIdKey;
            var kind = prefab switch
            {
                "int_collection_coin" or "int_collection_coin_puzzle" => ("ether", "mark_p_plant6_1"),
                "int_collection_moon" => ("sphere", "mark_p_plant2"),
                _ when SceneCollectibles.IsChest(prefab) => ("chest", "mark_wall"),
                _ => default
            };
            if (kind.Item1 == null || player.Collectibles.Contains(scene.SceneId, actor.LevelLogicId) ||
                player.TryGetInteractiveBool(scene.SceneId, actor.LevelLogicId, "is_collected", out bool collected) && collected)
                continue;
            Add(kind.Item1, kind.Item2, scene.SceneId, actor.LevelLogicId.ToString(System.Globalization.CultureInfo.InvariantCulture),
                new(actor.Position.X, actor.Position.Y, actor.Position.Z));
        }

        var deposits = tables.FactoryMineAnchors.ToLookup(anchor => anchor.Scene);
        var occupied = FactoryStatistics.CoveredDeposits(player.Inventory.FactoryNodes, tables, deposits);
        foreach (var deposit in tables.FactoryMineAnchors)
        {
            if (occupied.Contains((deposit.Scene, deposit.X, deposit.Y, deposit.Item)) ||
                levels.GetScene(deposit.Scene)?.FactoryRegions.FirstOrDefault(region => region.RegionId == deposit.Region) is not { } region)
                continue;
            string template = deposit.Item switch
            {
                "item_originium_ore" => "mark_p_mine1",
                "item_quartz_sand" => "mark_p_mine2",
                _ => "mark_p_mine3"
            };
            Add("mine", template, deposit.Scene, FormattableString.Invariant($"{deposit.X}_{deposit.Y}_{deposit.Item}"),
                MinePosition(region, deposit));
        }
        return marks;

        void Add(string kind, string template, string scene, string key, Vector position)
        {
            string id = $"{Prefix}{kind}_{scene}_{key}";
            marks.TryAdd(id, new() { MarkInstId = id, MarkInfoId = template, MarkState = 1, SceneName = scene, Position = position });
        }
    }

    internal static Vector MinePosition(LvFactoryRegion region, FactoryMineAnchor deposit)
    {
        var (sin, cos) = MathF.SinCos(region.Rotation.Y * (MathF.PI / 180));
        return new(region.Position.X + cos * deposit.X + sin * deposit.Y,
            region.Position.Y, region.Position.Z - sin * deposit.X + cos * deposit.Y);
    }

    internal static async Task SyncAsync(SessionContext ctx)
    {
        var player = ctx.Interest;
        if (!Purchased(player.Wallet)) return;
        var next = Build(player, ctx.Tables, ctx.LevelData);
        var changes = SideMissionMapMarks.Difference(player.PublishedSurveyMapMarks, next);
        if (changes.ChangedList.Count == 0 && changes.DeletedInstIdList.Count == 0) return;
        await ctx.NotifyAsync(CmdId.ScSceneMapMarkModify, changes);
        player.PublishedSurveyMapMarks = next;
    }
}
