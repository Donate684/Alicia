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

    private async Task HandleFinishDialogAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFinishDialog>(ms);
        OnLog?.Invoke("INFO", "Dialog", $"Finished dialog '{req.DialogId}' (trunks={req.TrunkIdList.Count})");

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(interest.CurrentScene, sceneData, "OnServerDialogExit");
        var activated = interest.LevelScripts.OnDialogFinished(interest.CurrentScene, sceneData);
        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);

        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, activeEffects, ct);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], newEffects, ct);

        var dlgUpdate = interest.Missions.EvaluateDialogConditions(req.DialogId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (string.Equals(req.DialogId, "dlg_e1m1q1", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#1"))
        {
            var introUpdate = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", _tables.Missions, BuildRoleBaseInfo(interest));
            dlgUpdate.AbsorbChild(introUpdate);
        }
        else if ((string.Equals(req.DialogId, "dlg_e1m2q7", StringComparison.OrdinalIgnoreCase) ||
                  string.Equals(req.DialogId, "dlg_e1m2q7_2", StringComparison.OrdinalIgnoreCase)) &&
                 interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#75"))
        {
            var q75Update = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m2_q#75", _tables.Missions, BuildRoleBaseInfo(interest));
            dlgUpdate.AbsorbChild(q75Update);
        }
        if (dlgUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, dlgUpdate, sendReplyAsNotify: true, ct);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        await SendPacketAsync(stream, CmdId.ScFinishDialog, head.UpSeqId, new ScFinishDialog
        {
            DialogId = req.DialogId,
            TrunkIdList = req.TrunkIdList
        }, ct);
    }

    private async Task HandleCompleteGuideGroupAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroup>(ms);
        interest.Missions.MarkGuideGroupCompleted(req.GuideGroupId);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            interest.CurrentScene, sceneData, "OnGuideGroupComplete", guideGroupId: req.GuideGroupId);
        var activated = interest.LevelScripts.OnGuideGroupCompleted(interest.CurrentScene, sceneData);
        var newEffects = interest.LevelScripts.ExecuteTriggerOnNewlyActivated(interest.CurrentScene, sceneData, activated);

        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, activeEffects, ct);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], newEffects, ct);

        var guideUpdate = interest.Missions.EvaluateGuideConditions(req.GuideGroupId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (guideUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, guideUpdate, sendReplyAsNotify: true, ct);
        }

        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroup, head.UpSeqId,
            new ScCompleteGuideGroup { GuideGroupId = req.GuideGroupId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleCompleteGuideGroupKeyStepAsync(
        NetworkStream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroupKeyStep>(ms);
        interest.Missions.MarkGuideKeyStepCompleted(req.GuideGroupId);

        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroupKeyStep, head.UpSeqId,
            new ScCompleteGuideGroupKeyStep { GuideGroupId = req.GuideGroupId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private static readonly HashSet<string> BlockedForceGuideGroups = new(StringComparer.Ordinal)
    {
        // Force-guide preconditions for AIC quickbar tutorial lock GuideCtrl.emptyMask indefinitely in Alpha 0.1.4;
        // q#110 advances instead when power_pole_2 is placed or equipped on quickbar.
        "guide_group_ppole_qkbar"
    };

    private async Task AcceptRequiredGuideGroupsAsync(
        NetworkStream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        foreach (string guideId in interest.Missions.GetRequiredGuideGroupIds(
                     _tables.Missions, _tables.Guides, interest.CurrentScene))
        {
            if (BlockedForceGuideGroups.Contains(guideId))
                continue;
            if (!interest.AcceptedGuideGroups.Add(guideId))
                continue;

            OnLog?.Invoke("INFO", "Mission", $"Pushing ScAcceptGuideGroup '{guideId}' for active quest.");
            await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                new ScAcceptGuideGroup { GuideGroupId = guideId }, ct);
        }
    }
}
