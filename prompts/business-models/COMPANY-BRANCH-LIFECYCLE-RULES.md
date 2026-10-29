# GarageX — Company / Branch Lifecycle — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เพิ่มเปิด–ปิดสาขา ย้ายสมาชิก และจัดการเอกสารค้าง
Confirmed scope: ออกแบบ lifecycle สาขา membership migration และ outstanding-work handling
Proposed design: statuses, close gates, permissions, owner contracts และ API ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่ implementation ไม่ใช่การปิดสาขาหรือย้ายสมาชิกจริง

## 1. ขอบเขตและเจ้าของ

Company owns company/branch master, branch operational state, memberships และ closure case
Auth owns effective permissions/sessions; HR owns employer/employee assignment
โมเดลธุรกิจแต่ละตัว owns documents, source BranchId, balances และ settlement/correction flows
การย้ายสมาชิกไม่ใช่ย้ายบริษัทผู้จ้าง ไม่ใช่เปลี่ยนสาขาในเอกสารเก่า และไม่โอนสินทรัพย์/หนี้ข้ามบริษัท

การปิดบริษัททั้งนิติบุคคล การโอนธุรกิจข้ามบริษัท และ legal/tax deregistration ไม่รวมอัตโนมัติใน scope เปิด–ปิดสาขา
Company master ต้องอยู่ใน authorized active context สำหรับเปิดสาขา; policy lifecycle บริษัททั้งระบบเพิ่มเมื่อได้รับขอบเขต

## 2. ข้อมูลสาขาและสถานะที่เสนอ

BranchId/CompanyId/BranchCode/Name, contact/address/timezone ตาม purpose,
Status, EffectiveAtUtc, Revision, operational owner และ audit
BranchCode unique ภายในบริษัท รวมสาขาปิดแล้ว; ประวัติ/เลขเอกสารไม่ใช้ code ใหม่แทน identity เดิม

| สถานะ | งานใหม่ | เอกสารเดิมและประวัติ |
| --- | --- | --- |
| Draft | ไม่รับธุรกรรมจริง | เตรียมข้อมูลและ readiness |
| Active | ทำได้ตามสิทธิ์และ capability | ทำตาม workflow ปกติ |
| Closing | หยุดรับงานใหม่ | เฉพาะ completion/settlement/correction ที่ระบุใน closure plan |
| Closed | ไม่รับงานใหม่ | อ่านประวัติ; settlement/correction ที่ยังจำเป็นต้องผ่าน exception contract ที่อนุมัติเฉพาะรายการ |

Close case: Draft / Validating / Blocked / Ready / Completed ตามแบบเสนอ
case status แยกจาก branch state: ไม่ใช้ Ready ของ checklist แทน actual Closed

## 3. เปิดใช้งานและหยุดรับงาน

| Rule ID | กฎออกแบบ |
| --- | --- |
| BRANCH-001 | create/activate/change/close/reopen ต้อง operation permission และ Company/Branch scope ห้าม company ID จาก payload เพิ่มสิทธิ์ |
| BRANCH-002 | BranchId/CompanyId/BranchCode คง identity เดิม ไม่แก้ CompanyId เพื่อย้ายสาขาข้ามบริษัทหรือเปลี่ยน source ownership |
| BRANCH-003 | activate ตรวจข้อมูลขั้นต่ำ/ผู้รับผิดชอบ/memberships ที่จำเป็น และ capability readiness ของ Feature ที่ใช้จริง ไม่บังคับทุก roadmap module |
| BRANCH-004 | ระบุเวลา effective แบบ UTC พร้อม UI Asia/Bangkok ต้องบังคับ guard จาก effective state จริง ไม่รอ scheduler/UI cache เปลี่ยนก่อน |
| BRANCH-005 | เริ่ม Closing ต้องมีเหตุผล ผู้รับผิดชอบและแผนเอกสารค้าง หยุด new business creation ทุกช่องทางที่เกี่ยวข้อง แต่ไม่ auto-cancel เอกสารเดิม |
| BRANCH-006 | ทุก entry point รวม API/import/jobs/POS ต้องใช้ branch operation guard ตาม operation class ไม่ตรวจแค่หน้าจอเลือกสาขา |
| BRANCH-007 | new transaction confirmation แข่ง Closing/Closed ต้อง serialize/version-recheck guard ใน transaction ที่ commit ไม่อาศัย availability check ก่อนหน้า |
| BRANCH-008 | การปิดรับงานไม่เปลี่ยน account/session ทั้งระบบ ไม่ลบ membership history และไม่ปิดบริษัทอื่นของผู้ใช้ |
| BRANCH-009 | ไม่ hard-delete branch ที่มี history/sequence/documents; ห้าม reuse code/sequence เพื่อทำเอกสารใหม่ปนสาขาเดิม |

ก่อนอนุญาต operation ใน Closing ต้องจัดประเภทให้ชัด เช่น new sale vs refund ของ sale เดิม, new job vs complete existing job, new PO vs settle existing goods receipt
สิทธิ์ทำ correction ไม่ให้สิทธิ์สร้างงานใหม่ผ่านชื่อ action ที่ต่างกัน

## 4. ย้ายสมาชิกและความรับผิดชอบ

| Rule ID | กฎออกแบบ |
| --- | --- |
| BRANCH-010 | ย้ายสมาชิกใช้ effective-dated membership changes/operation record ไม่เขียนทับประวัติ; ต้องระบุ move vs add additional branch ต่างกัน |
| BRANCH-011 | ตรวจ source/target/company/user และสิทธิ์ผู้ดำเนินการต่อทั้งสองสาขา; target ต้องรับ membership ได้ตามสถานะ ไม่ใช้ inactive target เป็นค่า fallback |
| BRANCH-012 | grant ที่ target ต้องผ่าน explicit role/permission assignment ceiling ไม่คัด source privileges ทั้งชุดหรือเพิ่ม cross-company access เอง |
| BRANCH-013 | เมื่อ move มีผล ถอน source access ตาม policy และให้ target ตาม scope ที่อนุมัติ atomic กับ membership/audit/security revisions เท่าที่อยู่ DB เดียวกัน |
| BRANCH-014 | effective membership guards และ Auth revalidation ป้องกัน old JWT/client/menu/cache ใช้ source branch ต่อ ไม่ถือว่า clear UI cache เท่ากับ revoke |
| BRANCH-015 | open approvals/job assignments/shift responsibilities ต้องมอบหมายใหม่ผ่านเจ้าของโมเดล ไม่แค่เปลี่ยน member.BranchId แล้วถือว่าทุกงานย้ายสำเร็จ |
| BRANCH-016 | pending approval ตรวจผู้รับช่วง/authority/delegation expiry ปัจจุบัน ห้าม self-approval หรือ auto-approve เพราะผู้เดิมย้ายออก |
| BRANCH-017 | HR assignment/employee employer มี workflow ของ HR แยกจาก user membership; ย้ายสิทธิ์หน้าแอปไม่เปลี่ยน payroll/cost-bearing branch ย้อนหลัง |
| BRANCH-018 | membership move/retry/replay idempotent; concurrent revoke/add/close target ต้อง conflict หรือ serialize ไม่สร้าง grants ซ้ำหรือช่วง access ที่ไม่ได้อนุมัติ |

การเข้าดู source history หลังย้ายไม่ติดมาจาก “เคยเป็นสมาชิก” ต้องมี historical read/settlement assignment ที่อนุมัติจริง
ไม่สร้าง all-branch administrator bypass เพื่อให้ผู้รับช่วงจัดการเอกสารได้

## 5. เอกสารและยอดค้าง — closure checklist

| เรื่อง | เจ้าของ | วิธีจัดการในแผนปิด |
| --- | --- | --- |
| ใบเสนอราคา/ใบงาน/รถค้างส่งมอบ | WorkOrders/CRM | complete/cancel/ย้ายผู้รับผิดชอบผ่าน owner contract; คง original branch/party snapshots |
| งานช่าง กะ approvals และการพ้นสภาพ | HR/Auth | จัดผู้รับช่วง/แก้ effective assignment ตามสิทธิ์และบันทึกต้นทาง |
| สต็อก usable/quarantine/reserved | Inventory | กระทบยอดและโอน/คืน/จัดการตามอนุมัติ ไม่ตั้งยอดเป็นศูนย์เพื่อให้ checklist ผ่าน |
| โอนระหว่างทาง/ของรอตรวจ/ตรวจนับเปิด | Inventory | ติดตามรับ/คืน/claim/adjustment ตาม 58–59 และ close unresolved discrepancies |
| PO/GR/คืนผู้ขาย/claim | Purchasing | รับ/ยกเลิกค้าง/settle claims ตาม policy แยก physical receipt กับเครดิต/เจ้าหนี้ |
| เงินสด/กะ POS/บิลพัก/provider Pending-Unknown | POS/Billing | close/reconcile cash and payments; timeout ไม่เท่ากับเงินล้มเหลว ห้าม charge ใหม่เพื่อปิดยอด |
| ลูกหนี้ มัดจำ เจ้าหนี้ คืนเงินค้าง | Billing/Accounting | owner-confirmed settlement plan และ responsible scope ไม่ write-off/offset/ย้าย BranchId อัตโนมัติ |
| ภาษี/journal/period/posting backlog | Tax/Accounting | reconcile และ correction ตามงวด/กฎเดิม Branch closure ไม่ปิด accounting period เอง |
| warranty/customer-owned parts ค้างคืน | WorkOrders/Inventory | ระบุผู้รับผิดชอบ สถานที่/consent/chain of custody; ไม่ตัดกรรมสิทธิ์เพราะสาขาปิด |
| โปรโมชัน/บริการ/เนื้อหาสาขา | CMS/Service | stop new eligibility ตาม branch guard; historical promotion/price snapshots คงเดิม |
| background jobs/import queues/outbox | owner modules/Notifications | classify pending operations; new-work jobs ถูกบล็อก แต่ authorized recovery/delivery ต้องมีผู้รับผิดชอบ |

## 6. กฎ final close และงานหลังปิด

| Rule ID | กฎออกแบบ |
| --- | --- |
| BRANCH-019 | ตรวจค้างผ่าน owner-provided contracts และ freshness/revision ของผลตรวจ ไม่ให้ Company เขียน tables ของทุกโมเดลโดยตรง |
| BRANCH-020 | ทุกค้างมี disposition: resolved / blocking / approved ongoing obligation พร้อม owner/permission/evidence; query fail/unsupported module ที่เกี่ยวข้องเป็น Unknown/Blocked ไม่ถือว่าไม่มีค้าง |
| BRANCH-021 | checklist snapshot เป็นข้อมูลช่วย review final close ต้อง revalidate/serialize กับ mutation ที่เกี่ยวข้อง ไม่ให้ข้อมูล stale ทำให้ Close ผ่าน |
| BRANCH-022 | default final close blocked จนของ/งานที่ต้องจบหมด และ ongoing obligations มีแผนที่ผู้มีอำนาจรับรอง; ห้ามแสดงปิดสมบูรณ์จากแค่เปลี่ยน dropdown |
| BRANCH-023 | หนี้/ประกัน/refund ที่อาจต้องจัดการหลังปิดมี scope/owner/action/date limits ชัด ใช้ original documents และ source branch; financial amounts/ownership ไม่โอนเอง |
| BRANCH-024 | โอน stock ใช้ transfer documents ตาม 58, งาน/ทรัพย์สิน/หนี้ที่ย้ายมี owner transfer/assignment แยก branch master update |
| BRANCH-025 | ยืนยัน closure/audit/revision/idempotency ใน transaction ของ Company และใช้ outbox สำหรับ cross-module follow-up ไม่ถือว่า distributed workflows เสร็จ atomic ทั้งหมด |
| BRANCH-026 | ถ้ามีขั้นตอนตามหลังที่จำเป็นค้างอยู่ case ยังไม่ Completed; retry owner operations ต้อง source-unique ไม่ทำเงิน/stock/grants ซ้ำ |
| BRANCH-027 | Closed scope ยังอ่าน/ส่งออก history ได้เฉพาะผู้มีสิทธิ์ privacy/financial controls เดิมมีผล; ไม่เปิดข้อมูลสาขาปิดให้ทุก member ในบริษัท |
| BRANCH-028 | reopen ต้อง permission/reason/new readiness review และคง history/doc numbering ไม่คืน grants/stock/promotions/approvals เก่าทั้งหมดอัตโนมัติ |
| BRANCH-029 | การย้ายสมาชิกคนสุดท้ายหรือปิดสาขาต้องรักษาผู้รับผิดชอบ ongoing obligations และ recovery ownership ไม่เก็บ privileged account ถาวรโดยไม่มี policy |
| BRANCH-030 | branch lifecycle กับ financial period/tax registration/employment status เป็นคนละมิติ ห้ามใช้สถานะ Closed สรุปว่างวด/หนี้/ภาระทั้งหมดจบแล้ว |

cross-module closure ใช้ operation guards และ case coordination ตาม modular monolith; ต้องกำหนด lock/recheck protocol ของแต่ละ owner ก่อน implementation ไม่อ้างว่า HTTP checklist หลายโมเดลทำ final close atomic ได้เอง

## 7. UI, permissions และข้อมูลขั้นต่ำ — Proposed

หน้า “บริษัท/สาขา”: list/detail/activate/เริ่มปิด/reopen ตามสิทธิ์
หน้า “สมาชิกสาขา”: เลือกผู้ใช้ source/target, move/add, effective time, allowed target grants, impact preview
หน้า “ปิดสาขา”: owner checklist/status/count/reference links, blockers, assignments และ final confirmation
actions ที่ link ไปแต่ละโมเดลยังตรวจ API/permission ของเจ้าของจริง

Permissions ที่เสนอ: company.branches.read/create/update/activate/close/reopen,
company.memberships.manage, company.branch-closure.approve
reuse actual project codes; grants/approval thresholds ต้องกำหนดโดยผู้มีอำนาจ
close scope ไม่ได้สิทธิ์ refund/write-off/stock adjustment โดยอัตโนมัติ

Logical records:
Branch + Status/Revision/EffectiveAt; BranchMembership ที่มีช่วงมีผลตาม existing model;
BranchClosureCase, ClosureItem/owner evidence references, MembershipMoveOperation
reuse Auth memberships/audit/outbox ห้ามสร้าง grant source of truth อีกชุดใน closure module

## 8. API outline — Proposed

| Method / route | Action |
| --- | --- |
| GET/POST /api/v1/company/branches | scoped list/create |
| PUT /api/v1/company/branches/{id} | version-aware master update |
| POST /api/v1/company/branches/{id}/activate | readiness gate |
| POST /api/v1/company/branches/{id}/closure-cases | เริ่ม closing พร้อม effective time/reason |
| GET /api/v1/company/branches/{id}/closure-cases/{caseId} | authorized checklist/owner status |
| POST /api/v1/company/branches/{id}/closure-cases/{caseId}/validate | refresh/reconcile blockers; ไม่ใช่ final commit |
| POST /api/v1/company/branches/{id}/closure-cases/{caseId}/confirm | revalidate/version/idempotent final close |
| POST /api/v1/company/branches/{id}/reopen | authorized readiness review |
| POST /api/v1/company/membership-moves | source/target/user/effective/grants/reason/version |
| GET /api/v1/company/membership-moves/{id} | status/history ตาม scope |

cancel closure ก่อน final Closed เป็น workflow ที่ต้องกำหนดผลของงานที่จัดการไปแล้ว ห้าม rollback stock/financial transfers ด้วยการเปลี่ยนสถานะ branch
routes/validation/errors ต้องใช้ conventions จริงของ 39 ไม่มี endpoint ให้ arbitrary rewrite document BranchId

## 9. Dependencies

[Shared Core](00-shared-core.md) — 35/37/38/39/45
[Auth lifecycle](AUTHENTICATION-LIFECYCLE-RULES.md), [HR](HR-BUSINESS-RULES.md),
[WorkOrders](08-quotation-work-order.md), [Inventory](09-inventory.md) — 56/58/59/61,
[Purchasing](10-purchasing.md), [Billing](11-billing-payment.md), [POS](14-pos.md),
[Accounting](13-accounting.md), [Tax](12-tax.md), [Service](SERVICE-CATALOG-RULES.md),
[CMS](CMS-PROMOTION-RULES.md), [Menu](MENU-ACCESS-DESIGN.md),
[Notification](NOTIFICATION-I18N-DESIGN.md), [Reporting](20-dashboard-reporting.md)

อ่านเฉพาะ owners ที่มี outstanding Feature จริง; โมเดลที่ยังไม่ใช้เป็น Not Applicable พร้อมเหตุผล ไม่อ้างว่าข้อมูลหายคือไม่มีค้าง

## 10. Notification ไทย/อังกฤษ — Proposed templates

| Key | ไทย | English |
| --- | --- | --- |
| company.branch_closing | สาขานี้หยุดรับงานใหม่แล้ว — ดำเนินการได้เฉพาะรายการค้างตามสิทธิ์และแผนปิด | This branch has stopped accepting new work — Only authorized outstanding-work actions in the closure plan are allowed. |
| company.closure_blocked | ยังปิดสาขาไม่ได้ — มีรายการค้างหรือผลตรวจที่ยังไม่ยืนยัน กรุณาตรวจรายการที่คุณมีสิทธิ์ | Branch closure blocked — Outstanding items or unverified checks remain. Review the items you are authorized to access. |
| company.membership_move_pending | ตั้งเวลาย้ายสมาชิกแล้ว — สิทธิ์สาขาจะเปลี่ยนตามวันที่กำหนด | Membership move scheduled — Branch access will change at the effective time. |
| company.membership_moved | ย้ายสิทธิ์สาขาแล้ว — เลือกสาขาที่ได้รับอนุญาตใหม่ ประวัติเอกสารเดิมยังอยู่สาขาต้นทาง | Branch access moved — Select your newly authorized branch. Historical documents remain with their original branch. |
| company.branch_closed | ปิดสาขาแล้ว — ไม่รับงานใหม่ ภาระค้างที่อนุมัติให้ติดตามต่อยังต้องดำเนินการตามแผน | Branch closed — New work is disabled. Approved ongoing obligations must still be handled under the closure plan. |
| company.branch_reopened | เปิดสาขาอีกครั้งแล้ว — ตรวจสอบสมาชิกและบริการที่พร้อมใช้ก่อนเริ่มรายการใหม่ | Branch reopened — Check authorized memberships and available services before starting new transactions. |

ข้อความไม่แสดง balances/customer/employee data ใน previews; event สำเร็จต้องจาก committed state และ scope ปัจจุบัน

## 11. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario |
| --- | --- |
| BRANCH-AC01 | scoped unique code/readiness/unauthorized create-activate ถูกตรวจจริง |
| BRANCH-AC02 | Closing effective time ผ่านแล้ว UI/job/import/POS ไม่เริ่ม new work แม้ worker/cache เก่า |
| BRANCH-AC03 | confirm new sale/job แข่ง start closing/final close: guard serialize/recheck ไม่หลุด |
| BRANCH-AC04 | Closing completion/refund แยก new-work action และ owner permissions |
| BRANCH-AC05 | checklist owner query error/unknown/unsupported applicable feature บล็อก final close ไม่รายงาน zero |
| BRANCH-AC06 | final close stale checklist กับ new mutation: revalidate/conflict ไม่มี premature Completed |
| BRANCH-AC07 | stock/reservation/transit/custody discrepancy ไม่ถูก zero/drop เพื่อผ่าน close |
| BRANCH-AC08 | customer/financial/tax snapshots และ BranchId เดิมคงหลัง close/member move |
| BRANCH-AC09 | provider payment Unknown/partial/refund ค้างมี recovery owner ไม่ charge/offset ใหม่เอง |
| BRANCH-AC10 | approved ongoing obligation หลัง Closed ใช้ scope/action จำกัด ไม่เปิด new sale |
| BRANCH-AC11 | membership move vs add มี effective rights ต่างกันและ grant ceiling ที่ target |
| BRANCH-AC12 | concurrent move/revoke/target close/idempotent retry: grants/membership ไม่ซ้ำหรือข้าม scope |
| BRANCH-AC13 | old JWT/menu/client cache หลัง membership effective ไม่ใช้ source access ต่อ |
| BRANCH-AC14 | reassigned approval ไม่ self-approve/delegate หมดอายุ และไม่ auto-complete งานเดิม |
| BRANCH-AC15 | HR employer/cost-bearing branch ไม่ย้ายตาม membership โดยไร้ HR workflow |
| BRANCH-AC16 | cross-company IDs/last responsible member removal/history reads ตรวจ scope |
| BRANCH-AC17 | fault ก่อน commit และ follow-up retry: audit/outbox/state consistent ไม่มี stock/payment transfer ซ้ำ |
| BRANCH-AC18 | reopen/cancel closure ไม่ restore historical transfers/grants/promotions หรือ undo financial events เอง |
| BRANCH-AC19 | Closed ไม่เท่ากับ period closed/zero debt/tax deregistered; report แยก dimensions |
| BRANCH-AC20 | bilingual messages/accessibility/links ไม่เผยข้อมูลสาขาที่ไม่มีสิทธิ์ |

ใช้ pinned MariaDB/independent connections และ actual API guard tests ตาม Shared Core ไม่พิสูจน์จาก UI status อย่างเดียว

## 12. Decisions ก่อน implementation ที่เกี่ยวข้อง

- required branch readiness และ actual role grants/closure approvers
- effective state/time, operation classes ที่ allowed ใน Closing/Closed และ recheck/lock protocol
- blocking vs approved ongoing obligations, designated owner/scope/authority และ evidence
- move vs add membership/default target grants; session freshness/revocation latency
- assignment/delegation/HR branch cost bearing และ reconciliation ของงานค้าง
- physical stock/custody/transit/claim settlements และ owner transfers ที่อนุญาต
- close cancellation/reopen policy, last-responsible-member/recovery ownership และ retention
- lifecycle ของ company ทั้งบริษัท/การโอนข้ามนิติบุคคลเป็น scope เพิ่ม ไม่ถือว่ามีกฎครบจากแบบออกแบบสาขานี้

## 13. Prompt สำหรับออกแบบ

Mode: DISCOVERY_ONLY
Feature: [one branch lifecycle / membership move / closure outcome].
Read 00-shared-core.md, 03-company-branch.md and COMPANY-BRANCH-LIFECYCLE-RULES.md.
Inspect actual Company/Auth contracts and relevant outstanding-document owners.
Complete section 40; separate confirmed scope from proposed close/settlement policies.
Define effective branch guards, scoped membership revisions and race-safe final validation.
Preserve original document/stock/financial/employment ownership and snapshots.
Do not rewrite BranchId, auto-offset debt or grant privileges to complete closure.
Map applicable BRANCH rules and BRANCH-AC01–20 to tests and unresolved decisions.
Return schema/API/UI and bilingual samples; do not close branches or move actual memberships.