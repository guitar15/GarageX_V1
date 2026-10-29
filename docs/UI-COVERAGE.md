# UI coverage audit — 2026-10-13

Updated after the user-authorized Master Data expansion. Compared the 21 models against navigation, typed owner forms/APIs and browser evidence. See MASTER-DATA-IMPLEMENTATION.md for exact scope. A screen does not prove its whole business workflow exists.

| Model | Current screen coverage | Missing screens / workflows |
| --- | --- | --- |
| 01 Foundation | System/API/database status | Operational monitoring is not a business dashboard; deployment controls remain outside current UI |
| 02 Authentication | Login, first install, change password, initial-password flow; user administration | Real password recovery, invitations, MFA, session management, lock/unlock management and configurable auth policy UI |
| 03 Company / Branch | Profile/contact/logo URL, branch create/edit, empty-branch close/reopen, membership editing | Scheduled transfers, outstanding-document closure workflow |
| 04 Admin Master Data | Five existing policy drafts + 28 typed owner masters; reference search, versioning/archive, TH/EN | Policy simulation, submit/review/approve/publish/withdraw and effective-rule selection |
| 05 CRM / Vehicle | Customers, contacts, brands/models, vehicle/energy types, register/search vehicles with duplicate identity guards | Vehicle identity/ownership changes and histories, payer roles, merge, privacy requests/consent |
| 06 Service Center | Service catalog and append-only draft price history; examples and browser flows verified | Approved price publication/resolution, customizable service units, branch eligibility, bays/appointments, capacity scheduling |
| 07 HR / Workforce | Department/position/skill, shift/calendar/day, leave/OT/compensation draft masters; employee directory with account/organization references, private audit, versioning and archive | Employment periods and effective assignment history, attendance, leave requests, OT approvals, actual pay/Payroll, offboarding |
| 08 Quotation / Work Order | Draft create/edit, service requests, confirm receipt, immutable received snapshots and event history | Estimates/approval, post-receipt lifecycle/cancel, assignment/work time, parts, QC, handover, booking, warranty/insurance |
| 09 Inventory | Item, UOM, per-item conversion, warehouse/bin draft masters | Receipts/issues, reservation, transfer, counts/freezes, adjustments, serial/lot movements |
| 10 Purchasing | Supplier and payment-term drafts | Requisition/order, receiving, supplier returns, cost/AP linkage |
| 11 Billing / Payment | Credit-policy and payment-channel drafts | Invoices/receipts, payment verification/allocation, deposits, AR/aging, credit holds, refunds, payer allocations |
| 12 Tax | Tax-policy drafts only | Tax-document issue/correction/cancellation, credit/debit notes, withholding, tax reports and reviewed rule publication |
| 13 Accounting | Account, event mapping and period drafts | Posting, approved mappings, costing/WIP, reconciliation, period closure, trial balance/statements |
| 14 POS | None | Sales/cart, authorized promotions/discounts, payment, held bills, reservation/count guards, refund/return |
| 15 Loyalty | Member-tier drafts | Earn/redeem ledger, tier calculation, expiry, reversals, cross-branch usage |
| 16 Excel Import | None | Templates, upload/preview/mapping, duplicate resolution, partial import, error reports and import history |
| 17 CMS / Branding / Media | Company profile; typed shop/banner/service content and promotion drafts, text preview | Public publication, scheduling, upload/media lifecycle, multi-branch/channel campaigns and POS execution |
| 18 Menu Management | Add/edit/soft-delete/order, parent groups, enabled state, TH/EN names, fixed routes and permission assignments; effective navigation | No arbitrary routes or executable permission definitions by design |
| 19 Notification | TH/EN inline error/success messages for implemented features | Inbox, unread/read, preferences, delivery history/retry and event templates for unimplemented modules |
| 20 Dashboard / Reporting | Technical status overview only | Repair/sales/stock/purchase/AR/technician/promotion KPIs, report filters/export and reconciliation |
| 21 Production Hardening | No operational administration UI | Configuration/owner/evidence registers and recovery/restore/rollback/monitoring gates remain open; many require runbooks/automation rather than product screens |

Important distinctions:
- Session expiry/lockout already exist in backend; absence of a settings screen does not mean the security rule is absent.
- Settings links and master CRUD do not implement publishing, actual approval authority or financial transactions.
- Customer duplicate warnings are not a merge screen; branch membership editing is not an effective-dated transfer workflow.
- Service catalog enablement is not approval to sell. Current prices are append-only draft proposals, with no active-price resolver or sale consumer.
- Existing draft approval-route configuration is not an approval work inbox.
- Not all documented rules need separate screens: isolation, concurrency, idempotency, snapshots, and atomicity principally require backend implementation/tests.

Suggested next business slice: vehicle intake and work-order lifecycle -> inventory transactions and purchasing -> quotation/billing/POS with confirmed policy contracts -> operational reporting. Master setup does not automatically authorize all transaction modules.

Financial formulas, tax/discount/credit rules, actual approvers, Payroll, refunds, insurance/warranty, booking and Production policies still need applicable decisions before real use. Current audit does not authorize those decisions.

## Master Data follow-up — 2026-10-15

Draft owner forms now request an authorized, versioned archive preflight before showing the selected code/name confirmation. Owner reference failures block confirmation; mutation still independently rechecks references under the company lock. Original account/tax/discount/credit/approval codes are readonly in edit forms and immutable at the API. This closes current identity/preflight gaps; no publish/approve/activate workflow, transaction consumer or policy authority was added. See MASTER-DATA-IMPLEMENTATION.md and API.md for scope and limits.

## Service-price checks — 2026-10-15

Service price-history screen now includes selected-draft readiness and exact unit-price-times-quantity simulation in TH/EN, missing-input/interval/unit/overlap diagnostics and unresolved submission prerequisites. This implements a read-only price arithmetic preview; generic financial simulation, tax/discount calculation, submission/publication and active-price resolution remain open. See SERVICE-PRICE-SIMULATION.md.

## Reference dashboard design — 2026-10-17
Overview now uses a dark icon sidebar, four unavailable KPI cards, empty sales/revenue panels, permission-filtered quick links, work-order entry, local garage banner and actual readiness status. TH/EN and responsive CSS included; this is visual frontend scope, not financial reporting/POS implementation. Browser/device visual acceptance remains open. See PROGRESS.md for checks.


## Work-order quotation draft UI — 2026-10-17

Received work-order detail now provides draft quote creation (existing requested service lines, explicit currency, quantity and optional proposed unit price), append-only latest-20 history, frozen catalog labels and exact proposed subtotal/null. UI is TH/EN and hides creation without workorders.write; backend independently verifies permissions/scope/version. Customer approval and the downstream repair/delivery/warranty lifecycle are still unimplemented. See WORKORDER-LIFECYCLE-IMPLEMENTATION.md for dependencies and limits. Browser acceptance is pending; frontend render/payload assertions are not a browser pass.

## Customer evidence UI — 2026-10-17

Latest quotation revision exposes a permission-gated evidence form: select priced lines, name/representative-authority reference, channel, evidence reference and Bangkok timestamp. Evidence is immutable, escaped on display and labelled pending commercial verification. Unique checkbox names/form IDs allow the existing language-switch preservation mechanism to retain inputs. The confirmation check is fail-closed because published commercial policies are absent. No repair-start permission or customer signature verification is implied. API/renderer tests pass as recorded in PROGRESS; real-browser acceptance still open.

2026-10-18 Inventory: Warehouses page now includes stock count observations, separate read/write visibility, reference pickers, exact base-quantity payload, Thailand timestamp and TH/EN messages. Node assertions and TypeScript build pass. Browser interaction/visual acceptance not run due earlier URL security denial. Receipt/issue/usage/return/reservation/transfer/variance adjustment/costing are not implemented by this count panel.
