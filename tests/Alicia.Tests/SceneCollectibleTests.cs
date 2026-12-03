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

        async Task ExpectPickup(LvInteractive actor, int count)
        {
            var result = await session.PickUp(actor);
            var change = Read<ScSceneCollectionModify>(Assert.Single(result, x => x.Id == CmdId.ScSceneCollectionModify).Body);
            Assert.Equal((Hub, actor.EntityDataIdKey, count), (change.SceneName, change.PrefabId, change.Count));
            Assert.Contains(result, x => x.Id == CmdId.ScItemBagSyncModify);
            Assert.Contains(result, x => x.Id == CmdId.ScObjectLeaveView);
        }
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

        var world = PlayerSaveManager.LoadWorld(session.Player.Uid, out _);
        var inventory = PlayerSaveManager.LoadInventory(session.Player.Uid);
        inventory.MissionItems[Ether] = 140;
        inventory.MissionItems[Manifest] = 3;
        session.Load(world, inventory);
        Assert.Equal((11, 0), await Submit());
        Assert.Equal(13, session.Player.Inventory.GetTotalCount(Ether));
        Assert.Equal(3, session.Player.Inventory.GetTotalCount(Manifest));
        long rewards = session.Transport.Tables.Ether.EtherSubmitTable.Values
            .SelectMany(stage => session.Transport.Tables.Rewards[stage.RewardId].ItemBundles)
            .Where(item => item.Id == "item_diamond").Sum(item => item.Count);
        Assert.Equal(rewards, session.Player.Inventory.GetTotalCount("item_diamond"));
        Assert.Equal((11, 0), await Submit());
        Assert.Equal(rewards, session.Player.Inventory.GetTotalCount("item_diamond"));

        async Task<(int Level, int Count)> Submit()
        {
            var frames = await session.Dispatch(CmdId.CsSceneSubmitEther, new CsSceneSubmitEther());
            var response = Assert.Single(frames, x => x.Id == CmdId.ScSceneSubmitEther);
            Assert.Equal(37UL, response.Sequence);
            var result = Read<ScSceneSubmitEther>(response.Body);
            return (result.Level, result.Count);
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

        internal void LoadNear(LvInteractive actor, bool fromSave = false)
        {
            WorldSaveState world = fromSave ? PlayerSaveManager.LoadWorld(Player.Uid, out _) : new();
            world.SceneName = Hub;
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
