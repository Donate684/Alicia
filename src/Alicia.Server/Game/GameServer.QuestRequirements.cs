using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{

    private List<ulong> CollectMissionRequiredEntityIds(
        string sceneName, Data.SceneData sceneData, SceneInterestManager interest)
    {
        var revealIds = new List<ulong>();
        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(_tables.Missions, sceneName, _tables.Guides))
        {
            var inter = sceneData.FindInteractiveByMissionArea(areaId);
            if (inter != null) revealIds.Add(inter.LevelLogicId);
        }
        foreach (ulong enemyId in interest.Missions.GetRequiredEnemyIds(_tables.Missions, sceneName))
        {
            if (sceneData.EnemiesById.ContainsKey(enemyId) && !interest.IsEntityDead(enemyId))
                revealIds.Add(enemyId);
        }
        var reqItems = interest.Missions.GetRequiredItemIds(_tables.Missions, sceneName);
        foreach (ulong interId in sceneData.FindHiddenQuestRewardInteractives(reqItems, _tables.Rewards))
        {
            bool alreadyCollected = interest.TryGetInteractiveBool(interId, "is_collected", out bool collected) && collected;
            if (!alreadyCollected && !interest.IsEntityDead(interId))
                revealIds.Add(interId);
        }
        return revealIds;
    }

    private async Task SyncActiveQuestRequirementsAsync(
        NetworkStream stream, SceneInterestManager interest, string sceneName, CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(sceneName);
        if (sceneData == null) return;

        var revealIds = CollectMissionRequiredEntityIds(sceneName, sceneData, interest);
        if (revealIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, revealIds);
            if (enter != null)
            {
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "Mission", $"Revealed mission entity [{string.Join(',', revealIds)}] for active quest.");
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            }
        }

        var reqScripts = interest.Missions.GetRequiredActiveScriptIds(_tables.Missions, sceneName);
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && reqScripts.Contains(10001))
        {
            var p20006 = interest.LevelScripts.GetProperty(sceneName, 20006, "isOver");
            if (p20006 != null && LevelScriptManager.IsBoolTrue(p20006))
            {
                reqScripts.Remove(10001);
            }
            else
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [20006]);
                await NotifyActivatedScriptsAsync(stream, interest, sceneName, disabled, ct);
            }
        }
        if (reqScripts.Count > 0)
        {
            var (activated, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, reqScripts, sceneData);
            if (activated.Count > 0 || effects.ShowEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
            {
                OnLog?.Invoke("INFO", "Mission", $"Activated quest-linked LevelScripts [{string.Join(',', activated)}] in '{sceneName}'.");
                await ApplyScriptEffectsAsync(stream, interest, sceneName, activated, effects, ct);
            }
        }

        var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
            sceneName, interest.Position, sceneData, interest.Missions.IsQuestProcessing);
        if (proxActivated.Count > 0 || proxEffects.ShowEntityIds.Count > 0 || proxEffects.HideEntityIds.Count > 0)
        {
            await ApplyScriptEffectsAsync(stream, interest, sceneName, proxActivated, proxEffects, ct);
        }

        var talkProps = SyncMissionNpcTalkProperties(sceneName, sceneData, interest);
        if (talkProps.Count > 0)
        {
            foreach (var (sid, sProps) in talkProps)
            {
                OnLog?.Invoke("INFO", "LevelScript", $"Synced NPC talk property scene={sceneName}, script={sid}, keys=[{string.Join(',', sProps.Keys)}]");
                await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScSceneUpdateLevelScriptProperty { SceneName = sceneName, ScriptId = sid, Properties = sProps, ClientOperate = false }, ct);
            }
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        }

        await AcceptRequiredGuideGroupsAsync(stream, interest, ct);
    }

    private static readonly (string Scene, int ScriptId, string PropertyKey, string RequiredCompletedQuest)[] NpcTalkPropertyRules =
    [
        ("map01_lv001", 20004, "canQinjcTalk", "mission_mai_e1m2_q#10"),
        ("map01_lv001", 20006, "cantTalk", "mission_mai_e1m2_q#45"),
        ("map01_lv001", 20007, "canworktalk", "mission_mai_e1m2_q#705")
    ];

    private Dictionary<int, Dictionary<string, DynamicParameter>> SyncMissionNpcTalkProperties(
        string sceneName, Data.SceneData? sceneData, SceneInterestManager interest)
    {
        var changed = new Dictionary<int, Dictionary<string, DynamicParameter>>();
        if (sceneData == null) return changed;

        foreach (var (ruleScene, scriptId, propKey, reqQuest) in NpcTalkPropertyRules)
        {
            if (!string.Equals(sceneName, ruleScene, StringComparison.OrdinalIgnoreCase))
                continue;
            if (!interest.Missions.IsQuestCompletedOrPassed(reqQuest, _tables.Missions))
                continue;

            var updated = interest.LevelScripts.SetBoolProperty(sceneName, scriptId, propKey, true, sceneData);
            if (updated == null) continue;

            if (!changed.TryGetValue(scriptId, out var map))
            {
                map = new Dictionary<string, DynamicParameter>(StringComparer.Ordinal);
                changed[scriptId] = map;
            }
            map[propKey] = updated;
        }

        return changed;
    }
}
