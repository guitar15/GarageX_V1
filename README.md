# GarageX — Application + AI Agent SDLC

Local application includes .NET10/C#14, MariaDB, Login, Company/Branch permissions and Thai/English Master Data for accounts, tax, discounts, credit and proposed approval routes. Business policies remain drafts; this is not a Production release.

## Run locally on Windows

Prerequisites: PowerShell7, .NET SDK10.0.401, Node24.21.0 and npm11.19.0. Run from this workspace root:

```powershell
./scripts/Start-LocalDatabase.ps1
./scripts/Update-LocalDatabase.ps1
./scripts/Build-App.ps1
./scripts/Start-App.ps1
```

Open http://127.0.0.1:5180/ . The published local artifact serves both frontend and API; a separate Vite server is not needed. On first use, click the first-install button on the Login page, then enter the installation code from ignored .local/setup-code.txt and create your own company, branch and administrator. There are no built-in default login credentials. For this local workspace only, a user-requested admin account was provisioned; its private handoff is in ignored .local/default-login.txt. Change its password through Settings after signing in. Start-App generates the local authentication key if absent. Password minimum is 12 characters. Stop the app before rebuilding; Windows locks the running artifact. Stop the app with Ctrl+C. Stop the database with ./scripts/Start-LocalDatabase.ps1 -Stop. Credentials and database data remain only in ignored .local; do not share that directory.

For frontend development, start ./scripts/Start-Api.ps1 in one terminal and npm run dev --prefix frontend/garagex-web in another. Vite runs at http://127.0.0.1:5173/ and proxies API calls to5180. Port5080 is reserved by Windows on the current host.

## Verify

```powershell
./scripts/Start-LocalDatabase.ps1
./scripts/Verify.ps1 -RequireDatabase
```

The startup script sets GARAGEX_TEST_CONNECTION in the current PowerShell process. The database gate creates and drops only generated garagex_test_* databases. Without -RequireDatabase and a connection, the database test is explicitly skipped, not passed.

- [Progress and remaining gates](docs/PROGRESS.md)
- [Exact dependency versions and support constraints](docs/DEPENDENCIES.md)
- [Testing and evidence](docs/TESTING.md)
- [Database setup](docs/DATABASE.md)
- [Architecture](docs/ARCHITECTURE.md)
- [AI Agent SDLC workflow](prompts/ai-agent-sdlc/README.md)
- [21 Business Models](prompts/business-models/README.md)

EF Core9/Pomelo9 passed the local compatibility spike on .NET10, but EF9 support ends2026-11-10. Revisit the maintained provider choice before Production. Financial formulas and actual approvers still need confirmation; configurable Master Data requirements do not approve those values automatically.
