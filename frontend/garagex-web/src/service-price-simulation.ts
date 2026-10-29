/** File role: Service-price input, preview and invalidation UI. */
import { request } from './api';

type Price = {id:string;revision:number;amount:string;currency:string};
type Result = {revision:number|null;unitCode:string|null;unitPrice:string|null;currency:string|null;quantity:string|null;atUtc:string|null;unroundedAmount:string|null;issues:string[];missingPolicy:string[];canSubmit:boolean};
let result: Result | undefined;
type Text = (value:string)=>string;
/** Discard a stale service-price simulation result. */
export function resetSimulation() { result=undefined; }
/** Render the current service-price calculation and readiness result. */
function output(t:Text,esc:Text) {
  if(!result)return '';
  const at=result.atUtc ? new Intl.DateTimeFormat('en-GB',{dateStyle:'short',timeStyle:'short',timeZone:'Asia/Bangkok'}).format(new Date(result.atUtc.endsWith('Z')?result.atUtc:result.atUtc+'Z')) : t('notSpecified');
  return `<h3 class="font-bold">${esc(t('simResult'))}</h3><p>${esc(t('version'))}: ${result.revision??'—'} · ${esc(t('unitCode'))}: ${esc(t(result.unitCode??'notSpecified'))} · ${esc(t('simAt'))}: ${esc(at)}</p>${result.unroundedAmount!==null?`<p class="text-lg font-bold">${esc(result.unitPrice!)} × ${esc(result.quantity!)} = ${esc(result.unroundedAmount)} ${esc(result.currency!)}</p>`:`<p>${esc(t('simNoAmount'))}</p>`}<p>${esc(t('simExact'))}</p>${result.issues.length?`<ul class="list-disc pl-5">${result.issues.map(code=>`<li>${esc(t(code))}</li>`).join('')}</ul>`:''}<h3 class="font-bold mt-4">${esc(t('simBlocked'))}</h3><ul class="list-disc pl-5">${result.missingPolicy.map(code=>`<li>${esc(t(code))}</li>`).join('')}</ul>`;
}
/** Render the price-simulation form and output. */
export function simulationContent(prices:Price[],t:Text,esc:Text) {
  return `<section class="card"><h2 class="font-bold">${esc(t('simTitle'))}</h2><p>${esc(t('simHelp'))}</p><form id="price-simulation-form" class="mt-4 grid gap-4 md:grid-cols-2" novalidate><label class="field"><span>${esc(t('simPrice'))}</span><select name="priceId"><option value="">${esc(t('choose'))}</option>${prices.map(p=>`<option value="${esc(p.id)}">${p.revision} · ${esc(p.amount)} ${esc(p.currency)}</option>`).join('')}</select><small>${esc(t('simPage'))}</small></label><label class="field"><span>${esc(t('simQuantity'))}</span><input name="quantity" type="number" min="0.0001" max="1000000" step="0.0001" /><small>${esc(t('simQuantityHelp'))}</small></label><label class="field"><span>${esc(t('simAt'))}</span><input name="at" type="datetime-local" /></label><button type="submit" class="primary">${esc(t('simRun'))}</button></form><div id="simulation-result" role="status" class="mt-4 space-y-2">${output(t,esc)}</div></section>`;
}
/** Clear an earlier result after simulation inputs change. */
export function invalidateSimulation(form:HTMLFormElement) {
  if(form.id!=='price-simulation-form')return;
  resetSimulation();const target=document.getElementById('simulation-result');if(target)target.textContent='';
}
/** Send service-price inputs for a read-only server calculation. */
export async function simulatePrice(form:HTMLFormElement,values:FormData,service:{id:string;version:number},t:Text,esc:Text) {
  invalidateSimulation(form);
  const at=String(values.get('at')??'');
  result=await request<Result>(`/api/service/catalog/${service.id}/prices/simulate`,'POST',{
    priceId:values.get('priceId')||null,version:service.version,quantity:values.get('quantity')||null,at:at?at+':00+07:00':null
  });
  const target=document.getElementById('simulation-result');if(target)target.innerHTML=output(t,esc);
}

export const simulationMessages: Record<'th'|'en',Record<string,string>> = {
 th: {
  simTitle:'ตรวจความพร้อมและจำลองราคา', simHelp:'เลือกรุ่นแบบร่างเพื่อทดลองคำนวณ ไม่ใช่การเลือกราคาขายอัตโนมัติหรือการอนุมัติ',
  simPrice:'รุ่นราคาที่ต้องการตรวจ', simPage:'รุ่นในหน้าประวัติปัจจุบัน ใช้ก่อนหน้า/ถัดไปเพื่อเลือกรุ่นอื่น',
  simQuantity:'จำนวนที่ใช้จำลอง', simQuantityHelp:'เครื่องมือรับจำนวนมากกว่า 0 ถึง 1,000,000 ทศนิยมไม่เกิน 4 ตำแหน่ง ขอบเขตนี้ไม่ใช่นโยบายจำนวนขาย',
  simAt:'วันเวลาที่ใช้ตรวจ (กรุงเทพฯ)', simRun:'ตรวจและจำลอง', simResult:'ผลจำลองรุ่นที่เลือก', simNoAmount:'ยังคำนวณไม่ได้ กรุณาแก้ข้อมูลที่ระบุด้านล่าง',
  simExact:'ผลคูณยังไม่ปัดเศษ ไม่คำนวณภาษีหรือส่วนลด และไม่ใช่ยอดชำระ เวลาและรุ่นนี้ใช้ทดลองเท่านั้น', simBlocked:'ยังส่งอนุมัติไม่ได้ — สิ่งที่ต้องดำเนินการ',
  SIM_PRICE_REQUIRED:'เลือกรุ่นราคา หากยังไม่มี ให้ผู้มีสิทธิ์เพิ่มราคาแบบร่างก่อน',
  SIM_QUANTITY_REQUIRED:'กรอกจำนวนมากกว่า 0 ถึง 1,000,000 และทศนิยมไม่เกิน 4 ตำแหน่ง',
  SIM_TIME_REQUIRED:'กรอกวันเวลาที่ต้องการตรวจ พร้อมเขตเวลา',
  SIM_UNIT_CHANGED:'หน่วยของราคาเดิมไม่ตรงกับบริการปัจจุบัน กรุณาสร้างรุ่นราคาให้ตรงหน่วย',
  SIM_OUTSIDE_PERIOD:'วันเวลาที่ตรวจอยู่นอกช่วงของรุ่นนี้ (ไม่รวมเวลาสิ้นสุด) ตรวจช่วงวันที่หรือเลือกรุ่นอื่น',
  SIM_OVERLAP:'ช่วงวันที่ทับซ้อนกับราคาแบบร่างหน่วยและสกุลเงินเดียวกัน ต้องจัดการช่วงเวลาก่อนเผยแพร่',
  SIM_SCOPE_PENDING:'ยังไม่มีการยืนยันบริษัท/สาขาที่นโยบายใช้ได้ ต้องกำหนดขอบเขตธุรกิจ',
  SIM_PRICE_APPROVAL_PENDING:'ราคาและวันมีผลยังเป็นแบบร่าง ต้องมีหลักฐานยืนยันก่อนใช้จริง',
  SIM_TAX_PENDING:'ยังไม่ยืนยันราคารวม/ไม่รวมภาษีและกฎภาษีที่เกี่ยวข้อง',
  SIM_ROUNDING_PENDING:'ยังไม่ยืนยันความละเอียดและวิธีปัดเศษจำนวน/เงิน',
  SIM_EVENT_PENDING:'ยังไม่ยืนยันเหตุการณ์ที่ใช้เลือกวันเวลาและรุ่นราคา',
  SIM_AUTHORITY_PENDING:'ยังไม่มีอำนาจอนุมัติที่ยืนยัน ต้องระบุผู้อนุมัติที่ต่างจากผู้จัดทำและหลักฐานมอบอำนาจ',
  SIM_WORKFLOW_PENDING:'กระบวนการส่งอนุมัติ/เผยแพร่ยังไม่เปิดใช้ ผลตรวจนี้ไม่ส่งคำขออนุมัติ'
 },
 en: {
  simTitle:'Readiness and price simulation', simHelp:'Choose a draft revision for arithmetic preview. This does not automatically resolve a sale price or approve a policy.',
  simPrice:'Price revision to check', simPage:'Revisions on the current history page. Use Previous/Next for other revisions.',
  simQuantity:'Simulation quantity', simQuantityHelp:'Tool limit: greater than 0 through 1,000,000, up to 4 decimal places. This is not a sales quantity policy.',
  simAt:'Check date and time (Bangkok)', simRun:'Check and simulate', simResult:'Selected revision preview', simNoAmount:'Cannot calculate yet. Resolve the input issues below.',
  simExact:'Exact product without rounding, tax or discount calculation; not an amount due. Time and revision are hypothetical inputs.', simBlocked:'Cannot submit for approval — required actions',
  SIM_PRICE_REQUIRED:'Select a price revision. If none exists, an authorized editor must create a price draft.',
  SIM_QUANTITY_REQUIRED:'Enter a quantity greater than 0 through 1,000,000 with up to 4 decimal places.',
  SIM_TIME_REQUIRED:'Enter the check date and time with a timezone.',
  SIM_UNIT_CHANGED:'The saved price unit differs from the current service. Create a price revision with the correct unit.',
  SIM_OUTSIDE_PERIOD:'The check time is outside this revision’s interval (end excluded). Review dates or choose another revision.',
  SIM_OVERLAP:'Another same-unit, same-currency draft overlaps this interval. Resolve the periods before publication.',
  SIM_SCOPE_PENDING:'Business company/branch eligibility has not been confirmed. Define the policy scope.',
  SIM_PRICE_APPROVAL_PENDING:'The price and effective dates are drafts and need confirmation evidence before actual use.',
  SIM_TAX_PENDING:'Tax-inclusive/exclusive basis and applicable tax rules are not confirmed.',
  SIM_ROUNDING_PENDING:'Quantity/money precision and rounding rules are not confirmed.',
  SIM_EVENT_PENDING:'The business event selecting pricing time/revision is not confirmed.',
  SIM_AUTHORITY_PENDING:'Approval authority is not configured. Identify an approver distinct from the author and evidence of authority.',
  SIM_WORKFLOW_PENDING:'Submission/publication workflow is unavailable. This check does not send an approval request.'
 }
};
