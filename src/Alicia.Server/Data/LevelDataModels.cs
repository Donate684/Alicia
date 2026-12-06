using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed class LvDataFile
{
    [JsonPropertyName("factoryRegions")]
    public List<LvFactoryRegion> FactoryRegions { get; set; } = [];
    [JsonPropertyName("sceneId")]
    public string SceneId { get; set; } = string.Empty;

    [JsonPropertyName("enemies")]
    public List<LvEnemy> Enemies { get; set; } = [];

    [JsonPropertyName("interactives")]
    public List<LvInteractive> Interactives { get; set; } = [];

    [JsonPropertyName("npcs")]
    public List<LvNpc> Npcs { get; set; } = [];

    [JsonPropertyName("levelScripts")]
    public List<LvLevelScript> LevelScripts { get; set; } = [];
}

public sealed class LvShape
{
    [JsonPropertyName("type")]
    public int ShapeType { get; set; }

    [JsonPropertyName("offset")]
    public LvVector3 Offset { get; set; } = new();

    [JsonPropertyName("eulerAngles")]
    public LvVector3? EulerAngles { get; set; }

    [JsonPropertyName("size")]
    public LvVector3? Size { get; set; }

    [JsonPropertyName("radius")]
    public float Radius { get; set; }
}

public sealed class LvLevelScript
{
    [JsonPropertyName("refActionMapPath")]
    public string? RefActionMapPath { get; set; }

    [JsonPropertyName("scriptId")]
    public int ScriptId { get; set; }

    [JsonPropertyName("allowTick")]
    public bool AllowTick { get; set; }

    [JsonPropertyName("defaultDisabled")]
    public bool DefaultDisabled { get; set; }

    [JsonPropertyName("embeddedActionMap")]
    public string? EmbeddedActionMap { get; set; }

    private sealed record CachedGraph(string Source, ParsedLevelScriptGraph Graph);

    private CachedGraph? _cachedGraph;
    private readonly Lock _parseLock = new();

    /// <summary>
    /// Thread-safe lazy cache of <see cref="EmbeddedActionMap"/>. Invalidates automatically
    /// if <see cref="EmbeddedActionMap"/> is reassigned (e.g. in unit tests).
    /// </summary>
    public ParsedLevelScriptGraph? GetParsedGraph()
    {
        string? raw = EmbeddedActionMap;
        if (string.IsNullOrEmpty(raw))
            return null;

        var cached = Volatile.Read(ref _cachedGraph);
        if (cached != null && ReferenceEquals(cached.Source, raw))
            return cached.Graph;

        lock (_parseLock)
        {
            raw = EmbeddedActionMap;
            if (string.IsNullOrEmpty(raw))
                return null;

            cached = Volatile.Read(ref _cachedGraph);
            if (cached != null && (ReferenceEquals(cached.Source, raw) || string.Equals(cached.Source, raw, StringComparison.Ordinal)))
            {
                Volatile.Write(ref _cachedGraph, cached with { Source = raw });
                return cached.Graph;
            }

            var parsed = ParsedLevelScriptGraph.Parse(raw);
            Volatile.Write(ref _cachedGraph, new CachedGraph(raw, parsed));
            return parsed;
        }
    }

    [JsonPropertyName("startShapeList")]
    public List<LvShape> StartShapeList { get; set; } = [];

    [JsonPropertyName("activeShapeList")]
    public List<LvShape> ActiveShapeList { get; set; } = [];

    [JsonPropertyName("properties")]
    public List<LvProperty> Properties { get; set; } = [];
}

public sealed class LvVector3
{
    [JsonPropertyName("x")]
    public float X { get; set; }

    [JsonPropertyName("y")]
    public float Y { get; set; }

    [JsonPropertyName("z")]
    public float Z { get; set; }
}

public class LvEntityBase
{
    [JsonIgnore]
    public string SourceFile { get; internal set; } = string.Empty;

    [JsonIgnore]
    internal bool RetireAfterHubRebuild { get; set; }

    [JsonPropertyName("levelLogicId")]
    public ulong LevelLogicId { get; set; }

    [JsonPropertyName("entityType")]
    public int EntityType { get; set; }

    [JsonPropertyName("entityDataIdKey")]
    public string EntityDataIdKey { get; set; } = string.Empty;

    [JsonPropertyName("defaultHide")]
    public bool DefaultHide { get; set; }

    [JsonPropertyName("belongLevelScriptId")]
    public int BelongLevelScriptId { get; set; }

    [JsonPropertyName("position")]
    public LvVector3 Position { get; set; } = new();

    [JsonPropertyName("rotation")]
    public LvVector3 Rotation { get; set; } = new();

    [JsonPropertyName("scale")]
    public LvVector3 Scale { get; set; } = new() { X = 1, Y = 1, Z = 1 };
}

public sealed class LvEnemy : LvEntityBase
{
    [JsonPropertyName("level")]
    public int Level { get; set; } = 1;

    [JsonPropertyName("respawnable")]
    public bool Respawnable { get; set; }

    [JsonPropertyName("enemyGroupId")]
    public int EnemyGroupId { get; set; }
}

public sealed class LvInteractive : LvEntityBase
{
    internal bool IsQuestDemandArea => DefaultHide &&
        EntityDataIdKey is "int_mission_area" or "int_mission_area_box" or "int_mission_area_sphere";

    // Derived from the complete merged scene. Never rewrite original defaultHide
    // or persist reconstruction as death, an explicit Hide, or a property value.
    [JsonIgnore]
    public bool ReconstructedBarrierExclusion { get; internal set; }

    [JsonPropertyName("properties")]
    public List<LvProperty> Properties { get; set; } = [];

    [JsonPropertyName("componentProperties")]
    public Dictionary<string, List<LvProperty>> ComponentProperties { get; set; } = [];
}

public sealed class LvNpc : LvEntityBase
{
}

public sealed class LvProperty
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public LvPropertyValue? Value { get; set; }
}

public sealed class LvPropertyValue
{
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("valueArray")]
    public List<LvPropertyArrayItem> ValueArray { get; set; } = [];
}

public sealed class LvPropertyArrayItem
{
    [JsonPropertyName("valueBit64")]
    public long ValueBit64 { get; set; }

    [JsonPropertyName("valueString")]
    public string? ValueString { get; set; }
}

public sealed class SceneData
{
    public List<LvFactoryRegion> FactoryRegions { get; } = [];
    public string SceneId { get; init; } = string.Empty;
    public List<LvEnemy> Enemies { get; } = [];
    public List<LvInteractive> Interactives { get; } = [];
    public List<LvNpc> Npcs { get; } = [];
    public List<LvLevelScript> LevelScripts { get; } = [];

    public Dictionary<ulong, LvEnemy> EnemiesById { get; } = [];
    public Dictionary<ulong, LvInteractive> InteractivesById { get; } = [];
    public Dictionary<ulong, LvNpc> NpcsById { get; } = [];
    public Dictionary<int, LvLevelScript> ScriptsById { get; } = [];

    public void RebuildIndexes()
    {
        EnemiesById.Clear();
        foreach (var e in Enemies) EnemiesById[e.LevelLogicId] = e;
        InteractivesById.Clear();
        foreach (var i in Interactives) InteractivesById[i.LevelLogicId] = i;
        NpcsById.Clear();
        foreach (var n in Npcs) NpcsById[n.LevelLogicId] = n;
        ScriptsById.Clear();
        foreach (var s in LevelScripts)
        {
            ScriptsById[s.ScriptId] = s;
            s.GetParsedGraph();
        }
    }

    public LvInteractive? FindInteractiveByMissionArea(string areaId)
    {
        if (string.IsNullOrEmpty(areaId)) return null;
        foreach (var item in Interactives)
        {
            foreach (var p in item.Properties)
            {
                if (p.Key == "mission_area_uid" &&
                    p.Value?.ValueArray.FirstOrDefault()?.ValueString is string s &&
                    string.Equals(s, areaId, StringComparison.Ordinal))
                    return item;
            }
        }
        return null;
    }

    /// <summary>
    /// Finds defaultHide scriptless interactives (belongLevelScriptId == 0) whose 'reward_quest_*'
    /// reward key grants any item required by an active quest in this scene.
    /// </summary>
    public List<ulong> FindHiddenQuestRewardInteractives(
        IEnumerable<string> requiredItemIds,
        IReadOnlyDictionary<string, RewardDef> rewards)
    {
        var itemSet = new HashSet<string>(requiredItemIds, StringComparer.OrdinalIgnoreCase);
        if (itemSet.Count == 0) return [];

        var matched = new List<ulong>();
        foreach (var inter in Interactives)
        {
            if (!inter.DefaultHide || inter.BelongLevelScriptId != 0)
                continue;

            string? key = inter.Properties
                .FirstOrDefault(p => p.Key == "key")
                ?.Value?.ValueArray.FirstOrDefault()?.ValueString;
            if (string.IsNullOrEmpty(key) ||
                !key.StartsWith("reward_quest_", StringComparison.OrdinalIgnoreCase) ||
                !rewards.TryGetValue(key, out var reward))
                continue;

            if (reward.ItemBundles.Any(b => itemSet.Contains(b.Id)))
                matched.Add(inter.LevelLogicId);
        }
        return matched;
    }
}
