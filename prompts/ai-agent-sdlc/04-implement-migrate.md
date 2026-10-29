# 04 — Implement / Migrate

ใช้เฉพาะ Mode และ scope ที่อนุญาตจริง อ่าน approved/confirmed decisions ที่เกี่ยวกับ Feature ก่อนแก้

- ตรวจ callers/config/exports/UI ที่กระทบ ใช้ helper/pattern เดิม ทำ smallest complete change
- implement validation, permissions, error handling และ invariants ตาม design
- ไม่รวม unrelated feature; ไม่ติดตั้ง dependency หากของเดิมเพียงพอ
- migration ต้องมี compatibility/data-loss assessment และ recovery path; ซ้อมใน target ที่ได้รับอนุญาตก่อน
- ไม่รัน destructive migration หรือเขียน Production จากการอ่าน prompt นี้
- เพิ่มการตรวจที่มีความหมายสำหรับ logic ใหม่/แก้บั๊ก โดยเฉพาะเงิน security concurrency และ migration; งานเอกสาร/เปลี่ยนเล็กตรวจตามความเสี่ยง
- อัปเดต traceability ด้วย actual file/test references และระบุ design deviations

Gate: authorized scope ครบและพร้อมตรวจ พร้อมระบุส่วนที่ค้างจาก decision; BOOTSTRAP ใช้เฉพาะ Foundation ที่เลือกจริง