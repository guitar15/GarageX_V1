# GarageX — Excel Import — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เติมแม่แบบรายโมเดล ข้อมูลซ้ำ นำเข้าบางส่วน และรายงานข้อผิดพลาด
Confirmed scope: ออกแบบ import pipeline และ template contracts
Proposed design: supported templates/columns/types/duplicate policies/modes/API/limits ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่ไฟล์แม่แบบ .xlsx จริงหรือ implementation

## 1. Flow และเจ้าของ

เลือกโมเดล/บริษัท/สาขาที่มีสิทธิ์ → ดาวน์โหลดแม่แบบ → upload → validate/preview →
เลือก duplicate policy และ mode ที่ owner อนุญาต → confirm → result/error report
Import owns batch/upload/preview/result; owner module owns validation/mutations/approval
ไม่ direct insert ตารางทุกโมเดล ไม่ใช้ import bypass permissions/workflow/posted-document locks

## 2. แม่แบบรายโมเดล — Proposed initial catalog

template มี TemplateKey/SchemaVersion/Owner/Columns/Types/Required/Key/AllowedActions/Mode/Policy
metadata เก็บแยก sheet/manifest ตาม loader ที่เลือก ไม่เดารุ่นจากชื่อไฟล์อย่างเดียว
คอลัมน์ต่อไปนี้เป็น core headers ต้องเติม owner-specific required fields จาก section40 ก่อนเปิดใช้จริง
เครื่องหมาย * = required ของ template; fields optional ที่ไม่เกี่ยวกับ use case ไม่ต้องเก็บ

| Template / owner | Core headers / types | Duplicate key และขอบเขต |
| --- | --- | --- |
| customer.v1 / CRM | CustomerCode* text, CustomerType* enum, DisplayName* text, LegalName/Phone/Email text | company+CustomerCode; identity fields เป็น text ไม่ตัดเลข0หน้า |
| customer-contact.v1 / CRM | SourceRecordKey* text, CustomerCode* text, ContactName* text, Purpose* enum, Phone/Email text | source key ภายใน company/owner; customer ref ต้อง resolve authorized |
| vehicle.v1 / CRM | VehicleCode* text, ChassisNo text, IdentityStatus* enum, Plate text, CustomerCode text | company+VehicleCode และ verified chassis policy48/55 ไม่ใช้ plate auto-merge |
| service.v1 / Service | ServiceCode* text, Name* text, UnitCode* text, StandardHours decimal | company+ServiceCode; import draft ไม่ activate/publish เอง |
| service-price.v1 / Service | SourceRecordKey* text, ServiceCode* text, Currency* text, Price* decimal, EffectiveFrom* datetime, EffectiveTo datetime | source key+owner scope; interval conflict owner checks ไม่ overwrite published |
| item.v1 / Inventory | ItemCode* text, Name* text, BaseUnitCode* text, QuantityScale* integer, Divisible* boolean, TrackingMode* enum | company+ItemCode; ไม่มี balance/quantity adjustment ใน master template |
| item-uom.v1 / Inventory | SourceRecordKey* text, ItemCode* text, FromUnitCode* text, Factor* decimal, EffectiveFrom* datetime | scoped source key; factor/interval/base/tracking owner policy |
| supplier.v1 / Purchasing | SupplierCode* text, SupplierType* enum, Name* text, Phone/Email text, TermsCode text | company+SupplierCode; payout bank change ไม่รวมใน ordinary template |
| employee.v1 / HR | EmployeeCode* text, Name* text, EmploymentType* enum, StartDate* date, BranchCode* text | company+EmployeeCode; rehire/employer transfer ใช้ HR workflow ไม่ overwrite |
| clock-event.v1 / HR | SourceSystem* text, SourceEventId* text, EmployeeCode* text, OccurredAt* datetime, EventType* enum | company+SourceSystem+SourceEventId; raw clock event ไม่เท่ากับ approved attendance/OT |

CompanyId/BranchId ที่ใช้เขียนมาจาก authorized batch context; BranchCode/related IDs ทุกแถวต้องตรวจ memberships/owner scope
แต่ละ template อ้าง unit/currency/enums ที่ owner รองรับ; ห้าม free-text map ใกล้เคียงเอง

### โมเดลอื่นและสิ่งที่ไม่อนุญาตโดยอัตโนมัติ

| โมเดล | ขอบเขต import รุ่นเริ่มต้น |
| --- | --- |
| Foundation / Production | ไม่ import infrastructure/secrets ผ่าน Excel |
| Auth / Company / Admin / Navigation | ไม่มี general grants/membership/branch activation/menu permission import; เพิ่มเฉพาะ owner workflow ที่ได้รับ scope พร้อม sensitive approval |
| WorkOrders / Purchasing documents | draft document/header-lines template เป็น scope ถัดไป ต้อง group atomic/owner guards ก่อนเปิดใช้ |
| Billing / Accounting / Tax / POS | ไม่ import เพื่อ mark paid/post journals/issue tax docs/finalize sale โดยตรง; authorized migration เพิ่มเมื่อมี source reconciliation/approval |
| Payroll / Loyalty | ไม่ import paid payroll/point balances โดย ordinary master template; opening/migration adjustments ต้อง explicit policy/owner commands |
| CMS / Notification / Reporting | ไม่ import executable templates/publication/delivery state/report totals เพื่อแทน source facts; content draft import เพิ่มเมื่อร้องขอ |

การมี template catalog ไม่บังคับสร้างทุก template พร้อมกัน เปิดใช้ทีละ Feature ที่ owner/schema/policy พร้อม

## 3. กฎ parsing และความปลอดภัย

| Rule ID | กฎ |
| --- | --- |
| IMPORT-001 | initial format เสนอ .xlsx values-only; legacy .xls/CSV/macros เพิ่มเมื่อ explicit scope ไม่เดา parser จาก extension อย่างเดียว |
| IMPORT-002 | ตรวจ file signature/size/decompressed size/sheet/row/column/cell/time limits และ rejected macros/embedded links ที่ไม่รองรับก่อน parse |
| IMPORT-003 | ไม่ execute formulas/macros หรือ fetch external links; formula cell ใน business fields เป็น error ไม่ใช้ cached result เป็น verified input |
| IMPORT-004 | schema/version/sheet/headers/required/unknown columns validate ตาม template; ไม่ map typo ใกล้เคียงเองหรือ silent drop business fields |
| IMPORT-005 | ID/code/phone/tax/chassis เป็น text รักษา0หน้า; ถ้า Excel ทำข้อมูลเสียต้อง error/request correction ไม่เติมค่าที่เดา |
| IMPORT-006 | decimal/date/time/boolean/enums ใช้ explicit formats/timezone; datetime Bangkok→UTC ตาม template ไม่เดา mixed locale/Excel date interpretation |
| IMPORT-007 | blank ไม่เท่ากับ0/false/delete; update blank meaning ต้อง contract ถ้า clear field ต้อง explicit allowed operation |
| IMPORT-008 | upload/raw files private owner scoped ไม่ log secrets/PII; retention/file download controls ตาม policy และ privacy permissions |

## 4. ข้อมูลซ้ำและการยืนยัน

| Rule ID | กฎ |
| --- | --- |
| IMPORT-009 | ตรวจ duplicate ภายในไฟล์และ existing DB ด้วย declared scoped keys แสดงเหตุผล/row refs; similarity เป็น review ไม่ auto-merge |
| IMPORT-010 | owner เลือก Error / SkipExact / UpdateAllowedFields เฉพาะที่รองรับ; defaultเสนอ Error ไม่ implicit upsert ทุกคอลัมน์ |
| IMPORT-011 | SkipExact ต้อง normalized payload เท่ากัน; key เดียว payload ต่างเป็น conflict/review ไม่ถือสำเร็จเงียบ |
| IMPORT-012 | UpdateAllowedFields ใช้ owner validation/permission/current Version เก็บ before/after; ห้าม overwrite posted data/base units/bank/grants ด้วย generic importer |
| IMPORT-013 | file hash เป็นหลักฐาน input ไม่ใช่ business dedup key; reupload/new batch ยังใช้ source-key uniqueness ไม่สร้าง mutation เดิมซ้ำ |
| IMPORT-014 | preview ไม่เขียน business data; confirm rechecks current permission/scope/branch status/references/uniqueness/versions |
| IMPORT-015 | immutable batch input/preview revision/template version/policy/mode ผูก request hash; แก้ไฟล์/policy ต้อง preview revision ใหม่ ไม่ใช้ approval เดิม |
| IMPORT-016 | confirm same batch/key/payload replay ผล committed เดิม; changed payload conflict และ concurrent confirm ไม่ double-process |

## 5. Atomic กับนำเข้าบางส่วน

| Rule ID | กฎ |
| --- | --- |
| IMPORT-017 | AtomicBatch: ทุก business operation และ required audit/idempotency/outbox สำเร็จหรือ rollback รวม; ไม่บอกแถว success ก่อน whole commit |
| IMPORT-018 | PartialByUnit: commit ต่อ independent business unit ที่ owner กำหนด ไม่ใช่ arbitrary row; header+lines/parent+children อยู่ unit เดียว |
| IMPORT-019 | unit failed rollback ทุกแถวของ unit; related units dependency ที่ยังไม่สำเร็จเป็น Blocked ไม่สร้าง orphan |
| IMPORT-020 | row/unit result commit กับ owner mutation/source identity ใน transaction เดียวตาม local contract; crash หลัง commit ต้อง recover ไม่ rerun blindly |
| IMPORT-021 | retry failed/blocked units ใช้ batch revision/results/source keys; successful units ไม่ทำซ้ำ corrected file เป็น revision/new batch ที่ trace ได้ |
| IMPORT-022 | concurrency/batch cancel มี checkpoints; cancel หยุด pending units ไม่ย้อน committed units ของ partial mode หรือ external side effects |
| IMPORT-023 | source approval/financial operations ไม่สำเร็จจาก importer status; imported draft ยังต้องผ่าน owner workflow |
| IMPORT-024 | job recovery/outbox ไม่ retry payment/stock arbitrary side effects; deadlocks retry bounded safe unit ทั้งก้อนตาม38 |

AtomicBatch ขนาดเกิน safe transaction limits ต้อง reject/splitโดยผู้ใช้หรือ approved mode ไม่ silent เปลี่ยนเป็น Partial
bulk import ผ่าน owner contract ไม่จำเป็นต้อง HTTP loop; ใช้ scoped in-process contracts ตาม modular monolith
progress Parsed/Validated ไม่ใช่ Committed; asynchronous job เพิ่มเฉพาะ file size/latency ต้องใช้จริง

## 6. รายงานผลและข้อผิดพลาด

| Rule ID | กฎ |
| --- | --- |
| IMPORT-025 | แต่ละ row มี batch/revision/sheet/excel row/unit/key/operation/result/error codes โดยไม่เผย hidden PII/other-company IDs |
| IMPORT-026 | error แสดง field, stable code, Thai/English explanation และวิธีแก้; invalid value masked ถ้า sensitive |
| IMPORT-027 | results แยก Created/Updated/SkippedExact/Failed/Blocked/NotProcessed; counts ไม่ใช้ skipped เป็น created และ unit/row counts ไม่ปน |
| IMPORT-028 | export/preview error values escape HTML และ explicit safe text cells ป้องกัน spreadsheet formula injection; ไม่ echo formulas เป็น executable cells |
| IMPORT-029 | result/error download ตรวจ current scope/permission/raw-data privacy; template/result links private ไม่เปิด public |
| IMPORT-030 | report มี dataAsOf/committed status/mode/template/policy/revision; error report generation failure หลัง business commit ต้อง regenerate ไม่ rerun import |

Proposed result columns:
BatchId, Revision, TemplateKey, Sheet, ExcelRow, UnitKey, SourceKey, Operation,
Result, Field, ErrorCode, ThaiMessage, EnglishMessage, SuggestedFix
row values ที่ส่งคืนเฉพาะสิ่งที่จำเป็นและ allowed field policy

TH: “นำเข้าสำเร็จบางส่วน — ตรวจแถวที่ไม่ผ่านก่อนส่งใหม่ แถวที่บันทึกแล้วจะไม่ถูกทำซ้ำ”
EN: “Import partially completed — Review the failed rows before retrying. Committed rows will not be processed again.”
TH: “ข้อมูลเปลี่ยนหลังดูตัวอย่าง — ตรวจสอบตัวอย่างใหม่ก่อนยืนยัน”
EN: “The data changed after preview — Review a new preview before confirming.”

## 7. Mechanics fixtures / UI / API proposal

3 independent units: A valid, B invalid, C valid
AtomicBatch → business committed0 (show batch rollback)
PartialByUnit → committed A/C, failed B; retry B ไม่ทำ A/C ซ้ำ
PO header+2 lines ถ้า line2 failed ทั้ง PO unit ต้องไม่ commit แม้ line1 valid
keyเดิม exact=SkipExact ตาม policy; keyเดิมpayloadต่าง=Conflict ไม่เพิ่ม duplicate

UI wizard เลือก template/scope → upload/mappingตามschema → preview/errors/mode/duplicatepolicy →
confirmation summary → progress/results/download/retry
ไม่ให้ผู้ใช้เลือก partial/update modes ที่ owner ไม่รองรับ

Proposed APIs:
GET /api/v1/import/templates และ /templates/{key}/download: scoped schema/metadata
POST /api/v1/import/batches: private upload
POST /api/v1/import/batches/{id}/preview: parse/validate advisory results
POST /api/v1/import/batches/{id}/confirm: revision/mode/policy/idempotency
GET /api/v1/import/batches/{id}: authorized progress/results
GET /api/v1/import/batches/{id}/errors: safe private export
retry/cancel commands เฉพาะ mode/job ที่ออกแบบ; reuse existing endpoints ถ้ามี

## 8. Acceptance plan — ยังไม่รัน

| AC | Scenario / Rules |
| --- | --- |
| IMPORT-AC01 | correct/unknown template/schema/header/sheet validation; 001–004 |
| IMPORT-AC02 | macros/formulas/external links/oversized zip limits reject ไม่ execute; 002–003 |
| IMPORT-AC03 | codes0หน้า/datetime/decimal/blank preserve หรือ reject ไม่เดา; 005–007 |
| IMPORT-AC04 | intra-file/DB duplicate exact vs changed ต่างกัน; 009–011 |
| IMPORT-AC05 | update restricted/stale version/posted master fields rejected; 012 |
| IMPORT-AC06 | reupload/new batch/source same ไม่ duplicate; 013 |
| IMPORT-AC07 | previewไม่write และ confirm scope/branch/reference changes revalidate; 014 |
| IMPORT-AC08 | changed file/policy/mode/revision/confirm hash conflict; 015–016 |
| IMPORT-AC09 | simultaneous/duplicate confirm once; 016/020 |
| IMPORT-AC10 | Atomic fixture A/B/C rollback0; 017 |
| IMPORT-AC11 | Partial fixture A/C success B fail; header+lines unit rollback; 018–019 |
| IMPORT-AC12 | dependency fail/blocked/retry ไม่ orphan หรือ rerun success; 019/021 |
| IMPORT-AC13 | crash before/after unit commit recover exact result; 020/024 |
| IMPORT-AC14 | cancel/checkpoints ไม่ undo committed partial units; 022 |
| IMPORT-AC15 | imported draft ไม่ auto-post/pay/activate/approve; 023 |
| IMPORT-AC16 | results counts/error columns/bilingual fixes ตรง commits; 025–027 |
| IMPORT-AC17 | malicious cells/privacy/export/download current authorization; 008/028–029 |
| IMPORT-AC18 | error-file generation fails หลัง commit regenerate ไม่ rerun; 030 |

pinned MariaDB/independent connections สำหรับ uniqueness/recheck/unit transactions และ fault injection
test parsing/security ใช้ representative xlsx fixtures เมื่อ implement ไม่ใช่ผลผ่านจากการมีเอกสาร

## 9. Dependencies / Decisions

[Shared Core](00-shared-core.md) — 35/37/38/39/45, [CRM](CRM-CUSTOMER-RULES.md),
[Service](SERVICE-CATALOG-RULES.md), [Item/UOM](ITEM-UOM-RULES.md),
[Supplier](SUPPLIER-RULES.md), [HR](HR-BUSINESS-RULES.md),
[Branch](COMPANY-BRANCH-LIFECYCLE-RULES.md), [Notification](NOTIFICATION-I18N-DESIGN.md),
[Policy decisions](BUSINESS-POLICY-DECISIONS.md)
ต้องเลือก template required fields/normalization/types, duplicate keys/allowed updates,
atomic/partial unit/dependencies, row/file/transaction limits, approval/result retention/privacy และ recovery owner
permission import.read/upload/confirm/update/export แยก owner business permission; exact codes/grants reuse repository
Out of scope: generic direct DB loader, arbitrary posted financial migrations, silent inferred schema และ external file fetching

Mode: DISCOVERY_ONLY. Feature: [one model's import template].
Read 16-excel-import.md, EXCEL-IMPORT-RULES.md and relevant owner contracts.
Complete section40; define exact columns/schema/duplicate policy/atomic unit and tests.
Preserve template proposals and Pending decisions; return schema/API/UI and bilingual error examples.
Do not generate fake results, import actual data or create every model template at once.

## Implementation mapping — 2026-10-21

The first executable master-data import slice supports only `brands.v1` and `vehicleModels.v1`, matching the existing CRM draft tables `CrmVehicleBrandDrafts` and `CrmVehicleModelDrafts`. Both templates use an `.xlsx` Manifest sheet (`TemplateKey`, `SchemaVersion=1`) and Data sheet. `brands.v1` has text columns `Code`, `Name`; `vehicleModels.v1` has `Code`, `Name`, `BrandCode`, where BrandCode resolves an existing active brand in the same company. Company/branch context comes from the authenticated request, never from cells. Only company administrators with the corresponding CRM owner permission can preview/confirm; confirmation creates drafts atomically and does not activate them.

The current flow offers template download, bounded upload, exact schema/duplicate/reference validation, read-only preview and whole-batch confirmation with file hash recheck. Error/SkipExact/UpdateAllowedFields policy choices, persisted batch/revision/idempotent replay, partial-by-unit processing, downloadable result report and the other proposed templates remain unimplemented. Those are not implied by this initial slice.

## Expanded safe master catalog — 2026-10-21

The user selected all master types safe for the current import contract. The executable catalog now has 20 typed templates: CRM brands, vehicle models/types/energy types, inactive customers and customer contacts; Service catalog entries created disabled; Inventory units, items, conversions, warehouses and bins; Purchasing supplier terms and supplier drafts; HR departments, positions, skills, calendars, calendar days and shifts. Each uses the existing owner table, an exact versioned `.xlsx` schema, scoped duplicate/reference/field checks, owner permission and all-or-nothing confirmation. Cross-template references must already exist and be usable in the company or branch; a workbook does not create multiple entity types. Imported customers and services cannot be used for new work until enabled through their owner screens.

Not exposed as ordinary import templates: service price revisions, stock balances/movements, financial/accounting/tax/discount/credit/approval policy, payment channels, HR employees and payroll rules, loyalty policy, CMS publishing/promotions, auth grants, navigation permission definitions and operational documents. Their owner approval, privacy, effective-date or transaction contracts are still incomplete or require specific migration workflows. Template creation alone would not make those safe to commit. Persistent batch records, SkipExact/UpdateAllowedFields, partial-by-unit retry and downloadable reports remain open.
