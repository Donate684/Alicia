namespace Alicia.Server.Data;

public sealed class DungeonDefinition
{
    public string DungeonId { get; set; } = "";
    public string SceneId { get; set; } = "";
    public string DungeonType { get; set; } = "";
    public string MarkInstId { get; set; } = "";
    public string RewardId { get; set; } = "";
    public uint CostStamina { get; set; }
    public List<string> EnemyIds { get; set; } = [];
    public List<int> EnemyLevels { get; set; } = [];
    public List<DungeonUnlockCondition> UnlockConditions { get; set; } = [];
}

public sealed class DungeonUnlockCondition
{
    public string UnlockType { get; set; } = "";
    public string UnlockArg { get; set; } = "";
}

public sealed class DungeonSaveState
{
    public DungeonRunState? ActiveRun { get; set; }
    public HashSet<string> PassedDungeonIds { get; set; } = new(StringComparer.Ordinal);
}

public sealed class DungeonRunState
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Completed { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool RewardClaimed { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardClaimKey { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public long RewardLeaveTs { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CrisisRiftProgress? Crisis { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public DangerRiftProgress? Danger { get; set; }
    public bool Failed { get; set; }
    public string DungeonId { get; set; } = "";
    public string SceneName { get; set; } = "";
    public string ReturnScene { get; set; } = "";
    public Alicia.Core.Network.Packets.Vector ReturnPosition { get; set; } = new();
    public Alicia.Core.Network.Packets.Vector ReturnRotation { get; set; } = new();
    public List<ulong> CharTeam { get; set; } = [];
    public int TeamIndex { get; set; }
}

public sealed record CrisisRiftProgress(int Wave, long DueAt, Dictionary<ulong, ulong> Alive);
public sealed record DangerRiftProgress(bool Started, long DueAt, Dictionary<ulong, ulong> Alive);

public sealed class DungeonTypeDefinition
{
    public bool OnceReward { get; set; }
}
