using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Original int_trigger_narrative_uber graph: UI interaction increments local
    // count, IntCountCompare gates TriggerServerEvent(default_empty/default_key).
    // This is a completion request, not a read-panel-close or per-click counter.
    // The server must publish/persist is_collected so quests and the template's
    // OnPropertyChanged initializer observe the same state on every map.
    private bool TryCollectNarrative(SceneInterestManager interest, LvInteractive? entity,
        string eventName, Dictionary<string, DynamicParameter> delta)
    {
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
            OnLog?.Invoke("WARN", "Narrative", $"Ignored inconsistent default_empty scene={interest.CurrentScene} id={entity.LevelLogicId}: max_count={limit}, hasRewardKey={!string.IsNullOrEmpty(key)}.");
            return false;
        }
        delta["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        OnLog?.Invoke("INFO", "Narrative", $"Collected scene={interest.CurrentScene} id={entity.LevelLogicId} from default_empty; max_count={limit}.");
        return true;
    }
}
