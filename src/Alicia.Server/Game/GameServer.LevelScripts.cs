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
    private async Task HandleSetLevelScriptActiveAsync(
        Stream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        // A reconnect may deliver old script activations before the fresh full script snapshot.
        if (interest.AwaitingInitialSceneLoad) return;
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetLevelScriptActive>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"SetActive scene={req.SceneName}, script={req.ScriptId}, active={req.IsActive}");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        var ctx = CreateContext(stream, interest, ct);
        if (DungeonHandler.IsServerDangerController(interest, req.SceneName, req.ScriptId))
        {
            await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, [req.ScriptId]);
            return;
        }
        if (req.IsActive && !interest.LevelScripts.CanActivateScript(req.SceneName, req.ScriptId, sceneData, interest.Missions.IsQuestProcessing))
        {
            OnLog?.Invoke("INFO", "LevelScript", $"Blocked premature client activation of script {req.ScriptId} in '{req.SceneName}'.");
            await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, [req.ScriptId]);
            return;
        }

        if (req.IsActive)
        {
            if (interest.LevelScripts.SetClientActive(req.SceneName, req.ScriptId, true, sceneData))
            {
                var effects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, [req.ScriptId]);
                await _story.ApplyScriptEffectsAsync(ctx, req.SceneName, [req.ScriptId], effects);
            }
            else if (interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Disabled)
            {
                await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, [req.ScriptId]);
            }
            return;
        }

        var (changed, endEffects) = interest.LevelScripts.EndClientActiveScript(req.SceneName, req.ScriptId, sceneData);
        if (changed)
        {
            await _story.ApplyScriptEffectsAsync(ctx, req.SceneName, [req.ScriptId], endEffects);
        }
        else if (interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Disabled)
        {
            await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, [req.ScriptId]);
        }
    }

    private async Task HandleUpdateLevelScriptPropertyAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneUpdateLevelScriptProperty>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"UpdateProperty scene={req.SceneName}, script={req.ScriptId}, keys=[{string.Join(',', req.Properties.Keys)}]");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, head.UpSeqId, new ScSceneUpdateLevelScriptProperty
            {
                SceneName = req.SceneName,
                ScriptId = req.ScriptId,
                Properties = req.Properties,
                ClientOperate = false
            }, ct);
            return;
        }

        var sceneData = _levelData.GetScene(req.SceneName);
        bool correctedAcceptance = SideMissionScriptAcceptance.NormalizeClientProperties(interest, req.SceneName, req.ScriptId, req.Properties);
        bool correctedEncounter = DungeonHandler.NormalizeCrisisFinish(interest, req.SceneName, req.ScriptId, req.Properties) |
            DungeonHandler.NormalizeDangerProperties(interest, req.SceneName, req.ScriptId, req.Properties);
        interest.LevelScripts.UpdateProperties(req.SceneName, req.ScriptId, req.Properties, sceneData);

        var replyProps = new Dictionary<string, DynamicParameter>(req.Properties);
        if (replyProps.ContainsKey("enemyWave") &&
            interest.LevelScripts.GetProperty(req.SceneName, req.ScriptId, "enemyWave") is { } authWave)
        {
            replyProps["enemyWave"] = authWave;
        }

        await SendPacketAsync(stream, CmdId.ScSceneUpdateLevelScriptProperty, head.UpSeqId, new ScSceneUpdateLevelScriptProperty
        {
            SceneName = req.SceneName,
            ScriptId = req.ScriptId,
            Properties = replyProps,
            ClientOperate = !correctedAcceptance && !correctedEncounter
        }, ct);

        var ctx = CreateContext(stream, interest, ct);
        if (req.SceneName == ValleyTreatment.Scene && req.ScriptId == ValleyTreatment.ScriptId &&
            req.Properties.ContainsKey(ValleyTreatment.Finished) &&
            ValleyTreatment.Reconcile(interest, _tables, persistScript: true) is { } treatment)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, treatment);

        var activated = interest.LevelScripts.OnPropertyUpdated(req.SceneName, req.ScriptId, req.Properties, sceneData);
        var propEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, activated);
        await _story.ApplyScriptEffectsAsync(ctx, req.SceneName, activated, propEffects);

        // Fallback: if player already triggered fog zone past barrier 107 without interacting, clear barrier step
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            req.ScriptId == 19 &&
            req.Properties.TryGetValue("isFogChangeOver", out var fogDone) &&
            LevelScriptManager.IsBoolTrue(fogDone) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#6"))
        {
            replyProps["is_barrierwal_interacted"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
            interest.LevelScripts.UpdateProperties(req.SceneName, 19, replyProps, sceneData);
        }

        var update = interest.Missions.EvaluatePropertyConditions(
            req.SceneName, req.ScriptId, replyProps, _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (string.Equals(req.SceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            req.ScriptId == 14 &&
            replyProps.TryGetValue("is_spot_interacted", out var spotProp) &&
            LevelScriptManager.IsBoolTrue(spotProp))
        {
            var disabled = interest.LevelScripts.DeactivateScripts(req.SceneName, [19, 10000]);
            await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, disabled);
        }
        if (update.HasAnyChange)
        {
            await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        if (req.SceneName == RemainingSideMissions.Park && req.ScriptId == 100013 &&
            req.Properties.ContainsKey("countEnemy") && !interest.Missions.HasMission(RemainingSideMissions.Box))
            await _questSync.ProcessAreaQuestStartsAsync(ctx);
    }

    private async Task HandleLevelScriptEventTriggerAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLevelScriptEventTrigger>(ms);
        OnLog?.Invoke("INFO", "LevelScript", $"EventTrigger scene={req.SceneName}, script={req.ScriptId}, event='{req.EventName}'");

        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendPacketAsync(stream, CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger(), ct);
            return;
        }

        var ctx = CreateContext(stream, interest, ct);
        var sceneData = _levelData.GetScene(req.SceneName);
        if (SuspendedCrateGuide.Matches(sceneData, req.ScriptId, req.EventName))
        {
            await ctx.SendAsync(CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger());
            await SuspendedCrateGuide.RecordShownAsync(ctx, sceneData!);
            return;
        }
        if (req.EventName == ChipTreasureMission.Mission)
        {
            await ctx.SendAsync(CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger());
            if (req.ScriptId == ChipTreasureMission.Owner)
                await ChipTreasureMission.TryAcceptAsync(ctx, sceneData, this);
            return;
        }
        if (SideMissionScriptAcceptance.IsAcceptanceEvent(req.EventName))
        {
            await ctx.SendAsync(CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger());
            await SideMissionScriptAcceptance.AcceptAsync(ctx, sceneData, req, _questSync);
            return;
        }
        SideMissionScriptAcceptance.NormalizeClientProperties(interest, req.SceneName, req.ScriptId, req.Properties);
        DungeonHandler.NormalizeCrisisFinish(interest, req.SceneName, req.ScriptId, req.Properties);
        DungeonHandler.NormalizeDangerProperties(interest, req.SceneName, req.ScriptId, req.Properties);
        interest.LevelScripts.UpdateProperties(req.SceneName, req.ScriptId, req.Properties, sceneData);

        if (req.SceneName == StoryScenePhases.StealthScene && req.ScriptId == 5 && req.EventName == "MoveSneak")
            await _story.SyncRetiredStealthPhaseAsync(ctx);

        var activeEvEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            req.SceneName, sceneData, "OnCustomEvent", eventName: req.EventName);

        var toNotify = new HashSet<int>();
        foreach (int id in interest.LevelScripts.OnCustomEvent(req.SceneName, req.EventName, sceneData)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateEligibleProximateScripts(req.SceneName, interest.Position, sceneData, interest.Missions.IsQuestProcessing)) toNotify.Add(id);
        foreach (int id in interest.LevelScripts.ActivateServerTriggeredScripts(req.SceneName, sceneData)) toNotify.Add(id);

        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(req.SceneName, sceneData, toNotify);
        await _story.ApplyScriptEffectsAsync(ctx, req.SceneName, toNotify, activeEvEffects);
        await _story.ApplyScriptEffectsAsync(ctx, req.SceneName, [], newEffects);

        if (req.Properties.Count > 0)
        {
            var propUpdate = interest.Missions.EvaluatePropertyConditions(
                req.SceneName, req.ScriptId, req.Properties, _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
            if (propUpdate.HasAnyChange)
            {
                await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, propUpdate, sendReplyAsNotify: true);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "MonsterAppear", StringComparison.Ordinal) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#1"))
        {
            var introUpdate = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
            if (introUpdate.HasAnyChange)
            {
                await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, introUpdate, sendReplyAsNotify: true);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        await SendPacketAsync(stream, CmdId.ScSceneLevelScriptEventTrigger, head.UpSeqId, new ScSceneLevelScriptEventTrigger(), ct);

        if (req.SceneName == FieldCultivationMission.Map && req.EventName == "radio" &&
            !interest.PendingTeleportOnSceneLoad && sceneData?.ScriptsById.ContainsKey(req.ScriptId) == true &&
            interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Active)
        {
            var plants = FieldCultivationMission.PlantsRevealedBy(req.ScriptId)
                .Where(id => sceneData.InteractivesById.GetValueOrDefault(id) is { } plant &&
                    plant.BelongLevelScriptId == req.ScriptId && FieldCultivationMission.IsPlotPlant(req.SceneName, plant))
                .ToList();
            if (plants.Count == 2)
            {
                var enter = interest.RevealEntities(sceneData, plants);
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
                if (enter != null)
                    await SendEntityEnterAsync(stream, interest, enter, ctx.NextSeqId(), ct);

                // The original patrol action raises radio immediately before
                // setting its own show flag. Persist discovery at that boundary.
                string key = $"show_{req.ScriptId}";
                if (interest.LevelScripts.SetBoolProperty(req.SceneName, req.ScriptId, key, true, sceneData) is { } discovered)
                {
                    PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
                    var properties = new Dictionary<string, DynamicParameter> { [key] = discovered };
                    await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty
                    {
                        SceneName = req.SceneName, ScriptId = req.ScriptId, Properties = properties, ClientOperate = false
                    });
                    var objectives = interest.Missions.EvaluatePropertyConditions(req.SceneName, req.ScriptId,
                        properties, _tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
                    if (objectives.HasAnyChange)
                    {
                        await _questSync.DispatchMissionUpdateNotificationsAsync(ctx, objectives, sendReplyAsNotify: true);
                        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                    }
                }
            }
        }

        await _dialogAndGuide.AcceptScriptEventGuidesAsync(ctx, req.ScriptId, req.EventName);

        if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "dlg_teleport", StringComparison.OrdinalIgnoreCase))
        {
            var disabled = interest.LevelScripts.DeactivateScripts(req.SceneName, [10001]);
            if (disabled.Count > 0)
            {
                await StoryProgressionService.NotifyActivatedScriptsAsync(ctx, req.SceneName, disabled);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }

            await TeleportWithinCurrentSceneAsync(
                stream, interest, new Vector(574.0f, 106.1f, 203.0f), new Vector(0.0f, -90.0f, 0.0f), ct);
        }
        else if (string.Equals(req.SceneName, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(req.EventName, "dlg_teleport_lv001", StringComparison.OrdinalIgnoreCase))
        {
            await TransitionToSceneForStoryAsync(stream, interest, "map01_lv001", interest.Missions.TrackMissionId, ct);
        }
        else if (string.Equals(req.SceneName, "map01_lv005", StringComparison.OrdinalIgnoreCase) &&
            req.ScriptId == 40000 &&
            string.Equals(req.EventName, "Reset", StringComparison.Ordinal) &&
            sceneData != null &&
            !interest.IsEntityDead(40063) &&
            interest.IsEntityVisible(40063))
        {
            await ResetAndPublishEntityAsync(stream, interest, sceneData, 40063, Interlocked.Increment(ref _serverNotifySeqId), ct);
        }
    }

    private async Task HandleCommitLevelScriptCacheStepAsync(
        Stream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneCommitLevelScriptCacheStep>(ms);
        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        if (interest.LevelScripts.CommitCacheStep(req.SceneName, req.ScriptId, sceneData))
        {
            var notify = interest.LevelScripts.BuildStateNotify(req.SceneName, req.ScriptId);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
        }
    }

    private async Task HandleResetLevelScriptAsync(
        Stream stream, byte[] bodyBuf, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneResetLevelScript>(ms);
        if (!string.Equals(req.SceneName, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
            return;

        var sceneData = _levelData.GetScene(req.SceneName);
        var (changed, endEffects) = interest.LevelScripts.EndClientActiveScript(req.SceneName, req.ScriptId, sceneData);
        if (changed || interest.LevelScripts.GetScriptState(req.SceneName, req.ScriptId) == LevelScriptState.Disabled)
        {
            if (req.SceneName == DexascoScene && req.ScriptId == DexascoScript)
                await ClearDexascoWallsAsync(CreateContext(stream, interest, ct));
            var notify = interest.LevelScripts.BuildStateNotify(req.SceneName, req.ScriptId);
            if (notify != null)
                await SendPacketAsync(stream, CmdId.ScSceneLevelScriptStateNotify, Interlocked.Increment(ref _serverNotifySeqId), notify, ct);
        }
        if (endEffects.Trace.Count > 0 || endEffects.UpdatedScriptProperties.Count > 0 || endEffects.UpdatedInteractiveProperties.Count > 0 ||
            endEffects.ShowEntityIds.Count > 0 || endEffects.HideEntityIds.Count > 0 || endEffects.TriggeredServerEvents.Count > 0)
        {
            await _story.ApplyScriptEffectsAsync(CreateContext(stream, interest, ct), req.SceneName, [], endEffects);
        }
        if (changed && endEffects.UpdatedScriptProperties.Count == 0)
        {
            Data.PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
        }
    }
}
