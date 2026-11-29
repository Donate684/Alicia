namespace Alicia.Server.Data;

// Reconstruction from exact authored enemy-template/level sets. No ID suffix,
// difficulty ordinal, scene allowlist or nearest-enemy inference.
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
        if (owners.Count < 2) return null;
        var matches = owners.Where(group => group.All(e => tables.EnemyTemplateIds.ContainsKey(e.EntityDataIdKey)) &&
            expected.SetEquals(group.Select(e => (tables.EnemyTemplateIds[e.EntityDataIdKey], e.Level)))).ToList();
        return matches.Count == 1 ? new(matches[0].Key, owners.Where(g => g.Key != matches[0].Key).Select(g => g.Key).ToHashSet()) : null;
    }
}
