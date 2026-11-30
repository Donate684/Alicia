using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    public SemaphoreSlim CommandGate { get; } = new(1, 1);
    public DiagnosticRecorder Recorder { get; } = new();

    public DiagnosticCheckpoint CaptureDiagnosticCheckpoint()
    {
        var checkpoint = new DiagnosticCheckpoint
        {
            FactoryFrame = Inventory.FactoryNodes.Any(n => n.Machine != null || n.Belt != null) ? FactoryFrame : null,
            World = ExportWorldSave(), Inventory = ExportInventorySave(), Missions = Missions.ExportSave(),
            Dungeons = Dungeons.ActiveRun != null || Dungeons.PassedDungeonIds.Count > 0 ? Dungeons : null,
            Scripts = LevelScripts.ExportSave(), Wallet = Wallet, Bitsets = Bitsets.ExportSave(), Mail = Mail.ExportSave(),
            Visible = _visible.ToDictionary(x => x.Key, x => new VisibleReplayEntity(x.Value.EntityType, x.Value.Position)),
            CharStates = CharStates.ToDictionary(x => x.Key, x => new ReplayCharState(x.Value.Hp, x.Value.Sp, x.Value.IsDead)),
            AcceptedGuides = [.. AcceptedGuideGroups], MapMarks = new(DynamicMapMarks), TrackPoint = TrackPointMarkInstId,
            NextDynamicId = _nextDynamicEntityId, LastSweep = _lastSweepPos, HasSwept = _hasSwept,
            PendingTeleport = PendingTeleportOnSceneLoad, LeaderId = LeaderObjId, SceneId = CurrentSceneId,
            Authenticated = IsAuthenticated
        };
        Missions.CaptureDiagnosticRuntime(checkpoint);
        LevelScripts.CaptureDiagnosticRuntime(checkpoint);
        return DiagnosticJson.Clone(checkpoint);
    }

    public void RestoreDiagnosticCheckpoint(string uid, DiagnosticCheckpoint source, TableAssetsLoader tables)
    {
        var c = DiagnosticJson.Clone(source);
        LoadSaves(uid, c.World, c.Inventory, c.Missions, c.Scripts, tables, c.Wallet, c.Bitsets, c.Mail);
        FactoryFrame = c.FactoryFrame;
        Dungeons = c.Dungeons ?? new();
        CurrentSceneId = c.SceneId;
        _visible.Clear();
        foreach (var (id, v) in c.Visible) _visible[id] = (v.EntityType, v.Position);
        CharStates.Clear();
        foreach (var (id, v) in c.CharStates) CharStates[id] = (v.Hp, v.Sp, v.IsDead);
        AcceptedGuideGroups.Clear(); AcceptedGuideGroups.UnionWith(c.AcceptedGuides);
        DynamicMapMarks.Clear(); foreach (var (id, mark) in c.MapMarks) DynamicMapMarks[id] = mark;
        TrackPointMarkInstId = c.TrackPoint;
        _nextDynamicEntityId = c.NextDynamicId; _lastSweepPos = c.LastSweep; _hasSwept = c.HasSwept;
        PendingTeleportOnSceneLoad = c.PendingTeleport; LeaderObjId = c.LeaderId; IsAuthenticated = c.Authenticated;
        Missions.RestoreDiagnosticRuntime(c);
        LevelScripts.RestoreDiagnosticRuntime(c);
        BindMissionCatalog(tables.Missions);
    }
}
