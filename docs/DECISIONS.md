# GarageX — Technical decisions

| ID | Status | Decision / evidence / consequence |
| --- | --- | --- |
| TECH-01 | Confirmed target | Keep .NET10/C#14/MariaDB modular monolith from the source. SDK10.0.401/runtime10.0.12 installed and actual build/test succeeded. |
| TECH-02 | Selected for local compatibility spike | Pomelo9.0.0 + EF Core/Relational/Design9.0.20 + MySqlConnector2.4.0. Official Pomelo matrix supports EF9 and .NET8+. Direct EF/Relational references prevent transitive patch conflicts; locked restore and real DB tests passed on net10.0. |
| TECH-03 | Production blocker | EF9 support ends2026-11-10 according to Microsoft. This is a short-lived bootstrap choice, not approval for a long-lived Production deployment. Re-evaluate a maintained MariaDB provider/EF combination and rerun migration/persistence tests before release; do not silently change database or target framework. |
| TECH-04 | Selected for Foundation | TypeScript/Vite/Tailwind without a UI framework; smallest shell with TH/EN, semantic controls and responsive navigation. Re-evaluate framework needs when the first full business screen starts. |
| TECH-05 | Local fallback verified | Docker absent; portable MariaDB11.4.13 verified by archive checksum and real execution. Compose remains an unexecuted alternative. |
| TECH-06 | Local port correction | Windows reserves5060–5159 on this host, so API uses5180 and frontend dev uses5173. No firewall/reservation changes made. |
| TECH-07 | CI wiring pending | Workspace is not a Git repository and no hosting provider was supplied. scripts/Verify.ps1 -RequireDatabase is the runner-neutral gate; no remote CI run or fabricated GitHub workflow status. |

The requested backend-configurable policies are confirmed scope. Actual financial formulas, tax applicability and approver identities are still [Pending business decisions](../prompts/business-models/BUSINESS-POLICY-DECISIONS.md). Read [dependencies](DEPENDENCIES.md) for official support references.
## Login and Master Data slice — 2026-10-09

User-approved local auth policy: 12-character minimum, five attempts/15-minute lock, 30-minute idle and eight-hour absolute session. JWT access TTL five minutes is a technical choice. No Production policy approval is inferred. Use company-scoped usernames, built-in PasswordHasher, HttpOnly same-origin cookies and database-backed revocation. No external identity/email service is added for this local slice.

Master Data is typed and owner-specific. CRUD produces drafts, with archive/version/audit. Financial evaluation, approval authority and policy publishing stay pending rather than implicitly making proposed values effective.

## Vehicle / intake slice — 2026-10-13
User approved the preceding discovery scope. Implementation choices and explicitly deferred policies are recorded in VEHICLE-INTAKE-PLAN.md. Approval authorizes this slice, not all proposed vehicle/lifecycle rules or financial values. Numbering is a company-wide monotonically increasing integer displayed WO-YYYY-NNNNNN; year uses Bangkok and counter does not reset. Initial related customer is not asserted legal owner. VIN normalization trims/uppercases without substitutions; exceptional/unknown identity workflow deferred. Receipt supports current server time only; any lower converted mileage needs reason. One service request per selected service, with no billable quantity/price. No paid diagnosis/repair start. Receipt permission can be granted without draft write permission; company administrators retain existing all-resource policy.

## Service pricing principles — 2026-10-15

User replied “ยืนยัน” to the five displayed principles and service-prices-before-discounts sequence. Confirmed requirement: unit price times customer-approved quantity; actual hours do not automatically increase charges; preserve customer-confirmed price and require renewed confirmation for changes; distinct author and approver; reject overlapping prices and stop when no eligible price exists. See SERVICE-PRICE-POLICY-CONFIRMATION-TH.md for evidence and pending fields. This does not supply actual scope/prices/currency/tax basis/effective dates/authority/rounding, nor confirm undisplayed worksheet choices such as price-selection timestamp. POLICY-04 and POLICY-17 are not globally Confirmed; no runtime activation authorized by missing values.

## Inventory costing choices — 2026-10-18
User explicitly selected “เลือก Moving weighted average แล้วกำหนดรายละเอียด” and “แยกตามบริษัท + คลัง + สินค้า” in this chat. Confirmed method: Moving weighted average. Confirmed valuation pool: Company + Warehouse + Item, using the item's base unit and one currency per pool. This does not confirm currency, unit/value precision, rounding, effective date, actual approvers, cost components, return/damage treatment or accounting mappings. Those details remain Pending. No financial policy was published or stock revalued by this selection. PARTS-03 is partially resolved only; see INVENTORY-IMPLEMENTATION.md.

## Test-only workflow choice — 2026-10-21

For the requested Work Order → Inventory/Purchasing → Billing/POS → Tax/Accounting → CMS/Promotions sequence, the user chose test databases and example values first. This authorizes isolated synthetic workflow development and local verification, not confirmation of real commercial, stock-valuation, tax or approval policies. No actual named approver, effective revision or authority evidence was supplied; relevant POLICY decisions remain Pending.

## CMS publication and notification test-first choice — 2026-10-22

User selected sample data first after discussing live CMS publication and external notification. This authorizes a Development-only, side-effect-free simulation from existing CMS drafts. It does not confirm real reviewer/publisher authority, media validation policy, recipient/consent, provider channels or delivery settings, and does not authorize live publication or external messaging.

## Work Order execution — sample policy boundary, 2026-10-23

The user-authorized test-data scope continues. The October 23 Service / Work Order proposal is preserved as `prompts/business-models/SERVICE-WORK-ORDER-RULES-20261023.md`. A durable Development-only execution flow uses explicitly entered sample policy values, separate approval permission and immutable submission snapshots. Delivered is a separate trial execution state; existing intake states and operational policy Pending status remain unchanged. See `docs/WORKORDER-EXECUTION.md` for exact sample rules and unresolved owner contracts. Actual named approvers, live credit/payment, valuation, warranty and production activation are not confirmed by this implementation.
