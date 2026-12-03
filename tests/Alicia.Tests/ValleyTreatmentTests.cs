using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Theory]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 2)]
    public async Task ValleyTreatment_ConsumesOneBagDose_OnlyOnce(bool treatedBeforeLogin, int bagCount)
    {
        const string map = "map01_lv002";
        const string item = FactoryStorageTests.Medicine;
        const string mission = "mission_mai_e1m5";
        var stage = StoryNpcTrackingTests.At(mission, mission + (treatedBeforeLogin ? "_q#7" : "_q#6"));
        PlayerSaveManager.SaveWorld(_testUid, new()
        {
            SceneName = map, PosX = 274.341f, PosY = 26.363f, PosZ = 11.554f
        });
        PlayerSaveManager.SaveMissions(_testUid, stage);
        PlayerSaveManager.SaveInventory(_testUid, new()
        {
            BagGrids = [new() { GridIndex = 4, Id = item, Count = bagCount }],
            FactoryItems = new() { [item] = 3 }
        });
        if (treatedBeforeLogin)
            PlayerSaveManager.SaveLevelScripts(_testUid, new()
            {
                PropertiesByScene = new()
                {
                    [map] = new()
                    {
                        [10016] = new() { ["isdone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
                    }
                }
            });

        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1, new CsLogin { Uid = _testUid, Token = "test_token" });
        var login = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var bag = Deserialize<ScItemBagSync>(Assert.Single(login, f => f.Head.MsgId == (int)CmdId.ScItemBagSync).Body).Bag!;
        Assert.Equal(treatedBeforeLogin ? bagCount - 1 : bagCount, bag.Grids.Single(g => g.Id == item).Count);
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = map });

        if (!treatedBeforeLogin)
        {
            await SendFrameAsync(_stream, CmdId.CsFinishDialog, 3, new CsFinishDialog { DialogId = "dlg_e1m5q7" });
            await ReadFramesUntilAsync(_stream, CmdId.ScFinishDialog, TimeSpan.FromSeconds(5));
            Assert.False(PlayerSaveManager.LoadInventory(_testUid).AjiTreatmentSettled);
        }

        var completion = new CsSceneUpdateLevelScriptProperty
        {
            SceneName = map, ScriptId = 10016,
            Properties = new() { ["isdone"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        };
        for (int attempt = 0; attempt < 2; attempt++)
        {
            ulong seq = (ulong)(4 + attempt * 2);
            await SendFrameAsync(_stream, CmdId.CsSceneUpdateLevelScriptProperty, seq, completion);
            await SendFrameAsync(_stream, CmdId.CsPing, seq + 1, new CsPing());
            var frames = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
            var changes = frames.Where(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify).ToList();
            if (!treatedBeforeLogin && attempt == 0)
            {
                var delta = Deserialize<ScItemBagSyncModify>(Assert.Single(changes).Body).Bag!;
                if (bagCount == 1) Assert.Equal([4], delta.DelList);
                else Assert.Equal(bagCount - 1, Assert.Single(delta.Grids).Count);
            }
            else Assert.Empty(changes);
        }

        var saved = PlayerSaveManager.LoadInventory(_testUid);
        Assert.True(saved.AjiTreatmentSettled);
        Assert.Equal(bagCount - 1, saved.BagGrids.Where(g => g.Id == item).Sum(g => g.Count));
        Assert.Equal(3, saved.FactoryItems[item]);
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == mission + "_q#7" && q.QuestState == 2);
    }
}
