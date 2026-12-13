using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed record NpcVisibilityDecision(long Sequence, string Scene, ulong Id, bool RequestedVisible,
    string Source, string Outcome, string Eligibility)
{
    public int EntityType { get; init; }
}

public sealed partial class SceneInterestManager : ISceneVisibilityHost
{
    private readonly Dictionary<ulong, Dictionary<string, DynamicParameter>> _interactiveProps = [];
    private readonly Dictionary<string, Dictionary<ulong, Dictionary<string, DynamicParameter>>> _savedInteractivePropsByScene =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, Dictionary<string, DynamicParameter>>> _interactiveDefaultsByScene =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Dictionary<ulong, HashSet<string>>> _persistentInteractiveKeys =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<Dictionary<string, DynamicParameter>, HashSet<string>>
        _propertySnapshotKeys = new();
    private MissionConfigLoader? _activeMissionCatalog;

    public CharacterRosterState Roster { get; } = new();
    public EntityVisibilityTracker Visibility { get; }

    public SceneInterestManager() => Visibility = new(this);

    public string Uid { get; set; } = "default";
    public string CurrentScene { get; private set; } = "map01_dg003";
    public ulong CurrentSceneId { get; private set; } = 11;
    internal string? FullStreamingScene { get; set; }
    bool ISceneVisibilityHost.StreamsWholeScene => StreamsWholeScene;
    internal bool StreamsWholeScene => FullStreamingScene == SceneStreamingExperiment.AllScenes || CurrentScene == FullStreamingScene;
    public bool PendingTeleportOnSceneLoad { get; set; }
    internal bool AwaitingInitialSceneLoad { get; set; }
    internal long NextPositionCheckpointAt { get; set; }
    internal AutomaticSaveCheckpoints.Schedule ProfileAutosave { get; set; } = new();
    public Vector Position { get; set; } = new(825.11f, 14.602f, 421.61f);
    public Vector Rotation { get; set; } = new(0.0f, -101.1418f, 0.0f);

    public MissionManager Missions { get; } = new();
    public DungeonSaveState Dungeons { get; set; } = new();
    public LevelScriptManager LevelScripts { get; } = new();
    public InventoryManager Inventory { get; } = new();
    internal FactoryStatistics FactoryStatistics { get; } = new();
    public WalletSaveState Wallet { get; private set; } = new();
    public BitsetManager Bitsets { get; } = new();
    public HashSet<string> UnlockedSceneAreas { get; } = new(StringComparer.Ordinal);
    public MailManager Mail { get; } = new();

    public bool IsAuthenticated { get; set; }
    public int RoleLevel { get; set; } = 1;
    public int RoleExp { get; set; }
    public int LastCampId { get; set; }
    public int RevivalMode { get; set; }
    public string CheckpointScene { get; set; } = string.Empty;
    public Vector CheckpointPos { get; set; } = new();
    internal (string SceneName, Vector Position, int PointType)? RepatriatePoint { get; set; }
    public HashSet<string> AcceptedGuideGroups { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, SceneMapMark> DynamicMapMarks { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, SceneMapMark>? PublishedSideMissionMapMarks { get; set; }
    internal Dictionary<string, SceneMapMark> PublishedSurveyMapMarks { get; set; } = [];
    public string TrackPointMarkInstId { get; set; } = string.Empty;

    // Roster forwarding surface preserved for existing session handlers and tests.
    public ulong LeaderObjId { get => Roster.LeaderObjId; set => Roster.LeaderObjId = value; }
    public int CurrTeamIndex { get => Roster.CurrTeamIndex; set => Roster.CurrTeamIndex = value; }
    public List<string> OwnedChars => Roster.OwnedChars;
    public List<string> TeamChars => Roster.TeamChars;
    public Dictionary<ulong, (double Hp, float Sp, bool IsDead)> CharStates => Roster.CharStates;
    public List<SavedTeam> Teams => Roster.Teams;
    public Dictionary<string, SavedCharProfile> CharProfiles => Roster.CharProfiles;

    // Visibility forwarding surface preserved for existing session handlers and tests.
    public List<string> PopulationIssues => Visibility.PopulationIssues;
    internal GroundLoot GroundLoot { get; } = new();
    public IReadOnlyDictionary<ulong, string> ReconstructedEntityDemands => Visibility.ReconstructedEntityDemands;
    public IReadOnlyDictionary<ulong, string> QuestEntityDemands => Visibility.QuestEntityDemands;
    public IReadOnlyList<NpcVisibilityDecision> EntityVisibilityDecisions => Visibility.EntityVisibilityDecisions;
    public IReadOnlyList<NpcVisibilityDecision> NpcVisibilityDecisions => Visibility.NpcVisibilityDecisions;

    public void ResetToPrologue(TableAssetsLoader tables)
    {
        UnlockedSceneAreas.Clear();
        Dungeons = new();
        CurrentScene = "map01_dg003";
        ulong sid = tables.GetSceneId("map01_dg003");
        CurrentSceneId = sid != 0 ? sid : 11;
        Position = new Vector(825.11f, 14.602f, 421.61f);
        Rotation = new Vector(0.0f, -101.1418f, 0.0f);
        LastCampId = 0;
        RevivalMode = 0;
        CheckpointScene = string.Empty;
        CheckpointPos = new Vector();
        RepatriatePoint = null;
        Roster.ResetToPrologue(Inventory, tables);
        Visibility.ClearAll(clearHiddenAndTransforms: true);
        GroundLoot.Load(null);
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
        _interactiveDefaultsByScene.Clear();
        _persistentInteractiveKeys.Clear();
        AcceptedGuideGroups.Clear();
        LevelScripts.ResetAll();
        Missions.ResetToStarter(tables.Missions);
    }

    public void ResetToFreeroam(TableAssetsLoader tables)
    {
        Dungeons = new();
        CurrentScene = "map01_lv001";
        ulong sid = tables.GetSceneId("map01_lv001");
        CurrentSceneId = sid != 0 ? sid : 21;
        Position = new Vector(469.0f, 107.11f, 217.83f);
        Rotation = new Vector(0.0f, 0.0f, 0.0f);
        RepatriatePoint = null;
        Roster.ResetToFreeroam(Inventory, tables);
        Visibility.ClearAll(clearHiddenAndTransforms: true);
        GroundLoot.Load(null);
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
        _interactiveDefaultsByScene.Clear();
        _persistentInteractiveKeys.Clear();
    }

    public void TransitionToScene(string sceneName, ulong sceneId, Vector position, Vector rotation,
        IEnumerable<string>? teamOverride = null)
    {
        SyncCurrentInteractivePropsToSaved();
        Visibility.OnTransitionScene(sceneName);
        GroundLoot.ClearViews();
        LevelScripts.Continuations.CancelOtherScenes(sceneName);
        CurrentScene = sceneName;
        CurrentSceneId = sceneId != 0 ? sceneId : CurrentSceneId;
        Position = position;
        Rotation = rotation;
        NextPositionCheckpointAt = 0;
        PendingTeleportOnSceneLoad = true;
        RepatriatePoint = null;
        _interactiveProps.Clear();
        RestoreInteractivePropsForScene(sceneName);

        if (teamOverride != null)
            Roster.ApplyTeamOverride(teamOverride);
    }

    public void BindMissionCatalog(MissionConfigLoader catalog)
    {
        _activeMissionCatalog = catalog;
        LevelScripts.BindDialogQuestOwnership(catalog);
        LevelScripts.StateContext = new ScriptStateContext
        {
            PlayerPosition = () => Position,
            SquadAllDead = Roster.AreActiveSquadAllDead,
            QuestState = id => Missions.GetScriptQuestState(id, catalog),
            MissionState = Missions.GetScriptMissionState,
            GetScriptPropertyBool = (scriptId, key) =>
                LevelScripts.GetProperty(CurrentScene, scriptId, key) is { } prop
                    ? LevelScriptManager.IsBoolTrue(prop)
                    : false,
            GetEntityInt = (id, key) => TryGetInteractiveInt(id, key, out long value) ? value : null,
            EntityExists = id => IsEntityVisible(id) && !IsEntityDead(id),
            EntityIsDead = IsEntityDead
        };
    }

    public (List<SceneMonster> Monsters, List<SceneInteractive> Interactives, List<SceneNpc> Npcs) InitializeScene(
        SceneData? scene, string sceneName, ulong sceneId, Vector spawnPos, Vector spawnRot, bool resetDead = true)
    {
        GroundLoot.ClearViews();
        if (resetDead) SyncCurrentInteractivePropsToSaved();
        Visibility.SwitchEntityScene(sceneName);
        CurrentScene = sceneName;
        CurrentSceneId = sceneId;
        Position = spawnPos;
        Rotation = spawnRot;
        if (resetDead)
        {
            _interactiveProps.Clear();
            RestoreInteractivePropsForScene(sceneName);
        }
        return Visibility.InitializeVisibleScene(scene, sceneName, spawnPos, resetDead);
    }

    public (ScObjectEnterView? EnterView, ScObjectLeaveView? LeaveView) UpdatePosition(
        SceneData? scene, Vector newPos, Vector? newRot)
    {
        Position = newPos;
        if (newRot != null)
            Rotation = newRot;
        return Visibility.UpdatePosition(scene, newPos);
    }

    // Roster delegations
    public void EnsureCharProfilesAndTeams(TableAssetsLoader tables) => Roster.EnsureCharProfilesAndTeams(Inventory, tables);
    internal void EnsureOwnedCharProfile(TableAssetsLoader tables, string tpl, ulong objId, long now) => Roster.EnsureOwnedCharProfile(Inventory, tables, tpl, objId, now);
    public void SyncActiveTeamFromTeams() => Roster.SyncActiveTeamFromTeams();
    public SavedCharProfile? GetCharProfileByObjId(ulong objId) => Roster.GetCharProfileByObjId(objId);
    public bool IsCharInActiveTeam(ulong objId) => Roster.IsCharInActiveTeam(objId);
    public string? GetCharTemplateByObjId(ulong objId) => Roster.GetCharTemplateByObjId(objId);
    public double GetCharMaxHp(ulong objId, TableAssetsLoader tables) => Roster.GetCharMaxHp(objId, tables);
    public void SyncCharStateToProfile(ulong objId) => Roster.SyncCharStateToProfile(objId);

    // Visibility delegations
    public LvEntityBase? FindSceneEntity(SceneData? scene, ulong id) => Visibility.FindSceneEntity(scene, id);
    public string GetEntityVisibilityReason(LvEntityBase entity) => Visibility.GetEntityVisibilityReason(entity);
    public void MarkEntityKilled(ulong id) => Visibility.MarkEntityKilled(id);
    public ulong AllocateDynamicEntityId(ulong requestedId) => Visibility.AllocateDynamicEntityId(requestedId);
    public bool IsEntityRevealed(ulong id) => Visibility.IsEntityRevealed(id);
    public bool IsEntityVisible(ulong id) => Visibility.IsEntityVisible(id);
    public bool IsEntityDead(ulong id) => Visibility.IsEntityDead(id);
    public void ForgetStreamedEntity(ulong id) => Visibility.ForgetStreamedEntity(id);
    public void MarkEntitiesRevealed(IEnumerable<ulong> entityIds) => Visibility.MarkEntitiesRevealed(entityIds);
    public bool ResetSceneEntity(SceneData? scene, ulong id) => Visibility.ResetSceneEntity(scene, id);
    public ScObjectEnterView? RevealEntities(SceneData? scene, IEnumerable<ulong> entityIds) => Visibility.RevealEntities(scene, entityIds);
    public ScObjectLeaveView? HideEntities(IEnumerable<ulong> entityIds) => Visibility.HideEntities(entityIds);
    public List<MoveObjectMoveInfo> ApplyNpcTransforms(SceneData? scene, IReadOnlyDictionary<ulong, NpcTransform> transforms) => Visibility.ApplyNpcTransforms(scene, transforms);
    public List<MoveObjectMoveInfo> GetStreamedNpcTransformMoves(IEnumerable<ulong> ids) => Visibility.GetStreamedNpcTransformMoves(ids);
    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshPopulation(SceneData scene, ReconstructedPopulation population, MissionConfigLoader catalog, bool stream) => Visibility.RefreshPopulation(scene, population, catalog, stream);
    public (ScObjectEnterView? Enter, ScObjectLeaveView? Leave) RefreshQuestDemands(SceneData scene, IReadOnlyDictionary<ulong, string> demands, bool stream) => Visibility.RefreshQuestDemands(scene, demands, stream);
    public ScObjectLeaveView? InvalidateRevivalInteractives(SceneData? scene) => Visibility.InvalidateRevivalInteractives(scene);
    public void RecordNpcVisibilityDecision(SceneData? scene, IEnumerable<ulong> ids, bool show, string source, ScObjectEnterView? enter = null, ScObjectLeaveView? leave = null) =>
        Visibility.RecordNpcVisibilityDecision(scene, ids, show, source, enter, leave);

    IEnumerable<LvInteractive> ISceneVisibilityHost.EnumerateSceneInteractives(SceneData scene) => EnumerateSceneInteractives(scene);
    IEnumerable<ulong> ISceneVisibilityHost.EnumerateTravelPoleActors(SceneData scene) =>
        Inventory.FactoryNodes.Where(node =>
                string.Equals(node.SceneName, scene.SceneId, StringComparison.OrdinalIgnoreCase) &&
                node.InteractiveTemplateId is ("int_fac_travel_pole_1" or "int_fac_travel_pole_2") &&
                node.InteractiveObjectId != 0 && node.WorldPosition != null)
            .Select(node => node.InteractiveObjectId);
    bool ISceneVisibilityHost.IsCollectedSceneObject(ulong id) => Collectibles.Contains(CurrentScene, id);
    IEnumerable<ulong> ISceneVisibilityHost.EnumerateTrackedMissionAreas(SceneData scene) =>
        _activeMissionCatalog == null ? [] :
        Missions.GetRequiredTrackingEntityIds(_activeMissionCatalog, CurrentScene, scene)
            .Where(id => scene.InteractivesById.TryGetValue(id, out var actor) &&
                actor.EntityDataIdKey is "int_mission_area_box" or "int_mission_area_sphere");
    bool ISceneVisibilityHost.IsQuestLockBarrierCleared(LvInteractive item, MissionConfigLoader? catalog) => IsQuestLockBarrierCleared(item, catalog);
    void ISceneVisibilityHost.PrepareInteractiveProperties(LvInteractive item) => MergeDefaultInteractiveProperties(item);
    Dictionary<string, DynamicParameter> ISceneVisibilityHost.BuildInteractiveProperties(LvInteractive item) =>
        _interactiveProps.TryGetValue(item.LevelLogicId, out var props)
            ? new Dictionary<string, DynamicParameter>(props)
            : LevelScriptManager.ConvertProperties(item.Properties);
}
