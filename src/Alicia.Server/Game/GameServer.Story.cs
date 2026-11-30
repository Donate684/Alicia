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

    private readonly HashSet<string> _reportedGraphWarnings = new(StringComparer.Ordinal);

    private async Task ProcessInteractivePropertyChangedAsync(
        Stream stream, SceneInterestManager interest, string sceneName, ulong entityId,
        Dictionary<string, DynamicParameter> props, CancellationToken ct)
    {
        var sceneData = _levelData.GetScene(sceneName);
        foreach (var (key, val) in props)
        {
            var effects = interest.LevelScripts.ExecuteOnActiveScripts(
                sceneName, sceneData, "OnPropertyChanged", entityId: entityId, propertyKey: key, newPropertyValue: val,
                getEntityBool: (eid, pkey) => interest.TryGetInteractiveBool(eid, pkey, out bool b) ? b : null,
                isGuideCompleted: interest.Missions.IsGuideGroupCompleted);
            await ApplyScriptEffectsAsync(stream, interest, sceneName, [], effects, ct);
        }

        interest.UpdateInteractiveProperties(entityId, props);
        var update = interest.Missions.EvaluateInteractiveConditions(
            sceneName, entityId, interest.GetInteractiveProperties, _tables.Missions, BuildRoleBaseInfo(interest));
        if (update.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, update, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    private async Task ApplyScriptEffectsAsync(
        Stream stream,
        SceneInterestManager interest,
        string sceneName,
        IEnumerable<int> activatedScripts,
        ScriptExecutionOutput? effects,
        CancellationToken ct)
    {
        var actList = activatedScripts as ICollection<int> ?? activatedScripts.ToList();
        await NotifyActivatedScriptsAsync(stream, interest, sceneName, actList, ct);
        if (actList.Count > 0)
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        if (effects == null) return;
        interest.LevelScripts.RecordExecutionTrace(sceneName, effects);
        if (effects.UnlockedPrtsIds.Count > 0) await SyncPrtsAsync(stream, interest, ct, effects.UnlockedPrtsIds);

        foreach (var entry in effects.Trace.Where(t => t.Status is "blocked" or "error" or "unsupported-continued"))
        {
            string warning = $"scene={sceneName} script={entry.ScriptId} header={entry.Header} node={entry.NodeId} type={entry.NodeType} status={entry.Status}: {entry.Message}";
            lock (_reportedGraphWarnings)
            {
                if (_reportedGraphWarnings.Count >= 2048 || !_reportedGraphWarnings.Add(warning)) continue;
            }
            OnLog?.Invoke("WARN", "ScriptGraph", warning);
        }
        var sceneData = _levelData.GetScene(sceneName);
        var npcMoves = interest.ApplyNpcTransforms(sceneData, effects.NpcTransforms);
        if (npcMoves.Count > 0)
            await SendPacketAsync(stream, CmdId.ScMoveObjectMove, Interlocked.Increment(ref _serverNotifySeqId),
                new ScMoveObjectMove { MoveInfo = npcMoves, ServerNotify = true }, ct);
        if (effects.NpcTransforms.Count > 0)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        // A hidden entity outside AOI still changes persistent eligibility.
        bool worldVisibilityChanged = effects.HideEntityIds.Count > 0;
        foreach (ulong id in effects.ResetEntityIds)
        {
            if (sceneData == null || !interest.ResetSceneEntity(sceneData, id)) continue;
            if (effects.HideEntityIds.Contains(id)) continue;
            await ResetAndPublishEntityAsync(stream, interest, sceneData, id,
                Interlocked.Increment(ref _serverNotifySeqId), ct);
            worldVisibilityChanged = true;
        }
        string VisibilitySource(ulong id) => effects.VisibilityOrigins.TryGetValue(id, out var origin)
            ? $"script:{origin.ScriptId}/{origin.Header}/{origin.NodeId}" : "script-effects:origin-unavailable";
        if (effects.HideEntityIds.Count > 0)
        {
            var leave = interest.HideEntities(effects.HideEntityIds);
            foreach (ulong id in effects.HideEntityIds)
                interest.RecordNpcVisibilityDecision(sceneData, [id], false, VisibilitySource(id), leave: leave);
            if (leave != null)
            {
                worldVisibilityChanged = true;
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
            }
        }

        if (effects.ShowEntityIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, effects.ShowEntityIds);
            foreach (ulong id in effects.ShowEntityIds)
                interest.RecordNpcVisibilityDecision(sceneData, [id], true, VisibilitySource(id), enter: enter);
            if (enter != null)
            {
                worldVisibilityChanged = true;
                await SendEntityEnterAsync(stream, interest, enter, Interlocked.Increment(ref _serverNotifySeqId), ct);
                OnLog?.Invoke("INFO", "LevelScript", $"Revealed +{enter.Detail?.MonsterList.Count ?? 0} enemies, +{enter.Detail?.InteractiveList.Count ?? 0} interactives, +{enter.Detail?.NpcList.Count ?? 0} npcs in '{sceneName}'.");
            }
        }

        if (worldVisibilityChanged)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        var roleInfo = BuildRoleBaseInfo(interest);
        foreach (var (eid, iProps) in effects.UpdatedInteractiveProperties)
        {
            var delta = iProps.Where(p => !DynamicParameterValues.Same(
                interest.GetInteractiveProperties(eid)?.GetValueOrDefault(p.Key), p.Value)).ToDictionary(p => p.Key, p => p.Value);
            interest.UpdateInteractiveProperties(eid, delta);
            if (delta.Count == 0) continue;
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateInteractiveProperty { SceneName = sceneName, Id = eid, Properties = delta, ClientOperate = false }, ct);

            var iUp = interest.Missions.EvaluateInteractiveConditions(sceneName, eid, interest.GetInteractiveProperties, _tables.Missions, roleInfo);
            if (iUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, iUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        // Persist property effects independently of AOI changes. Preparing actors
        // earlier can leave no later reveal to incidentally save these changes.
        if (effects.UpdatedInteractiveProperties.Count > 0)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        foreach (var (sid, sProps) in effects.UpdatedScriptProperties)
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateLevelScriptProperty { SceneName = sceneName, ScriptId = sid, Properties = sProps, ClientOperate = false }, ct);

            // Once sphere 115 is touched (q#13 complete -> q#14), disable script 19 (barrier + exit blocker 189->190) and arena 10000
            if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
                sid == 14 &&
                sProps.TryGetValue("is_spot_interacted", out var spotDone) &&
                LevelScriptManager.IsBoolTrue(spotDone))
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [19, 10000]);
                await NotifyActivatedScriptsAsync(stream, interest, sceneName, disabled, ct);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }

            var pUp = interest.Missions.EvaluatePropertyConditions(sceneName, sid, sProps, _tables.Missions, roleInfo);
            if (pUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, pUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        if (effects.UpdatedScriptProperties.Count > 0)
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        foreach (var (sid, evName) in effects.TriggeredServerEvents)
        {
            if (sceneName == StoryScenePhases.StealthScene && sid == 5 && evName == "MoveSneak")
                await SyncRetiredStealthPhaseAsync(stream, interest, ct);
            if (string.Equals(sceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase) &&
                sid == 20005 &&
                string.Equals(evName, "default", StringComparison.Ordinal) &&
                !interest.Missions.IsGuideGroupCompleted("guide_group_repair_intro") &&
                interest.AcceptedGuideGroups.Add("guide_group_repair_intro"))
            {
                await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                    new ScAcceptGuideGroup { GuideGroupId = "guide_group_repair_intro" }, ct);
                OnLog?.Invoke("INFO", "Mission", "Pushing ScAcceptGuideGroup 'guide_group_repair_intro' from Script 20005.");
            }
        }
    }

    private async Task NotifyActivatedScriptsAsync(
        Stream stream,
        SceneInterestManager interest,
        string sceneName,
        IEnumerable<int> scriptIds,
        CancellationToken ct)
    {
        foreach (int id in scriptIds)
        {
            var notify = interest.LevelScripts.BuildStateNotify(sceneName, id);
            if (notify != null)
            {
                OnLog?.Invoke("INFO", "LevelScript", $"Notify state scene={sceneName}, script={id}, state={(LevelScriptState)notify.State}");
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
            }
        }
    }
}
