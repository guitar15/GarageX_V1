// File role: Synthetic accounting balances, journals and reconciliation assertions.
// Validates fictional journal fixtures against fictional source events, not a posting engine.
const assert=require('node:assert/strict'),fs=require('node:fs');
const read=name=>JSON.parse(fs.readFileSync('docs/examples/'+name,'utf8'));
const f=read('accounting-flow.demo.json'),billing=read(f.sourceFixture);
const money=s=>{assert.match(s,/^\d+\.\d{2}$/);return BigInt(s.replace('.',''));};
assert.equal(f.productionApproved,false);assert.equal(f.periodCloseExample.executed,false);
assert.notEqual(f.periodCloseExample.preparer,f.periodCloseExample.approver);
const sources=new Map([[billing.invoice.id,{amount:billing.invoice.grossAmount}],...billing.steps.map(s=>[s.id,s])]);
const balances=new Map(f.accounts.map(a=>[a.code,0n])),seen=new Set(),journalIds=new Set();
for(const j of f.journals){
 assert.ok(!seen.has(j.sourceId));seen.add(j.sourceId);assert.ok(!journalIds.has(j.id));journalIds.add(j.id);assert.equal(j.sourceRevision,1);
 assert.ok(sources.has(j.sourceId));assert.notEqual(sources.get(j.sourceId).type,'ReserveRefund');
 let debit=0n,credit=0n;
 for(const l of j.lines){
  assert.ok(balances.has(l.account));const d=money(l.debit),c=money(l.credit);assert.ok((d>0n&&c===0n)||(c>0n&&d===0n));
  debit+=d;credit+=c;balances.set(l.account,balances.get(l.account)+d-c);
 }
 assert.equal(debit,credit,j.id);assert.equal(debit,money(sources.get(j.sourceId).amount),j.sourceId);
}
for(const s of f.nonPostingSources){assert.ok(sources.has(s.sourceId));assert.ok(!seen.has(s.sourceId));seen.add(s.sourceId);}
assert.equal(seen.size,sources.size,'every example source classified');
assert.equal(f.expectedTrialBalance.length,balances.size);
let totalDebit=0n,totalCredit=0n;
for(const row of f.expectedTrialBalance){const d=money(row.debit),c=money(row.credit);assert.equal(balances.get(row.account),d-c,row.account);totalDebit+=d;totalCredit+=c;}
assert.equal(totalDebit,totalCredit);
assert.equal(balances.get('DEMO-CASH'),money(billing.expectedTotals.netCashReceived));
assert.equal(-balances.get('DEMO-REVENUE'),money(billing.expectedTotals.adjustedNet));
assert.equal(-balances.get('DEMO-TAX'),money(billing.expectedTotals.adjustedTax));
const r=f.reconciliation;assert.equal(r.evidenceIsSynthetic,true);
assert.equal(money(r.verifiedReceipts),money(billing.expectedTotals.received));assert.equal(money(r.confirmedRefunds),money(billing.expectedTotals.refunded));
assert.equal(money(r.openingCash)+money(r.verifiedReceipts)-money(r.confirmedRefunds)-money(r.syntheticClosingCashEvidence),money(r.expectedCashDifference));
assert.equal(balances.get('DEMO-CASH'),money(r.syntheticClosingCashEvidence));
assert.equal(balances.get('DEMO-AR'),money(r.expectedReceivable));assert.equal(-balances.get('DEMO-UNALLOCATED'),money(r.expectedUnallocated));assert.equal(-balances.get('DEMO-TAX'),money(r.expectedTaxControl));
console.log('Accounting demo fixtures passed: source coverage, balanced journals, trial balance and synthetic reconciliation. No ledger posting or period closure executed.');
