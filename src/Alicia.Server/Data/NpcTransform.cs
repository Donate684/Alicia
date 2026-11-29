using Alicia.Core.Network.Packets;

namespace Alicia.Server.Data;

public sealed class NpcTransform
{
    public Vector Position { get; set; } = new();
    public Vector Rotation { get; set; } = new();
    public NpcTransform Copy() => new()
    {
        Position = new(Position.X, Position.Y, Position.Z),
        Rotation = new(Rotation.X, Rotation.Y, Rotation.Z)
    };
}
