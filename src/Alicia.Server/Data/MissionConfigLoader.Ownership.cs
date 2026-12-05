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
        var ownersByQuest = _missions.Values.SelectMany(mission => mission.Quests.Select(quest => (Mission: mission, Quest: quest)))
            .GroupBy(entry => entry.Quest.QuestId, StringComparer.Ordinal);
        foreach (var group in ownersByQuest)
        {
            var owners = group.ToArray();
            if (owners.Length == 1)
            {
                _questOwners.Add(group.Key, owners[0]);
                continue;
            }

            var ids = owners.Select(entry => entry.Mission.MissionId).Order(StringComparer.Ordinal).ToArray();
            // The retained typed exports for these two pairs declare the same quest IDs.
            // Their definitions can differ, so the accepted mission must supply context.
            bool sharedFactoryQuest =
                (ids is ["mission_fac_e2m201", "mission_fac_e2m2_1"] && group.Key.StartsWith("mission_fac_e2m2_1#", StringComparison.Ordinal)) ||
                (ids is ["mission_fac_e2m202", "mission_fac_e2m2_2"] && group.Key.StartsWith("mission_fac_e2m2_2#", StringComparison.Ordinal));
            if (sharedFactoryQuest)
                log?.Invoke("INFO", "Mission", $"Shared factory quest '{group.Key}' belongs to {string.Join(" and ", ids)}. Ownership uses the accepted mission.");
            else
                log?.Invoke("WARN", "Mission", $"Ambiguous quest owner for '{group.Key}' ({string.Join(", ", ids)}); no inferred owner selected.");
        }
    }
}
