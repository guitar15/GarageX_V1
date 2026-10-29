/** File role: Stock-count observation list and entry UI. */
import {request} from './api';
import {pickReference} from './reference-picker';
type Observation={id:string;itemCode:string;itemName:string;unitName:string;warehouseName:string;binName:string;quantity:string;reference:string;note:string;countedUtc:string;recorderName:string};
let references:Record<string,{id:string;label:string}>={};
let observations:Observation[]=[],total=0,page=1,requestId=crypto.randomUUID();
/** Clear selected stock-count references, rows and request key. */
export function resetCounts(){references={};observations=[];total=0;page=1;requestId=crypto.randomUUID();}
/** Load a page of scoped stock-count observations. */
export async function loadCounts(signal?:AbortSignal){const r=await request<{items:Observation[];total:number}>(`/api/inventory/count-observations?page=${page}`,'GET',undefined,signal);if(signal?.aborted)return;observations=r.items;total=r.total;}
/** Render the stock-count list and entry form with write gating. */
export function countContent(t:(key:string)=>string,esc:(s:unknown)=>string,write:boolean){
 const ref=(key:string)=>`<label class="field"><span>${esc(t('count'+key))}</span><input name="${key}" type="hidden" value="${esc(references[key]?.id??'')}"/><button type="button" class="secondary" data-count="pick" data-id="${key}">${esc(references[key]?.label??t('chooseReference'))}</button></label>`;
 return `<section class="card"><h2 class="font-bold">${esc(t('stockCounts'))}</h2><p class="notice-box my-3">${esc(t('countHelp'))}</p>${write?`<form id="stock-count-form" class="grid gap-3 md:grid-cols-2">${ref('WarehouseId')}${ref('BinId')}${ref('ItemId')}<label class="field"><span>${esc(t('countQuantity'))}</span><input name="quantity" type="number" min="0" max="99999999999999.9999" step="0.0001" required/></label><label class="field"><span>${esc(t('countTime'))}</span><input name="countedAt" type="datetime-local" step="1" required/></label><label class="field"><span>${esc(t('countReference'))}</span><input name="reference" maxlength="160" required/></label><label class="field"><span>${esc(t('countNote'))}</span><textarea name="note" maxlength="1000"></textarea></label><button class="primary" type="submit">${esc(t('countSave'))}</button></form>`:''}<div class="table-scroll mt-4"><table><thead><tr>${['countItemId','countWarehouseId','countBinId','countQuantity','countTime','countReference','countNote','countRecorder'].map(k=>`<th>${esc(t(k))}</th>`).join('')}</tr></thead><tbody>${observations.map(o=>`<tr><td>${esc(o.itemCode)} · ${esc(o.itemName)}</td><td>${esc(o.warehouseName)}</td><td>${esc(o.binName)}</td><td>${esc(o.quantity)} ${esc(o.unitName)}</td><td>${esc(new Date(o.countedUtc.endsWith('Z')?o.countedUtc:o.countedUtc+'Z').toLocaleString('en-GB',{timeZone:'Asia/Bangkok'}))}</td><td>${esc(o.reference)}</td><td>${esc(o.note)}</td><td>${esc(o.recorderName)}</td></tr>`).join('')}</tbody></table></div><div class="flex gap-3 mt-3"><span>${esc(t('total'))} ${total} · ${esc(t('page'))} ${page}</span><button type="button" class="secondary" data-count="previous" ${page===1?'disabled':''}>${esc(t('previous'))}</button><button type="button" class="secondary" data-count="next" ${page*20>=total?'disabled':''}>${esc(t('next'))}</button></div></section>`;
}
/** Handle stock-count selection and navigation actions. */
export async function countClick(action:string,id:string,t:(k:string)=>string,esc:(s:unknown)=>string){
 if(action==='pick'){
  const paths:Record<string,string>={WarehouseId:'/api/inventory/masters/warehouses',BinId:'/api/inventory/masters/bins',ItemId:'/api/inventory/masters/items'};
  if(!paths[id])return false;
  const selected=await pickReference(paths[id],t,esc);if(selected){references[id]={id:selected.id,label:selected.code+' · '+selected.name};const input=document.querySelector<HTMLInputElement>(`#stock-count-form [name="${id}"]`)!;input.value=selected.id;input.parentElement!.querySelector('button')!.textContent=references[id].label;}
  return false;
 }
 if(action==='next'||action==='previous'){page+=action==='next'?1:-1;await loadCounts();}return true;
}
/** Submit a stock-count observation through the authorized API. */
export async function submitCount(form:HTMLFormElement,data:FormData){
 if(form.id!=='stock-count-form')return false;
 const time=String(data.get('countedAt')??'');
 await request('/api/inventory/count-observations','POST',{requestId,warehouseId:data.get('WarehouseId'),binId:data.get('BinId'),itemId:data.get('ItemId'),quantity:data.get('quantity'),reference:data.get('reference'),note:data.get('note'),countedAt:time+(time.length===16?':00':'')+'+07:00'});
 page=1;await loadCounts();requestId=crypto.randomUUID();references={};return true;
}
export const countMessages:Record<string,Record<string,string>>={
 th:{stockCounts:'ผลตรวจนับอะไหล่',countHelp:'บันทึกจำนวนที่ตรวจนับในหน่วยฐานเท่านั้น ยังไม่ปรับยอดสต็อก ไม่ใช่ยอดพร้อมเบิก และไม่คำนวณผลต่างหรือต้นทุน รองรับสินค้าที่ไม่ติดตาม Lot/Serial หากนับใหม่ให้บันทึกครั้งใหม่พร้อมหมายเหตุ ประวัติเดิมยังคงอยู่',countWarehouseId:'คลัง',countBinId:'ตำแหน่งเก็บในคลังที่เลือก',countItemId:'สินค้า',countQuantity:'จำนวนที่นับได้ (หน่วยฐาน)',countTime:'เวลาตรวจนับ (ประเทศไทย)',countReference:'เลขใบตรวจนับ / เอกสารอ้างอิง',countNote:'หมายเหตุ / เหตุผลการนับใหม่',countSave:'บันทึกผลตรวจนับ ไม่ปรับสต็อก',countRecorder:'ผู้บันทึก',COUNT_REFERENCE_INVALID:'บันทึกไม่ได้ — ตรวจสินค้าหรือหน่วยที่เปิดใช้ และตำแหน่งเก็บต้องอยู่ในคลังและสาขาที่เลือก',COUNT_TRACKING_REQUIRED:'บันทึกไม่ได้ — สินค้า Lot/Serial ต้องมีรายละเอียดการติดตาม ซึ่งหน้าจอนี้ยังไม่รองรับ',COUNT_QUANTITY_SCALE:'บันทึกไม่ได้ — จำนวนทศนิยมเกินที่สินค้ากำหนด'},
 en:{stockCounts:'Parts count observations',countHelp:'Record physical quantities in the base unit only. This does not adjust stock, establish available quantity, calculate variances or value inventory. Only untracked items are supported. Record recounts as new observations with a note; previous records remain.',countWarehouseId:'Warehouse',countBinId:'Bin in the selected warehouse',countItemId:'Item',countQuantity:'Counted quantity (base unit)',countTime:'Count time (Thailand)',countReference:'Count sheet / reference',countNote:'Note / recount reason',countSave:'Record count without adjusting stock',countRecorder:'Recorded by',COUNT_REFERENCE_INVALID:'Cannot record — Check active item/unit and a bin belonging to the selected warehouse and branch.',COUNT_TRACKING_REQUIRED:'Cannot record — Lot/Serial items need tracking details, which this screen does not support yet.',COUNT_QUANTITY_SCALE:'Cannot record — Quantity exceeds the item’s decimal precision.'}
};
