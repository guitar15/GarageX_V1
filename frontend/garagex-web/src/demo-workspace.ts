/** File role: UI state and controls for synthetic, in-memory flow demonstrations. */
import {coreFlow,demoFlows,createRun,runStep,number,type DemoRun,type DemoText,type DemoState} from './demo-engine';
import {icon} from './design';

const modules:{id:string;name:DemoText;glyph:string}[]=[
 {id:'overview',name:['ภาพรวมชุดทดสอบ','Test overview'],glyph:'chart'},
 {id:'approvals',name:['นโยบาย / อนุมัติ','Policy / approvals'],glyph:'shield'},
 {id:'service',name:['บริการ / ราคา','Service / pricing'],glyph:'settings'},
 {id:'purchasing',name:['จัดซื้อ','Purchasing'],glyph:'clipboard'},
 {id:'inventory',name:['คลังอะไหล่','Inventory'],glyph:'building'},
 {id:'workorders',name:['งานซ่อม / ประกัน','Work orders / warranty'],glyph:'car'},
 {id:'billing',name:['บิล / รับชำระ','Billing / payment'],glyph:'chart'},
 {id:'tax',name:['เอกสารภาษี','Tax documents'],glyph:'clipboard'},
 {id:'accounting',name:['บัญชี / ปิดงวด','Accounting / close'],glyph:'chart'},
 {id:'hr',name:['พนักงาน / Payroll','HR / payroll'],glyph:'users'},
 {id:'pos',name:['ขายหน้าร้าน','POS'],glyph:'building'},
 {id:'loyalty',name:['แต้มสมาชิก','Loyalty'],glyph:'users'},
 {id:'import',name:['นำเข้า Excel ตัวอย่าง','Excel import example'],glyph:'clipboard'},
 {id:'cms',name:['เว็บไซต์ / โปรโมชัน','CMS / promotions'],glyph:'settings'},
 {id:'notifications',name:['แจ้งเตือน','Notifications'],glyph:'bell'},
 {id:'reports',name:['รายงาน','Reports'],glyph:'chart'}
];
const labels:Record<string,DemoText>={stock:['คงเหลือคลัง A','Warehouse A on-hand'],stockB:['คงเหลือคลัง B','Warehouse B on-hand'],stockValue:['มูลค่าคลัง A','Warehouse A value'],stockBValue:['มูลค่าคลัง B','Warehouse B value'],reserved:['จอง','Reserved'],held:['อยู่กับช่าง','Held by technician'],used:['ใช้จริง','Used'],transit:['ระหว่างทาง','In transit'],jobCost:['ต้นทุนงาน','Job cost'],loss:['สูญหาย','Inventory loss'],received:['รับสุทธิตาม PO','Net PO receipts'],payable:['เจ้าหนี้','Supplier payable'],bill:['ยอดบิลก่อนลดหนี้','Original bill'],credit:['ใบลดหนี้','Credit note'],cash:['เงินรับสุทธิหลังคืน','Net cash after refund'],allocated:['จัดสรรแล้ว','Allocated'],refundReserved:['กันคืนเงิน','Reserved refund'],refunded:['คืนเงินสำเร็จ','Refunded'],revenue:['รายได้สุทธิ','Net revenue'],tax:['ภาษีทดสอบ','Test tax'],debit:['รวมเดบิต','Total debits'],creditTotal:['รวมเครดิต','Total credits'],grossProfit:['กำไรขั้นต้นงาน','Job gross profit'],minutes:['นาทีปกติ','Regular minutes'],actualMinutes:['นาทีทำงานจริง','Actual work minutes'],otMinutes:['นาที OT','OT minutes'],pay:['ยอด Payroll สมมติ','Sample payroll'],points:['แต้มคงเหลือ','Points balance'],earned:['ได้แต้ม','Earned'],redeemed:['ใช้แต้ม','Redeemed'],restored:['คืนแต้ม','Restored'],expired:['หมดอายุ','Expired'],rows:['จำนวนแถว','Rows'],errors:['แถวผิดพลาด','Invalid rows'],inserted:['นำเข้าในตัวจำลอง','Simulated inserts'],quota:['โควตา','Quota'],attempts:['ครั้งที่ส่ง','Delivery attempts'],sent:['ส่งสำเร็จจำลอง','Simulated deliveries'],qcAttempts:['ครั้งตรวจ QC','QC attempts'],total:['ยอดขายสมมติ','Sample sale'],cart:['จำนวนในตะกร้า','Cart quantity']};
const currencyKeys=new Set(['stockValue','stockBValue','jobCost','loss','payable','bill','credit','cash','allocated','refundReserved','refunded','revenue','tax','debit','creditTotal','grossProfit','pay','total']);
let active='overview',runs:Record<string,DemoRun>={},message='';
/** Reset all synthetic scenarios when leaving the demo or changing scope. */
export function resetDemo(){active='overview';runs=Object.fromEntries(demoFlows.map(f=>[f.id,createRun(f)]));message='';}
resetDemo();
const currentFlow=()=>demoFlows.find(f=>f.id===active)??coreFlow;
/** Advance or select an in-memory demo flow with a fictional actor. */
export function demoAction(action:string,id:string,index?:string,actor?:string){
 message='';
 if(action==='module'){if(modules.some(m=>m.id===id))active=id;return;}
 if(action==='reset'){resetDemo();return;}
 if(action==='reset-flow'){const flow=currentFlow();runs[flow.id]=createRun(flow);return;}
 if(action==='next-module'){const flow=currentFlow(),next=flow.steps[runs[flow.id].index];if(next)active=next.module;return;}
 if(action==='run'){
  const flow=currentFlow();
  try{runs[flow.id]=runStep(flow,runs[flow.id],Number(index),actor??'');message='success';}
  catch(error){message=error instanceof Error?error.message:'DEMO_PREREQUISITE';}
 }
}
const money=(value:number)=>new Intl.NumberFormat('en-GB',{minimumFractionDigits:2,maximumFractionDigits:2}).format(value/100);
/** Render localized synthetic-flow controls, metrics and warnings. */
export function demoContent(language:'th'|'en',esc:(s:unknown)=>string){
 const text=(v:DemoText)=>v[language==='th'?0:1];
 const tr=(th:string,en:string)=>text([th,en]);
 const state=runs.core.state;
 const completed=Object.values(runs).reduce((sum,r)=>sum+r.index,0),totalSteps=demoFlows.reduce((sum,f)=>sum+f.steps.length,0);
 const moduleName=(id:string)=>text(modules.find(m=>m.id===id)!.name);
 const pill=(label:string,value:string)=>`<div class="demo-stat"><span>${esc(label)}</span><strong>${esc(value)}</strong></div>`;
 const metrics=(s:DemoState,keys:string[])=>`<div class="demo-metrics">${keys.filter(k=>k in s).map(k=>pill(text(labels[k]),currencyKeys.has(k)?money(number(s,k))+' THB':String(s[k]))).join('')}</div>`;
 const summary=`<div class="demo-metrics">${pill(tr('ขั้นที่ทดลองแล้ว','Steps exercised'),completed+' / '+totalSteps)}${pill(tr('ข้อมูลจริงที่เปลี่ยน','Real records changed'),'0')}${pill(tr('ชุดทดสอบ','Scenarios'),String(demoFlows.length))}</div>`;
 const banner=`<div class="demo-warning" role="note">${icon('shield')}<div><strong>${tr('พื้นที่ทดสอบด้วยข้อมูลสมมติเท่านั้น','Synthetic test workspace only')}</strong><p>${tr('กดทำรายการได้โดยไม่ส่งธุรกรรมไป API ไม่เก็บข้อมูลจริง รีเฟรช ออกจากเมนู หรือเปลี่ยนสาขาจะเริ่มใหม่ ชื่อผู้ปฏิบัติเป็นบทบาทสมมติ ไม่ใช่สิทธิ์ของบัญชีคุณ','Actions never send transaction API requests or store real data. Refresh, leaving this page or switching branches resets the scenario. Actors are fictional roles, not your account permissions.')}</p><small>${tr('ภาษี 10% ระยะประกัน 30 วัน และค่า Payroll เป็นตัวเลขทดสอบ ไม่ใช่นโยบายใช้งานจริง','10% tax, 30-day warranty and payroll values are test assumptions, not live policies.')}</small></div></div>`;
 let body='';
 if(active==='overview'){
  body=`<div class="demo-hero"><div><p class="eyebrow">GARAGEX · DEMO LAB</p><h2>${tr('ทดลองทั้งวงจร เห็นผลทุกขั้น','Explore each step and its effects')}</h2><p>${tr('ชุดหลักเชื่อมข้อมูลร่วมกันตั้งแต่อนุมัติจนถึงปิดงวด ส่วนชุดเสริมแยกข้อมูลเพื่อทดลองได้อิสระ','The core scenario shares data from approval through period close. Supporting scenarios use independent sample data.')}</p></div><button class="primary" type="button" data-demo="module" data-id="approvals">${tr('เริ่มวงจรหลัก','Start core scenario')}</button></div>${summary}<div class="demo-module-grid">${modules.filter(m=>m.id!=='overview').map(m=>{const flow=demoFlows.find(f=>f.id===m.id)??coreFlow,run=runs[flow.id],steps=flow.steps.map((s,i)=>({s,i})).filter(x=>x.s.module===m.id),done=steps.filter(x=>x.i<run.index).length;return `<button type="button" class="demo-module" data-demo="module" data-id="${m.id}"><span>${icon(m.glyph)}</span><strong>${esc(text(m.name))}</strong><small>${done}/${steps.length} ${tr('ขั้น','steps')} · ${tr(flow.id==='core'?'ใช้ข้อมูลวงจรหลัก':'ชุดข้อมูลแยก',flow.id==='core'?'Shared core data':'Independent scenario')}</small><progress max="${steps.length}" value="${done}">${done}/${steps.length}</progress></button>`;}).join('')}</div>`;
 }else{
  const flow=currentFlow(),run=runs[flow.id],next=flow.steps[run.index];
  const selected=flow.steps.map((s,i)=>({s,i})).filter(x=>x.s.module===active);
  const fields:Record<string,string[]>={approvals:[],service:[],purchasing:['received','payable','stock','stockValue'],inventory:['stock','reserved','held','used','stockValue','stockB','stockBValue','transit','jobCost','loss'],workorders:['actualMinutes','qcAttempts','held','used','jobCost'],billing:['bill','credit','cash','allocated','refundReserved','refunded'],tax:['bill','credit','revenue','tax'],accounting:['cash','stockValue','stockBValue','jobCost','loss','payable','revenue','tax','debit','creditTotal'],hr:['minutes','otMinutes','pay'],pos:['stock','cart','total','cash','refunded'],loyalty:['points','earned','redeemed','restored','expired'],import:['rows','errors','inserted'],cms:['quota','used'],notifications:['attempts','sent'],reports:['revenue','jobCost','grossProfit','loss','cash','payable']};
  body=`<div class="demo-heading"><div><p class="eyebrow">${esc(text(flow.title))}</p><h2>${esc(moduleName(active))}</h2></div><button class="secondary" type="button" data-demo="reset-flow">${tr(flow.id==='core'?'เริ่มวงจรหลักใหม่':'เริ่มชุดนี้ใหม่',flow.id==='core'?'Reset core scenario':'Reset this scenario')}</button></div>${metrics(run.state,fields[active]??[])}
   ${active==='purchasing'?`<p class="demo-formula">${tr('ค้างรับตาม PO','PO outstanding')}: <strong>${15-number(state,'received')}</strong> / 15 · ${tr('ของรอตรวจ','Quarantine')}: ${number(state,'quarantine')}</p>`:''}
   ${active==='inventory'?`<p class="demo-formula">${tr('พร้อมเบิกคลัง A = คงเหลือ − จอง','Warehouse A available = on-hand − reserved')} = <strong>${number(state,'stock')-number(state,'reserved')}</strong> · ${tr('ต้นทุนเฉลี่ยจากมูลค่าคงเหลือ','Average from carrying value')}: ${number(state,'stock')?(number(state,'stockValue')/number(state,'stock')/100).toFixed(4):'—'} THB</p>`:''}
   ${active==='billing'?`<p class="demo-formula">${tr('หนี้ค้าง = บิล − ลดหนี้ − จัดสรร','Due = bill − credit − allocated')} = <strong>${money(number(state,'bill')-number(state,'credit')-number(state,'allocated'))}</strong> THB · ${tr('เงินที่ยังไม่จัดสรร','Unallocated')}: ${money(number(state,'cash')-number(state,'allocated'))} THB</p>`:''}
   ${active==='workorders'?`<p class="demo-formula">${tr('สถานะหลัก','Main status')}: <strong>${esc(String(state.work))}</strong> · ${tr('ประกันตัวอย่าง','Sample warranty')}: ${esc(state.warrantySnapshot??'—')}</p>`:''}
   ${active==='approvals'||active==='service'?`<p class="demo-formula">${tr('นโยบาย','Policy')}: <strong>${esc(state.policy)}</strong> · ${tr('รุ่นราคา','Price revision')}: ${esc(state.priceRevision??'—')}</p>`:''}
   ${active==='cms'&&run.state.status!=='Draft'?`<article class="demo-preview"><span>GarageX Demo</span><h3>${tr('บริการรถยนต์ครบวงจร','Complete automotive service')}</h3><p>${tr('พื้นที่ Preview สมมติ ไม่มีการเผยแพร่เว็บไซต์จริง','Synthetic preview; no real website publishing')}</p><small>${esc(run.state.status)}</small></article>`:''}
   ${active==='import'?`<div class="table-scroll"><table><thead><tr><th>Code</th><th>${tr('ชื่อ','Name')}</th><th>${tr('ผลตรวจตัวอย่าง','Sample validation')}</th></tr></thead><tbody>${[1,2,3].map(i=>`<tr><td>${run.index>=3?'ITEM-00'+i:i===3?'—':'ITEM-001'}</td><td>Demo item ${i}</td><td>${run.index>=3?'✓':i===1?'—':tr(i===2?'รหัสซ้ำ':'รหัสขาด',i===2?'Duplicate':'Missing')}</td></tr>`).join('')}</tbody></table></div>`:''}
   ${next?`<div class="demo-next"><div><small>${tr('ขั้นถัดไปของชุดทดสอบ','Next scenario step')} · ${esc(moduleName(next.module))}</small><strong>${esc(text(next.title))}</strong></div>${next.module!==active?`<button type="button" class="primary" data-demo="next-module">${tr('ไปขั้นถัดไป','Go to next step')}</button>`:''}</div>`:`<div class="notice-box">${tr('จบชุดทดสอบแล้ว ประวัติด้านล่างเป็นเหตุการณ์ในตัวจำลองเท่านั้น','Scenario completed. History below contains simulated events only.')}</div>`}
   <label class="field demo-actor"><span>${tr('ผู้ปฏิบัติสมมติสำหรับทดสอบขั้นตอน','Fictional scenario actor')}</span><select id="demo-actor">${[...new Set(flow.steps.map(s=>s.actor))].map(actor=>`<option value="${actor}" ${actor===next?.actor?'selected':''}>${actor}</option>`).join('')}</select><small>${tr('ลองเลือกบทบาทอื่นเพื่อทดสอบการปฏิเสธ ไม่เปลี่ยนสิทธิ์ผู้ใช้จริง','Choose another role to test rejection; real user permissions do not change.')}</small></label>
   <div class="demo-steps">${selected.map(({s,i})=>`<article class="demo-step ${i<run.index?'done':i===run.index?'current':''}"><span class="demo-step-number">${i<run.index?'✓':i+1}</span><div><h3>${esc(text(s.title))}</h3><p>${esc(text(s.detail))}</p><small>${esc(s.actor)}</small></div><button type="button" class="${i===run.index?'primary':'secondary'}" data-demo="run" data-index="${i}" ${i<run.index?'disabled':''}>${tr(i<run.index?'ทำแล้ว':i===run.index?'ดำเนินการ':'ลองข้ามขั้น',i<run.index?'Done':i===run.index?'Run step':'Try out of order')}</button></article>`).join('')}</div>
   ${active==='accounting'&&state.posted===true?`<div class="table-scroll"><table><thead><tr><th>${tr('บัญชีตัวอย่าง','Sample account')}</th><th>${tr('เดบิต','Debit')}</th><th>${tr('เครดิต','Credit')}</th></tr></thead><tbody>${[['cash',state.cash,0],['stockValue',number(state,'stockValue')+number(state,'stockBValue'),0],['jobCost',state.jobCost,0],['loss',state.loss,0],['payable',0,state.payable],['revenue',0,state.revenue],['tax',0,state.tax]].map(([k,d,c])=>`<tr><td>${esc(text(labels[String(k)]))}</td><td>${money(Number(d))}</td><td>${money(Number(c))}</td></tr>`).join('')}</tbody></table></div>`:''}
   <details class="demo-history" ${run.history.length?'open':''}><summary>${tr('ประวัติการกดในชุดทดสอบ','Scenario action history')} (${run.history.length})</summary><ol>${run.history.slice().reverse().map(h=>`<li><strong>${esc(text(flow.steps.find(s=>s.id===h.id)!.title))}</strong><small>${esc(h.actor)} · ${esc(new Date(h.at).toLocaleString(language==='th'?'th-TH':'en-GB',{timeZone:'Asia/Bangkok'}))}</small></li>`).join('')}</ol></details>`;
 }
 const feedback:Record<string,DemoText>={success:['ดำเนินการในตัวจำลองแล้ว ไม่เปลี่ยนยอดจริง','Simulated action completed; real balances unchanged'],DEMO_SEQUENCE:['ยังทำขั้นนี้ไม่ได้ — ทำขั้นก่อนหน้าให้ครบ หรือรายการนี้ทำไปแล้ว','Step blocked — complete preceding steps; completed actions cannot be repeated'],DEMO_ACTOR:['บทบาทสมมติไม่ตรงกับผู้ทำขั้นตอนนี้ — เลือกตามชื่อที่ระบุ','Wrong scenario actor — select the role named on this step'],DEMO_PREREQUISITE:['ข้อมูลก่อนหน้ายังไม่ครบ จึงไม่เปลี่ยนสถานะหรือยอด','Prerequisites missing; no state or balance changes'],DEMO_INVARIANT:['ผลคำนวณไม่ผ่านเงื่อนไข จึงไม่บันทึกผลจำลอง','Calculation invariant failed; simulation not changed']};
 return `${banner}<div class="demo-toolbar"><p>${tr('ไม่มีข้อมูลจริง · THB · ตัวเลขและบทบาทสมมติ','No real data · THB · fictional values and actors')}</p><button class="secondary" type="button" data-demo="reset">${tr('เริ่มใหม่ทั้งหมด','Reset all scenarios')}</button></div><div class="demo-layout"><nav class="demo-tabs" aria-label="${tr('โมดูลทดสอบ','Test modules')}">${modules.map(m=>`<button type="button" data-demo="module" data-id="${m.id}" class="${m.id===active?'selected':''}" ${m.id===active?'aria-current="page"':''}>${icon(m.glyph)}${esc(text(m.name))}</button>`).join('')}</nav><section class="demo-body"><div id="demo-feedback" tabindex="-1" role="${message&&message!=='success'?'alert':'status'}" class="${message==='success'?'notice-box':'error-box'}" ${message?'':'hidden'}>${message?esc(text(feedback[message]??feedback.DEMO_PREREQUISITE)):''}</div>${body}</section></div>`;
}
