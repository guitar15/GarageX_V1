// File role: Stock-count entry rendering and permission assertions.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');const {stripTypeScriptTypes}=require('node:module');const exported={};let payload;
const source=stripTypeScriptTypes(fs.readFileSync('frontend/garagex-web/src/stock-counts.ts','utf8')).replace("import {request} from './api';",'').replace("import {pickReference} from './reference-picker';",'').replaceAll('export ','')+'\nObject.assign(exports,{loadCounts,countContent,submitCount,countMessages});';
vm.runInNewContext(source,{exports:exported,crypto:require('node:crypto').webcrypto,request:async(path,method,data)=>{if(method==='POST')payload=data;return {items:[{itemCode:'X',itemName:'<script>',unitName:'Each',warehouseName:'WH',binName:'A',quantity:'0',reference:'REF',note:'<img>',countedUtc:'2026-10-18T10:00:00',recorderName:'Staff'}],total:1};}});
(async()=>{
 assert.deepEqual(Object.keys(exported.countMessages.th).sort(),Object.keys(exported.countMessages.en).sort());await exported.loadCounts();
 const esc=v=>String(v).replaceAll('<','&lt;');const html=exported.countContent(k=>k,esc,false);assert.ok(!html.includes('<form'));assert.ok(html.includes('&lt;script>'));assert.ok(html.includes('&lt;img>'));assert.ok(html.includes('countHelp'));
 assert.ok(exported.countContent(k=>k,esc,true).includes('id="stock-count-form"'));
 const data=new FormData();for(const [k,v] of Object.entries({WarehouseId:'warehouse',BinId:'bin',ItemId:'item',quantity:'123456789.1234',reference:'SHEET',note:'',countedAt:'2026-10-18T17:00:01'}))data.set(k,v);
 await exported.submitCount({id:'stock-count-form'},data);assert.equal(payload.quantity,'123456789.1234');assert.equal(payload.countedAt,'2026-10-18T17:00:01+07:00');assert.equal(payload.binId,'bin');console.log('Stock count UI: permission, escaping, exact quantity, timezone and bilingual keys passed.');
})().catch(e=>{console.error(e);process.exitCode=1;});
