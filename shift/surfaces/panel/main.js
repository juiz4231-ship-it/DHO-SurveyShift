import {messages,telemetry} from '@dho/sdk';
const el=id=>document.getElementById(id);
let enabled=true,seen=Date.now();
const labels={identity:'게임 창 제목 또는 크기 불일치',pid:'게임 창 식별 번호 불일치',off:'중지됨',waiting:'게임 창 연결 대기 · 측량 대상 확인',ok:'숫자 판독 성공',capture:'캡처 실패',unreadable:'측량 숫자 대기',overlayError:'화면 보정 실패 · 지도 판독만 사용',error:'모듈 관리에서 상주 실행 권한 확인',backoff:'재시작 대기',stopped:'판독기 종료',starting:'판독기 시작 중'};
const state=await messages.subscribe('state',({payload:p})=>{
 seen=Date.now();enabled=p.enabled!==false;el('coord').textContent=p.xy||'—';
 el('time').textContent=new Date().toLocaleTimeString('ko-KR');
 el('status').textContent=(labels[p.status]||'대기 중')+(p.error?' · '+p.error:'');
 el('dx').value=String(p.dx);el('show').checked=p.show;
 el('toggle').textContent=enabled?'보정 끄기':'보정 켜기';
 el('overlay').textContent=p.visible?'보정 표시 중 · 게임 화면 이동 '+(-p.offset)+' px':(!enabled||!p.show||!p.dx?'화면 보정 꺼짐':'판독 성공 및 게임 활성화 시 적용');
});
const nativeStop=await telemetry.subscribe(s=>{
 const p=s.position;el('native').textContent=p&&p.value&&['live','held'].includes(p.quality)?Math.round(p.value.x)+', '+Math.round(p.value.y)+(p.quality==='held'?' (이전)':''):'—';
});
const send=p=>messages.publish('set',p).catch(()=>{el('status').textContent='설정 전송 실패';});
el('toggle').onclick=()=>send({enabled:!enabled});
el('dx').onchange=()=>send({dx:Number(el('dx').value)});
el('show').onchange=()=>send({show:el('show').checked});
const timer=setInterval(()=>{if(Date.now()-seen>4500){el('coord').textContent='—';el('status').textContent='판독기 응답 대기 · 상주 실행 확인';void messages.publish('ping',{}).catch(()=>{});}},2500);
addEventListener('pagehide',()=>{clearInterval(timer);state();nativeStop();},{once:true});
