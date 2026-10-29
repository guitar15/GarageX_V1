# GarageX — Implemented rules

Reference requirements remain the [21 Business Models](../prompts/business-models/README.md), [Shared Core](../prompts/business-models/00-shared-core.md), and [policy configuration contract](../prompts/business-models/BACKOFFICE-POLICY-CONFIGURATION.md). Documents do not automatically authorize all roadmap features.

The user approved these defaults explicitly for local development: password minimum 12 characters, five failed attempts lock an account for 15 minutes, idle timeout 30 minutes, absolute session lifetime eight hours. Values are backend configuration. Password maximum 128 and JWT access lifetime five minutes are implementation choices; Production policy remains subject to review.

- First setup requires Development, loopback access, a random local installation code, CSRF validation and a once-only database lock. No default user, company, branch or financial rate is seeded.
- Login uses company code and a company-scoped username. Unknown, locked, disabled or invalid credentials return a generic failure. Passwords are hashed. Refresh credentials are hashed, rotated once and replay revokes the session family.
- Company administrators create users with an initial password; the user must change it before business access. Email invitations, password recovery and MFA are not implemented.
- Company administrators manage users, permissions, branches and company accounts. Editors write only drafts in assigned branches. Viewers read assigned branches. Every private request verifies current server-side access. Changes to permissions/password/account state invalidate sessions; the last active administrator cannot be removed.
- Accounts belong to the company; Tax, Discount, Credit and Approval Route drafts belong to the selected authorized branch. Required fields, typed enums, decimal precision and foreign keys are validated server-side. The client cannot choose company ownership or submit arbitrary formulas.
- Records support create, edit, search, pagination and archive. Version conflicts reject stale writes. Archive retains history and reserved codes. Audit records share the mutation transaction.
- Money/rate JSON uses decimal strings to preserve precision through JavaScript. A configured tax rate is a proposed value, not validated legal advice or an active financial rule.
- Thai/English notifications explain validation, permission, duplicate, session and stale-record errors. Switching languages preserves form fields and checkboxes.

[Actual formulas and approval decisions](../prompts/business-models/BUSINESS-POLICY-DECISIONS.md) remain Pending. Draft CRUD does not complete policy simulation, approval, effective dates, publishing or immutable bill snapshots. Branch closure, transfers and outstanding documents are also outside this slice.

Directory follow-up (2026-10-12): company users and eligible approvers now support server-side search/pagination beyond the former 200-row cap. Search and selected-ID resolution apply the same company/branch/active-account restrictions. Choosing a candidate remains a draft configuration step and grants no approval authority. No schema/migration or auth-policy change is required.
