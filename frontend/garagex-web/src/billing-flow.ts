/** File role: Localized rendering of financial-flow readiness and blockers. */
export type BillingReadinessResponse = {
  items: { workOrderId:string; workOrderCode:string; customerName:string; estimateRevision:number; currency:string; proposedNetAmount:string|null; blockers:string[] }[];
  total:number;
  flow:{code:string;owner:string;blockers:string[]}[];
};

const stageLabels:Record<string,[string,string]> = {
  INVOICE:['ออกใบแจ้งหนี้','Invoice'], PAYMENT:['ยืนยันรับเงิน','Payment confirmation'],
  ALLOCATION_REFUND:['จัดสรร / คืนเงิน','Allocation / refund'], TAX_DOCUMENT:['เอกสารภาษี','Tax document'],
  POSTING_RECONCILIATION:['ลงบัญชี / กระทบยอด','Posting / reconciliation'], POS_FULFILLMENT:['ขายหน้าร้าน / ส่งมอบ','POS / fulfillment']
};
const blockerLabels:Record<string,[string,string]> = {
  COMMERCIAL_POLICY_NOT_PUBLISHED:['นโยบายการค้ายังไม่เผยแพร่','Commercial policy unpublished'],
  TAX_POLICY_NOT_PUBLISHED:['นโยบายภาษียังไม่เผยแพร่','Tax policy unpublished'],
  APPROVAL_AUTHORITY_UNCONFIRMED:['ยังไม่ยืนยันผู้อนุมัติ','Approval authority unconfirmed'],
  INVOICE_ISSUANCE_NOT_IMPLEMENTED:['ยังไม่มีการออกใบแจ้งหนี้จริง','Invoice issuance not implemented'],
  PAYMENT_CONFIRMATION_NOT_IMPLEMENTED:['ยังไม่มีการยืนยันรับเงินจริง','Payment confirmation not implemented'],
  PAYMENT_IDEMPOTENCY_NOT_IMPLEMENTED:['ยังไม่มีการกันรับเงินซ้ำ','Payment replay protection not implemented'],
  ALLOCATION_LEDGER_NOT_IMPLEMENTED:['ยังไม่มีบัญชีจัดสรรเงินรับ','Allocation ledger not implemented'],
  REFUND_RESERVATION_NOT_IMPLEMENTED:['ยังไม่มีการกันสิทธิคืนเงิน','Refund reservation not implemented'],
  TAX_POINT_RULE_NOT_CONFIRMED:['ยังไม่ยืนยันจุดเกิดภาษี','Tax point rule unconfirmed'],
  TAX_DOCUMENT_NOT_IMPLEMENTED:['ยังไม่มีเอกสารภาษีจริง','Tax document issuance not implemented'],
  POSTING_MAPPING_NOT_CONFIRMED:['ยังไม่ยืนยันผังลงบัญชี','Posting mapping unconfirmed'],
  JOURNAL_RECONCILIATION_NOT_IMPLEMENTED:['ยังไม่มีการลงบัญชีและกระทบยอดจริง','Journal and reconciliation not implemented'],
  STOCK_ISSUE_NOT_IMPLEMENTED:['ยังไม่มีการตัดสต็อกจริง','Stock issue not implemented'],
  POS_PAYMENT_RECOVERY_NOT_IMPLEMENTED:['ยังไม่มีการกู้รายการรับเงินที่ค้าง','POS payment recovery not implemented']
};

/** Render localized financial-flow readiness without mutation controls. */
export function billingFlowContent(data:BillingReadinessResponse|null, language:'th'|'en', esc:(value:unknown)=>string, loading:boolean):string {
  const th=language==='th', label=(entry:[string,string]|undefined,fallback:string)=>entry?.[th?0:1]??fallback;
  const blockers=(codes:string[])=>codes.map(code=>label(blockerLabels[code],code)).join(' · ');
  return `<section class="card"><h2 class="text-lg font-bold">${th?'ความพร้อม Billing / Tax / Accounting / POS':'Billing / Tax / Accounting / POS readiness'}</h2><p class="mt-2 text-sm text-muted">${th?'อ่านสถานะจากระบบเท่านั้น ยอดเสนอไม่ใช่ลูกหนี้หรือเงินรับจริง':'Read-only system status. Proposed amounts are not receivables or confirmed payments.'}</p></section>
  <section class="card"><h3>${th?'ขั้นตอนและสิ่งที่ยังขาด':'Flow stages and missing requirements'}</h3>${loading?'<p role="status">…</p>':`<div class="table-scroll"><table><thead><tr><th>${th?'ขั้นตอน':'Stage'}</th><th>${th?'เจ้าของ':'Owner'}</th><th>${th?'สถานะ':'Status'}</th><th>${th?'สิ่งที่ต้องทำ':'Blockers'}</th></tr></thead><tbody>${(data?.flow??[]).map(x=>`<tr><td>${esc(label(stageLabels[x.code],x.code))}</td><td>${esc(x.owner)}</td><td><span class="badge">${th?'ยังไม่พร้อม':'Blocked'}</span></td><td>${esc(blockers(x.blockers))}</td></tr>`).join('')}</tbody></table></div>`}</section>
  <section class="card"><h3>${th?'ใบเสนอราคาที่ลูกค้ายอมรับ':'Customer-accepted estimates'}</h3>${loading?'<p role="status">…</p>':!data?.items.length?`<p class="empty">${th?'ยังไม่มีรายการ':'No candidates found'}</p>`:`<div class="table-scroll"><table><thead><tr><th>${th?'ใบสั่งซ่อม':'Work order'}</th><th>${th?'ลูกค้า':'Customer'}</th><th>${th?'รุ่น':'Revision'}</th><th>${th?'ยอดเสนอ':'Proposed amount'}</th><th>${th?'เหตุผลที่ยังออกบิลไม่ได้':'Issue blockers'}</th><th>${th?'พิมพ์':'Print'}</th></tr></thead><tbody>${data.items.map(x=>`<tr><td>${esc(x.workOrderCode)}</td><td>${esc(x.customerName)}</td><td>${x.estimateRevision}</td><td>${x.proposedNetAmount?esc(x.proposedNetAmount)+' '+esc(x.currency):'—'}</td><td>${esc(blockers(x.blockers))}</td><td>${x.proposedNetAmount?`<button type="button" class="secondary" data-billing-print="${esc(x.workOrderId)}">${th?'พิมพ์ตัวอย่างยอดเสนอ':'Print proposed preview'}</button>`:'—'}</td></tr>`).join('')}</tbody></table></div>`}</section>`;
}

/** Print a proposal preview only; no issued invoice or receipt exists yet. */
export function billingPrintPreview(item:BillingReadinessResponse['items'][number],language:'th'|'en',esc:(value:unknown)=>string):string {
  if(!item.proposedNetAmount)throw new Error('PROPOSED_AMOUNT_MISSING');
  const th=language==='th';
  return `<article class="print-document"><header><strong>GarageX</strong><h1>${th?'ตัวอย่างยอดเสนอสำหรับเตรียมบิล':'Proposed billing preview'}</h1><p class="print-warning">${th?'ตัวอย่างเท่านั้น · ไม่ใช่ใบแจ้งหนี้ ใบเสร็จ หรือใบกำกับภาษี':'SAMPLE ONLY · Not an invoice, receipt or tax invoice'}</p></header><dl><dt>${th?'ใบงานต้นทาง':'Source work order'}</dt><dd>${esc(item.workOrderCode)}</dd><dt>${th?'ลูกค้า':'Customer'}</dt><dd>${esc(item.customerName)}</dd><dt>${th?'รุ่นใบเสนอราคา':'Estimate revision'}</dt><dd>${esc(item.estimateRevision)}</dd><dt>${th?'ยอดเสนอ (ยังไม่ยืนยันภาษี)':'Proposed amount (tax unconfirmed)'}</dt><dd>${esc(item.proposedNetAmount)} ${esc(item.currency)}</dd></dl><p>${th?'ยังออกบิลไม่ได้: ต้องยืนยันนโยบายการค้า ภาษี และอำนาจอนุมัติก่อน':'Invoice issuance is blocked until commercial, tax and approval rules are confirmed.'}</p></article>`;
}
