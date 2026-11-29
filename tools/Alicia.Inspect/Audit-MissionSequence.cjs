// Read-only inventory. Preserve original storage order, membership index order,
// reconstructed catalog order and actual declared links as separate evidence.
// node Audit-MissionSequence.cjs <catalog> <original-dir> <original-index-textasset> <output-dir>
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const [catalogFile,sources,indexFile,output,routeFile=path.join(__dirname,'../../src/Alicia.Server/Data/mission-routes.json')]=process.argv.slice(2);
if(!output)throw Error('Expected catalog, original directory, original Index TextAsset JSON, output');
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const cb=fs.readFileSync(catalogFile),catalog=JSON.parse(cb),ib=fs.readFileSync(indexFile),wrapper=JSON.parse(ib);
const index=typeof wrapper.m_Script==='string'?JSON.parse(wrapper.m_Script):wrapper;
const result={Meaning:'Inventory, not a recovered original transition graph. Storage/index key order does not prove runtime succession.',
    CatalogSha256:hash(cb),OriginalIndexSha256:hash(ib),Episodes:[],Missions:[],Issues:[]};
if(fs.existsSync(routeFile)){
    const bytes=fs.readFileSync(routeFile),routes=JSON.parse(bytes);
    result.ReviewedRuntimeRoutes={SourceSha256:hash(bytes),CatalogMatches:routes.CatalogSha256.toLowerCase()===hash(cb),
        Meaning:'Explicit reviewed reconstruction; separate from original source order. Unlisted missions retain legacy progression.',Routes:routes.Routes,TravelStages:routes.TravelStages||[]};
}
fs.mkdirSync(path.join(output,'episode-source'),{recursive:true});
fs.copyFileSync(indexFile,path.join(output,'original-mission-index-textasset.json'));
for(const [id,episode]of Object.entries(catalog.Episodes)){
    const file=path.join(sources,id+'.json');let original=null,sourceHash=null;
    if(fs.existsSync(file)){
        const bytes=fs.readFileSync(file);original=JSON.parse(bytes);sourceHash=hash(bytes);
        fs.copyFileSync(file,path.join(output,'episode-source',id+'.json'));
        const tail=path.join(sources,id+'.tail');if(fs.existsSync(tail))fs.copyFileSync(tail,path.join(output,'episode-source',id+'.tail'));
    }
    result.Episodes.push({Id:id,Catalog:episode,OriginalSha256:sourceHash,
        OriginalMissionEntries:original?.missionDic?._valueData||[],
        Meaning:'requirePrev/isLastMission/acceptCondition are original fields. Array position is recorded, not upgraded into a proven dependency edge.'});
}
for(const [id,mission]of Object.entries(catalog.Missions)){
    const file=path.join(sources,id+'.json');let original=null,sourceHash=null;
    if(fs.existsSync(file)){const bytes=fs.readFileSync(file);original=JSON.parse(bytes);sourceHash=hash(bytes);}
    const catalogOrder=mission.Quests.map(q=>q.QuestId),originalOrder=original?.questDic?._keyData||[];
    const indexOrder=Object.entries(index).filter(([q,owner])=>owner===id&&catalogOrder.includes(q)).map(([q])=>q);
    const catalogVisible=mission.Quests.filter(q=>!q.Hidden).map(q=>q.QuestId);
    const indexVisible=indexOrder.filter(q=>mission.Quests.some(d=>d.QuestId===q&&!d.Hidden));
    const item={Id:id,EpisodeId:mission.EpisodeId,SceneId:mission.SceneId,
        CatalogPrevMissions:mission.PrevMissions||[],CatalogNextMissions:mission.NextMissions||[],
        OriginalSourceSha256:sourceHash,CatalogStorageOrder:catalogOrder,
        OriginalQuestDictionaryOrder:originalOrder,OriginalMembershipIndexOrder:indexOrder,
        CatalogVisibleOrder:catalogVisible,OriginalIndexVisibleKeyOrder:indexVisible,
        OrderDisagreement:JSON.stringify(catalogVisible)!==JSON.stringify(indexVisible),
        Quests:mission.Quests.map(q=>({Id:q.QuestId,Hidden:q.Hidden,TriggerReason:q.TriggerReason,
            EnterMissionAreaId:q.EnterMissionAreaId,MissionAreaLevelId:q.MissionAreaLevelId,
            NextHiddenQuestNum:q.NextHiddenQuestNum,Objectives:q.Objectives,
            OriginalQuest:original?.questDic?._valueData?.find(x=>x.questId===q.QuestId)||null,
            OriginalClientActionPorts:original?.clientActionMap?._keyData?.map((k,i)=>({...k,ActionId:original.clientActionMap._valueData[i]}))
                .filter(k=>k.questId===q.QuestId)||[]}))};
    result.Missions.push(item);
    if(item.OrderDisagreement)result.Issues.push({Mission:id,Kind:'storage-vs-membership-index-order',
        Meaning:'Investigate; neither ordering is sufficient proof of the original server sequence.'});
}
fs.writeFileSync(path.join(output,'mission-sequence-inventory.json'),JSON.stringify(result,null,2)+'\n');
let md='# Mission and quest sequence inventory\n\n'+result.Meaning+'\n\n';
md+=`Catalog: ${result.Episodes.length} episodes, ${result.Missions.length} missions, ${result.Missions.reduce((n,m)=>n+m.Quests.length,0)} quest placements.\n\n`;
md+='## Episode mission lists\n\nOriginal storage order below is evidence, not a claim that every neighboring pair is an unconditional transition. See JSON for requirePrev, conditions and original source hashes.\n\n';
for(const e of result.Episodes)md+=`- **${e.Id}**: ${e.OriginalMissionEntries.length?e.OriginalMissionEntries.map(m=>m.missionId).join(', '):'original episode source unavailable'}\n`;
md+='\n## All missions\n\n| Mission | Scene | Quests | Original source | Order disagrees with membership index |\n|---|---|---:|---|---|\n';
for(const m of result.Missions)md+=`| ${m.Id} | ${m.SceneId||'unknown'} | ${m.Quests.length} | ${m.OriginalSourceSha256?'available':'unavailable'} | ${m.OrderDisagreement} |\n`;
const current=result.Missions.find(m=>m.Id==='mission_mai_e1m7');
md+='\n## Current e1m7 contradiction\n\n';
md+='- Alicia catalog visible storage order: '+current.CatalogVisibleOrder.join(', ')+'.\n';
md+='- Original membership-index visible key order: '+current.OriginalIndexVisibleKeyOrder.join(', ')+'.\n';
md+='- q2/q8 occur late in the mission dictionary but earlier in the separate original index. Sorting numeric IDs or choosing the second order without transition evidence is not an exact restoration. A separately reviewed runtime route may override progression without changing either source list; see below.\n';
md+='- Original QuestInfo has no successor/predecessor/transition list. The observed client SucceedQuest deactivates completed conditions; it does not select a next quest. The original server transition graph is not established by these assets.\n';
md+='- User rejected historical-death credit and chose to roll back their save themselves. Later they authorized logically restoring the five-enemy objective absent from the walkthrough and confirmed the post-boss route. No historical credit or save repair is implied.\n';
if(result.ReviewedRuntimeRoutes){
    md+='\n## Reviewed runtime reconstruction\n\nThis is not the recovered original server graph. Main paths and content branches are explicit data; no global ID sorting. Catalog hash matches: '+result.ReviewedRuntimeRoutes.CatalogMatches+'.\n\n';
    for(const route of result.ReviewedRuntimeRoutes.Routes){
        md+='### '+route.MissionId+'\n\n'+route.Provenance+'\n\nMain: '+route.MainQuestIds.join(' → ')+'.\n\n';
        for(const b of route.Branches)md+='- '+b.StartAfterQuestId+' → '+b.QuestId+': '+b.Rationale+'\n';
        md+='\n';
    }
    for(const travel of result.ReviewedRuntimeRoutes.TravelStages)
        md+='- Reviewed travel '+travel.WaitingQuestId+': '+travel.SourceScene+' → '+travel.DestinationScene+'. '+travel.Provenance+'\n';
}
fs.writeFileSync(path.join(output,'MISSION_SEQUENCE_INVENTORY.md'),md);
console.log(JSON.stringify({episodes:result.Episodes.length,originalEpisodes:result.Episodes.filter(e=>e.OriginalSha256).length,
    missions:result.Missions.length,originalMissions:result.Missions.filter(m=>m.OriginalSourceSha256).length,orderDisagreements:result.Issues.length}));
