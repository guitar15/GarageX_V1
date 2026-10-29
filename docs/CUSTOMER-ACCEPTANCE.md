# Customer acceptance evidence — 2026-10-17

Request: implement quotation approval. Scope delivered here is the evidence-recording part with a fail-closed confirmation gate. Full commercial approval remains incomplete because there is no published price/tax/discount/rounding resolver. Do not describe this as completed repair authorization or policy-confirmed pricing.

Requirements reviewed: Shared Core; SDLC entry; BR-010..013, WO-LIFE-004/012/013; SVC-017..024; CONFIG-010/014/015. WorkOrders owns evidence and immutable estimate references. Auth owns the separate `workorders.recordCustomerEvidence` permission. Company-admin receives the existing technical admin registry; this does not appoint a business approver. Viewer/Editor baselines receive no new grant. Customer identity and representative authority are recorded statements/evidence references, not cryptographically verified signatures.

## Behavior

On the latest Received-job estimate, select one or more full lines with proposed prices. Capture customer name, customer/representative authority reference, evidence channel (signed document/message/referenced call), evidence reference and Bangkok acceptance timestamp. No file upload, external message, URL retrieval or customer authentication portal. Acceptance timestamp must be at/after draft creation and not future. The server derives recorder/time from authenticated identity, stores chosen line IDs bound to immutable estimate lines (quantity/unit/price/currency), and records a minimal audit event without private evidence text.

One immutable evidence record per estimate revision. Matching request replay is idempotent; changed payload/second recording conflicts. Corrected evidence or additional accepted scope requires a new estimate revision and new evidence. New revisions never inherit earlier evidence. No hard-delete/edit endpoint. Scope/read checks follow the enclosing WorkOrder, and company locking serializes evidence with estimate creation. Job version/event/audit update atomically; main state remains Received. Customer acceptance of a proposal is not a payable total or permission to start work.

GET estimates includes scoped evidence history. POST `/api/workorders/{id}/estimates/{estimateId}/customer-evidence` takes requestId, expected job version, lineIds, customerName, authorityReference, channel, evidenceReference and acceptedAt. Requires the new permission. Foreign IDs return scoped 404; stale revision/order and duplicate changes return 409; missing/unpriced/foreign lines or invalid timestamp/evidence return 400. Evidence is readable with workorders.read within the authorized branch, like its underlying customer/job details.

POST `.../confirm` requires the same permission and current job version but deliberately returns 409 EST_COMMERCIAL_POLICY_PENDING. It cannot turn evidence into an approved repair while financial owner contracts are unavailable. It does not silently calculate tax as zero or mark the job WaitingRepair. Successful confirmation must later re-resolve authorized policies, handle price changes/customer reapproval and commit approved snapshots with the governing policy versions. That implementation is still outstanding.

## UI and tests

TH/EN forms preserve decimal values and unique line checkbox names. Inputs collected before the busy lock. Evidence renders as escaped text and explicitly Pending policy verification. Only latest revision offers capture; history is read-only. No payment/stock/QC/assignment changes.

Database integration tests: stale revision, missing/foreign line, missing evidence, before-creation/future time, viewer denial, concurrent matching replay, changed evidence conflict, foreign branch, immutable older evidence after a newer revision and fail-closed confirmation with no status advance. Frontend assertions: permission-hidden form, unpriced disabled line, selected subset payload, timezone, escaped customer/reference text and recorded-pending view. Browser acceptance not performed due previously denied URL access; assertions are not a browser pass.

Additive migration creates WorkOrderCustomerAcceptanceEvidence with restrictive estimate FK and unique estimate index. Existing drafts remain unapproved. Down removes recorded evidence, so backup/retention is required before rollback. No production release.
