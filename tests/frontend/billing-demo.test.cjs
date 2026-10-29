// File role: Synthetic billing arithmetic and payment-allocation assertions.
// Fixture arithmetic only; this is not an application/payment gateway test.
const assert=require('node:assert/strict'),fs=require('node:fs');
const f=JSON.parse(fs.readFileSync('docs/examples/billing-payment-tax.demo.json','utf8'));
const cents=s=>{assert.match(s,/^\d+\.\d{2}$/);return BigInt(s.replace('.',''));};
assert.equal(f.productionApproved,false);assert.equal(f.policy.taxRateIsArbitraryTestValue,true);
assert.notEqual(f.policy.refundRequester,f.policy.refundApprover);
let gross=cents(f.invoice.grossAmount),credit=0n,allocated=0n,received=0n,refunded=0n,reserved=0n;
assert.equal(cents(f.invoice.netAmount)+cents(f.invoice.taxAmount),gross);
assert.equal(cents(f.invoice.netAmount)*BigInt(f.policy.taxRatePercent)/100n,cents(f.invoice.taxAmount));
const receipts=new Map(),requests=new Map(),ids=new Set();
for(const s of f.steps){
 assert.ok(!ids.has(s.id));ids.add(s.id);const amount=cents(s.amount);assert.ok(amount>0n);
 if(s.type==='Receive'){assert.ok(!receipts.has(s.receiptId));receipts.set(s.receiptId,{free:amount,reserved:0n});received+=amount;}
 else if(s.type==='Allocate'){const r=receipts.get(s.receiptId);assert.ok(r);assert.ok(amount<=r.free-r.reserved);assert.ok(amount<=gross-credit-allocated);r.free-=amount;allocated+=amount;}
 else if(s.type==='CreditNote'){
  assert.equal(s.originalBillId,f.invoice.id);assert.equal(s.originalTaxDocumentId,f.invoice.taxDocument.id);
  assert.equal(cents(s.netAmount)+cents(s.taxAmount),amount);assert.equal(cents(s.netAmount)*BigInt(f.policy.taxRatePercent)/100n,cents(s.taxAmount));
  assert.ok(amount<=gross-credit-allocated,'this fixture has no allocation reversal');credit+=amount;
 }else if(s.type==='ReserveRefund'){
  const r=receipts.get(s.receiptId);assert.ok(r);assert.ok(amount<=r.free-r.reserved);r.reserved+=amount;reserved+=amount;requests.set(s.id,{receiptId:s.receiptId,amount});
 }else if(s.type==='ConfirmRefund'){
  const request=requests.get(s.requestId);assert.ok(request);assert.equal(request.receiptId,s.receiptId);assert.equal(request.amount,amount);assert.equal(s.simulatedSettlement,'Succeeded');
  const r=receipts.get(s.receiptId);assert.ok(amount<=r.reserved&&amount<=r.free);r.reserved-=amount;r.free-=amount;reserved-=amount;refunded+=amount;requests.delete(s.requestId);
 }else assert.fail('Unknown fixture event');
 const free=[...receipts.values()].reduce((sum,r)=>sum+r.free,0n);
 assert.equal(gross-credit-allocated,cents(s.expectedDue),s.id);assert.equal(free,cents(s.expectedUnallocated),s.id);assert.equal(reserved,cents(s.expectedRefundReserved),s.id);
 assert.equal(received-refunded,allocated+free,'cash conservation');
}
assert.equal(gross-credit,cents(f.expectedTotals.adjustedGross));assert.equal(allocated,cents(f.expectedTotals.allocated));assert.equal(received,cents(f.expectedTotals.received));assert.equal(refunded,cents(f.expectedTotals.refunded));assert.equal(received-refunded,cents(f.expectedTotals.netCashReceived));assert.equal(requests.size,0);
console.log('Billing demo fixture passed: exact minor-unit arithmetic, partial payments, allocations, credit note and separately confirmed refund. Not an application or tax compliance test.');
