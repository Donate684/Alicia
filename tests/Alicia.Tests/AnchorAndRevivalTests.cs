using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public class AnchorAndRevivalTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ReloadAnchor_RequiresSavedDialog(bool finished)
    {
        const string map = "map01_lv006", quest = "mission_mai_e2m7_q#6c5683";
        using var c = new AnchorCoreStartupTests.Context();
        c.PrepareWave();
        var p = c.Player;
        p.LevelScripts.ForceSetState(map, 30002, LevelScriptState.Active, c.Scene);
        p.LevelScripts.UpdateProperties(map, 30002, new()
        {
            ["Used"] = Flag(true), ["TimeLineFinished"] = Flag(true), ["DialogFinished"] = Flag(finished)
        }, c.Scene);
        p.UpdateInteractiveProperties(30164, new Dictionary<string, DynamicParameter> { ["is_on"] = Flag(false) });
        p.MarkEntityKilled(30164);
        long cards = p.Inventory.GetTotalCount("item_expcard_2_1");
        await c.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = map });
        Assert.Equal(cards + (finished ? 221 : 0), p.Inventory.GetTotalCount("item_expcard_2_1"));
        Assert.Equal(!finished, p.Missions.IsQuestProcessing(quest));
        Assert.True(p.IsEntityDead(30164));
        Assert.True(p.TryGetInteractiveBool(30164, "is_on", out var on) && !on);
    }

    private static DynamicParameter Flag(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    [Theory]
    [InlineData("dead")]
    [InlineData("alive")]
    [InlineData("missing")]
    [InlineData("rift")]
    [InlineData("save-error")]
    public async Task Potion_OnlyRefreshesCommittedRevival(string mode)
    {
        using var c = new AnchorCoreStartupTests.Context();
        var p = c.Player;
        p.LoadSaves(p.Uid, new() { SceneName = "map01_lv006", OwnedChars = ["chr_0003_endmin", "chr_0004_pelica"] },
            new() { BagGrids = [new() { GridIndex = 2, Id = "item_rev_potion_1", Count = 2 }] }, new(), new(), c.Tables);
        p.Teams[0].CharTeam = [1, 2];
        p.CharStates[1] = (10, 0, false);
        p.CharStates[2] = (0, 0.4f, true);
        p.SyncCharStateToProfile(2);
        if (mode == "rift") p.Dungeons.ActiveRun = new() { SceneName = p.CurrentScene };
        if (mode == "save-error") File.WriteAllText(Path.Combine(c.Root, p.Uid), "block");
        var frames = await c.Dispatch(CmdId.CsItemBagUseItem, new CsItemBagUseItem
        {
            GridIndex = 2, Count = 1, CharInstIdList = mode == "missing" ? [] : [mode == "alive" ? 1UL : 2UL]
        });
        bool success = mode == "dead";
        var reply = Assert.Single(frames, f => f.Head.MsgId == (int)CmdId.ScItemBagUseItem);
        Assert.Equal(success, Serializer.Deserialize<ScItemBagUseItem>(new MemoryStream(reply.Body)).Result == (int)EUseItemResult.Ok);
        Assert.Equal(success ? 1 : 2, p.Inventory.BagGrids[2].Count);
        Assert.Equal(10, p.CharStates[1].Hp);
        Assert.Equal(!success, p.CharStates[2].IsDead);
        var refresh = frames.Where(f => f.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        if (!success) { Assert.Empty(refresh); return; }
        Assert.Equal((150d, 0.4f, false), p.CharStates[2]);
        var info = Serializer.Deserialize<ScSelfSceneInfo>(new MemoryStream(Assert.Single(refresh).Body));
        Assert.Equal(4, info.SelfInfoReason);
        Assert.Equal(new ulong[] { 2 }, info.ReviveChars);
        Assert.False(PlayerSaveManager.LoadWorld(p.Uid, out _).CharProfiles["chr_0004_pelica"].IsDead);
    }
}
