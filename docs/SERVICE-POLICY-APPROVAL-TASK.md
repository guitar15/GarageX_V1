# Service policy approval implementation task — 2026-10-17

Status: discovery/design completed; business choices requested, implementation not started. User authorizes implementing the policy lifecycle. This does not confirm unspecified financial values or grant business authority. First owner slice is Service pricing, consistent with the previously confirmed sequence; Accounting/Tax/Discount/Credit remain separate owner implementations.

## Verified current code

- Service/ServiceCatalog.cs: append-only ServicePriceDraft, no submitted/approved/published states. Company-scoped prices; basic services.write requires company admin. Existing price records remain drafts and cannot be migrated to approved by default.
- Approvals/ApprovalRoute.cs: branch-scoped draft with Operation and ApproverId only; supported operations Accounting/Tax/Discount/Credit. No service-price approval request, quorum, authority evidence or governing-policy version.
- Auth/CustomPermissions.cs: existing grant registry and branch-scoped roles; editor baseline includes approvals.write. This grant cannot become bootstrap/publish authority automatically.
- WorkOrders/Intake.cs: intake/request snapshots contain service catalog identity, unit and standard hours. They do not represent a customer-approved commercial quotation, quantity/price/tax basis or financial confirmation. Receive must remain an intake operation.
- ServicePriceSimulation: exact arithmetic and missing-governance diagnostics; canSubmit=false is intentional until a real authority and lifecycle exist.

## Inputs required before actual configuration

Company/branch eligibility; actual service codes/units/prices/currency; tax-inclusive/exclusive basis and applicable owner-approved rule; start/end in Asia/Bangkok; quantity/money precision and rounding point/mode; pricing business event; author and approver account identities; bootstrap grantor and evidence reference; quorum/order; unavailability/delegation/reassignment rule. User's five already-confirmed principles are retained without reconfirmation. DEMO records and company admin privileges are not authority evidence.

These are business decisions, not permission to edit code. Infrastructure can be developed without activating them, but no workflow should encode guessed quorum, event, tax basis or authority. No default auto-approve, zero tax, unlimited credit or current-time pricing fallback.

## Implementation boundaries and sequence

1. Approvals owns a versioned authority configuration and authenticated bootstrap operation with explicit evidence. Distinguish technical capability from actual authority. Subsequent authority changes must be controlled by the previously effective authority; editors cannot reduce criteria to approve themselves. Scope/grants, revoked users and reassignment need fresh checks. Do not promote existing ApprovalRouteDrafts automatically.
2. Service owns policy identity/revisions and draft inputs. Store scope, effective interval, supported strategy/parameters, author/version/reason and required evidence. Use fixed supported strategies, never executable formulas. Unsupported strategies are rejected.
3. Submit freezes the submitted content and authority/route version/evidence. Changes require a new revision or invalidate the pending approval. Approve/reject records actor, time, reason and governing authority; recheck active identity/current eligibility, separate author and approver, and apply the confirmed quorum/order.
4. Publish/schedule validates all required business fields and approval evidence again, serializes under the established company lock, checks expected version and idempotency, and rejects overlapping eligible revisions. Preserve audit and approval references atomically. Future start dates do not make a revision applicable early. Superseding an open-ended revision requires explicit approved boundary/history, not silent modification.
5. Resolve through a Service owner contract using authenticated company/branch, currency, service/unit and owner-selected business-event time. Missing/ambiguous policy fails closed; no caller-provided policy payload is authoritative. No arbitrary latest-price fallback. Date boundary convention and overrides must match confirmed decisions.
6. WorkOrders owns a commercial quotation revision/confirmation operation, separate from intake receive. Preview identifies selected price/policy versions. Confirmation re-resolves within the same consistency boundary and rejects stale/different results for customer reapproval. Store immutable service/catalog identity, quantity/unit, price/policy revision, currency, effective event/time, calculation/rounding and approved tax/discount basis with customer-approval evidence. New policies cannot rewrite confirmed documents. Billing/Tax consumers are not replaced by placeholder totals.
7. UI: Service price history gains draft readiness, submit, eligible approval/reject, publication scheduling and read-only history; actions and missing reasons TH/EN. Authoritative state comes from server, not client switches. Add exact permissions to Auth without broad baseline grants. Display actual authority labels, not raw IDs.
8. Add additive migration and scoped restrictive foreign keys. Run generated loopback test databases first; inspect migration and backup before authorized local application. Never run startup migrations or silently activate sample data.

## Required tests / acceptance

CONFIG-AC02/04/10: cross-scope/direct API denial; no self-approval or route-edit escalation; revoked authority blocked and reassignment audited.
CONFIG-AC03/05/09: invalid inputs/unsupported formulas; changed submitted revision invalidates approval; concurrent/double publication and interval races.
CONFIG-AC06/07/08: exact boundaries, future schedules, gaps/ambiguity, stale preview/confirm and historical snapshot immutability.
CONFIG-AC01/11/12/14: simulation has no financial effects; no executable rules; referenced policies retained; later correction/refund must link original snapshot through owner rules.
SVC-018..024: correct quantity/unit and currency, customer reapproval, disabled service/branch and price withdrawal racing confirmation.
UI: TH/EN, permission-hidden controls with server checks, preserved inputs on failure, keyboard/mobile and clear Pending explanations.
Commands after implementation: node frontend checks as applicable; scripts/Verify.ps1 with GARAGEX_TEST_CONNECTION and -RequireDatabase; real UI acceptance when browser access permits. Record actual results, never infer success from a plan.

## Remaining blocker

Await business input requested in this chat. No actual approver was assigned, no policy activated, no schema/application change made in this discovery pass. Completing only approval tables or a standalone snapshot utility would not complete the user's transaction snapshot requirement.
