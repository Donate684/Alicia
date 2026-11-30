// Restore only proven literal CheckSceneAreaUnlocked parameters from original typed tails.
// node Restore-SceneAreaConditions.cjs <original-dir> <catalog> <output> <audit-dir>
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const [source, catalogPath, output, audit] = process.argv.slice(2);
if (!audit) throw Error('Expected original-dir catalog output audit-dir');
const hash = b => crypto.createHash('sha256').update(b).digest('hex');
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



const entries = [], facts = [], catalogBytes=fs.readFileSync(catalogPath), catalog=JSON.parse(catalogBytes);
function leaves(c) { return !c ? [] : [c, ...(c.SubConditions||[]).flatMap(leaves)]; }
function literal(body, offset) {
    if (body.readInt32LE(offset)!==0) throw Error('Dynamic scene-area parameter');
    const value=readString(body,offset+4);
    // Only the observed literal Param<string> layout with two zero trailer fields.
    if(body.readInt32LE(value.next)!==0 || body.readInt32LE(value.next+4)!==0) throw Error('Nonliteral tail');
    return {value:value.value,next:value.next+8};
}
for (const file of fs.readdirSync(source).filter(f => f.endsWith('.tail'))) {
    const bytes = fs.readFileSync(path.join(source, file));
    for (const [rid, ref] of references(bytes)) {
        if (ref.type !== 'CheckSceneAreaUnlocked') continue;
        const id=readString(ref.body,0), scene=literal(ref.body,id.next), area=literal(ref.body,scene.next);
        if(area.next!==ref.body.length || !scene.value || !area.value) throw Error('Unknown area condition layout');
        const missionId=file.slice(0,-5), mission=catalog.Missions[missionId];
        const quests=mission.Quests.filter(q=>q.Objectives.some(o=>leaves(o.Condition).some(c=>c.Type===ref.type&&c.ConditionId===id.value)));
        if(quests.length!==1) throw Error('Ambiguous area condition ownership');
        const entry={MissionId:missionId,QuestId:quests[0].QuestId,ConditionId:id.value,SceneId:scene.value,AreaId:area.value};
        entries.push(entry); facts.push({...entry,file,rid,bodyHex:ref.body.toString('hex'),sha256:hash(bytes)});
    }
}
fs.mkdirSync(audit,{recursive:true});
fs.writeFileSync(path.join(audit,'conditions-raw.json'),JSON.stringify(facts,null,2)+'\n');
fs.writeFileSync(output,JSON.stringify({Version:1,CatalogSha256:hash(catalogBytes),Entries:entries},null,2)+'\n');
console.log(JSON.stringify(entries));
