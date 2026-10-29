# GarageX — Feature Traceability

กรอกเฉพาะ Feature ที่ได้รับมอบหมาย ไม่สร้างรายการ passed ล่วงหน้า กฎไม่มี ID ใช้ filename/section/ข้อเป็น source reference ที่ตรวจย้อนกลับได้

| Rule/source reference | Status/source version | Owner module | Requirement / Acceptance ID | Design reference | Actual change reference | Test/check ID | Result | Evidence | Decision / unresolved gap |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ระบุจริง | Confirmed/Proposal/Design Requirements | owner | Given/When/Then | path/section | file/symbol/migration หรือ N/A | actual test/check | Not Run | ยังไม่มี | ระบุที่ค้าง |

Result ใช้ Passed / Failed / Not Run / Blocked / Not Applicable พร้อมเหตุผลและ actual evidence
acceptance plan ไม่ใช่ executable test และชื่อ test ไม่ใช่หลักฐานว่ารันผ่าน
เมื่อ source/change/environment เปลี่ยน ตรวจผลกระทบและอัปเดตแถวที่เกี่ยวข้อง
template นี้แก้รูปแบบการบันทึกสำหรับงานใหม่ ไม่ใช่ทะเบียน Rule→Test ที่กรอกครบทั้งระบบแล้ว