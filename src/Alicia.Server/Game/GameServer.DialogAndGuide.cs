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
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsFinishDialog>(ms);
        OnLog?.Invoke("INFO", "Dialog", $"Finished dialog '{req.DialogId}' (trunks={req.TrunkIdList.Count})");

        // Close the client's pending dialog lifecycle before publishing quest changes,
        // new actors or another dialog. Those notifications can run client actions
        // immediately, while the previous RPC is otherwise still awaiting completion.
        await SendPacketAsync(stream, CmdId.ScFinishDialog, head.UpSeqId, new ScFinishDialog
        {
            DialogId = req.DialogId,
            TrunkIdList = req.TrunkIdList
        }, ct);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
            new("OnServerDialogExit", req.DialogId, -2), interest.Missions.IsQuestProcessing);
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, activated, effects, ct);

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
    }

    private async Task HandleCompleteGuideGroupAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroup>(ms);
        interest.Missions.MarkGuideGroupCompleted(req.GuideGroupId);

        // Finish the client's pending guide RPC before any script/quest notification
        // can accept the next guide. Otherwise the old completion arrives after
        // the next guide's activation and overlaps their client lifecycle.
        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroup, head.UpSeqId,
            new ScCompleteGuideGroup { GuideGroupId = req.GuideGroupId }, ct);

        var sceneData = _levelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            interest.CurrentScene, sceneData, "OnGuideGroupComplete", guideGroupId: req.GuideGroupId,
            getEntityBool: (eid, key) => interest.TryGetInteractiveBool(eid, key, out bool value) ? value : null,
            isGuideCompleted: interest.Missions.IsGuideGroupCompleted);

        // A level event is delivered to running scripts; its header is not a start condition.
        // Starting every subscriber here replays OnScriptActive/OnScriptStart, including
        // the battery repair tutorial and the later character-level tutorial.
        await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, [], activeEffects, ct);

        var guideUpdate = interest.Missions.EvaluateGuideConditions(req.GuideGroupId, _tables.Missions, BuildRoleBaseInfo(interest));
        if (guideUpdate.HasAnyChange)
        {
            await DispatchMissionUpdateNotificationsAsync(stream, interest, guideUpdate, sendReplyAsNotify: true, ct);
        }

        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task HandleCompleteGuideGroupKeyStepAsync(
        Stream stream, byte[] bodyBuf, CsHead head, SceneInterestManager interest, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsCompleteGuideGroupKeyStep>(ms);
        interest.Missions.MarkGuideKeyStepCompleted(req.GuideGroupId);

        await SendPacketAsync(stream, CmdId.ScCompleteGuideGroupKeyStep, head.UpSeqId,
            new ScCompleteGuideGroupKeyStep { GuideGroupId = req.GuideGroupId }, ct);
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    private async Task AcceptRequiredGuideGroupsAsync(
        Stream stream,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        await AcceptScriptEventGuidesAsync(stream, interest, ct);
        foreach (string guideId in interest.Missions.GetRequiredGuideGroupIds(
                     _tables.Missions, _tables.Guides, interest.CurrentScene))
        {
            if (!interest.AcceptedGuideGroups.Add(guideId))
                continue;

            OnLog?.Invoke("INFO", "Mission", $"Pushing ScAcceptGuideGroup '{guideId}' for active quest.");
            await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                new ScAcceptGuideGroup { GuideGroupId = guideId }, ct);
        }
    }
}
