using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class NpcLifecycleToolAndVisibilityTests
{
    [Theory]
    [InlineData(2, 2, false)]
    [InlineData(2, 3, true)]
    [InlineData(3, 0, true)]
    public void HubFactionRepresentatives_StreamOnlyAfterHubRestoration(int missionState, int questState, bool expected)
    {
        const string rebuildMission = "mission_mai_e1m8";
        const string restoredQuest = "mission_mai_e1m8_q#9058d4";
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var interest = new SceneInterestManager();
        interest.TransitionToScene(scene.SceneId, 21, new Vector(422.733f, 106.094f, 277.317f), new Vector());
        var save = new MissionsSaveState { Missions = [new() { MissionId = rebuildMission, MissionState = missionState }] };
        if (questState != 0)
            save.Quests.Add(new() { QuestId = restoredQuest, QuestState = questState });
        interest.Missions.LoadFromSave(save, tables.Missions);

        var (enter, _) = interest.RefreshPopulation(scene, tables.Population, tables.Missions, stream: true);
        var representatives = (enter?.Detail?.NpcList ?? []).Select(npc => npc.CommonInfo!)
            .Where(npc => npc.Id is 981031 or 981032).OrderBy(npc => npc.Id).ToArray();
        if (!expected)
        {
            Assert.Empty(representatives);
            return;
        }

        Assert.Collection(representatives,
            npc =>
            {
                Assert.Equal("npc_0043_Male01_faction_i001", npc.TemplateId);
                Assert.Equal(422.733f, npc.Position!.X);
            },
            npc =>
            {
                Assert.Equal("npc_3002_Male01_faction_i002", npc.TemplateId);
                Assert.Equal(424.225f, npc.Position!.X);
            });
        Assert.DoesNotContain(981031UL, interest.ExportWorldSave().RevealedEntities);
        Assert.DoesNotContain(981032UL, interest.ExportWorldSave().RevealedEntities);
    }

    [Theory]
    [InlineData("mission_mai_e1m7_q4", 30034, 30035)]
    [InlineData("mission_mai_e1m7_q8", 30035, 30034)]
    public void DestinationDemand_SelectsOnlyTheActorAtTheCurrentObjective(string quest, int expected, int other)
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv002")!;
        var interest = new SceneInterestManager();
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m7", quest), tables.Missions);
        var demands = QuestEntityDemandCollector.Collect(scene.SceneId, scene, interest, tables);
        Assert.Contains("reconstructed-destination:" + quest, demands[(ulong)expected]);
        Assert.DoesNotContain((ulong)other, demands.Keys);
        Assert.DoesNotContain(50048UL, demands.Keys);
    }

    [Fact]
    public void NpcLifecycle_AnalyzesAllRealNpcsWithSourceFile_AndHandlesMissingExtractedDirectory()
    {
        string assetsRoot = LevelDataLoader.ResolveAssetsRoot();
        var report = NpcLifecycleAnalyzer.Analyze(assetsRoot, "all");

        Assert.Equal(157, report.TotalNpcs);
        Assert.Equal(109, report.DefaultHideNpcs);
        Assert.Equal(157, report.Npcs.Count);
        Assert.Equal(157, report.CategoryCounts.Values.Sum());
        Assert.Equal(48, report.CategoryCounts[NpcLifecycleCategory.DefaultVisible]);
        Assert.All(report.Npcs, n => Assert.False(string.IsNullOrWhiteSpace(n.SourceFile)));
        Assert.Contains(report.Npcs, n => n.SceneId == "map01_lv001" && n.LevelLogicId == 20006 &&
            n.SourceFile == "map01_lv001_lv_data_sub_mission_e1m2.json");

        var sourcePlacements = new List<(string File, ulong Id, string? Template)>();
        foreach (string path in Directory.EnumerateFiles(Path.Combine(assetsRoot, "config", "level_data"), "*.json"))
        {
            using var file = JsonDocument.Parse(File.ReadAllText(path));
            if (!file.RootElement.TryGetProperty("npcs", out var npcs) || npcs.ValueKind != JsonValueKind.Array)
                continue;
            foreach (var npc in npcs.EnumerateArray())
                sourcePlacements.Add((Path.GetFileName(path), npc.GetProperty("levelLogicId").GetUInt64(),
                    npc.GetProperty("entityDataIdKey").GetString()));
        }
        Assert.Equal(sourcePlacements.Order(), report.Npcs.Select(n => (n.SourceFile, n.LevelLogicId, (string?)n.EntityDataIdKey)).Order());

        string tempRoot = Path.Combine(Path.GetTempPath(), "alicia-npc-lifecycle-" + Guid.NewGuid().ToString("N"));
        string isolatedAssets = Path.Combine(tempRoot, "Repo", "Alicia", "assets");
        try
        {
            CopyDirectory(Path.Combine(assetsRoot, "tables"), Path.Combine(isolatedAssets, "tables"));
            CopyDirectory(Path.Combine(assetsRoot, "config"), Path.Combine(isolatedAssets, "config"));

            var isolatedReport = NpcLifecycleAnalyzer.Analyze(isolatedAssets, "map01_lv003");
            Assert.False(isolatedReport.HasExtractedLua);
            Assert.Equal(3, isolatedReport.TotalNpcs);
            Assert.Equal(3, isolatedReport.DefaultHideNpcs);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task QuestDialogAndTrackingNpcs_AreTransientDemands_LeaveAfterQuestCompletion_AndDoNotMutateRevealedEntities()
    {
        using var server = new GameServer();
        string root = Path.Combine(Path.GetTempPath(), "alicia-quest-npc-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var tables = GetField<TableAssetsLoader>(server, "_tables");
            var levels = GetField<LevelDataLoader>(server, "_levelData");
            tables.LoadFromAssets();
            levels.LoadFromAssets();

            var scene = levels.GetScene("map01_lv001")!;
            var interest = new SceneInterestManager { Uid = "quest-npc-transient-test" };
            interest.EnsureCharProfilesAndTeams(tables);
            interest.TransitionToScene(scene.SceneId, 21, new Vector(190.91f, 116.41f, 415.99f), new Vector());
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#7"), tables.Missions);
            interest.BindMissionCatalog(tables.Missions);

            // q#7 requires dlg_e1m4q7 (50013 bigbro + 50024 littlebro, both defaultHide=true)
            using (var syncSink = new MemoryStream())
            {
                await server.QuestSync.SyncActiveQuestRequirementsAsync(
                    server.CreateContext(syncSink, interest, CancellationToken.None), scene.SceneId);
                var frames = ReadFrames(syncSink.ToArray());
                var entered = frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectEnterView)
                    .SelectMany(f => Deserialize<ScObjectEnterView>(f.Body).Detail!.NpcList)
                    .Select(n => n.CommonInfo!.Id).ToList();
                Assert.Contains(50013UL, entered);
                Assert.Contains(50024UL, entered);
            }

            Assert.True(interest.IsEntityVisible(50013));
            Assert.True(interest.IsEntityVisible(50024));
            Assert.False(interest.IsEntityRevealed(50013));
            Assert.False(interest.IsEntityRevealed(50024));
            Assert.DoesNotContain(50013UL, interest.ExportWorldSave().RevealedEntities);
            Assert.DoesNotContain(50024UL, interest.ExportWorldSave().RevealedEntities);

            // Complete q#7 via dlg_e1m4q7 -> advances to q#8-1 (no longer needs 50013 / 50024).
            using (var dlgSink = new MemoryStream())
            {
                var update = interest.Missions.EvaluateDialogConditions("dlg_e1m4q7", tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
                await server.QuestSync.DispatchMissionUpdateNotificationsAsync(
                    server.CreateContext(dlgSink, interest, CancellationToken.None), update, sendReplyAsNotify: true);
                var frames = ReadFrames(dlgSink.ToArray());
                var left = frames.Where(f => f.Head.MsgId == (int)CmdId.ScObjectLeaveView)
                    .SelectMany(f => Deserialize<ScObjectLeaveView>(f.Body).ObjList)
                    .Select(o => o.ObjId).ToList();
                Assert.Contains(50013UL, left);
                Assert.Contains(50024UL, left);
            }

            Assert.False(interest.IsEntityVisible(50013));
            Assert.False(interest.IsEntityVisible(50024));
            Assert.False(interest.Visibility.IsEligibleForStreaming(scene.NpcsById[50013]));
            Assert.False(interest.Visibility.IsEligibleForStreaming(scene.NpcsById[50024]));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task ScriptRevealEntities_RemainsPermanent_EvenWhenCoincidingQuestDemandEnds()
    {
        using var server = new GameServer();
        string root = Path.Combine(Path.GetTempPath(), "alicia-script-show-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var tables = GetField<TableAssetsLoader>(server, "_tables");
            var levels = GetField<LevelDataLoader>(server, "_levelData");
            tables.LoadFromAssets();
            levels.LoadFromAssets();

            var scene = levels.GetScene("map01_lv001")!;
            var interest = new SceneInterestManager { Uid = "script-show-permanent-test" };
            interest.EnsureCharProfilesAndTeams(tables);
            interest.TransitionToScene(scene.SceneId, 21, new Vector(173.5f, 113.4f, 380.7f), new Vector());
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m4", "mission_mai_e1m4_q#3-2"), tables.Missions);
            interest.BindMissionCatalog(tables.Missions);

            // Simulate LevelScript.ShowEntity explicitly revealing 50037 permanently alongside quest tracking.
            var showEffects = new ScriptExecutionOutput();
            showEffects.ShowEntity(50037);
            using (var showSink = new MemoryStream())
                await server.Story.ApplyScriptEffectsAsync(server.CreateContext(showSink, interest, CancellationToken.None), scene.SceneId, [], showEffects);

            Assert.True(interest.IsEntityRevealed(50037));
            Assert.Contains(50037UL, interest.ExportWorldSave().RevealedEntities);

            // Sync tracking and then complete q#3-2 -> 50037 must remain visible and revealed.
            using (var syncSink = new MemoryStream())
                await server.QuestSync.SyncActiveQuestRequirementsAsync(server.CreateContext(syncSink, interest, CancellationToken.None), scene.SceneId);

            using (var endSink = new MemoryStream())
            {
                var update = interest.Missions.EvaluateDialogConditions("dlg_e1m4q15", tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
                await server.QuestSync.DispatchMissionUpdateNotificationsAsync(
                    server.CreateContext(endSink, interest, CancellationToken.None), update, sendReplyAsNotify: true);
                var left = ReadFrames(endSink.ToArray())
                    .Where(f => f.Head.MsgId == (int)CmdId.ScObjectLeaveView)
                    .SelectMany(f => Deserialize<ScObjectLeaveView>(f.Body).ObjList)
                    .Select(o => o.ObjId).ToList();
                Assert.DoesNotContain(50037UL, left);
            }

            Assert.True(interest.IsEntityVisible(50037));
            Assert.True(interest.IsEntityRevealed(50037));
            Assert.True(interest.Visibility.IsEligibleForStreaming(scene.NpcsById[50037]));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ReconstructedPopulation_DisambiguatesDuplicatesBySourceFileOrMissionArea_AndRejectsTrueAmbiguity()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var original = levels.GetScene("map01_lv002")!;
        var katia = original.NpcsById[20008];
        var katiaArea = original.FindInteractiveByMissionArea("e1m6_1")!;

        var missions = new MissionManager();
        missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m6", "mission_mai_e1m6_q#dd7bea"), tables.Missions);

        // 1. Disambiguate by SourceFile matching activeMission (e1m6).
        var bySourceScene = new SceneData { SceneId = original.SceneId };
        bySourceScene.Npcs.AddRange([
            new LvNpc { LevelLogicId = 9001, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_mission_e1m6.json", Position = new LvVector3 { X = 0, Y = 0, Z = 0 } },
            new LvNpc { LevelLogicId = 9002, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_mission_e1m8.json", Position = new LvVector3 { X = 0, Y = 0, Z = 0 } }
        ]);
        bySourceScene.RebuildIndexes();
        var issues1 = new List<string>();
        var res1 = tables.Population.Resolve(bySourceScene, missions, tables.Missions, issues1);
        Assert.Equal(9001UL, Assert.Single(res1).Id);
        Assert.Empty(issues1);
        Assert.False(ReconstructedPopulation.SourceFileMatchesMission("map01_lv001_lv_data_sub_e1m10.json", "mission_mai_e1m1"));
        Assert.False(ReconstructedPopulation.SourceFileMatchesMission("map01_lv001_lv_data_sub_side_e1m1.json", "mission_mai_e1m1"));

        // 2. Disambiguate by int_mission_area_box when SourceFile does not distinguish.
        var byAreaScene = new SceneData { SceneId = original.SceneId };
        byAreaScene.Interactives.Add(katiaArea);
        byAreaScene.Npcs.AddRange([
            new LvNpc { LevelLogicId = 9011, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_env_01.json",
                Position = new LvVector3 { X = katiaArea.Position.X, Y = katiaArea.Position.Y, Z = katiaArea.Position.Z } },
            new LvNpc { LevelLogicId = 9012, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_env_01.json",
                Position = new LvVector3 { X = katiaArea.Position.X + 500, Y = katiaArea.Position.Y, Z = katiaArea.Position.Z + 500 } }
        ]);
        byAreaScene.RebuildIndexes();
        var issues2 = new List<string>();
        var res2 = tables.Population.Resolve(byAreaScene, missions, tables.Missions, issues2);
        Assert.Equal(9011UL, Assert.Single(res2).Id);
        Assert.Empty(issues2);

        // 3. Refuse when both candidates are inside the mission area (true ambiguity).
        var trulyAmbiguous = new SceneData { SceneId = original.SceneId };
        trulyAmbiguous.Interactives.Add(katiaArea);
        trulyAmbiguous.Npcs.AddRange([
            new LvNpc { LevelLogicId = 9021, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_env_01.json",
                Position = new LvVector3 { X = katiaArea.Position.X, Y = katiaArea.Position.Y, Z = katiaArea.Position.Z } },
            new LvNpc { LevelLogicId = 9022, EntityType = 256, EntityDataIdKey = katia.EntityDataIdKey, DefaultHide = true,
                SourceFile = "map01_lv002_lv_data_sub_env_01.json",
                Position = new LvVector3 { X = katiaArea.Position.X + 0.1f, Y = katiaArea.Position.Y, Z = katiaArea.Position.Z } }
        ]);
        trulyAmbiguous.RebuildIndexes();
        var issues3 = new List<string>();
        Assert.Empty(tables.Population.Resolve(trulyAmbiguous, missions, tables.Missions, issues3));
        Assert.Contains(issues3, i => i.Contains("matches=2", StringComparison.Ordinal));
    }

    private static T GetField<T>(object target, string name) =>
        (T)target.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(target)!;

    private static List<(CsHead Head, byte[] Body)> ReadFrames(byte[] bytes)
    {
        var frames = new List<(CsHead, byte[])>();
        for (int offset = 0; offset < bytes.Length;)
        {
            int h = bytes[offset], b = bytes[offset + 1] | bytes[offset + 2] << 8;
            frames.Add((Deserialize<CsHead>(bytes[(offset + 3)..(offset + 3 + h)]), bytes[(offset + 3 + h)..(offset + 3 + h + b)]));
            offset += 3 + h + b;
        }
        return frames;
    }

    private static T Deserialize<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));

    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        foreach (string file in Directory.EnumerateFiles(sourceDir))
            File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), overwrite: true);
        foreach (string dir in Directory.EnumerateDirectories(sourceDir))
            CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
    }
}
