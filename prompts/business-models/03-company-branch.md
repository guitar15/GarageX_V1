# GarageX — Company / Branch

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Company

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Menu และสิทธิ์เข้าถึง

อ่าน [Menu CRUD และสิทธิ์เข้าถึง — Design v1.0](MENU-ACCESS-DESIGN.md) เมื่อ Feature เกี่ยวกับเมนู ขอบเขตเพิ่ม/ลบ/แก้/กำหนดสิทธิ์เป็นคำขอผู้ใช้ ส่วน schema/API/พฤติกรรมเป็นข้อเสนอออกแบบเพิ่มเติม ไม่ใช่ส่วนที่คัดจาก Master

ใช้เมื่อตรวจ company membership และ branch context สำหรับ tree เมนู ต้องป้องกัน cross-company parent/links และ client/cache ข้าม scope

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อย้ายบริษัท/ช่วยงานต่างสาขา: คง employer/source scope และ effective assignment ไม่เปลี่ยน CompanyId ธุรกรรมเก่าเพื่อย้ายประวัติ

## แบบออกแบบเพิ่มเติม — Authentication lifecycle

อ่าน [Authentication Lifecycle — Design v1.0](AUTHENTICATION-LIFECYCLE-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตหกเรื่องมาจากคำขอผู้ใช้วันที่ 2026-10-09 ส่วน policy values/schema/API เป็นข้อเสนอที่ต้องเลือกก่อน implementation

ใช้เมื่อเชิญผู้ใช้/ย้ายหรือถอน membership: Company scope ไม่ใช่ global identity ownership การถอนบริษัทหนึ่งไม่ปิดบัญชีทุกบริษัทอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

Company owns effective branch lifecycle/membership moves และ closure case; outstanding owners คงเอกสาร/ยอด/source branch แยกจากสิทธิ์สมาชิก

## แบบออกแบบเพิ่มเติม — Admin Master Data

อ่าน [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md) ตาม Feature รายการ/fields/lifecycle เป็นแบบเสนอ ใช้ owner contracts และ required permissions ไม่สร้าง CRUD ข้ามตาราง

company/branch master actions ใช้ lifecycle/closure/readiness ไม่ generic deactivate/delete เพื่อข้ามเอกสารค้างหรือ membership guards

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

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/03-company-branch.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Company / Branch
Owning module: Company
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For master-data administration, read ADMIN-MASTER-DATA-RULES.md and resolve POLICY-15 per owner, required fields, permissions and reference-safe lifecycle.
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