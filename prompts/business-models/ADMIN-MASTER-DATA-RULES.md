# GarageX — Admin Master Data — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เติมรายการข้อมูลหลัก เจ้าของ ฟิลด์บังคับ และเงื่อนไขลบ/ปิดใช้
Confirmed scope: แบบออกแบบ catalog/ownership/validation/lifecycle ของ master data
Proposed design: รายการเริ่มต้น/fields/actions/API/permissions ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่การสร้างตาราง/CRUD ทั้งระบบ
Admin เป็นหน้าจอประสานงานผ่าน owner contracts ตาม35 ไม่เป็นเจ้าของข้อมูลธุรกิจทุกชนิด

## 1. หลักร่วมและฟิลด์มาตรฐาน

สำหรับ master ที่มี identity ใช้ OwnerId, Code, Name, scope ที่จำแนกชัด,
lifecycle/status ตาม owner, Version และ audit actor/time
required business fields ต่างกันแต่ละชนิดตาม catalog ไม่บังคับ CompanyId/BranchId ทุกตาราง
global reference ต้องมี policy/permission ชัด ไม่ใช้ NULL scope เพื่อเข้าถึงทุกบริษัท
Code unique ใน scope ที่ owner กำหนด; entity code ที่มีประวัติไม่เปลี่ยน identity หรือ reuse จาก inactive
reuse ชื่อ/หน่วย/role/code models เดิม ไม่สร้าง universal master table หรือ JSONแทน relational entities

## 2. Catalog เริ่มต้น — Proposed

ฟิลด์ต่อไปนี้คือขั้นต่ำก่อนเปิดใช้จริงของชนิดนั้น ไม่ใช่สั่งสร้างทุกชนิดพร้อมกัน
Draft incomplete fields ใช้ readiness policy เจ้าของข้อมูล; IDs/audit/revision ไม่ต้องให้ผู้ใช้กรอกเอง

| ชนิดข้อมูล | เจ้าของ | Scope / required business fields | ปิดใช้/ลบและข้อจำกัด |
| --- | --- | --- | --- |
| บริษัท | Company | company identity/code/name ตาม legal-party contract | ไม่ ordinary delete เมื่อมีสาขา/เอกสาร; company closure เป็น scope แยก |
| สาขา | Company | CompanyId, BranchCode, Name, operational owner/readiness | ใช้ branch closure workflow ไม่ toggle Inactive แทน clearing งานค้าง |
| ลูกค้า/ผู้ติดต่อ | CRM | type/code/name หรือ contact/source customer/purpose | deactivate/privacy workflow; ไม่ cascade รถ/หนี้/consent |
| ยี่ห้อ/รุ่นรถ | CRM | scoped code/name; model ต้องมี brand ref | ปิด new selection ได้ แต่ vehicle history/snapshots คง; no delete referenced |
| รายการบริการ | Service | code/name/unit; StandardHours ตาม selected policy | ปิด new use; existing approved work/warranty ตาม Service rules |
| รุ่นราคาบริการ | Service | service/currency/price/unit/effective dates | publish/withdraw แบบมีประวัติ ไม่ rewrite ราคาที่เอกสารอ้าง |
| สินค้า/อะไหล่ | Inventory | code/name/base unit/scale/divisible/tracking mode | base/tracking change ต้อง migration; balance/refs บล็อก hard-delete |
| หน่วย/อัตราแปลงสินค้า | Inventory | unit code/name; item/from/base/factor/effective version | no delete referenced; conversion ใหม่ไม่แก้ movements เดิม |
| คลัง/ตำแหน่งเก็บ | Inventory | warehouse code/name/branch; bin ต้อง warehouse ref | new-use disable แยก closing; stock/reservations/transit/counts ค้างต้องจัดการ |
| ผู้ขาย/terms | Purchasing | supplier code/type/name; terms/code/effective fieldsตามpolicy | inactive ไม่หยุด approved settlement; bank change workflow แยก |
| แผนก/ตำแหน่ง/ทักษะ | HR | scoped code/name; relationships ตาม HR need | inactive ไม่เปลี่ยน employment/assignment เดิม; reassign current refs ก่อนลบถ้าอนุญาต |
| กะ/ปฏิทิน | HR | code/name/timezone/start-end/break/day rules | versioned; current shifts/approved time ใช้ snapshot ไม่แก้ Payroll เดิม |
| ประเภทลา/OT/ค่าตอบแทน | HR | code/name/unit/formula-policy version/effective/approval refs | published rules/version history ไม่ hard-delete; อัตรา/สิทธิต้องยืนยัน |
| ช่องทางรับชำระ | Billing | code/name/type/verification rule ตาม provider scope | close new attempts ไม่ปิด pending payment/refund recovery |
| ผังบัญชี/งวด/การจับคู่รายการ | Accounting | account code/name/type; period dates; mapping source/version | account referenced ไม่ลบ; close/reopen/posting เป็น owner commands |
| ประเภทภาษี/รุ่นกฎ | Tax | classification/jurisdiction/effective/rule source/approval | ไม่ Admin CRUD rate โดยไร้ evidence; issued documents คง snapshot |
| ระดับ/นโยบายสมาชิก | Loyalty | code/name/qualification/benefit policy/effective version | published history/points lots คง; no automatic repricing |
| ผู้ใช้/Role/Permission | Auth | identity/permissions ตาม Auth lifecycle | ไม่ย้าย grants ผ่าน universal master editor; revoke/recovery ใช้ Auth |
| เมนู | Navigation | code/name/kind/parent/route/permission ตาม Menu rules | soft-delete/cycle/scope guards; visibility ไม่แทน API authorization |
| เนื้อหา/โปรโมชัน | CMS | type/title/scope/version; promotion required fields ตาม CMS | publish/pause/archive มี history; used promotion ห้าม hard-delete |

Currency/locale/permission code dictionaries ที่ระบบเป็นเจ้าของอาจเป็น read-only reference ไม่ต้องมี Admin CRUD
จะแก้ global reference ได้เมื่อเจ้าของและ governance ชัด ไม่สร้างสิทธิ์ all-company จากหน้าข้อมูลหลัก

## 3. Validation และ ownership rules

| Rule ID | กฎ |
| --- | --- |
| MASTER-001 | catalog แต่ละชนิดระบุ owner/scope/required fields/keys/allowed actions/permissions/refs/effective policy |
| MASTER-002 | Admin เรียก typed owner application contract ไม่ arbitrary table name/SQL/JSON field mutation |
| MASTER-003 | owner ตรวจ domain validation/related scope/permission ซ้ำทุก action แม้มาจาก Admin/Import |
| MASTER-004 | required/nonblank/length/type/decimal/enum/ref constraints ใช้ owner conventions; UI validation ไม่แทน server |
| MASTER-005 | scoped uniqueness ใช้ normalized key ที่ยืนยันและ DB constraint กัน concurrent create; similarity ไม่ auto-merge |
| MASTER-006 | classify global/company/branch records ไม่ใช้ nullable scope เป็น implicit admin bypass |
| MASTER-007 | Code/Id/scope และ historical snapshots คงเดิม; เปลี่ยน identity/company ไม่ ordinary edit |
| MASTER-008 | active/published/effective-status readiness ตาม owner ไม่บังคับ generic status enum ทุกโมเดล |
| MASTER-009 | publish/version change ของ rates/terms/tax/policy ต้อง permission/evidence/effective date และ overlap guards |
| MASTER-010 | old issued/posted documents ใช้ snapshot ไม่อัปเดตตาม master หรือ parent label รุ่นใหม่ |

## 4. ปิดใช้ ลบ และ reference guards

| Rule ID | กฎ |
| --- | --- |
| MASTER-011 | deactivate หยุด new selection ตาม owner policy ไม่ลบประวัติ/ยกเลิกงานเดิม/คืนสิทธิ์หรือเงินเอง |
| MASTER-012 | server validates active/effective state ตอน confirm ทุกช่องทาง ไม่พึ่ง dropdown/cache/UI |
| MASTER-013 | hard-delete เป็นข้อเสนอจำกัดเฉพาะ never-used draft ที่ owner อนุญาตและไม่มี active/pending/historical references หรือ published evidence |
| MASTER-014 | referenced/published/used records ใช้ deactivate/archive/reversal ตาม owner; ห้าม cascade delete invoices/journals/stock/jobs/users/consent |
| MASTER-015 | delete preview แสดง blocker counts/reasons แบบไม่เผย refs ที่ไม่มีสิทธิ์; query failure/unknown refs ไม่ตีความ0 |
| MASTER-016 | confirm delete/deactivate recheck current versions/references/guards; racing new reference ต้อง serialize/FK restrict/conflict ไม่ให้ orphan |
| MASTER-017 | pending draft/import/approval references ต้องอยู่ในการประเมิน ไม่เช็คแค่ posted docs; manual bypass ไม่ถือว่าไม่มี refs |
| MASTER-018 | parent deactivate มี impact plan ของ children; ไม่ cascade status โดยเงียบ และ lookup/history ยัง resolve ตาม authorized scope |
| MASTER-019 | inventory warehouse/branch/account/payment channel มี closing/settlement owner workflow เฉพาะ ไม่ generic toggle เพื่อเลี่ยง blockers |
| MASTER-020 | reactivate ต้อง readiness/permission/effective policy ใหม่ ไม่ restore grants/prices/expired rules หรือ revive transactions เอง |

การมี immutable document snapshot ไม่อนุญาตลบ master identity ที่ยังมี logical references
ถ้ารายการไม่เคยใช้แต่มี audit ใช้ deletion/tombstone strategy ตาม owner เพื่อให้ auditอ่านได้ ไม่ลบ auditเพราะลบ draft

## 5. สิทธิ์และความปลอดภัย

| Rule ID | กฎ |
| --- | --- |
| MASTER-021 | master screen access ไม่ให้ทุก owner action; read/create/update/deactivate/delete/publish แยก exact owner permissions |
| MASTER-022 | PII/bank/salary/security/tax-policy fields จำกัด field purpose/role/export; technical admin ไม่ได้ business approvals อัตโนมัติ |
| MASTER-023 | owner mutation/revision/audit/idempotency/outbox atomic ที่จำเป็น; post-commit scoped invalidation/recovery ไม่ส่ง false success |
| MASTER-024 | bulk/import ใช้ owner rules เดียวกัน; partial result ไม่ bypass delete/reference/financial approval guards |

UI action matrix reuse existing roles/permission codes ไม่สร้าง parallel Admin superuser
special grants/bank/Payroll/Tax/period actions link ไป owner screen ที่ถูกป้องกัน ไม่ยัดทุก field ใน generic form

## 6. UI / API proposal

Admin hub แสดงรายการชนิดข้อมูลตามสิทธิ์ → owner list/form มี required labels/duplicates/status/version
deactivate/delete modal แสดง new-use effect/history retention/blockers และ reason
UI loading/empty/forbidden/validation/conflict/accessible Thai-English ตาม45
catalog metadata จะเป็น code/documentation ก็ได้ ไม่สร้าง runtime schema/page builder

reuse owner endpoints; ถ้ามี Admin facade ให้ allowlisted ResourceKey/action ส่งไป typed contracts เท่านั้น
ไม่มี /admin/tables/{table}/rows universal read-write
configuration lookup read-only ไม่ให้ผู้ใช้แก้ permission code ของ route เพื่อยกระดับสิทธิ์
audit/denial logs redacted; no hardcoded technical/admin bypass

## 7. Notification ไทย/อังกฤษ — Proposed templates

| Key | ไทย | English |
| --- | --- | --- |
| admin.master_duplicate | รหัสนี้ใช้แล้ว — ตรวจรายการเดิมหรือเลือกรหัสใหม่ | This code is already in use — Review the existing record or choose another code. |
| admin.master_required | ข้อมูลบังคับยังไม่ครบ — ตรวจช่องที่ระบุเพื่อบันทึกต่อ | Required details are missing — Review the indicated fields before saving. |
| admin.master_in_use | ลบไม่ได้เพราะมีรายการอ้างอิง — ใช้ปิดใช้งานหรือขั้นตอนของโมเดลเจ้าของข้อมูล | This record cannot be deleted because it is referenced — Deactivate it or use the owning module's workflow. |
| admin.master_check_unavailable | ยังตรวจรายการอ้างอิงไม่ครบ — กรุณาตรวจใหม่ก่อนลบ | Reference checks are incomplete — Review them again before deleting. |
| admin.master_deactivated | ปิดใช้งานแล้ว — รายการใหม่จะเลือกไม่ได้ ประวัติเดิมยังคงอยู่ | Record deactivated — It cannot be selected for new transactions. Historical records are preserved. |
| admin.master_changed | ข้อมูลเปลี่ยนแล้ว — โหลดข้อมูลล่าสุดก่อนแก้ไขต่อ | This record changed — Reload the latest version before editing. |

deactivated message ใช้เฉพาะ owner guard ยืนยันผลแล้ว ไม่สัญญาว่างานค้างหรือทุก module ถูกปิดเอง

## 8. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario / Rules |
| --- | --- |
| MASTER-AC01 | owner/scope/fields/actions matrix ครบชนิดที่เปิดใช้; 001–003 |
| MASTER-AC02 | unknown table/resource/field action ไม่เข้าถึงผ่าน facade; 002 |
| MASTER-AC03 | missing fields/type/ref และ concurrent normalized duplicate rejected; 004–005 |
| MASTER-AC04 | global/company/branch cross-scope query/mutation blocked; 006 |
| MASTER-AC05 | code/company change หรือ master edits ไม่ rewrite issued history; 007/010 |
| MASTER-AC06 | owner-specific active/published/overlap rules ไม่ generic bypass; 008–009 |
| MASTER-AC07 | deactivate/new-use stale cache/confirm races ไม่รับ record ที่ห้ามใช้; 011–012 |
| MASTER-AC08 | never-used draft deletion ตาม policy และ referenced/published delete blocked; 013–014 |
| MASTER-AC09 | reference query error/forbidden refs ไม่ false-zero หรือ leak; 015 |
| MASTER-AC10 | concurrent reference insert/delete และ pending import refs ไม่ orphan; 016–017 |
| MASTER-AC11 | parent/children impact ไม่ cascade โดยเงียบ; 018 |
| MASTER-AC12 | warehouse/branch/period/payment closure ค้างต้อง owner workflow; 019 |
| MASTER-AC13 | reactivation ไม่คืน grants/expired rules/old stateเอง; 020 |
| MASTER-AC14 | field/operation permissions/technical admin limits/export; 021–022 |
| MASTER-AC15 | fault/retry/audit/cache result consistent; 023 |
| MASTER-AC16 | import/bulk owner guards + bilingual/accessibility; 024 |

ใช้ pinned MariaDB/FK/concurrency/actual API permission checks ตาม Shared Core ไม่อ้างว่ามี FK แล้วครอบคลุมทุก logical ref

## 9. Dependencies / Decisions

[Shared Core](00-shared-core.md) — 35/37/38/39/45, [Auth](AUTHENTICATION-LIFECYCLE-RULES.md),
[Company](COMPANY-BRANCH-LIFECYCLE-RULES.md), [Customer](CRM-CUSTOMER-RULES.md),
[Service](SERVICE-CATALOG-RULES.md), [Item/UOM](ITEM-UOM-RULES.md), [Supplier](SUPPLIER-RULES.md),
[HR](HR-BUSINESS-RULES.md), [Menu](MENU-ACCESS-DESIGN.md), [Import](EXCEL-IMPORT-RULES.md),
[Notification](NOTIFICATION-I18N-DESIGN.md), [Policy decisions](BUSINESS-POLICY-DECISIONS.md)
ต้องเลือก catalog ที่เปิดจริง/required fields/normalization/keys/permissions,
allowed draft deletion/tombstone, reference-check protocol/parent effects/effective version governance
Owner-specific accounting/tax/payroll/financial values ยังต้องยืนยัน ไม่เกิด approval จากการมี Admin form

Mode: DISCOVERY_ONLY. Feature: [one owner's master-data management outcome].
Read 04-admin-master-data.md, ADMIN-MASTER-DATA-RULES.md and relevant owner rules.
Complete section40; define exact catalog row, lifecycle, references/guards/permissions and AC.
Reuse owner contracts, return schema/API/UI and bilingual samples; do not implement universal CRUD or alter actual records.
## นโยบายธุรกิจที่ตั้งค่าจากหลังบ้าน

Confirmed scope เพิ่มตามคำขอผู้ใช้: บัญชี ภาษี ส่วนลด เครดิต และสายอนุมัติ ใช้ [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) สำหรับ fields/lifecycle/validation/owner contracts ไม่เปิด universal formula execution และไม่แก้ posted history
