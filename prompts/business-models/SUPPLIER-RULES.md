# GarageX — Supplier และคืน/เคลมผู้ขาย — Design v1.0

วันที่: 2026-10-09
Scope: เติมแบบออกแบบผู้ขาย/terms/returns/claims ตามคำขอ; policies/schema/API ยัง Proposed
Purchasing owns supplier/PO/GR/returns; Inventory owns stock; accepted financial owner owns payable/settlement
ไม่สร้าง AP/tax source of truth ซ้ำใน supplier master อ่านหัวข้อ 57 ร่วมกัน

## Rules

| ID | กฎ |
| --- | --- |
| SUPPLIER-001 | supplier code unique ในบริษัท stable ID; name/contact duplicates เป็น candidates ไม่ auto-merge |
| SUPPLIER-002 | related IDs/contacts/warehouse อยู่ authorized scope ไม่ lookup company อื่นจาก identifier ตรงกัน |
| SUPPLIER-003 | contact/PO approver/payout beneficiary คนละ authority ordinary contact edit ไม่เปลี่ยน bank account |
| SUPPLIER-004 | terms/version/effective history; PO/GR/invoice/due-date snapshots ไม่แก้ตาม master ภายหลัง |
| SUPPLIER-005 | inactive ปิด new PO ตาม policy แต่ outstanding receipt/claim/settlement ต้องมี guard ไม่ลบ history |
| SUPPLIER-006 | bank change restricted permission/evidence/review; pending payout approval ที่ได้รับผลต้อง reapprove |
| SUPPLIER-007 | return/claim ผูก original PO/GR/line/item/base qty/inspection/cost lineage; GR reversal ไม่ใช่ physical supplier return |
| SUPPLIER-008 | return ไม่เกิน eligible receipt หลัง prior reversals/returns/pending allocations ตรวจ current owned stock/serial/condition/races |
| SUPPLIER-009 | replacement / supplier credit / refund แยก purpose; physical dispatch ไม่เท่ากับ financial success |
| SUPPLIER-010 | confirmed dispatch มี stock movement ครั้งเดียว supplier acknowledgment แยก; custody/quarantine ownership ตาม 57 |
| SUPPLIER-011 | replacement เปิด outstanding เฉพาะ accepted policy/actual return; replacement receipt อ้าง claim ไม่เพิ่ม stock ซ้ำ |
| SUPPLIER-012 | credit/refund/write-off ใช้ financial owner policy/original values ไม่ current sale price หรือ auto-offset payable |
| SUPPLIER-013 | confirmed return/claim ใช้ linked reversal/adjustment ตรวจ lineage; close เมื่อ required physical/financial/evidence outcomes ครบ |
| SUPPLIER-014 | source uniqueness/approval/idempotency/audit/outbox atomic ใน DB; external supplier/payment state ใช้ tracked recovery |

## UI / Schema / API proposal

Supplier: company/code/type/name/contacts/addresses/status/version และ terms history ตาม need
sensitive payout configuration แยก ordinary master edit ใช้ verification ของ owner เดิม
SupplierReturn/Claim refs ไป GR/movements/financial documents ไม่สร้าง competing balances
GET/POST /api/v1/purchasing/suppliers, PUT /suppliers/{id}, deactivate command
return draft/submit/approve/dispatch/resolve commands ปรับเข้ากับ existing PO/GR APIs
UI master/terms, restricted bank review และ timeline stock/credit/refund/replacement ที่ไม่ปนสถานะ
foreign-currency settlement/portal/supplier merge/automated procurement เป็น scope เพิ่ม

## Acceptance plan — ยังไม่รัน

| AC | Scenario / rules |
| --- | --- |
| SUPPLIER-AC01 | scoped code/duplicate candidates ไม่ merge เอง; 001–002 |
| SUPPLIER-AC02 | contact edit ไม่เปลี่ยน payout identity/authority; 003/006 |
| SUPPLIER-AC03 | terms revision ไม่เปลี่ยน historical due date/invoice; 004 |
| SUPPLIER-AC04 | inactive new PO vs outstanding workflows; 005 |
| SUPPLIER-AC05 | bank change vs payout require new approval; 006 |
| SUPPLIER-AC06 | wrong source/company/serial/qty rejected; 007–008 |
| SUPPLIER-AC07 | pending/concurrent/duplicate returns ไม่เกิน source/stock; 008/014 |
| SUPPLIER-AC08 | dispatch fault rollback และ retry ครั้งเดียว; 010/014 |
| SUPPLIER-AC09 | replacement/credit/reversal ไม่เพิ่ม PO contribution ซ้ำ; 009/011 |
| SUPPLIER-AC10 | physical return ไม่ถือ credit/refund success; 009/012 |
| SUPPLIER-AC11 | closure/correction ตรวจ custody/financial lineage; 013 |
| SUPPLIER-AC12 | sensitive exports/messages/Unknown recovery safe; 006/014 |

TH: “คืนสินค้าแล้ว แต่ยังรอผลเคลมหรือเครดิตจากผู้ขาย — ตรวจสถานะก่อนปิดรายการ”
EN: “Goods returned; the supplier claim or credit is still pending — Check its status before closing the case.”

## Dependencies / Decisions

[Purchasing](10-purchasing.md), [Item/UOM](ITEM-UOM-RULES.md), [Inventory](09-inventory.md),
[Billing](11-billing-payment.md), [Accounting](13-accounting.md), [Tax](12-tax.md),
[Branch](COMPANY-BRANCH-LIFECYCLE-RULES.md), [Import](16-excel-import.md),
[Notification](NOTIFICATION-I18N-DESIGN.md)
เลือก terms/approvers/thresholds/bank evidence/return windows/replacement trigger/valuation/financial owner/closure evidence
Mode: DISCOVERY_ONLY. Complete section 40 for one feature.
Use pinned MariaDB/source-concurrency tests; return design, do not alter suppliers, stock or payables.