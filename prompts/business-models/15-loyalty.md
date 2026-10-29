# GarageX — Loyalty

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Loyalty

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

ใช้เมื่อ member/customer merge: points/account identity ยังเป็น ledger ของ Loyalty ห้ามรวมแต้ม/ระดับ/consent อัตโนมัติ; actual Loyalty policies ยังต้องกำหนด

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

Loyalty owns member/ledger/lots/tier/policy; source billing/CRM/branch guards ใช้ owner contracts ไม่แจกแต้มจาก UI หรือรวมยอดจาก CRM merge เอง

## ข้อกำหนดจากต้นฉบับ
## 17. Transaction Rules

Use MariaDB transactions for workflows that must be atomic.

Examples:

- Work Order parts issue
- Goods Receipt
- Stock Transfer
- Payment Confirmation
- POS Sale
- POS Return
- Accounting Posting
- Loyalty Redemption
- Import Confirmation

Example:

```text
Begin Transaction
→ Validate
→ Update Source
→ Update Balance
→ Insert Movement
→ Create Accounting/Ledger Records
→ Commit Preparation
```

Any critical failure:

```text
Rollback
```

---

## 18. Concurrency Rules

Critical concurrency areas:

- stock balance
- document sequence
- payment
- POS sale
- accounting posting
- loyalty points

Never use unsafe:

```text
SELECT quantity
→ calculate
→ UPDATE
```

without locking or atomic condition.

Stock example:

```sql
UPDATE inv_stock_balances
SET available_qty = available_qty - @qty
WHERE stock_balance_id = @id
  AND available_qty >= @qty;
```

Require @qty > 0 before executing. Add authorized CompanyId and BranchId predicates and identify the warehouse/item balance uniquely. Execute this update and its stock movement in the same transaction.

Affected rows = 0 means no eligible row was updated; it does not prove insufficient stock. Distinguish missing or out-of-scope balances, stale state, and insufficient quantity without exposing another tenant's data. `available_qty` is only illustrative: define on-hand, reserved, and available quantity invariants first.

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

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/15-loyalty.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Loyalty
Owning module: Loyalty
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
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