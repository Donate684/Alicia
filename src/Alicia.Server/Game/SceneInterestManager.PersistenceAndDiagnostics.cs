using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    public SemaphoreSlim CommandGate { get; } = new(1, 1);
#if !ALICIA_PUBLIC
    public DiagnosticRecorder Recorder { get; } = new();
#endif
    internal long ManualWorldDays { get; set; }
    internal Guid LastWorldDayRequest { get; set; }
    internal SceneCollectibles Collectibles { get; } = new();
    internal Dictionary<int, string> WikiPins { get; set; } = [];

    public void LoadSaves(
        string uid,
        WorldSaveState world,
        InventorySaveState inv,
        MissionsSaveState missions,
        LevelScriptSaveState levelScripts,
        TableAssetsLoader tables,
        WalletSaveState? wallet = null,
        BitsetSaveState? bitsets = null,
        MailSaveState? mail = null)
    {
        Uid = uid;
        NextPositionCheckpointAt = 0;
        UnlockedSceneAreas.Clear();
        UnlockedSceneAreas.UnionWith(world.UnlockedSceneAreas ?? []);
        Dungeons = new();
        CurrentScene = string.IsNullOrWhiteSpace(world.SceneName) ? "map01_dg003" : world.SceneName;
        ulong resolvedId = tables.GetSceneId(CurrentScene);
        CurrentSceneId = resolvedId != 0 ? resolvedId : (CurrentScene == "map01_dg003" ? 11UL : 21UL);
        Position = new Vector(world.PosX, world.PosY, world.PosZ);
        Rotation = new Vector(world.RotX, world.RotY, world.RotZ);

        ManualWorldDays = world.ManualWorldDays;
        LastWorldDayRequest = world.LastWorldDayRequest;
        LastCampId = world.LastCampId;
        RoleLevel = Math.Clamp(world.RoleLevel, 1, 100);
        RoleExp = Math.Max(0, world.RoleExp);
        RevivalMode = world.RevivalMode;
        CheckpointScene = world.CheckpointScene ?? string.Empty;
        CheckpointPos = new Vector(world.CheckpointX, world.CheckpointY, world.CheckpointZ);

        Roster.LoadFromSave(world, CurrentScene);
        Visibility.LoadFromSave(world);
        GroundLoot.Load(world.GroundLoot);
        Collectibles.Load(world.SceneCollectibles);
        WikiPins = world.WikiPins == null ? [] : new(world.WikiPins);
        LoadSavedInteractiveProperties(world);

        Inventory.LoadFromSave(inv, tables);
        Inventory.EnsureBagSlots(SceneCollectibles.BagCapacityForLevel(tables, Collectibles.EtherLevel));
        Visibility.RecoverFactoryActors(Inventory.FactoryNodes);
        Wallet = wallet ?? new WalletSaveState();
        Bitsets.LoadFromSave(bitsets ?? new BitsetSaveState());
        if (CurrentSceneId > 0)
            Bitsets.Set((int)Alicia.Core.Network.BitsetType.LevelHaveBeen, [(uint)CurrentSceneId]);
        Mail.LoadFromSave(mail ?? new MailSaveState());

        EnsureCharProfilesAndTeams(tables);
        Missions.LoadFromSave(missions, tables.Missions);
        LevelScripts.LoadFromSave(levelScripts);
    }

    public WorldSaveState ExportWorldSave() => ExportWorldSave(includeDefaults: false);

    private WorldSaveState ExportWorldSave(bool includeDefaults)
    {
        var world = new WorldSaveState
        {
            UnlockedSceneAreas = UnlockedSceneAreas.Count == 0 ? null : new(UnlockedSceneAreas, StringComparer.Ordinal),
            ManualWorldDays = ManualWorldDays,
            LastWorldDayRequest = LastWorldDayRequest,
            SceneName = CurrentScene,
            RoleLevel = RoleLevel,
            RoleExp = RoleExp,
            PosX = Position.X,
            PosY = Position.Y,
            PosZ = Position.Z,
            RotX = Rotation.X,
            RotY = Rotation.Y,
            RotZ = Rotation.Z,
            OwnedChars = [.. OwnedChars],
            TeamChars = [.. TeamChars],
            LastCampId = LastCampId,
            RevivalMode = RevivalMode,
            CheckpointScene = CheckpointScene,
            CheckpointX = CheckpointPos.X,
            CheckpointY = CheckpointPos.Y,
            CheckpointZ = CheckpointPos.Z,
            CurrTeamIndex = CurrTeamIndex,
            Teams = [.. Teams],
            CharProfiles = new Dictionary<string, SavedCharProfile>(CharProfiles, StringComparer.OrdinalIgnoreCase),
            InteractivePropertiesByScene = ExportInteractivePropertiesByScene(includeDefaults),
            GroundLoot = GroundLoot.Export(),
            SceneCollectibles = Collectibles.Export(),
            WikiPins = WikiPins.Count == 0 ? null : new(WikiPins)
        };
        Visibility.PopulateWorldSave(world);
        return world;
    }

    public InventorySaveState ExportInventorySave() => Inventory.ExportSave();

    public DiagnosticCheckpoint CaptureDiagnosticCheckpoint() => DiagnosticJson.Clone(BuildDiagnosticCheckpoint());

    // This view may contain live objects. The recorder serializes it immediately
    // under the session command gate and retains only the resulting JSON.
    internal DiagnosticCheckpoint BuildDiagnosticCheckpoint()
    {
        var checkpoint = new DiagnosticCheckpoint
        {
            FullStreamingScene = FullStreamingScene,
            FactoryFrame = Inventory.FactoryNodes.Count > 0 ? FactoryFrame : null,
            World = ExportWorldSave(includeDefaults: true), Inventory = ExportInventorySave(), Missions = Missions.ExportSave(),
            Dungeons = Dungeons.ActiveRun != null || Dungeons.PassedDungeonIds.Count > 0 ? Dungeons : null,
            Scripts = LevelScripts.ExportSave(), Wallet = Wallet, Bitsets = Bitsets.ExportSave(), Mail = Mail.ExportSave(),
            Visible = Visibility.ExportVisibleForReplay(),
            CharStates = CharStates.ToDictionary(x => x.Key, x => new ReplayCharState(x.Value.Hp, x.Value.Sp, x.Value.IsDead)),
            AcceptedGuides = [.. AcceptedGuideGroups], MapMarks = new(DynamicMapMarks), TrackPoint = TrackPointMarkInstId,
            PublishedSideMissionMapMarks = PublishedSideMissionMapMarks,
            PublishedSurveyMapMarks = PublishedSurveyMapMarks.Count > 0 ? PublishedSurveyMapMarks : null,
            NextDynamicId = Visibility.NextDynamicEntityId, LastSweep = Visibility.LastSweepPos, HasSwept = Visibility.HasSwept,
            PendingTeleport = PendingTeleportOnSceneLoad, AwaitingInitialSceneLoad = AwaitingInitialSceneLoad,
            LeaderId = LeaderObjId, SceneId = CurrentSceneId,
            Authenticated = IsAuthenticated
        };
        Missions.CaptureDiagnosticRuntime(checkpoint);
        LevelScripts.CaptureDiagnosticRuntime(checkpoint);
        Visibility.CaptureEnemyDropView(checkpoint);
        Visibility.CaptureTemporaryInteractives(checkpoint);
        checkpoint.GroundLootViews = GroundLoot.ExportViews();
        return checkpoint;
    }

    public void RestoreDiagnosticCheckpoint(string uid, DiagnosticCheckpoint source, TableAssetsLoader tables)
    {
        var c = DiagnosticJson.Clone(source);
        FullStreamingScene = c.FullStreamingScene;
        LoadSaves(uid, c.World, c.Inventory, c.Missions, c.Scripts, tables, c.Wallet, c.Bitsets, c.Mail);
        FactoryFrame = c.FactoryFrame;
        Dungeons = c.Dungeons ?? new();
        CurrentSceneId = c.SceneId;
        Visibility.RestoreFromCheckpoint(c);
        GroundLoot.RestoreViews(c.GroundLootViews);
        CharStates.Clear();
        foreach (var (id, v) in c.CharStates) CharStates[id] = (v.Hp, v.Sp, v.IsDead);
        AcceptedGuideGroups.Clear(); AcceptedGuideGroups.UnionWith(c.AcceptedGuides);
        DynamicMapMarks.Clear(); foreach (var (id, mark) in c.MapMarks) DynamicMapMarks[id] = mark;
        PublishedSideMissionMapMarks = c.PublishedSideMissionMapMarks;
        PublishedSurveyMapMarks = c.PublishedSurveyMapMarks ?? [];
        TrackPointMarkInstId = c.TrackPoint;
        PendingTeleportOnSceneLoad = c.PendingTeleport; LeaderObjId = c.LeaderId; IsAuthenticated = c.Authenticated;
        AwaitingInitialSceneLoad = c.AwaitingInitialSceneLoad;
        Missions.RestoreDiagnosticRuntime(c);
        LevelScripts.RestoreDiagnosticRuntime(c);
        BindMissionCatalog(tables.Missions);
    }

    private void LoadSavedInteractiveProperties(WorldSaveState world)
    {
        _savedInteractivePropsByScene.Clear();
        _interactiveDefaultsByScene.Clear();
        _persistentInteractiveKeys.Clear();
        _interactiveProps.Clear();
        foreach (var (scene, entityMap) in world.InteractivePropertiesByScene)
        {
            var sceneDict = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
            foreach (var (eid, propMap) in entityMap)
            {
                if (propMap.Count == 0) continue;
                sceneDict[eid] = propMap.ToDictionary(kv => kv.Key, kv => kv.Value.ToDynamic(), StringComparer.Ordinal);
                GetPersistentKeys(scene, eid).UnionWith(propMap.Keys);
            }
            if (sceneDict.Count > 0)
                _savedInteractivePropsByScene[scene] = sceneDict;
        }
        RestoreInteractivePropsForScene(CurrentScene);
    }

    private void SyncCurrentInteractivePropsToSaved()
    {
        if (string.IsNullOrWhiteSpace(CurrentScene))
            return;

        if (_interactiveProps.Count == 0)
        {
            _savedInteractivePropsByScene.Remove(CurrentScene);
            return;
        }

        _savedInteractivePropsByScene[CurrentScene] = _interactiveProps.ToDictionary(
            entity => entity.Key,
            entity => entity.Value.ToDictionary(kv => kv.Key,
                kv => SavedDynamicParam.FromDynamic(kv.Value).ToDynamic(), StringComparer.Ordinal));
    }

    private void RestoreInteractivePropsForScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || !_savedInteractivePropsByScene.TryGetValue(sceneName, out var sceneDict))
            return;

        foreach (var (eid, props) in sceneDict)
            _interactiveProps[eid] = props.Where(kv => !PuzzleRiftStartup.IsLocalSwitchState(sceneName, eid, kv.Key))
                .ToDictionary(kv => kv.Key, kv => SavedDynamicParam.FromDynamic(kv.Value).ToDynamic(), StringComparer.Ordinal);
    }

    private void MergeDefaultInteractiveProperties(LvInteractive item)
    {
        if (!_interactiveProps.TryGetValue(item.LevelLogicId, out var dict))
        {
            dict = [];
            _interactiveProps[item.LevelLogicId] = dict;
        }

        if (!_interactiveDefaultsByScene.TryGetValue(CurrentScene, out var defaultsByEntity))
        {
            defaultsByEntity = [];
            _interactiveDefaultsByScene.Add(CurrentScene, defaultsByEntity);
        }
        if (!defaultsByEntity.TryGetValue(item.LevelLogicId, out var defaults))
        {
            defaults = LevelScriptManager.ConvertProperties(item.Properties);
            if (string.Equals(item.EntityDataIdKey, "int_fixable_battary", StringComparison.OrdinalIgnoreCase))
                defaults.TryAdd("is_broken", new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] });
            defaultsByEntity.Add(item.LevelLogicId, defaults);
        }

        foreach (var (key, value) in defaults)
            if (!dict.ContainsKey(key))
                dict.Add(key, SavedDynamicParam.FromDynamic(value).ToDynamic());
    }

    private Dictionary<string, Dictionary<ulong, Dictionary<string, SavedDynamicParam>>> ExportInteractivePropertiesByScene(bool includeDefaults)
    {
        var result = new Dictionary<string, Dictionary<ulong, Dictionary<string, SavedDynamicParam>>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (scene, entityMap) in _savedInteractivePropsByScene)
            ExportScene(scene, string.Equals(scene, CurrentScene, StringComparison.OrdinalIgnoreCase) ? _interactiveProps : entityMap);
        if (!_savedInteractivePropsByScene.ContainsKey(CurrentScene))
            ExportScene(CurrentScene, _interactiveProps);
        return result;

        void ExportScene(string scene, Dictionary<ulong, Dictionary<string, DynamicParameter>> entities)
        {
            var persistent = _persistentInteractiveKeys.GetValueOrDefault(scene);
            if (!includeDefaults && persistent == null) return;
            IEnumerable<ulong> ids = includeDefaults ? entities.Keys : persistent!.Keys;
            var exportedEntities = new Dictionary<ulong, Dictionary<string, SavedDynamicParam>>();
            foreach (ulong eid in ids)
            {
                if (!entities.TryGetValue(eid, out var properties)) continue;
                var keys = persistent?.GetValueOrDefault(eid);
                var exported = new Dictionary<string, SavedDynamicParam>(StringComparer.Ordinal);
                foreach (var (key, value) in properties)
                    if (includeDefaults || keys?.Contains(key) == true && !PuzzleRiftStartup.IsLocalSwitchState(scene, eid, key))
                        exported.Add(key, SavedDynamicParam.FromDynamic(value));
                if (exported.Count > 0)
                    exportedEntities.Add(eid, exported);
            }
            if (exportedEntities.Count > 0)
                result.Add(scene, exportedEntities);
        }
    }
}
