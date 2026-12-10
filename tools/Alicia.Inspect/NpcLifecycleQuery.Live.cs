using System.Text.Json;
using Alicia.Server.Diagnostics;

namespace Alicia.Inspect;

internal static partial class NpcLifecycleQuery
{
    private static readonly JsonSerializerOptions LiveJsonOptions = new(JsonSerializerDefaults.Web);

    private sealed record Point(float X, float Y, float Z)
    {
        public double DistanceTo(Point other) => Math.Sqrt(
            Math.Pow(X - (double)other.X, 2) + Math.Pow(Y - (double)other.Y, 2) + Math.Pow(Z - (double)other.Z, 2));
    }

    private sealed record LiveNpc(ulong Id, string Template, Point Position, bool WithinEnterRange, bool Eligible,
        bool Streamed, string Reason);

    private sealed record Session(string Uid, bool Authenticated, string Scene, Point Position, string TrackMissionId,
        bool NpcSceneLoading, LiveNpc[]? NpcPlacements, ActiveQuest[]? ActiveQuests,
        Dictionary<ulong, string>? QuestEntityDemands, Dictionary<ulong, string>? ReconstructedEntityDemands,
        VisibilityDecision[]? NpcVisibilityDecisions);

    private sealed record ActiveQuest(string QuestId);

    private sealed record VisibilityDecision(string Scene, ulong Id, long Sequence, string Source,
        bool RequestedVisible, string Outcome);

    internal static async Task<int> PrintLiveAsync(string[] args)
    {
        try
        {
            string? range = Option(args, "--radius");
            float radius = float.PositiveInfinity;
            if (range != null && (!TryReadNumber(range, out radius) || radius <= 0))
                throw new ArgumentException("--radius must be a finite positive number of meters.");

            string? snapshot = Option(args, "--snapshot");
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            string json = snapshot == null
                ? await client.GetStringAsync("http://127.0.0.1:21041/debug/state")
                : await File.ReadAllTextAsync(snapshot);
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var sessions = root.TryGetProperty("sessions", out var entries)
                ? entries.Deserialize<Session[]>(LiveJsonOptions) ?? []
                : new[] { root.Deserialize<Session>(LiveJsonOptions) ?? throw new JsonException("Missing session.") };
            string? uid = Option(args, "--uid");
            var matches = sessions.Where(s => s.Authenticated && !string.IsNullOrEmpty(s.Scene) &&
                (uid == null || s.Uid == uid)).ToArray();
            if (matches.Length != 1)
                throw new ArgumentException(matches.Length == 0 ? "No matching authenticated scene session."
                    : "Multiple authenticated sessions. Select one with --uid.");

            var session = matches[0];
            if (session.NpcPlacements == null)
                throw new ArgumentException("This server build or dump does not include npcPlacements. Load the updated server and take a fresh snapshot.");
            PrintLiveSession(session, radius);
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or HttpRequestException
            or OperationCanceledException or JsonException or ArgumentException)
        {
            Console.Error.WriteLine(ex.Message);
            return 2;
        }
    }

    private static void PrintLiveSession(Session session, float radius)
    {
        var source = NpcLifecycleAnalyzer.Analyze(InspectQueries.ResolveAssetsRoot(), session.Scene);
        var authored = source.Npcs.ToDictionary(n => (n.LevelLogicId, n.EntityDataIdKey));
        var runtime = session.NpcPlacements!.ToDictionary(n => (n.Id, n.Template));
        var lastDecisions = (session.NpcVisibilityDecisions ?? []).Where(d => d.Scene == session.Scene)
            .GroupBy(d => d.Id).ToDictionary(group => group.Key, group => group.MaxBy(d => d.Sequence)!);
        var rows = authored.Keys.Union(runtime.Keys).Select(key =>
        {
            var original = authored.GetValueOrDefault(key);
            var current = runtime.GetValueOrDefault(key);
            var position = current?.Position ?? new Point(original!.X, original.Y, original.Z);
            return (Key: key, Original: original, Current: current, Distance: position.DistanceTo(session.Position));
        }).Where(row => row.Distance <= radius).OrderBy(row => row.Distance).ThenBy(row => row.Key.Item1).ToArray();

        Console.WriteLine($"{session.Scene} | tracked mission={session.TrackMissionId} | source={authored.Count} | server={runtime.Count} | listed={rows.Length}");
        Console.WriteLine($"Active quests: {string.Join(", ", (session.ActiveQuests ?? []).Select(q => q.QuestId))}");
        if (session.NpcSceneLoading)
            Console.WriteLine("Initial scene load pending.");

        foreach (var (key, original, current, distance) in rows)
        {
            string status = current switch
            {
                null => "missing-from-runtime-data",
                { Streamed: true } => "streamed",
                _ when session.NpcSceneLoading => "scene-loading",
                { Eligible: true, WithinEnterRange: true } => "eligible-not-streamed",
                { Eligible: true } => "outside-enter-range",
                { Reason: "default-hidden-awaiting-show" } when original?.Classification is
                    NpcLifecycleCategory.UnownedNoSignal or NpcLifecycleCategory.ReconstructedAmbiguousOrSkipped => "show-rule-unresolved",
                _ => "withheld"
            };
            Console.WriteLine(FormattableString.Invariant(
                $"{distance,7:F1} m  {key.Item1,-7} {key.Item2}  {status}"));
            Console.WriteLine($"           {current?.Reason ?? "absent from loaded scene"} | {original?.SourceFile ?? "absent from source audit"}");
            if (original != null)
                Console.WriteLine($"           {original.Classification}: {original.ClassificationReason}");
            if (current != null)
            {
                if (session.QuestEntityDemands?.GetValueOrDefault(current.Id) is { } quest)
                    Console.WriteLine($"           quest demand: {quest}");
                if (session.ReconstructedEntityDemands?.GetValueOrDefault(current.Id) is { } population)
                    Console.WriteLine($"           reconstructed demand: {population}");
                if (lastDecisions.TryGetValue(current.Id, out var decision))
                    Console.WriteLine($"           last request: {(decision.RequestedVisible ? "show" : "hide")} | {decision.Source} | {decision.Outcome}");
            }
        }
    }
}
