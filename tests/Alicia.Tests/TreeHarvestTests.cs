using System.Net;
using System.Net.Sockets;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests
{
    [Fact]
    public async Task TreeFall_DropsWoodAndCompletesGatherQuestOnPickup()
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
        Assert.DoesNotContain(fallen, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        const string wood = "item_plant_tundra_wood";
        var drop = Assert.Single(fallen.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Serializer.Deserialize<ScObjectEnterView>(f.Body.AsSpan()).Detail!.InteractiveList),
            i => i.Properties.GetValueOrDefault("item_id")?.ValueStringList.Single() == wood);
        Assert.Equal(new long[] { 5 }, drop.Properties["count"].ValueIntList);
        Assert.DoesNotContain(PlayerSaveManager.LoadInventory(_testUid).BagGrids, g => g.Id == wood);
        Assert.Single(PlayerSaveManager.LoadWorld(_testUid, out _).GroundLoot!);

        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 8, new CsSceneInteractiveEventTrigger
        {
            SceneName = "map01_lv001", Id = drop.CommonInfo!.Id, EventName = "pick_normal"
        });
        await SendFrameAsync(_stream, CmdId.CsPing, 9, new CsPing());
        var picked = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Contains(picked, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var saved = PlayerSaveManager.LoadInventory(_testUid);
        Assert.Equal(5, saved.BagGrids.Where(g => g.Id == wood).Sum(g => g.Count));
        Assert.Contains(PlayerSaveManager.LoadMissions(_testUid).Quests,
            q => q.QuestId == "mission_mai_e1m4_q#12" && q.QuestState == 2);
    }

    [Fact]
    public async Task OreCluster_StaysAfterRecordedPartialHit_AndDropsOreOnceWhenDepleted()
    {
        const string scene = "map01_lv005";
        const ulong actor = 140085;
        const string doodad = "picks_iron_ore_cluster_1";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var position = levels.GetScene(scene)!.InteractivesById[actor].Position;
        var reward = Assert.Single(tables.ResolveDoodadBundles(doodad));
        PlayerSaveManager.SaveWorld(_testUid, new WorldSaveState
        {
            SceneName = scene, PosX = position.X, PosY = position.Y, PosZ = position.Z
        });
        int port = GetFreeTcpPort();
        _server.Start(port);
        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();
        await SendFrameAsync(_stream, CmdId.CsLogin, 1,
            new CsLogin { Uid = _testUid, Token = "test_token", ClientVersion = "0.1.4" });
        await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, 2, new CsSceneLoadFinish { SceneName = scene });
        await SendFrameAsync(_stream, CmdId.CsPing, 3, new CsPing());
        await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));

        var hit = new CsSceneInteractiveEventTrigger
        {
            SceneName = scene, Id = actor, EventName = "spawn_breakable",
            Properties = new() { ["value"] = new() { ValueType = 3, RealType = 3, ValueIntList = [6000] } }
        };
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 4, hit);
        await SendFrameAsync(_stream, CmdId.CsPing, 5, new CsPing());
        var partial = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(partial, f => f.Head.MsgId is (int)CmdId.ScSceneDestroyEntity or (int)CmdId.ScItemBagSyncModify);
        var before = PlayerSaveManager.LoadWorld(_testUid, out _);
        Assert.DoesNotContain(actor, before.DeadEntities);
        Assert.Empty(before.GroundLoot ?? []);

        hit.Properties["value"].ValueIntList = [0];
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 6, hit);
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 7, hit);
        await SendFrameAsync(_stream, CmdId.CsPing, 8, new CsPing());
        var broken = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Single(broken, f => f.Head.MsgId == (int)CmdId.ScSceneDestroyEntity);
        Assert.DoesNotContain(broken, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        var after = PlayerSaveManager.LoadWorld(_testUid, out _);
        Assert.Contains(actor, after.DeadEntities);
        var item = Assert.Single(Assert.Single(after.GroundLoot!).Items);
        Assert.Equal(reward.Id, item.ItemId);
        Assert.Equal(reward.Count, item.Count);
        var drop = Assert.Single(broken.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(f => Serializer.Deserialize<ScObjectEnterView>(f.Body.AsSpan()).Detail!.InteractiveList),
            i => i.Properties.GetValueOrDefault("item_id")?.ValueStringList.Single() == reward.Id);
        var pick = new CsSceneInteractiveEventTrigger { SceneName = scene, Id = drop.CommonInfo!.Id, EventName = "pick_normal" };
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 9, pick);
        await SendFrameAsync(_stream, CmdId.CsSceneInteractiveEventTrigger, 10, pick);
        await SendFrameAsync(_stream, CmdId.CsPing, 11, new CsPing());
        var picked = await ReadFramesUntilAsync(_stream, CmdId.ScPing, TimeSpan.FromSeconds(5));
        Assert.Single(picked, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        Assert.Empty(PlayerSaveManager.LoadWorld(_testUid, out _).GroundLoot ?? []);
    }
}
