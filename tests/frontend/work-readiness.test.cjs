// File role: Work-stage readiness and blocker rendering assertions.
const assert=require('node:assert/strict');const fs=require('node:fs');const vm=require('node:vm');const {stripTypeScriptTypes}=require('node:module');
const exported={};
vm.runInNewContext(stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/work-readiness.ts','utf8')).replaceAll('export ','')+'\nObject.assign(exports,{readinessContent,readinessMessages});',{exports:exported});
const {readinessContent,readinessMessages}=exported;
assert.deepEqual(Object.keys(readinessMessages.th).sort(),Object.keys(readinessMessages.en).sort());
const backend=fs.readFileSync('src/GarageX.Api/Modules/WorkOrders/WorkReadiness.cs','utf8');
for(const [,code] of backend.matchAll(/new\("(WO_\w+)"/g))for(const lang of ['th','en'])assert.ok(readinessMessages[lang][code],code+' '+lang);
const value={orderVersion:6,estimateRevision:3,estimateLineCount:2,evidenceSelectedLineCount:1,stages:[{code:'Acceptance',preparation:'EvidenceRecorded',requirements:[{code:'WO_PARTIAL_SCOPE_REVIEW',kind:'Dependency',owner:'<script>'}]},{code:'InternalApproval',preparation:'Unavailable',requirements:[{code:'WO_START_AUTHORIZATION_ENGINE',kind:'Implementation',owner:'WorkOrders'}]}]};
for(const lang of ['th','en']){
 const html=readinessContent(value,k=>readinessMessages[lang][k]??k,v=>String(v).replaceAll('<','&lt;'));
 assert.ok(html.includes('&lt;script>'));assert.ok(!html.includes('<script>'));assert.ok(html.includes(readinessMessages[lang].woEvidenceRecorded));assert.ok(html.includes(readinessMessages[lang].woKindImplementation));assert.ok(html.includes('1 / 2'));assert.ok(html.includes(readinessMessages[lang].woStageInternalApproval));assert.ok(!html.includes('<button'));assert.ok(!html.includes('undefined'));
}
console.log('Work readiness UI: bilingual coverage, pending evidence, implementation gaps, escaping, no transition buttons.');
