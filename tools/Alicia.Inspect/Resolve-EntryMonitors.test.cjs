const test = require('node:test'), assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path');
const { resolveReciprocalMonitor } = require('./Resolve-EntryMonitors.cjs');
const root = path.resolve(__dirname, '../..');
const parser = fs.readFileSync(path.join(__dirname, 'Inspect-MissionStartActions.cjs'), 'utf8').split('const result = [];')[0];
function fixture() {
    const catalog = JSON.parse(fs.readFileSync(path.join(root, 'assets/config/missions_catalog.json')));
    const sources = new Map();
    const load = id => {
        if (!sources.has(id)) {
            const file = path.join(root, 'docs/audits/mission-entries/source', id);
            sources.set(id, new Function('require', 'process', parser + 'return {source,refs};')
                (require, { argv: ['node', 'tool', file + '.json', file + '.tail'] }));
        }
        return sources.get(id);
    };
    return { catalog, load, resolve: id => resolveReciprocalMonitor(id, catalog, load) };
}
test('both orders preserve original literal NotEqual1; unrelated entries do not qualify', () => {
    const f = fixture();
    for (const id of ['mission_mai_e2m6', 'mission_mai_e2m7']) {
        const entry = f.resolve(id);
        assert.equal(entry.MonitorCondition.CompareOp, 1);
        assert.equal(entry.LinkedHiddenQuestIds.length, 1);
    }
    assert.equal(f.resolve('mission_mai_e1m3'), null);
});
test('original client actions block setup admission', () => {
    const f = fixture(), s = f.load('mission_mai_e2m7').source;
    s.clientActionMap._keyData.push({ questId: s.questDic._valueData[0].questId, actionEnum: 0 });
    assert.equal(f.resolve('mission_mai_e2m7'), null);
    assert.equal(f.resolve('mission_mai_e2m6'), null);
});
test('dynamic state, unknown comparator and truncated binary fail closed', () => {
    for (const [offset, value] of [[60, 1], [48, 99], [64, 2]]) {
        const f = fixture(), p = f.load('mission_mai_e2m7');
        const ref = [...p.refs.values()].find(r => r.type === 'CheckMissionState');
        ref.body.writeInt32LE(value, offset);
        assert.equal(f.resolve('mission_mai_e2m7'), null);
    }
    const f = fixture(), p = f.load('mission_mai_e2m7');
    const ref = [...p.refs.values()].find(r => r.type === 'CheckMissionState');
    ref.body = ref.body.subarray(0, 20);
    assert.equal(f.resolve('mission_mai_e2m7'), null);
});
test('ambiguous hidden candidates and catalog target disagreement block admission', () => {
    const f = fixture(), p = f.load('mission_mai_e2m7');
    const q = p.source.questDic._valueData.find(q => q.questId.endsWith('b2db97'));
    p.source.questDic._valueData.push(structuredClone(q));
    assert.equal(f.resolve('mission_mai_e2m7'), null);
    const g = fixture();
    g.catalog.Missions.mission_mai_e2m7.Quests.find(q => q.QuestId.endsWith('b2db97'))
        .Objectives[0].Condition.TargetMissionId = 'mission_mai_e2m8';
    assert.equal(g.resolve('mission_mai_e2m7'), null);
});
