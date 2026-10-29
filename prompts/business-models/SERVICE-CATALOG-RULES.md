# GarageX — Service Catalog — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เพิ่มรหัสบริการ หน่วย ชั่วโมงมาตรฐาน รุ่นราคา และเปิด–ปิดบริการ
Confirmed scope: ออกแบบ Service Catalog ตามห้าหัวข้อที่ระบุ
Proposed design: fields/lifecycle/effective pricing/snapshots/API/permissions ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่ implementation และไม่เปลี่ยนนโยบายต้นทุนแรงงานของหัวข้อ 51

## 1. เจ้าของและข้อมูลขั้นต่ำ

Service owns catalog, service units, standard quoted hours, availability และ effective price versions
WorkOrders owns estimate/job line snapshots, customer approval และ actual technician work logs
Billing owns commercial calculation/discount allocation; Tax owns tax classification/rules
HR supplies labor-cost inputs; ราคาขายบริการไม่ใช่อัตราต้นทุนพนักงาน

| ข้อมูล | การใช้ |
| --- | --- |
| ServiceId / ServiceCode | identity ถาวร / รหัสไม่ซ้ำในบริษัท |
| CompanyId | company-scoped catalog; branch eligibility ใช้บริบทที่อนุญาต |
| Name / Description | ชื่อบริการและขอบเขตงาน |
| UnitCode | หน่วยคิดราคา เช่น ครั้ง/ชั่วโมง/งาน ตามหน่วยที่กำหนด |
| StandardHours | ชั่วโมงมาตรฐานเพื่อเสนอราคา/วางแผน แยกจาก actual hours |
| Status | Draft / Active / Inactive เป็นแบบเสนอ |
| Branch availability | ทุกสาขาหรือสาขาที่ระบุภายในบริษัท |
| PriceVersion | amount, currency, unit snapshot, effective dates, status, version |
| Revision / Audit | concurrency version, actor/time/reason |

ไม่เพิ่ม appointment/bay scheduling, package/BOM, skill routing หรือ pricing engine ตามรถ/สมาชิกอัตโนมัติใน catalog รุ่นพื้นฐาน

## 2. รหัส หน่วย และชั่วโมงมาตรฐาน

| Rule ID | กฎออกแบบ |
| --- | --- |
| SVC-001 | ServiceCode unique ภายใน CompanyId รวมรายการ inactive ใช้ ServiceId เป็น PK ไม่เปลี่ยน code/identity ของรายการที่ถูกอ้างอิงแล้ว |
| SVC-002 | ชื่อ/หน่วยต้องครบก่อน activate รหัสที่คนละบริษัทอาจซ้ำได้ แต่ต้องตรวจ authorized scope ทุก lookup/reference |
| SVC-003 | UnitCode มาจากหน่วยที่ระบบรองรับ ไม่ใช้ free text ที่ทำให้ราคาต่อครั้งกับต่อชั่วโมงตีความต่างกัน |
| SVC-004 | quoted quantity เป็น decimal > 0 พร้อม unit snapshot; fractional quantity อนุญาตเฉพาะหน่วยที่ยืนยัน ห้ามใช้ unit conversion ของ stock กับบริการโดยอัตโนมัติ |
| SVC-005 | StandardHours เป็น decimal ไม่ติดลบ; NULL หมายถึงยังไม่กำหนด ไม่ตีความเป็น 0 ชั่วโมง; ต้องระบุว่าเป็นต่อหนึ่งหน่วยบริการก่อนนำไปใช้ |
| SVC-006 | เวลามาตรฐานใช้วางแผน/เสนอราคา ไม่สร้าง actual attendance, OT, payroll หรือ labor cost จริง; actual person-hours ใช้ WorkOrders/HR ตาม 51 |
| SVC-007 | ราคาต่อครั้ง/ต่องานใช้ quantity ของหน่วยนั้น ไม่คูณ StandardHours อีกครั้ง; ราคาต่อชั่วโมงใช้ billable hours ที่อนุมัติ ไม่แทนด้วยเวลาจริงหรือมาตรฐานโดยไม่เลือก policy |
| SVC-008 | เปลี่ยนหน่วยหรือ StandardHours หลังมีเอกสารต้องมี revision และ snapshot เดิมคงอยู่; ไม่ reinterpret ราคา/quantity เก่าด้วยหน่วยใหม่ |

## 3. รุ่นราคาและวันมีผล

PriceVersion states ที่เสนอ: Draft / Published / Withdrawn; effective eligibility คำนวณจากเวลา ไม่ให้สถานะใน cache เป็นข้อยืนยันราคา

| Rule ID | กฎออกแบบ |
| --- | --- |
| SVC-009 | ราคาใช้ decimal พร้อม currency/precision/rounding ตาม Billing ไม่ใช้ float/double |
| SVC-010 | PriceVersion มี ServiceId, company scope, price/unit, EffectiveFromUtc, optional EffectiveToUtc และ revision; UI ป้อน/แสดง Asia/Bangkok |
| SVC-011 | ช่วงมีผลเสนอเป็น start-inclusive/end-exclusive; Published versions ของ scope/service/currency เดียวกันห้ามซ้อน ตรวจใน transaction ภายใต้ concurrency |
| SVC-012 | ราคาเริ่มต้นรุ่นพื้นฐานเป็นราคากลางบริษัท สาขามี eligibility; ราคาทับรายสาขา/สมาชิก/รถเพิ่มเมื่อได้รับ scope และกำหนด precedence ชัด ไม่สร้าง fallback hierarchy เอง |
| SVC-013 | ก่อนเลือกใช้ราคา ตรวจ active service/branch, published price และ effective time ตาม basis ที่อนุมัติ; ถ้าไม่พบให้ error ไม่แทนราคาศูนย์/current arbitrary price |
| SVC-014 | ราคาศูนย์เป็น explicit free-price policy ที่ต้องยืนยัน ไม่เกิดจากข้อมูลหาย; negative price ไม่ใช้แทนส่วนลด/credit note |
| SVC-015 | เปลี่ยนราคาใช้รุ่นใหม่ Published price ไม่แก้ยอด/หน่วยย้อนหลัง; schedule/supersede/withdraw ต้องมีเหตุผลและตรวจ intervals ไม่ทำให้สองรุ่น active พร้อมกัน |
| SVC-016 | รุ่นราคาที่เคยใช้ไม่ hard-delete; รักษาข้อมูลสำหรับ quote/bill/refund/warranty history |
| SVC-017 | เวลาเลือกใช้ราคาใน estimate/POS ต้องระบุ เช่น quote date หรือ sale confirmation time; ถ้าราคาเปลี่ยนก่อนยืนยันต้องแจ้งและ reapprove ตาม source workflow ห้ามเปลี่ยนยอดเงียบ |

การ supersede รุ่นที่เปิดช่วงไม่สิ้นสุดต้องปรับ effective boundary โดยเก็บ change history/version ตาม approved design ไม่แก้ snapshot ที่เอกสารอ้างไปแล้ว
price gap/overlap/currency mismatch เป็นผล validation คนละอย่าง ไม่ตีความทั้งหมดว่าไม่มีบริการ
tax inclusive/exclusive และ tax rule ไม่เดาจากชื่อบริการหรือใส่อัตราตัวอย่างเป็น default

## 4. Snapshot และเปิด–ปิดบริการ

| Rule ID | กฎออกแบบ |
| --- | --- |
| SVC-018 | estimate/job/sale line เก็บ ServiceId, catalog revision, code/name/unit, quantity, StandardHours ที่ใช้, PriceVersionId, unit price/currency, pricing time และ tax/discount basis ที่ owner ยืนยัน |
| SVC-019 | master/price revision ใหม่ไม่แก้ approved estimate/issued bill/posted ledger อัตโนมัติ; เปลี่ยนงาน/ยอดหลังอนุมัติใช้ source revision/customer approval/correction flow |
| SVC-020 | Draft ยังไม่เลือกขายจริง Active เลือกได้เมื่อผ่าน branch/time/price guards; Inactive ซ่อนจาก new-use selectors และ server ปฏิเสธ new selection แม้ UI/cache ยังเก่า |
| SVC-021 | ปิดบริการไม่ยกเลิกใบงานค้าง/ภาระประกัน/คืนเงิน/ประวัติเอง existing approved work ต้องใช้ policy ที่ยืนยัน ไม่รวมเป็น new-use โดยไม่แยกบริบท |
| SVC-022 | ปิด/ถอนราคาแข่งกับยืนยันต้อง serialize/version-recheck ตาม transaction contract ไม่มี stale-catalog bypass |
| SVC-023 | role action permissions และ Company/Branch scope ใช้ Auth/Company; price publishing แยกจาก basic catalog edit และต้อง audit actor/effective time/reason |
| SVC-024 | cache เป็น derived scoped data invalidate หลัง commit; mutations/revision/audit/outbox ที่จำเป็น atomic โดย Service use case; client ไม่ใช่ authoritative price calculator |
| SVC-025 | CMS ราคาเริ่มต้นเป็น presentation ไม่แก้ sale price; POS discount/promotion ใช้ price snapshot และ Billing contract ไม่ overwrite catalog price หรือ actual labor cost |

## 5. ตัวอย่างคำนวณ — Mechanics fixtures ไม่ใช่นโยบายราคาอนุมัติ

- หน่วย “ครั้ง”, ราคา 800, quantity 1, StandardHours 2 → base amount 800 ไม่ใช่ 1,600
- หน่วย “ชั่วโมง”, ราคา 500, approved billable hours 2 → base amount 1,000
- StandardHours 2 แต่ actual technician logs 3 → ห้ามเพิ่มบิลหรือ Payroll เป็น 3 ชั่วโมงโดยอัตโนมัติ
- รุ่น A ราคา 800 ก่อน boundary รุ่น B ราคา 900 ตั้งแต่ boundary → new eligible selection ที่ boundary เลือก B; approved quote ของ A คง snapshot ตาม accepted price-lock policy
- quantity 0, missing price หรือ unit/currency mismatch → validation error ไม่สร้าง free sale

ตัวอย่างไม่รวมภาษี/ส่วนลด/ต้นทุน ต้องคำนวณผ่าน accepted Billing/Tax policy เมื่อทำ Feature จริง

## 6. หน้าจอและ Schema proposal

หน้าเดียว list/filter ชื่อ/รหัส/status/branch พร้อม form เพิ่ม/แก้ และเปิด–ปิด
detail แท็บข้อมูลบริการและ price versions; เลือก current/future prices จาก effective time ที่แสดงชัด
publish price preview แสดง old/new unit price, currency, period, impacted drafts และ reference warnings
inactive/published history อ่านได้ตามสิทธิ์; UI รองรับ loading/empty/forbidden/stale-version/validation states ตาม 45

Minimal records:
ServiceDefinition: ServiceId, CompanyId, Code, Name, Description, UnitCode,
StandardHours, Status, Version, CreatedAtUtc, UpdatedAtUtc
ServiceBranchAvailability เฉพาะเมื่อเลือกสาขา: ServiceId, CompanyId, BranchId
ServicePriceVersion: PriceVersionId, ServiceId, CompanyId, Price, Currency,
UnitCodeSnapshot, EffectiveFromUtc, EffectiveToUtc, Status, Version, PublishedBy/AtUtc

Reuse existing units/currency/audit ไม่สร้าง shared business master ซ้ำ
composite unique CompanyId/Code และ scoped FKs; query indexes ตาม eligible price lookup
interval overlap check ต้อง race-safe ไม่อ้างว่า unique constraint วันเริ่มอย่างเดียวกันทุก overlap
Version เป็น MariaDB-compatible strategy ตาม Shared Core

## 7. Permissions/API outline — Proposed

service.catalog.read/create/update/activate/deactivate
service.prices.read/create/publish/withdraw
reuse actual codes ถ้ามี; ไม่ให้พนักงานแก้ราคาได้จากแค่สิทธิ์เลือกบริการ POS

| Method / route | Action |
| --- | --- |
| GET /api/v1/service/catalog | authorized paginated list/eligible selection |
| GET /api/v1/service/catalog/{id} | detail และ history ตาม permission |
| POST /api/v1/service/catalog | create draft |
| PUT /api/v1/service/catalog/{id} | version-aware edit |
| POST /api/v1/service/catalog/{id}/activate, /deactivate | lifecycle พร้อม reason/version |
| GET /api/v1/service/catalog/{id}/prices | scoped price history |
| POST /api/v1/service/catalog/{id}/prices | draft price version |
| POST /api/v1/service/catalog/{id}/prices/{versionId}/publish, /withdraw | guarded publication |
| GET /api/v1/service/catalog/{id}/price-quote | read-only estimate ตาม branch/currency/pricing time; ไม่รับประกันสิทธิ์คงที่จน confirm |

ปรับ routes/contracts ตาม repository ถ้ามีอยู่ ไม่สร้าง duplicate API
selection quote ไม่เป็น business commit ต้อง revalidate ตอนต้นทางยืนยัน
mutation ใช้ documented validation/permission/scope/concurrency errors ตาม 39 ไม่เผยข้อมูลบริษัทอื่น

## 8. Dependencies

| Feature | อ่านเพิ่มเติม |
| --- | --- |
| catalog ownership/security/UI | [Service](06-service-center.md), [Shared Core](00-shared-core.md) — 35/37/38/45 |
| estimate/customer approvals/work item snapshots | [WorkOrders](08-quotation-work-order.md) — 47 |
| amount/discount/refunds | [Billing](11-billing-payment.md) — 49/52/53 |
| tax classification/effective rules | [Tax](12-tax.md) — 49/54 |
| actual labor costing/time/payroll | [HR](HR-BUSINESS-RULES.md), [Accounting](13-accounting.md) — 51 |
| retail/repair settlement | [POS](14-pos.md) — 50 |
| displayed starting prices/promotions | [CMS](CMS-PROMOTION-RULES.md) |
| source import duplicate/confirm policy | [Import](16-excel-import.md) — 39 |
| clear bilingual messages | [Notification](NOTIFICATION-I18N-DESIGN.md) |
| historical service revenue/margin | [Reporting](20-dashboard-reporting.md) |

## 9. Notification ไทย/อังกฤษ — Proposed templates

| Key | ไทย | English |
| --- | --- | --- |
| service.code_duplicate | รหัสบริการนี้ใช้แล้ว — เลือกรหัสอื่นหรือตรวจสอบรายการเดิม | This service code is already in use — Choose another code or review the existing record. |
| service.price_unavailable | ไม่พบราคาที่ใช้ได้สำหรับรายการนี้ — ตรวจสอบสาขา สกุลเงิน และช่วงเวลาราคา | No applicable price was found — Check the branch, currency, and effective period. |
| service.price_period_overlap | ช่วงเวลาราคาซ้อนกับรุ่นที่เผยแพร่แล้ว — ปรับช่วงเวลาก่อนเผยแพร่ | This price period overlaps a published version — Adjust the dates before publishing. |
| service.catalog_changed | ข้อมูลบริการหรือราคาเปลี่ยนแล้ว — ตรวจสอบยอดใหม่ก่อนยืนยัน | Service details or the price changed — Review the updated total before confirming. |
| service.inactive | บริการนี้ปิดใช้งานแล้ว — เลือกรายการที่ใช้ได้หรือติดต่อผู้มีสิทธิ์ | This service is inactive — Choose an available service or contact an authorized user. |
| service.price_published | เผยแพร่รุ่นราคาแล้ว — มีผลตามช่วงเวลาที่กำหนด เอกสารเดิมยังคงราคาเดิม | Price version published — It applies during its effective period. Existing documents keep their recorded prices. |

คำว่า existing documents คง recorded price ตาม snapshot ไม่รับประกัน draft ยังไม่อนุมัติล็อกราคาหาก policy ยังไม่เลือก
message ไม่แสดง cost/payroll หรือ prices ของสาขาที่ไม่มีสิทธิ์

## 10. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario |
| --- | --- |
| SVC-AC01 | scoped unique code/required name-unit validation และ concurrent duplicate creates |
| SVC-AC02 | cross-company/unauthorized branch IDs หรือ price-history read ถูกปฏิเสธ |
| SVC-AC03 | per-visit quantity 1 ราคา 800 standard 2h ได้ base 800 ไม่คูณชั่วโมงซ้ำ |
| SVC-AC04 | per-hour price 500 × approved hours 2 ได้ base 1,000 ไม่ใช้ actual logs เอง |
| SVC-AC05 | NULL/negative standard hours, invalid unit/fraction/zero quantity ตรวจตาม selected policy |
| SVC-AC06 | price gap/zero-without-policy/negative/currency mismatch ไม่กลายเป็น free sale |
| SVC-AC07 | published intervals ซ้อน รวม publish พร้อมกัน ถูกป้องกัน |
| SVC-AC08 | start/end boundary และ Bangkok-to-UTC selects รุ่นถูกต้อง |
| SVC-AC09 | new future version/supersede ไม่ rewrite old approved/issued snapshots |
| SVC-AC10 | edit unit/StandardHours ไม่ reinterpret price/quantity ของเอกสารเก่า |
| SVC-AC11 | deactivate ปฏิเสธ new-use และ stale cache แต่ไม่ลบ warranty/refund/history |
| SVC-AC12 | deactivate/withdraw กับ confirm แข่งกัน ไม่มี stale-version bypass |
| SVC-AC13 | existing approved work เมื่อ deactivate ใช้ documented policy ไม่ auto-cancel |
| SVC-AC14 | CMS display price/promotion ไม่เปลี่ยน catalog price หรือ labor cost |
| SVC-AC15 | publisher permission แยก catalog editor; price changes มี audit ไม่ข้าม scope |
| SVC-AC16 | fault ก่อน commit และ update replay ไม่สร้าง versions/audit/outbox ซ้ำตาม command contract |
| SVC-AC17 | import/query/report ใช้ unit/version/date basis เดิม ไม่ double-count costs |
| SVC-AC18 | UI/messages ไทยอังกฤษ accessible และไม่เผย restricted price/cost |

persistence/interval/concurrency ต้องใช้ pinned MariaDB และ independent transactions ตาม Shared Core
เกณฑ์ข้างต้นเป็นแผน ไม่ใช่ผลผ่าน

## 11. Decisions ก่อน implementation ที่ได้รับผล

- service minimum fields, UnitCodes/fractional quantities และ StandardHours basis/required-vs-unknown
- quoted billable hours policy แยก actual logs/cost; precision/rounding/currency และ zero-price authority
- price selection timestamp, approved price lock, draft repricing/customer reapproval และ tax-inclusive/exclusive basis
- published period boundary/supersede/withdraw history และ approved existing work เมื่อ deactivate
- company baseline/branch eligibility; branch-specific prices เพิ่มเมื่อร้องขอพร้อม precedence
- actual role grants สำหรับ publish/change price และ reporting cost visibility

Out of scope: appointment/bay scheduling, bundles, vehicle-specific or membership price matrices, auto Payroll changes และสร้าง tax/discount policy ใหม่

## 12. Prompt สำหรับออกแบบ

Mode: DISCOVERY_ONLY
Feature: [one service catalog / effective price outcome].
Read 00-shared-core.md, 06-service-center.md and SERVICE-CATALOG-RULES.md.
Inspect relevant WorkOrders/Billing/Tax/HR contracts and existing unit conventions.
Complete section 40; preserve confirmed scope and proposed pricing/lifecycle choices.
Separate service units, standard quoted hours, approved billable quantity and actual labor cost.
Define scoped unique codes, race-safe price periods, branch eligibility and immutable snapshots.
Map relevant SVC rules and SVC-AC01–18 to tests and record unresolved decisions.
Return schema/API/UI and bilingual messages; do not implement application code or alter actual prices.