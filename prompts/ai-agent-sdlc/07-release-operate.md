# 07 — Release / Operate

อ่าน [Production model](../business-models/21-production-hardening.md) และ [Operations runbook](../business-models/PRODUCTION-OPERATIONS-RULES.md)

1. ตรวจ actual config/release/schema versions, named owners และ POLICY-16 ที่เกี่ยวข้อง
2. รวม compatibility/security/restore/rollback/load/alert/business reconciliation evidence ตาม mandatory gates
3. ระบุ deployment/cutover steps, authorization, abort criteria และ recovery plan จากระบบจริง
4. ถ้าไม่มี authorization ให้ส่ง concrete readiness package ที่ตรวจได้; ไม่ deploy/publish จากขั้นนี้อัตโนมัติ
5. เมื่อได้รับ authorization แล้วทำตามแผน บันทึกผลและ post-release health/reconciliation; ไม่รายงานสำเร็จจากคำสั่งเริ่มงานอย่างเดียว
6. incident ให้ใช้ runbook และบันทึก operator/timeline/evidence โดยไม่เปิดเผย secret

Gate: applicable mandatory evidence ผ่านและ authorization ครอบคลุม action จริง; unknown/Not Run ไม่เท่ากับพร้อม Production