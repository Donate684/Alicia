// Structural evidence for shared-scene combat variants; not original server rules.
// node Audit-DungeonVariants.cjs <assets> <output.json>
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const [assets, output] = process.argv.slice(2);
const sources = {};
function read(relative) {
    const bytes = fs.readFileSync(path.join(assets, relative));
    sources[relative] = crypto.createHash('sha256').update(bytes).digest('hex');
    return JSON.parse(bytes);
}
const dungeons = read('tables/DungeonTable.json'), identities = read('tables/Enemy.json').enemyTable;
const levelDirectory = 'config/level_data';
const levelFiles = fs.readdirSync(path.join(assets, levelDirectory)).filter(file => /lv_data.*\.json$/.test(file)).sort();
const scenes = new Map(), entries = [];
const canonical = id => identities[id]?.enemyId === id ? identities[id].templateId : undefined;
function signature(pairs) { return [...new Set(pairs.map(([id, level]) => id + ':' + level))].sort().join('|'); }
for (const dungeon of Object.values(dungeons)) {
    if (!scenes.has(dungeon.sceneId)) {
        const parts = levelFiles.filter(file => file.startsWith(dungeon.sceneId + '_'))
            .map(file => read(`${levelDirectory}/${file}`)).filter(part => part.sceneId === dungeon.sceneId);
        scenes.set(dungeon.sceneId, {
            enemies: parts.flatMap(part => part.enemies ?? []),
            scripts: new Map(parts.flatMap(part => (part.levelScripts ?? []).map(script => [script.scriptId, script])))
        });
    }
    const scene = scenes.get(dungeon.sceneId), owners = new Map();
    for (const enemy of scene.enemies) {
        if (enemy.belongLevelScriptId <= 0) continue;
        if (!owners.has(enemy.belongLevelScriptId)) owners.set(enemy.belongLevelScriptId, []);
        owners.get(enemy.belongLevelScriptId).push(enemy);
    }
    const valid = dungeon.enemyIds.length > 0 && dungeon.enemyIds.length === dungeon.enemyLevels.length &&
        dungeon.enemyIds.every((id, i) => canonical(id) && dungeon.enemyLevels[i] > 0);
    const expected = valid ? signature(dungeon.enemyIds.map((id, i) => [canonical(id), dungeon.enemyLevels[i]])) : '';
    const matches = valid ? [...owners].filter(([, enemies]) =>
        enemies.every(e => canonical(e.entityDataIdKey)) &&
        signature(enemies.map(e => [canonical(e.entityDataIdKey), e.level])) === expected).map(([id]) => id) : [];
    const graph = scene.scripts.get(matches[0])?.embeddedActionMap;
    const hasTemporaryEnemies = graph && JSON.parse(graph).dataMap?.actionList?.some(
        action => action.$type.split(',')[0].endsWith('.SpawnTempEnemy'));
    entries.push({ dungeonId: dungeon.dungeonId, scene: dungeon.sceneId, expected, ownerGroups: owners.size,
        selectedScript: matches.length === 1 ? matches[0] : null,
        hasTemporaryEnemies: Boolean(hasTemporaryEnemies),
        excludedScripts: matches.length === 1 ? [...owners.keys()].filter(id => id !== matches[0]) : [],
        status: matches.length === 1 ? 'unique-exact-source-set-reconstruction' :
            owners.size === 0 && dungeon.enemyIds.length === 0 ? 'puzzle-no-combat-owner' : 'no-unique-exact-match' });
}
fs.writeFileSync(output, JSON.stringify({ version: 2, sources, entries }, null, 2) + '\n');
console.log(JSON.stringify(entries.reduce((counts, e) => ({ ...counts, [e.status]: (counts[e.status] || 0) + 1 }), {})));
