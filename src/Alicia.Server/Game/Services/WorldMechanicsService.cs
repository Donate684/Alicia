using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Authored world-state mechanics: destructible walls, item locks, narrative collection,
/// teleport points, scene area unlocks/scanners, and reconstructed population streaming.
/// </summary>
public sealed class WorldMechanicsService(IServerTransport transport, ISessionEventDispatcher events,
    FactorySyncAndSimulationService factorySync)
{
    private readonly IServerTransport _transport = transport;
    private readonly ISessionEventDispatcher _events = events;

    // ── Destructible Walls ───────────────────────────────────────────────────

    public async Task HandleDestructibleWallAsync(SessionContext ctx, CsHead head, LvInteractive actor, string eventName)
    {
        var interest = ctx.Interest;
        // Original template gates default on either bomb-countdown skill. Its
        // OnPropertyChanged/OnEntityStart drives the is_broken animator state.
        // This is a persistent state transition, not removal of the actor.
        if (eventName != "default" || interest.IsEntityDead(actor.LevelLogicId) || !interest.IsEntityVisible(actor.LevelLogicId))
        {
            await ReplyAsync();
            return;
        }

        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        bool broken = interest.TryGetInteractiveBool(actor.LevelLogicId, "is_broken", out bool value) && value;
        if (!broken)
        {
            // Build a detached candidate first; an IO failure must not publish or
            // retain a runtime break that disappears on reconnect.
            var world = interest.ExportWorldSave();
            if (!world.InteractivePropertiesByScene.TryGetValue(interest.CurrentScene, out var scene))
                world.InteractivePropertiesByScene[interest.CurrentScene] = scene = [];
            if (!scene.TryGetValue(actor.LevelLogicId, out var properties))
                scene[actor.LevelLogicId] = properties = [];
            properties["is_broken"] = SavedDynamicParam.FromDynamic(delta["is_broken"]);
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, world))
            {
                ctx.Log("ERROR", "DestructibleWall", "Could not persist wall state; no break published.");
                await ReplyAsync();
                return;
            }
            interest.UpdateInteractiveProperties(actor.LevelLogicId, delta);
        }

        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = interest.CurrentScene,
            Id = actor.LevelLogicId,
            Properties = delta,
            ClientOperate = false
        });
        await ReplyAsync();
        if (!broken)
            await _events.ProcessInteractivePropertyChangedAsync(ctx, interest.CurrentScene, actor.LevelLogicId, delta);

        Task ReplyAsync() => ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
    }

    // ── Item Locks ───────────────────────────────────────────────────────────

    // Original int_eswitch_lock: PlayerHasItem(item_id,count) -> Unlock RPC.
    // Unlock only installs the item. Later UI interaction toggles is_on locally
    // and ElectricNodeSetIsOnline propagates power; do not force doors/power here.
    public async Task HandleItemLockUnlockAsync(SessionContext ctx, CsHead head, LvInteractive entity)
    {
        var interest = ctx.Interest;
        ulong id = entity.LevelLogicId;
        if (interest.IsEntityDead(id) || !interest.IsEntityVisible(id))
        {
            await RejectAsync("Item lock is not a live streamed object");
            return;
        }
        if (interest.TryGetInteractiveBool(id, "is_locked", out bool locked) && !locked)
        {
            await ReplyAsync(); // Stale/double click never spends another battery.
            return;
        }

        var properties = interest.GetInteractiveProperties(id);
        string item = properties?.GetValueOrDefault("item_id")?.ValueStringList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "item_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString ??
            "item_quest_common_battery";
        long count = properties?.GetValueOrDefault("count")?.ValueIntList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "count")?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? 1;
        // Defaults above come from the original template, not from request.Properties.
        if (count <= 0 || count > uint.MaxValue || string.IsNullOrWhiteSpace(item) || !_transport.Tables.Items.ContainsKey(item))
        {
            await RejectAsync("Item lock has an invalid authored item/count");
            return;
        }

        var cost = new[] { (item, (uint)count) };
        if (!interest.Inventory.ValidateAcrossBagAndDepots(cost))
        {
            await RejectAsync($"Not enough {item}: need {count}, have {interest.Inventory.GetTotalCount(item)}");
            return;
        }

        var beforeInventory = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
        var beforeProps = interest.SnapshotInteractiveProperties(id);

        var stackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var bag = new List<ScdItemGrid>();
        var deleted = new List<int>();
        interest.Inventory.ConsumeAcrossBagAndDepots(cost, stackables, bag, deleted);
        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_locked"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        interest.UpdateInteractiveProperties(id, delta);
        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            Inventory = interest.ExportInventorySave(),
            World = interest.ExportWorldSave()
        }))
        {
            interest.Inventory.LoadFromSave(beforeInventory, _transport.Tables);
            interest.RestoreInteractiveProperties(id, beforeProps);
            await RejectAsync("Could not persist item lock state");
            return;
        }

        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            interest.Inventory.BuildSyncModifyPacket(stackables: stackables, bagGrids: bag, delBagGrids: deleted));
        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = interest.CurrentScene,
            Id = id,
            Properties = delta,
            ClientOperate = false
        });
        await ReplyAsync();
        ctx.Log("INFO", "ItemLock", $"Unlocked scene={interest.CurrentScene} id={id}, consumed {count} {item}; power unchanged.");
        await _events.ProcessInteractivePropertyChangedAsync(ctx, interest.CurrentScene, id, delta);

        Task ReplyAsync() => ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        async Task RejectAsync(string reason)
        {
            ctx.Log("WARN", "ItemLock", $"Rejected scene={interest.CurrentScene} id={id}: {reason}.");
            await ctx.SendErrorAsync(ErrCode.ErrCommonParamInvalid, reason);
            await ReplyAsync();
        }
    }

    // ── Narrative ────────────────────────────────────────────────────────────

    // Original int_trigger_narrative_uber graph: UI interaction increments local
    // count, IntCountCompare gates TriggerServerEvent(default_empty/default_key).
    // This is a completion request, not a read-panel-close or per-click counter.
    // The server must publish/persist is_collected so quests and the template's
    // OnPropertyChanged initializer observe the same state on every map.
    public static bool TryCollectNarrative(
        SessionContext ctx,
        LvInteractive? entity,
        string eventName,
        Dictionary<string, DynamicParameter> delta)
    {
        var interest = ctx.Interest;
        if (entity?.EntityDataIdKey != "int_trigger_narrative_uber" || eventName != "default_empty") return false;
        if (interest.IsEntityDead(entity.LevelLogicId) || !interest.IsEntityVisible(entity.LevelLogicId)) return false;
        if (interest.TryGetInteractiveBool(entity.LevelLogicId, "is_collected", out bool collected) && collected) return false;
        if (interest.TryGetInteractiveBool(entity.LevelLogicId, "is_collectable", out bool collectable) && !collectable) return false;

        var saved = interest.GetInteractiveProperties(entity.LevelLogicId);
        string? key = saved?.GetValueOrDefault("key")?.ValueStringList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "key")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        long limit = saved?.GetValueOrDefault("max_count")?.ValueIntList.FirstOrDefault() ??
            entity.Properties.FirstOrDefault(p => p.Key == "max_count")?.Value?.ValueArray.FirstOrDefault()?.ValueBit64 ?? -1;
        // Repeatable templates default to -1, which never reaches collection.
        // A keyed reward requires its separate contract; never treat it as free.
        if (limit <= 0 || !string.IsNullOrEmpty(key))
        {
            ctx.Log("WARN", "Narrative", $"Ignored inconsistent default_empty scene={interest.CurrentScene} id={entity.LevelLogicId}: max_count={limit}, hasRewardKey={!string.IsNullOrEmpty(key)}.");
            return false;
        }
        delta["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        ctx.Log("INFO", "Narrative", $"Collected scene={interest.CurrentScene} id={entity.LevelLogicId} from default_empty; max_count={limit}.");
        return true;
    }

    // ── Teleport Points ──────────────────────────────────────────────────────

    // Original MarkState: Invisible=0, Inactive=1, Active=2. MapCtrl shows
    // Teleport only for Active Campfire markers; opening an actor alone is insufficient.
    public bool TryGetTeleportPoint(MapMarkInsDef mark, out LvInteractive? actor)
    {
        actor = null;
        var scene = _transport.LevelData.GetScene(mark.LevelId);
        if (scene == null || !scene.InteractivesById.TryGetValue(mark.LogicId, out var candidate) ||
            candidate.EntityDataIdKey != "int_campfire")
            return false;
        string? originalId = candidate.Properties.FirstOrDefault(p => p.Key == "mark_id")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (originalId != mark.MarkInsId) return false;
        actor = candidate;
        return true;
    }

    public bool IsTeleportPointOpen(SceneInterestManager interest, MapMarkInsDef mark)
    {
        if (!TryGetTeleportPoint(mark, out var actor)) return false;
        return IsMapEntranceEnabled(interest, mark.LevelId, actor!);
    }

    public bool TryGetRiftEntrance(MapMarkInsDef mark, out LvInteractive? actor)
    {
        actor = null;
        var scene = _transport.LevelData.GetScene(mark.LevelId);
        if (scene == null || !scene.InteractivesById.TryGetValue(mark.LogicId, out var entry) ||
            entry.EntityDataIdKey is not ("int_dungeon_entry" or "int_dungeon_entry_hard") ||
            !string.Equals(ReadStringProperty(entry, "mark_id"), mark.MarkInsId, StringComparison.Ordinal)) return false;
        actor = entry;
        return true;
    }

    public MapMarkInsDef? FindRiftEntranceMark(string scene, LvInteractive actor) =>
        _transport.Tables.MapMarks.TryGetValue(ReadStringProperty(actor, "mark_id") ?? "", out var mark) &&
        mark.LevelId == scene && TryGetRiftEntrance(mark, out var entry) && ReferenceEquals(entry, actor) ? mark : null;

    public IReadOnlyList<LvInteractive> FindRiftTeleportTargets(string scene, Vector position)
    {
        // Native map teleport sends the entrance transform, without the marker ID.
        const float tolerance = 0.02f;
        if (_transport.LevelData.GetScene(scene) is not { } level) return [];
        return level.Interactives.Where(actor => actor.EntityDataIdKey is "int_dungeon_entry" or "int_dungeon_entry_hard")
            .Where(actor => Math.Abs(actor.Position.X - position.X) <= tolerance &&
                Math.Abs(actor.Position.Y - position.Y) <= tolerance && Math.Abs(actor.Position.Z - position.Z) <= tolerance &&
                FindRiftEntranceMark(scene, actor) != null).ToList();
    }

    private static string? ReadStringProperty(LvInteractive actor, string key) =>
        actor.Properties.FirstOrDefault(p => p.Key == key)?.Value?.ValueArray.FirstOrDefault()?.ValueString;

    public static bool IsMapEntranceEnabled(SceneInterestManager interest, string scene, LvInteractive actor)
    {
        var properties = interest.GetInteractiveProperties(scene, actor.LevelLogicId);
        if (properties?.TryGetValue("is_enabled", out var enabled) == true)
            return enabled.ValueBoolList.FirstOrDefault();
        return LevelScriptManager.ConvertProperties(actor.Properties).GetValueOrDefault("is_enabled")?.ValueBoolList.FirstOrDefault() == true;
    }

    public static SceneMapMark BuildAuthoredActivationMark(MapMarkInsDef mark, bool enabled) => new()
    {
        MarkInstId = mark.MarkInsId, IsStatic = true, MarkInfoId = mark.MarkInfoId,
        MarkState = enabled ? 2 : mark.DefaultState, SceneName = mark.LevelId,
        Position = mark.Pos == null ? new() : new(mark.Pos.X, mark.Pos.Y, mark.Pos.Z)
    };

    public SceneMapMark BuildTeleportPointMark(SceneInterestManager interest, MapMarkInsDef mark) =>
        BuildAuthoredActivationMark(mark, IsTeleportPointOpen(interest, mark));

    public async Task SyncActivatedTeleportPointAsync(SessionContext ctx, LvInteractive actor)
    {
        var interest = ctx.Interest;
        var marks = _transport.Tables.MapMarks.Values
            .Where(m => m.LevelId == interest.CurrentScene && m.LogicId == actor.LevelLogicId && TryGetTeleportPoint(m, out _))
            .Select(m => BuildTeleportPointMark(interest, m)).ToList();
        if (marks.Count == 0) return;
        await ctx.NotifyAsync(CmdId.ScSceneMapMarkModify, new ScSceneMapMarkModify { ChangedList = marks });
    }

    // ── Scene Areas & Sector Scanners ────────────────────────────────────────

    internal async Task SyncCollectionCapacityAsync(SessionContext ctx, string scene, string itemId)
    {
        if (factorySync.GetFactoryRegion(scene) is not { } region ||
            _transport.Tables.SceneCollectionItems.GetValueOrDefault(scene)?.Items.Any(item =>
                item.ItemId == itemId && (item.ExtraBandwidth > 0 || item.ExtraSpecialBuildings > 0)) != true)
            return;

        await factorySync.SyncFactoryCapacityAsync(ctx, region);
        await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
    }

    // Introductory single-area scenes have no authored area-unlock UI node.
    // UI-gated regions are deliberately excluded; entering a later map must not
    // silently scan every factory division on that map.
    public List<AreaUnlockInfo> BuildKnownSceneAreas(SceneInterestManager interest)
    {
        var tables = _transport.Tables;
        string? homeRegion = tables.FactoryRegions.Values
            .Where(r => tables.FactoryMapRegions.ContainsKey(r.LevelId))
            .OrderBy(r => r.RegionId, StringComparer.Ordinal).Select(r => r.RegionId).FirstOrDefault();

        var initial = tables.SceneAreas.Values
            .GroupBy(a => a.SceneId, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() == 1 && g.First() is { AreaIndex: 1, Bandwidth: 0, SpecialBuildingCount: 0, UiAreaNode.Length: 0 })
            .Where(g => g.Key == tables.FactoryRegions.GetValueOrDefault(homeRegion ?? "")?.LevelId ||
                string.Equals(g.Key, interest.CurrentScene, StringComparison.OrdinalIgnoreCase) ||
                (tables.GetSceneId(g.Key) is > 0 and <= uint.MaxValue &&
                    interest.Bitsets.Contains((int)BitsetType.LevelHaveBeen, (uint)tables.GetSceneId(g.Key))))
            .Select(g => g.Single().AreaId).ToHashSet(StringComparer.Ordinal);
        // Persisted IDs are still resolved through the original table: unknown or
        // removed areas must never become arbitrary scene unlocks on the wire.
        initial.UnionWith(interest.UnlockedSceneAreas);
        return tables.SceneAreas.Values.Where(a => initial.Contains(a.AreaId))
            .GroupBy(a => a.SceneId, StringComparer.Ordinal)
            .Select(g => new AreaUnlockInfo { SceneId = g.Key, UnlockAreaId = g.Select(a => a.AreaId).Order(StringComparer.Ordinal).ToList() })
            .ToList();
    }

    public List<string> CurrentUnlockedAreas(SceneInterestManager interest) => BuildKnownSceneAreas(interest)
        .FirstOrDefault(a => string.Equals(a.SceneId, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))?.UnlockAreaId ?? [];

    public async Task SyncCurrentSceneAreasAsync(SessionContext ctx)
    {
        foreach (string area in CurrentUnlockedAreas(ctx.Interest))
            await ctx.NotifyAsync(CmdId.ScSceneUnlockArea, new ScSceneUnlockArea { SceneName = ctx.Interest.CurrentScene, AreaId = area });
    }

    public bool TryGetSectorScannerArea(MapMarkInsDef mark, out string areaId)
    {
        areaId = "";
        if (mark.MarkInfoId != "mark_fac_unlocker" ||
            _transport.LevelData.GetScene(mark.LevelId)?.InteractivesById.GetValueOrDefault(mark.LogicId) is not
                { EntityDataIdKey: "int_factory_area_unlocker" } actor ||
            ReadStringProperty(actor, "mark_id") != mark.MarkInsId ||
            ReadStringProperty(actor, "area_id") is not { Length: > 0 } key ||
            _transport.Tables.SceneAreas.GetValueOrDefault(key)?.SceneId != mark.LevelId)
            return false;
        areaId = key;
        return true;
    }

    public async Task HandleSectorScannerAsync(SessionContext ctx, CsHead head, LvInteractive actor, string eventName)
    {
        var interest = ctx.Interest;
        var tables = _transport.Tables;
        string? areaId = ReadStringProperty(actor, "area_id");
        if (eventName != "unlock" || interest.IsEntityDead(actor.LevelLogicId) || !interest.IsEntityVisible(actor.LevelLogicId) ||
            string.IsNullOrEmpty(areaId) || !tables.SceneAreas.TryGetValue(areaId, out var area) ||
            area.SceneId != interest.CurrentScene)
        {
            await ReplyAsync();
            return;
        }

        bool added = interest.UnlockedSceneAreas.Add(areaId);
        // Old saves contain the area without the scanner transition. Let their
        // next explicit interaction play the original scan once.
        bool finishScan = !interest.TryGetInteractiveBool(actor.LevelLogicId, "is_available", out bool available) || available;
        Dictionary<string, DynamicParameter> scannerState = new()
        {
            ["is_available"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        var previous = finishScan ? interest.SnapshotInteractiveProperties(actor.LevelLogicId) : null;
        if (finishScan)
            interest.UpdateInteractiveProperties(actor.LevelLogicId, scannerState);

        if ((added || finishScan) && !PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            if (added) interest.UnlockedSceneAreas.Remove(areaId);
            if (finishScan) interest.RestoreInteractiveProperties(actor.LevelLogicId, previous);
            ctx.Log("ERROR", "SectorScanner", $"Could not persist {areaId}; activation not published.");
            await ReplyAsync();
            return;
        }

        // The native is_available falling edge launches the local cutscene and
        // unlocked-area popup. Populate the area and acknowledge the RPC first.
        await ctx.NotifyAsync(CmdId.ScSceneUnlockArea, new ScSceneUnlockArea { SceneName = area.SceneId, AreaId = areaId });
        if (added && factorySync.GetFactoryRegion(area.SceneId) is { } region)
        {
            await factorySync.SyncFactoryCapacityAsync(ctx, region);
            await ctx.NotifyAsync(CmdId.ScFactoryModify, new ScFlushSync());
        }
        await ReplyAsync();
        if (finishScan)
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
            {
                SceneName = area.SceneId,
                Id = actor.LevelLogicId,
                Properties = scannerState,
                ClientOperate = false
            });
        if (_transport.Tables.MapMarks.TryGetValue(ReadStringProperty(actor, "mark_id") ?? "", out var mark) &&
            mark.LevelId == area.SceneId && mark.LogicId == actor.LevelLogicId && TryGetSectorScannerArea(mark, out var markArea) &&
            markArea == areaId)
            await ctx.NotifyAsync(CmdId.ScSceneMapMarkModify,
                new ScSceneMapMarkModify { ChangedList = [BuildAuthoredActivationMark(mark, enabled: true)] });
        ctx.Log("INFO", "SectorScanner", $"Unlocked scene={area.SceneId} area={areaId} actor={actor.LevelLogicId}, new={added}, scannerTransition={finishScan}.");

        var update = interest.Missions.EvaluateSceneAreaConditions(
            BuildKnownSceneAreas(interest), tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
        if (update.HasAnyChange)
        {
            await _events.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
            PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
        }

        Task ReplyAsync() => ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
    }

    // ── Reconstructed Population ─────────────────────────────────────────────

    public async Task SyncReconstructedPopulationAsync(SessionContext ctx, SceneData scene)
    {
        var result = ctx.Interest.RefreshPopulation(scene, _transport.Tables.Population, _transport.Tables.Missions, stream: true);
        if (result.Leave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, result.Leave);
        if (result.Enter != null)
            await _events.SendEntityEnterAsync(ctx, result.Enter, ctx.NextSeqId());
    }
}
