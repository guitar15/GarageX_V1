# 01 — Discover

อ่าน Task และคำขอจริง ตรวจ repository instructions, โครงสร้าง/code/config/tests ที่มีจริง และ selected model กับ supplement ที่เกี่ยวข้อง ก่อนเสนอการเปลี่ยน

บันทึก:
- ปัญหา ผู้ใช้งาน business outcome และพฤติกรรมปัจจุบันที่มีหลักฐาน
- Mode, in/out scope, source paths/version/status, environment และสิทธิ์ที่มี
- callers, data/permissions, related modules และส่วนที่ยังไม่มี
- assumptions, unknowns และ evidence references ที่ไม่เปิดเผยข้อมูลลับ

Gate: ระบุ Feature และเจ้าของข้อมูลได้ ข้อมูลไม่พบให้ Unknown ไม่สรุปว่าไม่มีในระบบภายนอก
หาก scope ยังไม่ชัด ทำ read-only discovery ต่อและขอเฉพาะข้อมูลที่จำเป็นต่อ dependent work