// Source endpoint identities/peers; reconstructed placement beside original scene exits.
// node Restore-SectorRelays.cjs <assets-root> <audit-directory> [--write]
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const [root,audit]=process.argv.slice(2); if(!audit) throw Error('Expected assets-root audit-directory [--write]');
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const dir=path.join(root,'config/level_data'), scenes=new Map(), endpoints=[], sources={};
for(const file of fs.readdirSync(dir).filter(f=>f.endsWith('.json'))){
 const bytes=fs.readFileSync(path.join(dir,file)), data=JSON.parse(bytes.toString('utf8').replace(/^\uFEFF/,''));
 if(!scenes.has(data.sceneId))scenes.set(data.sceneId,[]);
 scenes.get(data.sceneId).push(...(data.interactives||[]));
 for(const gate of data.factoryPredefineData?.powerGates||[]){endpoints.push({scene:data.sceneId,file,...gate});sources[file]=hash(bytes);}
}
const table=JSON.parse(fs.readFileSync(path.join(root,'tables/FactoryTable.json'))), config=path.join(root,'config/factory_scene_nodes.json');
const presets=JSON.parse(fs.readFileSync(config)), facts=[];
let nextActor=Math.max(950003,...presets.map(p=>p.InteractiveObjectId))+1;
for(const gate of endpoints.sort((a,b)=>a.instKey.localeCompare(b.instKey))){
 if(endpoints.filter(e=>e.instKey===gate.instKey).length!==1)throw Error('Duplicate gate '+gate.instKey);
 const peer=endpoints.filter(e=>e.instKey===gate.toInstKey&&e.scene===gate.toScene&&e.toInstKey===gate.instKey&&e.toScene===gate.scene);
 if(peer.length!==1||table.specialPowerPole[gate.instKey]?.mapId!==gate.scene)throw Error('Unproven endpoint '+gate.instKey);
 const existing=presets.filter(p=>p.InstKey===gate.instKey);
 if(existing.length>1)throw Error('Duplicate preset '+gate.instKey);
 if(existing.length){facts.push({gate,preserved:existing[0]});continue;}
 const anchors=scenes.get(gate.scene).filter(a=>a.entityDataIdKey==='int_teleport_zone'&&a.properties?.some(p=>p.key==='scene_id'&&p.value?.valueArray?.[0]?.valueString===gate.toScene));
 if(anchors.length!==1)throw Error('Ambiguous exit anchor '+gate.instKey);
 const anchor=anchors[0],d=gate.outLinkDirection,l=Math.hypot(d.x,d.z);
 if(!Number.isFinite(l)||l<=0)throw Error('Invalid source heading');
 // Reconstruction: 12m inward along the source gate outlet and 3m to its side.
 // Portal height is a nearby floor anchor, NOT an original tower coordinate.
 const offset={x:Number((-12*d.x/l-3*d.z/l).toFixed(4)),y:0,z:Number((-12*d.z/l+3*d.x/l).toFixed(4))};
 const preset={SceneId:gate.scene,TemplateId:'power_gate_1',InstKey:gate.instKey,InteractiveObjectId:nextActor++,
  InteractiveTemplateId:'int_fac_power_gate_1',AnchorId:anchor.levelLogicId,Offset:offset,
  Direction:Math.round(((Math.atan2(d.x,d.z)*180/Math.PI+360)%360)/90)%4,
  Provenance:'RECONSTRUCTION (2026-11-30, user requested all maps): source factoryPredefineData endpoint '+gate.instKey+' <-> '+gate.toScene+'/'+gate.toInstKey+
  '; position reconstructed 12m inward and 3m beside original int_teleport_zone '+anchor.levelLogicId+' using source outLinkDirection and portal floor height. Exact original server coordinates unavailable; model/ground alignment requires client verification. No power grant or cross-scene electricity simulation.'};
 presets.push(preset);facts.push({gate,anchor:{id:anchor.levelLogicId,position:anchor.position},preset,world:{x:anchor.position.x+offset.x,y:anchor.position.y,z:anchor.position.z+offset.z}});
}
fs.mkdirSync(audit,{recursive:true});
fs.writeFileSync(path.join(audit,'all-map-placement-evidence.json'),JSON.stringify({Sources:sources,Endpoints:facts},null,2)+'\n');
if(process.argv.includes('--write'))fs.writeFileSync(config,JSON.stringify(presets,null,2)+'\n');
console.log(JSON.stringify({endpoints:facts.length,preserved:facts.filter(f=>f.preserved).length,added:facts.filter(f=>f.preset).map(f=>({id:f.preset.InstKey,actor:f.preset.InteractiveObjectId,position:f.world}))},null,2));
