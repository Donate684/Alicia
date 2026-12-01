using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Explicit transport and asset-access contract used by command handlers and domain services
/// instead of depending directly on GameServer internals.
/// </summary>
public interface IServerTransport
{
    TableAssetsLoader Tables { get; }
    LevelDataLoader LevelData { get; }
    ulong NextSeqId();
    void Log(string level, string source, string message);
    Task SendPacketAsync<T>(Stream stream, CmdId cmdId, ulong seqId, T payload, CancellationToken ct) where T : class;
    Task SendErrorCodeAsync(Stream stream, ErrCode code, string details, CancellationToken ct);
}

/// <summary>
/// Per-command session context binding the active stream, player state, cancellation token, and transport.
/// </summary>
public sealed class SessionContext(
    Stream stream,
    SceneInterestManager interest,
    IServerTransport transport,
    string endpoint = "",
    CancellationToken ct = default)
{
    public Stream Stream { get; } = stream;
    public SceneInterestManager Interest { get; } = interest;
    public CancellationToken Ct { get; } = ct;
    public IServerTransport Transport { get; } = transport;
    public string Endpoint { get; } = endpoint;

    public TableAssetsLoader Tables => Transport.Tables;
    public LevelDataLoader LevelData => Transport.LevelData;

    public ulong NextSeqId() => Transport.NextSeqId();
    public void Log(string level, string source, string message) => Transport.Log(level, source, message);

    public Task SendAsync<T>(CmdId cmdId, ulong seqId, T payload) where T : class =>
        Transport.SendPacketAsync(Stream, cmdId, seqId, payload, Ct);

    public Task NotifyAsync<T>(CmdId cmdId, T payload) where T : class =>
        Transport.SendPacketAsync(Stream, cmdId, NextSeqId(), payload, Ct);

    public Task SendErrorAsync(ErrCode code, string details) =>
        Transport.SendErrorCodeAsync(Stream, code, details, Ct);

    public static RoleBaseInfo BuildRoleBaseInfo(SceneInterestManager interest) => new()
    {
        LeaderCharId = interest.LeaderObjId,
        LeaderPosition = new Vector(interest.Position.X, interest.Position.Y, interest.Position.Z),
        LeaderRotation = new Vector(interest.Rotation.X, interest.Rotation.Y, interest.Rotation.Z),
        SceneName = interest.CurrentScene,
        ServerTs = (ulong)Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds()
    };
}

/// <summary>
/// Cross-domain event dispatch contract allowing world, factory, combat and dungeon handlers
/// to trigger mission/script/entity updates without coupling to GameServer.
/// </summary>
public interface ISessionEventDispatcher
{
    Task ProcessInteractivePropertyChangedAsync(SessionContext ctx, string sceneName, ulong entityId, Dictionary<string, DynamicParameter> properties);
    Task EvaluateAndNotifyItemConditionsAsync(SessionContext ctx);
    Task ApplyScriptEffectsAsync(SessionContext ctx, string sceneName, IEnumerable<int> activatedScripts, ScriptExecutionOutput? effects);
    Task DispatchMissionUpdateNotificationsAsync(SessionContext ctx, MissionUpdateResult update, bool sendReplyAsNotify);
    Task SendEntityEnterAsync(SessionContext ctx, ScObjectEnterView enter, ulong sequence);
    Task ResetAndPublishEntityAsync(SessionContext ctx, SceneData scene, ulong id, ulong sequence);
    Task TransitionToSceneForStoryAsync(SessionContext ctx, string targetScene, string? triggerMissionId);
    Task TransitionToSceneForStoryWithSpawnAsync(SessionContext ctx, string sceneName, string? missionId, SceneSpawn spawn);
}
