# GarageX — CRM ลูกค้า — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เพิ่มประเภทลูกค้า ผู้ติดต่อ ผู้ชำระเงิน ตรวจซ้ำ/รวมลูกค้า และความเป็นส่วนตัว
Confirmed scope: ออกแบบ CRM customer ตามหัวข้อที่ผู้ใช้ระบุ
Proposed design: fields, lifecycle, merge behavior, permissions, API และ privacy workflows ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่ implementation และไม่เปลี่ยนสถานะกฎ Vehicle เดิม

## 1. เจ้าของข้อมูลและข้อมูลขั้นต่ำ

CRM owns customer master, contacts, relationships, duplicate review และ merge lineage
Company owns company/branch scope; Billing owns payer allocations/receivables/credit accounts
Tax owns issued tax party snapshots; WorkOrders owns service-customer/vehicle/payer references ในงาน

| ข้อมูล | การใช้ |
| --- | --- |
| CustomerId / CustomerCode | รหัสภายในถาวร / code ไม่ซ้ำภายในบริษัท |
| CompanyId | ขอบเขต company-scoped ตาม Shared Core ไม่ใช้ NULL เพื่อเห็นทุกบริษัท |
| CustomerType | Individual / Organization; payer/insurer เป็นบทบาทความสัมพันธ์ ไม่ใช่ประเภทบุคคลใหม่ |
| DisplayName / LegalName | ชื่อเรียก/ชื่อในเอกสารที่ยืนยันแล้ว แยกกันเมื่อจำเป็น |
| Contact methods | โทร/อีเมล/ช่องทาง พร้อมชนิด วัตถุประสงค์ verified flag และวันที่มีผลตาม scope |
| Addresses | service/contact/billing address และข้อมูลสาขาผู้รับเอกสารเมื่อจำเป็น |
| Tax identity | optional ใน master; validation/required fields ของเอกสารจริงใช้ Tax contract |
| Contacts | บุคคลผู้ติดต่อ ตำแหน่ง/หน้าที่ ขอบเขตงาน และวันเริ่ม–สิ้นสุดความเกี่ยวข้อง |
| Relationships | ผู้ส่งซ่อม เจ้าของรถ ผู้รับเอกสาร payer/insurer พร้อมขอบเขต/หลักฐานเฉพาะงาน |
| Status | Draft / Active / Inactive / Merged ตามแบบเสนอ |
| Version / history | concurrency revision, actor/effective time/change reason |

ไม่เก็บ national identifier/document scan/ข้อมูลส่วนตัวอื่นเพียงเพราะมีช่องเผื่อใช้ เก็บเฉพาะ purpose ที่จำเป็นและได้รับอนุญาต
Draft บันทึกข้อมูลขั้นต่ำที่ตกลงได้; ต้องครบตาม use case ก่อน activate หรือออกเอกสาร ห้ามบังคับ tax ID ทุกลูกค้าหรือใช้ placeholder ปลอมแทน

## 2. ประเภทและวงจรลูกค้า

| Rule ID | กฎออกแบบ |
| --- | --- |
| CRM-CUST-001 | บุคคล/นิติบุคคลมี validation ต่างกัน ใช้ CustomerId เป็น identity ไม่ใช้ชื่อ โทร อีเมล หรือ tax ID เป็น PK |
| CRM-CUST-002 | CustomerCode unique ภายใน CompanyId; lifecycle edits ไม่เปลี่ยน identity/code หรือ CompanyId ของประวัติเดิม |
| CRM-CUST-003 | ลูกค้า company-scoped ใช้ข้ามสาขาได้เฉพาะ membership/permission ที่อนุญาต ไม่แชร์ข้ามบริษัทจากการใช้เบอร์เดียวกัน |
| CRM-CUST-004 | Inactive หยุดเลือกในธุรกรรมใหม่ตาม policy แต่ยังแสดงประวัติ/คืนเงิน/ติดตามหนี้ผ่าน source contracts ที่มีสิทธิ์ ไม่ปิดหนี้หรือยกเลิกงานเอง |
| CRM-CUST-005 | master change มี before/after/effective time; issued/posted documents คง party/address/tax snapshots ไม่อัปเดตตาม master โดยอัตโนมัติ |
| CRM-CUST-006 | ลบลูกค้าที่มี references/history ไม่ hard-delete ผ่าน ordinary CRUD ใช้ inactive/controlled privacy workflow ไม่ cascade ลบใบงาน ยอดหนี้ รถ หรือ consent history |

## 3. ผู้ติดต่อและผู้ชำระเงิน

| Rule ID | กฎออกแบบ |
| --- | --- |
| CRM-CUST-007 | Contact เป็นความสัมพันธ์กับลูกค้าที่มีหน้าที่/ช่วงมีผล; contact เป็นลูกค้าอื่นด้วยได้เฉพาะ explicit link ที่ยืนยัน ไม่สร้าง account/permission จากการเป็น contact |
| CRM-CUST-008 | เจ้าของรถ ผู้ส่งซ่อม ผู้รับเอกสาร ผู้อนุมัติซ่อม และผู้ชำระเงินเป็นบทบาทแยก ใช้ event/document snapshots ตามงาน ไม่เปลี่ยนเจ้าของรถเพราะ payer เปลี่ยน |
| CRM-CUST-009 | เปลี่ยน contact/owner ปัจจุบันไม่เปลี่ยน service-customer หรือผู้อนุมัติของใบงานเดิม; การเปลี่ยนคู่สัญญาในเอกสารจริงใช้ revision/approval ของเจ้าของโมเดล |
| CRM-CUST-010 | ผู้ชำระเงินเป็น customer reference/verified payer ที่ระบบรองรับ; invoice responsibility, payment origin และ allocation แยกกัน ไม่ถือว่าผู้โอนเงินเป็นผู้รับ invoice โดยอัตโนมัติ |
| CRM-CUST-011 | งานที่ customer/insurer ร่วมรับภาระต้องมี line/amount allocation โดย Billing พร้อม accepted basis/version; รวมไม่เกิน eligible charge และไม่สร้าง invoice/revenue ซ้ำ |
| CRM-CUST-012 | third-party payer และ contact authority ต้องมีหลักฐาน/ขอบเขตที่กำหนด ไม่ให้สิทธิ์ดูประวัติซ่อม/ข้อมูลส่วนตัว/รับของคืนทั้งหมดเพียงเพราะจ่ายเงิน |
| CRM-CUST-013 | credit limit/due days/refund destination เป็น policy/approval ของ Billing ไม่แก้จาก customer contact form เพื่อ bypass controls |

## 4. ตรวจซ้ำและรวมลูกค้า

| Rule ID | กฎออกแบบ |
| --- | --- |
| CRM-CUST-014 | normalize search fields อย่างระบุได้ เก็บ raw values ตาม purpose; ชื่อ/โทร/อีเมลคล้ายกันเป็น duplicate candidate ไม่ auto-merge เพราะเบอร์ร่วม/บุคคลชื่อซ้ำได้ |
| CRM-CUST-015 | identifier ที่กิจการยืนยันว่าต้อง unique ให้ใช้ scoped constraint จริง ไม่ตีความทุก phone/email ว่าห้ามซ้ำ และไม่เปิด candidate ข้ามบริษัท |
| CRM-CUST-016 | merge ได้เฉพาะบริษัทเดียวกัน ผู้มี merge permission ตรวจข้อมูลเปรียบเทียบ references/financial/vehicle/loyalty/privacy impact และระบุ canonical target/reason |
| CRM-CUST-017 | Preview เป็นแผน/ผลกระทบเท่านั้น ยืนยัน merge ต้อง recheck permission/scope/current versions และ conflicts อีกครั้ง ไม่ทำจาก snapshot UI อย่างเดียว |
| CRM-CUST-018 | merge lineage ไม่มี self/cycle/target ที่ merge ไปแล้วอย่างคลุมเครือ; concurrent A→B กับ B→A ต้อง reject/conflict ไม่สร้างวง |
| CRM-CUST-019 | source เป็น Merged พร้อม canonical mapping ห้ามรับงานใหม่ผ่าน source โดยตรง; create/lookup resolve target แต่ไม่เพิ่ม data access grants |
| CRM-CUST-020 | master consolidation เลือก field/contacts ที่ถูกต้องอย่าง explicit เก็บ original values/provenance; ห้ามนำ latest value ทับทุก historical snapshot |
| CRM-CUST-021 | ไม่ bulk rewrite issued/posted documents, customer vehicle ownership, payer/consent หรือ source ledger identity; historical reads resolve lineage แบบ scoped และคงต้นทาง |
| CRM-CUST-022 | receivables/advances/credit accounts/loyalty balances ยังมี source identity เดิม merge ไม่ offset หนี้หรือรวม credit limit/แต้มอัตโนมัติ; movement/transfer แยกต้องผ่าน owner policy |
| CRM-CUST-023 | merge ไม่เปลี่ยน grants/password/user account หรือถือว่าความยินยอมการตลาดของ record หนึ่งใช้กับอีก record; contact purpose/restrictions ต้องรักษาต้นทาง |
| CRM-CUST-024 | merge mutation/lineage/audit/idempotency commit atomic; replay request เดิมไม่ย้ายข้อมูลหรือสิทธิ์ซ้ำ หากพบ unresolved material conflicts ให้ Blocked |
| CRM-CUST-025 | unmerge เป็น scope เพิ่มที่ต้องมี provenance และตรวจรายการหลัง merge ถ้ากู้ lineage ไม่ได้ห้าม auto-split ไม่รับประกัน undo จาก soft delete เพียงอย่างเดียว |

หากจำเป็นต้องปรับ foreign references ในโมเดลอื่น ให้ใช้ explicit owner migration/contracts ตาม approved design ไม่ให้ CRM update ตารางทุกโมเดลเอง
Customer merge ไม่ใช่ vehicle merge ตามหัวข้อ 55; รวมลูกค้าไม่สร้าง/รวมรถ เปลี่ยนกรรมสิทธิ์ หรือโอนสิทธิ์รับของ custody โดยอัตโนมัติ

## 5. ความเป็นส่วนตัวและการเข้าถึง

| Rule ID | กฎออกแบบ |
| --- | --- |
| CRM-CUST-026 | กำหนด field purpose/required status/ผู้เห็น แยก view/edit/export/merge/privacy permissions; เจ้าหน้าที่หน้าร้านเห็นเฉพาะข้อมูลจำเป็น |
| CRM-CUST-027 | contact verification, lawful-purpose/basis และ marketing consent เป็นคนละมิติ ไม่บังคับยอมรับการตลาดเพื่อรับบริการ และไม่ถือว่า tick ยินยอมอนุญาตทุก purpose |
| CRM-CUST-028 | consent/preference record เก็บ purpose/channel/policy version/source/effective time/evidence และ withdrawal; เปลี่ยนเบอร์หรือ merge ไม่โอน consent อัตโนมัติ |
| CRM-CUST-029 | ถอน marketing consent หยุดส่งการตลาดใหม่ตาม policy ไม่ยกเลิกคำสั่งซ่อมหรือการติดต่อเรื่องธุรกรรมที่จำเป็นโดยไร้การประเมิน purpose |
| CRM-CUST-030 | preview/search/export/notification/link ต้องตรวจ Company/Branch และ field permissions ปัจจุบัน ไม่เผย national identifier/เอกสาร/ข้อมูลชำระเงินในผลค้นหาทั่วไป |
| CRM-CUST-031 | log/audit redaction และ export authorization/audit จำกัดข้อมูลตาม purpose; ไฟล์ export/เอกสารส่วนตัวไม่เป็น public objects |
| CRM-CUST-032 | คำขอเข้าถึง/แก้ไข/ลบ/ปกปิดข้อมูลต้องตรวจตัวตนและ scope ประเมิน retention/ข้อจำกัด/เอกสารธุรกิจตามนโยบายที่ยืนยัน ไม่ลบ invoice/audit หรือ anonymize แบบทำลาย reconciliation อัตโนมัติ |
| CRM-CUST-033 | master correction กับ immutable business snapshots ต้องมี correction lineage และบันทึกผลกระทบตาม owner contracts; privacy action มี case/status/reason ไม่อ้างว่าทำเสร็จก่อนตรวจครบ |

นโยบายฐานการใช้ข้อมูล ระยะเก็บ สิทธิการร้องขอ ข้อยกเว้น/ข้อผูกพัน และการติดต่อการตลาดต้องยืนยันสำหรับกิจการจริง แบบออกแบบนี้ไม่กำหนดระยะหรือข้อสรุปกฎหมายแทนผู้มีอำนาจ

## 6. UI และข้อมูลเชิงออกแบบ

หน้าจอ:
- รายการลูกค้า filter/search ตาม scope; masked fields ตามสิทธิ์
- รายละเอียดแท็บข้อมูลหลัก ผู้ติดต่อ ความสัมพันธ์/ผู้ชำระ ประวัติรถ/งานและ privacy preferences
- duplicate review เปรียบเทียบสอง record มี impact preview และ canonical selection
- privacy request case แยกจาก ordinary customer edit; เพิ่มหน้าจอเฉพาะ scope ที่ร้องขอ

Proposed logical records:
Customer, CustomerContact, ContactMethod, Address, CustomerRelationship,
CustomerMergeLineage/MergeOperation, CustomerPreferenceEvidence/PrivacyRequest ตาม need ของ Feature
ไม่สร้างทุกตาราง/หน้าจอทันที Reuse party/contact model เดิมหากมี
Customer company-scope, related FKs ต้องไม่ cross-company; unique CompanyId/CustomerCode และ candidate indexes ตาม query
Version strategy MariaDB-compatible; group/financial/vehicle writes ใช้ contracts ไม่สร้าง DB bypass

## 7. Permissions และ API outline — Proposed

crm.customers.read/create/update/deactivate, crm.contacts.manage,
crm.customers.merge, crm.customers.export, crm.customers.privacy.manage
ใช้ permission codes จริงของโปรเจกต์หากมี; ไม่กำหนด role grants ให้ใครอัตโนมัติ

| Method / route | Action |
| --- | --- |
| GET /api/v1/crm/customers | scoped/paginated/masked search |
| POST /api/v1/crm/customers | create พร้อม duplicate validation |
| GET /api/v1/crm/customers/{id} | authorized detail/history |
| PUT /api/v1/crm/customers/{id} | revision-aware master update |
| POST /api/v1/crm/customers/{id}/deactivate | stop future use ไม่ลบ history |
| POST /api/v1/crm/customers/{id}/contacts | add authorized contact relationship |
| PUT /api/v1/crm/customers/{id}/contacts/{contactId} | update/end relationship ตาม version |
| POST /api/v1/crm/customers/duplicate-preview | candidate/impact ที่ scope อนุญาต |
| POST /api/v1/crm/customers/merge | explicit source/target/reason/version/idempotency |
| POST /api/v1/crm/customers/{id}/privacy-requests | verified case intake ตาม policy |

ใช้ established API conventions, validation และ error codes ของ 39 ปฏิเสธ invalid ID/scope/stale version/cycle/material conflicts โดยไม่เผย record ข้ามบริษัท
payer allocations/credit/refund ใช้ API ของ Billing ไม่เพิ่ม balance mutations ใน CRM endpoints

## 8. Dependencies

| Feature | อ่านเพิ่มเติม |
| --- | --- |
| Identity, permissions, scoped access | [Auth](02-authentication.md), [Company](03-company-branch.md) |
| Vehicle ownership/merge | [CRM / Vehicle](05-crm-vehicle.md) — 48/55 |
| service customer/approval/removed parts | [WorkOrders](08-quotation-work-order.md) — 47/61 |
| payer/insurer split, credit/refunds | [Billing](11-billing-payment.md) — 49/53 |
| tax party snapshots | [Tax](12-tax.md) — 49/54 |
| retail customer/payer/settlement | [POS](14-pos.md) — 50 |
| points/account identity | [Loyalty](15-loyalty.md); เฉพาะเมื่อ feature นั้นมีจริง |
| import duplicate policies | [Import](16-excel-import.md) — 39 |
| messages/marketing restrictions | [Notification](NOTIFICATION-I18N-DESIGN.md) |
| report customer lineage/privacy | [Reporting](20-dashboard-reporting.md) |

## 9. Notification ไทย/อังกฤษ — Proposed templates

| Key | ไทย | English |
| --- | --- | --- |
| crm.customer_duplicate_candidate | พบข้อมูลลูกค้าที่อาจซ้ำ — ตรวจสอบข้อมูลเดิมก่อนสร้างใหม่ | Possible duplicate customer — Review the existing record before creating a new one. |
| crm.customer_merge_blocked | ยังรวมลูกค้าไม่ได้ — มีข้อมูลขัดแย้งที่ต้องให้ผู้มีสิทธิ์ตรวจสอบ | Customer merge blocked — An authorized reviewer must resolve conflicting details. |
| crm.customer_merged | รวมข้อมูลลูกค้าแล้ว — ใช้รหัสหลักสำหรับรายการใหม่ ประวัติเดิมยังคงอยู่ | Customer records merged — Use the primary record for new transactions. Historical records are preserved. |
| crm.customer_inactive | ลูกค้านี้ปิดใช้งานแล้ว — ตรวจสอบกับผู้มีสิทธิ์ก่อนสร้างรายการใหม่ | This customer is inactive — Check with an authorized user before creating a new transaction. |
| crm.payer_review_required | ต้องตรวจผู้ชำระเงินและผู้รับเอกสาร — การเปลี่ยนผู้จ่ายไม่เปลี่ยนผู้รับเอกสารอัตโนมัติ | Review the payer and document recipient — Changing the payer does not automatically change the document recipient. |
| crm.privacy_request_received | รับคำขอเกี่ยวกับข้อมูลส่วนบุคคลแล้ว — อยู่ระหว่างตรวจสอบ ยังไม่ได้ลบหรือแก้ข้อมูล | Privacy request received — It is under review. No data has been deleted or changed yet. |

ไม่ใส่ tax/national identifiers, account balances หรือ private contacts ใน notification previews และ generic errors
ข้อความ merge สำเร็จต้องออกจาก committed outcome ตาม Notification outbox rules

## 10. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario |
| --- | --- |
| CRM-AC01 | Individual/Organization validation, Draft required fields และ unique code ตาม company ถูกต้อง |
| CRM-AC02 | ลูกค้าชื่อ/โทร/อีเมลเดียวกันเป็น candidate ไม่ถูก auto-merge หรือเผยข้ามบริษัท |
| CRM-AC03 | contact/payer/owner/service customer เป็นคนละบทบาท การจ่ายไม่ให้สิทธิ์รับของหรือดู history เอง |
| CRM-AC04 | แก้ master/contact/address ไม่เปลี่ยน posted document/customer snapshot หรือ vehicle ownership |
| CRM-AC05 | split insurer/customer allocation ไม่เกิน eligible charge และไม่ duplicate invoice/revenue |
| CRM-AC06 | inactive ห้าม new use ตาม policy แต่ historical/refund/receivable access ยังผ่าน owner contract |
| CRM-AC07 | merge preview กับ confirm มี concurrent edit: stale version conflict/revalidate ไม่ทับข้อมูล |
| CRM-AC08 | merge ข้ามบริษัท/self/cycle/concurrent A→B,B→A ถูกป้องกัน |
| CRM-AC09 | merge replay และ fault ก่อน commit: lineage/audit/idempotency atomic ไม่เพิ่ม grants/usage |
| CRM-AC10 | historical documents/source ledger IDs/vehicle/custody/party snapshots คงเดิมหลัง merge |
| CRM-AC11 | credit/advance/loyalty balances และ consent ไม่รวม/offset เอง; lookup target ไม่เพิ่ม access |
| CRM-AC12 | unmerge หลังมีรายการใหม่ที่ provenance ไม่พอ: ไม่ auto-split |
| CRM-AC13 | เปลี่ยน contact/ถอน marketing consent: ไม่ยกเลิก service หรือสร้าง consent ให้ช่องทางใหม่ |
| CRM-AC14 | export/search/detail/notification ถูกตรวจสิทธิ์และ field masking; cross-scope ไม่รั่ว |
| CRM-AC15 | privacy request ที่ไม่ผ่าน verification ไม่ได้ข้อมูลผู้อื่น; request received ไม่ใช่ fulfilled |
| CRM-AC16 | privacy action ติด retention/financial references: case ระบุข้อจำกัด ไม่ cascade delete history |
| CRM-AC17 | malicious names/contact content ถูก escape; private document links ไม่เป็น public |
| CRM-AC18 | import duplicates ใช้ owner rules/scope และ confirm replay ไม่สร้าง customer/merge ซ้ำ |
| CRM-AC19 | reports ตาม merged lineage ไม่ double-count และแยก historical payer/balance identities |
| CRM-AC20 | Thai/English messages/accessibility และ status/action ตรงกับ verified outcome |

ใช้ pinned MariaDB สำหรับ uniqueness/FK/concurrency/transaction และ actual API scope checks ตาม Shared Core

## 11. Decisions ก่อน implementation ที่ได้รับผล

- customer minimum fields, identity normalization และ identifier uniqueness ที่ยืนยัน
- role/field permissions, cross-branch visibility, contact authority และ third-party payer evidence
- duplicate score/rules, manual merge approval, field precedence และ affected financial/loyalty lineage
- draft/active/inactive lifecycle และ allowed operations ต่อ inactive/merged records
- billing responsibility/split basis, credit/refund destination approvals และ tax-party validation
- purpose/basis/consent/retention/privacy verification และนโยบาย correction/anonymization ที่ยืนยันจริง
- external marketing channels/unmerge/customer self-service เป็น scope เพิ่ม ไม่สร้างอัตโนมัติ

## 12. Prompt สำหรับออกแบบ

Mode: DISCOVERY_ONLY
Feature: [one CRM customer outcome].
Read 00-shared-core.md, 05-crm-vehicle.md and CRM-CUSTOMER-RULES.md.
Read relevant WorkOrders/Billing/Tax contracts; do not change Vehicle rules implicitly.
Complete section 40; preserve confirmed user scope and proposed lifecycle/merge/privacy policies.
Separate customer type, contact authority, vehicle owner, service customer and payer allocation.
Define company-safe duplicate review, explicit merge lineage and immutable document snapshots.
Do not combine credit, points, consent, grants or vehicle ownership by merging customers.
Map relevant CRM-CUST rules and CRM-AC01–20 to tests and record unresolved decisions.
Return schema/API/UI and bilingual samples; do not implement or merge actual customer records.