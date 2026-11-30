using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private ulong _serverNotifySeqId = 5000;
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<SceneInterestManager, RepatriateWarningState> _repatriateWarnings = new();
    private sealed class RepatriateWarningState { public int Reported; }

    private async Task DispatchCommandCoreAsync(
        Stream stream,
        int cmdId,
        byte[] bodyBuf,
        CsHead head,
        string endpoint,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        string cmdEnum = CmdIdHelper.ResolveName("IN", cmdId);
        string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");

        if ((CmdId)cmdId is CmdId.CsPing or CmdId.CsFactoryOp or CmdId.CsFactoryHsFb)
        {
            bool saved = await AdvanceFactoryAsync(stream, interest, ct);
            if (!saved && (CmdId)cmdId == CmdId.CsFactoryOp)
            {
                var request = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(bodyBuf));
                await RejectFactoryOpAsync(stream, head, request, "Pending factory progress could not be saved.", ct);
                return;
            }
        }

        switch ((CmdId)cmdId)
        {
            case CmdId.CsFactoryRepairBuilding:
                await HandleFactoryRepairAsync(stream, bodyBuf, head, interest, ct);
                break;
            case CmdId.CsMergeMsg:
                await HandleMergeMsgAsync(stream, bodyBuf, endpoint, interest, ct);
                break;

            case CmdId.CsLogin:
                await HandleLoginAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneLoadFinish:
                await HandleSceneLoadFinishAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsMoveObjectMove:
                await HandleMoveObjectMoveAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsPing:
                await HandlePingAsync(stream, bodyBuf, head, ct);
                break;

            case CmdId.CsFlushSync:
                await SendPacketAsync(stream, CmdId.ScFlushSync, head.UpSeqId, new ScFlushSync(), ct);
                break;

            case CmdId.CsFactoryHsInout:
            {
                using var bodyMs = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsFactoryHsInout>(bodyMs);
                OnLog?.Invoke("INFO", "Factory", $"Factory HS zone update: '{req.Name}' (InOut={req.InOut})");
                break;
            }

            case CmdId.CsCharBagSetTeamLeader:
                await HandleCharBagSetTeamLeaderAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharBagSetCurrTeamIndex:
                await HandleCharBagSetCurrTeamIndexAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharBagSetTeam:
                await HandleCharBagSetTeamAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharBagSetTeamName:
                await HandleCharBagSetTeamNameAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharLevelUp:
                await HandleCharLevelUpAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharBreak:
                await HandleCharBreakAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharSetNormalSkill:
                await HandleCharSetNormalSkillAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharSkillLevelUp:
                await HandleCharSkillLevelUpAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCharSetTeamSkill:
                await HandleCharSetTeamSkillAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsWeaponPuton:
                await HandleWeaponPutonAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsWeaponAddExp:
                await HandleWeaponAddExpAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsWeaponBreakthrough:
                await HandleWeaponBreakthroughAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsWeaponAttachGem:
                await HandleWeaponAttachGemAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsWeaponDetachGem:
                await HandleWeaponDetachGemAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsEquipPuton:
                await HandleEquipPutonAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsEquipPutoff:
                await HandleEquipPutoffAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsRemoveItemNewTags:
                await HandleRemoveItemNewTagsAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagUseItem:
                await HandleItemBagUseItemAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagTidyInBag:
                await HandleItemBagTidyInBagAsync(stream, head, interest, ct);
                break;

            case CmdId.CsItemBagMoveInBag:
                await HandleItemBagMoveInBagAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagSplitInBag:
                await HandleItemBagSplitInBagAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagFactoryDepotToBag:
                await HandleItemBagFactoryDepotToBagAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagFactoryDepotToBagGrid:
                await HandleItemBagFactoryDepotToBagGridAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagBagToFactoryDepot:
                await HandleItemBagBagToFactoryDepotAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagDestroyInBag:
                await HandleItemBagDestroyInBagAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagDestroyInDepot:
                await HandleItemBagDestroyInDepotAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagSetQuickBar:
                await HandleItemBagSetQuickBarAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagSetQuickBarPos:
                await HandleItemBagSetQuickBarPosAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsItemBagSetItemLock:
                await HandleItemBagSetItemLockAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryManuallyWorkAppend:
                await HandleFactoryManuallyWorkAppendAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryOp:
                await HandleFactoryOpAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryQuickbarSetOne:
                await HandleFactoryQuickbarSetOneAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryQuickbarMoveOne:
                await HandleFactoryQuickbarMoveOneAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryManuallyWorkCancel:
                await HandleFactoryManuallyWorkCancelAsync(stream, head, ct);
                break;

            case CmdId.CsFactoryManuallyWorkPause:
                await HandleFactoryManuallyWorkPauseResumeAsync(stream, head, isPause: true, ct);
                break;

            case CmdId.CsFactoryManuallyWorkResume:
                await HandleFactoryManuallyWorkPauseResumeAsync(stream, head, isPause: false, ct);
                break;

            case CmdId.CsFactoryWorkshopMake:
                await HandleFactoryWorkshopMakeAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryProcessorMakeItem:
            case CmdId.CsFactoryProcessorMakeEquip:
            case CmdId.CsFactoryProcessorMakeGem:
            case CmdId.CsFactoryProcessorRecastGem:
                await HandleProcessorCraftAsync(stream, bodyBuf, head, interest, cmdId, ct);
                break;

            case CmdId.CsFactorySttUnlockNode:
                await HandleFactoryTechnologyAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryProcessorMarkUnlockFormulaRead:
                await HandleProcessorReadAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsCharSetBattleInfo:
                HandleBattleInfo(bodyBuf, interest);
                break;

            case CmdId.CsSceneKillMonster:
                await HandleKillMonsterAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneKillChar:
                await HandleKillCharAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneCreateEntity:
                await HandleCreateEntityAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneDestroyEntity:
                await HandleDestroyEntityAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneResetEntity:
                await HandleResetEntityAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneRest:
                await HandleRestAsync(stream, head, interest, ct);
                break;

            case CmdId.CsSceneRevival:
                await HandleRevivalAsync(stream, head, interest, ct);
                break;

            case CmdId.CsSceneSetLastRecordCampid:
                await HandleSetLastRecordCampidAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSetSafeZone:
                await HandleSetSafeZoneAsync(stream, bodyBuf, head, ct);
                break;

            case CmdId.CsSceneInteractiveEventTrigger:
                await HandleInteractiveTriggerAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneUpdateInteractiveProperty:
                await HandleUpdateInteractivePropertyAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneInteractSpInteractive:
                await HandleInteractSpInteractiveAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneInteractTree:
                await HandleInteractTreeAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSubmitItem:
                await HandleSubmitItemAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneTeleport:
                await HandleSceneTeleportAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneMapMarkUpdateState:
                await HandleMapMarkUpdateStateAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneMapMarkCreate:
                await HandleMapMarkCreateAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSetTrackPoint:
                await HandleSetTrackPointAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSetLevelScriptActive:
                await HandleSetLevelScriptActiveAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneUpdateLevelScriptProperty:
                await HandleUpdateLevelScriptPropertyAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneLevelScriptEventTrigger:
                await HandleLevelScriptEventTriggerAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneCommitLevelScriptCacheStep:
                await HandleCommitLevelScriptCacheStepAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneResetLevelScript:
                await HandleResetLevelScriptAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsUpdateQuestObjective:
                await HandleUpdateQuestObjectiveAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsTrackMission:
                await HandleTrackMissionAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsStopTrackingMission:
                await HandleStopTrackingMissionAsync(stream, head, interest, ct);
                break;

            case CmdId.CsAcceptMission:
                await HandleAcceptMissionAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsFinishDialog:
                await HandleFinishDialogAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCompleteGuideGroup:
                await HandleCompleteGuideGroupAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsCompleteGuideGroupKeyStep:
                await HandleCompleteGuideGroupKeyStepAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneMoveStateSet:
                break;

            case CmdId.CsFactoryHsFb:
                await HandleFactoryFocusAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsRedDotReadFormula:
                await HandleReadFormulaRedDotsAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsUnlockWiki:
                await HandleUnlockItemWikiAsync(stream, bodyBuf, interest, ct);
                break;
            case CmdId.CsPrtsMarkRead:
                await HandlePrtsMarkReadAsync(stream, bodyBuf, interest, ct);
                break;
            case CmdId.CsPrtsMarkTerminalRead:
                await HandlePrtsTerminalReadAsync(stream, bodyBuf, interest, ct);
                break;
            case CmdId.CsMarkWikiRead:
                await HandleMarkWikiReadAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsBitsetAdd:
            {
                using var ms = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsBitsetAdd>(ms);
                interest.Bitsets.Set(req.Type, req.Value);
                Data.PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
                await SendPacketAsync(stream, CmdId.ScBitsetAdd, head.UpSeqId, new ScBitsetAdd
                {
                    Type = req.Type,
                    Value = req.Value
                }, ct);
                break;
            }

            case CmdId.CsBitsetRemove:
            {
                using var ms = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsBitsetRemove>(ms);
                interest.Bitsets.Unset(req.Type, req.Value);
                Data.PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
                await SendPacketAsync(stream, CmdId.ScBitsetRemove, head.UpSeqId, new ScBitsetRemove
                {
                    Type = req.Type,
                    Value = req.Value
                }, ct);
                break;
            }

            case CmdId.CsBitsetRemoveAll:
            {
                using var ms = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsBitsetRemoveAll>(ms);
                interest.Bitsets.RemoveAll(req.Type);
                Data.PlayerSaveManager.SaveBitsets(interest.Uid, interest.Bitsets.ExportSave());
                break;
            }

            case CmdId.CsGetMail:
                await HandleGetMailAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsReadMail:
                await HandleReadMailAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsDeleteMail:
                await HandleDeleteMailAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsDeleteAllMail:
                await HandleDeleteAllMailAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsGetMailAttachment:
                await HandleGetMailAttachmentAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsGetAllMailAttachment:
                await HandleGetAllMailAttachmentAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsDungeonRecoverAp:
                await SyncUnlimitedStaminaAsync(stream, head, ct);
                break;
            case CmdId.CsEnterDungeon:
                await HandleEnterDungeonAsync(stream, bodyBuf, head, interest, ct);
                break;
            case CmdId.CsLeaveDungeon:
                await HandleLeaveDungeonAsync(stream, bodyBuf, head, interest, ct);
                break;
            case CmdId.CsRestartDungeon:
                await HandleRestartDungeonAsync(stream, bodyBuf, head, interest, ct);
                break;
            case CmdId.CsDungeonReward:
                await HandleDungeonRewardAsync(stream, bodyBuf, head, interest, ct);
                break;

            default:
            {
                bool periodicRepatriate = cmdId == (int)CmdId.CsSceneSetRepatriatePoint;
                if (periodicRepatriate && Interlocked.Exchange(ref _repatriateWarnings.GetValue(interest, _ => new()).Reported, 1) != 0)
                    break; // Capture already recorded this packet; suppress only repeated console warnings.
                string fields = bodyBuf.Length > 0 ? $" Fields: [{PacketDebugFormatter.FormatWireFields(bodyBuf, 0, 12)}]" : string.Empty;
                string note = periodicRepatriate ? " Periodic report: further warnings suppressed for this session; packet capture retained. Repatriation behavior remains unimplemented." : string.Empty;
                OnLog?.Invoke("WARN", "Sniffer", $"[UNHANDLED] {cmdEnum} (ID={cmdId}, Bytes={bodyBuf.Length}){fields} Hex: {hexSnippet}{note}");
                break;
            }
        }
    }
}
