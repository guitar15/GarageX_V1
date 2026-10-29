# 06 — Verify / Document / Commit Preparation

- ตรวจ diff ว่าครบ scope และไม่มี secret/unrelated files
- เติม [Traceability](TRACEABILITY-TEMPLATE.md) ให้ requirement ทุกข้อใน Feature ชี้ไป actual design/change/test/evidence หรือเหตุผลค้าง
- อัปเดตคู่มือ/decisions/config examples โดยแยก actual กับ proposed
- ถ้าแก้กฎที่คัดซ้ำจาก Master ให้ค้น affected copies ตรวจเทียบและบันทึก source version; ห้ามแก้เฉพาะสำเนาเดียวจนกฎขัดกัน
- สรุป outcome, changed files, checks/status/evidence, open decisions, migration/operational implications
- เตรียม commit summary เมื่อเกี่ยวข้อง; commit/push/PR ให้ทำตามคำขอและ authorization ที่มี ไม่ถือว่าการจัดเอกสารนี้อนุญาตเอง

Gate: ผู้รับงานตรวจย้อนกลับได้และเห็นข้อจำกัดจริง; task completion กับ production readiness เป็นคนละสถานะ