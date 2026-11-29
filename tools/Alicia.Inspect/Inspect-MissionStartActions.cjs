// Read-only triage for the original MonoBehaviour JSON + managed-reference tail.
// node Inspect-MissionStartActions.cjs <mission.json> <mission.tail> [questId]
// Requires original type-tree export, not missions_catalog.json. This reports
// graph facts; it does not authorize completion of an arbitrary empty quest.
const fs = require('node:fs');
const crypto = require('node:crypto');
const [jsonPath, tailPath, questFilter] = process.argv.slice(2);
if (!jsonPath || !tailPath) throw Error('Expected original mission.json and mission.tail');
const sourceBytes = fs.readFileSync(jsonPath);
const source = JSON.parse(sourceBytes);
const buffer = fs.readFileSync(tailPath);
function stringAt(offset) {
    const length = buffer.readInt32LE(offset);
    if (length < 0 || length > 256 || offset + 4 + length > buffer.length) throw Error('Invalid string');
    return { text: buffer.toString('utf8', offset + 4, offset + 4 + length), next: (offset + 4 + length + 3) & ~3 };
}
const headers = [];
for (let offset = 4; offset + 20 < buffer.length; offset += 4) {
    const rid = Number(buffer.readBigInt64LE(offset));
    // This exporter uses small sequential managed-reference IDs. A 64-bit word
    // spanning the header's preceding count/string must not become another RID.
    if (rid < 1000 || rid > 1_000_000 || !Number.isSafeInteger(rid)) continue;
    try {
        const type = stringAt(offset + 8), namespace = stringAt(type.next), assembly = stringAt(namespace.next);
        if (!/^[\w.<>+]+$/.test(type.text) || !/^[\w.]*$/.test(namespace.text) || !/Assembly|Beyond/.test(assembly.text)) continue;
        headers.push({ offset, rid, type: type.text, start: assembly.next });
    } catch { /* Not a reference header. */ }
}
const refs = new Map(headers.map((header, index) => [header.rid, { ...header,
    body: buffer.subarray(header.start, headers[index + 1]?.offset ?? buffer.length) }]));
const actions = new Map();
for (const { rid } of source.dataMap.actionList) {
    const ref = refs.get(rid);
    if (!ref || ref.body.length < 16) throw Error(`Missing action reference ${rid}`);
    const id = ref.body.readInt32LE(0), next = ref.body.readInt32LE(8);
    if (!Number.isSafeInteger(id) || !Number.isSafeInteger(next) || actions.has(id)) throw Error('Invalid/duplicate action ID');
    actions.set(id, { id, next, rid, type: ref.type, ref });
}
const result = [];
// No action-map entry is itself useful source evidence for setup quests. Check
// every action port, not only OnStart; absence must not mean a failed parse.
for (const quest of source.questDic._valueData) {
    if (questFilter && quest.questId !== questFilter) continue;
    if (source.clientActionMap._keyData.some(key => key.questId === quest.questId)) continue;
    result.push({ questId: quest.questId, noClientActions: true,
        triggerFlags: quest.questStartTriggerReason, autoSucceed: quest.autoSucceed,
        hidden: quest.isHidden, objectives: quest.objectiveList.length,
        requireLevel: quest.isQuestOnStartRequireLevelId, requireArea: quest.isQuestOnStartRequireMissionArea,
        firstVisible: source.questDic._valueData.find(q => !q.isHidden) === quest, chain: [] });
}
for (let index = 0; index < source.clientActionMap._keyData.length; index++) {
    const key = source.clientActionMap._keyData[index];
    if (questFilter && key.questId !== questFilter) continue;
    const quest = source.questDic._valueData.find(q => q.questId === key.questId);
    let id = source.clientActionMap._valueData[index];
    const seen = new Set(), chain = [];
    while (id !== -1) {
        if (seen.has(id) || chain.length >= 128) { chain.push({ blocked: 'cycle/bound', id }); break; }
        seen.add(id);
        const action = actions.get(id);
        if (!action) { chain.push({ blocked: 'missing action', id }); break; }
        const node = { id, next: action.next, rid: action.rid, type: action.type };
        // Only these two layouts and native nonblocking contracts are verified.
        if (!['PlayAudio', 'PlayRadio'].includes(action.type)) {
            chain.push({ ...node, blocked: 'not a verified presentation action' }); break;
        }
        node.resource = stringAt(action.ref.start + 16).text;
        chain.push(node); id = action.next;
    }
    result.push({ questId: key.questId, actionEnum: key.actionEnum, triggerFlags: quest?.questStartTriggerReason,
        autoSucceed: quest?.autoSucceed, hidden: quest?.isHidden, objectives: quest?.objectiveList.length,
        requireLevel: quest?.isQuestOnStartRequireLevelId, requireArea: quest?.isQuestOnStartRequireMissionArea,
        completeVerifiedChain: chain.length > 0 && chain.every(n => !n.blocked), chain });
}
console.log(JSON.stringify({ mission: source.m_Name,
    jsonSha256: crypto.createHash('sha256').update(sourceBytes).digest('hex'),
    tailSha256: crypto.createHash('sha256').update(buffer).digest('hex'), results: result }, null, 2));
