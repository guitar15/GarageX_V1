/** Development-only discount-policy approval and effective-date exercise. */
import {request} from './api';
import {pickReference} from './reference-picker';

type Draft={id:string;code:string;name:string;version:number};
type Revision={id:string;policyCode:string;policyName:string;revision:number;version:number;status:string;discountType:string;value:string;currency:string;effectiveFromUtc:string;effectiveToUtc:string;submittedBy:string;selectedApproverId:string;approvedBy:string|null};
type Snapshot={id:string;transactionReference:string;policyCode:string;revision:number;discountType:string;value:string;currency:string;applicableUtc:string};
let data:{revisions:Revision[];snapshots:Snapshot[];simulationOnly:boolean}|null=null;
let approver:{id:string;code:string;name:string}|undefined;
let requestId=crypto.randomUUID();
export const discountSandboxMessages:Record<string,Record<string,string>>={
 th:{POLICY_NOT_EFFECTIVE:'ไม่พบรุ่นที่เผยแพร่และมีผลในเวลาที่เลือก',POLICY_PERIOD_OVERLAP:'ช่วงวันมีผลซ้อนกับรุ่นที่เผยแพร่แล้ว',POLICY_ACTION_BLOCKED:'สถานะยังไม่พร้อมสำหรับขั้นตอนนี้',SELF_APPROVAL_DENIED:'ผู้จัดทำตรวจหรืออนุมัตินโยบายของตนเองไม่ได้',BACKDATED_PUBLICATION_BLOCKED:'การเผยแพร่ย้อนหลังต้องใช้กระบวนการเฉพาะ'},
 en:{POLICY_NOT_EFFECTIVE:'No published policy is effective at the selected time.',POLICY_PERIOD_OVERLAP:'Effective period overlaps a published revision.',POLICY_ACTION_BLOCKED:'This transition is not allowed from the current status.',SELF_APPROVAL_DENIED:'The author cannot review or approve their own policy.',BACKDATED_PUBLICATION_BLOCKED:'Backdated publication needs a separate governed process.'}
};
export function resetDiscountSandbox(){data=null;approver=undefined;requestId=crypto.randomUUID();}
export async function loadDiscountSandbox(signal?:AbortSignal){
 try{data=await request<typeof data>('/api/pricing/discount-sandbox','GET',undefined,signal);}
 catch(error){if((error as {status?:number}).status===404){data=null;return;}throw error;}
}
const at=(s:string)=>s.length===16?s+':00+07:00':s+'+07:00';
export function discountSandboxContent(drafts:Draft[],language:'th'|'en',esc:(v:unknown)=>string,actor:{id:string;isCompanyAdmin:boolean},permissions:string[]){
 if(!data)return '';
 const th=language==='th', x=(a:string,b:string)=>th?a:b;
 const when=(value:string)=>new Date(value.endsWith('Z')?value:value+'Z').toLocaleString(th?'th-TH':'en-GB',{timeZone:'Asia/Bangkok'});
 const canApprove=permissions.includes('approvals.write');
 const button=(action:string,id:string,version:number,label:string)=>`<button type="button" class="secondary" data-policy="${action}" data-id="${esc(id)}" data-version="${version}">${esc(label)}</button>`;
 return `<section class="card"><h2>${x('ทดลองนโยบายส่วนลดและการอนุมัติ','Discount policy approval sandbox')}</h2><p class="notice-box">${x('เฉพาะฐานข้อมูลพัฒนา: ผลเผยแพร่และ snapshot ในส่วนนี้ไม่ถูกนำไปคิดราคา ออกบิล หรือขาย POS และไม่ใช่การรับรองผู้มีอำนาจจริง','Development data only: sandbox publication and snapshots never affect quotes, invoices or POS, and do not certify real authority.')}</p>
 ${permissions.includes('discounts.write')?`<form id="discount-sandbox-submit" class="grid gap-3 md:grid-cols-2 mt-4"><label class="field"><span>${x('นโยบายแบบร่าง','Draft policy')}</span><select name="draftId" required><option value="">${x('เลือก','Choose')}</option>${drafts.map(d=>`<option value="${esc(d.id)}">${esc(d.code)} · ${esc(d.name)} · v${d.version}</option>`).join('')}</select></label><div class="field"><span>${x('ผู้อนุมัติตัวอย่าง','Sample approver')}</span>${button('pickApprover','',0,approver?approver.code+' · '+approver.name:x('เลือกผู้ใช้','Choose user'))}</div><label class="field"><span>${x('เริ่มใช้ (เวลาไทย)','Effective from (Bangkok)')}</span><input type="datetime-local" name="from" required/></label><label class="field"><span>${x('สิ้นสุด (ไม่รวมเวลานี้)','Effective to (exclusive)')}</span><input type="datetime-local" name="to" required/></label><label class="field md:col-span-2"><span>${x('เหตุผลและผลกระทบ','Change reason and impact')}</span><textarea name="reason" maxlength="500" required></textarea></label><button class="primary" type="submit">${x('ส่งตรวจตัวอย่าง','Submit simulation')}</button></form>`:''}
 <h3 class="font-bold mt-5">${x('รุ่นและสถานะ','Revisions and status')}</h3>${data.revisions.map(r=>`<article class="border rounded-xl p-3 my-2"><strong>${esc(r.policyCode)} · v${r.revision} · ${esc(r.status)}</strong><p>${esc(r.discountType)} ${esc(r.value)} ${esc(r.currency)} · ${esc(when(r.effectiveFromUtc))} → ${esc(when(r.effectiveToUtc))}</p><div class="flex gap-2 mt-2">${canApprove&&r.status==='InReview'&&r.submittedBy!==actor.id?button('review',r.id,r.version,x('ตรวจแล้ว','Mark reviewed')):''}${canApprove&&r.status==='PendingApproval'&&r.selectedApproverId===actor.id?button('approve',r.id,r.version,x('อนุมัติตัวอย่าง','Approve simulation')):''}${canApprove&&r.status==='Approved'&&actor.isCompanyAdmin&&r.approvedBy!==actor.id?button('publish',r.id,r.version,x('เผยแพร่ตัวอย่าง','Publish simulation')):''}</div></article>`).join('')||`<p>${x('ยังไม่มีรุ่นทดลอง','No simulation revisions')}</p>`}
 ${permissions.includes('discounts.write')?`<form id="discount-sandbox-evaluate" class="grid gap-3 md:grid-cols-2 mt-5"><h3 class="font-bold md:col-span-2">${x('ทดลองเลือกรุ่นและเก็บ snapshot','Resolve version and save a synthetic snapshot')}</h3><label class="field"><span>${x('รหัสนโยบาย','Policy code')}</span><input name="code" maxlength="32" required/></label><label class="field"><span>${x('เลขอ้างอิงธุรกรรมสมมติ','Synthetic transaction reference')}</span><input name="reference" maxlength="80" required/></label><label class="field"><span>${x('เวลาเหตุการณ์ (เวลาไทย)','Applicable time (Bangkok)')}</span><input type="datetime-local" name="applicable" required/></label><button class="secondary" type="submit">${x('บันทึก snapshot ตัวอย่าง','Save synthetic snapshot')}</button></form>`:''}
 <h3 class="font-bold mt-5">${x('หลักฐานค่าที่ใช้','Saved value snapshots')}</h3>${data.snapshots.map(s=>`<p class="my-2">${esc(s.transactionReference)} · ${esc(s.policyCode)} v${s.revision} · ${esc(s.discountType)} ${esc(s.value)} ${esc(s.currency)} · ${esc(when(s.applicableUtc))}</p>`).join('')||`<p>${x('ยังไม่มี snapshot','No snapshots')}</p>`}</section>`;
}
export async function discountSandboxAction(action:string,id:string,version:number){
 if(action==='pickApprover'){approver=await pickReference('/api/company/users',x=>x,v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]!)));return;}
 await request(`/api/pricing/discount-sandbox/${id}/${action}`,'POST',{requestId:crypto.randomUUID(),version});await loadDiscountSandbox();
}
export async function discountSandboxSubmit(form:HTMLFormElement,values:FormData,drafts:Draft[]){
 if(form.id==='discount-sandbox-submit'){
   const draft=drafts.find(x=>x.id===values.get('draftId'));if(!draft||!approver)throw new Error('VALIDATION_FAILED');
   await request(`/api/pricing/discount-sandbox/${draft.id}/submit`,'POST',{requestId,draftVersion:draft.version,effectiveFrom:at(String(values.get('from'))),effectiveTo:at(String(values.get('to'))),changeReason:values.get('reason'),approverId:approver.id});
   approver=undefined;requestId=crypto.randomUUID();await loadDiscountSandbox();return true;
 }
 if(form.id==='discount-sandbox-evaluate'){
   await request('/api/pricing/discount-sandbox/evaluate','POST',{requestId,policyCode:values.get('code'),applicableAt:at(String(values.get('applicable'))),transactionReference:values.get('reference')});
   requestId=crypto.randomUUID();await loadDiscountSandbox();return true;
 }
 return false;
}
