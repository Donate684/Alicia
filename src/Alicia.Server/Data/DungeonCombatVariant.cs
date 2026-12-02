namespace Alicia.Server.Data;

// Compare authored enemy-template/level sets, with a reviewed catalog discrepancy in dg011.
public sealed record DungeonCombatVariant(int SelectedScript, HashSet<int> ExcludedScripts)
{
    public static DungeonCombatVariant? Resolve(DungeonDefinition dungeon, SceneData scene, TableAssetsLoader tables)
    {
        if (dungeon.SceneId != scene.SceneId || dungeon.EnemyIds.Count == 0 ||
            dungeon.EnemyIds.Count != dungeon.EnemyLevels.Count) return null;
        var expected = new HashSet<(string, int)>();
        for (int i = 0; i < dungeon.EnemyIds.Count; i++)
        {
            if (!tables.EnemyTemplateIds.TryGetValue(dungeon.EnemyIds[i], out var template) || dungeon.EnemyLevels[i] <= 0) return null;
            expected.Add((template, dungeon.EnemyLevels[i]));
        }
        var owners = scene.Enemies.Where(e => e.BelongLevelScriptId > 0).GroupBy(e => e.BelongLevelScriptId).ToList();
        if (owners.Count == 0) return null;
        var matches = FindMatches(expected);
        if (matches.Count == 0 && scene.SceneId == "map01_dg011" && TryReconcileWeaponPreview(dungeon, expected))
            matches = FindMatches(expected);
        return matches.Count == 1 ? new(matches[0].Key, owners.Where(g => g.Key != matches[0].Key).Select(g => g.Key).ToHashSet()) : null;

        List<IGrouping<int, LvEnemy>> FindMatches(HashSet<(string, int)> signature) => owners.Where(group =>
            group.All(e => tables.EnemyTemplateIds.ContainsKey(e.EntityDataIdKey)) &&
            signature.SetEquals(group.Select(e => (tables.EnemyTemplateIds[e.EntityDataIdKey], e.Level)))).ToList();
    }

    private static bool TryReconcileWeaponPreview(DungeonDefinition dungeon, HashSet<(string, int)> expected)
    {
        const string horn = "eny_0023_aghornb";
        const string ranged = "eny_0026_agrange2";
        int level = dungeon.EnemyLevels[0];
        var preview = new HashSet<(string, int)>
        {
            ("eny_0021_agmelee", level), ("eny_0022_agmelee2", level),
            ("eny_0025_agrange", level), (ranged, level), (horn, level)
        };

        // Horn appears only in the ascension encounters. Cannon and scorpion appear only in weapon EXP.
        if (dungeon.DungeonId is "dung01_wpbreak01" or "dung01_wpbreak02" or "dung01_wpbreak03" or "dung01_wpbreak04" &&
            expected.SetEquals(preview))
            return expected.Remove((ranged, level));

        preview.Add(("eny_0027_agscorp", level));
        preview.Add(("eny_0039_agcanno", level));
        return dungeon.DungeonId is "dung01_wpexp01" or "dung01_wpexp02" or "dung01_wpexp03" or "dung01_wpexp04" &&
            expected.SetEquals(preview) && expected.Remove((horn, level));
    }
}
