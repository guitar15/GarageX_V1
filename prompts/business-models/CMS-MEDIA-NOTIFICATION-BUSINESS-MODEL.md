# CMS / Media / Notification — Proposed Business Model v1.0

Source: user-supplied `GarageX-CMS-Media-Notification-Rules.md` dated 2026-10-22. Status: **Proposal**, pending business confirmation. Read with [Shared Core](00-shared-core.md), [CMS](17-cms-branding-media.md), [Notification](19-notification.md), and [Notification i18n](NOTIFICATION-I18N-DESIGN.md). This document maps the proposal into owner boundaries and delivery gates; it does not approve values or external sending.

## Business outcomes and owners

| Outcome | Owner | Record / contract |
| --- | --- | --- |
| Author, review, schedule, publish, withdraw content | CMS | Immutable `ContentVersion`, review decision, UTC validity interval, publication history |
| Register and verify files and usage rights | CMS Media | Immutable media version, detected type, scan result, owner, access level, rights expiry |
| Resolve recipients and prepare delivery | Notifications | Source event ID, scoped recipient ID and reason, rule/template version, channel, consent snapshot |
| Deliver and track result | Notifications | Per-recipient/channel attempt and provider evidence; `Accepted` is not `Delivered` |
| Apply promotional price, quota, or discount | Pricing/POS owner contracts | Confirmed policy version and transaction snapshot; CMS copy has no price authority |

## State and invariants

Content follows Draft → Pending Review → Changes Requested / Approved → Scheduled → Published → Unpublished / Expired → Archived. An edit after approval creates a new version; the old published version stays live until its replacement is separately approved and effective. At time `nowUtc`, a version is eligible only when `startUtc <= nowUtc < endUtc` (or no end). Publishing requires approved version, confirmed audience, valid period, verified media and rights, and an authorized publisher. Emergency withdrawal requires a reason and audit. Scheduled jobs use a stable event identity to prevent duplicate publication.

Media upload must verify actual content type, bounded size, uploader scope and malware status. Private objects require authorization on download; referenced media must not be overwritten or hard deleted. A plain image URL in the current draft is **not** verified media.

Notification status is Pending / Unresolved / Queued / Sending / Accepted / Delivered / Read / Retry Scheduled / Failed / Suppressed / Cancelled. Each destination has its own status. Recipient lookup resolves IDs from the owning business record and checks company, branch, document access, current account/channel state and marketing consent. Missing recipients remain Unresolved. Deduplication key is source event + recipient + channel + purpose. Business commit and outbox insert share a transaction; worker delivery occurs afterward and cannot roll back the business transaction. Reading an approval request never approves it.

## Current implementation and next gates

Implemented in this change: authenticated, company-scoped read-only readiness API for CMS content drafts; Thai/English CMS screen showing per-version publication blockers and notification configuration blockers. Existing CMS draft CRUD and local simulator remain available. No public publication, upload, recipient queue or provider sending is implied.

After the user selected sample data first on 2026-10-22, a Development-only CMS trial endpoint was added. It reads a scoped draft and returns an explanatory sample sequence for review, approval, media, publication and notification. It never records decisions, creates a publication or sends a message; `published` and `sent` remain false. Image URLs block the media/publication steps until a real media-verification contract exists.

Pending decisions before implementing live flow: actual review/publish/emergency-withdraw roles; file type/size/rights-expiry policy; target audience and consent; event-to-recipient mapping; channel order and fallback; retry/TTL/quiet-hours/escalation values; retention and provider configuration. Use test identities and sample values only until these are confirmed.

## Acceptance tests for later implementation

- Editing a published version leaves the old version visible until a distinct approved version takes effect.
- Repeating scheduler and event processing creates at most one publication/outbox record per deduplication identity.
- Unverified or expired media blocks publication.
- Cross-branch or unauthorized recipients are excluded, and missing recipients remain Unresolved.
- Provider acceptance stays Accepted without delivery evidence; failed recipients retry independently.
- Cancellation, reassignment and opt-out suppress pending deliveries after revalidation.
- Read status never changes work-order or policy approval state.
