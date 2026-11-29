namespace Alicia.Server.Game;

/// <summary>
/// Source-verified, nonblocking quest-start chains and actionless setup entries.
/// This is deliberately not
/// inferred from an empty objective list or from ClientStartTriggerType flags.
/// Add entries only after recovering the entire original chain and checking its
/// native Execute contract; dialogs, waits, callbacks and unknown actions block.
/// </summary>
internal static class MissionPresentationStages
{
    // Original mission bundle 242ab61d9e.ab, clientActionMap OnStart ->55:
    // ref1008 PlayAudio(55 ->56, au_music_002_cs_tense_ending),
    // ref1019 PlayRadio(56 ->-1, radio_e1m5q11_3).
    // Native Execute23EDC10 and2411090 both return true immediately.
    public static bool IsVerified(string questId, string sceneName) =>
        questId == "mission_mai_e1m5_q#11-1" &&
        string.Equals(sceneName, "map01_lv002", StringComparison.OrdinalIgnoreCase);

    // Original a806459b52.ab: first visible quest680ddd, no entry in
    // clientActionMap (any port), no objectives/requirements/reward. The next
    // stage5b7f97 owns the real e1m6_1 area and dlg_e1m6q1 gate.
    public static bool IsVerifiedEmptyEntry(string questId, string sceneName) =>
        questId == "mission_mai_e1m6_q#680ddd" &&
        string.Equals(sceneName, "map01_lv002", StringComparison.OrdinalIgnoreCase);
}
