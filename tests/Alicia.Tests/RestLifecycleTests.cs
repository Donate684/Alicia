using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class RestLifecycleTests
{
    [Theory]
    [InlineData("map01_lv001")]
    [InlineData("map01_lv002")]
    public async Task Rest_RevivesAtTenPercentAndPreservesLivingHealthAcrossRepeatedRequests(string sceneName)
    {
        using var server = new GameServer();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        string root = Path.Combine(Path.GetTempPath(), "alicia-rest-" + Guid.NewGuid().ToString("N"));
        using var isolated = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            var interest = new SceneInterestManager { Uid = "rest-test", LastCampId = 58, RevivalMode = 2,
                CheckpointScene = sceneName, CheckpointPos = new(999, 999, 999) };
            interest.OwnedChars.Clear();
            interest.OwnedChars.AddRange(["chr_0003_endmin", "chr_0001_pelica", "chr_0002_chen"]);
            interest.EnsureCharProfilesAndTeams(tables);
            interest.Teams[0].CharTeam = [3, 1];
            interest.Teams[0].LeaderId = 3;
            interest.TransitionToScene(sceneName, tables.GetSceneId(sceneName), new(203, 30, 118), new(0, 73, 0));
            interest.CharStates[1] = (0, 0.25f, true);
            interest.CharStates[2] = (0, 0.5f, true);
            interest.CharStates[3] = (1, 0.75f, false);
            foreach (ulong id in interest.CharStates.Keys)
                interest.SyncCharStateToProfile(id);
            interest.MarkEntityKilled(560);
            string missions = System.Text.Json.JsonSerializer.Serialize(interest.Missions.ExportSave());
            string inventory = System.Text.Json.JsonSerializer.Serialize(interest.Inventory.ExportSave());

            string blocked = Path.Combine(root, "blocked-world");
            Directory.CreateDirectory(root);
            File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
            using (var failedSave = new MemoryStream())
            {
                await (Task)typeof(GameServer).GetMethod("HandleRestAsync", flags)!.Invoke(server,
                    [failedSave, new CsHead { UpSeqId = 76 }, interest, CancellationToken.None])!;
                Assert.Equal((0.0, 0.25f, true), interest.CharStates[1]);
                Assert.Equal((0.0, 0.5f, true), interest.CharStates[2]);
                var failedFrames = Frames(failedSave.ToArray());
                Assert.True(Read<ScCharSyncStatus>(failedFrames[0].Body).IsDead);
                Assert.Empty(Read<ScSelfSceneInfo>(failedFrames.Last().Body).ReviveChars);
            }

            for (int attempt = 0; attempt < 2; attempt++)
            {
                using var output = new MemoryStream();
                await (Task)typeof(GameServer).GetMethod("HandleRestAsync", flags)!.Invoke(server,
                    [output, new CsHead { UpSeqId = 77 }, interest, CancellationToken.None])!;
                var frames = Frames(output.ToArray());
                Assert.Equal([87, 87, 87, 25], frames.Select(f => f.Head.MsgId));
                for (int i = 0; i < 3; i++)
                {
                    ulong id = (ulong)i + 1;
                    var status = Read<ScCharSyncStatus>(frames[i].Body);
                    Assert.Equal(id, status.ObjId);
                    Assert.False(status.IsDead);
                    double expectedHp = id == 3 ? 1 : interest.GetCharMaxHp(id, tables) * 0.10;
                    Assert.Equal(expectedHp, status.BattleInfo!.Hp);
                    Assert.Equal(id * 0.25f, status.BattleInfo.UltimateSp);
                    Assert.Equal((status.BattleInfo.Hp, status.BattleInfo.UltimateSp, false), interest.CharStates[id]);
                }
                var rest = Read<ScSelfSceneInfo>(frames.Last().Body);
                Assert.Equal(77UL, frames.Last().Head.UpSeqId);
                Assert.Equal(2, rest.SelfInfoReason); // Captured Proto.SELF_INFO_REASON_TYPE.SlrReviveRest.
                Assert.Equal(sceneName, rest.SceneName);
                Assert.Equal(tables.GetSceneId(sceneName), rest.SceneId);
                Assert.Equal(58, rest.LastCampId);
                Assert.Equal(2, rest.RevivalMode);
                Assert.NotNull(rest.Empty);
                Assert.Equal(new ulong[] { 3, 1 }, rest.Detail!.CharList.Select(c => c.CommonInfo!.Id));
                Assert.Equal(attempt == 0 ? new ulong[] { 1, 2 } : [], rest.ReviveChars);
                Assert.All(rest.Detail.CharList, c => Assert.Equal(203, c.CommonInfo!.Position!.X));
                Assert.Equal(203, interest.Position.X); // Rest is not checkpoint death revival.
                Assert.Equal(73, interest.Rotation.Y);
                Assert.True(interest.IsEntityDead(560));
                Assert.Equal(missions, System.Text.Json.JsonSerializer.Serialize(interest.Missions.ExportSave()));
                Assert.Equal(inventory, System.Text.Json.JsonSerializer.Serialize(interest.Inventory.ExportSave()));
                var saved = PlayerSaveManager.LoadWorld(interest.Uid, out _);
                Assert.Equal(203, saved.PosX);
                for (ulong id = 1; id <= 3; id++)
                {
                    var profile = saved.CharProfiles[interest.OwnedChars[(int)id - 1]];
                    Assert.Equal(interest.CharStates[id].Hp, profile.Hp);
                    Assert.Equal(interest.CharStates[id].Sp, profile.UltimateSp);
                    Assert.False(profile.IsDead);
                }
            }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static T Read<T>(byte[] body) => Serializer.Deserialize<T>(new MemoryStream(body));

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
