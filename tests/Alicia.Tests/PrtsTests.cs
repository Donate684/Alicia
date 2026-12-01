using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class PrtsTests
{
    [Theory]
    [InlineData("map01_lv001", 80015, "nar_col_message_001_2")]
    [InlineData("map01_lv002", 50003, "nar_col_radio_3")]
    [InlineData("map01_lv003", 30011, "nar_col_radio_4")]
    public async Task OriginalNarrativeCollection_UnlocksEntryAndParent_ReadSurvivesRecoveryAndReconnect(string sceneName, ulong actorId, string entry)
    {
        using var c = new Context(); var scene = c.Levels.GetScene(sceneName)!; var actor = scene.InteractivesById[actorId];
        c.Player.TransitionToScene(sceneName, c.Tables.GetSceneId(sceneName), new(actor.Position.X, actor.Position.Y, actor.Position.Z), new());
        c.Player.InitializeScene(scene, sceneName, c.Tables.GetSceneId(sceneName), c.Player.Position, new(), false);
        string missions = JsonSerializer.Serialize(c.Player.Missions.ExportSave());
        var frames = await c.Dispatch(CmdId.CsSceneInteractiveEventTrigger, new CsSceneInteractiveEventTrigger { SceneName = sceneName, Id = actorId, EventName = "default_empty" });
        uint bit = c.Tables.PrtsEntryIds[entry];
        Assert.True(c.Player.Bitsets.Contains(8, bit)); Assert.True(c.Player.Bitsets.Contains(9, bit));
        Assert.True(c.Player.Bitsets.Contains(10, c.Tables.PrtsFirstLevelIds[c.Tables.PrtsEntries[entry].FirstLvId]));
        Assert.Contains(frames, f => f.Head.MsgId == 166 && Read<ScBitsetAdd>(f.Body).Type == 8);
        Assert.Equal(77UL, Assert.Single(frames, f => f.Head.MsgId == 56).Head.UpSeqId);
        var read = await c.Dispatch(CmdId.CsPrtsMarkRead, new CsPrtsMarkRead { PrtsId = entry });
        Assert.Equal(9, Read<ScBitsetRemove>(Assert.Single(read).Body).Type);
        Assert.False(c.Player.Bitsets.Contains(9, bit));
        c.Player.Bitsets.LoadFromSave(PlayerSaveManager.LoadBitsets(c.Player.Uid));
        Assert.Empty(await c.Sync()); Assert.False(c.Player.Bitsets.Contains(9, bit));
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkRead, new CsPrtsMarkRead { PrtsId = entry }));
        Assert.Equal(missions, JsonSerializer.Serialize(c.Player.Missions.ExportSave()));
    }

    [Fact]
    public async Task HistoricalCollectedActorsAcrossMaps_RepairOnlyRealArchiveBindings()
    {
        using var c = new Context();
        c.Player.LoadSaves(c.Player.Uid, new() { SceneName = "map01_lv003", InteractivePropertiesByScene = new()
        {
            ["map01_lv001"] = new() { [80015] = new() { ["is_collected"] = SavedDynamicParam.FromDynamic(new() { ValueType = 1, ValueBoolList = [true] }) },
                [80016] = new() { ["is_collected"] = SavedDynamicParam.FromDynamic(new() { ValueType = 1, ValueBoolList = [false] }) } },
            ["map01_lv002"] = new() { [50003] = new() { ["is_collected"] = SavedDynamicParam.FromDynamic(new() { ValueType = 1, ValueBoolList = [true] }) } }
        } }, new(), new(), new(), c.Tables);
        var frames = await c.Sync(); Assert.NotEmpty(frames);
        Assert.True(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_message_001_2"]));
        Assert.True(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_radio_3"]));
        Assert.False(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_book_1_1"]));
        Assert.Equal(2, c.Player.Bitsets.ExportSave().Bits[8].Count);
    }

    [Fact]
    public async Task TerminalRead_UsesOriginalUniqueIdAndExplicitArchiveLink_UnknownAndLockedReadsDoNothing()
    {
        using var c = new Context();
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkRead, new CsPrtsMarkRead { PrtsId = "nar_col_doc_organization_1" }));
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkTerminalRead, new CsPrtsMarkTerminalRead { TerminalContentId = "invented" }));
        var frames = await c.Dispatch(CmdId.CsPrtsMarkTerminalRead, new CsPrtsMarkTerminalRead { TerminalContentId = "term_test_1_1" });
        Assert.True(c.Player.Bitsets.Contains(11, c.Tables.PrtsTerminalIds["term_test_1_1"]));
        Assert.True(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_doc_organization_1"]));
        Assert.Contains(frames, f => f.Head.MsgId == 166 && Read<ScBitsetAdd>(f.Body).Type == 11);
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkTerminalRead, new CsPrtsMarkTerminalRead { TerminalContentId = "term_test_1_1" }));
        Assert.False(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_doc_organization_2"]));
    }

    [Fact]
    public async Task OriginalUnlockAction_TraversesMergedEffects_AllThreeKindsUseKnownNumericNamespace()
    {
        using var c = new Context();
        var script = new LvLevelScript { ScriptId = 900, EmbeddedActionMap = """
            {"dataMap":{"headerList":[{"$type":"OnCustomEvent","_eventKey":{"paramSource":0,"constValue":"archive"},"_ID":0,"_nextID":1}],
            "actionList":[{"$type":"UnlockPrts","_ID":1,"_prtsId":{"paramSource":0,"constValue":"nar_col_doc_endField_1"},"_nextID":-1}],"getterList":[]}}
            """ };
        var scene = new SceneData { SceneId = "prts-test-scene" };
        scene.LevelScripts.Add(script);
        scene.RebuildIndexes();
        var manager = new LevelScriptManager();
        manager.SyncScene(scene.SceneId, scene);
        manager.ForceSetState(scene.SceneId, 900, LevelScriptState.Active, scene);
        var output = manager.ExecuteOnActiveScripts(scene.SceneId, scene, "OnCustomEvent", eventName: "archive");
        Assert.Contains("nar_col_doc_endField_1", output.UnlockedPrtsIds);
        await c.Apply(output);
        Assert.True(c.Player.Bitsets.Contains(8, c.Tables.PrtsEntryIds["nar_col_doc_endField_1"]));
        Assert.True(c.Player.Bitsets.Contains(10, c.Tables.PrtsFirstLevelIds["doc_endField"]));
        Assert.Equal(61, c.Tables.PrtsEntries.Count);
        Assert.All(c.Tables.PrtsEntries, p => { Assert.True(c.Tables.PrtsEntryIds.ContainsKey(p.Key)); Assert.True(c.Tables.PrtsFirstLevelIds.ContainsKey(p.Value.FirstLvId)); });
    }

    [Fact]
    public async Task PersistenceFailure_RollsBackUnlockReadAndTerminal_WithoutPublishingSuccess()
    {
        using var c = new Context();
        File.WriteAllText(Path.Combine(c.Root, c.Player.Uid), "blocks save directory");
        Assert.Empty(await c.Sync(["nar_col_doc_endField_1"]));
        uint bit = c.Tables.PrtsEntryIds["nar_col_doc_endField_1"];
        Assert.False(c.Player.Bitsets.Contains(8, bit));
        c.Player.Bitsets.Set(8, [bit]); c.Player.Bitsets.Set(9, [bit]);
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkRead, new CsPrtsMarkRead { PrtsId = "nar_col_doc_endField_1" }));
        Assert.True(c.Player.Bitsets.Contains(9, bit));
        Assert.Empty(await c.Dispatch(CmdId.CsPrtsMarkTerminalRead, new CsPrtsMarkTerminalRead { TerminalContentId = "term_test_1_1" }));
        Assert.False(c.Player.Bitsets.Contains(11, c.Tables.PrtsTerminalIds["term_test_1_1"]));
    }

    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private sealed class Context : IDisposable
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly GameServer _server = new();
        public TableAssetsLoader Tables { get; }
        public LevelDataLoader Levels { get; }
        public SceneInterestManager Player { get; } = new() { Uid = "prts-test" };
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "alicia-prts-" + Guid.NewGuid().ToString("N"));
        private readonly IDisposable _isolation;
        public Context()
        {
            Directory.CreateDirectory(Root); _isolation = PlayerSaveManager.UseIsolatedRoot(Root);
            Tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(_server)!;
            Levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(_server)!;
            Tables.LoadFromAssets(); Levels.LoadFromAssets();
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Sync(IEnumerable<string>? entries = null)
        {
            using var stream = new MemoryStream();
            await _server.Progression.SyncPrtsAsync(_server.CreateContext(stream, Player, CancellationToken.None), entries);
            return ReadFrames(stream.ToArray());
        }
        public async Task<List<(CsHead Head, byte[] Body)>> Apply(ScriptExecutionOutput output)
        {
            using var stream = new MemoryStream();
            await _server.Story.ApplyScriptEffectsAsync(_server.CreateContext(stream, Player, CancellationToken.None), Player.CurrentScene, Array.Empty<int>(), output);
            return ReadFrames(stream.ToArray());
        }
        public Task<List<(CsHead Head, byte[] Body)>> Dispatch<T>(CmdId cmd, T request)
        {
            using var body = new MemoryStream(); Serializer.Serialize(body, request);
            return Invoke("DispatchCommandCoreAsync", [(int)cmd, body.ToArray(), new CsHead { UpSeqId = 77 }, "prts-test", Player, CancellationToken.None]);
        }
        private async Task<List<(CsHead Head, byte[] Body)>> Invoke(string method, object?[] args)
        {
            using var stream = new MemoryStream();
            await (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(_server, new object?[] { stream }.Concat(args).ToArray())!;
            return ReadFrames(stream.ToArray());
        }
        private static List<(CsHead Head, byte[] Body)> ReadFrames(byte[] bytes)
        {
            var frames = new List<(CsHead, byte[])>();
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
