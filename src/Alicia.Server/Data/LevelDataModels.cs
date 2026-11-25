using System.Text.Json.Serialization;

namespace Alicia.Server.Data;

public sealed class LvDataFile
{
    [JsonPropertyName("sceneId")]
    public string SceneId { get; set; } = string.Empty;

    [JsonPropertyName("enemies")]
    public List<LvEnemy> Enemies { get; set; } = [];

    [JsonPropertyName("interactives")]
    public List<LvInteractive> Interactives { get; set; } = [];

    [JsonPropertyName("npcs")]
    public List<LvNpc> Npcs { get; set; } = [];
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
    [JsonPropertyName("levelLogicId")]
    public ulong LevelLogicId { get; set; }

    [JsonPropertyName("entityType")]
    public int EntityType { get; set; }

    [JsonPropertyName("entityDataIdKey")]
    public string EntityDataIdKey { get; set; } = string.Empty;

    [JsonPropertyName("defaultHide")]
    public bool DefaultHide { get; set; }

    [JsonPropertyName("position")]
    public LvVector3 Position { get; set; } = new();

    [JsonPropertyName("rotation")]
    public LvVector3 Rotation { get; set; } = new();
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
    [JsonPropertyName("properties")]
    public List<LvProperty> Properties { get; set; } = [];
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
    public string SceneId { get; init; } = string.Empty;
    public List<LvEnemy> Enemies { get; } = [];
    public List<LvInteractive> Interactives { get; } = [];
    public List<LvNpc> Npcs { get; } = [];
}
