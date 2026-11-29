using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record StoryCharacterGrant(ulong ObjectId, string TemplateId);

/// <summary>Applies earned story roster rewards without advancing quests or editing the player's teams.</summary>
public static class StoryCharacterRewards
{
    public static List<StoryCharacterGrant> Reconcile(SceneInterestManager interest, TableAssetsLoader tables)
    {
        var pending = tables.Missions.All.SelectMany(m => m.Quests
                .Where(q => q.CharacterRewardIds.Count > 0 && HasEarnedReward(interest.Missions, m, q)))
            .SelectMany(q => q.CharacterRewardIds).Distinct(StringComparer.Ordinal)
            .Where(id => !interest.OwnedChars.Contains(id, StringComparer.Ordinal)).ToList();
        if (pending.Count == 0) return [];
        foreach (string id in pending)
            if (!tables.Characters.ContainsKey(id))
                throw new InvalidDataException($"Story reward references unknown character '{id}'.");

        // Initialize only new owners: preserve existing live HP/SP, gear and team selection.
        var grants = new List<StoryCharacterGrant>();
        foreach (string id in pending)
        {
            interest.OwnedChars.Add(id);
            ulong objectId = (ulong)interest.OwnedChars.Count;
            interest.EnsureOwnedCharProfile(tables, id, objectId, Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds());
            grants.Add(new(objectId, id));
        }
        return grants;
    }

    private static bool HasEarnedReward(MissionManager state, MissionDefinition mission, QuestDefinition quest)
    {
        if (!state.ActiveMissions.TryGetValue(mission.MissionId, out var progress)) return false;
        if (progress.MissionState == 3) return true;
        if (state.ActiveQuests.TryGetValue(quest.QuestId, out var current)) return current.QuestState == 3;
        if (progress.MissionState != 2 || quest.Hidden) return false;
        // Independent hidden entries can appear later in the exported list while an
        // earlier main stage is still running. They are not proof of story completion.
        return mission.Quests.Any(next => !next.Hidden && next.OrderIndex > quest.OrderIndex &&
            state.IsQuestProcessing(next.QuestId));
    }
}
