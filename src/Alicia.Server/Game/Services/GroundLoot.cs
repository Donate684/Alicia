using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;

namespace Alicia.Server.Game;

internal sealed class GroundLoot
{
    internal const int Interactive = 1;
    internal const int Monster = 2;
    internal const int Tree = 9;
    private const float PickupDistanceSquared = 9;
    private const float EnterDistanceSquared = 40 * 40;
    private const float LeaveDistanceSquared = 50 * 50;
    private readonly List<SavedGroundLoot> _pending = [];
    private readonly Dictionary<SavedGroundLoot, List<ulong>> _views = [];

    internal void Load(List<SavedGroundLoot>? drops)
    {
        _pending.Clear();
        _pending.AddRange(drops ?? []);
        ClearViews();
    }

    internal List<SavedGroundLoot>? Export() => _pending.Count == 0 ? null : [.. _pending];
    internal void ClearViews() => _views.Clear();
    internal Dictionary<int, List<ulong>>? ExportViews() => _views.Count == 0 ? null :
        _views.ToDictionary(entry => _pending.IndexOf(entry.Key), entry => new List<ulong>(entry.Value));

    internal void RestoreViews(Dictionary<int, List<ulong>>? views)
    {
        if (views == null) return;
        foreach (var (index, ids) in views)
            if (index >= 0 && index < _pending.Count) _views[_pending[index]] = [.. ids];
    }

    internal void Add(SavedGroundLoot drop) => _pending.Add(drop);
    internal void Remove(SavedGroundLoot drop) => _pending.Remove(drop);
    internal bool HasItem(string itemId) => _pending.Any(drop => drop.Items.Any(item => item.ItemId == itemId));
    internal bool HasTreeDrop(string scene, string treeId, Vector position) =>
        _pending.Any(drop => drop.SourceType == Tree && drop.Scene == scene && drop.SourceTemplate == treeId &&
            DistanceSquared(drop, position) == 0);

    internal static SavedGroundLoot Create(string scene, int sourceType, string sourceTemplate, Vector position,
        List<SavedGroundLootItem> items, ulong sourceEntityId = 0) =>
        new(scene, sourceType, sourceTemplate, position.X, position.Y, position.Z, items, sourceEntityId);

    internal static SavedGroundLootItem Item(TableAssetsLoader tables, string id, long count)
    {
        string? model = tables.Items.GetValueOrDefault(id)?.ModelKey;
        if (model?.StartsWith("int_drop_", StringComparison.Ordinal) != true)
            model = InventoryManager.ResolveDepotType(id, tables) switch
            {
                ItemDepotType.Weapon => "int_drop_weapon",
                ItemDepotType.WeaponGem => "int_drop_gem",
                ItemDepotType.Equip => "int_drop_equip",
                _ => "int_drop_artificial"
            };
        return new(id, count, model);
    }

    internal static RewardDef? GetChestReward(SessionContext ctx, LvInteractive? actor) =>
        GetChestReward(ctx.Interest, ctx.Tables, actor);

    private static RewardDef? GetChestReward(SceneInterestManager player, TableAssetsLoader tables, LvInteractive? actor)
    {
        if (actor == null || !SceneCollectibles.IsChest(actor.EntityDataIdKey) ||
            player.Dungeons.ActiveRun?.SceneName == player.CurrentScene ||
            ChipTreasureMission.ChipForChest(player.CurrentScene, actor) != 0) return null;
        string? key = actor.Properties.FirstOrDefault(p => p.Key == "key")?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        if (key == null || !tables.Rewards.TryGetValue(key, out var reward) || reward.ItemBundles.Count == 0 ||
            reward.ItemBundles.Any(bundle => bundle.Count <= 0 || !tables.Items.ContainsKey(bundle.Id) &&
                !tables.Weapons.ContainsKey(bundle.Id) && !tables.Equips.ContainsKey(bundle.Id) ||
                InventoryManager.ResolveDepotType(bundle.Id, tables) == ItemDepotType.MissionItem)) return null;
        return reward;
    }

    internal async Task<Dictionary<string, DynamicParameter>?> OpenChestAsync(SessionContext ctx, LvInteractive actor, RewardDef reward)
    {
        var player = ctx.Interest;
        ulong id = actor.LevelLogicId;
        if (!player.IsAuthenticated || player.PendingTeleportOnSceneLoad || !player.IsEntityVisible(id) ||
            player.IsEntityDead(id) || player.TryGetInteractiveBool(id, "is_collected", out bool collected) && collected)
            return null;

        var position = actor.Position;
        var drop = Create(player.CurrentScene, Interactive, actor.EntityDataIdKey, new(position.X, position.Y, position.Z),
            reward.ItemBundles.Select(item => Item(ctx.Tables, item.Id, item.Count)).ToList(), id);
        var before = player.SnapshotInteractiveProperties(id);
        var props = new Dictionary<string, DynamicParameter>
        {
            ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        player.UpdateInteractiveProperties(id, props);
        Add(drop);
        if (!PlayerSaveManager.TrySaveWorld(player.Uid, player.ExportWorldSave()))
        {
            Remove(drop);
            player.RestoreInteractiveProperties(id, before);
            return null;
        }
        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
            { SceneName = player.CurrentScene, Id = id, Properties = props, ClientOperate = false });
        await SyncViewsAsync(ctx);
        return props;
    }

    internal void HideEmptyChests(SceneInterestManager player, SceneData scene, TableAssetsLoader tables)
    {
        if (scene.SceneId != player.CurrentScene) return;
        // Legacy saves have an opened flag and may still have loot pending.
        var empty = scene.Interactives.Where(actor => IsEmptyChest(player, tables, actor)).Select(actor => actor.LevelLogicId);
        player.HideEntities(empty);
    }

    private bool IsEmptyChest(SceneInterestManager player, TableAssetsLoader tables, LvInteractive actor) =>
        player.TryGetInteractiveBool(actor.LevelLogicId, "is_collected", out bool opened) && opened &&
        GetChestReward(player, tables, actor) != null &&
        !_pending.Any(drop => IsFromChest(drop, player.CurrentScene, actor));

    private static bool IsFromChest(SavedGroundLoot drop, string scene, LvInteractive actor) =>
        drop.SourceType == Interactive && SceneCollectibles.IsChest(actor.EntityDataIdKey) &&
        drop.Scene == scene && drop.SourceTemplate == actor.EntityDataIdKey &&
        (drop.SourceEntityId != 0 ? drop.SourceEntityId == actor.LevelLogicId :
            drop.X == actor.Position.X && drop.Y == actor.Position.Y && drop.Z == actor.Position.Z);

    internal async Task SyncViewsAsync(SessionContext ctx)
    {
        if (_pending.Count == 0 || ctx.Interest.PendingTeleportOnSceneLoad) return;
        var player = ctx.Interest;
        foreach (var drop in _views.Keys.ToArray())
            if (drop.Scene != player.CurrentScene || DistanceSquared(drop, player.Position) > LeaveDistanceSquared)
                await RemoveViewAsync(ctx, drop);

        foreach (var drop in _pending)
            if (drop.Scene == player.CurrentScene && DistanceSquared(drop, player.Position) <= EnterDistanceSquared &&
                !_views.ContainsKey(drop))
                await PublishAsync(ctx, drop);
    }

    internal bool TryGetVisibleDrop(ulong objectId, out SavedGroundLoot drop)
    {
        foreach (var (pendingDrop, views) in _views)
        {
            if (!views.Contains(objectId)) continue;
            drop = pendingDrop;
            return true;
        }
        drop = null!;
        return false;
    }

    internal async Task<bool> TryPickUpAsync(SessionContext ctx, CsHead head, SavedGroundLoot drop, ulong objectId)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated || !_views.TryGetValue(drop, out var ids) ||
            player.PendingTeleportOnSceneLoad || drop.Scene != player.CurrentScene ||
            DistanceSquared(drop, player.Position) > PickupDistanceSquared ||
            player.CharStates.TryGetValue(player.LeaderObjId, out var leader) && leader.IsDead)
            return false;

        int itemIndex = ids.IndexOf(objectId);
        if (itemIndex < 0 || itemIndex >= drop.Items.Count) return false;
        var item = drop.Items[itemIndex];
        var inventory = player.Inventory;
        var tables = ctx.Tables;
        if (item.Count <= 0 || item.Count > long.MaxValue - inventory.GetTotalCount(item.ItemId) ||
            item.GemTerms != null && inventory.NextGemInstId == ulong.MaxValue) return false;

        var before = DiagnosticJson.Clone(player.ExportInventorySave());
        var stacks = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var instances = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var bag = new List<ScdItemGrid>();
        if (item.GemTerms is { } terms)
        {
            var gem = inventory.AddGem(tables.ResolveGemItemTemplate(item.ItemId), (int)CraftShowingType.WeaponGemNormal,
                DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds());
            instances.Add((ItemDepotType.WeaponGem, InventoryManager.SetGemTerms(gem, terms, tables)));
        }
        else
            inventory.GrantToBagOrDepot(item.ItemId, item.Count, tables, stacks, instances, bag);

        int index = _pending.IndexOf(drop);
        var remainingItems = new List<SavedGroundLootItem>(drop.Items);
        remainingItems.RemoveAt(itemIndex);
        var remainder = drop with { Items = remainingItems };
        bool emptied = remainingItems.Count == 0;
        if (emptied) _pending.RemoveAt(index);
        else _pending[index] = remainder;
        var world = player.ExportWorldSave();
        ulong chestId = 0;
        if (emptied && drop.SourceType == Interactive && ctx.LevelData.GetScene(drop.Scene) is { } scene)
        {
            var source = scene.Interactives.Where(actor => IsFromChest(drop, scene.SceneId, actor)).Take(2).ToList();
            if (source is [var chest] && IsEmptyChest(player, tables, chest))
            {
                chestId = chest.LevelLogicId;
                world.HiddenEntitiesByScene ??= new(StringComparer.OrdinalIgnoreCase);
                if (!world.HiddenEntitiesByScene.TryGetValue(scene.SceneId, out var hidden))
                    world.HiddenEntitiesByScene[scene.SceneId] = hidden = [];
                hidden.Add(chestId);
                world.RevealedEntities.Remove(chestId);
            }
        }
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new()
            { World = world, Inventory = player.ExportInventorySave() }))
        {
            if (emptied) _pending.Insert(index, drop);
            else _pending[index] = drop;
            inventory.LoadFromSave(before, tables);
            return false;
        }

        ids.RemoveAt(itemIndex);
        _views.Remove(drop);
        if (!emptied) _views.Add(remainder, ids);
        var chestLeave = chestId == 0 ? null : player.HideEntities([chestId]);
        await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
            inventory.BuildSyncModifyPacket(stackables: stacks, addedInsts: instances, isNew: true, bagGrids: bag));
        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = drop.Scene, Id = objectId,
            Properties = new() { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
        });
        await SendLeaveAsync(ctx, drop.Scene, [objectId]);
        if (chestLeave != null)
            await ctx.NotifyAsync(CmdId.ScObjectLeaveView, chestLeave);
        return true;
    }

    private async Task PublishAsync(SessionContext ctx, SavedGroundLoot drop)
    {
        var player = ctx.Interest;
        var scene = ctx.LevelData.GetScene(drop.Scene);
        var visuals = new List<SceneInteractive>();
        var ids = new List<ulong>();
        foreach (var item in drop.Items)
        {
            string itemId = item.GemTerms != null ? ctx.Tables.ResolveGemItemTemplate(item.ItemId) : item.ItemId;
            ulong id;
            do { id = player.Visibility.AllocateDynamicEntityId(0); }
            while (scene != null && player.FindSceneEntity(scene, id) != null);
            ids.Add(id);
            visuals.Add(new()
            {
                CommonInfo = new() { Id = id, Type = 8, TemplateId = item.Model,
                    Position = new(drop.X, drop.Y, drop.Z), Rotation = new() },
                // The inherited Alpha graph uses these for the pickup option and rarity effect.
                Properties = new()
                {
                    ["item_id"] = new() { ValueType = 7, RealType = 7, ValueStringList = [itemId] },
                    ["count"] = new() { ValueType = 3, RealType = 3, ValueIntList = [item.Count] }
                }
            });
        }

        _views.Add(drop, ids);
        await ctx.NotifyAsync(CmdId.ScRewardToSceneBegin, new ScRewardToSceneBegin
            { RewardSourceType = drop.SourceType, SourceTemplateId = drop.SourceTemplate });
        await ctx.NotifyAsync(CmdId.ScObjectEnterView, new ScObjectEnterView
        {
            SceneName = drop.Scene, SceneId = player.CurrentSceneId,
            Detail = new() { InteractiveList = visuals }
        });
        await ctx.NotifyAsync(CmdId.ScRewardToSceneEnd, new ScRewardToSceneEnd());
    }

    private async Task RemoveViewAsync(SessionContext ctx, SavedGroundLoot drop)
    {
        if (!_views.Remove(drop, out var ids) || drop.Scene != ctx.Interest.CurrentScene) return;
        await SendLeaveAsync(ctx, drop.Scene, ids);
    }

    private static Task SendLeaveAsync(SessionContext ctx, string scene, List<ulong> ids) =>
        ctx.NotifyAsync(CmdId.ScObjectLeaveView, new ScObjectLeaveView
        {
            SceneName = scene, SceneId = ctx.Interest.CurrentSceneId,
            ObjList = ids.Select(id => new LeaveObjectInfo { ObjId = id, ObjType = 8 }).ToList()
        });

    private static float DistanceSquared(SavedGroundLoot drop, Vector pos)
    {
        float dx = drop.X - pos.X, dy = drop.Y - pos.Y, dz = drop.Z - pos.Z;
        return dx * dx + dy * dy + dz * dz;
    }
}
