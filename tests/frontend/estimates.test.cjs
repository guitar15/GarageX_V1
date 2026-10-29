// File role: Estimate draft rendering and input guard assertions.
const assert=require('node:assert/strict');
const {stripTypeScriptTypes}=require('node:module');
const fs=require('node:fs');const vm=require('node:vm');
const exportsForTest={};let payload;
const request=async(path,method,data)=>{if(method==='POST'){payload=data;return {};}return {items:[],total:0};};
const source=stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/estimates.ts','utf8')).replace("import {request} from './api';",'').replaceAll('export ','') + '\nObject.assign(exports,{estimateContent,saveEstimate});';
vm.runInNewContext(source,{exports:exportsForTest,request,crypto:require('node:crypto').webcrypto});
const esc=s=>String(s).replaceAll('<','&lt;');
const lines=[{serviceId:'svc',code:'S',name:'<script>'}];
const view=exportsForTest.estimateContent(lines,false,k=>k,esc);
assert.ok(!view.includes('id="estimate-form"'));assert.ok(view.includes('workFlowPending'));
const edit=exportsForTest.estimateContent(lines,true,k=>k,esc);
assert.ok(edit.includes('&lt;script>'));assert.ok(edit.includes('name="price:svc"'));assert.ok(!edit.includes('type="submit" disabled'));
const data=new FormData();data.set('currency','THB');data.set('reason','Draft');data.set('qty:svc','2.1234');data.set('price:svc','');
exportsForTest.saveEstimate('order',3,lines,data).then(()=>{assert.equal(payload.version,3);assert.equal(payload.lines[0].quantity,'2.1234');assert.equal(payload.lines[0].proposedUnitPrice,null);console.log('Estimate draft UI checks passed: permissions, escaping, exact input and missing price.');}).catch(e=>{console.error(e);process.exitCode=1;});
