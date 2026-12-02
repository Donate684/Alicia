using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class MissionEntryTests
{
    [Fact]
    public async Task GorgeFinalDialogClearsTrackingAndOlderCompletedSavesLoadWithoutIt()
    {
        using var context = new AnchorCoreStartupTests.Context();
        const string mission = "mission_mai_e2m8";
        context.Enter("mission_mai_e2m8_q#4");
        var frames = await context.Dispatch(CmdId.CsFinishDialog, new CsFinishDialog
        {
            DialogId = "dlg_e2m8q2", TrunkIdList = ["dlg_e2m8q2_001"]
        });
        int completed = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScMissionStateUpdate &&
            Serializer.Deserialize<ScMissionStateUpdate>(new MemoryStream(frame.Body)) is { MissionId: mission, MissionState: 3 });
        int cleared = frames.FindIndex(frame => frame.Head.MsgId == (int)CmdId.ScTrackMissionChange &&
            string.IsNullOrEmpty(Serializer.Deserialize<ScTrackMissionChange>(new MemoryStream(frame.Body)).MissionId));
        Assert.True(completed >= 0 && cleared > completed);
        var save = PlayerSaveManager.LoadMissions(context.Player.Uid);
        Assert.Empty(save.TrackMissionId);
        Assert.Contains(save.Missions, state => state.MissionId == mission && state.MissionState == 3);
        var legacy = new MissionsSaveState { Missions = save.Missions, Quests = save.Quests, TrackMissionId = mission };
        var restored = new MissionManager();
        restored.LoadFromSave(legacy, context.Tables.Missions);
        Assert.Empty(restored.BuildSyncMissionPacket().TrackMissionId);
    }

    [Fact]
    public void GorgeCampSetup_ActivatesOriginalDescentAndNineDestinationBranches()
    {
        const string mission = "mission_mai_e2m8";
        const string setup = "mission_mai_e2m8_q#default";
        const string descent = "mission_mai_e2m8_q#0";
        const string sceneName = "map01_lv006";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, setup), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv005", tables.Missions, null).HasAnyChange);

        var update = manager.ReconcilePresentationStages(sceneName, tables.Missions, null);
        Assert.Contains(update.StateUpdates, state => state.QuestId == setup && state.QuestState == 3);
        Assert.True(manager.IsQuestProcessing(descent));
        Assert.False(manager.ActiveQuests[descent].Objectives["b8f42c21"].IsComplete);
        Assert.False(manager.IsQuestProcessing("mission_mai_e2m8_q#002"));
        var hidden = tables.Missions.Get(mission)!.Quests.Where(q => q.Hidden && q.Objectives.Count == 1).ToArray();
        Assert.Equal(9, hidden.Length);
        Assert.All(hidden, quest =>
        {
            Assert.True(manager.IsQuestProcessing(quest.QuestId));
            Assert.False(Assert.Single(manager.ActiveQuests[quest.QuestId].Objectives.Values).IsComplete);
            Assert.NotNull(levels.GetScene(sceneName)!.FindInteractiveByMissionArea(quest.EnterMissionAreaId!));
        });
        Assert.Contains(100007UL, manager.GetRequiredTrackingEntityIds(tables.Missions, sceneName, levels.GetScene(sceneName)!));
        Assert.Empty(update.CompletedRewardIds);
        Assert.False(manager.ReconcilePresentationStages(sceneName, tables.Missions, null).HasAnyChange);
    }

    [Fact]
    public async Task DistantGorgeMarkerRemainsStreamedAfterMovement()
    {
        using var context = new AnchorCoreStartupTests.Context();
        const string arrival = "mission_mai_e2m8_q#001";
        context.Enter("mission_mai_e2m8_q#000");
        var start = new Vector(701.8925f, 47.3737f, 643.8138f);
        var load = await context.Dispatch(CmdId.CsSceneLoadFinish, new CsSceneLoadFinish { SceneName = "map01_lv006" });
        Assert.Contains(load.Where(frame => frame.Head.MsgId == (int)CmdId.ScObjectEnterView)
            .SelectMany(frame => Serializer.Deserialize<ScObjectEnterView>(new MemoryStream(frame.Body)).Detail!.InteractiveList),
            actor => actor.CommonInfo!.Id == 100016);
        await context.MoveWave(start);
        await context.MoveWave(new Vector(start.X + 4, start.Y, start.Z));
        Assert.True(context.Player.IsEntityVisible(100016));
        Assert.False(context.Player.Missions.ActiveQuests[arrival].Objectives["094a2e5a"].IsComplete);
    }

    [Fact]
    public void GorgeSetupWithNoClientStartTrigger_ExposesOriginalArrivalWithoutCompletingIt()
    {
        const string mission = "mission_mai_e2m8";
        const string setup = "mission_mai_e2m8_q#000";
        const string arrival = "mission_mai_e2m8_q#001";
        const string sceneName = "map01_lv006";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, setup), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv005", tables.Missions, null).HasAnyChange);

        var update = manager.ReconcilePresentationStages(sceneName, tables.Missions, null);
        Assert.Contains(update.StateUpdates, state => state.QuestId == setup && state.QuestState == 3);
        Assert.Contains(update.StateUpdates, state => state.QuestId == arrival && state.QuestState == 2);
        Assert.False(manager.ActiveQuests[arrival].Objectives["094a2e5a"].IsComplete);
        var scene = levels.GetScene(sceneName)!;
        var area = Assert.IsType<LvInteractive>(scene.FindInteractiveByMissionArea("mission_mai_e2m8_q001"));
        Assert.Equal(100016UL, area.LevelLogicId);
        Assert.Contains(area.LevelLogicId, manager.GetRequiredTrackingEntityIds(tables.Missions, sceneName, scene));
        Assert.Equal(mission, manager.TrackMissionId);
        Assert.Empty(update.CompletedRewardIds);
        Assert.False(manager.ReconcilePresentationStages(sceneName, tables.Missions, null).HasAnyChange);
    }

    [Theory]
    [InlineData("e2m6", "7dfd17", "600efc", "fae685", "566a7613", "0febeae7", "61", 10000UL)]
    [InlineData("e2m7", "ef95dc", "b21388", "b2db97", "03a7f75a", "ac5fbdc7", "1", 60000UL)]
    public void BranchSetup_ExposesAuthoredArea_AndPreservesLiteralOtherMissionPredicate(
        string suffix, string entryId, string nextId, string monitorId, string monitorCondition, string destinationCondition,
        string areaId, ulong areaActor)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        string mission = "mission_mai_" + suffix, entry = mission + "_q#" + entryId;
        string next = mission + "_q#" + nextId, monitor = mission + "_q#" + monitorId;
        const string sceneName = "map01_lv006";
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At(mission, entry), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv005", tables.Missions, null).HasAnyChange);
        var update = manager.ReconcilePresentationStages(sceneName, tables.Missions, null);
        Assert.Contains(update.StateUpdates, s => s.QuestId == entry && s.QuestState == 3);
        Assert.Contains(update.StateUpdates, s => s.QuestId == next && s.QuestState == 2);
        Assert.True(manager.IsQuestProcessing(monitor));
        Assert.False(manager.ActiveQuests[monitor].Objectives[monitorCondition].IsComplete);
        Assert.False(manager.ActiveQuests[next].Objectives[destinationCondition].IsComplete);
        Assert.Contains(areaId, manager.GetRequiredMissionAreaIds(tables.Missions, sceneName));
        var scene = levels.GetScene(sceneName)!;
        var area = Assert.IsType<LvInteractive>(scene.FindInteractiveByMissionArea(areaId));
        Assert.Equal(areaActor, area.LevelLogicId);
        Assert.False(SceneTriggerGeometry.Contains(area, new(454.98f, 60.257f, 511.4f)));
        Assert.Empty(update.CompletedRewardIds);
        Assert.Equal(mission, manager.TrackMissionId);
        Assert.False(manager.ReconcilePresentationStages(sceneName, tables.Missions, null).HasAnyChange);
        var restored = new MissionManager(); restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.True(restored.IsQuestProcessing(next));
        Assert.True(restored.IsQuestProcessing(monitor));
        Assert.False(restored.ReconcilePresentationStages(sceneName, tables.Missions, null).HasAnyChange);
        // Original binary comparer is NotEqual1, omitted by the old importer.
        Assert.True(restored.EvaluateStoryStateConditions(tables.Missions, null).HasAnyChange);
        Assert.False(restored.IsQuestProcessing(monitor));
        Assert.True(restored.IsQuestProcessing(next));
        Assert.False(restored.ActiveQuests[next].Objectives[destinationCondition].IsComplete);
    }

    [Theory]
    [InlineData("mission_mai_e2m6", "mission_mai_e2m6_q#fae685", "mission_mai_e2m7")]
    [InlineData("mission_mai_e2m7", "mission_mai_e2m7_q#b2db97", "mission_mai_e2m6")]
    public void CompletedPeer_DoesNotSatisfyOriginalNotEqualMonitor(string mission, string monitor, string peer)
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        var save = StoryNpcTrackingTests.At(mission, monitor);
        save.Missions.Add(new() { MissionId = peer, MissionState = 3 });
        var manager = new MissionManager(); manager.LoadFromSave(save, tables.Missions);
        Assert.False(manager.EvaluateStoryStateConditions(tables.Missions, null).HasAnyChange);
        Assert.True(manager.IsQuestProcessing(monitor));
    }

    [Fact]
    public void SourceVerifiedEmptyEntry_ExposesOriginalAreaMarkerAndDialogGate_AcrossReload()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#680ddd"), tables.Missions);
        Assert.False(manager.ReconcilePresentationStages("map01_lv001", tables.Missions, null).HasAnyChange);
        var update = manager.ReconcilePresentationStages("map01_lv002", tables.Missions, null);
        Assert.Contains(update.StateUpdates, s => s.QuestId == "mission_mai_e1m6_q#5b7f97" && s.QuestState == 2);
        Assert.True(manager.IsQuestProcessing("mission_mai_e1m6_q#5b7f97"));
        Assert.False(Assert.Single(manager.ActiveQuests["mission_mai_e1m6_q#5b7f97"].Objectives.Values).IsComplete);
        Assert.Contains(20004UL, manager.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv002", levels.GetScene("map01_lv002")!));
        Assert.Contains("e1m6_1", manager.GetRequiredMissionAreaIds(tables.Missions, "map01_lv002"));
        Assert.False(manager.EvaluateDialogConditions("dlg_e1m5q9", tables.Missions, null).HasAnyChange);
        Assert.Empty(update.CompletedRewardIds);
        var restored = new MissionManager();
        restored.LoadFromSave(manager.ExportSave(), tables.Missions);
        Assert.False(restored.ReconcilePresentationStages("map01_lv002", tables.Missions, null).HasAnyChange);
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m6_q#5b7f97"));
    }
}
