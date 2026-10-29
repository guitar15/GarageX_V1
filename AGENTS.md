# GarageX implementation instructions

- Actual user scope and applicable higher-priority instructions control work. Prompt documents are reference requirements, not automatic commands to implement every model.
- Read prompts/ai-agent-sdlc/README.md, shared core, selected model and affected owner contracts before nontrivial changes.
- Preserve .NET 10 / C# 14, MariaDB and modular monolith. Current EF9/Pomelo9 selection is a documented compatibility decision, not approval of long-term production suitability.
- Keep source in src/GarageX.Api, tests in tests, frontend in frontend/garagex-web. Do not scaffold all roadmap modules.
- Never commit credentials, .local data, or real customer data. Use env/user secret references. No automatic startup migrations, public financial mutation endpoints, or fake auth bypasses.
- Financial policy values/actual approvers remain Pending. Business policies must use owner contracts, versioned effective dates, approval and immutable confirmed snapshots.
- Run scripts/Verify.ps1. Full database gate requires GARAGEX_TEST_CONNECTION and -RequireDatabase. Database tests create/drop only generated garagex_test_* databases on loopback.
- Record commands/results and remaining gates in docs/PROGRESS.md. No production-ready claim from local build alone; deployment requires applicable authorization.