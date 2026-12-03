using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Server.Data;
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
        long started = Stopwatch.GetTimestamp();
        var timing = new MergeDispatchTiming();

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

            await DispatchCommandAsync(stream, subHead.MsgId, subBodyBuf, subHead, endpoint, interest, ct, timing);
        }

        var elapsed = Stopwatch.GetElapsedTime(started);
        if (elapsed.TotalMilliseconds >= 750)
            OnLog?.Invoke("WARN", "NetworkTiming", FormattableString.Invariant(
                $"Merged {count} commands in {elapsed.TotalMilliseconds:F0} ms for {endpoint}: queue {timing.Queue.TotalMilliseconds:F0} ms, handlers {timing.Handlers.TotalMilliseconds:F0} ms, recording {timing.Recording.TotalMilliseconds:F0} ms, slowest {CmdIdHelper.ResolveName("IN", timing.SlowestCommand)} {timing.Slowest.TotalMilliseconds:F0} ms."));
        OnLog?.Invoke("INFO", "Merge", $"Unbundled and processed {count} sub-packet(s) from CsMergeMsg.");
    }

    private async Task HandleMoveObjectMoveAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        var ctx = CreateContext(stream, interest, ct);
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsMoveObjectMove>(bodyMs);

        bool sceneReady = !interest.PendingTeleportOnSceneLoad && !interest.AwaitingInitialSceneLoad;
        if (sceneReady)
            foreach (var move in req.MoveInfo)
                if (move.MotionInfo?.Position is { } position && IsFinite(position))
                    interest.Visibility.ObserveEnemyDropPosition(move.ObjId, position);

        var leaderMove = req.MoveInfo.Find(m => m.ObjId == interest.LeaderObjId);

        // Movement has no scene identity. While a destination is loading, late
        // source-map frames must ACK without replacing its authored arrival or
        // evaluating target-map AOI/quests/scripts at source-map coordinates.
        if (sceneReady && leaderMove?.MotionInfo is { } motion)
        {
            bool posValid = motion.Position is { } p && IsFinite(p);
            bool rotValid = motion.Rotation is null || IsFinite(motion.Rotation);

            if ((motion.Position != null && !posValid) || !rotValid)
            {
                ctx.Log("WARN", "Move", $"Rejected non-finite movement vector for UID '{interest.Uid}'.");
                await ctx.SendErrorAsync(ErrCode.ErrSceneAoiobjectPosError, "position or rotation contains non-finite value");
            }
            else if (motion.Position is { } pos)
            {
                var rot = motion.Rotation;
                var previous = interest.Position;
                var previousRotation = interest.Rotation;
                var sceneData = ctx.LevelData.GetScene(interest.CurrentScene);
                var (enterView, leaveView) = interest.UpdatePosition(sceneData, pos, rot);
                bool transformChanged = pos.X != previous.X || pos.Y != previous.Y || pos.Z != previous.Z ||
                    (rot != null && (rot.X != previousRotation.X || rot.Y != previousRotation.Y || rot.Z != previousRotation.Z));
                if (transformChanged && stream is NetworkStream && interest.IsAuthenticated &&
                    Environment.TickCount64 >= interest.NextPositionCheckpointAt)
                {
                    interest.NextPositionCheckpointAt = Environment.TickCount64 + 4_000;
                    PlayerSaveManager.SchedulePosition(interest.Uid,
                        new(interest.CurrentScene, pos.X, pos.Y, pos.Z, interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
                        message => OnLog?.Invoke("WARN", "Save", message));
                }

                if (enterView != null)
                {
                    await SendEntityEnterAsync(stream, interest, enterView, ctx.NextSeqId(), ct);
                    int mCount = enterView.Detail?.MonsterList.Count ?? 0;
                    int iCount = enterView.Detail?.InteractiveList.Count ?? 0;
                    int nCount = enterView.Detail?.NpcList.Count ?? 0;
                    ctx.Log("INFO", "AOI", $"Streamed in +{mCount} enemies, +{iCount} interactives, +{nCount} npcs near ({pos.X:F1}, {pos.Y:F1}, {pos.Z:F1}).");
                }

                if (leaveView != null)
                    await ctx.NotifyAsync(CmdId.ScObjectLeaveView, leaveView);

                await interest.GroundLoot.SyncViewsAsync(ctx);
                float dx = pos.X - previous.X, dy = pos.Y - previous.Y, dz = pos.Z - previous.Z;
                if (dx * dx + dy * dy + dz * dz >= 0.0001f && await interest.GroundLoot.PickUpNearbyAsync(ctx))
                    await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);

                await _dungeons.UpdateCrisisAsync(ctx, allowStart: true);
                await _questSync.ProcessAreaQuestStartsAsync(ctx);

                var (proxActivated, proxEffects) = interest.LevelScripts.ActivateProximateScriptsWithRuntime(
                    interest.CurrentScene, pos, sceneData, interest.Missions.IsQuestProcessing,
                    (id, key) => interest.TryGetInteractiveBool(id, key, out bool value) ? value : null);
                if (proxActivated.Count > 0 || proxEffects.Trace.Count > 0)
                {
                    await _story.ApplyScriptEffectsAsync(ctx, interest.CurrentScene, proxActivated, proxEffects);
                }
            }
        }

        await ctx.SendAsync(CmdId.ScMoveObjectMove, head.UpSeqId, new ScMoveObjectMove
        {
            MoveInfo = req.MoveInfo,
            // TAlpha's _Handle_ObjectMove applies transforms only when this is
            // true. An echo of locally simulated squad/enemy movement is an ACK,
            // not a server-authored teleport; replaying it fights local physics/AI.
            ServerNotify = false
        });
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
