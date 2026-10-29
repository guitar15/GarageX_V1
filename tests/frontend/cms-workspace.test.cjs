// File role: CMS draft links, permission gating and publication blockers.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const src=fs.readFileSync('frontend/garagex-web/src/cms-workspace.ts','utf8');
const context={exports:{}};
vm.runInNewContext(stripTypeScriptTypes(src).replace(/export /g,'')+'\nObject.assign(exports,{cmsWorkspace});',context);
const {cmsWorkspace}=context.exports,esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
let html=cmsWorkspace('th',esc,key=>key==='content',key=>key==='content');
assert.match(html,/จัดการเนื้อหาและโปรโมชัน/);assert.match(html,/data-page="content"/);assert.doesNotMatch(html,/data-page="promotions"/);assert.match(html,/Public delivery/);assert.match(html,/POS/);
html=cmsWorkspace('en',esc,()=>true,()=>false);assert.match(html,/CMS · Sample data \/ drafts/);assert.match(html,/data-page="promotions"/);assert.match(html,/View drafts/);assert.match(html,/quota use/);
html=cmsWorkspace('th',esc,()=>true,()=>false,{items:[{id:'1',code:'BANNER-1',name:'<ทดลอง>',version:2,contentKind:'Banner',channel:'Website',blockerCodes:['CMS_APPROVAL_PENDING','CMS_MEDIA_UNVERIFIED']}],total:1,page:1,pageSize:20,trialAvailable:true,notification:{status:'NotConfigured',blockerCodes:['NOTIFICATION_RECIPIENT_PENDING']}});
assert.match(html,/BANNER-1/);assert.match(html,/&lt;ทดลอง&gt;/);assert.doesNotMatch(html,/<ทดลอง>/);assert.match(html,/ยังไม่มีการอนุมัติ/);assert.match(html,/ยังไม่ได้ระบุผู้รับจริง/);
assert.match(html,/data-cms-trial="1"/);
html=cmsWorkspace('en',esc,()=>true,()=>false,null,{simulationOnly:true,id:'1',code:'BANNER-1',name:'Sample',version:2,steps:[{code:'NOTIFICATION',result:'Suppressed',detail:'<private>'}],published:false,sent:false});
assert.match(html,/No approval, publication or message delivery/);assert.match(html,/&lt;private&gt;/);assert.doesNotMatch(html,/<private>/);
console.log('CMS workspace passed: permission-filtered draft links, bilingual readiness blockers and no live publishing/redemption action.');
