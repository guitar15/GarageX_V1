# GarageX — Authentication

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Auth

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Menu และสิทธิ์เข้าถึง

อ่าน [Menu CRUD และสิทธิ์เข้าถึง — Design v1.0](MENU-ACCESS-DESIGN.md) เมื่อ Feature เกี่ยวกับเมนู ขอบเขตเพิ่ม/ลบ/แก้/กำหนดสิทธิ์เป็นคำขอผู้ใช้ ส่วน schema/API/พฤติกรรมเป็นข้อเสนอออกแบบเพิ่มเติม ไม่ใช่ส่วนที่คัดจาก Master

ใช้เมื่อให้สิทธิ์หน้าจอหรือเปลี่ยน role grants ที่มีผลต่อ navigation: ส่ง effective permissions ผ่าน contract และกำหนด invalidation/session freshness ไม่สร้าง menu ACL ซ้ำ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อพ้นสภาพ/กลับเข้าทำงาน: HR employment ไม่ใช่ user identity; session/grants revoke ผ่าน Auth ตาม effective workflow ไม่ลบประวัติหรือมอบ payroll view ให้ technical admin อัตโนมัติ

## แบบออกแบบเพิ่มเติม — Authentication lifecycle

อ่าน [Authentication Lifecycle — Design v1.0](AUTHENTICATION-LIFECYCLE-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตหกเรื่องมาจากคำขอผู้ใช้วันที่ 2026-10-09 ส่วน policy values/schema/API เป็นข้อเสนอที่ต้องเลือกก่อน implementation

แบบออกแบบเฉพาะสำหรับ create/invite/recover/disable-close/session lifetime/lockout รวม scope, identity proof, atomic token use และ effective revocation

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

ใช้เมื่อ membership move/Closing/Closed มีผล: revalidate branch context/session revision ไม่คัด privileged grants หรือปิดบัญชีทุกบริษัทเอง

## ข้อกำหนดเพิ่มเติม — Production Operations

อ่าน [Production Operations](PRODUCTION-OPERATIONS-RULES.md) เมื่อ Feature กระทบ deployment/recovery/configuration หรือ release gates ใช้ actual evidence และ owner contracts; ค่า POLICY-16 ยัง Pending ไม่ถือว่า production-ready และไม่อนุญาต deploy อัตโนมัติ

## ข้อกำหนดเพิ่มเติม — นโยบายตั้งค่าจากหลังบ้าน

อ่าน [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) เมื่อ Feature กระทบสูตรบัญชี ภาษี ส่วนลด เครดิต หรือสายอนุมัติ ให้ผู้มีสิทธิ์ตั้งค่าผ่าน owner contracts พร้อม revision/effective dates/approval/snapshot; ค่าจริงและ authority ยังต้องยืนยัน

## ข้อกำหนดจากต้นฉบับ
## 15. Multi-company / Multi-branch Rules

All relevant data must apply:

```text
CompanyId
BranchId
```

Never trust CompanyId or BranchId from request payload without authorization validation.

Protected flow:

```text
Authentication
→ Permission
→ Company Scope
→ Branch Scope
→ Validation
→ Business Logic
```

---

## 16. Audit Rules

Important business actions require Audit Log.

Audit actions include:

- CREATE
- UPDATE
- DELETE
- ACTIVATE
- DEACTIVATE
- APPROVE
- REJECT
- POST
- REVERSE
- PAY
- REFUND
- ISSUE_STOCK
- RETURN_STOCK
- UPLOAD
- IMPORT_CONFIRM
- PERMISSION_DENIED

Audit logs are append-only.

Do not create update/delete endpoints for audit logs.

---

## 19. Idempotency Rules

Critical commands must protect against duplicate requests.

Examples:

- Payment confirmation
- POS sale
- Accounting posting
- Goods Receipt confirmation
- External callbacks

Use appropriate:

- unique business key
- idempotency key
- unique constraint
- processed source record

---

## 37. Tenant Scope and Security Invariants

Classify every table as global reference, company-scoped, or branch-scoped. Do not require BranchId on naturally company-level records; document the choice. Never use an arbitrary null scope to imply unrestricted access.

Resolve scope from authenticated membership and validate any selected company/branch. Check related IDs belong to the authorized scope. Use composite unique keys and foreign keys including CompanyId where appropriate to prevent cross-company relationships. Query filters are defense in depth, not the sole authorization mechanism.

Apply scope to ORM queries, Dapper SQL, jobs, exports, imports, media object access, idempotency keys and cache keys. Permission changes must have an explicit invalidation/session policy. Background jobs carry a validated tenant context; there is no implicit all-company fallback.

Use proven password hashing/authentication components. Hash refresh tokens at rest, rotate atomically, handle replay/revocation, and avoid logging tokens/passwords. Validate token issuer, audience, signing and expiry. Define rate limits for sensitive endpoints and allowed CORS origins. Never invent an administrator account that bypasses all company boundaries. Any authorized platform-administration capability is separate, explicit and audited.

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

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/02-authentication.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Authentication
Owning module: Auth
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For account/invitation/recovery/session/lockout features, read AUTHENTICATION-LIFECYCLE-RULES.md and resolve the affected security policies.
For HR/payroll integration, read the relevant parts of HR-BUSINESS-RULES.md; preserve Proposed status and select one authorized feature.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
For navigation menu CRUD/access features, read MENU-ACCESS-DESIGN.md and the relevant Auth/Company contracts.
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