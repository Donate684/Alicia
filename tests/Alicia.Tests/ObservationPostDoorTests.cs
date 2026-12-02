using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ObservationPostDoorTests
{
    private const string Mission = "mission_mai_e2m5", Map = "map01_lv006";
    private static readonly ulong[] Doors = [30472,30542,30463];
    [Fact]
    public async Task ActualConsoleUpdate_OpensOriginalThreeDoors_AndPersistsWithoutCameraReplay()
    {
        using var c = new Context();c.Prepare();
        var frames=await c.Dispatch(CmdId.CsSceneUpdateInteractiveProperty,
            Read<CsSceneUpdateInteractiveProperty>(Convert.FromBase64String("CgttYXAwMV9sdjAwNhCH7gEaEAoFaXNfb24SBwgBEAEaAQE=")));
        Assert.Equal(28,frames[0].Head.MsgId); Assert.Equal(661UL,frames[0].Head.UpSeqId);
        foreach(ulong id in Doors)
        {
            Assert.True(c.Player.TryGetInteractiveBool(id,"is_opened",out bool value)&&value);
            Assert.Contains(frames.Where(f=>f.Head.MsgId==28).Select(f=>Read<ScSceneUpdateInteractiveProperty>(f.Body)),
                p=>p.Id==id&&p.Properties["is_opened"].ValueBoolList[0]&&!p.ClientOperate);
        }
        Assert.True(c.Player.TryGetInteractiveBool(30620,"is_collectable",out bool collectable)&&collectable);
        Assert.True(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30007,"doorOpened")!));
        Assert.True(c.Player.Missions.IsQuestProcessing("mission_mai_e2m5_q#18"));
        Assert.False(c.Player.Missions.ActiveQuests["mission_mai_e2m5_q#18"].Objectives["7db9db23"].IsComplete);
        Assert.DoesNotContain(frames,f=>f.Head.MsgId is 24 or 46 or 131);
        Assert.Equal(LevelScriptState.Enabled,c.Player.LevelScripts.GetScriptState(Map,30007));
        var saved=PlayerSaveManager.LoadWorld(c.Player.Uid,out _);
        Assert.All(Doors,id=>Assert.True(saved.InteractivePropertiesByScene[Map][id]["is_opened"].ValueBoolList[0]));
        Assert.True(PlayerSaveManager.LoadLevelScripts(c.Player.Uid).PropertiesByScene[Map][30007]["doorOpened"].ValueBoolList[0]);
        var again=await c.Move();
        Assert.DoesNotContain(again.Where(f=>f.Head.MsgId==28).Select(f=>Read<ScSceneUpdateInteractiveProperty>(f.Body)),p=>Doors.Contains(p.Id));
    }

    [Fact]
    public async Task AlreadyPressedConsole_ReconcilesOnMovement_WithoutQuestCredit()
    {
        using var c=new Context();c.Prepare(on:true);
        c.Player.Missions.LoadFromSave(StoryNpcTrackingTests.At(Mission,"mission_mai_e2m5_q#18"),c.Tables.Missions);
        string before=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        await c.Move();
        Assert.All(Doors,id=>Assert.True(c.Player.TryGetInteractiveBool(id,"is_opened",out bool value)&&value));
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
    }

    [Theory]
    [InlineData("unpressed")]
    [InlineData("changed-source")]
    [InlineData("disabled")]
    [InlineData("active-camera")]
    public async Task MissingRealEvidence_DoesNotOpenDoors(string variant)
    {
        using var c=new Context();c.Prepare(on:variant!="unpressed");
        if(variant=="changed-source")c.Scene.ScriptsById[30007].EmbeddedActionMap+=" ";
        if(variant=="disabled")c.Player.LevelScripts.DeactivateScripts(Map,[30007]);
        if(variant=="active-camera")c.Player.LevelScripts.SetClientActive(Map,30007,true,c.Scene);
        await c.Move();
        Assert.All(Doors,id=>Assert.False(c.Player.TryGetInteractiveBool(id,"is_opened",out bool value)&&value));
    }

    [Theory]
    [InlineData("world.json")]
    [InlineData("level_scripts.json")]
    public async Task SaveFailure_DoesNotPublishOrMutateOpening_ThenValidRetryWorks(string file)
    {
        using var c=new Context();c.Prepare(on:true);
        PlayerSaveManager.SaveBatch(c.Player.Uid,new(){World=c.Player.ExportWorldSave(),LevelScripts=c.Player.LevelScripts.ExportSave()});
        string blocker=Path.Combine(c.Root,c.Player.Uid,file+".tmp");Directory.CreateDirectory(blocker);
        await c.Move();
        Assert.All(Doors,id=>Assert.False(c.Player.TryGetInteractiveBool(id,"is_opened",out bool value)&&value));
        Assert.False(LevelScriptManager.IsBoolTrue(c.Player.LevelScripts.GetProperty(Map,30007,"doorOpened")!));
        Directory.Delete(blocker);await c.Move();
        Assert.All(Doors,id=>Assert.True(c.Player.TryGetInteractiveBool(id,"is_opened",out bool value)&&value));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        private readonly string _root = Path.Combine(Path.GetTempPath(), "alicia-exit-doors-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public TableAssetsLoader Tables { get; }
        public SceneData Scene { get; private set; } = null!;
        public SceneInterestManager Player { get; } = new() { Uid = "exit-doors-test" };
        public Context()
        {
            Directory.CreateDirectory(_root); _isolation = PlayerSaveManager.UseIsolatedRoot(_root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); levels.LoadFromAssets(); Scene = levels.GetScene(Map)!;
        }
        public void Enter(string quest) => Player.LoadSaves(Player.Uid,
            new() { SceneName = Map, PosX = 683.75f, PosY = 68.53f, PosZ = 120.48f },
            new(), StoryNpcTrackingTests.At(Mission, quest), new(), Tables);
        public string Root => _root;
        public void Prepare(bool on = false)
        {
            Enter("mission_mai_e2m5_q#17"); Player.BindMissionCatalog(Tables.Missions); Player.LevelScripts.SyncScene(Map,Scene);
            Player.Position = new(484.83807f,67.98f,432.331f);
            Player.UpdateInteractiveProperties(30471,new Dictionary<string,DynamicParameter>{["is_on"]=new(){ValueType=1,RealType=1,ValueBoolList=[on]}});
            Player.RevealEntities(Scene,[30471,30472,30542,30463,30620]);
        }
        public Task<List<(CsHead Head,byte[] Body)>> Move() => Dispatch(CmdId.CsMoveObjectMove,
            new CsMoveObjectMove { MoveInfo = [new() { ObjId = Player.LeaderObjId,
                MotionInfo = new() { Position = new(483.06497f,53.847042f,437.10083f),Rotation = new() } }] });
        public async Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", Flags)!.Invoke(_server,
                [stream, (int)command, body.ToArray(), new CsHead { UpSeqId = 661 }, "exit-doors-test", Player, CancellationToken.None])!;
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
