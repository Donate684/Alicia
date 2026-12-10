using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed partial class TcpProtocolIntegrationTests : IDisposable
{
    private readonly string _testUid = $"alicia_test_{Guid.NewGuid():N}"[..20];
    private readonly GameServer _server = new();
    private TcpClient? _client;
    private NetworkStream? _stream;
    private readonly DirectoryInfo _saveRoot = Directory.CreateTempSubdirectory("alicia-tcp-");
    private readonly IDisposable _saveScope;

    public TcpProtocolIntegrationTests() => _saveScope = SaveBackupManager.UseIsolatedRoot(_saveRoot.FullName);

    public void Dispose()
    {
        _stream?.Dispose();
        _client?.Dispose();
        _server.Stop();
        _server.Dispose();

        _saveScope.Dispose();
        _saveRoot.Delete(recursive: true);
    }

    [Fact]
    public async Task Login_SceneLoad_MergeMsg_And_FactoryHsFb_WireRoundtrip()
    {
        int port = GetFreeTcpPort();
        _server.Start(port);

        _client = new TcpClient();
        await _client.ConnectAsync(IPAddress.Loopback, port);
        _stream = _client.GetStream();

        // 1. CsLogin -> expect ScLogin (matching UpSeqId=1) + ScEnterSceneNotify
        byte[] login = FrameCodec.Encode(CmdId.CsLogin, 1, new CsLogin
        {
            Uid = _testUid,
            Token = "test_token",
            ClientVersion = "0.1.4"
        });
        await _stream.WriteAsync(login.AsMemory(0, 1));
        await Task.Delay(50);
        await _stream.WriteAsync(login.AsMemory(1));

        var loginFrames = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var scLoginFrame = Assert.Single(loginFrames, f => f.Head.MsgId == (int)CmdId.ScLogin);
        Assert.Equal(1UL, scLoginFrame.Head.UpSeqId);
        Assert.Contains(loginFrames, f => f.Head.MsgId == (int)CmdId.ScSyncAllRoleScene);
        Assert.Contains(loginFrames, f => f.Head.MsgId == (int)CmdId.ScSyncAllMail);
        Assert.Contains(loginFrames, f => f.Head.MsgId == (int)CmdId.ScEnterSceneNotify);
        var wallet = Deserialize<ScSyncWallet>(Assert.Single(loginFrames, f => f.Head.MsgId == (int)CmdId.ScSyncWallet).Body);
        Assert.Equal(0, Assert.Single(wallet.MoneyList, m => m.Id == "item_gold").Amount);
        Assert.Equal(0, Assert.Single(wallet.MoneyList, m => m.Id == "item_diamond").Amount);
        var roster = Deserialize<ScSyncCharBagInfo>(Assert.Single(loginFrames, f => f.Head.MsgId == (int)CmdId.ScSyncCharBagInfo).Body);
        var administrator = Assert.Single(roster.CharInfo);
        var startingBag = Deserialize<ScItemBagSync>(Assert.Single(loginFrames, f => f.Head.MsgId == (int)CmdId.ScItemBagSync).Body);
        var sword = Assert.Single(startingBag.Depot.Values.SelectMany(d => d.InstList), g => g.Inst?.InstId == administrator.WeaponId);
        Assert.Equal("wpn_0015", sword.Id);
        Assert.True(PlayerSaveManager.TryLoadProfile(_testUid, out var saved, out var loadError), loadError);
        Assert.False(saved!.IsNewPlayer);
        Assert.Equal("wpn_0015", Assert.Single(saved.Inventory.Weapons).TemplateId);
        Assert.Equal(0, saved.Wallet.Gold);
        Assert.Equal(0, saved.Wallet.Diamond);
        var factoryFrame = Assert.Single(loginFrames, f => f.Head.MsgId == (int)CmdId.ScFactorySyncContext);
        var factory = Deserialize<ScFactorySyncContext>(factoryFrame.Body);
        Assert.Equal("test01", factory.CurrentRegion);
        // Full context calibrates the client's factory clock; zero would leave
        // subsequent epoch-stamped modifications queued indefinitely.
        Assert.InRange(factory.Tms, DateTimeOffset.UtcNow.AddMinutes(-1).ToUnixTimeMilliseconds(),
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        Assert.False(string.IsNullOrEmpty(factory.CurrentRegion));
        Assert.Contains(factory.Regions, r => r.Name == factory.CurrentRegion);
        Assert.All(factory.Regions, region =>
        {
            Assert.NotEmpty(region.Scenes);
            Assert.NotEmpty(region.Nodes);
            Assert.NotNull(region.Blackboard);
            var inventoryRoot = Assert.Single(region.Nodes, n => n.NodeId == region.Blackboard!.InventoryNodeId);
            Assert.Equal(1, inventoryRoot.NodeType);
            Assert.Equal(region.Name, inventoryRoot.Transform!.SceneName);
            Assert.Empty(inventoryRoot.Components);
            Assert.Empty(inventoryRoot.ComponentPos);
        });

        // A client can still send activation from its previous scene before preparing the full scene state.
        await SendFrameAsync(_stream, CmdId.CsSceneSetLevelScriptActive, seqId: 100, new CsSceneSetLevelScriptActive
        {
            SceneName = "map01_dg003", ScriptId = 10002, IsActive = true
        });
        await SendFrameAsync(_stream, CmdId.CsFlushSync, seqId: 101, new CsFlushSync());
        var earlyFrames = await ReadFramesUntilAsync(_stream, CmdId.ScFlushSync, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(earlyFrames, f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptStateNotify);

        // 2. CsSceneLoadFinish -> expect ScObjectEnterView + ScSyncAttr + ScCharSyncStatus + ScSelfSceneInfo(UpSeqId=2)
        await SendFrameAsync(_stream, CmdId.CsSceneLoadFinish, seqId: 2, new CsSceneLoadFinish());
        var loadFrames = await ReadFramesUntilAsync(_stream, CmdId.ScSelfSceneInfo, TimeSpan.FromSeconds(5));
        var selfInfoFrame = Assert.Single(loadFrames, f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        Assert.Equal(2UL, selfInfoFrame.Head.UpSeqId);
        var selfInfo = Deserialize<ScSelfSceneInfo>(selfInfoFrame.Body);
        Assert.NotNull(selfInfo.Detail);
        Assert.NotEmpty(selfInfo.Detail!.CharList);
        Assert.NotNull(selfInfo.Empty);

        // 3. CsMergeMsg wrapping CsPing(UpSeqId=10) + CsFlushSync(UpSeqId=11)
        byte[] sub1 = FrameCodec.Encode(CmdId.CsPing, 10, new CsPing { ClientTime = 12345 });
        byte[] sub2 = FrameCodec.Encode(CmdId.CsFlushSync, 11, new CsFlushSync());
        byte[] mergedBytes = [.. sub1, .. sub2];
        await SendFrameAsync(_stream, CmdId.CsMergeMsg, seqId: 12, new CsMergeMsg { Msg = mergedBytes });

        var mergeFrames = await ReadFramesUntilAsync(_stream, CmdId.ScFlushSync, TimeSpan.FromSeconds(3));
        Assert.Contains(mergeFrames, f => f.Head.MsgId == (int)CmdId.ScPing && f.Head.UpSeqId == 10);
        Assert.Contains(mergeFrames, f => f.Head.MsgId == (int)CmdId.ScFlushSync && f.Head.UpSeqId == 11);

        // 4. CsFactoryHsFb -> must reply ScFactoryHs (CmdId 221) with matching UpSeqId=13
        await SendFrameAsync(_stream, CmdId.CsFactoryHsFb, seqId: 13, new CsFactoryHsFb
        {
            Name = "hub_factory",
            Undo = false,
            NodeIdList = [1]
        });
        var hsFrames = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryHs, TimeSpan.FromSeconds(3));
        var hsFrame = Assert.Single(hsFrames, f => f.Head.MsgId == (int)CmdId.ScFactoryHs);
        Assert.Equal(13UL, hsFrame.Head.UpSeqId);

        // 5. CsItemBagBagToFactoryDepot -> ScItemBagSyncModify must carry matching UpSeqId=14
        await SendFrameAsync(_stream, CmdId.CsItemBagBagToFactoryDepot, seqId: 14, new CsItemBagBagToFactoryDepot
        {
            GridList = [0]
        });
        var depotFrames = await ReadFramesUntilAsync(_stream, CmdId.ScItemBagBagToFactoryDepot, TimeSpan.FromSeconds(3));
        var modFrame = Assert.Single(depotFrames, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify);
        Assert.Equal(14UL, modFrame.Head.UpSeqId);

        // Factory deltas are buffered by the client until ScFactoryModify commits them.
        await SendFrameAsync(_stream, CmdId.CsFactoryQuickbarSetOne, seqId: 15,
            new CsFactoryQuickbarSetOne { Type = 1, Index = 0, ItemId = "item_port_power_pole_2" });
        var setFrames = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryCommonRet, TimeSpan.FromSeconds(3));
        Assert.Equal(new[] { CmdId.ScFactoryModifyQuickbar, CmdId.ScFactoryModify, CmdId.ScFactoryCommonRet },
            setFrames.Select(f => (CmdId)f.Head.MsgId));
        Assert.Equal(15UL, setFrames[^1].Head.UpSeqId);
        var quickbar = Assert.Single(Deserialize<ScFactoryModifyQuickbar>(setFrames[0].Body).Quickbars);
        Assert.Equal("item_port_power_pole_2", quickbar.List[0]);

        await SendFrameAsync(_stream, CmdId.CsFactoryQuickbarMoveOne, seqId: 16,
            new CsFactoryQuickbarMoveOne { Type = 1, FromIndex = 0, ToIndex = 1 });
        var moveFrames = await ReadFramesUntilAsync(_stream, CmdId.ScFactoryCommonRet, TimeSpan.FromSeconds(3));
        Assert.Equal(new[] { CmdId.ScFactoryModifyQuickbar, CmdId.ScFactoryModify, CmdId.ScFactoryCommonRet },
            moveFrames.Select(f => (CmdId)f.Head.MsgId));
        Assert.Equal(16UL, moveFrames[^1].Head.UpSeqId);
        var moved = Assert.Single(Deserialize<ScFactoryModifyQuickbar>(moveFrames[0].Body).Quickbars);
        Assert.Equal("item_port_power_pole_2", moved.List[1]);
        Assert.Empty(moved.List[0]);

        // 6. Verify live debug snapshot reflects connected session
        string debugJson = _server.GetDebugStateJson();
        using var debugState = JsonDocument.Parse(debugJson);
        var snapshot = Assert.Single(debugState.RootElement.GetProperty("sessions").EnumerateArray());
        Assert.Equal(_testUid, snapshot.GetProperty("uid").GetString());
        Assert.Equal("map01_dg003", snapshot.GetProperty("scene").GetString());
        Assert.False(snapshot.GetProperty("npcSceneLoading").GetBoolean());
        var npcPlacements = snapshot.GetProperty("npcPlacements").EnumerateArray().ToDictionary(n => n.GetProperty("id").GetUInt64());
        Assert.Equal(6, npcPlacements.Count);
        Assert.False(npcPlacements[167].GetProperty("eligible").GetBoolean());
        Assert.False(npcPlacements[167].GetProperty("streamed").GetBoolean());
        Assert.Equal("default-hidden-awaiting-show", npcPlacements[167].GetProperty("reason").GetString());

        // A story grant is an incremental update. Replaying the login snapshot duplicates char key 1.
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var sessions = (ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)>)
            typeof(GameServer).GetField("_sessions", flags)!.GetValue(_server)!;
        var session = Assert.Single(sessions.Values);
        await (Task)typeof(GameServer).GetMethod("TransitionToSceneForStoryAsync", flags)!
            .Invoke(_server, [session.Stream, session.Interest, "map01_dg001", "mission_mai_e1m1", CancellationToken.None])!;
        var transition = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(transition, f => f.Head.MsgId == (int)CmdId.ScSyncCharBagInfo);
        var added = Deserialize<ScCharBagAddChar>(Assert.Single(transition, f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar).Body);
        Assert.NotNull(added.Character);
        Assert.Equal(2UL, added.Character.ObjId);
        Assert.Equal("chr_0004_pelica", added.Character.TemplateId);
        Assert.NotNull(added.Character.BattleInfo);
        Assert.NotNull(added.Character.SkillInfo);
        var team = Deserialize<ScCharBagSetTeam>(Assert.Single(transition, f => f.Head.MsgId == (int)CmdId.ScCharBagSetTeam).Body);
        Assert.Equal(new ulong[] { 1, 2 }, team.CharTeam);
        var inventory = Deserialize<ScItemBagSyncModify>(Assert.Single(transition, f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify).Body);
        var staff = Assert.Single(inventory.Depot.Values.SelectMany(d => d.InstList), g => g.Inst?.InstId == added.Character.WeaponId);
        Assert.Equal("wpn_0017", staff.Id);
        Assert.True(transition.FindIndex(f => f.Head.MsgId == (int)CmdId.ScItemBagSyncModify) <
            transition.FindIndex(f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar));
        Assert.True(transition.FindIndex(f => f.Head.MsgId == (int)CmdId.ScCharBagAddChar) <
            transition.FindIndex(f => f.Head.MsgId == (int)CmdId.ScCharBagSetTeam));
        await (Task)typeof(GameServer).GetMethod("TransitionToSceneForStoryAsync", flags)!
            .Invoke(_server, [session.Stream, session.Interest, "map01_lv001", "mission_mai_e1m1", CancellationToken.None])!;
        var enteredWorld = await ReadFramesUntilAsync(_stream, CmdId.ScEnterSceneNotify, TimeSpan.FromSeconds(5));
        var sceneEntry = Deserialize<ScEnterSceneNotify>(Assert.Single(enteredWorld, f => f.Head.MsgId == (int)CmdId.ScEnterSceneNotify).Body);
        Assert.Equal(518.77f, sceneEntry.Position!.X);
        Assert.Equal(105.95f, sceneEntry.Position.Y);
        Assert.Equal(218.43f, sceneEntry.Position.Z);
    }

    private static int GetFreeTcpPort()
    {
        using var l = new TcpListener(IPAddress.Loopback, 0);
        l.Start();
        return ((IPEndPoint)l.LocalEndpoint).Port;
    }

    private static async Task SendFrameAsync<T>(NetworkStream stream, CmdId cmdId, ulong seqId, T payload) where T : class
    {
        byte[] frame = FrameCodec.Encode(cmdId, seqId, payload);
        await stream.WriteAsync(frame);
        await stream.FlushAsync();
    }

    private static async Task<List<(CsHead Head, byte[] Body)>> ReadFramesUntilAsync(
        NetworkStream stream,
        CmdId targetCmd,
        TimeSpan timeout)
    {
        var frames = new List<(CsHead Head, byte[] Body)>();
        using var cts = new CancellationTokenSource(timeout);
        byte[] lenBuf = new byte[3];

        while (!cts.IsCancellationRequested)
        {
            await stream.ReadExactlyAsync(lenBuf, 0, 3, cts.Token);
            int headLen = lenBuf[0];
            int bodyLen = lenBuf[1] | (lenBuf[2] << 8);

            byte[] headBuf = new byte[headLen];
            await stream.ReadExactlyAsync(headBuf, 0, headLen, cts.Token);

            byte[] bodyBuf = new byte[bodyLen];
            if (bodyLen > 0)
                await stream.ReadExactlyAsync(bodyBuf, 0, bodyLen, cts.Token);

            using var ms = new MemoryStream(headBuf);
            var head = Serializer.Deserialize<CsHead>(ms);
            frames.Add((head, bodyBuf));

            if (head.MsgId == (int)targetCmd)
                return frames;
        }

        throw new TimeoutException($"Timed out waiting for {targetCmd}");
    }

    private static T Deserialize<T>(byte[] body)
    {
        using var ms = new MemoryStream(body);
        return Serializer.Deserialize<T>(ms);
    }
}
