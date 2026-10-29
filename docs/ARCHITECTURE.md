# GarageX — Architecture

Current slice: Foundation, Login/Company-Branch permissions and five typed Master Data draft modules, verified locally on 2026-10-09. Production gates remain open.

ASP.NET Core net10.0/C#14 and MariaDB form a modular monolith. Authentication owns users, sessions and rotating refresh credentials. Company owns companies, branches and memberships. Accounting, Tax, Pricing, Billing and Approvals each own separate typed tables and validation. Shared DraftEndpoints reuse HTTP/scoping/version/audit mechanics; they are not universal table CRUD or an arbitrary formula evaluator.

Frontend is TypeScript/Vite/Tailwind, with Thai/English forms, errors and permission-aware navigation. The combined build serves frontend and API from one origin. JWT access and refresh tokens are HttpOnly SameSite=Strict cookies, never localStorage values. Unsafe API requests require antiforgery validation; production cookies require HTTPS. Current database state, not client roles or stale JWT claims, determines access.

Company administrators manage their own company and branches. Editors manage branch drafts; Viewers read branch drafts. Company-wide accounts can only be changed by company administrators. Role/account changes revoke sessions. Pending users must change their initial password before business access. Mutations serialize against company permission changes and enforce optimistic versions, scoped foreign keys and audit writes in the transaction.

Financial records remain drafts. Effective-date approval, simulation, publishing, calculation and immutable confirmed-document snapshots are future owner contracts; entering a proposed approver does not grant approval authority.

| Path | Responsibility |
| --- | --- |
| src/GarageX.Api/Modules | Auth, Company and five data owners |
| src/GarageX.Api/Infrastructure | EF, HTTP boundaries, audit, scoped draft mechanics |
| tests/GarageX.UnitTests | Missing/invalid database config and sanitized errors |
| tests/GarageX.IntegrationTests | Real MariaDB, authentication, permissions, drafts, concurrency |
| frontend/garagex-web | Responsive TH/EN application |
| scripts | Local database, auth initialization, build and verification |
| prompts | Reference requirements and SDLC workflow |

No Redis, job server, email provider or object storage is required by this slice. See [current rules](BUSINESS-RULES.md) and [remaining gates](PROGRESS.md).

## Customer directory slice — 2026-10-12

Owning module: Modules/Crm/Customer.cs; additive CrmCustomers table, scoped unique code and normalized search indexes, company FK with restricted deletion. Identity remains stable on edits/deactivation. Company-row locking serializes mutations with expected-version checks and atomic metadata-only audit. Data and normalized fields remain inside CRM. Existing financial draft modules are unchanged. The frontend adds Customers navigation and reuses language, request, pagination and scope handling. Forms stay disabled across rerenders while a mutation is in progress.
