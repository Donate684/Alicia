using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class WorldProgressionTests
{
    internal static (TableAssetsLoader Tables, LevelDataLoader Levels) LoadAssets()
    {
        string? folder = AppContext.BaseDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "assets", "tables")))
            folder = Directory.GetParent(folder)?.FullName;
        Assert.NotNull(folder);
        var tables = new TableAssetsLoader();
        var levels = new LevelDataLoader();
        tables.LoadFromAssets(Path.Combine(folder, "assets"));
        levels.LoadFromAssets(Path.Combine(folder, "assets"));
        return (tables, levels);
    }

    [Fact]
    public void E0m1_PostFmvTransition_IsCentralized_Idempotent_AndSurvivesReload()
    {
        var (tables, levels) = LoadAssets();
        var interest = new SceneInterestManager();
        interest.ResetToPrologue(tables);
        Assert.False(interest.Missions.ReconcileSceneTransition("map01_dg003", tables.Missions, null).HasAnyChange);
        interest.Missions.AdvancePrologueToQuestIfBehind("mission_mai_e0m1_q#99", tables.Missions, null);
        Assert.False(interest.Missions.ReconcileSceneTransition("map01_dg003", tables.Missions, null).HasAnyChange);
        var properties = new Dictionary<string, DynamicParameter>
        {
            ["is_FMV02_End"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        interest.Missions.EvaluatePropertyConditions("map01_dg003", 20006, properties, tables.Missions, null);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"));
        Assert.False(interest.Missions.ReconcileSceneTransition("map01_dg001", tables.Missions, null).HasAnyChange);

        var restored = new MissionManager();
        restored.LoadFromSave(interest.Missions.ExportSave(), tables.Missions);
        var recovered = restored.ReconcileSceneTransition("map01_dg003", tables.Missions, null);
        Assert.Contains(recovered.NewlyAcceptedMissions, m => m.MissionId == "mission_mai_e1m1" && m.SceneId == "map01_dg001");
        Assert.True(restored.IsQuestProcessing("mission_mai_e1m1_q#1"));
        Assert.False(restored.ReconcileSceneTransition("map01_dg003", tables.Missions, null).HasAnyChange);

        var spawn = SceneSpawnResolver.Resolve("map01_dg001", tables, levels);
        Assert.NotNull(spawn.Team);
        Assert.Equal(["chr_0003_endmin", "chr_0004_pelica"], spawn.Team);
        Assert.Equal(756.4719f, spawn.Position.X);
        Assert.Equal(-17f, spawn.Rotation.Y);
        interest.TransitionToScene("map01_dg001", tables.GetSceneId("map01_dg001"), spawn.Position, spawn.Rotation, spawn.Team);
        Assert.Contains("chr_0004_pelica", interest.OwnedChars);
        Assert.Equal(spawn.Team, interest.TeamChars);
    }

    [Fact]
    public void E1m1_CombatAndAreas_AdvanceToE1m2_WithTableSpawn()
    {
        var (tables, levels) = LoadAssets();
        var missions = new MissionManager();
        missions.AcceptMission("mission_mai_e1m1", tables.Missions, null);
        missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", tables.Missions, null);
        missions.EvaluateEnemyKilledConditions("map01_dg001", 43, tables.Missions, null);
        missions.EvaluateEnemyKilledConditions("map01_dg001", 44, tables.Missions, null);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m1_q#3"));
        foreach (string area in new[] { "e1m1_1", "e1m1_2", "e1m1_3", "e1m1_4", "e1m1_5" })
            missions.EvaluateAreaEnteredConditions("map01_dg001", area, tables.Missions, null);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m1_q#8"));
        missions.EvaluateEnemyKilledConditions("map01_dg001", 36, tables.Missions, null);
        missions.EvaluateEnemyKilledConditions("map01_dg001", 76, tables.Missions, null);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m1_q#8"));
        missions.EvaluateEnemyKilledConditions("map01_dg001", 77, tables.Missions, null);
        missions.EvaluateAreaEnteredConditions("map01_dg001", "e1m1_6", tables.Missions, null);
        var entered = missions.EvaluateMapEnteredConditions("map01_lv001", tables.Missions, null);
        Assert.Contains(entered.NewlyAcceptedMissions, m => m.MissionId == "mission_mai_e1m2");
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m2_q#10"));
        var spawn = SceneSpawnResolver.Resolve("map01_lv001", tables, levels);
        Assert.Equal(469f, spawn.Position.X);
        Assert.Equal(107.11f, spawn.Position.Y);
        Assert.Equal(217.83f, spawn.Position.Z);
        Assert.Equal("region_102", tables.GetFactoryRegion("map01_lv001"));
        Assert.Null(tables.GetFactoryRegion("map01_dg003"));
    }

    [Fact]
    public void SpawnResolver_ReadsAssetValues_AndRejectsMissingScene()
    {
        var (tables, levels) = LoadAssets();
        var definition = tables.SceneDefinitions["map01_dg003"];
        definition.PlayerInitPos = new() { X = 123, Y = 456, Z = 789 };
        definition.PlayerInitRot = new() { Y = 25 };
        var spawn = SceneSpawnResolver.Resolve("map01_dg003", tables, levels);
        Assert.Equal(123f, spawn.Position.X);
        Assert.Equal(456f, spawn.Position.Y);
        Assert.Equal(25f, spawn.Rotation.Y);
        Assert.Throws<InvalidOperationException>(() => SceneSpawnResolver.Resolve("missing_scene", tables, levels));
    }

    [Fact]
    public void StoryEntry_UsesNextMissionArea_BeforeMapEnterCompletes_AndActivatesIntroTrigger()
    {
        var (tables, levels) = LoadAssets();
        var entry = SceneSpawnResolver.ResolveStoryEntry("map01_lv001", "mission_mai_e1m1", tables, levels);
        Assert.Equal(518.77f, entry.Position.X);
        Assert.Equal(105.95f, entry.Position.Y);
        Assert.Equal(218.43f, entry.Position.Z);
        var sameEntry = SceneSpawnResolver.ResolveStoryEntry("map01_lv001", "mission_mai_e1m2", tables, levels);
        Assert.Equal(entry.Position.X, sameEntry.Position.X);
        Assert.Equal(469f, SceneSpawnResolver.Resolve("map01_lv001", tables, levels).Position.X);
        var missions = new MissionManager();
        missions.AcceptMission("mission_mai_e1m2", tables.Missions, null);
        var scripts = new LevelScriptManager();
        var activated = scripts.ActivateEligibleProximateScripts("map01_lv001", entry.Position,
            levels.GetScene("map01_lv001"), missions.IsQuestProcessing);
        Assert.Contains(20009, activated);
        var area = levels.GetScene("map01_lv001")!.FindInteractiveByMissionArea("ma_e1m2_00")!;
        area.Position = new() { X = 525, Y = 106, Z = 220 };
        Assert.Equal(525f, SceneSpawnResolver.ResolveStoryEntry("map01_lv001", "mission_mai_e1m1", tables, levels).Position.X);
        var eastPassage = SceneSpawnResolver.ResolveStoryEntry("map01_dg001", "mission_mai_e1m1", tables, levels);
        Assert.Equal(756.4719f, eastPassage.Position.X);
    }

    [Fact]
    public void E0m1_RealCatalogObjectives_ReachE1m1_InOrder_WithoutDirectQuestCompletion()
    {
        var (tables, _) = LoadAssets();
        var missions = new MissionManager();
        missions.ResetToStarter(tables.Missions);
        var definition = tables.Missions.Get("mission_mai_e0m1")!;
        var visited = new HashSet<string>();
        for (int guard = 0; missions.TrackMissionId == definition.MissionId && guard < 40; guard++)
        {
            var active = Assert.Single(missions.ActiveQuests.Values, q => q.QuestState == 2);
            Assert.True(visited.Add(active.QuestId), $"Progression stalled at {active.QuestId}");
            var quest = Assert.Single(definition.Quests, q => q.QuestId == active.QuestId);
            foreach (var objective in quest.Objectives)
            {
                var condition = objective.Condition!;
                switch (condition.Type)
                {
                    case "ReachDestination":
                        missions.EvaluateAreaEnteredConditions(condition.SceneId!, condition.AreaId!, tables.Missions, null);
                        break;
                    case "CheckLevelScriptPropertyBool":
                        missions.EvaluatePropertyConditions(condition.SceneId!, condition.ScriptId!.Value,
                            new() { [condition.PropertyKey!] = new() { ValueType = 1, RealType = 1, ValueBoolList = [condition.TargetBool ?? true] } }, tables.Missions, null);
                        break;
                    case "CheckLevelScriptPropertyInt":
                        missions.EvaluatePropertyConditions(condition.SceneId!, condition.ScriptId!.Value,
                            new() { [condition.PropertyKey!] = new() { ValueType = 3, RealType = 3, ValueIntList = [condition.TargetInt!.Value] } }, tables.Missions, null);
                        break;
                    default: Assert.Fail($"Unexpected prologue objective {condition.Type}"); break;
                }
            }
            missions.ReconcileSceneTransition("map01_dg003", tables.Missions, null);
            // A reconnect midway through the arena must preserve objective order and values.
            if (active.QuestId == "mission_mai_e0m1_q#103")
            {
                var saved = missions.ExportSave();
                missions = new MissionManager();
                missions.LoadFromSave(saved, tables.Missions);
            }
        }
        Assert.Contains("mission_mai_e0m1_q#1", visited);
        Assert.Contains("mission_mai_e0m1_q#105", visited);
        Assert.Contains("mission_mai_e0m1_q#99", visited);
        Assert.Equal("mission_mai_e1m1", missions.TrackMissionId);
        Assert.True(missions.IsQuestProcessing("mission_mai_e1m1_q#1"));
    }
}
