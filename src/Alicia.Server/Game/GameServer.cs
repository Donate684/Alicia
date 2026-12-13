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

public sealed partial class GameServer : IDisposable, IServerTransport, ISessionEventDispatcher
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _listenTask;
    private Task? _timerTask;
    private readonly HashSet<Task> _clientTasks = [];
    private readonly AutomaticSaveCheckpoints _checkpoints = new();
    private readonly ConcurrentDictionary<string, SceneInterestManager> _profileOwners = new(StringComparer.OrdinalIgnoreCase);
    private readonly LevelDataLoader _levelData = new();
    private readonly TableAssetsLoader _tables = new();
    private readonly ConcurrentDictionary<string, (NetworkStream Stream, SceneInterestManager Interest)> _sessions = new();
    private readonly ProgressionArchiveService _progression;
    private readonly WorldMechanicsService _worldMechanics;
    private readonly WorldInteractionHandler _worldInteraction;
    private readonly FactorySyncAndSimulationService _factorySync;
    private readonly FactoryCraftAndTechHandler _factoryCraftAndTech;
    private readonly FactoryLogisticsHandler _factoryLogistics;
    private readonly FactoryCommandHandler _factoryCommands;
    private readonly DungeonHandler _dungeons;
    private readonly CharacterProgressionHandler _charProgression;
    private readonly ExchangeHandler _exchange;
    private readonly SquadAndEquipmentHandler _squadAndEquipment;
    private readonly DialogAndGuideHandler _dialogAndGuide;
    private readonly StoryProgressionService _story;
    private readonly QuestSyncService _questSync;
    private readonly EnemyDeathPropertyService _enemyDeathProperties;
    private readonly bool _diagnosticsEnabled;

    public GameServer() : this(diagnosticsEnabled: true) { }

    internal GameServer(bool diagnosticsEnabled)
    {
#if ALICIA_PUBLIC
        _diagnosticsEnabled = false;
#else
        _diagnosticsEnabled = diagnosticsEnabled;
#endif
        _progression = new ProgressionArchiveService(this);
        _factorySync = new FactorySyncAndSimulationService(this, _progression, this);
        _worldMechanics = new WorldMechanicsService(this, this, _factorySync);
        _worldInteraction = new WorldInteractionHandler(this, _progression, _worldMechanics, this);
        _factoryCraftAndTech = new FactoryCraftAndTechHandler(this, this, _factorySync);
        _factoryLogistics = new FactoryLogisticsHandler(this, _factorySync, this);
        _factoryCommands = new FactoryCommandHandler(this, _factorySync, _factoryLogistics);
        _dungeons = new DungeonHandler(this, this);
        _charProgression = new CharacterProgressionHandler(this);
        _exchange = new ExchangeHandler(_charProgression);
        _squadAndEquipment = new SquadAndEquipmentHandler(this, _worldMechanics, _charProgression);
        _dialogAndGuide = new DialogAndGuideHandler(this, this);
        _story = new StoryProgressionService(this, _progression, _charProgression, this);
        _enemyDeathProperties = new EnemyDeathPropertyService(this);
        _questSync = new QuestSyncService(this, _progression, _worldMechanics, _factorySync, _dialogAndGuide, _story, this, _enemyDeathProperties);
    }

    internal ProgressionArchiveService Progression => _progression;
    internal WorldMechanicsService WorldMechanics => _worldMechanics;
    internal WorldInteractionHandler WorldInteraction => _worldInteraction;
    internal FactorySyncAndSimulationService FactorySync => _factorySync;
    internal FactoryCraftAndTechHandler FactoryCraftAndTech => _factoryCraftAndTech;
    internal FactoryCommandHandler FactoryCommands => _factoryCommands;
    internal DungeonHandler Dungeons => _dungeons;
    internal CharacterProgressionHandler CharProgression => _charProgression;
    internal SquadAndEquipmentHandler SquadAndEquipment => _squadAndEquipment;
    internal DialogAndGuideHandler DialogAndGuide => _dialogAndGuide;
    internal StoryProgressionService Story => _story;
    internal QuestSyncService QuestSync => _questSync;

    Task ISessionEventDispatcher.ProcessInteractivePropertyChangedAsync(SessionContext ctx, string sceneName, ulong entityId, Dictionary<string, DynamicParameter> properties) =>
        _story.ProcessInteractivePropertyChangedAsync(ctx, sceneName, entityId, properties);

    Task ISessionEventDispatcher.EvaluateAndNotifyItemConditionsAsync(SessionContext ctx) =>
        EvaluateAndNotifyItemConditionsAsync(ctx.Stream, ctx.Interest, ctx.Ct);

    Task ISessionEventDispatcher.ApplyScriptEffectsAsync(SessionContext ctx, string sceneName, IEnumerable<int> activatedScripts, ScriptExecutionOutput? effects) =>
        _story.ApplyScriptEffectsAsync(ctx, sceneName, activatedScripts, effects);

    Task ISessionEventDispatcher.DispatchMissionUpdateNotificationsAsync(SessionContext ctx, MissionUpdateResult update, bool sendReplyAsNotify) =>
        _questSync.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify);

    Task ISessionEventDispatcher.SendEntityEnterAsync(SessionContext ctx, ScObjectEnterView enter, ulong sequence) =>
        SendEntityEnterAsync(ctx.Stream, ctx.Interest, enter, sequence, ctx.Ct);

    Task ISessionEventDispatcher.ResetAndPublishEntityAsync(SessionContext ctx, SceneData scene, ulong id, ulong sequence) =>
        ResetAndPublishEntityAsync(ctx.Stream, ctx.Interest, scene, id, sequence, ctx.Ct);

    Task ISessionEventDispatcher.TransitionToSceneForStoryAsync(SessionContext ctx, string targetScene, string? triggerMissionId) =>
        TransitionToSceneForStoryAsync(ctx.Stream, ctx.Interest, targetScene, triggerMissionId, ctx.Ct);

    Task ISessionEventDispatcher.TransitionToSceneForStoryWithSpawnAsync(SessionContext ctx, string sceneName, string? missionId, SceneSpawn spawn) =>
        TransitionToSceneForStoryWithSpawnAsync(ctx.Stream, ctx.Interest, sceneName, missionId, spawn, ctx.Ct);

    TableAssetsLoader IServerTransport.Tables => _tables;
    LevelDataLoader IServerTransport.LevelData => _levelData;
    ulong IServerTransport.NextSeqId() => Interlocked.Increment(ref _serverNotifySeqId);
    void IServerTransport.Log(string level, string source, string message) => OnLog?.Invoke(level, source, message);
    Task IServerTransport.SendPacketAsync<T>(Stream stream, CmdId cmdId, ulong seqId, T payload, CancellationToken ct) =>
        SendPacketAsync(stream, cmdId, seqId, payload, ct);
    Task IServerTransport.SendErrorCodeAsync(Stream stream, ErrCode code, string details, CancellationToken ct) =>
        SendErrorCodeAsync(stream, code, details, ct);

    internal IServerTransport Transport => this;

    internal SessionContext CreateContext(Stream stream, SceneInterestManager interest, CancellationToken ct, string endpoint = "") =>
        new(stream, interest, this, endpoint, ct);

    public event Action<string, string, string>? OnLog;
    public event Action<int>? OnPlayerCountChanged;
    public event Action<PacketSniffItem>? OnPacketSniffed;

    private int _activePlayers = 0;

    public bool IsRunning => _listener != null;

    public void Start(int port = 1337)
    {
        Stop();

        InitializeGameAssets();

        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, port);

        try
        {
            _listener.Start();
            OnLog?.Invoke("SUCCESS", "GameServer", $"TCP Server listening on 0.0.0.0:{port} (Protobuf Framing)");
            var listener = _listener;
            var token = _cts.Token;
            _listenTask = Task.Run(() => AcceptLoopAsync(listener, token));
            _timerTask = Task.Run(() => TimerDrainLoopAsync(token));
        }
        catch (Exception ex)
        {
            OnLog?.Invoke("ERROR", "GameServer", $"Failed to bind port {port}: {ex.Message}");
            throw;
        }
    }

    private void InitializeGameAssets(string? assetsRoot = null)
    {
        string root = assetsRoot ?? LevelDataLoader.ResolveAssetsRoot();
        try
        {
            _levelData.LoadFromAssets(root, (level, src, msg) => OnLog?.Invoke(level, src, msg));
            _tables.LoadFromAssets(root, (level, src, msg) => OnLog?.Invoke(level, src, msg));
#if !ALICIA_PUBLIC
            if (_diagnosticsEnabled)
                _diagnosticAssetHashes = Diagnostics.DiagnosticBundle.FingerprintAssets(root);
#endif
        }
        finally
        {
            Alicia.Core.Server.AssetFs.ReleaseBundle(root);
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Stop();
        _listener = null;
        _listenTask?.GetAwaiter().GetResult();
        _timerTask?.GetAwaiter().GetResult();
        Task[] clients;
        lock (_clientTasks)
            clients = [.. _clientTasks];
        Task.WhenAll(clients).GetAwaiter().GetResult();
        _checkpoints.Drain();
        _listenTask = _timerTask = null;
        _cts?.Dispose();
        _cts = null;
        _activePlayers = 0;
        OnPlayerCountChanged?.Invoke(0);
    }

    internal void QueueAutomaticCheckpoint(Stream stream, SceneInterestManager interest, string note)
    {
        if (stream is NetworkStream && interest.IsAuthenticated)
            _checkpoints.Queue(interest.Uid, note, message => OnLog?.Invoke("WARN", "Save", message));
    }

    private bool HasDueGameplayTimer(SceneInterestManager interest, long nowMs) =>
        ManualWorkQueue.IsDue(interest.Inventory.ManualWork, nowMs) ||
        FactoryManufacturing.IsDue(interest.Inventory, nowMs) ||
        FactoryTrading.IsDue(interest.Inventory, _tables, nowMs) ||
        interest.LevelScripts.Continuations.HasDue(interest.CurrentScene, nowMs) ||
        DungeonHandler.IsCrisisTimerDue(interest, nowMs) ||
        DungeonHandler.IsDangerTimerDue(interest, nowMs) ||
        _factorySync.IsFactoryTickDue(interest, nowMs);

    private async Task DrainGameplayTimersAsync(SessionContext ctx, bool deferSave = false)
    {
        await _story.DrainDueScriptContinuationsAsync(ctx);
        await ManualWorkQueue.SettleAsync(ctx, this);
        await FactoryManufacturing.UpdateAsync(ctx);
        await FactoryTrading.UpdateAsync(ctx);
        await _dungeons.UpdateCrisisAsync(ctx);
        await _dungeons.UpdateDangerAsync(ctx);
        if (_factorySync.IsFactoryTickDue(ctx.Interest, Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()))
            await _factorySync.AdvanceFactoryAsync(ctx, deferSave);
        await RewardWallet.SettleAsync(ctx);
    }

    private async Task TimerDrainLoopAsync(CancellationToken ct)
    {
        try
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));
            while (await timer.WaitForNextTickAsync(ct))
            {
                if (!IsRunning || Diagnostics.DiagnosticExecution.Current != null)
                    continue;

                long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                long monotonicNow = Environment.TickCount64;
                foreach (var (endpoint, session) in _sessions)
                {
                    var interest = session.Interest;
                    if (!interest.IsAuthenticated ||
                        (monotonicNow < interest.ProfileAutosave.NextSaveAt && !ShouldDrainGameplayTimers(interest, nowMs)))
                    {
                        continue;
                    }

                    await interest.CommandGate.WaitAsync(ct);
                    try
                    {
                        if (!IsRunning || !interest.IsAuthenticated)
                            continue;

                        if (ShouldDrainGameplayTimers(interest, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()))
                        {
                            var step = NewDiagnosticStep("timer");
                            await ExecuteCapturedAsync(interest, step, async () =>
                            {
                                await DrainGameplayTimersAsync(CreateContext(session.Stream, interest, ct, endpoint), deferSave: true);
                                return null;
                            });
                        }
                        long checkpointTime = Environment.TickCount64;
                        if (checkpointTime >= interest.ProfileAutosave.NextSaveAt)
                            _checkpoints.SaveIfDue(interest.Uid, interest.ProfileAutosave, checkpointTime, LogSaveWarning);
                    }
                    catch (Exception ex) when (ex is IOException or ObjectDisposedException)
                    {
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        OnLog?.Invoke("WARN", "ScriptTimer", $"Background timer drain failed for {endpoint}: {ex.Message}");
                    }
                    finally
                    {
                        interest.CommandGate.Release();
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private bool ShouldDrainGameplayTimers(SceneInterestManager interest, long nowMs) =>
        !interest.PendingTeleportOnSceneLoad && !interest.AwaitingInitialSceneLoad && HasDueGameplayTimer(interest, nowMs);

    private void InitializeProfileAutosave(SceneInterestManager interest) =>
        interest.ProfileAutosave = AutomaticSaveCheckpoints.StartSchedule(interest.Uid, Environment.TickCount64, LogSaveWarning);

    private void LogSaveWarning(string message) => OnLog?.Invoke("WARN", "Save", message);

    private async Task AcceptLoopAsync(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var client = await listener.AcceptTcpClientAsync(ct);
                var task = Task.Run(async () =>
                {
                    try { await HandleClientAsync(client, ct); }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
                });
                lock (_clientTasks)
                    _clientTasks.Add(task);
                _ = task.ContinueWith(completed =>
                {
                    lock (_clientTasks)
                        _clientTasks.Remove(completed);
                }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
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
        var interest = new SceneInterestManager { FullStreamingScene = SceneStreamingExperiment.ReadScene() };
        OnLog?.Invoke("SUCCESS", "Session", $"Client connected: {endpoint}");

        using var stream = client.GetStream();
        _sessions[endpoint] = (stream, interest);
        byte[] lenBuffer = new byte[3];

        try
        {
            while (!ct.IsCancellationRequested && client.Connected)
            {
                int read = await stream.ReadAtLeastAsync(lenBuffer, lenBuffer.Length, throwOnEndOfStream: false, ct);
                if (read == 0) break;
                if (read != lenBuffer.Length) throw new EndOfStreamException("Incomplete TCP frame prefix.");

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
                if (OnPacketSniffed != null)
                {
                    string hexSnippet = BitConverter.ToString(bodyBuf, 0, Math.Min(bodyBuf.Length, 16)).Replace("-", " ");
                    string detail = PacketDebugFormatter.FormatIncoming(cmdId, bodyBuf);
                    SniffPacket("IN", cmdId, CmdIdHelper.ResolveName("IN", cmdId), head.UpSeqId, bodyLen, hexSnippet, $"Received from {endpoint}", detail);
                }
                try
                {
                    await DispatchCommandAsync(stream, cmdId, bodyBuf, head, endpoint, interest, ct);
                }
                catch (Exception ex) when (ex is not OperationCanceledException && ex is not IOException)
                {
                    string cmdEnum = CmdIdHelper.ResolveName("IN", cmdId);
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
                bool saved;
                await interest.CommandGate.WaitAsync();
                try { saved = SaveAllPlayerState(interest); }
                finally
                {
                    interest.IsAuthenticated = false;
                    interest.CommandGate.Release();
                }
                OnLog?.Invoke(saved ? "INFO" : "ERROR", "Session",
                    saved ? $"Session closed & saved ({interest.Uid}): {endpoint}" : $"Session closed, failed to save state ({interest.Uid}): {endpoint}");
            }
            else
            {
                OnLog?.Invoke("INFO", "Session", $"Session closed (unauthenticated): {endpoint}");
            }
            _profileOwners.TryRemove(new KeyValuePair<string, SceneInterestManager>(
                Alicia.Core.Server.SaveBackupManager.SanitizeUid(interest.Uid), interest));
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
#if !ALICIA_PUBLIC
        if (_diagnosticsEnabled)
            Diagnostics.DiagnosticExecution.Current?.Step.OutgoingFramesBase64.Add(Convert.ToBase64String(frame));
#endif

        if (OnPacketSniffed == null)
            return;
        int bodyLen = frame.Length - 3;
        string hexSnippet = BitConverter.ToString(frame, 3, Math.Min(frame.Length - 3, 16)).Replace("-", " ");
        string detail = PacketDebugFormatter.FormatOutgoing((int)cmdId, payload);
        SniffPacket("OUT", (int)cmdId, CmdIdHelper.ResolveName("OUT", (int)cmdId), seqId, bodyLen, hexSnippet, $"Payload: {typeof(T).Name}", detail);
    }

    private Task SendErrorCodeAsync(Stream stream, ErrCode code, string details, CancellationToken ct) =>
        SendPacketAsync(stream, CmdId.ScNtfErrorCode, Transport.NextSeqId(), new ScNtfErrorCode
        {
            ErrorCode = (int)code,
            Details = details
        }, ct);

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
    public bool FlushPlayerState(string? targetUid = null)
    {
        string? safeTarget = string.IsNullOrWhiteSpace(targetUid)
            ? null
            : Alicia.Core.Server.SaveBackupManager.SanitizeUid(targetUid);
        bool saved = true;

        foreach (var (_, session) in _sessions)
        {
            var interest = session.Interest;
            if (safeTarget != null && !string.Equals(
                Alicia.Core.Server.SaveBackupManager.SanitizeUid(interest.Uid), safeTarget, StringComparison.OrdinalIgnoreCase))
                continue;

            interest.CommandGate.Wait();
            try
            {
                if (interest.IsAuthenticated && !SaveAllPlayerState(interest))
                {
                    saved = false;
                    OnLog?.Invoke("ERROR", "Save", $"Failed to flush player state for UID '{interest.Uid}'.");
                }
            }
            finally { interest.CommandGate.Release(); }
        }
        return saved;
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
        string result;
        lock (Alicia.Core.Server.SaveArchive.Gate(Alicia.Core.Server.SaveBackupManager.GetSaveDir(uid)))
        {
            result = Alicia.Core.Server.SaveBackupManager.RestoreBackup(uid, slotName, domains => PlayerSaveManager.ReadProfile(domains));
            if (!result.StartsWith("ERROR:", StringComparison.Ordinal))
                PlayerSaveManager.CancelPassiveSave(uid);
        }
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

            if (!PlayerSaveManager.TryLoadProfile(interest.Uid, out var loaded, out string? loadError))
            {
                OnLog?.Invoke("ERROR", "Save", $"Failed to load restored backup '{slotName}' for UID '{interest.Uid}' ({endpoint}): {loadError}");
                return $"ERROR: Backup '{slotName}' restored on disk, but failed to load save data for {endpoint}: {loadError}";
            }

            interest.LoadSaves(interest.Uid, loaded!.World, loaded.Inventory, loaded.Missions, loaded.LevelScripts, _tables, loaded.Wallet, loaded.Bitsets, loaded.Mail);
            ValleyTreatment.Reconcile(interest, _tables);
            bool depotChanged = interest.Inventory.ReconcileStorageRewards(_tables);
            depotChanged |= interest.Inventory.ReconcileGemItemTemplates(_tables);
            if (!RewardWallet.Settle(interest) && depotChanged)
                PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            interest.Dungeons = loaded.Dungeons;
            interest.FactoryFrame = null;
            InitializeProfileAutosave(interest);
            interest.PendingTeleportOnSceneLoad = true;
            interest.AwaitingInitialSceneLoad = true;
            _factorySync.ClearFactoryReceipts(interest);
#if !ALICIA_PUBLIC
            if (_diagnosticsEnabled)
                interest.Recorder.Discontinue("External save restore; a new replay checkpoint starts after this boundary.");
#endif
            reloadedSessions++;

            try
            {
                var stream = session.Stream;
                long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
                await SendPacketAsync(stream, CmdId.ScItemBagSync, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Inventory.BuildFullBagSync(_tables), ct);
                await SendPacketAsync(stream, CmdId.ScSyncCharBagInfo, Interlocked.Increment(ref _serverNotifySeqId),
                    _charProgression.BuildCharBagSyncPacket(interest, now), ct);
                await SendPacketAsync(stream, CmdId.ScSyncWallet, Interlocked.Increment(ref _serverNotifySeqId),
                    RewardWallet.BuildSync(interest.Wallet), ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllBloc, Interlocked.Increment(ref _serverNotifySeqId),
                    ExchangeHandler.BuildShopSync(_tables, interest.Wallet, interest.ManualWorldDays, interest.Missions), ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllBitset, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Bitsets.BuildSyncPacket(), ct);
                await SendPacketAsync(stream, CmdId.ScSyncWikiPin, Interlocked.Increment(ref _serverNotifySeqId),
                    WikiPinHandler.BuildSync(interest), ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllMail, Interlocked.Increment(ref _serverNotifySeqId),
                    interest.Mail.BuildSyncPacket(), ct);
                await SendPacketAsync(stream, CmdId.ScSyncAllRoleScene, Interlocked.Increment(ref _serverNotifySeqId),
                    BuildRoleSceneSync(interest), ct);
                await SendPacketAsync(stream, CmdId.ScSceneMapMarkSync, Interlocked.Increment(ref _serverNotifySeqId),
                    BuildMapMarkSyncPacket(interest), ct);
                await SendPacketAsync(stream, CmdId.ScSyncFullDungeonStatus, Interlocked.Increment(ref _serverNotifySeqId),
                    _dungeons.BuildDungeonStatus(interest), ct);
                var (factoryContext, regionNodes) = _factorySync.BuildFactorySyncPackets(interest);
                await SendPacketAsync(stream, CmdId.ScFactorySyncContext, Interlocked.Increment(ref _serverNotifySeqId),
                    factoryContext, ct);
                foreach (var nodes in regionNodes)
                    await SendPacketAsync(stream, CmdId.ScFactorySyncRegionNodes, Interlocked.Increment(ref _serverNotifySeqId), nodes, ct);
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
