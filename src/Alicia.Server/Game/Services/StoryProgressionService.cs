using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Orchestrates level-script execution side effects, interactive property propagation,
/// story barriers, stealth-phase retirement, character grants, and reviewed story travel.
/// </summary>
public sealed class StoryProgressionService(
    IServerTransport transport,
    ProgressionArchiveService progression,
    CharacterProgressionHandler charProgression,
    ISessionEventDispatcher events)
{
    private readonly IServerTransport _transport = transport;
    private readonly ProgressionArchiveService _progression = progression;
    private readonly CharacterProgressionHandler _charProgression = charProgression;
    private readonly ISessionEventDispatcher _events = events;
    private readonly HashSet<string> _reportedGraphWarnings = new(StringComparer.Ordinal);

    public async Task DrainDueScriptContinuationsAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad)
            return;

        long nowMs = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        if (!interest.LevelScripts.Continuations.HasDue(interest.CurrentScene, nowMs))
            return;

        var sceneData = _transport.LevelData.GetScene(interest.CurrentScene);
        var effects = interest.LevelScripts.DrainDueContinuations(
            interest.CurrentScene,
            sceneData,
            nowMs,
            getEntityBool: (eid, pkey) => interest.TryGetInteractiveBool(eid, pkey, out bool b) ? b : null,
            isGuideCompleted: interest.Missions.IsGuideGroupCompleted);
        if (effects.Trace.Count == 0 && effects.ScheduledContinuations.Count == 0 &&
            effects.ShowEntityIds.Count == 0 && effects.HideEntityIds.Count == 0 &&
            effects.ResetEntityIds.Count == 0 && effects.UpdatedInteractiveProperties.Count == 0 &&
            effects.UpdatedScriptProperties.Count == 0 && effects.TriggeredServerEvents.Count == 0 &&
            effects.RaisedLevelEvents.Count == 0 &&
            effects.UnlockedPrtsIds.Count == 0 && effects.NpcTransforms.Count == 0)
        {
            return;
        }

        await ApplyScriptEffectsAsync(ctx, interest.CurrentScene, [], effects);
    }

    public async Task ProcessInteractivePropertyChangedAsync(
        SessionContext ctx, string sceneName, ulong entityId, Dictionary<string, DynamicParameter> props)
    {
        var interest = ctx.Interest;
        var sceneData = _transport.LevelData.GetScene(sceneName);
        foreach (var (key, val) in props)
        {
            var effects = interest.LevelScripts.ExecuteOnActiveScripts(
                sceneName, sceneData, "OnPropertyChanged", entityId: entityId, propertyKey: key, newPropertyValue: val,
                getEntityBool: (eid, pkey) => interest.TryGetInteractiveBool(eid, pkey, out bool b) ? b : null,
                isGuideCompleted: interest.Missions.IsGuideGroupCompleted);
            await ApplyScriptEffectsAsync(ctx, sceneName, [], effects);
        }

        interest.UpdateInteractiveProperties(entityId, props);
        if (props.ContainsKey("is_on") || props.ContainsKey("is_opened"))
            await DoorStateSync.SyncAsync(ctx, sceneData, _events, entityId);
        var update = interest.Missions.EvaluateInteractiveConditions(
            sceneName, entityId, interest.GetInteractiveProperties, _transport.Tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (update.HasAnyChange)
        {
            await _events.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
    }

    public async Task ApplyScriptEffectsAsync(
        SessionContext ctx,
        string sceneName,
        IEnumerable<int> activatedScripts,
        ScriptExecutionOutput? effects,
        int levelEventDepth = 0)
    {
        var interest = ctx.Interest;
        var actList = activatedScripts as ICollection<int> ?? activatedScripts.ToList();
        if (actList.Count > 0)
        {
            // Native startup can immediately dereference nonspatial return groups.
            if (_transport.LevelData.GetScene(sceneName) is { } dependencyScene)
                foreach (ulong id in ScriptReturnPointResolver.GetNativeDependencies(dependencyScene, interest.LevelScripts))
                    if (interest.Visibility.StreamScriptDependency(dependencyScene, id) is { } enter)
                        await _events.SendEntityEnterAsync(ctx, enter, ctx.NextSeqId());
        }
        await NotifyActivatedScriptsAsync(ctx, sceneName, actList);
        if (actList.Count > 0)
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        if (effects == null) return;
        interest.LevelScripts.RecordExecutionTrace(sceneName, effects);
        if (effects.UnlockedPrtsIds.Count > 0)
            await _progression.SyncPrtsAsync(ctx, effects.UnlockedPrtsIds);

        foreach (var entry in effects.Trace.Where(t => t.Status is "blocked" or "error" or "unsupported-continued"))
        {
            string warning = $"scene={sceneName} script={entry.ScriptId} header={entry.Header} node={entry.NodeId} type={entry.NodeType} status={entry.Status}: {entry.Message}";
            lock (_reportedGraphWarnings)
            {
                if (_reportedGraphWarnings.Count >= 2048 || !_reportedGraphWarnings.Add(warning)) continue;
            }
            ctx.Log("WARN", "ScriptGraph", warning);
        }

        var sceneData = _transport.LevelData.GetScene(sceneName);
        var npcMoves = interest.ApplyNpcTransforms(sceneData, effects.NpcTransforms);
        if (npcMoves.Count > 0)
            await ctx.NotifyAsync(CmdId.ScMoveObjectMove, new ScMoveObjectMove { MoveInfo = npcMoves, ServerNotify = true });
        if (effects.NpcTransforms.Count > 0)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        // A hidden entity outside AOI still changes persistent eligibility.
        bool worldVisibilityChanged = effects.HideEntityIds.Count > 0;
        foreach (ulong id in effects.ResetEntityIds)
        {
            if (sceneData == null || !interest.ResetSceneEntity(sceneData, id)) continue;
            if (effects.HideEntityIds.Contains(id)) continue;
            await _events.ResetAndPublishEntityAsync(ctx, sceneData, id, ctx.NextSeqId());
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
                await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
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
                await _events.SendEntityEnterAsync(ctx, enter, ctx.NextSeqId());
                ctx.Log("INFO", "LevelScript", $"Revealed +{enter.Detail?.MonsterList.Count ?? 0} enemies, +{enter.Detail?.InteractiveList.Count ?? 0} interactives, +{enter.Detail?.NpcList.Count ?? 0} npcs in '{sceneName}'.");
            }
        }

        if (worldVisibilityChanged)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        foreach (var (eid, iProps) in effects.UpdatedInteractiveProperties)
        {
            var delta = iProps.Where(p => !DynamicParameterValues.Same(
                interest.GetInteractiveProperties(eid)?.GetValueOrDefault(p.Key), p.Value)).ToDictionary(p => p.Key, p => p.Value);
            interest.UpdateInteractiveProperties(eid, delta);
            if (delta.Count == 0) continue;
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty,
                new ScSceneUpdateInteractiveProperty { SceneName = sceneName, Id = eid, Properties = delta, ClientOperate = false });
            if (delta.ContainsKey("is_on"))
                await DoorStateSync.SyncAsync(ctx, sceneData, _events, eid);

            var iUp = interest.Missions.EvaluateInteractiveConditions(sceneName, eid, interest.GetInteractiveProperties, _transport.Tables.Missions, roleInfo);
            if (iUp.HasAnyChange)
            {
                await _events.DispatchMissionUpdateNotificationsAsync(ctx, iUp, sendReplyAsNotify: true);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        // Persist property effects independently of AOI changes. Preparing actors
        // earlier can leave no later reveal to incidentally save these changes.
        if (effects.UpdatedInteractiveProperties.Count > 0)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        foreach (var (sid, sProps) in effects.UpdatedScriptProperties)
        {
            await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty,
                new ScSceneUpdateLevelScriptProperty { SceneName = sceneName, ScriptId = sid, Properties = sProps, ClientOperate = false });

            // Once sphere 115 is touched (q#13 complete -> q#14), disable script 19 (barrier + exit blocker 189->190) and arena 10000
            if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
                sid == 14 &&
                sProps.TryGetValue("is_spot_interacted", out var spotDone) &&
                LevelScriptManager.IsBoolTrue(spotDone))
            {
                var disabled = interest.LevelScripts.DeactivateScripts(sceneName, [19, 10000]);
                await NotifyActivatedScriptsAsync(ctx, sceneName, disabled);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }

            var pUp = interest.Missions.EvaluatePropertyConditions(sceneName, sid, sProps, _transport.Tables.Missions, roleInfo);
            if (pUp.HasAnyChange)
            {
                await _events.DispatchMissionUpdateNotificationsAsync(ctx, pUp, sendReplyAsNotify: true);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        if (effects.UpdatedScriptProperties.Count > 0)
            PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());

        await BarrierVisibilityProjection.SyncAsync(ctx, sceneData);

        foreach (var (sid, evName) in effects.TriggeredServerEvents)
        {
            if (sceneName == StoryScenePhases.StealthScene && sid == 5 && evName == "MoveSneak")
                await SyncRetiredStealthPhaseAsync(ctx);
            if (string.Equals(sceneName, "map01_lv001", StringComparison.OrdinalIgnoreCase) &&
                sid == 20005 &&
                string.Equals(evName, "default", StringComparison.Ordinal) &&
                !interest.Missions.IsGuideGroupCompleted("guide_group_repair_intro") &&
                interest.AcceptedGuideGroups.Add("guide_group_repair_intro"))
            {
                await ctx.NotifyAsync(CmdId.ScAcceptGuideGroup, new ScAcceptGuideGroup { GuideGroupId = "guide_group_repair_intro" });
                ctx.Log("INFO", "Mission", "Pushing ScAcceptGuideGroup 'guide_group_repair_intro' from Script 20005.");
            }
        }

        if (effects.RaisedLevelEvents.Count > 0 && levelEventDepth < 4)
        {
            foreach (string evKey in effects.RaisedLevelEvents)
            {
                var evEffects = interest.LevelScripts.ExecuteOnActiveScripts(
                    sceneName, sceneData, "OnCustomEvent", eventName: evKey,
                    getEntityBool: (eid, pkey) => interest.TryGetInteractiveBool(eid, pkey, out bool b) ? b : null,
                    isGuideCompleted: interest.Missions.IsGuideGroupCompleted);
                await ApplyScriptEffectsAsync(ctx, sceneName, [], evEffects, levelEventDepth + 1);
            }
        }
    }

    public static async Task NotifyActivatedScriptsAsync(SessionContext ctx, string sceneName, IEnumerable<int> scriptIds)
    {
        foreach (int id in scriptIds)
        {
            var notify = ctx.Interest.LevelScripts.BuildStateNotify(sceneName, id);
            if (notify != null)
            {
                ctx.Log("INFO", "LevelScript", $"Notify state scene={sceneName}, script={id}, state={(LevelScriptState)notify.State}");
                await ctx.NotifyAsync(CmdId.ScSceneLevelScriptStateNotify, notify);
                if (sceneName == GameServer.DexascoScene && id == GameServer.DexascoScript && notify.State != (int)LevelScriptState.Active)
                    await GameServer.ClearDexascoWallsAsync(ctx);
            }
        }
    }

    public async Task SyncRetiredStealthPhaseAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        if (!StoryScenePhases.IsRetiredStealth(interest.CurrentScene, StoryScenePhases.StealthController,
            interest.Missions.GetScriptMissionState(StoryScenePhases.StealthMission))) return;
        var scene = _transport.LevelData.GetScene(interest.CurrentScene);
        interest.LevelScripts.ForceSetState(interest.CurrentScene, StoryScenePhases.StealthController, LevelScriptState.Disabled, scene);
        await NotifyActivatedScriptsAsync(ctx, interest.CurrentScene, [StoryScenePhases.StealthController]);
        await SyncStoryVisibilityAsync(ctx);
        PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
    }

    internal async Task SyncStoryVisibilityAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var scene = _transport.LevelData.GetScene(interest.CurrentScene);
        var update = interest.UpdatePosition(scene, interest.Position, interest.Rotation);
        if (update.LeaveView != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, update.LeaveView);
        if (update.EnterView != null)
            await _events.SendEntityEnterAsync(ctx, update.EnterView, ctx.NextSeqId());
    }

    // Original map01_lv001 script 5: OnQuestStateChanged(e1m4 q#13, Succeeded)
    // -> SetTargetPropertyBool(70793, is_enabled, false). Reconcile on load as well:
    // a saved later quest does not replay the historical quest-change event.
    public Dictionary<ulong, Dictionary<string, DynamicParameter>> SyncCompletedStoryBarriers(
        string sceneName, SceneData? sceneData, SceneInterestManager interest)
    {
        var changes = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
        if (sceneName != "map01_lv001" || sceneData == null ||
            !sceneData.InteractivesById.TryGetValue(70793, out var barrier) ||
            barrier.EntityDataIdKey != "int_barrierwall_adv" ||
            !interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m4_q#13", _transport.Tables.Missions))
            return changes;

        var current = interest.GetInteractiveProperties(70793);
        if (current != null && current.TryGetValue("is_enabled", out var enabled) &&
            enabled.ValueBoolList.Count > 0 && !enabled.ValueBoolList[0])
            return changes;

        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        interest.UpdateInteractiveProperties(70793, delta);
        changes[70793] = delta;
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        return changes;
    }

    public async Task ClearBarriersForCompletedQuestsAsync(SessionContext ctx, MissionUpdateResult update, SceneData? sceneData)
    {
        if (sceneData == null) return;
        var interest = ctx.Interest;
        interest.BindMissionCatalog(_transport.Tables.Missions);

        var toHide = new HashSet<ulong>(interest.GetCompletedQuestLockBarriers(sceneData, _transport.Tables.Missions));

        // Clear East Passage battle barrier 90 as soon as e1m1_q#2 finishes
        if (string.Equals(interest.CurrentScene, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            update.StateUpdates.Any(s => s.QuestId == "mission_mai_e1m1_q#2" && s.QuestState == 3))
        {
            await DisableAndQueueHideInteractiveAsync(ctx, 90, toHide);
        }

        // Clear East Passage Base courtyard battle barriers [84..89] as soon as e1m1_q#8 finishes
        if (string.Equals(interest.CurrentScene, "map01_dg001", StringComparison.OrdinalIgnoreCase) &&
            update.StateUpdates.Any(s => s.QuestId == "mission_mai_e1m1_q#8" && s.QuestState == 3))
        {
            foreach (ulong bid in new ulong[] { 84, 85, 86, 87, 88, 89 })
                await DisableAndQueueHideInteractiveAsync(ctx, bid, toHide);

            var disabledScripts = interest.LevelScripts.DeactivateScripts(interest.CurrentScene, [10000, 10001]);
            if (disabledScripts.Count > 0)
            {
                await NotifyActivatedScriptsAsync(ctx, interest.CurrentScene, disabledScripts);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }
        }

        if (string.Equals(interest.CurrentScene, "map01_lv006", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.GetScriptMissionState("mission_mai_e2m5") >= 3 &&
            interest.LevelScripts.GetScriptState(interest.CurrentScene, 20000) != LevelScriptState.Disabled)
        {
            foreach (ulong bid in new ulong[] { 21274, 21408, 21492, 21493, 21579, 21580, 21581, 21582 })
                await DisableAndQueueHideInteractiveAsync(ctx, bid, toHide);

            var disabled20000 = interest.LevelScripts.DeactivateScripts(interest.CurrentScene, [20000]);
            if (disabled20000.Count > 0)
            {
                await NotifyActivatedScriptsAsync(ctx, interest.CurrentScene, disabled20000);
                PlayerSaveManager.SaveLevelScripts(interest.Uid, interest.LevelScripts.ExportSave());
            }
        }

        if (toHide.Count == 0) return;

        var leave = interest.HideEntities(toHide);
        if (leave != null)
        {
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leave);
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            ctx.Log("INFO", "Mission", $"Cleared quest/battle barrier(s) [{string.Join(',', toHide)}] in '{interest.CurrentScene}'.");
        }
    }

    private static async Task DisableAndQueueHideInteractiveAsync(SessionContext ctx, ulong interactiveId, HashSet<ulong> toHide)
    {
        var disabledProp = new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        ctx.Interest.UpdateInteractiveProperties(interactiveId, disabledProp);
        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = ctx.Interest.CurrentScene,
            Id = interactiveId,
            Properties = disabledProp,
            ClientOperate = false
        });
        toHide.Add(interactiveId);
    }

    public async Task SyncStoryCharacterRewardsAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var before = interest.CaptureDiagnosticCheckpoint();
        long? prevFactoryFrame = interest.FactoryFrame;
        var previousWeapons = interest.Inventory.Weapons.Keys.ToHashSet();
        var grants = StoryCharacterRewards.Reconcile(interest, _transport.Tables);
        if (grants.Count == 0) return;
        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            Inventory = interest.ExportInventorySave(),
            World = interest.ExportWorldSave()
        }))
        {
            interest.RestoreDiagnosticCheckpoint(interest.Uid, before, _transport.Tables);
            interest.FactoryFrame = prevFactoryFrame;
            ctx.Log("ERROR", "Story", $"Could not persist story character rewards for UID '{interest.Uid}'; rolled back.");
            return;
        }
        // A CharInfo's weapon instance must already exist on the receiving client.
        var weapons = interest.Inventory.BuildAddedWeaponSync(previousWeapons);
        if (weapons.Depot.Count > 0)
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify, weapons);
        foreach (var grant in grants)
        {
            await ctx.NotifyAsync(CmdId.ScCharBagAddChar, new ScCharBagAddChar
            {
                Character = _charProgression.CreateCharInfo(grant.ObjectId, grant.TemplateId, interest,
                    Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds())
            });
            await ctx.NotifyAsync(CmdId.ScSyncAttr,
                new ScSyncAttr { ObjId = grant.ObjectId, AttrList = _charProgression.BuildAttributesForChar(interest, grant.ObjectId) });
            var state = interest.CharStates[grant.ObjectId];
            await ctx.NotifyAsync(CmdId.ScCharSyncStatus, new ScCharSyncStatus
            {
                ObjId = grant.ObjectId,
                IsDead = state.IsDead,
                BattleInfo = new() { Hp = state.Hp, UltimateSp = state.Sp }
            });
        }
        ctx.Log("INFO", "Story", $"Granted story character(s) [{string.Join(',', grants.Select(g => g.TemplateId))}] to UID '{interest.Uid}'.");
    }

    public async Task<bool> TryResumeStoryTravelAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        if (interest.PendingTeleportOnSceneLoad) return false;
        var candidates = tables.Missions.TravelStages.Where(rule =>
            string.Equals(rule.SourceScene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.GetScriptMissionState(rule.MissionId) == 2 &&
            interest.Missions.IsQuestProcessing(rule.WaitingQuestId) &&
            interest.Missions.IsQuestCompletedOrPassed(rule.PrerequisiteQuestId, tables.Missions)).ToList();
        if (candidates.Count != 1) return false;
        var travel = candidates[0];
        if (tables.GetSceneId(travel.DestinationScene) == 0 || _transport.LevelData.GetScene(travel.DestinationScene) == null ||
            !tables.SceneDefinitions.TryGetValue(travel.DestinationScene, out var scene) ||
            scene.PlayerInitPos is not { } position || scene.PlayerInitRot is not { } rotation ||
            !float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !float.IsFinite(rotation.X) || !float.IsFinite(rotation.Y) || !float.IsFinite(rotation.Z)) return false;
        // Use authored scene arrival, not cutscene-private actor poses, GM coords,
        // or a startup squad override. This transition preserves the current team.
        var spawn = new SceneSpawn(new Vector(position.X, position.Y, position.Z),
            new Vector(rotation.X, rotation.Y, rotation.Z), null);
        await _events.TransitionToSceneForStoryWithSpawnAsync(ctx, travel.DestinationScene, travel.MissionId, spawn);
        return true;
    }
}
