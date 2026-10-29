# GarageX — Foundation UI

Implemented screen: system overview with actual API/database connectivity. Thai is the initial language; the language selector changes labels/status/help text and html lang/title without storing credentials or membership data.

White sidebar/header/cards, canvas#F8FAFC, primary#2563EB, hover#1D4ED8, strong#1E40AF, subtle#EFF6FF, text#0F172A, secondary#475569, control border#64748B. Success#15803D and error#B91C1C accompany text. Focus is a visible three-pixel blue outline. There is no dark mode.

Desktop navigation is visible from768px. At360px a labelled menu toggle controls navigation and aria-expanded; Escape closes it and returns focus. Content stacks without horizontal page overflow. Status has an atomic polite live region. Retry disables while loading. Fetch has a five-second timeout, validates the response shape and shows recoverable TH/EN messages for disconnected API or unavailable database.

No login, fake Company/Branch selector or business forms are presented as functional. A clear notice identifies the unimplemented policy screens. Current module/technical wording is appropriate to this development status screen and should not be reused as end-user business copy.

Browser inspection: desktop Thai1440px and mobile English360px screenshots inspected;768px navigation/overflow checked. Keyboard menu/Escape, language switching, unavailable/error/recovery interactions checked with Playwright CLI. Full assistive-technology and accessibility audit are not claimed. See [testing](TESTING.md).
## Current Login/Master Data UI

Same-origin Thai/English first-install, login and mandatory password-change forms. Permission-aware navigation includes five typed master forms, user management, branch creation and scoped audit. Company/branch selection is visible. Save errors preserve input; language changes preserve text/select/checkbox state. Lists use explicit loading/empty/error states, versioned edit/archive and pagination. Create is disabled during list loading to prevent a late response erasing an in-progress form. Current screenshots are in output/playwright/auth-master-*.png; original Foundation screenshots are historical.

## Directory search and pagination — 2026-10-12

User management searches usernames/display names and pages 20 records at a time using the same previous/next interaction as Master Data. Empty results show an explicit message. Approval forms provide a separate searchable paged selector, preserve the selected eligible user across searches/pages, and display both name and username to distinguish duplicate names. A selected user outside the current page is resolved from the authorized backend query. An ineligible previous selection is labeled unavailable and requires replacement; no automatic substitution is made. Searching with Enter does not submit the draft; search failures retain other draft fields. Language changes retain selection and entered values.

## Reference-based Login and Settings — 2026-10-12

Current screens supersede the historical Foundation description above. Login uses a dark workshop photograph, coded GarageX wordmark, white form panel and TH/EN switch, with responsive stacking on mobile. Inputs have visible labels; password visibility has an accessible toggle. Login accepts company code and username (not email). Authorized branches are loaded only after authentication; multiple branches open a selection step. First installation is reached via a button on Login when setup is available.

Remember is opt-in and stores only username/company code alongside the language preference, never a password or authentication token. Malformed or blocked browser storage does not prevent login. Forgotten-password and initial-password buttons give truthful help: automated recovery and OTP are not implemented; an administrator-issued initial password uses the existing login and mandatory-change flow.

Settings groups personal password/language/remember preferences, administrator-only users/branches/audit links, and the five existing business Master Data draft screens. Financial policies remain drafts. The user supplied a Login reference only; Settings follows that visual style and the existing authorized features. Server authorization remains authoritative.

Browser checks passed at widths 360/768/1440 (Login desktop 1448), TH/EN, real login and forced password change, multiple branches, Viewer restrictions, Settings destinations, remembered identity clearing, and simulated expired-session recovery. Desktop Login and mobile Settings screenshots were visually inspected. Full screen-reader auditing is not claimed. See [asset provenance and generation prompt](ASSETS.md).

## Customer UI — 2026-10-12

Customers navigation supports search, pages, active/inactive filter and company-admin create/edit. Organization legal name is required even after switching language; phone/email are optional. Existing customer codes are read-only. A successful save with matching normalized name/phone/email explicitly warns without auto-merging. The inactive filter is also available for duplicate review. Contact fields are for service contact only, not marketing consent. Mobile tables scroll within a keyboard-focusable labeled region. Screenshots: output/playwright/customers-360.png, customers-768.png, customers-1440.png.

## CMS / Promotions workspace — 2026-10-20

Added a TH/EN workspace entry visible to users with content or promotion read permission. It links to the existing owner-scoped content and promotion draft forms, explains the pending live-use gates, and adapts links to write permission. It labels public publishing, media delivery, approved promotion revisions and POS redemption as unavailable; no live/publish action is represented. Draft preview remains private and existing save operations persist Draft records through CMS owner APIs. The workspace layout stacks on narrow screens. Browser visual/keyboard inspection was not run in this change.

## Sidebar grouping — 2026-10-20
Functional TH/EN collapsible groups now organize the default menu and configured top-level links. Overview remains outside groups. Only existing permitted entries are grouped; empty categories disappear. Active categories expand on render, while configured custom group hierarchies retain their labels and structure. Mobile uses the existing navigation toggle with the same grouped contents.

### First-level menu appearance — 2026-10-20
Navy sidebar now uses pale blue text with white active labels and related SVG icons. Category headers have 32px tinted icon tiles, right-side disclosure chevrons and counts; expanded categories have a subtle blue panel. Shared route icons distinguish service, inventory, checkout, finance and promotions. Desktop width is 248px and existing mobile collapse behavior remains. Custom root groups also use icon tiles, with icons from their existing menu configuration.
