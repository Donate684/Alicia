using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryHubIntakeTests
{
    [Fact]
    public async Task BeltTutorialCountsTheSavedHubFeedAndRequiresASeparateReturnRoute()
    {
        const string scene = "map01_lv001", mission = "mission_fac_e2m1", repair = "repair_sp_hub_1_1";
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        var tables = transport.Tables;
        tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var player = new SceneInterestManager { Uid = "belt-tutorial" };
        player.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
        player.PendingTeleportOnSceneLoad = false;
        player.BindMissionCatalog(tables.Missions);
        player.Missions.LoadFromSave(StoryNpcTrackingTests.At(mission, mission + "#130"), tables.Missions);
        player.Inventory.LoadFromSave(new()
        {
            FactoryRepairedBuildings = new() { [repair] = 6 },
            FactoryNodes =
            [
                new() { NodeId = 6, TemplateId = "sp_hub_1", RepairId = repair, SceneName = scene,
                    GridX = 27, GridY = -12, Direction = 1, HubOutputItems = new() { [4] = "item_quartz_sand", [5] = "item_quartz_sand" } },
                new() { NodeId = 188, TemplateId = "furnance_1", SceneName = scene, GridX = 32, GridY = -7, Direction = 2 },
                new() { NodeId = 17, TemplateId = "furnance_1", SceneName = scene, GridX = 27, GridY = -26 }
            ]
        }, tables);
        player.Inventory.UnlockedTechnologies.Add("tech_tundra_2_belt_1");
        using var packets = new MemoryStream();
        var ctx = server.CreateContext(packets, player, CancellationToken.None);

        var directory = Directory.CreateTempSubdirectory("alicia-belt-tutorial-");
        try
        {
            using var saves = PlayerSaveManager.UseIsolatedRoot(directory.FullName);
            // An adjacent but detached route cannot complete the objective.
            await Lay(1, 0, 0, [new(34, -11), new(34, -10)]);
            Assert.True(player.Missions.IsQuestProcessing(mission + "#130"));

            // Same coordinates and directions as the successful placement in the report.
            await Lay(2, 0, 0, [new(31, -11), new(31, -10)]);
            Assert.True(player.Missions.IsQuestProcessing(mission + "#140"));
            Assert.Contains(PlayerSaveManager.LoadMissions(player.Uid).Quests,
                quest => quest.QuestId == mission + "#140" && quest.QuestState == 2);

            await Lay(3, 2, 1, [new(27, -27), new(26, -27), new(26, -19)]);
            Assert.True(player.Missions.IsQuestProcessing(mission + "#160"));
            Assert.Equal(2, player.Missions.GetScriptMissionState(mission));
        }
        finally { directory.Delete(recursive: true); }

        async Task Lay(ulong sequence, int directionIn, int directionOut, List<ScdFactoryVector2Int> points)
        {
            using var payload = new MemoryStream();
            Serializer.Serialize(payload, new CsFactoryOp
            {
                Index = "CHANNLE_CONVEYOR", OpType = 2,
                PlaceBoxConveyor = new() { SceneName = scene, TemplateId = "grid_belt_01", Points = points,
                    DirectionIn = directionIn, DirectionOut = directionOut }
            });
            await server.FactoryCommands.HandleFactoryOpAsync(ctx, payload.ToArray(), new() { UpSeqId = sequence });
        }
    }

    [Fact]
    public async Task ExistingReturnBeltUnloadsIntoRepairedHubWithoutLosingCargo()
    {
        const string scene = "map01_lv001", repair = "repair_sp_hub_1_1", shell = "item_crystal_shell";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
        tables.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-hub-intake-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000) };
        using var time = new DiagnosticExecution(step);
        var interest = new SceneInterestManager { Uid = "hub-intake" };
        interest.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
        long limit = tables.FactoryItemStorage[shell].RepoStackLimit;
        interest.Inventory.LoadFromSave(new()
        {
            FactoryRepairedBuildings = new() { [repair] = 6 },
            FactoryItems = new() { [shell] = limit },
            FactoryNodes =
            [
                new() { NodeId = 6, TemplateId = "sp_hub_1", RepairId = repair, SceneName = scene,
                    GridX = 27, GridY = -12, Direction = 1 },
                new() { NodeId = 17, TemplateId = "furnance_1", SceneName = scene, GridX = 27, GridY = -26,
                    Machine = new() { Buffers = new() { [51] = new() { [shell] = 1 } } } },
                new() { NodeId = 40, TemplateId = "grid_belt_01", SceneName = scene, GridX = 27, GridY = -27,
                    Belt = new() { Points = [new(27, -27), new(26, -27), new(26, -19)], DirectionIn = 2, DirectionOut = 1 } }
            ]
        }, tables);

        try
        {
            var nodes = interest.Inventory.FactoryNodes;
            var belt = nodes.Single(n => n.NodeId == 40);
            var repaired = interest.Inventory.FactoryRepairedBuildings;
            Assert.Null(Assert.Single(FactoryConveyor.Resolve(nodes, tables)).To);
            var route = Assert.Single(FactoryConveyor.Resolve(nodes, tables, repaired));
            Assert.Equal(17u, route.From?.Node.NodeId);
            Assert.Equal(6u, route.To?.Node.NodeId);
            Assert.True(route.To?.ToDepot);
            await Tick(0);
            await Tick(60);
            Assert.Equal(limit, interest.Inventory.FactoryItems[shell]);
            Assert.Equal(shell, belt.Belt!.Cargo);
            Assert.Equal(0, belt.Belt.RemainingFrames);
            Assert.Empty(nodes.Single(n => n.NodeId == 17).Machine!.Buffers[51]);

            interest.Inventory.FactoryItems.Remove(shell);
            string failurePath = Path.Combine(root, "not-a-directory");
            File.WriteAllText(failurePath, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(failurePath))
                Assert.Empty(await Tick(1, success: false));
            Assert.Equal(shell, belt.Belt.Cargo);
            Assert.False(interest.Inventory.FactoryItems.ContainsKey(shell));

            byte[] packets = await Tick(1, deferSave: true);
            Assert.Equal("", belt.Belt.Cargo);
            var beforeCommit = PlayerSaveManager.LoadInventory(interest.Uid);
            Assert.Equal(shell, beforeCommit.FactoryNodes.Single(n => n.NodeId == 40).Belt!.Cargo);
            Assert.Equal(limit, beforeCommit.FactoryItems[shell]);
            Assert.Equal(1, WarehouseUpdate(packets));

            Assert.True(PlayerSaveManager.TrySaveMissions(interest.Uid, new() { TrackMissionId = "chosen" }));
            var saved = PlayerSaveManager.LoadInventory(interest.Uid);
            Assert.Equal("", saved.FactoryNodes.Single(n => n.NodeId == 40).Belt!.Cargo);
            Assert.Equal(1, saved.FactoryItems[shell]);
            Assert.Equal("chosen", PlayerSaveManager.LoadMissions(interest.Uid).TrackMissionId);
            Assert.Empty(await Tick(1));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }

        async Task<byte[]> Tick(int seconds, bool success = true, bool deferSave = false)
        {
            step.UtcTime = step.UtcTime.AddSeconds(seconds);
            using var output = new MemoryStream();
            Assert.Equal(success, await server.FactorySync.AdvanceFactoryAsync(
                server.CreateContext(output, interest, CancellationToken.None), deferSave));
            return output.ToArray();
        }

        static long WarehouseUpdate(byte[] packets)
        {
            for (int offset = 0; offset < packets.Length;)
            {
                int headerLength = packets[offset], bodyLength = packets[offset + 1] | packets[offset + 2] << 8;
                var head = Serializer.Deserialize<CsHead>(packets.AsSpan(offset + 3, headerLength));
                if (head.MsgId == (int)CmdId.ScItemBagSyncModify)
                    return Serializer.Deserialize<ScItemBagSyncModify>(packets.AsSpan(offset + 3 + headerLength, bodyLength))
                        .FactoryDepot!.Items[shell];
                offset += 3 + headerLength + bodyLength;
            }
            throw new InvalidOperationException("Missing warehouse update.");
        }
    }
}
