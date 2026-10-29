/** Work-order parts requests record demand only; no reservation or stock issue occurs. */
import {request} from './api';
import {pickReference} from './reference-picker';

type PartRequest={id:string;itemCode:string;itemName:string;unitCode:string;quantity:string;reason:string;requesterName:string;requestedUtc:string;status:string};
let items:PartRequest[]=[],selected:{id:string;code:string;name:string}|undefined,requestId=crypto.randomUUID();
export function resetPartsRequests(){items=[];selected=undefined;requestId=crypto.randomUUID();}
export async function loadPartsRequests(orderId:string){items=(await request<{items:PartRequest[]}>(`/api/workorders/${orderId}/parts-requests`)).items;selected=undefined;requestId=crypto.randomUUID();}
const label:Record<string,Record<string,string>>={
 th:{partsRequestTitle:'คำขอเบิกอะไหล่',partsRequestHelp:'บันทึกความต้องการอะไหล่เท่านั้น ยังไม่อนุมัติ จอง หรือตัดสต็อก',partsRequestChoose:'เลือกอะไหล่',partsRequestQuantity:'จำนวนหน่วยฐาน',partsRequestReason:'เหตุผลการเบิก',partsRequestSave:'บันทึกคำขอ',Requested:'รอการตรวจสอบ',PARTS_REQUEST_ITEM_INVALID:'อะไหล่หรือจำนวนไม่ถูกต้องตามหน่วยฐาน',PartsRequested:'บันทึกคำขอเบิกอะไหล่'},
 en:{partsRequestTitle:'Parts requests',partsRequestHelp:'Records demand only; no approval, reservation or stock issue occurs.',partsRequestChoose:'Choose part',partsRequestQuantity:'Base-unit quantity',partsRequestReason:'Request reason',partsRequestSave:'Save request',Requested:'Awaiting review',PARTS_REQUEST_ITEM_INVALID:'Part or quantity is invalid for its base unit.',PartsRequested:'Parts request recorded'}
};
export const partsRequestMessages=label;
export function partsRequestsContent(canWrite:boolean,received:boolean,t:(key:string)=>string,esc:(v:unknown)=>string){
 return `<section class="mt-6 border-t pt-5"><h3 class="font-bold">${esc(t('partsRequestTitle'))}</h3><p class="notice-box my-3">${esc(t('partsRequestHelp'))}</p>${canWrite&&received?`<form id="parts-request-form" class="grid gap-3 md:grid-cols-2"><div class="field"><span>${esc(t('partsRequestChoose'))}</span><button type="button" class="secondary" data-intake="pickPart">${esc(selected?selected.code+' · '+selected.name:t('partsRequestChoose'))}</button></div><label class="field"><span>${esc(t('partsRequestQuantity'))}</span><input name="quantity" type="number" min="0.0001" max="99999999999999.9999" step="0.0001" required/></label><label class="field md:col-span-2"><span>${esc(t('partsRequestReason'))}</span><textarea name="reason" maxlength="500" required></textarea></label><button class="primary" type="submit">${esc(t('partsRequestSave'))}</button></form>`:''}<div class="mt-4">${items.map(x=>`<p class="my-2">${esc(x.itemCode)} · ${esc(x.itemName)} — ${esc(x.quantity)} ${esc(x.unitCode)} · ${esc(t(x.status))} · ${esc(x.requesterName)}<br/><span class="text-sm">${esc(x.reason)}</span></p>`).join('')}</div></section>`;
}
export async function pickPart(t:(key:string)=>string){selected=await pickReference('/api/inventory/masters/items',t,v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]!)));return Boolean(selected);}
export async function savePartsRequest(orderId:string,version:number,data:FormData){
 if(!selected)throw new Error('PARTS_REQUEST_ITEM_INVALID');
 await request(`/api/workorders/${orderId}/parts-requests`,'POST',{requestId,version,itemId:selected.id,quantity:data.get('quantity'),reason:data.get('reason')});
 await loadPartsRequests(orderId);
}
