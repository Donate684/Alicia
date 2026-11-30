using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ItemWikiTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task OwnedGlowderma_UnlocksOriginalWikiId_ReadSurvivesReconnectAndRediscovery()
    {
        using var c = new Context();
        var player = new SceneInterestManager { Uid = "owned" };
        player.Inventory.LoadFromSave(new() { FactoryItems = new() { ["item_plant_mushroom_1"] = 2 } }, c.Tables);
        Assert.Equal("item_plant_mushroom_1", c.Tables.ItemWikiEntries[11]);
        await c.Discover(player);
        Assert.True(player.Bitsets.Contains(2, 11)); Assert.True(player.Bitsets.Contains(3, 11));
        Assert.False(player.Bitsets.Contains(2, uint.MaxValue));
        var output = await c.Dispatch(player, CmdId.CsMarkWikiRead, Bytes(new CsMarkWikiRead { WikiIds = [11, 11, uint.MaxValue] }));
        Assert.Single(output);
        Assert.Equal((int)CmdId.ScBitsetRemove, output[0].Head.MsgId);
        Assert.Equal(new uint[] { 11 }, Read<ScBitsetRemove>(output[0].Body).Value);
        var reload = new SceneInterestManager { Uid = player.Uid };
        reload.Bitsets.LoadFromSave(PlayerSaveManager.LoadBitsets(player.Uid));
        // Item can have been consumed; historical discovery retains the wiki, without a new red dot.
        await c.Discover(reload);
        Assert.True(reload.Bitsets.Contains(2, 11)); Assert.False(reload.Bitsets.Contains(3, 11));
        Assert.Empty(await c.Dispatch(reload, CmdId.CsUnlockWiki, Bytes(new CsUnlockWiki { WikiId = 11 })));
        Assert.Empty(await c.Dispatch(reload, CmdId.CsMarkWikiRead, Bytes(new CsMarkWikiRead { WikiIds = [11] })));
    }

    [Fact]
    public async Task UnlockRpc_UsesWikiNamespace_RejectsUnknownAndUndiscovered()
    {
        using var c = new Context();
        var player = new SceneInterestManager { Uid = "rpc" };
        Assert.Empty(await c.Dispatch(player, CmdId.CsUnlockWiki, Bytes(new CsUnlockWiki { WikiId = 11 })));
        player.Bitsets.Set(1, [c.Tables.ItemNumericIds["item_plant_mushroom_1"]]);
        var output = await c.Dispatch(player, CmdId.CsUnlockWiki, Bytes(new CsUnlockWiki { WikiId = 11 }));
        Assert.Equal([2, 3], output.Select(f => Read<ScBitsetAdd>(f.Body).Type));
        Assert.All(output, f => Assert.Equal(new uint[] { 11 }, Read<ScBitsetAdd>(f.Body).Value));
        Assert.Empty(await c.Dispatch(player, CmdId.CsUnlockWiki, Bytes(new CsUnlockWiki { WikiId = uint.MaxValue })));
        Assert.Contains(11U, PlayerSaveManager.LoadBitsets(player.Uid).Bits[2]);
        Assert.Equal(new byte[] { 8, 11, 8, 64 }, Bytes(new CsMarkWikiRead { WikiIds = [11, 64] }));
    }

    [Fact]
    public async Task FailedPersistence_RollsBackUnlockAndRead_WithoutPublishingSuccess()
    {
        using var c = new Context();
        var player = new SceneInterestManager { Uid = "blocked" };
        File.WriteAllText(Path.Combine(c.Root, player.Uid), "blocks player directory");
        player.Bitsets.Set(1, [c.Tables.ItemNumericIds["item_plant_mushroom_1"]]);
        Assert.Empty(await c.Dispatch(player, CmdId.CsUnlockWiki, Bytes(new CsUnlockWiki { WikiId = 11 })));
        Assert.False(player.Bitsets.Contains(2, 11)); Assert.False(player.Bitsets.Contains(3, 11));
        await c.Discover(player);
        Assert.False(player.Bitsets.Contains(2, 11));
        player.Bitsets.Set(2, [11]); player.Bitsets.Set(3, [11]);
        Assert.Empty(await c.Dispatch(player, CmdId.CsMarkWikiRead, Bytes(new CsMarkWikiRead { WikiIds = [11] })));
        Assert.True(player.Bitsets.Contains(3, 11));
    }

    private static byte[] Bytes<T>(T value) { using var stream = new MemoryStream(); Serializer.Serialize(stream, value); return stream.ToArray(); }
    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));
    private sealed class Context : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-wiki-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets();
        }
        public Task Discover(SceneInterestManager player) => (Task)typeof(GameServer).GetMethod("SyncOwnedItemDiscoveryAsync", Flags)!
            .Invoke(_server, [new MemoryStream(), player, CancellationToken.None])!;
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch(SceneInterestManager player, CmdId cmd, byte[] body)
        {
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)cmd, body, new CsHead { UpSeqId = 98 }, "wiki-test", player, CancellationToken.None])!;
            byte[] bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(Root, true); }
    }
}
