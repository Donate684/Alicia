using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class SceneCollectibleTests
{
    private const string Hub = "map01_lv001";
    private const string Manifest = "item_collection_instance";
    private const string Ether = SceneCollectibles.EtherItem;

    [Fact]
    public async Task AuthoredPickupsSyncAbsoluteCountsAndSurviveReload()
    {
        using var session = new Session();
        var scene = session.Transport.LevelData.GetScene(Hub)!;
        var coin = scene.InteractivesById[70757];
        var another = scene.InteractivesById[70373];
        var puzzle = scene.InteractivesById[70776];
        var moon = scene.Interactives.First(x => x.EntityDataIdKey == "int_collection_moon");

        session.LoadNear(coin);
        Assert.DoesNotContain(await session.PickUp(coin, "activate"), x => x.Id == CmdId.ScSceneCollectionModify);
        Assert.DoesNotContain(await session.PickUp(coin, scene: "map01_lv006"), x => x.Id == CmdId.ScSceneCollectionModify);
        using (session.FailWrites())
            Assert.DoesNotContain(await session.PickUp(coin), x => x.Id == CmdId.ScSceneCollectionModify);
        Assert.True(session.Player.IsEntityVisible(coin.LevelLogicId));
        Assert.Equal(0, session.Player.Inventory.GetTotalCount(Ether));

        await ExpectPickup(coin, 1);
        Assert.DoesNotContain(await session.PickUp(coin), x => x.Id == CmdId.ScSceneCollectionModify);
        session.LoadNear(another, fromSave: true);
        await ExpectPickup(another, 2);
        session.LoadNear(puzzle, fromSave: true);
        await ExpectPickup(puzzle, 1);
        session.LoadNear(moon, fromSave: true);
        await ExpectPickup(moon, 1);
        Assert.Equal(3, session.Player.Inventory.GetTotalCount(Ether));
        Assert.Equal(1, session.Player.Inventory.GetTotalCount(Manifest));

        session.LoadNear(coin, fromSave: true);
        Assert.False(session.Player.IsEntityVisible(coin.LevelLogicId));
        var loaded = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Hub });
        var sync = Read<ScSceneCollectionSync>(Assert.Single(loaded, x => x.Id == CmdId.ScSceneCollectionSync).Body);
        Assert.Equal(2, sync.CollectionList.Single(x => x.PrefabId == coin.EntityDataIdKey).Count);
        Assert.Equal(1, sync.CollectionList.Single(x => x.PrefabId == puzzle.EntityDataIdKey).Count);
        Assert.Equal(1, sync.CollectionList.Single(x => x.PrefabId == moon.EntityDataIdKey).Count);
        var hubQuota = session.FactoryContext().Regions.SelectMany(region => region.Scenes)
            .Single(factoryScene => factoryScene.Name == Hub).Bandwidth!;
        Assert.Equal((60, 12), (hubQuota.Max, hubQuota.SpMax));

        async Task ExpectPickup(LvInteractive actor, int count)
        {
            var result = await session.PickUp(actor);
            var change = Read<ScSceneCollectionModify>(Assert.Single(result, x => x.Id == CmdId.ScSceneCollectionModify).Body);
            Assert.Equal((Hub, actor.EntityDataIdKey, count), (change.SceneName, change.PrefabId, change.Count));
            Assert.Contains(result, x => x.Id == CmdId.ScItemBagSyncModify);
            Assert.Contains(result, x => x.Id == CmdId.ScObjectLeaveView);
            if (actor == moon)
            {
                var quotaFrame = Assert.Single(result, x => x.Id == CmdId.ScFactoryModifyRegionScene);
                var quota = Read<ScFactoryModifyRegionScene>(quotaFrame.Body);
                Assert.Equal((Hub, 60, 12), (quota.SceneName, quota.Bandwidth!.Max, quota.Bandwidth.SpMax));
                Assert.True(result.IndexOf(quotaFrame) < result.FindIndex(frame => frame.Id == CmdId.ScSceneCollectionModify));
            }
            else
            {
                Assert.DoesNotContain(result, x => x.Id == CmdId.ScFactoryModifyRegionScene);
            }
        }
    }

    [Theory]
    [InlineData("map01_lv001", "areaId101", 50, 12, 50, 12)]
    [InlineData("map01_lv002", "areaId201", 50, 12, 50, 12)]
    [InlineData("map01_lv003", "areaId301", 0, 0, 70, 12)]
    [InlineData("map01_lv005", "areaId501", 0, 0, 50, 12)]
    [InlineData("map01_lv006", "areaId601", 0, 0, 50, 6)]
    [InlineData("map01_lv006", "areaId602", 0, 0, 50, 6)]
    [InlineData("map01_lv006", "areaId601,areaId602", 0, 0, 100, 12)]
    public void FactoryQuota_UsesStartingAllowanceOwnAreasAndCollectedMoon(string sceneName, string areaIds,
        int startingBandwidth, int startingPoles, int bandwidth, int poles)
    {
        using var session = new Session();
        var data = session.Transport.LevelData.GetScene(sceneName)!;
        var moon = data.Interactives.First(x => x.EntityDataIdKey == "int_collection_moon");
        var nodes = new[]
        {
            new SavedFactoryNode { NodeId = 50, SceneName = sceneName, TemplateId = "power_pole_2", GridX = 19, GridY = -34, Direction = 3 },
            new SavedFactoryNode { NodeId = 51, SceneName = sceneName, TemplateId = "power_pole_2", GridX = -75, GridY = 100, Direction = 3 }
        };

        var locked = session.FactoryCapacity(sceneName, nodes);
        Assert.Equal((startingBandwidth, startingPoles), (locked.Max, locked.SpMax));
        session.Player.UnlockedSceneAreas.UnionWith(areaIds.Split(',', StringSplitOptions.RemoveEmptyEntries));
        var opened = session.FactoryCapacity(sceneName, nodes);
        Assert.Equal((bandwidth, poles), (opened.Max, opened.SpMax));
        Assert.Equal(sceneName == Hub ? 1 : 2, opened.Current);

        var pickups = session.Player.Collectibles.WithPickup(sceneName, moon.LevelLogicId);
        session.Player.Collectibles.Load(pickups);
        var bonus = session.FactoryCapacity(sceneName, nodes);
        Assert.Equal((bandwidth + 10, poles), (bonus.Max, bonus.SpMax));
    }

    [Fact]
    public async Task EtherSubmissionCarriesPartialProgressAndPaysEachTierOnce()
    {
        using var session = new Session();
        var coin = session.Transport.LevelData.GetScene(Hub)!.InteractivesById[70757];
        session.LoadNear(coin);
        await session.PickUp(coin);
        Assert.Equal(1, session.Player.Inventory.MissionItems.GetValueOrDefault(Ether));
        using (session.FailWrites())
            Assert.Equal((1, 0), await Submit());
        Assert.Equal(1, session.Player.Inventory.GetTotalCount(Ether));
        Assert.Equal((1, 1), await Submit());
        Assert.Equal((1, 1), await Submit());
        Assert.Equal(20, session.Player.Inventory.BagGridLimit);

        var world = PlayerSaveManager.LoadWorld(session.Player.Uid, out _);
        var inventory = PlayerSaveManager.LoadInventory(session.Player.Uid);
        inventory.MissionItems[Ether] = 140;
        inventory.MissionItems[Manifest] = 3;
        session.Load(world, inventory);
        Assert.Equal((11, 0), await Submit());
        Assert.Equal(30, session.Player.Inventory.BagGridLimit);
        Assert.Equal(13, session.Player.Inventory.GetTotalCount(Ether));
        Assert.Equal(3, session.Player.Inventory.GetTotalCount(Manifest));
        long rewards = session.Transport.Tables.Ether.EtherSubmitTable.Values
            .SelectMany(stage => session.Transport.Tables.Rewards[stage.RewardId].ItemBundles)
            .Where(item => item.Id == "item_diamond").Sum(item => item.Count);
        Assert.Equal(rewards, session.Player.Wallet.Diamond);
        Assert.Equal(0, session.Player.Inventory.GetTotalCount("item_diamond"));
        Assert.Equal(0, session.Player.Inventory.GetTotalCount("item_grid"));
        Assert.Equal((11, 0), await Submit());
        Assert.Equal(rewards, session.Player.Wallet.Diamond);

        async Task<(int Level, int Count)> Submit()
        {
            var frames = await session.Dispatch(CmdId.CsSceneSubmitEther, new CsSceneSubmitEther());
            var response = Assert.Single(frames, x => x.Id == CmdId.ScSceneSubmitEther);
            Assert.Equal(37UL, response.Sequence);
            var result = Read<ScSceneSubmitEther>(response.Body);
            return (result.Level, result.Count);
        }
    }

    [Fact]
    public async Task EtherBagReward_UnlocksAndSyncsOneSlotOnlyAfterCommittedTier()
    {
        using var session = new Session();
        var tables = session.Transport.Tables;
        session.Load(new() { SceneName = Hub }, new()
        {
            MissionItems = new() { [Ether] = 2 },
            BagGrids = [new() { GridIndex = 0, Id = "item_originium_ore", Count = 1 }]
        });
        var bag = session.Player.Inventory;
        Assert.Equal(20, bag.BuildFullBagSync(tables).Bag!.GridLimit);
        bag.MoveInBag(0, 20, tables, [], []);
        Assert.True(bag.BagGrids.ContainsKey(0));

        using (session.FailWrites())
        {
            var rejected = await session.Dispatch(CmdId.CsSceneSubmitEther, new CsSceneSubmitEther());
            Assert.DoesNotContain(rejected, f => f.Id == CmdId.ScItemBagSyncModify);
            Assert.Equal(20, bag.BagGridLimit);
            Assert.Equal(2, bag.GetTotalCount(Ether));
        }

        var accepted = await session.Dispatch(CmdId.CsSceneSubmitEther, new CsSceneSubmitEther());
        var delta = Read<ScItemBagSyncModify>(Assert.Single(accepted, f => f.Id == CmdId.ScItemBagSyncModify).Body);
        Assert.Equal(21, delta.Bag!.GridLimit);
        var sync = Read<ScItemBagSync>(Assert.Single(accepted, f => f.Id == CmdId.ScItemBagSync).Body);
        Assert.Equal(21, sync.Bag!.GridLimit);
        Assert.DoesNotContain("item_grid", sync.FactoryDepot!.StackableItems.Keys);
        var wallet = Read<ScSyncWallet>(Assert.Single(accepted, f => f.Id == CmdId.ScSyncWallet).Body);
        Assert.Equal(200, Assert.Single(wallet.MoneyList, item => item.Id == "item_gold").Amount);
        Assert.Equal(5, Assert.Single(wallet.MoneyList, item => item.Id == "item_diamond").Amount);
        Assert.Equal(CmdId.ScSceneSubmitEther, accepted[^1].Id);
        Assert.Equal(21, PlayerSaveManager.LoadInventory(session.Player.Uid).BagSlotLimit);
        bag.MoveInBag(0, 20, tables, [], []);
        Assert.True(bag.BagGrids.ContainsKey(20));
        var repeated = await session.Dispatch(CmdId.CsSceneSubmitEther, new CsSceneSubmitEther());
        Assert.DoesNotContain(repeated, f => f.Id is CmdId.ScItemBagSyncModify or CmdId.ScItemBagSync);
        Assert.Equal(21, bag.BagGridLimit);
    }

    [Fact]
    public void LegacyBag_LoadsEarnedSlotsAndPreservesPreviouslyOccupiedHighSlots()
    {
        using var session = new Session();
        var tables = session.Transport.Tables;
        var world = new WorldSaveState { SceneName = Hub, SceneCollectibles = new([], 4, 0) };
        session.Load(world, new());
        Assert.Equal(23, session.Player.Inventory.BuildFullBagSync(tables).Bag!.GridLimit);

        session.Load(world, new() { BagGrids = [new() { GridIndex = 27, Id = "item_originium_ore", Count = 1 }] });
        var bag = session.Player.Inventory;
        Assert.Equal(28, bag.BagGridLimit);
        Assert.True(bag.BagGrids.ContainsKey(27));
        bag.MoveInBag(27, 0, tables, [], []);
        Assert.True(bag.BagGrids.ContainsKey(0));
        session.Load(world, bag.ExportSave());
        Assert.Equal(28, session.Player.Inventory.BuildFullBagSync(tables).Bag!.GridLimit);
        Assert.Equal(28, session.Player.Inventory.BuildSyncModifyPacket(delBagGrids: [27]).Bag!.GridLimit);
    }

    [Fact]
    public void StorageRewards_MigrateToWalletOnceAndPreserveBagAndBlueprintUnlocks()
    {
        using var session = new Session();
        const string blueprint = "item_bp_handwork_equip_1";
        var tables = session.Transport.Tables;
        session.Load(new() { SceneName = Hub, SceneCollectibles = new([], 4, 0) }, new()
        {
            FactoryItems = new() { [RewardWallet.Gold] = 3718, [RewardWallet.Diamond] = 20,
                [SceneCollectibles.BagSlotReward] = 3, [blueprint] = 1 }
        });
        var player = session.Player;
        player.Wallet.Gold = 100;
        Assert.True(player.Inventory.ReconcileStorageRewards(tables));
        using (session.FailWrites())
            Assert.False(RewardWallet.Settle(player));
        Assert.Equal(100, player.Wallet.Gold);
        Assert.Equal(3718, player.Inventory.GetTotalCount(RewardWallet.Gold));

        Assert.True(RewardWallet.Settle(player));
        Assert.Equal(3818, player.Wallet.Gold);
        Assert.Equal(20, player.Wallet.Diamond);
        Assert.False(RewardWallet.Settle(player));
        var saved = PlayerSaveManager.LoadInventory(player.Uid);
        Assert.Empty(saved.FactoryItems);
        Assert.Equal(1, saved.SpecialItems[blueprint]);
        Assert.Equal(23, saved.BagSlotLimit);
        Assert.True(PlayerSaveManager.TryLoadProfile(player.Uid, out var profile, out _));
        Assert.Equal(3818, profile!.Wallet.Gold);
        Assert.Equal(20, profile.Wallet.Diamond);
        Assert.Contains("handwork_unit_05_2", player.Inventory.UnlockOwnedBlueprintFormulas(tables));
    }

    [Fact]
    public async Task CommonChestsSyncPerPrefabCountsAndIgnoreNonCollectionChests()
    {
        using var session = new Session();
        var hub = session.Transport.LevelData.GetScene(Hub)!;
        var lows = hub.Interactives.Where(x => x.EntityDataIdKey == "int_trchest_common_low" && !x.DefaultHide).Take(2).ToList();
        var normal = hub.Interactives.First(x => x.EntityDataIdKey == "int_trchest_common_normal" && !x.DefaultHide);
        var high = hub.Interactives.First(x => x.EntityDataIdKey == "int_trchest_common_high" && !x.DefaultHide);
        var questChest = hub.Interactives.First(x => x.EntityDataIdKey == "int_trchest_common_quest");
        var dungeon = session.Transport.LevelData.GetScene("map01_dg004")!;
        var dungeonChest = dungeon.Interactives.First(x => x.EntityDataIdKey == "int_trchest_common_high" && !x.DefaultHide);
        bool hasSave = false;

        session.LoadNear(lows[0], fromSave: false);
        using (session.FailWrites())
            Assert.DoesNotContain(await session.PickUp(lows[0], "default"), x => x.Id is CmdId.ScSceneCollectionModify or CmdId.ScSceneCollectionSync);
        await ExpectChestOpen(lows[0], 1);
        Assert.DoesNotContain(await session.PickUp(lows[0], "default"), x => x.Id is CmdId.ScSceneCollectionModify or CmdId.ScSceneCollectionSync);
        await ExpectChestOpen(lows[1], 2);
        await ExpectChestOpen(normal, 1);
        await ExpectChestOpen(high, 1);

        session.LoadNear(questChest, fromSave: true);
        var questResult = await session.PickUp(questChest, "open");
        Assert.DoesNotContain(questResult, x => x.Id is CmdId.ScSceneCollectionModify or CmdId.ScSceneCollectionSync);

        session.LoadNear(dungeonChest, fromSave: true, sceneName: dungeon.SceneId);
        var dungeonResult = await session.PickUp(dungeonChest, "default", dungeon.SceneId);
        Assert.DoesNotContain(dungeonResult, x => x.Id is CmdId.ScSceneCollectionModify or CmdId.ScSceneCollectionSync);

        // Pick up ground loot from one chest so it becomes hidden, while leaving others pending.
        var lootedPos = lows[0].Position;
        session.LoadNear(lows[0], fromSave: true);
        var nearby = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Hub });
        var chestLoot = nearby.Where(frame => frame.Id == CmdId.ScObjectEnterView)
            .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList)
            .Where(actor => actor.Properties.ContainsKey("item_id") &&
                actor.CommonInfo!.TemplateId.StartsWith("int_drop_", StringComparison.Ordinal) &&
                actor.CommonInfo.Position is { } pos && pos.X == lootedPos.X && pos.Y == lootedPos.Y && pos.Z == lootedPos.Z);
        foreach (var reward in chestLoot)
            await session.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
                { SceneName = Hub, Id = reward.CommonInfo!.Id, EventName = "pick_normal" });
        Assert.False(session.Player.IsEntityVisible(lows[0].LevelLogicId));

        // Reload in another scene and verify ScSceneCollectionSync includes all Hub chests across variants.
        var other = session.Transport.LevelData.GetScene("map01_lv002")!.Interactives.First(x => x.EntityDataIdKey == "int_trchest_common_normal");
        session.LoadNear(other, fromSave: true, sceneName: "map01_lv002");
        var loaded = await session.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv002" });
        var sync = Read<ScSceneCollectionSync>(Assert.Single(loaded, x => x.Id == CmdId.ScSceneCollectionSync).Body);
        Assert.Equal(2, sync.CollectionList.Single(x => x.SceneName == Hub && x.PrefabId == "int_trchest_common_low").Count);
        Assert.Equal(1, sync.CollectionList.Single(x => x.SceneName == Hub && x.PrefabId == "int_trchest_common_normal").Count);
        Assert.Equal(1, sync.CollectionList.Single(x => x.SceneName == Hub && x.PrefabId == "int_trchest_common_high").Count);
        Assert.DoesNotContain(sync.CollectionList, x => x.SceneName == dungeon.SceneId || x.PrefabId == "int_trchest_common_quest");

        async Task ExpectChestOpen(LvInteractive chest, int expectedCount)
        {
            session.LoadNear(chest, fromSave: hasSave);
            var frames = await session.PickUp(chest, "default");
            hasSave = true;
            Assert.DoesNotContain(frames, x => x.Id == CmdId.ScSceneCollectionSync);
            var change = Read<ScSceneCollectionModify>(Assert.Single(frames, x => x.Id == CmdId.ScSceneCollectionModify).Body);
            Assert.Equal((Hub, chest.EntityDataIdKey, expectedCount), (change.SceneName, change.PrefabId, change.Count));
        }
    }

    private static T Read<T>(byte[] data) => Serializer.Deserialize<T>(data.AsSpan());

    private sealed class Session : IDisposable
    {
        private readonly GameServer _server = new();
        private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("alicia-collectibles-");
        private readonly IDisposable _isolation;
        internal IServerTransport Transport => _server;
        internal SceneInterestManager Player { get; } = new() { Uid = "collectibles-test", IsAuthenticated = true };
        internal ScdFactorySyncSceneBandwidth FactoryCapacity(string scene, IEnumerable<SavedFactoryNode> nodes) =>
            new FactorySceneCapacity(_server).BuildCapacity(Player, scene, nodes);
        internal ScFactorySyncContext FactoryContext() => _server.FactorySync.BuildClientBootstrapContext(Player);

        internal Session()
        {
            _isolation = PlayerSaveManager.UseIsolatedRoot(_root.FullName);
            Transport.Tables.LoadFromAssets();
            Transport.LevelData.LoadFromAssets();
        }

        internal IDisposable FailWrites()
        {
            string blocked = Path.Combine(_root.FullName, "blocked");
            File.WriteAllText(blocked, string.Empty);
            return PlayerSaveManager.UseIsolatedRoot(blocked);
        }

        internal void LoadNear(LvInteractive actor, bool fromSave = false, string sceneName = Hub)
        {
            WorldSaveState world = fromSave ? PlayerSaveManager.LoadWorld(Player.Uid, out _) : new();
            world.SceneName = sceneName;
            world.PosX = actor.Position.X;
            world.PosY = actor.Position.Y;
            world.PosZ = actor.Position.Z;
            Load(world, fromSave ? PlayerSaveManager.LoadInventory(Player.Uid) : new());
        }

        internal void Load(WorldSaveState world, InventorySaveState inventory)
        {
            Player.LoadSaves(Player.Uid, world, inventory, new(), new(), Transport.Tables);
            Player.InitializeScene(Transport.LevelData.GetScene(world.SceneName), world.SceneName,
                Transport.Tables.GetSceneId(world.SceneName), Player.Position, new(), false);
        }

        internal Task<List<Frame>> PickUp(LvInteractive actor, string action = "interact", string scene = Hub) =>
            Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger
                { SceneName = scene, Id = actor.LevelLogicId, EventName = action });

        internal async Task<List<Frame>> Dispatch<T>(CmdId id, T packet)
        {
            using var request = new MemoryStream();
            Serializer.Serialize(request, packet);
            using var reply = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(_server, [reply, (int)id, request.ToArray(), new CsHead { UpSeqId = 37 },
                    Player.Uid, Player, CancellationToken.None])!;
            var frames = new List<Frame>();
            byte[] bytes = reply.ToArray();
            for (int offset = 0; offset < bytes.Length;)
            {
                int headerSize = bytes[offset], bodySize = bytes[offset + 1] | (bytes[offset + 2] << 8);
                int headerAt = offset + 3, bodyAt = headerAt + headerSize;
                var header = Serializer.Deserialize<CsHead>(bytes.AsSpan(headerAt, headerSize));
                frames.Add(new((CmdId)header.MsgId, header.UpSeqId, bytes[bodyAt..(bodyAt + bodySize)]));
                offset = bodyAt + bodySize;
            }
            return frames;
        }

        public void Dispose()
        {
            _server.Dispose();
            _isolation.Dispose();
            _root.Delete(recursive: true);
        }
    }

    private sealed record Frame(CmdId Id, ulong Sequence, byte[] Body);
}
