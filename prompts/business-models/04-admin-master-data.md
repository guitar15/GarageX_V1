# GarageX — Admin Master Data

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Admin

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Admin Master Data

อ่าน [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md) ตาม Feature รายการ/fields/lifecycle เป็นแบบเสนอ ใช้ owner contracts และ required permissions ไม่สร้าง CRUD ข้ามตาราง

Admin เป็น hub/facade ให้ owner contracts เท่านั้น catalog ระบุ owner/scope/required fields/permissions/reference guards รายชนิด ไม่มี universal table CRUD

## ข้อกำหนดเพิ่มเติม — นโยบายตั้งค่าจากหลังบ้าน

อ่าน [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) เมื่อ Feature กระทบสูตรบัญชี ภาษี ส่วนลด เครดิต หรือสายอนุมัติ ให้ผู้มีสิทธิ์ตั้งค่าผ่าน owner contracts พร้อม revision/effective dates/approval/snapshot; ค่าจริงและ authority ยังต้องยืนยัน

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

## 37. Tenant Scope and Security Invariants

Classify every table as global reference, company-scoped, or branch-scoped. Do not require BranchId on naturally company-level records; document the choice. Never use an arbitrary null scope to imply unrestricted access.

Resolve scope from authenticated membership and validate any selected company/branch. Check related IDs belong to the authorized scope. Use composite unique keys and foreign keys including CompanyId where appropriate to prevent cross-company relationships. Query filters are defense in depth, not the sole authorization mechanism.

Apply scope to ORM queries, Dapper SQL, jobs, exports, imports, media object access, idempotency keys and cache keys. Permission changes must have an explicit invalidation/session policy. Background jobs carry a validated tenant context; there is no implicit all-company fallback.

Use proven password hashing/authentication components. Hash refresh tokens at rest, rotate atomically, handle replay/revocation, and avoid logging tokens/passwords. Validate token issuer, audience, signing and expiry. Define rate limits for sensitive endpoints and allowed CORS origins. Never invent an administrator account that bypasses all company boundaries. Any authorized platform-administration capability is separate, explicit and audited.

## 39. API, Import and Operational Conventions

Use existing API conventions where present. For a new API, document versioned routes, stable machine-readable error codes, correlation IDs, validation errors and appropriate HTTP statuses. Use a consistent ProblemDetails-style error contract; never return HTTP 200 for failed operations. Do not expose stack traces or sensitive identifiers.

Define bounded pagination, permitted sort/filter fields, cancellation, maximum request sizes and timeout behavior. API timestamp format and business date semantics must be explicit. OpenAPI output must match actual implementation; verify the supported document version rather than labeling unsupported output as 3.1.

For Excel imports: upload → preview/validate → confirm → result report. Define duplicate handling, scope validation, template version, batch limits and atomic versus partial-success policy before implementation. Revalidate state and permissions on confirm, use owner-module contracts, and prevent repeated confirmation. Protect against oversized/untrusted uploads and spreadsheet formula injection in exported user text.

For media: authorize ownership, limit file size and accepted content types, validate content rather than trusting extensions, use safe generated object names and keep private objects private. Review dependency licenses and security advisories before adopting optional processing packages.

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/04-admin-master-data.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Admin Master Data
Owning module: Admin
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For master-data administration, read ADMIN-MASTER-DATA-RULES.md and resolve POLICY-15 per owner, required fields, permissions and reference-safe lifecycle.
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