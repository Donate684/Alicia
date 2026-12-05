using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed partial class StoryReturnTravelTests
{
    [Fact]
    public async Task AicFinalObjective_AcceptsQuarryMissionButKeepsPlayerAtBase_ForBothQinDialogues()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        string root = Path.Combine(Path.GetTempPath(), "alicia-aic-walk-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            interest.TransitionToScene("map01_lv001", 21, new(333.282f, 113.118f, 338.163f), new(0, 120, 0));
            interest.PendingTeleportOnSceneLoad = false;
            interest.Missions.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", "mission_mai_e1m9_q#d0d84f"), tables.Missions);
            using var output = new MemoryStream();
            // Exact body of report69517b27 event165/315/seq114, following Andre dialogue.
            await server.QuestSync.HandleUpdateQuestObjectiveAsync(
                server.CreateContext(output, interest, CancellationToken.None),
                Convert.FromBase64String("ChltaXNzaW9uX21haV9lMW05X3EjZDBkODRmEgwKCDE5OTRmYTAwEAE="),
                new CsHead { UpSeqId = 114 });
            var frames = Frames(output.ToArray());
            Assert.DoesNotContain(frames, f => f.Head.MsgId is 24 or 88);
            Assert.Equal("map01_lv001", interest.CurrentScene); Assert.False(interest.PendingTeleportOnSceneLoad);
            Assert.Equal(333.282f, interest.Position.X);
            Assert.Equal("mission_mai_e2m1", interest.Missions.TrackMissionId);
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e2m1_q#001"));
            var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!;
            Assert.Contains(40037UL, interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv001", levels.GetScene("map01_lv001")!));
            var qin = levels.GetScene("map01_lv001")!.NpcsById[40037];
            Assert.Equal("npc_0010_qinjc_g01_i005", qin.EntityDataIdKey);
            Assert.Equal(573.817f, qin.Position.X);
            var saved = interest.Missions.ExportSave(); interest.Missions.LoadFromSave(saved, tables.Missions);
            foreach (string dialog in new[] { "dlg_e2m1q1_new", "dlg_e2m1q2_new" })
            {
                using var reply = new MemoryStream();
                await server.DialogAndGuide.HandleFinishDialogAsync(
                    server.CreateContext(reply, interest, CancellationToken.None),
                    Serialize(new CsFinishDialog { DialogId = dialog,
                        TrunkIdList = dialog == "dlg_e2m1q2_new" ? ["dlg_e2m1q2_003"] : [] }),
                    new CsHead { UpSeqId = 115 });
                var dialogFrames = Frames(reply.ToArray());
                Assert.Equal((int)CmdId.ScFinishDialog, dialogFrames.First().Head.MsgId);
                Assert.DoesNotContain(dialogFrames, f => f.Head.MsgId is (int)CmdId.ScEnterSceneNotify or (int)CmdId.ScSceneTeleport);
                Assert.Equal("map01_lv001", interest.CurrentScene);
            }
            Assert.True(interest.Missions.IsQuestProcessing("mission_mai_e2m1_q#004"));
            // A map objective waits for real travel; merely activating it must not satisfy it.
            Assert.False(interest.Missions.ActiveQuests["mission_mai_e2m1_q#004"].Objectives["320b49e5"].IsComplete);
            Assert.Equal("map01_lv003", tables.Missions.Get("mission_mai_e2m1")!.SceneId);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task PostFmvPrologueAcceptance_RetainsEstablishedEntryTravel()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        string root = Path.Combine(Path.GetTempPath(), "alicia-prologue-travel-" + Guid.NewGuid().ToString("N"));
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            interest.TransitionToScene("map01_dg003", tables.GetSceneId("map01_dg003"), new(), new());
            interest.PendingTeleportOnSceneLoad = false;
            var state = StoryNpcTrackingTests.At("mission_mai_e1m1", "mission_mai_e1m1_q#1");
            state.Missions.Add(new() { MissionId = "mission_mai_e0m1", MissionState = 3 });
            interest.Missions.LoadFromSave(state, tables.Missions);
            var update = new MissionUpdateResult(); update.NewlyAcceptedMissions.Add(("mission_mai_e1m1", "map01_dg001"));
            using var output = new MemoryStream();
            await server.QuestSync.DispatchMissionUpdateNotificationsAsync(
                server.CreateContext(output, interest, CancellationToken.None), update, sendReplyAsNotify: true);
            Assert.Equal("map01_dg001", Read<ScEnterSceneNotify>(Assert.Single(Frames(output.ToArray()), f => f.Head.MsgId == 24).Body).SceneName);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
