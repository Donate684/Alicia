using System.Globalization;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SurveyMapTests
{
    [Fact]
    public async Task PurchaseRequiresFinalMissionAndRestoresMarkersAfterReconnect()
    {
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        var tables = transport.Tables;
        tables.LoadFromAssets();
        var levels = transport.LevelData;
        levels.LoadFromAssets();
        using var directory = new TemporarySaveRoot();
        using var isolation = PlayerSaveManager.UseIsolatedRoot(directory.Path);
        var player = new SceneInterestManager { IsAuthenticated = true, Uid = "survey" };
        player.Wallet.Diamond = 2;
        var exchange = new ExchangeHandler(new CharacterProgressionHandler(transport));
        using var request = new MemoryStream();
        Serializer.Serialize(request, new CsBlocShopBuy
        {
            ShopId = TableAssetsLoader.TechnicalTestExchangeId, PosId = SurveyMap.OfferId, Count = 1
        });
        using var output = new MemoryStream();
        var ctx = new SessionContext(output, player, transport);
        var head = new CsHead { UpSeqId = 100 };

        Assert.DoesNotContain(SurveyMap.OfferId, Stock());
        await exchange.BuyAsync(ctx, request.ToArray(), head);
        Assert.Equal(2, player.Wallet.Diamond);
        Assert.Empty(SurveyMap.Build(player, tables, levels));

        player.Missions.LoadFromSave(new()
        {
            Missions = [new() { MissionId = SurveyMap.RequiredMission, MissionState = 3 }]
        }, tables.Missions);
        Assert.Equal(0, Stock()[SurveyMap.OfferId]);
        await exchange.BuyAsync(ctx, request.ToArray(), head);
        Assert.Equal(1, player.Wallet.Diamond);
        Assert.Equal(1, Stock()[SurveyMap.OfferId]);
        Assert.DoesNotContain(SurveyMap.OfferId, tables.ExchangeOffers.Keys);
        Assert.Equal(11, tables.ExchangeOffers.Values.Sum(offer => offer.AvailCount));
        await exchange.BuyAsync(ctx, request.ToArray(), head);
        Assert.Equal(1, player.Wallet.Diamond);

        var wallet = PlayerSaveManager.LoadWallet(player.Uid);
        Assert.True(SurveyMap.Purchased(wallet));
        Assert.Equal(1, wallet.Diamond);
        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves(player.Uid, WorldSaveState.CreateNewStarter(), new(), new(), new(), tables, wallet);
        var initial = SurveyMap.Build(reloaded, tables, levels);
        Assert.Equal(player.PublishedSurveyMapMarks.Keys.Order(), initial.Keys.Order());
        Assert.Contains(initial.Keys, id => id.StartsWith("alicia_survey_sphere_", StringComparison.Ordinal));
        Assert.Contains(initial.Keys, id => id.StartsWith("alicia_survey_chest_", StringComparison.Ordinal));
        Assert.Contains(initial.Keys, id => id.StartsWith("alicia_survey_mine_", StringComparison.Ordinal));
        var item = initial.Values.First(mark => mark.MarkInstId.StartsWith("alicia_survey_ether_", StringComparison.Ordinal));
        ulong entity = ulong.Parse(item.MarkInstId.Split('_')[^1], CultureInfo.InvariantCulture);
        reloaded.Collectibles.Load(reloaded.Collectibles.WithPickup(item.SceneName, entity));

        var chest = initial.Values.First(mark => mark.MarkInstId.StartsWith("alicia_survey_chest_", StringComparison.Ordinal) &&
            mark.SceneName == item.SceneName);
        reloaded.TransitionToScene(item.SceneName, 21, new(), new());
        reloaded.UpdateInteractiveProperties(ulong.Parse(chest.MarkInstId.Split('_')[^1], CultureInfo.InvariantCulture),
            new Dictionary<string, DynamicParameter> { ["is_collected"] = new() { ValueBoolList = [true] } });

        var deposit = tables.FactoryMineAnchors.First();
        var region = levels.GetScene(deposit.Scene)!.FactoryRegions.Single(r => r.RegionId == deposit.Region);
        var position = SurveyMap.MinePosition(region, deposit);
        Assert.InRange(position.X, 152, 153);
        Assert.InRange(position.Z, 128, 129);
        var mine = initial.Values.Single(mark => mark.SceneName == deposit.Scene &&
            mark.MarkInstId == $"alicia_survey_mine_{deposit.Scene}_{deposit.X}_{deposit.Y}_{deposit.Item}");
        var template = tables.FactoryMiners.First(m => m.Value.Mineable.Contains(deposit.Item)).Key;
        var footprint = FactoryGeometry.Footprint(0, 0, 0, tables.FactoryBuildings[template].Range!);
        reloaded.Inventory.FactoryNodes.Add(new()
        {
            TemplateId = template, SceneName = deposit.Scene, Disabled = true,
            GridX = deposit.X - (int)footprint.Left, GridY = deposit.Y - (int)footprint.Bottom
        });
        var pending = SurveyMap.Build(reloaded, tables, levels);
        var difference = SideMissionMapMarks.Difference(initial, pending);
        Assert.Contains(item.MarkInstId, difference.DeletedInstIdList);
        Assert.Contains(chest.MarkInstId, difference.DeletedInstIdList);
        Assert.Contains(mine.MarkInstId, difference.DeletedInstIdList);
        reloaded.Inventory.FactoryNodes.Clear();
        Assert.Contains(mine.MarkInstId, SurveyMap.Build(reloaded, tables, levels).Keys);

        Dictionary<int, int> Stock() => ExchangeHandler.BuildShopSync(tables, player.Wallet, missions: player.Missions)
            .Shops.Single(shop => shop.ShopId == TableAssetsLoader.TechnicalTestExchangeId).AlreadySellCount;
    }

    private sealed class TemporarySaveRoot : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("alicia-survey-");
        internal string Path => _directory.FullName;
        public void Dispose() => _directory.Delete(true);
    }
}
