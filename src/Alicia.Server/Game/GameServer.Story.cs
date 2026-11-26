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

    private async Task ProcessInteractivePropertyChangedAsync(
        NetworkStream stream, SceneInterestManager interest, string sceneName, ulong entityId,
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
        NetworkStream stream,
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

        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && actList.Contains(10000))
        {
            var catchUp = interest.Missions.AdvancePrologueToQuestIfBehind(
                "mission_mai_e0m1_q#100", _tables.Missions, BuildRoleBaseInfo(interest));
            if (catchUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, catchUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

        if (effects == null) return;

        var sceneData = _levelData.GetScene(sceneName);
        bool worldVisibilityChanged = false;
        if (effects.HideEntityIds.Count > 0)
        {
            var leave = interest.HideEntities(effects.HideEntityIds);
            if (leave != null)
            {
                worldVisibilityChanged = true;
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, Interlocked.Increment(ref _serverNotifySeqId), leave, ct);
            }
        }

        if (effects.ShowEntityIds.Count > 0)
        {
            var enter = interest.RevealEntities(sceneData, effects.ShowEntityIds);
            if (enter != null)
            {
                worldVisibilityChanged = true;
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, Interlocked.Increment(ref _serverNotifySeqId), enter, ct);
                OnLog?.Invoke("INFO", "LevelScript", $"Revealed +{enter.Detail?.MonsterList.Count ?? 0} enemies, +{enter.Detail?.InteractiveList.Count ?? 0} interactives, +{enter.Detail?.NpcList.Count ?? 0} npcs in '{sceneName}'.");
            }
        }

        if (worldVisibilityChanged)
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        var roleInfo = BuildRoleBaseInfo(interest);
        foreach (var (eid, iProps) in effects.UpdatedInteractiveProperties)
        {
            interest.UpdateInteractiveProperties(eid, iProps);
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                new ScSceneUpdateInteractiveProperty { SceneName = sceneName, Id = eid, Properties = iProps, ClientOperate = false }, ct);

            var iUp = interest.Missions.EvaluateInteractiveConditions(sceneName, eid, interest.GetInteractiveProperties, _tables.Missions, roleInfo);
            if (iUp.HasAnyChange)
            {
                await DispatchMissionUpdateNotificationsAsync(stream, interest, iUp, sendReplyAsNotify: true, ct);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }
        }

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

        foreach (var (sid, evName) in effects.TriggeredServerEvents)
        {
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
        NetworkStream stream,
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
