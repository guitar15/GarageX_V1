/** File role: Localized rendering of approval-route blockers. */
export type ApprovalReadiness = {items:{code:string;name:string;operation:string;version:number;selectedApproverAvailable:boolean;canSubmit:boolean;blockers:string[]}[];total:number};

const reasons:Record<string,[string,string]> = {
  APPROVER_UNAVAILABLE:['ผู้ที่เลือกไม่พร้อมหรืออยู่นอกขอบเขตสาขา','Selected user unavailable or outside branch scope'],
  AUTHORITY_NOT_CONFIRMED:['ยังไม่ยืนยันอำนาจอนุมัติจริง','Actual approval authority not confirmed'],
  ROUTE_LIMITS_MISSING:['ยังไม่กำหนดวงเงิน ฐานคำนวณ และลำดับอนุมัติ','Amount basis, limits and approval sequence missing'],
  EFFECTIVE_VERSION_MISSING:['ยังไม่มีรุ่นนโยบายและช่วงวันมีผล','Effective-dated policy revision missing'],
  APPROVAL_LIFECYCLE_NOT_IMPLEMENTED:['ยังไม่มีขั้นส่ง ตรวจ อนุมัติ และเผยแพร่','Submit, review, approve and publish workflow not implemented'],
  POLICY_SNAPSHOT_NOT_IMPLEMENTED:['ยังไม่เก็บนโยบายที่ใช้กับธุรกรรม','Transaction policy snapshot not implemented']
};

/** Render localized approval-route readiness blockers. */
export function approvalReadinessContent(data:ApprovalReadiness|null,language:'th'|'en',esc:(value:unknown)=>string,loading:boolean):string {
  const th=language==='th', label=(key:string)=>reasons[key]?.[th?0:1]??key;
  return `<section class="card"><h2>${th?'ความพร้อมของสายอนุมัติ':'Approval route readiness'}</h2><p class="notice-box">${th?'รายการด้านล่างเป็นแบบร่างเท่านั้น การเลือกชื่อผู้อนุมัติไม่ให้สิทธิ์อนุมัติหรือเผยแพร่นโยบาย':'Routes below are drafts. Selecting a user does not grant approval or policy publishing authority.'}</p>${loading?'<p role="status">…</p>':!data?.items.length?`<p class="empty">${th?'ยังไม่มีสายอนุมัติแบบร่างในสาขานี้':'No draft approval routes in this branch'}</p>`:`<div class="table-scroll"><table><thead><tr><th>${th?'รหัส / ชื่อ':'Code / name'}</th><th>${th?'ประเภท':'Operation'}</th><th>${th?'ผู้ที่เลือก':'Selected user'}</th><th>${th?'เหตุที่ยังส่งอนุมัติไม่ได้':'Submission blockers'}</th></tr></thead><tbody>${data.items.map(x=>`<tr><td>${esc(x.code)} · ${esc(x.name)} <span class="badge">v${x.version}</span></td><td>${esc(x.operation)}</td><td>${x.selectedApproverAvailable?(th?'ยังใช้งาน':'Available'):(th?'ไม่พร้อม':'Unavailable')}</td><td>${esc(x.blockers.map(label).join(' · '))}</td></tr>`).join('')}</tbody></table></div>`}</section>`;
}
