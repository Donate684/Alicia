using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class MissionManager
{
    public MissionDefinition? ResolveQuestOwner(string questId, MissionConfigLoader catalog)
    {
        if (catalog.GetQuestOwner(questId) is { } unique) return unique;
        // Some exported aliases share quest IDs. The player's accepted mission
        // disambiguates them; never select an alias by an ID prefix or list order.
        var known = _missions.Values.Select(m => (State: m.MissionState, Definition: catalog.Get(m.MissionId)))
            .Where(m => m.Definition?.Quests.Any(q => q.QuestId == questId) == true).ToList();
        var active = known.Where(m => m.State == 2).ToList();
        return active.Count == 1 ? active[0].Definition : active.Count > 1 ? null :
            known.Count == 1 ? known[0].Definition : null;
    }

    public QuestDefinition? ResolveQuestDefinition(string questId, MissionConfigLoader catalog) =>
        ResolveQuestOwner(questId, catalog)?.Quests.FirstOrDefault(q => q.QuestId == questId);
}
