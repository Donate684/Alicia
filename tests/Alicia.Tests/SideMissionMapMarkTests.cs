using System.Reflection;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class SideMissionMapMarkTests
{
    [Fact]
    public void SnapshotAndDeltaFollowAvailabilityAndActiveObjectives()
    {
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var levels = transport.LevelData;
        var catalog = transport.Tables.Missions;
        var player = new SceneInterestManager();
        var missions = player.Missions;
        var park = levels.GetScene(PreventionSideMission.Map)!;
        var quarry = levels.GetScene(ScottSideMission.Map)!;
        var hub = levels.GetScene(ReadingSideMission.Map)!;
        var chasm = levels.GetScene(RemainingSideMissions.Chasm)!;

        var before = SideMissionMapMarks.Build(missions, catalog, levels);
        var ryan = At(before.Values, park, park.NpcsById[20001]);
        At(before.Values, park, park.NpcsById[10000]); // Two offers from Edel share one marker.
        At(before.Values, chasm, chasm.InteractivesById[90018]);
        At(before.Values, chasm, chasm.InteractivesById[110008]);
        Assert.DoesNotContain(before.Values, mark => mark.SceneName == quarry.SceneId);
        Assert.DoesNotContain(before.Values, mark => IsAt(mark, hub, hub.NpcsById[ReadingSideMission.Tassia]));

        var save = new MissionsSaveState
        {
            Missions =
            [
                new() { MissionId = PreventionSideMission.Mission, MissionState = 2 },
                new() { MissionId = ReadingSideMission.StoryGate, MissionState = 3 },
                new() { MissionId = ScottSideMission.StoryGate, MissionState = 3 },
                new() { MissionId = FieldCultivationMission.Mission, MissionState = 3 },
                new() { MissionId = SideMissionScriptAcceptance.MissionId, MissionState = 3 }
            ],
            Quests = [new() { QuestId = PreventionSideMission.ReadTerminal, QuestState = 2 }]
        };
        missions.LoadFromSave(save, catalog);
        var active = SideMissionMapMarks.Build(missions, catalog, levels);
        var terminal = At(active.Values, park, park.InteractivesById[20013]);
        var scott = At(active.Values, quarry, quarry.NpcsById[ScottSideMission.Scott]);
        At(active.Values, hub, hub.NpcsById[ReadingSideMission.Tassia]);
        At(active.Values, park, park.NpcsById[10000]); // Edel still has another offer.
        var delta = SideMissionMapMarks.Difference(before, active);
        Assert.Contains(terminal, delta.ChangedList);
        Assert.Contains(scott, delta.ChangedList);
        Assert.Contains(ryan.MarkInstId, delta.DeletedInstIdList);
        Assert.Contains(At(before.Values, chasm, chasm.InteractivesById[90018]).MarkInstId, delta.DeletedInstIdList);

        var pin = new SceneMapMark { MarkInstId = "custom_1", SceneName = park.SceneId };
        player.DynamicMapMarks.Add(pin.MarkInstId, pin);
        var full = (ScSceneMapMarkSync)typeof(GameServer)
            .GetMethod("BuildMapMarkSyncPacket", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(server, [player])!;
        Assert.Contains(pin, full.SceneMapMarkList);
        Assert.Contains(full.SceneMapMarkList, mark => mark.MarkInstId == terminal.MarkInstId &&
            !mark.IsStatic && mark.MarkInfoId == "mark_mis_branch" && mark.MarkState == 1);
        Assert.Single(player.DynamicMapMarks);

        missions.TrackMission(PreventionSideMission.Mission);
        Assert.Contains(terminal.MarkInstId,
            SideMissionMapMarks.Difference(active, SideMissionMapMarks.Build(missions, catalog, levels)).DeletedInstIdList);
        missions.StopTracking();
        missions.ActiveQuests[PreventionSideMission.ReadTerminal].Objectives["0fbadd36"] = new() { IsComplete = true };
        Assert.DoesNotContain(terminal.MarkInstId, SideMissionMapMarks.Build(missions, catalog, levels).Keys);
        missions.ActiveMissions[PreventionSideMission.Mission].MissionState = 3;
        var completed = SideMissionMapMarks.Build(missions, catalog, levels);
        Assert.DoesNotContain(terminal.MarkInstId, completed.Keys);
        Assert.DoesNotContain(ryan.MarkInstId, completed.Keys);
    }

    private static SceneMapMark At(IEnumerable<SceneMapMark> marks, SceneData scene, LvEntityBase entity) =>
        Assert.Single(marks, mark => IsAt(mark, scene, entity));

    private static bool IsAt(SceneMapMark mark, SceneData scene, LvEntityBase entity) =>
        mark.SceneName == scene.SceneId && mark.Position is { } p &&
        p.X == entity.Position.X && p.Y == entity.Position.Y && p.Z == entity.Position.Z;
}
