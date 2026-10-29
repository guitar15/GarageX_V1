# GarageX — Prompts by Business Model

แยกจาก Master Prompt v2.17 ตาม 21 Business Model ในหัวข้อ 27 โดยไม่แก้ต้นฉบับ

## ใช้กับ AI Agent SDLC

เริ่มที่ [AI Agent SDLC workflow](../ai-agent-sdlc/README.md) เพื่อรับงาน วิเคราะห์ ออกแบบ พัฒนา ตรวจสอบ และส่งมอบ แล้วเลือกโมเดลจากตารางนี้ กฎต้นฉบับและสถานะยังคงเดิม

## วิธีใช้

1. อ่าน 00-shared-core.md ร่วมกับไฟล์โมเดลที่เลือก
2. กรอก Feature, Scope และ Acceptance Criteria ใน Prompt ท้ายไฟล์ แล้วเลือก Mode
3. งานข้ามโมเดลให้อ่านตาราง “อ้างอิงข้ามโมเดลตาม Feature” ในไฟล์ที่เลือก แล้วอ่านเฉพาะหัวข้อที่เกี่ยวข้องจากไฟล์ที่ลิงก์ กำหนด Module เจ้าของ Contract และ Transaction ตามกฎกลาง; ลิงก์ไม่ขยายขอบเขตงาน
4. สถานะ Proposal / Confirmed / Design Requirements คงตามต้นฉบับ การเลือก IMPLEMENT ไม่ใช่อนุมัติข้อเสนอ
5. โมเดลที่มีเพียง Roadmap ต้องระบุ Feature specification เพิ่ม ไม่เดา Business Rules

| Business Model | Prompt | หัวข้อจากต้นฉบับ |
| --- | --- | --- |
| Foundation | [01-foundation.md](01-foundation.md) | 33,43 |
| Authentication | [02-authentication.md](02-authentication.md) | 15,16,19,37,38 |
| Company / Branch | [03-company-branch.md](03-company-branch.md) | 15,35,37 |
| Admin Master Data | [04-admin-master-data.md](04-admin-master-data.md) | 35,37,39 |
| CRM / Vehicle | [05-crm-vehicle.md](05-crm-vehicle.md) | 48,55 |
| Service Center | [06-service-center.md](06-service-center.md) | 35,51 |
| HR / Workforce | [07-hr-workforce.md](07-hr-workforce.md) | 35,37 |
| Quotation / Work Order | [08-quotation-work-order.md](08-quotation-work-order.md) | 46,47,51,52,53,56,60,61 |
| Inventory | [09-inventory.md](09-inventory.md) | 46,51,53,56,58,59,61 |
| Purchasing | [10-purchasing.md](10-purchasing.md) | 57 |
| Billing / Payment | [11-billing-payment.md](11-billing-payment.md) | 49,52,53,54 |
| Tax | [12-tax.md](12-tax.md) | 49,54 |
| Accounting | [13-accounting.md](13-accounting.md) | 49,51,53,54,57,58,59 |
| POS | [14-pos.md](14-pos.md) | 50,51,52,53,54 |
| Loyalty | [15-loyalty.md](15-loyalty.md) | 17,18,19,35,38 |
| Excel Import | [16-excel-import.md](16-excel-import.md) | 19,35,38,39 |
| CMS / Branding / Media | [17-cms-branding-media.md](17-cms-branding-media.md) | 35,39,45 |
| Menu Management | [18-menu-management.md](18-menu-management.md) | 35,37,45 |
| Notification | [19-notification.md](19-notification.md) | 35,38,39 |
| Dashboard / Reporting | [20-dashboard-reporting.md](20-dashboard-reporting.md) | 35,37,39,45,51,54 |
| Production Hardening | [21-production-hardening.md](21-production-hardening.md) | 33,42,43 |

## ข้อจำกัด

กฎกลางคงหัวข้อ 1–26 และ 28–45; ตารางนี้แทนการจัดกลุ่มหัวข้อ 27; หัวข้อ 46–61 คัดลงโมเดลที่เกี่ยวข้องครบและคงเนื้อหาเดิม ข้อกำหนดข้าม Module มีสำเนาหลายไฟล์ ต้องปรับพร้อมกันเมื่อ Master เปลี่ยน ไม่ได้รันคำสั่งพัฒนาระบบในเอกสารระหว่างการแยกครั้งนี้
Source: D:/AI/GarageX-Codex-SDLC-Master-Prompt.md

## ข้อเสนอเพิ่มเติมจากผู้ใช้

- [CMS / Media / Notification — Proposed Business Model v1.0](CMS-MEDIA-NOTIFICATION-BUSINESS-MODEL.md): วงจรเนื้อหา การตรวจสื่อ การระบุผู้รับและสถานะการส่ง; สิทธิ์ ผู้รับ ช่องทาง และค่าการส่งจริงยังรอยืนยัน

- [Business Policy & Approval — Proposed Business Model v1.0](BUSINESS-POLICY-AND-APPROVAL-RULES.md): ค่าธุรกิจ อำนาจอนุมัติ ส่งตรวจ–อนุมัติ–เผยแพร่ เลือกรุ่นตามวันมีผล และ snapshot กับธุรกรรม; ค่าจริงและผู้อนุมัติยังรอยืนยัน

- [Service / Work Order — Proposed Business Model v1.0](SERVICE-WORK-ORDER-BUSINESS-RULES.md): เปิดใบงาน อนุมัติเริ่มงานภายใน มอบหมายช่าง บันทึกงาน QC ส่งมอบ ปิดงาน และประกัน; บทบาท/วงเงิน/หลักฐานและนโยบายจริงยังรอยืนยัน

- [Billing / Tax / Accounting / POS — Proposed Business Model v1.0](BILLING-TAX-ACCOUNTING-POS-RULES.md): เอกสารขาย รับเงิน จัดสรรเงิน ลดหนี้ คืนเงิน ภาษี ลงบัญชี กระทบยอด ปิดงวด และ POS; ผังบัญชี นโยบายภาษี และอำนาจอนุมัติยังรอยืนยัน

- [CMS และโปรโมชัน — Proposal v1.0](CMS-PROMOTION-RULES.md): ข้อมูลร้าน รูปแบบหน้าสำเร็จรูป หน้าเดียวสร้าง/Preview/Publish และสิทธิ์ส่วนลด POS พร้อม quota/version/refund/reporting ข้อเสนอวันที่ 2026-10-09 ไม่แก้ Master v2.17 และไม่ถือว่าได้รับอนุมัตินโยบายแล้ว
- [Menu CRUD และสิทธิ์เข้าถึง — Design v1.0](MENU-ACCESS-DESIGN.md): เพิ่ม ลบ แก้ จัดลำดับ เปิด–ปิด และเลือก permission ผ่าน Auth พร้อม route/API authorization และ acceptance plan; เป็นแบบออกแบบ ยังไม่สร้าง application

- [Notification ไทย/อังกฤษตาม Business Model — Design v1.0](NOTIFICATION-I18N-DESIGN.md): matching messages ครบ 21 โมเดล บอกปัญหา/ผลกระทบ/ทางทำต่อ พร้อม scope, snapshot, outbox, deduplication และ acceptance plan; เชื่อม Prompt ทั้ง 21 โมเดล

- [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md): คงข้อความผู้ใช้ครบ 15 หัวข้อ ครอบคลุมพนักงาน กะ เวลา ลา OT ค่าผลงาน Payroll และพ้นสภาพ พร้อม cross-module design, acceptance mapping และข้อความสองภาษา; policy/legal decisions ยังต้องยืนยัน

- [Authentication Lifecycle — Design v1.0](AUTHENTICATION-LIFECYCLE-RULES.md): สร้าง/เชิญผู้ใช้ กู้รหัสผ่าน ปิดบัญชี อายุเซสชัน และล็อกบัญชี พร้อม identity/scope/revoke safety, ข้อความไทย/อังกฤษ และ acceptance plan; security policy values ยังต้องเลือก

- [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md): ประเภทลูกค้า ผู้ติดต่อ ผู้ชำระเงิน duplicate/merge lineage และ privacy พร้อม owner contracts, snapshots และ acceptance plan; ไม่รวมยอด/สิทธิ์/รถ/consent อัตโนมัติ

- [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md): รหัสบริการ หน่วย ชั่วโมงมาตรฐาน รุ่นราคาและช่วงมีผล เปิด–ปิด/branch eligibility พร้อม immutable quote/bill snapshots และ acceptance plan

- [Company / Branch Lifecycle — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md): เปิด–ปิดสาขา หยุดรับงานใหม่ ย้ายสมาชิก และ owner checklist เอกสารค้าง โดยรักษา original branch/financial/employment history พร้อม acceptance plan


## Service flow เพิ่มเติมและนโยบายก่อนพัฒนา

- [WORKORDER-LIFECYCLE-RULES.md](WORKORDER-LIFECYCLE-RULES.md)
- [ITEM-UOM-RULES.md](ITEM-UOM-RULES.md)
- [SUPPLIER-RULES.md](SUPPLIER-RULES.md)
- [REPORTING-KPI-RULES.md](REPORTING-KPI-RULES.md)
- [แบบบันทึกนโยบายที่ต้องเลือก](BUSINESS-POLICY-DECISIONS.md) — 17 กลุ่ม ทุกข้อยัง Pending decision

- [Loyalty — Design v1.0](LOYALTY-RULES.md): รับ/แลกแต้ม tier/expiry/return และใช้ข้ามสาขาบริษัทเดียว พร้อม source-unique ledger/lot controls; actual policy ตาม POLICY-13 ยัง Pending

- [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md): proposed template catalog10ชนิด, duplicate review/update controls, AtomicBatch/PartialByUnit, recoverable results และ bilingual errors; POLICY-14 ยัง Pending ไม่มีไฟล์แม่แบบหรือการนำเข้าจริง

- [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md): catalog/owners/required fields/permissions และเงื่อนไขลบ-ปิดใช้ที่รักษา references; owner contracts ไม่ใช่ universal CRUD; POLICY-15 ยัง Pending

- [Production Operations — Design v1.0](PRODUCTION-OPERATIONS-RULES.md): actual configuration register, recovery runbook, named owner checklist และ evidence gates; POLICY-16 ยัง Pending ไม่มีผลทดสอบ Production จริง

- [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md): เพิ่ม/แก้บัญชี ภาษี ส่วนลด เครดิต และสายอนุมัติจาก Master Data พร้อม validation/simulation/revision/effective dates; actual values/authority ยัง Pending

- [Service / Work Order proposal supplied 2026-10-23](SERVICE-WORK-ORDER-RULES-20261023.md): preserved source; [implementation and unresolved operational contracts](../../docs/WORKORDER-EXECUTION.md). Sample execution does not confirm production policy.
