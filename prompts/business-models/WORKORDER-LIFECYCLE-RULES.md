# GarageX — สถานะใบงาน — Design v1.0

วันที่: 2026-10-09
Scope: เติมแบบออกแบบสถานะใบงานตามคำขอ; transitions/actors/policies ยัง Proposed
อ่าน [WorkOrders](08-quotation-work-order.md) — 47 BR-001–043 และ confirmed parts workflow 46
ไม่เปลี่ยน BR IDs หรือเพิ่ม Delivered เป็นสถานะหลักโดยเงียบ

## Transition table ที่เสนอ

| จาก | ไป | Guards / actor ที่มี permission |
| --- | --- | --- |
| ร่าง | รับรถแล้ว | รับรถ: customer/vehicle/branch/เลขไมล์/อาการ/สภาพครบ BR-004 พร้อม snapshots |
| รับรถแล้ว | กำลังตรวจอาการ | ช่าง assigned และอนุมัติค่าตรวจถ้ามี |
| กำลังตรวจอาการ | รอลูกค้าอนุมัติ | ผลตรวจ/estimate revision/รายการ/ยอดพร้อมส่ง |
| รอลูกค้าอนุมัติ | รอซ่อม | customer approval ตรง revision/line/amount; partial approval แยกรายการ |
| รอซ่อม | กำลังซ่อม | approved assigned lines/HR availability/branch guards ผ่าน |
| กำลังซ่อม | รอตรวจ QC | approved lines เสร็จหรือยกเลิกพร้อมหลักฐาน |
| รอตรวจ QC | กำลังซ่อม | QC fail พร้อมเหตุผล/rework; เก็บ inspection เดิม |
| รอตรวจ QC | พร้อมส่งมอบ | QC pass ที่ยังใช้ได้ครบ; ยังไม่ใช่ delivered |
| พร้อมส่งมอบ | ปิดงาน | delivery event/recipient/warranty, payment-or-approved-credit, parts/cost reconciliation |
| สถานะยังไม่ปิด | ยกเลิก | authorized reason/approval และ required parts/advance/financial settlement สำเร็จ |
| ปิดงาน | target ที่อนุมัติให้ reopen | reason/approval/affected lines ชัด ไม่ปลดล็อก financial periods |

ตารางเป็นข้อเสนอ ไม่ให้ข้ามทุกสถานะ; เพิ่มงานระหว่างซ่อมใช้ revision/line hold/approval ก่อนทำ

## Rules

| ID | กฎ |
| --- | --- |
| WO-LIFE-001 | คงสิบสถานะ BR-038; delivery เป็น event แยก main state |
| WO-LIFE-002 | transition ผ่าน command/permission/company/branch/operational guard ไม่ใช่ arbitrary status CRUD |
| WO-LIFE-003 | แยก job/line/waiting reason/approval/parts/payment/delivery dimensions |
| WO-LIFE-004 | customer approval ผูก immutable revision/line/amount/evidence ไม่ใช้รุ่นเก่าอนุมัติงานเพิ่ม |
| WO-LIFE-005 | start ตรวจ assignment/shift/approved line; standard hours ไม่สร้าง actual work logs |
| WO-LIFE-006 | wait มี reason/owner; main-state behavior ของงานเพิ่มต้องเลือกก่อน implementation |
| WO-LIFE-007 | QC เก็บทุก attempt และ revision; material later work invalidate pass ตาม policy |
| WO-LIFE-008 | ready ไม่ใช่ delivered/paid; handover ตรวจ recipient/authority/payment-or-credit |
| WO-LIFE-009 | close reconcile effective issued = actual used + accepted returns + approved loss/damage แบบไม่ซ้ำ; pending ที่ต้องจัดการบล็อก |
| WO-LIFE-010 | approved credit ไม่ต้อง zero receivable เสมอ; customer custody ค้างยังติดตามตาม 61.8/policy |
| WO-LIFE-011 | cancel/reopen ไม่ลบ stock/payment/tax/journal history; corrections ใช้ owner contracts |
| WO-LIFE-012 | issue/return/pay/edit/QC/close/cancel race ใช้ documented lock/version/recheck |
| WO-LIFE-013 | state/history/audit/idempotency/outbox atomic; external Unknown settlement ไม่ final Cancelled |
| WO-LIFE-014 | blockers/action messages บอกเหตุที่ยืนยันและผู้ใช้มีสิทธิ์เห็น ไม่เผย restricted cost |

## UI / API proposal

Timeline, allowed actions, evidence/revision/QC attempts/parts reconciliation/delivery
reuse existing owner action endpoints; ถ้ายังไม่มีเสนอ POST /api/v1/workorders/{id}/transitions พร้อม command/version/reason
ห้ามเพิ่ม universal edit ที่ bypass guards; source records/financial docs ใช้ contracts

## Acceptance plan — ยังไม่รัน

| AC | Scenario / rules |
| --- | --- |
| WO-LIFE-AC01 | BR-038 exact states/invalid transition rejected; 001–003 |
| WO-LIFE-AC02 | intake minimum และ paid diagnosis approval; 004–005 |
| WO-LIFE-AC03 | partial/revised approval/edit race ไม่ทำเกิน; 004/012 |
| WO-LIFE-AC04 | assignment/shift/branch denied; 002/005 |
| WO-LIFE-AC05 | QC failure/reinspection/later work invalidate history; 007 |
| WO-LIFE-AC06 | Ready ไม่มี delivery ปิดไม่ได้; 008 |
| WO-LIFE-AC07 | return/damage/custody ไม่ double-count; 009–010 |
| WO-LIFE-AC08 | approved-credit vs cash handover; 010 |
| WO-LIFE-AC09 | concurrent issue/pay/close/cancel serialize/conflict; 012 |
| WO-LIFE-AC10 | Unknown cancellation/reopen ไม่ unlock ledger; 011–013 |
| WO-LIFE-AC11 | duplicate/fault rollback/scope bypass; 002/013 |
| WO-LIFE-AC12 | bilingual blockers/actions/privacy; 014 |

TH: “ยังปิดใบงานไม่ได้ — ตรวจเงื่อนไขที่ยังไม่ผ่าน”
EN: “Work order closure blocked — Review the outstanding requirements.”

## Dependencies / Decisions

[Customer](CRM-CUSTOMER-RULES.md), [Service](SERVICE-CATALOG-RULES.md),
[HR](HR-BUSINESS-RULES.md), [Inventory](09-inventory.md), [Billing](11-billing-payment.md),
[Branch](COMPANY-BRANCH-LIFECYCLE-RULES.md), [Notification](NOTIFICATION-I18N-DESIGN.md)
เลือก actual permission/evidence/QC invalidation/credit delivery/closure/cancel/reopen policy
Mode: DISCOVERY_ONLY. Complete section 40 for one transition feature.
Use pinned MariaDB for concurrency; return schema/API/UI/tests, not actual state changes.