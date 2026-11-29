namespace Alicia.Server.Diagnostics;

/// <summary>Async-local execution context: recording/replay must never change another session's clock or save root.</summary>
public sealed class DiagnosticExecution : IDisposable
{
    private static readonly AsyncLocal<DiagnosticExecution?> Slot = new();
    private readonly DiagnosticExecution? _previous;
    public static DiagnosticExecution? Current => Slot.Value;
    public DiagnosticStep Step { get; }
    public Random Random { get; }
    public static DateTimeOffset UtcNow => Current?.Step.UtcTime ?? DateTimeOffset.UtcNow;
    public static int NextRandom(int min, int max) => (Current?.Random ?? Random.Shared).Next(min, max);
    public DiagnosticExecution(DiagnosticStep step)
    {
        Step = step; Random = new Random(step.RandomSeed);
        _previous = Slot.Value; Slot.Value = this;
    }
    public void Dispose() => Slot.Value = _previous;
}
