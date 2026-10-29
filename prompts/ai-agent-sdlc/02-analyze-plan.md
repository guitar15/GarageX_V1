# 02 — Analyze / Plan

อ่านผล Discover และ [Decision register](../business-models/BUSINESS-POLICY-DECISIONS.md)

1. แยก Confirmed / Proposal / Design Requirements และระบุผู้ยืนยัน/หลักฐานเมื่อมี
2. เลือก Rule IDs ที่เกี่ยวข้อง; กฎต้นฉบับที่ไม่มี ID ให้ใช้อ้างอิง filename + section + ข้อ ห้ามเปลี่ยนหมายเลขเดิม
3. ระบุ owning module, callers/contracts, scope, invariants และผลต่อข้อมูลเดิม
4. เขียน Given/When/Then รวม happy path, error, scope/permission และ concurrency/idempotency เมื่อเกี่ยวข้อง
5. จัดแผนเล็กที่สุดที่ครบ ระบุไฟล์ที่จะกระทบ tests migration และ independent/dependent tasks
6. บันทึก decision ที่ค้างพร้อมตัวเลือกและผลกระทบ ไม่เลือกสูตรเงิน/ภาษี/ผู้อนุมัติโดย AI

Gate: ทุก requirement ใน Feature มี acceptance หรือเหตุผล N/A; dependent work ที่นโยบายยังไม่ยืนยันระบุรอเฉพาะส่วนนั้น