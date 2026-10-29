# GarageX — แบบบันทึกนโยบายที่ต้องเลือกก่อนพัฒนา

วันที่: 2026-10-09
ทุกแถวเป็น Pending decision ไม่มีการเลือกหรืออนุมัติสูตรโดย AI
การขอเพิ่มแบบออกแบบไม่ใช่การยืนยันตัวอย่างนโยบาย
ใช้กับ Master36/40 และ docs/DECISIONS.md เมื่อเริ่ม implementation ไม่เป็นทะเบียนผลทดสอบ

| ID | เรื่อง | ต้องเลือก | ผู้ยืนยันที่ต้องระบุชื่อ/อำนาจจริง | แหล่ง |
| --- | --- | --- | --- | --- |
| POLICY-01 | บัญชี | chart/event mappings, cost/WIP, recognition, posting/period/corrections | ผู้มีอำนาจกิจการและบัญชี | 49/51/54 |
| POLICY-02 | ภาษี | applicability/dated rates/tax point/rounding/documents/evidence | ผู้มีอำนาจและผู้รับผิดชอบภาษี | 49/54 |
| POLICY-03 | Payroll | employment/proration/leave/OT/commission/deductions/payout/approval | ผู้มีอำนาจ HR/Payroll/บัญชีที่เกี่ยวข้อง | HR-BUSINESS-RULES.md |
| POLICY-04 | ส่วนลด/โปรโมชัน | basis/caps/margin floor/stacking/rounding/quota/delegation | ผู้มีอำนาจด้านราคา/ส่วนลด | 52/CMS-PROMOTION-RULES.md |
| POLICY-05 | เครดิต | limits/currency/exposure/aging/due dates/exceptions/delivery authority | ผู้มีอำนาจเครดิต/การเงิน | 53 |
| POLICY-06 | คืนเงิน | entitlement/paid allocation/windows/method/destination/approval/recovery | ผู้มีอำนาจคืนเงิน/การเงิน | 50/53 |
| POLICY-07 | ประกัน | duration/mileage/coverage/cost bearer/claims/exceptions | ผู้มีอำนาจบริการ/ประกัน/การเงิน | 60/61 |
| POLICY-08 | จอง | trigger/TTL/ReviewAt/queue/expiry/partial/paid-unknown/reallocation | ผู้มีอำนาจคลัง/บริการ/หน้าร้าน | 46/56 |
| POLICY-09 | ใบงาน | actors/evidence/QC/credit delivery/close/cancel/reopen | ผู้มีอำนาจบริการและ owner การเงิน/คลัง | WORKORDER-LIFECYCLE-RULES.md |
| POLICY-10 | Item/UOM | scale/divisibility/conversion/tracking/valuation/inactive controls | ผู้มีอำนาจคลัง/ต้นทุน | ITEM-UOM-RULES.md |
| POLICY-11 | Supplier | terms/bank evidence/return-replacement-credit/approvals/closure | ผู้มีอำนาจจัดซื้อ/การเงิน/คลัง | SUPPLIER-RULES.md |
| POLICY-12 | Reporting | grain/date/status/tax/currency/cost/freshness/reconciliation | report owner และ financial owner | REPORTING-KPI-RULES.md |
| POLICY-13 | Loyalty | point base/rate/rounding/trigger, redemption value/caps/stacking, tier/window, expiry/lot order, return debt/restoration, branch participation/clearing | ผู้มีอำนาจ Loyalty/หน้าร้าน/การเงินที่กำหนดจริง | LOYALTY-RULES.md |
| POLICY-14 | Excel Import | template schema/required fields/types/keys, duplicate/update policy, atomic/partial unit/dependencies, limits, revalidation, approvals/result retention | เจ้าของโมเดลต้นทางและผู้มีอำนาจนำเข้า/ข้อมูลส่วนบุคคล | EXCEL-IMPORT-RULES.md |
| POLICY-15 | Admin Master Data | actual catalog/owner/scope/required fields/uniqueness, permissions, draft delete/tombstone/reference protocol, parent/effective-version controls | เจ้าของโมเดลต้นทางและผู้มีอำนาจดูแลข้อมูล/สิทธิ์ที่กำหนดจริง | ADMIN-MASTER-DATA-RULES.md |
| POLICY-16 | Production Operations | actual environments/versions/config references, RPO/RTO/SLO/workload/retention, named primary-backup owners/escalation, restore/rollback/cutover plan and evidence gates | ผู้มีอำนาจระบบจริง/ความปลอดภัยและ owner ธุรกิจ/การเงินที่เกี่ยวข้อง | PRODUCTION-OPERATIONS-RULES.md |
| POLICY-17 | Back-office policy governance | supported strategies, actual approval authority/bootstrap/self-approval/quorum/delegation, precedence, effective-date semantics and pending reassignment | ผู้มีอำนาจกิจการ/การเงิน/ภาษีและผู้ดูแลสิทธิ์ที่ได้รับมอบหมายจริง | BACKOFFICE-POLICY-CONFIGURATION.md |

## แบบกรอกต่อหนึ่ง decision

Decision ID / Feature:
Status: Proposed / Confirmed / Deferred
Selected formula / rule / limit:
Worked examples and edge cases:
Effective date / policy version:
Actual approver identity / authority:
Approval source / evidence / date:
Affected modules and acceptance tests:
Outstanding blockers:

ห้ามเปลี่ยน Pending เป็น Confirmed โดยไม่มี actual source/evidence
เลือกเฉพาะ affected decisions ของ Feature ไม่บังคับตอบทุกข้อก่อน independent work
ข้อกำหนดภายนอกต้องตรวจแหล่งที่มีผลจริงก่อน implementation ไม่มีการตรวจหรือรับรองกฎหมายในรอบเอกสารนี้
## ความสามารถตั้งค่านโยบายจากหลังบ้าน — Confirmed scope

ผู้ใช้กำหนดให้เพิ่ม/แก้ policies จาก Master Data ได้ ตาม [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) ค่าจริงของ16กลุ่มเดิมยัง Pending; ความสามารถในการตั้งค่าไม่ทำให้สูตร/ผู้อนุมัติได้รับการรับรองโดยอัตโนมัติ

## Recorded partial decision — 2026-10-18
Inventory: user selected Moving weighted average with Company + Warehouse + Item valuation scope. See ../../docs/DECISIONS.md (Inventory costing choices). The selected method/scope supersede Pending for those two fields only; actual currency/precision/rounding/effective date/approval authority and remaining policies are still Pending. This is not publication or approval of example values.
