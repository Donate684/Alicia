using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactorySoilTests
{
    [Fact]
    public async Task ParkPlotUsesQuestGateAndPreservesCropAcrossReload()
    {
        const string uid = "soil-test";
        const string seed = "item_plant_moss_seed_1";
        const string moss = "item_plant_moss_1";
        const string scene = "map01_lv005";
        var root = Directory.CreateTempSubdirectory("alicia-soil-");
        using var saves = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        using var server = new GameServer();
        IServerTransport transport = server;
        var tables = transport.Tables;
        tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        Assert.Equal(13, tables.FactorySeeds.Count);
        var world = new WorldSaveState { SceneName = scene, PosX = 805, PosY = 80.4f, PosZ = 301 };
        var inventory = new InventorySaveState { BagGrids = [new() { GridIndex = 0, Id = seed, Count = 3 }] };
        var cleared = new MissionsSaveState
        {
            Missions = [new() { MissionId = FieldCultivationMission.Mission, MissionState = 3 }]
        };
        var player = new SceneInterestManager { IsAuthenticated = true };
        var epoch = DateTimeOffset.FromUnixTimeSeconds(1796294107);
        try
        {
            player.LoadSaves(uid, world, inventory, new(), new(), tables);
            Assert.Empty(FactorySoil.SaveParkPlots(player, tables, transport.LevelData));
            Load(inventory);
            var row = FactorySoil.SaveParkPlots(player, tables, transport.LevelData);
            Assert.Equal(10, row.Count);
            Assert.Equal(10, row.Select(n => n.InteractiveObjectId).Distinct().Count());
            var expectedLayout = Enumerable.Range(0, 10).Select(i => (805 - i % 5 * 3, 301 - i / 5 * 4)).ToArray();
            Assert.Equal(expectedLayout, row.Select(n => ((int)n.WorldPosition!.X, (int)n.WorldPosition.Z)));
            var plot = row[0];
            Assert.Empty(FactorySoil.SaveParkPlots(player, tables, transport.LevelData));
            Assert.NotNull(player.RevealFactoryInteractive(plot));
            uint id = plot.NodeId;
            var plant = new CsFactorySoilPlant { Region = "test01", NodeId = id, SeedItemId = seed };
            var harvest = new CsFactorySoilHarvest { Region = "region_501", NodeId = id, HarvestType = 1 };
            var cancel = new CsFactorySoilCancel { Region = "test01", NodeId = id };

            string blocked = Path.Combine(root.FullName, "blocked");
            File.WriteAllText(blocked, "");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.DoesNotContain(await Send(CmdId.CsFactorySoilPlant, plant, 0), f => f.Id == (int)CmdId.ScFactorySoilPlant);
            Assert.Equal(3, player.Inventory.GetBagCount(seed));
            Assert.Null(Node().Crop);

            var planting = await Send(CmdId.CsFactorySoilPlant, plant, 0);
            Assert.Contains(planting, f => f is ((int)CmdId.ScFactorySoilPlant, 31, _));
            var delta = planting.Single(f => f.Id == (int)CmdId.ScFactoryModifySoil);
            var machine = Assert.Single(Serializer.Deserialize<ScFactoryModifySoil>(delta.Body.AsSpan()).Machines);
            Assert.Equal(id, machine.NodeId);
            Assert.Equal(seed, machine.SeedItemId);
            Assert.Equal(epoch.ToUnixTimeSeconds(), machine.UpdateTs);
            Assert.Equal(2, player.Inventory.GetBagCount(seed));
            var planted = PlayerSaveManager.LoadInventory(uid);
            var existing = planted.FactoryNodes.Single(n => n.NodeId == id);
            Assert.NotNull(existing.Crop);

            Assert.DoesNotContain(await Send(CmdId.CsFactorySoilPlant, plant, 1), f => f.Id == (int)CmdId.ScFactorySoilPlant);
            Assert.DoesNotContain(await Send(CmdId.CsFactorySoilHarvest, harvest, 299), f => f.Id == (int)CmdId.ScFactorySoilHarvest);
            Assert.Equal(0, player.Inventory.GetTotalCount(moss));
            // Upgrade a save containing the original single bed with a crop already growing.
            planted.FactoryNodes = [existing];
            Load(planted);
            var added = FactorySoil.SaveParkPlots(player, tables, transport.LevelData);
            Assert.Equal(9, added.Count);
            Assert.All(added, node => Assert.Null(node.Crop));
            Assert.Equal(existing.Crop, Node().Crop);
            Assert.Equal(existing.InteractiveObjectId, Node().InteractiveObjectId);
            Assert.Empty(FactorySoil.SaveParkPlots(player, tables, transport.LevelData));
            var legacyRow = player.Inventory.FactoryNodes.OrderBy(n => n.NodeId).ToList();
            var originalIds = legacyRow.Select(n => n.NodeId).ToArray();
            legacyRow[^1].Crop = existing.Crop;
            for (int i = 0; i < legacyRow.Count; i++)
            {
                legacyRow[i].GridX = 804;
                legacyRow[i].GridY = 300 - i * 3;
                legacyRow[i].WorldPosition = new() { X = 805, Y = 80.4f, Z = 301 - i * 3 };
            }
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.Empty(FactorySoil.SaveParkPlots(player, tables, transport.LevelData));
            Assert.Equal(274, player.Inventory.FactoryNodes.Single(n => n.NodeId == originalIds[^1]).WorldPosition!.Z);
            Assert.Equal(9, FactorySoil.SaveParkPlots(player, tables, transport.LevelData).Count);
            var savedLayout = PlayerSaveManager.LoadInventory(uid).FactoryNodes.OrderBy(n => n.NodeId).ToList();
            Assert.Equal(originalIds, savedLayout.Select(n => n.NodeId));
            Assert.Equal(expectedLayout, savedLayout.Select(n => ((int)n.WorldPosition!.X, (int)n.WorldPosition.Z)));
            Assert.Equal(existing.Crop, savedLayout[^1].Crop);
            Assert.Empty(FactorySoil.SaveParkPlots(player, tables, transport.LevelData));
            var factorySync = (FactorySyncAndSimulationService)typeof(GameServer)
                .GetField("_factorySync", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(server)!;
            var (context, regionNodes) = factorySync.BuildFactorySyncPackets(player);
            Assert.DoesNotContain(context.Regions.SelectMany(r => r.Nodes), node => node.TemplateId == "soil_1");
            Assert.Equal(10, regionNodes.SelectMany(r => r.Nodes).Count(node => node.TemplateId == "soil_1"));
            Assert.True(player.IsEntityVisible(Node().InteractiveObjectId));
            using (new DiagnosticExecution(new DiagnosticStep { UtcTime = epoch.AddSeconds(150) }))
                Assert.Equal(150, player.Inventory.BuildFactorySyncPacket(tables).Soil!.Machines.Single(m => m.NodeId == id).CurrentProgress);
            Assert.Contains(await Send(CmdId.CsFactorySoilHarvest, harvest, 300), f => f is ((int)CmdId.ScFactorySoilHarvest, 31, _));
            Assert.Equal(3, player.Inventory.GetTotalCount(moss));
            Assert.DoesNotContain(await Send(CmdId.CsFactorySoilHarvest, harvest, 301), f => f.Id == (int)CmdId.ScFactorySoilHarvest);
            Assert.Equal(3, player.Inventory.GetTotalCount(moss));

            await Send(CmdId.CsFactorySoilPlant, plant, 302);
            Assert.Contains(await Send(CmdId.CsFactorySoilCancel, cancel, 303), f => f is ((int)CmdId.ScFactorySoilCancel, 31, _));
            Assert.Equal(1, player.Inventory.GetBagCount(seed));
            Assert.Null(PlayerSaveManager.LoadInventory(uid).FactoryNodes.Single(n => n.NodeId == id).Crop);

            void Load(InventorySaveState state)
            {
                player.LoadSaves(uid, world, state, cleared, new(), tables);
                player.InitializeScene(transport.LevelData.GetScene(scene), scene, tables.GetSceneId(scene), player.Position, new(), false);
                player.PendingTeleportOnSceneLoad = false;
            }

            SavedFactoryNode Node() => player.Inventory.FactoryNodes.Single(n => n.NodeId == id);

            async Task<List<(int Id, ulong Seq, byte[] Body)>> Send<T>(CmdId command, T packet, int seconds)
            {
                using var clock = new DiagnosticExecution(new DiagnosticStep { UtcTime = epoch.AddSeconds(seconds) });
                using var request = new MemoryStream();
                Serializer.Serialize(request, packet);
                using var output = new MemoryStream();
                await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .Invoke(server, [output, (int)command, request.ToArray(), new CsHead { UpSeqId = 31 }, uid, player, CancellationToken.None])!;
                var frames = new List<(int, ulong, byte[])>();
                byte[] bytes = output.ToArray();
                for (int at = 0; at < bytes.Length;)
                {
                    int head = at + 3, body = head + bytes[at];
                    int end = body + (bytes[at + 1] | bytes[at + 2] << 8);
                    var header = Serializer.Deserialize<CsHead>(bytes.AsSpan(head, body - head));
                    frames.Add((header.MsgId, header.UpSeqId, bytes[body..end]));
                    at = end;
                }
                return frames;
            }
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
