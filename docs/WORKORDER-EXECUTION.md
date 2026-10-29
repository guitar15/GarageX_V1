# Work Order execution — implementation record, 2026-10-23

Mode: IMPLEMENT. Source: SERVICE-WORK-ORDER-RULES-20261023.md, user request, existing shared core and WorkOrders/Inventory/HR/Billing owner contracts.

Goal: Persist an authenticated test-data work execution linked to existing received orders and customer-approved estimate lines. Implement assignment/acceptance/time/results, parts reconciliation, repeated QC, delivery, closure and source-linked warranty work with UI and automated tests. Actual financial policy/approvers remain Pending.

Design: Add a separate Development-only execution route and explicitly sample records; never reinterpret an existing Received intake as operational approval. Latest document's Delivered state belongs to this execution dimension (older lifecycle design uses a delivery event). Submission snapshots selected estimate lines; separate permissioned approval starts work authorization. Policy fields and effective interval are frozen at submission. No automatic publication of a business policy. Production execution activation remains blocked.

Ownership: WorkOrders owns execution, tasks, assignments, time intervals, QC attempts, parts demand/usage and history. Inventory owns sample stock issue/return movements and balances through an owner service, not WorkOrders table writes. HR validates active employee/user/branch references. Billing readiness cannot be substituted with actual paid status; sample delivery clearance is visibly sample evidence only.

Persistence: relational tables, restricted FKs, unique order/request keys, explicit decimal precision, UTC dates. Company-row lock serializes permission changes and commands, order-version checks reject stale commands. Each command, event, stock movement and audit commit atomically. Same request hash replays the original outcome; changed payload conflicts. No external side effects. No deletes of history. Additive migration with reviewed SQL; Down destroys new execution records and requires recovery planning.

UI: Work Order execution panel with popup command forms, TH/EN labels, existing auth/branch scope, server errors, sample-only warning, timeline and blockers. Existing intake and estimate forms preserved; frozen execution prevents later estimate changes.

Tests: real isolated loopback MariaDB, full flow, over-issue/over-return, duplicate/concurrent commands, technician overlap, QC invalidation, close blockers, immutability, scope and permissions. Run scripts/Verify.ps1 -RequireDatabase. Browser acceptance if session available. Pinned SDK availability reported separately.

Limitations to retain visibly: no real payment/credit approval, actual financial valuation or posting, supplier recovery, or automatic warranty entitlement. Sample evidence never authorizes production operations. Lot/serial and customer-owned stock must be blocked until their owner contracts exist, not treated as ordinary stock.

## Implemented test-data contract

- `GET /api/workorders/{id}/execution`: scoped detail; `available=false` outside Development. Cost fields require `workorders.close` or `workorders.trialStock`.
- `POST /api/workorders/{id}/execution/commands`: mapped only in Development. Returns immutable event/version/result ID; exact replay returns the same event. Always supply a fresh RequestId for a new action and the latest order Version. Retrying an uncertain request keeps the original payload/key.
- Added grants: `workorders.execute`, `workorders.approveExecution`, `workorders.assign`, `workorders.qc`, `workorders.deliver`, `workorders.close`, `workorders.trialStock`. Existing roles do not acquire these grants except the existing company-admin convention; no auth bypass or user creation added.
- Submit snapshots the latest customer-selected estimate lines and explicitly entered sample policy values. Approve requires a separate user. Existing estimate mutation is frozen after submission; the original intake stays Received and execution state is shown separately.
- Assign uses an active HR employee linked to an active user in the selected branch, manual skill/shift evidence and non-overlapping planned intervals. Accept/Start require that assigned user. Stop closes only their timer. End assignment preserves original timers and rate snapshots. Time corrections/backdating are not exposed.
- LinkPart uses TargetId=task, RelatedId=existing parts request and WarehouseId=selected warehouse. It approves only the original requested quantity; request is not stock movement. Supply/Reserve/Release/Issue target the resulting execution part. Issue requires reservation and never replenishes cumulative authorization after a return.
- Use/Return/Waste refer to the original issue in RelatedId. AcceptReturn refers to a ReturnRequested movement; inspection accepts the entire requested return once, into sellable stock or quarantine. All movements persist with actor/time. Cancellation never manufactures a return.
- QC requires a result/evidence for every label in the frozen checklist, an inspector who was never assigned to the task, completed results and no open timers. Failed QC records responsibility and blocks handover. Rework/issue/use/waste invalidate relevant task QC via revision; prior attempts/results remain immutable.
- Sample delivery clearance is either SamplePaid (zero sample outstanding) or SampleCredit (outstanding and future due date). It does not create an invoice, receipt, credit authorization or ledger entry. Delivery stores recipient/evidence/odometer. Close requires delivery, current QC, stopped timers, reconciled parts/no pending returns, settled demand/reservations and a sample cost review.
- Warranty creates a new Draft repair order linked to the source order/task with the original terms, diagnosis and cost bearer. Sample checks use both time and distance, whichever first, in the original odometer unit. A new estimate/customer evidence/internal approval is still necessary. No extension, refund or supplier recovery is inferred.

## Sample valuation decision (not an actual financial policy)

Moving weighted average pool: company + warehouse + item. THB only for this sample flow; non-THB estimates are blocked before submission (no FX or mixed-currency receipts). Quantities use immutable item base-unit precision; non-tracked stock only. Receipt price precision 4, inventory movement total precision 8, midpoint-to-even; last issue takes remaining pool value. Child dispositions allocate original issue cost proportionally; the final disposition takes the remaining original value. Returned sellable stock restores that allocated original value. Closed sample job cost sums used/waste/quarantine parts plus stopped elapsed hours at the frozen sample hourly rate; total precision 8. No tax/GL/payroll valuation claim.

## Traceability and remaining scope

| Rules | Implemented / remaining |
| --- | --- |
| WO-ASG-01/02/05/06/07 | Multiple assignments, one active primary before start, self-acceptance, old assignment/time/cost preservation |
| WO-ASG-03/04 | Active HR/user/branch and schedule conflict checks; automated skill qualification, shift availability and approved collision exceptions remain Pending |
| Actual work | Server-clock intervals, pause/resume, task results and rework revision. Structured additional-work estimates/approval, approved retrospective time corrections remain Pending |
| Parts 4 / 4.1 | Persisted isolated sample receipt/reservation/partial issues/use/inspected returns/waste and reconciliation; operational Inventory ledger activation, substitutions/fitment approvals, lot/serial and customer-owned custody remain Pending |
| WO-QC-01..07 | Frozen per-check results, strict inspector separation, failed attempt history/responsibility and revision invalidation; work-type qualification/risk policies remain Pending |
| Handover / closure | Persisted sample clearance/delivery/cost review/close and locks. Actual Billing/credit, Accounting handoff and late-cost/reopen authorization remain Pending |
| Warranty | Linked new draft, diagnosis/cost bearer, sample time/distance checks and original terms. Actual eligibility exceptions, original-part/serial entitlement, supplier claims and shared-cost allocation remain Pending |
| Security | Current grants/scope, company lock, expected version, request hash replay, append-only history/audit. No public or production financial mutation routes |

Migrations: `20261023081350_WorkOrderTrialExecution` and `20261023132416_WorkOrderTrialQualityResults` add only new tables/indexes/FKs. The temporary cost precision migration was folded into the un-applied initial migration before local deployment; it was never applied to garagex_dev. Rollback drops newly added records: preserve them before any Down migration. No automatic startup migration.

Manual acceptance: Work Orders → existing received order → execution panel → Submit (customer-selected estimate required) → separate authorized approver → assign active linked employee → employee accepts/starts/stops/completes → separate QC inspector records every check → sample clearance → delivery → reconciliation/cost review → close. Use parts actions between approval and completion. All forms are popups with TH/EN messages. Browser acceptance is blocked by the browser tool's localhost URL policy; no alternate browser bypass was attempted.

