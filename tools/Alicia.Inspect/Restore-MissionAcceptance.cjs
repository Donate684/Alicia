// Recover independent automatic mission acceptance from original episode
// conditions. No condition/order is inferred from a HUD dependency or mission ID.
// node Restore-MissionAcceptance.cjs <episode-dir> <catalog> <output>
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const [directory,catalogFile,output]=process.argv.slice(2);
const bytes=fs.readFileSync(catalogFile),catalog=JSON.parse(bytes),hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const parser=fs.readFileSync(path.join(__dirname,'Inspect-MissionStartActions.cjs'),'utf8').split('const result = [];')[0];
const result={Version:1,CatalogSha256:hash(bytes),Entries:[],Issues:[]};
for(const name of fs.readdirSync(directory).filter(f=>f.endsWith('.json'))){
    const file=path.join(directory,name),tail=file.replace(/json$/,'tail'),source=JSON.parse(fs.readFileSync(file));
    if(!fs.existsSync(tail))continue;
    const {refs}=new Function('require','process',parser+'return {refs};')(require,{argv:['node','tool',file,tail]});
    for(const m of source.missionDic?._valueData||[]){
        if(![1,2].includes(m.missionType) || m.acceptMode?.mode!==2 || m.requirePrev)continue;
        const mission=catalog.Missions[m.missionId];
        try{
            if(!mission||mission.AcceptMode!==2||mission.MissionType!==m.missionType||mission.RequirePrev||!m.sceneId||mission.SceneId!==m.sceneId)
                throw Error('catalog/source mismatch or unknown scene');
            if(m.acceptMode.param?.rid!==-2||m.externalForbidCondition?.rid!==-2)throw Error('mode parameters or external forbid unresolved');
            const ref=refs.get(m.acceptCondition?.rid);
            if(!ref||!['CheckQuestState','CheckMissionState','CheckUnlockTech','CheckMissionSucceedId'].includes(ref.type))throw Error('accept condition unsupported/unavailable');
            const b=ref.body;let offset=0;
            function int(){const n=b.readInt32LE(offset);offset+=4;return n;}
            function str(){const n=int();if(n<0||n>4096||offset+n>b.length)throw Error('bad string');const s=b.toString('utf8',offset,offset+n);offset=(offset+n+3)&~3;return s;}
            function suffix(){if(str()!==''||int()!==0)throw Error('dynamic parameter');}
            const conditionId=str();if(int()!==0)throw Error('dynamic ID');const target=str();suffix();
            let comparer=0, state=0;
            if(ref.type!=='CheckUnlockTech'){
                if(int()!==0)throw Error('dynamic comparer');comparer=int();suffix();
                if(int()!==0)throw Error('dynamic state');state=int();suffix();
                if(ref.type==='CheckMissionSucceedId' ? state<0 : state!==3)
                    throw Error('only literal mission results and completed state are supported');
                if(ref.type==='CheckQuestState'?!Object.values(catalog.Missions).some(m=>m.Quests.some(q=>q.QuestId===target)):!catalog.Missions[target])
                    throw Error('unknown condition target');
            }
            if(offset!==b.length||!target||comparer!==0)throw Error('only literal equality is supported');
            result.Entries.push({EpisodeId:source.m_Name,MissionId:m.missionId,SceneId:m.sceneId,AcceptMode:2,
                Condition:{Type:ref.type,ConditionId:conditionId,TargetId:target,CompareOp:comparer,TargetState:state},
                SourceJsonSha256:hash(fs.readFileSync(file)),SourceTailSha256:hash(fs.readFileSync(tail))});
        }catch(e){result.Issues.push({EpisodeId:source.m_Name,MissionId:m.missionId,Reason:e.message});}
    }
}
result.Entries.sort((a,b)=>a.MissionId.localeCompare(b.MissionId,'en'));
fs.writeFileSync(output,JSON.stringify(result,null,2)+'\n');
console.log(JSON.stringify({verified:result.Entries.map(e=>[e.MissionId,e.Condition]),unknown:result.Issues.length}));
