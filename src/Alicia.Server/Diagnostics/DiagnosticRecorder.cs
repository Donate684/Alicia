using System.Text;
using System.Text.Json;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

/// <summary>Rolling whole-checkpoint segments; never evict only the prefix events of a retained checkpoint.</summary>
public sealed class DiagnosticRecorder
{
    private readonly List<DiagnosticSegment> _segments = [];
    private long _sequence;
    private long _bytes;
    private JsonElement? _lastState;
    private List<DiagnosticSegment>? _stoppedSegments;
    private DiagnosticCheckpoint? _stoppedFinal;
    private string _stoppedSessionId = "";
    private bool _stoppedTruncated;
    public int StoppedStepCount => _stoppedSegments?.Sum(s => s.Steps.Count) ?? 0;
    private readonly List<string> _boundaries = [];
    public string? Fault { get; private set; }
    public bool ExplicitRecording { get; private set; }
    public bool Truncated { get; private set; }
    public string SessionId { get; private set; } = Guid.NewGuid().ToString("N");
    public int StepCount => _segments.Sum(s => s.Steps.Count);
    public void Start()
    {
        _stoppedSegments = null; _stoppedFinal = null;
        _boundaries.Clear();
        _segments.Clear(); _lastState = null; _sequence = 0; _bytes = 0; Truncated = false;
        Fault = null; ExplicitRecording = true; SessionId = Guid.NewGuid().ToString("N");
    }
    public void Stop()
    {
        if (!ExplicitRecording && _stoppedSegments != null) return;
        _stoppedSegments = [.. _segments];
        _stoppedFinal = _lastState?.Deserialize<DiagnosticCheckpoint>(DiagnosticJson.Options);
        _stoppedSessionId = SessionId; _stoppedTruncated = Truncated;
        _segments.Clear(); _lastState = null; _bytes = 0; _sequence = 0;
        SessionId = Guid.NewGuid().ToString("N"); Truncated = false; ExplicitRecording = false;
    }
    public bool Begin(SceneInterestManager interest, DiagnosticStep step)
    {
        if (Fault != null) return false;
        if (_segments.Count == 0 || _segments[^1].Steps.Count >= 32)
        {
            var segment = new DiagnosticSegment { Initial = interest.CaptureDiagnosticCheckpoint() };
            _bytes += Encoding.UTF8.GetByteCount(DiagnosticJson.Serialize(segment.Initial));
            _segments.Add(segment);
        }
        _lastState ??= JsonSerializer.SerializeToElement(_segments[^1].Initial, DiagnosticJson.Options);
        step.Sequence = ++_sequence;
        _segments[^1].Steps.Add(step);
        return true;
    }
    public void End(SceneInterestManager interest, DiagnosticStep step)
    {
        if (_segments.Count == 0 || !_segments[^1].Steps.Contains(step)) return;
        var state = JsonSerializer.SerializeToElement(interest.CaptureDiagnosticCheckpoint(), DiagnosticJson.Options);
        step.StateSha256 = DiagnosticStateDiff.Hash(state);
        step.StateChanges = DiagnosticStateDiff.Compare(_lastState!.Value, state, out bool truncated);
        step.StateChangesTruncated = truncated;
        _lastState = state;
        _bytes += Encoding.UTF8.GetByteCount(DiagnosticJson.Serialize(step));
        int maxSegments = ExplicitRecording ? 64 : 8;
        long maxBytes = ExplicitRecording ? 64L * 1024 * 1024 : 16L * 1024 * 1024;
        while (_segments.Count > 1 && (_segments.Count > maxSegments || _bytes > maxBytes))
        {
            _bytes -= Encoding.UTF8.GetByteCount(DiagnosticJson.Serialize(_segments[0].Initial)) +
                _segments[0].Steps.Sum(s => Encoding.UTF8.GetByteCount(DiagnosticJson.Serialize(s)));
            _segments.RemoveAt(0); Truncated = true;
        }
        if (_bytes > maxBytes) { _segments.Clear(); _lastState = null; _bytes = 0; Truncated = true; }
    }
    public void Discontinue(string reason)
    {
        _stoppedSegments = null; _stoppedFinal = null;
        _segments.Clear(); _lastState = null; _bytes = 0; _sequence = 0; Truncated = true;
        SessionId = Guid.NewGuid().ToString("N");
        if (_boundaries.Count < 32) _boundaries.Add(reason);
    }
    public void Fail(string reason)
    {
        Fault = reason; _segments.Clear(); _bytes = 0; Truncated = true;
    }
    public DiagnosticRecording Snapshot(DiagnosticManifest manifest, bool currentWindow = false)
    {
        bool stopped = !currentWindow && _stoppedSegments != null;
        manifest.Limitations.AddRange(_boundaries);
        if (!stopped && Fault != null) manifest.Limitations.Add("Capture disabled after diagnostic failure: " + Fault);
        manifest.SessionId = stopped ? _stoppedSessionId : SessionId;
        manifest.ExplicitRecording = !stopped && ExplicitRecording;
        manifest.FrozenEpisode = stopped;
        manifest.Truncated = stopped ? _stoppedTruncated : Truncated;
        return DiagnosticJson.Clone(new DiagnosticRecording
        {
            Manifest = manifest, Segments = stopped ? [.. _stoppedSegments!] : [.. _segments],
            Final = stopped ? _stoppedFinal : _lastState?.Deserialize<DiagnosticCheckpoint>(DiagnosticJson.Options)
        });
    }
}
