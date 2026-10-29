// File role: Synthetic flow transition and reset assertions.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
const {stripTypeScriptTypes}=require('node:module');
const read=name=>fs.readFileSync('frontend/garagex-web/src/'+name+'.ts','utf8');
const exportsFor=(name,names,context={})=>{const source=stripTypeScriptTypes(read(name)).replace(/^import .*;\r?\n/gm,'').replace(/export /g,'');const box={...context,exports:{},Error};vm.runInNewContext(source+'\nObject.assign(exports,{'+names.join(',')+'});',box);return box.exports;};
const engine=exportsFor('demo-engine',['coreFlow','demoFlows','createRun','runStep','number']);
const {coreFlow,demoFlows,createRun,runStep}=engine;
for(const flow of demoFlows){let run=createRun(flow);const original=JSON.stringify(run);assert.throws(()=>runStep(flow,run,1,flow.steps[1].actor),/DEMO_SEQUENCE/);assert.throws(()=>runStep(flow,run,0,'WRONG'),/DEMO_ACTOR/);assert.equal(JSON.stringify(run),original);
for(const [i,step] of flow.steps.entries()){const before=JSON.stringify(run);const next=runStep(flow,run,i,step.actor);assert.equal(JSON.stringify(run),before);assert.throws(()=>runStep(flow,next,i,step.actor),/DEMO_SEQUENCE/);run=next;}
assert.equal(run.index,flow.steps.length);assert.equal(run.history.length,flow.steps.length);
if(flow.id==='core'){for(const [key,value] of Object.entries({stock:9,stockB:4,stockValue:288000,stockBValue:128000,payable:480000,cash:88000,allocated:88000,revenue:80000,tax:8000,jobCost:32000,loss:32000,debit:568000,creditTotal:568000,closed:true}))assert.equal(run.state[key],value,key);}
}
const ui=exportsFor('demo-workspace',['demoContent','demoAction','resetDemo'],{...engine,icon:()=>'<svg></svg>'});const esc=s=>String(s).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('"','&quot;');
let core=createRun(coreFlow);
for(const [i,step] of coreFlow.steps.entries()){
 if(step.id==='issue'){
  const invalid={...core,state:{...core.state,reserved:0}},before=JSON.stringify(invalid);
  assert.throws(()=>runStep(coreFlow,invalid,i,step.actor),/DEMO_PREREQUISITE/);assert.equal(JSON.stringify(invalid),before);
 }
 core=runStep(coreFlow,core,i,step.actor);
 if(step.id==='refund-unknown'){assert.equal(core.state.cash,100000);assert.equal(core.state.refundReserved,12000);assert.equal(core.state.refunded,0);}
 if(step.id==='count'){assert.equal(core.state.stock,10);assert.equal(core.state.variance,-1);}
 if(step.id==='supplier-return'){assert.equal(core.state.received,14);assert.equal(core.state.supplierClaim,36000);}
}
for(const flow of demoFlows){ui.resetDemo();for(const [i,step] of flow.steps.entries()){ui.demoAction('module',step.module);for(const lang of ['th','en'])assert.ok(!ui.demoContent(lang,esc).includes('undefined'));ui.demoAction('run','',String(i),step.actor);assert.match(ui.demoContent('en',esc),/Simulated action completed/);}}
ui.resetDemo();ui.demoAction('module','approvals');ui.demoAction('run','','0','WRONG');assert.match(ui.demoContent('en',esc),/Wrong scenario actor/);ui.demoAction('run','','1','APPROVER-DEMO');assert.match(ui.demoContent('en',esc),/Step blocked/);
for(const name of ['demo-engine','demo-workspace'])assert.doesNotMatch(read(name),/\bfetch\s*\(|localStorage|sessionStorage|from ['"]\.\/api/);
console.log(`PASS: ${demoFlows.length} demo flows, ${demoFlows.reduce((n,f)=>n+f.steps.length,0)} transitions, bilingual rendering, guards and isolated balances`);
