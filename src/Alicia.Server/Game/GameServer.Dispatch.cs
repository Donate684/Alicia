using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private ulong _serverNotifySeqId = 5000;

    private async Task DispatchCommandAsync(
        NetworkStream stream,
        int cmdId,
        byte[] bodyBuf,
        CsHead head,
        string endpoint,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var cmdEnum = Enum.IsDefined(typeof(CmdId), cmdId) ? ((CmdId)cmdId).ToString() : $"Cmd_{cmdId}";
        string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");

        switch ((CmdId)cmdId)
        {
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
            {
                using var bodyMs = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsCharBagSetTeamLeader>(bodyMs);
                interest.LeaderObjId = req.LeaderId;
                OnLog?.Invoke("INFO", "Team", $"Switch team leader: Team={req.TeamIndex}, LeaderId={req.LeaderId}");
                await SendPacketAsync(stream, CmdId.ScCharBagSetTeamLeader, head.UpSeqId, new ScCharBagSetTeamLeader
                {
                    TeamIndex = req.TeamIndex,
                    LeaderId = req.LeaderId
                }, ct);
                break;
            }

            case CmdId.CsCharBagSetCurrTeamIndex:
            {
                using var bodyMs = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsCharBagSetCurrTeamIndex>(bodyMs);
                OnLog?.Invoke("INFO", "Team", $"Switch active squad index: {req.CurrTeamIndex}");
                await SendPacketAsync(stream, CmdId.ScCharBagSetCurrTeamIndex, head.UpSeqId, new ScCharBagSetCurrTeamIndex
                {
                    CurrTeamIndex = req.CurrTeamIndex
                }, ct);
                break;
            }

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

            case CmdId.CsSceneRest:
                await HandleRestAsync(stream, interest, ct);
                break;

            case CmdId.CsSceneRevival:
                await HandleRevivalAsync(stream, head, interest, ct);
                break;

            case CmdId.CsSceneInteractiveEventTrigger:
                await HandleInteractiveTriggerAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneUpdateInteractiveProperty:
                await HandleUpdateInteractivePropertyAsync(stream, bodyBuf, head, interest, ct);
                break;

            case CmdId.CsSceneTeleport:
                await HandleSceneTeleportAsync(stream, bodyBuf, head, interest, ct);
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
            case CmdId.CsFactoryHsFb:
                break;

            case CmdId.CsBitsetAdd:
            {
                using var ms = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsBitsetAdd>(ms);
                await SendPacketAsync(stream, CmdId.ScBitsetAdd, head.UpSeqId, new ScBitsetAdd
                {
                    Type = req.Type,
                    Value = req.Value
                }, ct);
                break;
            }

            default:
                OnLog?.Invoke("WARN", "Sniffer", $"[UNHANDLED] {cmdEnum} (ID={cmdId}, Bytes={bodyBuf.Length}) Hex: {hexSnippet}");
                break;
        }
    }

    private async Task HandleMergeMsgAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        string endpoint,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsMergeMsg>(bodyMs);
        byte[] data = req.Msg;
        int offset = 0;
        int count = 0;

        while (offset + 3 <= data.Length)
        {
            int subHeadLen = data[offset];
            int subBodyLen = data[offset + 1] | (data[offset + 2] << 8);
            offset += 3;

            if (subHeadLen == 0 || offset + subHeadLen + subBodyLen > data.Length)
                break;

            byte[] subHeadBuf = new byte[subHeadLen];
            Array.Copy(data, offset, subHeadBuf, 0, subHeadLen);
            offset += subHeadLen;

            byte[] subBodyBuf = new byte[subBodyLen];
            if (subBodyLen > 0)
            {
                Array.Copy(data, offset, subBodyBuf, 0, subBodyLen);
                offset += subBodyLen;
            }

            using var subHeadMs = new MemoryStream(subHeadBuf);
            var subHead = Serializer.Deserialize<CsHead>(subHeadMs);

            count++;
            var subCmdEnum = Enum.IsDefined(typeof(CmdId), subHead.MsgId) ? ((CmdId)subHead.MsgId).ToString() : $"Cmd_{subHead.MsgId}";
            string subHex = BitConverter.ToString(subBodyBuf, 0, Math.Min(subBodyBuf.Length, 16)).Replace("-", " ");
            SniffPacket("IN", subHead.MsgId, subCmdEnum, subHead.UpSeqId, subBodyLen, subHex, $"Unbundled from CsMergeMsg ({endpoint})");

            await DispatchCommandAsync(stream, subHead.MsgId, subBodyBuf, subHead, endpoint, interest, ct);
        }

        OnLog?.Invoke("INFO", "Merge", $"Unbundled and processed {count} sub-packet(s) from CsMergeMsg.");
    }

    private async Task HandleMoveObjectMoveAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsMoveObjectMove>(bodyMs);

        var leaderMove = req.MoveInfo.Find(m => m.ObjId == interest.LeaderObjId);

        if (leaderMove?.MotionInfo?.Position is { } pos && IsFinite(pos))
        {
            if (string.Equals(interest.CurrentScene, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
                interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17") &&
                pos.Y < 5.0f && pos.Z > 1100.0f)
            {
                var towerFinish = interest.Missions.CompleteQuestDirect("mission_mai_e0m1_q#17", _tables.Missions, BuildRoleBaseInfo(interest));
                if (towerFinish.HasAnyChange)
                {
                    await DispatchMissionUpdateNotificationsAsync(stream, interest, towerFinish, sendReplyAsNotify: true, ct);
                    Data.PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
                    return;
                }
            }

            var rot = leaderMove.MotionInfo.Rotation;
            var sceneData = _levelData.GetScene(interest.CurrentScene);
            var (enterView, leaveView) = interest.UpdatePosition(sceneData, pos, rot);

            if (enterView != null)
            {
                ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
                await SendPacketAsync(stream, CmdId.ScObjectEnterView, seq, enterView, ct);
                int mCount = enterView.Detail?.MonsterList.Count ?? 0;
                int iCount = enterView.Detail?.InteractiveList.Count ?? 0;
                int nCount = enterView.Detail?.NpcList.Count ?? 0;
                OnLog?.Invoke("INFO", "AOI", $"Streamed in +{mCount} enemies, +{iCount} interactives, +{nCount} npcs near ({pos.X:F1}, {pos.Y:F1}, {pos.Z:F1}).");
            }

            if (leaveView != null)
            {
                ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
                await SendPacketAsync(stream, CmdId.ScObjectLeaveView, seq, leaveView, ct);
            }

            var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
                interest.CurrentScene, pos, sceneData, interest.Missions.IsQuestProcessing);
            if (proxActivated.Count > 0 || proxEffects.ShowEntityIds.Count > 0 || proxEffects.HideEntityIds.Count > 0)
            {
                await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, proxActivated, proxEffects, ct);
            }
        }

        await SendPacketAsync(stream, CmdId.ScMoveObjectMove, head.UpSeqId, new ScMoveObjectMove
        {
            MoveInfo = req.MoveInfo,
            ServerNotify = true
        }, ct);
    }

    private static bool IsFinite(Vector v) =>
        float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    private async Task HandlePingAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsPing>(bodyMs);

        await SendPacketAsync(stream, CmdId.ScPing, head.UpSeqId, new ScPing
        {
            ClientTime = req.ClientTime,
            ServerTime = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        }, ct);
    }
}
