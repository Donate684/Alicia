using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class DiagnosticToolsTests
{
    [Fact]
    public void StoppedEpisode_RemainsFrozenWhileRollingCaptureContinues_AndRestoreStartsNewWindow()
    {
        var interest = new SceneInterestManager();
        void Capture(float x)
        {
            var step = new DiagnosticStep();
            Assert.True(interest.Recorder.Begin(interest, step));
            interest.Position.X = x; interest.Recorder.End(interest, step);
        }
        interest.Recorder.Start(); Capture(10); interest.Recorder.Stop();
        string stoppedId = interest.Recorder.Snapshot(new()).Manifest.SessionId;
        Capture(20); interest.Recorder.Stop();
        var frozen = interest.Recorder.Snapshot(new());
        Assert.True(frozen.Manifest.FrozenEpisode);
        Assert.Equal(stoppedId, frozen.Manifest.SessionId);
        Assert.Equal(10, frozen.Final!.World.PosX);
        Assert.Equal(20, interest.Recorder.Snapshot(new(), currentWindow: true).Final!.World.PosX);
        interest.Recorder.Discontinue("external restore"); Capture(30);
        var fresh = interest.Recorder.Snapshot(new());
        Assert.False(fresh.Manifest.FrozenEpisode);
        Assert.Equal(1, fresh.Segments[0].Steps[0].Sequence);
        Assert.Equal(20, fresh.Segments[0].Initial.World.PosX);
        Assert.Equal(30, fresh.Final!.World.PosX);
    }
    [Fact]
    public void Checkpoint_RoundTripRetainsPrivateScriptStateAndCountedKills()
    {
        var (tables, levels) = WorldProgressionTests.LoadAssets();
        var source = new SceneInterestManager();
        source.LoadSaves("diagnostic", WorldSaveState.CreateNewStarter(), new(), new(), new(), tables);
        source.LevelScripts.SyncScene("map01_lv001", levels.GetScene("map01_lv001"));
        var checkpoint = source.CaptureDiagnosticCheckpoint();
        var script = checkpoint.ScriptRuntime["map01_lv001"][5];
        script.Blackboard["privateCounter"] = new() { ValueType = 3, ValueIntList = [17] };
        script.EntityLists["privateEnemies"] = [111, 222];
        script.ConsumedServerEvents.Add("once-only"); script.InitialStartExecuted = true;
        checkpoint.CountedKills.Add(new("quest", 111));
        var restored = new SceneInterestManager(); restored.RestoreDiagnosticCheckpoint("diagnostic", checkpoint, tables);
        var actual = restored.CaptureDiagnosticCheckpoint();
        Assert.Equal(17, actual.ScriptRuntime["map01_lv001"][5].Blackboard["privateCounter"].ValueIntList[0]);
        Assert.Equal(new ulong[] {111,222}, actual.ScriptRuntime["map01_lv001"][5].EntityLists["privateEnemies"]);
        Assert.Contains("once-only", actual.ScriptRuntime["map01_lv001"][5].ConsumedServerEvents);
        Assert.Contains(new CountedKill("quest", 111), actual.CountedKills);
        actual.ScriptRuntime["map01_lv001"][5].Blackboard["privateCounter"].ValueIntList[0] = 99;
        Assert.Equal(17, checkpoint.ScriptRuntime["map01_lv001"][5].Blackboard["privateCounter"].ValueIntList[0]);
    }
    [Fact]
    public void RollingCapture_EvictsWholeSegments_AndKeepsAReplayablePrefixCheckpoint()
    {
        var interest = new SceneInterestManager();
        for (int i = 0; i < 280; i++)
        {
            interest.Position.X = i;
            var step = new DiagnosticStep { UtcTime = DateTimeOffset.UnixEpoch.AddSeconds(i) };
            Assert.True(interest.Recorder.Begin(interest, step)); interest.Recorder.End(interest, step);
        }
        var recording = interest.Recorder.Snapshot(new());
        Assert.True(recording.Manifest.Truncated);
        Assert.Equal(8, recording.Segments.Count);
        Assert.Equal(33, recording.Segments[0].Steps[0].Sequence);
        Assert.Equal(32, recording.Segments[0].Initial.World.PosX);
        Assert.True(recording.Segments.Sum(s => s.Steps.Count) <= 256);
        interest.Recorder.Fail("test fault");
        Assert.False(interest.Recorder.Begin(interest, new()));
        Assert.Contains(interest.Recorder.Snapshot(new()).Manifest.Limitations, s => s.Contains("test fault", StringComparison.Ordinal));
        interest.Recorder.Start(); Assert.True(interest.Recorder.Begin(interest, new()));
    }
    [Fact]
    public async Task ClockAndSaveRoot_AreAsyncLocal_AndDoNotLeakAcrossTasks()
    {
        string root = Path.Combine(Path.GetTempPath(), "AliciaDiagnosticScope-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var tasks = Enumerable.Range(0, 2).Select(async i =>
            {
                using var scope = PlayerSaveManager.UseIsolatedRoot(Path.Combine(root, "scope" + i));
                using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddDays(i), RandomSeed = 123 });
                await Task.Yield();
                PlayerSaveManager.SaveWorld("same-uid", new WorldSaveState { SceneName = "scene" + i });
                Assert.Equal("scene" + i, PlayerSaveManager.LoadWorld("same-uid", out _).SceneName);
                Assert.Equal(DateTimeOffset.UnixEpoch.AddDays(i), DiagnosticExecution.UtcNow);
                Assert.Equal(new Random(123).Next(0, 1000), DiagnosticExecution.NextRandom(0, 1000));
            });
            await Task.WhenAll(tasks);
            Assert.Null(DiagnosticExecution.Current);
            Assert.True(DiagnosticExecution.UtcNow.Year >= 2026);
        }
        finally { DeletePrivateRoot(root); }
    }
    [Fact]
    public void ReferenceComparison_RequiresProvenance_AndOnlyNormalizesDeclaredVolatileFields()
    {
        static ReferenceTrace Trace(float x, uint time, ulong seq) => new()
        {
            Provenance = "Synthetic test", Scope = "Teleport packet only",
            Packets = [new("OUT", Convert.ToBase64String(FrameCodec.Encode(CmdId.ScSceneTeleport, seq,
                new ScSceneTeleport { SceneName = "map01_lv001", Position = new(x,2,3), ServerTime = time, ObjIdList = [1] })))]
        };
        var first = Trace(1, 100, 1); var timed = Trace(1, 200, 2);
        Assert.NotEmpty(ReferenceTrace.Compare(first, timed));
        Assert.Empty(ReferenceTrace.Compare(first, timed, semantic: true));
        Assert.NotEmpty(ReferenceTrace.Compare(first, Trace(99,200,2), semantic: true));
        Assert.Throws<InvalidDataException>(() => new ReferenceTrace().Validate());
    }
    [Fact]
    public void BundleIntegrity_RejectsChangedContentAndUnknownVersion()
    {
        string root = Path.Combine(Path.GetTempPath(), "AliciaDiagnosticBundle-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string path = Path.Combine(root, "episode.zip");
            DiagnosticBundle.Write(path, new(), "{}");
            Assert.Equal(1, DiagnosticBundle.Read(path).Manifest.Version);
            using (var zip = ZipFile.Open(path, ZipArchiveMode.Update))
            { zip.GetEntry("state-dump.json")!.Delete(); using var writer = new StreamWriter(zip.CreateEntry("state-dump.json").Open()); writer.Write("changed"); }
            Assert.Throws<InvalidDataException>(() => DiagnosticBundle.Read(path));
            DiagnosticBundle.Write(path, new() { Manifest = new() { Version = 99 } }, "{}");
            Assert.Throws<InvalidDataException>(() => DiagnosticBundle.Read(path));
        }
        finally { DeletePrivateRoot(root); }
    }
    [Fact]
    public void DependencyIndex_ConnectsRealQuestScriptBarrierAndTreeReward()
    {
        var index = RestorationIndex.Build(FindAssets());
        var related = index.Related("quest:mission_mai_e1m4_q#13", 3);
        Assert.Contains(related, l => l.From.StartsWith("script:map01_lv001/5/", StringComparison.Ordinal));
        Assert.Contains(index.Links, l => l.From == "doodad:picks_tundra_tree_3" && l.To == "reward:reward_doodad_tree_1");
        Assert.Contains(index.Links, l => l.From == "entity:map01_lv001/70576" && l.To == "entity:map01_lv002/457");
        var explanation = DiagnosticExplanation.Explain(index, "quest:mission_mai_e1m4_q#15");
        Assert.False(explanation.HasRecordedState);
        Assert.DoesNotContain(explanation.Findings, f => f.Certainty == "recorded-fact");
        foreach (string type in new[] { "ShowSceneDecoration", "ShowUIToast", "PlayRadio" })
            Assert.Contains(index.Capabilities, c => c.Type == type && c.Status == "client-presentation" && c.Ownership == "client-owned");
    }
    [Fact]
    public void ResourceVerification_DetectsMissingExportsHashesDependenciesAndEscapingPaths()
    {
        string root = Path.Combine(Path.GetTempPath(), "AliciaResources-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "present.json"), "{}");
            var inventory = new ResourceInventory
            {
                Provenance = "Synthetic", BuildId = "test",
                Resources = [new("present", "present.json", DiagnosticJson.Hash(Encoding.UTF8.GetBytes("{}")), []),
                    new("missing", "missing.json", "BAD", ["unknown"]), new("escape", "../outside", "BAD", [])]
            };
            var findings = inventory.Verify(root);
            Assert.Contains(findings, s => s.StartsWith("Missing export", StringComparison.Ordinal));
            Assert.Contains(findings, s => s.StartsWith("Missing declared dependency", StringComparison.Ordinal));
            Assert.Contains(findings, s => s.StartsWith("Export path escapes", StringComparison.Ordinal));
            File.WriteAllText(Path.Combine(root, "present.json"), "changed");
            Assert.Contains(inventory.Verify(root), s => s.StartsWith("Export fingerprint mismatch", StringComparison.Ordinal));
        }
        finally { DeletePrivateRoot(root); }
    }
    [Fact]
    public void StateChanges_ApplyEscapedPathsArraysAdditionsAndDeletions_AndRespectLimits()
    {
        using var before = JsonDocument.Parse("""{"a/b":{"~key":1},"list":[1,2],"removed":true}""");
        using var after = JsonDocument.Parse("""{"a/b":{"~key":2},"list":[1,2,3],"added":null}""");
        var changes = DiagnosticStateDiff.Compare(before.RootElement, after.RootElement, out bool truncated);
        Assert.False(truncated);
        Assert.Contains(changes, c => c.Path == "/a~1b/~0key");
        Assert.True(DiagnosticStateDiff.TryRead(after.RootElement, "/a~1b/~0key", out var value));
        Assert.Equal(2, value.GetInt32());
        Assert.False(DiagnosticStateDiff.TryRead(after.RootElement, "/missing", out _));
        var applied = DiagnosticStateDiff.Apply(System.Text.Json.Nodes.JsonNode.Parse(before.RootElement.GetRawText())!, changes);
        Assert.Equal(DiagnosticJson.Canonical(after.RootElement), DiagnosticJson.Canonical(JsonSerializer.SerializeToElement(applied)));
        DiagnosticStateDiff.Compare(before.RootElement, after.RootElement, out truncated, 1);
        Assert.True(truncated);
    }
    private static string FindAssets()
    {
        string? root = AppContext.BaseDirectory;
        while (root != null && !Directory.Exists(Path.Combine(root, "assets", "config"))) root = Directory.GetParent(root)?.FullName;
        return Path.Combine(root ?? throw new DirectoryNotFoundException(), "assets");
    }
    private static void DeletePrivateRoot(string root)
    {
        string resolved = Path.GetFullPath(root);
        if (!resolved.StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        Directory.Delete(resolved, true);
    }
}
