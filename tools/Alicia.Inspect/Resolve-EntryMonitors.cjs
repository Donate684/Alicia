// Reviewed reconstruction policy: keep a unique reciprocal mission-completion
// monitor alive when retiring an actionless setup. This recovers no server graph.
// Original typed references, literal parameters and both mission exports must agree.
const fs = require('node:fs'), path = require('node:path');
const parser = fs.readFileSync(path.join(__dirname, 'Inspect-MissionStartActions.cjs'), 'utf8')
    .split('const result = [];')[0];

function missionStatePredicate(ref) {
    if (ref?.type !== 'CheckMissionState') return null;
    try {
        const b = ref.body; let offset = 0;
        const int = () => { const n = b.readInt32LE(offset); offset += 4; return n; };
        const str = () => {
            const n = int(); if (n < 0 || n > 4096 || offset + n > b.length) throw Error('string');
            const s = b.toString('utf8', offset, offset + n); offset = (offset + n + 3) & ~3; return s;
        };
        const suffix = () => { if (str() !== '' || int() !== 0) throw Error('dynamic'); };
        const conditionId = str(); if (int() !== 0) return null;
        const target = str(); suffix();
        if (int() !== 0) return null; const compare = int(); suffix();
        if (int() !== 0) return null; const state = int(); suffix();
        return offset === b.length && conditionId && target && [0, 1].includes(compare) && state === 3
            ? { conditionId, target, compare } : null;
    } catch { return null; }
}

function monitor(parsed, mission) {
    const { source, refs } = parsed;
    const first = source.questDic._valueData.find(q => q.isHidden === 0);
    if (!first || first.autoSucceed !== 1 || first.objectiveConditionNum !== 0 || first.objectiveList.length ||
        first.nextHiddenQuestNum !== 1 || ![1, 3, 4].includes(first.questStartTriggerReason) ||
        first.isQuestOnStartRequireLevelId || first.isQuestOnStartRequireMissionArea || first.levelId ||
        first.enterMissionAreaId || first.rewardId || first.failedCondition?.rid !== -2 ||
        source.dataMap.headerList.length || source.clientActionMap._keyData.some(k => k.questId === first.questId)) return null;
    const candidates = [];
    for (const q of source.questDic._valueData) {
        if (q.isHidden !== 1 || q.autoSucceed !== 1 || q.questStartTriggerReason !== 4 ||
            q.isQuestOnStartRequireLevelId || q.isQuestOnStartRequireMissionArea || q.levelId || q.enterMissionAreaId ||
            q.rewardId || q.failedCondition?.rid !== -2 || q.objectiveConditionNum !== 1 || q.objectiveList.length !== 1 ||
            q.nextHiddenQuestNum || source.clientActionMap._keyData.some(k => k.questId === q.questId)) continue;
        const objective = refs.get(q.objectiveList[0].rid);
        if (objective?.type !== 'Objective' || objective.body.length !== 28 ||
            objective.body.readInt32LE(0) !== 0 || objective.body.subarray(12).some(x => x !== 0)) continue;
        const condition = missionStatePredicate(refs.get(Number(objective.body.readBigInt64LE(4))));
        if (!condition) continue;
        const def = mission.Quests.find(d => d.QuestId === q.questId);
        const c = def?.Objectives?.[0]?.Condition;
        if (!def?.Hidden || def.TriggerReason !== 4 || !def.AutoSucceed || def.Objectives.length !== 1 ||
            c?.Type !== 'CheckMissionState' || c.ConditionId !== condition.conditionId ||
            c.TargetMissionId !== condition.target || c.TargetInt !== 3) continue;
        candidates.push({ QuestId: first.questId, HiddenId: q.questId, Target: condition.target, Condition: condition });
    }
    return candidates.length === 1 ? candidates[0] : null;
}

function resolveReciprocalMonitor(missionId, catalog, load) {
    const m = catalog.Missions[missionId], parsed = load(missionId);
    if (!m || !parsed || parsed.source.m_Name !== missionId) return null;
    const own = monitor(parsed, m), peer = own && catalog.Missions[own.Target];
    if (!peer || own.Target === missionId || peer.EpisodeId !== m.EpisodeId || peer.SceneId !== m.SceneId) return null;
    const peerSource = load(own.Target), other = peerSource?.source.m_Name === own.Target && monitor(peerSource, peer);
    if (other?.Target !== missionId) return null;
    return { QuestId: own.QuestId, LinkedHiddenQuestIds: [own.HiddenId],
        MonitorCondition: { QuestId: own.HiddenId, ConditionId: own.Condition.conditionId,
            TargetMissionId: own.Target, TargetState: 3, CompareOp: own.Condition.compare },
        Provenance: 'REVIEWED RECONSTRUCTION: reciprocal mission-state monitor policy; both original first entries are actionless and declare one hidden successor. Preserve the unique ungated literal CheckMissionState monitor and its original comparer. Exact server linkage unavailable; never complete a real destination, dialog or monitored mission.' };
}

function createResolver(directory, catalog) {
    const cache = new Map();
    const load = id => {
        if (!cache.has(id)) {
            const file = path.join(directory, id + '.json'), tail = path.join(directory, id + '.tail');
            cache.set(id, fs.existsSync(file) && fs.existsSync(tail)
                ? new Function('require', 'process', parser + 'return {source,refs};')
                    (require, { argv: ['node', 'tool', file, tail] }) : null);
        }
        return cache.get(id);
    };
    return id => resolveReciprocalMonitor(id, catalog, load);
}
module.exports = { createResolver, resolveReciprocalMonitor, missionStatePredicate };
