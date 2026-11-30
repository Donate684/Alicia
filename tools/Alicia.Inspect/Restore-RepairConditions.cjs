// Recover literal CheckRepairBuilding parameters from original typed mission tails.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const [source, catalogPath, output] = process.argv.slice(2);
const hash = b => crypto.createHash('sha256').update(b).digest('hex');
const catalogBytes = fs.readFileSync(catalogPath), catalog = JSON.parse(catalogBytes);
const reader = fs.readFileSync(path.join(__dirname, 'Inspect-MissionStartActions.cjs'), 'utf8');
const prefix = reader.slice(0, reader.indexOf('const result = [];'));
const result = { Version: 1, CatalogSha256: hash(catalogBytes), Entries: [] };
for (const [missionId, mission] of Object.entries(catalog.Missions)) {
    const file = path.join(source, missionId + '.json'), tail = path.join(source, missionId + '.tail');
    if (!fs.existsSync(file) || !fs.existsSync(tail)) continue;
    const { refs } = new Function('require', 'process', prefix + ';return {refs};')
        (require, { argv: ['node', 'tool', file, tail] });
    for (const [rid, ref] of refs) {
        if (ref.type !== 'CheckRepairBuilding') continue;
        const b = ref.body; let offset = 0;
        function int() { const n = b.readInt32LE(offset); offset += 4; return n; }
        function str() {
            const n = int(); if (n < 0 || n > 4096 || offset + n > b.length) throw Error('Invalid string');
            const s = b.toString('utf8', offset, offset + n); offset = (offset + n + 3) & ~3; return s;
        }
        const conditionId = str();
        if (int() !== 0) throw Error('Dynamic repair value');
        const repairId = str();
        if (!repairId || str() !== '' || int() !== 0 || offset !== b.length) throw Error('Nonliteral repair reference');
        for (const quest of mission.Quests) for (const objective of quest.Objectives) {
            function find(c) { return c && (c.ConditionId === conditionId ? c : (c.SubConditions ?? []).map(find).find(Boolean)); }
            if (find(objective.Condition)?.Type !== ref.type) continue;
            result.Entries.push({ MissionId: missionId, QuestId: quest.QuestId, ConditionId: conditionId,
                RepairId: repairId, Rid: rid, SourceJsonSha256: hash(fs.readFileSync(file)), SourceTailSha256: hash(fs.readFileSync(tail)) });
        }
    }
}
fs.writeFileSync(output, JSON.stringify(result, null, 2) + '\n');
console.log(`Recovered ${result.Entries.length} literal repair conditions.`);
