using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task TreeFall_GrantsOriginalWoodRewardInBag_AndCompletesGatherQuest()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        for (int variant = 1; variant <= 5; variant++)
        {
            var reward = Assert.Single(tables.ResolveDoodadBundles($"picks_tundra_tree_{variant}"));
            Assert.Equal("item_plant_tundra_wood", reward.Id);
            Assert.Equal(5, reward.Count);
        }
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = "map01_lv001", PosX = 215, PosY = 108, PosZ = 321
        });
        PlayerSaveManager.SaveInventory(_testUid, new InventorySaveState
        {
            BagGrids = [new() { GridIndex = 0, Id = "item_originium_ore", Count = 5 }]
        });
        PlayerSaveManager.SaveMissions(_testUid,
            StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#11"));
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2,
            new CsSceneLoadFinish { SceneName = "map01_lv001" });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));

        var hit = new CsSceneInteractTree
        {
            TreeTypeId = "picks_tundra_tree_3", Position = new Vector { X = 215, Y = 108, Z = 321 }
        };
        await SendFrameAsync(_stream, CmdId.CsSceneInteractTree, 4, hit);
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var beforeFall = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(beforeFall, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);

        hit.IsBreaked = true;
        await SendFrameAsync(_stream, CmdId.CsSceneInteractTree, 6, hit);
        await SendFrameAsync(_stream, CmdId.CsPing, 7, new CsPing());
        var fallen = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains(fallen, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var saved = PlayerSaveManager.LoadInventory(_testUid);
        Assert.Equal(5, saved.BagGrids.Where(g => g.Id == "item_plant_tundra_wood").Sum(g => g.Count));
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#12" && q.QuestState == 2);
    }
}
