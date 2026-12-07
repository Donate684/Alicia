using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class DestructibleWallTests
{
    [Theory]
    [InlineData("map01_lv005", 30203UL, "mission_mai_e2m2", "mission_mai_e2m2_q#4")]
    [InlineData("map01_lv006", 30576UL, "mission_mai_e2m6", "mission_mai_e2m6_q#d4a60c")]
    public async Task ActualDefaultEvent_BreaksPersistentAnimatorPropertyAndRealQuest_WithoutKillingActorOrRepeatingEffects(
        string scene, ulong actorId, string missionId, string questId)
    {
        using var c=new Context();c.Enter(scene,actorId);
        c.Player.Missions.LoadFromSave(new() { TrackMissionId=missionId,Missions=[new() { MissionId=missionId,MissionState=2 }],
            Quests=[new() { QuestId=questId,QuestState=2 }] },c.Tables.Missions);
        var request=new CsSceneInteractiveEventTrigger { SceneName=scene,Id=actorId,EventName="default",
            Properties=new() { ["is_broken"]=new() { ValueType=1,ValueBoolList=[false] },["is_enabled"]=new() { ValueType=1,ValueBoolList=[false] } } };
        var frames=await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger,request);
        var update=Read<ScSceneUpdateInteractiveProperty>(Assert.Single(frames,f=>f.Head.MsgId==28 && Read<ScSceneUpdateInteractiveProperty>(f.Body).Id==actorId).Body);
        Assert.True(update.Properties["is_broken"].ValueBoolList.Single());Assert.False(update.ClientOperate);Assert.Single(update.Properties);
        Assert.Equal(77UL,Assert.Single(frames,f=>f.Head.MsgId==56).Head.UpSeqId);
        Assert.False(c.Player.IsEntityDead(actorId));Assert.DoesNotContain(frames,f=>f.Head.MsgId==32);
        Assert.False(c.Player.Missions.IsQuestProcessing(questId));
        Assert.True(PlayerSaveManager.LoadWorld(c.Player.Uid,out _).InteractivePropertiesByScene[scene][actorId]["is_broken"].ValueBoolList.Single());
        string missions=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var repeat=await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger,request);
        Assert.All(repeat,f=>Assert.True(f.Head.MsgId is 28 or 56));
        Assert.Equal(missions,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        var world=PlayerSaveManager.LoadWorld(c.Player.Uid,out _);
        c.Player.LoadSaves(c.Player.Uid,world,new(),c.Player.Missions.ExportSave(),new(),c.Tables);
        c.Player.InitializeScene(c.Levels.GetScene(scene),scene,c.Tables.GetSceneId(scene),c.Player.Position,new(),false);
        Assert.True(c.Player.TryGetInteractiveBool(actorId,"is_broken",out bool broken)&&broken);
        Assert.False(c.Player.IsEntityDead(actorId));
    }

    [Theory]
    [InlineData("wrong-event")]
    [InlineData("foreign")]
    [InlineData("hidden")]
    [InlineData("dead")]
    [InlineData("save-failure")]
    public async Task InvalidOrFailedSave_DoesNotPublishBreakOrAdvanceState(string variant)
    {
        using var c=new Context();c.Enter("map01_lv005",30203);
        if(variant=="hidden")c.Player.HideEntities([30203]);
        if(variant=="dead")c.Player.MarkEntityKilled(30203);
        if(variant=="save-failure")File.WriteAllText(Path.Combine(c.Root,c.Player.Uid),"blocks save");
        string before=JsonSerializer.Serialize(c.Player.ExportWorldSave());
        var frames=await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger,new CsSceneInteractiveEventTrigger {
            SceneName=variant=="foreign"?"map01_lv003":"map01_lv005",Id=30203,EventName=variant=="wrong-event"?"activate":"default" });
        Assert.DoesNotContain(frames,f=>f.Head.MsgId==28);Assert.Equal(before,JsonSerializer.Serialize(c.Player.ExportWorldSave()));
    }

    [Fact]
    public async Task SameOriginalTemplate_OnOtherMapUsesSameStateContract()
    {
        using var c=new Context();
        var scene=c.Levels.Scenes.Values.First(s=>s.SceneId!="map01_lv005" && s.Interactives.Any(i=>i.EntityDataIdKey=="int_destructible_union"));
        var actor=scene.Interactives.First(i=>i.EntityDataIdKey=="int_destructible_union");c.Enter(scene.SceneId,actor.LevelLogicId);
        var frames=await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger,new CsSceneInteractiveEventTrigger { SceneName=scene.SceneId,Id=actor.LevelLogicId,EventName="default" });
        Assert.Contains(frames,f=>f.Head.MsgId==28 && Read<ScSceneUpdateInteractiveProperty>(f.Body).Properties.ContainsKey("is_broken"));
        Assert.False(c.Player.IsEntityDead(actor.LevelLogicId));
    }

    [Theory]
    [InlineData("map01_lv003", 1583UL)]
    [InlineData("int_destructible_box", 0UL)]
    [InlineData("int_destructible_rock2", 0UL)]
    public async Task AllDestructibleTemplates_SetIsBrokenOnDefaultEvent(string sceneOrTpl, ulong explicitId)
    {
        using var c=new Context();
        var scene=explicitId>0
            ? c.Levels.GetScene(sceneOrTpl)!
            : c.Levels.Scenes.Values.First(s=>s.Interactives.Any(i=>i.EntityDataIdKey==sceneOrTpl));
        var actor=explicitId>0
            ? scene.InteractivesById[explicitId]
            : scene.Interactives.First(i=>i.EntityDataIdKey==sceneOrTpl);
        c.Enter(scene.SceneId,actor.LevelLogicId);
        var frames=await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger,new CsSceneInteractiveEventTrigger { SceneName=scene.SceneId,Id=actor.LevelLogicId,EventName="default" });
        var update=Read<ScSceneUpdateInteractiveProperty>(Assert.Single(frames,f=>f.Head.MsgId==28 && Read<ScSceneUpdateInteractiveProperty>(f.Body).Id==actor.LevelLogicId).Body);
        Assert.True(update.Properties["is_broken"].ValueBoolList.Single());
        Assert.False(c.Player.IsEntityDead(actor.LevelLogicId));
    }

    [Fact]
    public async Task AttackedAutoSwitch_PropagatesThroughWireToDoor()
    {
        using var c = new Context();
        c.Enter("map01_lv005", 60094);
        c.Player.RevealEntities(c.Levels.GetScene("map01_lv005")!, [60022, 60097]);

        var openFrames = await c.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = "map01_lv005",
            Id = 60094,
            Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        var opened = Read<ScSceneUpdateInteractiveProperty>(Assert.Single(openFrames,
            f => f.Head.MsgId == 28 && Read<ScSceneUpdateInteractiveProperty>(f.Body).Id == 60097).Body);
        Assert.True(opened.Properties["is_opened"].ValueBoolList.Single());

        var closeFrames = await c.Dispatch(CmdId.CsSceneUpdateInteractiveProperty, new CsSceneUpdateInteractiveProperty
        {
            SceneName = "map01_lv005",
            Id = 60094,
            Properties = new() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] } }
        });
        var closed = Read<ScSceneUpdateInteractiveProperty>(Assert.Single(closeFrames,
            f => f.Head.MsgId == 28 && Read<ScSceneUpdateInteractiveProperty>(f.Body).Id == 60097).Body);
        Assert.False(closed.Properties["is_opened"].ValueBoolList.Single());
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "wall-test" };
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-wall-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public void Enter(string scene, ulong id)
        {
            var data = Levels.GetScene(scene)!;var actor = data.InteractivesById[id];
            Player.LoadSaves(Player.Uid,new() { SceneName=scene, PosX=actor.Position.X,PosY=actor.Position.Y,PosZ=actor.Position.Z },new(),new(),new(),Tables);
            Player.InitializeScene(data,scene,Tables.GetSceneId(scene),Player.Position,new(),false);
            Player.RevealEntities(data,[id]);
        }
        public Task<List<(CsHead Head, byte[] Body)>> Apply(ScriptExecutionOutput output) => InvokeAsync(s => _server.Story.ApplyScriptEffectsAsync(_server.CreateContext(s, Player, CancellationToken.None), Player.CurrentScene, Array.Empty<int>(), output));
        public Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            return Invoke("DispatchCommandCoreAsync", [(int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "wall-test", Player, CancellationToken.None]);
        }
        private Task<List<(CsHead Head, byte[] Body)>> Invoke(string method, object?[] args) =>
            InvokeAsync(s => (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(_server, new object?[] { s }.Concat(args).ToArray())!);
        private static async Task<List<(CsHead Head, byte[] Body)>> InvokeAsync(Func<Stream, Task> action)
        {
            using var stream = new MemoryStream();
            await action(stream);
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
