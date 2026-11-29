// Conservative extraction of zero-objective stages whose ONLY client port is
// OnStart -> one literal terminal StartDialogAction. No waits/branches/continuations.
// node Restore-MissionDialogCompletions.cjs <source-dir> <catalog> <output-json> <audit-json>
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const [directory, catalogFile, output, audit] = process.argv.slice(2);
const hash = b => crypto.createHash('sha256').update(b).digest('hex');
const catalogBytes = fs.readFileSync(catalogFile), catalog = JSON.parse(catalogBytes);
const result = { Version: 1, CatalogSha256: hash(catalogBytes), Entries: [] }, findings = [];
// Reuse the existing original managed-reference reader; it validates action IDs
// and preserves reference bodies. Do not parse catalog strings as action graphs.
const reader = fs.readFileSync(path.join(__dirname, 'Inspect-MissionStartActions.cjs'), 'utf8');
const prefix = reader.slice(0, reader.indexOf('const result = [];'));
for (const [missionId, mission] of Object.entries(catalog.Missions)) {
    const json = path.join(directory, missionId + '.json'), tail = path.join(directory, missionId + '.tail');
    if (!fs.existsSync(json) || !fs.existsSync(tail)) continue;
    const original = JSON.parse(fs.readFileSync(json));
    if (original.m_Name !== missionId) throw Error('Wrong mission source ' + missionId);
    let parsed;
    try {
        parsed = new Function('require', 'process', prefix + '\nreturn { actions, source, stringAt };')
            (require, { argv: ['node', 'tool', json, tail] });
    } catch (error) { findings.push({ MissionId: missionId, Reason: 'reference-parser: ' + error.message }); continue; }
    for (const quest of original.questDic._valueData) {
        const definition = mission.Quests.find(q => q.QuestId === quest.questId);
        if (!definition || definition.Objectives.length || !definition.AutoSucceed || definition.Hidden ||
            quest.objectiveList.length || quest.autoSucceed !== 1 || quest.isHidden !== 0) continue;
        const ports = original.clientActionMap._keyData.map((key, index) => ({ key, index }))
            .filter(p => p.key.questId === quest.questId);
        if (ports.length !== 1 || ports[0].key.actionEnum !== 0) continue;
        const action = parsed.actions.get(original.clientActionMap._valueData[ports[0].index]);
        if (action?.type !== 'StartDialogAction' || action.next !== -1 || action.ref.body.length < 40) continue;
        const body = action.ref.body;
        // Typed StartDialogAction layout: base16, serialized bool parameter12,
        // string source at28, length-prefixed literal at32. Dynamic IDs excluded.
        if (body.readInt32LE(16) !== 0 || body.readInt32LE(28) !== 0) continue;
        const dialogId = parsed.stringAt(action.ref.start + 32).text;
        if (!/^dlg_[\w]+$/.test(dialogId)) continue;
        if (definition.CompletionDialogId && definition.CompletionDialogId !== dialogId)
            throw Error('Conflicting catalog dialog ' + quest.questId);
        result.Entries.push({ MissionId: missionId, QuestId: quest.questId, DialogId: dialogId,
            SceneId: mission.SceneId || '', ActionId: action.id, SourceJsonSha256: hash(fs.readFileSync(json)),
            SourceTailSha256: hash(fs.readFileSync(tail)) });
    }
}
result.Entries.sort((a,b) => a.QuestId.localeCompare(b.QuestId, 'en'));
fs.writeFileSync(output, JSON.stringify(result, null, 2) + '\n');
fs.writeFileSync(audit, JSON.stringify({ ...result, Findings: findings }, null, 2) + '\n');
console.log(JSON.stringify({ entries: result.Entries.length, missions: new Set(result.Entries.map(e=>e.MissionId)).size,
    current: result.Entries.filter(e=>e.QuestId==='mission_mai_e1m7_q7'), findings: findings.length }));
