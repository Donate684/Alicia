using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

/// <summary>Value comparison for property-change events; a repeated set is not a new change.</summary>
public static class DynamicParameterValues
{
    public static bool Same(DynamicParameter? first, DynamicParameter second) => first != null &&
        first.ValueType == second.ValueType && first.RealType == second.RealType &&
        first.ValueBoolList.SequenceEqual(second.ValueBoolList) &&
        first.ValueIntList.SequenceEqual(second.ValueIntList) &&
        first.ValueFloatList.SequenceEqual(second.ValueFloatList) &&
        first.ValueStringList.SequenceEqual(second.ValueStringList);
}
