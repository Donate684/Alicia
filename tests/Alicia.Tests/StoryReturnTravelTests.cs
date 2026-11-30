using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed partial class StoryReturnTravelTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    private const string Mission = "mission_mai_e1m8";
    private const string Waiting = "mission_mai_e1m8_q#b56dc3";
    private const string Before = "mission_mai_e1m8_q#9058d4";
    private const string Next = "mission_mai_e1m10";

    [Fact]
    public async Task ActualDepartureDialogue_TransportsButWaitsForDestinationLoad_ThenExposesQinAndHiddenSubmit()
    {
        using var server = new GameServer();
        var (tables, interest) = Prepare(server, Before);
        string[] roster = [.. interest.OwnedChars];
        ulong[] squad = [.. interest.Teams[0].CharTeam];
        string root = Path.Combine(Path.GetTempPath(), "alicia-story-return-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            using var departure = new MemoryStream();
            await Invoke(server, "HandleFinishDialogAsync", departure, Serialize(new CsFinishDialog { DialogId = "dlg_e1m8q5" }),
                new CsHead { UpSeqId = 99 }, interest, CancellationToken.None);
            var frames = Frames(departure.ToArray());
            Assert.Equal(131, frames[0].Head.MsgId);
            Assert.Equal(99UL, frames[0].Head.UpSeqId);
            var transfer = Read<ScEnterSceneNotify>(Assert.Single(frames, f => f.Head.MsgId == 24).Body);
            Assert.Equal("map01_lv001", transfer.SceneName);
            Assert.Equal(21UL, transfer.SceneId);
            Assert.Equal(469f, transfer.Position!.X);
            Assert.Equal(107.11f, transfer.Position.Y);
            Assert.Equal(217.83f, transfer.Position.Z);
            Assert.True(interest.PendingTeleportOnSceneLoad);
            Assert.True(interest.Missions.IsQuestProcessing(Waiting));
            Assert.False(interest.Missions.HasMission(Next));
            Assert.All(frames.Where(f => f.Head.MsgId == 21), f => Assert.Equal("map01_lv002", Read<ScObjectEnterView>(f.Body).SceneName));
            Assert.Equal(roster, interest.OwnedChars);
            Assert.Equal(squad, interest.Teams[0].CharTeam);
            Assert.Equal(17, interest.GetCharProfileByObjId(1)!.Level);
            Assert.Equal(5f, interest.CharStates[1].Hp); // Travel is not a heal or squad grant.

            using var stale = new MemoryStream();
            await Invoke(server, "HandleSceneLoadFinishAsync", stale, Serialize(new CsSceneLoadFinish { SceneName = "map01_lv002" }),
                new CsHead { UpSeqId = 100 }, interest, CancellationToken.None);
            Assert.Empty(stale.ToArray());
            Assert.Equal("map01_lv001", interest.CurrentScene);

            using var arrival = new MemoryStream();
            await Invoke(server, "HandleSceneLoadFinishAsync", arrival, Serialize(new CsSceneLoadFinish { SceneName = "map01_lv001" }),
                new CsHead { UpSeqId = 101 }, interest, CancellationToken.None);
            var loaded = Frames(arrival.ToArray());
            Assert.Contains(loaded, f => f.Head.MsgId == 25 && f.Head.UpSeqId == 101);
            Assert.False(interest.PendingTeleportOnSceneLoad);
            Assert.Equal(3, interest.Missions.ActiveMissions[Mission].MissionState);
            Assert.Equal(2, interest.Missions.ActiveMissions[Next].MissionState);
            Assert.True(interest.Missions.IsQuestProcessing(Next + "_q#20"));
            Assert.False(interest.Missions.ActiveQuests[Next + "_q#20"].Objectives["a88e8b61"].IsComplete);
            Assert.True(interest.Missions.IsQuestProcessing(Next + "_q#21"));
            Assert.False(interest.Missions.ActiveQuests[Next + "_q#21"].Objectives["5523da52"].IsComplete);
            Assert.Contains(80040UL, interest.Missions.GetRequiredTrackingEntityIds(tables.Missions, "map01_lv001",
                ((LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!).GetScene("map01_lv001")!));
            var visible = loaded.Where(f => f.Head.MsgId == 21).SelectMany(f => Read<ScObjectEnterView>(f.Body).Detail!.NpcList)
                .Concat(loaded.Where(f => f.Head.MsgId == 25).SelectMany(f => Read<ScSelfSceneInfo>(f.Body).Detail!.NpcList));
            Assert.Contains(visible,
                e => e.CommonInfo!.Id == 80040);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task PersistedWaitingStage_ResumesAfterSourceHandshake_WithoutRepeatingDialogueOrCompletingMapGoal()
    {
        using var server = new GameServer(); var (_, interest) = Prepare(server, Waiting);
        string root = Path.Combine(Path.GetTempPath(), "alicia-story-resume-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            interest.PendingTeleportOnSceneLoad = true; // Reconnect in the old map.
            using var output = new MemoryStream();
            await Invoke(server, "HandleSceneLoadFinishAsync", output, Serialize(new CsSceneLoadFinish { SceneName = "map01_lv002" }),
                new CsHead { UpSeqId = 71 }, interest, CancellationToken.None);
            var frames = Frames(output.ToArray());
            Assert.True(frames.FindIndex(f => f.Head.MsgId == 25) < frames.FindIndex(f => f.Head.MsgId == 24));
            Assert.Single(frames, f => f.Head.MsgId == 24);
            Assert.True(interest.Missions.IsQuestProcessing(Waiting));
            Assert.False(interest.Missions.HasMission(Next));
            Assert.Equal("map01_lv001", PlayerSaveManager.LoadWorld(interest.Uid, out _).SceneName);
            using var repeated = new MemoryStream();
            Assert.False(await (Task<bool>)typeof(GameServer).GetMethod("TryResumeStoryTravelAsync", Flags)!.Invoke(server,
                [repeated, interest, CancellationToken.None])!);
            Assert.Empty(repeated.ToArray());
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task DepartureNotFinished_AndUnreviewedMapObjectives_DoNotAuthorizeTravel()
    {
        using var server = new GameServer(); var (tables, interest) = Prepare(server, Before);
        using var output = new MemoryStream();
        Assert.False(await (Task<bool>)typeof(GameServer).GetMethod("TryResumeStoryTravelAsync", Flags)!.Invoke(server,
            [output, interest, CancellationToken.None])!);
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, Waiting), tables.Missions);
        interest.TransitionToScene("map01_lv003", tables.GetSceneId("map01_lv003"), new(1, 2, 3), new());
        interest.PendingTeleportOnSceneLoad = false;
        Assert.False(await (Task<bool>)typeof(GameServer).GetMethod("TryResumeStoryTravelAsync", Flags)!.Invoke(server,
            [output, interest, CancellationToken.None])!);
        Assert.Empty(output.ToArray());
        Assert.Single(tables.Missions.TravelStages);
        Assert.False(new MissionTravelDefinition { MissionId = Mission, SourceScene = "map01_lv002", DestinationScene = "map01_lv001",
            PrerequisiteQuestId = Before, WaitingQuestId = Waiting }.IsValidFor(tables.Missions)); // No reviewed provenance.
    }

    private static (TableAssetsLoader, SceneInterestManager) Prepare(GameServer server, string quest)
    {
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", Flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        ((LevelDataLoader)typeof(GameServer).GetField("_levelData", Flags)!.GetValue(server)!).LoadFromAssets();
        var interest = new SceneInterestManager { Uid = "story-return-test" };
        interest.OwnedChars.AddRange(["chr_0003_endmin", "chr_0001_pelica", "chr_0002_chen"]);
        interest.EnsureCharProfilesAndTeams(tables);
        interest.GetCharProfileByObjId(1)!.Level = 17;
        interest.CharStates[1] = (5, 0.25f, false);
        interest.TransitionToScene("map01_lv002", 2, new(401, 72, 360), new(0, 330, 0));
        interest.PendingTeleportOnSceneLoad = false;
        interest.Missions.LoadFromSave(StoryNpcTrackingTests.At(Mission, quest), tables.Missions);
        StoryCharacterRewards.Reconcile(interest, tables); // Seed existing earned recruits; travel itself must not replace the squad.
        interest.BindMissionCatalog(tables.Missions);
        return (tables, interest);
    }

    private static async Task Invoke(GameServer server, string method, params object[] arguments) =>
        await (Task)typeof(GameServer).GetMethod(method, Flags)!.Invoke(server, arguments)!;
    private static byte[] Serialize<T>(T value) { using var stream = new MemoryStream(); Serializer.Serialize(stream, value); return stream.ToArray(); }
    private static T Read<T>(byte[] bytes) => Serializer.Deserialize<T>(new MemoryStream(bytes));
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
