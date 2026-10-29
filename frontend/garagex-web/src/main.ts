import {executionMessages} from './work-execution-i18n';
/** File role: Browser application shell: authentication, navigation, rendering and event dispatch. */
import {demoContent,demoAction,resetDemo} from './demo-workspace';
import {resetCounts,loadCounts,countContent,countClick,submitCount,countMessages} from './stock-counts';
import {readinessMessages} from './work-readiness';
import {estimateMessages} from './estimates';
import {partsRequestMessages} from './parts-requests';
import { dashboard } from './dashboard';
import './style.css';
import { simulationMessages, simulationContent, resetSimulation, simulatePrice, invalidateSimulation } from './service-price-simulation';
import { intakeMessages } from './intake-i18n';
import { resetIntake,loadIntake,intakeContent,intakeClick,intakeSubmit } from './intake';
import { masterMessages } from './master-i18n';
import { icon, wordmark } from './design';
import { ApiError, request, setBranch, branchId } from './api';
import { messages, type Language } from './i18n';
import { ownerMasters } from './owner-masters';
import { pickReference } from './reference-picker';
import { managementPages, resetManagement, loadManagement, managementContent, managementClick, managementSubmit } from './management';
import { posContent, posAction, resetPos, posPrintControls, posPrintPreview } from './pos-keypad';
import { cmsWorkspace, type CmsReadiness, type CmsTrial } from './cms-workspace';
import { billingFlowContent, billingPrintPreview, type BillingReadinessResponse } from './billing-flow';
import { approvalReadinessContent, type ApprovalReadiness } from './approval-readiness';
import {resetDiscountSandbox,loadDiscountSandbox,discountSandboxContent,discountSandboxAction,discountSandboxSubmit,discountSandboxMessages} from './discount-policy-sandbox';
import { resetMasterImport, loadMasterImport, chooseImportTemplate, chooseImportFile, masterImportAction, masterImportContent, importMessages } from './master-import';
import { groupedNavigation, menuIcon } from './navigation-groups';

type Branch = { id: string; code: string; name: string; role: 'Admin' | 'Editor' | 'Viewer' };
type Me = { id: string; userName: string; displayName: string; isCompanyAdmin: boolean; mustChangePassword: boolean; company: { id: string; code: string; name: string }; branches: Branch[] };
type MasterRecord = { id: string; code: string; name: string; version: number; archived: boolean; [key: string]: unknown };
type UserRecord = { id: string; userName: string; displayName: string; isCompanyAdmin: boolean; disabled: boolean; mustChangePassword: boolean; version: string; memberships: { branchId: string; role: string }[] };
type Customer = { id: string; code: string; customerType: string; name: string; legalName: string; phone: string; email: string; active: boolean; version: number };
type Service = { id:string; code:string; name:string; description:string; unitCode:string; standardHours:string|null; enabled:boolean; version:number };
type ServicePrice = { id:string; revision:number; amount:string; currency:string; unitCode:string; effectiveFromUtc:string; effectiveToUtc:string|null; reason:string };
type Field = { key: string; type?: string; options?: string[]; max?: string; step?: string; integer?: boolean; optional?:boolean; reference?:string; maxLength?:number };
const modules: Record<string, { path: string; fields: Field[]; companyWide?:boolean;immutableCode?:boolean;owner?:string }> = {
  ...ownerMasters,
  employees: { path:"/api/hr/masters/employees",fields:[
    {key:"userId",reference:"/api/company/users",optional:true},
    {key:"departmentId",reference:"/api/hr/masters/departments",optional:true},
    {key:"positionId",reference:"/api/hr/masters/positions",optional:true},
    {key:"primaryBranchId",reference:"/api/company/branches",optional:true},
    {key:"supervisorId",reference:"/api/hr/masters/employees",optional:true},
    {key:"employeeStartDate",type:"date",optional:true},
    {key:"employmentType",options:["Monthly","Daily","Hourly"]},
    {key:"phone",optional:true,maxLength:32},{key:"email",optional:true,maxLength:254}
  ],companyWide:true,immutableCode:true },
  vehicleTypes: { path:'/api/crm/masters/vehicleTypes',fields:[],companyWide:true,immutableCode:true },
  energyTypes: { path:'/api/crm/masters/energyTypes',fields:[],companyWide:true,immutableCode:true },
  accounts: { immutableCode:true, path: '/api/accounting/accounts', fields: [{ key: 'accountType', options: ['Asset','Liability','Equity','Revenue','Expense'] }] },
  taxes: { immutableCode:true, path: '/api/tax/policies', fields: [{ key: 'rate', type: 'number', max: '100', step: '0.0001' }, { key: 'reference' }] },
  discounts: { immutableCode:true, path: '/api/pricing/discount-policies', fields: [{ key: 'discountType', options: ['Amount','Percent','SpecialPrice'] }, { key: 'value', type: 'number', step: '0.0001' }, { key: 'currency', options: ['THB','USD','EUR'] }] },
  credits: { immutableCode:true, path: '/api/billing/credit-policies', fields: [{ key: 'limitAmount', type: 'number', step: '0.0001' }, { key: 'termDays', type: 'number', max: '3650', step: '1', integer: true }, { key: 'currency', options: ['THB','USD','EUR'] }] },
  approvals: { immutableCode:true, path: '/api/approvals/routes', fields: [{ key: 'operation', options: ['Accounting','Tax','Discount','Credit'] }, { key: 'approverId', options: [] }] },
};
const root = document.querySelector<HTMLDivElement>('#app')!;
type Preferences = { language: Language; remember: boolean; userName: string; companyCode: string };
/** Read saved interface preferences with safe defaults. */
function readPreferences(): Preferences {
  try {
    const value = JSON.parse(localStorage.getItem('garagex.preferences') ?? '{}');
    return { language: value?.language === 'en' ? 'en' : 'th', remember: value?.remember === true,
      userName: value?.remember === true && typeof value.userName === 'string' ? value.userName.slice(0,80) : '',
      companyCode: value?.remember === true && typeof value.companyCode === 'string' ? value.companyCode.slice(0,32) : '' };
  } catch { return { language: 'th', remember: false, userName: '', companyCode: '' }; }
}
/** Persist an interface preference change. */
function savePreferences(update: Partial<Preferences>) {
  try { localStorage.setItem('garagex.preferences', JSON.stringify({ ...readPreferences(), ...update })); } catch { /* Browser storage may be disabled; authentication still works. */ }
}
let language: Language = readPreferences().language;
let setupAvailable = false;
let choosingBranch = false;
let me: Me | null = null;
let setup = false;
let page = 'overview';
let pageNumber = 1;
let search = '';
let archived = false;
let records: MasterRecord[] = [];
let users: UserRecord[] = [];
let customers: Customer[] = [];
let services: Service[] = [];
let priceService: Service | undefined;
let servicePrices: ServicePrice[] = [];
type Approver = { id: string; userName: string; displayName: string };
let approvers: Approver[] = [];
let selectedApprover: Approver | null = null;
let approverPage = 1;
let approverTotal = 0;
let approverSearch = '';
let audit: { id: string; action: string; entityId: string; actorId: string; occurredUtc: string }[] = [];
let billingReady: BillingReadinessResponse | null = null;
let approvalReady: ApprovalReadiness | null = null;
let cmsReady: CmsReadiness | null = null;
let cmsTrial: CmsTrial | null = null;
let total = 0;
let busy = false;
let loading = true;
let statusReady = false;
let error = '';
let notice = '';
let effectivePermissions:string[]=[];
let effectiveMenus:{id:string;parentId:string|null;name:string;englishName:string;kind:string;routeKey:string;sortOrder:number;icon?:string}[]=[];
let menusConfigured=false;
const referenceLabels:Record<string,string>={};
let edit: MasterRecord | UserRecord | Customer | Service | null | undefined;
let crudReturnFocus = '';
let requestGeneration = 0;
let loadController: AbortController | undefined;
/** Resolve one UI key through feature-specific and shared Thai/English dictionaries. */
const t = (key: string): string => key === 'importMaster' ? (language === 'th' ? 'นำเข้าข้อมูลหลัก' : 'Master data import') : key === 'demo' ? (language === 'th' ? 'ระบบทดสอบครบวงจร' : 'Demo workspace') : key==='posDesk' ? (language==='th'?'หน้าคีย์ POS (ตัวอย่าง)':'POS keyboard (sample)') : executionMessages[language][key] ?? (importMessages[language] as Record<string,string>)[key] ?? countMessages[language][key] ?? readinessMessages[language][key] ?? estimateMessages[language][key] ?? partsRequestMessages[language][key] ?? discountSandboxMessages[language][key] ?? simulationMessages[language][key] ?? intakeMessages[language][key] ?? (masterMessages[language] as Record<string,string>)[key] ?? (messages[language] as Record<string, string>)[key] ?? key;
/** Escape untrusted text before interpolating it into HTML strings. */
const esc = (value: unknown) => String(value ?? '').replace(/[&<>"']/g, char => ({ '&':'&amp;', '<':'&lt;', '>':'&gt;', '"':'&quot;', "'":'&#39;' }[char]!));
/** Render a consistently styled action button. */
const button = (key: string, action: string, primary = false, extra = '') => `<button type="button" data-action="${action}" class="${primary ? 'primary' : 'secondary'}" ${extra}>${esc(t(key))}</button>`;
/** Render a select option while escaping both value and label. */
const option = (value: string, label: string, selected: unknown) => `<option value="${esc(value)}" ${value === String(selected) ? 'selected' : ''}>${esc(label)}</option>`;
/** Render a localized text input with its current value and help. */
function field(key: string, value: unknown = '', type = 'text', extra = '', help = '') {
  if (key === 'code') return `<div class="field"><span>${esc(t(key))}</span><input type="hidden" name="code" value="${esc(edit ? value : '')}" />${edit ? `<output>${esc(value)}</output>` : `<small>${esc(t('automaticCodeHelp'))}</small>`}</div>`;
  return `<label class="field"><span>${esc(t(key))} <span aria-hidden="true">*</span></span><input name="${key}" type="${type}" value="${esc(value)}" required ${extra} />${help ? `<small>${esc(t(help))}</small>` : ''}</label>`;
}
/** Render a localized select control for an allowed choice list. */
function selectField(key: string, choices: string[], value: unknown = '') {
  if (key === 'approverId') return `<div id="approver-picker" class="space-y-3">${approverPicker(String(value ?? ''))}</div>`;
  const entries = choices.map(x => option(x, t(x), value)).join('');
  return `<label class="field"><span>${esc(t(key))} *</span><select name="${key}" required>${option('', t('choose'), value)}${entries}</select></label>`;
}
/** Render page controls for the current list. */
function pagination() {
  return `<div class="mt-5 flex flex-wrap items-center justify-between gap-3 text-sm"><span>${esc(t('total'))} ${total} · ${esc(t('page'))} ${pageNumber}</span><div class="flex gap-2">${button('previous','previous',false,pageNumber <= 1 ? 'disabled' : '')}${button('next','next',false,pageNumber * 20 >= total ? 'disabled' : '')}</div></div>`;
}
/** Render a selector for available approvers. */
function approverPicker(value: string) {
  const choices = selectedApprover && !approvers.some(x => x.id === selectedApprover!.id) ? [selectedApprover, ...approvers] : approvers;
  const missing = value && !choices.some(x => x.id === value);
  return `<label class="field"><span>${esc(t('findUser'))}</span><input id="approver-search" value="${esc(approverSearch)}" maxlength="80" /></label>${button('findUser','approver-search')}<label class="field"><span>${esc(t('approverId'))} *</span><select name="approverId" required>${option('',t('choose'),value)}${missing ? `<option value="${esc(value)}" selected disabled>${esc(t('approverUnavailable'))}</option>` : ''}${choices.map(x => option(x.id,`${x.displayName} (${x.userName})`,value)).join('')}</select></label><div class="flex flex-wrap items-center gap-2 text-sm"><span>${esc(t('total'))} ${approverTotal} · ${esc(t('page'))} ${approverPage}</span>${button('previous','approver-previous',false,approverPage <= 1 ? 'disabled' : '')}${button('next','approver-next',false,approverPage * 20 >= approverTotal ? 'disabled' : '')}</div>`;
}
/** Load scoped approver candidates from the API. */
async function loadApprovers() {
  const picker = document.querySelector<HTMLElement>('#approver-picker'); if (!picker) return;
  const value = picker.querySelector<HTMLSelectElement>('[name=approverId]')?.value ?? '';
  error = ''; document.querySelector<HTMLElement>('#error')!.hidden = true;
  setBusy(true);
  try {
    const result = await request<{items: Approver[]; total: number; selected: Approver | null}>(`/api/company/approvers?page=${approverPage}&pageSize=20&search=${encodeURIComponent(approverSearch)}${value ? `&selectedId=${encodeURIComponent(value)}` : ''}`);
    approvers = result.items; approverTotal = result.total; selectedApprover = result.selected;
    picker.innerHTML = approverPicker(value);
  } catch (value) { showError(value); } finally { setBusy(false); }
}
/** Render the Thai/English language selector. */
function languageSelect() { return `<label class="flex items-center gap-2 text-sm"><span>${esc(t('language'))}</span><select id="language" class="control">${option('th','ไทย',language)}${option('en','English',language)}</select></label>`; }
/** Render the current error and success messages for screen readers and sighted users. */
function alerts() { return `<div id="error" role="alert" class="error-box" ${error ? '' : 'hidden'}>${esc(error)}</div><div id="notice" role="status" class="notice-box" ${notice ? '' : 'hidden'}>${esc(t(notice))}</div>`; }
/** Translate an API or validation error into a visible message. */
function showError(value: unknown) {
  notice = ''; const success = document.querySelector<HTMLElement>('#notice'); if (success) success.hidden = true;
  error = value instanceof ApiError ? t(value.code) : t('NETWORK_ERROR');
  if (value instanceof ApiError && value.status === 401 && me) { resetDemo(); me = null; choosingBranch = false; setBranch(''); edit = undefined; render(); return; }
  const box = document.querySelector<HTMLElement>('#error'); if (box) { box.hidden = false; box.textContent = error; box.scrollIntoView({ block: 'nearest' }); }
  const popupError = root.querySelector<HTMLElement>('[data-crud-error]'); if (popupError) { popupError.hidden = false; popupError.textContent = error; popupError.scrollIntoView({ block: 'nearest' }); }
}
/** Wrap an existing editor in an accessible modal while preserving its form and API contract. */
function crudPopup(body:string) { return `<dialog class="crud-dialog" aria-label="${esc(t(edit ? 'edit' : 'create'))}"><div data-crud-error role="alert" class="error-box" hidden></div>${body}</dialog>`; }
/** Close the editor and return focus to its list action when possible. */
function closeCrud() { if(managementPages.includes(page))void managementClick('cancel','',t); else if(page==='vehicles'||page==='workorders')void intakeClick(root.querySelector('#execution-command')?'execution:dismiss':'cancel','',page,t); else edit = undefined; error = ''; render(); if (crudReturnFocus) root.querySelector<HTMLButtonElement>(crudReturnFocus)?.focus(); crudReturnFocus = ''; }
/** Prevent duplicate submissions while preserving each control's prior disabled state. */
function setBusy(value: boolean) { busy = value; root.querySelectorAll<HTMLButtonElement | HTMLInputElement | HTMLSelectElement>('button,input,select,textarea').forEach(element => { if (value) { element.dataset.wasDisabled = String(element.disabled); element.disabled = true; } else { element.disabled = (element.dataset.wasDisabled === undefined ? element.disabled : element.dataset.wasDisabled === 'true') || (element as HTMLButtonElement).dataset.action === 'previous' && pageNumber <= 1 || (element as HTMLButtonElement).dataset.action === 'next' && pageNumber * 20 >= total; delete element.dataset.wasDisabled; } }); }
/** Check write access for the active page using server-provided effective permissions. */
function canWrite() { return !!me && effectivePermissions.includes(page+'.write'); }
/** Decide whether a route is visible using its server-provided permission or shell exception. */
function canRead(key:string) { return ['overview','demo','posDesk','settings'].includes(key) || (key === 'importMaster' ? !!me?.isCompanyAdmin && (effectivePermissions.includes('brands.read') || effectivePermissions.includes('vehicleModels.read')) : key === 'cmsDesk' ? effectivePermissions.includes('content.read') || effectivePermissions.includes('promotions.read') : ( ['users','branches','company','roles'].includes(key) ? !!me?.isCompanyAdmin : effectivePermissions.includes(key+'.read'))); }
/** Render one configured master-data field and its lock state. */
function masterField(f:Field,item:MasterRecord|null,checkLock=true):string {
  const value=item?.[f.key]??'';
  const fixed:Record<string,string[]>={employees:["userId"],units:['decimalPlaces'],items:['baseUnitId','quantityScale','trackingMode'],conversions:['itemId','fromUnitId','baseUnitId'],calendars:['effectiveFrom','effectiveTo']};
  if(item&&checkLock&&fixed[page]?.includes(f.key)&&(page!=='employees'||!!value))return `<div><fieldset disabled>${masterField(f,item,false)}</fieldset><input type="hidden" name="${f.key}" value="${esc(value)}" /></div>`;
  if(f.reference)return `<div class="field"><span>${esc(t(f.key))}${f.optional?'':' *'}</span><input type="hidden" name="${f.key}" value="${esc(value)}" /><button class="secondary text-left" type="button" data-reference="${f.key}"><span data-reference-label="${f.key}">${esc(referenceLabels[String(value)]??t(value?'referenceSelected':'chooseReference'))}</span></button>${f.optional?`<button type="button" class="settings-forget" data-clear-reference="${f.key}">${esc(t('clearReference'))}</button>`:''}</div>`;
  if(f.options)return selectField(f.key,f.options,value);
  if(f.key==='body')return `<label class="field md:col-span-2"><span>${esc(t(f.key))} *</span><textarea name="body" required maxlength="${f.maxLength??4000}" rows="5">${esc(value)}</textarea></label>`;
  const display=f.type==='datetime-local'&&value?new Date(new Date(String(value).endsWith('Z')?String(value):String(value)+'Z').getTime()+7*3600000).toISOString().slice(0,16):value;
  return `<label class="field"><span>${esc(t(f.key))}${f.optional?'':' *'}${f.type==='datetime-local'?' (Asia/Bangkok)':''}</span><input name="${f.key}" type="${f.type??'text'}" value="${esc(display)}" ${f.optional?'':'required'} ${f.type==='number'?`min="0" max="${f.max??'99999999999999.9999'}" step="${f.step??'1'}"`:`maxlength="${f.maxLength??500}"`} /></label>`;
}
/** Resolve existing reference IDs into display labels. */
async function hydrateReferences(){const item=edit as MasterRecord|undefined;if(!item)return;for(const f of modules[page]?.fields??[]){if(!f.reference||!item[f.key])continue;try{const value=await request<{id:string;code:string;name:string}>(`${f.reference}/${item[f.key]}`);referenceLabels[value.id]=`${value.code} · ${value.name}`;const label=root.querySelector(`[data-reference-label="${f.key}"]`);if(label)label.textContent=referenceLabels[value.id];}catch{const label=root.querySelector(`[data-reference-label="${f.key}"]`);if(label)label.textContent=t('referenceUnavailable');}}}
/** Read the language used by the authentication screen. */
function authLanguage() {
  return `<div class="auth-languages" role="group" aria-label="${esc(t('language'))}">${(['th','en'] as const).map(lang => `<button type="button" data-language="${lang}" aria-pressed="${language === lang}" class="${language === lang ? 'selected' : ''}">${lang.toUpperCase()}</button>`).join('<span aria-hidden="true">|</span>')}</div>`;
}
/** Render one localized authentication input. */
function loginField(key: string, symbol: string, value = '', type = 'text', extra = '') {
  return `<div class="auth-field"><label for="login-${key}">${esc(t(key))}</label><div class="auth-control">${icon(symbol)}<input id="login-${key}" name="${key}" type="${type}" value="${esc(value)}" placeholder="${esc(t(key))}" required ${extra} />${key === 'password' ? `<button type="button" class="password-toggle" data-action="show-password" aria-label="${esc(t('showPassword'))}" aria-pressed="false">${icon('eye')}</button>` : ''}</div></div>`;
}
/** Render the active login or password-change form. */
function authBody() {
  if (loading) return `<p class="auth-loading" role="status">${esc(t('loading'))}</p>`;
  if (choosingBranch && me) return `<p class="auth-description">${esc(me.company.name)} · ${esc(me.displayName)}</p><form id="branch-choice" class="auth-form"><label class="field"><span>${esc(t('scope'))}</span><select name="selectedBranch" required>${me.branches.map(b => option(b.id,`${b.code} · ${b.name}`,branchId)).join('')}</select></label><button class="auth-submit" type="submit">${esc(t('continueToApp'))}${icon('arrow')}</button>${button('logout','logout')}</form>`;
  if (setup) return `<p class="auth-description">${esc(t('setupHelp'))}</p><form id="setup" class="auth-form setup-fields">${field('setupCode','','password','autocomplete="off" maxlength="200"')}${field('companyCode','','text','autocomplete="organization" maxlength="32" pattern="[A-Za-z0-9](?:[A-Za-z0-9_]|-){0,31}"','codeHelp')}${field('companyName','','text','maxlength="160"')}${field('branchCode','','text','maxlength="32" pattern="[A-Za-z0-9](?:[A-Za-z0-9_]|-){0,31}"','codeHelp')}${field('branchName','','text','maxlength="160"')}${field('userName','','text','autocomplete="username" minlength="3" maxlength="80" pattern="(?:[A-Za-z0-9._]|-){3,80}"','userNameHelp')}${field('displayName','','text','maxlength="160"')}${field('password','','password','autocomplete="new-password" minlength="12" maxlength="128"','passwordHelp')}<button class="auth-submit" type="submit">${esc(t('setupAction'))}${icon('arrow')}</button></form><button class="auth-text-button auth-back" data-action="login-view" type="button">${esc(t('backToLogin'))}</button>`;
  const saved = readPreferences();
  return `<p class="auth-description">${esc(t('loginSubtitle'))}</p><form id="login" class="auth-form">
    ${loginField('userName','user',saved.userName,'text','autocomplete="username" maxlength="80"')}
    ${loginField('password','lock','','password','autocomplete="current-password" maxlength="128"')}
    ${loginField('companyCode','building',saved.companyCode,'text','autocomplete="organization" maxlength="32" pattern="[A-Za-z0-9](?:[A-Za-z0-9_]|-){0,31}"')}
    <div class="auth-field"><label for="login-branch">${esc(t('branches'))}</label><div class="auth-control">${icon('pin')}<select id="login-branch" disabled aria-describedby="branch-login-help"><option>${esc(t('branchAfterLogin'))}</option></select></div><small id="branch-login-help">${esc(t('branchLoginHelp'))}</small></div>
    <div class="auth-options"><label><input name="remember" type="checkbox" ${saved.remember ? 'checked' : ''} />${esc(t('rememberUser'))}</label><button class="auth-text-button" data-action="recovery-help" type="button">${esc(t('forgotPassword'))}</button></div>
    <button class="auth-submit" type="submit">${icon('login')}<span>${esc(t('login'))}</span></button>
    <div class="auth-divider"><span>${esc(t('or'))}</span></div>
    <button class="auth-alternate" data-action="initial-login-help" type="button">${icon('key')}${esc(t('initialLogin'))}</button>
  </form>${setupAvailable ? `<div class="auth-first-setup"><span>${esc(t('firstInstall'))}</span><button type="button" class="auth-text-button" data-action="setup-view">${esc(t('setupTitle'))}${icon('arrow')}</button></div>` : ''}`;
}
/** Replace the shell with the authentication view. */
function renderAuth() {
  root.innerHTML = `<main class="auth-layout"><section class="auth-story" aria-label="GarageX"><div><a href="/" class="auth-brand-link" aria-label="GarageX">${wordmark(true)}</a><h2>${esc(t('heroTitle'))}</h2><p class="auth-story-copy">${esc(t('heroDescription'))}</p><div class="auth-features">${[['car','featureRepair'],['users','featureCustomers'],['clipboard','featureStock'],['chart','featureReports']].map(([symbol,key]) => `<div><span class="auth-feature-icon">${icon(symbol)}</span><p>${esc(t(key))}</p></div>`).join('')}</div></div><blockquote>${esc(t('heroQuote'))}</blockquote></section><section class="auth-panel" aria-labelledby="auth-heading">${authLanguage()}<div class="auth-panel-brand">${wordmark()}<p>AUTOMOTIVE SERVICE MANAGEMENT</p></div><h1 id="auth-heading">${esc(t(choosingBranch ? 'chooseBranch' : setup ? 'setupTitle' : 'login'))}</h1>${alerts()}${authBody()}<footer class="auth-footer"><p>GarageX <span aria-hidden="true">|</span> ${esc(t('footerTagline'))}</p><small>© ${new Date().getFullYear()} GarageX. ${esc(t('allRights'))}</small></footer></section></main>`;
}
/** Render application and user settings. */
function settingsContent() {
  const linkCard = (key: string, symbol: string, description: string) => `<button type="button" data-page="${key}" class="settings-link"><span class="settings-icon">${icon(symbol)}</span><span><strong>${esc(t(key))}</strong><small>${esc(t(description))}</small></span>${icon('arrow')}</button>`;
  return `<section class="settings-hero"><div><span class="settings-kicker">GARAGEX WORKSPACE</span><h2>${esc(t('settingsHeadline'))}</h2><p>${esc(t('settingsIntro'))}</p><div class="settings-workspace">${icon('building')}<span>${esc(me!.company.name)}</span><span class="settings-hero-dot">·</span>${icon('pin')}<span>${esc(me!.branches.find(b => b.id === branchId)?.name ?? t('noBranches'))}</span></div></div><span class="settings-hero-symbol">${icon('settings')}</span></section>
  <div class="settings-grid"><section class="settings-section"><div class="settings-section-title"><span>01</span><div><h2>${esc(t('personalSettings'))}</h2><p>${esc(t('personalDescription'))}</p></div></div><div class="settings-profile"><span class="settings-avatar">${esc(me!.displayName.slice(0,1).toUpperCase())}</span><div><strong>${esc(me!.displayName)}</strong><small>${esc(me!.userName)} · ${esc(t(me!.isCompanyAdmin ? 'admin' : me!.branches.find(b => b.id === branchId)?.role === 'Editor' ? 'editor' : 'viewer'))}</small></div></div>${linkCard('changePassword','shield','passwordSettingsHelp')}<div class="settings-preference"><span class="settings-icon">${icon('globe')}</span><label for="settings-language"><strong>${esc(t('language'))}</strong><small>${esc(t('languageHelp'))}</small></label><select id="settings-language" class="control">${option('th','ไทย',language)}${option('en','English',language)}</select></div><button class="settings-forget" type="button" data-action="forget-login">${esc(t('forgetLogin'))}</button></section>
  <section class="settings-section"><div class="settings-section-title"><span>02</span><div><h2>${esc(t('organizationSettings'))}</h2><p>${esc(t('organizationDescription'))}</p></div></div>${me!.isCompanyAdmin && branchId ? linkCard('users','users','usersSettingsHelp')+linkCard('branches','building','branchesSettingsHelp')+linkCard('company','building','company')+linkCard('roles','shield','roles')+linkCard('menus','clipboard','menus')+linkCard('audit','clipboard','auditSettingsHelp') : `<div class="settings-access-note">${icon('lock')}<p>${esc(t('adminSettingsOnly'))}</p></div>`}</section>
  <section class="settings-section settings-business"><div class="settings-section-title"><span>03</span><div><h2>${esc(t('businessSettings'))}</h2><p>${esc(t('businessDescription'))}</p></div><span class="badge">${esc(t('draft'))}</span></div><div class="settings-business-links">${branchId ? Object.keys(modules).filter(canRead).map(key => linkCard(key,key === 'approvals' ? 'shield' : key === 'accounts' ? 'clipboard' : 'chart',key === 'accounts' ? 'accountScope' : modules[key].companyWide ? 'companyScope' : 'branchScope')).join('') : `<p class="notice-box">${esc(t('noBranches'))}</p>`}</div><p class="settings-draft-note">${icon('shield')}${esc(t('draftNotice'))}</p></section></div>`;
}
/** Render the generic owner master-data editor. */
function masterForm() {
  if (edit === undefined) return '';
  const item = edit as MasterRecord | null;
  return crudPopup(`<section class="card"><div class="flex items-center justify-between"><h2 class="text-lg font-bold">${esc(t(item ? 'edit' : 'create'))}</h2>${button('cancel','cancel')}</div><form id="master-form" class="mt-5 grid items-start gap-4 md:grid-cols-2">${field('code', item?.code, 'text',`maxlength="32" pattern="[A-Za-z0-9](?:[A-Za-z0-9_]|-){0,31}" ${item && modules[page].immutableCode ? 'readonly' : ''}`,'codeHelp')}${field('name', item?.name, 'text','maxlength="160"')}${modules[page].fields.map(f => masterField(f,item)).join('')}${['content','promotions'].includes(page) ? button('preview','preview') : ''}<div class="md:col-span-2"><button class="primary" type="submit">${esc(t('save'))}</button></div></form></section>`);
}
/** Render the generic owner master-data list and form. */
function masterContent() {
  return `<p class="notice-box">${esc(t(page==='employees'?'employeeHelp':'draftNotice'))}</p><p class="text-sm text-muted">${esc(t(page === 'accounts' ? 'accountScope' : modules[page]?.companyWide ? 'companyScope' : 'branchScope'))}</p>${masterForm()}<section class="card"><div class="mb-5 flex flex-wrap items-end justify-between gap-3"><form id="search" class="flex flex-wrap items-end gap-2"><label class="field"><span>${esc(t('search'))}</span><input name="search" value="${esc(search)}" maxlength="80" /></label><button type="submit" class="secondary">${esc(t('search'))}</button></form><div class="flex flex-wrap items-center gap-3"><label class="flex items-center gap-2 text-sm"><input id="archived" type="checkbox" ${archived ? 'checked' : ''} />${esc(t('archived'))}</label>${canWrite() && !archived ? button('create','create',true,loading ? 'disabled' : '') : ''}</div></div>${loading ? `<p role="status">${esc(t('loading'))}</p>` : !records.length ? `<p class="empty">${esc(t('empty'))}</p>` : `<div class="table-scroll"><table><thead><tr><th>${esc(t('code'))}</th><th>${esc(t('name'))}</th><th>${esc(t('status'))}</th><th>${esc(t('version'))}</th><th>${esc(t('actions'))}</th></tr></thead><tbody>${records.map(item => `<tr><td class="font-semibold">${esc(item.code)}</td><td>${esc(item.name)}</td><td><span class="badge">${esc(t(item.archived ? 'archived' : 'draft'))}</span></td><td>${item.version}</td><td>${!archived && (canWrite() || effectivePermissions.includes(page+'.archive')) ? `<div class="flex gap-2">${canWrite() ? button('edit','edit',false,`data-id="${item.id}"`) : ''}${effectivePermissions.includes(page+'.archive') ? button('archive','archive',false,`data-id="${item.id}"`) : ''}</div>` : '—'}</td></tr>`).join('')}</tbody></table></div>`}<div class="mt-5 flex flex-wrap items-center justify-between gap-3 text-sm"><span>${esc(t('total'))} ${total} · ${esc(t('page'))} ${pageNumber}</span><div class="flex gap-2">${button('previous','previous',false,pageNumber <= 1 ? 'disabled' : '')}${button('next','next',false,pageNumber * 20 >= total ? 'disabled' : '')}</div></div></section>`;
}
/** Render the user editor with permitted fields. */
function userForm() {
  if (edit === undefined) return '';
  const item = edit as UserRecord | null;
  return crudPopup(`<section class="card"><div class="flex items-center justify-between"><h2 class="text-lg font-bold">${esc(t(item ? 'edit' : 'create'))}</h2>${button('cancel','cancel')}</div><form id="user-form" class="mt-4 grid gap-4">${!item ? field('userName','','text','minlength="3" maxlength="80" pattern="(?:[A-Za-z0-9._]|-){3,80}"','userNameHelp') : `<p class="font-semibold">${esc(item.userName)}</p>`}${field('displayName',item?.displayName,'text','maxlength="160"')}${!item ? field('initialPassword','','password','autocomplete="new-password" minlength="12" maxlength="128"','initialHelp') : ''}<label class="check-label"><input name="isCompanyAdmin" type="checkbox" ${item?.isCompanyAdmin ? 'checked' : ''} />${esc(t('isAdmin'))}</label>${item ? `<label class="check-label"><input name="disabled" type="checkbox" ${item.disabled ? 'checked' : ''} />${esc(t('disabled'))}</label>` : ''}<fieldset class="grid gap-3 rounded-xl border border-slate-200 p-4"><legend class="px-2 font-semibold">${esc(t('memberships'))}</legend>${me!.branches.map(b => `<label class="field"><span>${esc(b.name)}</span><select name="membership-${b.id}">${option('',t('noAccess'),item?.memberships.find(m => m.branchId === b.id)?.role ?? '')}${option('Viewer',t('viewer'),item?.memberships.find(m => m.branchId === b.id)?.role)}${option('Editor',t('editor'),item?.memberships.find(m => m.branchId === b.id)?.role)}</select></label>`).join('')}</fieldset><button class="primary" type="submit">${esc(t('saveUser'))}</button></form></section>`);
}
/** Render the user directory and editor. */
function userContent() {
  return `<p class="text-sm leading-7 text-muted">${esc(t('usersHelp'))}</p>${userForm()}<section class="card"><div class="mb-4 flex flex-wrap items-end justify-between gap-3"><form id="search" class="flex flex-wrap items-end gap-2"><label class="field"><span>${esc(t('findUser'))}</span><input name="search" value="${esc(search)}" maxlength="80" /></label><button type="submit" class="secondary">${esc(t('findUser'))}</button></form>${button('create','create',true,loading ? 'disabled' : '')}</div>${loading ? `<p>${esc(t('loading'))}</p>` : `<div class="table-scroll"><table><thead><tr><th>${esc(t('userName'))}</th><th>${esc(t('displayName'))}</th><th>${esc(t('status'))}</th><th>${esc(t('actions'))}</th></tr></thead><tbody>${users.map(user => `<tr><td>${esc(user.userName)}</td><td>${esc(user.displayName)}${user.isCompanyAdmin ? `<div class="text-xs text-primary-strong">${esc(t('admin'))}</div>` : ''}</td><td>${esc(t(user.disabled ? 'disabled' : user.mustChangePassword ? 'pendingPassword' : 'active'))}</td><td>${button('edit','edit-user',false,`data-id="${user.id}"`)}</td></tr>`).join('')}</tbody></table></div>`}${!loading && !users.length ? `<p class="empty">${esc(t('empty'))}</p>` : ''}${pagination()}</section>`;
}
/** Render the password-change form. */
function passwordContent() { return `<section class="card max-w-xl">${me?.mustChangePassword ? `<p class="notice-box">${esc(t('changeRequired'))}</p>` : ''}<form id="password-form" class="mt-4 grid gap-4">${field('currentPassword','','password','autocomplete="current-password" maxlength="128"')}${field('newPassword','','password','autocomplete="new-password" minlength="12" maxlength="128"','passwordHelp')}<button class="primary" type="submit">${esc(t('changePassword'))}</button></form></section>`; }
/** Render customer directory details and edit controls. */
function customerContent() {
  const item = edit as Customer | null | undefined;
  const optional = (key: string, type = 'text', max = 160) => `<label class="field"><span>${esc(t(key))}</span><input name="${key}" type="${type}" maxlength="${max}" ${key === 'legalName' && item?.customerType === 'Organization' ? 'required' : ''} value="${esc(item?.[key as keyof Customer] ?? '')}" /></label>`;
  const form = edit === undefined ? '' : crudPopup(`<section class="card"><div class="flex items-center justify-between"><h2 class="font-bold">${esc(t(item ? 'edit' : 'create'))}</h2>${button('cancel','cancel')}</div><form id="customer-form" class="mt-5 grid gap-4 md:grid-cols-2">${field('code',item?.code,'text',`maxlength="32" ${item ? 'readonly' : ''}`)}${selectField('customerType',['Individual','Organization'],item?.customerType ?? 'Individual')}${field('name',item?.name,'text','maxlength="160"')}${optional('legalName')}${optional('phone','tel',32)}${optional('email','email',254)}<p class="text-sm text-muted md:col-span-2">${esc(t('customerLegalHelp'))}</p><label class="check-label"><input type="checkbox" name="active" ${!item || item.active ? 'checked' : ''} />${esc(t('active'))}</label><div><button type="submit" class="primary">${esc(t('save'))}</button></div></form></section>`);
  return `<p class="notice-box">${esc(t('customerHelp'))}</p>${form}<section class="card"><div class="mb-5 flex flex-wrap items-end justify-between gap-3"><form id="search" class="flex flex-wrap items-end gap-2"><label class="field"><span>${esc(t('customerSearch'))}</span><input name="search" maxlength="80" value="${esc(search)}" /></label><button type="submit" class="secondary">${esc(t('search'))}</button></form><label class="check-label"><input id="customer-inactive" type="checkbox" ${archived ? 'checked' : ''} />${esc(t('customerInactive'))}</label>${canWrite() ? button('create','create',true,loading ? 'disabled' : '') : ''}</div>${loading ? `<p role="status">${esc(t('loading'))}</p>` : !customers.length ? `<p class="empty">${esc(t('empty'))}</p>` : `<div class="table-scroll" tabindex="0" role="region" aria-label="${esc(t('customers'))}"><table class="customer-table"><thead><tr><th>${esc(t('code'))}</th><th>${esc(t('name'))}</th><th>${esc(t('customerType'))}</th><th>${esc(t('phone'))} / ${esc(t('email'))}</th><th>${esc(t('actions'))}</th></tr></thead><tbody>${customers.map(c => `<tr><td>${esc(c.code)}</td><td>${esc(c.name)}${c.legalName ? `<div class="text-xs text-muted">${esc(c.legalName)}</div>` : ''}</td><td>${esc(t(c.customerType))}</td><td>${esc(c.phone || '—')}<div>${esc(c.email || '—')}</div></td><td>${canWrite() ? button('edit','edit-customer',false,`data-id="${c.id}"`) : '—'}</td></tr>`).join('')}</tbody></table></div>`}${pagination()}</section>`;
}
/** Render service-catalog details and edit controls. */
function serviceContent() {
  const item = edit as Service | null | undefined;
  const form = edit === undefined ? '' : crudPopup(`<section class="card"><div class="flex justify-between"><h2>${esc(t(item ? 'edit' : 'create'))}</h2>${button('cancel','cancel')}</div><form id="service-form" class="mt-5 grid gap-4 md:grid-cols-2">${field('code',item?.code,'text',`maxlength="32" ${item ? 'readonly' : ''}`)}${field('name',item?.name,'text','maxlength="160"')}${selectField('unitCode',['VISIT','HOUR','JOB'],item?.unitCode ?? 'VISIT')}<label class="field"><span>${esc(t('standardHours'))}</span><input name="standardHours" type="number" min="0" max="9999.9999" step="0.0001" value="${esc(item?.standardHours ?? '')}" /><small>${esc(t('hoursHelp'))}</small></label><label class="field md:col-span-2"><span>${esc(t('serviceDescription'))}</span><input name="description" maxlength="1000" value="${esc(item?.description)}" /></label>${field('reason','','text','maxlength="500"')}<label class="check-label"><input name="enabled" type="checkbox" ${!item || item.enabled ? 'checked' : ''} />${esc(t('catalogEnabled'))}</label><button type="submit" class="primary">${esc(t('save'))}</button></form></section>`);
  return `<p class="notice-box">${esc(t('serviceHelp'))}</p>${form}<section class="card"><div class="mb-5 flex flex-wrap items-end justify-between gap-3"><form id="search" class="flex flex-wrap items-end gap-2"><label class="field"><span>${esc(t('search'))}</span><input name="search" maxlength="80" value="${esc(search)}" /></label><button type="submit" class="secondary">${esc(t('search'))}</button></form><label class="check-label"><input id="service-disabled" type="checkbox" ${archived ? 'checked' : ''} />${esc(t('showDisabledServices'))}</label>${canWrite() ? button('create','create',true,loading ? 'disabled' : '') : ''}</div>${loading ? `<p role="status">${esc(t('loading'))}</p>` : !services.length ? `<p class="empty">${esc(t('empty'))}</p>` : `<div class="table-scroll" tabindex="0" role="region" aria-label="${esc(t('services'))}"><table class="customer-table"><thead><tr><th>${esc(t('code'))}</th><th>${esc(t('name'))}</th><th>${esc(t('unitCode'))}</th><th>${esc(t('standardHours'))}</th><th>${esc(t('actions'))}</th></tr></thead><tbody>${services.map(s=>`<tr><td>${esc(s.code)}</td><td>${esc(s.name)}<div class="text-xs text-muted">${esc(s.description)}</div></td><td>${esc(t(s.unitCode))}</td><td>${esc(s.standardHours ?? t('notSpecified'))}</td><td><div class="flex gap-2">${button('servicePrices','service-prices',false,`data-id="${s.id}"`)}${canWrite() ? button('edit','edit-service',false,`data-id="${s.id}"`) : ''}</div></td></tr>`).join('')}</tbody></table></div>`}${pagination()}</section>`;
}
/** Render service-price history and simulation controls. */
function priceContent() {
  if (!priceService) return '';
  const date = (value:string) => new Intl.DateTimeFormat(language === 'th' ? 'th-TH' : 'en-GB',{dateStyle:'short',timeStyle:'short',timeZone:'Asia/Bangkok'}).format(new Date(value.endsWith('Z') ? value : value+'Z'));
  return `<button type="button" data-page="services" class="secondary">${esc(t('backToServices'))}</button><h2 class="font-bold">${esc(priceService.code)} · ${esc(priceService.name)}</h2><p class="notice-box">${esc(t('priceDraftHelp'))}</p>${!loading ? simulationContent(servicePrices,t,esc) : ''}${effectivePermissions.includes('services.write') && priceService.enabled && !loading ? `<section class="card"><form id="service-price-form" class="grid gap-4 md:grid-cols-2">${field('amount','','number','min="0.0001" max="99999999999999.9999" step="0.0001"')}${selectField('currency',['THB','USD','EUR'],'THB')}${field('effectiveFrom','','datetime-local')}<label class="field"><span>${esc(t('effectiveTo'))}</span><input name="effectiveTo" type="datetime-local" /></label>${field('reason','','text','maxlength="500"')}<p>${esc(t('unitCode'))}: ${esc(t(priceService.unitCode))}</p><button type="submit" class="primary" ${loading ? 'disabled' : ''}>${esc(t('addPriceDraft'))}</button></form></section>` : ''}<section class="card">${loading ? `<p role="status">${esc(t('loading'))}</p>` : !servicePrices.length ? `<p class="empty">${esc(t('empty'))}</p>` : `<div class="table-scroll" tabindex="0" role="region" aria-label="${esc(t('servicePrices'))}"><table class="customer-table"><thead><tr><th>${esc(t('version'))}</th><th>${esc(t('amount'))}</th><th>${esc(t('unitCode'))}</th><th>${esc(t('proposedPeriod'))}</th><th>${esc(t('reason'))}</th></tr></thead><tbody>${servicePrices.map(p=>`<tr><td>${p.revision}<div class="badge">${esc(t('draft'))}</div></td><td>${esc(p.amount)} ${esc(p.currency)}</td><td>${esc(t(p.unitCode))}</td><td>${esc(date(p.effectiveFromUtc))} → ${p.effectiveToUtc ? esc(date(p.effectiveToUtc)) : esc(t('openEnded'))}</td><td>${esc(p.reason)}</td></tr>`).join('')}</tbody></table></div>`}${pagination()}</section>`;
}
/** Choose the active page content from route and permission state. */
function content() {
  if(['vehicles','workorders'].includes(page))return loading ? '<p role="status">'+esc(t('loading'))+'</p>' : intakeContent(page,t,effectivePermissions);
  if (page === 'changePassword') return passwordContent();
  if (page === 'settings') return settingsContent();
  if (!branchId) return `<p class="notice-box">${esc(t('noBranches'))}</p>`;
  if (page === 'cmsDesk') return cmsWorkspace(language,esc,canRead,key=>effectivePermissions.includes(key+'.write'),cmsReady,cmsTrial);
  if (page !== 'audit' && page !== 'servicePrices' && !(page === 'billingDesk' && canRead('billing')) && !canRead(page)) return '';
  if (page === 'demo') return demoContent(language,esc);
  if (page === 'posDesk') return `<div class="pos-reset-row"><p>${language==='th'?'POS จำลอง ใช้ข้อมูลตัวอย่างเท่านั้น':'POS simulation with sample data only'}</p><button type="button" class="secondary" data-pos="reset">${language==='th'?'เริ่มตัวอย่างใหม่':'Reset sample'}</button></div>${posContent(language,esc)}${posPrintControls(language)}`;
  if (page === 'billingDesk') return billingFlowContent(billingReady,language,esc,loading);
  if (page === 'importMaster') return masterImportContent(language,esc,effectivePermissions,loading);
  if (managementPages.includes(page)) return loading ? `<p role="status">${esc(t('loading'))}</p>` : managementContent(page,t,effectivePermissions);
  if (page === 'customers') return customerContent();
  if (page === 'services') return serviceContent();
  if (page === 'servicePrices') return priceContent();
  if (modules[page]) return masterContent()+(page==='warehouses'&&!loading&&effectivePermissions.includes('stockCounts.read')?countContent(t,esc,effectivePermissions.includes('stockCounts.write')):'')+(page==='approvals'&&!archived?approvalReadinessContent(approvalReady,language,esc,loading):'')+(page==='discounts'&&!archived&&!loading&&me?discountSandboxContent(records as MasterRecord[],language,esc,me,effectivePermissions):'');
  if (page === 'users') return userContent();
  if (page === 'audit') return `<p class="text-sm text-muted">${esc(t('auditHelp'))}</p><section class="card"><div class="table-scroll"><table><thead><tr><th>${esc(t('when'))}</th><th>${esc(t('event'))}</th><th>${esc(t('actor'))}</th></tr></thead><tbody>${audit.map(entry => `<tr><td>${esc(new Intl.DateTimeFormat(language === 'th' ? 'th-TH' : 'en-GB',{dateStyle:'short',timeStyle:'short',timeZone:'Asia/Bangkok'}).format(new Date(entry.occurredUtc.endsWith('Z') ? entry.occurredUtc : entry.occurredUtc + 'Z')))}</td><td>${esc(entry.action)}</td><td class="text-xs">${esc(entry.actorId)}</td></tr>`).join('')}</tbody></table></div>${!audit.length ? `<p class="empty">${esc(t(loading ? 'loading' : 'empty'))}</p>` : ''}</section>`;
  return dashboard(language,t,esc,canRead,statusReady,loading);
}
/** Render the permitted navigation tree. */
function navigation(pages:string[]) {
  const link=(key:string,label=t(key))=>`<button data-page="${esc(key)}" ${key===page?'aria-current="page"':''} class="nav-item ${key===page?'nav-active':''}">${icon(menuIcon(key))}<span>${esc(label)}</span></button>`;
  if(me!.mustChangePassword)return link('overview');
  if(!menusConfigured)return groupedNavigation(pages.map(key=>({key,html:link(key)})),language,page);
  const tree=(parentId:string|null):string=>effectiveMenus.filter(x=>x.parentId===parentId).map(x=>x.kind==='Group'?`<details open class="menu-group"><summary>${esc(language==='th'?t(x.name):t(x.englishName))}</summary>${tree(x.id)}</details>`:link(x.routeKey,language==='th'?t(x.name):t(x.englishName))).join('');
  // Recovery navigation remains available when the editable menu is empty or hidden.
  const recovery=['overview','demo','posDesk','cmsDesk','billingDesk','importMaster','settings',...(canRead('menus')?['menus']:[])].filter(key=>['overview','demo','posDesk','settings'].includes(key)||canRead(key==='billingDesk'?'billing':key)).filter(key=>!effectiveMenus.some(x=>x.kind==='Link'&&x.routeKey===key)).map(key=>({key,html:link(key)}));
  const looseLinks=effectiveMenus.filter(x=>x.parentId===null&&x.kind==='Link').map(x=>({key:x.routeKey,html:link(x.routeKey,language==='th'?t(x.name):t(x.englishName))}));
  const customGroups=effectiveMenus.filter(x=>x.parentId===null&&x.kind==='Group').map(x=>`<details open class="nav-category"><summary><span class="nav-group-icon">${icon(x.icon??'clipboard')}</span><span class="nav-group-label">${esc(language==='th'?t(x.name):t(x.englishName))}</span></summary><div class="nav-category-links">${tree(x.id)}</div></details>`).join('');
  return groupedNavigation([...recovery,...looseLinks],language,page)+customGroups;
}
/** Rebuild the current page from application state. */
function render() {
  document.documentElement.lang = language; document.title = `GarageX · ${t(choosingBranch ? 'chooseBranch' : me ? page : setup ? 'setupTitle' : 'login')}`;
  if (!me || choosingBranch) { renderAuth(); if (busy) setBusy(true); return; }
  if (me.mustChangePassword) page = 'changePassword';
  const pages = ['overview','demo','posDesk','cmsDesk','billingDesk','importMaster','settings','vehicles','workorders','customers','services',...Object.keys(modules),'menus',...(me.isCompanyAdmin ? ['users','branches','company','roles','audit'] : [])].filter(key=>key==='audit'?me!.isCompanyAdmin:key==='billingDesk'?canRead('billing'):canRead(key));
  root.innerHTML = `<a href="#main" class="sr-only focus:not-sr-only focus:absolute focus:z-50 focus:bg-white focus:p-4">${esc(t('skip'))}</a><div class="app-shell min-h-screen md:grid md:grid-cols-[248px_1fr]"><aside class="border-b border-slate-200 bg-white p-6 md:min-h-screen md:border-r md:border-b-0"><div class="flex items-center justify-between"><a href="/" class="brand app-wordmark" aria-label="GarageX">${wordmark()}</a><button id="menu" type="button" class="secondary md:hidden" aria-controls="navigation" aria-expanded="false">${esc(t('menu'))}</button></div><nav id="navigation" class="mt-8 hidden md:block" aria-label="${esc(t('menu'))}"><p class="eyebrow mb-3">${esc(t('master'))}</p>${navigation(pages)}</nav></aside><div class="min-w-0"><header class="flex flex-wrap items-center justify-between gap-4 border-b border-slate-200 bg-white px-6 py-4"><div><p class="font-bold">${esc(me.company.name)}</p><p class="mt-1 text-sm text-muted">${esc(me.displayName)} · ${esc(t(me.isCompanyAdmin ? 'admin' : me.branches.find(b => b.id === branchId)?.role === 'Editor' ? 'editor' : 'viewer'))}</p></div><div class="flex flex-wrap items-center gap-3">${languageSelect()}${button('changePassword','password')}${button('logout','logout')}</div></header><main id="main" tabindex="-1" class="mx-auto max-w-6xl space-y-5 px-5 py-8 md:px-10"><div class="flex flex-wrap items-end justify-between gap-4"><div><p class="eyebrow">${esc(t('local'))}</p><h1 class="mt-2 text-2xl font-bold">${esc(t(page))}</h1></div>${me.branches.length && !me.mustChangePassword ? `<label class="field max-w-sm"><span>${esc(t('scope'))}</span><select id="branch">${me.branches.map(b => option(b.id,`${b.code} · ${b.name}`,branchId)).join('')}</select></label>` : ''}</div>${alerts()}${content()}</main></div></div>`;
  const popup = root.querySelector<HTMLDialogElement>('.crud-dialog');
  if (popup) {
    popup.addEventListener('cancel', event => { event.preventDefault(); closeCrud(); });
    popup.addEventListener('click', event => { if (event.target === popup) { const bounds=popup.getBoundingClientRect(); const pointer=event as MouseEvent; if (pointer.clientX < bounds.left || pointer.clientX > bounds.right || pointer.clientY < bounds.top || pointer.clientY > bounds.bottom) closeCrud(); } });
    popup.showModal();
    popup.querySelector<HTMLInputElement>('input:not([type=hidden])')?.focus();
  }
  if (busy) setBusy(true);
}
/** Print a clearly marked sample without changing application data. */
function printSample(html:string) {
  document.querySelector('#sample-print-root')?.remove();
  const sheet=document.createElement('div');sheet.id='sample-print-root';sheet.innerHTML=html;document.body.append(sheet);
  window.addEventListener('afterprint',()=>sheet.remove(),{once:true});
  window.print();
}
/** Load the signed-in user, scope and effective permissions. */
async function loadMe() {
  me = await request<Me>('/api/auth/me');
  if (!me.branches.some(b => b.id === branchId)) setBranch(me.branches[0]?.id ?? '');
  if (me.mustChangePassword) page = 'changePassword';
}
/** Fetch data needed by the current route, then rerender. */
async function loadPage() {
  const generation = ++requestGeneration; loadController?.abort(); loadController = new AbortController();
  loading = true; records = []; users = []; customers = []; services = []; servicePrices = []; audit = []; approvers = []; approvalReady = null; cmsReady = null; cmsTrial = null; resetDiscountSandbox(); total = 0; error = ''; render();
  try {
    if (me?.mustChangePassword || page==='changePassword') return;
    if (me && branchId) { const access = await request<{permissions:string[];configured:boolean;items:typeof effectiveMenus}>('/api/navigation/menus/effective','GET',undefined,loadController.signal); if(generation!==requestGeneration)return; effectivePermissions=access.permissions;effectiveMenus=access.items;menusConfigured=access.configured; if(!canRead(page)&&!(page==='billingDesk'&&canRead('billing'))&&page!=='servicePrices'&&page!=='audit')throw new ApiError('PERMISSION_DENIED',403); }
    if (page === 'cmsDesk' && branchId && canRead('content')) { cmsReady = await request<CmsReadiness>('/api/cms/readiness?page=1&pageSize=100','GET',undefined,loadController.signal); }
    else if (page === 'billingDesk' && branchId) { billingReady = await request<typeof billingReady>(`/api/billing/readiness?page=${pageNumber}&pageSize=20`,'GET',undefined,loadController.signal); }
    else if (page === 'importMaster' && branchId) { await loadMasterImport(); }
    else if (modules[page] && branchId) {
      const module = modules[page];
      const result = await request<{items: MasterRecord[]; total: number}>(`${module.path}?page=${pageNumber}&pageSize=20&search=${encodeURIComponent(search)}&archived=${archived}`, 'GET', undefined, loadController.signal);
      if (generation !== requestGeneration) return;
      records = result.items; total = result.total;
      if(page==='warehouses'&&effectivePermissions.includes('stockCounts.read'))await loadCounts(loadController.signal);
      if(page==='approvals'&&!archived) approvalReady = await request<ApprovalReadiness>(`/api/approvals/routes/readiness?page=${pageNumber}&pageSize=20&search=${encodeURIComponent(search)}`,'GET',undefined,loadController.signal);
      if(page==='discounts'&&!archived)await loadDiscountSandbox(loadController.signal);
      
    } else if (page === 'users') { const result = await request<{items: UserRecord[]; total: number}>(`/api/company/users?page=${pageNumber}&pageSize=20&search=${encodeURIComponent(search)}`,'GET',undefined,loadController.signal); if (generation === requestGeneration) { users = result.items; total = result.total; } }
    else if (page === 'customers' && branchId) { const result = await request<{items:Customer[];total:number}>(`/api/crm/customers?page=${pageNumber}&pageSize=20&search=${encodeURIComponent(search)}&inactive=${archived}`,'GET',undefined,loadController.signal); if (generation === requestGeneration) { customers = result.items; total = result.total; } }
    else if (page === 'services' && branchId) { const result = await request<{items:Service[];total:number}>(`/api/service/catalog?page=${pageNumber}&pageSize=20&search=${encodeURIComponent(search)}&disabled=${archived}`,'GET',undefined,loadController.signal); if(generation===requestGeneration){services=result.items;total=result.total;} }
    else if (page === 'servicePrices' && priceService && branchId) { resetSimulation(); const fresh = await request<Service>(`/api/service/catalog/${priceService.id}`,'GET',undefined,loadController.signal); if(generation!==requestGeneration)return; priceService=fresh; const result = await request<{items:ServicePrice[];total:number}>(`/api/service/catalog/${priceService.id}/prices?page=${pageNumber}&pageSize=20`,'GET',undefined,loadController.signal); if(generation===requestGeneration){servicePrices=result.items;total=result.total;} }
    else if (['vehicles','workorders'].includes(page)) { await loadIntake(page,loadController.signal); }
    else if (managementPages.includes(page)) { await loadManagement(page,loadController.signal); }
    else if (page === 'audit') { const result = await request<typeof audit>('/api/company/audit','GET',undefined,loadController.signal); if (generation === requestGeneration) audit = result; }
    else if (page === 'overview') { const result = await request<{databaseReady:boolean}>('/api/system/status','GET',undefined,loadController.signal); if (generation === requestGeneration) statusReady = result.databaseReady; }
  } catch (value) { if (generation === requestGeneration && !(value instanceof DOMException && value.name === 'AbortError')) { showError(value); } }
  finally { if (generation === requestGeneration) { loading = false; render(); } }
}
/** Reset page-local state before switching routes. */
function resetPage(next: string) { resetDemo(); resetPos(); resetCounts(); resetSimulation(); resetDiscountSandbox(); resetManagement();resetIntake();resetMasterImport();page = next; pageNumber = 1; search = ''; archived = false; edit = undefined; notice = ''; void loadPage(); }
/** Switch interface language and save the preference. */
function changeLanguage(next: Language) {
    const forms = Array.from(root.querySelectorAll<HTMLFormElement>('form')).map(form => ({id:form.id, data:new FormData(form), checks:Array.from(form.querySelectorAll<HTMLInputElement>('input[type=checkbox]')).map(input => ({name:input.name,checked:input.checked}))}));
    language = next; savePreferences({ language }); error = ''; render();
    for (const saved of forms) {
      saved.data.forEach((value,key) => { const control = document.getElementById(saved.id)?.querySelector<HTMLInputElement | HTMLSelectElement>(`[name="${key}"]`); if (control && control.type !== 'checkbox') control.value = String(value); });
      for (const check of saved.checks) { const control = document.getElementById(saved.id)?.querySelector<HTMLInputElement>(`[name="${check.name}"]`); if (control) control.checked = check.checked; }
    }
    const legal = root.querySelector<HTMLInputElement>('[name=legalName]'); if (legal) legal.required = root.querySelector<HTMLSelectElement>('[name=customerType]')?.value === 'Organization';
}
root.addEventListener('input', event => { const input=event.target as HTMLInputElement; if(input.id==='pos-search'){const query=input.value.trim().toLowerCase();root.querySelectorAll<HTMLElement>('.pos-product').forEach(x=>x.hidden=!x.dataset.search?.includes(query));}const form=input.form; if(form)invalidateSimulation(form); });
root.addEventListener('change', event => {
  const simulationForm=(event.target as HTMLInputElement).form; if(simulationForm)invalidateSimulation(simulationForm);
  if (busy) return;
  const target = event.target as HTMLSelectElement;
  if (target.id === 'language' || target.id === 'settings-language') {
    changeLanguage(target.value as Language);
  }
  if (target.id === 'pos-tender') { posAction('tender','',target.value); render(); }
  if (target.name === 'customerType') { const legal = root.querySelector<HTMLInputElement>('[name=legalName]'); if (legal) legal.required = target.value === 'Organization'; }
  if(target.name.startsWith('perm:') && (target as unknown as HTMLInputElement).checked && !target.name.endsWith('.read')){const read=root.querySelector<HTMLInputElement>(`[name="${target.name.split('.')[0]}.read"]`);if(read)read.checked=true;}
  if (target.name === 'remember' && !(target as unknown as HTMLInputElement).checked) savePreferences({remember:false,userName:'',companyCode:''});
  if (target.id === 'branch') { setBranch(target.value); resetPage(page); }
  if (target.id === 'import-template') { chooseImportTemplate(target.value); render(); }
  if (target.id === 'import-file') { chooseImportFile((event.target as HTMLInputElement).files?.[0]??null); render(); }
  if (target.id === 'archived' || target.id === 'customer-inactive' || target.id === 'service-disabled') { archived = (target as unknown as HTMLInputElement).checked; pageNumber = 1; edit = undefined; void loadPage(); }
});
root.addEventListener('click', async event => {
  const target = (event.target as HTMLElement).closest<HTMLButtonElement>('button'); if (!target || busy) return;
  if(target.dataset.cmsTrial&&page==='cmsDesk'&&canRead('content')){setBusy(true);try{cmsTrial=await request<CmsTrial>(`/api/cms/trial/${encodeURIComponent(target.dataset.cmsTrial)}`);render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.posPrint&&page==='posDesk'&&me&&!me.mustChangePassword){printSample(posPrintPreview(target.dataset.posPrint as 'bill'|'receipt',language,esc));return;}
  if(target.dataset.billingPrint&&page==='billingDesk'&&me&&!me.mustChangePassword&&canRead('billing')){const item=billingReady?.items.find(x=>x.workOrderId===target.dataset.billingPrint&&x.proposedNetAmount);if(item)printSample(billingPrintPreview(item,language,esc));return;}
  if(target.dataset.import){setBusy(true);try{await masterImportAction(target.dataset.import);render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.pos){if(!me||me.mustChangePassword||page!=='posDesk')return;if(target.dataset.pos==='reset')resetPos();else{const sku=root.querySelector<HTMLSelectElement>('#pos-return-sku')?.value??'';const qty=root.querySelector<HTMLInputElement>('#pos-return-qty')?.value??'';const paid=root.querySelector<HTMLInputElement>('#pos-paid')?.value??'';posAction(target.dataset.pos,target.dataset.sku??sku,target.dataset.pos==='checkout'?paid:qty);}render();return;}
  if(target.dataset.demo){if(!me||me.mustChangePassword||page!=='demo')return;demoAction(target.dataset.demo,target.dataset.id??'',target.dataset.index,root.querySelector<HTMLSelectElement>('#demo-actor')?.value);render();if(target.dataset.demo==='run')root.querySelector<HTMLElement>('#demo-feedback')?.focus();return;}
  if(target.dataset.count){setBusy(true);try{if(await countClick(target.dataset.count,target.dataset.id??'',t,esc))render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.intake){if(root.querySelector('.crud-dialog')&&(target.dataset.intake==='cancel'||target.dataset.intake==='execution:dismiss')){closeCrud();return;}if(target.dataset.intake.startsWith('execution:')&&!target.dataset.intake.startsWith('execution:pick'))crudReturnFocus=`[data-intake="${target.dataset.intake}"][data-id="${target.dataset.id??''}"]`;if(target.dataset.intake==='new')crudReturnFocus='[data-intake="new"]';const current=root.querySelector<HTMLFormElement>('#intake-form');const data=current?new FormData(current):undefined;setBusy(true);try{if(await intakeClick(target.dataset.intake,target.dataset.id??'',page,t,data))render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.policy){setBusy(true);try{await discountSandboxAction(target.dataset.policy,target.dataset.id??'',Number(target.dataset.version??0));render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.management){if(target.dataset.management==='cancel'){closeCrud();return;}if(target.dataset.management.startsWith('create-')||target.dataset.management.startsWith('edit-'))crudReturnFocus=`[data-management="${target.dataset.management}"]${target.dataset.id?`[data-id="${target.dataset.id}"]`:''}`;setBusy(true);try{const next=await managementClick(target.dataset.management,target.dataset.id??'',t);if(next==='reload')await loadPage();else render();}catch(value){showError(value);}finally{setBusy(false);}return;}
  if(target.dataset.reference||target.dataset.clearReference){
    const key=(target.dataset.reference??target.dataset.clearReference)!;const f=modules[page].fields.find(x=>x.key===key)!;
    const chosen=target.dataset.reference?await pickReference(f.reference!,t,esc):undefined;
    if(chosen||target.dataset.clearReference){const control=root.querySelector<HTMLInputElement>(`[name="${key}"]`)!;control.value=chosen?.id??'';if(chosen)referenceLabels[chosen.id]=`${chosen.code} · ${chosen.name}`;root.querySelector(`[data-reference-label="${key}"]`)!.textContent=chosen?referenceLabels[chosen.id]:t('chooseReference');}return;
  }
  if (target.id === 'menu') { const nav = document.querySelector('#navigation')!; const open = target.getAttribute('aria-expanded') !== 'true'; target.setAttribute('aria-expanded', String(open)); nav.classList.toggle('hidden',!open); return; }
  if (target.dataset.language) { changeLanguage(target.dataset.language as Language); return; }
  if (target.dataset.page) { resetPage(target.dataset.page); return; }
  const action = target.dataset.action;
  if(action==='preview'){
    const form=root.querySelector<HTMLFormElement>('#master-form')!;const v=Object.fromEntries(new FormData(form));
    const dialog=document.createElement('dialog');dialog.className='reference-dialog';dialog.innerHTML=`<p class="notice-box">${esc(t('previewHelp'))}</p><h2>${esc(v.name)}</h2><p style="white-space:pre-wrap">${esc(v.body)}</p><dl>${modules[page].fields.filter(f=>!f.reference&&!['body','imageUrl','linkUrl'].includes(f.key)).map(f=>`<dt>${esc(t(f.key))}</dt><dd>${esc(t(String(v[f.key]??'')))}</dd>`).join('')}</dl><button type="button" class="secondary">${esc(t('cancel'))}</button>`;dialog.querySelector('button')!.onclick=()=>dialog.close();dialog.onclose=()=>dialog.remove();document.body.append(dialog);dialog.showModal();return;
  }
  if (action === 'show-password') {
    const input = document.querySelector<HTMLInputElement>('#login-password')!;
    const visible = input.type === 'password'; input.type = visible ? 'text' : 'password';
    target.setAttribute('aria-pressed', String(visible)); target.setAttribute('aria-label', t(visible ? 'hidePassword' : 'showPassword')); return;
  }
  if (action === 'setup-view' && setupAvailable) { setup = true; error = ''; notice = ''; render(); return; }
  if (action === 'login-view') { setup = false; error = ''; notice = ''; render(); return; }
  if (action === 'recovery-help' || action === 'initial-login-help' || action === 'forget-login') {
    notice = action === 'recovery-help' ? 'recoveryHelp' : action === 'initial-login-help' ? 'initialLoginHelp' : 'forgottenLogin';
    if (action === 'forget-login') savePreferences({remember:false,userName:'',companyCode:''});
    const box = document.querySelector<HTMLElement>('#notice')!; box.textContent = t(notice); box.hidden = false;
    if (action === 'initial-login-help') document.querySelector<HTMLInputElement>('#login-password')?.focus();
    else box.scrollIntoView({block:'nearest'});
    return;
  }
  if (action === 'create' && !loading) { crudReturnFocus='[data-action="create"]'; edit = null; error = ''; approvers = []; selectedApprover = null; approverPage = 1; approverSearch = ''; approverTotal = 0; render(); if (page === 'approvals') await loadApprovers(); }
  if (action === 'edit') { crudReturnFocus=`[data-action="edit"][data-id="${target.dataset.id}"]`; edit = records.find(x => x.id === target.dataset.id); error = ''; approvers = []; selectedApprover = null; approverPage = 1; approverSearch = ''; approverTotal = 0; render(); if (page === 'approvals') await loadApprovers(); await hydrateReferences(); }
  if (action === 'edit-user') { crudReturnFocus=`[data-action="edit-user"][data-id="${target.dataset.id}"]`; edit = users.find(x => x.id === target.dataset.id); error = ''; render(); }
  if (action === 'edit-customer') { crudReturnFocus=`[data-action="edit-customer"][data-id="${target.dataset.id}"]`; edit = customers.find(x => x.id === target.dataset.id); error = ''; render(); }
  if (action === 'edit-service') { crudReturnFocus=`[data-action="edit-service"][data-id="${target.dataset.id}"]`; edit = services.find(x => x.id === target.dataset.id); error = ''; render(); }
  if (action === 'service-prices') { priceService = services.find(x => x.id === target.dataset.id); resetPage('servicePrices'); }
  if (action === 'approver-search') { approverSearch = document.querySelector<HTMLInputElement>('#approver-search')!.value; approverPage = 1; await loadApprovers(); }
  if (action === 'approver-previous' && approverPage > 1) { approverPage--; await loadApprovers(); }
  if (action === 'approver-next' && approverPage * 20 < approverTotal) { approverPage++; await loadApprovers(); }
  if (action === 'cancel') closeCrud();
  if (action === 'password') resetPage('changePassword');
  if (action === 'previous' && pageNumber > 1) { pageNumber--; edit = undefined; void loadPage(); }
  if (action === 'next' && pageNumber * 20 < total) { pageNumber++; edit = undefined; void loadPage(); }
  if (action === 'refresh') void loadPage();
  if (action === 'archive') {
    const item = records.find(x => x.id === target.dataset.id)!; setBusy(true);
    try {
      const path = `${modules[page].path}/${item.id}`;
      const preview = await request<{version:number;canArchive:boolean;blockerCode:string|null}>(`${path}/archive-preview?version=${item.version}`);
      if (!preview.canArchive) throw new ApiError(preview.blockerCode ?? 'MASTER_IN_USE',409);
      if (!confirm(`${item.code} · ${item.name}\n${t('archiveConfirm')}`)) return;
      await request(`${path}?version=${preview.version}`,'DELETE'); edit = undefined; notice = 'saved'; await loadPage();
    }
    catch (value) { showError(value); } finally { setBusy(false); }
  }
  if (action === 'logout') {
    setBusy(true);
    try { await request('/api/auth/logout','POST'); resetDemo(); me = null; choosingBranch = false; setBranch(''); edit = undefined; error = ''; notice = ''; render(); }
    catch (value) { showError(value); } finally { setBusy(false); }
  }
});
document.addEventListener('keydown', event => { if (event.key === 'Enter' && (event.target as HTMLElement).id === 'approver-search') { event.preventDefault(); root.querySelector<HTMLButtonElement>('[data-action=approver-search]')?.click(); }  if (event.key === 'Escape') { const menu = document.querySelector<HTMLButtonElement>('#menu'); if (menu?.getAttribute('aria-expanded') === 'true') { document.querySelector('#navigation')?.classList.add('hidden'); menu.setAttribute('aria-expanded','false'); menu.focus(); } } });
root.addEventListener('submit', async event => {
  event.preventDefault(); if (busy) return;
  const form = event.target as HTMLFormElement; const data = new FormData(form); const values = Object.fromEntries(data) as Record<string,string>;
  if(form.id==='pos-search-form')return;
  error = ''; document.querySelector<HTMLElement>('#error')!.hidden = true; const popupError=root.querySelector<HTMLElement>('[data-crud-error]'); if(popupError)popupError.hidden=true; setBusy(true);
  try {
    if (await discountSandboxSubmit(form,data,records as MasterRecord[])) { notice='saved';render(); }
    else if (await submitCount(form,data)) { notice='saved';render(); }
    else if (await intakeSubmit(form,data,page)) { notice='saved';render(); }
    else if (await managementSubmit(form,data)) { notice='saved';await loadMe();await loadPage(); }
    else if (form.id === 'setup') { await request('/api/auth/setup','POST',values); setup = false; setupAvailable = false; notice = 'setupDone'; render(); }
    else if (form.id === 'login') {
      await request('/api/auth/login','POST',{companyCode:values.companyCode,userName:values.userName,password:values.password});
      const remember = data.has('remember'); savePreferences({remember,userName:remember ? values.userName : '',companyCode:remember ? values.companyCode : ''});
      notice = ''; await loadMe(); page = me!.mustChangePassword ? 'changePassword' : 'overview';
      choosingBranch = !me!.mustChangePassword && me!.branches.length > 1;
      if (choosingBranch) render(); else await loadPage();
    } else if (form.id === 'branch-choice') {
      if (!me?.branches.some(branch => branch.id === values.selectedBranch)) throw new ApiError('SCOPE_FORBIDDEN');
      setBranch(values.selectedBranch); choosingBranch = false; await loadPage();
    }
    else if (form.id === 'password-form') { await request('/api/auth/change-password','POST',values); resetDemo(); me = null; setBranch(''); notice = 'passwordChanged'; render(); }
    else if (form.id === 'search') { search = values.search; edit = undefined; pageNumber = 1; await loadPage(); }
    else if (form.id === 'master-form') {
      const item = edit as MasterRecord | null; const input: Record<string, unknown> = { ...values, version: item?.version ?? 0 };
      for (const f of modules[page].fields) { if(f.integer)input[f.key]=Number(values[f.key]); if((f.reference||f.type==='date')&&f.optional&&values[f.key]==='')input[f.key]=null; if(f.type==='datetime-local')input[f.key]=new Date(values[f.key]+':00+07:00').toISOString(); }
      await request(modules[page].path + (item ? `/${item.id}` : ''), item ? 'PUT' : 'POST', input);
      edit = undefined; notice = 'saved'; await loadPage();
    } else if (form.id === 'service-form') {
      const item = edit as Service | null;
      await request('/api/service/catalog'+(item ? `/${item.id}` : ''),item ? 'PUT' : 'POST',{...values,standardHours:values.standardHours === '' ? null : values.standardHours,enabled:data.has('enabled'),version:item?.version ?? 0});
      edit=undefined;notice='saved';await loadPage();
    } else if (form.id === 'price-simulation-form' && priceService) {
      await simulatePrice(form,data,priceService,t,esc);
    } else if (form.id === 'service-price-form' && priceService) {
      const result=await request<{serviceVersion:number}>(`/api/service/catalog/${priceService.id}/prices`,'POST',{amount:values.amount,currency:values.currency,effectiveFrom:values.effectiveFrom+':00+07:00',effectiveTo:values.effectiveTo ? values.effectiveTo+':00+07:00' : null,reason:values.reason,version:priceService.version});
      priceService.version=result.serviceVersion;pageNumber=1;notice='saved';await loadPage();
    } else if (form.id === 'customer-form') {
      const item = edit as Customer | null;
      const result = await request<{possibleDuplicate:boolean}>('/api/crm/customers' + (item ? `/${item.id}` : ''),item ? 'PUT' : 'POST',{...values,active:data.has('active'),version:item?.version ?? 0});
      edit = undefined; notice = result.possibleDuplicate ? 'customerDuplicateSaved' : 'saved'; await loadPage();
    } else if (form.id === 'user-form') {
      const item = edit as UserRecord | null;
      const input = { userName: values.userName, displayName: values.displayName, initialPassword: values.initialPassword, isCompanyAdmin: data.has('isCompanyAdmin'), disabled: data.has('disabled'), version: item?.version,
        memberships: me!.branches.filter(b => values[`membership-${b.id}`]).map(b => ({branchId:b.id,role:values[`membership-${b.id}`]})) };
      const { disabled: unusedDisabled, version: unusedVersion, ...createInput } = input;
      await request('/api/company/users' + (item ? `/${item.id}` : ''), item ? 'PUT' : 'POST', item ? input : createInput);
      edit = undefined; notice = 'saved'; if (item?.id === me!.id) { resetDemo(); me = null; setBranch(''); notice = 'SESSION_EXPIRED'; render(); } else await loadPage();
    } else if (form.id === 'branch-form') { await request('/api/company/branches','POST',{code:values.branchCode,name:values.branchName}); notice = 'saved'; await loadMe(); await loadPage(); }
  } catch (value) { showError(value); } finally { setBusy(false); }
});
/** Initialize the browser application and attach event handlers. */
async function start() {
  render();
  try { setupAvailable = (await request<{required:boolean}>('/api/auth/setup-status')).required; if (!setupAvailable) { try { await loadMe(); } catch (value) { if (!(value instanceof ApiError && value.status === 401)) throw value; } } }
  catch (value) { error = value instanceof ApiError ? t(value.code) : t('NETWORK_ERROR'); }
  loading = false; render(); if (me) await loadPage();
}
void start();










