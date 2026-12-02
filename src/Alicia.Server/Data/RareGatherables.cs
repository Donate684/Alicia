namespace Alicia.Server.Data;

public static class RareGatherables
{
    public const int HarvestMultiplier = 10;
    private static readonly Dictionary<string, string> DoodadIds = new(StringComparer.Ordinal)
    {
        ["int_doodad_orgplant_1"] = "picks_orgplant_1",
        ["int_doodad_orgplant_2"] = "picks_orgplant_2",
        ["int_doodad_orgplant_3"] = "picks_orgplant_3",
        ["int_doodad_mushroom_1"] = "picks_mushroom_1",
        ["int_doodad_mushroom_2"] = "picks_mushroom_2",
        ["int_doodad_mushroom_3"] = "picks_mushroom_3"
    };

    public static bool RestoreAtLogin(WorldSaveState world, LevelDataLoader levels)
    {
        bool changed = world.DeadEntities.RemoveAll(id => IsFlower(world.SceneName, id)) > 0;
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in world.InactiveSceneEntityStates)
                changed |= state.Dead.RemoveWhere(id => IsFlower(scene, id)) > 0;
        return changed;

        bool IsFlower(string? scene, ulong id) => !string.IsNullOrWhiteSpace(scene) &&
            GetDoodadId(levels.GetScene(scene)?.InteractivesById.GetValueOrDefault(id)) != null;
    }

    public static string? GetDoodadId(LvInteractive? actor)
    {
        return actor != null && DoodadIds.TryGetValue(actor.EntityDataIdKey, out var expected) &&
            actor.Properties.Any(property => property.Key == "doodad_id" &&
            property.Value?.ValueArray.FirstOrDefault()?.ValueString == expected) ? expected : null;
    }

    public static bool IsDoodad(string id) => DoodadIds.Values.Contains(id, StringComparer.OrdinalIgnoreCase);
}
