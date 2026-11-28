// Extract only public NPC participants. Private actors belong to the client's
// dialog lifecycle and must not be duplicated as permanent server NPCs.
// Input index: [{ id: "dlg_...", bundle: "main/....ab" }].
// node Restore-DialogSceneActors.cjs SOURCE_DIR INDEX_JSON OUTPUT_JSON
const fs = require('node:fs');
const path = require('node:path');
const [directory, indexFile, output] = process.argv.slice(2);
if (!directory || !indexFile || !output) throw Error('Expected source directory, source index and output file');
const index = JSON.parse(fs.readFileSync(indexFile, 'utf8'));
const result = {};
let checked = 0;
for (const entry of [...index].sort((a, b) => a.id.localeCompare(b.id, 'en'))) {
    const source = JSON.parse(fs.readFileSync(path.join(directory, entry.id + '.json'), 'utf8'));
    if (source.m_Name !== entry.id) throw Error(`Wrong source: ${entry.id}`);
    const graph = JSON.parse(source._serializedGraph);
    if (!Array.isArray(graph.derivedData?.actors)) throw Error(`Missing actor list: ${entry.id}`);
    const ids = [...new Set(graph.derivedData.actors.filter(a => a.actorType === 256)
        .map(a => a.actorId))].sort();
    if (ids.some(id => typeof id !== 'string' || !id.startsWith('npc_'))) throw Error(`Invalid NPC: ${entry.id}`);
    if (ids.length) result[entry.id] = { SourceBundle: entry.bundle, NpcIds: ids };
    checked++;
}
const text = JSON.stringify(result, null, 2) + '\n';
const changed = !fs.existsSync(output) || fs.readFileSync(output, 'utf8') !== text;
if (changed) {
    fs.writeFileSync(output + '.tmp', text);
    fs.renameSync(output + '.tmp', output);
}
console.log(JSON.stringify({ checked, dialogsWithSceneNpcs: Object.keys(result).length,
    npcReferences: Object.values(result).reduce((count, d) => count + d.NpcIds.length, 0), changed }));
