# GarageX — Reporting / KPI — Design v1.0

วันที่: 2026-10-09
Scope: เติมแบบออกแบบรายงานตามคำขอ; dictionary/formulas/date-status basis ยัง Proposed
Reporting owns authorized read models; source modules own facts ไม่เปลี่ยน balances/status เพื่อให้ report ตรง

## Report dictionary ที่เสนอ

| รายงาน | Facts / basis |
| --- | --- |
| งานค้าง/อายุงาน | jobs ไม่ Closed/Cancelled ณ cutoff; main state/waiting reason; opened date ไม่ join จน count ซ้ำ |
| งานซ่อม/QC/ส่งมอบ | approved-line completion/QC attempts/delivery events ใช้วันที่แต่ละเหตุการณ์ |
| ขาย/คืน/ส่วนลด | eligible posted billing lines/linked sales adjustments; เสนอ exclude VAT ต้องยืนยัน |
| รับเงิน/คืนเงิน/ลูกหนี้ | verified allocations/receivable ledger; invoice vs settlement dates แยก; Unknown แยก |
| อะไหล่/ต้นทุนงาน | issues minus original-linked recognized returns; provisional/finalized cost แยก |
| ซื้อ/รับ/คืน/ค้างรับ | PO revision/accepted receipts/replacement returns/closed-out quantities ใน base unit |
| Stock/จอง/Transit/Custody | separate ownership/condition ledger ณ cutoff; transit/custody ไม่ใช่ available |
| โปรโมชัน/บริการ | distinct sale IDs/allocated discounts/net source service-promo snapshots; ไม่ใช้ live master price |

Proposed formulas:
- Net sales = eligible gross − allocated discounts − eligible sales credits/returns บน tax/date/status basis เดียวกัน; ห้ามหัก credit/returns ซ้ำ
- Net cash collected = successful verified payments − successful refunds ตาม settlement date; advances แยก ไม่ใช่ fresh revenue
- AR balance = opening/control balance + receivable debits − receivable credits − applied payments ตาม owner ledger; ไม่หัก credit notes/allocations ซ้ำ
- Job contribution = recognized job sales − selected cost basis; label direct/overhead/provisional ชัด ไม่เรียกกำไรสุทธิกิจการ
- Margin = contribution/net sales เมื่อ > 0; zero แสดง N/A; negative-sales treatment ต้อง policy
- Available = OnHand − Unavailable − Reserved เมื่อ buckets ไม่ซ้ำตาม56

## Rules

| ID | กฎ |
| --- | --- |
| REPORT-001 | report มี ID/owner/source grain/date/status/currency/precision/cutoff/definition version |
| REPORT-002 | joins ไม่ทำ line×payment×movement คูณยอด; distinct counts ตาม grain ที่กำหนด |
| REPORT-003 | Bangkok period boundaries แปลง UTC ใช้ event date จริงไม่ UpdatedAt |
| REPORT-004 | posted/provisional/pending/unknown/reversed/cancelled inclusion มี labels ไม่แสดงรอว่า success |
| REPORT-005 | currency แยก ไม่รวมต่างสกุลจนยืนยัน FX/date/source policy |
| REPORT-006 | units ใช้ historical base qty/conversion ไม่รวมจาก display label อย่างเดียว |
| REPORT-007 | return/reversal/credit/payment lineage ไม่ double deduction; repair POS settlement ไม่ revenue/issue ใหม่ |
| REPORT-008 | estimated/allocated/actual/finalized cost labels ชัด missing cost ไม่เป็น0 ไม่แสดง forecast เป็น realized |
| REPORT-009 | reconcile control accounts/source ledgers แสดง discrepancy/unposted ไม่เขียนแก้ source |
| REPORT-010 | permissions/scope/field privacy ครอบคลุม ORM/Dapper/cache/export/jobs/drill-down; Payroll/cost แยกสิทธิ์ |
| REPORT-011 | customer/vehicle merge resolve lineage ไม่ซ้ำและไม่เปลี่ยน historical branch/party/balance identity |
| REPORT-012 | dataAsOf/freshness/coherent multi-query snapshot ชัด cached report ไม่อ้าง real-time |
| REPORT-013 | bounded filters/pagination/exports/cancellation/private file controls และ spreadsheet formula injection protection |
| REPORT-014 | formula definition version ไม่ rewrite facts; rerun ระบุ basis/current adjustments และ evidence จริง |

## Mechanics fixtures — ไม่ใช่นโยบายบัญชีอนุมัติ

same-currency/no-tax: gross1000 − discount100 − sales-return90 = net810
payments600 − refund50 = netcash550 ไม่ใช่ net sales
selected cost540 → contribution270 และ margin270/810 ≈33.33%
AR invoice900 − applied600 − receivable credit90 =210
refund50 ไม่หัก AR อีกอัตโนมัติ ต้องดู actual owner allocations
stock20 unavailable2 reserved5 → available13; custody3 แยกไม่ทำเป็น16

## UI / API proposal

GET /api/v1/reporting/{reportKey} authorized bounded filters/date basis/currency/cutoff
reuse queries/components; report dictionary เป็น code/documentation ได้ ไม่เพิ่ม report builder
UI formula/basis labels/cutoff/applied filters/unposted counts/authorized drill-down
export coherent bounded query หรือ job เมื่อจำเป็น ไม่สร้าง background framework เผื่อไว้
Reporting read-only ไม่มีแก้ source ledger API

## Acceptance plan — ยังไม่รัน

| AC | Scenario / rules |
| --- | --- |
| REPORT-AC01 | multi-line/payment/movement joins ไม่คูณ totals; 001–002 |
| REPORT-AC02 | Bangkok boundary invoice/payment/delivery date ต่างกันถูกต้อง; 003 |
| REPORT-AC03 | pending/provisional/posted/unknown/reversal labels; 004/008 |
| REPORT-AC04 | currency/unit ไม่รวมปน historical factors คงเดิม; 005–006 |
| REPORT-AC05 | partial return/credit/payment/POS repair ไม่หักหรือนับซ้ำ; 007 |
| REPORT-AC06 | fixture net810/cash550/contribution270/AR210; 007–009 |
| REPORT-AC07 | zero/missing cost/net sales zero เป็น unknown/N/A; 008 |
| REPORT-AC08 | control discrepancies/unposted แสดงไม่แก้ source; 009 |
| REPORT-AC09 | scoped sensitive fields/export/jobs/cache/drill-down; 010 |
| REPORT-AC10 | merged lineage ไม่ double-count/เปลี่ยนเจ้าของ; 011 |
| REPORT-AC11 | movements ระหว่าง multi-query export coherent cutoff; 012 |
| REPORT-AC12 | bounded private export/formula injection/version rerun; 013–014 |

TH: “รายงานมีข้อมูลที่ยังไม่ยืนยัน — ตรวจฐานวันที่และรายการค้างก่อนใช้อ้างอิง”
EN: “This report includes unconfirmed data — Review its date basis and outstanding items before relying on it.”

## Dependencies / Decisions

[WorkOrders](WORKORDER-LIFECYCLE-RULES.md), [Item/UOM](ITEM-UOM-RULES.md), [Supplier](SUPPLIER-RULES.md),
[Billing](11-billing-payment.md), [Accounting](13-accounting.md), [Tax](12-tax.md),
[Customer](CRM-CUSTOMER-RULES.md), [Service](SERVICE-CATALOG-RULES.md), [CMS](CMS-PROMOTION-RULES.md),
[Reporting](20-dashboard-reporting.md), [Shared Core](00-shared-core.md)
เลือก report list/grain/date/status/tax/currency/cost basis/freshness/field permissions/reconciliation evidence
Mode: DISCOVERY_ONLY. Complete section40 for one report.
Return query/schema/UI/tests and decisions; do not modify source records.