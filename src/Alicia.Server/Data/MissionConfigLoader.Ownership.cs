namespace Alicia.Server.Data;

public sealed partial class MissionConfigLoader
{
    private readonly Dictionary<string, (MissionDefinition Mission, QuestDefinition Quest)> _questOwners = new(StringComparer.Ordinal);
    public MissionEntryEvidence EntryEvidence { get; private set; } = new();
    public MissionDialogEvidence DialogEvidence { get; private set; } = new();
    public MissionAcceptanceEvidence AcceptanceEvidence { get; private set; } = new();

    public MissionDefinition? GetQuestOwner(string questId) =>
        _questOwners.TryGetValue(questId, out var owner) ? owner.Mission : null;

    public QuestDefinition? GetQuest(string questId) =>
        _questOwners.TryGetValue(questId, out var owner) ? owner.Quest : null;

    private void RebuildQuestOwnership(Action<string, string, string>? log)
    {
        _questOwners.Clear();
        var ambiguous = new HashSet<string>(StringComparer.Ordinal);
        foreach (var mission in _missions.Values)
        foreach (var quest in mission.Quests)
        {
            if (_questOwners.TryAdd(quest.QuestId, (mission, quest))) continue;
            ambiguous.Add(quest.QuestId);
        }
        foreach (string id in ambiguous)
        {
            _questOwners.Remove(id);
            log?.Invoke("WARN", "Mission", $"Ambiguous quest owner for '{id}'; no inferred owner selected.");
        }
    }
}
