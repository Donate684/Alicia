using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ChasmWaveCoreTests
{
    private const string Map="map01_lv006", Quest="mission_mai_e2m7_q#6c5683";

    [Fact]
    public async Task NormalQuestActivation_ReadsActualLiveCore_WithoutDeclaringItUsed()
    {
        using var c=new AnchorCoreStartupTests.Context(); c.PrepareWave();
        await c.SyncWave();
        Assert.Equal(LevelScriptState.Active,c.Player.LevelScripts.GetScriptState(Map,30002));
        Assert.False(Used(c));
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30002,"DialogFinished")!));
        Assert.True(c.Player.Missions.IsQuestProcessing(Quest));
        Assert.False(c.Player.IsEntityDead(30164));
    }

    [Fact]
    public async Task CapturedFalseUsedState_RepairsOnlyPureProperty_DurablyAndIdempotently()
    {
        using var c=new AnchorCoreStartupTests.Context(); c.PrepareWave(corrupted:true);
        string missions=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames=await c.MoveWave();
        Assert.False(Used(c)); Assert.False(c.Player.IsEntityDead(30164));
        Assert.True(c.Player.TryGetInteractiveBool(30164,"is_on",out bool on)&&on);
        Assert.Equal(missions,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        var update=Assert.Single(frames.Where(f=>f.Head.MsgId==49)
            .Select(f=>Serializer.Deserialize<ScSceneUpdateLevelScriptProperty>(new MemoryStream(f.Body))),p=>p.ScriptId==30002);
        Assert.False(update.ClientOperate); Assert.False(update.Properties["Used"].ValueBoolList[0]);
        Assert.DoesNotContain(frames,f=>f.Head.MsgId is 24 or 37 or 46 or 111 or 131);
        Assert.False(PlayerSaveManager.LoadLevelScripts(c.Player.Uid).PropertiesByScene[Map][30002]["Used"].ValueBoolList[0]);
        var again=await c.MoveWave(); Assert.DoesNotContain(again,f=>f.Head.MsgId==49);
    }

    [Theory]
    [InlineData("dead")]
    [InlineData("off")]
    [InlineData("hidden")]
    [InlineData("timeline")]
    [InlineData("stopped")]
    [InlineData("source")]
    public async Task ProgressedOrUnprovenStates_AreNotReset(string variant)
    {
        using var c=new AnchorCoreStartupTests.Context(); c.PrepareWave(corrupted:true);
        switch(variant)
        {
            case "dead":c.Player.MarkEntityKilled(30164);break;
            case "off":c.Player.UpdateInteractiveProperties(30164,new Dictionary<string,DynamicParameter>{["is_on"]=new(){ValueType=1,RealType=1,ValueBoolList=[false]}});break;
            case "hidden":c.Player.HideEntities([30164]);break;
            case "timeline":c.Player.LevelScripts.UpdateProperties(Map,30002,new(){["TimeLineFinished"]=new(){ValueType=1,RealType=1,ValueBoolList=[true]}},c.Scene);break;
            case "stopped":c.Player.LevelScripts.GetSceneRuntimes(Map)![30002].Blackboard["stop"]=new(){ValueType=3,RealType=3,ValueIntList=[-999]};break;
            case "source":c.Scene.ScriptsById[30002].EmbeddedActionMap+=" ";break;
        }
        await c.MoveWave(); Assert.True(Used(c));
    }

    [Fact]
    public async Task FailedPropertySave_DoesNotPublishOrMutate_AndRetriesNormally()
    {
        using var c=new AnchorCoreStartupTests.Context(); c.PrepareWave(corrupted:true);
        string blocker=Path.Combine(c.Root,c.Player.Uid,Alicia.Core.Server.SaveArchive.FileName);Directory.CreateDirectory(blocker);
        var frames=await c.MoveWave(); Assert.True(Used(c)); Assert.DoesNotContain(frames,f=>f.Head.MsgId==49);
        Directory.Delete(blocker);
        await c.MoveWave(); Assert.False(Used(c));
    }

    private static bool Used(AnchorCoreStartupTests.Context c) =>
        LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30002,"Used")!);
}
