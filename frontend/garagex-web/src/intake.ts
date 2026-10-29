/** File role: Vehicle and repair-order intake list, editor and request handling. */
import {resetExecution,loadExecution,executionContent,executionClick,submitExecution} from './work-execution';
import {readinessContent, type WorkReadiness} from './work-readiness';
import {resetEstimates,loadEstimates,estimateContent,saveEstimate,saveAcceptance} from './estimates';
import {resetPartsRequests,loadPartsRequests,partsRequestsContent,pickPart,savePartsRequest} from './parts-requests';
import { request } from './api';
import { pickReference } from './reference-picker';
type Row = {id:string;code:string;name?:string;customerName?:string;vehicleIdentifier?:string;status?:string;vin?:string;plate?:string;province?:string};
type Order = Row & {vehicleId:string;customerId:string;vehicleDescription:string;complaint:string;condition:string;odometer:number|null;odometerUnit:string;mileageReason:string;version:number;receivedBy:string|null;receiverName:string;receivedUtc:string|null};
type Line = {serviceId:string;code:string;name:string;unit:string;standardHours:number|null};
type Detail = {readiness:WorkReadiness;order:Order;lines:Line[];history:{action:string;actorName:string;occurredUtc:string;version:number}[]};
const esc=(v:unknown)=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]!));
let rows:Row[]=[],total=0,number=1,search='',creating=false,detail:Detail|undefined,services:{id:string;code:string;name:string}[]=[],requestKey=crypto.randomUUID();
let labels:Record<string,string>={};
/** Clear intake list, editor, references and idempotency key. */
export function resetIntake(){resetExecution();resetEstimates();resetPartsRequests();rows=[];total=0;number=1;search='';creating=false;detail=undefined;services=[];labels={};requestKey=crypto.randomUUID();}
/** Load scoped vehicle or repair-order records for the active page. */
export async function loadIntake(page:string,signal?:AbortSignal){
  const data=await request<{items:Row[];total:number}>(`${page==='vehicles'?'/api/crm/vehicles':'/api/workorders'}?page=${number}&pageSize=20&search=${encodeURIComponent(search)}`,'GET',undefined,signal);
  if(signal?.aborted)return;rows=data.items;total=data.total;
}
const paths:Record<string,string>={customerId:'/api/crm/customers',modelId:'/api/crm/masters/vehicleModels',typeId:'/api/crm/masters/vehicleTypes',energyId:'/api/crm/masters/energyTypes',vehicleId:'/api/crm/vehicles'};
/** Render intake list and editor according to the caller's permissions. */
export function intakeContent(page:string,t:(s:string)=>string,permissions:string[]){
  const b=(label:string,action:string,id='',disabled=false)=>`<button type="button" class="secondary" data-intake="${action}" data-id="${esc(id)}" ${disabled?'disabled':''}>${esc(t(label))}</button>`;
  const field=(key:string,value:unknown='',type='text',max=2000)=>`<label class="field"><span>${esc(t(key))}</span><input name="${key}" type="${type}" value="${esc(value)}" maxlength="${max}" ${type==='number'?'min="0" max="999999999" step="0.1"':''}/></label>`;
  const ref=(key:string,value='')=>`<div class="field"><span>${esc(t(key))} *</span><input type="hidden" name="${key}" value="${esc(value)}"/>${b(labels[key]??t('chooseReference'),'pick',key)}</div>`;
  const write=permissions.includes(page+'.write');let form='';
  if(creating&&page==='vehicles')form=`<dialog class="crud-dialog" aria-label="${esc(t('registerVehicle'))}"><div data-crud-error role="alert" class="error-box" hidden></div><section class="card"><form id="vehicle-form" class="grid gap-4 md:grid-cols-2">${ref('customerId')}${ref('modelId')}${ref('typeId')}${ref('energyId')}${field('vin','','text',17)}${field('plate','','text',20)}${field('province','','text',80)}<div class="flex gap-2"><button class="primary" type="submit">${esc(t('registerVehicle'))}</button>${b('cancel','cancel')}</div></form></section></dialog>`;
  const j=detail?.order;
  if(page==='workorders'&&(creating||j)){
    const editable=write&&(creating||j?.status==='Draft');
    form=`<section class="card"><h2 class="font-bold">${esc(j?.code??t('newOrder'))} ${j?`· ${esc(t(j.status!))}`:''}</h2><p class="my-3 text-sm">${esc(t('createKeyHint'))}</p>`;
    if(editable)form+=`<form id="intake-form" class="grid gap-4 md:grid-cols-2">${creating?ref('vehicleId')+ref('customerId'):`<p>${esc(j!.vehicleIdentifier)} · ${esc(j!.vehicleDescription)}</p><p>${esc(j!.customerName)}</p>`}${field('complaint',j?.complaint)}${field('condition',j?.condition)}${field('odometer',j?.odometer,'number')}<label class="field"><span>${esc(t('odometerUnit'))}</span><select name="odometerUnit"><option value="km">${esc(t('km'))}</option><option value="mile" ${j?.odometerUnit==='mile'?'selected':''}>${esc(t('mile'))}</option></select></label>${field('mileageReason',j?.mileageReason,'text',500)}<div class="md:col-span-2"><strong>${esc(t('requestedServices'))}</strong><div id="intake-services">${serviceHtml(t)}</div>${b('addService','service')}</div><button class="primary" type="submit">${esc(t('saveDraft'))}</button>${b('cancel','cancel')}</form>`;
    else if(j)form+=`<dl class="grid gap-3 md:grid-cols-2">${[['vehicleId',j.vehicleIdentifier+' · '+j.vehicleDescription],['customerId',j.customerName],['complaint',j.complaint],['condition',j.condition],['odometer',`${j.odometer??'—'} ${t(j.odometerUnit)}`],['mileageReason',j.mileageReason],['receivedBy',j.receiverName],['receivedAt',j.receivedUtc?date(j.receivedUtc):'—']].map(([k,v])=>`<div><dt class="text-sm text-muted">${esc(t(k??''))}</dt><dd class="whitespace-pre-wrap break-words">${esc(v)}</dd></div>`).join('')}</dl><h3 class="font-bold mt-4">${esc(t('requestedServices'))}</h3>${detail!.lines.map(l=>`<p>${esc(l.code)} · ${esc(l.name)} (${esc(t(l.unit))})</p>`).join('')}`;
    if(j?.status==='Draft'&&permissions.includes('workorders.receive'))form+=`<div class="mt-4">${b('receiveVehicle','receive',j.id)}</div>`;
    if(detail)form+=`<h3 class="font-bold mt-5">${esc(t('intakeHistory'))}</h3><ol>${detail.history.map(h=>`<li class="my-2">${h.version} · ${esc(t(h.action))} · ${esc(h.actorName)} · ${esc(date(h.occurredUtc))}</li>`).join('')}</ol>`;
    if(detail)form+=readinessContent(detail.readiness,t,esc);
    if(detail)form+=estimateContent(detail.lines,write&&j?.status==='Received',t,esc,permissions.includes('workorders.recordCustomerEvidence')&&j?.status==='Received');
    if(detail)form+=partsRequestsContent(write,j?.status==='Received',t,esc);
    if(detail)form+=executionContent(t,permissions);
    form+='</section>';
  }
  if(creating&&page==='workorders')form=`<dialog class="crud-dialog" aria-label="${esc(t('newOrder'))}"><div data-crud-error role="alert" class="error-box" hidden></div>${form}</dialog>`;
  return `<p class="notice-box">${esc(t(page==='vehicles'?'vehicleHelp':'intakeHelp'))}</p>${form}<section class="card"><div class="flex flex-wrap items-end justify-between gap-3"><form id="intake-search" class="flex gap-2"><label class="field"><span>${esc(t('search'))}</span><input name="search" maxlength="80" value="${esc(search)}"/></label><button class="secondary" type="submit">${esc(t('search'))}</button></form>${write?b(page==='vehicles'?'registerVehicle':'newOrder','new'):''}</div><div class="grid gap-3 mt-5">${rows.map(r=>`<article class="border rounded-xl p-4"><strong>${esc(r.code)}</strong><p class="break-words">${esc(r.name??r.vehicleIdentifier)} ${esc(r.customerName??'')}</p>${page==='vehicles'?`<p class="text-sm">VIN: ${esc(r.vin??'—')}</p>`:`<span class="badge">${esc(t(r.status!))}</span> ${b('viewOrder','view',r.id)}`}</article>`).join('')||`<p>${esc(t('empty'))}</p>`}</div><div class="flex flex-wrap gap-3 mt-5"><span>${esc(t('total'))} ${total} · ${esc(t('page'))} ${number}</span>${b('previous','previous','',number<=1)}${b('next','next','',number*20>=total)}</div></section>`;
}
/** Format a stored timestamp for display in the Bangkok time zone. */
function date(value:string){return new Date(value.endsWith('Z')?value:value+'Z').toLocaleString('en-GB',{timeZone:'Asia/Bangkok'});}
/** Render selected service snapshots in the intake form. */
function serviceHtml(t:(s:string)=>string){return services.map(s=>`<div class="flex gap-2 my-2"><span>${esc(s.code)} · ${esc(s.name)}</span><button type="button" class="secondary" data-intake="remove" data-id="${esc(s.id)}">${esc(t('removeService'))}</button></div>`).join('');}
/** Handle intake selection, reference picking and edit actions. */
export async function intakeClick(action:string,id:string,page:string,t:(s:string)=>string,savedData?:FormData):Promise<boolean>{
  if(action.startsWith('execution:')&&detail){await executionClick(action.slice(10),id,detail.order.id,t);return !action.startsWith('execution:pick');}
  if(action==='pick'){
    const selected=await pickReference(paths[id],t,esc);if(selected){labels[id]=`${selected.code} · ${selected.name}`;const input=document.querySelector<HTMLInputElement>(`[name="${id}"]`)!;input.value=selected.id;input.parentElement!.querySelector('button')!.textContent=labels[id];}return false;
  }
  if(action==='service'||action==='remove'){
    if(action==='remove')services=services.filter(s=>s.id!==id);
    else{const selected=await pickReference('/api/service/catalog',t,esc);if(selected&&!services.some(s=>s.id===selected.id))services.push(selected);}
    document.querySelector('#intake-services')!.innerHTML=serviceHtml(t);return false;
  }
  if(action==='pickPart'){await pickPart(t);return true;}
  if(action==='new'){resetExecution();resetEstimates();resetPartsRequests();creating=true;detail=undefined;services=[];labels={};requestKey=crypto.randomUUID();}
  if(action==='cancel'){resetExecution();resetEstimates();resetPartsRequests();creating=false;detail=undefined;services=[];}
  if(action==='view'){await Promise.all([loadEstimates(id),loadPartsRequests(id),loadExecution(id)]);detail=await request<Detail>('/api/workorders/'+id);creating=false;services=detail.lines.map(l=>({id:l.serviceId,code:l.code,name:l.name}));requestKey=crypto.randomUUID();}
  if(action==='receive'){
    // Persist visible draft edits before confirming; validation errors leave the form intact.
    const form=document.querySelector<HTMLFormElement>('#intake-form');if(form&&savedData)await intakeSubmit(form,savedData,page);
    detail=await request<Detail>(`/api/workorders/${id}/receive`,'POST',{requestId:requestKey,version:detail!.order.version});await loadExecution(id);await loadIntake(page);
  }
  if(action==='next'||action==='previous'){number+=action==='next'?1:-1;await loadIntake(page);}
  return true;
}
/** Validate and send the vehicle or repair-order form. */
export async function intakeSubmit(form:HTMLFormElement,data:FormData,page:string):Promise<boolean>{
  if(form.id==='execution-command'&&detail){await submitExecution(data,detail.order.id);detail=await request<Detail>('/api/workorders/'+detail.order.id);await loadIntake(page);return true;}
  if(form.id==='parts-request-form'&&detail){await savePartsRequest(detail.order.id,detail.order.version,data);await loadExecution(detail.order.id);detail=await request<Detail>('/api/workorders/'+detail.order.id);return true;}
  if(form.dataset.acceptance&&detail){await saveAcceptance(detail.order.id,detail.order.version,form,data);await loadExecution(detail.order.id);detail=await request<Detail>('/api/workorders/'+detail.order.id);await loadIntake(page);return true;}
  if(form.id==='estimate-form'&&detail){await saveEstimate(detail.order.id,detail.order.version,detail.lines,data);await loadExecution(detail.order.id);detail=await request<Detail>('/api/workorders/'+detail.order.id);await loadIntake(page);return true;}
  if(!['vehicle-form','intake-form','intake-search'].includes(form.id))return false;
  const v=Object.fromEntries(data) as Record<string,string>;
  if(form.id==='intake-search'){search=v.search;number=1;await loadIntake(page);return true;}
  if(form.id==='vehicle-form'){await request('/api/crm/vehicles','POST',v);creating=false;labels={};}
  if(form.id==='intake-form'){
    const j=detail?.order;detail=await request<Detail>('/api/workorders'+(j?'/'+j.id:''),j?'PUT':'POST',{requestId:requestKey,vehicleId:j?.vehicleId??v.vehicleId,customerId:j?.customerId??v.customerId,complaint:v.complaint,condition:v.condition,odometer:v.odometer===''?null:Number(v.odometer),odometerUnit:v.odometerUnit,mileageReason:v.mileageReason,serviceIds:services.map(s=>s.id),version:j?.version??0});creating=false;
  }
  await loadIntake(page);return true;
}




