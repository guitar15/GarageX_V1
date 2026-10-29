# 03 — Design

ใช้ pattern/contracts เดิมก่อนสร้างใหม่ ออกแบบเฉพาะ Feature ที่เลือก

ผลที่ต้องระบุเมื่อเกี่ยวข้อง:
- UI flow รวม validation, loading/empty/error, menu permission และข้อความไทย/อังกฤษตาม Notification design
- API/owner contract, authentication/Company-Branch authorization และ trust-boundary validation
- data fields/keys/constraints, lifecycle, version/snapshot และ deletion/reference policy
- transaction boundary, audit, idempotency/concurrency และ failure/recovery behavior
- event/outbox/consumer contracts และ cross-module reconciliation
- migration/backfill/compatibility/rollback หรือเหตุผลไม่ต้อง migrate
- acceptance-to-design mapping และนโยบายที่ยังค้าง

Gate: design รักษา invariants และข้อมูลเดิม ไม่มี bypass owner contract; ใน DISCOVERY_ONLY ส่ง design/acceptance plan แล้วหยุดก่อน application implementation