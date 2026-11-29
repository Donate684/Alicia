using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class NpcTransformTests
{
    private static SceneInterestManager AtSoth(TableAssetsLoader tables)
    {
        var interest = new SceneInterestManager();
        interest.LoadSaves("npc-test", new WorldSaveState { SceneName = "map01_lv002", PosX = 280, PosY = 27, PosZ = 7 },
            new(), StoryNpcTrackingTests.At("mission_mai_e1m5", "mission_mai_e1m5_q#3"), new(), tables);
        interest.BindMissionCatalog(tables.Missions);
        return interest;
    }

    [Fact]
    public void Soth_UsesOriginalQuestBranchBeforeLateReveal_WithoutChangingSharedAssetsOrScriptState()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var interest = AtSoth(tables);
        var script = scene.ScriptsById[10011];
        var output = LevelScriptGraphExecutor.ExecuteTrigger(script, new(), "OnScriptActive", stateContext: interest.LevelScripts.StateContext);
        var transform = Assert.Single(output.NpcTransforms).Value;
        Assert.Equal(267.21f, transform.Position.X);
        Assert.Equal(26.34723f, transform.Position.Y);
        Assert.Equal(0.18f, transform.Position.Z);
        Assert.Equal(37.19384f, transform.Rotation.Y);
        var derived = interest.LevelScripts.ResolveTrackedNpcPlacement(scene, [10035], interest.Missions.IsQuestProcessing);
        Assert.Equal(transform.Position.Z, derived.NpcTransforms[10035].Position.Z);
        Assert.NotEqual(LevelScriptState.Active, interest.LevelScripts.GetScriptState(scene.SceneId, 10011));
        Assert.Empty(interest.ApplyNpcTransforms(scene, derived.NpcTransforms)); // No movement for an actor not yet visible.
        var actor = Assert.Single(interest.RevealEntities(scene, [10035])!.Detail!.NpcList);
        Assert.Equal(267.21f, actor.CommonInfo!.Position!.X);
        Assert.Equal(0.18f, actor.CommonInfo.Position.Z);
        Assert.Equal(7.528818f, scene.NpcsById[10035].Position.Z);
        var otherPlayer = AtSoth(tables);
        Assert.Equal(7.528818f, Assert.Single(otherPlayer.RevealEntities(scene, [10035])!.Detail!.NpcList).CommonInfo!.Position!.Z);
    }

    [Fact]
    public void TransformsSurviveWorldAndCheckpointReload_AndAoiUsesNewLocation()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var interest = AtSoth(tables);
        interest.MarkEntitiesRevealed([10035]);
        var transform = new NpcTransform { Position = new(1000, 26, 1000), Rotation = new(0, 72, 0) };
        interest.ApplyNpcTransforms(scene, new Dictionary<ulong, NpcTransform> { [10035] = transform });
        var far = interest.InitializeScene(scene, scene.SceneId, tables.GetSceneId(scene.SceneId), new(1000, 26, 1000), new(), false);
        Assert.Contains(far.Npcs, n => n.CommonInfo?.Id == 10035);
        var checkpoint = interest.CaptureDiagnosticCheckpoint();
        var restored = new SceneInterestManager();
        restored.RestoreDiagnosticCheckpoint("npc-test-restored", checkpoint, tables);
        var visibleMove = Assert.Single(restored.ApplyNpcTransforms(scene, new Dictionary<ulong, NpcTransform>
            { [10035] = new() { Position = new(1001, 26, 1000), Rotation = new(0, 73, 0) } }));
        Assert.Equal(1001, visibleMove.MotionInfo!.Position!.X);
        Assert.Equal(1000, checkpoint.World.NpcTransformsByScene![scene.SceneId][10035].Position.X);
        var reloaded = new SceneInterestManager();
        reloaded.LoadSaves("npc-test-world", restored.ExportWorldSave(), new(), restored.Missions.ExportSave(), new(), tables);
        var loaded = reloaded.InitializeScene(scene, scene.SceneId, tables.GetSceneId(scene.SceneId), new(1001, 26, 1000), new(), false);
        Assert.Equal(1001, Assert.Single(loaded.Npcs, n => n.CommonInfo?.Id == 10035).CommonInfo!.Position!.X);
        restored.TransitionToScene("map01_lv001", 21, new(), new());
        Assert.Equal(1001, restored.ExportWorldSave().NpcTransformsByScene![scene.SceneId][10035].Position.X);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void DynamicVectorFormsAreBlockedInsteadOfUsingTheirStaleConstant(int source)
    {
        var (_, levels) = WorldProgressionTests.LoadAssets();
        var script = levels.GetScene("map01_lv002")!.ScriptsById[10011];
        var altered = new LvLevelScript { ScriptId = script.ScriptId, EmbeddedActionMap = script.EmbeddedActionMap!
            .Replace("\"_position\":{\"paramSource\":0", $"\"_position\":{{\"paramSource\":{source}", StringComparison.Ordinal) };
        var output = LevelScriptGraphExecutor.ExecuteTrigger(altered, new(), "OnScriptActive",
            stateContext: new() { QuestState = q => q == "mission_mai_e1m5_q#3" ? 2 : 0 });
        Assert.Empty(output.NpcTransforms);
        Assert.Contains(output.Trace, t => t.Status == "blocked");
    }

    [Fact]
    public void PlacementRecoveryDoesNotReplayGraphsWithOtherGameplayActions()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var source = levels.GetScene("map01_lv002")!;
        var script = source.ScriptsById[10011];
        var root = JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(script.EmbeddedActionMap!)!;
        root["dataMap"]!["actionList"]!.AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse(
            "{\"$type\":\"Beyond.Gameplay.Actions.TriggerServerEvent, Gameplay.Beyond\",\"_ID\":999,\"_nextID\":-1}"));
        var scene = new SceneData { SceneId = source.SceneId };
        scene.Npcs.Add(source.NpcsById[10035]);
        scene.LevelScripts.Add(new() { ScriptId = 10011, EmbeddedActionMap = root.ToJsonString() });
        scene.RebuildIndexes();
        var interest = AtSoth(tables);
        Assert.Empty(interest.LevelScripts.ResolveTrackedNpcPlacement(scene, [10035], interest.Missions.IsQuestProcessing).NpcTransforms);
    }
}
