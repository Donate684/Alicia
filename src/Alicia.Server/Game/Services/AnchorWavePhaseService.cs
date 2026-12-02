using System.Security.Cryptography;
using System.Text;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Reviewed phase admission for the original wave controllers before their final core objectives.</summary>
public static class AnchorWavePhaseService
{
    private const string Map = "map01_lv006";
    private sealed record Phase(string Mission, string Entry, string First, string Last,
        int Owner, ulong Core, string GraphHash, ulong? OpenGate = null);

    private static readonly Phase[] Phases =
    [
        new("mission_mai_e2m7", "ef95dc", "b21388", "6c5683", 30002, 30164,
            "303F847803FE336A84EA0E166262C22CFBC48D5ED14452D1833A19E731B1B06C"),
        new("mission_mai_e2m6", "7dfd17", "3ee2bd", "ce7a91", 30003, 30165,
            "71CCFEAC7D62F13DE349AB56FBA9A50313C3AB5A44354EB2F635B6BEE6961C38", 10012)
    ];

    public static async Task SyncAsync(SessionContext ctx, SceneData? scene, StoryProgressionService story)
    {
        if (scene?.SceneId != Map || ctx.Interest.CurrentScene != Map || ctx.Interest.PendingTeleportOnSceneLoad) return;
        foreach (var phase in Phases)
            await StartPhaseAsync(ctx, scene, story, phase);
    }

    private static async Task StartPhaseAsync(SessionContext ctx, SceneData scene, StoryProgressionService story, Phase phase)
    {
        var player = ctx.Interest;
        var catalog = ctx.Tables.Missions;
        if (player.LevelScripts.GetScriptState(Map, phase.Owner) != LevelScriptState.Enabled ||
            phase.OpenGate is { } gate && (!player.TryGetInteractiveBool(gate, "is_opened", out bool opened) || !opened) ||
            !catalog.EntryEvidence.IsVerified(Quest(phase.Entry), Map, catalog) ||
            !scene.ScriptsById.TryGetValue(phase.Owner,out var owner) || owner.StartShapeList.Count!=0 || owner.ActiveShapeList.Count!=0 ||
            string.IsNullOrEmpty(owner.EmbeddedActionMap) ||
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.EmbeddedActionMap)))!=phase.GraphHash ||
            !player.LevelScripts.CanActivateScript(Map,phase.Owner,scene,player.Missions.IsQuestProcessing) ||
            !scene.InteractivesById.TryGetValue(phase.Core,out var core) || core.BelongLevelScriptId!=phase.Owner ||
            core.EntityDataIdKey!="int_attacked_WaveCore" || !player.Visibility.IsEligibleForStreaming(core) ||
            !player.TryGetInteractiveBool(phase.Core,"is_on",out bool on) || !on) return;
        foreach(string flag in new[]{"Used","TimeLineFinished","DialogFinished"})
            if(player.LevelScripts.GetProperty(Map,phase.Owner,flag) is not { ValueType:1,ValueBoolList.Count:1 } p || p.ValueBoolList[0]) return;
        var mission=catalog.Get(phase.Mission)!;
        int first=mission.ProgressionQuests.FindIndex(q=>q.QuestId==Quest(phase.First));
        int last=mission.ProgressionQuests.FindIndex(q=>q.QuestId==Quest(phase.Last));
        if(first<0 || last<=first || !mission.ProgressionQuests.Skip(first).Take(last-first+1)
            .Any(q=>!q.Hidden && player.Missions.IsQuestProcessing(q.QuestId))) return;
        // Materialize the actor before native OnActive reads its actual is_on.
        // This is not a permanent Reveal/Show or a hidden-object override.
        var enter=player.Visibility.StreamScriptDependency(scene,phase.Core);
        if(enter!=null) await ctx.Transport.SendPacketAsync(ctx.Stream,Alicia.Core.Network.CmdId.ScObjectEnterView,ctx.NextSeqId(),enter,ctx.Ct);
        player.BindMissionCatalog(catalog);
        var (activated,effects)=player.LevelScripts.ActivateScriptsWithRuntime(Map,[phase.Owner],scene,
            (id,key)=>player.TryGetInteractiveBool(id,key,out bool value)?value:null);
        if(activated.Count>0) await story.ApplyScriptEffectsAsync(ctx,Map,activated,effects);

        string Quest(string suffix) => phase.Mission + "_q#" + suffix;
    }
}
