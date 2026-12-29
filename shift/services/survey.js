import { telemetry, messages, sidecars, mapLayers } from '@dho/sdk';
let worker, rev=0, last='', serial=Promise.resolve(), error='', pending={dx:99,enabled:true,show:true};
const tell=data=>messages.publish('state',{...pending,...data,error}).catch(()=>{});
function display(data){
 const xy=data.xy||'';
 if(xy!==last){
  last=xy;
  serial=serial.then(async()=>{
   if(last!==xy)return;
   if(!xy){await mapLayers.clear();return;}
   const [x,y]=xy.split(',').map(Number);
   await mapLayers.upsert({layerId:'survey',revision:++rev,zIndex:5,items:[{kind:'marker',itemId:'ship',point:{x,y},label:'보정 위치',color:'#11d9bd',size:1.5,emphasis:'pulse'}]});
   error='';
  }).catch(e=>{last='';error=e.code||'map';});
 }
 void tell(data);
}
function event(e){
 if(e.kind==='message')display(e.data);
 if(e.kind==='target')display({status:'waiting'});
 if(e.kind==='state'){
  if(e.state==='running'&&worker)void worker.send(pending).catch(()=>{});
  if(e.state!=='running')display({status:e.state,error:e.reason||''});
 }
}
const unsub=await messages.subscribe('set',async({payload})=>{
 pending={...pending,...payload};
 if(worker)try{await worker.send(pending);}catch(e){error=e.code||'send';}
});
try{worker=await sidecars.startResident('reader',{input:{}},event);await worker.send(pending);}
catch(e){error=e.code||'start';void tell({status:'error'});}
const ping=await messages.subscribe('ping',()=>{if(!worker)void tell({status:'error'});});
addEventListener('dho-service-stop',()=>{unsub();ping();if(worker)void worker.stop();void mapLayers.clear();},{once:true});

let live;
telemetry.subscribe(s=>{
 const v=s.position?.quality==='live'&&!!s.position.value;
 if(worker&&v!==live){live=v;void worker.send({nativeLive:v}).catch(()=>{live=undefined;});}
}).catch(()=>{});
