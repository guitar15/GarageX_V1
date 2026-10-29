# GarageX — Verification

Current checkpoint: 2026-10-12, user-directory and approver search/pagination on the existing Login/Master Data slice.

Run from PowerShell 7:

```powershell
./scripts/Start-LocalDatabase.ps1
./scripts/Verify.ps1 -RequireDatabase
```

The gate restores pinned tools and locked NuGet packages, builds Release with warnings-as-errors, runs real MariaDB tests, then performs npm ci/typecheck/build. Latest run passed 16 tests: four unit and twelve integration, zero failures/skips, zero build warnings/errors. Evidence: [unit TRX](evidence/directory/unit-tests.trx), [integration TRX](evidence/directory/integration-tests.trx).

| Area | Verified locally |
| --- | --- |
| Infrastructure | Missing/invalid DB settings, sanitized errors including Accept:text/html, live/ready endpoints |
| MariaDB | Both migrations, Thai text, decimal(18,4), optimistic concurrency |
| Authentication | One-time setup, CSRF, generic failures, five-attempt lock and timed unlock, logout |
| Sessions | Refresh rotation/replay revocation, idle expiration, current permission revocation |
| User lifecycle | Mandatory initial-password change and last-active-admin protection |
| Authorization | Viewer/Editor/Admin, company and branch isolation |
| Five master owners | Typed validation, exact decimal strings, duplicates, stale/concurrent writes, archive/audit |
| Frontend | Locked install, TypeScript check and Vite build |
| Registry advisory checks | NuGet including transitives and npm: no known vulnerabilities at check time |

Browser acceptance used Playwright CLI 0.1.22 against the published same-origin artifact on port 5181 and a generated disposable garagex_test_ui_* database. Checks exercised setup/login, Thai create/edit, decimals/version/pagination, company-admin branch creation, switching branch lists, user creation, mandatory password change, Viewer menus/write-button absence, TH/EN input and checkbox preservation, login failure with preserved inputs, archive visibility/version 3 and mobile menu/Escape. Screens at widths 360/768/1440 had no document overflow. Desktop/mobile screenshots were visually inspected. A clean reload reported zero console errors/warnings. The deliberately invalid login produced the expected 401.

- [Desktop administrator Thai](../output/playwright/auth-master-admin-th.png)
- [Mobile Viewer English](../output/playwright/auth-master-viewer-360.png)
- [Tablet Viewer](../output/playwright/auth-master-viewer-768.png)
- [Desktop Viewer](../output/playwright/auth-master-viewer-1440.png)

Browser testing found and corrected HTML pattern syntax unsupported under the current Unicode regex rules, and a pending list response that could erase fields when Add was clicked before loading completed. Language switching now preserves checkbox state; stale page responses are guarded. Initial CLI multiline quoting/dialog sequencing failures are not counted as application passes; subsequent checks confirmed actual state.

Windows Set-Acl failed on repeated local auth initialization due SeSecurityPrivilege. The helpers now restrict file DACLs using icacls. A targeted repeat-initialization check confirms unchanged key bytes and current-user-only protected ACLs. No real user/company was seeded in garagex_dev. The temporary browser database was removed.

Not verified: Docker execution, remote CI, full accessibility/screen-reader coverage, all browser engines, Production TLS/proxy configuration, distributed load, backup/restore, actual financial reconciliation and disaster recovery. API tests cover idle expiry but the eight-hour boundary has not been separately exercised in this checkpoint. User/approver lists now page server-side; audit still shows the latest 100 records. Original Foundation evidence/manifest files remain historical.

Final local checks: fresh auth initialization in an isolated workspace created matching setup-code/hash and protected current-user ACLs; repeat initialization preserved the signing key. The temporary check directory was removed. A scan of shared source/docs/evidence found none of the actual local database passwords, signing key or setup code. Main port 5180 returned databaseReady=true and setup.required=true; its Thai first-install screen was verified in the browser.

Directory evidence added 2026-10-12: DirectoryTests exercise 205 users, a foreign-company identity, all page boundaries, search by Thai display name, invalid page/size/search/selectedId, forbidden user administration, and disabled/pending/unassigned approver exclusion. Browser fixtures in a generated disposable database confirm user search/edit beyond 200, picker paging and selected-user retention, save/reopen, TH/EN translation, Enter search, failed search/retry and unavailable former approver. Final frontend builds and targeted retests passed after visual/retry fixes. A clean browser reload showed zero console errors/warnings; the injected network abort produced the expected error during the failure test. Screens: [360](../output/playwright/directory-picker-360.png), [768](../output/playwright/directory-picker-768.png), [1440](../output/playwright/directory-picker-1440.png). Database schema unchanged; no upgrade migration needed. Large-directory load/SLO testing remains Not Run.

## Login / Settings verification — 2026-10-12

Full scripts/Verify.ps1 -RequireDatabase passed: 4 unit and 12 integration tests, no failures/skips, Release build without warnings/errors, TypeScript/Vite build, npm audit 0 vulnerabilities. Current evidence: [unit](evidence/login-settings/unit-tests.trx), [integration](evidence/login-settings/integration-tests.trx).

Playwright CLI exercised the actual published UI/API on port 5181 with a generated garagex_test_ui_* database. Passed: real Login; password visibility and TH/EN form preservation (earlier pass); remember/forget; Settings language and destinations; widths 360/768/1440; creation/selection of a second branch; invalid password recovery; Viewer creation, forced initial password change and relogin; hidden admin controls plus actual HTTP 403; read-only Viewer Master Data. A targeted route simulation of 401 responses verified that an expired session clears the branch-selection heading/title. Malformed and unavailable localStorage still permit login and language selection. No JS exceptions occurred in the tested Settings/Viewer flow. Expected 401/403 network errors are not application crashes.

Screenshots: output/playwright/login-final-{360,768,1448}.png and settings-final-{360,768,1440}.png. Desktop Login and mobile Settings were visually inspected. No full accessibility, cross-browser or Production certification is implied.

## Customer verification — 2026-10-12

scripts/Start-LocalDatabase.ps1; scripts/Verify.ps1 -RequireDatabase: passed 4 unit + 15 integration tests (19 total), no skipped/failed tests, Release build 0 warnings/errors. CustomerTests covers normalized duplicate candidates without auto-merge, scoped unique/immutable codes, concurrent expected-version writes, inactive/reactivate persistence, redacted audit, company isolation including foreign duplicate candidates, Viewer/Editor write denial, anonymous/inaccessible-branch denial, type/contact validation and pagination. Evidence: evidence/customers/unit-tests.trx and integration-tests.trx.

Playwright CLI checked the published local UI using only explicitly fictional DEMO-CUST records: creation, organization name requirement, code conflict with form retention, TH/EN preservation, duplicate warning, deactivate/reactivate, email search and 360/768/1440 widths. Found a request/rerender interval allowing early typing before save finished; fixed shared render busy handling and verified with a delayed customer response. Required legal-name status also survives language changes. Initial search assertion failed during that interval; the corrected final flow passed. Mobile table initially wrapped narrowly; added an internal scrolling minimum-width table and visually inspected final mobile/desktop images. Existing Settings/account samples and logout were rechecked after the shared change. Final frontend typecheck/build passed. Browser verification session was logged out and its private cookie file deleted.

Current synthetic fixture: docs/examples/local-customers.json; four active and one inactive record, with two organizations intentionally sharing an example.invalid address to demonstrate duplicate candidates. No real personal data. Full accessibility, cross-browser/load tests and full CRM business workflows are not certified.

## Master Data / roles / menu verification — 2026-10-13

Full gate: `scripts/Start-LocalDatabase.ps1`; `scripts/Verify.ps1 -RequireDatabase`. MasterExpansionTests adds real-MariaDB checks for every owner fixture roundtrip, stale versions, duplicate codes, archive dependency ordering, item precision/identity, foreign company/branch references, role allowlists and grant prerequisites, assignment version/session revocation, menu cycles/visibility/delete and branch/profile guards. Existing auth, customers, service prices and financial draft tests remain enabled. No database skips.

Browser: Playwright CLI 0.1.22, actual published loopback app, fictional DEMO-* only. All 25 new owner forms edited/saved; required reference dialogs opened. Unit/item create via searched reference, in-use 409 notification, child-then-parent archive; role create/disable and user assignment/search/reopen; menu group/link create/navigate/soft-delete; empty branch create/close; CMS escaped text preview; Service Catalog sample price history and new price revision; TH/EN; 360/768/1440 widths without document overflow. Reference picker search over 22 matches verified 20 + 2 pages and final-row selection, with all temporary units archived afterward. Random QA account password was not logged/stored; account disabled after assignment test.

Screens: output/playwright/master-roles-{1440,360}.png, master-promotion-en-1440.png, master-promotion-th-360.png, master-settings-1440.png. Role desktop and promotion mobile screenshots visually inspected. Expected HTTP 409 from the archive guard and 401 during access-cookie refresh are not crashes. Early harness issues (customer response envelope, hidden status selector, path-scoped cookie handoff, Fetch Response.ok property) were corrected before acceptance; they are not unresolved application failures. Final artifact smoke and evidence are recorded in PROGRESS.md.

Limits: Chromium only; not a full accessibility/load/concurrency stress/restore certification. These UI checks do not validate active policy formulas or unimplemented transaction lifecycles.

## Vehicle / intake acceptance — 2026-10-13
IntakeTests adds four MariaDB integration cases covering concurrent duplicate identity rejection; create/receive replay; conflicting request payload; stale edits/received immutability; missing intake facts and decreasing mileage; service/customer snapshots; service revalidation rollback; branch isolation/read-only rejection; concurrent numbering; mile/km comparison; receipt-only grants; customer/branch closure guards. Latest full Verify gate: 4 unit + 27 integration =31 passed, zero skipped. Chromium tested new type/energy master forms, searched reference dialogs, register vehicle, create/edit draft, receipt persisting visible edits and immutable detail/history, Thai/English, 1440 and360 widths. See output/playwright/intake-th-1440.png and intake-en-360.png. Not a cross-browser, full accessibility or performance certification.

## Employee directory acceptance — 2026-10-14

Full `scripts/Verify.ps1 -RequireDatabase` passed 4 unit + 29 integration tests (33 total, zero skipped/failed), Release build with zero warnings/errors and frontend TypeScript/Vite. Two additional employee cases cover personal-audit redaction, date roundtrip, unique immutable user linkage, cycles, active supervisor archive guard, scoped employee/user references, denied Viewer access even when linked to the record, department/position/branch guards and stale versions. Evidence: evidence/employees/{unit-tests,integration-tests}.trx.

Playwright CLI checked the published app: create with optional date empty, select organization references, branch search, reopen/hydrate references, add-account availability when previously blank, bad email preserving edits, date update/readback, TH/EN, minimal creation, archive/filter and 360/768/1440 layouts. Desktop/mobile screenshots were inspected. Details: evidence/employees/browser-acceptance.txt. Fictional DEMO-EMP-001 retained; QA archive entry is archived; browser logged out and cookie handoff removed. No new cross-browser, accessibility, load or backup-restore certification.

## Latest Master Data browser acceptance — 2026-10-15

Playwright CLI 0.1.22 against actual local 5180 artifact, using real authenticated admin/Viewer/Editor sessions. Passed UI create/edit/read-only code/persisted name, English cancel/confirm archive and archived-list checks for accounts, tax, discounts and credit; proposed approval route created using only a temporary QA identity, checked readonly code and archived without activation. Unit created via UI; item dependency seeded through authorized owner API. Unit archive preflight blocked in Thai/English; injected network failure and stale version caused no confirmation or DELETE. After dependency archive, unit archived successfully and was independently read back in the archived list. Viewer mutation controls absent; Editor draft controls present; both denied company-master archive preflight/account create with 403. Password-change and logout used real auth APIs.

Found and fixed stale success notice remaining alongside archive failure: shared showError now clears/hides the previous success notice. Real dependency regression verified Saved visible after edit, then hidden on blocked archive in TH and EN. Final screenshot visually checked. No schema or dependency change.

Evidence: evidence/master-followup/browser-results.txt, browser-feedback-regression.txt; output/playwright/master-latest-{reference-en,viewer,editor,unit-th-1440,unit-th-360,feedback-fixed-en}.png. Screenshots for mobile, Viewer, blocker before fix and blocker after fix inspected; 360/768/1440 document overflow checks passed. Horizontal table scrolling remains intentional on mobile.

Cleanup: nine QA-UI-1015-* master records archived (five original types plus two unit/item pairs), two random-password QA users disabled and memberships removed; no existing business records modified. QA browser session logged out, private cookie handoff removed. Initial unauthenticated 401s, token refresh 401s, injected network failure and intentional stale-preview 409 are expected. A CLI dialog-dismiss retry found no modal because the script handler had already continued; readback verified results. A final archive-list wait initially targeted an off-page row after a search submitted during loading; explicit search and API readback resolved the harness check. No acceptance relies on either interrupted helper.

Coverage is the latest shared Master Data behavior and changed original five types, not a re-run of every field on all owner forms. Chromium only; full cross-browser/accessibility/load/Production gates remain open. Final full verification results are recorded in PROGRESS.md.
# Service simulation QA — 2026-10-15

Full Verify: 4 unit + 34 integration passed. Final open-ended interval adjustment: all 3 ServiceSimulationTests passed (docs/evidence/service-simulation TRX). Final frontend typecheck/Vite passed after correcting FormData capture before busy controls are disabled.

Real Chromium read-only QA on fictional DEMO-SVC-CHECK passed missing inputs, exact decimal calculation, blocked approval, TH/EN input/result preservation, input-change invalidation, zero quantity, out-of-period/overlap diagnostics, injected 409 clearing stale output while preserving input, retry and 360/768/1440 overflow checks. Evidence: `evidence/service-simulation/browser-results.txt`; screenshots `output/playwright/service-simulation-en-1440.png` and `service-simulation-th-360.png`. No business records changed. Initial anonymous 401 and injected 409 are expected. Cross-browser/full accessibility/load testing not performed.


## Work Order execution regression evidence — 2026-10-23

Full Verify gate: 4 unit + 48 MariaDB integration tests and all frontend assertions/build passed. Three execution scenarios cover approved scope, independent approver, assignment/acceptance, timer ownership/overlap, preserved technician history, sample stock issue/return concurrency and replay, repeated QC, reconciliation, credit delivery and linked warranty draft. Final focused rerun after currency and rework-time guards passed 3/3. See [progress and TRX evidence](PROGRESS.md) and [contract/remaining cases](WORKORDER-EXECUTION.md). Actual browser acceptance is blocked by browser URL policy; no cross-browser/accessibility/load/production certification.
