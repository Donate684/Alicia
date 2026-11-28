// Restore objective tracking omitted by the original catalog exporter.
// Inputs: original mission MonoBehaviour JSON (without references) + raw .tail,
// exported with the original type tree. No client/save files are modified.
// node Restore-MissionTracking.cjs --source-dir DIR --catalog FILE [--write]
const fs = require('node:fs');
const path = require('node:path');

function argument(name) {
    const index = process.argv.indexOf(name);
    if (index < 0 || !process.argv[index + 1]) throw Error(`Missing ${name}`);
    return path.resolve(process.argv[index + 1]);
}

const sourceDir = argument('--source-dir');
const catalogPath = argument('--catalog');
const write = process.argv.includes('--write');
const original = fs.readFileSync(catalogPath, 'utf8');
const catalog = JSON.parse(original);
const newline = original.includes('\r\n') ? '\r\n' : '\n';
let text = original;
const statistics = { missions: 0, quests: 0, objectives: 0, changed: 0, types: {} };

function align(value) { return (value + 3) & ~3; }

function readString(buffer, offset, maximum = 65536) {
    if (offset + 4 > buffer.length) throw Error('String header outside reference');
    const length = buffer.readInt32LE(offset);
    if (length < 0 || length > maximum || offset + 4 + align(length) > buffer.length)
        throw Error('Invalid reference string length');
    return { value: buffer.toString('utf8', offset + 4, offset + 4 + length),
        next: offset + 4 + align(length) };
}

function references(buffer) {
    const records = [];
    for (let offset = 4; offset + 20 < buffer.length; offset += 4) {
        const rid = Number(buffer.readBigInt64LE(offset));
        if (rid < 1000 || !Number.isSafeInteger(rid)) continue;
        try {
            const type = readString(buffer, offset + 8, 80);
            if (!/^[\w.<>+]+$/.test(type.value)) continue;
            const namespace = readString(buffer, type.next, 120);
            if (!/^[\w.]*$/.test(namespace.value)) continue;
            const assembly = readString(buffer, namespace.next, 80);
            if (!/Assembly|Beyond/.test(assembly.value)) continue;
            records.push({ offset, rid, type: type.value, start: assembly.next });
        } catch { /* A candidate byte sequence is not necessarily metadata. */ }
    }
    return new Map(records.map((record, index) => [record.rid, {
        type: record.type,
        body: buffer.subarray(record.start, records[index + 1]?.offset ?? buffer.length)
    }]));
}

function decodeTracking(reference) {
    if (!reference) throw Error('Missing tracking reference');
    const { type, body } = reference;
    const scene = readString(body, 0);
    const result = { Type: type, SceneId: scene.value, Radius: body.readFloatLE(scene.next) };
    const offset = scene.next + 4;
    if (!Number.isFinite(result.Radius)) throw Error('Non-finite tracking radius');
    switch (type) {
        case 'EntityTrackingInfo':
            result.EntityId = Number(body.readBigUInt64LE(offset));
            if (!Number.isSafeInteger(result.EntityId)) throw Error('Entity ID exceeds integer precision');
            break;
        case 'NPCTrackingInfo':
            result.NpcId = readString(body, offset).value;
            break;
        case 'PosTrackingInfo':
            result.Position = { X: body.readFloatLE(offset), Y: body.readFloatLE(offset + 4), Z: body.readFloatLE(offset + 8) };
            if (!Object.values(result.Position).every(Number.isFinite)) throw Error('Non-finite tracking position');
            break;
        default:
            throw Error(`Unsupported original tracking type: ${type}`);
    }
    return result;
}

function objectiveTracking(reference, refs) {
    if (reference?.type !== 'Objective') throw Error('Missing original Objective reference');
    const description = readString(reference.body, 12);
    const countOffset = description.next + 8;
    const count = reference.body.readInt32LE(countOffset);
    if (count < 0 || count > 100 || countOffset + 4 + count * 8 > reference.body.length)
        throw Error('Invalid objective tracking count');
    return Array.from({ length: count }, (_, index) => {
        const rid = Number(reference.body.readBigInt64LE(countOffset + 4 + index * 8));
        if (rid === -2) return null; // Unity managed-reference null sentinel.
        if (!refs.has(rid)) throw Error(`Missing tracking reference ${rid}`);
        return decodeTracking(refs.get(rid));
    }).filter(Boolean);
}

function formattedObjective(objective) {
    return JSON.stringify(objective, null, 2).split('\n')
        .map((line, index) => index ? '            ' + line : line).join(newline);
}

function objectiveSpan(questPosition, wanted) {
    const array = text.indexOf('"Objectives": [', questPosition);
    let depth = 0, quoted = false, escaped = false, start = -1, index = 0;
    for (let offset = array + '"Objectives": ['.length; offset < text.length; offset++) {
        const ch = text[offset];
        if (quoted) {
            if (escaped) escaped = false;
            else if (ch === '\\') escaped = true;
            else if (ch === '"') quoted = false;
            continue;
        }
        if (ch === '"') quoted = true;
        else if (ch === '{') { if (depth++ === 0) start = offset; }
        else if (ch === '}' && --depth === 0) {
            if (index++ === wanted) return [start, offset + 1];
        } else if (ch === ']' && depth === 0) break;
    }
    throw Error('Cannot locate objective span');
}

for (const [missionId, mission] of Object.entries(catalog.Missions)) {
    const sourcePath = path.join(sourceDir, missionId + '.json');
    const tailPath = path.join(sourceDir, missionId + '.tail');
    if (!fs.existsSync(sourcePath) || !fs.existsSync(tailPath)) continue;
    const source = JSON.parse(fs.readFileSync(sourcePath, 'utf8'));
    if (source.m_Name !== missionId || !source.questDic?._valueData) throw Error(`Wrong source for ${missionId}`);
    const refs = references(fs.readFileSync(tailPath));
    statistics.missions++;
    for (const quest of mission.Quests) {
        const sourceQuest = source.questDic._valueData.find(item => item.questId === quest.QuestId);
        if (!sourceQuest || sourceQuest.objectiveList.length !== quest.Objectives.length)
            throw Error(`Objective count mismatch: ${quest.QuestId}`);
        statistics.quests++;
        for (let index = 0; index < quest.Objectives.length; index++) {
            const tracking = objectiveTracking(refs.get(sourceQuest.objectiveList[index].rid), refs);
            const objective = quest.Objectives[index];
            statistics.objectives++;
            for (const item of tracking) statistics.types[item.Type] = (statistics.types[item.Type] ?? 0) + 1;
            if (!tracking.length && !objective.Tracking) continue;
            if (JSON.stringify(tracking) === JSON.stringify(objective.Tracking)) continue;
            const missionPosition = text.indexOf(`    "${missionId}": {`);
            if (missionPosition < 0) throw Error(`Missing mission object: ${missionId}`);
            const position = text.indexOf(`"QuestId": "${quest.QuestId}"`, missionPosition);
            const [start, end] = objectiveSpan(position, index);
            const before = text.slice(start, end);
            const previousTracking = objective.Tracking;
            if (tracking.length) objective.Tracking = tracking;
            else delete objective.Tracking;
            let after = formattedObjective(objective);
            if (!previousTracking) {
                // Keep original escapes, numerical literals and property formatting.
                const indent = before.match(/\n( *)\}$/)[1];
                const propertyIndent = indent + '  ';
                const value = JSON.stringify(tracking, null, 2).split('\n')
                    .map((line, lineIndex) => lineIndex ? propertyIndent + line : line).join(newline);
                after = before.slice(0, before.lastIndexOf('}')).trimEnd() + ',' + newline +
                    propertyIndent + '"Tracking": ' + value + newline + indent + '}';
            }
            text = text.slice(0, start) + after + text.slice(end);
            statistics.changed++;
        }
    }
}

// Parse the entire result before the only write. A failure above leaves the catalog intact.
JSON.parse(text);
if (write && text !== original) {
    const temporary = catalogPath + '.tracking.tmp';
    fs.writeFileSync(temporary, text);
    fs.renameSync(temporary, catalogPath);
}
console.log(JSON.stringify({ ...statistics, written: write && text !== original }, null, 2));
