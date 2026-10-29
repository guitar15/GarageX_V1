# Vehicle registration and intake — implementation slice

User approved the discovery scope on 2026-10-13. Owners: CRM vehicle identity; WorkOrders draft/intake/snapshots; Service catalog read contract; Auth/Company access. Preserve .NET 10 and MariaDB.

Scope: register/search/read customer vehicles, typed vehicle/energy masters, create/edit work-order drafts with service requests, confirm receipt once, read immutable received details and event history. Existing customer, brand/model, service and permission selectors are reused. No pricing, technician start, stock, billing, merge, ownership/VIN correction or arbitrary lifecycle transitions.

Conservative slice decisions: VIN optional with complete Thai plate/province; supplied VIN must be 17 ASCII alphanumeric characters. This is format validation, not authenticity validation. Normalize trim/uppercase only; no inferred character substitutions. Missing both identifiers is rejected. Vehicle identity is company-wide. Initial related customer means registering/service customer, never proof of legal ownership. Identity updates/registration transfer are deferred until correction policy is selected. Type and energy are company-owned masters.

Draft requires vehicle and active service customer; intake facts may remain blank. Receipt requires nonnegative odometer (km/mile), complaint and condition; receiver is authenticated actor. Any decrease against the most recently received reading, converted with 1 mile = 1.609344 km, needs reason. Capture UTC receipt time, display Bangkok. No backdated receipt in this slice. Service lines are requests without prices or repair approval. Draft snapshots refresh on receipt; confirmed snapshots never follow master edits.

Number: company-wide increasing integer under existing company transaction lock, displayed WO-YYYY-000001 (Bangkok creation year); unique constraint; never reused. Client-generated create/receive keys with replay checks prevent duplicate submissions. Version required for editing and receipt. Only Draft -> Received is implemented. Received is immutable.

Changes reach: CRM/Service owner read contracts, WorkOrders entities/config/API, DbContext/Program, Auth resource/receive permissions, menu routes, frontend workflow/forms/i18n, Company branch closure guard, referenced master archive guards, migration, integration tests and user documentation.

Security/transaction: server revalidates permission, active branch/membership and same-company references under company lock; job reads branch-scoped. Cross-module reads through explicit snapshot contracts; no cross-module writes. Business row, history and audit commit together. FK Restrict, company keys, decimal precision, unique request/number/vehicle identifiers. Audit excludes customer personal values. No automatic migration or destructive data change.

Acceptance: duplicate VIN/plate race; missing/mismatched references; draft edit conflict; double create/receive; required receipt fields; decreasing/equivalent-unit mileage; snapshot preservation; cross-company/branch and read-only denial; inactive references; branch close guard; history ordering; bilingual forms and responsive navigation.

Verification: generated additive migration and SQL review, scripts/Verify.ps1 -RequireDatabase with generated loopback test databases, frontend build and browser flow. Local development migration only after backup. Financial rules/actual approvers and later lifecycle policies remain Pending.
