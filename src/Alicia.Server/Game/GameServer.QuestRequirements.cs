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
        foreach (string dialogId in interest.Missions.GetRequiredDialogIds(_tables.Missions, sceneName))
        {
            if (!_tables.DialogSceneActors.TryGetValue(dialogId, out var participants)) continue;
            foreach (var npc in sceneData.Npcs.Where(n => participants.NpcIds.Contains(n.EntityDataIdKey)))
                if (!interest.IsEntityDead(npc.LevelLogicId)) revealIds.Add(npc.LevelLogicId);
        }
        revealIds.AddRange(interest.Missions.GetRequiredTrackingEntityIds(_tables.Missions, sceneName, sceneData)
            .Where(id => !interest.IsEntityDead(id)));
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
        Stream stream, SceneInterestManager interest, string sceneName, CancellationToken ct)
    {
        await SyncFactoryStoryProvisionsAsync(stream, interest, ct);
        var availability = interest.Missions.ReconcileAutomaticSideMissions(_tables.Missions, BuildRoleBaseInfo(interest));
        availability.AbsorbChild(interest.Missions.EvaluateStoryStateConditions(_tables.Missions, BuildRoleBaseInfo(interest)));
        availability.AbsorbChild(interest.Missions.EvaluateSceneAreaConditions(
            BuildKnownSceneAreas(interest), _tables.Missions, BuildRoleBaseInfo(interest)));
        if (availability.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, availability, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
        var sceneData = _levelData.GetScene(sceneName);
        if (sceneData == null) return;

        await SyncReconstructedPopulationAsync(stream, interest, sceneData, ct);
        var revealIds = CollectMissionRequiredEntityIds(sceneName, sceneData, interest);
        var placement = interest.LevelScripts.ResolveTrackedNpcPlacement(sceneData, revealIds, interest.Missions.IsQuestProcessing);
        await ApplyScriptEffectsAsync(stream, interest, sceneName, [], placement, ct);
        if (revealIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, revealIds);
            interest.RecordNpcVisibilityDecision(sceneData, revealIds, true, "active-quest-requirements", enter: enter);
            if (enter != null)
            {
                await SendEntityEnterAsync(stream, interest, enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
                OnLog?.Invoke("INFO", "Mission", $"Revealed mission entity [{string.Join(',', revealIds)}] for active quest.");
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            }
        }

        await ProcessAreaQuestStartsAsync(stream, interest, ct);

        // An event can finish the previous stage and accept another objective on
        // the same actor. Evaluate its actual persisted value, not only later deltas.
        var interactive = interest.Missions.EvaluateCurrentInteractiveState(sceneName,
            interest.GetInteractiveProperties, _tables.Missions, BuildRoleBaseInfo(interest));
        if (string.Equals(sceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            interactive.AbsorbChild(interest.Missions.EvaluateDestroyedInteractives(sceneName, sceneData,
                interest.IsEntityDead, _tables.Missions, BuildRoleBaseInfo(interest)));
            interactive.AbsorbChild(interest.Missions.EvaluateBuildingConditions(interest.Inventory,
                _tables.Missions, _levelData, BuildRoleBaseInfo(interest), _tables));
        }
        if (interactive.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, interactive, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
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
            if (activated.Count > 0 || effects.ShowEntityIds.Count > 0 || effects.HideEntityIds.Count > 0 || effects.UpdatedScriptProperties.Count > 0)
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

        foreach (var (entityId, properties) in SyncCompletedStoryBarriers(sceneName, sceneData, interest))
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateInteractiveProperty
                { SceneName = sceneName, Id = entityId, Properties = properties, ClientOperate = false }, ct);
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

        await SyncOwnedBlueprintFormulasAsync(stream, interest, ct);
        await AcceptRequiredGuideGroupsAsync(stream, interest, ct);

        // Also recover a terminal stage saved by an older server, after scene/bag sync.
        var terminal = interest.Missions.ReconcileTerminalQuests(_tables.Missions, BuildRoleBaseInfo(interest));
        if (terminal.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, terminal, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    private static readonly (string Scene, int ScriptId, string PropertyKey, string RequiredCompletedQuest)[] NpcTalkPropertyRules =
    [
        ("map01_lv001", 20004, "canQinjcTalk", "mission_mai_e1m2_q#10"),
        ("map01_lv001", 20006, "cantTalk", "mission_mai_e1m2_q#45"),
        ("map01_lv001", 20007, "canworktalk", "mission_mai_e1m2_q#705")
    ];

    private async Task ProcessAreaQuestStartsAsync(Stream stream, SceneInterestManager interest, CancellationToken ct)
    {
        var update = interest.Missions.EvaluateAreaQuestStarts(interest.CurrentScene, interest.Position,
            _levelData.GetScene(interest.CurrentScene), _tables.Missions, BuildRoleBaseInfo(interest));
        update.AbsorbChild(interest.Missions.EvaluateCurrentMissionAreas(interest.CurrentScene, interest.Position,
            _levelData.GetScene(interest.CurrentScene), _tables.Missions, BuildRoleBaseInfo(interest)));
        // Runs after initial sync/quest start, also on movement for an already
        // stuck stage. No timer or client completion RPC is invented.
        update.AbsorbChild(interest.Missions.ReconcilePresentationStages(interest.CurrentScene,
            _tables.Missions, BuildRoleBaseInfo(interest)));
        if (!update.HasAnyChange) return;
        await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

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
