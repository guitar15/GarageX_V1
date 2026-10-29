/** File role: User, role, branch and menu administration UI. */
import { request, branchId } from './api';
import { pickReference } from './reference-picker';

type Role = {id:string;code:string;name:string;active:boolean;version:number;permissions:string[]};
type Menu = {id:string;code:string;name:string;englishName:string;parentId:string|null;kind:string;routeKey:string;permissionCode:string;icon:string;sortOrder:number;enabled:boolean;version:number};
type Profile = {name:string;phone:string;email:string;address:string;openingHours:string;logoUrl:string;version:number};
type Branch = {id:string;code:string;name:string;active:boolean;version:number};
type AssignmentUser = {id:string;name:string;code:string;version?:string};
let roles:Role[]=[], menus:Menu[]=[], branches:Branch[]=[], permissions:string[]=[], routes:string[]=[], profile:Profile|null=null;
let editing:Role|Menu|Branch|null|undefined;
let assignedUser:AssignmentUser|undefined, assigned:string[]=[];
const esc=(v:unknown)=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]!));
export const managementPages=['roles','menus','company','branches'];
/** Clear the administration editor and assignment state. */
export function resetManagement(){editing=undefined;assignedUser=undefined;assigned=[];}
/** Load administration records for the selected page. */
export async function loadManagement(page:string,signal:AbortSignal){
  if(page==='roles'){const data=await request<{items:Role[];permissionCodes:string[]}>('/api/auth/roles','GET',undefined,signal);roles=data.items;permissions=data.permissionCodes;}
  if(page==='menus'){const data=await request<{items:Menu[];permissionCodes:string[];routes:string[]}>('/api/navigation/menus','GET',undefined,signal);menus=data.items;permissions=data.permissionCodes;routes=data.routes;}
  if(page==='company')profile=await request<Profile>('/api/company/profile','GET',undefined,signal);
  if(page==='branches')branches=await request<Branch[]>('/api/company/branches','GET',undefined,signal);
}
/** Render users, roles or menus according to grants. */
export function managementContent(page:string,t:(key:string)=>string,grants:string[]){
  const input=(key:string,value:unknown='',type='text',extra='')=>`<label class="field"><span>${esc(t(key))}</span><input name="${key}" value="${esc(value)}" type="${type}" ${extra} /></label>`;
  const check=(key:string,checked:boolean,label=key)=>`<label class="check-label"><input type="checkbox" name="${esc(key)}" ${checked?'checked':''} />${esc(t(label))}</label>`;
  const select=(key:string,values:{id:string;name:string}[],value:unknown='',required=true)=>`<label class="field"><span>${esc(t(key))}</span><select name="${key}" ${required?'required':''}><option value="">${esc(t('choose'))}</option>${values.map(v=>`<option value="${esc(v.id)}" ${v.id===value?'selected':''}>${esc(v.name)}</option>`).join('')}</select></label>`;
  const options=(keys:string[])=>keys.map(id=>({id,name:t(id)}));
  const btn=(action:string,label:string,id='')=>`<button type="button" class="secondary" data-management="${action}" data-id="${id}">${esc(t(label))}</button>`;
  const save=`<button type="submit" class="primary">${esc(t('saveChanges'))}</button>`;
  const form=(id:string,body:string,popup=true)=>`${popup?`<dialog class="crud-dialog" aria-label="${esc(t(page))}"><div data-crud-error role="alert" class="error-box" hidden></div>`:''}<section class="card"><form id="${id}" class="grid gap-4 md:grid-cols-2">${body}<div class="flex gap-2">${save}${popup?btn('cancel','cancel'):''}</div></form></section>${popup?'</dialog>':''}`;
  const identity=(value:Role|Menu|null)=>input('code',value?.code,'text',`required maxlength="32" ${value?'readonly':''}`)+input('name',value?.name,'text','required maxlength="160"');
  if(page==='company')return profile?form('company-profile',input('name',profile.name,'text','required maxlength="160"')+input('phone',profile.phone,'tel','maxlength="32"')+input('email',profile.email,'email','maxlength="254"')+input('address',profile.address,'text','maxlength="500"')+input('openingHours',profile.openingHours,'text','maxlength="500"')+input('logoUrl',profile.logoUrl,'url','maxlength="500"')+`<p class="notice-box">${esc(t('httpsHelp'))}</p>`,false):'';
  if(page==='branches'){
    const b=editing as Branch|null|undefined;
    return `<p class="notice-box">${esc(t('branchCloseHelp'))}</p>${b===undefined?btn('create-branch','create'):b?form('branch-update',input('name',b.name,'text','required maxlength="160"')+check('active',b.active)):form('branch-form',input('branchCode','','text','required maxlength="32"')+input('branchName','','text','required maxlength="160"'))}<section class="card">${branches.map(x=>`<div class="management-row"><span>${esc(x.code)} · ${esc(x.name)} · ${esc(t(x.active?'active':'disabled'))}</span>${btn('edit-branch','edit',x.id)}</div>`).join('')}</section>`;
  }
  if(page==='roles'){
    const r=editing as Role|null|undefined;
    const matrix=Array.from(new Set(permissions.map(p=>p.split('.')[0]))).map(resource=>`<fieldset class="permission-row"><legend>${esc(t(resource))}</legend>${['read','write','archive','receive','recordCustomerEvidence'].filter(action=>permissions.includes(resource+'.'+action)).map(action=>check('perm:'+resource+'.'+action,r?.permissions.includes(resource+'.'+action)??false,action==='read'?'view':action==='write'?'edit':action==='receive'?'receiveVehicle':action==='recordCustomerEvidence'?'recordCustomerEvidence':'archive')).join('')}</fieldset>`).join('');
    return `<p class="notice-box">${esc(t('roleHelp'))}</p>${r!==undefined?form('role-form',identity(r)+check('active',r?.active??true)+`<div class="md:col-span-2 permission-grid">${matrix}</div>`):btn('create-role','create')}<section class="card">${roles.map(x=>`<div class="management-row"><span>${esc(x.code)} · ${esc(x.name)} · ${esc(t(x.active?'active':'disabled'))}</span>${btn('edit-role','edit',x.id)}</div>`).join('')||esc(t('empty'))}</section><section class="card"><h2>${esc(t('assignRoles'))}</h2><p>${esc(t('assignmentHelp'))}</p>${btn('choose-user','findUser')}${assignedUser?`<form id="role-assignment" class="grid gap-4 mt-4"><strong>${esc(assignedUser.name)} (${esc(assignedUser.code)})</strong>${roles.filter(r=>r.active).map(r=>check('role:'+r.id,assigned.includes(r.id),r.name)).join('')}${save}</form>`:''}</section>`;
  }
  if(page==='menus'){
    const m=editing as Menu|null|undefined;
    return `<p class="notice-box">${esc(t('menuHelp'))}</p>${grants.includes('menus.write')?`${btn('create-menu','create')}${!menus.length?btn('initialize-menu','initializeMenu'):''}`:''}${m!==undefined?form('menu-form',identity(m)+input('englishName',m?.englishName,'text','required maxlength="160"')+select('kind',options(['Link','Group']),m?.kind??'Link')+select('parentId',menus.filter(x=>x.kind==='Group'&&x.id!==m?.id).map(x=>({id:x.id,name:x.name})),m?.parentId,false)+select('routeKey',options(routes),m?.routeKey,false)+select('permissionCode',permissions.map(id=>({id,name:t(id.split('.')[0])+' · '+t(id.split('.')[1])})),m?.permissionCode,false)+select('icon',options(['settings','car','users','chart','clipboard']),m?.icon??'settings')+input('sortOrder',m?.sortOrder??0,'number','required min="0" max="10000" step="1"')+check('enabled',m?.enabled??true)):''}<section class="card">${menus.map(x=>`<div class="management-row"><span>${x.sortOrder} · ${esc(t(x.name))} / ${esc(t(x.englishName))}<small>${esc(t(x.kind))} · ${esc(t(x.routeKey))} · ${esc(t(x.enabled?'active':'disabled'))}</small></span><div>${grants.includes('menus.write')?btn('edit-menu','edit',x.id):''}${grants.includes('menus.archive')?btn('delete-menu','archive',x.id):''}</div></div>`).join('')||esc(t('empty'))}</section>`;
  }
  return '';
}
/** Handle administration selection and assignment actions. */
export async function managementClick(action:string,id:string,t:(key:string)=>string):Promise<'render'|'reload'> {
  if(action==='cancel')editing=undefined;
  if(action==='create-role'||action==='create-menu'||action==='create-branch')editing=null;
  if(action==='edit-role')editing=roles.find(x=>x.id===id);
  if(action==='edit-menu')editing=menus.find(x=>x.id===id);
  if(action==='edit-branch')editing=branches.find(x=>x.id===id);
  if(action==='choose-user'){
    const user=await pickReference('/api/company/users',t,esc);if(user){assignedUser=user;const rows=await request<{branchId:string;roleId:string}[]>('/api/auth/roles/assignments/'+user.id);assigned=rows.filter(x=>x.branchId===branchId).map(x=>x.roleId);}
  }
  if(action==='initialize-menu'){await request('/api/navigation/menus/initialize','POST');return 'reload';}
  if(action==='delete-menu'&&confirm(t('archiveConfirm'))){const item=menus.find(x=>x.id===id)!;await request(`/api/navigation/menus/${id}?version=${item.version}`,'DELETE');editing=undefined;return 'reload';}
  return 'render';
}
/** Validate and send the active administration form. */
export async function managementSubmit(form:HTMLFormElement,data:FormData):Promise<boolean>{
  const v=Object.fromEntries(data) as Record<string,string>;
  if(form.id==='role-form'){
    const r=editing as Role|null;await request('/api/auth/roles'+(r?'/'+r.id:''),r?'PUT':'POST',{code:v.code,name:v.name,active:data.has('active'),version:r?.version??0,permissions:Array.from(data.keys()).filter(k=>k.startsWith('perm:')).map(k=>k.slice(5))});
  }else if(form.id==='role-assignment'&&assignedUser){
    await request('/api/auth/roles/assignments','POST',{userId:assignedUser.id,userVersion:assignedUser.version,branchId,roleIds:Array.from(data.keys()).filter(k=>k.startsWith('role:')).map(k=>k.slice(5))});assignedUser=undefined;assigned=[];
  }else if(form.id==='menu-form'){
    const m=editing as Menu|null;await request('/api/navigation/menus'+(m?'/'+m.id:''),m?'PUT':'POST',{code:v.code,name:v.name,englishName:v.englishName,parentId:v.parentId||null,kind:v.kind,routeKey:v.kind==='Group'?'':v.routeKey,permissionCode:v.kind==='Group'?'':v.permissionCode,icon:v.icon,sortOrder:Number(v.sortOrder),enabled:data.has('enabled'),version:m?.version??0});
  }else if(form.id==='company-profile')await request('/api/company/profile','PUT',{...v,version:profile!.version});
  else if(form.id==='branch-update'){const b=editing as Branch;await request('/api/company/branches/'+b.id,'PUT',{name:v.name,active:data.has('active'),version:b.version});}
  else if(form.id==='branch-form')await request('/api/company/branches','POST',{code:v.branchCode,name:v.branchName});
  else return false;
  editing=undefined;return true;
}
