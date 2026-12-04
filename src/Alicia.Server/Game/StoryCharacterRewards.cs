using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record StoryCharacterGrant(ulong ObjectId, string TemplateId);

/// <summary>Applies earned story roster rewards without advancing quests or editing the player's teams.</summary>
public static class StoryCharacterRewards
{
    private const string Wulfgard = "chr_0006_wolfgd";
    private const string WulfgardMission = "mission_mai_e1m4";
    private const string WulfgardConversation = "mission_mai_e1m4_q#3-2";
    internal const string Kholec = "chr_0008_kholec";
    private const string QuarryMission = "mission_mai_e2m1";
    private const string QuarryConversation = "mission_mai_e2m1_q#1";

    public static List<StoryCharacterGrant> Reconcile(SceneInterestManager interest, TableAssetsLoader tables)
    {
        var pending = tables.Missions.All.SelectMany(m => m.Quests
                .Where(q => q.CharacterRewardIds.Count > 0 && HasEarnedReward(interest.Missions, m, q)))
            .SelectMany(q => q.CharacterRewardIds).Distinct(StringComparer.Ordinal).ToList();
        if (HasCompletedConversation(interest.Missions, tables.Missions, WulfgardMission, WulfgardConversation, "dlg_e1m4q15"))
            pending.Add(Wulfgard);
        if (HasCompletedQuarryConversation(interest.Missions, tables.Missions))
            pending.Add(Kholec);
        var recruits = pending.Distinct(StringComparer.Ordinal)
            .Where(id => !interest.OwnedChars.Contains(id, StringComparer.Ordinal)).ToList();
        if (recruits.Count == 0) return [];
        foreach (string id in recruits)
            if (!tables.Characters.ContainsKey(id))
                throw new InvalidDataException($"Story reward references unknown character '{id}'.");

        // Initialize only new owners, preserving existing live profiles and selected operators.
        var grants = new List<StoryCharacterGrant>();
        foreach (string id in recruits)
        {
            interest.OwnedChars.Add(id);
            ulong objectId = (ulong)interest.OwnedChars.Count;
            interest.EnsureOwnedCharProfile(tables, id, objectId, Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds());
            grants.Add(new(objectId, id));
        }
        return grants;
    }

    internal static bool HasCompletedQuarryConversation(MissionManager state, MissionConfigLoader catalog) =>
        HasCompletedConversation(state, catalog, QuarryMission, QuarryConversation, "dlg_e2m1q1");

    private static bool HasCompletedConversation(MissionManager state, MissionConfigLoader catalog,
        string missionId, string questId, string dialogId) =>
        catalog.Get(missionId) is { } mission &&
        mission.Quests.Find(q => q.QuestId == questId) is { } conversation &&
        conversation.Objectives is [{ Condition: { Type: "CheckTalkFinish" } condition }] &&
        condition.DialogId == dialogId && HasEarnedReward(state, mission, conversation);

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
