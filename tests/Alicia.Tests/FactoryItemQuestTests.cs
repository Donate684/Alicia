using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryItemQuestTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ActualBagPickup_AdvancesOriginalOrigocrustQuest_AfterReply_ExactlyOnce(bool belt)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        const string item = "item_crystal_shell", quest = "mission_mai_e1m9_q#d0d81i", scene = "map01_lv001";
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-factory-item-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "factory-item" };
            interest.TransitionToScene(scene, tables.GetSceneId(scene), new(), new());
            interest.BindMissionCatalog(tables.Missions);
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
            interest.Inventory.LoadFromSave(new() { BagGrids = [new() { GridIndex = 0, Id = item, Count = 4 }],
                FactoryNodes = [new() { NodeId = 14, SceneName = scene, TemplateId = belt ? "grid_belt_01" : "furnance_1",
                    Belt = belt ? new() { Cargo = item, Points = [new(0, 0)] } : null,
                    Machine = belt ? null : new() { Buffers = new() { [51] = new() { [item] = 2 } } } }] }, tables);
            // Output buffers and cargo are not bag items; merely evaluating them must not pass.
            interest.Missions.EvaluateItemConditions(interest.Inventory, tables.Missions, null);
            Assert.True(interest.Missions.IsQuestProcessing(quest));
            var request = new CsFactoryOp { Index = "pickup", Name = "test01", OpType = (int)(belt ? FactoryOpType.MoveItemConveyorToBag : FactoryOpType.MoveItemCacheToBag),
                MoveItemCacheToBag = belt ? null : new() { ComponentId = 1403, ItemId = item },
                MoveItemConveyorToBag = belt ? new() { ComponentId = 1401, All = true } : null };
            // Reject an invalid component without progressing or changing counts.
            if (belt) request.MoveItemConveyorToBag!.ComponentId = 9901;
            else request.MoveItemCacheToBag!.ComponentId = 9903;
            await Execute();
            Assert.Equal(4, interest.Inventory.GetBagCount(item));
            Assert.True(interest.Missions.IsQuestProcessing(quest));
            if (belt) request.MoveItemConveyorToBag!.ComponentId = 1401;
            else request.MoveItemCacheToBag!.ComponentId = 1403;
            Directory.CreateDirectory(root);
            string blocked = Path.Combine(root, "blocked");
            File.WriteAllText(blocked, "not a directory");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
            {
                var failed = Assert.Single(await Execute());
                Assert.Equal((int)CmdId.ScFactoryOpRet, failed.Head.MsgId);
                Assert.Equal(77UL, failed.Head.UpSeqId);
                Assert.Equal(1, Serializer.Deserialize<ScFactoryOpRet>(failed.Body.AsSpan()).RetCode);
            }
            Assert.Equal(4, interest.Inventory.GetBagCount(item));
            var source = Assert.Single(interest.Inventory.FactoryNodes);
            if (belt) Assert.Equal(item, source.Belt!.Cargo);
            else Assert.Equal(2, source.Machine!.Buffers[51][item]);
            Assert.True(interest.Missions.IsQuestProcessing(quest));

            var packets = await Execute();
            int inventory = packets.FindIndex(p => p.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
            int commit = packets.FindIndex(p => p.Head.MsgId == (int)CmdId.ScFactoryModify);
            int reply = packets.FindIndex(p => p.Head.MsgId == (int)CmdId.ScFactoryOpRet);
            int objective = packets.FindIndex(p => p.Head.MsgId == (int)CmdId.ScQuestObjectivesUpdate);
            Assert.True(inventory >= 0 && commit > inventory && reply > commit && objective > reply);
            Assert.Equal(77UL, packets[reply].Head.UpSeqId);
            Assert.False(interest.Missions.IsQuestProcessing(quest));
            Assert.Contains(PlayerSaveManager.LoadMissions(interest.Uid).Quests, q => q.QuestId == "mission_mai_e1m9_q#d0d82g" && q.QuestState == 2);
            long expected = belt ? 5 : 6;
            Assert.Equal(expected, PlayerSaveManager.LoadInventory(interest.Uid).BagGrids.Sum(g => g.Id == item ? g.Count : 0));
            var retry = await Execute();
            Assert.Single(retry);
            Assert.Equal(expected, interest.Inventory.GetBagCount(item));

            async Task<List<(CsHead Head, byte[] Body)>> Execute()
            {
                using var body = new MemoryStream(); Serializer.Serialize(body, request);
                using var output = new MemoryStream();
                await server.FactoryCommands.HandleFactoryOpAsync(
                    server.CreateContext(output, interest, CancellationToken.None), body.ToArray(), new CsHead { UpSeqId = 77 });
                byte[] bytes = output.ToArray();
                var packets = new List<(CsHead, byte[])>();
                for (int offset = 0; offset < bytes.Length;)
                {
                    int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                    packets.Add((Serializer.Deserialize<CsHead>(new MemoryStream(bytes[(offset + 3)..(offset + 3 + h)])),
                        bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                    offset += 3 + h + b;
                }
                return packets;
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
