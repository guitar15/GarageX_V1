// File role: Master import template, preview and confirmation UI assertions.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const source=fs.readFileSync('frontend/garagex-web/src/master-import.ts','utf8').replace(/^import .*;\r?\n/m,'');
const context={exports:{},importRequest:async()=>[{key:'brands.v1',owner:'CRM',columns:['Code','Name'],permission:'brands.write',scope:'Company',mode:'AtomicBatch',maxRows:100}]};
vm.runInNewContext(stripTypeScriptTypes(source).replace(/export /g,'')+'\nexports.api={loadMasterImport,chooseImportFile,masterImportContent};',context);
const esc=value=>String(value??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
(async()=>{
 await context.exports.api.loadMasterImport();
 context.exports.api.chooseImportFile({name:'<img src=x onerror=alert(1)>.xlsx'});
 for(const language of ['th','en']){
  const html=context.exports.api.masterImportContent(language,esc,['brands.read','brands.write'],false);
  assert.match(html,/&lt;img src=x onerror=alert\(1\)&gt;/);
  assert.doesNotMatch(html,/<img|data-import="confirm"/);
  assert.match(html,language==='th'?/นำเข้าข้อมูลหลัก/:/Master data import/);
 }
 console.log('Master import screen: bilingual template, escaped filename, preview required before commit.');
})().catch(error=>{console.error(error);process.exitCode=1;});
