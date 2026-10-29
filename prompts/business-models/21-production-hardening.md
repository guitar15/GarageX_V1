# GarageX — Production Hardening

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Common / deployment

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Production Operations

อ่าน [Production Operations](PRODUCTION-OPERATIONS-RULES.md) เมื่อ Feature กระทบ deployment/recovery/configuration หรือ release gates ใช้ actual evidence และ owner contracts; ค่า POLICY-16 ยัง Pending ไม่ถือว่า production-ready และไม่อนุญาต deploy อัตโนมัติ

## ข้อกำหนดจากต้นฉบับ
## 33. Phase 0 — Bootstrap and Compatibility Gate

For an empty repository, absence of context files is expected. For an existing repository, inspect and preserve its conventions; do not overwrite working foundations.

Bootstrap sequence:

1. Inspect the repository, installed SDK, package sources, Docker availability, and existing configuration. Report actual findings.
2. Create a minimal solution, API project, unit/integration test projects, and relevant module folders only. Do not generate empty CRUD implementations for the entire roadmap.
3. Create AGENTS.md and initial docs: ARCHITECTURE.md, BUSINESS-RULES.md, DATABASE.md, API.md, TESTING.md, DECISIONS.md, DEPENDENCIES.md, and PROGRESS.md. Add IMPORT.md or CMS.md when those features begin.
4. Separate confirmed requirements, proposed decisions, and unresolved blockers. Generated documentation does not make an assumption approved.
5. Verify the .NET 10 / C# 14 target, EF Core version, MariaDB EF provider, database image, and migration tooling against official support information and an executable spike. Do not assume matching version numbers imply compatibility.
6. Record exact versions, support references and verification date in DEPENDENCIES.md. Pin SDK using global.json, package versions centrally or consistently in project files, and container versions. Avoid floating `latest` images. Do not silently downgrade the target stack to resolve incompatibility; report alternatives.
7. Add configuration templates containing placeholders, secret exclusions, dependency injection, structured logging, error handling, and health endpoints. Never commit real credentials or a fixed privileged production password.
8. Add a local MariaDB Compose service with healthcheck and persistent development volume. Add Redis/storage only when needed by the selected slice. Development containers are not production infrastructure.
9. Create a minimal frontend shell using section 45, document its install/build commands, and verify responsive navigation. Prove backend restore/build, migration generation, application to a disposable MariaDB database, and persistence read/write. A temporary probe must not become an unexplained business table.
10. Add repeatable test and local-run instructions and a CI build/test gate consistent with repository hosting. If execution infrastructure is unavailable, record BLOCKED rather than successful completion.

Bootstrap acceptance:

- Fresh checkout setup is documented and reproducible.
- API starts and readiness reflects required database availability without exposing secrets.
- Migration applies to the pinned MariaDB instance and the persistence test passes.
- Build and relevant tests pass; exact commands and outcomes are recorded.
- No unsupported compatibility claim, fake test result, or unnecessary business module is introduced.

## 42. Verification Evidence and Session Handoff

Use one consolidated verification run after implementation and repeat checks only to resolve changes or concrete risks. No invented command output, test count or performance claim.

| Status | Meaning |
| --- | --- |
| Passed | Executed successfully; evidence recorded |
| Failed | Executed and failed; include relevant failure and impact |
| Not Run | Applicable check has not been executed |
| Blocked | Required prerequisite is unavailable; identify it |
| Not Applicable | Check is irrelevant to this change; explain briefly |

Record command, environment/database version, result and relevant artifact or log location. Required failed, blocked or unexecuted gates mean implementation is not verified Done. Clearly separate completed code from verified behavior.

Migration checks cover both fresh database creation and upgrade from the prior supported schema when relevant. Review generated SQL, data backfill, nullability, uniqueness, collation and destructive changes. Never apply destructive production changes just because local migration succeeded. Use a reviewed forward-fix or tested rollback/restore plan appropriate to the change.

Test financial calculations, state transitions, scope isolation, atomic rollback and real concurrency rather than superficial assertions that mirror implementation. Docker Compose configuration validation is not proof that services start; boot and exercise required services when possible.

Update docs/PROGRESS.md with current slice, completed acceptance criteria, outstanding gates, decisions, changed migrations and the next safe task. On resume, inspect current repository state before using the handoff. Do not rely on chat memory as the sole project record.

Final feature report: outcome, important changes, acceptance results, migration impact, verification table, unresolved decisions/limitations, and suggested commit message. Avoid listing irrelevant sections merely to fill the report.

## 43. Production Readiness Gate

Feature completion is distinct from production approval. Before an authorized release, verify:

- Environment-specific configuration, secret provisioning and rotation, TLS and restricted network/database access.
- Tested backup and restore procedure with agreed recovery objectives; include object storage where used.
- Reviewed migration execution, deployment/rollback procedure and restore compatibility.
- Structured logs with redaction, health/readiness checks, metrics, alerting and operational ownership.
- Retry limits, job recovery, outbox backlog handling and idempotent external delivery where applicable.
- Load tests against agreed workloads and targets, query/index review and resource limits.
- Dependency/license review, sensitive-data retention and authorization regression tests.
- Business-owner validation of accounting/tax behavior and reconciliation where those modules are in scope.

If any required gate is missing, report the exact limitation and do not label the system production-ready. Deployment requires authorization for the target environment.

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/21-production-hardening.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Production Hardening
Owning module: Common / deployment
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
Preserve Confirmed / Proposal / Design Requirements status.
DISCOVERY_ONLY: return design and acceptance tests; do not edit application code.
BOOTSTRAP, if selected for Foundation: implement only section 33 and required shell.
IMPLEMENT: complete the authorized feature, relevant UI, tests and documentation.
Finish independent work when material business decisions block part of the scope.
Use owner-module contracts and authorized Company/Branch scope.
Preserve applicable atomicity, audit, concurrency and idempotency requirements.
Do not implement unrelated modules or deploy without explicit authorization.
Report Passed / Failed / Not Run / Blocked / Not Applicable with evidence.
```