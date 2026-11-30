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
        Stream stream,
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
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsMoveObjectMove>(bodyMs);

        var leaderMove = req.MoveInfo.Find(m => m.ObjId == interest.LeaderObjId);

        // Movement has no scene identity. While a destination is loading, late
        // source-map frames must ACK without replacing its authored arrival or
        // evaluating target-map AOI/quests/scripts at source-map coordinates.
        if (!interest.PendingTeleportOnSceneLoad && leaderMove?.MotionInfo is { } motion)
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
                var rot = motion.Rotation;
                var sceneData = _levelData.GetScene(interest.CurrentScene);
                var (enterView, leaveView) = interest.UpdatePosition(sceneData, pos, rot);

                if (enterView != null)
                {
                    ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
                    await SendEntityEnterAsync(stream, interest, enterView, seq, ct);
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

                await ProcessAreaQuestStartsAsync(stream, interest, ct);

                var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
                    interest.CurrentScene, pos, sceneData, interest.Missions.IsQuestProcessing);
                if (proxActivated.Count > 0 || proxEffects.Trace.Count > 0)
                {
                    await ApplyScriptEffectsAsync(stream, interest, interest.CurrentScene, proxActivated, proxEffects, ct);
                }
            }
        }

        await SendPacketAsync(stream, CmdId.ScMoveObjectMove, head.UpSeqId, new ScMoveObjectMove
        {
            MoveInfo = req.MoveInfo,
            // TAlpha's _Handle_ObjectMove applies transforms only when this is
            // true. An echo of locally simulated squad/enemy movement is an ACK,
            // not a server-authored teleport; replaying it fights local physics/AI.
            ServerNotify = false
        }, ct);
    }

    private static bool IsFinite(Vector v) =>
        float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    private async Task HandlePingAsync(Stream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsPing>(bodyMs);

        await SendPacketAsync(stream, CmdId.ScPing, head.UpSeqId, new ScPing
        {
            ClientTime = req.ClientTime,
            ServerTime = (ulong)Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()
        }, ct);
    }
}
