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
            string subCmdEnum = CmdIdHelper.ResolveName("IN", subHead.MsgId);
            string subHex = BitConverter.ToString(subBodyBuf, 0, Math.Min(subBodyBuf.Length, 16)).Replace("-", " ");
            string subDetail = PacketDebugFormatter.FormatIncoming(subHead.MsgId, subBodyBuf);
            SniffPacket("IN", subHead.MsgId, subCmdEnum, subHead.UpSeqId, subBodyLen, subHex, $"Unbundled from CsMergeMsg ({endpoint})", subDetail);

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

        if (leaderMove?.MotionInfo is { } motion)
        {
            bool posValid = motion.Position is { } p && IsFinite(p);
            bool rotValid = motion.Rotation is null || IsFinite(motion.Rotation);

            if ((motion.Position != null && !posValid) || !rotValid)
            {
                OnLog?.Invoke("WARN", "Move", $"Rejected non-finite movement vector for UID '{interest.Uid}'.");
                await SendErrorCodeAsync(stream, ErrCode.ErrSceneAoiobjectPosError, "position or rotation contains non-finite value", ct);
            }
            else if (motion.Position is { } pos)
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

                var rot = motion.Rotation;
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
