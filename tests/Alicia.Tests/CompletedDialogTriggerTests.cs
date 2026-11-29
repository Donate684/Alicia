using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class CompletedDialogTriggerTests
{
    [Fact]
    public void OldCampDialogue_IsDisabledOnReturn_AndCannotBeRearmedByClientCacheOrForce()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var scene = levels.GetScene("map01_lv001")!;
        var interest = new SceneInterestManager();
        var save = StoryNpcTrackingTests.At("mission_mai_e1m10", "mission_mai_e1m10_q#20");
        save.Missions.Add(new() { MissionId = "mission_mai_e1m2", MissionState = 3 });
        interest.Missions.LoadFromSave(save, tables.Missions);
        interest.BindMissionCatalog(tables.Missions);
        var scripts = interest.LevelScripts;
        Assert.Contains(scripts.PackedLevelScripts(scene.SceneId, scene), s => s.ScriptId == 20009 && s.State == 1);
        Assert.False(scripts.CanActivateScript(scene.SceneId, 20009, scene, interest.Missions.IsQuestProcessing));
        Assert.False(scripts.SetClientActive(scene.SceneId, 20009, true, scene));
        Assert.False(scripts.SetClientActive(scene.SceneId, 20009, false, scene));
        Assert.False(scripts.CommitCacheStep(scene.SceneId, 20009, scene));
        Assert.False(scripts.ForceSetState(scene.SceneId, 20009, LevelScriptState.Enabled, scene));
        Assert.DoesNotContain(20009, scripts.ActivateEligibleProximateScripts(scene.SceneId, new(527.81f, 105.8f, 220.93f), scene,
            interest.Missions.IsQuestProcessing));
        var saved = scripts.ExportSave();
        scripts.LoadFromSave(saved);
        Assert.Contains(scripts.PackedLevelScripts(scene.SceneId, scene), s => s.ScriptId == 20009 && s.State == 1);
        Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e1m10_q#20"));
        Assert.False(interest.Missions.ActiveQuests["mission_mai_e1m10_q#20"].Objectives["a88e8b61"].IsComplete);
    }

    [Fact]
    public void OriginalCampDialogue_StillStartsOnItsQuest_ButNotBeforeIt()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets(); var scene = levels.GetScene("map01_lv001")!;
        var interest = new SceneInterestManager();
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m1", "mission_mai_e1m1_q#1"), tables.Missions);
        interest.BindMissionCatalog(tables.Missions);
        Assert.False(interest.LevelScripts.CanActivateScript(scene.SceneId, 20009, scene, interest.Missions.IsQuestProcessing));
        Assert.False(interest.LevelScripts.SetClientActive(scene.SceneId, 20009, true, scene));
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m2", "mission_mai_e1m2_q#10"), tables.Missions);
        Assert.True(interest.LevelScripts.CanActivateScript(scene.SceneId, 20009, scene, interest.Missions.IsQuestProcessing));
        Assert.True(interest.LevelScripts.SetClientActive(scene.SceneId, 20009, true, scene));
        interest.Missions.EvaluateDialogConditions("dlg_e1m2q1", tables.Missions, null);
        Assert.Contains(interest.LevelScripts.PackedLevelScripts(scene.SceneId, scene), s => s.ScriptId == 20009 && s.State == 1);
    }
}
