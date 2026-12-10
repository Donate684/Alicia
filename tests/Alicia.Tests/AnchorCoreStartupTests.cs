using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class AnchorCoreStartupTests
{
    private const string Mission = "mission_mai_e2m5", Map = "map01_lv006", TargetQuest = "mission_mai_e2m5_q#14";

    [Fact]
    public async Task LiveUnusedCore_StartsOnlyReviewedOwner_WithoutUsedCutsceneBranchOrQuestCredit()
    {
        using var c = new Context(); c.Prepare();
        Assert.Equal(LevelScriptState.Enabled,c.Player.LevelScripts.GetScriptState(Map,30001));
        string before = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames = await c.Move();
        Assert.Equal(LevelScriptState.Active,c.Player.LevelScripts.GetScriptState(Map,30001));
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30001,"Used")!));
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30001,"TimeLineFinished")!));
        Assert.True(c.Player.IsEntityVisible(30462)); Assert.False(c.Player.IsEntityDead(30462));
        Assert.False(c.Player.ExportWorldSave().HiddenEntitiesByScene?.GetValueOrDefault(Map)?.Contains(30462) == true);
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.DoesNotContain(frames,f=>f.Head.MsgId is 24 or 46 or 111 or 131);
        Assert.Contains(frames.Where(f=>f.Head.MsgId==37).Select(f=>Read<ScSceneLevelScriptStateNotify>(f.Body)),
            s=>s.ScriptId==30001 && s.State==3);
        Assert.Equal(3,PlayerSaveManager.LoadLevelScripts(c.Player.Uid).StatesByScene[Map][30001]);
        var again=await c.Move();
        Assert.DoesNotContain(again.Where(f=>f.Head.MsgId==37).Select(f=>Read<ScSceneLevelScriptStateNotify>(f.Body)),s=>s.ScriptId==30001);
    }

    [Theory]
    [InlineData("earlier")]
    [InlineData("dead")]
    [InlineData("off")]
    [InlineData("hidden")]
    [InlineData("disabled")]
    [InlineData("used")]
    [InlineData("changed-source")]
    public async Task OtherStageOrUnprovenActorState_DoesNotStartWaveOwner(string variant)
    {
        using var c = new Context(); c.Prepare(variant=="earlier" ? "mission_mai_e2m5_q#09" : TargetQuest);
        switch(variant)
        {
            case "dead":c.Player.MarkEntityKilled(30462);break;
            case "off":c.Player.UpdateInteractiveProperties(30462,new Dictionary<string,DynamicParameter>(){["is_on"]=new(){ValueType=1,RealType=1,ValueBoolList=[false]}});break;
            case "hidden":c.Player.HideEntities([30462]);break;
            case "disabled":c.Player.LevelScripts.DeactivateScripts(Map,[30001]);break;
            case "used":c.Player.LevelScripts.UpdateProperties(Map,30001,new(){["Used"]=new(){ValueType=1,RealType=1,ValueBoolList=[true]}},c.Scene);break;
            case "changed-source":c.Scene.ScriptsById[30001].EmbeddedActionMap += " ";break;
        }
        await c.Move();
        Assert.NotEqual(LevelScriptState.Active,c.Player.LevelScripts.GetScriptState(Map,30001));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    internal sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-anchor-core-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneData Scene { get; private set; } = null!;
        public SceneInterestManager Player { get; } = new() { Uid = "anchor-core-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets(); Scene = levels.GetScene(Map)!;
        }
        public void Enter(string quest) => Player.LoadSaves(Player.Uid,
            new() { SceneName = Map, PosX = 683.75f, PosY = 68.53f, PosZ = 120.48f },
            new(), StoryNpcTrackingTests.At(Tables.Missions.GetQuestOwner(quest)!.MissionId, quest), new(), Tables);
        public void Enter(string quest, string scene, Vector position)
        {
            Player.LoadSaves(Player.Uid, new() { SceneName = scene, PosX = position.X, PosY = position.Y, PosZ = position.Z },
                new(), StoryNpcTrackingTests.At(Tables.Missions.GetQuestOwner(quest)!.MissionId, quest), new(), Tables);
            Scene = ((IServerTransport)_server).LevelData.GetScene(scene)!;
            Player.BindMissionCatalog(Tables.Missions);
        }
        public string Root => _root;
        public void PrepareWave(bool corrupted = false, string quest = "mission_mai_e2m7_q#6c5683")
        {
            Enter(quest); Player.BindMissionCatalog(Tables.Missions);
            Player.LevelScripts.SyncScene(Map, Scene); Player.Position = new(308.05716f,59.934376f,713.9809f);
            Player.UpdateInteractiveProperties(30164,new Dictionary<string,DynamicParameter>() { ["is_on"] = new() { ValueType=1, RealType=1, ValueBoolList=[true] } });
            Player.RevealEntities(Scene,[30164]);
            if (!corrupted) return;
            Player.LevelScripts.ActivateScriptsWithRuntime(Map,[30002],Scene,(_,_)=>true);
            Player.LevelScripts.UpdateProperties(Map,30002,new(){["Used"]=new(){ValueType=1,RealType=1,ValueBoolList=[true]}},Scene);
        }
        public async Task SyncWave()
        {
            using var stream = new MemoryStream();
            var service = (QuestSyncService)typeof(GameServer).GetField("_questSync",Flags)!.GetValue(_server)!;
            await service.SyncActiveQuestRequirementsAsync(new(stream,Player,(IServerTransport)_server),Map);
        }
        public Task<List<(CsHead Head,byte[] Body)>> MoveWave(Vector? position = null) => Dispatch(CmdId.CsMoveObjectMove,
            new CsMoveObjectMove { MoveInfo = [new() { ObjId=Player.LeaderObjId,
                MotionInfo=new(){Position=position ?? new(308.05716f,59.934376f,713.9809f),Rotation=new()} }] });
        public void Prepare(string quest = TargetQuest)
        {
            Enter(quest); Player.BindMissionCatalog(Tables.Missions);
            Player.LevelScripts.SyncScene(Map, Scene);
            Player.UpdateInteractiveProperties(30462,new Dictionary<string,DynamicParameter>() { ["is_on"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } });
            Player.RevealEntities(Scene,[30462]);
        }
        public Task<List<(CsHead Head,byte[] Body)>> Move() => Dispatch(CmdId.CsMoveObjectMove,
            new CsMoveObjectMove { MoveInfo = [new() { ObjId = Player.LeaderObjId,
                MotionInfo = new() { Position = new(495.34418f,53.66629f,420.5385f),Rotation = new() } }] });
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "anchor-core-test", Player, CancellationToken.None])!;
            var bytes = stream.ToArray(); var frames = new List<(CsHead, byte[])>();
            for (int offset = 0; offset < bytes.Length;)
            {
                int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
                frames.Add((Read<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
                offset += 3 + h + b;
            }
            return frames;
        }
        public void Dispose() { _server.Dispose(); _isolation.Dispose(); Directory.Delete(_root, true); }
    }
}
