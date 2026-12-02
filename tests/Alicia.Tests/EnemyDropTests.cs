using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class EnemyDropTests
{
    private static readonly string[] DropModels = ["int_drop_gem", "int_drop_ergori", "int_drop_monstercore"];

    [Fact]
    public async Task MonsterDeathSavesAndPublishesAuthoredLootOnce()
    {
        const ulong id = 21455;
        const string map = "map01_lv006";
        const string material = "item_drop_ergori_1";
        const string gem = "item_gem_0042_level41_50";
        const string core = "item_core_0042";
        var root = Directory.CreateTempSubdirectory("alicia-enemy-drops-");
        using var isolation = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var scene = transport.LevelData.GetScene(map)!;
        var player = new SceneInterestManager { Uid = "enemy-drop-test", IsAuthenticated = true };

        void Load(WorldSaveState world, InventorySaveState inventory)
        {
            player.LoadSaves(player.Uid, world, inventory, new(), new(), transport.Tables);
            player.InitializeScene(scene, map, transport.Tables.GetSceneId(map), player.Position, new(), false);
        }

        async Task<List<(int Cmd, byte[] Body)>> Kill()
        {
            using var request = new MemoryStream();
            Serializer.Serialize(request, new CsSceneKillMonster { Id = id });
            using var output = new MemoryStream();
            using var roll = new DiagnosticExecution(new DiagnosticStep { RandomSeed = 35, UtcTime = DateTimeOffset.UnixEpoch });
            await (Task)typeof(GameServer).GetMethod("HandleKillMonsterAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(server, [output, request.ToArray(), player, CancellationToken.None])!;
            var frames = new List<(int, byte[])>();
            byte[] raw = output.ToArray();
            for (int at = 0; at < raw.Length;)
            {
                int headerSize = raw[at], bodySize = raw[at + 1] | (raw[at + 2] << 8);
                int header = at + 3, body = header + headerSize;
                frames.Add((Serializer.Deserialize<CsHead>(raw.AsSpan(header, headerSize)).MsgId, raw[body..(body + bodySize)]));
                at = body + bodySize;
            }
            return frames;
        }

        try
        {
            Load(new() { SceneName = map, PosX = 634, PosY = 51, PosZ = 384 }, new());
            Assert.True(player.IsEntityVisible(id));
            string blockedRoot = Path.Combine(root.FullName, "blocked");
            File.WriteAllText(blockedRoot, "");
            using (PlayerSaveManager.UseIsolatedRoot(blockedRoot))
                Assert.Empty(await Kill());
            Assert.True(player.IsEntityVisible(id));
            Assert.False(player.IsEntityDead(id));
            Assert.Equal(0, player.Inventory.GetTotalCount(material));

            player.Visibility.ObserveEnemyDropPosition(id, new(632, 51, 380));
            var frames = await Kill();
            Assert.Equal(new[] { 263, (int)CmdId.ScItemBagSyncModify, 21, 264, 32 }, frames.Take(5).Select(f => f.Cmd));
            var source = Serializer.Deserialize<ScRewardToSceneBegin>(frames[0].Body.AsSpan());
            Assert.Equal(2, source.RewardSourceType);
            Assert.Equal("eny_0042_erhedge", source.SourceTemplateId);
            var visuals = Serializer.Deserialize<ScObjectEnterView>(frames[2].Body.AsSpan()).Detail!.InteractiveList;
            Assert.Equal(DropModels, visuals.Select(v => v.CommonInfo!.TemplateId));
            Assert.All(visuals, v => Assert.Equal(632, v.CommonInfo!.Position!.X));
            Assert.Null(player.Visibility.ExpireEnemyDropViews(9_999));
            Assert.Equal(visuals.Select(v => v.CommonInfo!.Id), player.Visibility.ExpireEnemyDropViews(10_000)!.ObjList.Select(v => v.ObjId));
            Assert.Equal(1, player.Inventory.GetTotalCount(material));
            Assert.Equal(1, player.Inventory.GetTotalCount(gem));
            Assert.Equal(1, player.Inventory.GetTotalCount(core));

            Load(PlayerSaveManager.LoadWorld(player.Uid, out _), PlayerSaveManager.LoadInventory(player.Uid));
            Assert.True(player.IsEntityDead(id));
            Assert.DoesNotContain(await Kill(), f => f.Cmd is 263 or 264);
            Assert.Equal(1, player.Inventory.GetTotalCount(material));
            Assert.Equal(1, player.Inventory.GetTotalCount(gem));
            Assert.Equal(1, player.Inventory.GetTotalCount(core));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
