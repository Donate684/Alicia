// Generate evidence from original typed mission exports (all action ports), not
// from an empty objectives list in the reconstructed catalog alone.
// node Restore-MissionEntries.cjs <original-directory> <catalog> <output-json> <audit-directory>
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const [source, catalogPath, output, audit, reviewPath] = process.argv.slice(2);
const reviews=reviewPath?JSON.parse(fs.readFileSync(reviewPath)):{};
if (!audit) throw Error('Expected original directory, catalog, output JSON, audit directory');
const hash = bytes => crypto.createHash('sha256').update(bytes).digest('hex');
const catalogBytes = fs.readFileSync(catalogPath), catalog = JSON.parse(catalogBytes);
const routePath=path.join(__dirname,'../../src/Alicia.Server/Data/mission-routes.json');
const routeFile=fs.existsSync(routePath)?JSON.parse(fs.readFileSync(routePath)):null;
const routes=routeFile?.CatalogSha256===hash(catalogBytes)?routeFile.Routes:[];
const result = { Version: 1, CatalogSha256: hash(catalogBytes), Entries: [] }, findings = [];
fs.mkdirSync(path.join(audit, 'source'), { recursive: true });
for (const [missionId, mission] of Object.entries(catalog.Missions)) {
    const file = path.join(source, missionId + '.json'), tail = path.join(source, missionId + '.tail');
    if (!fs.existsSync(file) || !fs.existsSync(tail)) {
        findings.push({ MissionId: missionId, Reasons: ['original-source-unavailable'] }); continue;
    }
    const bytes = fs.readFileSync(file), binary = fs.readFileSync(tail), original = JSON.parse(bytes);
    const quests = original.questDic?._valueData, keys = original.clientActionMap?._keyData,
        values = original.clientActionMap?._valueData;
    if (original.m_Name !== missionId || !Array.isArray(quests) || !Array.isArray(keys) ||
        !Array.isArray(values) || keys.length !== values.length) throw Error('Incomplete original mission ' + missionId);
    const first = quests.find(q => q.isHidden === 0), reasons = [];
    if (!first) { findings.push({ MissionId: missionId, Reasons: ['no-visible-entry'] }); continue; }
    const ports = keys.filter(k => k.questId === first.questId).map(k => k.actionEnum);
    if (original.dataMap?.headerList?.length !== 0) reasons.push('mission-global-headers');
    if (ports.length) reasons.push('original-client-actions');
    if (first.autoSucceed !== 1 || first.objectiveList.length || first.objectiveConditionNum !== 0) reasons.push('not-auto-empty');
    if (![1, 3, 4].includes(first.questStartTriggerReason)) reasons.push('other-start-trigger');
    const route=routes.find(r=>r.MissionId===missionId);
    const reviewed=reviews[missionId]?.QuestId===first.questId?reviews[missionId]:null;
    const linkedHidden=reviewed?.LinkedHiddenQuestIds ?? (route?.Branches||[]).filter(b=>b.StartAfterQuestId===first.questId&&
        quests.some(q=>q.questId===b.QuestId&&q.isHidden===1)).map(b=>b.QuestId);
    if(first.nextHiddenQuestNum!==linkedHidden.length ||
        (first.nextHiddenQuestNum>0&&!reviewed&&route?.MainQuestIds?.[0]!==first.questId)) reasons.push('linked-hidden-entry');
    if (first.isQuestOnStartRequireLevelId || first.isQuestOnStartRequireMissionArea || first.enterMissionAreaId || first.levelId)
        reasons.push('start-requirements');
    if (first.rewardId || first.failedCondition?.rid !== -2) reasons.push('reward-or-failure-condition');
    if (!mission.SceneId) reasons.push('scene-unavailable');
    const visible = mission.Quests.filter(q => !q.Hidden), successor = visible[1];
    if (visible[0]?.QuestId !== first.questId || !successor || mission.CompletionQuestId === first.questId)
        reasons.push('catalog-entry-or-successor-unavailable');
    if(reviewed && (!reviewed.Provenance || linkedHidden.some(id=>!quests.some(q=>q.questId===id&&q.isHidden===1)))) reasons.push('invalid-reviewed-hidden');
    const fact = { ...(reviewed?{ReviewedLinkedHidden:true,Provenance:reviewed.Provenance}:{}), MissionId: missionId, QuestId: first.questId, SceneId: mission.SceneId || '',
        TriggerReason: first.questStartTriggerReason,
        LinkedHiddenQuestIds: linkedHidden,
        SuccessorQuestId: successor?.QuestId || '', ClientActionPorts: ports,
        SourceJsonSha256: hash(bytes), SourceTailSha256: hash(binary), Reasons: reasons };
    findings.push(fact);
    if (!reasons.length) result.Entries.push(fact);
    const keptJson = path.join(audit, 'source', missionId + '.json'), keptTail = path.join(audit, 'source', missionId + '.tail');
    if (path.resolve(file) !== path.resolve(keptJson)) fs.copyFileSync(file, keptJson);
    if (path.resolve(tail) !== path.resolve(keptTail)) fs.copyFileSync(tail, keptTail);
}
result.Entries.sort((a, b) => a.QuestId.localeCompare(b.QuestId, 'en'));
fs.writeFileSync(output, JSON.stringify(result, null, 2) + '\n');
fs.writeFileSync(path.join(audit, 'mission-entry-audit.json'), JSON.stringify({ ...result, Findings: findings }, null, 2) + '\n');
console.log(JSON.stringify({ verified: result.Entries.map(e => [e.QuestId, e.SceneId]),
    missions: findings.length, unavailable: findings.filter(f => f.Reasons.includes('original-source-unavailable')).length }));
