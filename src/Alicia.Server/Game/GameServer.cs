using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer : IDisposable
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _listenTask;
    private readonly LevelDataLoader _levelData = new();
    private readonly TableAssetsLoader _tables = new();
    private readonly ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)> _sessions = new();

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
    public event Action<PacketSniffItem>? OnPacketSniffed;

    private int _activePlayers = 0;

    public bool IsRunning => _listener != null;

    public void Start(int port = 1337)
    {
        Stop();

        _levelData.LoadFromAssets(log: (level, src, msg) => OnLog?.Invoke(level, src, msg));
        _tables.LoadFromAssets(log: (level, src, msg) => OnLog?.Invoke(level, src, msg));

        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, port);

        try
        {
            _listener.Start();
            OnLog?.Invoke("SUCCESS", "GameServer", $"TCP Server listening on 0.0.0.0:{port} (Protobuf Framing)");
            _listenTask = Task.Run(() => AcceptLoopAsync(_listener, _cts.Token));
        }
        catch (Exception ex)
        {
            OnLog?.Invoke("ERROR", "GameServer", $"Failed to bind port {port}: {ex.Message}");
            throw;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Stop();
        _listener = null;
        _activePlayers = 0;
        OnPlayerCountChanged?.Invoke(0);
    }

    private async Task AcceptLoopAsync(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var client = await listener.AcceptTcpClientAsync(ct);
                _ = Task.Run(() => HandleClientAsync(client, ct));
            }
            catch when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke("WARN", "GameServer", $"Accept error: {ex.Message}");
            }
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        Interlocked.Increment(ref _activePlayers);
        OnPlayerCountChanged?.Invoke(_activePlayers);

        var endpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
        var interest = new SceneInterestManager();
        OnLog?.Invoke("SUCCESS", "Session", $"Client connected: {endpoint}");

        using var stream = client.GetStream();
        _sessions[endpoint] = (stream, interest);
        byte[] lenBuffer = new byte[3];

        try
        {
            while (!ct.IsCancellationRequested && client.Connected)
            {
                int read = await stream.ReadAsync(lenBuffer.AsMemory(0, 3), ct);
                if (read < 3) break;

                int headLen = lenBuffer[0];
                int bodyLen = lenBuffer[1] | (lenBuffer[2] << 8);

                byte[] headBuf = new byte[headLen];
                await stream.ReadExactlyAsync(headBuf, 0, headLen, ct);

                byte[] bodyBuf = new byte[bodyLen];
                if (bodyLen > 0)
                {
                    await stream.ReadExactlyAsync(bodyBuf, 0, bodyLen, ct);
                }

                using var headMs = new MemoryStream(headBuf);
                var head = Serializer.Deserialize<CsHead>(headMs);

                int cmdId = head.MsgId;
                var cmdEnum = Enum.IsDefined(typeof(CmdId), cmdId) ? ((CmdId)cmdId).ToString() : $"Cmd_{cmdId}";
                string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");

                SniffPacket("IN", cmdId, cmdEnum, head.UpSeqId, bodyLen, hexSnippet, $"Received from {endpoint}");
                await DispatchCommandAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            OnLog?.Invoke("WARN", "Session", $"Client {endpoint} disconnected: {ex.Message}");
        }
        finally
        {
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            _sessions.TryRemove(endpoint, out _);
            Interlocked.Decrement(ref _activePlayers);
            OnPlayerCountChanged?.Invoke(_activePlayers);
            OnLog?.Invoke("INFO", "Session", $"Session closed & saved ({interest.Uid}): {endpoint}");
            client.Close();
        }
    }

    private async Task SendPacketAsync<T>(NetworkStream stream, CmdId cmdId, ulong seqId, T payload, CancellationToken ct) where T : class
    {
        byte[] frame = FrameCodec.Encode(cmdId, seqId, payload);
        await stream.WriteAsync(frame, ct);

        int bodyLen = frame.Length - 3;
        string hexSnippet = BitConverter.ToString(frame, 3, Math.Min(frame.Length - 3, 16)).Replace("-", " ");
        SniffPacket("OUT", (int)cmdId, cmdId.ToString(), seqId, bodyLen, hexSnippet, $"Payload: {typeof(T).Name}");
    }

    private void SniffPacket(string dir, int cmdId, string cmdName, ulong seqId, int len, string hex, string summary)
    {
        OnPacketSniffed?.Invoke(new PacketSniffItem(DateTime.Now, dir, cmdId, cmdName, seqId, len, hex, summary));
    }

    public void Dispose() => Stop();
}
