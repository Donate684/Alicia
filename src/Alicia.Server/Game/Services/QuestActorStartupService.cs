using System.Security.Cryptography;
using System.Text;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reviewed startup of a quest-owned actor whose source owner has no
/// spatial start producer. Never infer permission to start every actor owner.</summary>
public static class QuestActorStartupService
{
    // Source OnStart3→Exists(core)→Used=!core.is_on→UsedFalse branch14/15.
    // Only this unused, genuinely visible actor branch was reviewed. Used/missing
    // core branches contain cutscene/teleport effects and must not be synthesized.
    private sealed record Entry(string Scene, string Mission, string FirstQuest, string LastQuest, string Condition,
        ulong Actor, string Template, int Owner, string GraphSha256);
    private static readonly Entry[] Reviewed =
    [
        new("map01_lv006", "mission_mai_e2m5", "mission_mai_e2m5_q#10", "mission_mai_e2m5_q#14", "1c33252a", 30462,
            "int_attacked_WaveCore", 30001,
            "6362FDDF09ADE98C22E2DC4A71FCE153EC8BBCB097FB9C43B2243FBFB0557CD9")
    ];

    public static async Task SyncAsync(SessionContext ctx, SceneData? scene, StoryProgressionService story)
    {
        var player = ctx.Interest;
        if (scene == null || player.PendingTeleportOnSceneLoad || scene.SceneId != player.CurrentScene) return;
        foreach (var entry in Reviewed)
        {
            if (scene.SceneId != entry.Scene ||
                !IsQuestRangeProcessing(player, ctx.Tables.Missions, entry.Mission, entry.FirstQuest, entry.LastQuest) ||
                !scene.InteractivesById.TryGetValue(entry.Actor, out var actor) ||
                actor.EntityDataIdKey != entry.Template || actor.BelongLevelScriptId != entry.Owner ||
                !scene.ScriptsById.TryGetValue(entry.Owner, out var owner) ||
                owner.StartShapeList.Count != 0 || owner.ActiveShapeList.Count != 0 ||
                string.IsNullOrEmpty(owner.EmbeddedActionMap) ||
                player.LevelScripts.GetScriptState(scene.SceneId, entry.Owner) != LevelScriptState.Enabled ||
                !player.LevelScripts.CanActivateScript(scene.SceneId, entry.Owner, scene, player.Missions.IsQuestProcessing) ||
                player.IsEntityDead(entry.Actor) || !player.Visibility.IsEligibleForStreaming(actor) ||
                !player.TryGetInteractiveBool(entry.Actor, "is_on", out bool on) || !on) continue;
            var definition = player.Missions.ResolveQuestDefinition(entry.LastQuest, ctx.Tables.Missions);
            if (definition?.Objectives.Count != 1 || definition.Objectives[0].Condition is not { } condition ||
                condition.Type != "CheckInteractiveDestroyed" || condition.ConditionId != entry.Condition ||
                condition.SceneId != entry.Scene || condition.TargetId != (int)entry.Actor ||
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.EmbeddedActionMap))) != entry.GraphSha256)
                continue;
            // Existing persisted lifecycle remains authoritative: an owner already
            // used or already started is not reset/restarted to reveal a model.
            if (player.LevelScripts.GetProperty(entry.Scene, entry.Owner, "Used") is { } used &&
                LevelScriptManager.IsBoolTrue(used)) continue;
            var enter = player.Visibility.StreamScriptDependency(scene, entry.Actor);
            if (enter != null)
                await ctx.Transport.SendPacketAsync(ctx.Stream, Alicia.Core.Network.CmdId.ScObjectEnterView, ctx.NextSeqId(), enter, ctx.Ct);
            player.BindMissionCatalog(ctx.Tables.Missions);
            var (activated, effects) = player.LevelScripts.ActivateScriptsWithRuntime(scene.SceneId, [entry.Owner], scene,
                (id, key) => player.TryGetInteractiveBool(id, key, out bool value) ? value : null);
            if (activated.Count > 0)
                await story.ApplyScriptEffectsAsync(ctx, scene.SceneId, activated, effects);
        }
    }

    private static bool IsQuestRangeProcessing(SceneInterestManager player, MissionConfigLoader catalog,
        string missionId, string firstQuestId, string lastQuestId)
    {
        if (catalog.Get(missionId) is not { } mission) return false;
        int first = mission.ProgressionQuests.FindIndex(q => q.QuestId == firstQuestId);
        int last = mission.ProgressionQuests.FindIndex(q => q.QuestId == lastQuestId);
        return first >= 0 && last >= first &&
            mission.ProgressionQuests.Skip(first).Take(last - first + 1)
                .Any(q => !q.Hidden && player.Missions.IsQuestProcessing(q.QuestId));
    }
}
