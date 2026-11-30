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

        InitializeDiagnosticAssets();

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
                string cmdEnum = CmdIdHelper.ResolveName("IN", cmdId);
                string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");
                string detail = PacketDebugFormatter.FormatIncoming(cmdId, bodyBuf);

                SniffPacket("IN", cmdId, cmdEnum, head.UpSeqId, bodyLen, hexSnippet, $"Received from {endpoint}", detail);
                try
                {
                    await DispatchCommandAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
                }
                catch (Exception ex) when (ex is not OperationCanceledException && ex is not IOException)
                {
                    OnLog?.Invoke("ERROR", "Dispatch", $"Handler failed for {cmdEnum} (ID={cmdId}, Seq={head.UpSeqId}): {ex.Message}");
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            OnLog?.Invoke("WARN", "Session", $"Client {endpoint} disconnected: {ex.Message}");
        }
        finally
        {
            if (interest.IsAuthenticated)
            {
                await interest.CommandGate.WaitAsync();
                try { SaveAllPlayerState(interest); }
                finally { interest.CommandGate.Release(); }
                OnLog?.Invoke("INFO", "Session", $"Session closed & saved ({interest.Uid}): {endpoint}");
            }
            else
            {
                OnLog?.Invoke("INFO", "Session", $"Session closed (unauthenticated): {endpoint}");
            }
            _sessions.TryRemove(endpoint, out _);
            Interlocked.Decrement(ref _activePlayers);
            OnPlayerCountChanged?.Invoke(_activePlayers);
            client.Close();
        }
    }

    private async Task SendPacketAsync<T>(Stream stream, CmdId cmdId, ulong seqId, T payload, CancellationToken ct) where T : class
    {
        byte[] frame = FrameCodec.Encode(cmdId, seqId, payload);
        await stream.WriteAsync(frame, ct);
        Alicia.Server.Diagnostics.DiagnosticExecution.Current?.Step.OutgoingFramesBase64.Add(Convert.ToBase64String(frame));

        int bodyLen = frame.Length - 3;
        string hexSnippet = BitConverter.ToString(frame, 3, Math.Min(frame.Length - 3, 16)).Replace("-", " ");
        string detail = PacketDebugFormatter.FormatOutgoing((int)cmdId, payload);
        SniffPacket("OUT", (int)cmdId, CmdIdHelper.ResolveName("OUT", (int)cmdId), seqId, bodyLen, hexSnippet, $"Payload: {typeof(T).Name}", detail);
    }

    private void SniffPacket(string dir, int cmdId, string cmdName, ulong seqId, int len, string hex, string summary, string detail = "")
    {
        OnPacketSniffed?.Invoke(new PacketSniffItem(DateTime.Now, dir, cmdId, cmdName, seqId, len, hex, summary, detail));
    }

    /// <summary>Returns the UID of the first active session, or first available UID on disk.</summary>
    public string GetActiveUid()
    {
        foreach (var (_, session) in _sessions)
            return session.Interest.Uid;
        return Alicia.Core.Server.SaveBackupManager.ListAvailableUids()[0];
    }

    /// <summary>Flushes all state for connected players to disk (used before backup).</summary>
    public void FlushPlayerState(string? targetUid = null)
    {
        string? safeTarget = string.IsNullOrWhiteSpace(targetUid)
            ? null
            : Alicia.Core.Server.SaveBackupManager.SanitizeUid(targetUid);

        foreach (var (_, session) in _sessions)
        {
            if (safeTarget == null ||
                string.Equals(
                    Alicia.Core.Server.SaveBackupManager.SanitizeUid(session.Interest.Uid),
                    safeTarget,
                    StringComparison.OrdinalIgnoreCase))
            {
                session.Interest.CommandGate.Wait();
                try { SaveAllPlayerState(session.Interest); }
                finally { session.Interest.CommandGate.Release(); }
            }
        }
    }

    /// <summary>
    /// Restores a backup on disk and immediately reloads any active session for that UID
    /// so disconnecting does not overwrite the restored save and the client receives ScEnterSceneNotify.
    /// </summary>
    public async Task<string> RestoreBackupAndReloadAsync(string uid, string slotName, SceneInterestManager? gateAlreadyHeld = null)
    {
        var acquired = new List<SceneInterestManager>();
        string target = Alicia.Core.Server.SaveBackupManager.SanitizeUid(uid);
        try
        {
            foreach (var session in _sessions.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Value.Interest)
                .Where(i => Alicia.Core.Server.SaveBackupManager.SanitizeUid(i.Uid) == target && i != gateAlreadyHeld))
            {
                await session.CommandGate.WaitAsync(); acquired.Add(session);
            }
            return await RestoreBackupCoreAsync(uid, slotName);
        }
        finally { foreach (var session in acquired) session.CommandGate.Release(); }
    }

    private async Task<string> RestoreBackupCoreAsync(string uid, string slotName)
    {
        string result = Alicia.Core.Server.SaveBackupManager.RestoreBackup(uid, slotName);
        if (result.StartsWith("ERROR:", StringComparison.Ordinal))
            return result;

        string safeTarget = Alicia.Core.Server.SaveBackupManager.SanitizeUid(uid);
        var ct = _cts?.Token ?? CancellationToken.None;
        int reloadedSessions = 0;

        foreach (var (endpoint, session) in _sessions)
        {
            var interest = session.Interest;
            if (!string.Equals(
                    Alicia.Core.Server.SaveBackupManager.SanitizeUid(interest.Uid),
                    safeTarget,
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var worldSave = PlayerSaveManager.LoadWorld(interest.Uid, out _);
            var invSave = PlayerSaveManager.LoadInventory(interest.Uid);
            var missionsSave = PlayerSaveManager.LoadMissions(interest.Uid);
            var scriptsSave = PlayerSaveManager.LoadLevelScripts(interest.Uid);
            var walletSave = PlayerSaveManager.LoadWallet(interest.Uid);
            var bitsetsSave = PlayerSaveManager.LoadBitsets(interest.Uid);
            var mailSave = PlayerSaveManager.LoadMail(interest.Uid);
            interest.LoadSaves(interest.Uid, worldSave, invSave, missionsSave, scriptsSave, _tables, walletSave, bitsetsSave, mailSave);
            interest.Dungeons = PlayerSaveManager.LoadDungeons(interest.Uid);
            interest.Recorder.Discontinue("External save restore; a new replay checkpoint starts after this boundary.");
            reloadedSessions++;

            try
            {
                var stream = session.Stream;
                long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
                await SendPacketAsync(stream, CmdId.ScItemBagSync, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Inventory.BuildFullBagSync(_tables), ct);
                await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, Interlocked.Increment(ref _serverNotifySeqId),
                    BuildCharBagSyncPacket(interest, now), ct);
                await GmHealSquadAsync(stream, interest, ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllGuide, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Missions.BuildSyncGuidePacket(), ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllMission, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Missions.BuildSyncMissionPacket(_tables.Missions), ct);
                await SendPacketAsync(stream, CmdId.ScEnterSceneNotify, Interlocked.Increment(ref _serverNotifySeqId), new ScEnterSceneNotify
                {
                    RoleId = 1,
                    SceneName = interest.CurrentScene,
                    SceneId = interest.CurrentSceneId,
                    Position = interest.Position
                }, ct);

                OnLog?.Invoke("SUCCESS", "SaveManager", $"Live-reloaded session {endpoint} into '{interest.CurrentScene}' from backup '{slotName}'.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                OnLog?.Invoke("WARN", "SaveManager", $"Restored disk state & session memory for {endpoint}, but could not push scene packet ({ex.Message}). Reconnect client to load.");
            }
        }

        return reloadedSessions > 0
            ? $"{result} Reloaded {reloadedSessions} active session(s) in-place."
            : $"{result} (No active session for UID '{safeTarget}'; takes effect on next login.)";
    }

    public void Dispose() => Stop();
}
