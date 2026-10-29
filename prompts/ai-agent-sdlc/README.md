# GarageX — AI Agent SDLC

จุดเริ่มใช้ชุด prompt สำหรับทำงานทีละ Feature ตาม SDLC โดยใช้ Business Model เดิมเป็นแหล่งกฎ ไม่ย้ายหรือคัดสำเนากฎเพิ่ม
สถานะ: workflow/templates พร้อมใช้; มี Foundation application แล้วตาม [Progress](../../docs/PROGRESS.md) ส่วน business modules และ Production ยังไม่ผ่านการรับรอง

## เริ่มงาน

1. คัดลอก [Task template](TASK-TEMPLATE.md) เป็นบันทึกของงาน ระบุคำขอจริง Mode และ Feature
2. ใช้ [Agent entry prompt](00-agent-entry.md) คู่กับ Task ที่กรอกแล้ว
3. เลือกโมเดลจาก [Business Model index](../business-models/README.md) อ่าน Shared Core และ dependencies เฉพาะ Feature
4. เดินตามขั้นด้านล่าง เก็บผลใน task record เดียวได้ ไม่ต้องสร้างเอกสารจำนวนมากสำหรับงานเล็ก
5. ถ้ามีนโยบายค้าง ทำ independent work ต่อ แล้วระบุเฉพาะส่วนที่ต้องรอ ห้ามเดาสูตรหรือผู้อนุมัติ

| ขั้น | Prompt | ผลลัพธ์ / เกณฑ์ผ่าน |
| --- | --- | --- |
| Discover | [01-discover.md](01-discover.md) | สภาพจริง แหล่งข้อมูล ขอบเขตและข้อจำกัด |
| Analyze / Plan | [02-analyze-plan.md](02-analyze-plan.md) | requirements, dependencies, decisions, acceptance, plan |
| Design | [03-design.md](03-design.md) | contracts/data/UI/transaction/security และ migration design |
| Implement / Migrate | [04-implement-migrate.md](04-implement-migrate.md) | authorized change และ migration/recovery ที่เกี่ยวข้อง |
| Test / Review | [05-test-review.md](05-test-review.md) | ผลตรวจจริง findings และ evidence |
| Verify / Document / Commit preparation | [06-verify-handoff.md](06-verify-handoff.md) | traceability, คู่มือ, diff และข้อจำกัด |
| Release / Operate | [07-release-operate.md](07-release-operate.md) | readiness evidence; deploy เฉพาะมี authorization |

เป็นบทบาทตามขั้นสำหรับ agent เดียว ไม่สร้าง sub-agent หรือส่งงานไป chat อื่นอัตโนมัติ ขั้นที่ไม่เกี่ยวข้องให้ N/A พร้อมเหตุผล

## เอกสารอ้างอิง

- [Shared Core](../business-models/00-shared-core.md) — ข้อกำหนดกลางจาก Master v2.17
- [Business decisions](../business-models/BUSINESS-POLICY-DECISIONS.md) — 17กลุ่มยัง Pending จนมีหลักฐานยืนยัน
- [Coverage audit](../business-models/COVERAGE-AUDIT.md) — ช่องว่างเดิม ไม่ใช่ผลทดสอบระบบ
- [Traceability template](TRACEABILITY-TEMPLATE.md) — Rule → Design → Change → Test → Evidence
- [Production operations](../business-models/PRODUCTION-OPERATIONS-RULES.md) — ค่าจริง owners recovery และ release gates

เอกสารต้นทางยังอยู่ prompts/business-models ลิงก์เดิมใช้ต่อได้ การจัด SDLC ไม่เปลี่ยน Proposal เป็น Confirmed และไม่ปิดช่องว่าง A03/A04 ของทุกโมเดลโดยอัตโนมัติ
- [Back-office configurable policies](../business-models/BACKOFFICE-POLICY-CONFIGURATION.md): เมื่อ Feature เกี่ยวกับ financial/approval policy ให้ออกแบบหลังบ้านร่วมกับ runtime consumers ไม่ hard-code ค่าธุรกิจที่ต้องตั้งค่า
