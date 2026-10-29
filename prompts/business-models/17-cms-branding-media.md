# GarageX — CMS / Branding / Media

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: CMS

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อเสนอเพิ่มเติม — CMS และโปรโมชัน

อ่าน [CMS และโปรโมชัน — Proposal v1.0](CMS-PROMOTION-RULES.md) ตาม Feature ที่เกี่ยวข้อง แหล่งคือข้อเสนอของผู้ใช้วันที่ 2026-10-09 เป็นเอกสารเสริม ไม่ใช่ข้อกำหนดที่คัดจาก Master v2.17 และยังไม่ใช่นโยบายที่ยืนยัน

ใช้เมื่อทำข้อมูลร้าน แบนเนอร์ บริการประชาสัมพันธ์ และสร้าง/Preview/Publish โปรโมชันหน้าเดียว กฎเฉพาะอยู่ในเอกสารเสริม ห้ามถือราคาเริ่มต้นเป็นราคาขาย POS

ใช้ [CMS](17-cms-branding-media.md), [POS](14-pos.md), [Billing](11-billing-payment.md) และ [Reporting](20-dashboard-reporting.md) เฉพาะ dependency ของ Feature การอ่านลิงก์ไม่อนุญาตให้เริ่มพัฒนาทุกโมเดล

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Service Catalog

อ่าน [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md) ตาม Feature ขอบเขตรหัส/หน่วย/ชั่วโมงมาตรฐาน/รุ่นราคา/เปิด–ปิดมาจากคำขอผู้ใช้ ส่วน effective pricing/lifecycle/API/policy values เป็นแบบเสนอ

CMS เรียกข้อมูลบริการเพื่อประชาสัมพันธ์ผ่าน Service contract ราคาเริ่มต้นไม่แก้ effective sale price หรือ StandardHours ที่เอกสารอ้างแล้ว

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

โปรโมชันไม่ร่วมส่วนลดสมาชิกตามค่าเริ่มต้นที่เสนอ; classify points benefit และ stacking ก่อนให้แลกร่วม ห้าม bypass ด้วยการเรียกแต้มว่า cash payment

## ข้อกำหนดเพิ่มเติม — Production Operations

อ่าน [Production Operations](PRODUCTION-OPERATIONS-RULES.md) เมื่อ Feature กระทบ deployment/recovery/configuration หรือ release gates ใช้ actual evidence และ owner contracts; ค่า POLICY-16 ยัง Pending ไม่ถือว่า production-ready และไม่อนุญาต deploy อัตโนมัติ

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

## 39. API, Import and Operational Conventions

Use existing API conventions where present. For a new API, document versioned routes, stable machine-readable error codes, correlation IDs, validation errors and appropriate HTTP statuses. Use a consistent ProblemDetails-style error contract; never return HTTP 200 for failed operations. Do not expose stack traces or sensitive identifiers.

Define bounded pagination, permitted sort/filter fields, cancellation, maximum request sizes and timeout behavior. API timestamp format and business date semantics must be explicit. OpenAPI output must match actual implementation; verify the supported document version rather than labeling unsupported output as 3.1.

For Excel imports: upload → preview/validate → confirm → result report. Define duplicate handling, scope validation, template version, batch limits and atomic versus partial-success policy before implementation. Revalidate state and permissions on confirm, use owner-module contracts, and prevent repeated confirmation. Protect against oversized/untrusted uploads and spreadsheet formula injection in exported user text.

For media: authorize ownership, limit file size and accepted content types, validate content rather than trusting extensions, use safe generated object names and keep private objects private. Review dependency licenses and security advisories before adopting optional processing packages.

## 45. Frontend — Tailwind CSS Blue and White Light Theme

### Scope and framework

Frontend is now included alongside the existing .NET/MariaDB backend. Use Tailwind CSS for styling. Reuse the frontend framework and component conventions if the repository already contains them. For a new repository, propose and record the framework choice during Bootstrap; Tailwind is a styling requirement, not a framework selection. Keep frontend source in a distinct folder such as `frontend/garagex-web/`, adapting to existing conventions.

The default and required appearance is a bright light theme with blue primary accents and white surfaces. Dark mode is outside the current scope. Do not change the backend architecture or place authoritative financial calculations in the browser.

### Design tokens

Use semantic tokens consistently across pages. The following hex values define the intended palette; map them to the installed Tailwind version using its supported configuration mechanism.

| Token | Color | Usage |
| --- | --- | --- |
| Primary | #2563EB | Main actions, links and selected navigation |
| Primary hover | #1D4ED8 | Hover and pressed emphasis |
| Primary strong | #1E40AF | Strong blue text and emphasis |
| Primary subtle | #EFF6FF | Active navigation and contextual backgrounds |
| Page background | #F8FAFC | Main canvas |
| Surface | #FFFFFF | Cards, forms, sidebar and header |
| Main text | #0F172A | Headings and important values |
| Secondary text | #475569 | Supporting text |
| Decorative border | #E2E8F0 | Card and table separators |
| Control border | #64748B | Input boundaries where needed for contrast |
| Success | #15803D | Success indicators with text/icon |
| Warning | #A16207 | Warning indicators with text/icon |
| Error | #B91C1C | Validation and destructive actions |

Validate actual foreground/background combinations for accessibility. Decorative border color is not sufficient for every interactive control. Do not use color alone to communicate status.

### Layout and components

- Desktop: white sidebar, white top bar, light canvas, blue active navigation and restrained shadows. Show current company and branch clearly; a scope selector must offer only authorized memberships.
- Mobile: collapsible navigation, readable stacked sections and touch-friendly controls. Test at approximately 360px, 768px and 1440px viewport widths.
- Use consistent spacing, rounded corners, readable typography and restrained visual density. Support Thai and English text rendering without clipping; preserve existing localization conventions.
- Main action: blue background with white text. Secondary action: white surface with visible border. Destructive actions use error styling and explicit labels.
- Forms: visible labels, required indicators, inline errors, disabled/submitting states and server validation feedback. Never use placeholder text as the only label.
- Tables: server-side pagination/filtering when supported, visible sort state, right-aligned amounts and aligned numeric columns. On small screens use an intentional horizontal-scroll table or suitable cards without hiding essential actions.
- Reuse components for buttons, inputs, selects, badges, dialogs, cards, tables, pagination and loading states. Do not introduce multiple competing UI libraries.
- Display money, dates and quantities according to the API contract and locale. Treat server-calculated financial values as authoritative.

### Behavior and integration

Every implemented screen includes loading, empty, success, validation-error, forbidden and recoverable failure states where applicable. Preserve entered data on recoverable errors. Avoid double submission, and reuse the original idempotency key on a retry of the same operation as defined by the API contract.

UI permission checks improve usability; backend authorization remains mandatory. Handle session expiration and company/branch changes explicitly; cancel or ignore stale requests and clear scoped client caches to prevent displaying a previous company's data. Do not expose signing keys or backend secrets in frontend configuration.

Define token/session storage, refresh behavior and CSRF protection as appropriate to the chosen integration architecture. Do not default to insecure persistent token storage without reviewing the threat model.

### Documentation and verification

Create or update `docs/UI-DESIGN.md` with palette, components, layout, responsive behavior and implemented screens. Record frontend framework, Tailwind version and package manager in DEPENDENCIES.md and commit the appropriate lockfile. Verify compatibility during Bootstrap instead of assuming a particular Tailwind configuration syntax.

For frontend changes, run available lint/typecheck/build commands, test critical user flows and inspect the affected screens at desktop and mobile sizes. Verify keyboard navigation, visible focus, label associations and contrast (WCAG AA targets: 4.5:1 normal text, 3:1 large text and relevant non-text controls). Record unexecuted visual/browser checks honestly under section 42.

Acceptance criteria:

1. Implemented pages use the blue/white light theme consistently.
2. Navigation and forms are usable on desktop and mobile without unintended page overflow.
3. Required UI states and API error handling are implemented.
4. No financial rule or authorization boundary relies only on frontend enforcement.
5. Applicable frontend builds and critical interaction checks pass with evidence.

### Ready-to-use frontend feature prompt

```text
Use GarageX Master Prompt v2.17. Mode: IMPLEMENT.
Feature/screens: [authorized screens and workflow]
Use Tailwind CSS and the blue/white light theme in section 45.
Reuse the existing frontend framework and shared components.
Implement responsive layouts, accessible controls and all applicable UI states.
Connect to the actual authorized API contract; do not present mock data as live.
Preserve Company/Branch scope and server-side financial calculations.
Run relevant build and interaction checks, inspect desktop/mobile layouts,
and update UI-DESIGN.md and PROGRESS.md with evidence and limitations.
Do not add unrelated screens or deploy without authorization.
```


Section 47 contains the proposed job-order business model; preserve its proposal status when coordinating UI and workflow design.

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/17-cms-branding-media.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: CMS / Branding / Media
Owning module: CMS
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
For service codes/units/standard hours/effective prices/activation, read SERVICE-CATALOG-RULES.md and preserve document snapshots.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
For CMS shop content or promotions, read CMS-PROMOTION-RULES.md; preserve Proposed status and resolve affected decisions.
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