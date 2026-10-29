## อัปเดตล่าสุด — Configurable business policies (2026-10-09)

เพิ่ม [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) 20กฎ/14 acceptance scenarios เชื่อม7โมเดลและ SDLC workflow ความสามารถตั้งค่าหลังบ้านเป็น Confirmed scope แต่ยังไม่มี implementation ค่าจริง/ผู้อนุมัติ POLICY-17 ยัง Pending ไม่ปิด financial/production readiness หรือ A03/A04 โดยอัตโนมัติ

## สถานะล่าสุด — Production Operations (2026-10-09)

เพิ่ม PRODUCTION-OPERATIONS-RULES.md จำนวน24กฎ/16 acceptance scenarios พร้อมทะเบียนค่าจริง คู่มือ isolated recovery ผู้รับผิดชอบ primary/backup และ evidence gates เชื่อม8โมเดลและ POLICY-16 Pending
ตรวจ workspace พบเฉพาะเอกสาร ไม่มี application/configuration/evidence ระบบจริงให้ยืนยัน; ไม่ได้ตรวจเซิร์ฟเวอร์ภายนอก ค่าระบบจริงและชื่อผู้รับผิดชอบยัง Not verified ผล restore/rollback/load/security ยัง Not Run
G15/R06 ครบด้านแบบออกแบบเท่านั้น ไม่ปิด operational readiness และไม่เปลี่ยน A03/A04 หรือ business decisions ที่ยังค้างเป็นผ่าน ไม่ deploy/restore ระบบจริง

# GarageX — Business Rules Coverage Audit

ตรวจวันที่: 2026-10-09
ขอบเขต: Master Prompt v2.17 และไฟล์ Business Model 21 ไฟล์ + Shared Core
เป็นการตรวจเอกสาร ไม่ใช่ตรวจ implementation หรือรับรองกฎหมาย/ภาษี

## สถานะเพิ่มเติม Admin Master Data — 2026-10-09

เพิ่ม ADMIN-MASTER-DATA-RULES.md ครบ catalog/owners/required fields/delete-deactivate guards มี24rules/16AC เชื่อม10โมเดล เพิ่ม POLICY-15 Pending; R02/G06 มีแบบออกแบบแล้ว ข้อค้นพบก่อนหน้านี้ที่ระบุว่ายังไม่มี Admin rules เป็นประวัติก่อนเพิ่ม

รายละเอียดที่เหลือหลัก: CMSเนื้อหาร้าน/สื่อ, Notification actual-recipient matrix, Production operational evidence และ actual policy decisions/A03/A04 ยังเปิด ไม่สร้าง application หรือแก้ข้อมูลจริง

## ผลตรวจความครบและจุดเชื่อมล่าสุด — หลังเพิ่ม Excel Import (2026-10-09)

ตรวจ Markdown39ไฟล์ ครอบคลุม21โมเดล+Shared Core
- ไม่พบข้อความ section ต้นฉบับที่คัดหาย: 1–26 และ28–61; section27ใช้สารบัญแทน
- ลิงก์ Markdown ภายในเสีย0; คำสั่ง Read ของ21โมเดลผิด0
- ตรวจการมี Rule IDs317รายการและ Acceptance IDs226รายการในเอกสารเสริม14ฉบับครบตามลำดับที่ประกาศ
- ตัวเลขดังกล่าวคือรายการข้อกำหนดและแผน ไม่ใช่จำนวน tests ที่รันผ่าน

### สิ่งที่ยังขาดจริง

1. Admin Master Data: catalog รายชนิด/เจ้าของ/required fields/unique/effective dates/reference-safe lifecycle
2. CMS ส่วนเนื้อหาร้าน/แบนเนอร์/สื่อ: draft-publish-archive revisions/branch overrides/asset references-delete; โปรโมชั่นมีแบบออกแบบแล้ว
3. Notification: actual event-recipient-permission-severity-action matrix, retry/backoff/dead-letter owner/retention/translation review; ภาษาสองภาษามีแบบแล้ว
4. Production: actual pinned compatibility/config/secret provisioning/runbooks/RPO-RTO-SLO/restore-load evidence ก่อน release

Loyalty และ Excel Import มีแบบออกแบบเฉพาะแล้ว ไม่จัดเป็น “ไม่มีกฎ” อีก
BUSINESS-POLICY-DECISIONS.md มี14กลุ่ม Pending; actual security/privacy/lifecycle decisions บางส่วนอยู่ในเอกสารโมเดล ไม่ถือว่า worksheet14กลุ่มรวมทุก decision ของระบบแล้ว

### จุดกำกวมข้ามโมเดลที่ต้องเลือกก่อนพัฒนา — ไม่ใช่ข้อขัดแย้งที่ยืนยันแล้ว

| ID | จุดเชื่อม | ต้องตัดสินใจ | แหล่ง |
| --- | --- | --- | --- |
| CHECK-01 | CMS promotion + Loyalty | points benefit จัดเป็นส่วนลดหรือ settlement อย่างไร, stacking/cap/earn base และ approver; ห้ามข้าม default no-stacking ด้วยชื่อ field | CMS-PROMO-008, LOYALTY-004/010–011, POLICY-04/13 |
| CHECK-02 | Refund + คะแนน + promotion quota | แยก cash refund, reverse earned, restore redeemed และ restore promotion quota; source limits/expiry/debt/pending allocations ต้องไม่คืนสิทธิ์หรือเงินซ้ำ | CMS-PROMO-014/016, LOYALTY-020–024, Billing50/53, POLICY-06/13 |
| CHECK-03 | Closing branch + old jobs/refunds/stock | operation matrix งานใหม่/เคลียร์งานเดิม/closed exception และ owner authority ต้องเลือก; all-operations block ทำให้หนี้/ประกัน/ของลูกค้าค้างโดยไม่มีผู้จัดการ | BRANCH-005–007/019–028, WO-LIFE-008–013 |
| CHECK-04 | Price/estimate revision + held POS + Import | เลือก pricing timestamp/approval lock/reprice handling, immutable preview revision และ confirm recheck ร่วมกัน ไม่แก้ approved historyหรือใช้ stale preview | SVC-017–022, WO-LIFE-004, IMPORT-012–016 |

กฎปัจจุบันเปิดจุดเหล่านี้เป็น Decisions แล้ว จึงไม่สรุปว่า “ขัดแย้ง” เพียงเพราะยังไม่เลือกค่า
ยังไม่ยืนยันว่ากฎทุกกรณีไม่มีข้อขัดแย้ง ต้องใช้ worked examples/owner decisions และ integration tests ของ Feature ที่ทำจริง

### การควบคุมที่ยังเปิด

A03: มี module rules/AC plans แต่ยังไม่มีทะเบียนรวม Source/Status/Feature/Test/Evidence ทั้งระบบ
A04: integrity check ครั้งนี้ผ่าน แต่ยังไม่มี repeatable drift workflow เมื่อ Master/สำเนาเปลี่ยน
ไม่แก้หรืออนุมัติสูตร/สิทธิ์/ตัวเลขทางธุรกิจในรอบตรวจนี้

ลำดับที่เสนอ: Admin Master Data → CMS content lifecycle → Notification recipient matrix;
ควบคู่กับเลือก affected policy values และ worked examples ก่อน implementation
Production gates ต้องเสร็จก่อน release ที่ได้รับอนุญาต

รอบนี้ตรวจเอกสาร ไม่รัน application/database/integration/security tests และไม่ตรวจข้อกฎหมายภายนอก
ผลตรวจก่อนหน้าด้านล่างเป็นประวัติ ใช้ส่วนนี้เป็นภาพรวมล่าสุด

## สถานะเพิ่มเติม Loyalty — 2026-10-09

เพิ่ม LOYALTY-RULES.md ครบรับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขาบริษัทเดียว มี30 rules และ18 acceptance cases เชื่อม8โมเดล และเพิ่ม POLICY-13 Pending; R01/G01 มีแบบออกแบบแล้ว ส่วนที่ยังไม่มีชุดกฎเฉพาะในรายการล่าสุดเหลือ Admin Master Data

ยังต้องเลือก point precision/base/rate/trigger, redeem value/stacking, tiers, expiry/restore/debt และ actual branch/approval policies ไม่ออกแต้มจริง ไม่ทดสอบ runtime A03/A04 และ open decisions อื่นยังเปิด

## สถานะเพิ่มเติม Excel Import — 2026-10-09

เพิ่ม EXCEL-IMPORT-RULES.md ครบ template/duplicates/partial/error reports มี30rules/18acceptance cases และ10 proposed template contracts เชื่อม10โมเดล เพิ่ม POLICY-14 Pending; R03/G08 มีแบบออกแบบเฉพาะแล้ว

ยังต้องเลือก required columns/types/limits/allowed updates/commit units/approval/privacy/retention ของ Feature ไม่สร้างไฟล์ .xlsx ไม่นำเข้าจริง และไม่อ้าง runtime/security tests ผ่าน A03/A04 ยังเปิด

## ผลตรวจซ้ำล่าสุด — หลังเติม Service flow (2026-10-09)

ตรวจเอกสาร Markdown 37 ไฟล์ รวม core+models 22 ไฟล์
ไม่พบหัวข้อต้นฉบับที่คัดหาย (1–26,28–61), ลิงก์ Markdown ภายในเสีย 0, คำสั่ง Read โมเดลผิด 0
หัวข้อ27ใช้สารบัญ21โมเดลแทน ไม่ใช่สำเนาข้อความ

### ยังไม่มีชุดกฎเฉพาะเพียงพอ

| ลำดับ | เรื่อง | คงเหลือ |
| --- | --- | --- |
| R01 / G01 | Loyalty — มีแบบออกแบบแล้ว | LOYALTY-RULES.md ครบหกเรื่องตามคำขอ; rates/triggers/tiers/expiry/returns/branch policies ตาม POLICY-13 ยัง Pending |
| R02 / G06 | Admin Master Data — มีแบบออกแบบแล้ว | ADMIN-MASTER-DATA-RULES.md มี catalog/owner/required fields/reference-safe lifecycle; actual fields/permissions/delete/reference policies ตาม POLICY-15 ยัง Pending |

### มีกรอบ/ตัวอย่างแล้ว แต่ต้องเติมรายละเอียดที่ใช้จริง

| ลำดับ | เรื่อง | คงเหลือ |
| --- | --- | --- |
| R03 / G08 | Excel Import — มีแบบออกแบบแล้ว | EXCEL-IMPORT-RULES.md มี10 template contracts/duplicate policies/partial atomic units/error results; actual columns/limits/approvals/retention ตาม POLICY-14 ยัง Pending |
| R04 / G13 | CMS ข้อมูลร้าน/แบนเนอร์/สื่อ | branch overrides, non-promotion draft/publish/archive revisions, content/media ownership/references/delete; promotion มีแบบออกแบบแล้ว |
| R05 / G14 | Notification | actual event→recipient→permission→severity→action matrix, retry/backoff/dead-letter owner/retention/translation review; bilingual templates มีแล้ว |
| R06 / G15 | Production readiness | มีแบบออกแบบ [Production Operations](PRODUCTION-OPERATIONS-RULES.md) ครบ config register/runbook/owners/evidence gates; actual values, named owners, POLICY-16 และ restore/load/rollback evidence ยัง Pending / Not Run จึงยังไม่ผ่าน Production readiness |

Billing/POS/Accounting/Tax/Payroll/Discount/Credit/Refund/Warranty/Reservation มี proposal frameworks แล้ว ไม่จัดว่าไม่มีกฎ แต่ actual formulas/limits/triggers/approvers/effective evidence ยังไม่ถูกเลือก
BUSINESS-POLICY-DECISIONS.md ทั้ง 15 กลุ่มยัง Pending และยังมี module-specific security/privacy/lifecycle decisions นอก worksheet นั้น ต้องเลือกเฉพาะ affected Feature

### มีแบบออกแบบแล้ว ไม่ต้องเขียนใหม่เป็นหัวข้อขาด

Customer, Service Catalog, Authentication lifecycle, Branch lifecycle/membership moves,
WorkOrder transitions, Item/UOM, Supplier/returns, Reporting/KPI, HR/Payroll,
CMS promotions, Menu permissions และ Notification ภาษาไทย/อังกฤษ
รายการเหล่านี้ยังต้องยืนยันรายละเอียดตาม Decisions ไม่ถือว่าผ่าน implementation/tests
company-wide legal/business closure และ cross-company business transfer ยังเป็น scope เพิ่ม ไม่เหมารวมว่าครบจาก branch design

### การควบคุมเอกสารที่ยังเหลือ

A03: ยังไม่มีทะเบียนรวม Rule→Source→Status→Feature→Test/Evidence ทั้งระบบ แม้ supplements มี AC plans
A04: one-time integrity check ผ่านรอบนี้ แต่ยังไม่มี repeatable drift check พร้อม workflow เมื่อ Master/สำเนาเปลี่ยน
ไม่ปิด A04 จากผลตรวจครั้งเดียว

### ลำดับที่แนะนำ

เติม Admin Master Data ที่ต้องใช้และ Import templates ของ Feature ปัจจุบันก่อน
เติม CMS content lifecycle และ Notification recipient matrix เมื่อเริ่มสองโมเดลนั้น
Loyalty เป็น extension หลัง core repair flow พร้อม เว้นแต่ผู้ใช้กำหนด priority อื่น
เลือก actual affected policy values/approval evidence ก่อน implement calculations
production runbooks/gates ต้องเสร็จก่อน authorized release ไม่ต้องเพิ่ม feature นอก scope

รอบตรวจนี้ไม่แก้กฎธุรกิจ ไม่ตรวจ runtime/database หรือกฎหมายภายนอก ไม่มีการอ้างผล tests ผ่าน
รายละเอียด/ลำดับข้อค้นพบเก่าด้านล่างเป็นประวัติ ให้ใช้ผลตรวจซ้ำนี้เป็นภาพรวมล่าสุด

## สถานะการแก้ไขรูปแบบ — 2026-10-09

แก้ A01 แล้วทั้ง 21 ไฟล์: แยกหัวเรื่อง Source, Shared Core, Owning module และหัวข้อกฎเป็นบรรทัดถูกต้อง; รวม Read path, Mode, Business Model และ Owning module ใน Prompt เป็นบรรทัดสมบูรณ์

ตรวจหลังบันทึก: Read path ชี้ไฟล์ที่มีจริงครบ 21 ไฟล์ และข้อความกฎที่คัดจากต้นฉบับคงเดิมทุกตัวอักษร รายการ A01 และหลักฐานข้อ 5 ด้านล่างเป็นผลตรวจก่อนแก้ ส่วน A02–A04 และช่องว่างนโยบายยังไม่ได้แก้ในรอบนี้

## สถานะการแก้ไขอ้างอิงข้ามโมเดล — 2026-10-09

แก้ A02 ตามรายการที่ตรวจพบแล้ว: เพิ่มตารางอ้างอิงตาม Feature ใน HR, Purchasing, POS, Inventory, Billing, Accounting และ Reporting รวม 7 ไฟล์ พร้อมคำสั่งให้เลือกอ่าน dependency ใน Prompt ท้ายไฟล์ และปรับวิธีใช้ใน README

ตรวจลิงก์ปลายทางว่ามีไฟล์จริงครบ และตรวจว่าข้อกำหนดที่คัดจากต้นฉบับทุกตัวอักษรไม่เปลี่ยน กฎส่วนกลางคงเดิม ไม่คัดกฎเพิ่มซ้ำและไม่ขยาย authorization ของ Feature รายการ A02 ด้านล่างเป็นผลตรวจก่อนแก้ A03–A04 และช่องว่างนโยบายยังคงเปิดอยู่

## สถานะเพิ่มเติม CMS — 2026-10-09

เพิ่ม CMS-PROMOTION-RULES.md จากข้อเสนอผู้ใช้: ขอบเขตข้อมูลร้าน/แบนเนอร์/บริการ/โปรโมชัน/แสดงผล หน้าเดียว preview/publish และ POS discount entitlement พร้อม Rule IDs และ acceptance plan เชื่อม CMS, POS, Billing และ Reporting แล้ว ข้อค้นพบเดิมที่ CMS มีเพียงกรอบหมายถึงเวลาก่อนเพิ่มเอกสารนี้

สถานะยัง Proposed มี open decisions เรื่องฐานคำนวณ quota/คืนสิทธิ์ revision/payment recovery และ report basis ยังไม่อนุมัตินโยบาย ไม่สร้าง application และไม่อ้างว่าทดสอบผ่าน ทะเบียน traceability ระดับระบบ A03 และความเสี่ยงสำเนา A04 ยังเปิด

## สถานะเพิ่มเติม Menu — 2026-10-09

เพิ่ม MENU-ACCESS-DESIGN.md ตามคำขอผู้ใช้ให้เพิ่ม/ลบ/แก้และกำหนดสิทธิ์เมนู มี 18 Rules, 14 acceptance scenarios, schema/API/UI proposal และ links ไป Navigation/Auth/Company ข้อค้นพบเดิมว่า Menu ยังไม่มีรายละเอียดหมายถึงก่อนเพิ่มเอกสารนี้

ยืนยันเฉพาะขอบเขตการออกแบบจากคำขอ ส่วน soft-delete/company-wide configuration/API/permission codes เป็นแบบเสนอ ยังต้องใช้ conventions และผู้มีอำนาจยืนยัน role grants จริง ไม่มี application หรือผลทดสอบผ่านในรอบนี้ A03–A04 และ open decisions อื่นยังคงอยู่

## สถานะเพิ่มเติม Notification ไทย/อังกฤษ — 2026-10-09

เพิ่ม NOTIFICATION-I18N-DESIGN.md ตามคำขอผู้ใช้ พร้อม 26 Rules, matching examples ครบ 21 Business Model และ 16 acceptance scenarios เชื่อมทุกโมเดลให้ใช้ภาษา UI และข้อความตาม verified source event ข้อค้นพบเดิมว่า Notification มีเพียงกรอบหมายถึงก่อนเพิ่มเอกสารนี้

ยังเป็นการออกแบบ ไม่สร้างระบบหรือส่ง Notification จริง ต้องกำหนด event-recipient matrix, thresholds, retry/retention และ translation review ตาม Feature ที่ทำจริง A03–A04 และ open decisions อื่นยังเปิด

## สถานะเพิ่มเติม HR — 2026-10-09

เพิ่ม HR-BUSINESS-RULES.md จากข้อความที่ผู้ใช้แนบ คงต้นฉบับครบ 15 หัวข้อและเกณฑ์รับ 10 ข้อ พร้อม integration proposals 16 Rules, mapped acceptance 20 กรณี และ HR notifications ไทย/อังกฤษ เชื่อม HR, Auth, Company, WorkOrders, Billing, Accounting, Import, Notification และ Reporting

ข้อค้นพบเดิมว่า HR มีเพียง ownership หมายถึงก่อนเพิ่มเอกสารนี้ ข้อเสนอใหม่รวม Payroll ใน roadmap แต่ยังไม่เปิดใช้ policy/อัตรากฎหมาย ไม่สร้าง application หรือจ่ายเงินจริง ยังต้องยืนยันข้อ 15 และ open integration decisions; A03 ระดับระบบ/A04 ยังเปิด

## ช่องว่างล่าสุดหลังเพิ่ม CMS / Menu / Notification / HR — 2026-10-09

ส่วนนี้เป็นสถานะปัจจุบัน ตารางและข้อค้นพบรายงานรอบแรกด้านล่างเป็นประวัติ ไม่ต้องแก้รูปแบบหรือ dependency รายการเดิมซ้ำ

### ยังไม่มีชุดกฎเฉพาะครบ

| ID | โมเดล | กฎที่ต้องเติม |
| --- | --- | --- |
| G01 | Loyalty — มีแบบออกแบบแล้ว | LOYALTY-RULES.md มี member/ledger/lots/earn-redeem/tier/expiry/return/cross-branch guards; actual policy values/approvers ยังต้องเลือก |
| G02 | CRM — Customer — มีแบบออกแบบแล้ว | CRM-CUSTOMER-RULES.md ครบประเภท/contacts/payer/duplicate-merge/privacy; ยังต้องเลือก actual fields/authority/merge precedence/privacy policies และ financial contracts ของ Feature |
| G03 | Service catalog — มีแบบออกแบบแล้ว | SERVICE-CATALOG-RULES.md ครบห้าหัวข้อ; ยังต้องเลือก unit/hour basis, price timestamp/lock/rounding/tax basis และ inactive existing-work policy |
| G04 | Authentication lifecycle — มีแบบออกแบบแล้ว | AUTHENTICATION-LIFECYCLE-RULES.md ครบหกเรื่องตามคำขอ; ยังต้องเลือก identity model, durations/lock thresholds, recovery channel, actual grants และ revocation strategy |
| G05 | Company / Branch lifecycle — สาขามีแบบออกแบบแล้ว | COMPANY-BRANCH-LIFECYCLE-RULES.md ครบเปิด–ปิดสาขา/move/เอกสารค้าง; ต้องเลือก actual close gates/ongoing duties/grants ส่วน lifecycle ทั้งบริษัทและ cross-company business transfer ยังเป็น scope เพิ่ม |
| G06 | Admin Master Data — มีแบบออกแบบแล้ว | ADMIN-MASTER-DATA-RULES.md ครบสี่เรื่องตามคำขอ; ยังต้องเลือก actual catalog/keys/required fields/permissions/lifecycle ของ Feature |
| G07 | Reporting — มีแบบออกแบบแล้ว | REPORTING-KPI-RULES.md มี dictionary/formulas/control checks; actual grain/date/status/currency/tax/cost/freshness ยังต้องเลือก |

### มีกรอบแล้ว แต่รายละเอียดหรือค่าที่ใช้จริงยังไม่ครบ

| ID | โมเดล | สิ่งที่ยังเปิด |
| --- | --- | --- |
| G08 | Excel Import — มีแบบออกแบบแล้ว | EXCEL-IMPORT-RULES.md ครบสี่เรื่องตามคำขอ; owner-specific schema/modes/keys/update permissions/limits ต้องเลือกก่อนเปิดใช้ |
| G09 | Purchasing / Supplier — มีแบบออกแบบเพิ่มแล้ว | SUPPLIER-RULES.md มี master/terms/return-claim-credit lineage; actual authority/bank evidence/valuation/closure policies ยังเปิด |
| G10 | Inventory Item/UOM — มีแบบออกแบบแล้ว | ITEM-UOM-RULES.md มี per-item conversion/divisibility/snapshots/tracking; actual scale/valuation/inactive policy ยังเปิด |
| G11 | WorkOrders lifecycle — มีแบบออกแบบแล้ว | WORKORDER-LIFECYCLE-RULES.md คง BR-038 และเพิ่ม guarded transitions; actual actors/evidence/credit/custody policies ยังเปิด |
| G12 | Billing / POS | actual allocation/providers/manual evidence, credit/refund, mixed retail-repair, shift exception และ pending payment recovery |
| G13 | CMS ข้อมูลร้าน/สื่อ | company/branch override, draft/publish/archive revision ของร้าน/แบนเนอร์/บริการ และ asset references/delete; promotion มีชุดกฎเพิ่มแล้ว |
| G14 | Notification | actual event-recipient/severity/threshold/action matrix, retry/backoff/dead-letter owner และ retention; bilingual templates มีแล้ว |
| G15 | Production readiness | มีแบบออกแบบ [Production Operations](PRODUCTION-OPERATIONS-RULES.md) ครบ config register/runbook/owners/evidence gates; actual values, named owners, POLICY-16 และ restore/load/rollback evidence ยัง Pending / Not Run จึงยังไม่ผ่าน Production readiness |

### มีข้อเสนอแล้ว — รอยืนยันก่อนใช้

- HR/Payroll: employment/proration, shift/leave/OT, commission base/trigger, deductions/advances, approval, payout/account mapping และข้อกำหนดที่มีผลจริง
- CMS/POS promotion: minimum-spend/tax basis, fixed-discount scope, special price, quota/return entitlement, revision/pending payment และ retail authority
- Menu: actual role grants, configuration/deletion behavior และ permission/session freshness
- Accounting/Tax: chart/event mappings, cost/WIP/revenue trigger และ effective-dated rules/rounding/documents/evidence
- Inventory/Purchasing: valuation method, reservation/expiry/allocation, approval/tolerance, ownership/inspection, transfer discrepancies และ freeze/cutoff
- Credit/Refund/Discount: actual limits/eligibility/approval, paid allocation, damage/write-off และ exception policy
- Warranty/Customer custody: เวลา/ไมล์/coverage/cost bearer, compensation/consent/ค้างคืนและ closure
- เลขเอกสาร: scope/period/sequence/gaps และ cancellation/reversal

HR/CMS/Menu/Notification ไม่ใช่ “ยังไม่มีกฎ” แล้ว มีเอกสารเสริมและ acceptance plans สิ่งที่เปิดคือรายละเอียด/การยืนยันด้านบน ไม่ถือว่า proposal เป็น approved policy

### ช่องว่างการควบคุมและลำดับเติม

A01 แก้รูปแบบครบแล้ว; A02 เพิ่ม dependency ตามรายการที่พบแล้ว
A03 ยังขาดทะเบียนรวม Rule → Source → Proposed/Confirmed → Feature → Test/Evidence แม้เอกสารเสริมมี AC mapping แล้ว
A04 ยังเสี่ยง master copies ต่างกันเมื่อแก้ภายหลัง ต้องมี repeatable drift check
การมี Prompt/AC ไม่พิสูจน์ implementation หรือ tests ผ่าน

แนะนำ Service MVP: Customer → Service catalog → WorkOrder transitions พร้อม Auth/Company lifecycle ที่จำเป็น
จากนั้น Item/UOM → Supplier/return → Billing/provider/credit policy → Reports/KPI → Import templates → Loyalty
HR/CMS/Menu/Notification เติมเฉพาะ decisions ของ Feature ที่จะเริ่ม ไม่สร้างกฎซ้ำ
Accounting/Tax/Payroll ยืนยัน affected policy/evidence ก่อน implementation ที่เกี่ยวข้อง

นัดหมาย/คิว/ช่องซ่อม, external notifications, advanced promotions, offline POS และ MFA เป็น scope เพิ่มเมื่อร้องขอ ไม่จัดเป็นสิ่งที่ต้องสร้างครบอัตโนมัติ
รอบนี้ตรวจเอกสาร ไม่ตรวจ application/database/tests หรือแหล่งกฎหมายภายนอก

## สถานะเพิ่มเติม Authentication — 2026-10-09

เพิ่ม AUTHENTICATION-LIFECYCLE-RULES.md ครบ create/invite/recovery/account closure/session lifetimes/lockout พร้อม 33 Rules, 18 acceptance cases และ 6 Thai/English security-message templates เชื่อม Auth, Company, HR, Menu และ Notification แล้ว G04 มีแบบออกแบบเฉพาะแล้ว

ยังต้องเลือก identity model/security policy values/recovery transport/revocation strategy ไม่สร้าง account จริง ไม่ส่ง security messages และไม่ทดสอบ application ในรอบนี้ A03/A04 และ open decisions อื่นยังคงอยู่

## สถานะเพิ่มเติม CRM ลูกค้า — 2026-10-09

เพิ่ม CRM-CUSTOMER-RULES.md ครบขอบเขตผู้ใช้ พร้อม 33 Rules, 20 acceptance scenarios และ 6 Thai/English templates เชื่อม CRM, WorkOrders, Billing, Tax, POS, Loyalty, Import, Notification และ Reporting; G02 มีชุดแบบออกแบบเฉพาะแล้ว

ยังต้องยืนยัน actual validation/payer authority/merge/privacy decisions ไม่รวม customer records จริง ไม่ตรวจข้อกฎหมายภายนอก และไม่สร้าง application A03/A04 และ open decisions อื่นยังเปิด

## สถานะเพิ่มเติม Service Catalog — 2026-10-09

เพิ่ม SERVICE-CATALOG-RULES.md ตามคำขอ พร้อม 25 Rules, 18 acceptance scenarios, 6 Thai/English messages และตัวอย่าง unit/hour/base-price mechanics เชื่อม Service/WorkOrders/Billing/Tax/POS/CMS/Import/Reporting รวม 8 โมเดล; G03 มีแบบออกแบบเฉพาะแล้ว

ยังต้องเลือก pricing time/lock/units/rounding/activation policies ไม่เปลี่ยนราคาจริง ไม่สร้าง application และไม่ทดสอบ runtime A03/A04 และ open decisions อื่นยังเปิด

## สถานะเพิ่มเติม Company / Branch — 2026-10-09

เพิ่ม COMPANY-BRANCH-LIFECYCLE-RULES.md ครบ branch open/close, effective membership move และ owner outstanding-work closure พร้อม 30 Rules, 20 acceptance scenarios, 6 bilingual templates; เชื่อม 11 โมเดล G05 ฝั่งสาขามีแบบออกแบบแล้ว

ยังต้องเลือก operation classes/closure blockers/ongoing obligation owners/actual grants และ concurrency protocol ไม่ปิดสาขาหรือย้ายสมาชิกจริง company-wide lifecycle/cross-company business transfer ยังไม่รวมใน scope A03/A04 และ open decisions อื่นยังเปิด

## สถานะเพิ่มเติม Service flow — 2026-10-09

เพิ่มแบบออกแบบสถานะใบงาน Item/UOM Supplier Reporting ต่อจาก Customer/Service รวม 56 rules และ 48 acceptance cases เชื่อม 8 โมเดล พร้อม BUSINESS-POLICY-DECISIONS.md 12 กลุ่ม Pending ทั้งหมด

G07/G09/G10/G11 มีแบบออกแบบแล้ว ไม่ใช่ implementation/policy approval worksheet ไม่ใช่ทะเบียน Rule→Feature→Test/Evidence ทั้งระบบ จึงไม่ปิด A03/A04 ไม่มีการเลือกสูตร/อัตรา/ผู้อนุมัติจริงแทนผู้ใช้

## ผลตรวจหลัก

เนื้อหาต้นฉบับหัวข้อ 1–26 และ 28–61 ถูกคัดอยู่ในชุดไฟล์ครบและตรงกับข้อความต้นฉบับ หัวข้อ 27 ถูกแทนด้วยสารบัญ 21 โมเดล อย่างไรก็ตาม การคัดครบไม่เท่ากับ Business Rules ครบหรือได้รับอนุมัติแล้ว

แบ่งข้อค้นพบเป็น:
- ขาดกฎเฉพาะ: มีเพียง Roadmap, ownership หรือหลักเทคนิค ต้องกำหนด workflow และ acceptance criteria เพิ่ม
- มีรายละเอียดแต่ยังรอนโยบาย: มีข้อเสนอ/ตัวอย่าง/Decision Gate แล้ว ห้ามรายงานว่าไม่มีกฎ และห้ามใช้ตัวอย่างเป็นค่าอนุมัติ
- เชื่อมโยงไม่ชัด: หัวข้ออยู่ที่โมเดลอื่น แต่ไฟล์ที่เลือกไม่ชี้ dependency เฉพาะให้ครบ
- ปัญหาการจัดรูปแบบ: เนื้อหาธุรกิจยังอยู่ แต่ Prompt ใช้งานและ Markdown เสียรูป

## 1. ข้อบกพร่องที่พบในไฟล์ที่สร้าง

### A01 — แก้แล้ว: รูปแบบ Prompt (รายละเอียดก่อนแก้)

หัวไฟล์ ชื่อโมเดล Source และหัวข้อขอบเขตรวมอยู่บรรทัดเดียว ทำให้ Markdown แสดงไม่ถูกลำดับ
ท้ายไฟล์ คำสั่ง Read ถูกแยก path เป็นหลายบรรทัด เช่น:

Read prompts/business-models/00-shared-core.md and prompts/business-models/
02-authentication
.md.

Mode, Business Model และ Owning module แยกค่าคนละบรรทัดเช่นกัน พบจากการตรวจรูปแบบครบ 21 ไฟล์
ควรแก้เฉพาะ wrapper/header/task prompt โดยรักษาข้อกำหนดที่คัดจากต้นฉบับเดิมทั้งหมด ข้อผิดพลาดนี้เกิดจากขั้นตอนสร้างไฟล์ครั้งก่อน ไม่ใช่กฎใน Master Prompt

### A02 — แก้รายการที่พบแล้ว: dependency (รายละเอียดก่อนแก้)

Shared Core เก็บกฎทั่วไปถึงหัวข้อ 45 ส่วนหัวข้อ 46–61 อยู่ในบางโมเดลเท่านั้น จึงต้องมีรายการอ้างอิง dependency ที่ชัดเจนเมื่อเลือกทำ Feature เดียว

| ไฟล์ | หัวข้อที่ควรอ้างเมื่อทำ Feature ที่เกี่ยวข้อง | เหตุผล |
| --- | --- | --- |
| 07 HR / Workforce | 51 | อัตราต้นทุนแรงงานมีวันที่มีผลและแหล่งที่มา ไม่ใช่เพียงข้อมูลพนักงาน |
| 10 Purchasing | 49, 51, 53, 54, 56 | หัวข้อ 57 ระบุให้เชื่อมบัญชี ต้นทุน การคืน/เคลม ภาษี และคิวจอง แต่ไฟล์มีเฉพาะ 57 |
| 14 POS | 46, 56, 59 | สูตรใช้ยอดจอง อายุจอง/เงินสำเร็จช้า และ freeze ตรวจนับต้องใช้กฎร่วม |
| 09 Inventory | 57, 60 | รับซื้อเข้าสต็อกและอะไหล่รอเคลมประกันต้องเชื่อมกฎต้นทาง |
| 11 Billing / Payment | 50 | เมื่อใช้ payment provider/refund ต้องใช้ durable attempts, callback และ recovery ตามที่หัวข้อ 53 อ้าง |
| 13 Accounting | 60, 61 | งานประกันและอะไหล่ลูกค้ามีผลต่อต้นทุน/การชดเชย/การแยก ownership |
| 20 Dashboard / Reporting | 46–61 เฉพาะรายงานที่ทำ | ความหมายยอดค้าง จอง transit custody refund และ posting ต้องอิงโมเดลต้นทาง |

รายการนี้เป็น dependency แบบมีเงื่อนไข ไม่ใช่คำสั่งเพิ่มทุกหัวข้อลงทุกไฟล์หรือพัฒนาทุกโมเดลพร้อมกัน

### A03 — สูง: ยังไม่มี Rule → Feature → Test traceability ที่กรอกจริง

หัวข้อ 40 เป็น template และหลายหัวข้อมี Acceptance Criteria แต่ยังไม่มีทะเบียนที่ระบุแต่ละ Rule ID ว่ามาจากหัวข้อใด สถานะอะไร ใช้กับ Feature ไหน และตรวจด้วย Test ใด
ควรมี Rule ID / Source / Proposed-Confirmed-Deferred / Owner / Dependencies / Acceptance Criteria / Test-Evidence เพื่อป้องกันตกหล่นและการอ้างว่าทำเสร็จจากการมี Prompt

### A04 — กลาง: การคัดกฎข้ามโมเดลซ้ำเสี่ยงแก้ไม่พร้อมกัน

Shared Core และไฟล์โมเดลมีหัวข้อซ้ำ รวมถึงกฎ 46–61 ในหลายโมเดล ปัจจุบันสำเนาตรงต้นฉบับ แต่ยังไม่มีกลไกตรวจเมื่อ Master เปลี่ยน
ควรอ้าง source version และตรวจ diff/ความตรงของสำเนาเมื่อปรับเอกสาร ไม่ต้องสร้างระบบ sync ใหม่เพื่อแก้รอบนี้

## 2. ความครอบคลุมราย Business Model ในรายงานรอบแรก — ใช้ช่องว่างล่าสุดด้านบนแทน

คำว่า “ต้องเติม” ด้านล่างหมายถึงต้องกำหนดก่อนทำ Feature นั้น หาก Feature ไม่อยู่ในขอบเขตให้ระบุ Out of scope ไม่ต้องสร้างทั้งหมด

| โมเดล | สิ่งที่มีแล้ว | สิ่งที่ยังต้องเติม/ยืนยัน |
| --- | --- | --- |
| 01 Foundation | Bootstrap, compatibility, build/database spike, release gates; 33/43 | กรอก SDK/provider/database/frontend versions จริง วิธีติดตั้งและหลักฐาน gate ไม่ใช่กฎธุรกิจที่หาย |
| 02 Authentication | hash/rotate/replay/revoke token, scope, rate limit, CORS; 37/45 | วงจรสร้าง/เชิญ/ปิดบัญชี กู้รหัสผ่าน อายุ session/token จำนวนอุปกรณ์ และเกณฑ์ lockout; MFA เฉพาะหากอยู่ในขอบเขต |
| 03 Company / Branch | table scope, membership, related-ID validation; 15/35/37 | ขั้นตอนเปิด/ปิดบริษัทและสาขา ผลต่อเอกสารค้าง การย้ายสมาชิก/สิทธิ์ และ policy ข้ามสาขาที่อนุมัติจริง |
| 04 Admin Master Data | เขียนผ่าน owner contracts และ scope; 35/37/39 | รายการ master ที่ต้องมี เจ้าของแต่ละข้อมูล uniqueness/effective dates และเงื่อนไข deactivate/delete เมื่อถูกอ้างอิง |
| 05 CRM / Vehicle | Vehicle master, VIN exceptions, merge provenance; 48/55 | ฝั่ง Customer master ยังไม่ละเอียด: บุคคล/นิติบุคคล ผู้ติดต่อ payer/insurer ข้อมูลซ้ำและรวมลูกค้าเมื่ออนุญาต ความยินยอม/การเก็บข้อมูลตามนโยบายกิจการ |
| 06 Service Center | catalog ownership และกฎต้นทุนแรงงาน; 35/51 | catalog lifecycle, ราคาที่มีวันที่มีผล, หน่วยบริการ/ชั่วโมงมาตรฐาน และ version/snapshot; นัดหมาย/คิว/ช่องซ่อมยังไม่ระบุ หากต้องการต้องเพิ่ม scope ก่อน |
| 07 HR / Workforce | Workforce ownership และ payroll ต้อง explicit; 35 | วงจรพนักงาน/ช่าง ทักษะและสิทธิ์ทำงาน กะ/การมอบหมาย/เวลาทำงานตาม scope; เชื่อม rate และ time overlap ใน 51 โดยไม่รวม Payroll อัตโนมัติ |
| 08 Quotation / Work Order | งาน/ประเมิน/อนุมัติ/QC/อะไหล่/ประกัน/custody; 46/47/60/61 | transition table ที่เลือกใช้จริง หลักฐานลูกค้าอนุมัติ เงื่อนไขปิด/เปิดใหม่/ส่งมอบ และ policy ประกัน/custody ยังต้องยืนยัน |
| 09 Inventory | เบิก จอง คืน โอน ตรวจนับ ต้นทุนและ ownership; 46/51/56/58/59/61 | item/UOM master และ conversion ที่เลือกใช้จริง costing/precision/layers, damaged disposition, cutoff/freeze/approval และ lot/serial policy; reorder เฉพาะถ้าร้องขอ |
| 10 Purchasing | PR/PO revision, partial GR, inspection, tolerance, close outstanding; 57 | approval/tolerance/ownership ที่ยืนยันแล้ว supplier master/terms และวงจรคืนผู้ขาย/เคลม/เครดิตหากอยู่ใน scope ต้องทำรายละเอียดและอ้าง 49/51/53/54/56 |
| 11 Billing / Payment | allocations, advances, credit, refunds, recognition separation; 49/53/54 | document lifecycle ที่เลือกใช้ payment methods/providers/manual verification, allocation order, aging/due dates, refund limits และ reconciliation policy |
| 12 Tax | effective-dated rule design, VAT/WHT events/evidence; 49/54 | jurisdiction/entity classification, trigger/rate/rounding/documents ที่ยืนยันพร้อมแหล่งอ้างอิงปัจจุบัน; ไม่ถือว่ารองรับยื่นภาษีทั้งหมด |
| 13 Accounting | source uniqueness, journals/periods/reversal, costing/WIP; 49/51/54 | ผังบัญชีจริง event-to-journal mappings, cost/WIP recognition, period close/reopen และสูตร reconciliation พร้อมตัวอย่างที่ผู้มีอำนาจรับรอง |
| 14 POS | checkout, split tender, shifts, returns, provider recovery; 50 | promotion/discount policy สำหรับ retail, mixed retail-repair, credit/refund, payment pending/reservation expiry และ shift exceptions; Offline ไม่อยู่ใน scope โดยอัตโนมัติ |
| 15 Loyalty | point ledger ownership และหลัก atomic/concurrency/idempotency | ยังไม่มีกฎเฉพาะ: earn base/rate, rounding, redeem value/limit, expiry, return/cancel reversal, negative points และการใช้ข้ามสาขา |
| 16 Excel Import | preview/confirm, template version, duplicate/scope/batch policy gate; 39 | template/column mapping/required fields จริง duplicate resolution, atomic vs partial และผล error รายแถว แยกตามโมเดลนำเข้า |
| 17 CMS / Branding / Media | file validation/privacy, UI และ ownership; 39/45 | draft/publish/archive, content scope/version, asset references/delete, quota และสิทธิ์ publish ตาม Feature |
| 18 Menu Management | Navigation owner, auth scope, UI conventions | menu hierarchy/order/route, visibility vs permission, duplicate/cycle handling และ invalidation เมื่อตั้งค่าเปลี่ยน |
| 19 Notification | outbox/idempotent delivery และ operational retry หลักทั่วไป; 38/43 | event-recipient-channel matrix, template/version/language, opt-in/out ตามชนิด, retry/backoff/dead letter และ delivery/retry states |
| 20 Dashboard / Reporting | authorized read models, date/status basis และบางตัวอย่างต้นทุน; 35/49/51/54 | report/KPI dictionary, สูตรและแหล่งข้อมูล, date basis, provisional/posted inclusion, freshness และ reconciliation acceptance ของแต่ละรายงาน |
| 21 Production Hardening | secrets/TLS, restore, monitoring/load/release gates; 43 | ค่าที่ตกลงจริง: RPO/RTO, SLO/workload, retention, alert owner, runbook และหลักฐาน restore/rollback; เป็น operational decisions ไม่ใช่โมเดลรายได้ |

## 3. นโยบายสำคัญที่มีกรอบแล้ว แต่ยังไม่ถือว่ายืนยัน

| กลุ่ม | ตัวเลือก/ค่าที่ต้องยืนยัน | แหล่ง |
| --- | --- | --- |
| เลขเอกสาร | scope/period/sequence/gaps และพฤติกรรมเมื่อยกเลิก | 36 |
| ต้นทุน | valuation pool, method, precision, original-return cost, late adjustments, labor/overhead basis | 36/49/51 |
| ส่วนลด | วงเงิน/เปอร์เซ็นต์/กำไรขั้นต่ำ ผู้อนุมัติ exception และ cost completeness | 52 |
| เครดิต/คืนเงิน | วงเงิน/วัน เกณฑ์หนี้เกินกำหนด หลักฐานรับเงิน destination/approval/refund eligibility | 53 |
| รายได้/ภาษี | event trigger, applicability, effective date, mappings, rule source/approval | 49/54 |
| การจอง | TTL/ReviewAt, extension/queue/partial allocation, paid/unknown payment และ late success | 56 |
| จัดซื้อ | PR/PO authority, over/under tolerance, supplier ownership/receipt inspection และ closure | 57 |
| โอน | transit discrepancies, loss/claim, source-return และ same-company vs intercompany | 58 |
| ตรวจนับ | freeze vs controlled movement, cutoff, recount, approval threshold, valuation/period | 59 |
| ประกัน | เวลา/ไมล์ จุดเริ่ม ข้อยกเว้น ค่าแรง/ค่าตรวจ ผู้จ่าย และสิทธิหลังแก้ไข | 60 |
| อะไหล่ลูกค้า | inspection/consent, liability/compensation, custody overdue/closure และ external claim | 61 |

หัวข้อ 46 ยืนยันขั้นตอนธุรกิจเบิก–จ่าย–ใช้–คืนแล้ว แต่ ownership/model/status suggestions และ policy ที่ระบุเปิดไว้ยังเป็นข้อเสนอ หัวข้อ 47–53 และ 56–61 มีข้อเสนอหลายส่วน ส่วน 54 เป็น design requirements และ 55 ต้องพิจารณาสถานะตามข้อความเดิม ไม่เหมารวมทุกหัวข้อเป็น Confirmed

## 4. ลำดับแก้ที่แนะนำในรายงานรอบแรก — ใช้ลำดับล่าสุดด้านบนแทน

1. แก้รูปแบบ header/Prompt path ของ 21 ไฟล์ และเพิ่ม dependency pointers แบบมีเงื่อนไข
2. ทำทะเบียน Rule และ Decision ที่เชื่อม source, owner, status และ acceptance tests
3. ถ้าจะทำ Service MVP ให้เติม Customer, Service catalog, Workforce ที่จำเป็น และ WorkOrder transitions ก่อน; ไม่ต้องรอ Loyalty/CMS ทั้งระบบ
4. ก่อนทำ Parts/Procurement/Receivables ให้ยืนยัน unit/cost/reservation/approval/credit/refund policy เฉพาะ slice
5. ก่อน Accounting/Tax ให้ผู้มีอำนาจยืนยัน mappings และหลักฐานกฎที่มีผลจริง
6. เติม Loyalty, Notification, Menu, CMS และรายงานเมื่อเริ่ม extension ที่ได้รับมอบหมาย

## 5. หลักฐานและข้อจำกัดการตรวจ

- ตรวจข้อความ section-by-section: ไม่พบหัวข้อที่คัดหายสำหรับ 1–26 และ 28–61
- หัวข้อ 27 มีสารบัญ 21 กลุ่มแทน ไม่ใช่สำเนา verbatim
- ตรวจรอบแรกพบรูปแบบผิด 21 ไฟล์; แก้และตรวจผ่านแล้วตามสถานะด้านบน
- เอกสารนี้บันทึกช่องว่าง ไม่เพิ่มกฎธุรกิจหรือเปลี่ยนข้อเสนอเป็นการอนุมัติ
- ไม่แก้ Master Prompt หรือไฟล์โมเดลระหว่างรอบตรวจนี้
- ไม่ตรวจ application/tests/database เนื่องจากขอบเขตนี้เป็นชุดเอกสาร และ workspace ระดับบนพบเฉพาะ prompts
- ไม่ตรวจแหล่งกฎหมาย/ภาษีภายนอก รายการ Tax เป็นคำถามเพื่อกำหนด requirement ไม่ใช่คำแนะนำอัตราหรือข้อปฏิบัติทางกฎหมาย