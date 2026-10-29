# GarageX — Notification

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Notifications

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อแจ้งกะ/เวลาไม่ครบ/ลา/Payroll/payout: ใช้ template ไทย/อังกฤษใน HR supplement ตรวจ own/team scope ไม่แสดง salary/bank data ใน preview และ Unknown ไม่เท่ากับ Failed

## แบบออกแบบเพิ่มเติม — Authentication lifecycle

อ่าน [Authentication Lifecycle — Design v1.0](AUTHENTICATION-LIFECYCLE-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตหกเรื่องมาจากคำขอผู้ใช้วันที่ 2026-10-09 ส่วน policy values/schema/API เป็นข้อเสนอที่ต้องเลือกก่อน implementation

ใช้เมื่อแจ้ง invitation/password/session/security: generic Thai/English messages ไม่เผย account existence/password/token; security-link delivery ต้องแยก secret protection จาก ordinary inbox

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

ใช้เมื่อแจ้งลูกค้า/merge/privacy/marketing: recipient authority/purpose/consent แยกกัน ตรวจ current scope ไม่ใส่ identifiers/contacts/balances ใน preview

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

แจ้ง closing/blockers/membership moves จาก verified effective events; ผู้รับดูได้เฉพาะ authorized owner items และ Complete ไม่เกิดจาก checklist snapshot เก่า

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

แจ้ง earned/pending/expiry/return-review ตาม committed ledger states ภาษาไทย/อังกฤษและ recipient scope ไม่เผยยอดสมาชิกอื่น

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

import partial/failed/success messages ใช้ committed unit counts ไม่ validated counts; error-export failure ไม่ rerun import หรือส่ง false success

## ข้อกำหนดเพิ่มเติม — Production Operations

อ่าน [Production Operations](PRODUCTION-OPERATIONS-RULES.md) เมื่อ Feature กระทบ deployment/recovery/configuration หรือ release gates ใช้ actual evidence และ owner contracts; ค่า POLICY-16 ยัง Pending ไม่ถือว่า production-ready และไม่อนุญาต deploy อัตโนมัติ

## ข้อกำหนดจากต้นฉบับ
## 35. Module Ownership and Persistence Boundaries

| Module | Primary ownership |
| --- | --- |
| Auth | Identity, sessions, refresh tokens and authorization policies |
| Company | Companies, branches and user scope membership |
| Admin | Administrative operations over owner-provided contracts; no universal table bypass |
| CRM | Customers, vehicles and ownership relationships |
| Service | Service/labor catalog and service definitions |
| WorkOrders | Quotations, work order lifecycle and consumed-service/part references |
| Inventory | Items, warehouses, reservations, balances and stock movements |
| Purchasing | Suppliers, purchase orders and goods receipt workflow |
| Billing | Commercial billing documents, receipts and payment allocation |
| Tax | Required tax document lifecycle and tax-specific rules |
| Accounting | Chart of accounts, periods, journal entries and posting rules |
| POS | Retail checkout orchestration through Inventory and Billing contracts |
| Loyalty | Point ledger and redemption |
| HR | Workforce records; payroll only if explicitly scoped |
| Import | Upload, preview, validation and owner-module import orchestration |
| CMS / Navigation | Branding/content/media and menu configuration |
| Notifications / Reporting | Delivery processing and authorized read models |

One deployable API and one primary database are retained. A single DbContext is allowed initially. Folders alone do not enforce isolation: use explicit contracts, code review and meaningful dependency checks. Keep Domain independent of Infrastructure and endpoints. Add separate assemblies only when justified by enforcement needs.

Each module owns entity configurations and table naming. Cross-module writes use contracts. Report joins may use documented read-only query services with mandatory scope filters; they must not become a backdoor for writes. Define ownership of shared documents to prevent Billing, Tax and Accounting each becoming competing sources of truth.

The top-level use case owns the transaction. Participants share the scoped DbContext/connection and transaction. SaveChanges may flush within the transaction but participant services must not independently commit it. Dapper writes, if justified, must enlist in that same transaction; use Dapper mainly for measured read needs.

## 38. Transactions, Audit, Concurrency and Idempotency

For parts issue, the required logical unit is:

Authenticate and authorize → validate request shape → begin transaction → recheck mutable work-order state and scope under the chosen concurrency strategy → reserve idempotency key → conditionally update stock → insert movement → update work-order consumption → insert business audit and idempotency outcome → commit.

Guard against a concurrent close/cancel while issuing parts, not only concurrent stock changes. Use a documented lock order or version check for all affected aggregates. Reject non-positive quantities and validate returns against previously issued quantities.

Use a MariaDB-supported optimistic concurrency token, conditional update, or justified row lock; do not assume SQL Server rowversion semantics. A zero-row update must be interpreted by context. Handle deadlocks with bounded retries of the entire safe transactional operation; do not retry arbitrary side effects or treat transient failure as insufficient stock.

Idempotency contract:

- Unique scope includes CompanyId, operation, and key; add branch/actor scope where the API contract requires it.
- Store a canonical request hash, processing outcome and safe replay result.
- Same key + same payload returns the original committed outcome after current authorization checks.
- Same key + different payload returns a documented conflict.
- Concurrent duplicate requests are resolved by a database uniqueness/locking mechanism, not only an application-level lookup.
- Persist the idempotency result and business mutation atomically. Define handling for in-progress requests, failed attempts, retention and recovery.
- Financial source uniqueness remains enforced even after a short-lived idempotency record expires.

Business audits that must exist for committed changes are inserted within the same database transaction. External delivery uses an outbox committed with the business record, retryable processing and idempotent consumers. Do not send email, finalize object-storage operations, or rely on Redis as part of an assumed MariaDB distributed transaction.

Security-denial logs use a separate reliable path and survive business rollbacks. Append-only audit APIs alone do not prove immutability: restrict database privileges, document retention and protect sensitive payloads. Avoid claiming protection against an unrestricted database administrator.

Cache remains derived data. Include scope in keys; invalidate after commit with retry/recovery when needed. Define TTL and acceptable staleness. Payment, stock and authorization decisions must not rely on unvalidated stale cached values.

## 39. API, Import and Operational Conventions

Use existing API conventions where present. For a new API, document versioned routes, stable machine-readable error codes, correlation IDs, validation errors and appropriate HTTP statuses. Use a consistent ProblemDetails-style error contract; never return HTTP 200 for failed operations. Do not expose stack traces or sensitive identifiers.

Define bounded pagination, permitted sort/filter fields, cancellation, maximum request sizes and timeout behavior. API timestamp format and business date semantics must be explicit. OpenAPI output must match actual implementation; verify the supported document version rather than labeling unsupported output as 3.1.

For Excel imports: upload → preview/validate → confirm → result report. Define duplicate handling, scope validation, template version, batch limits and atomic versus partial-success policy before implementation. Revalidate state and permissions on confirm, use owner-module contracts, and prevent repeated confirmation. Protect against oversized/untrusted uploads and spreadsheet formula injection in exported user text.

For media: authorize ownership, limit file size and accepted content types, validate content rather than trusting extensions, use safe generated object names and keep private objects private. Review dependency licenses and security advisories before adopting optional processing packages.

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/19-notification.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Notification
Owning module: Notifications
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
For account/invitation/recovery/session/lockout features, read AUTHENTICATION-LIFECYCLE-RULES.md and resolve the affected security policies.
For HR/payroll integration, read the relevant parts of HR-BUSINESS-RULES.md; preserve Proposed status and select one authorized feature.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
Preserve Confirmed / Proposal / Design Requirements status.
DISCOVERY_ONLY: return design and acceptance tests; do not edit application code.
BOOTSTRAP, if selected for Foundation: implement only section 33 and required shell.
IMPLEMENT: complete the authorized feature, relevant UI, tests and documentation.
Finish independent work when material business decisions block part of the scope.
Use owner-module contracts and authorized Company/Branch scope.
Preserve applicable atomicity, audit, concurrency and idempotency requirements.
Do not implement unrelated modules or deploy without explicit authorization.
Report Passed / Failed / Not Run / Blocked / Not Applicable with evidence.
```