using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class FactoryStorageProtocolTests
{
    [Fact]
    public async Task DragFromStorage_PersistsBothSides_AdvancesQuest_AfterCommitAndCorrelatedReply()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-storage-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "storage-test" };
            var node = FactoryStorageTests.Storage(levels);
            interest.TransitionToScene("map01_lv002", tables.GetSceneId("map01_lv002"), new(node.WorldPosition!.X,
                node.WorldPosition.Y, node.WorldPosition.Z), new());
            interest.BindMissionCatalog(tables.Missions);
            var progress = StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#5");
            progress.Quests[0].Objectives.Add(new() { ConditionId = "5919fb27", IsComplete = true, Value = 1 });
            interest.Missions.LoadFromSave(progress, tables.Missions);
            // Hydrate like production so the allocator reserves this existing ID.
            interest.Inventory.LoadFromSave(new() { FactoryNodes = [node] }, tables);
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, interest.CurrentScene);
            // Production login/context path reconciles old empty-box saves.
            var context = server.FactorySync.BuildFactorySyncContext(interest);
            var storageWire = Assert.Single(Assert.Single(context.Regions).Nodes, n => n.NodeId == 7);
            uint component = storageWire.ComponentPos[81];
            Assert.Equal(FactoryStorageTests.Medicine, Assert.Single(storageWire.Components, c => c.GridBox != null).GridBox!.Items[0].Id);
            Assert.Equal(0, interest.Inventory.GetBagCount(FactoryStorageTests.Medicine));
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m5_q#5"));

            var blockedDismantle = await Execute(new() { OpType = 3, Name = "test01", Dismantle = new() { NodeId = 7 } });
            Assert.Equal(1, Read<ScFactoryOpRet>(Assert.Single(blockedDismantle).Body).RetCode);
            var request = new CsFactoryOp { OpType = 34, Name = "test01", Index = "storage-drag",
                MoveItemGridBoxToBag = new() { ComponentId = component, GridBoxIndex = 0, BagGridIndex = 4 } };
            request.MoveItemGridBoxToBag.ComponentId = component + 99;
            var invalid = await Execute(request);
            Assert.Equal(1, Read<ScFactoryOpRet>(Assert.Single(invalid).Body).RetCode);
            Assert.Equal(1, node.GridBoxItems![0].Count);
            request.MoveItemGridBoxToBag.ComponentId = component;
            var frames = await Execute(request);
            int bag = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
            int commit = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryModify);
            int reply = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet);
            int quest = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScQuestStateUpdate);
            Assert.True(bag >= 0 && commit > bag && reply > commit && quest > reply);
            Assert.Equal(77UL, frames[reply].Head.UpSeqId);
            Assert.NotNull(Read<ScFactoryOpRet>(frames[reply].Body).MoveItemGridBoxToBag);
            Assert.Equal(0, Read<ScFactoryOpRet>(frames[reply].Body).RetCode);
            Assert.Equal(1, interest.Inventory.GetBagCount(FactoryStorageTests.Medicine));
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m5_q#6"));
            var saved = PlayerSaveManager.LoadInventory(interest.Uid);
            Assert.Equal(0, Assert.Single(saved.FactoryNodes, n => n.NodeId == 7).GridBoxItems![0].Count);
            Assert.Contains(saved.BagGrids, g => g.GridIndex == 4 && g.Id == FactoryStorageTests.Medicine && g.Count == 1);
            Assert.Single(saved.FactorySupplyClaims!);
            var duplicate = await Execute(request);
            Assert.Equal(0, Read<ScFactoryOpRet>(Assert.Single(duplicate).Body).RetCode);
            Assert.Equal(1, interest.Inventory.GetBagCount(FactoryStorageTests.Medicine));

            request.MoveItemGridBoxToBag = null;
            request.OpType = 33;
            request.MoveItemBagToGridBox = new() { ComponentId = component, BagGridIndex = 4, GridBoxIndex = 0 };
            var returned = await Execute(request, 78);
            Assert.NotNull(Read<ScFactoryOpRet>(Assert.Single(returned, f => f.Head.MsgId == (int)CmdId.ScFactoryOpRet).Body).MoveItemBagToGridBox);
            Assert.Equal(0, interest.Inventory.GetBagCount(FactoryStorageTests.Medicine));
            Assert.Equal(1, node.GridBoxItems[0].Count);

            async Task<List<(CsHead Head, byte[] Body)>> Execute(CsFactoryOp request, ulong sequence = 77)
            {
                using var input = new MemoryStream(); Serializer.Serialize(input, request);
                using var output = new MemoryStream();
                await server.FactoryCommands.HandleFactoryOpAsync(
                    server.CreateContext(output, interest, CancellationToken.None), input.ToArray(), new CsHead { UpSeqId = sequence });
                byte[] bytes = output.ToArray(); var result = new List<(CsHead, byte[])>();
                for (int offset = 0; offset < bytes.Length;)
                {
                    int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                    result.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                    offset += 3 + h + b;
                }
                return result;
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
}
