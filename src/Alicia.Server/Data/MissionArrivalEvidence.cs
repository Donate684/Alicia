using System.Security.Cryptography;
using System.Text.Json;

namespace Alicia.Server.Data;

// Reviewed terminal boundaries: original conditions + explicit user/video observation.
// This does not infer mission endings from quest IDs or map proximity.
public sealed class MissionArrivalEvidence
{
    public int Version { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public List<Entry> Entries { get; init; } = [];
    public sealed class Entry
    {
        public string MissionId { get; init; } = "";
        public string TerminalQuestId { get; init; } = "";
        public string ArrivalScene { get; init; } = "";
        public string? TerminalDialogId { get; init; }
        public string? TerminalRadioId { get; init; }
        public string? PreviousQuestId { get; init; }
        public string? SourceJsonSha256 { get; init; }
        public string? SourceTailSha256 { get; init; }
        public string NextMissionId { get; init; } = "";
        public List<string> LegacyPostTerminalQuestIds { get; init; } = [];
        public string Provenance { get; init; } = "";
    }
    public static MissionArrivalEvidence Load(string root, MissionConfigLoader catalog, Action<string,string,string>? log)
    {
        try
        {
            using var stream = typeof(MissionArrivalEvidence).Assembly.GetManifestResourceStream("Alicia.Server.Data.mission-arrival-evidence.json");
            var evidence = stream == null ? null : JsonSerializer.Deserialize<MissionArrivalEvidence>(stream);
            string path = Path.Combine(root,"config","missions_catalog.json");
            if (evidence?.Version != 1 || !Alicia.Core.Server.AssetFs.FileExists(path) || !string.Equals(evidence.CatalogSha256,
                Convert.ToHexString(SHA256.HashData(Alicia.Core.Server.AssetFs.ReadAllBytes(path))),StringComparison.OrdinalIgnoreCase)) return new();
            var valid = new List<Entry>();
            foreach (var entry in evidence.Entries)
            {
                var mission = catalog.Get(entry.MissionId);
                var terminal = mission?.Quests.SingleOrDefault(q => q.QuestId == entry.TerminalQuestId);
                if (mission == null || terminal is not { Hidden: false, AutoSucceed: true } ||
                    catalog.GetNextMissionId(entry.MissionId) != entry.NextMissionId || string.IsNullOrWhiteSpace(entry.Provenance) ||
                    entry.LegacyPostTerminalQuestIds.Count == 0 || entry.LegacyPostTerminalQuestIds.Any(id =>
                        mission.Quests.FindIndex(q => q.QuestId == id) <= mission.Quests.IndexOf(terminal))) continue;
                var condition = terminal.Objectives.Count == 1 ? terminal.Objectives[0].Condition : null;
                bool arrival = string.IsNullOrEmpty(entry.TerminalDialogId) &&
                    condition?.Type == "CheckPlayerInMap" && condition.SceneId == entry.ArrivalScene;
                bool dialogue = !string.IsNullOrEmpty(entry.TerminalDialogId) && condition?.Type == "CheckTalkFinish" &&
                    condition.DialogId == entry.TerminalDialogId && mission.SceneId == entry.ArrivalScene &&
                    entry.LegacyPostTerminalQuestIds.Count == 1 &&
                    mission.Quests.Skip(mission.Quests.IndexOf(terminal) + 1).FirstOrDefault(q => !q.Hidden) is { } legacy &&
                    legacy.QuestId == entry.LegacyPostTerminalQuestIds[0] && legacy.AutoSucceed && legacy.Objectives.Count == 0;
                // Reviewed post-combat radio boundary. The retained original has
                // exactly one OnStart -> terminal nonblocking PlayRadio, no waits
                // or completion RPC. Source hashes/provenance pin that review;
                // this is not a general empty-stage or historical-kill rule.
                var preceding = mission.Quests.Take(mission.Quests.IndexOf(terminal)).LastOrDefault(q => !q.Hidden);
                bool radio = !string.IsNullOrEmpty(entry.TerminalRadioId) && string.IsNullOrEmpty(entry.TerminalDialogId) &&
                    entry.SourceJsonSha256?.Length == 64 && entry.SourceTailSha256?.Length == 64 &&
                    terminal.Objectives.Count == 0 && terminal.TriggerReason == 1 &&
                    string.IsNullOrEmpty(terminal.CompletionDialogId) && string.IsNullOrEmpty(terminal.LevelId) &&
                    string.IsNullOrEmpty(terminal.EnterMissionAreaId) && string.IsNullOrEmpty(terminal.RewardId) &&
                    terminal.NextHiddenQuestNum == 0 && mission.SceneId == entry.ArrivalScene &&
                    preceding?.QuestId == entry.PreviousQuestId && preceding?.Objectives.Count == 1 &&
                    preceding.Objectives[0].Condition?.Type == "KillSpecificEnemy" &&
                    mission.Quests.Skip(mission.Quests.IndexOf(terminal) + 1).Where(q => !q.Hidden)
                        .Select(q => q.QuestId).SequenceEqual(entry.LegacyPostTerminalQuestIds);
                if (!arrival && !dialogue && !radio) continue;
                mission.CompletionQuestId = entry.TerminalQuestId;
                valid.Add(entry);
            }
            return new() { Version = 1, CatalogSha256 = evidence.CatalogSha256, Entries = valid };
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        { log?.Invoke("WARN","Mission","Arrival evidence unavailable: " + ex.Message); return new(); }
    }

    public bool AllowsTerminalDialog(ConditionDefinition condition, string? scene, MissionConfigLoader catalog) =>
        Entries.Where(e => !string.IsNullOrEmpty(e.TerminalDialogId) &&
            catalog.Get(e.MissionId)!.Quests.Single(q => q.QuestId == e.TerminalQuestId)
                .Objectives.Any(o => ReferenceEquals(o.Condition, condition)))
            .All(e => string.Equals(e.ArrivalScene, scene, StringComparison.OrdinalIgnoreCase));
}

public sealed partial class MissionConfigLoader
{
    public MissionArrivalEvidence ArrivalEvidence { get; private set; } = new();
}
