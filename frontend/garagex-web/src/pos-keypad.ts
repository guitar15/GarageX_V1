/** File role: Synthetic POS keypad and return simulation; no live payment or stock mutation. */
export type PosLanguage='th'|'en';
type Product={sku:string;name:[string,string];price:number;stock:number};
type SaleLine={sku:string;name:[string,string];price:number;quantity:number};
type Sale={code:string;lines:SaleLine[];total:number;tender:'Cash'|'Transfer'|'Card';paid:number;originalPaid:number;change:number};
const initialProducts:Product[]=[
  {sku:'ST-001',name:['ไส้กรองเครื่อง SW-30','Engine oil filter SW-30'],price:45000,stock:12},
  {sku:'BR-001',name:['ผ้าเบรกหน้า','Front brake pads'],price:125000,stock:5},
  {sku:'LT-001',name:['หลอดไฟหน้า H4','Headlamp bulb H4'],price:30000,stock:9},
  {sku:'WB-001',name:['ใบปัดน้ำฝน','Wiper blade'],price:18000,stock:14}
];
let products:Product[]=[],cart:Record<string,number>={},sale:Sale|null=null,returned:Record<string,number>={},quarantined=0,pendingRefund=0,refunded=0,notice='',saleSequence=0;
let tender:'Cash'|'Transfer'|'Card'='Cash';
/** Format integer satang as a two-decimal display amount. */
const amount=(n:number)=>new Intl.NumberFormat('th-TH',{minimumFractionDigits:2,maximumFractionDigits:2}).format(n/100);
/** Parse entered cash exactly to satang, rejecting extra decimal places. */
const cashToCents=(raw:string)=>/^\d{1,12}(?:\.\d{1,2})?$/.test(raw.trim())?Number(raw.split('.')[0])*100+Number((raw.split('.')[1]??'').padEnd(2,'0')):NaN;
/** Sum the current sample cart in integer satang. */
const sum=()=>Object.entries(cart).reduce((n,[sku,q])=>n+products.find(p=>p.sku===sku)!.price*q,0);
/** Reset the in-memory POS cart, sample stock and return state. */
export function resetPos(){products=initialProducts.map(p=>({...p}));cart={};sale=null;returned={};quarantined=0;pendingRefund=0;refunded=0;notice='';saleSequence=0;tender='Cash';}
resetPos();
/** Apply a synthetic cart, payment, sale or return action. */
export function posAction(action:string,sku='',value=''){
 notice='';
 if(action==='add'){
  const p=products.find(x=>x.sku===sku);if(!p||p.stock-(cart[sku]??0)<1){notice='POS_STOCK_LIMIT';return;}
  cart[sku]=(cart[sku]??0)+1;
 }else if(action==='remove'){
  if((cart[sku]??0)<=1)delete cart[sku];else cart[sku]--;
 }else if(action==='tender'){
  if(value==='Cash'||value==='Transfer'||value==='Card')tender=value;
 }else if(action==='checkout'){
  const total=sum(),paid=tender==='Cash'?cashToCents(value):total;
  if(!total){notice='POS_CART_EMPTY';return;}if(!Number.isSafeInteger(paid)||paid<total){notice='POS_PAYMENT_SHORT';return;}
  const lines=Object.entries(cart).map(([id,q])=>{const p=products.find(x=>x.sku===id)!;return{sku:p.sku,name:p.name,price:p.price,quantity:q};});
  for(const line of lines)products.find(p=>p.sku===line.sku)!.stock-=line.quantity;
  sale={code:`DEMO-${String(++saleSequence).padStart(3,'0')}`,lines,total,tender,paid,originalPaid:paid,change:paid-total};cart={};returned={};quarantined=0;pendingRefund=0;refunded=0;notice='POS_SALE_SIMULATED';
 }else if(action==='inspect-return'){
  if(pendingRefund){notice='POS_REFUND_PENDING';return;}
  const line=sale?.lines.find(x=>x.sku===sku),quantity=Number(value);
  if(!line||!Number.isSafeInteger(quantity)||quantity<1||(returned[sku]??0)+quantity>line.quantity){notice='POS_RETURN_LIMIT';return;}
  const refund=line.price*quantity;if(refunded+pendingRefund+refund>sale!.originalPaid){notice='POS_REFUND_LIMIT';return;}
  returned[sku]=(returned[sku]??0)+quantity;quarantined+=quantity;pendingRefund=refund;notice='POS_RETURN_QUARANTINED';
 }else if(action==='confirm-refund'){
  if(!sale||!pendingRefund){notice='POS_REFUND_NONE';return;}
  refunded+=pendingRefund;sale.paid-=pendingRefund;pendingRefund=0;notice='POS_REFUND_SIMULATED';
 }
}
/** Render the localized sample POS keypad and transaction summary. */
export function posContent(language:PosLanguage,esc:(s:unknown)=>string){
 const th=language==='th',tr=(a:string,b:string)=>th?a:b;
 const money=(n:number)=>amount(n)+' THB';
 const catalog=products.filter(p=>p.stock>(cart[p.sku]??0)).map(p=>`<article class="pos-product" data-search="${esc(`${p.sku} ${p.name[0]} ${p.name[1]}`).toLowerCase()}"><div><strong>${esc(p.name[th?0:1])}</strong><small>${esc(p.sku)} · ${tr('คงเหลือตัวอย่าง','Sample on-hand')} ${p.stock}</small></div><b>${money(p.price)}</b><button type="button" class="primary" data-pos="add" data-sku="${p.sku}">${tr('เพิ่ม','Add')}</button></article>`).join('');
 const items=Object.entries(cart).map(([sku,q])=>{const p=products.find(x=>x.sku===sku)!;return`<tr><td>${esc(p.name[th?0:1])}<small>${esc(sku)}</small></td><td>${money(p.price)}</td><td class="pos-qty"><button type="button" data-pos="remove" data-sku="${sku}" aria-label="${tr('ลดจำนวน','Decrease quantity')}">−</button><b>${q}</b><button type="button" data-pos="add" data-sku="${sku}" aria-label="${tr('เพิ่มจำนวน','Increase quantity')}">+</button></td><td>${money(p.price*q)}</td></tr>`;}).join('');
 const returnLines=sale?.lines.map(line=>{const left=line.quantity-(returned[line.sku]??0);return`<option value="${line.sku}" ${left<1?'disabled':''}>${esc(line.name[th?0:1])} · ${esc(line.sku)} (${left})</option>`;}).join('')??'';
 const messages:Record<string,[string,string]>={POS_STOCK_LIMIT:['จำนวนเกินสต็อกตัวอย่างที่เหลือ','Quantity exceeds sample stock'],POS_CART_EMPTY:['เพิ่มสินค้าในตะกร้าก่อน','Add an item to the cart first'],POS_PAYMENT_SHORT:['ยอดรับชำระไม่ครบ','Payment amount is short'],POS_SALE_SIMULATED:['จำลองการขายแล้ว ลดเฉพาะสต็อกในหน้าทดสอบ','Sample sale completed; only this screen’s sample stock changed'],POS_RETURN_LIMIT:['จำนวนคืนเกินที่ขายหรือไม่ถูกต้อง','Return quantity exceeds sold amount or is invalid'],POS_REFUND_LIMIT:['ยอดคืนเกินยอดรับชำระที่คืนได้','Refund exceeds remaining paid amount'],POS_RETURN_QUARANTINED:['รับคืนและกักกันในตัวอย่าง ยังไม่เพิ่มกลับสต็อกพร้อมขาย','Sample return quarantined; not added to sellable stock'],POS_REFUND_NONE:['ไม่มีรายการคืนเงินที่รอยืนยัน','No pending refund to confirm'],POS_REFUND_PENDING:['ยืนยันหรือยกเลิกรายการคืนเงินที่ค้างก่อนเริ่มบิลใหม่','Resolve the pending refund before starting a new sale'],POS_REFUND_SIMULATED:['จำลองคืนเงินสำเร็จ ลดเงินรับตัวอย่างครั้งเดียว','Sample refund confirmed once']};
 return `<div class="pos-demo"><div class="pos-demo-banner"><strong>${tr('หน้าคีย์ POS · ข้อมูลตัวอย่าง','POS keyboard · Sample data')}</strong><span>${tr('ไม่บันทึก API · ไม่เปลี่ยนยอดเงินจริงหรือสต็อกจริง','No API writes · real balances and inventory are unchanged')}</span></div><div class="pos-grid"><section class="card pos-catalog"><div class="pos-section-title"><div><h2>${tr('ค้นหา / เลือกสินค้า','Find / select items')}</h2><p>${tr('พิมพ์รหัสสินค้า หรือใช้เครื่องสแกนที่พิมพ์รหัส','Type an SKU or use a keyboard-emulating scanner')}</p></div><label class="pos-search"><span class="sr-only">${tr('ค้นหาสินค้า','Search products')}</span><input id="pos-search" placeholder="${tr('รหัสหรือชื่อสินค้า','SKU or item name')}" autocomplete="off"></label></div><div class="pos-products">${catalog||`<p class="empty">${tr('ไม่พบสินค้าตัวอย่างที่พร้อมขาย','No sample items available')}</p>`}</div></section><section class="card pos-cart"><h2>${tr('รายการขาย','Current sale')}</h2><div class="pos-customer"><label>${tr('ลูกค้า','Customer')}<select><option>${tr('ลูกค้าทั่วไป','Walk-in customer')}</option><option>${tr('ลูกค้าตัวอย่าง · DEMO-CUST-01','Sample customer · DEMO-CUST-01')}</option></select></label><label>${tr('ประเภทรายการ','Sale type')}<select><option>${tr('ขายสินค้า','Retail sale')}</option><option disabled>${tr('รับชำระใบงาน (ต้องเชื่อม Billing)','Work Order settlement (Billing integration required)')}</option></select></label></div><div class="table-scroll"><table><thead><tr><th>${tr('สินค้า','Item')}</th><th>${tr('ราคา','Price')}</th><th>${tr('จำนวน','Qty')}</th><th>${tr('รวม','Line total')}</th></tr></thead><tbody>${items||`<tr><td colspan="4">${tr('ยังไม่มีสินค้า','No items yet')}</td></tr>`}</tbody></table></div><div class="pos-total"><span>${tr('ยอดตัวอย่างก่อนภาษี','Sample subtotal before tax')}</span><strong>${money(sum())}</strong><small>${tr('กฎภาษีจริงยังรอยืนยัน จึงไม่ออกใบกำกับภาษี','Tax policy is pending; no tax invoice is issued')}</small></div><div class="pos-payment"><label>${tr('ช่องทางชำระ (จำลอง)','Tender (simulated)')}<select id="pos-tender"><option value="Cash" ${tender==='Cash'?'selected':''}>${tr('เงินสด','Cash')}</option><option value="Transfer" ${tender==='Transfer'?'selected':''}>${tr('โอนเงิน','Transfer')}</option><option value="Card" ${tender==='Card'?'selected':''}>${tr('บัตร','Card')}</option></select></label><label>${tr('รับเงินสด','Cash received')}<input id="pos-paid" type="number" min="0" step="0.01" value="${(sum()/100).toFixed(2)}" inputmode="decimal"></label><button type="button" class="primary pos-checkout" data-pos="checkout">${tr('ชำระและจำลองขาย','Pay & simulate sale')}</button></div>${notice?`<p role="status" class="${notice==='POS_SALE_SIMULATED'||notice==='POS_RETURN_QUARANTINED'||notice==='POS_REFUND_SIMULATED'?'notice-box':'error-box'}">${esc(messages[notice]?.[th?0:1]??notice)}</p>`:''}</section></div>${sale?`<section class="card pos-sale-result"><div><h2>${tr('รายการขายตัวอย่าง','Sample sale')} ${esc(sale.code)}</h2><p>${tr('รับชำระ','Paid')}: ${money(sale.paid)} · ${tr('เงินทอน','Change')}: ${money(sale.change)}</p></div><div class="pos-return"><h3>${tr('คืนสินค้า','Return item')}</h3><p>${tr('ยืนยันรับคืนจะกักกันสินค้าและยังไม่คืนเงิน ต้องยืนยันการคืนเงินแยก','Accepting a return quarantines the item; refund confirmation is separate')}</p><div><select id="pos-return-sku">${returnLines}</select><input id="pos-return-qty" type="number" min="1" value="1" aria-label="${tr('จำนวนคืน','Return quantity')}"><button type="button" class="secondary" data-pos="inspect-return">${tr('ตรวจรับคืนและกักกัน','Inspect & quarantine')}</button>${pendingRefund?`<button type="button" class="primary" data-pos="confirm-refund">${tr('ยืนยันคืนเงินตัวอย่าง','Confirm sample refund')} ${money(pendingRefund)}</button>`:''}</div><small>${tr('คืนเงินสะสม','Refunded')}: ${money(refunded)} · ${tr('รอตรวจรับสต็อก','Quarantined qty')}: ${quarantined}</small></div></section>`:''}</div>`;
}

/** Offer printable samples only after a simulated checkout. */
export function posPrintControls(language:PosLanguage):string {
 if(!sale)return '';
 return `<div class="card flex gap-2"><button type="button" class="secondary" data-pos-print="bill">${language==='th'?'พิมพ์บิลตัวอย่าง':'Print sample bill'}</button><button type="button" class="secondary" data-pos-print="receipt">${language==='th'?'พิมพ์ใบเสร็จตัวอย่าง':'Print sample receipt'}</button></div>`;
}

/** Produce a print-only document from the completed in-memory sale. */
export function posPrintPreview(kind:'bill'|'receipt',language:PosLanguage,esc:(s:unknown)=>string):string {
 if(!sale)throw new Error('POS_SALE_REQUIRED');
 const th=language==='th',tr=(a:string,b:string)=>th?a:b;
 return `<article class="print-document"><header><strong>GarageX</strong><h1>${kind==='bill'?tr('บิลขายตัวอย่าง','Sample sale bill'):tr('ใบเสร็จตัวอย่าง','Sample receipt')}</h1><p class="print-warning">${tr('ตัวอย่างเท่านั้น · ไม่ใช่ใบเสร็จรับเงินจริงหรือใบกำกับภาษี','SAMPLE ONLY · Not a confirmed payment receipt or tax invoice')}</p></header><p>${tr('อ้างอิงการขายจำลอง','Simulation reference')}: ${esc(sale.code)}</p><table><thead><tr><th>${tr('สินค้า','Item')}</th><th>${tr('จำนวน','Qty')}</th><th>${tr('ราคา','Price')}</th><th>${tr('รวม','Total')}</th></tr></thead><tbody>${sale.lines.map(x=>`<tr><td>${esc(x.name[th?0:1])} · ${esc(x.sku)}</td><td>${x.quantity}</td><td>${amount(x.price)} THB</td><td>${amount(x.price*x.quantity)} THB</td></tr>`).join('')}</tbody></table><dl><dt>${tr('ยอดก่อนภาษีตัวอย่าง','Sample subtotal before tax')}</dt><dd>${amount(sale.total)} THB</dd>${kind==='receipt'?`<dt>${tr('ช่องทางจำลอง','Simulated tender')}</dt><dd>${esc(sale.tender)}</dd><dt>${tr('รับเงินจำลอง','Sample amount received')}</dt><dd>${amount(sale.originalPaid)} THB</dd><dt>${tr('เงินทอนจำลอง','Sample change')}</dt><dd>${amount(sale.change)} THB</dd><dt>${tr('คืนเงินจำลอง','Sample refunded')}</dt><dd>${amount(refunded)} THB</dd>`:''}</dl><p>${tr('ไม่คำนวณภาษีและไม่บันทึกธุรกรรมจริง','Tax is not calculated and no real transaction is recorded.')}</p></article>`;
}
