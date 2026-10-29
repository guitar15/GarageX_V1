// File role: Dashboard permission filtering and empty-data state assertions.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const {stripTypeScriptTypes} = require('node:module');
const root = path.resolve(__dirname, '../../frontend/garagex-web/src');
function load(name) {
 const exports = {};
 const source = stripTypeScriptTypes(fs.readFileSync(path.join(root, name + '.ts'), 'utf8')).replace(/import \{ icon, wordmark \} from '.\/design';/, 'const {icon, wordmark} = require();').replace(/export function (\w+)/g, 'exports.$1 = function $1');
 vm.runInNewContext(source, {exports, require:()=>load('design'), Intl, Date});
 return exports;
}
const {dashboard} = load('dashboard');
const escape = s=>s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
const en = dashboard('en',key=>key,escape,key=>key==='customers',true,false);
assert.equal((en.match(/class="stat-card"/g)||[]).length,4);
assert.ok(en.includes('data-page="customers"'));
assert.ok(!en.includes('data-page="workorders"'));
assert.ok(en.includes('Reporting data unavailable'));
assert.ok(en.includes('healthy'));
assert.ok(!en.includes('125,430'));
const th = dashboard('th',()=>'<unsafe>',escape,()=>false,false,true);
assert.ok(th.includes('ไม่มีเมนูตามสิทธิ์ปัจจุบัน'));
assert.ok(th.includes('&lt;unsafe&gt;'));
assert.ok(!th.includes('<unsafe>'));
assert.ok(!th.includes('data-page='));
console.log('Dashboard: permission-filtered actions, unavailable metrics, TH/EN, escaping and health states passed.');

