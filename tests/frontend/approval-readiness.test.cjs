// File role: Approval-readiness labels, blockers and no-action UI assertions.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const src=fs.readFileSync('frontend/garagex-web/src/approval-readiness.ts','utf8');
const context={exports:{}};
vm.runInNewContext(stripTypeScriptTypes(src).replace(/export /g,'')+'\nexports.render=approvalReadinessContent;',context);
const esc=value=>String(value??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const data={total:1,items:[{code:'ROUTE',name:'<script>alert(1)</script>',operation:'Credit',version:1,selectedApproverAvailable:true,canSubmit:false,blockers:['AUTHORITY_NOT_CONFIRMED','APPROVAL_LIFECYCLE_NOT_IMPLEMENTED']}]};
for(const language of ['th','en']){
 const html=context.exports.render(data,language,esc,false);
 assert.match(html,/&lt;script&gt;/);
 assert.doesNotMatch(html,/<script>|data-(?:submit|approve|publish)=/);
 assert.match(html,language==='th'?/ยังไม่ยืนยันอำนาจอนุมัติจริง/:/Actual approval authority not confirmed/);
}
console.log('Approval readiness rendering passed: bilingual blockers, escaped route and no approval action.');
