// File role: Synthetic purchasing receipt and return assertions.
// Checks fixture arithmetic and lineage only, not implemented application behavior.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const fixture=JSON.parse(fs.readFileSync('docs/examples/purchasing-flow.demo.json','utf8'));
assert.equal(fixture.productionApproved,false);
assert.equal(fixture.status,'DemoDraft');
assert.notEqual(fixture.policy.requester,fixture.policy.purchaseOrderApprover);
assert.equal(fixture.item.quantityScale,0);
for(const scenario of fixture.scenarios){
 const ordered=BigInt(scenario.approvedQuantity);
 let accepted=0n,replacementReturns=0n,closed=0n,stock=0n;
 const arrivals=new Map(),receipts=new Map(),claims=new Map(),ids=new Set();
 for(const step of scenario.steps){
  assert.ok(!ids.has(step.id),'unique source event');ids.add(step.id);
  const qty=BigInt(step.quantity);assert.ok(qty>0n);
  const outstanding=()=>ordered-accepted+replacementReturns-closed;
  if(step.type==='ArriveQuarantine')arrivals.set(step.id,qty);
  else if(step.type==='AcceptReceipt'){
   assert.ok(arrivals.has(step.arrivalId));assert.ok(qty<=arrivals.get(step.arrivalId));assert.ok(qty<=outstanding());
   arrivals.set(step.arrivalId,arrivals.get(step.arrivalId)-qty);
   if(step.replacementReturnId){assert.ok(claims.has(step.replacementReturnId));assert.ok(qty<=claims.get(step.replacementReturnId));claims.set(step.replacementReturnId,claims.get(step.replacementReturnId)-qty);}
   receipts.set(step.id,qty);accepted+=qty;stock+=qty;
  }else if(['DispatchReplacementReturn','DispatchCreditOnlyReturn'].includes(step.type)){
   assert.ok(receipts.has(step.receiptId));assert.ok(qty<=receipts.get(step.receiptId));assert.ok(qty<=stock);
   receipts.set(step.receiptId,receipts.get(step.receiptId)-qty);stock-=qty;
   if(step.type==='DispatchReplacementReturn'){replacementReturns+=qty;claims.set(step.id,qty);}
  }else if(step.type==='CloseOutstanding'){assert.ok(qty<=outstanding());closed+=qty;}
  else assert.fail('Unknown fixture event');
  assert.equal(outstanding().toString(),step.expectedOutstanding,step.id);
  assert.equal(stock.toString(),step.expectedOwnedUsableStock,step.id);
 }
 for(const qty of arrivals.values())assert.equal(qty,0n);
 for(const qty of claims.values())assert.equal(qty,0n);
}
console.log('Purchasing demo fixtures passed: partial receipts, quarantine, receipt-linked returns, replacement and short closure. This does not test application transactions.');
