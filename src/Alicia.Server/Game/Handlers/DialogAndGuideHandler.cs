using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles client dialog completion, guide group completion/key steps,
/// and script-triggered or quest-required guide acceptance.
/// </summary>
public sealed class DialogAndGuideHandler(IServerTransport transport, ISessionEventDispatcher events)
{
    private readonly IServerTransport _transport = transport;
    private readonly ISessionEventDispatcher _events = events;

    public async Task HandleFinishDialogAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        var req = Serializer.Deserialize<CsFinishDialog>(new MemoryStream(bodyBuf));
        ctx.Log("INFO", "Dialog", $"Finished dialog '{req.DialogId}' (trunks={req.TrunkIdList.Count})");

        // Close the client's pending dialog lifecycle before publishing quest changes,
        // new actors or another dialog. Those notifications can run client actions
        // immediately, while the previous RPC is otherwise still awaiting completion.
        await ctx.SendAsync(CmdId.ScFinishDialog, head.UpSeqId, new ScFinishDialog
        {
            DialogId = req.DialogId,
            TrunkIdList = req.TrunkIdList
        });

        var sceneData = _transport.LevelData.GetScene(interest.CurrentScene);
        var (activated, effects) = interest.LevelScripts.DispatchStateEvent(interest.CurrentScene, sceneData,
            new("OnServerDialogExit", req.DialogId, -2, DialogTrunkIds: req.TrunkIdList), interest.Missions.IsQuestProcessing);
        await _events.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, activated, effects);

        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        var dlgUpdate = interest.Missions.EvaluateDialogConditions(req.DialogId, tables.Missions, roleInfo, req.TrunkIdList,
            allowBlocClaim: BlocBoardService.CanClaim(ctx, req));
        if (interest.IsAuthenticated && !interest.PendingTeleportOnSceneLoad)
        {
            dlgUpdate.AbsorbChild(interest.Missions.AcceptSideMissionFromDialog(req.DialogId, req.TrunkIdList, tables.Missions, roleInfo));
            if (RemainingSideMissionWorld.IsTrustRecoveryDialog(ctx, sceneData, req.DialogId, req.TrunkIdList))
                dlgUpdate.AbsorbChild(interest.Missions.AcceptRemainingSideMission(RemainingSideMissions.Trust, tables.Missions, roleInfo));
        }
        if (string.Equals(req.DialogId, "dlg_e1m1q1", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e1m1_q#1"))
        {
            var introUpdate = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m1_q#1", tables.Missions, roleInfo);
            dlgUpdate.AbsorbChild(introUpdate);
        }
        else if ((string.Equals(req.DialogId, "dlg_e1m2q7", StringComparison.OrdinalIgnoreCase) ||
                  string.Equals(req.DialogId, "dlg_e1m2q7_2", StringComparison.OrdinalIgnoreCase)) &&
                 interest.Missions.IsQuestProcessing("mission_mai_e1m2_q#75"))
        {
            var q75Update = interest.Missions.CompleteZeroObjectiveQuest("mission_mai_e1m2_q#75", tables.Missions, roleInfo);
            dlgUpdate.AbsorbChild(q75Update);
        }
        if (dlgUpdate.HasAnyChange)
        {
            await _events.DispatchMissionUpdateNotificationsAsync(ctx, dlgUpdate, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }
        if (req.DialogId == BlocBoardService.TerminalDialog)
            await BlocBoardService.SyncAsync(ctx);
    }

    public async Task HandleCompleteGuideGroupAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCompleteGuideGroup>(new MemoryStream(bodyBuf));
        interest.Missions.MarkGuideGroupCompleted(req.GuideGroupId);

        // Finish the client's pending guide RPC before any script/quest notification
        // can accept the next guide. Otherwise the old completion arrives after
        // the next guide's activation and overlaps their client lifecycle.
        await ctx.SendAsync(CmdId.ScCompleteGuideGroup, head.UpSeqId,
            new ScCompleteGuideGroup { GuideGroupId = req.GuideGroupId });

        var sceneData = _transport.LevelData.GetScene(interest.CurrentScene);
        var activeEffects = interest.LevelScripts.ExecuteOnActiveScripts(
            interest.CurrentScene, sceneData, "OnGuideGroupComplete", guideGroupId: req.GuideGroupId,
            getEntityBool: (eid, key) => interest.TryGetInteractiveBool(eid, key, out bool value) ? value : null,
            isGuideCompleted: interest.Missions.IsGuideGroupCompleted);

        // A level event is delivered to running scripts; its header is not a start condition.
        // Starting every subscriber here replays OnScriptActive/OnScriptStart, including
        // the battery repair tutorial and the later character-level tutorial.
        await _events.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, [], activeEffects);

        var guideUpdate = interest.Missions.EvaluateGuideConditions(
            req.GuideGroupId, _transport.Tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (guideUpdate.HasAnyChange)
            await _events.DispatchMissionUpdateNotificationsAsync(ctx, guideUpdate, sendReplyAsNotify: true);

        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    public static async Task HandleCompleteGuideGroupKeyStepAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsCompleteGuideGroupKeyStep>(new MemoryStream(bodyBuf));
        interest.Missions.MarkGuideKeyStepCompleted(req.GuideGroupId);

        await ctx.SendAsync(CmdId.ScCompleteGuideGroupKeyStep, head.UpSeqId,
            new ScCompleteGuideGroupKeyStep { GuideGroupId = req.GuideGroupId });
        PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
    }

    public async Task AcceptRequiredGuideGroupsAsync(SessionContext ctx)
    {
        var interest = ctx.Interest;
        await AcceptScriptEventGuidesAsync(ctx);
        foreach (string guideId in interest.Missions.GetRequiredGuideGroupIds(
                     _transport.Tables.Missions, _transport.Tables.Guides, interest.CurrentScene))
        {
            if (!interest.AcceptedGuideGroups.Add(guideId))
                continue;

            ctx.Log("INFO", "Mission", $"Pushing ScAcceptGuideGroup '{guideId}' for active quest.");
            await ctx.NotifyAsync(CmdId.ScAcceptGuideGroup, new ScAcceptGuideGroup { GuideGroupId = guideId });
        }
    }

    public async Task AcceptScriptEventGuidesAsync(SessionContext ctx, int? eventScriptId = null, string? eventName = null)
    {
        var interest = ctx.Interest;
        var scene = _transport.LevelData.GetScene(interest.CurrentScene);
        if (scene == null) return;

        foreach (var binding in _transport.Tables.Guides.ScriptEventTriggers)
        {
            if (binding.SceneId != interest.CurrentScene || string.IsNullOrEmpty(binding.GuideGroupId) ||
                interest.Missions.IsGuideGroupCompleted(binding.GuideGroupId) ||
                (binding.ProcessingQuestIds.Count > 0 && !binding.ProcessingQuestIds.Any(interest.Missions.IsQuestProcessing)) ||
                interest.LevelScripts.GetScriptState(interest.CurrentScene, binding.ScriptId) != LevelScriptState.Active) continue;
            var owner = scene.LevelScripts.SingleOrDefault(s => s.ScriptId == binding.ScriptId);
            if (owner?.EmbeddedActionMap == null || !string.Equals(binding.SourceGraphSha256,
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.EmbeddedActionMap))), StringComparison.OrdinalIgnoreCase)) continue;
            if (eventScriptId.HasValue)
            {
                if (eventScriptId != binding.ScriptId || eventName != binding.EventName) continue;
            }
            else if (!CanRecoverScriptGuide(interest, binding, owner)) continue;

            // Require the original event, a saved marker, or a reviewed source branch on scene entry.
            // The client owns the popup and GuideGroupComplete camera/input release.
            if (!interest.AcceptedGuideGroups.Add(binding.GuideGroupId)) continue;
            await ctx.NotifyAsync(CmdId.ScAcceptGuideGroup, new ScAcceptGuideGroup { GuideGroupId = binding.GuideGroupId });
            ctx.Log("INFO", "Guide", $"Accepted {binding.GuideGroupId} from {binding.SceneId}/{binding.ScriptId}, recovery={!eventScriptId.HasValue}.");
        }
    }

    private static bool CanRecoverScriptGuide(SceneInterestManager player, GuideScriptEventTrigger binding, LvLevelScript owner)
    {
        if (binding.RecoveryArea is not { } area)
            return !string.IsNullOrEmpty(binding.RecoveryProperty) &&
                player.LevelScripts.GetProperty(binding.SceneId, binding.ScriptId, binding.RecoveryProperty)
                    ?.ValueBoolList.FirstOrDefault() == true;

        return owner.StartShapeList.Any(shape => LevelScriptManager.ShapeContains(shape, player.Position)) &&
            player.LevelScripts.GetProperty(binding.SceneId, area.PrerequisiteScriptId, area.PrerequisiteTrueProperty)
                ?.ValueBoolList is [true] &&
            player.LevelScripts.GetProperty(binding.SceneId, binding.ScriptId, area.OwnerFalseProperty)
                ?.ValueBoolList is [false];
    }
}
