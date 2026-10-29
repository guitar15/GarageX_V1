# GarageX — Local database

Verified runtime: MariaDB 11.4.13 (portable Windows x64), listening only on 127.0.0.1:3307. The alternative Compose service pins the official Linux image by version and manifest digest; Docker is absent on the current host, so container execution is Not Run.

## Portable Windows setup

From the workspace root in PowerShell 7:

```powershell
./scripts/Start-LocalDatabase.ps1
./scripts/Update-LocalDatabase.ps1
```

Start downloads the official archive if absent and verifies SHA-256. It creates only workspace-local data, starts a hidden console process (not a Windows service), and generates random local root/application passwords. Credentials are stored in ignored .local/database.json with inheritance disabled and current-user access. Never upload this file or reuse these development credentials in Production.

The application account has SELECT/INSERT/UPDATE/DELETE only on garagex_dev. The migration helper temporarily uses the local root credential for garagex_dev, then restores the previous connection environment variable. API startup does not execute migrations. Foundation is followed by 20261009095017_IdentityAndMasterData: company/branch/membership, users/sessions/refresh hashes, one-time setup state, audit and five owner-specific draft tables. Composite foreign keys enforce company/branch ownership; financial decimals use explicit precision and versions enforce optimistic concurrency. The setup-state seed contains no user or business defaults.

Stop the local database after stopping the application:

```powershell
./scripts/Start-LocalDatabase.ps1 -Stop
```

## Docker alternative — not executed on this host

Copy .env.example to ignored .env and supply independent random local passwords, then run docker compose up -d. Do not run portable MariaDB and Docker on port3307 at the same time. Persistent data uses the mariadb_dev volume. For this route supply ConnectionStrings__GarageX explicitly; the portable-only Update-LocalDatabase helper is not the Docker credential manager. Apply migrations with a separately authorized migration account using dotnet ef database update --project src/GarageX.Api. Do not pass passwords as command-line arguments or commit them.

## Compatibility spike

DatabaseTests reads GARAGEX_TEST_CONNECTION, requires a loopback connection without an existing database selected, creates a unique garagex_test_<guid> database, applies the actual migrations, generates a test-only probe schema and verifies EF writes/reads Thai text and decimal(18,4). Two contexts prove stale revisions fail with DbUpdateConcurrencyException. Finally it drops only the generated database. The probe schema is not a production module.

No backup restore, Production migration, failover or disaster-recovery drill has been run. These remain governed by [Production operations](../prompts/business-models/PRODUCTION-OPERATIONS-RULES.md).
SecurityTests also create isolated generated databases and exercise actual HTTP cookies/CSRF, lockout, session rotation/replay, scope and draft writes. Browser acceptance uses a separate generated test database, never garagex_dev. Auth initialization stores random signing material and a separate first-install code in ignored .local files restricted to the current Windows user.


## Authorized Master Data expansion — 2026-10-13

Applied additive migration `20261013024216_BusinessMasterDataAndPermissions` to garagex_dev after an owner-only backup `.local/before-master-expansion.sql`. Adds concrete owner master tables, custom roles/grants/assignments, menu entries and company/branch profile versions. Composite foreign keys enforce company/branch references; no startup migration added. Generated garagex_test_* databases remain the only targets for automated database tests.

For this user-authorized sample-data task, browser acceptance additionally operated on fictional DEMO-* records in garagex_dev through the authenticated app. Existing records/credentials were preserved. Temporary QA records were soft-archived, the QA role/user disabled, the QA branch closed and QA menus soft-deleted. This is a documented exception to the earlier disposable-browser-fixture description, not permission to test against real customer data. Backup restore/DR and production migration gates remain untested.

## Vehicle / intake migration
20261013132633_VehicleIntake adds CrmVehicleTypes, CrmEnergyTypes, CrmVehicles, WorkOrders, WorkOrderRequestLines and WorkOrderEvents; adds the model company/id alternate key. Up is additive; FK delete behavior Restrict. Existing data untouched. Scoped unique VIN/plate+province, order number, creation request key, request service line and history version constraints. Odometer decimal(12,1), standard hours decimal(8,4); UTC timestamps. Company lock serializes identity registration, numbering, draft edits and receipt with master/scope mutations. Job rows/events/audit use a single transaction. See evidence/vehicle-intake-migration.sql. Down drops the new tables and must not be used after business data exists without an approved recovery plan.

## Work Order execution test data — 2026-10-23

New relational tables are prefixed WorkOrderTrial or InventoryWorkOrderTrial. They reference the existing received intake and customer-selected estimate; stock totals remain separate from operational inventory and accounting. See [schema/transaction design](WORKORDER-EXECUTION.md). New migrations are additive with restricted foreign keys, unique request/version keys and explicit decimal precision; Down removes trial data and requires a preservation/recovery decision.
