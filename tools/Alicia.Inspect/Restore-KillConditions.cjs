// Recover literal KillSpecificEnemy parameters omitted/misread by the catalog
// exporter. Original Param layouts: list/string/int each retain source/path/ref.
const fs=require('node:fs'), path=require('node:path'), crypto=require('node:crypto');
const [directory,catalogFile,output]=process.argv.slice(2);
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const catalogBytes=fs.readFileSync(catalogFile), catalog=JSON.parse(catalogBytes);
const reader=fs.readFileSync(path.join(__dirname,'Inspect-MissionStartActions.cjs'),'utf8');
const prefix=reader.slice(0,reader.indexOf('const result = [];'));
const result={Version:1,CatalogSha256:hash(catalogBytes),Entries:[],Issues:[]};
for(const [missionId,mission] of Object.entries(catalog.Missions)){
    const json=path.join(directory,missionId+'.json'),tail=path.join(directory,missionId+'.tail');
    if(!fs.existsSync(json)||!fs.existsSync(tail))continue;
    const {refs}=new Function('require','process',prefix+'\nreturn {refs};')(require,{argv:['node','tool',json,tail]});
    for(const ref of refs.values()){
        if(ref.type!=='KillSpecificEnemy')continue;
        try{
            const b=ref.body;let offset=0;
            function int(){const n=b.readInt32LE(offset);offset+=4;return n;}
            function str(){const n=int();if(n<0||n>4096||offset+n>b.length)throw Error('bad string');const s=b.toString('utf8',offset,offset+n);offset=(offset+n+3)&~3;return s;}
            function suffix(){if(str()!==''||int()!==0)throw Error('dynamic path/ref');}
            const conditionId=str();if(int()!==0)throw Error('dynamic list');
            const n=int();if(n<1||n>4096)throw Error('bad list');
            const targets=[];for(let i=0;i<n;i++){let id=Number(b.readBigUInt64LE(offset));offset+=8;if(!Number.isSafeInteger(id))throw Error('large ID');targets.push(id);}
            suffix();if(int()!==0)throw Error('dynamic scene');const scene=str();suffix();
            if(int()!==0)throw Error('dynamic comparer');const comparer=int();suffix();
            if(int()!==0)throw Error('dynamic threshold');const count=int();suffix();
            if(count<1||comparer!==3||!scene)throw Error('unsupported count/comparer/scene');
            function find(c){if(!c)return null;if(c.ConditionId===conditionId)return c;return(c.SubConditions||[]).map(find).find(Boolean);}
            const matches=mission.Quests.flatMap(q=>q.Objectives.map(o=>({q,o,c:find(o.Condition)}))).filter(x=>x.c);
            for(const {q,o,c} of matches){
                if(c.Type!=='KillSpecificEnemy'||JSON.stringify(c.TargetIds)!==JSON.stringify(targets))throw Error('catalog target mismatch');
                result.Entries.push({MissionId:missionId,QuestId:q.QuestId,ConditionId:conditionId,SceneId:scene,
                    CompareOp:comparer,TargetInt:count,TargetIds:targets,UseCurrentScope:!!o.IsUseCurrentScope,
                    SourceJsonSha256:hash(fs.readFileSync(json)),SourceTailSha256:hash(fs.readFileSync(tail))});
            }
        }catch(error){result.Issues.push({MissionId:missionId,Reference:ref.rid,Reason:error.message});}
    }
}
result.Entries.sort((a,b)=>a.QuestId.localeCompare(b.QuestId,'en')||a.ConditionId.localeCompare(b.ConditionId,'en'));
fs.writeFileSync(output,JSON.stringify(result,null,2)+'\n');
console.log(JSON.stringify({entries:result.Entries.length,issues:result.Issues.length,current:result.Entries.filter(e=>e.QuestId==='mission_mai_e1m7_q2')}));
