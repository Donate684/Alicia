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

        if ((CmdId)cmdId is CmdId.CsPing or CmdId.CsFactoryOp or CmdId.CsFactoryHsFb or
            CmdId.CsFactoryCharacterWorkPunchIn or CmdId.CsFactoryCharacterWorkPunchOut)
        {
            var factoryCtx = CreateContext(stream, interest, ct, endpoint);
            bool deferSave = stream is NetworkStream && interest.IsAuthenticated;
            bool saved = await _factorySync.AdvanceFactoryAsync(factoryCtx, deferSave) &&
                await FactoryRecyclerHandler.SyncAsync(factoryCtx, deferSave);
            if (!saved && (CmdId)cmdId == CmdId.CsFactoryOp)
            {
                var request = Serializer.Deserialize<CsFactoryOp>(new MemoryStream(bodyBuf));
                await FactorySyncAndSimulationService.RejectFactoryOpAsync(factoryCtx, head, request, "Pending factory progress could not be saved.");
                return;
            }
        }

        if (interest.IsAuthenticated && !interest.PendingTeleportOnSceneLoad && !interest.AwaitingInitialSceneLoad &&
            (CmdId)cmdId is not (CmdId.CsLogin or CmdId.CsMergeMsg or CmdId.CsSceneLoadFinish))
        {
            await _story.DrainDueScriptContinuationsAsync(CreateContext(stream, interest, ct, endpoint));
        }

        switch ((CmdId)cmdId)
        {
            case CmdId.CsFactoryCharacterWorkPunchIn:
            case CmdId.CsFactoryCharacterWorkPunchOut:
                await FactoryStaffHandler.HandleAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head,
                    cmdId == (int)CmdId.CsFactoryCharacterWorkPunchIn, _factorySync);
                break;
            case CmdId.CsFactoryRecyclerCommitMaterial:
                await FactoryRecyclerHandler.CommitAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;
            case CmdId.CsFactoryRecyclerFetchProduct:
                var recyclerContext = CreateContext(stream, interest, ct, endpoint);
                if (await FactoryRecyclerHandler.FetchAsync(recyclerContext, bodyBuf, head))
                    await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
                break;
            case CmdId.CsFactoryRepairBuilding:
                await _factoryCraftAndTech.HandleFactoryRepairAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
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
                await ExchangeHandler.SyncRestockedFactionShopsAsync(CreateContext(stream, interest, ct));
                if (interest.Missions.BlocBoard != null)
                {
                    var blocContext = CreateContext(stream, interest, ct);
                    var pendingBlocRewards = new MissionUpdateResult();
                    await BlocBoardService.SettleAsync(blocContext, pendingBlocRewards);
                    if (pendingBlocRewards.HasAnyChange)
                        await _questSync.DispatchMissionUpdateNotificationsAsync(blocContext, pendingBlocRewards, sendReplyAsNotify: true);
                    await BlocBoardService.SyncAsync(blocContext);
                }
                if (!interest.PendingTeleportOnSceneLoad &&
                    interest.Visibility.ExpireEnemyDropViews(Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()) is { } expiredDrops)
                    await CreateContext(stream, interest, ct).NotifyAsync(CmdId.ScObjectLeaveView, expiredDrops);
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
                await SquadAndEquipmentHandler.HandleCharBagSetTeamLeaderAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharBagSetCurrTeamIndex:
                await _squadAndEquipment.HandleCharBagSetCurrTeamIndexAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharBagSetTeam:
                await _squadAndEquipment.HandleCharBagSetTeamAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharBagSetTeamName:
                await SquadAndEquipmentHandler.HandleCharBagSetTeamNameAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharLevelUp:
                await _charProgression.HandleCharLevelUpAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharBreak:
                await _charProgression.HandleCharBreakAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharSetNormalSkill:
                await _charProgression.HandleCharSetNormalSkillAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharSkillLevelUp:
                await CharacterSkillUpgradeHandler.HandleAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsCharSetTeamSkill:
                await _charProgression.HandleCharSetTeamSkillAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsWeaponPuton:
                await _squadAndEquipment.HandleWeaponPutonAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsWeaponAddExp:
                await _squadAndEquipment.HandleWeaponAddExpAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsWeaponBreakthrough:
                await _squadAndEquipment.HandleWeaponBreakthroughAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsWeaponAttachGem:
                await _squadAndEquipment.HandleWeaponAttachGemAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsWeaponDetachGem:
                await _squadAndEquipment.HandleWeaponDetachGemAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsEquipPuton:
                await _squadAndEquipment.HandleEquipPutonAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsEquipPutoff:
                await _squadAndEquipment.HandleEquipPutoffAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsRemoveItemNewTags:
                await _squadAndEquipment.HandleRemoveItemNewTagsAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsItemBagUseItem:
                await HandleItemBagUseItemAsync(stream, bodyBuf, head, interest, ct);
                break;
            case CmdId.CsBlocShopBuy:
                await _exchange.BuyAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                if (interest.Missions.IsQuestProcessing("mission_gpl_e2m4_q#0"))
                    await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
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
                await _factoryCommands.HandleFactoryOpAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsFactoryStatisticRequire:
                await FactoryStatistics.HandleAsync(CreateContext(stream, interest, ct, endpoint), head, bodyBuf);
                break;

            case CmdId.CsFactoryQuickbarSetOne:
                await HandleFactoryQuickbarSetOneAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryQuickbarMoveOne:
                await HandleFactoryQuickbarMoveOneAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryManufactureStart:
            case CmdId.CsFactoryManufactureSettle:
            case CmdId.CsFactoryManufactureCancel:
                await FactoryManufacturing.HandleAsync(CreateContext(stream, interest, ct, endpoint), _factorySync,
                    (CmdId)cmdId, Serializer.Deserialize<CsFactoryManufactureRequest>(new MemoryStream(bodyBuf)),
                    head.UpSeqId, this);
                break;

            case CmdId.CsFactoryTradeSetContract:
                await FactoryTrading.HandleSetContractAsync(CreateContext(stream, interest, ct, endpoint), _factorySync,
                    Serializer.Deserialize<CsFactoryTradeSetContract>(new MemoryStream(bodyBuf)));
                break;

            case CmdId.CsFactoryTradeCashOrder:
                await FactoryTrading.HandleCashOrderAsync(CreateContext(stream, interest, ct, endpoint), _factorySync,
                    Serializer.Deserialize<CsFactoryTradeCashOrder>(new MemoryStream(bodyBuf)), head.UpSeqId, this);
                break;

            case CmdId.CsFactoryTradeDeleteOrder:
                await FactoryTrading.HandleDeleteOrderAsync(CreateContext(stream, interest, ct, endpoint), _factorySync,
                    Serializer.Deserialize<CsFactoryTradeDeleteOrder>(new MemoryStream(bodyBuf)));
                break;

            case CmdId.CsFactorySoilPlant:
                await FactorySoil.PlantAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head, this);
                break;

            case CmdId.CsFactorySoilCancel:
                await FactorySoil.CancelAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head, this);
                break;

            case CmdId.CsFactorySoilHarvest:
                await FactorySoil.HarvestAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head, this);
                break;

            case CmdId.CsFactoryManuallyWorkCancel:
                await ManualWorkQueue.CancelAsync(CreateContext(stream, interest, ct, endpoint), head.UpSeqId, this);
                break;

            case CmdId.CsFactoryManuallyWorkPause:
                await ManualWorkQueue.SetPausedAsync(CreateContext(stream, interest, ct, endpoint), true, head.UpSeqId, this);
                break;

            case CmdId.CsFactoryManuallyWorkResume:
                await ManualWorkQueue.SetPausedAsync(CreateContext(stream, interest, ct, endpoint), false, head.UpSeqId, this);
                break;

            case CmdId.CsFactoryWorkshopMake:
                await HandleFactoryWorkshopMakeAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsFactoryProcessorMakeItem:
            case CmdId.CsFactoryProcessorMakeEquip:
            case CmdId.CsFactoryProcessorMakeGem:
            case CmdId.CsFactoryProcessorRecastGem:
                await _factoryCraftAndTech.HandleProcessorCraftAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head, cmdId);
                break;

            case CmdId.CsFactorySttUnlockNode:
                await _factoryCraftAndTech.HandleFactoryTechnologyAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsFactoryProcessorMarkUnlockFormulaRead:
                await FactoryCraftAndTechHandler.HandleProcessorReadAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;

            case CmdId.CsCharSetBattleInfo:
                HandleBattleInfo(bodyBuf, interest);
                break;

            case CmdId.CsSceneSpawnInteractive:
                await HandleSpawnInteractiveAsync(stream, bodyBuf, interest, ct);
                break;

            case CmdId.CsSceneSpawnMonster:
                await HandleTriangelSpawnAsync(stream, bodyBuf, interest, ct);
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
                await _worldInteraction.HandleSetLastRecordCampidAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneSetSafeZone:
                await WorldInteractionHandler.HandleSetSafeZoneAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneInteractiveEventTrigger:
                await _worldInteraction.HandleInteractiveTriggerAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneUpdateInteractiveProperty:
                await _worldInteraction.HandleUpdateInteractivePropertyAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneQueryInteractiveProperty:
                await _worldInteraction.HandleQueryInteractivePropertyAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneQueryEntityExist:
                await WorldInteractionHandler.HandleQueryEntityExistAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsSceneInteractSpInteractive:
                await _worldInteraction.HandleInteractSpInteractiveAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;

            case CmdId.CsSceneInteractTree:
                await _worldInteraction.HandleInteractTreeAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;

            case CmdId.CsSceneSubmitItem:
                await _worldInteraction.HandleSubmitItemAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;
            case CmdId.CsSceneSubmitEther:
                await SceneCollectibleHandler.SubmitEtherAsync(CreateContext(stream, interest, ct, endpoint), head);
                break;

            case CmdId.CsSceneTeleport:
                await HandleSceneTeleportAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSetRepatriatePoint:
                HandleSetRepatriatePoint(bodyBuf, interest);
                break;

            case CmdId.CsSceneRepatriate:
                await HandleSceneRepatriateAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneSetCheckPoint:
                HandleSetCheckPoint(bodyBuf, interest);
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
                await _questSync.HandleUpdateQuestObjectiveAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsTrackMission:
                await QuestSyncService.HandleTrackMissionAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsStopTrackingMission:
                await QuestSyncService.HandleStopTrackingMissionAsync(CreateContext(stream, interest, ct), head);
                break;

            case CmdId.CsAcceptMission:
                await _questSync.HandleAcceptMissionAsync(CreateContext(stream, interest, ct), bodyBuf);
                break;

            case CmdId.CsRollBlocMission:
                await BlocBoardService.RollAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsFailMission:
                await BlocBoardService.CancelAsync(CreateContext(stream, interest, ct), bodyBuf);
                break;

            case CmdId.CsFinishDialog:
                await _dialogAndGuide.HandleFinishDialogAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsCompleteGuideGroup:
                await _dialogAndGuide.HandleCompleteGuideGroupAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsCompleteGuideGroupKeyStep:
                await DialogAndGuideHandler.HandleCompleteGuideGroupKeyStepAsync(CreateContext(stream, interest, ct), bodyBuf, head);
                break;

            case CmdId.CsSceneMoveStateSet:
                break;

            case CmdId.CsFactoryHsFb:
                await _factorySync.HandleFactoryFocusAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            case CmdId.CsRedDotReadFormula:
                await ProgressionArchiveService.HandleReadFormulaRedDotsAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;

            case CmdId.CsUnlockWiki:
                await _progression.HandleUnlockItemWikiAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;
            case CmdId.CsWikiPin:
                await WikiPinHandler.HandleAsync(CreateContext(stream, interest, ct, endpoint), head, bodyBuf);
                break;
            case CmdId.CsPrtsMarkRead:
                await _progression.HandlePrtsMarkReadAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;
            case CmdId.CsPrtsMarkTerminalRead:
                await _questSync.HandleTerminalReadAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;
            case CmdId.CsMarkWikiRead:
                await ProgressionArchiveService.HandleMarkWikiReadAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf);
                break;

            case CmdId.CsBitsetAdd:
                await ProgressionArchiveService.HandleBitsetAddAsync(CreateContext(stream, interest, ct, endpoint), head, bodyBuf);
                break;

            case CmdId.CsBitsetRemove:
                await ProgressionArchiveService.HandleBitsetRemoveAsync(CreateContext(stream, interest, ct, endpoint), head, bodyBuf);
                break;

            case CmdId.CsBitsetRemoveAll:
                ProgressionArchiveService.HandleBitsetRemoveAll(interest, bodyBuf);
                break;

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
                await DungeonHandler.SyncUnlimitedStaminaAsync(CreateContext(stream, interest, ct, endpoint), head);
                break;
            case CmdId.CsEnterDungeon:
                await _dungeons.HandleEnterDungeonAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;
            case CmdId.CsLeaveDungeon:
                await _dungeons.HandleLeaveDungeonAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;
            case CmdId.CsRestartDungeon:
                await _dungeons.HandleRestartDungeonAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;
            case CmdId.CsDungeonReward:
                await _dungeons.HandleDungeonRewardAsync(CreateContext(stream, interest, ct, endpoint), bodyBuf, head);
                break;

            default:
            {
                string fields = bodyBuf.Length > 0 ? $" Fields: [{PacketDebugFormatter.FormatWireFields(bodyBuf, 0, 12)}]" : string.Empty;
                OnLog?.Invoke("WARN", "Sniffer", $"[UNHANDLED] {cmdEnum} (ID={cmdId}, Bytes={bodyBuf.Length}){fields} Hex: {hexSnippet}");
                break;
            }
        }

        if (interest.IsAuthenticated && !interest.PendingTeleportOnSceneLoad &&
            (CmdId)cmdId is not (CmdId.CsLogin or CmdId.CsMergeMsg))
        {
            await _story.DrainDueScriptContinuationsAsync(CreateContext(stream, interest, ct, endpoint));
        }
        if (interest.IsAuthenticated && (CmdId)cmdId is not (CmdId.CsLogin or CmdId.CsMergeMsg))
            await RewardWallet.SettleAsync(CreateContext(stream, interest, ct, endpoint));
        if (interest.IsAuthenticated && (CmdId)cmdId is CmdId.CsSceneInteractiveEventTrigger or
            CmdId.CsSceneUpdateInteractiveProperty or CmdId.CsSceneInteractSpInteractive or
            CmdId.CsFactoryOp or CmdId.CsSceneLoadFinish)
            await SurveyMap.SyncAsync(CreateContext(stream, interest, ct, endpoint));
    }
}
