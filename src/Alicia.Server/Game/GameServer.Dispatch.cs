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

    private async Task DispatchCommandAsync(NetworkStream stream, int cmdId, byte[] bodyBuf, CsHead head, string endpoint, CancellationToken ct)
    {
        var cmdEnum = Enum.IsDefined(typeof(CmdId), cmdId) ? ((CmdId)cmdId).ToString() : $"Cmd_{cmdId}";
        string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");

        switch ((CmdId)cmdId)
        {
            case CmdId.CsMergeMsg:
                await HandleMergeMsgAsync(stream, bodyBuf, endpoint, ct);
                break;

            case CmdId.CsLogin:
                await HandleLoginAsync(stream, bodyBuf, head, ct);
                break;

            case CmdId.CsSceneLoadFinish:
                await HandleSceneLoadFinishAsync(stream, bodyBuf, head, ct);
                break;

            case CmdId.CsMoveObjectMove:
                await HandleMoveObjectMoveAsync(stream, bodyBuf, head, ct);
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
                // Character battle info update (HP, ultimate energy)
                break;

            case CmdId.CsSceneInteractiveEventTrigger:
            {
                using var bodyMs = new MemoryStream(bodyBuf);
                var req = Serializer.Deserialize<CsSceneInteractiveEventTrigger>(bodyMs);
                OnLog?.Invoke("INFO", "Scene", $"Interactive event trigger: ObjId={req.ObjId}, EventId={req.EventId}");
                break;
            }

            default:
                OnLog?.Invoke("WARN", "Sniffer", $"[UNHANDLED] {cmdEnum} (ID={cmdId}, Bytes={bodyBuf.Length}) Hex: {hexSnippet}");
                break;
        }
    }

    private async Task HandleMergeMsgAsync(NetworkStream stream, byte[] bodyBuf, string endpoint, CancellationToken ct)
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

            await DispatchCommandAsync(stream, subHead.MsgId, subBodyBuf, subHead, endpoint, ct);
        }

        OnLog?.Invoke("INFO", "Merge", $"Unbundled and processed {count} sub-packet(s) from CsMergeMsg.");
    }

    private async Task HandleMoveObjectMoveAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsMoveObjectMove>(bodyMs);

        await SendPacketAsync(stream, CmdId.ScMoveObjectMove, head.UpSeqId, new ScMoveObjectMove
        {
            MoveInfo = req.MoveInfo,
            ServerNotify = true
        }, ct);
    }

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
