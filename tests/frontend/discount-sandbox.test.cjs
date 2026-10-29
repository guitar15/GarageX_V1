// File role: Development-only policy workspace visibility, roles and escaping checks.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const {webcrypto}=require('node:crypto');
const source=stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/discount-policy-sandbox.ts','utf8')).replace(/^import .*\r?\n/gm,'').replaceAll('export ','');
const exported={};
vm.runInNewContext(source+'\nObject.assign(exports,{loadDiscountSandbox,discountSandboxContent,discountSandboxMessages});',{
 exports:exported,crypto:webcrypto,
 request:async()=>({simulationOnly:true,revisions:[{id:'r',policyCode:'TEST',policyName:'<script>',revision:1,version:2,status:'PendingApproval',discountType:'Percent',value:'10',currency:'THB',effectiveFromUtc:'2026-10-22T00:00:00Z',effectiveToUtc:'2026-10-23T00:00:00Z',submittedBy:'author',selectedApproverId:'approver',approvedBy:null}],snapshots:[]})
});
(async()=>{
 await exported.loadDiscountSandbox();
 const esc=v=>String(v??'').replaceAll('<','&lt;');
 const draft=[{id:'d',code:'TEST',name:'<script>',version:1}];
 const thai=exported.discountSandboxContent(draft,'th',esc,{id:'approver',isCompanyAdmin:false},['discounts.write','approvals.write']);
 const english=exported.discountSandboxContent(draft,'en',esc,{id:'reader',isCompanyAdmin:false},['discounts.read']);
 assert.ok(thai.includes('เฉพาะฐานข้อมูลพัฒนา'));
 assert.ok(thai.includes('data-policy="approve"'));
 assert.ok(!english.includes('data-policy="approve"'));
 assert.ok(!english.includes('discount-sandbox-submit'));
 assert.ok(english.includes('Development data only'));
 assert.ok(thai.includes('&lt;script>'));
 assert.ok(!thai.includes('<script>'));
 assert.deepEqual(Object.keys(exported.discountSandboxMessages.th).sort(),Object.keys(exported.discountSandboxMessages.en).sort());
 console.log('Discount sandbox UI: development-only copy, approval role, bilingual content and escaping passed.');
})().catch(error=>{console.error(error);process.exitCode=1;});
