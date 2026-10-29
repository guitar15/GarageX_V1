# 05 — Test / Review

รัน checks ที่เหมาะกับ diff และกฎต้นฉบับ เช่น build, validation, unit/integration, API/UI, permission/scope, money reconciliation, idempotency/concurrency และ migration compatibility
ไม่ถือว่า acceptance plan หรือคำสั่งที่ยังไม่รันเป็นผล Passed

| Check/Test ID | Rule/Acceptance | Environment/release | Expected | Actual | Status | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| กรอกเมื่อรัน | source reference | actual target | expectation | observed result | Not Run | actual artifact/path |

สถานะ: Passed / Failed / Not Run / Blocked / Not Applicable; Failed ระบุ defect, Blocked ระบุสาเหตุ, N/A ระบุเหตุผล
Review ต้องอ่าน connected code/callers และตรวจ correctness, data exposure/loss, scope, error paths และความจำเป็นของ change
แก้ findings ที่อยู่ใน scope แล้วรัน affected checks ซ้ำ; หลักฐานเก่าที่ไม่ตรง diff ไม่ใช้แทนผลปัจจุบัน

Gate: mandatory relevant checks ผ่าน มีหลักฐาน และไม่มี unresolved blocking finding; ถ้า environment ไม่พร้อมรายงานข้อจำกัดจริง ไม่รับรองความพร้อม