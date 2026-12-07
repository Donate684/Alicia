using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ChasmWaveArrivalTests
{
    private const string Map="map01_lv006";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SceneReloadReadsActualCoreBeforePublishingActiveScript(bool coreOn)
    {
        using var context = new AnchorCoreStartupTests.Context();
        context.Enter("mission_mai_e2m6_q#d4a60c");
        var player = context.Player;
        player.Position = new Vector(741.2431f, 48.940277f, 739.78424f);
        player.LevelScripts.ForceSetState(Map, 30003, LevelScriptState.Active, context.Scene);
        player.UpdateInteractiveProperties(30165, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(coreOn) });
        Assert.False(player.IsEntityVisible(30165));
        var frames = await context.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = Map });
        int self = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScSelfSceneInfo);
        Assert.True(self >= 0);
        var state = Read<ScSelfSceneInfo>(frames[self].Body).LevelScripts.Single(script => script.ScriptId == 30003);
        Assert.Equal(!coreOn, state.Properties["Used"].ValueBoolList.Single());
        if (coreOn)
        {
            Assert.Contains(frames.Take(self).Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
                .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList),
                actor => actor.CommonInfo!.Id == 30165 && actor.Properties["is_on"].ValueBoolList.Single());
        }
    }

    [Theory]
    [InlineData("mission_mai_e2m6_q#4e0870", false, true)]
    [InlineData("mission_mai_e2m6_q#b6ef7f", true, true)]
    [InlineData("mission_mai_e2m6_q#b6ef7f", false, true)]
    [InlineData("mission_mai_e2m6_q#b6ef7f", true, false)]
    public async Task OldMinesApproach_StartsNativeWavesWithLiveCore(string quest, bool gateOpen, bool coreOn)
    {
        using var context = new AnchorCoreStartupTests.Context();
        context.Enter(quest);
        var player = context.Player;
        player.LevelScripts.SyncScene(Map, context.Scene);
        player.UpdateInteractiveProperties(10012, new Dictionary<string, DynamicParameter> { ["is_opened"] = Bool(gateOpen) });
        player.UpdateInteractiveProperties(30165, new Dictionary<string, DynamicParameter> { ["is_on"] = Bool(coreOn) });
        var position = new Vector(583.715f, 48.815f, 668.283f);
        Assert.True(SceneTriggerGeometry.Contains(context.Scene.InteractivesById[30191], position));
        var frames = await context.MoveWave(position);

        bool shouldStart = coreOn;
        Assert.Equal(shouldStart, player.LevelScripts.GetScriptState(Map, 30003) == LevelScriptState.Active);
        Assert.True(player.Missions.IsQuestProcessing(quest));
        if (!shouldStart) return;

        Assert.False(LevelScriptManager.IsBoolTrue(player.LevelScripts.GetProperty(Map, 30003, "Used")!));
        int startup = frames.FindIndex(frame => frame.Head.MsgId == 37 &&
            Read<ScSceneLevelScriptStateNotify>(frame.Body).ScriptId == 30003);
        Assert.True(startup >= 0);
        var actors = frames.Take(startup).Where(frame => frame.Head.MsgId == 21)
            .SelectMany(frame => Read<ScObjectEnterView>(frame.Body).Detail!.InteractiveList)
            .Select(actor => actor.CommonInfo!.Id).ToHashSet();
        Assert.All(new ulong[] { 30035, 30036, 30165, 30191, 30202 }, id => Assert.Contains(id, actors));
    }

    private static DynamicParameter Bool(bool value) =>
        new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    [Fact]
    public async Task FirstApproach_StartsControllerFarBeyondAoi_WithNativeDependenciesBefore37()
    {
        using var c=new AnchorCoreStartupTests.Context();c.PrepareWave(quest:"mission_mai_e2m7_q#b21388");
        string before=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames=await c.MoveWave(new(439.6481f,61.044403f,515.87634f));
        Assert.Equal(LevelScriptState.Active,c.Player.LevelScripts.GetScriptState(Map,30002));
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        int active=frames.FindIndex(f=>f.Head.MsgId==37 && Read<ScSceneLevelScriptStateNotify>(f.Body).ScriptId==30002);
        Assert.True(active>=0);
        foreach(ulong id in new ulong[]{30164,30201,30033,30105,30107})
        {
            Assert.True(c.Player.IsEntityVisible(id));
            Assert.Contains(frames.Take(active).Where(f=>f.Head.MsgId==21)
                .SelectMany(f=>Read<ScObjectEnterView>(f.Body).Detail!.InteractiveList),a=>a.CommonInfo!.Id==id);
        }
        var beatTrigger = c.Scene.InteractivesById[30105];
        Assert.False(SceneTriggerGeometry.Contains(beatTrigger, c.Player.Position));
        await c.MoveWave(new(436.30206f,61.067093f,516.8859f));
        Assert.True(SceneTriggerGeometry.Contains(beatTrigger, c.Player.Position));
        Assert.True(c.Player.IsEntityVisible(30105));
        await c.MoveWave(new(409.2282f,61.254467f,521.0391f));
        Assert.True(SceneTriggerGeometry.Contains(c.Scene.InteractivesById[30105], c.Player.Position));
        Assert.True(c.Player.IsEntityVisible(30033));
        Assert.True(c.Player.IsEntityVisible(30201));Assert.True(c.Player.IsEntityVisible(30164));
        Assert.DoesNotContain(frames,f=>f.Head.MsgId is 24 or 46 or 111);
    }

    [Fact]
    public async Task NativeOriginRequest_UsesSourcePropertyRatherThanSaveGroupActorTransform()
    {
        using var c=new AnchorCoreStartupTests.Context();c.PrepareWave();await c.SyncWave();
        string missions=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames=await c.Dispatch(CmdId.CsSceneTeleport,new CsSceneTeleport{SceneName=Map,Position=new(),Rotation=new(),TeleportReason=1});
        var reply=Assert.Single(frames.Where(f=>f.Head.MsgId==46).Select(f=>Read<ScSceneTeleport>(f.Body)));
        Assert.NotNull(reply.Position);
        Assert.Equal(421.87f,reply.Position.X);Assert.Equal(62.08f,reply.Position.Y);Assert.Equal(520.98f,reply.Position.Z);
        Assert.Equal(reply.Position.X,c.Player.Position.X);
        Assert.Equal(missions,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.Equal(421.87f,PlayerSaveManager.LoadWorld(c.Player.Uid,out _).PosX);
    }

    [Theory]
    [InlineData("hidden")]
    [InlineData("dead")]
    [InlineData("ambiguous")]
    [InlineData("bad-property")]
    public async Task UnprovenReturnPoint_DoesNotSendPlayerToOrigin(string variant)
    {
        using var c=new AnchorCoreStartupTests.Context();c.PrepareWave();await c.SyncWave();
        switch(variant)
        {
            case "hidden":c.Player.HideEntities([30201]);break;
            case "dead":c.Player.MarkEntityKilled(30201);break;
            case "ambiguous":
                var other=c.Player.LevelScripts.GetSceneRuntimes(Map)![30001];
                other.State=LevelScriptState.Active;
                other.Blackboard["saveGroupId"]=new(){ValueType=3,RealType=13,ValueIntList=[30194]};
                other.Properties["Used"]=new(){ValueType=1,RealType=1,ValueBoolList=[false]};
                break;
            case "bad-property":c.Player.UpdateInteractiveProperties(30201,new Dictionary<string,DynamicParameter>{["position"]=new(){ValueType=6,RealType=11,ValueFloatList=[float.NaN,1,1]}});break;
        }
        float x=c.Player.Position.X,y=c.Player.Position.Y,z=c.Player.Position.Z;
        Assert.False(ScriptReturnPointResolver.TryResolve(c.Scene,c.Player,out _));
        var frames=await c.Dispatch(CmdId.CsSceneTeleport,new CsSceneTeleport{SceneName=Map,Position=new(),TeleportReason=1});
        var reply=Assert.Single(frames.Where(f=>f.Head.MsgId==46).Select(f=>Read<ScSceneTeleport>(f.Body)));
        Assert.NotNull(reply.Position);
        Assert.Equal(x,reply.Position.X);Assert.Equal(y,reply.Position.Y);Assert.Equal(z,reply.Position.Z);
    }

    [Fact]
    public async Task OrdinaryNonzeroTeleport_RemainsUnchanged()
    {
        using var c=new AnchorCoreStartupTests.Context();c.PrepareWave();await c.SyncWave();
        await c.Dispatch(CmdId.CsSceneTeleport,new CsSceneTeleport{SceneName=Map,Position=new(350,65,650),TeleportReason=1});
        Assert.Equal(350,c.Player.Position.X);Assert.Equal(650,c.Player.Position.Z);
    }
    private static T Read<T>(byte[] bytes)=>Serializer.Deserialize<T>(new MemoryStream(bytes));
}
