using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class BombGuideTests
{
    private const string Guide = "guide_group_start_bomb1";
    private const string WarehouseGuide = "guide_group_char_levelup";
    private const string WarehouseQuest = "mission_mai_e1m3_q#4";

    [Fact]
    public async Task WarehouseUpgradeEventOpensTheOriginalGuideWithoutCompletingTheQuest()
    {
        using var c = new Context();
        c.SetupWarehouse();
        var request = new CsSceneLevelScriptEventTrigger
        {
            SceneName = "map01_lv001", ScriptId = 10004, EventName = "upgradeTutor"
        };
        var frames = await c.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, request);
        int ack = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScSceneLevelScriptEventTrigger);
        int accepted = frames.FindIndex(f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup);
        Assert.True(ack >= 0 && accepted > ack);
        Assert.Equal(77UL, frames[ack].Head.UpSeqId);
        Assert.Equal(WarehouseGuide, Read<ScAcceptGuideGroup>(frames[accepted].Body).GuideGroupId);
        Assert.False(c.Player.Missions.IsGuideGroupCompleted(WarehouseGuide));
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneLevelScriptEventTrigger, request),
            f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup);

        await c.Dispatch(CmdId.CsCompleteGuideGroup, new CsCompleteGuideGroup { GuideGroupId = WarehouseGuide });
        Assert.True(c.Player.Missions.IsGuideGroupCompleted(WarehouseGuide));
        Assert.True(c.Player.Missions.IsQuestProcessing(WarehouseQuest));
        c.Player.AcceptedGuideGroups.Clear();
        Assert.Empty(await c.SyncGuide());
    }

    [Theory]
    [InlineData(true, true, false, true, true)]
    [InlineData(false, true, false, true, false)]
    [InlineData(true, false, false, true, false)]
    [InlineData(true, true, true, true, false)]
    [InlineData(true, true, false, false, false)]
    public async Task WarehouseGuideRecoveryUsesTheOriginalNoDialogBranch(
        bool inside, bool prerequisite, bool ownerDone, bool correctQuest, bool accepts)
    {
        using var c = new Context();
        c.SetupWarehouse(inside, prerequisite, ownerDone, correctQuest);
        var frames = await c.SyncGuide();
        if (accepts)
            Assert.Equal(WarehouseGuide, Read<ScAcceptGuideGroup>(Assert.Single(frames).Body).GuideGroupId);
        else
            Assert.DoesNotContain(frames, f => f.Head.MsgId == (int)CmdId.ScAcceptGuideGroup);
    }
    [Fact]
    public async Task ActualBombTutor_AcksBeforeOpeningGuide_RepeatDoesNotReopen_ActualCompletionRetainsQuest()
    {
        using var c = new Context(); c.Setup();
        string missions = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames = await c.Dispatch(CmdId.CsSceneLevelScriptEventTrigger,new CsSceneLevelScriptEventTrigger {
            SceneName=c.Player.CurrentScene,ScriptId=100009,EventName="BombTutor" });
        int ack=frames.FindIndex(f=>f.Head.MsgId==(int)CmdId.ScSceneLevelScriptEventTrigger);
        int accept=frames.FindIndex(f=>f.Head.MsgId==(int)CmdId.ScAcceptGuideGroup);
        Assert.True(ack>=0 && accept>ack);
        Assert.Equal(77UL,frames[ack].Head.UpSeqId); Assert.Equal(Guide,Read<ScAcceptGuideGroup>(frames[accept].Body).GuideGroupId);
        Assert.Equal(missions,JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
        Assert.False(c.Player.Missions.IsGuideGroupCompleted(Guide));
        Assert.DoesNotContain(await c.Dispatch(CmdId.CsSceneLevelScriptEventTrigger,new CsSceneLevelScriptEventTrigger {
            SceneName=c.Player.CurrentScene,ScriptId=100009,EventName="BombTutor" }), f=>f.Head.MsgId==(int)CmdId.ScAcceptGuideGroup);
        var finish=await c.Dispatch(CmdId.CsCompleteGuideGroup,new CsCompleteGuideGroup { GuideGroupId=Guide });
        Assert.Equal((int)CmdId.ScCompleteGuideGroup,finish[0].Head.MsgId);
        Assert.True(c.Player.Missions.IsGuideGroupCompleted(Guide));
        c.Player.AcceptedGuideGroups.Clear(); Assert.Empty(await c.SyncGuide());
        Assert.Contains(Guide,PlayerSaveManager.LoadMissions(c.Player.Uid).CompletedGuideGroups);
    }

    [Fact]
    public async Task SavedSourceMarker_RecoversPopupWithoutReplayingCutscene_CompletedDoesNotReopen()
    {
        using var c=new Context();c.Setup(true);
        var saved=c.Player.LevelScripts.ExportSave();c.Player.LevelScripts.LoadFromSave(saved);
        string before=JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave());
        var frames=await c.SyncGuide(); Assert.Equal(Guide,Read<ScAcceptGuideGroup>(Assert.Single(frames).Body).GuideGroupId);
        Assert.Equal(before,JsonSerializer.Serialize(c.Player.LevelScripts.ExportSave()));
        Assert.Empty(await c.SyncGuide());
        c.Player.Missions.MarkGuideGroupCompleted(Guide);c.Player.AcceptedGuideGroups.Clear();Assert.Empty(await c.SyncGuide());
    }

    [Theory]
    [InlineData("unseen")]
    [InlineData("inactive")]
    [InlineData("wrong-event")]
    [InlineData("foreign")]
    public async Task UnknownUnseenForeignOrInactive_DoesNotStartGuide(string variant)
    {
        using var c=new Context();c.Setup();
        if(variant=="unseen"){Assert.Empty(await c.SyncGuide());return;}
        if(variant=="inactive")c.Player.LevelScripts.ForceSetState(c.Player.CurrentScene,100009,LevelScriptState.Disabled,c.Levels.GetScene(c.Player.CurrentScene));
        var frames=await c.Dispatch(CmdId.CsSceneLevelScriptEventTrigger,new CsSceneLevelScriptEventTrigger {
            SceneName=variant=="foreign"?"map01_lv003":c.Player.CurrentScene,ScriptId=100009,
            EventName=variant=="wrong-event"?"other":"BombTutor" });
        Assert.DoesNotContain(frames,f=>f.Head.MsgId==(int)CmdId.ScAcceptGuideGroup);
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "bomb-guide-test" };
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-bomb-guide-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public Task<List<(CsHead Head, byte[] Body)>> SyncGuide() => InvokeAsync(s => _server.DialogAndGuide.AcceptRequiredGuideGroupsAsync(_server.CreateContext(s, Player, CancellationToken.None)));
        public void SetupWarehouse(bool inside = true, bool prerequisite = true, bool ownerDone = false, bool correctQuest = true)
        {
            const string scene = "map01_lv001";
            Player.LoadSaves(Player.Uid, new()
            {
                SceneName = scene, PosX = inside ? 493.61404f : 510f, PosY = 101.38919f, PosZ = 392.44656f
            }, new(), StoryCharacterRewardTests.AtQuest(correctQuest ? WarehouseQuest : "mission_mai_e1m3_q#5"),
                new(), Tables);
            var data = Levels.GetScene(scene);
            Player.LevelScripts.ForceSetState(scene, 10004, LevelScriptState.Active, data);
            Player.LevelScripts.SetBoolProperty(scene, 10004, "isDone", ownerDone, data);
            Player.LevelScripts.SetBoolProperty(scene, 10005, "isDone", prerequisite, data);
        }
        public void Setup(bool seen = false)
        {
            Player.LoadSaves(Player.Uid, new() { SceneName = "map01_lv005", PosX = 614.84064f, PosY = 93.047424f, PosZ = 316.4007f }, new(), new(), new(), Tables);
            Player.LevelScripts.ForceSetState(Player.CurrentScene,100009,LevelScriptState.Active,Levels.GetScene(Player.CurrentScene));
            if(seen) Player.LevelScripts.UpdateProperties(Player.CurrentScene,100009,new() { ["isDone"] = new() { ValueType=1, RealType=1, ValueBoolList=[true] } },Levels.GetScene(Player.CurrentScene));
        }
        public Task<List<(CsHead Head, byte[] Body)>> Apply(ScriptExecutionOutput output) => InvokeAsync(s => _server.Story.ApplyScriptEffectsAsync(_server.CreateContext(s, Player, CancellationToken.None), Player.CurrentScene, Array.Empty<int>(), output));
        public Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            return Invoke("DispatchCommandCoreAsync", [(int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "bomb-guide-test", Player, CancellationToken.None]);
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
