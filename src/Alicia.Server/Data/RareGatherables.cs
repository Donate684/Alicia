namespace Alicia.Server.Data;

public static class RareGatherables
{
    private static readonly Dictionary<string, string> DoodadIds = new(StringComparer.Ordinal)
    {
        ["int_doodad_orgplant_1"] = "picks_orgplant_1",
        ["int_doodad_orgplant_2"] = "picks_orgplant_2",
        ["int_doodad_orgplant_3"] = "picks_orgplant_3",
        ["int_doodad_mushroom_1"] = "picks_mushroom_1",
        ["int_doodad_mushroom_2"] = "picks_mushroom_2",
        ["int_doodad_mushroom_3"] = "picks_mushroom_3"
    };

    public static string? GetDoodadId(LvInteractive? actor)
    {
        return actor != null && DoodadIds.TryGetValue(actor.EntityDataIdKey, out var expected) &&
            actor.Properties.Any(property => property.Key == "doodad_id" &&
            property.Value?.ValueArray.FirstOrDefault()?.ValueString == expected) ? expected : null;
    }

    public static bool IsDoodad(string id) => DoodadIds.Values.Contains(id, StringComparer.OrdinalIgnoreCase);
}
