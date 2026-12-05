using System.Reflection;
using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class QuarrySwitchFeedbackTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public async Task RecordedSwitchChange_ProducesOneStageTransition_AndNativeClientResponsesConverge()
    {
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
        tables.LoadFromAssets(); levels.LoadFromAssets();
        var scene = levels.GetScene("map01_lv003")!;
        var interest = new SceneInterestManager { Uid = "quarry-feedback" };
        interest.TransitionToScene(scene.SceneId, 3, new(352.276f, 118.508f, 271.301f), new());
        interest.InitializeScene(scene, scene.SceneId, 3, interest.Position, interest.Rotation, false);
        interest.LevelScripts.ForceSetState(scene.SceneId, 11, LevelScriptState.Active, scene);
        interest.LevelScripts.ForceSetState(scene.SceneId, 12, LevelScriptState.Active, scene); // Unrelated mechanism must stay untouched.
        string root = Path.Combine(Path.GetTempPath(), "alicia-feedback-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            string missions = JsonSerializer.Serialize(interest.Missions.ExportSave());
            // Exact report6c133b48 event292 command94: switch580.is_on=true.
            var first = await Send(Convert.FromBase64String("CgttYXAwMV9sdjAwMxDEBBoQCgVpc19vbhIHCAEQARoBAQ=="));
            AssertStage(first, 1);
            AssertClientAckOnlyForInteractive(first);
            Assert.Equal(1, PlayerSaveManager.LoadLevelScripts(interest.Uid).PropertiesByScene[scene.SceneId][11]["stage"].ValueIntList[0]);

            // Model the original client's stage-property callback, not a fabricated
            // server startup replay. It emits changed switch properties back as94.
            await NativeStageResponses(1);
            for (int i = 0; i < 4; i++)
                foreach (ulong id in new ulong[] { 580, 588 })
                    Assert.Single(await Set(id, true));

            var second = await Set(580, false);
            AssertStage(second, 0); AssertClientAckOnlyForInteractive(second);
            await NativeStageResponses(0);
            Assert.Equal(0, PlayerSaveManager.LoadLevelScripts(interest.Uid).PropertiesByScene[scene.SceneId][11]["stage"].ValueIntList[0]);
            Assert.Equal(missions, JsonSerializer.Serialize(interest.Missions.ExportSave()));

            // A queued property packet from another scene cannot change this mechanism.
            var foreign = await Send(Bytes(new CsSceneUpdateInteractiveProperty { SceneName = "map01_lv001", Id = 580,
                Properties = new() { ["is_on"] = Bool(true) } }));
            Assert.Single(foreign);
            Assert.False(interest.GetInteractiveProperties(580)!["is_on"].ValueBoolList[0]);

            async Task NativeStageResponses(long stage)
            {
                var runtime = new ScriptRuntimeState { Properties = new() { ["stage"] = Int(stage) } };
                var effects = LevelScriptGraphExecutor.ExecuteTrigger(scene.ScriptsById[11], runtime,
                    "OnPropertyChanged", propertyKey: "stage", newPropertyValue: Int(stage));
                Assert.Equal(stage == 1 ? 0 : 1, effects.UpdatedInteractiveProperties[1551]["target_floor"].ValueIntList[0]);
                Assert.Equal(stage, effects.UpdatedInteractiveProperties[1549]["target_floor"].ValueIntList[0]);
                foreach (ulong id in new ulong[] { 580, 588 })
                {
                    var frames = await Set(id, effects.UpdatedInteractiveProperties[id]["is_on"].ValueBoolList[0]);
                    Assert.Single(frames); // Only28/ClientOperate=true: no49 to start another callback.
                }
            }
            Task<List<(CsHead Head, byte[] Body)>> Set(ulong id, bool value) => Send(Bytes(new CsSceneUpdateInteractiveProperty
                { SceneName = scene.SceneId, Id = id, Properties = new() { ["is_on"] = Bool(value) } }));
            async Task<List<(CsHead Head, byte[] Body)>> Send(byte[] request)
            {
                using var output = new MemoryStream();
                await server.WorldInteraction.HandleUpdateInteractivePropertyAsync(
                    server.CreateContext(output, interest, CancellationToken.None), request, new CsHead { UpSeqId = 71 });
                var frames = Frames(output.ToArray());
                Assert.Equal(71UL, Assert.Single(frames, f => f.Head.MsgId == 28 && f.Head.UpSeqId == 71).Head.UpSeqId);
                Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 46 or 111);
                return frames;
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void OriginalPropertyHeaders_KeepScriptEntityListAndPropertyKeyScopes_AndTypedStageValue()
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv003")!.ScriptsById[11];
        var runtime = new ScriptRuntimeState { Properties = new() { ["stage"] = Int(0) } };
        foreach (var (id, key) in new[] { (999UL, "is_on"), (580UL, "other"), (580UL, "stage") })
        {
            var ignored = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnPropertyChanged",
                entityId: id, propertyKey: key, newPropertyValue: Bool(true));
            Assert.Empty(ignored.UpdatedInteractiveProperties); Assert.Empty(ignored.UpdatedScriptProperties);
        }
        var entity = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnPropertyChanged",
            entityId: 580, propertyKey: "is_on", newPropertyValue: Bool(true));
        Assert.Empty(entity.UpdatedInteractiveProperties); // Never run the script's stage10 subscriber here.
        Assert.Equal(11, Assert.Single(entity.UpdatedScriptProperties).Key);
        Assert.Equal(1, entity.UpdatedScriptProperties[11]["stage"].ValueIntList[0]);
        AssertCamera(entity, 30, 31);
        var peer = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnPropertyChanged",
            entityId: 588, propertyKey: "is_on", newPropertyValue: Bool(true));
        AssertCamera(peer, 26, 27);
        var stage = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnPropertyChanged",
            propertyKey: "stage", newPropertyValue: Int(1));
        Assert.Equal(1, stage.UpdatedInteractiveProperties[1549]["target_floor"].ValueIntList[0]);
        Assert.Equal(0, stage.UpdatedInteractiveProperties[1551]["target_floor"].ValueIntList[0]);
        runtime.EntityLists.Remove("switches");
        var unresolved = LevelScriptGraphExecutor.ExecuteTrigger(script, runtime, "OnPropertyChanged",
            entityId: 999, propertyKey: "is_on", newPropertyValue: Bool(false));
        Assert.Empty(unresolved.UpdatedScriptProperties);
        Assert.Contains(unresolved.Trace, t => t.Status == "blocked");

        static void AssertCamera(ScriptExecutionOutput effects, int blend, int restoreHud)
        {
            Assert.Contains(effects.Trace, t => t.NodeId == blend && t.NodeType == "BlendToCamera" && t.Status == "client-presentation");
            Assert.Contains(effects.Trace, t => t.NodeId == restoreHud && t.NodeType == "ShowHideEntireHUD" && t.Status == "client-presentation");
            Assert.DoesNotContain(effects.Trace, t => t.Status is "blocked" or "error" or "unsupported-continued");
            Assert.Empty(effects.ScheduledContinuations);
        }
    }

    private static void AssertStage(List<(CsHead Head, byte[] Body)> frames, long expected)
    {
        var stage = Read<ScSceneUpdateLevelScriptProperty>(Assert.Single(frames, f => f.Head.MsgId == 49).Body);
        Assert.Equal(11, stage.ScriptId); Assert.Equal(expected, stage.Properties["stage"].ValueIntList[0]);
    }
    private static void AssertClientAckOnlyForInteractive(List<(CsHead Head, byte[] Body)> frames) =>
        Assert.All(frames.Where(f => f.Head.MsgId == 28), f => Assert.True(Read<ScSceneUpdateInteractiveProperty>(f.Body).ClientOperate));
    private static DynamicParameter Bool(bool value) => new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };
    private static DynamicParameter Int(long value) => new() { ValueType = 3, RealType = 3, ValueIntList = [value] };
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
    private static byte[] Bytes<T>(T value) { using var s = new MemoryStream(); Serializer.Serialize(s, value); return s.ToArray(); }
    private static List<(CsHead Head, byte[] Body)> Frames(byte[] bytes)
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
}
