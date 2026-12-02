using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class FungusSideMission
{
    internal const string Map = "map01_lv006";
    internal const string MissionId = "mission_sid_e2m2";
    private const string Quest = MissionId + "_q#";
    internal const string Setup = Quest + "0_0";
    internal const string Intro = Quest + "0";
    internal const string EarlyHandIn = Quest + "0_1";
    internal const string EarlyFade = Quest + "0_1_1";
    internal const string Collect = Quest + "1";
    internal const string FinalTalk = Quest + "2";
    internal const string Ending = Quest + "3";

    internal static readonly IReadOnlyList<string> SubmitQuests = [Quest + "0_2", Quest + "0_3", Quest + "0_4"];
    internal static bool IsSubmitQuest(string questId) => SubmitQuests.Contains(questId);
    internal static bool UsesAuthoredEvents(string questId) =>
        questId is Intro or EarlyHandIn or Collect or FinalTalk || IsSubmitQuest(questId);

    internal static bool AllItemsSubmitted(MissionManager missions) => SubmitQuests.All(id =>
        missions.ActiveQuests.TryGetValue(id, out var progress) && progress.QuestState == 3);

    internal static bool MatchDialog(ConditionDefinition condition, string dialogId, string? scene,
        IReadOnlyList<string>? trunks, MissionManager missions)
    {
        if (dialogId is not ("dlg_sid_e2m2q2" or "dlg_sid_e2m2q3")) return true;
        if (scene != Map || trunks is not { Count: > 0 }) return false;

        bool allSubmitted = AllItemsSubmitted(missions);
        // CheckTalkFinish's trunk field is present in the managed references in
        // mission_sid_e2m2.tail but absent from the exported condition catalog.
        return condition.ConditionId switch
        {
            "1e75550a" => trunks.Contains("dlg_sid_e2m2q1_27") ||
                // The first dialog also has a success branch for players who found and
                // submitted everything before the introduction. It ends at trunk 34.
                allSubmitted && trunks.Contains("dlg_sid_e2m2q1_34"),
            "3332b44d" => trunks.Contains("dlg_sid_e2m2q1_30"),
            "f26000ab" => trunks.Contains("dlg_sid_e2m2q1_32"),
            "b5f990dc" or "de3659f9" => allSubmitted && trunks.Contains("dlg_sid_e2m2q1_34"),
            _ => false
        };
    }

    internal static bool IsDatabase(string scene, LvInteractive? actor) =>
        scene == Map && actor is { LevelLogicId: >= 110000 and <= 110002, EntityDataIdKey: "int_trigger_narrative_uber" };

    internal static RewardDef? ResolveDatabaseReward(TableAssetsLoader tables, LvInteractive actor)
    {
        ulong number = actor.LevelLogicId - 109999;
        string key = FormattableString.Invariant($"reward_item_pack_databasefor006_{number}");
        string item = FormattableString.Invariant($"item_databasefor006_{number}");
        return actor.Properties.FirstOrDefault(p => p.Key == "key")?.Value?.ValueArray.FirstOrDefault()?.ValueString == key &&
            tables.Rewards.TryGetValue(key, out var reward) && reward.ItemBundles is [{ Count: 1 } bundle] && bundle.Id == item
            ? reward : null;
    }
}
