namespace Alicia.Server.Data;

public sealed class FactoryMinerDef
{
    public int Speed { get; set; }
    public bool HasDroneMode { get; set; }
    public long TransferCD { get; set; }
    public List<string> Mineable { get; set; } = [];
}

public sealed record FactoryMineAnchor(string Scene, string Region, string Prototype, string Item, int X, int Y);
