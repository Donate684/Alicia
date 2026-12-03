using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal sealed class SceneCollectibles
{
    internal const string EtherItem = "item_collection_ether";
    internal const string BagSlotReward = "item_grid";
    private SavedSceneCollectibles _state = new(new(StringComparer.OrdinalIgnoreCase), 1, 0);

    internal int EtherLevel => _state.EtherLevel;
    internal int EtherCount => _state.EtherCount;

    internal static string? ItemFor(string? prefab) => prefab switch
    {
        "int_collection_coin" or "int_collection_coin_puzzle" => EtherItem,
        "int_collection_moon" => "item_collection_instance",
        "int_collection_moon_part" => "item_collection_frag",
        _ => null
    };

    internal void Load(SavedSceneCollectibles? saved) => _state = saved == null
        ? new(new(StringComparer.OrdinalIgnoreCase), 1, 0)
        : CopyOf(saved);

    internal SavedSceneCollectibles? Export() =>
        _state.Pickups.Count == 0 && EtherLevel == 1 && EtherCount == 0 ? null : CopyOf(_state);

    internal bool Contains(string scene, ulong id) => _state.Pickups.GetValueOrDefault(scene)?.Contains(id) == true;

    internal SavedSceneCollectibles WithPickup(string scene, ulong id)
    {
        var next = CopyOf(_state);
        if (!next.Pickups.TryGetValue(scene, out var pickups))
            next.Pickups.Add(scene, pickups = []);
        pickups.Add(id);
        return next;
    }

    internal SavedSceneCollectibles WithSubmission(int level, int count) =>
        CopyOf(_state) with { EtherLevel = level, EtherCount = count };

    internal static int BagCapacityForLevel(TableAssetsLoader tables, int etherLevel)
    {
        long slots = InventoryManager.InitialBagSlots;
        foreach (var (level, stage) in tables.Ether.EtherSubmitTable)
        {
            if (level >= etherLevel || !tables.Rewards.TryGetValue(stage.RewardId, out var reward)) continue;
            foreach (var item in reward.ItemBundles)
            {
                if (item.Id != BagSlotReward || item.Count <= 0) continue;
                slots += Math.Min(item.Count, InventoryManager.MaximumBagSlots - slots);
            }
        }
        return (int)slots;
    }

    internal int CountPrefab(SceneData scene, string prefab) => _state.Pickups.GetValueOrDefault(scene.SceneId)?
        .Count(id => scene.InteractivesById.GetValueOrDefault(id)?.EntityDataIdKey == prefab) ?? 0;

    internal int CountItem(SceneData scene, string itemId) => _state.Pickups.GetValueOrDefault(scene.SceneId)?
        .Count(id => ItemFor(scene.InteractivesById.GetValueOrDefault(id)?.EntityDataIdKey) == itemId) ?? 0;

    internal ScSceneCollectionSync BuildSync(LevelDataLoader levels, IReadOnlySet<string> collectionMaps)
    {
        var packet = new ScSceneCollectionSync();
        foreach (var (name, pickups) in _state.Pickups.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            // The native bulk-sync path dereferences the scene entry. Exported
            // pickups outside the collection-map table still grant their items.
            if (!collectionMaps.Contains(name) || levels.GetScene(name) is not { } scene) continue;
            var groups = pickups.Select(id => scene.InteractivesById.GetValueOrDefault(id)?.EntityDataIdKey)
                .OfType<string>().Where(prefab => ItemFor(prefab) != null).GroupBy(prefab => prefab);
            foreach (var group in groups.OrderBy(group => group.Key, StringComparer.Ordinal))
                packet.CollectionList.Add(new() { SceneName = scene.SceneId, PrefabId = group.Key, Count = group.Count() });
        }
        return packet;
    }

    private static SavedSceneCollectibles CopyOf(SavedSceneCollectibles source) => new(
        source.Pickups.ToDictionary(pair => pair.Key, pair => new HashSet<ulong>(pair.Value), StringComparer.OrdinalIgnoreCase),
        Math.Max(1, source.EtherLevel), Math.Max(0, source.EtherCount));
}
