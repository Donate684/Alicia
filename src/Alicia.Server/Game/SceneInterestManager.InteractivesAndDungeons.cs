using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    public DungeonCombatVariant? DungeonVariant { get; private set; }
    private string _dungeonVariantScene = "";
    internal long? FactoryFrame { get; set; }

    public IReadOnlyDictionary<string, DynamicParameter> UpdateInteractiveProperties(
        ulong entityId,
        IReadOnlyDictionary<string, DynamicParameter> delta)
    {
        if (!_interactiveProps.TryGetValue(entityId, out var dict))
        {
            dict = [];
            _interactiveProps[entityId] = dict;
        }
        var keys = GetPersistentKeys(CurrentScene, entityId);
        foreach (var (key, value) in delta)
        {
            dict[key] = value;
            keys.Add(key);
        }
        return dict;
    }

    private HashSet<string> GetPersistentKeys(string scene, ulong entityId)
    {
        if (!_persistentInteractiveKeys.TryGetValue(scene, out var entities))
        {
            entities = [];
            _persistentInteractiveKeys.Add(scene, entities);
        }
        if (!entities.TryGetValue(entityId, out var keys))
        {
            keys = new(StringComparer.Ordinal);
            entities.Add(entityId, keys);
        }
        return keys;
    }

    public Dictionary<string, DynamicParameter>? SnapshotInteractiveProperties(ulong entityId)
    {
        if (!_interactiveProps.TryGetValue(entityId, out var properties))
            return null;
        var snapshot = properties.ToDictionary(kv => kv.Key,
            kv => SavedDynamicParam.FromDynamic(kv.Value).ToDynamic(), StringComparer.Ordinal);
        var keys = _persistentInteractiveKeys.GetValueOrDefault(CurrentScene)?.GetValueOrDefault(entityId);
        _propertySnapshotKeys.Add(snapshot, keys == null ? new(StringComparer.Ordinal) : new(keys, StringComparer.Ordinal));
        return snapshot;
    }

    public void RestoreInteractiveProperties(ulong entityId, Dictionary<string, DynamicParameter>? snapshot)
    {
        _persistentInteractiveKeys.GetValueOrDefault(CurrentScene)?.Remove(entityId);
        if (snapshot == null)
        {
            _interactiveProps.Remove(entityId);
            return;
        }

        _interactiveProps[entityId] = snapshot;
        GetPersistentKeys(CurrentScene, entityId).UnionWith(_propertySnapshotKeys.TryGetValue(snapshot, out var keys)
            ? keys : (IEnumerable<string>)snapshot.Keys);
    }

    public IReadOnlyDictionary<string, DynamicParameter>? GetInteractiveProperties(ulong entityId) =>
        _interactiveProps.TryGetValue(entityId, out var dict) ? dict : null;

    public IReadOnlyDictionary<string, DynamicParameter>? GetInteractiveProperties(string scene, ulong entityId) =>
        string.Equals(scene, CurrentScene, StringComparison.OrdinalIgnoreCase) ? GetInteractiveProperties(entityId) :
        _savedInteractivePropsByScene.GetValueOrDefault(scene)?.GetValueOrDefault(entityId);

    public IReadOnlyDictionary<ulong, Dictionary<string, DynamicParameter>> AllInteractiveProperties => _interactiveProps;

    public IReadOnlyList<ulong> GetCompletedQuestLockBarriers(SceneData? scene, MissionConfigLoader catalog)
    {
        if (scene == null) return [];
        var ids = new List<ulong>();
        foreach (var item in scene.Interactives)
        {
            if (!IsEntityVisible(item.LevelLogicId))
                continue;
            if (IsQuestLockBarrierCleared(item, catalog))
                ids.Add(item.LevelLogicId);
        }
        return ids;
    }

    private bool IsQuestLockBarrierCleared(LvInteractive item, MissionConfigLoader? catalog = null)
    {
        if (!string.Equals(item.EntityDataIdKey, "int_barrierwall_questlocknetwork", StringComparison.OrdinalIgnoreCase))
            return false;

        var questProp = item.Properties.FirstOrDefault(p => string.Equals(p.Key, "quest_id", StringComparison.Ordinal));
        string? lockQuestId = questProp?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (string.IsNullOrWhiteSpace(lockQuestId))
            return false;

        return _activeMissionCatalog != null
            ? Missions.IsQuestCompletedOrPassed(lockQuestId, _activeMissionCatalog)
            : (catalog != null && Missions.IsQuestCompletedOrPassed(lockQuestId, catalog));
    }

    public bool TryGetInteractiveBool(ulong entityId, string key, out bool value) =>
        TryGetInteractiveBool(CurrentScene, entityId, key, out value);

    internal bool TryGetInteractiveBool(string scene, ulong entityId, string key, out bool value)
    {
        value = false;
        if (GetInteractiveProperties(scene, entityId) is not { } properties || !properties.TryGetValue(key, out var p))
            return false;
        if (p.ValueBoolList.Count > 0) { value = p.ValueBoolList[0]; return true; }
        if (p.ValueIntList.Count > 0) { value = p.ValueIntList[0] != 0; return true; }
        return false;
    }

    public bool TryGetInteractiveInt(ulong entityId, string key, out long value) =>
        TryGetInteractiveInt(CurrentScene, entityId, key, out value);

    internal bool TryGetInteractiveInt(string scene, ulong entityId, string key, out long value)
    {
        value = 0;
        if (GetInteractiveProperties(scene, entityId) is not { } properties || !properties.TryGetValue(key, out var p))
            return false;
        if (p.ValueIntList.Count > 0) { value = p.ValueIntList[0]; return true; }
        if (p.ValueBoolList.Count > 0) { value = p.ValueBoolList[0] ? 1L : 0L; return true; }
        return false;
    }

    public bool IsRetiredStoryEntity(LvEntityBase entity) =>
        HubStoryPlacements.IsEarlyPopulation(CurrentScene, entity) &&
        Missions.GetScriptMissionState(HubStoryPlacements.EarlyPopulationMission) == 3 ||
        entity.RetireAfterHubRebuild && CurrentScene == "map01_lv001" &&
        Missions.GetScriptMissionState(HubStoryPlacements.RebuildMission) == 3 ||
        StoryScenePhases.IsRetiredStealth(CurrentScene, entity.BelongLevelScriptId,
            Missions.GetScriptMissionState(StoryScenePhases.StealthMission)) ||
        StoryScenePhases.IsRetiredCampBarrier(CurrentScene, entity,
            Missions.GetScriptMissionState(StoryScenePhases.CampMission)) ||
        StoryScenePhases.IsRetiredResearchBoss(CurrentScene, entity.BelongLevelScriptId,
            Missions.GetScriptMissionState(StoryScenePhases.ResearchBossMission)) &&
        StoryScenePhases.IsResearchBossArenaActor(entity) ||
        CurrentScene == "map01_lv003" && _activeMissionCatalog is { } catalog &&
        entity is LvNpc and ({ LevelLogicId: 10021, EntityDataIdKey: "npc_0043_scout_g01_i001" } or
            { LevelLogicId: 10022, EntityDataIdKey: "npc_0008_kholec_g01_i001" }) &&
        StoryCharacterRewards.HasCompletedQuarryConversation(Missions, catalog);

    public void ConfigureDungeonVariant(SceneData? scene, TableAssetsLoader tables)
    {
        DungeonVariant = null;
        _dungeonVariantScene = "";
        LevelScripts.ScriptEligibility = null;
        if (scene == null || Dungeons.ActiveRun is not { } run || run.SceneName != scene.SceneId) return;
        _dungeonVariantScene = scene.SceneId;
        if (tables.Dungeons.TryGetValue(run.DungeonId, out var definition))
            DungeonVariant = DungeonCombatVariant.Resolve(definition, scene, tables);
        LevelScripts.ScriptEligibility = (name, script) => name != scene.SceneId ||
            !run.Failed && DungeonVariant?.ExcludedScripts.Contains(script) != true;
    }

    public bool IsDungeonEntityAllowed(LvEntityBase entity) => CurrentScene != _dungeonVariantScene ||
        Dungeons.ActiveRun is not { } run || !run.Failed &&
        (entity.BelongLevelScriptId <= 0 || DungeonVariant?.ExcludedScripts.Contains(entity.BelongLevelScriptId) != true);

    internal void ResetDungeonInstance(string scene, SceneData? data)
    {
        Visibility.ResetDungeonScene(scene);
        _savedInteractivePropsByScene.Remove(scene);
        _persistentInteractiveKeys.Remove(scene);
        if (CurrentScene == scene)
            _interactiveProps.Clear();
        LevelScripts.ResetScene(scene, data);
    }

    // Factory interactive actors belong to this player's inventory, never to shared level data.
    private IEnumerable<LvInteractive> EnumerateSceneInteractives(SceneData scene) =>
        scene.Interactives.Concat(Inventory.FactoryNodes
            .Where(n => string.Equals(n.SceneName, scene.SceneId, StringComparison.OrdinalIgnoreCase))
            .Select(BuildFactoryInteractive).OfType<LvInteractive>());

    private static LvInteractive? BuildFactoryInteractive(SavedFactoryNode node)
    {
        if (node.InteractiveObjectId == 0 || string.IsNullOrEmpty(node.InteractiveTemplateId) || node.WorldPosition == null)
            return null;
        return new LvInteractive
        {
            LevelLogicId = node.InteractiveObjectId,
            EntityType = 32,
            EntityDataIdKey = node.InteractiveTemplateId,
            Position = new() { X = node.WorldPosition.X, Y = node.WorldPosition.Y, Z = node.WorldPosition.Z },
            Rotation = new() { X = node.WorldRotation?.X ?? 0, Y = node.WorldRotation?.Y ?? 0, Z = node.WorldRotation?.Z ?? 0 },
            // Native FactoryBuildingWrapperComponent.OnInit reads this UInt from the
            // actor blackboard before OnFactoryInstSetup. InteractiveObject is not enough.
            Properties = [new() { Key = "factory_inst_id", Value = new() { Type = 17,
                ValueArray = [new() { ValueBit64 = node.NodeId }] } }]
        };
    }

    public ScObjectEnterView? RevealFactoryInteractive(SavedFactoryNode node)
    {
        var actor = BuildFactoryInteractive(node);
        if (actor == null) return null;
        MergeDefaultInteractiveProperties(actor);
        if (!Visibility.TryAddFactoryActor(actor)) return null;
        return new ScObjectEnterView
        {
            SceneName = CurrentScene,
            SceneId = CurrentSceneId,
            Detail = new() { InteractiveList = [Visibility.ToSceneInteractive(actor)] }
        };
    }
}
