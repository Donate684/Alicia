using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class GmHealingTests
{
    [Theory]
    [InlineData("heal")]
    [InlineData("healall")]
    [InlineData("revive")]
    public async Task HealAll_RestoresOwnedAndReserveOperators_PersistsBeforeNativeRefresh_WithoutMoving(string command)
    {
        using var c=new Context();
        c.Player.CharStates[1]=(1,0.2f,false);c.Player.CharStates[2]=(0,0,true);c.Player.CharStates[3]=(0,0,true);
        foreach(ulong id in new ulong[] {1,2,3})c.Player.SyncCharStateToProfile(id);
        string missions=JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        string scripts=JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave());
        var (result,frames)=await c.Run(command);
        Assert.Contains("revived 2",result);
        Assert.Equal(4,frames.Count);Assert.All(frames.Take(3),f=>Assert.Equal((int)CmdId.ScCharSyncStatus,f.Head.MsgId));
        var refresh=Read<ScSelfSceneInfo>(frames[3].Body);Assert.Equal(2,refresh.SelfInfoReason);
        Assert.Equal(new ulong[] {2,3},refresh.ReviveChars);Assert.Equal("map01_lv005",refresh.SceneName);
        for(ulong id=1;id<=3;id++)
        {
            Assert.False(c.Player.CharStates[id].IsDead);Assert.Equal(1f,c.Player.CharStates[id].Sp);
            Assert.Equal(c.Player.GetCharMaxHp(id,c.Tables),c.Player.CharStates[id].Hp);
        }
        var saved=PlayerSaveManager.LoadWorld(c.Player.Uid,out _);
        Assert.All(saved.CharProfiles.Values,p=> {Assert.False(p.IsDead);Assert.Equal(1f,p.UltimateSp);});
        Assert.Equal((395f,95f,295f),(c.Player.Position.X,c.Player.Position.Y,c.Player.Position.Z));
        Assert.Equal(missions,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.Equal(scripts,JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave()));
        Assert.DoesNotContain(frames,f=>f.Head.MsgId is 24 or 46 or 30);
    }

    [Fact]
    public async Task FailedSave_RollsBackProfilesAndRuntime_WithoutSendingHealedState()
    {
        using var c=new Context();c.Player.CharStates[1]=(0,0,true);c.Player.SyncCharStateToProfile(1);
        string world=JsonSerializer.Serialize(c.Player.ExportWorldSave());
        File.WriteAllText(Path.Combine(c.Root,c.Player.Uid),"blocks save");
        var (result,frames)=await c.Run("heal");Assert.Empty(frames);Assert.Contains("no changes",result);
        Assert.Equal(world,JsonSerializer.Serialize(c.Player.ExportWorldSave()));
    }

    [Fact]
    public async Task Help_IsVerticalAndAvailableWithoutSession_WithAllHealAliases()
    {
        using var server=new GameServer();string help=await server.ExecuteGmCommandAsync("help");
        Assert.True(help.Split('\n').Length>=15);Assert.DoesNotContain(" | ",help);
        Assert.Contains("heal / healall / revive",help);Assert.Contains("account level (not operator",help);
    }

    [Fact]
    public async Task LoadingScene_DoesNotRefreshSquadBeforeHandshake()
    {
        using var c=new Context();c.Player.PendingTeleportOnSceneLoad=true;
        var (result,frames)=await c.Run("heal");Assert.Empty(frames);Assert.Contains("finish loading",result);
    }

    [Fact]
    public async Task ActiveRift_RejectsNativeRefreshWithoutChangingOperatorsOrEncounter()
    {
        using var c=new Context();c.Player.Dungeons.ActiveRun=new() { SceneName=c.Player.CurrentScene };
        string world=JsonSerializer.Serialize(c.Player.ExportWorldSave());
        var (result,frames)=await c.Run("revive");Assert.Empty(frames);Assert.Contains("leaving the Rift",result);
        Assert.Equal(world,JsonSerializer.Serialize(c.Player.ExportWorldSave()));
    }

    private static T Read<T>(byte[] bytes)=>Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context:IDisposable
    {
        private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
        private readonly GameServer _server=new();
        public TableAssetsLoader Tables {get;}
        public SceneInterestManager Player {get;}=new() {Uid="gm-heal-test"};
        public string Root {get;}=Path.Combine(Path.GetTempPath(),"alicia-gm-heal-"+Guid.NewGuid().ToString("N"));
        private readonly IDisposable _lease;
        public Context()
        {
            Directory.CreateDirectory(Root);_lease=PlayerSaveManager.UseIsolatedRoot(Root);
            Tables=(TableAssetsLoader)typeof(GameServer).GetField("_tables",Flags)!.GetValue(_server)!;Tables.LoadFromAssets();
            ((LevelDataLoader)typeof(GameServer).GetField("_levelData",Flags)!.GetValue(_server)!).LoadFromAssets();
            Player.LoadSaves(Player.Uid,new() {SceneName="map01_lv005",PosX=395,PosY=95,PosZ=295,
                OwnedChars=["chr_0003_endmin","chr_0004_pelica","chr_0005_chen"]},new(),new(),new(),Tables);
            Player.TeamChars.Clear();Player.TeamChars.AddRange(Player.OwnedChars.Take(2));Player.Teams[0].CharTeam=[1,2];
            Player.LevelScripts.SyncScene(Player.CurrentScene,((LevelDataLoader)typeof(GameServer).GetField("_levelData",Flags)!.GetValue(_server)!).GetScene(Player.CurrentScene));
        }
        public async Task<(string Result,List<(CsHead Head,byte[] Body)> Frames)> Run(string command)
        {
            using var stream=new MemoryStream();
            string result=await (Task<string>)typeof(GameServer).GetMethod("ExecuteSessionGmCoreAsync",Flags)!.Invoke(_server,
                [stream,Player,"gm-test",command,CancellationToken.None])!;
            var frames=new List<(CsHead,byte[])>();byte[] bytes=stream.ToArray();
            for(int offset=0;offset<bytes.Length;){int h=bytes[offset],b=bytes[offset+1]|bytes[offset+2]<<8;
                frames.Add((Read<CsHead>(bytes[(offset+3)..(offset+3+h)]),bytes[(offset+3+h)..(offset+3+h+b)]));offset+=3+h+b;}
            return(result,frames);
        }
        public void Dispose(){_server.Dispose();_lease.Dispose();Directory.Delete(Root,true);}
    }
}
