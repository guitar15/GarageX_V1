# GarageX — API

Local origin: http://127.0.0.1:5180. Operational endpoints remain public; deployment must restrict their exposure appropriately. Business endpoints require current authenticated access.

| Method/path | Contract |
| --- | --- |
| GET /health/live | Process liveness, no database dependency |
| GET /health/ready | SELECT 1 readiness; 503 if unavailable, three-second DB budget |
| GET /api/system/status | Application name and databaseReady; no business records |
| GET /api/auth/csrf | Antiforgery request token; use X-CSRF-TOKEN for unsafe methods |
| GET /api/auth/setup-status | Whether local initial setup is available |
| POST /api/auth/setup | One-time company/branch/administrator, Development + loopback + setup code |
| POST /api/auth/login | companyCode, userName, password; HttpOnly access/refresh cookies |
| POST /api/auth/refresh | Rotate refresh credential; consumed-token replay revokes session family |
| GET /api/auth/me | Current user, company and authorized active branches |
| POST /api/auth/logout | Revoke session and clear cookies |
| POST /api/auth/change-password | Current-password check, new password; revoke all sessions and require login |
| GET, POST /api/company/users | Company administrator user list/create |
| PUT /api/company/users/{id} | Versioned access/status update; revoke target sessions |
| POST /api/company/branches | Company administrator creates a branch |
| GET /api/company/approvers | Eligible branch/company users as proposed approver candidates |
| GET /api/company/audit | Company administrator, latest 100 entries in selected branch plus company scope |

Private company/master routes require X-Branch-Id and server-side scope checks. Unsafe API requests require CSRF even when presenting bearer authentication. API responses are no-store; request bodies are limited to 64 KiB. Unexpected properties are rejected. Login/setup/refresh/password routes have per-IP rate limiting.

The five typed draft route prefixes are /api/accounting/accounts, /api/tax/policies, /api/pricing/discount-policies, /api/billing/credit-policies and /api/approvals/routes. GET accepts page, pageSize (maximum 100), search and archived, returning items and total. POST creates with version 0. PUT /{id} requires the expected version. DELETE /{id}?version=N archives. Accounts require company-admin writes; other drafts permit assigned branch Editors. Decimal input accepts exact strings and decimal output is serialized as strings.

As of 2026-10-12, GET /api/company/users and /api/company/approvers accept page (1–100000), pageSize (1–100, default 20) and search (maximum 80 characters, username/display-name substring). Both return { items, total } instead of the previous bare array; update consumers together with the frontend. The approver response also includes selected: pass optional selectedId to resolve a prior selection independently of the current search/page. selected is null for unknown, disabled, pending-password or out-of-scope users, with no identity details leaked. Sorts include Id as a stable tie-breaker. Company-admin access is still required for users; approvers require current branch access. Every draft save rechecks eligibility. No policy activation endpoint exists.

Errors use stable codes (including VALIDATION_FAILED, PERMISSION_DENIED, VERSION_CONFLICT, CODE_EXISTS and SESSION_EXPIRED) translated by the UI. Unexpected errors return 500 UNEXPECTED_ERROR plus traceId without exception details. Custom logs exclude request bodies, credentials and query strings. Readiness confirms connectivity, not complete Production readiness.


## Customer directory — 2026-10-12

CRM owns /api/crm/customers. GET accepts page (1..100000), pageSize (1..100, default20), search (max80) and inactive (defaultfalse); returns {items,total}. Matching is company-scoped and requires active branch membership, like existing private routes. All branch members can read service contact fields; only company administrators can create/update company-wide customers. This conservative boundary reuses the existing authorization model; granular CRM permissions remain future work.

POST creates; PUT /{id} updates with expected Version. Input: code (immutable after creation, unique per company, case-normalized), customerType (Individual/Organization), name, legalName (required for Organization), optional phone/email, active, version. POST/PUT return {customer,possibleDuplicate}. Duplicate codes produce CUSTOMER_CODE_EXISTS; changing an existing code produces CUSTOMER_CODE_IMMUTABLE; stale updates produce VERSION_CONFLICT. No DELETE or automatic merge exists. Active is a directory status, not acceptance for invoicing or tax documents.

Duplicate candidates include inactive customers in the same company: trimmed/collapsed-whitespace uppercase name, phone digits with punctuation removed, or trimmed uppercase email. Phone country codes are not inferred; this is exact normalized matching, not fuzzy matching. Shared names/contact details remain allowed and saves report a nonblocking candidate warning. No consent, ownership, user grant or financial balance is inferred. Lookup and update never expose foreign-company candidates.

General audit contains actor/time/entity, before/after type/status/version and changed personal-field names, not contact values. Full historical personal-value reconstruction, privacy request workflow, marketing consent, contacts/payers and merge are outside this slice. No claim of complete CRM rule coverage.

## Master Data expansion — 2026-10-13 (supersedes earlier write boundaries)

All existing and new master routes now enforce fixed resource permissions on every request. Company administrators retain all access; branch Viewer/Editor baseline access is preserved and custom roles add grants in the selected branch. Customers/services require `customers.write`/`services.write` for edits, rather than company-admin-only writes. Custom permissions do not confer company/user/role administration. There is no public or active financial mutation endpoint.

| Typed route prefix | Resource keys |
| --- | --- |
| `/api/crm/masters/` | brands, vehicleModels, contacts |
| `/api/inventory/masters/` | units, items, conversions, warehouses, bins |
| `/api/purchasing/masters/` | suppliers, supplierTerms |
| `/api/hr/masters/` | departments, positions, skills, calendars, calendarDays, shifts, leaveTypes, otRules, compensationRules |
| `/api/billing/masters/` | paymentChannels |
| `/api/loyalty/masters/` | tiers |
| `/api/accounting/masters/` | periods, accountMappings |
| `/api/cms/masters/` | content, promotions |

Each listed key is a concrete typed endpoint/table, not a runtime-defined generic schema. GET collection uses page/pageSize/search/archived; GET /{id} resolves a same-scope historical reference including archived records. POST/PUT bodies use Code/Name/Version plus the concrete input record in its owner `MasterData.cs`. PUT requires expected Version, DELETE /{id}?version=N soft-archives. Permission suffixes are .read/.write/.archive. Existing five draft prefixes also now support GET /{id}. Customer and Service GET /{id} support reference lookup; these two resources retain only .read/.write permissions and use active/enabled edits, not DELETE. Foreign-scope IDs return 404 or validation rejection without exposing record contents.

Unit precision is 0..4; serial items require integer quantity. Item base unit must support item precision, and conversions must reference that item's base unit. Calendar days must fall inside the calendar bounds. Shift break time must be less than shift duration (overnight supported). Financial decimal values are exact decimal strings, with at most 4 places. HTTPS links cannot include embedded credentials. Promotion timestamps require UTC JSON (Z); the UI converts Asia/Bangkok input. Publicity has Value=0; other types require positive Value, Percent<=100. EligibleKind selects Bill (no IDs), Item (ItemId only), or Service (ServiceId only). Zero cap/quota means unlimited in the draft proposal. There is no execution/publishing endpoint.

GET/PUT `/api/company/profile`: name, phone, email, address, openingHours, logoUrl, version; code remains unchanged. GET `/api/company/branches` returns active and inactive branch records. PUT /branches/{id}: name, active, version; last active branch or referenced branches cannot close. POST creation is unchanged.

GET `/api/auth/roles` returns items and permissionCodes. POST and PUT /{id}: code, name, active, version, permissions[]. Codes are immutable; operations are allowlisted; write/archive requires corresponding read. GET /assignments/{userId} returns branch/role assignments. POST /assignments: userId, branchId, roleIds[], userVersion (from the user directory). It replaces that branch's assignments and revokes target sessions. Custom role edits also revoke affected sessions. Only company admins manage these routes.

GET `/api/navigation/menus` returns items/routes/permissionCodes. GET /effective returns configured/items/permissions for current scope. POST /initialize creates defaults once. POST and PUT /{id}: code, name, englishName, parentId, kind (Group/Link), routeKey, permissionCode, icon, sortOrder, enabled, version. Groups use empty route/permission strings; links use fixed allowlists. DELETE /{id}?version=N soft-deletes leaf entries. Cycles are rejected; enabled ancestors and actual route permissions are rechecked for effective navigation.

New error codes: MASTER_IN_USE, MASTER_IDENTITY_LOCKED, MENU_CYCLE, LAST_BRANCH_REQUIRED; translated in Thai/English. Draft version is an optimistic edit revision, not an approved effective policy version or confirmed transaction snapshot. See MASTER-DATA-IMPLEMENTATION.md for remaining lifecycle boundaries.

## Vehicle / intake slice — 2026-10-13
- Company-scoped GET/POST /api/crm/vehicles and GET /{id}. Vehicles are immutable in this slice; input: customerId, modelId, typeId, energyId, optional vin/plate/province. Search/page/pageSize follow existing limits. vehicles.read/write.
- Typed /api/crm/masters/vehicleTypes and /energyTypes use the existing master CRUD contract, version/archive guards and matching resource permissions.
- Branch-scoped GET/POST /api/workorders; GET/PUT /{id}; POST /{id}/receive. Detail response: {order, lines, history}. List uses items/total with pagination/search. Permissions workorders.read/write/receive; receipt is separate from draft editing.
- RepairInput: requestId (nonempty UUID), vehicleId, customerId, complaint, condition, nullable odometer (decimal, one fractional digit), odometerUnit km/mile, mileageReason, serviceIds (unique max30), version. Create key replay requires identical original payload. Vehicle/customer immutable after create. Receipt input: requestId, version. Only Draft -> Received. Replay same receipt key+original version succeeds without another event.
- Errors include VEHICLE_DUPLICATE, VEHICLE_IDENTITY_INVALID, REFERENCE_UNAVAILABLE, CUSTOMER_UNAVAILABLE, SERVICE_UNAVAILABLE, REQUEST_CONFLICT, WORKORDER_LOCKED, INTAKE_INCOMPLETE, MILEAGE_REASON_REQUIRED. No endpoint to arbitrarily set status, price, receiver or tenant.
- Existing customer deactivation/branch close now check WorkOrders-owned outstanding-reference contracts. Catalog read contract supplies request snapshots, never a price or repair authorization.

## Employee directory — 2026-10-14

Company-scoped `/api/hr/masters/employees` reuses master list/get/create/update/archive contracts. Required input: code, name, employmentType (Monthly/Daily/Hourly), version on updates; optional GUID references userId, departmentId, positionId, primaryBranchId, supervisorId; optional `employeeStartDate` (date or null), phone/email (empty strings when absent). Codes and established account links are immutable. Unique account linkage includes archived records; archive does not free a link or perform offboarding. Position must match a supplied department, references must be active and in the same company, supervisors cannot form cycles, and active direct reports prevent archive. Personal values are excluded from ordinary audit changes.

Permissions: employees.read/write/archive, restricted from Viewer/Editor baseline; company-wide writes/archive additionally require company administrator. Linking accounts does not grant any permissions. Department/position archives and branch closure now guard active employee references; moving a referenced position to a different department is rejected. Changes use the existing company lock, expected versions and transactional audit.

Company-admin-only GET `/api/company/users/{id}` returns id/code/name/disabled; GET `/api/company/branches/{id}` returns id/code/name/active. Both are company-scoped reference labels; they do not expose password hashes or security stamps. Branch list remains an array; the picker filters active branches, searches and pages the array locally. Existing paginated owner/user APIs retain their envelopes.

## Master archive preflight — 2026-10-15

Every resource registered with `MapDraftEndpoints` supports GET `/{id}/archive-preview?version=N`, with the same fresh scope and archive permission as DELETE. Response: `{id, version, canArchive, blockerCode}`; blockerCode is null or `MASTER_IN_USE`. Missing/archived/out-of-scope records return 404; stale versions return 409 `VERSION_CONFLICT`. Reference check failures remain errors, never permission to archive. The response intentionally exposes no dependent identifiers or counts. It is advisory: DELETE independently locks the company and rechecks versions and owner references. This covers current registered owner guards, not future transaction/import modules.

Codes are immutable by default for draft resources, including the original accounts, tax, discount, credit and approval-route APIs. PUT retains the existing code (case-normalized comparison); identity changes return 409 `MASTER_IDENTITY_LOCKED`. No data migration or existing record rewrite is required. External clients that previously renamed these codes must create a new identity instead.

## Service-price readiness / simulation — 2026-10-15

POST `/api/service/catalog/{id}/prices/simulate`: `services.read`, authenticated company/selected branch and CSRF. Body `{priceId: UUID|null, version: integer, quantity: decimal-string|null, at: offset-timestamp|null}`. Reads a saved price belonging to this service/company. Returns selected revision/context/input, exact `unroundedAmount` string or null, `issues`, `missingPolicy`, `canSubmit:false`. Missing inputs are diagnostic issues; malformed types 400, forbidden scope 403, unknown/foreign IDs 404, stale service version 409. No domain writes, automatic price selection, approval, rounding/tax/discount or payable amount. See SERVICE-PRICE-SIMULATION.md for numeric bounds, interval checks, guarantees and open policy decisions.

## Work-order quotation preparation drafts

GET `/api/workorders/{id}/estimates?page=1`: workorders.read + current company/branch, 20 immutable draft revisions per page; scoped 404, invalid page 400. Each item contains draft metadata, frozen catalog lines, exact proposed subtotal string/null and unmet commercial-approval prerequisites.
POST same path: workorders.write, received job and expected job version. Body `{requestId,version,currency,reason,lines:[{serviceId,quantity,proposedUnitPrice}]}`; decimal strings accepted, price nullable. 1–30 unique active scoped services; positive bounded quantities/prices with four decimal places, explicit supported currency. Every save creates a new immutable draft revision. Order version/event/audit advance atomically but main status remains Received. Matching request replay returns original revision; changed replay payload 409 REQUEST_CONFLICT; stale/unreceived order 409 WORKORDER_LOCKED. Returns `{estimate,orderVersion}`. No commercial approval, pricing policy validation, tax, discount, payment, assignment, QC or closure is performed.

## Customer acceptance evidence (pending commercial verification)

See CUSTOMER-ACCEPTANCE.md for POST customer-evidence and confirm contracts. Evidence is immutable and attached to exact estimate lines/revision; it is not commercial approval. New permission workorders.recordCustomerEvidence is separate from workorders.write/receive. Current confirm always fails closed with EST_COMMERCIAL_POLICY_PENDING after scope/version checks because approved commercial policy resolution is not implemented. No repair-state/financial activation occurs.

### Work order readiness (2026-10-17)
The scoped work-order detail includes `readiness: { orderVersion, estimateId, estimateRevision, stages }`. Each stage contains `code`, `preparation`, and `requirements[{code,kind,owner}]`. Kinds: Data, Policy, Implementation, Dependency. This advisory assessment never authorizes a transition. Same workorders.read/company/branch checks as detail; no financial/HR data added. Confirmation additionally returns EST_REVISION_STALE for old estimates and EST_EVIDENCE_REQUIRED when latest-revision evidence is missing; these checks precede EST_COMMERCIAL_POLICY_PENDING. No successful repair approval is implemented yet.

### Inventory count observations (2026-10-18)
GET /api/inventory/count-observations?page=1 returns scoped items,total,stockAdjusted:false (20 rows/page). POST accepts requestId,warehouseId,binId,itemId,quantity (decimal string),reference,note,countedAt (explicit offset); returns observation,stockAdjusted:false. Permissions stockCounts.read/write. Nonnegative base-unit quantities; no conversion, variance, adjustment or valuation. Inactive/foreign/mismatched references return COUNT_REFERENCE_INVALID; Lot/Serial COUNT_TRACKING_REQUIRED; precision COUNT_QUANTITY_SCALE; conflicting replay REQUEST_CONFLICT. Full boundary/remaining flow: INVENTORY-IMPLEMENTATION.md.

## Work Order execution test API — 2026-10-23

See [execution contract and permissions](WORKORDER-EXECUTION.md). Development-only command endpoint: `POST /api/workorders/{id}/execution/commands`; authenticated scoped detail: `GET /api/workorders/{id}/execution`. Commands require RequestId, expected Version, Action and Reason; action-specific fields are validated server-side. Every successful command persists an immutable event and audit atomically; duplicate requests return the original outcome. These routes implement test-data execution and isolated sample stock; they do not authorize real financial transactions.
