/** File role: Master-data workbook selection, validation preview and confirmation UI. */
import {importRequest} from './api';

type Template={key:string;owner:string;columns:string[];permission:string;scope:string;mode:string;maxRows:number};
type Row={excelRow:number;code:string;name:string;values:Record<string,string>;errors:string[]};
type Preview={key:string;hash:string;canConfirm:boolean;rows:Row[]};
let templates:Template[]=[];
let selected='brands.v1';
let file:File|null=null;
let preview:Preview|null=null;
let result:{created:number;status:string}|null=null;
const labels:Record<string,[string,string]>={
  REQUIRED_OR_INVALID:['รหัสหรือชื่อไม่ถูกต้อง','Invalid code or name'],DUPLICATE_IN_FILE:['รหัสซ้ำในไฟล์','Duplicate code in file'],
  CODE_EXISTS:['รหัสนี้มีอยู่แล้ว','Code already exists'],BRAND_NOT_FOUND:['ไม่พบยี่ห้อที่เปิดใช้งาน','Active brand not found'],
  BRAND_CODE_INVALID:['รหัสยี่ห้อไม่ถูกต้อง','Invalid brand code'],TEXT_ONLY_REQUIRED:['ต้องเป็นข้อความ ไม่ใช้สูตร/ลิงก์/ตัวเลข','Text only; no formula, link or numeric cell'],
  DEPARTMENT_NOT_FOUND:['ไม่พบแผนกที่เปิดใช้งาน','Active department not found'],UNIT_NOT_FOUND:['ไม่พบหน่วยนับที่เปิดใช้งาน','Active unit not found'],WAREHOUSE_NOT_FOUND:['ไม่พบคลังในสาขานี้','Warehouse not found in this branch'],FIELD_INVALID:['ข้อมูลเฉพาะรายการไม่ถูกต้อง','Invalid template-specific field'],
  CUSTOMER_NOT_FOUND:['ไม่พบลูกค้าที่เปิดใช้งาน','Active customer not found'],TERM_NOT_FOUND:['ไม่พบเงื่อนไขผู้ขาย','Supplier terms not found'],REFERENCE_NOT_FOUND:['ไม่พบข้อมูลอ้างอิงในบริษัท','Reference not found in company'],
  CALENDAR_NOT_FOUND:['ไม่พบปฏิทินที่เปิดใช้งาน','Active calendar not found'],CALENDAR_DAY_EXISTS:['วันที่ซ้ำในปฏิทิน','Duplicate calendar day']
};
export const importMessages={
  th:{IMPORT_FILE_REQUIRED:'เลือกไฟล์ .xlsx ก่อนตรวจตัวอย่าง',PREVIEW_REQUIRED:'ตรวจตัวอย่างที่ผ่านก่อนยืนยัน',IMPORT_FILE_INVALID:'ไฟล์หรือโครงสร้างแม่แบบไม่ถูกต้อง กรุณาดาวน์โหลดแม่แบบใหม่',PREVIEW_CHANGED:'ข้อมูลเปลี่ยนหลังดูตัวอย่าง กรุณาตรวจใหม่',TEMPLATE_NOT_FOUND:'ไม่พบแม่แบบที่เลือก'},
  en:{IMPORT_FILE_REQUIRED:'Select an .xlsx file before preview',PREVIEW_REQUIRED:'Preview a valid file before confirming',IMPORT_FILE_INVALID:'Invalid file or template. Download a fresh template',PREVIEW_CHANGED:'Data changed after preview. Preview again',TEMPLATE_NOT_FOUND:'Selected template was not found'}
};
/** Clear the selected upload and any preview/result tied to it. */
export function resetMasterImport(){file=null;preview=null;result=null;}
/** Load the server-owned list of import schemas available to this session. */
export async function loadMasterImport(){templates=await importRequest<Template[]>('/api/import/master/templates','GET');}
/** Switch to a known schema and invalidate the prior file and preview. */
export function chooseImportTemplate(key:string){if(templates.some(x=>x.key===key)){selected=key;resetMasterImport();}}
/** Store a new workbook and require another preview before confirmation. */
export function chooseImportFile(next:File|null){file=next;preview=null;result=null;}
/** Download a template, preview a workbook, or confirm the reviewed batch. */
export async function masterImportAction(action:string){
  if(action==='download'){
    const blob=await importRequest<Blob>(`/api/import/master/templates/${selected}/download`,'GET');
    const url=URL.createObjectURL(blob);const link=document.createElement('a');link.href=url;link.download=selected+'.xlsx';link.click();URL.revokeObjectURL(url);return;
  }
  if(!file)throw new Error('IMPORT_FILE_REQUIRED');
  const form=new FormData();form.set('templateKey',selected);form.set('file',file);
  if(action==='preview'){preview=await importRequest<Preview>('/api/import/master/preview','POST',form);result=null;}
  if(action==='confirm'){
    if(!preview?.canConfirm)throw new Error('PREVIEW_REQUIRED');
    form.set('previewHash',preview.hash);
    const saved=await importRequest<{created:number;status:string}>('/api/import/master/confirm','POST',form);
    result=saved;file=null;preview=null;
  }
}
/** Render the localized form and row-level validation report, including permission-gated confirmation. */
export function masterImportContent(language:'th'|'en',esc:(x:unknown)=>string,permissions:string[],loading:boolean){
  const th=language==='th';
  const template=templates.find(x=>x.key===selected);
  const options=templates.filter(x=>permissions.includes(x.permission.replace('.write','.read')))
    .map(x=>`<option value="${esc(x.key)}" ${x.key===selected?'selected':''}>${esc(x.key)} · ${esc(x.owner)}</option>`).join('');
  const controls=loading?'<p role="status">…</p>':`
    <div class="grid gap-4 md:grid-cols-2">
      <label class="field"><span>${th?'แม่แบบ':'Template'}</span><select id="import-template">${options}</select></label>
      <div class="field"><span>${th?'โครงสร้าง':'Schema'}</span><p>${esc(template?.columns.join(' · ')??'')}</p>
        <small>${esc(template?.owner??'')} · ${template?.scope==='Branch'?(th?'เฉพาะสาขา':'Branch scope'):(th?'ทั้งบริษัท':'Company scope')}</small></div>
    </div>
    <button class="secondary mt-4" type="button" data-import="download">${th?'ดาวน์โหลดแม่แบบ .xlsx':'Download .xlsx template'}</button>
    <label class="field mt-4"><span>${th?'เลือกไฟล์ .xlsx สูงสุด 60 KB และ 100 แถว':'Select .xlsx (60 KB, 100 rows max)'}</span>
      <input id="import-file" type="file" accept=".xlsx,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" /></label>
    <p class="text-sm text-muted">${file?esc(file.name):th?'ยังไม่ได้เลือกไฟล์':'No file selected'}</p>
    <button class="secondary mt-3" type="button" data-import="preview" ${!file?'disabled':''}>${th?'ตรวจตัวอย่าง':'Preview'}</button>
    ${result?`<p class="notice-box" role="status">${th?'สร้างรายการแล้ว':'Records created'}: ${result.created} · ${esc(th?({Draft:'แบบร่าง',Inactive:'ยังไม่เปิดใช้',Disabled:'ปิดใช้'} as Record<string,string>)[result.status]??result.status:result.status)}</p>`:''}`;
  const rows=preview?.rows.map(x=>`<tr><td>${x.excelRow}</td>${(template?.columns??[]).map(column=>`<td>${esc(x.values[column]??'')}</td>`).join('')}<td>${esc(x.errors.length?x.errors.map(code=>labels[code]?.[th?0:1]??code).join(' · '):th?'ผ่าน':'Valid')}</td></tr>`).join('')??'';
  const report=preview?`<section class="card"><h2>${th?'ผลตรวจตัวอย่าง':'Preview result'}</h2>
    <p>${th?'ตรวจแล้ว':'Checked'} ${preview.rows.length} ${th?'แถว':'rows'} · ${preview.canConfirm?th?'พร้อมบันทึก':'Ready to save':th?'ต้องแก้ไขไฟล์':'Fix the file first'}</p>
    <div class="table-scroll"><table><thead><tr><th>${th?'แถว':'Row'}</th>${(template?.columns??[]).map(column=>`<th>${esc(column)}</th>`).join('')}<th>${th?'ผลตรวจ':'Validation'}</th></tr></thead><tbody>${rows}</tbody></table></div>
    ${preview.canConfirm&&permissions.includes(template?.permission??'')?`<button class="primary mt-4" type="button" data-import="confirm">${th?'ยืนยันสร้างแบบร่างทั้งชุด':'Create all drafts'}</button>`:''}</section>`:'';
  return `<section class="card"><h2>${th?'นำเข้าข้อมูลหลัก':'Master data import'}</h2>
    <p class="notice-box">${th?'เลือกแม่แบบตามโมเดลเจ้าของ ข้อมูลอ้างอิงต้องมีอยู่แล้วในบริษัท/สาขา ตรวจไฟล์ก่อนบันทึกทั้งชุด ลูกค้าและบริการที่นำเข้ายังไม่เปิดใช้งาน':'Choose an owner template. Referenced records must already exist in the company/branch. Review before saving the batch. Imported customers and services remain unavailable for new use.'}</p>
    ${controls}</section>${report}`;
}
