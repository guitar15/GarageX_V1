const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const base={available:true,version:4,actorId:'u',execution:{state:'Approved',policyReference:'<script>bad</script>',clearanceKind:'',outstanding:0,reviewedCost:null},tasks:[{id:'t',name:'<img onerror=x>',complete:false,revision:1,result:''}],assignments:[],intervals:[],parts:[],movements:[],balances:[],qc:[],qualityChecks:[],history:[],technicians:[{id:'e',name:'Sample tech',userId:'u'}],warranty:[],requests:[]};
let calls=[],fail=false;
const exported={};vm.runInNewContext(stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/work-execution.ts','utf8')).replace(/import \{request\} from '.\/api';/,"const {request}=require('./api');").replace(/import \{pickReference\} from '.\/reference-picker';/,"const {pickReference}=require('./reference-picker');").replaceAll('export ','')+'\nObject.assign(exports,{loadExecution,executionContent,executionClick,submitExecution});',{exports:exported,crypto:require('node:crypto').webcrypto,FormData,Date,require:name=>name==='./api'?{request:async(path,method,input)=>{if(method==='POST'){calls.push(input);if(fail)throw Error('network');return {};}return base;}}:{pickReference:async()=>null}});
(async()=>{
 await exported.loadExecution('o');
 const t=k=>k==='cancel'?'ยกเลิก':k;
 const viewer=exported.executionContent(t,[]);assert.ok(viewer.includes('&lt;script&gt;'));assert.ok(!viewer.includes('<script>'));assert.ok(!viewer.includes('data-intake="execution:Assign"'));
 const editor=exported.executionContent(t,['workorders.assign']);assert.ok(editor.includes('data-intake="execution:Assign"'));assert.ok(editor.includes('ข้อมูลทดสอบ'));assert.ok(!editor.includes('undefined'));
 await exported.executionClick('Assign','t','o',t);const form=exported.executionContent(t,['workorders.assign']);assert.ok(form.includes('<dialog'));assert.ok(form.includes('id="execution-command"'));assert.ok(form.includes('name="employeeId"'));
 const data=new FormData();data.set('reason','Sample');data.set('employeeId','e');data.set('from','2026-10-23T10:00');data.set('to','2026-10-23T11:00');data.set('flag','on');data.set('evidence','Skill/shift evidence');
 fail=true;await assert.rejects(exported.submitExecution(data,'o'));fail=false;await exported.submitExecution(data,'o');assert.equal(calls[0].requestId,calls[1].requestId);assert.equal(calls[1].targetId,'t');assert.equal(calls[1].version,4);assert.equal(calls[1].flag,true);assert.ok(calls[1].from.endsWith('Z'));
 const labels={};vm.runInNewContext(stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/work-execution-i18n.ts','utf8')).replaceAll('export ','')+'\nObject.assign(exports,{executionMessages});',{exports:labels});assert.deepEqual(Object.keys(labels.executionMessages.th).sort(),Object.keys(labels.executionMessages.en).sort());
 for(const path of ['src/GarageX.Api/Modules/WorkOrders/Execution/ExecutionService.cs','src/GarageX.Api/Modules/Inventory/WorkOrderTrialInventory.cs','src/GarageX.Api/Modules/HR/WorkOrderWorkforce.cs'])for(const [,code] of fs.readFileSync(path,'utf8').matchAll(/"(WO_[A-Z_]+)"/g))if(!['WO_RECEIVE_FIRST','WO_EVIDENCE_MISSING'].includes(code))assert.ok(labels.executionMessages.th[code],code);
 console.log('Work execution: escaped content, permission controls, popup, bilingual errors, retry identity, UTC input conversion passed.');
})().catch(error=>{console.error(error);process.exitCode=1;});


