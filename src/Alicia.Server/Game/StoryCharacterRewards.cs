using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record StoryCharacterGrant(ulong ObjectId, string TemplateId);

/// <summary>Applies earned story roster rewards without advancing quests or editing the player's teams.</summary>
public static class StoryCharacterRewards
{
    private const string Wulfgard = "chr_0006_wolfgd";
    private const string WulfgardMission = "mission_mai_e1m4";
    private const string WulfgardConversation = "mission_mai_e1m4_q#3-2";

    public static List<StoryCharacterGrant> Reconcile(SceneInterestManager interest, TableAssetsLoader tables)
    {
        var pending = tables.Missions.All.SelectMany(m => m.Quests
                .Where(q => q.CharacterRewardIds.Count > 0 && HasEarnedReward(interest.Missions, m, q)))
            .SelectMany(q => q.CharacterRewardIds).Distinct(StringComparer.Ordinal).ToList();
        // This restoration grant is earned by finishing the conversation after the meeting cutscene.
        if (tables.Missions.Get(WulfgardMission) is { } mission &&
            mission.Quests.Find(q => q.QuestId == WulfgardConversation) is { } conversation &&
            conversation.Objectives is [{ Condition: { Type: "CheckTalkFinish", DialogId: "dlg_e1m4q15" } }] &&
            HasEarnedReward(interest.Missions, mission, conversation) &&
            !pending.Contains(Wulfgard, StringComparer.Ordinal))
            pending.Add(Wulfgard);
        pending.RemoveAll(id => interest.OwnedChars.Contains(id, StringComparer.Ordinal));
        if (pending.Count == 0) return [];
        foreach (string id in pending)
            if (!tables.Characters.ContainsKey(id))
                throw new InvalidDataException($"Story reward references unknown character '{id}'.");

        // Initialize only new owners, preserving existing live profiles and selected operators.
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
