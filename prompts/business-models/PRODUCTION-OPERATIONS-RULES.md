# GarageX — Production Operations — Design v1.0

วันที่: 2026-10-09 | สถานะ: Design Requirements / Pending operational decisions
แหล่ง: Master Prompt v2.17 หัวข้อ33/40/42/43 และคำขอผู้ใช้
อ่าน [Shared Core](00-shared-core.md), [Production](21-production-hardening.md) และ [Decision register](BUSINESS-POLICY-DECISIONS.md) ร่วมกัน
เอกสารนี้เป็นข้อกำหนดและแบบบันทึก ไม่ใช่คำสั่ง deploy และไม่ใช่หลักฐานว่าระบบพร้อมใช้งานจริง

## ข้อเท็จจริงที่ตรวจพบ

ตรวจ workspace D:/AI/GarageX วันที่2026-10-09: ระดับบนมีเฉพาะ prompts และค้นไฟล์ที่ไม่ใช่ Markdown ไม่พบไฟล์ application/configuration ใน workspace นี้ ไม่ได้ตรวจเครื่องเซิร์ฟเวอร์หรือระบบภายนอก จึงยังระบุ actual deployed versions, endpoint, infrastructure, owner names หรือผล restore ไม่ได้
ค่าที่ไม่พบให้ระบุ Not verified ห้ามนำค่าตัวอย่างหรือ target ใน Master มาแทนค่าที่ติดตั้งจริง

## ทะเบียนค่าระบบจริง

ทุกแถวต้องมี Environment, actual value/reference, source evidence, verified at, verifier, primary owner, backup owner และสถานะ Not verified / Verified / Not applicable พร้อมเหตุผล แยก Production จาก Staging ชัดเจน

| กลุ่ม | ค่าที่ต้องตรวจจากระบบจริง | สถานะรอบนี้ |
| --- | --- | --- |
| Release | commit/tag, artifact digest, build ID, deployment time, migration version | Not verified |
| Runtime | SDK/build runtime และ runtime ที่รันจริง, framework/provider/library versions, compatibility result | Not verified |
| Database | engine/version, schema version, timezone, encoding, connection limits, HA topology | Not verified |
| Infrastructure | host/region, OS/container image digest, resource limits, network ingress/egress, DNS/TLS expiry | Not verified |
| Application | public URL, Company/Branch scope setup, Asia/Bangkok display, UTC persistence convention ที่ยืนยันแล้ว | Not verified |
| Secrets | secret-store reference/version, access owner, rotation/expiry; ห้ามบันทึก secret value | Not verified |
| Storage | object storage/location, attachment consistency, encryption/key reference, retention | Not verified |
| Recovery | backup scope/schedule/location/retention, restore point, RPO/RTO ที่อนุมัติ | Not verified |
| Capacity | workload profile, concurrency, peak volume, latency/error SLO, acceptance threshold | Not verified |
| Operations | health/metrics/log dashboards, redaction, alert routes, on-call/escalation, maintenance window | Not verified |
| Integrations | payment/notification providers, callback endpoints/auth references, retries/timeouts, external reconciliation | Not verified |

ไม่สร้างชื่อ environment variable หรือ config key โดยเดา ให้บันทึก key/path ที่ implementation ใช้จริงโดยไม่เปิดเผยค่า secret

## กฎ Production

- PROD-001: แยก desired configuration กับ observed configuration และบันทึก drift; ไม่มีหลักฐานถือว่ายังไม่ผ่าน
- PROD-002: ระบุ exact deployed versions/artifact digest และ dependency compatibility จาก build/runtime evidence ก่อน release
- PROD-003: แยก environment, account และ credentials; production data ที่ใช้ทดสอบต้องผ่านนโยบายข้อมูลที่อนุมัติ
- PROD-004: secrets อยู่ใน store ที่จำกัดสิทธิ์ พร้อม rotation/revocation; log/export/runbook ไม่เก็บรหัสผ่าน token private key หรือ connection string ที่มี secret
- PROD-005: ตรวจ TLS/network/access ด้วยหลักฐานจริง; health endpoint ไม่เปิดเผย credentials หรือข้อมูลลูกค้า และ readiness สะท้อน dependencies ที่จำเป็น
- PROD-006: กำหนด primary/backup owner และ escalation สำหรับทุก critical component; ชื่อบทบาทอย่างเดียวไม่ถือว่ามีผู้รับผิดชอบจริง
- PROD-007: RPO/RTO, SLO/workload, backup/log/evidence retention และผู้อนุมัติเป็น POLICY-16 Pending จนมีผู้มีอำนาจยืนยัน
- PROD-008: backup ครอบคลุม DB, attachments/object storage, configuration references และ keys ที่จำเป็นต่อ restore; ทดสอบความสอดคล้องระหว่างข้อมูลและไฟล์
- PROD-009: การมี backup สำเร็จไม่แทนผล restore; ทดสอบ restore ในสภาพแวดล้อมแยกพร้อมวัด data loss/recovery time จริง
- PROD-010: จัดทำ recovery inventory และ runbook ที่อ้าง artifact/backup/schema versions; ห้าม overwrite Production ระหว่างการซ้อม
- PROD-011: แผน rollback ต้องตรวจ schema/data compatibility; migration ที่ย้อนกลับไม่ได้ต้องมี forward fix หรือ restore strategy ที่ทดสอบแล้ว
- PROD-012: ก่อน cutover ระบุ write freeze, in-flight requests/jobs, pending payment และ recovery checkpoint; การเปิดเขียนใหม่ต้องผ่านผู้มีอำนาจตามแผน
- PROD-013: restore ต้องรักษา financial source uniqueness, stock movements, point ledger, promotion quota และ import batch state; ห้าม replay mutation โดยไม่มี idempotency/reconciliation
- PROD-014: payment callback/outbox หลัง restore อาจเคยสำเร็จภายนอกแล้ว ต้องตรวจ provider/source state ก่อน retry ป้องกันเรียกเก็บ คืนเงิน หรือส่งข้อความซ้ำ
- PROD-015: ตรวจ session/token revocation และ authorization หลัง restore; ไม่เปิดสิทธิ์เก่าที่ถูกถอนกลับมาโดยไม่ตรวจสอบ
- PROD-016: monitoring ครอบคลุม availability/errors/latency/resource, DB/storage capacity, backup age, failed jobs/dead letter และ integration failures พร้อม threshold/owner
- PROD-017: retry มีขอบเขตและ backoff; งานล้มเหลวมีสถานะ/หลักฐาน/owner และขั้นตอน retry หรือ reconcile โดยไม่แก้ยอดธุรกิจด้วยมือข้าม owner contract
- PROD-018: load test ใช้ workload ที่อนุมัติ วัดผลตาม threshold และระบุ hardware/data scope; ไม่สรุปจากจำนวน request อย่างเดียว
- PROD-019: release evidence ครอบคลุม authorization/Company-Branch isolation, migration, restore/rollback, financial invariants และ relevant regression ตาม Feature
- PROD-020: evidence มี check ID, environment, release digest, timestamp UTC/Asia-Bangkok, operator, command/tool version, expected/actual, redacted artifact reference และ reviewer
- PROD-021: สถานะผลตรวจใช้ Passed / Failed / Not Run / Blocked / Not Applicable; Passed ต้องมีผลจริง, Blocked ต้องระบุเหตุและ owner, N/A ต้องมีเหตุผลที่รับรอง
- PROD-022: release gate บังคับต้องผ่านทุกข้อที่เกี่ยวข้อง; หลักฐานขาด/หมดความใช้ได้หลังเปลี่ยนระบบห้ามอ้าง readiness เดิม ต้องตรวจ affected gates ใหม่
- PROD-023: incident บันทึก severity, impact/scope, timeline, owner, containment, recovery, customer communication และ follow-up; ห้ามเผย secret/ข้อมูลส่วนบุคคลใน notification
- PROD-024: deploy/cutover/restore ทับระบบจริงต้องอยู่ในขอบเขต authorization ที่ได้รับและมี abort criteria; เอกสารฉบับนี้ไม่ถือเป็น authorization

## ผู้รับผิดชอบที่ต้องกรอก

| งาน | Primary / Backup actual names | ผู้รับรอง/หลักฐาน |
| --- | --- | --- |
| Runtime/network/TLS/release | ยังไม่ระบุ / ยังไม่ระบุ | Pending |
| Database/storage/backup/restore | ยังไม่ระบุ / ยังไม่ระบุ | Pending |
| Security/secrets/access | ยังไม่ระบุ / ยังไม่ระบุ | Pending |
| Payment/accounting reconciliation | ยังไม่ระบุ / ยังไม่ระบุ | Pending |
| Business validation/branch operations | ยังไม่ระบุ / ยังไม่ระบุ | Pending |
| Incident commander/go-live approval | ยังไม่ระบุ / ยังไม่ระบุ | Pending |

คนเดียวรับหลายบทบาทได้เมื่อได้รับมอบหมายจริง ระบุช่องทางติดต่อและ escalation ในทะเบียนที่ควบคุมการเข้าถึง ไม่เผยเบอร์ส่วนตัวในเอกสารสาธารณะ

## คู่มือกู้คืน — ต้องซ้อมและเติมค่าจริงก่อนใช้

1. เปิด incident ระบุ environment/release/impact และมอบหมาย incident commander; เก็บหลักฐานก่อนแก้ ระบุเงื่อนไขหยุดและช่องทางแจ้งผู้ใช้งาน
2. ประเมินการหยุดเขียนตาม runbook ที่อนุมัติ รวม API/POS/import/jobs/callbacks; เก็บ in-flight/payment-unknown/outbox checkpoints ไม่ลบ queue ทิ้ง
3. ตรวจ backup identity/integrity, recovery point, DB/schema/runtime versions, storage snapshot และ key availability; หากไม่ครบหยุดและ escalate
4. กู้ไป isolated target ที่ไม่มี outbound payment/notification จริงก่อน ตรวจ schema compatibility และสิทธิ์เข้าถึง ห้ามซ้อมทับ Production
5. ตรวจ row/ledger integrity, attachment references และยอดลูกหนี้/รับเงิน/คืนเงิน/บัญชี/คลัง/แต้ม/สิทธิ์โปรโมชันเทียบ recovery point; ให้ owner แต่ละโมเดลรับรอง
6. เทียบรายการภายนอกที่เกิดหลัง recovery point เช่น payment callbacks; สร้างแผน reconcile ผ่าน owner contracts ตรวจ source-unique/idempotency ก่อนเปิด replay
7. ทดสอบ login/revocation/branch authorization, readiness, representative business flow และ rollback/abort path; วัด RPO จากช่องว่างข้อมูลจริงและ RTO จากเวลาหยุดบริการจนใช้ได้
8. ขออนุมัติ cutover ตามอำนาจที่กำหนดและ authorization ที่มีอยู่; ใช้ endpoint/config steps ที่ตรวจจริง เปิดงานเป็นลำดับตาม dependency พร้อม monitoring
9. ตรวจ reconciliation ซ้ำหลังเปิดบริการ บันทึกข้อมูลสูญหาย/ข้อยกเว้นและผู้รับรอง; ปิด incident เมื่อผ่านเกณฑ์ เก็บหลักฐานและแก้ runbook จากผลซ้อม

ทุกขั้นต้องเติม actual commands, target identifiers, preconditions, expected output, operator, abort/rollback step จาก infrastructure ที่ตรวจแล้ว ไม่เดาคำสั่ง destructive

## ทะเบียนหลักฐานตั้งต้น

| Check | ผลรอบนี้ | หลักฐานที่ยังต้องจัดหา |
| --- | --- | --- |
| Workspace inventory | Passed เฉพาะการสำรวจเอกสาร | Get-ChildItem และ rg --files: พบเฉพาะ Markdown ใน workspace; ไม่ใช่ server inventory |
| Runtime/config/compatibility | Not Run | observed config, pinned versions, build/deployment evidence |
| Security/access/isolation | Not Run | TLS/access/session/scope regression results |
| Backup/restore/rollback | Not Run | backup IDs, isolated drill logs, measured RPO/RTO, reconciliation |
| Load/SLO/alerts/job recovery | Not Run | workload approval, measured results, alert receipt/retry evidence |
| Business/payment reconciliation | Not Run | owner-signed results and external source reconciliation |
| Production readiness | Not Run | confirmed POLICY-16, actual owners and applicable release gates |

ตารางนี้ไม่ใช่ full Rule→Test registry; เชื่อม check IDs กับ Rule IDs/test IDs/artifact paths ของ implementation เมื่อมีจริง

## Notification ไทย / English

- OPS_BACKUP_FAILED — TH: สำรองข้อมูลไม่สำเร็จ ผู้ดูแลกำลังตรวจสอบ กรุณาดูเวลา backup ล่าสุดที่สำเร็จ / EN: Backup failed. The administrator is investigating. Check the last successful backup time.
- OPS_RECOVERY_VALIDATING — TH: กำลังกู้คืนและตรวจสอบข้อมูล ยังไม่เปิดรับรายการใหม่ กรุณารอประกาศพร้อมใช้งาน / EN: Recovery and data validation are in progress. New transactions are paused. Please wait for the service-ready update.

ส่งเฉพาะผู้มีสิทธิ์ตาม [Notification design](NOTIFICATION-I18N-DESIGN.md); ข้อความว่าเจ้าหน้าที่กำลังตรวจสอบใช้ได้เมื่อมีผู้รับเรื่องจริง มิฉะนั้นใช้ข้อความให้ติดต่อผู้ดูแลและแสดงสถานะที่ตรวจพบ

## Acceptance plan — ยังไม่ได้รันบนระบบจริง

- PROD-AC01: ค่าที่ไม่มีหลักฐานแสดง Not verified และไม่ถูกสรุปว่า production-ready
- PROD-AC02: ตรวจ release digest/schema/runtime จริงตรงกับ compatibility evidence
- PROD-AC03: ตรวจเอกสาร/log/export ไม่เผย secret และสิทธิ์อ่าน evidence จำกัดถูกต้อง
- PROD-AC04: alert critical มี primary/backup ที่ได้รับจริงและซ้อม escalation สำเร็จ
- PROD-AC05: isolated restore กู้ DB และไฟล์ที่สัมพันธ์กันได้พร้อม measured RPO/RTO
- PROD-AC06: rollback ที่ schema ไม่เข้ากันถูกปฏิเสธและเลือก recovery path ที่ทดสอบแล้ว
- PROD-AC07: callback/outbox replay หลัง restore ไม่เรียกเก็บ/คืนเงิน/ส่งซ้ำ
- PROD-AC08: reconciliation ตรวจพบข้อมูลหลัง recovery point ที่ขาดและส่งต่อ owner ได้
- PROD-AC09: revoked sessions และ Company/Branch isolation ยังถูกบังคับหลัง restore
- PROD-AC10: load results ผ่าน threshold ที่อนุมัติและแสดง workload/resources ที่ใช้
- PROD-AC11: job failure/dead letter มี bounded retry และ recovery audit trail
- PROD-AC12: missing/failed/stale mandatory evidence ทำให้ release gate ไม่ผ่าน
- PROD-AC13: incident drill มี timeline/abort/operator/actual outputs และ business sign-off
- PROD-AC14: notification TH/EN บอกผลกระทบ/ขั้นตอนถัดไปตรงสถานะจริง ไม่เผยข้อมูลลับ
- PROD-AC15: cutover เปิดเขียนเมื่อได้รับ authorization และผ่าน validation ตามแผนเท่านั้น
- PROD-AC16: N/A และ exception มีเหตุผล/ผู้รับรอง ไม่ถูกใช้แทนผลตรวจที่ยังไม่ได้รัน