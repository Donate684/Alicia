using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class RareGatherableTests
{
    [Theory]
    [InlineData("map01_lv006", "orgplant_1")]
    [InlineData("map01_lv003", "orgplant_2")]
    [InlineData("map01_lv005", "orgplant_3")]
    [InlineData("map01_lv001", "mushroom_1")]
    [InlineData("map01_lv005", "mushroom_2")]
    [InlineData("map01_lv003", "mushroom_3")]
    public async Task RareGatherable_GrantsAuthoredYieldAndStaysPickedUntilManualDay(string sceneName, string variant)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        var scene = levels.GetScene(sceneName)!;
        var flower = scene.Interactives.First(actor => !actor.DefaultHide && RareGatherables.GetDoodadId(actor) == $"picks_{variant}");
        var id = flower.LevelLogicId;
        var item = $"item_plant_{variant}";
        long authoredYield = tables.ResolveDoodadBundles($"picks_{variant}").Single(bundle => bundle.Id == item).Count;
        var position = new Vector(flower.Position.X, flower.Position.Y, flower.Position.Z);
        var otherScene = levels.GetScene(sceneName == "map01_lv005" ? "map01_lv003" : "map01_lv005")!;
        var otherFlower = otherScene.Interactives.First(actor => RareGatherables.GetDoodadId(actor) != null);
        var root = Directory.CreateTempSubdirectory("alicia-rare-flower-").FullName;
        try
        {
            using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
            const string uid = "rare-flowers";
            const ulong unrelatedDeadEntity = ulong.MaxValue;
            PlayerSaveManager.SaveWorld(uid, new WorldSaveState
            {
                SceneName = sceneName,
                DeadEntities = [unrelatedDeadEntity],
                InactiveSceneEntityStates = new() { [otherScene.SceneId] = new() { Dead = [otherFlower.LevelLogicId, unrelatedDeadEntity] } }
            });
            using var output = new MemoryStream();
            var player = await LoginAsync();
            player.InitializeScene(scene, sceneName, tables.GetSceneId(sceneName), position, new(), false);
            player.PendingTeleportOnSceneLoad = false;
            Assert.True(player.IsEntityVisible(id));
            Assert.True(player.IsEntityDead(unrelatedDeadEntity));

            await PickAsync(player, "wrong-event");
            Assert.Equal(0, player.Inventory.GetTotalCount(item));
            await PickAsync(player, "gain_pickable");
            await PickAsync(player, "gain_pickable");
            Assert.Equal(authoredYield, player.Inventory.GetTotalCount(item));
            Assert.True(player.IsEntityDead(id));
            Assert.False(player.ResetSceneEntity(scene, id));
            player.TransitionToScene(otherScene.SceneId, tables.GetSceneId(otherScene.SceneId), new(), new());
            Assert.True(player.IsEntityDead(otherFlower.LevelLogicId));
            Assert.True(player.IsEntityDead(unrelatedDeadEntity));
            player.TransitionToScene(sceneName, tables.GetSceneId(sceneName), position, new());
            player.InitializeScene(scene, sceneName, tables.GetSceneId(sceneName), position, new(), false);
            Assert.False(player.IsEntityVisible(id));

            var reloaded = await LoginAsync();
            reloaded.InitializeScene(scene, sceneName, tables.GetSceneId(sceneName), position, new(), false);
            reloaded.PendingTeleportOnSceneLoad = false;
            reloaded.AwaitingInitialSceneLoad = false;
            Assert.False(reloaded.IsEntityVisible(id));
            var day = await (Task<string>)typeof(GameServer).GetMethod("ExecuteSessionGmCoreAsync", flags)!.Invoke(server,
                [output, reloaded, "rare-test", $"newday {Guid.NewGuid():D}", CancellationToken.None])!;
            Assert.Contains("Новый день сохранён", day);
            Assert.True(reloaded.IsEntityVisible(id));
            using var pick = new MemoryStream();
            Serializer.Serialize(pick, new CsSceneInteractSpInteractive { ObjId = id, OpType = (int)SpInteractiveOpType.DoodadCommonPick });
            await server.WorldInteraction.HandleInteractSpInteractiveAsync(server.CreateContext(output, reloaded, CancellationToken.None), pick.ToArray());
            Assert.Equal(2 * authoredYield, reloaded.Inventory.GetTotalCount(item));

            async Task<SceneInterestManager> LoginAsync()
            {
                using var request = new MemoryStream();
                Serializer.Serialize(request, new CsLogin { Uid = uid });
                var interest = new SceneInterestManager();
                await (Task)typeof(GameServer).GetMethod("HandleLoginAsync", flags)!.Invoke(server,
                    [output, request.ToArray(), new CsHead { UpSeqId = 1 }, interest, CancellationToken.None])!;
                Assert.True(interest.IsAuthenticated);
                return interest;
            }

            async Task PickAsync(SceneInterestManager target, string eventName)
            {
                using var request = new MemoryStream();
                Serializer.Serialize(request, new CsSceneInteractiveEventTrigger { SceneName = sceneName, Id = id, EventName = eventName });
                await server.WorldInteraction.HandleInteractiveTriggerAsync(server.CreateContext(output, target, CancellationToken.None),
                    request.ToArray(), new CsHead { UpSeqId = 1 });
            }
        }
        finally { Directory.Delete(root, true); }
    }
}
