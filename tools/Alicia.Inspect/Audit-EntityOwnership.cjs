// Read-only cross-map ownership triage. Missing exported references are unknown,
// never authority to remove a barrier or reveal an object.
// node Audit-EntityOwnership.cjs <assets-root> <output-directory>
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const [root, output] = process.argv.slice(2);
if (!root || !output) throw Error('Expected assets root and output directory');
const directory = path.join(root, 'config', 'level_data');
const scenes = new Map(), fingerprints = {}, issues = [];
const hash = bytes => crypto.createHash('sha256').update(bytes).digest('hex');
for (const file of fs.readdirSync(directory).filter(f => f.endsWith('.json')).sort()) {
    const bytes = fs.readFileSync(path.join(directory, file));
    const data = JSON.parse(bytes);
    fingerprints[file] = hash(bytes);
    if (!scenes.has(data.sceneId)) scenes.set(data.sceneId, { entities: [], scripts: [], sources: [] });
    const scene = scenes.get(data.sceneId);
    scene.sources.push(file);
    for (const kind of ['enemies', 'npcs', 'interactives'])
        for (const entity of data[kind] || []) scene.entities.push({ ...entity, source: file, kind });
    for (const script of data.levelScripts || []) scene.scripts.push({ ...script, source: file });
}
function logicIds(value, found = new Set()) {
    if (Array.isArray(value)) for (const child of value) logicIds(child, found);
    else if (value && typeof value === 'object') {
        if (Number.isSafeInteger(value.logicId) && value.logicId > 0) found.add(value.logicId);
        for (const child of Object.values(value)) logicIds(child, found);
    }
    return found;
}
const entities = [];
for (const [sceneId, scene] of scenes) {
    const references = new Map();
    let unresolved = false;
    for (const script of scene.scripts) {
        if (!script.embeddedActionMap) {
            if (script.refActionMapPath) {
                unresolved = true;
                issues.push(`${sceneId}/${script.scriptId}: unavailable external graph ${script.refActionMapPath}`);
            }
            continue;
        }
        let graph;
        try { graph = JSON.parse(script.embeddedActionMap); }
        catch (error) { unresolved = true; issues.push(`${sceneId}/${script.scriptId}: ${error.message}`); continue; }
        for (const id of logicIds(graph)) {
            if (!references.has(id)) references.set(id, []);
            references.get(id).push({ script: script.scriptId, source: script.source,
                meaning: 'literal reference anywhere in graph; not proof of a reachable action or execution' });
        }
        // Initial typed entity lists have numeric valueBit64 entries rather than logicId objects.
        for (const entry of graph.paramBlackboard?.value || []) {
            if (entry.value?.type !== 13) continue;
            for (const value of entry.value.valueArray || []) {
                const id = value.valueBit64;
                if (!Number.isSafeInteger(id) || id <= 0) continue;
                if (!references.has(id)) references.set(id, []);
                references.get(id).push({ script: script.scriptId, source: script.source,
                    meaning: `initial type13 blackboard ${entry.key}; not proof of a reachable action or execution` });
            }
        }
    }
    const networkLocks = scene.entities.filter(e => e.entityDataIdKey === 'int_barrierwall_questlocknetwork');
    for (const entity of scene.entities) {
        const refs = references.get(entity.levelLogicId) || [];
        const owner = entity.belongLevelScriptId || 0;
        const property = key => entity.properties?.find(p => p.key === key)?.value?.valueArray?.[0];
        const enabled = property('is_enabled')?.valueBit64;
        entities.push({ scene: sceneId, id: entity.levelLogicId, template: entity.entityDataIdKey,
            kind: entity.kind, source: entity.source, defaultHide: !!entity.defaultHide,
            ownerScript: owner, position: entity.position, rotation: entity.rotation, scale: entity.scale,
            initialEnabled: enabled === undefined ? null : enabled !== 0,
            questId: property('quest_id')?.valueString || null,
            missionId: property('mission_id')?.valueString || null,
            literalGraphReferences: refs, sceneHasUnresolvedExternalGraphs: unresolved,
            classification: owner ? 'script-owned' : refs.length ? 'graph-referenced' :
                networkLocks.includes(entity) ? 'network-lock-properties' : 'no-exported-literal-owner',
            orphanEnabledAdvancedBarrierCandidate: !owner && !refs.length && !unresolved &&
                entity.entityDataIdKey.startsWith('int_barrierwall_adv') && !entity.defaultHide && enabled === 1,
            sceneHasNetworkLocks: networkLocks.length > 0 });
    }
}
const candidates = entities.filter(e => e.orphanEnabledAdvancedBarrierCandidate);
const report = { meaning: 'Exported structural evidence only. Dynamic references, template graphs and original server-only rules can own an unreferenced object. Candidate does not authorize removal. No spatial pairing is inferred.',
    fingerprints, issues, candidates, entities };
fs.mkdirSync(output, { recursive: true });
fs.writeFileSync(path.join(output, 'entity-ownership.json'), JSON.stringify(report, null, 2) + '\n');
fs.writeFileSync(path.join(output, 'ENTITY_OWNERSHIP.md'), '# Entity ownership triage\n\n' + report.meaning +
    `\n\nScenes: ${scenes.size}; entities: ${entities.length}; orphan enabled advanced barrier candidates: ${candidates.length}.\n\n` +
    '| Scene | ID | Template | Network locks on scene | Source |\n|---|---:|---|---|---|\n' +
    candidates.map(e => `| ${e.scene} | ${e.id} | ${e.template} | ${e.sceneHasNetworkLocks} | ${e.source} |`).join('\n') +
    '\n\nJSON preserves all entity kinds, original transforms, declared owners, literal references and source hashes. Absence of a literal owner is inconclusive; use script-audit, npc-audit and recorded traces for branch/runtime evidence.\n');
console.log(`Scenes=${scenes.size}, entities=${entities.length}, candidates=${candidates.length}, issues=${issues.length}`);
console.log(JSON.stringify(candidates.map(e => ({ scene: e.scene, id: e.id, networkLocks: e.sceneHasNetworkLocks }))));
