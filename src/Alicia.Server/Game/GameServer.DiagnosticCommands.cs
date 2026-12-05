using System.Text;
using Alicia.Core.Server;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private Dictionary<string, string> _diagnosticAssetHashes = new(StringComparer.Ordinal);
    public void InitializeDiagnosticAssets(string? assetsRoot = null)
    {
        string root = assetsRoot ?? LevelDataLoader.ResolveAssetsRoot();
        try
        {
            _levelData.LoadFromAssets(root, (level, src, msg) => OnLog?.Invoke(level, src, msg));
            _tables.LoadFromAssets(root, (level, src, msg) => OnLog?.Invoke(level, src, msg));
            _diagnosticAssetHashes = DiagnosticBundle.FingerprintAssets(root);
        }
        finally
        {
            AssetFs.ReleaseBundle(root);
        }
    }
    public DiagnosticManifest BuildDiagnosticManifest(string uid) => new()
    {
        Uid = uid, AssetSha256 = new(_diagnosticAssetHashes, StringComparer.Ordinal),
        ServerSha256 = DiagnosticJson.Hash(Encoding.UTF8.GetBytes(typeof(GameServer).Assembly.ManifestModule.ModuleVersionId.ToString())),
        Limitations = ["Server fingerprint is SHA256 of the assembly MVID.",
            "Captured commands cover server behavior only; client physics/UI cannot be emulated.",
            "Unsupported script actions and client callbacks remain visible in graph traces.",
            "Capture is session-local; concurrent cross-session global counter interleavings can appear as explicit replay divergences.",
            "Attached wall-clock log tails may contain other sessions; replay checkpoints/events are identified by this manifest session ID."]
    };
    private string HandleDiagnosticCommand(SceneInterestManager interest, string[] parts)
    {
        string op = parts.Length > 1 ? parts[1].ToLowerInvariant() : "status";
        switch (op)
        {
            case "start": interest.Recorder.Start(); return "Diagnostic recording started; movement and merged logical commands are retained.";
            case "stop": interest.Recorder.Stop(); return "Diagnostic recording stopped; retained events can be exported.";
            case "status": return $"Session={interest.Recorder.SessionId} recording={interest.Recorder.ExplicitRecording} automaticPaused={interest.Recorder.AutomaticCapturePaused} events={interest.Recorder.StepCount} stoppedEpisodeEvents={interest.Recorder.StoppedStepCount} truncated={interest.Recorder.Truncated} fault={interest.Recorder.Fault ?? "none"}";
            case "export":
            case "export-current":
            {
                string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia", "diagnostics");
                string path = Path.Combine(root, "episode-" + DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fff", System.Globalization.CultureInfo.InvariantCulture) + "-" + interest.Recorder.SessionId + ".zip");
                return "Diagnostic bundle: " + ExportDiagnosticBundle(interest, path, currentWindow: op == "export-current");
            }
            default: return "Usage: diag start | stop | status | export | export-current";
        }
    }
    public string ExportDiagnosticBundle(SceneInterestManager interest, string path, bool currentWindow = false)
    {
        var recording = interest.Recorder.Snapshot(BuildDiagnosticManifest(interest.Uid), currentWindow);
        recording.Final ??= interest.CaptureDiagnosticCheckpoint();
        var attachments = new Dictionary<string, string>
        { ["EPISODE_REPORT.md"] = DiagnosticExplanation.RecordingReport(recording) };
        string logs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia", "logs");
        foreach (string name in new[] { "latest.log", "packets_detail.log" }) attachments[name] = ReadSharedTail(Path.Combine(logs, name), 1500);
        attachments["Player.log"] = ReadSharedTail(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "Hypergryph", "Endfield_TAlpha", "Player.log"), 300);
        return DiagnosticBundle.Write(path, recording, System.Text.Json.JsonSerializer.Serialize(BuildSessionSnapshotObject("recording", interest), DebugDumpJsonOptions), attachments);
    }
    private static string ReadSharedTail(string path, int count)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (stream.Length > 4 * 1024 * 1024) stream.Seek(-4 * 1024 * 1024, SeekOrigin.End);
            using var reader = new StreamReader(stream); var lines = new Queue<string>();
            while (reader.ReadLine() is { } line) { lines.Enqueue(line); while (lines.Count > count) lines.Dequeue(); }
            return string.Join(Environment.NewLine, lines);
        }
        catch (IOException ex) { return "Unavailable: " + ex.Message; }
    }
}
