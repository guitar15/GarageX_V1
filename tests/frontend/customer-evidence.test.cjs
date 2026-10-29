// File role: Customer acceptance evidence rendering and guard assertions.
const assert=require('node:assert/strict');const fs=require('node:fs');const vm=require('node:vm');const {stripTypeScriptTypes}=require('node:module');
const exportsForTest={};let payload;
const item={draft:{id:'estimate',revision:1,currency:'THB',reason:'Test'},lines:[{id:'line1',serviceId:'svc',code:'S',name:'Service',unit:'JOB',quantity:'1',proposedUnitPrice:'500'},{id:'line2',serviceId:'other',code:'T',name:'Unknown price',unit:'JOB',quantity:'1',proposedUnitPrice:null}],blockers:[],unroundedProposedSubtotal:null,evidence:null};
const request=async(path,method,data)=>{if(method==='POST'){payload=data;return {};}return{items:[item],total:1};};
const source=stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/estimates.ts','utf8')).replace("import {request} from './api';",'').replaceAll('export ','')+'\nObject.assign(exports,{loadEstimates,estimateContent,saveAcceptance});';
vm.runInNewContext(source,{exports:exportsForTest,request,crypto:require('node:crypto').webcrypto});
const esc=s=>String(s).replaceAll('<','&lt;');
(async()=>{
 await exportsForTest.loadEstimates('order');
 assert.ok(!exportsForTest.estimateContent([],false,k=>k,esc,false).includes('id="acceptance-evidence-form"'));
 const form=exportsForTest.estimateContent([],false,k=>k,esc,true);
 assert.ok(form.includes('name="acceptanceLine:line1"'));assert.ok(form.includes('value="line2" disabled'));assert.ok(form.includes('acceptancePending'));
 const data=new FormData();data.set('acceptanceLine:line1','line1');data.set('customerName','Customer');data.set('authorityReference','Reference');data.set('channel','Message');data.set('evidenceReference','Message 1');data.set('acceptedAt','2026-10-17T17:00:30');
 await exportsForTest.saveAcceptance('order',4,{dataset:{estimate:'estimate',acceptance:'evidence'}},data);
 assert.equal(payload.version,4);assert.equal(payload.lineIds.length,1);assert.equal(payload.lineIds[0],'line1');assert.equal(payload.acceptedAt,'2026-10-17T17:00:30+07:00');
 item.evidence={customerName:'<script>',authorityReference:'A',channel:'Message',evidenceReference:'<img>',acceptedUtc:'2026-10-17T10:00:30',recorderName:'Recorder',recordedUtc:'2026-10-17T10:01:00',selectedLineIds:'["line1"]'};
 await exportsForTest.loadEstimates('order');
 const saved=exportsForTest.estimateContent([],false,k=>k,esc,true);
 assert.ok(saved.includes('&lt;script>'));assert.ok(saved.includes('&lt;img>'));assert.ok(!saved.includes('id="acceptance-evidence-form"'));assert.ok(saved.includes('acceptanceRecorded'));assert.ok(saved.includes('id="acceptance-confirm-form"'));
 console.log('Customer evidence UI assertions passed: permission, selected lines, timezone, escaping and pending status.');
})().catch(e=>{console.error(e);process.exitCode=1;});
