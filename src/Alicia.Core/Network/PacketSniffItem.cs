using System;
using System.Collections.Generic;

namespace Alicia.Core.Network;

public record PacketSniffItem(
    DateTime Timestamp,
    string Direction,
    int CmdId,
    string CmdName,
    ulong SeqId,
    int BodyLength,
    string HexPreview,
    string Summary,
    string Detail = ""
);

/// <summary>
/// Resolves direction-aware <see cref="CmdId"/> names (distinguishing shared numeric IDs between Cs* and Sc*)
/// and identifies high-frequency heartbeat/movement traffic.
/// </summary>
public static class CmdIdHelper
{
    private static readonly Dictionary<int, string> InNames = BuildMap("Cs");
    private static readonly Dictionary<int, string> OutNames = BuildMap("Sc");

    private static Dictionary<int, string> BuildMap(string prefix)
    {
        var map = new Dictionary<int, string>();
        foreach (string name in Enum.GetNames<CmdId>())
        {
            if (!name.StartsWith(prefix, StringComparison.Ordinal))
                continue;
            int id = (int)Enum.Parse<CmdId>(name);
            map.TryAdd(id, name);
        }
        return map;
    }

    public static string ResolveName(string direction, int cmdId)
    {
        var preferred = string.Equals(direction, "IN", StringComparison.OrdinalIgnoreCase) ? InNames : OutNames;
        if (preferred.TryGetValue(cmdId, out string? name))
            return name;
        return Enum.IsDefined(typeof(CmdId), cmdId) ? ((CmdId)cmdId).ToString() : $"Cmd_{cmdId}";
    }

    public static bool IsNoiseCommand(string direction, int cmdId) =>
        cmdId == (int)CmdId.CsPing
        || (string.Equals(direction, "IN", StringComparison.OrdinalIgnoreCase) && cmdId == (int)CmdId.CsMoveObjectMove)
        || (string.Equals(direction, "OUT", StringComparison.OrdinalIgnoreCase) && cmdId == (int)CmdId.ScMoveObjectMove);
}
