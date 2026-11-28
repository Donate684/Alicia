namespace Alicia.Server.Data;

/// <summary>Original objective tracking references, separate from completion conditions.</summary>
public sealed class QuestTrackingDefinition
{
    public string Type { get; init; } = string.Empty;
    public string SceneId { get; init; } = string.Empty;
    public float Radius { get; init; }
    public ulong EntityId { get; init; }
    public string? NpcId { get; init; }
    public Alicia.Core.Network.Packets.Vector? Position { get; init; }
}
